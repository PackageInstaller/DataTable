using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CSnap.Client;

[AddComponentMenu("UI/UIDropDown", 61)]
[RequireComponent(typeof(UIButton))]
public class UIDropDown : UIComponentBase
{
	[Serializable]
	public class OptionData
	{
		[SerializeField]
		private string m_Text;

		[SerializeField]
		private Sprite m_Image;

		[SerializeField]
		private Color32 m_Color;

		public string text
		{
			get
			{
				return m_Text;
			}
			set
			{
				m_Text = value;
			}
		}

		public Sprite image
		{
			get
			{
				return m_Image;
			}
			set
			{
				m_Image = value;
			}
		}

		public Color32 color
		{
			get
			{
				return m_Color;
			}
			set
			{
				m_Color = value;
			}
		}

		public OptionData()
		{
		}

		public OptionData(string text)
		{
			this.text = text;
		}

		public OptionData(Sprite image)
		{
			this.image = image;
		}

		public OptionData(string text, Sprite image)
		{
			this.text = text;
			this.image = image;
		}

		public OptionData(string text, Sprite image, Color32 color)
		{
			this.text = text;
			this.image = image;
			this.color = color;
		}
	}

	[Serializable]
	public class OptionDataList
	{
		[SerializeField]
		private List<OptionData> m_Options;

		public List<OptionData> options
		{
			get
			{
				return m_Options;
			}
			set
			{
				m_Options = value;
			}
		}

		public OptionDataList()
		{
			options = new List<OptionData>();
		}
	}

	[Serializable]
	public class DropdownEvent : UnityEvent<int>
	{
	}

	[Serializable]
	public class DropListEvent : UnityEvent<bool>
	{
	}

	[SerializeField]
	private UIButton m_btnDrop;

	[SerializeField]
	private GameObject arrow_Show;

	[SerializeField]
	private GameObject arrow_Hide;

	[SerializeField]
	private TMP_Text m_CaptionText;

	[SerializeField]
	private Image m_CaptionImage;

	[SerializeField]
	private Graphic m_Placeholder;

	[Tooltip("template最大高度")]
	public float maxHeight;

	[SerializeField]
	private RectTransform m_Template;

	[Space]
	[SerializeField]
	private TMP_Text m_ItemText;

	[SerializeField]
	private Image m_ItemImage;

	[Space]
	[SerializeField]
	private int m_Value;

	[Space]
	[SerializeField]
	private OptionDataList m_Options = new OptionDataList();

	[SerializeField]
	private float m_AlphaFadeSpeed = 0.15f;

	private GameObject m_Dropdown;

	private GameObject m_Blocker;

	private List<UIDropDownItem> m_Items = new List<UIDropDownItem>();

	private Tween m_AlphaTweenRunner;

	private bool validTemplate;

	private Coroutine m_Coroutine;

	private static OptionData s_NoOptionData = new OptionData();

	[Space]
	[SerializeField]
	private DropdownEvent m_OnValueChanged = new DropdownEvent();

	private UnityEvent m_OnClick = new UnityEvent();

	[SerializeField]
	private DropListEvent m_OnDropListChanged = new DropListEvent();

	private bool isOn;

	public UIButton btnDrop
	{
		get
		{
			if (m_btnDrop == null)
			{
				m_btnDrop = GetComponent<UIButton>();
			}
			return m_btnDrop;
		}
		set
		{
			m_btnDrop = value;
		}
	}

	public TMP_Text captionText
	{
		get
		{
			return m_CaptionText;
		}
		set
		{
			m_CaptionText = value;
			RefreshShownValue();
		}
	}

	public Image captionImage
	{
		get
		{
			return m_CaptionImage;
		}
		set
		{
			m_CaptionImage = value;
			RefreshShownValue();
		}
	}

	public Graphic placeholder
	{
		get
		{
			return m_Placeholder;
		}
		set
		{
			m_Placeholder = value;
			RefreshShownValue();
		}
	}

