using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
namespace SDG.Unturned {
 public partial class PlayerDashboardInventoryUI {
  static int Passed;
  static void Assert(bool condition,string message){if(!condition)throw new Exception(message);}
  static void Test(string name,Action action){Setup();action();Passed++;Console.WriteLine("PASS "+name);}
  static void Setup(){
   Player.LocalPlayer=new FakePlayer();PlayerDashboardUI.active=active=true;Glazier.Get().SupportsDepth=true;
   Screen.width=1400;InputEx.Other=InputEx.Rotate=false;ItemManager.Takes=0;ItemManager.Simulated.Clear();
   areaItems=new Items();Player.LocalPlayer.inventory.area=areaItems;pendingItemsInRadius=new List<InteractableItem>();
   nearbyItemList=new SleekNearbyItemList();nearbyItemList.onSelectedItem=onSelectedNearbyItem;nearbyItemList.onGrabbedItem=onGrabbedNearbyItem;
   nearbyDropTarget=new FakeButton();nearbyDropTarget.IsVisible=false;nearbyItemList.AddChild(nearbyDropTarget);
   slots=new[]{new SleekSlot(),new SleekSlot()};items=Enumerable.Range(0,7).Select(i=>new SleekItems()).ToArray();
   headers=Enumerable.Range(0,10).Select(i=>(ISleekButton)new FakeButton{IsVisible=i==0||i==6}).ToArray();
   clothingBox=new FakeScroll();areaBox=new FakeScroll();vehicleBox=new SleekWrapper{IsVisible=false};rot_xButton=new FakeButton();rot_yButton=new FakeButton();rot_zButton=new FakeButton();
   selectionFrame=new SleekWrapper{IsVisible=false};_selectedPage=_selected_x=_selected_y=255;_selectedJar=null;
   isDragging=false;dragFromPage=255;dragJar=null;dragSource=null;dragItem=new SleekItem{IsVisible=false};hasDragOutsideHandlers=false;dragOutsideHandler=new SleekWrapper();dragOutsideClothingHandler=new SleekWrapper();dragOutsideAreaHandler=new SleekWrapper();Consumed=0;
  }
  static InteractableItem Drop(ushort id=1,byte w=1,byte h=1){var d=new InteractableItem();d.item.id=id;d.item.asset.size_x=w;d.item.asset.size_y=h;return d;}
  static ItemJar Add(ushort id=1,byte w=1,byte h=1){var d=Drop(id,w,h);createElementForNearbyDrop(d);return d.jar;}
  static SleekNearbyItemRow[] Rows()=>nearbyItemList.Children.OfType<SleekNearbyItemRow>().ToArray();
  static FakeButton Button(SleekNearbyItemRow row)=>(FakeButton)row.Children[0];
  public static int Main(){try{
   Test("empty list height is zero",()=>Assert(nearbyItemList.SizeOffset_Y==0,"height"));
   Test("40 px per row and 24 rows",()=>{for(int i=0;i<24;i++)Add((ushort)(i+1));Assert(Rows().Length==24&&nearbyItemList.SizeOffset_Y==960,"24 rows");for(int i=0;i<24;i++)Assert(Rows()[i].PositionOffset_Y==i*40,"row placement");});
   Test("reference identity, not grid coordinates",()=>{var a=Add();var b=Add();b.x=a.x;b.y=a.y;nearbyItemList.removeItem(b);Assert(Rows().Length==1&&ReferenceEquals(Rows()[0].jar,a),"identity");});
   Test("middle removal preserves survivor order",()=>{var a=Add(1);var b=Add(2);var c=Add(3);nearbyItemList.removeItem(b);Assert(ReferenceEquals(Rows()[0].jar,a)&&ReferenceEquals(Rows()[1].jar,c)&&Rows()[1].PositionOffset_Y==40&&nearbyItemList.SizeOffset_Y==80,"order");});
   Test("duplicate jar ignored",()=>{var a=Add();nearbyItemList.addItem(a);Assert(Rows().Length==1,"duplicate");});
   Test("removing missing jar does not disturb rows",()=>{Add();nearbyItemList.removeItem(new ItemJar(new Item()));Assert(Rows().Length==1&&nearbyItemList.SizeOffset_Y==40,"missing");});
   Test("clear preserves UI-owned drag target",()=>{Add();nearbyItemList.clear();Assert(Rows().Length==0&&nearbyItemList.SizeOffset_Y==0&&nearbyItemList.Children.Contains(nearbyDropTarget)&&!((SleekWrapper)nearbyDropTarget).Destroyed,"clear");nearbyItemList.clear();});
   Test("disable existing and future rows",()=>{Add();nearbyItemList.areRowsEnabled=false;Add();Assert(Rows().All(r=>!Button(r).IsRaycastTarget),"disable");nearbyItemList.areRowsEnabled=true;Assert(Rows().All(r=>Button(r).IsRaycastTarget),"enable");});
   Test("left and right callback carry exact jar",()=>{var a=Add();ItemJar left=null,right=null;nearbyItemList.onGrabbedItem=j=>left=j;nearbyItemList.onSelectedItem=j=>right=j;Button(Rows()[0]).Left();Button(Rows()[0]).Right();Assert(ReferenceEquals(left,a)&&ReferenceEquals(right,a),"callbacks");});
   Test("disabled rows cannot invoke actions",()=>{Add();int n=0;nearbyItemList.onGrabbedItem=j=>n++;nearbyItemList.onSelectedItem=j=>n++;nearbyItemList.areRowsEnabled=false;Button(Rows()[0]).Left();Button(Rows()[0]).Right();Assert(n==0,"disabled callback");});
   Test("icon uses cached request and retains aspect",()=>{int before=SleekItemIcon.CachedRequests;Add(1,4,2);var icon=Rows()[0].Children.OfType<SleekItemIcon>().Single();Assert(SleekItemIcon.CachedRequests==before+1&&icon.SizeOffset_X==32&&icon.SizeOffset_Y==16,"icon");});
   Test("quality presentation",()=>{var d=Drop();d.item.asset.showQuality=true;createElementForNearbyDrop(d);Assert(((ISleekLabel)Rows()[0].Children[3]).Text=="75%","quality");});
   Test("quantity presentation",()=>{var d=Drop();d.item.asset.MaxAmount=30;createElementForNearbyDrop(d);Assert(((ISleekLabel)Rows()[0].Children[3]).Text=="x2","amount");});
   Test("no amount for single non-quality item",()=>{Add();Assert(!Rows()[0].Children[3].IsVisible,"single");});
   Test("first drag has non-null original preview sentinel",()=>{var j=Add();onGrabbedNearbyItem(j);Assert(isDragging&&ReferenceEquals(dragSource,dragItem)&&ReferenceEquals(dragItem.jar,j)&&dragFromPage==8&&dragFrom_x==j.x&&dragFrom_y==j.y,"drag");});
   Test("center pivot for 1x1 through 8x8 and every rotation",()=>{for(byte w=1;w<=8;w++)for(byte h=1;h<=8;h++)for(byte r=0;r<4;r++){dragJar=new ItemJar(new Item());dragJar.size_x=w;dragJar.size_y=h;dragJar.rot=r;dragOffset=new Vector2(-w*25f,-h*25f);updatePivot();Assert(dragPivot.x==-(r%2==0?w:h)*25f&&dragPivot.y==-(r%2==0?h:w)*25f,"center");}});
   Test("rotation and cancellation restore original",()=>{var j=Add(1,2,3);j.rot=3;onGrabbedNearbyItem(j);InputEx.Rotate=true;updateDraggedItem();Assert(j.rot==0,"rotate");stopDrag();Assert(j.rot==3&&!isDragging&&!dragItem.IsVisible&&nearbyItemList.areRowsEnabled&&!nearbyDropTarget.IsVisible,"restore");});
   Test("other-left invokes original automatic pickup",()=>{var j=Add();InputEx.Other=true;onGrabbedNearbyItem(j);Assert(ItemManager.Takes==1&&ItemManager.LastPage==255&&!isDragging,"other");});
   Test("right click selects AREA by jar coordinates",()=>{var j=Add();onSelectedNearbyItem(j);Assert(selectedPage==8&&selected_x==j.x&&selected_y==j.y&&ReferenceEquals(selectedJar,j)&&Consumed==1,"select");});
   Test("other-right preserves pickup to storage",()=>{var j=Add();InputEx.Other=true;Player.LocalPlayer.inventory.isStoring=true;onSelectedNearbyItem(j);Assert(ItemManager.Takes==1&&ItemManager.LastPage==7,"other storage");});
   Test("stale jar cannot start drag or open selection",()=>{var j=Add();removeNearbyItem(j);onGrabbedNearbyItem(j);onSelectedNearbyItem(j);Assert(!isDragging&&selectedPage==255&&ItemManager.Takes==0,"stale");});
   foreach(byte p in new byte[]{0,2,7}){byte target=p;Test("original placement pickup destination "+p,()=>{var j=Add();onGrabbedNearbyItem(j);onPlacedItem(target,0,0);Assert(ItemManager.Takes==1&&ItemManager.LastPage==target&&!isDragging,"placement");});}
   Test("placement keeps rotated pickup but restores source",()=>{var j=Add();onGrabbedNearbyItem(j);InputEx.Rotate=true;updateDraggedItem();onPlacedItem(2,0,0);Assert(ItemManager.LastRot==1&&j.rot==0,"rot pickup");});
   Test("occupied placement does not send pickup",()=>{var j=Add();onGrabbedNearbyItem(j);Player.LocalPlayer.inventory.Empty=false;onPlacedItem(2,0,0);Assert(ItemManager.Takes==0,"occupied");});
   Test("outside click discards owned item via original method",()=>{dragJar=new ItemJar(new Item());dragFromPage=2;dragSource=dragItem;startDrag();onClickedDuringDrag();Assert(Player.LocalPlayer.inventory.Drops==1&&!isDragging&&Consumed==1,"discard");});
   Test("outside click only cancels nearby drag",()=>{var j=Add();onGrabbedNearbyItem(j);onClickedDuringDrag();Assert(Player.LocalPlayer.inventory.Drops==0&&ItemManager.Takes==0&&!isDragging,"nearby cancel");});
   Test("removal during drag restores rotation and releases row",()=>{var j=Add();var d=j.interactableItem;onGrabbedNearbyItem(j);j.rot=2;onItemDropRemoved(d.transform,d);Assert(!isDragging&&j.rot==0&&Rows().Length==0&&areaItems.getItemCount()==0&&j.interactableItem==null,"remove drag");onPlacedItem(2,0,0);Assert(ItemManager.Takes==0,"invalid op");});
   Test("removal closes contextual selection",()=>{var j=Add();var d=j.interactableItem;onSelectedNearbyItem(j);onItemDropRemoved(d.transform,d);Assert(selectedPage==255&&!selectionFrame.IsVisible,"remove selection");});
   Test("removal before row creation keeps queue order",()=>{var a=Drop(1);var b=Drop(2);var c=Drop(3);pendingItemsInRadius.AddRange(new[]{a,b,c});onItemDropRemoved(b.transform,b);Assert(pendingItemsInRadius.SequenceEqual(new[]{a,c}),"pending");});
   Test("destroyed drop swept without removal event or arrivals",()=>{var j=Add();onGrabbedNearbyItem(j);j.interactableItem=null;updateNearbyDrops();Assert(!isDragging&&Rows().Length==0&&areaItems.getItemCount()==0,"sweep");});
   Test("arrival order FIFO across 20-item batches",()=>{for(int i=1;i<=24;i++)pendingItemsInRadius.Add(Drop((ushort)i));updateNearbyDrops();Assert(Rows().Length==20&&pendingItemsInRadius.Count==4,"batch");updateNearbyDrops();Assert(Rows().Select(r=>r.jar.item.id).SequenceEqual(Enumerable.Range(1,24).Select(i=>(ushort)i)),"FIFO");});
   Test("duplicate arrival does not add storage or rows",()=>{var d=Drop();pendingItemsInRadius.AddRange(new[]{d,d});updateNearbyDrops();Assert(Rows().Length==1&&areaItems.getItemCount()==1,"duplicate arrival");});
   Test("200-item ceiling returns without growing artificial grid",()=>{for(int i=0;i<200;i++)Add();byte h=areaItems.height;Add();Assert(Rows().Length==200&&areaItems.getItemCount()==200&&areaItems.height==h,"ceiling");});
   foreach(int width in new[]{1349,1350}){int viewport=width;Test("24 rows fit existing scroll extent at width "+width,()=>{Screen.width=viewport;for(int i=0;i<24;i++)Add();updateBoxAreas();var parent=viewport>=1350?areaBox:clothingBox;Assert(ReferenceEquals(nearbyItemList.Parent,parent),"parent");float end=nearbyItemList.PositionOffset_Y+Rows().Last().PositionOffset_Y+40;Assert(end<=parent.ContentSizeOffset.y,"extent");Assert(ReferenceEquals(items[0].Parent,clothingBox),"other pages");});}
   Test("layout updates on add without grid height growth",()=>{Add();byte oldHeight=areaItems.height;var d=Drop();pendingItemsInRadius.Add(d);updateNearbyDrops();Assert(areaItems.height==oldHeight&&areaBox.ContentSizeOffset.y==150,"layout add");});
   Test("layout shrinks on removal",()=>{var j=Add();updateBoxAreas();var d=j.interactableItem;onItemDropRemoved(d.transform,d);Assert(areaBox.ContentSizeOffset.y==70,"layout removal");});
   Test("reset and reopen does not duplicate rows",()=>{var d=Drop();ItemManager.Simulated.Add(d);for(int i=0;i<3;i++){resetNearbyDrops();updateNearbyDrops();Assert(Rows().Length==1&&areaItems.getItemCount()==1,"reopen");}});
   Console.WriteLine("RESULT: "+Passed+" isolated tests passed. Unity rendering/networking not exercised.");return 0;
  }catch(Exception e){Console.Error.WriteLine(e);return 1;}}
 }
}
