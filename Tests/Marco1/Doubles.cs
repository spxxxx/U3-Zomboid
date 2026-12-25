// Narrow host-only doubles. They do not simulate Unity rendering, physics or networking.
using System;
using System.Collections.Generic;
namespace UnityEngine {
 public struct Vector2 { public float x,y; public Vector2(float x,float y){this.x=x;this.y=y;} }
 public struct Vector3 { public float x,y,z; public float sqrMagnitude=>x*x+y*y+z*z; public static Vector3 operator -(Vector3 a,Vector3 b)=>new Vector3{x=a.x-b.x,y=a.y-b.y,z=a.z-b.z}; }
 public struct Color { public float a; }
 public class Transform { public Transform parent; public Vector3 position; public Renderer renderer=new Renderer(); public T GetComponentInChildren<T>() where T:class => renderer as T; }
 public class Renderer { public Bounds bounds; }
 public struct Bounds { public Vector3 center; }
 public struct RaycastHit {}
 public enum QueryTriggerInteraction { Ignore }
 public static class Physics { public static bool Linecast(Vector3 a,Vector3 b,out RaycastHit h,int mask,QueryTriggerInteraction q){h=new RaycastHit();return false;} }
 public static class Mathf { public static int Max(int a,int b)=>Math.Max(a,b); public static int Min(int a,int b)=>Math.Min(a,b); }
 public static class Screen { public static int width=1400; }
 public enum TextAnchor { MiddleLeft,MiddleRight }
}
namespace UnityEngine.Profiling { public static class Profiler { public static void BeginSample(string s){} public static void EndSample(){} } }
namespace SDG.Unturned {
 using UnityEngine;
 public enum ESleekTint { FONT,BACKGROUND }
 public enum ETextContrastContext { InconspicuousBackdrop }
 public struct SleekColor { public float alpha; public SleekColor(ESleekTint t,float a){alpha=a;} public void SetAlpha(float a){alpha=a;} public static SleekColor BackgroundIfLight(Color c)=>new SleekColor(); public static implicit operator SleekColor(Color c)=>new SleekColor(); public static implicit operator SleekColor(ESleekTint t)=>new SleekColor(); }
 public delegate void ClickedButton(ISleekElement e);
 public interface ISleekElement { bool IsVisible{get;set;} ISleekElement Parent{get;} float PositionOffset_X{get;set;} float PositionOffset_Y{get;set;} float PositionScale_X{get;set;} float PositionScale_Y{get;set;} float SizeOffset_X{get;set;} float SizeOffset_Y{get;set;} float SizeScale_X{get;set;} float SizeScale_Y{get;set;} void AddChild(ISleekElement e); void RemoveChild(ISleekElement e); }
 public interface ISleekLabel:ISleekElement { string Text{get;set;} SleekColor TextColor{get;set;} TextAnchor TextAlignment{get;set;} ETextContrastContext TextContrastContext{get;set;} }
 public interface ISleekButton:ISleekLabel { bool IsRaycastTarget{get;set;} SleekColor BackgroundColor{get;set;} string TooltipText{get;set;} event ClickedButton OnClicked; event ClickedButton OnRightClicked; }
 public class SleekWrapper:ISleekElement {
  public bool Destroyed; public List<ISleekElement> Children=new List<ISleekElement>();
  public bool IsVisible{get;set;}=true; public ISleekElement Parent{get;private set;}
  public float PositionOffset_X{get;set;} public float PositionOffset_Y{get;set;} public float PositionScale_X{get;set;} public float PositionScale_Y{get;set;} public float SizeOffset_X{get;set;} public float SizeOffset_Y{get;set;} public float SizeScale_X{get;set;} public float SizeScale_Y{get;set;}
  public void ValidateNotDestroyed(){if(Destroyed)throw new Exception("Destroyed widget");}
  public void AddChild(ISleekElement e){var w=(SleekWrapper)e;if(w.Parent!=null)((SleekWrapper)w.Parent).Children.Remove(w);w.Parent=this;Children.Add(e);}
  public void RemoveChild(ISleekElement e){if(!Children.Remove(e))throw new Exception("Duplicate destruction");var w=(SleekWrapper)e;w.Destroy();w.Parent=null;}
  public void Destroy(){if(Destroyed)throw new Exception("Duplicate destruction");OnDestroy();foreach(var child in Children)((SleekWrapper)child).Destroy();Children.Clear();Destroyed=true;}
  public virtual void OnDestroy(){}
  public Vector2 ViewportToNormalizedPosition(Vector2 p)=>p;
 }
 public class FakeLabel:SleekWrapper,ISleekLabel { public string Text{get;set;} public SleekColor TextColor{get;set;} public TextAnchor TextAlignment{get;set;} public ETextContrastContext TextContrastContext{get;set;} }
 public class FakeButton:FakeLabel,ISleekButton { public bool IsRaycastTarget{get;set;}=true; public SleekColor BackgroundColor{get;set;} public string TooltipText{get;set;} public event ClickedButton OnClicked;public event ClickedButton OnRightClicked;public void Left(){if(IsRaycastTarget)OnClicked?.Invoke(this);}public void Right(){if(IsRaycastTarget)OnRightClicked?.Invoke(this);} }
 public class Glazier { static Glazier g=new Glazier();public static Glazier Get()=>g; public bool SupportsDepth=true; public ISleekButton CreateButton()=>new FakeButton(); public ISleekLabel CreateLabel()=>new FakeLabel(); }
 public class SleekItemIcon:SleekWrapper { public SleekColor color{get;set;} public static int CachedRequests;public void Refresh(ushort i,byte q,byte[] s,ItemAsset a){CachedRequests++;} }
 public class SleekItem:SleekWrapper { public ItemJar jar;public void updateItem(ItemJar j){jar=j;} }
 public class SleekItems:SleekWrapper { public bool areItemsEnabled;public void clear(){} }
 public class SleekSlot { public bool isItemEnabled; }
 public class FakeScroll:SleekWrapper { public Vector2 ContentSizeOffset; }
 public class ItemAsset { public byte size_x=1,size_y=1;public string itemName="Item";public bool showQuality; public int MaxAmount=1,rarity;public FakeSlot slot=new FakeSlot(); }
 public class FakeSlot { public bool canEquipInPage(byte p)=>true; }
 public class Item { public ushort id=1;public byte quality=75,amount=2;public byte[] state=new byte[0];public ItemAsset asset=new ItemAsset();public ItemAsset GetAsset()=>asset; public T GetAsset<T>() where T:ItemAsset=>asset as T; }
 public class InteractableItem { public Item item=new Item();public ItemJar jar;public Transform transform=new Transform{parent=new Transform()}; }
 public class Items { public readonly List<ItemJar> jars=new List<ItemJar>();public byte width=8,height=3;public byte getItemCount()=>(byte)jars.Count;public int FindIndexOfJar(ItemJar j)=>jars.IndexOf(j);public ItemJar getItem(byte i)=>jars[i];public void removeItem(byte i){jars.RemoveAt(i);}public void clear(){jars.Clear();}public void resize(byte w,byte h){width=w;height=h;}public bool tryAddItem(Item item){if(jars.Count>=200)return false;jars.Add(new ItemJar((byte)(jars.Count%8),(byte)(jars.Count/8),0,item));return true;} }
 public class PlayerInventory { public static readonly byte AREA=8,SLOTS=2,STORAGE=7;public bool isStoring; public Items area;public int Drops,Drags;public bool Empty=true;public byte getWidth(byte p)=>8;public byte getHeight(byte p)=>8;public void replaceItems(byte p,Items i){area=i;}public ItemJar getItem(byte p,byte i)=>i<area.jars.Count?area.jars[i]:null;public byte getIndex(byte p,byte x,byte y){int i=area.jars.FindIndex(j=>j.x==x&&j.y==y);return i<0?(byte)255:(byte)i;}public bool checkSpaceEmpty(byte p,byte x,byte y,byte w,byte h,byte r)=>Empty;public bool checkSpaceDrag(byte p,byte a,byte b,byte c,byte d,byte e,byte f,byte g,byte h,bool same)=>true;public byte findIndex(byte p,byte x,byte y,out byte fx,out byte fy){fx=fy=0;return 255;}public bool checkSpaceSwap(byte p,byte x,byte y,byte a,byte b,byte c,byte d,byte e,byte f)=>true;public void sendSwapItem(byte p,byte x,byte y,byte r,byte q,byte a,byte b,byte s){} public void sendDropItem(byte p,byte x,byte y){Drops++;}public void sendDragItem(byte p,byte x,byte y,byte q,byte a,byte b,byte r){Drags++;}public bool tryFindSpace(byte w,byte h,out byte p,out byte x,out byte y,out byte r){p=2;x=y=r=0;return true;} public bool tryFindSpace(byte p,byte w,byte h,out byte x,out byte y,out byte r){x=y=r=0;return true;} }
 public class FakePlayer { public PlayerInventory inventory=new PlayerInventory();public FakeLook look=new FakeLook();public FakeClothing clothing=new FakeClothing();public FakeEquipment equipment=new FakeEquipment(); }
 public class FakeLook { public Vector3 GetEyesPositionWithoutLeaning()=>new Vector3(); }
 public class FakeClothing { public ItemAsset hatAsset,maskAsset,glassesAsset; }
 public class FakeEquipment { public void equip(byte p,byte x,byte y){} }
 public static class Player { public static FakePlayer LocalPlayer=new FakePlayer(); }
 public static class PlayerDashboardUI { public static bool active=true;public static void close(){} }
 public static class PlayerLifeUI { public static void open(){} }
 public static class PlayerUI { public static SleekWrapper container=new SleekWrapper(); }
 public static class InputEx { public static bool Other,Rotate;public static Vector2 NormalizedMousePosition;public static bool GetKey(int k)=>Other;public static bool GetKeyDown(int k){bool r=Rotate;Rotate=false;return r;} }
 public static class ControlsSettings { public static int other=1,rotate=2; }
 public static class ItemTool { public static Color getRarityColorUI(int r)=>new Color();public static Color getQualityColor(float q)=>new Color(); }
 public static class ItemManager { public static int Takes;public static byte LastPage,LastRot;public static List<InteractableItem> Simulated=new List<InteractableItem>();public static void takeItem(Transform t,byte x,byte y,byte r,byte p){if(t==null)throw new Exception("Invalid pickup");Takes++;LastPage=p;LastRot=r;}public static void findSimulatedItemsInRadius(Vector3 p,float r,List<InteractableItem> list){list.AddRange(Simulated);} }
 public static class RayMasks { public static int BLOCK_PICKUP; }
 public static class PlayerInteract { public static object interactable; }
 public class InteractableStorage { public bool isDisplay; }
 public static class UnturnedLog { public static void warn(string s){} }
 public partial class PlayerDashboardInventoryUI {
  static List<InteractableItem> pendingItemsInRadius;static Items areaItems;
  static SleekNearbyItemList nearbyItemList;static ISleekButton nearbyDropTarget;
  static SleekItems[] items;static SleekSlot[] slots;static ISleekButton[] headers;
  static SleekItem dragSource,dragItem;static ItemJar dragJar;static byte dragFromPage,dragFrom_x,dragFrom_y,dragFromRot;static Vector2 dragOffset,dragPivot;static bool isDragging,hasDragOutsideHandlers;static SleekWrapper dragOutsideHandler,dragOutsideClothingHandler,dragOutsideAreaHandler;
  static bool active;static byte _selectedPage=255,_selected_x=255,_selected_y=255;static ItemJar _selectedJar;
  public static byte selectedPage=>_selectedPage;public static byte selected_x=>_selected_x;public static byte selected_y=>_selected_y;public static ItemJar selectedJar=>_selectedJar;
  static SleekWrapper selectionFrame,vehicleBox;static FakeScroll clothingBox,areaBox;static ISleekButton rot_xButton,rot_yButton,rot_zButton;
  static bool isSplitClothingArea=>Screen.width>=1350;static int Consumed;
  static void ConsumeEvent(){Consumed++;}static void setMiscButtonsEnabled(bool b){}
  static void openSelection(byte p,byte x,byte y){_selectedPage=p;_selected_x=x;_selected_y=y;_selectedJar=Player.LocalPlayer.inventory.getItem(p,Player.LocalPlayer.inventory.getIndex(p,x,y));selectionFrame.IsVisible=true;}
  static void checkAction(byte p,byte x,byte y,ItemJar j){}static void checkEquip(byte p,byte x,byte y,ItemJar j,byte slot){}
 }
}
