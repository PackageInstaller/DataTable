using System.Collections.Generic;
using Assets.Scripts.Gameplay.UI.Navigation;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LSelectableAssistant : MonoBehaviour
{
	private static bool s_Enabled;

	[Header("Refresh Selected")]
	public bool refreshSelectedEnabled;

	public float refreshSelectedInterval = 2f;

	public Transform refreshSelectedFindingRoot;

	[Header("Selected Indicator")]
	public bool selectedIndicatorEnabled;

	public GameObject selectedIndicator;

	public bool attachToTargetEnabled = true;

	public GameObject selectedRectImg;

	public GameObject selectedArrowImg;

	public GameObject selectedCornerImg_Big;

	public GameObject selectedLeftArrowImg;

	private GameObject lastSelectedBt;

	private RectTransform m_LastIndicatorTarget;

	private readonly List<MaskableGraphic> m_IndicatorGraphics = new List<MaskableGraphic>();

	private bool m_IndicatorClippingDirty = true;

	private Canvas targetCanvas;

	private float padding = 35f;

	private DestroyNotifier m_CurrentParentNotifier;

	private double lastParentChangeTime;

	private bool parentChanged;

	private float updateTimeAfterParentChenged = 1f;

	private static List<Selectable> s_FoundSelectables = new List<Selectable>();

	public static LSelectableAssistant Instance { get; private set; }

	public static bool Enabled
	{
		get
		{
			return s_Enabled;
		}
		set
		{
			if (s_Enabled != value)
			{
				s_Enabled = value;
				if ((bool)Instance)
				{
					Instance.Initialize();
				}
			}
		}
	}

	private void Awake()
	{
		Instance = this;
		Initialize();
	}

	private void Update()
	{
		if (Enabled)
		{
			UpdateSelectedIndicator();
		}
	}

	private void Initialize()
	{
		if ((bool)selectedIndicator)
		{
			selectedIndicator.SetActive(value: false);
		}
		transform.localScale = new Vector3(1f, 1f, 1f);
		GetComponentInParent<Canvas>();
		gameObject.layer = LayerMask.NameToLayer("UI_TopLayer");
	}

	private void UpdateSelectedIndicator()
	{
		if ((bool)selectedIndicator)
		{
			bool flag = UpdateSelectedIndicatorPosition();
			if ((bool)selectedIndicator && selectedIndicator.activeSelf != flag)
			{
				selectedIndicator.SetActive(flag);
				m_IndicatorClippingDirty = true;
			}
			if (flag && m_IndicatorClippingDirty)
			{
				RefreshIndicatorClipping();
			}
		}
	}

	private void RefreshIndicatorClipping()
	{
		selectedIndicator.GetComponentsInChildren(includeInactive: true, m_IndicatorGraphics);
		foreach (MaskableGraphic indicatorGraphic in m_IndicatorGraphics)
		{
			indicatorGraphic.RecalculateClipping();
			if ((indicatorGraphic.maskable ? MaskUtilities.GetRectMaskForClippable(indicatorGraphic) : null) == null)
			{
				indicatorGraphic.SetClipRect(Rect.zero, validRect: false);
			}
		}
		m_IndicatorClippingDirty = false;
	}

	private bool UpdateSelectedIndicatorPosition()
	{
		EventSystem current = EventSystem.current;
		if (current == null)
		{
			return false;
		}
		if (!InputManager.IsEnableGamePad)
		{
			return false;
		}
		GameObject currentSelectedGameObject = current.currentSelectedGameObject;
		if (!currentSelectedGameObject)
		{
			return false;
		}
		LSelectable componentNoAlloc = currentSelectedGameObject.GetComponentNoAlloc<LSelectable>();
		if (componentNoAlloc == null)
		{
			return false;
		}
		if (!componentNoAlloc.IsActive())
		{
			return false;
		}
		if (!componentNoAlloc.gameObject.activeInHierarchy)
		{
			return false;
		}
		UINavigationIndicatorAdjustment componentNoAlloc2 = currentSelectedGameObject.GetComponentNoAlloc<UINavigationIndicatorAdjustment>();
		bool flag = componentNoAlloc2 != null && componentNoAlloc2.isActiveAndEnabled && componentNoAlloc2.indicatorTarget != null;
		RectTransform rectTransform = (flag ? componentNoAlloc2.indicatorTarget : (currentSelectedGameObject.transform as RectTransform));
		if (!rectTransform)
		{
			return false;
		}
		if (!rectTransform.gameObject.activeInHierarchy)
		{
			return false;
		}
		RectTransform rectTransform2 = selectedIndicator.transform as RectTransform;
		if (!rectTransform2)
		{
			return false;
		}
		if (lastSelectedBt != currentSelectedGameObject || m_LastIndicatorTarget != rectTransform || (attachToTargetEnabled && rectTransform2.parent != rectTransform))
		{
			targetCanvas = rectTransform.GetComponentInParent<Canvas>();
			if (targetCanvas == null)
			{
				return false;
			}
			lastSelectedBt = currentSelectedGameObject;
			m_LastIndicatorTarget = rectTransform;
			m_IndicatorClippingDirty = true;
			lastParentChangeTime = InputState.currentTime;
			parentChanged = true;
			if (attachToTargetEnabled)
			{
				if (targetCanvas == null)
				{
					return false;
				}
				Transform transform = rectTransform;
				if (selectedIndicator.transform.parent != transform)
				{
					selectedIndicator.transform.SetParent(transform, worldPositionStays: false);
					SetupParentDestroyNotifier(transform);
					selectedIndicator.transform.SetSiblingIndex(32767);
				}
				Vector2 vector = targetCanvas.rootCanvas.transform.lossyScale;
				Vector2 vector2 = rectTransform.lossyScale / vector;
				if (attachToTargetEnabled)
				{
					vector2 = Vector3.one;
				}
				rectTransform2.pivot = rectTransform.pivot;
				if (componentNoAlloc.IndicatorScale.x == 0f && componentNoAlloc.IndicatorScale.y == 0f)
				{
					componentNoAlloc.SetIndicatorScale(Vector3.one);
				}
				rectTransform2.sizeDelta = new Vector2(rectTransform.rect.width * vector2.x * componentNoAlloc.IndicatorScale.x + padding * 2f, rectTransform.rect.height * vector2.y * componentNoAlloc.IndicatorScale.y + padding * 2f);
				Vector3 vector3 = padding * 2f * (rectTransform2.pivot - new Vector2(0.5f, 0.5f)).ToVector3();
				rectTransform2.position = rectTransform.position;
				rectTransform2.anchoredPosition3D = rectTransform2.anchoredPosition3D + (componentNoAlloc ? componentNoAlloc.IndicatorOffset : Vector3.zero) + vector3;
				rectTransform2.localEulerAngles = (componentNoAlloc ? componentNoAlloc.IndicatorRotator : Vector3.zero);
			}
			if ((bool)componentNoAlloc)
			{
				switch (componentNoAlloc.IndicatorType)
				{
				case ESelectableIndicatorType.None:
					selectedRectImg.SetActive(value: false);
					selectedArrowImg.SetActive(value: false);
					selectedCornerImg_Big.SetActive(value: false);
					selectedLeftArrowImg.SetActive(value: false);
					break;
				case ESelectableIndicatorType.Arrow:
					selectedRectImg.SetActive(value: false);
					selectedArrowImg.SetActive(value: true);
					selectedCornerImg_Big.SetActive(value: false);
					selectedLeftArrowImg.SetActive(value: false);
					selectedArrowImg.transform.localScale = componentNoAlloc.IndicatorScale;
					break;
				case ESelectableIndicatorType.Rect:
					selectedRectImg.SetActive(value: true);
					selectedArrowImg.SetActive(value: false);
					selectedCornerImg_Big.SetActive(value: false);
					selectedLeftArrowImg.SetActive(value: false);
					break;
				case ESelectableIndicatorType.BigCorner:
					selectedRectImg.SetActive(value: false);
					selectedArrowImg.SetActive(value: false);
					selectedCornerImg_Big.SetActive(value: true);
					selectedLeftArrowImg.SetActive(value: false);
					break;
				case ESelectableIndicatorType.LeftArrow:
					selectedRectImg.SetActive(value: false);
					selectedArrowImg.SetActive(value: false);
					selectedCornerImg_Big.SetActive(value: false);
					selectedLeftArrowImg.SetActive(value: true);
					selectedLeftArrowImg.transform.localScale = componentNoAlloc.IndicatorScale;
					break;
				default:
					selectedRectImg.SetActive(value: false);
					selectedArrowImg.SetActive(value: false);
					selectedCornerImg_Big.SetActive(value: true);
					selectedLeftArrowImg.SetActive(value: false);
					break;
				}
			}
		}
		if (attachToTargetEnabled)
		{
			if (flag)
			{
				rectTransform2.pivot = rectTransform.pivot;
				rectTransform2.sizeDelta = new Vector2(rectTransform.rect.width * componentNoAlloc.IndicatorScale.x + padding * 2f, rectTransform.rect.height * componentNoAlloc.IndicatorScale.y + padding * 2f);
				Vector3 vector4 = padding * 2f * (rectTransform2.pivot - new Vector2(0.5f, 0.5f)).ToVector3();
				rectTransform2.position = rectTransform.position;
				rectTransform2.anchoredPosition3D += componentNoAlloc.IndicatorOffset + vector4;
			}
			else if (parentChanged)
			{
				if (InputState.currentTime - lastParentChangeTime < (double)updateTimeAfterParentChenged)
				{
					rectTransform2.sizeDelta = new Vector2(rectTransform.rect.width * componentNoAlloc.IndicatorScale.x + padding * 2f, rectTransform.rect.height * componentNoAlloc.IndicatorScale.y + padding * 2f);
				}
				else
				{
					parentChanged = false;
				}
			}
		}
		if (!attachToTargetEnabled)
		{
			Vector2 vector5 = targetCanvas.rootCanvas.transform.lossyScale;
			Vector2 vector6 = rectTransform.lossyScale / vector5;
			rectTransform2.pivot = rectTransform.pivot;
			if (componentNoAlloc.IndicatorScale.x == 0f && componentNoAlloc.IndicatorScale.y == 0f)
			{
				componentNoAlloc.SetIndicatorScale(Vector3.one);
			}
			rectTransform2.sizeDelta = new Vector2(rectTransform.rect.width * vector6.x * componentNoAlloc.IndicatorScale.x + padding * 2f, rectTransform.rect.height * vector6.y * componentNoAlloc.IndicatorScale.y + padding * 2f);
			Vector3 vector7 = padding * 2f * (rectTransform2.pivot - new Vector2(0.5f, 0.5f)).ToVector3();
			rectTransform2.position = rectTransform.position;
			rectTransform2.anchoredPosition3D = rectTransform2.anchoredPosition3D + (componentNoAlloc ? componentNoAlloc.IndicatorOffset : Vector3.zero) + vector7;
			rectTransform2.localEulerAngles = (componentNoAlloc ? componentNoAlloc.IndicatorRotator : Vector3.zero);
		}
		return true;
	}

	private void SetupParentDestroyNotifier(Transform parent)
	{
		if (!(parent == null))
		{
			if (m_CurrentParentNotifier != null)
			{
				m_CurrentParentNotifier.OnDestroyed -= OnParentDestroying;
			}
			m_CurrentParentNotifier = parent.GetComponent<DestroyNotifier>();
			if (m_CurrentParentNotifier == null)
			{
				m_CurrentParentNotifier = parent.gameObject.AddComponent<DestroyNotifier>();
			}
			m_CurrentParentNotifier.OnDestroyed += OnParentDestroying;
		}
	}

	private void OnParentDestroying(GameObject destroyedParent)
	{
		if (selectedIndicator != null && selectedIndicator.transform.parent == destroyedParent.transform)
		{
			selectedIndicator.transform.SetParent(transform, worldPositionStays: false);
			selectedIndicator.SetActive(value: false);
			m_IndicatorClippingDirty = true;
		}
		if (m_CurrentParentNotifier != null)
		{
			m_CurrentParentNotifier.OnDestroyed -= OnParentDestroying;
			m_CurrentParentNotifier = null;
		}
	}

	private void OnDestroy()
	{
		if (m_CurrentParentNotifier != null)
		{
			m_CurrentParentNotifier.OnDestroyed -= OnParentDestroying;
		}
	}

	private static bool _IsSelectableValid(Selectable selectable)
	{
		if ((bool)selectable && selectable.enabled && selectable.IsInteractable())
		{
			return selectable.navigation.mode != Navigation.Mode.None;
		}
		return false;
	}

	[ContextMenu("RefreshSelected")]
	private void RefreshSelected()
	{
		Selectable selectable = null;
		if ((bool)refreshSelectedFindingRoot)
		{
			refreshSelectedFindingRoot.GetComponentsInChildren(includeInactive: false, s_FoundSelectables);
			foreach (Selectable s_FoundSelectable in s_FoundSelectables)
			{
				if (_IsSelectableValid(s_FoundSelectable))
				{
					selectable = s_FoundSelectable;
					break;
				}
			}
		}
		else
		{
			Selectable selectable2 = Object.FindAnyObjectByType<Selectable>();
			if (_IsSelectableValid(selectable2))
			{
				selectable = selectable2;
			}
		}
		if ((bool)selectable)
		{
			EventSystem.current.SetSelectedGameObject(selectable.gameObject);
		}
	}

	public void TryRefreshSelected()
	{
		EventSystem current = EventSystem.current;
		if (current == null)
		{
			return;
		}
		GameObject currentSelectedGameObject = current.currentSelectedGameObject;
		Selectable selectable = null;
		if ((bool)currentSelectedGameObject && currentSelectedGameObject.activeInHierarchy)
		{
			Selectable componentNoAlloc = currentSelectedGameObject.GetComponentNoAlloc<Selectable>();
			if ((bool)componentNoAlloc && componentNoAlloc.enabled && componentNoAlloc.IsInteractable())
			{
				selectable = componentNoAlloc;
			}
		}
		if (selectable == null)
		{
			RefreshSelected();
		}
	}

	public void SetRefreshSelectedEnabled(bool v)
	{
		if (v)
		{
			refreshSelectedEnabled = true;
			return;
		}
		refreshSelectedEnabled = false;
		if (EventSystem.current != null)
		{
			EventSystem.current.SetSelectedGameObject(null);
		}
	}

	public Vector2 GetIndicatorSizeDelta()
	{
		if (selectedIndicator == null)
		{
			return default;
		}
		if (selectedIndicator.transform is RectTransform rectTransform)
		{
			return rectTransform.sizeDelta;
		}
		return default;
	}
}
