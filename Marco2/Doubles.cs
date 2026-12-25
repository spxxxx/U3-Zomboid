// Narrow host-only doubles. They do not simulate Unity rendering, physics or networking.
using System;
using System.Collections.Generic;
namespace UnityEngine {
 public struct Color { public float a; }
 public enum TextAnchor { MiddleLeft, MiddleRight }
 public static class Mathf { public static int Max(int a, int b) => Math.Max(a, b); }
}
namespace SDG.Unturned {
 using UnityEngine;
 public enum ESleekTint { FONT, BACKGROUND }
 public enum ETextContrastContext { InconspicuousBackdrop }
 public struct SleekColor {
  public float alpha;
  public SleekColor(ESleekTint t, float a) { alpha = a; }
  public void SetAlpha(float a) { alpha = a; }
  public static SleekColor BackgroundIfLight(Color c) => new SleekColor();
  public static implicit operator SleekColor(Color c) => new SleekColor();
  public static implicit operator SleekColor(ESleekTint t) => new SleekColor();
 }
 public delegate void ClickedButton(ISleekElement e);
 public interface ISleekElement {
  bool IsVisible { get; set; }
  ISleekElement Parent { get; }
  float PositionOffset_X { get; set; }
  float PositionOffset_Y { get; set; }
  float PositionScale_X { get; set; }
  float PositionScale_Y { get; set; }
  float SizeOffset_X { get; set; }
  float SizeOffset_Y { get; set; }
  float SizeScale_X { get; set; }
  float SizeScale_Y { get; set; }
  void AddChild(ISleekElement e);
  void RemoveChild(ISleekElement e);
 }
 public interface ISleekLabel : ISleekElement {
  string Text { get; set; }
  SleekColor TextColor { get; set; }
  TextAnchor TextAlignment { get; set; }
  ETextContrastContext TextContrastContext { get; set; }
 }
 public interface ISleekButton : ISleekLabel {
  bool IsRaycastTarget { get; set; }
  SleekColor BackgroundColor { get; set; }
  string TooltipText { get; set; }
  event ClickedButton OnClicked;
  event ClickedButton OnRightClicked;
 }
 public class SleekWrapper : ISleekElement {
  public bool Destroyed;
  public List<ISleekElement> Children = new List<ISleekElement>();
  public bool IsVisible { get; set; } = true;
  public ISleekElement Parent { get; private set; }
  public float PositionOffset_X { get; set; }
  public float PositionOffset_Y { get; set; }
  public float PositionScale_X { get; set; }
  public float PositionScale_Y { get; set; }
  public float SizeOffset_X { get; set; }
  public float SizeOffset_Y { get; set; }
  public float SizeScale_X { get; set; }
  public float SizeScale_Y { get; set; }
  public void ValidateNotDestroyed() { if (Destroyed) throw new Exception("Destroyed widget"); }
  public void AddChild(ISleekElement e) {
   var w = (SleekWrapper) e;
   if (w.Parent != null) ((SleekWrapper) w.Parent).Children.Remove(w);
   w.Parent = this;
   Children.Add(e);
  }
  public void RemoveChild(ISleekElement e) {
   if (!Children.Remove(e)) throw new Exception("Duplicate destruction");
   var w = (SleekWrapper) e;
   w.Destroy();
   w.Parent = null;
  }
  public void Destroy() {
   if (Destroyed) throw new Exception("Duplicate destruction");
   OnDestroy();
   foreach (var child in Children) ((SleekWrapper) child).Destroy();
   Children.Clear();
   Destroyed = true;
  }
  public virtual void OnDestroy() {}
 }
 public class FakeLabel : SleekWrapper, ISleekLabel {
  public string Text { get; set; }
  public SleekColor TextColor { get; set; }
  public TextAnchor TextAlignment { get; set; }
  public ETextContrastContext TextContrastContext { get; set; }
 }
 public class FakeButton : FakeLabel, ISleekButton {
  public bool IsRaycastTarget { get; set; } = true;
  public SleekColor BackgroundColor { get; set; }
  public string TooltipText { get; set; }
  public event ClickedButton OnClicked;
  public event ClickedButton OnRightClicked;
  public void Left() { if (IsRaycastTarget) OnClicked?.Invoke(this); }
  public void Right() { if (IsRaycastTarget) OnRightClicked?.Invoke(this); }
 }
 public class Glazier {
  static Glazier g = new Glazier();
  public static Glazier Get() => g;
  public ISleekButton CreateButton() => new FakeButton();
  public ISleekLabel CreateLabel() => new FakeLabel();
 }
 public class SleekItemIcon : SleekWrapper {
  public SleekColor color { get; set; }
  public static int CachedRequests;
  public ushort LastId;
  public byte LastQuality;
  public void Refresh(ushort i, byte q, byte[] s, ItemAsset a) { CachedRequests++; LastId = i; LastQuality = q; }
 }
 public class ItemAsset {
  public byte size_x = 1, size_y = 1;
  public string itemName = "Item";
  public bool showQuality;
  public int MaxAmount = 1, rarity;
 }
 public class Item {
  public ushort id = 1;
  public byte quality = 75, amount = 2;
  public byte[] state = new byte[0];
  public ItemAsset asset = new ItemAsset();
  public ItemAsset GetAsset() => asset;
  public T GetAsset<T>() where T : ItemAsset => asset as T;
 }
 public class InteractableItem {}
 public static class ItemTool {
  public static Color getRarityColorUI(int r) => new Color();
  public static Color getQualityColor(float q) => new Color();
 }
}
