using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public static class LDefaultControls
{
	public interface IFactoryControls
	{
		GameObject CreateGameObject(string name, params Type[] components);
	}

	private class DefaultRuntimeFactory : IFactoryControls
	{
		public static IFactoryControls Default = new DefaultRuntimeFactory();

		public GameObject CreateGameObject(string name, params Type[] components)
		{
			return new GameObject(name, components);
		}
	}

	public struct Resources
	{
		public Sprite standard;

		public Sprite background;

		public Sprite inputField;

		public Sprite knob;

		public Sprite checkmark;

		public Sprite dropdown;

		public Sprite mask;
	}

	private static IFactoryControls m_CurrentFactory = DefaultRuntimeFactory.Default;

	private const float kWidth = 160f;

	private const float kThickHeight = 30f;

	private const float kThinHeight = 20f;

	private static Vector2 s_ThickElementSize = new Vector2(160f, 30f);

	private static Vector2 s_ThinElementSize = new Vector2(160f, 20f);

	private static Vector2 s_ImageElementSize = new Vector2(100f, 100f);

	private static Color s_DefaultSelectableColor = new Color(1f, 1f, 1f, 1f);

	private static Color s_PanelColor = new Color(1f, 1f, 1f, 0.392f);

	private static Color s_TextColor = new Color(50f / 255f, 50f / 255f, 50f / 255f, 1f);

	public static IFactoryControls factory => m_CurrentFactory;

	private static GameObject CreateUIElementRoot(string name, Vector2 size, params Type[] components)
	{
		GameObject gameObject = factory.CreateGameObject(name, components);
		gameObject.GetComponent<RectTransform>().sizeDelta = size;
		return gameObject;
	}

	private static GameObject CreateUIObject(string name, GameObject parent, params Type[] components)
	{
		GameObject gameObject = factory.CreateGameObject(name, components);
		SetParentAndAlign(gameObject, parent);
		return gameObject;
	}

	private static void SetDefaultTextValues(LText lbl)
	{
		lbl.color = s_TextColor;
		lbl.raycastTarget = false;
	}

	private static void SetDefaultColorTransitionValues(Selectable selectable)
	{
		ColorBlock colors = selectable.colors;
		colors.highlightedColor = new Color(0.882f, 0.882f, 0.882f);
		colors.pressedColor = new Color(0.698f, 0.698f, 0.698f);
		colors.disabledColor = new Color(0.521f, 0.521f, 0.521f);
	}

	private static void SetParentAndAlign(GameObject child, GameObject parent)
	{
		if (!(parent == null))
		{
			child.transform.SetParent(parent.transform, worldPositionStays: false);
			SetLayerRecursively(child, parent.layer);
		}
	}

	private static void SetLayerRecursively(GameObject go, int layer)
	{
		go.layer = layer;
		Transform transform = go.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			SetLayerRecursively(transform.GetChild(i).gameObject, layer);
		}
	}

	public static GameObject CreatePanel(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("Panel", s_ThickElementSize, typeof(LImage));
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.anchorMin = Vector2.zero;
		component.anchorMax = Vector2.one;
		component.anchoredPosition = Vector2.zero;
		component.sizeDelta = Vector2.zero;
		LImage component2 = gameObject.GetComponent<LImage>();
		component2.sprite = resources.background;
		component2.type = Image.Type.Sliced;
		component2.color = s_PanelColor;
		return gameObject;
	}

	public static GameObject CreateButton(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("Button", s_ThickElementSize, typeof(LImage), typeof(LButton));
		GameObject gameObject2 = CreateUIObject("Text", gameObject, typeof(LText));
		LImage component = gameObject.GetComponent<LImage>();
		component.sprite = resources.standard;
		component.type = Image.Type.Sliced;
		component.color = s_DefaultSelectableColor;
		LButton component2 = gameObject.GetComponent<LButton>();
		component2.transition = Selectable.Transition.None;
		SetDefaultColorTransitionValues(component2);
		LText component3 = gameObject2.GetComponent<LText>();
		component3.text = "Button";
		component3.alignment = TextAnchor.MiddleCenter;
		SetDefaultTextValues(component3);
		RectTransform component4 = gameObject2.GetComponent<RectTransform>();
		component4.anchorMin = Vector2.zero;
		component4.anchorMax = Vector2.one;
		component4.sizeDelta = Vector2.zero;
		return gameObject;
	}

	public static GameObject CreateDragButton(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("DragButton", s_ThickElementSize, typeof(LImage), typeof(LDragButton));
		GameObject gameObject2 = CreateUIObject("Text", gameObject, typeof(LText));
		LImage component = gameObject.GetComponent<LImage>();
		component.sprite = resources.standard;
		component.type = Image.Type.Sliced;
		component.color = s_DefaultSelectableColor;
		LDragButton component2 = gameObject.GetComponent<LDragButton>();
		component2.transition = Selectable.Transition.None;
		SetDefaultColorTransitionValues(component2);
		LText component3 = gameObject2.GetComponent<LText>();
		component3.text = "Button";
		component3.alignment = TextAnchor.MiddleCenter;
		SetDefaultTextValues(component3);
		RectTransform component4 = gameObject2.GetComponent<RectTransform>();
		component4.anchorMin = Vector2.zero;
		component4.anchorMax = Vector2.one;
		component4.sizeDelta = Vector2.zero;
		return gameObject;
	}

	public static GameObject CreateRichText(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("LRichText", s_ThickElementSize, typeof(LRichText));
		LRichText component = gameObject.GetComponent<LRichText>();
		component.richText = "New Text";
		SetDefaultTextValues(component);
		return gameObject;
	}

	public static GameObject CreateText(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("Text", s_ThickElementSize, typeof(LText));
		LText component = gameObject.GetComponent<LText>();
		component.text = "New Text";
		SetDefaultTextValues(component);
		return gameObject;
	}

	public static GameObject CreateTextMeshPro()
	{
		GameObject gameObject = CreateUIElementRoot("TextMeshPro", s_ThickElementSize, typeof(LTextMeshProUGUI));
		gameObject.GetComponent<LTextMeshProUGUI>().text = "New Text";
		return gameObject;
	}

	public static GameObject CreateHorizontalScrollRect2<T>(Resources resources) where T : LScrollRect
	{
		GameObject gameObject = CreateUIElementRoot("Horizontal " + typeof(T).Name, new Vector2(200f, 200f), typeof(LImage));
		GameObject gameObject2 = CreateUIObject("Viewport", gameObject, typeof(LImage), typeof(Mask));
		gameObject2.GetComponent<Mask>().showMaskGraphic = false;
		RectTransform component = CreateUIObject("Content", gameObject2, typeof(RectTransform)).GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0f, 0.5f);
		component.anchorMax = new Vector2(0f, 0.5f);
		component.sizeDelta = new Vector2(200f, 200f);
		component.pivot = new Vector2(0f, 0.5f);
		RectTransform component2 = gameObject2.GetComponent<RectTransform>();
		component2.anchorMin = Vector2.zero;
		component2.anchorMax = Vector2.one;
		component2.sizeDelta = Vector2.zero;
		component2.pivot = Vector2.up;
		T val = gameObject.AddComponent<T>();
		val.content = component;
		val.direction = LScrollRect.Direction.Horizontal;
		val.viewport = component2;
		val.scrollbarVisibility = LScrollRect.ScrollbarVisibility.Permanent;
		GameObject gameObject3 = CreateScrollbar(resources);
		gameObject3.name = "Scrollbar Horizontal";
		SetParentAndAlign(gameObject3, gameObject);
		RectTransform component3 = gameObject3.GetComponent<RectTransform>();
		component3.anchorMin = Vector2.zero;
		component3.anchorMax = Vector2.right;
		component3.pivot = Vector2.zero;
		component3.sizeDelta = new Vector2(0f, component3.sizeDelta.y);
		val.scrollbar = gameObject3.GetComponent<LScrollbar>();
		return gameObject;
	}

	public static GameObject CreateVerticalScrollRect2<T>(Resources resources) where T : LScrollRect
	{
		GameObject gameObject = CreateUIElementRoot("Vertical " + typeof(T).Name, new Vector2(200f, 200f), typeof(LImage));
		GameObject gameObject2 = CreateUIObject("Viewport", gameObject, typeof(LImage), typeof(Mask));
		gameObject2.GetComponent<Mask>().showMaskGraphic = false;
		RectTransform component = CreateUIObject("Content", gameObject2, typeof(RectTransform)).GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0.5f, 1f);
		component.anchorMax = new Vector2(0.5f, 1f);
		component.sizeDelta = new Vector2(200f, 200f);
		component.pivot = new Vector2(0.5f, 1f);
		RectTransform component2 = gameObject2.GetComponent<RectTransform>();
		component2.anchorMin = Vector2.zero;
		component2.anchorMax = Vector2.one;
		component2.sizeDelta = Vector2.zero;
		component2.pivot = Vector2.up;
		T val = gameObject.AddComponent<T>();
		val.content = component;
		val.direction = LScrollRect.Direction.Vertical;
		val.viewport = component2;
		val.scrollbarVisibility = LScrollRect.ScrollbarVisibility.Permanent;
		GameObject gameObject3 = CreateScrollbar(resources);
		gameObject3.name = "Scrollbar Vertical";
		SetParentAndAlign(gameObject3, gameObject);
		gameObject3.GetComponent<Scrollbar>().SetDirection(Scrollbar.Direction.BottomToTop, includeRectLayouts: true);
		RectTransform component3 = gameObject3.GetComponent<RectTransform>();
		component3.anchorMin = Vector2.right;
		component3.anchorMax = Vector2.one;
		component3.pivot = Vector2.one;
		component3.sizeDelta = new Vector2(component3.sizeDelta.x, 0f);
		val.scrollbar = gameObject3.GetComponent<LScrollbar>();
		val.scrollbar.direction = Scrollbar.Direction.TopToBottom;
		return gameObject;
	}

	public static GameObject CreateHitArea(Resources resources)
	{
		return CreateUIElementRoot("HitArea", s_ThickElementSize, typeof(LHitArea));
	}

	public static GameObject CreateImage(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("Image", s_ImageElementSize, typeof(LImage));
		gameObject.GetComponent<LImage>().raycastTarget = false;
		return gameObject;
	}

	public static GameObject CreateRawImage(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("RawImage", s_ImageElementSize, typeof(LRawImage));
		gameObject.GetComponent<LRawImage>().raycastTarget = false;
		return gameObject;
	}

	public static GameObject CreateFrameAnimImage(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("FrameAnimImage", s_ImageElementSize, typeof(LFrameAnimImage));
		gameObject.GetComponent<LFrameAnimImage>().raycastTarget = false;
		return gameObject;
	}

	public static GameObject CreateRawRating(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("RawRating", s_ImageElementSize, typeof(RectTransform), typeof(LRawRating));
		LRawRating component = gameObject.GetComponent<LRawRating>();
		component.Highlight = new GameObject[5];
		component.Background = new GameObject[5];
		for (int i = 0; i < 5; i++)
		{
			component.Background[i] = CreateUIObject("Background" + (i + 1), gameObject, typeof(Image));
			component.Highlight[i] = CreateUIObject("HighLight" + (i + 1), gameObject, typeof(Image));
			RectTransform component2 = component.Background[i].GetComponent<RectTransform>();
			Vector2 anchoredPosition = (component.Highlight[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(i * 110, 0f));
			component2.anchoredPosition = anchoredPosition;
		}
		component.total = 5;
		component.current = 3;
		return gameObject;
	}

	public static GameObject CreateRating(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("LRating", s_ImageElementSize, typeof(RectTransform), typeof(LRating));
		GameObject gameObject2 = CreateUIObject("Background", gameObject, typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
		GameObject gameObject3 = CreateUIObject("HighLight", gameObject, typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
		gameObject2.GetComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
		gameObject3.GetComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
		gameObject2.GetComponent<HorizontalLayoutGroup>().spacing = 0f;
		gameObject3.GetComponent<HorizontalLayoutGroup>().spacing = 0f;
		LRating component = gameObject.GetComponent<LRating>();
		component.background = gameObject2.GetComponent<HorizontalLayoutGroup>();
		component.highlight = gameObject3.GetComponent<HorizontalLayoutGroup>();
		component.backgroundImage = resources.background;
		component.highlightImage = resources.standard;
		component.total = 5;
		component.current = 3f;
		return gameObject;
	}

	public static GameObject CreateRarity(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("LRarity", s_ImageElementSize, typeof(RectTransform), typeof(LRarity));
		GameObject gameObject2 = CreateUIObject("Background", gameObject, typeof(RectTransform));
		GameObject gameObject3 = CreateUIObject("HighLight", gameObject, typeof(RectTransform));
		LRarity component = gameObject.GetComponent<LRarity>();
		component.background = gameObject2.GetComponent<RectTransform>();
		component.highlight = gameObject3.GetComponent<RectTransform>();
		component.total = 1;
		component.current = 1;
		return gameObject;
	}

	public static GameObject CreateVerticalRating(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("VerticalRating", s_ImageElementSize, typeof(RectTransform), typeof(LRating));
		GameObject gameObject2 = CreateUIObject("Background", gameObject, typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
		GameObject gameObject3 = CreateUIObject("HighLight", gameObject, typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
		gameObject2.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		gameObject3.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		gameObject2.GetComponent<VerticalLayoutGroup>().spacing = 10f;
		gameObject3.GetComponent<VerticalLayoutGroup>().spacing = 10f;
		LRating component = gameObject.GetComponent<LRating>();
		component.background = gameObject2.GetComponent<VerticalLayoutGroup>();
		component.highlight = gameObject3.GetComponent<VerticalLayoutGroup>();
		component.total = 5;
		component.current = 3f;
		return gameObject;
	}

	public static GameObject CreateSlider(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("Slider", s_ThinElementSize, typeof(LSlider));
		GameObject gameObject2 = CreateUIObject("Background", gameObject, typeof(LImage));
		GameObject gameObject3 = CreateUIObject("Fill Area", gameObject, typeof(RectTransform));
		GameObject gameObject4 = CreateUIObject("Fill", gameObject3, typeof(LImage));
		GameObject gameObject5 = CreateUIObject("Handle Slide Area", gameObject, typeof(RectTransform));
		GameObject gameObject6 = CreateUIObject("Handle", gameObject5, typeof(LImage));
		GameObject gameObject7 = CreateUIObject("Text", gameObject, typeof(LTextMeshProUGUI));
		LImage component = gameObject2.GetComponent<LImage>();
		component.sprite = resources.background;
		component.type = Image.Type.Sliced;
		component.color = s_DefaultSelectableColor;
		RectTransform component2 = gameObject2.GetComponent<RectTransform>();
		component2.anchorMin = new Vector2(0f, 0.25f);
		component2.anchorMax = new Vector2(1f, 0.75f);
		component2.sizeDelta = new Vector2(0f, 0f);
		RectTransform component3 = gameObject3.GetComponent<RectTransform>();
		component3.anchorMin = new Vector2(0f, 0.25f);
		component3.anchorMax = new Vector2(1f, 0.75f);
		component3.anchoredPosition = new Vector2(-5f, 0f);
		component3.sizeDelta = new Vector2(-20f, 0f);
		LImage component4 = gameObject4.GetComponent<LImage>();
		component4.sprite = resources.standard;
		component4.type = Image.Type.Sliced;
		component4.color = s_DefaultSelectableColor;
		gameObject4.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 0f);
		RectTransform component5 = gameObject5.GetComponent<RectTransform>();
		component5.sizeDelta = new Vector2(-20f, 0f);
		component5.anchorMin = new Vector2(0f, 0f);
		component5.anchorMax = new Vector2(1f, 1f);
		LImage component6 = gameObject6.GetComponent<LImage>();
		component6.sprite = resources.knob;
		component6.color = s_DefaultSelectableColor;
		RectTransform component7 = gameObject7.GetComponent<RectTransform>();
		component7.anchorMin = new Vector2(0f, 0f);
		component7.anchorMax = new Vector2(1f, 1f);
		component7.anchoredPosition = new Vector2(0f, 20f);
		component7.sizeDelta = new Vector2(20f, 0f);
		gameObject6.GetComponent<RectTransform>().sizeDelta = new Vector2(20f, 0f);
		LSlider component8 = gameObject.GetComponent<LSlider>();
		component8.fillRect = gameObject4.GetComponent<RectTransform>();
		component8.handleRect = gameObject6.GetComponent<RectTransform>();
		component8.textMeshPro = gameObject7.GetComponent<LTextMeshProUGUI>();
		component8.textMeshPro.alignment = TextAlignmentOptions.Center;
		component8.targetGraphic = component6;
		component8.direction = LSlider.Direction.LeftToRight;
		SetDefaultColorTransitionValues(component8);
		return gameObject;
	}

	public static GameObject CreateList(Resources resources)
	{
		return CreateUIElementRoot("List", s_ThinElementSize, typeof(LList));
	}

	public static GameObject CreateScrollArrow(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("YScrollArrow", Vector2.zero, typeof(RectTransform), typeof(LScrollArrow));
		GameObject gameObject2 = CreateUIObject("Start", gameObject, typeof(RectTransform), typeof(LImage));
		GameObject gameObject3 = CreateUIObject("End", gameObject, typeof(RectTransform), typeof(LImage));
		RectTransform component = gameObject2.GetComponent<RectTransform>();
		RectTransform component2 = gameObject3.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(20f, 20f);
		component.anchoredPosition = new Vector2(0f, 40f);
		component2.sizeDelta = new Vector2(20f, 20f);
		LScrollArrow component3 = gameObject.GetComponent<LScrollArrow>();
		component3.start = gameObject2;
		component3.end = gameObject3;
		return gameObject;
	}

	public static GameObject CreateJoystick(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("Joystick", s_ThinElementSize, typeof(LImage), typeof(LJoystick));
		GameObject gameObject2 = CreateUIObject("handle", gameObject, typeof(LImage));
		GameObject gameObject3 = CreateUIObject("dir", gameObject, typeof(RectTransform));
		CreateUIObject("imgDir", gameObject3, typeof(LImage));
		LJoystick component = gameObject.GetComponent<LJoystick>();
		component.handle = gameObject2.GetComponent<RectTransform>();
		component.background = gameObject.GetComponent<RectTransform>();
		component.dir = gameObject3.GetComponent<RectTransform>();
		component.dir.sizeDelta = Vector2.zero;
		return gameObject;
	}

	public static GameObject CreateScrollbar(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("Scrollbar", s_ThinElementSize, typeof(LImage), typeof(LScrollbar));
		GameObject gameObject2 = CreateUIObject("Sliding Area", gameObject, typeof(RectTransform));
		GameObject gameObject3 = CreateUIObject("Handle", gameObject2, typeof(LImage));
		LImage component = gameObject.GetComponent<LImage>();
		component.sprite = resources.background;
		component.type = Image.Type.Sliced;
		component.color = s_DefaultSelectableColor;
		LImage component2 = gameObject3.GetComponent<LImage>();
		component2.sprite = resources.standard;
		component2.type = Image.Type.Sliced;
		component2.color = s_DefaultSelectableColor;
		RectTransform component3 = gameObject2.GetComponent<RectTransform>();
		component3.sizeDelta = new Vector2(-20f, -20f);
		component3.anchorMin = Vector2.zero;
		component3.anchorMax = Vector2.one;
		RectTransform component4 = gameObject3.GetComponent<RectTransform>();
		component4.sizeDelta = new Vector2(20f, 20f);
		LScrollbar component5 = gameObject.GetComponent<LScrollbar>();
		component5.handleRect = component4;
		component5.targetGraphic = component2;
		SetDefaultColorTransitionValues(component5);
		return gameObject;
	}

	public static GameObject CreateToggle(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("Toggle", s_ThinElementSize, typeof(LToggle));
		GameObject gameObject2 = CreateUIObject("Background", gameObject, typeof(LImage));
		GameObject gameObject3 = CreateUIObject("Checkmark", gameObject2, typeof(LImage));
		GameObject gameObject4 = CreateUIObject("Label", gameObject, typeof(LText));
		LToggle component = gameObject.GetComponent<LToggle>();
		component.transition = Selectable.Transition.None;
		component.isOn = true;
		LImage component2 = gameObject2.GetComponent<LImage>();
		component2.sprite = resources.standard;
		component2.type = Image.Type.Sliced;
		component2.color = s_DefaultSelectableColor;
		LImage component3 = gameObject3.GetComponent<LImage>();
		component3.sprite = resources.checkmark;
		LText component4 = gameObject4.GetComponent<LText>();
		component4.text = "Toggle";
		SetDefaultTextValues(component4);
		component.graphic = component3.gameObject;
		component.targetGraphic = component2;
		SetDefaultColorTransitionValues(component);
		RectTransform component5 = gameObject2.GetComponent<RectTransform>();
		component5.anchorMin = new Vector2(0f, 1f);
		component5.anchorMax = new Vector2(0f, 1f);
		component5.anchoredPosition = new Vector2(10f, -10f);
		component5.sizeDelta = new Vector2(20f, 20f);
		RectTransform component6 = gameObject3.GetComponent<RectTransform>();
		component6.anchorMin = new Vector2(0.5f, 0.5f);
		component6.anchorMax = new Vector2(0.5f, 0.5f);
		component6.anchoredPosition = Vector2.zero;
		component6.sizeDelta = new Vector2(20f, 20f);
		RectTransform component7 = gameObject4.GetComponent<RectTransform>();
		component7.anchorMin = new Vector2(0f, 0f);
		component7.anchorMax = new Vector2(1f, 1f);
		component7.offsetMin = new Vector2(23f, 1f);
		component7.offsetMax = new Vector2(-5f, -2f);
		return gameObject;
	}

	public static GameObject CreateInputField(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("LInputField", s_ThickElementSize, typeof(LImage), typeof(LInputField));
		GameObject gameObject2 = CreateUIObject("Placeholder", gameObject, typeof(LText));
		GameObject gameObject3 = CreateUIObject("Text", gameObject, typeof(LText));
		LImage component = gameObject.GetComponent<LImage>();
		component.sprite = resources.inputField;
		component.type = Image.Type.Sliced;
		component.color = s_DefaultSelectableColor;
		InputField component2 = gameObject.GetComponent<LInputField>();
		SetDefaultColorTransitionValues(component2);
		LText component3 = gameObject3.GetComponent<LText>();
		component3.text = "";
		component3.supportRichText = false;
		SetDefaultTextValues(component3);
		LText component4 = gameObject2.GetComponent<LText>();
		component4.text = "Enter text...";
		component4.fontStyle = FontStyle.Italic;
		Color color = component3.color;
		color.a *= 0.5f;
		component4.color = color;
		RectTransform component5 = gameObject3.GetComponent<RectTransform>();
		component5.anchorMin = Vector2.zero;
		component5.anchorMax = Vector2.one;
		component5.sizeDelta = Vector2.zero;
		component5.offsetMin = new Vector2(10f, 6f);
		component5.offsetMax = new Vector2(-10f, -7f);
		RectTransform component6 = gameObject2.GetComponent<RectTransform>();
		component6.anchorMin = Vector2.zero;
		component6.anchorMax = Vector2.one;
		component6.sizeDelta = Vector2.zero;
		component6.offsetMin = new Vector2(10f, 6f);
		component6.offsetMax = new Vector2(-10f, -7f);
		component2.textComponent = component3;
		component2.placeholder = component4;
		return gameObject;
	}

	public static GameObject CreateDropdown(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("Dropdown", s_ThickElementSize, typeof(LImage), typeof(LDropDown));
		GameObject gameObject2 = CreateUIObject("Label", gameObject, typeof(LText));
		GameObject gameObject3 = CreateUIObject("Arrow", gameObject, typeof(LImage));
		GameObject gameObject4 = CreateUIObject("Template", gameObject, typeof(LImage), typeof(ScrollRect));
		GameObject gameObject5 = CreateUIObject("Viewport", gameObject4, typeof(LImage), typeof(Mask));
		GameObject gameObject6 = CreateUIObject("Content", gameObject5, typeof(RectTransform));
		GameObject gameObject7 = CreateUIObject("Item", gameObject6, typeof(Toggle));
		GameObject gameObject8 = CreateUIObject("Item Background", gameObject7, typeof(LImage));
		GameObject gameObject9 = CreateUIObject("Item Checkmark", gameObject7, typeof(LImage));
		GameObject gameObject10 = CreateUIObject("Item Label", gameObject7, typeof(LText));
		GameObject gameObject11 = CreateScrollbar(resources);
		gameObject11.name = "Scrollbar";
		SetParentAndAlign(gameObject11, gameObject4);
		Scrollbar component = gameObject11.GetComponent<Scrollbar>();
		component.SetDirection(Scrollbar.Direction.BottomToTop, includeRectLayouts: true);
		RectTransform component2 = gameObject11.GetComponent<RectTransform>();
		component2.anchorMin = Vector2.right;
		component2.anchorMax = Vector2.one;
		component2.pivot = Vector2.one;
		component2.sizeDelta = new Vector2(component2.sizeDelta.x, 0f);
		LText component3 = gameObject10.GetComponent<LText>();
		SetDefaultTextValues(component3);
		component3.alignment = TextAnchor.MiddleLeft;
		LImage component4 = gameObject8.GetComponent<LImage>();
		component4.color = new Color32(245, 245, 245, byte.MaxValue);
		LImage component5 = gameObject9.GetComponent<LImage>();
		component5.sprite = resources.checkmark;
		Toggle component6 = gameObject7.GetComponent<Toggle>();
		component6.targetGraphic = component4;
		component6.graphic = component5;
		component6.isOn = true;
		LImage component7 = gameObject4.GetComponent<LImage>();
		component7.sprite = resources.standard;
		component7.type = Image.Type.Sliced;
		ScrollRect component8 = gameObject4.GetComponent<ScrollRect>();
		component8.content = gameObject6.GetComponent<RectTransform>();
		component8.viewport = gameObject5.GetComponent<RectTransform>();
		component8.horizontal = false;
		component8.movementType = ScrollRect.MovementType.Clamped;
		component8.verticalScrollbar = component;
		component8.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
		component8.verticalScrollbarSpacing = -3f;
		gameObject5.GetComponent<Mask>().showMaskGraphic = false;
		LImage component9 = gameObject5.GetComponent<LImage>();
		component9.sprite = resources.mask;
		component9.type = Image.Type.Sliced;
		LText component10 = gameObject2.GetComponent<LText>();
		SetDefaultTextValues(component10);
		component10.alignment = TextAnchor.MiddleLeft;
		gameObject3.GetComponent<LImage>().sprite = resources.dropdown;
		LImage component11 = gameObject.GetComponent<LImage>();
		component11.sprite = resources.standard;
		component11.color = s_DefaultSelectableColor;
		component11.type = Image.Type.Sliced;
		LDropDown component12 = gameObject.GetComponent<LDropDown>();
		component12.targetGraphic = component11;
		SetDefaultColorTransitionValues(component12);
		component12.template = gameObject4.GetComponent<RectTransform>();
		component12.captionText = component10;
		component12.itemText = component3;
		component3.text = "Option A";
		component12.options.Add(new Dropdown.OptionData
		{
			text = "Option A"
		});
		component12.options.Add(new Dropdown.OptionData
		{
			text = "Option B"
		});
		component12.options.Add(new Dropdown.OptionData
		{
			text = "Option C"
		});
		component12.RefreshShownValue();
		gameObject7.AddComponent<UIBinding>();
		RectTransform component13 = gameObject2.GetComponent<RectTransform>();
		component13.anchorMin = Vector2.zero;
		component13.anchorMax = Vector2.one;
		component13.offsetMin = new Vector2(10f, 6f);
		component13.offsetMax = new Vector2(-25f, -7f);
		RectTransform component14 = gameObject3.GetComponent<RectTransform>();
		component14.anchorMin = new Vector2(1f, 0.5f);
		component14.anchorMax = new Vector2(1f, 0.5f);
		component14.sizeDelta = new Vector2(20f, 20f);
		component14.anchoredPosition = new Vector2(-15f, 0f);
		RectTransform component15 = gameObject4.GetComponent<RectTransform>();
		component15.anchorMin = new Vector2(0f, 0f);
		component15.anchorMax = new Vector2(1f, 0f);
		component15.pivot = new Vector2(0.5f, 1f);
		component15.anchoredPosition = new Vector2(0f, 2f);
		component15.sizeDelta = new Vector2(0f, 150f);
		RectTransform component16 = gameObject5.GetComponent<RectTransform>();
		component16.anchorMin = new Vector2(0f, 0f);
		component16.anchorMax = new Vector2(1f, 1f);
		component16.sizeDelta = new Vector2(-18f, 0f);
		component16.pivot = new Vector2(0f, 1f);
		RectTransform component17 = gameObject6.GetComponent<RectTransform>();
		component17.anchorMin = new Vector2(0f, 1f);
		component17.anchorMax = new Vector2(1f, 1f);
		component17.pivot = new Vector2(0.5f, 1f);
		component17.anchoredPosition = new Vector2(0f, 0f);
		component17.sizeDelta = new Vector2(0f, 28f);
		RectTransform component18 = gameObject7.GetComponent<RectTransform>();
		component18.anchorMin = new Vector2(0f, 0.5f);
		component18.anchorMax = new Vector2(1f, 0.5f);
		component18.sizeDelta = new Vector2(0f, 20f);
		RectTransform component19 = gameObject8.GetComponent<RectTransform>();
		component19.anchorMin = Vector2.zero;
		component19.anchorMax = Vector2.one;
		component19.sizeDelta = Vector2.zero;
		RectTransform component20 = gameObject9.GetComponent<RectTransform>();
		component20.anchorMin = new Vector2(0f, 0.5f);
		component20.anchorMax = new Vector2(0f, 0.5f);
		component20.sizeDelta = new Vector2(20f, 20f);
		component20.anchoredPosition = new Vector2(10f, 0f);
		RectTransform component21 = gameObject10.GetComponent<RectTransform>();
		component21.anchorMin = Vector2.zero;
		component21.anchorMax = Vector2.one;
		component21.offsetMin = new Vector2(20f, 1f);
		component21.offsetMax = new Vector2(-10f, -2f);
		gameObject4.SetActive(value: false);
		return gameObject;
	}

	public static GameObject CreateScrollView(Resources resources)
	{
		GameObject gameObject = CreateUIElementRoot("Scroll View", new Vector2(200f, 200f), typeof(LImage), typeof(LScrollView));
		GameObject gameObject2 = CreateUIObject("Viewport", gameObject, typeof(LImage), typeof(Mask));
		GameObject gameObject3 = CreateUIObject("Content", gameObject2, typeof(RectTransform), typeof(ContentSizeFitter));
		GameObject gameObject4 = CreateScrollbar(resources);
		gameObject4.name = "Scrollbar Horizontal";
		SetParentAndAlign(gameObject4, gameObject);
		RectTransform component = gameObject4.GetComponent<RectTransform>();
		component.anchorMin = Vector2.zero;
		component.anchorMax = Vector2.right;
		component.pivot = Vector2.zero;
		component.sizeDelta = new Vector2(0f, component.sizeDelta.y);
		GameObject gameObject5 = CreateScrollbar(resources);
		gameObject5.name = "Scrollbar Vertical";
		SetParentAndAlign(gameObject5, gameObject);
		gameObject5.GetComponent<Scrollbar>().SetDirection(Scrollbar.Direction.BottomToTop, includeRectLayouts: true);
		RectTransform component2 = gameObject5.GetComponent<RectTransform>();
		component2.anchorMin = Vector2.right;
		component2.anchorMax = Vector2.one;
		component2.pivot = Vector2.one;
		component2.sizeDelta = new Vector2(component2.sizeDelta.x, 0f);
		RectTransform component3 = gameObject2.GetComponent<RectTransform>();
		component3.anchorMin = Vector2.zero;
		component3.anchorMax = Vector2.one;
		component3.sizeDelta = Vector2.zero;
		component3.pivot = Vector2.up;
		RectTransform component4 = gameObject3.GetComponent<RectTransform>();
		component4.anchorMin = Vector2.up;
		component4.anchorMax = Vector2.one;
		component4.sizeDelta = new Vector2(0f, 300f);
		component4.pivot = Vector2.up;
		LScrollView component5 = gameObject.GetComponent<LScrollView>();
		component5.content = component4;
		component5.viewport = component3;
		component5.horizontalScrollbar = gameObject4.GetComponent<Scrollbar>();
		component5.verticalScrollbar = gameObject5.GetComponent<Scrollbar>();
		component5.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
		component5.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
		component5.horizontalScrollbarSpacing = -3f;
		component5.verticalScrollbarSpacing = -3f;
		LImage component6 = gameObject.GetComponent<LImage>();
		component6.sprite = resources.background;
		component6.type = Image.Type.Sliced;
		component6.color = s_PanelColor;
		gameObject2.GetComponent<Mask>().showMaskGraphic = false;
		LImage component7 = gameObject2.GetComponent<LImage>();
		component7.sprite = resources.mask;
		component7.type = Image.Type.Sliced;
		return gameObject;
	}
}