	public RectTransform template
	{
		get
		{
			return m_Template;
		}
		set
		{
			m_Template = value;
			RefreshShownValue();
		}
	}

	public TMP_Text itemText
	{
		get
		{
			return m_ItemText;
		}
		set
		{
			m_ItemText = value;
			RefreshShownValue();
		}
	}

	public Image itemImage
	{
		get
		{
			return m_ItemImage;
		}
		set
		{
			m_ItemImage = value;
			RefreshShownValue();
		}
	}

	public List<OptionData> options
	{
		get
		{
			return m_Options.options;
		}
		set
		{
			m_Options.options = value;
			RefreshShownValue();
		}
	}

	public float alphaFadeSpeed
	{
		get
		{
			return m_AlphaFadeSpeed;
		}
		set
		{
			m_AlphaFadeSpeed = value;
		}
	}

	public int value
	{
		get
		{
			return m_Value;
		}
		set
		{
			SetValue(value);
		}
	}

	public DropdownEvent onValueChanged
	{
		get
		{
			return m_OnValueChanged;
		}
		set
		{
			m_OnValueChanged = value;
		}
	}

	public UnityEvent onClick
	{
		get
		{
			return m_OnClick;
		}
		set
		{
			m_OnClick = value;
		}
	}

	public DropListEvent onDropListChanged
	{
		get
		{
			return m_OnDropListChanged;
		}
		set
		{
			m_OnDropListChanged = value;
		}
	}

	public void SetValueWithoutNotify(int input)
	{
		SetValue(input, sendCallback: false);
	}

