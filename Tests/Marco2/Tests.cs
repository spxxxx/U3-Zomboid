using System;
using System.Linq;
namespace SDG.Unturned {
 public class StorageListTests {
  static int Passed;
  static void Assert(bool condition, string message) { if (!condition) throw new Exception(message); }
  static void Test(string name, Action action) { action(); Passed++; Console.WriteLine("PASS " + name); }
  static ItemJar Jar(ushort id = 1, byte w = 1, byte h = 1) {
   var item = new Item { id = id };
   item.asset.size_x = w;
   item.asset.size_y = h;
   return new ItemJar(item);
  }
  static SleekStorageItemRow[] Rows(SleekStorageItemList list) => list.Children.OfType<SleekStorageItemRow>().ToArray();
  static FakeButton Button(SleekStorageItemRow row) => (FakeButton) row.Children[0];
  static ISleekLabel Amount(SleekStorageItemRow row) => (ISleekLabel) row.Children[3];
  public static int Main() {
   try {
    Test("empty list height is zero", () => {
     var list = new SleekStorageItemList();
     Assert(list.SizeOffset_Y == 0 && Rows(list).Length == 0, "height");
    });
    Test("40 px per row and 24 rows", () => {
     var list = new SleekStorageItemList();
     for (int i = 0; i < 24; i++) list.addItem(Jar((ushort) (i + 1)));
     var rows = Rows(list);
     Assert(rows.Length == 24 && list.SizeOffset_Y == 960, "24 rows");
     for (int i = 0; i < 24; i++) Assert(rows[i].PositionOffset_Y == i * 40, "row placement");
    });
    Test("reference identity, not grid coordinates", () => {
     var list = new SleekStorageItemList();
     var a = Jar(); var b = Jar();
     list.addItem(a); list.addItem(b);
     b.x = a.x; b.y = a.y;
     list.removeItem(b);
     Assert(Rows(list).Length == 1 && object.ReferenceEquals(Rows(list)[0].jar, a), "identity");
    });
    Test("middle removal preserves survivor order", () => {
     var list = new SleekStorageItemList();
     var a = Jar(1); var b = Jar(2); var c = Jar(3);
     list.addItem(a); list.addItem(b); list.addItem(c);
     list.removeItem(b);
     var rows = Rows(list);
     Assert(object.ReferenceEquals(rows[0].jar, a) && object.ReferenceEquals(rows[1].jar, c), "order");
     Assert(rows[1].PositionOffset_Y == 40 && list.SizeOffset_Y == 80, "layout");
    });
    Test("duplicate jar ignored", () => {
     var list = new SleekStorageItemList();
     var a = Jar();
     list.addItem(a); list.addItem(a);
     Assert(Rows(list).Length == 1 && list.SizeOffset_Y == 40, "duplicate");
    });
    Test("null jar ignored", () => {
     var list = new SleekStorageItemList();
     list.addItem(null);
     list.addItem(Jar());
     Assert(Rows(list).Length == 1, "null");
    });
    Test("removing missing jar does not disturb rows", () => {
     var list = new SleekStorageItemList();
     list.addItem(Jar());
     list.removeItem(Jar());
     list.removeItem(null);
     Assert(Rows(list).Length == 1 && list.SizeOffset_Y == 40, "missing");
    });
    Test("clear preserves non-row children", () => {
     var list = new SleekStorageItemList();
     var extra = new FakeButton();
     list.AddChild(extra);
     list.addItem(Jar());
     list.clear();
     Assert(Rows(list).Length == 0 && list.SizeOffset_Y == 0 && list.Children.Contains(extra) && !extra.Destroyed, "clear");
     list.clear();
     Assert(list.Children.Contains(extra), "second clear");
    });
    Test("disable existing and future rows", () => {
     var list = new SleekStorageItemList();
     list.addItem(Jar());
     list.areRowsEnabled = false;
     list.addItem(Jar());
     Assert(Rows(list).All(r => !Button(r).IsRaycastTarget), "disable");
     list.areRowsEnabled = true;
     Assert(Rows(list).All(r => Button(r).IsRaycastTarget), "enable");
    });
    Test("left and right callback carry exact jar", () => {
     var list = new SleekStorageItemList();
     var a = Jar();
     list.addItem(a);
     ItemJar left = null, right = null;
     list.onGrabbedItem = j => left = j;
     list.onSelectedItem = j => right = j;
     Button(Rows(list)[0]).Left();
     Button(Rows(list)[0]).Right();
     Assert(object.ReferenceEquals(left, a) && object.ReferenceEquals(right, a), "callbacks");
    });
    Test("disabled rows cannot invoke actions", () => {
     var list = new SleekStorageItemList();
     list.addItem(Jar());
     int n = 0;
     list.onGrabbedItem = j => n++;
     list.onSelectedItem = j => n++;
     list.areRowsEnabled = false;
     Button(Rows(list)[0]).Left();
     Button(Rows(list)[0]).Right();
     Assert(n == 0, "disabled callback");
    });
    Test("icon uses cached request and retains aspect", () => {
     int before = SleekItemIcon.CachedRequests;
     var list = new SleekStorageItemList();
     list.addItem(Jar(1, 4, 2));
     var icon = Rows(list)[0].Children.OfType<SleekItemIcon>().Single();
     Assert(SleekItemIcon.CachedRequests == before + 1 && icon.SizeOffset_X == 32 && icon.SizeOffset_Y == 16, "icon");
    });
    Test("quality presentation and update", () => {
     var list = new SleekStorageItemList();
     var jar = Jar();
     jar.item.asset.showQuality = true;
     list.addItem(jar);
     Assert(Amount(Rows(list)[0]).Text == "75%" && Amount(Rows(list)[0]).IsVisible, "quality");
     jar.item.quality = 10;
     list.updateItem(jar);
     Assert(Amount(Rows(list)[0]).Text == "10%" && Rows(list)[0].PositionOffset_Y == 0 && list.SizeOffset_Y == 40, "updated quality");
    });
    Test("quantity presentation and update", () => {
     var list = new SleekStorageItemList();
     var jar = Jar();
     jar.item.asset.MaxAmount = 30;
     list.addItem(jar);
     Assert(Amount(Rows(list)[0]).Text == "x2", "amount");
     jar.item.amount = 9;
     list.updateItem(jar);
     Assert(Amount(Rows(list)[0]).Text == "x9", "updated amount");
    });
    Test("quality wins over quantity", () => {
     var list = new SleekStorageItemList();
     var jar = Jar();
     jar.item.asset.showQuality = true;
     jar.item.asset.MaxAmount = 30;
     list.addItem(jar);
     Assert(Amount(Rows(list)[0]).Text == "75%", "quality first");
    });
    Test("no amount for single non-quality item", () => {
     var list = new SleekStorageItemList();
     list.addItem(Jar());
     Assert(!Amount(Rows(list)[0]).IsVisible, "single");
    });
    Test("update of missing jar is a no-op", () => {
     var list = new SleekStorageItemList();
     var kept = Jar();
     kept.item.asset.showQuality = true;
     list.addItem(kept);
     var other = Jar();
     other.item.asset.showQuality = true;
     other.item.quality = 1;
     list.updateItem(other);
     list.updateItem(null);
     Assert(Rows(list).Length == 1 && Amount(Rows(list)[0]).Text == "75%", "missing update");
    });
    Test("update refreshes icon request without moving the row", () => {
     var list = new SleekStorageItemList();
     var first = Jar(4); var second = Jar(8);
     second.item.asset.showQuality = true;
     list.addItem(first); list.addItem(second);
     int before = SleekItemIcon.CachedRequests;
     second.item.quality = 40;
     list.updateItem(second);
     var rows = Rows(list);
     var icon = rows[1].Children.OfType<SleekItemIcon>().Single();
     Assert(SleekItemIcon.CachedRequests == before + 1 && icon.LastId == 8 && icon.LastQuality == 40, "refresh");
     Assert(rows[0].PositionOffset_Y == 0 && rows[1].PositionOffset_Y == 40, "stable");
    });
    Test("update keeps the disabled state", () => {
     var list = new SleekStorageItemList();
     var jar = Jar();
     jar.item.asset.showQuality = true;
     list.addItem(jar);
     list.areRowsEnabled = false;
     jar.item.quality = 12;
     list.updateItem(jar);
     var button = Button(Rows(list)[0]);
     Assert(!button.IsRaycastTarget && button.BackgroundColor.alpha == 0.5f && Amount(Rows(list)[0]).Text == "12%", "disabled update");
    });
    Test("null asset shows the item id", () => {
     var list = new SleekStorageItemList();
     var jar = Jar(42);
     jar.item.asset = null;
     list.addItem(jar);
     Assert(((ISleekLabel) Rows(list)[0].Children[2]).Text == "42" && !Amount(Rows(list)[0]).IsVisible, "id");
    });
    Console.WriteLine("RESULT: " + Passed + " isolated tests passed. Unity rendering/networking not exercised.");
    return 0;
   } catch (Exception e) {
    Console.Error.WriteLine(e);
    return 1;
   }
  }
 }
}