	private void SetValue(int value, bool sendCallback = true)
	{
		if (!Application.isPlaying || (value != m_Value && options.Count != 0))
		{
			m_Value = Mathf.Clamp(value, m_Placeholder ? (-1) : 0, options.Count - 1);
			RefreshShownValue();
			if (sendCallback)
			{
				UISystemProfilerApi.AddMarker("Dropdown.value", this);
				m_OnValueChanged.Invoke(m_Value);
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		if ((bool)m_Template)
		{
			m_Template.gameObject.SetActive(value: false);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (m_Dropdown != null)
		{
			DestroyDropdownList(m_Dropdown);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		btnDrop.onClick.RemoveAllListeners();
		btnDrop.onClick.AddListener(OnClickDropBtn);
		RefreshShownValue();
		if (arrow_Show != null && arrow_Hide != null)
		{
			UIUtils.SetActive(arrow_Show, !isOn);
			UIUtils.SetActive(arrow_Hide, isOn);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		btnDrop.onClick.RemoveListener(OnClickDropBtn);
		ImmediateDestroyDropdownList();
		if (m_Blocker != null)
		{
			DestroyBlocker(m_Blocker);
		}
		m_Blocker = null;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		onValueChanged.RemoveAllListeners();
		onDropListChanged.RemoveAllListeners();
	}

	private void OnClickDropBtn()
	{
		m_OnClick?.Invoke();
		if (isOn)
		{
			HideList();
		}
		else
		{
			ShowList();
		}
	}

	private void OnClickBlocker()
	{
		isOn = false;
		HideList();
	}

	private void ShowList()
	{
		isOn = true;
		Show_Internal();
		if (arrow_Show != null && arrow_Hide != null)
		{
			UIUtils.SetActive(arrow_Show, !isOn);
			UIUtils.SetActive(arrow_Hide, isOn);
		}
		onDropListChanged?.Invoke(isOn);
	}

	private void HideList()
	{
		isOn = false;
		Hide_Internal();
		if (arrow_Show != null && arrow_Hide != null)
		{
			UIUtils.SetActive(arrow_Show, !isOn);
			UIUtils.SetActive(arrow_Hide, isOn);
		}
		onDropListChanged?.Invoke(isOn);
	}

	protected UIDropDown()
	{
	}

	public void RefreshShownValue()
	{
		OptionData optionData = s_NoOptionData;
		if (options.Count > 0 && m_Value >= 0)
		{
			optionData = options.get_Item(Mathf.Clamp(m_Value, 0, options.Count - 1));
		}
		if ((bool)m_CaptionText)
		{
			if (optionData != null && optionData.text != null)
			{
				m_CaptionText.text = optionData.text;
			}
			else
			{
				m_CaptionText.text = "";
			}
		}
		if ((bool)m_CaptionImage)
		{
			if (optionData != null)
			{
				m_CaptionImage.sprite = optionData.image;
			}
			else
			{
				m_CaptionImage.sprite = null;
			}
			m_CaptionImage.enabled = m_CaptionImage.sprite != null;
		}
		if ((bool)m_Placeholder)
		{
			m_Placeholder.enabled = options.Count == 0 || m_Value == -1;
		}
	}

	public void AddOptions(List<OptionData> options)
	{
		this.options.AddRange(options);
		RefreshShownValue();
	}

	public void AddOptions(List<string> options)
	{
		for (int i = 0; i < options.Count; i++)
		{
			this.options.Add(new OptionData(options.get_Item(i)));
		}
		RefreshShownValue();
	}

	public void AddOptions(List<Sprite> options)
	{
		for (int i = 0; i < options.Count; i++)
		{
			this.options.Add(new OptionData(options.get_Item(i)));
		}
		RefreshShownValue();
	}

	public void ClearOptions()
	{
		options.Clear();
		m_Value = (m_Placeholder ? (-1) : 0);
		RefreshShownValue();
	}

	private void SetupTemplate()
	{
		validTemplate = false;
		if (!m_Template)
		{
			Debug.LogError("The dropdown template is not assigned. The template needs to be assigned and must have a child GameObject with a Toggle component serving as the item.", this);
			return;
		}
		GameObject gameObject = m_Template.gameObject;
		gameObject.SetActive(value: true);
		UIToggle componentInChildren = m_Template.GetComponentInChildren<UIToggle>();
		validTemplate = true;
		if (!componentInChildren || componentInChildren.transform == template)
		{
			validTemplate = false;
			Debug.LogError("The dropdown template is not valid. The template must have a child GameObject with a Toggle component serving as the item.", template);
		}
		else if (!(componentInChildren.transform.parent is RectTransform))
		{
			validTemplate = false;
			Debug.LogError("The dropdown template is not valid. The child GameObject with a Toggle component (the item) must have a RectTransform on its parent.", template);
		}
		else if (itemText != null && !itemText.transform.IsChildOf(componentInChildren.transform))
		{
			validTemplate = false;
			Debug.LogError("The dropdown template is not valid. The Item Text must be on the item GameObject or children of it.", template);
		}
		else if (itemImage != null && !itemImage.transform.IsChildOf(componentInChildren.transform))
		{
			validTemplate = false;
			Debug.LogError("The dropdown template is not valid. The Item Image must be on the item GameObject or children of it.", template);
		}
		if (!validTemplate)
		{
			gameObject.SetActive(value: false);
			return;
		}
		UIDropDownItem uIDropDownItem = componentInChildren.gameObject.GetComponent<UIDropDownItem>();
		if (uIDropDownItem == null)
		{
			uIDropDownItem = componentInChildren.gameObject.AddComponent<UIDropDownItem>();
		}
		uIDropDownItem.text = m_ItemText;
		uIDropDownItem.image = m_ItemImage;
		uIDropDownItem.toggle = componentInChildren;
		uIDropDownItem.rectTransform = (RectTransform)componentInChildren.transform;
		Canvas canvas = null;
		Transform parent = m_Template.parent;
		while (parent != null)
		{
			canvas = parent.GetComponent<Canvas>();
			if (canvas != null)
			{
				break;
			}
			parent = parent.parent;
		}
		Canvas orAddComponent = GetOrAddComponent<Canvas>(gameObject);
		orAddComponent.overrideSorting = true;
		orAddComponent.sortingLayerName = "UI";
		orAddComponent.sortingOrder = _window.SortingOrder + 10;
		if (canvas != null)
		{
			Component[] components = canvas.GetComponents<BaseRaycaster>();
			Component[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				Type type = array[i].GetType();
				if (gameObject.GetComponent(type) == null)
				{
					gameObject.AddComponent(type);
				}
			}
		}
		else
		{
			GetOrAddComponent<GraphicRaycaster>(gameObject);
		}
		GetOrAddComponent<CanvasGroup>(gameObject);
		gameObject.SetActive(value: false);
		validTemplate = true;
	}

	private static T GetOrAddComponent<T>(GameObject go) where T : Component
	{
		T val = go.GetComponent<T>();
		if (!val)
		{
			val = go.AddComponent<T>();
		}
		return val;
	}

	public void Show_Internal()
	{
		if (m_Coroutine != null)
		{
			StopCoroutine(m_Coroutine);
			ImmediateDestroyDropdownList();
		}
		if (!IsActive() || m_Dropdown != null)
		{
			return;
		}
		Canvas mainCanvas = _window.UiFrame.MainCanvas;
		if (!validTemplate)
		{
			SetupTemplate();
			if (!validTemplate)
			{
				return;
			}
		}
		m_Template.gameObject.SetActive(value: true);
		Canvas component = m_Template.GetComponent<Canvas>();
		component.sortingLayerName = "UI";
		component.sortingOrder = _window.SortingOrder + 10;
		m_Dropdown = CreateDropdownList(m_Template.gameObject);
		m_Dropdown.name = "Dropdown List";
		m_Dropdown.SetActive(value: true);
		RectTransform rectTransform = m_Dropdown.transform as RectTransform;
		rectTransform.SetParent(m_Template.transform.parent, worldPositionStays: false);
		ScrollRect component2 = null;
		float num = 0f;
		if (m_Dropdown.TryGetComponent<ScrollRect>(out component2))
		{
			RectTransform viewport = component2.viewport;
			num = viewport.offsetMin.y - viewport.offsetMax.y;
		}
		UIDropDownItem componentInChildren = m_Dropdown.GetComponentInChildren<UIDropDownItem>();
		RectTransform rectTransform2 = componentInChildren.rectTransform.parent.gameObject.transform as RectTransform;
		componentInChildren.rectTransform.gameObject.SetActive(value: true);
		Rect rect = rectTransform2.rect;
		Rect rect2 = componentInChildren.rectTransform.rect;
		Vector2 vector = rect2.min - rect.min + (Vector2)componentInChildren.rectTransform.localPosition;
		Vector2 vector2 = rect2.max - rect.max + (Vector2)componentInChildren.rectTransform.localPosition;
		Vector2 size = rect2.size;
		m_Items.Clear();
		Toggle toggle = null;
		for (int i = 0; i < options.Count; i++)
		{
			OptionData data = options.get_Item(i);
			UIDropDownItem item = AddItem(data, value == i, componentInChildren, m_Items);
			if (!(item == null))
			{
				item.toggle.isOn = value == i;
				item.toggle.onValueChanged.AddListener((bool x) =>
				{
					OnSelectItem(item.toggle);
				});
				if (item.toggle.isOn)
				{
					item.toggle.Select();
				}
				if (toggle != null)
				{
					Navigation navigation = toggle.navigation;
					Navigation navigation2 = item.toggle.navigation;
					navigation.mode = Navigation.Mode.Explicit;
					navigation2.mode = Navigation.Mode.Explicit;
					navigation.selectOnDown = item.toggle;
					navigation.selectOnRight = item.toggle;
					navigation2.selectOnLeft = toggle;
					navigation2.selectOnUp = toggle;
					toggle.navigation = navigation;
					item.toggle.navigation = navigation2;
				}
				toggle = item.toggle;
			}
		}
		Vector2 sizeDelta = rectTransform2.sizeDelta;
		float num2 = 0f;
		float num3 = 0f;
		if (rectTransform2.TryGetComponent<VerticalLayoutGroup>(out var component3))
		{
			num2 = component3.padding.top + component3.padding.bottom;
			num3 = component3.spacing;
		}
		sizeDelta.y = (size.y + num3) * (float)m_Items.Count + num2 + vector.y - vector2.y;
		rectTransform2.sizeDelta = sizeDelta;
		float num4 = ((maxHeight > 0.01f) ? maxHeight : rectTransform.rect.height);
		float num5 = num4 - rectTransform2.rect.height - num;
		if (num5 > 0f)
		{
			rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, num4 - num5);
			component2.vertical = false;
		}
		else
		{
			rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, num4);
			component2.vertical = true;
		}
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		RectTransform rectTransform3 = mainCanvas.transform as RectTransform;
		Rect rect3 = rectTransform3.rect;
		for (int num6 = 0; num6 < 2; num6++)
		{
			bool flag = false;
			for (int num7 = 0; num7 < 4; num7++)
			{
				Vector3 vector3 = rectTransform3.InverseTransformPoint(array[num7]);
				if ((vector3.get_Item(num6) < rect3.min.get_Item(num6) && !Mathf.Approximately(vector3.get_Item(num6), rect3.min.get_Item(num6))) || (vector3.get_Item(num6) > rect3.max.get_Item(num6) && !Mathf.Approximately(vector3.get_Item(num6), rect3.max.get_Item(num6))))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				RectTransformUtility.FlipLayoutOnAxis(rectTransform, num6, keepPositioning: false, recursive: false);
			}
		}
		for (int num8 = 0; num8 < m_Items.Count; num8++)
		{
			RectTransform rectTransform4 = m_Items.get_Item(num8).rectTransform;
			rectTransform4.anchorMin = new Vector2(rectTransform4.anchorMin.x, 0f);
			rectTransform4.anchorMax = new Vector2(rectTransform4.anchorMax.x, 0f);
			rectTransform4.anchoredPosition = new Vector2(rectTransform4.anchoredPosition.x, vector.y + size.y * (float)(m_Items.Count - 1 - num8) + size.y * rectTransform4.pivot.y);
			rectTransform4.sizeDelta = new Vector2(rectTransform4.sizeDelta.x, size.y);
		}
		AlphaFadeList(m_AlphaFadeSpeed, 0f, 1f);
		m_Template.gameObject.SetActive(value: false);
		componentInChildren.gameObject.SetActive(value: false);
		m_Blocker = CreateBlocker(mainCanvas);
	}

	protected virtual GameObject CreateBlocker(Canvas rootCanvas)
	{
		GameObject gameObject = new GameObject("Blocker");
		RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
		rectTransform.SetParent(rootCanvas.transform, worldPositionStays: false);
		rectTransform.anchorMin = Vector3.zero;
		rectTransform.anchorMax = Vector3.one;
		rectTransform.sizeDelta = Vector2.zero;
		Canvas canvas = gameObject.AddComponent<Canvas>();
		canvas.overrideSorting = true;
		Canvas component = m_Dropdown.GetComponent<Canvas>();
		canvas.sortingLayerID = component.sortingLayerID;
		canvas.sortingOrder = component.sortingOrder - 1;
		Canvas canvas2 = null;
		Transform parent = m_Template.parent;
		while (parent != null)
		{
			canvas2 = parent.GetComponent<Canvas>();
			if (canvas2 != null)
			{
				break;
			}
			parent = parent.parent;
		}
		if (canvas2 != null)
		{
			Component[] components = canvas2.GetComponents<BaseRaycaster>();
			Component[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				Type type = array[i].GetType();
				if (gameObject.GetComponent(type) == null)
				{
					gameObject.AddComponent(type);
				}
			}
		}
		else
		{
			GetOrAddComponent<GraphicRaycaster>(gameObject);
		}
		gameObject.AddComponent<Image>().color = Color.clear;
		gameObject.AddComponent<Button>().onClick.AddListener(OnClickBlocker);
		return gameObject;
	}

	protected virtual void DestroyBlocker(GameObject blocker)
	{
		UnityEngine.Object.Destroy(blocker);
	}

	protected virtual GameObject CreateDropdownList(GameObject template)
	{
		return UnityEngine.Object.Instantiate(template);
	}

	protected virtual void DestroyDropdownList(GameObject dropdownList)
	{
		UnityEngine.Object.Destroy(dropdownList);
	}

	protected virtual UIDropDownItem CreateItem(UIDropDownItem itemTemplate)
	{
		return UnityEngine.Object.Instantiate(itemTemplate);
	}

	protected virtual void DestroyItem(UIDropDownItem item)
	{
	}

	private UIDropDownItem AddItem(OptionData data, bool selected, UIDropDownItem itemTemplate, List<UIDropDownItem> items)
	{
		UIDropDownItem uIDropDownItem = CreateItem(itemTemplate);
		uIDropDownItem.rectTransform.SetParent(itemTemplate.rectTransform.parent, worldPositionStays: false);
		uIDropDownItem.gameObject.SetActive(value: true);
		uIDropDownItem.gameObject.name = "Item " + items.Count + ((data.text != null) ? (": " + data.text) : "");
		UIToggleEx component = uIDropDownItem.GetComponent<UIToggleEx>();
		if (component != null)
		{
			component.Open();
		}
		if (uIDropDownItem.toggle != null)
		{
			uIDropDownItem.toggle.isOn = selected;
		}
		uIDropDownItem.SetText(data.text, selected);
		if ((bool)uIDropDownItem.image)
		{
			uIDropDownItem.image.sprite = data.image;
			uIDropDownItem.image.color = data.color;
			uIDropDownItem.image.enabled = uIDropDownItem.image.sprite != null;
		}
		items.Add(uIDropDownItem);
		return uIDropDownItem;
	}

	private void AlphaFadeList(float duration, float alpha)
	{
		CanvasGroup component = m_Dropdown.GetComponent<CanvasGroup>();
		AlphaFadeList(duration, component.alpha, alpha);
	}

	private void AlphaFadeList(float duration, float start, float end)
	{
		if (!end.Equals(start))
		{
			CanvasGroup group = m_Dropdown.GetComponent<CanvasGroup>();
			group.alpha = start;
			m_AlphaTweenRunner = DOTween.To(() => group.alpha, (float newValue) =>
			{
				group.alpha = newValue;
			}, end, duration);
		}
	}

	public void Hide_Internal()
	{
		if (m_Coroutine != null)
		{
			return;
		}
		if (m_Dropdown != null)
		{
			AlphaFadeList(m_AlphaFadeSpeed, 0f);
			if (IsActive())
			{
				m_Coroutine = StartCoroutine(DelayedDestroyDropdownList(m_AlphaFadeSpeed));
			}
		}
		if (m_Blocker != null)
		{
			DestroyBlocker(m_Blocker);
		}
		m_Blocker = null;
	}

	private IEnumerator DelayedDestroyDropdownList(float delay)
	{
		yield return new WaitForSecondsRealtime(delay);
		ImmediateDestroyDropdownList();
	}

	private void ImmediateDestroyDropdownList()
	{
		for (int i = 0; i < m_Items.Count; i++)
		{
			if (m_Items.get_Item(i) != null)
			{
				DestroyItem(m_Items.get_Item(i));
			}
		}
		m_Items.Clear();
		if (m_Dropdown != null)
		{
			DestroyDropdownList(m_Dropdown);
		}
		if (m_AlphaTweenRunner != null)
		{
			m_AlphaTweenRunner.Kill();
		}
		m_Dropdown = null;
		m_Coroutine = null;
	}

	private void OnSelectItem(Toggle toggle)
	{
		if (!toggle.isOn)
		{
			toggle.isOn = true;
		}
		int num = -1;
		Transform transform = toggle.transform;
		Transform parent = transform.parent;
		int num2 = 0;
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (child.GetComponent<Toggle>() != null)
			{
				if (child == transform)
				{
					num = num2 - 1;
					break;
				}
				num2++;
			}
		}
		if (num >= 0)
		{
			HideList();
			value = num;
		}
	}
}
