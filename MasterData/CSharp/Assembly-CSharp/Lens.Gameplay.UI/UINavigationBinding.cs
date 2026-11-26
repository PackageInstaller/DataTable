using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Gameplay.UI.Navigation;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class UINavigationBinding : MonoBehaviour
{
	[Serializable]
	public class NavigationBindingConfig
	{
		public Navigation navigation = Navigation.defaultNavigation;

		public UnityEngine.Object bindObject;

		public ENavigationObjectType objectType;

		public int defaultSelectedIndex;

		public Navigation.Mode navigationMode = Navigation.Mode.Automatic;

		public bool shouldSelectDefaultOnRefresh = true;

		public bool needScroll;

		public LScrollView ScrollObject;

		public ESelectableIndicatorType indicatorType = ESelectableIndicatorType.Rect;

		public Vector3 indicatorScale = Vector3.one;

		public Vector3 indicatorOffset = Vector3.zero;

		public Vector3 indicatorRotator = Vector3.zero;

		public EAnchorType focusKeyIconAnchorType = EAnchorType.Left;

		public float focusKeyIconScale = 1f;

		public Vector3 focusKeyIconOffset = Vector3.zero;

		public string enterEventName;

		private List<Selectable> m_CachedSelectables = new List<Selectable>();

		private Dictionary<GameObject, Selectable[]> m_CachedIncrementSelectables = new Dictionary<GameObject, Selectable[]>();

		private Selectable m_CurrentSelected;

		private UnityAction m_SelectEnterAudioCallback;

		private static readonly Vector3 SCALE_ZERO = new Vector3(0f, 0f, 1f);

		public Selectable currentSelected => m_CurrentSelected;

		public List<Selectable> cachedSelectables => m_CachedSelectables;

		public NavigationArea parent { get; set; }

		public event Action OnContainerReady;

		public event Action<Selectable> OnSelectableInited;

		public void InvokeOnContainerReady()
		{
			OnContainerReady?.Invoke();
		}

		public static bool HasZeroScaleParent(Transform t)
		{
			while ((bool)t)
			{
				if (t.localScale == Vector3.zero || t.localScale == SCALE_ZERO)
				{
					return true;
				}
				t = t.parent;
			}
			return false;
		}

		public bool SelectChildInContainer(int idx, bool skipAutoSubmit = false)
		{
			if (!InputManager.IsEnableGamePad)
			{
				return false;
			}
			if (objectType != ENavigationObjectType.Container)
			{
				return false;
			}
			if (m_CachedSelectables == null || m_CachedSelectables.Count == 0)
			{
				return false;
			}
			if (navigationMode != Navigation.Mode.None)
			{
				for (int i = 0; i < m_CachedSelectables.Count; i++)
				{
					Selectable selectable = m_CachedSelectables.get_Item(i);
					if (!(selectable == null) && selectable.navigation.mode == Navigation.Mode.None && selectable is ILNavigation iLNavigation && iLNavigation.ShouldBeManaged())
					{
						Navigation navigation = selectable.navigation;
						navigation.mode = navigationMode;
						iLNavigation.SetNavigation(navigation);
					}
				}
			}
			for (int j = ((m_CachedSelectables.Count > 0 && idx >= m_CachedSelectables.Count) ? (m_CachedSelectables.Count - 1) : ((idx >= 0) ? idx : 0)); j < m_CachedSelectables.Count; j++)
			{
				Selectable selectable2 = m_CachedSelectables.get_Item(j);
				if (!(selectable2 == null) && selectable2.isActiveAndEnabled && selectable2.interactable && selectable2.navigation.mode != Navigation.Mode.None)
				{
					m_CurrentSelected = selectable2;
					SelectWithAutoSubmitControl(m_CurrentSelected, skipAutoSubmit);
					return true;
				}
			}
			return false;
		}

		internal static void SelectWithAutoSubmitControl(Selectable target, bool skipAutoSubmit)
		{
			if (skipAutoSubmit && target is LSelectable { AutoSubmitAfterNavigate: var autoSubmitAfterNavigate } lSelectable)
			{
				lSelectable.SetAutoSubmitAfterNavigate(isEnabled: false);
				target.Select();
				lSelectable.SetAutoSubmitAfterNavigate(autoSubmitAfterNavigate);
			}
			else
			{
				target.Select();
			}
		}

		public Selectable[] Init(bool shouldSubmitAfterNavigate = false)
		{
			if (objectType == ENavigationObjectType.Selectable)
			{
				if (bindObject is ILNavigation iLNavigation)
				{
					if (iLNavigation.ShouldBeManaged())
					{
						iLNavigation.SetNavigation(this.navigation);
						iLNavigation.SetAutoSubmitAfterNavigate(shouldSubmitAfterNavigate);
						LSelectable lSelectable = bindObject as LSelectable;
						if (lSelectable != null)
						{
							ESelectableIndicatorType type = indicatorType;
							Vector3 scale = indicatorScale;
							Vector3 offset = indicatorOffset;
							Vector3 vector = indicatorRotator;
							UINavigationIndicatorAdjustment component = lSelectable.GetComponent<UINavigationIndicatorAdjustment>();
							if ((bool)component && component.enabled)
							{
								if (component.isOverwritingType)
								{
									type = component.type;
								}
								if (component.isOverwritingScale)
								{
									scale = component.scale;
								}
								if (component.isOverwritingOffset)
								{
									offset = component.offset;
								}
								if (component.isOverwritingPadding)
								{
									lSelectable.SetIndicatorPadding(component.padding);
								}
							}
							lSelectable.SetIndicatorType(type);
							lSelectable.SetIndicatorScale(scale);
							lSelectable.SetIndicatorOffset(offset);
							lSelectable.SetIndicatorRotator(vector);
							BindSelectEnterAudio(lSelectable);
						}
					}
					else
					{
						iLNavigation.SetNavigation(new Navigation
						{
							mode = Navigation.Mode.None
						});
					}
					OnSelectableInited?.Invoke(bindObject as Selectable);
				}
				return null;
			}
			GameObject gameObject = bindObject as GameObject;
			if ((bool)gameObject)
			{
				ClearNavigation();
				Selectable[] componentsInChildren = gameObject.GetComponentsInChildren<Selectable>(includeInactive: true);
				_ = componentsInChildren?.LongLength;
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if (CheckIsManaged(componentsInChildren[i]) || HasZeroScaleParent(componentsInChildren[i].transform))
					{
						continue;
					}
					Navigation navigation = componentsInChildren[i].navigation;
					if (componentsInChildren[i] is ILNavigation iLNavigation2)
					{
						navigation.mode = (iLNavigation2.ShouldBeManaged() ? navigationMode : Navigation.Mode.None);
						iLNavigation2.SetNavigation(navigation);
						iLNavigation2.SetAutoSubmitAfterNavigate(shouldSubmitAfterNavigate);
						LSelectable lSelectable2 = iLNavigation2 as LSelectable;
						if (lSelectable2 != null)
						{
							ESelectableIndicatorType type2 = indicatorType;
							Vector3 scale2 = indicatorScale;
							Vector3 offset2 = indicatorOffset;
							Vector3 vector2 = indicatorRotator;
							UINavigationIndicatorAdjustment component2 = lSelectable2.GetComponent<UINavigationIndicatorAdjustment>();
							if ((bool)component2 && component2.enabled)
							{
								if (component2.isOverwritingType)
								{
									type2 = component2.type;
								}
								if (component2.isOverwritingScale)
								{
									scale2 = component2.scale;
								}
								if (component2.isOverwritingOffset)
								{
									offset2 = component2.offset;
								}
								if (component2.isOverwritingPadding)
								{
									lSelectable2.SetIndicatorPadding(component2.padding);
								}
							}
							lSelectable2.SetIndicatorType(type2);
							lSelectable2.SetIndicatorScale(scale2);
							lSelectable2.SetIndicatorOffset(offset2);
							lSelectable2.SetIndicatorRotator(vector2);
							if (iLNavigation2.ShouldBeManaged())
							{
								BindSelectEnterAudio(lSelectable2);
							}
						}
						if (iLNavigation2.ShouldBeManaged())
						{
							m_CachedSelectables.Add(componentsInChildren[i]);
							OnSelectableInited?.Invoke(componentsInChildren[i]);
						}
					}
					else
					{
						navigation.mode = Navigation.Mode.None;
						componentsInChildren[i].navigation = navigation;
					}
				}
				return componentsInChildren;
			}
			return null;
		}

		public Selectable[] Init(GameObject obj, bool shouldSubmitAfterNavigate = false)
		{
			if (objectType != ENavigationObjectType.Container)
			{
				return null;
			}
			Selectable[] componentsInChildren = obj.GetComponentsInChildren<Selectable>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (CheckIsManaged(componentsInChildren[i]) || HasZeroScaleParent(componentsInChildren[i].transform))
				{
					continue;
				}
				Navigation navigation = componentsInChildren[i].navigation;
				if (componentsInChildren[i] is ILNavigation iLNavigation)
				{
					navigation.mode = (iLNavigation.ShouldBeManaged() ? navigationMode : Navigation.Mode.None);
					iLNavigation.SetNavigation(navigation);
					iLNavigation.SetAutoSubmitAfterNavigate(shouldSubmitAfterNavigate);
					LSelectable lSelectable = iLNavigation as LSelectable;
					if (lSelectable != null)
					{
						ESelectableIndicatorType type = indicatorType;
						Vector3 scale = indicatorScale;
						Vector3 offset = indicatorOffset;
						Vector3 vector = indicatorRotator;
						UINavigationIndicatorAdjustment component = lSelectable.GetComponent<UINavigationIndicatorAdjustment>();
						if ((bool)component && component.enabled)
						{
							if (component.isOverwritingType)
							{
								type = component.type;
							}
							if (component.isOverwritingScale)
							{
								scale = component.scale;
							}
							if (component.isOverwritingOffset)
							{
								offset = component.offset;
							}
							if (component.isOverwritingPadding)
							{
								lSelectable.SetIndicatorPadding(component.padding);
							}
						}
						lSelectable.SetIndicatorType(type);
						lSelectable.SetIndicatorScale(scale);
						lSelectable.SetIndicatorOffset(offset);
						lSelectable.SetIndicatorRotator(vector);
						if (iLNavigation.ShouldBeManaged())
						{
							BindSelectEnterAudio(lSelectable);
						}
					}
					if (iLNavigation.ShouldBeManaged())
					{
						if (!m_CachedSelectables.Contains(componentsInChildren[i]))
						{
							m_CachedSelectables.Add(componentsInChildren[i]);
						}
						OnSelectableInited?.Invoke(componentsInChildren[i]);
					}
				}
				else
				{
					navigation.mode = Navigation.Mode.None;
					componentsInChildren[i].navigation = navigation;
				}
			}
			m_CachedIncrementSelectables.set_Item(obj, componentsInChildren);
			return componentsInChildren;
		}

		public void ClearNavigation()
		{
			if (objectType == ENavigationObjectType.Selectable)
			{
				UnbindSelectEnterAudio(bindObject as Selectable);
				if (bindObject is ILNavigation iLNavigation)
				{
					iLNavigation.SetNavigation(enabled: false);
				}
				return;
			}
			foreach (Selectable cachedSelectable in m_CachedSelectables)
			{
				if (!(cachedSelectable == null))
				{
					UnbindSelectEnterAudio(cachedSelectable);
					if (cachedSelectable is ILNavigation iLNavigation2)
					{
						iLNavigation2.SetNavigation(enabled: false);
						continue;
					}
					Navigation navigation = cachedSelectable.navigation;
					navigation.mode = Navigation.Mode.None;
					cachedSelectable.navigation = navigation;
				}
			}
			m_CachedSelectables.Clear();
			m_CachedIncrementSelectables.Clear();
		}

		public Selectable[] ClearNavigation(GameObject obj)
		{
			if (objectType != ENavigationObjectType.Container || obj == null)
			{
				return null;
			}
			Selectable[] array = (m_CachedIncrementSelectables.TryGetValue(obj, out var value) ? value : obj.GetComponentsInChildren<Selectable>(includeInactive: true));
			Selectable[] array2 = array;
			foreach (Selectable sel in array2)
			{
				if (sel == null || !m_CachedSelectables.Contains(sel))
				{
					continue;
				}
				UnbindSelectEnterAudio(sel);
				if (!CheckIsManaged(sel))
				{
					if (sel is ILNavigation iLNavigation)
					{
						iLNavigation.SetNavigation(enabled: false);
						iLNavigation.SetAutoSubmitAfterNavigate(isEnabled: false);
					}
					else
					{
						Navigation navigation = sel.navigation;
						navigation.mode = Navigation.Mode.None;
						sel.navigation = navigation;
					}
				}
				m_CachedSelectables.RemoveAll((Selectable item) => item == sel);
			}
			m_CachedIncrementSelectables.Remove(obj);
			return array;
		}

		public bool HasValidSelectable()
		{
			switch (objectType)
			{
			case ENavigationObjectType.Selectable:
				if (bindObject is Selectable selectable2 && selectable2 is ILNavigation iLNavigation2)
				{
					if (selectable2.isActiveAndEnabled)
					{
						return iLNavigation2.ShouldBeManaged();
					}
					return false;
				}
				break;
			case ENavigationObjectType.Container:
				if (cachedSelectables.Count <= 0)
				{
					break;
				}
				foreach (Selectable cachedSelectable in cachedSelectables)
				{
					if (cachedSelectable is ILNavigation iLNavigation && iLNavigation is Selectable { isActiveAndEnabled: not false } && iLNavigation.ShouldBeManaged())
					{
						return true;
					}
				}
				break;
			}
			return false;
		}

		private void BindSelectEnterAudio(LSelectable selectable)
		{
			if (selectable == null)
			{
				return;
			}
			UnbindSelectEnterAudio(selectable);
			if (!string.IsNullOrEmpty(enterEventName) && !(enterEventName == "(none)"))
			{
				if (m_SelectEnterAudioCallback == null)
				{
					m_SelectEnterAudioCallback = PlaySelectEnterAudio;
				}
				selectable.onSelected.AddListener(m_SelectEnterAudioCallback);
			}
		}

		private void UnbindSelectEnterAudio(Selectable selectable)
		{
			if (selectable is LSelectable lSelectable && m_SelectEnterAudioCallback != null)
			{
				lSelectable.onSelected.RemoveListener(m_SelectEnterAudioCallback);
			}
		}

		private void PlaySelectEnterAudio()
		{
			if (AppConfigManager.IsPcPlatformForUI && Application.isFocused)
			{
				LButton.playAudioProvider?.Invoke("buttonEnterAudio", enterEventName);
			}
		}

		private bool CheckIsManaged(Selectable selectable)
		{
			bool flag = false;
			UINavigationBinding componentInParent = selectable.transform.parent.GetComponentInParent<UINavigationBinding>(includeInactive: true);
			if (componentInParent != parent.parent)
			{
				flag |= componentInParent.CheckSelectableIsManaged(selectable);
			}
			return flag;
		}

		public Selectable[] InitFromCollection(LNavCollection navCollection, bool shouldSubmitAfterNavigate = false)
		{
			if (objectType != ENavigationObjectType.Container || navCollection == null)
			{
				return null;
			}
			ClearNavigation();
			LSelectable[] componentsInChildren = navCollection.GetComponentsInChildren<LSelectable>(includeInactive: true);
			if (componentsInChildren == null || componentsInChildren.Length == 0)
			{
				return componentsInChildren;
			}
			Selectable[] selArray = componentsInChildren;
			InitSelectables(selArray, shouldSubmitAfterNavigate);
			return componentsInChildren;
		}

		private void InitSelectables(Selectable[] selArray, bool shouldSubmitAfterNavigate)
		{
			for (int i = 0; i < selArray.Length; i++)
			{
				if (CheckIsManaged(selArray[i]) || HasZeroScaleParent(selArray[i].transform))
				{
					continue;
				}
				Navigation navigation = selArray[i].navigation;
				if (selArray[i] is ILNavigation iLNavigation)
				{
					navigation.mode = (iLNavigation.ShouldBeManaged() ? navigationMode : Navigation.Mode.None);
					iLNavigation.SetNavigation(navigation);
					iLNavigation.SetAutoSubmitAfterNavigate(shouldSubmitAfterNavigate);
					if (iLNavigation is LSelectable lSelectable)
					{
						ESelectableIndicatorType type = indicatorType;
						Vector3 scale = indicatorScale;
						Vector3 offset = indicatorOffset;
						Vector3 vector = indicatorRotator;
						UINavigationIndicatorAdjustment component = lSelectable.GetComponent<UINavigationIndicatorAdjustment>();
						if ((bool)component && component.enabled)
						{
							if (component.isOverwritingType)
							{
								type = component.type;
							}
							if (component.isOverwritingScale)
							{
								scale = component.scale;
							}
							if (component.isOverwritingOffset)
							{
								offset = component.offset;
							}
							if (component.isOverwritingPadding)
							{
								lSelectable.SetIndicatorPadding(component.padding);
							}
						}
						lSelectable.SetIndicatorType(type);
						lSelectable.SetIndicatorScale(scale);
						lSelectable.SetIndicatorOffset(offset);
						lSelectable.SetIndicatorRotator(vector);
						if (iLNavigation.ShouldBeManaged())
						{
							BindSelectEnterAudio(lSelectable);
						}
					}
					if (iLNavigation.ShouldBeManaged())
					{
						m_CachedSelectables.Add(selArray[i]);
						OnSelectableInited?.Invoke(selArray[i]);
					}
				}
				else
				{
					navigation.mode = Navigation.Mode.None;
					selArray[i].navigation = navigation;
				}
			}
		}
	}

	[Serializable]
	public class DropdownConfig
	{
		public GameObject dropdownContent;

		public UnityEngine.Object controlObject;

		public int controlMethod;

		public string contentAreaName;
	}

	[Serializable]
	public class NavigationArea
	{
		private struct PaddedScrollRange
		{
			public float min;

			public float max;

			public float viewMin;

			public float viewMax;
		}

		public UINavigationBinding parent;

		public string areaName;

		public int defaultSelectedIndex;

		public bool shouldSubmitAfterNavigate;

		[NonSerialized]
		public bool skipAutoSubmitOnRestoreSelected;

		public NavigationBindingConfig[] bindingConfigs;

		public AreaBindConfig[] areaBindConfigs;

		public bool shouldAutoScroll = true;

		[Tooltip("非整页吸附 LScrollRect 的走焦滚动留白，单位为 Viewport 本地坐标；全 0 保持原行为。只使用滚动轴的两侧；列表首尾须有足够布局留白，不会强行越过内容边界。")]
		public RectOffset autoScrollPadding = new RectOffset();

		public AreaSwitchConfig[] areaSwitchConfigs;

		private MoveDirection m_pendingMoveDirection = MoveDirection.None;

		private MoveDirection m_pendingContainerMoveDir = MoveDirection.None;

		private GameObject m_pendingContainerMoveFrom;

		private int m_pendingContainerMoveCellId = -1;

		private int m_pendingContainerMoveFrame = -1;

		private bool m_retryingContainerMove;

		private AxisEventData m_axisEventData;

		private int m_PendingTargetSubIndex = -1;

		private int m_oneShotSelectedIndex = -1;

		private bool m_oneShotApplied;

		public DropdownConfig[] dropdownConfigs;

		private GameObject m_CurrentSelectableObj;

		private bool m_NavigationEnabled = true;

		private bool m_alreadyDisabledSubmit;

		private bool m_isInitialized;

		private bool m_IsLListRestoreDefaultComplete;

		private readonly Dictionary<LList, Action> m_LListPendingLoadHandlers = new Dictionary<LList, Action>();

		private readonly Dictionary<LList, Action> m_LListReloadHandlers = new Dictionary<LList, Action>();

		private LScrollFold m_CurScrollFold;

		private Dictionary<LSelectable, UnityAction> m_ScrollFoldOnSelectMap = new Dictionary<LSelectable, UnityAction>();

		private Action<GameObject, int, bool> m_OnScrollFoldAdd;

		private Action<GameObject, int, bool> m_OnScrollFoldDelete;

		private HashSet<int> m_ScrollFoldInitializedList = new HashSet<int>();

		private int m_CurScrollFoldIndex;

		private bool m_IsRestoringDefault;

		private int m_PrevScrollFoldStartIndex;

		private readonly Dictionary<int, Selectable> m_CellFirstSelectable = new Dictionary<int, Selectable>();

		private const int DisplayHeadCellCount = 2;

		private const float SCROLL_SPEED = 3000f;

		private CellOnUseDelegate m_cellOnUseDelegate;

		private CellOnUnUseDelegate m_cellOnUnuseDelegate;

		private RefreshCellsFinish m_refreshCellsFinish;

		private bool m_IsRestoreDefaultComplete;

		private bool m_IsLScrollRectSelectingDefault;

		private Dictionary<LSelectable, int> m_ScrollCellMap = new Dictionary<LSelectable, int>();

		private LScrollRect m_CurScrollRect;

		private Dictionary<LSelectable, UnityAction<BaseEventData>> m_ScrollRectOnSelectMap = new Dictionary<LSelectable, UnityAction<BaseEventData>>();

		private NavigationBindingConfig m_ScrollRectConfig;

		private GameObject m_RecycledScrollFocus;

		private LTableViewCell m_RecycledScrollCell;

		private int m_RecycledScrollCellId = -1;

		private bool m_RecycledScrollFocusCleared;

		private bool m_RebindRecycledScrollCell;

		private bool m_RecycledDuringRefresh;

		private int m_LastScrollCellUseFrame = -1;

		private readonly Vector3[] m_PaddedScrollCellCorners = new Vector3[4];

		private LScrollView m_CurScrollView;

		private List<LSelectable> m_CurSelectableList = new List<LSelectable>();

		private Dictionary<LSelectable, UnityAction> m_ScrollViewOnSelectMap = new Dictionary<LSelectable, UnityAction>();

		private static readonly Vector3[] s_ScrollBoundsCorners = new Vector3[4];

		public GameObject CurrentSelectableObj
		{
			get
			{
				return m_CurrentSelectableObj;
			}
			set
			{
				m_CurrentSelectableObj = value;
			}
		}

		public bool navigationEnabled
		{
			get
			{
				return m_NavigationEnabled;
			}
			set
			{
				m_NavigationEnabled = value;
				if (m_NavigationEnabled)
				{
					Init();
				}
				else
				{
					Clear();
				}
			}
		}

		public void Init()
		{
			if (m_isInitialized)
			{
				return;
			}
			if (shouldSubmitAfterNavigate)
			{
				m_alreadyDisabledSubmit = !SingletonMono<InputManager>.Instance.VirtualMouseInput.leftButtonAction.action.enabled;
				if (!m_alreadyDisabledSubmit)
				{
					SingletonMono<InputManager>.Instance.VirtualMouseInput.leftButtonAction.action.Disable();
				}
			}
			NavigationBindingConfig[] array = bindingConfigs;
			foreach (NavigationBindingConfig navigationBindingConfig in array)
			{
				navigationBindingConfig.parent = this;
				navigationBindingConfig.OnSelectableInited -= OnBindingConfigSelectableInited;
				navigationBindingConfig.OnSelectableInited += OnBindingConfigSelectableInited;
				if (navigationBindingConfig.objectType == ENavigationObjectType.Container && navigationBindingConfig.bindObject is GameObject gameObject && gameObject != null)
				{
					if (gameObject.TryGetComponent<LList>(out var component))
					{
						HandleLListInit(component, navigationBindingConfig);
						continue;
					}
					if (gameObject.TryGetComponent<LScrollRect>(out var component2))
					{
						HandleLScrollRectInit(component2, navigationBindingConfig);
						continue;
					}
					if (gameObject.TryGetComponent<LScrollView>(out var component3))
					{
						HandleLScrollViewInit(component3, navigationBindingConfig);
						continue;
					}
					if (gameObject.TryGetComponent<LScrollFold>(out var component4))
					{
						HandleLScrollFoldInit(component4, navigationBindingConfig);
						continue;
					}
					if (gameObject.TryGetComponent<LNavCollection>(out var component5))
					{
						HandleLNavCollectionInit(component5, navigationBindingConfig);
						continue;
					}
				}
				navigationBindingConfig.Init(shouldSubmitAfterNavigate);
			}
			if (parent != null)
			{
				parent.SetFocusKeyIconActive(active: true);
			}
			m_isInitialized = true;
		}

		public void RestoreSelected(int index = -1, int targetSubIndex = -1)
		{
			if (parent != null && parent.IsGuideNavigationSelected())
			{
				return;
			}
			ClearPendingContainerMove();
			if (index < 0 && m_oneShotSelectedIndex >= 0)
			{
				int oneShotSelectedIndex = m_oneShotSelectedIndex;
				m_oneShotSelectedIndex = -1;
				m_oneShotApplied = true;
				if (bindingConfigs != null && bindingConfigs.Length == 1 && bindingConfigs[0].objectType == ENavigationObjectType.Container)
				{
					RestoreSelected(0, oneShotSelectedIndex);
				}
				else
				{
					RestoreSelected(oneShotSelectedIndex);
				}
			}
			else if (index >= 0 || !m_CurrentSelectableObj || !m_CurrentSelectableObj.activeInHierarchy || m_CurrentSelectableObj.GetComponent<Selectable>().navigation.mode == Navigation.Mode.None)
			{
				m_PendingTargetSubIndex = targetSubIndex;
				int num = ((index < 0) ? defaultSelectedIndex : index);
				for (int i = ((bindingConfigs.Length != 0 && num >= bindingConfigs.Length) ? (bindingConfigs.Length - 1) : ((num >= 0) ? num : 0)); i < bindingConfigs.Length; i++)
				{
					if (bindingConfigs[i].objectType == ENavigationObjectType.Selectable)
					{
						Selectable selectable = bindingConfigs[i].bindObject as Selectable;
						if ((bool)selectable && selectable.isActiveAndEnabled && selectable.interactable)
						{
							m_CurrentSelectableObj = selectable.gameObject;
							NavigationBindingConfig.SelectWithAutoSubmitControl(selectable, skipAutoSubmitOnRestoreSelected);
							break;
						}
						continue;
					}
					GameObject gameObject = bindingConfigs[i].bindObject as GameObject;
					if ((bool)gameObject && gameObject.activeInHierarchy)
					{
						if (gameObject.TryGetComponent<LList>(out var _))
						{
							HandleLListRestoreDefault(bindingConfigs[i]);
							break;
						}
						if (gameObject.TryGetComponent<LScrollRect>(out var _))
						{
							HandleLScrollRectRestoreDefault(bindingConfigs[i]);
							break;
						}
						if (gameObject.TryGetComponent<LScrollFold>(out var _))
						{
							HandleLScrollFoldRestoreDefault(bindingConfigs[i]);
							break;
						}
						int idx = ((m_PendingTargetSubIndex >= 0) ? m_PendingTargetSubIndex : bindingConfigs[i].defaultSelectedIndex);
						if (bindingConfigs[i].SelectChildInContainer(idx, skipAutoSubmitOnRestoreSelected))
						{
							m_CurrentSelectableObj = bindingConfigs[i].currentSelected?.gameObject;
							m_PendingTargetSubIndex = -1;
						}
						if ((bool)m_CurrentSelectableObj)
						{
							break;
						}
					}
				}
			}
			else
			{
				Selectable component4 = m_CurrentSelectableObj.GetComponent<Selectable>();
				if (component4 != null)
				{
					NavigationBindingConfig.SelectWithAutoSubmitControl(component4, skipAutoSubmitOnRestoreSelected);
				}
			}
		}

		public void SetOneShotSelectedIndex(int index)
		{
			m_oneShotSelectedIndex = ((index >= 0) ? index : (-1));
		}

		public bool TakeOneShotApplied()
		{
			if (!m_oneShotApplied)
			{
				return false;
			}
			m_oneShotApplied = false;
			return true;
		}

		public bool TryApplyOneShotSelected()
		{
			if (m_oneShotSelectedIndex < 0)
			{
				return false;
			}
			if (parent != null && parent.IsGuideNavigationSelected())
			{
				return true;
			}
			int oneShotSelectedIndex = m_oneShotSelectedIndex;
			m_oneShotSelectedIndex = -1;
			if (bindingConfigs != null && bindingConfigs.Length == 1 && bindingConfigs[0].objectType == ENavigationObjectType.Container)
			{
				RestoreSelected(0, oneShotSelectedIndex);
			}
			else
			{
				RestoreSelected(oneShotSelectedIndex);
			}
			return true;
		}

		public void Clear(bool shouldDeselect = true)
		{
			if (!m_isInitialized)
			{
				return;
			}
			if (shouldDeselect && CheckSelectedIsInArea())
			{
				if ((bool)EventSystem.current && (bool)EventSystem.current.currentSelectedGameObject)
				{
					m_CurrentSelectableObj = EventSystem.current.currentSelectedGameObject;
				}
				EventSystem.current?.SetSelectedGameObject(null);
			}
			if (shouldSubmitAfterNavigate && !m_alreadyDisabledSubmit)
			{
				SingletonMono<InputManager>.Instance.VirtualMouseInput.leftButtonAction.action.Enable();
			}
			NavigationBindingConfig[] array = bindingConfigs;
			foreach (NavigationBindingConfig navigationBindingConfig in array)
			{
				navigationBindingConfig.OnSelectableInited -= OnBindingConfigSelectableInited;
				if (navigationBindingConfig.objectType == ENavigationObjectType.Container && navigationBindingConfig.bindObject is GameObject gameObject)
				{
					if (gameObject.TryGetComponent<LList>(out var component))
					{
						HandleLListClear(component, navigationBindingConfig);
					}
					if (gameObject.TryGetComponent<LScrollRect>(out var component2))
					{
						HandleLScrollRectClear(component2, navigationBindingConfig);
					}
					if (gameObject.TryGetComponent<LScrollView>(out var component3))
					{
						HandleLScrollViewClear(component3, navigationBindingConfig);
					}
					if (gameObject.TryGetComponent<LScrollFold>(out var _))
					{
						HandleLScrollFoldClear();
					}
					if (gameObject.TryGetComponent<LNavCollection>(out var component5))
					{
						HandleLNavCollectionClear(component5, navigationBindingConfig);
					}
				}
				if (navigationBindingConfig.objectType == ENavigationObjectType.Selectable)
				{
					if (navigationBindingConfig.bindObject is Selectable selectable)
					{
						OnBindingConfigSelectableCleared(selectable);
					}
				}
				else if (navigationBindingConfig.objectType == ENavigationObjectType.Container)
				{
					foreach (Selectable cachedSelectable in navigationBindingConfig.cachedSelectables)
					{
						OnBindingConfigSelectableCleared(cachedSelectable);
					}
				}
				navigationBindingConfig.ClearNavigation();
			}
			if (parent != null)
			{
				parent.SetFocusKeyIconActive(active: false);
			}
			m_PendingTargetSubIndex = -1;
			m_isInitialized = false;
		}

		public void OnUpdate()
		{
			if (!HandleRecycledLScrollRectFocus() && !HandlePendingContainerMoveDirection())
			{
				HandlePendingMoveDirection();
			}
		}

		public void UpdateCurrentSelectable()
		{
			if (navigationEnabled && (bool)EventSystem.current && (bool)EventSystem.current.currentSelectedGameObject && !(m_CurrentSelectableObj == EventSystem.current.currentSelectedGameObject) && CheckSelectedIsInArea())
			{
				m_CurrentSelectableObj = EventSystem.current.currentSelectedGameObject;
			}
		}

		public void SelectDefault()
		{
			if ((parent != null && parent.IsGuideNavigationSelected()) || !navigationEnabled)
			{
				return;
			}
			for (int i = defaultSelectedIndex; i < bindingConfigs.Length; i++)
			{
				if (bindingConfigs[i].objectType == ENavigationObjectType.Selectable)
				{
					Selectable selectable = bindingConfigs[i].bindObject as Selectable;
					if ((bool)selectable && selectable.isActiveAndEnabled && selectable.interactable)
					{
						m_CurrentSelectableObj = selectable.gameObject;
						NavigationBindingConfig.SelectWithAutoSubmitControl(selectable, skipAutoSubmitOnRestoreSelected);
						break;
					}
					continue;
				}
				GameObject gameObject = bindingConfigs[i].bindObject as GameObject;
				if ((bool)gameObject && gameObject.activeInHierarchy)
				{
					bindingConfigs[i].Init(shouldSubmitAfterNavigate);
					if (bindingConfigs[i].SelectChildInContainer(bindingConfigs[i].defaultSelectedIndex, skipAutoSubmitOnRestoreSelected))
					{
						m_CurrentSelectableObj = bindingConfigs[i].currentSelected?.gameObject;
						break;
					}
				}
			}
		}

		public bool CheckSelectedIsInArea()
		{
			if (!EventSystem.current || !EventSystem.current.currentSelectedGameObject)
			{
				return false;
			}
			NavigationBindingConfig[] array = bindingConfigs;
			foreach (NavigationBindingConfig navigationBindingConfig in array)
			{
				if (navigationBindingConfig.objectType == ENavigationObjectType.Selectable)
				{
					Selectable selectable = navigationBindingConfig.bindObject as Selectable;
					if (selectable != null && selectable.gameObject == EventSystem.current.currentSelectedGameObject)
					{
						return true;
					}
					continue;
				}
				List<Selectable> cachedSelectables = navigationBindingConfig.cachedSelectables;
				GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
				bool flag = false;
				for (int j = 0; j < cachedSelectables.Count; j++)
				{
					Selectable selectable2 = cachedSelectables.get_Item(j);
					if (selectable2 != null && selectable2.gameObject == currentSelectedGameObject)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		public bool CheckHasAnyValidSelectable()
		{
			NavigationBindingConfig[] array = bindingConfigs;
			foreach (NavigationBindingConfig navigationBindingConfig in array)
			{
				if (m_isInitialized)
				{
					if (navigationBindingConfig.HasValidSelectable())
					{
						return true;
					}
				}
				else if (navigationBindingConfig.objectType == ENavigationObjectType.Selectable)
				{
					if (navigationBindingConfig.HasValidSelectable())
					{
						return true;
					}
				}
				else
				{
					if (navigationBindingConfig.objectType != ENavigationObjectType.Container)
					{
						continue;
					}
					GameObject gameObject = navigationBindingConfig.bindObject as GameObject;
					if (!gameObject)
					{
						continue;
					}
					LSelectable[] componentsInChildren = gameObject.GetComponentsInChildren<LSelectable>();
					foreach (LSelectable lSelectable in componentsInChildren)
					{
						ILNavigation iLNavigation = lSelectable;
						if (iLNavigation != null && lSelectable.isActiveAndEnabled && iLNavigation.ShouldBeManaged())
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		private void HandlePendingMoveDirection()
		{
			if (m_pendingMoveDirection != MoveDirection.None)
			{
				UIPageAreaStateMachine.instance.TrySwitchToNextArea(m_pendingMoveDirection);
				m_pendingMoveDirection = MoveDirection.None;
			}
		}

		private void OnBindingConfigSelectableInited(Selectable selectable)
		{
			if (selectable is LSelectable lSelectable)
			{
				lSelectable.OnFindSelectable -= HandleOnFindSelectable;
				lSelectable.OnFindSelectable += HandleOnFindSelectable;
			}
		}

		private void OnBindingConfigSelectableCleared(Selectable selectable)
		{
			if (selectable is LSelectable lSelectable)
			{
				lSelectable.OnFindSelectable -= HandleOnFindSelectable;
			}
		}

		private void HandleOnFindSelectable(MoveDirection moveDirection, Selectable sel)
		{
			if ((bool)sel || m_pendingContainerMoveDir != moveDirection)
			{
				ClearPendingContainerMove();
			}
			if ((bool)sel || !InputManager.IsEnableGamePad)
			{
				return;
			}
			if (m_retryingContainerMove)
			{
				m_pendingMoveDirection = moveDirection;
				return;
			}
			if (moveDirection == MoveDirection.Left && TryFoldScrollFoldLeft())
			{
				return;
			}
			bool num;
			if (m_CurScrollRect != null && m_CurScrollRect.snap)
			{
				if (m_CurScrollRect.direction != LScrollRect.Direction.Vertical)
				{
					if (moveDirection != MoveDirection.Left)
					{
						num = moveDirection == MoveDirection.Right;
						goto IL_0086;
					}
				}
				else if (moveDirection != MoveDirection.Up)
				{
					num = moveDirection == MoveDirection.Down;
					goto IL_0086;
				}
				goto IL_0088;
			}
			if (TryScrollForMissingSelectable(moveDirection))
			{
				return;
			}
			goto IL_009d;
			IL_0086:
			if (num)
			{
				goto IL_0088;
			}
			goto IL_009d;
			IL_009d:
			m_pendingMoveDirection = moveDirection;
			return;
			IL_0088:
			if (TryScrollLScrollRectOnFindSelectableFailed(moveDirection, 0))
			{
				return;
			}
			goto IL_009d;
		}

		private bool TryScrollForMissingSelectable(MoveDirection moveDirection)
		{
			if (m_CurScrollRect == null || !m_CurScrollRect.isActiveAndEnabled || m_CurScrollRect.disableScroll || !shouldAutoScroll || !EventSystem.current)
			{
				return false;
			}
			GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
			if (!currentSelectedGameObject || !currentSelectedGameObject.TryGetComponent<LSelectable>(out var component) || !TryGetValidScrollCell(component, out var cell))
			{
				return false;
			}
			if (m_pendingContainerMoveDir == moveDirection && m_pendingContainerMoveFrom == currentSelectedGameObject && m_pendingContainerMoveCellId == cell.id)
			{
				return true;
			}
			bool flag = m_CurScrollRect.direction == LScrollRect.Direction.Vertical;
			bool flag2 = moveDirection == (MoveDirection)(flag ? 1 : 0);
			bool flag3 = moveDirection == (MoveDirection)(flag ? 3 : 2);
			if ((!flag2 || !m_CurScrollRect.CanScrollBackward) && (!flag3 || !m_CurScrollRect.CanScrollForward))
			{
				return false;
			}
			m_pendingContainerMoveDir = moveDirection;
			m_pendingContainerMoveFrom = currentSelectedGameObject;
			m_pendingContainerMoveCellId = cell.id;
			m_pendingContainerMoveFrame = Time.frameCount;
			m_pendingMoveDirection = MoveDirection.None;
			float distanceForNewItem = m_CurScrollRect.GetDistanceForNewItem(flag3);
			m_CurScrollRect.ScrollByDistance(flag2 ? Mathf.Min(-1f, distanceForNewItem) : Mathf.Max(1f, distanceForNewItem));
			return true;
		}

		public bool CheckSelectableIsManaged(Selectable selectable)
		{
			NavigationBindingConfig[] array = bindingConfigs;
			foreach (NavigationBindingConfig navigationBindingConfig in array)
			{
				switch (navigationBindingConfig.objectType)
				{
				case ENavigationObjectType.Selectable:
					if (navigationBindingConfig.bindObject == selectable)
					{
						return true;
					}
					break;
				case ENavigationObjectType.Container:
					if (selectable.transform.IsChildOf(((GameObject)navigationBindingConfig.bindObject).transform))
					{
						return true;
					}
					break;
				}
			}
			return false;
		}

		private bool HandlePendingContainerMoveDirection()
		{
			if (m_pendingContainerMoveDir == MoveDirection.None)
			{
				return false;
			}
			EventSystem current = EventSystem.current;
			GameObject pendingContainerMoveFrom = m_pendingContainerMoveFrom;
			if (!InputManager.IsEnableGamePad || !navigationEnabled || !shouldAutoScroll || !m_CurScrollRect || !m_CurScrollRect.isActiveAndEnabled || m_CurScrollRect.disableScroll || !current || !pendingContainerMoveFrom || current.currentSelectedGameObject != pendingContainerMoveFrom || !pendingContainerMoveFrom.TryGetComponent<LSelectable>(out var component) || !TryGetValidScrollCell(component, out var cell) || cell.id != m_pendingContainerMoveCellId)
			{
				ClearPendingContainerMove();
				return false;
			}
			if (current.alreadySelecting || m_CurScrollRect.HasPendingCellUpdates || Time.frameCount <= m_pendingContainerMoveFrame || Time.frameCount <= m_LastScrollCellUseFrame || (parent != null && parent.IsGuideNavigationSelected()))
			{
				return true;
			}
			MoveDirection pendingContainerMoveDir = m_pendingContainerMoveDir;
			ClearPendingContainerMove();
			if (m_axisEventData == null)
			{
				m_axisEventData = new AxisEventData(current);
			}
			m_axisEventData.Reset();
			m_axisEventData.moveDir = pendingContainerMoveDir;
			m_retryingContainerMove = true;
			try
			{
				component.OnMove(m_axisEventData);
			}
			finally
			{
				m_retryingContainerMove = false;
			}
			return current.currentSelectedGameObject != pendingContainerMoveFrom;
		}

		private void ClearPendingContainerMove()
		{
			m_pendingContainerMoveDir = MoveDirection.None;
			m_pendingContainerMoveFrom = null;
			m_pendingContainerMoveCellId = -1;
			m_pendingContainerMoveFrame = -1;
		}

		private void HandleLListInit(LList list, NavigationBindingConfig config)
		{
			if (!list)
			{
				return;
			}
			bool useScroll = config.needScroll && config.ScrollObject != null;
			if (m_LListPendingLoadHandlers.TryGetValue(list, out var value))
			{
				LList lList = list;
				lList.onLoadCompleteHandler = (Action)System.Delegate.Remove(lList.onLoadCompleteHandler, value);
				m_LListPendingLoadHandlers.Remove(list);
			}
			if (m_LListReloadHandlers.TryGetValue(list, out var value2))
			{
				LList lList2 = list;
				lList2.onLoadCompleteHandler = (Action)System.Delegate.Remove(lList2.onLoadCompleteHandler, value2);
			}
			Action onReload = null;
			onReload = () =>
			{
				if (m_isInitialized && IsCurrentBinding())
				{
					Selectable[] selectables = config.Init(shouldSubmitAfterNavigate);
					if (IsCurrentBinding() & useScroll)
					{
						BindLScrollViewSelectables(config.ScrollObject, selectables);
					}
				}
			};
			m_LListReloadHandlers.set_Item(list, onReload);
			if (list.IsFrameLoading() || !list.isLoaded)
			{
				Action onLoadComplete = null;
				onLoadComplete = () =>
				{
					if (IsCurrentBinding() && m_LListPendingLoadHandlers.TryGetValue(list, out var value3) && !(value3 != onLoadComplete))
					{
						LList lList5 = list;
						lList5.onLoadCompleteHandler = (Action)System.Delegate.Remove(lList5.onLoadCompleteHandler, onLoadComplete);
						m_LListPendingLoadHandlers.Remove(list);
						if (m_isInitialized)
						{
							OnListReady(restoreDefault: true);
						}
					}
				};
				m_LListPendingLoadHandlers.set_Item(list, onLoadComplete);
				LList lList3 = list;
				lList3.onLoadCompleteHandler = (Action)System.Delegate.Combine(lList3.onLoadCompleteHandler, onLoadComplete);
			}
			else
			{
				OnListReady(restoreDefault: false);
			}
			if (IsCurrentBinding())
			{
				LList lList4 = list;
				lList4.onLoadCompleteHandler = (Action)System.Delegate.Combine(lList4.onLoadCompleteHandler, onReload);
			}
			bool IsCurrentBinding()
			{
				if ((bool)list && m_LListReloadHandlers.TryGetValue(list, out var value3))
				{
					return value3 == onReload;
				}
				return false;
			}
			void OnListReady(bool restoreDefault)
			{
				Selectable[] selectables = config.Init(shouldSubmitAfterNavigate);
				if (IsCurrentBinding())
				{
					if (useScroll)
					{
						BindLScrollViewSelectables(config.ScrollObject, selectables);
					}
					if (restoreDefault && !m_IsLListRestoreDefaultComplete && !m_CurrentSelectableObj)
					{
						HandleLListRestoreDefault(config);
					}
					if (IsCurrentBinding())
					{
						config.InvokeOnContainerReady();
					}
				}
			}
		}

		private void HandleLListClear(LList list, NavigationBindingConfig config)
		{
			if (list != null && m_LListPendingLoadHandlers.TryGetValue(list, out var value))
			{
				list.onLoadCompleteHandler = (Action)System.Delegate.Remove(list.onLoadCompleteHandler, value);
				m_LListPendingLoadHandlers.Remove(list);
			}
			if (config.needScroll && config.ScrollObject != null)
			{
				UnbindLScrollViewSelectables();
			}
			if (list != null && m_LListReloadHandlers.TryGetValue(list, out var value2))
			{
				list.onLoadCompleteHandler = (Action)System.Delegate.Remove(list.onLoadCompleteHandler, value2);
				m_LListReloadHandlers.Remove(list);
			}
			m_IsLListRestoreDefaultComplete = false;
			m_PendingTargetSubIndex = -1;
		}

		private void HandleLListRestoreDefault(NavigationBindingConfig config)
		{
			if (config.bindObject is GameObject gameObject && gameObject.TryGetComponent<LList>(out var component) && (bool)component)
			{
				int idx = ((m_PendingTargetSubIndex >= 0) ? m_PendingTargetSubIndex : config.defaultSelectedIndex);
				m_IsLListRestoreDefaultComplete = !component.IsFrameLoading() && config.SelectChildInContainer(idx, skipAutoSubmitOnRestoreSelected);
				if (m_IsLListRestoreDefaultComplete)
				{
					m_CurrentSelectableObj = config.currentSelected.gameObject;
					m_PendingTargetSubIndex = -1;
				}
			}
		}

		private void HandleLNavCollectionInit(LNavCollection navCollection, NavigationBindingConfig config)
		{
			config.InitFromCollection(navCollection, shouldSubmitAfterNavigate);
			config.InvokeOnContainerReady();
		}

		private void HandleLNavCollectionClear(LNavCollection navCollection, NavigationBindingConfig config)
		{
			m_PendingTargetSubIndex = -1;
		}

		private void HandleLScrollFoldInit(LScrollFold scrollFold, NavigationBindingConfig config)
		{
			m_CurScrollFold = scrollFold;
			m_OnScrollFoldAdd = (GameObject obj, int index, bool isReload) =>
			{
				if (isReload || !m_ScrollFoldInitializedList.Contains(index))
				{
					int count = config.cachedSelectables.Count;
					Selectable[] selectables2 = config.Init(obj, shouldSubmitAfterNavigate);
					if (isReload)
					{
						SortCacheSliceByLocalYDesc(config.cachedSelectables, count);
					}
					BindLScrollFoldCell(selectables2, index);
					if (m_CurScrollFold != null && m_CurScrollFold.isAnimating)
					{
						m_ScrollFoldInitializedList.Add(index);
					}
					else
					{
						if (m_CurrentSelectableObj == null || !m_CurrentSelectableObj.activeInHierarchy)
						{
							HandleLScrollFoldRestoreDefault(config);
						}
						m_ScrollFoldInitializedList.Add(index);
					}
				}
			};
			LScrollFold curScrollFold = m_CurScrollFold;
			curScrollFold.onAddHandler = (Action<GameObject, int, bool>)System.Delegate.Combine(curScrollFold.onAddHandler, m_OnScrollFoldAdd);
			m_OnScrollFoldDelete = (GameObject obj, int index, bool isReload) =>
			{
				if (m_ScrollFoldInitializedList.Contains(index))
				{
					Selectable[] array = config.ClearNavigation(obj);
					if (array != null)
					{
						UnbindLScrollFoldCell(array);
					}
					if (m_CurrentSelectableObj != null && (m_CurrentSelectableObj == obj || m_CurrentSelectableObj.transform.IsChildOf(obj.transform)))
					{
						m_CurrentSelectableObj = null;
						m_IsRestoreDefaultComplete = false;
					}
					else if (!m_IsRestoreDefaultComplete && !m_CurrentSelectableObj)
					{
						if (m_CurScrollFold != null && m_CurScrollFold.isAnimating)
						{
							return;
						}
						HandleLScrollFoldRestoreDefault(config);
					}
					m_ScrollFoldInitializedList.Remove(index);
					m_CellFirstSelectable.Remove(index);
				}
			};
			LScrollFold curScrollFold2 = m_CurScrollFold;
			curScrollFold2.onDeleteHandler = (Action<GameObject, int, bool>)System.Delegate.Combine(curScrollFold2.onDeleteHandler, m_OnScrollFoldDelete);
			if (scrollFold.tableComponent == null)
			{
				return;
			}
			foreach (KeyValuePair<int, UIModule> item in scrollFold.tableComponent)
			{
				int key = item.Key;
				if (!m_ScrollFoldInitializedList.Contains(key))
				{
					UIModule value = item.Value;
					if (value != null && value.gameObject.activeInHierarchy)
					{
						Selectable[] selectables = config.Init(value.gameObject, shouldSubmitAfterNavigate);
						BindLScrollFoldCell(selectables, key);
						m_ScrollFoldInitializedList.Add(key);
					}
				}
			}
		}

		private static void SortCacheSliceByLocalYDesc(List<Selectable> cache, int from)
		{
			if (cache == null || from < 0)
			{
				return;
			}
			int count = cache.Count;
			if (from >= count)
			{
				return;
			}
			for (int i = from; i < count; i++)
			{
				int num = i;
				float num2 = ((cache.get_Item(i) != null) ? cache.get_Item(i).transform.localPosition.y : float.NegativeInfinity);
				for (int j = i + 1; j < count; j++)
				{
					float num3 = ((cache.get_Item(j) != null) ? cache.get_Item(j).transform.localPosition.y : float.NegativeInfinity);
					if (num3 > num2)
					{
						num2 = num3;
						num = j;
					}
				}
				if (num != i)
				{
					Selectable value = cache.get_Item(i);
					cache.set_Item(i, cache.get_Item(num));
					cache.set_Item(num, value);
				}
			}
		}

		private void HandleLScrollFoldClear()
		{
			if (m_CurScrollFold == null)
			{
				return;
			}
			LScrollFold curScrollFold = m_CurScrollFold;
			curScrollFold.onAddHandler = (Action<GameObject, int, bool>)System.Delegate.Remove(curScrollFold.onAddHandler, m_OnScrollFoldAdd);
			LScrollFold curScrollFold2 = m_CurScrollFold;
			curScrollFold2.onDeleteHandler = (Action<GameObject, int, bool>)System.Delegate.Remove(curScrollFold2.onDeleteHandler, m_OnScrollFoldDelete);
			foreach (KeyValuePair<LSelectable, UnityAction> item in m_ScrollFoldOnSelectMap)
			{
				item.Key.onSelected.RemoveListener(item.Value);
			}
			m_ScrollFoldOnSelectMap.Clear();
			m_ScrollFoldInitializedList.Clear();
			m_CellFirstSelectable.Clear();
			m_CurScrollFold = null;
			m_OnScrollFoldAdd = null;
			m_OnScrollFoldDelete = null;
			m_PendingTargetSubIndex = -1;
			m_PrevScrollFoldStartIndex = 0;
			m_IsRestoreDefaultComplete = false;
			m_CurScrollFoldIndex = 0;
		}

		private Selectable SelectLastFromCache(NavigationBindingConfig config)
		{
			if (m_ScrollFoldInitializedList.Count == 0)
			{
				return null;
			}
			List<int> list = new List<int>(m_ScrollFoldInitializedList);
			list.Sort();
			int item = ((m_CurScrollFold != null) ? m_CurScrollFold.startIndex : 0);
			int num = list.BinarySearch(item);
			if (num < 0)
			{
				num = ~num;
			}
			int num2 = Mathf.Min(list.Count - num, 4);
			if (num2 <= 0)
			{
				num = 0;
				num2 = Mathf.Min(list.Count, 4);
			}
			List<int> range = list.GetRange(num, num2);
			int lastIdx = m_CurScrollFoldIndex;
			int num3 = ((m_CurScrollFold != null) ? m_CurScrollFold.startIndex : 0);
			int prevScrollFoldStartIndex = m_PrevScrollFoldStartIndex;
			m_PrevScrollFoldStartIndex = num3;
			if (num3 > prevScrollFoldStartIndex)
			{
				range.Sort((int a, int b) => a.CompareTo(b));
			}
			else if (num3 < prevScrollFoldStartIndex)
			{
				range.Sort((int a, int b) => b.CompareTo(a));
			}
			else
			{
				range.Sort((int a, int b) => Mathf.Abs(a - lastIdx).CompareTo(Mathf.Abs(b - lastIdx)));
			}
			foreach (int item2 in range)
			{
				if (m_CellFirstSelectable.TryGetValue(item2, out var value) && value != null)
				{
					bool isActiveAndEnabled = value.isActiveAndEnabled;
					bool interactable = value.interactable;
					bool flag = value.navigation.mode != Navigation.Mode.None;
					if (isActiveAndEnabled & interactable & flag)
					{
						value.Select();
						return value;
					}
				}
			}
			return null;
		}

		private void HandleLScrollFoldRestoreDefault(NavigationBindingConfig config)
		{
			m_IsRestoringDefault = true;
			Selectable selectable = null;
			try
			{
				selectable = SelectLastFromCache(config);
				m_IsRestoreDefaultComplete = selectable != null;
			}
			finally
			{
				m_IsRestoringDefault = false;
			}
			if (m_IsRestoreDefaultComplete && selectable != null)
			{
				m_CurrentSelectableObj = selectable.gameObject;
				m_PendingTargetSubIndex = -1;
			}
		}

		private void BindLScrollFoldCell(Selectable[] selectables, int cellIndex)
		{
			bool flag = cellIndex < 2;
			foreach (Selectable selectable in selectables)
			{
				LSelectable lSel = selectable as LSelectable;
				if ((object)lSel == null)
				{
					continue;
				}
				if (!m_CellFirstSelectable.ContainsKey(cellIndex) && !flag)
				{
					m_CellFirstSelectable.set_Item(cellIndex, selectable);
				}
				if (m_ScrollFoldOnSelectMap.TryGetValue(lSel, out var value))
				{
					lSel.onSelected.RemoveListener(value);
					m_ScrollFoldOnSelectMap.Remove(lSel);
				}
				if (flag)
				{
					Navigation navigation = lSel.navigation;
					navigation.mode = Navigation.Mode.None;
					lSel.navigation = navigation;
					continue;
				}
				UnityAction cb = null;
				cb = () =>
				{
					if (InputManager.IsEnableGamePad)
					{
						m_CurScrollFoldIndex = cellIndex;
						if (!m_IsRestoringDefault)
						{
							if (m_CurScrollFold == null)
							{
								lSel.onSelected.RemoveListener(cb);
							}
							else
							{
								RectTransform viewport = m_CurScrollFold.viewport;
								RectVisibleEdges visibleInViewport = (lSel.transform as RectTransform).GetVisibleInViewport(viewport);
								if (visibleInViewport != RectVisibleEdges.All && (visibleInViewport & RectVisibleEdges.Right) != RectVisibleEdges.Right && !m_CurScrollFold.isAnimating)
								{
									m_CurScrollFold.FoldLeftOnce();
								}
							}
						}
					}
				};
				lSel.onSelected.AddListener(cb);
				m_ScrollFoldOnSelectMap.set_Item(lSel, cb);
			}
		}

		private void UnbindLScrollFoldCell(Selectable[] selectables)
		{
			for (int i = 0; i < selectables.Length; i++)
			{
				if (selectables[i] is LSelectable lSelectable)
				{
					if (m_ScrollFoldOnSelectMap.TryGetValue(lSelectable, out var value))
					{
						lSelectable.onSelected.RemoveListener(value);
					}
					m_ScrollFoldOnSelectMap.Remove(lSelectable);
				}
			}
		}

		public bool TryFoldScrollFoldLeft()
		{
			if (m_CurScrollFold == null)
			{
				return false;
			}
			GameObject gameObject = ((EventSystem.current != null) ? EventSystem.current.currentSelectedGameObject : null);
			if (gameObject == null)
			{
				return false;
			}
			LSelectable component = gameObject.GetComponent<LSelectable>();
			if (component == null || !m_ScrollFoldOnSelectMap.ContainsKey(component))
			{
				return false;
			}
			if (m_CurScrollFoldIndex != m_CurScrollFold.startIndex)
			{
				return false;
			}
			if (m_CurScrollFoldIndex <= 0)
			{
				return false;
			}
			m_CurScrollFold.ScrollToIndex(m_CurScrollFoldIndex - 1, needAnim: true);
			return true;
		}

		public void ClearSelectableObj()
		{
			m_CurrentSelectableObj = null;
		}

		private void HandleLScrollRectInit(LScrollRect scrollRect, NavigationBindingConfig config)
		{
			if (m_CurScrollRect != null)
			{
				HandleLScrollRectClear(m_CurScrollRect, m_ScrollRectConfig);
			}
			m_CurScrollRect = scrollRect;
			m_ScrollRectConfig = config;
			if (!m_CurScrollRect.FirstFrameLoader.enabled || !m_CurScrollRect.IsReloadingOrRefreshing())
			{
				Selectable[] selectables = config.Init(shouldSubmitAfterNavigate);
				BindLScrollRectCell(selectables, config);
			}
			else
			{
				foreach (LTableViewCell usingCell in m_CurScrollRect.usingCells)
				{
					if (!(usingCell == null))
					{
						Selectable[] selectables2 = config.Init(usingCell.gameObject, shouldSubmitAfterNavigate);
						BindLScrollRectCell(selectables2, config, usingCell);
					}
				}
			}
			m_cellOnUseDelegate = (LTableViewCell cell, bool isStart, bool isReload) =>
			{
				m_LastScrollCellUseFrame = Time.frameCount;
				if ((bool)m_pendingContainerMoveFrom && m_pendingContainerMoveFrom.transform.IsChildOf(cell.transform))
				{
					ClearPendingContainerMove();
				}
				if (cell == m_RecycledScrollCell && (bool)m_RecycledScrollFocus && EventSystem.current?.currentSelectedGameObject == m_RecycledScrollFocus)
				{
					m_RebindRecycledScrollCell = true;
				}
				else
				{
					Selectable[] selectables3 = config.Init(cell.gameObject, shouldSubmitAfterNavigate);
					BindLScrollRectCell(selectables3, config, cell);
					if (!m_IsRestoreDefaultComplete && !m_CurrentSelectableObj && !m_RecycledScrollFocus && (bool)EventSystem.current && !EventSystem.current.alreadySelecting)
					{
						HandleLScrollRectRestoreDefault(config);
					}
				}
			};
			scrollRect.cellOnUseDelegate = (CellOnUseDelegate)System.Delegate.Combine(scrollRect.cellOnUseDelegate, m_cellOnUseDelegate);
			m_cellOnUnuseDelegate = (LTableViewCell cell) =>
			{
				UnbindLScrollRectCell(cell, config);
			};
			scrollRect.cellOnUnuseDelegate = (CellOnUnUseDelegate)System.Delegate.Combine(scrollRect.cellOnUnuseDelegate, m_cellOnUnuseDelegate);
			m_refreshCellsFinish = () =>
			{
				if (parent != null && parent.currentAreaName.Equals(areaName) && config.shouldSelectDefaultOnRefresh && !CheckSelectedIsInArea() && (!EventSystem.current || !EventSystem.current.alreadySelecting))
				{
					m_IsLScrollRectSelectingDefault = true;
					SelectDefault();
					m_IsLScrollRectSelectingDefault = false;
				}
			};
			scrollRect.refreshCellsFinish = (RefreshCellsFinish)System.Delegate.Combine(scrollRect.refreshCellsFinish, m_refreshCellsFinish);
		}

		public void InitContainerCell(GameObject cell)
		{
			if (!cell || !navigationEnabled || bindingConfigs == null)
			{
				return;
			}
			NavigationBindingConfig[] array = bindingConfigs;
			foreach (NavigationBindingConfig navigationBindingConfig in array)
			{
				if (navigationBindingConfig.objectType == ENavigationObjectType.Container && navigationBindingConfig.bindObject is GameObject gameObject && cell.transform.IsChildOf(gameObject.transform))
				{
					Selectable[] selectables = navigationBindingConfig.Init(cell, shouldSubmitAfterNavigate);
					if (navigationBindingConfig == m_ScrollRectConfig && m_CurScrollRect != null)
					{
						BindLScrollRectCell(selectables, navigationBindingConfig);
					}
					break;
				}
			}
		}

		private void HandleLScrollRectClear(LScrollRect scrollRect, NavigationBindingConfig config)
		{
			scrollRect.cellOnUseDelegate = (CellOnUseDelegate)System.Delegate.Remove(scrollRect.cellOnUseDelegate, m_cellOnUseDelegate);
			scrollRect.cellOnUnuseDelegate = (CellOnUnUseDelegate)System.Delegate.Remove(scrollRect.cellOnUnuseDelegate, m_cellOnUnuseDelegate);
			scrollRect.refreshCellsFinish = (RefreshCellsFinish)System.Delegate.Remove(scrollRect.refreshCellsFinish, m_refreshCellsFinish);
			foreach (KeyValuePair<LSelectable, UnityAction<BaseEventData>> item in m_ScrollRectOnSelectMap)
			{
				if ((bool)item.Key)
				{
					item.Key.onSelectedWithData.RemoveListener(item.Value);
				}
			}
			m_IsRestoreDefaultComplete = false;
			m_ScrollCellMap.Clear();
			m_ScrollRectOnSelectMap.Clear();
			ClearPendingContainerMove();
			m_RecycledScrollFocus = null;
			m_RecycledScrollCell = null;
			m_RecycledScrollCellId = -1;
			m_RecycledScrollFocusCleared = false;
			m_RebindRecycledScrollCell = false;
			m_RecycledDuringRefresh = false;
			m_LastScrollCellUseFrame = -1;
			m_CurScrollRect = null;
			m_ScrollRectConfig = null;
			m_PendingTargetSubIndex = -1;
		}

		private void HandleLScrollRectRestoreDefault(NavigationBindingConfig config)
		{
			int idx = ((m_PendingTargetSubIndex >= 0) ? m_PendingTargetSubIndex : config.defaultSelectedIndex);
			m_IsLScrollRectSelectingDefault = true;
			try
			{
				m_IsRestoreDefaultComplete = config.SelectChildInContainer(idx, skipAutoSubmitOnRestoreSelected);
			}
			finally
			{
				m_IsLScrollRectSelectingDefault = false;
			}
			if (m_IsRestoreDefaultComplete)
			{
				m_CurrentSelectableObj = config.currentSelected.gameObject;
				m_PendingTargetSubIndex = -1;
			}
			else
			{
				m_CurrentSelectableObj = null;
			}
		}

		internal void SelectChildSuppressAutoScroll(LSelectable sel, bool skipAutoSubmit = false)
		{
			m_IsLScrollRectSelectingDefault = true;
			try
			{
				NavigationBindingConfig.SelectWithAutoSubmitControl(sel, skipAutoSubmit);
			}
			finally
			{
				m_IsLScrollRectSelectingDefault = false;
			}
		}

		private void UnbindLScrollRectCell(LTableViewCell cell, NavigationBindingConfig config)
		{
			if (!cell)
			{
				return;
			}
			GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
			bool flag = (bool)gameObject && gameObject.TryGetComponent<LSelectable>(out var component) && m_ScrollCellMap.ContainsKey(component) && gameObject.transform.IsChildOf(cell.transform);
			Selectable[] array = config.ClearNavigation(cell.gameObject);
			if (array != null)
			{
				Selectable[] array2 = array;
				foreach (Selectable selectable in array2)
				{
					OnBindingConfigSelectableCleared(selectable);
					if (selectable is LSelectable lSelectable)
					{
						if (m_ScrollRectOnSelectMap.Remove(lSelectable, out var value))
						{
							lSelectable.onSelectedWithData.RemoveListener(value);
						}
						m_ScrollCellMap.Remove(lSelectable);
					}
				}
			}
			if (flag)
			{
				m_RecycledScrollFocus = gameObject;
				m_RecycledScrollCell = cell;
				m_RecycledScrollCellId = cell.id;
				m_RecycledScrollFocusCleared = false;
				m_RebindRecycledScrollCell = false;
				m_RecycledDuringRefresh = m_CurScrollRect.IsReloadingOrRefreshing();
			}
			if ((bool)m_CurrentSelectableObj && m_CurrentSelectableObj.transform.IsChildOf(cell.transform))
			{
				m_CurrentSelectableObj = null;
			}
			if ((bool)m_pendingContainerMoveFrom && m_pendingContainerMoveFrom.transform.IsChildOf(cell.transform))
			{
				ClearPendingContainerMove();
			}
		}

		private bool HandleRecycledLScrollRectFocus()
		{
			if (!m_RecycledScrollCell)
			{
				return false;
			}
			EventSystem current = EventSystem.current;
			if (!current || current.alreadySelecting)
			{
				return true;
			}
			if (m_RecycledDuringRefresh && (bool)m_CurScrollRect && m_CurScrollRect.HasPendingCellUpdates)
			{
				if (!m_RecycledScrollFocusCleared && current.currentSelectedGameObject == m_RecycledScrollFocus)
				{
					m_RecycledScrollFocusCleared = true;
					current.SetSelectedGameObject(null);
				}
				return true;
			}
			LTableViewCell recycledScrollCell = m_RecycledScrollCell;
			GameObject recycledScrollFocus = m_RecycledScrollFocus;
			bool flag = !m_RecycledScrollFocusCleared && current.currentSelectedGameObject == recycledScrollFocus;
			bool num = flag || (m_RecycledScrollFocusCleared && !current.currentSelectedGameObject);
			bool rebindRecycledScrollCell = m_RebindRecycledScrollCell;
			bool flag2 = !m_RecycledDuringRefresh || m_ScrollRectConfig.shouldSelectDefaultOnRefresh;
			bool flag3 = m_RecycledDuringRefresh && !m_ScrollRectConfig.shouldSelectDefaultOnRefresh && recycledScrollCell.id == m_RecycledScrollCellId;
			m_RecycledDuringRefresh = false;
			m_RecycledScrollFocus = null;
			m_RecycledScrollCell = null;
			m_RecycledScrollCellId = -1;
			m_RecycledScrollFocusCleared = false;
			m_RebindRecycledScrollCell = false;
			if (flag)
			{
				current.SetSelectedGameObject(null);
			}
			if (rebindRecycledScrollCell && (bool)m_CurScrollRect && (bool)recycledScrollCell && recycledScrollCell.id >= 0 && m_CurScrollRect.usingCells.Contains(recycledScrollCell))
			{
				BindLScrollRectCell(m_ScrollRectConfig.Init(recycledScrollCell.gameObject, shouldSubmitAfterNavigate), m_ScrollRectConfig, recycledScrollCell);
			}
			if (num && !current.currentSelectedGameObject && InputManager.IsEnableGamePad && navigationEnabled && (bool)m_CurScrollRect && !m_CurScrollRect.snap && !m_CurScrollRect.IsReloadingOrRefreshing())
			{
				if (flag3 && (bool)recycledScrollFocus && recycledScrollFocus.TryGetComponent<LSelectable>(out var component) && TryGetValidScrollCell(component, out var cell) && cell == recycledScrollCell && (parent == null || !parent.IsGuideNavigationSelected()))
				{
					SelectChildSuppressAutoScroll(component, skipAutoSubmit: true);
					UpdateCurrentSelectable();
				}
				else if (flag2)
				{
					RestoreSelected();
				}
			}
			return false;
		}

		private bool TryGetValidScrollCell(LSelectable selectable, out LTableViewCell cell)
		{
			cell = null;
			if (!m_CurScrollRect || !selectable || !selectable.isActiveAndEnabled || !selectable.IsInteractable() || selectable.navigation.mode == Navigation.Mode.None || NavigationBindingConfig.HasZeroScaleParent(selectable.transform) || !m_ScrollCellMap.TryGetValue(selectable, out var value) || value < 0)
			{
				return false;
			}
			cell = FindParentCell(selectable);
			if ((bool)cell && cell.id == value)
			{
				return m_CurScrollRect.usingCells.Contains(cell);
			}
			return false;
		}

		private bool IsCurrentScrollBinding(LSelectable selectable, int cellId, UnityAction<BaseEventData> callback)
		{
			if ((bool)selectable && InputManager.IsEnableGamePad && navigationEnabled && (parent == null || (parent.navigationEnabled && parent.currentAreaName == areaName)) && EventSystem.current?.currentSelectedGameObject == selectable.gameObject && TryGetValidScrollCell(selectable, out var cell) && cell.id == cellId && m_ScrollRectOnSelectMap.TryGetValue(selectable, out var value))
			{
				return value == callback;
			}
			return false;
		}

		private void BindLScrollRectCell(Selectable[] selectables, NavigationBindingConfig config, LTableViewCell parentCell = null)
		{
			foreach (Selectable selectable in selectables)
			{
				LSelectable lSel = selectable as LSelectable;
				if ((object)lSel == null || !config.cachedSelectables.Contains(selectable))
				{
					continue;
				}
				LTableViewCell cell = parentCell ?? FindParentCell(selectable);
				if (!cell || cell.id < 0)
				{
					continue;
				}
				int cellId = cell.id;
				bool isHorizontal = m_CurScrollRect.direction == LScrollRect.Direction.Horizontal;
				float cellSize = (isHorizontal ? cell.rectTransform.sizeDelta.x : cell.rectTransform.sizeDelta.y);
				float cellOffset = cellSize * 0.5f;
				m_ScrollCellMap.set_Item(lSel, cellId);
				if (m_ScrollRectOnSelectMap.TryGetValue(lSel, out var value))
				{
					lSel.onSelectedWithData.RemoveListener(value);
				}
				UnityAction<BaseEventData> cb = null;
				cb = (BaseEventData eventData) =>
				{
					if (IsCurrentScrollBinding(lSel, cellId, cb))
					{
						if (m_pendingContainerMoveFrom != lSel.gameObject)
						{
							ClearPendingContainerMove();
						}
						if (!m_IsLScrollRectSelectingDefault && shouldAutoScroll)
						{
							bool flag = TryGetAutoScrollPadding(out var leading, out var trailing);
							if (flag || IsDirectionMatched(eventData))
							{
								RectTransform rectTransform = lSel.transform as RectTransform;
								RectTransform viewport = m_CurScrollRect.viewport;
								Vector2 effectiveIndicatorSize = lSel.GetEffectiveIndicatorSize();
								RectVisibleEdges visibleInViewport = rectTransform.GetVisibleInViewport(viewport, effectiveIndicatorSize);
								PaddedScrollRange range = default;
								RectVisibleEdges rectVisibleEdges = (flag ? GetPaddedScrollVisibility(lSel, viewport, effectiveIndicatorSize, visibleInViewport, leading, trailing, out range) : visibleInViewport);
								if (flag)
								{
									if (rectVisibleEdges != RectVisibleEdges.All && !TryScrollBufferCell(cellId, visibleInViewport, isHorizontal, cellSize))
									{
										ScrollToPaddedVisible(lSel, cell, cellId, leading, trailing, range, cb);
									}
								}
								else if (rectVisibleEdges == RectVisibleEdges.All)
								{
									MoveDirection direction = ((eventData is AxisEventData axisEventData) ? axisEventData.moveDir : MoveDirection.None);
									HandleBoundaryScroll(cellId, direction);
								}
								else if (IsDirectionMatchVisibleCheck(eventData, rectVisibleEdges) && !TryScrollBufferCell(cellId, rectVisibleEdges, isHorizontal, cellSize))
								{
									float visualOverflow = ((isHorizontal ? effectiveIndicatorSize.x : effectiveIndicatorSize.y) - cellSize) * 0.5f;
									ScrollToVisible(cellId, rectVisibleEdges, isHorizontal, cellOffset, visualOverflow, rectTransform, viewport, cb);
								}
							}
						}
					}
				};
				lSel.onSelectedWithData.AddListener(cb);
				m_ScrollRectOnSelectMap.set_Item(lSel, cb);
			}
		}

		private bool TryGetAutoScrollPadding(out float leading, out float trailing)
		{
			leading = (trailing = 0f);
			if (autoScrollPadding == null || !m_CurScrollRect || !m_CurScrollRect.viewport || m_CurScrollRect.snap)
			{
				return false;
			}
			bool flag = m_CurScrollRect.direction == LScrollRect.Direction.Horizontal;
			leading = Mathf.Max(0, flag ? autoScrollPadding.left : autoScrollPadding.top);
			trailing = Mathf.Max(0, flag ? autoScrollPadding.right : autoScrollPadding.bottom);
			float num = leading + trailing;
			if (num <= 0f)
			{
				return false;
			}
			float num2 = Mathf.Clamp01((m_CurScrollRect.viewport.rect.size.get_Item((!flag) ? 1 : 0) - 1f) / num);
			leading *= num2;
			trailing *= num2;
			return leading + trailing > 0f;
		}

		private RectVisibleEdges GetPaddedScrollVisibility(LSelectable selected, RectTransform viewport, Vector2 effectiveSize, RectVisibleEdges physicalVisible, float leading, float trailing, out PaddedScrollRange range)
		{
			RectTransform rectTransform = (RectTransform)selected.transform;
			bool flag = m_CurScrollRect.direction == LScrollRect.Direction.Horizontal;
			int index = ((!flag) ? 1 : 0);
			Vector2 vector = rectTransform.rect.center + (Vector2)selected.IndicatorOffset;
			Vector2 vector2 = effectiveSize * 0.5f;
			float num = float.MaxValue;
			float num2 = float.MinValue;
			for (int i = 0; i < 4; i++)
			{
				Vector2 vector3 = vector + new Vector2((float)((i >= 2) ? 1 : (-1)) * vector2.x, (float)((i % 2 != 0) ? 1 : (-1)) * vector2.y);
				float b = viewport.InverseTransformPoint(rectTransform.TransformPoint(vector3)).get_Item(index);
				num = Mathf.Min(num, b);
				num2 = Mathf.Max(num2, b);
			}
			float num3 = viewport.rect.min.get_Item(index) + (flag ? leading : trailing);
			float num4 = viewport.rect.max.get_Item(index) - (flag ? trailing : leading);
			RectVisibleEdges rectVisibleEdges = (flag ? RectVisibleEdges.Left : RectVisibleEdges.Bottom);
			RectVisibleEdges rectVisibleEdges2 = ((!flag) ? RectVisibleEdges.Top : RectVisibleEdges.Right);
			RectVisibleEdges rectVisibleEdges3 = physicalVisible & ~(rectVisibleEdges | rectVisibleEdges2);
			if (num >= num3 && num <= num4)
			{
				rectVisibleEdges3 |= rectVisibleEdges;
			}
			if (num2 >= num3 && num2 <= num4)
			{
				rectVisibleEdges3 |= rectVisibleEdges2;
			}
			range = new PaddedScrollRange
			{
				min = num,
				max = num2,
				viewMin = num3,
				viewMax = num4
			};
			return rectVisibleEdges3;
		}

		private LTableViewCell FindParentCell(Selectable sel)
		{
			LTableViewCell componentInParent = sel.GetComponentInParent<LTableViewCell>(includeInactive: true);
			while ((bool)componentInParent && componentInParent.transform.parent != m_CurScrollRect.content)
			{
				componentInParent = componentInParent.transform.parent.GetComponentInParent<LTableViewCell>(includeInactive: true);
			}
			return componentInParent;
		}

		private bool IsDirectionMatched(BaseEventData eventData)
		{
			if (!(eventData is AxisEventData { moveDir: var moveDir } axisEventData))
			{
				return true;
			}
			if ((moveDir != MoveDirection.Up && moveDir != MoveDirection.Down) || m_CurScrollRect.direction != LScrollRect.Direction.Vertical)
			{
				MoveDirection moveDir2 = axisEventData.moveDir;
				if (moveDir2 == MoveDirection.Left || moveDir2 == MoveDirection.Right)
				{
					return m_CurScrollRect.direction == LScrollRect.Direction.Horizontal;
				}
				return false;
			}
			return true;
		}

		private bool IsDirectionMatchVisibleCheck(BaseEventData eventData, RectVisibleEdges visible)
		{
			if (!(eventData is AxisEventData axisEventData))
			{
				return true;
			}
			if (visible != RectVisibleEdges.None && (axisEventData.moveDir != MoveDirection.Up || (visible & RectVisibleEdges.Top) != 0) && (axisEventData.moveDir != MoveDirection.Down || (visible & RectVisibleEdges.Bottom) != 0) && (axisEventData.moveDir != MoveDirection.Left || (visible & RectVisibleEdges.Left) != 0))
			{
				if (axisEventData.moveDir == MoveDirection.Right)
				{
					return (visible & RectVisibleEdges.Right) == 0;
				}
				return false;
			}
			return true;
		}

		private bool TryScrollBufferCell(int cellId, RectVisibleEdges visible, bool isHorizontal, float cellSize)
		{
			bool num;
			if (isHorizontal)
			{
				if ((visible & RectVisibleEdges.Left) == 0)
				{
					num = (visible & RectVisibleEdges.Right) != 0;
					goto IL_0021;
				}
			}
			else if ((visible & RectVisibleEdges.Top) == 0)
			{
				num = (visible & RectVisibleEdges.Bottom) != 0;
				goto IL_0021;
			}
			goto IL_0031;
			IL_0021:
			if (num && !m_CurScrollRect.IsCellInFirstLine(cellId))
			{
				m_CurScrollRect.ScrollByDistance(0f - cellSize);
				return true;
			}
			goto IL_0031;
			IL_0031:
			return false;
		}

		private static float GetPaddedScrollDistance(PaddedScrollRange range, bool horizontal, out bool leading)
		{
			float num = (horizontal ? (range.viewMin - range.min) : (range.max - range.viewMax));
			float num2 = (horizontal ? (range.max - range.viewMax) : (range.viewMin - range.min));
			leading = num > 0f && (num2 <= 0f || num <= num2);
			if (!leading)
			{
				return Mathf.Max(0f, num2);
			}
			return 0f - Mathf.Max(0f, num);
		}

		private void ScrollToPaddedVisible(LSelectable selected, LTableViewCell cell, int cellId, float leadingPadding, float trailingPadding, PaddedScrollRange range, UnityAction<BaseEventData> binding)
		{
			LScrollRect scroll = m_CurScrollRect;
			bool horizontal = scroll.direction == LScrollRect.Direction.Horizontal;
			if (Mathf.Abs(GetPaddedScrollDistance(range, horizontal, out var leading)) <= 0.01f)
			{
				return;
			}
			int index = ((!horizontal) ? 1 : 0);
			cell.rectTransform.GetWorldCorners(m_PaddedScrollCellCorners);
			float num = float.MaxValue;
			float num2 = float.MinValue;
			Vector3[] paddedScrollCellCorners = m_PaddedScrollCellCorners;
			foreach (Vector3 position in paddedScrollCellCorners)
			{
				float b = scroll.viewport.InverseTransformPoint(position).get_Item(index);
				num = Mathf.Min(num, b);
				num2 = Mathf.Max(num2, b);
			}
			LScrollRect.SnapAlign snapAlign = ((leading == scroll.reverseDirection) ? LScrollRect.SnapAlign.End : LScrollRect.SnapAlign.Start);
			float num3;
			if (leading)
			{
				num3 = (horizontal ? (num - range.min) : (range.max - num2));
			}
			else
			{
				num3 = (horizontal ? (range.max - num2) : (num - range.min));
			}
			float offset = (leading ? leadingPadding : trailingPadding) + num3 - scroll.GetBoundaryPaddingInset(cellId, snapAlign);
			scroll.ScrollToCell(cellId, 3000f, offset, snapAlign, (int completedCellId) =>
			{
				if (shouldAutoScroll && !(m_CurScrollRect != scroll) && IsCurrentScrollBinding(selected, cellId, binding) && !scroll.disableScroll && TryGetAutoScrollPadding(out var leading2, out var trailing))
				{
					RectTransform target = (RectTransform)selected.transform;
					Vector2 effectiveIndicatorSize = selected.GetEffectiveIndicatorSize();
					RectVisibleEdges visibleInViewport = target.GetVisibleInViewport(scroll.viewport, effectiveIndicatorSize);
					GetPaddedScrollVisibility(selected, scroll.viewport, effectiveIndicatorSize, visibleInViewport, leading2, trailing, out var range2);
					bool flag = range2.max - range2.min <= range2.viewMax - range2.viewMin;
					float paddedScrollDistance = GetPaddedScrollDistance(range2, horizontal, out var _);
					if (flag && Mathf.Abs(paddedScrollDistance) > 0.01f)
					{
						scroll.ScrollByDistanceClampBounds(paddedScrollDistance);
					}
				}
			});
		}

		private void ScrollToVisible(int cellId, RectVisibleEdges visible, bool isHorizontal, float cellOffset, float visualOverflow, RectTransform selRect, RectTransform viewportRect, UnityAction<BaseEventData> binding)
		{
			bool flag = (visible & (RectVisibleEdges.Top | RectVisibleEdges.Bottom)) == 0;
			bool flag2 = (visible & (RectVisibleEdges.Left | RectVisibleEdges.Right)) == 0;
			LScrollRect.SnapAlign value;
			float overflowSign;
			if ((!isHorizontal & flag) || (isHorizontal & flag2))
			{
				Vector3 vector = selRect.TransformPoint(selRect.rect.center);
				Vector3 vector2 = viewportRect.TransformPoint(viewportRect.rect.center);
				bool flag3 = (isHorizontal ? (vector.x < vector2.x) : (vector.y > vector2.y));
				value = ((!flag3) ? LScrollRect.SnapAlign.End : LScrollRect.SnapAlign.Start);
				overflowSign = (flag3 ? (-1f) : 1f);
			}
			else if ((!isHorizontal) ? ((visible & RectVisibleEdges.Top) != RectVisibleEdges.Top) : ((visible & RectVisibleEdges.Left) != RectVisibleEdges.Left))
			{
				value = LScrollRect.SnapAlign.Start;
				overflowSign = -1f;
			}
			else
			{
				value = LScrollRect.SnapAlign.End;
				overflowSign = 1f;
			}
			m_CurScrollRect.ScrollToCell(cellId, 3000f, cellOffset, value, (int _) =>
			{
				if (visualOverflow > 0f && shouldAutoScroll && (bool)m_CurScrollRect && !m_CurScrollRect.disableScroll && (bool)selRect && IsCurrentScrollBinding(selRect.GetComponent<LSelectable>(), cellId, binding))
				{
					m_CurScrollRect.ScrollByDistanceClampBounds(overflowSign * visualOverflow);
				}
			});
		}

		private void HandleBoundaryScroll(int cellId, MoveDirection direction)
		{
			bool flag = m_CurScrollRect.direction == LScrollRect.Direction.Vertical;
			bool num = direction == MoveDirection.None || direction == (MoveDirection)(flag ? 3 : 2);
			bool flag2 = direction == MoveDirection.None || direction == (MoveDirection)(flag ? 1 : 0);
			if (num && m_CurScrollRect.IsCellInLastLine(cellId) && m_CurScrollRect.CanScrollForward)
			{
				m_CurScrollRect.ScrollByDistance(m_CurScrollRect.GetDistanceForNewItem());
			}
			else if (flag2 && m_CurScrollRect.IsCellInFirstLine(cellId) && m_CurScrollRect.CanScrollBackward)
			{
				m_CurScrollRect.ScrollByDistance(m_CurScrollRect.GetDistanceForNewItem(atEnd: false));
			}
		}

		private bool TryScrollLScrollRectOnFindSelectableFailed(MoveDirection moveDirection, int cellOffset = 1)
		{
			if (m_CurScrollRect == null || m_CurScrollRect.disableScroll)
			{
				return false;
			}
			if (!(EventSystem.current?.currentSelectedGameObject?.GetComponent<Selectable>() is LSelectable selectable))
			{
				return false;
			}
			if (!TryGetValidScrollCell(selectable, out var cell))
			{
				return false;
			}
			if (!TryGetTargetCellIndex(cell.id, moveDirection, out var targetCellId))
			{
				return false;
			}
			if (targetCellId < 0 || targetCellId >= m_CurScrollRect.totalCount)
			{
				return false;
			}
			m_CurScrollRect.ScrollToShowCell(targetCellId, 3000f, cellOffset, (int _) =>
			{
				SelectSelectableInCell(targetCellId);
			});
			SelectSelectableInCell(targetCellId);
			return true;
		}

		private bool TryGetTargetCellIndex(int currentCellId, MoveDirection moveDirection, out int targetCellId)
		{
			targetCellId = currentCellId;
			int contentConstraintCount = m_CurScrollRect.contentConstraintCount;
			bool flag = m_CurScrollRect.direction == LScrollRect.Direction.Vertical;
			switch (moveDirection)
			{
			case MoveDirection.Down:
				targetCellId = (flag ? (currentCellId + contentConstraintCount) : (currentCellId + 1));
				return true;
			case MoveDirection.Up:
				targetCellId = (flag ? (currentCellId - contentConstraintCount) : (currentCellId - 1));
				return true;
			case MoveDirection.Right:
				targetCellId = (flag ? (currentCellId + 1) : (currentCellId + contentConstraintCount));
				return true;
			case MoveDirection.Left:
				targetCellId = (flag ? (currentCellId - 1) : (currentCellId - contentConstraintCount));
				return true;
			default:
				return false;
			}
		}

		private void SelectSelectableInCell(int cellId)
		{
			if (m_CurScrollRect == null)
			{
				return;
			}
			foreach (LTableViewCell usingCell in m_CurScrollRect.usingCells)
			{
				if (usingCell.id != cellId)
				{
					continue;
				}
				LSelectable[] componentsInChildren = usingCell.GetComponentsInChildren<LSelectable>(includeInactive: true);
				foreach (LSelectable lSelectable in componentsInChildren)
				{
					if (lSelectable.ShouldBeManaged() && TryGetValidScrollCell(lSelectable, out var _))
					{
						lSelectable.Select();
						break;
					}
				}
				break;
			}
		}

		private void HandleLScrollViewInit(LScrollView scrollView, NavigationBindingConfig config)
		{
			m_CurScrollView = scrollView;
			BindLScrollViewSelectables(scrollView, config.Init(shouldSubmitAfterNavigate));
		}

		private void HandleLScrollViewClear(LScrollView scrollView, NavigationBindingConfig config)
		{
			UnbindLScrollViewSelectables();
		}

		private void BindLScrollViewSelectables(LScrollView scrollView, Selectable[] selectables)
		{
			if (scrollView == null || selectables == null)
			{
				return;
			}
			m_CurScrollView = scrollView;
			foreach (Selectable selectable in selectables)
			{
				LSelectable lSel = selectable as LSelectable;
				if ((object)lSel == null)
				{
					continue;
				}
				if (!m_CurSelectableList.Contains(lSel))
				{
					m_CurSelectableList.Add(lSel);
				}
				if (m_ScrollViewOnSelectMap.TryGetValue(lSel, out var value))
				{
					lSel.onSelected.RemoveListener(value);
				}
				UnityAction unityAction = () =>
				{
					if ((bool)m_CurScrollView && shouldAutoScroll && InputManager.IsEnableGamePad)
					{
						float num = 0f;
						float num2 = 0f;
						RectTransform component = lSel.GetComponent<RectTransform>();
						float xDeltaOffset = m_CurScrollView.GetXDeltaOffset(component);
						float yDeltaOffset = m_CurScrollView.GetYDeltaOffset(component);
						Vector2 effectiveIndicatorSize = lSel.GetEffectiveIndicatorSize();
						float num3 = (effectiveIndicatorSize.x - component.sizeDelta.x) * 0.5f;
						float num4 = (effectiveIndicatorSize.y - component.sizeDelta.y) * 0.5f;
						if (m_CurScrollView.content != null && m_CurScrollView.content.TryGetComponent<LayoutGroup>(out var component2))
						{
							num = ((xDeltaOffset > 0f) ? component2.padding.left : ((xDeltaOffset < 0f) ? (-component2.padding.right) : 0));
							num2 = ((yDeltaOffset > 0f) ? component2.padding.top : ((yDeltaOffset < 0f) ? (-component2.padding.bottom) : 0));
						}
						num += ((xDeltaOffset > 0f) ? num3 : ((xDeltaOffset < 0f) ? (0f - num3) : 0f));
						num2 += ((yDeltaOffset > 0f) ? num4 : ((yDeltaOffset < 0f) ? (0f - num4) : 0f));
						Vector2 vector = new Vector2(xDeltaOffset + num, yDeltaOffset + num2);
						switch (m_CurScrollView.ContentLayoutMode)
						{
						case LScrollView.ViewLayout.VERTICAL:
							vector.x = 0f;
							break;
						case LScrollView.ViewLayout.HORIZONTAL:
							vector.y = 0f;
							break;
						}
						if (!vector.isZero() && (m_CurScrollView.ContentLayoutMode != LScrollView.ViewLayout.VERTICAL || !vector.y.Equals(0f)) && (m_CurScrollView.ContentLayoutMode != LScrollView.ViewLayout.HORIZONTAL || !vector.x.Equals(0f)))
						{
							RectTransform content = m_CurScrollView.content;
							if (!(content == null))
							{
								Vector2 endValue = ClampAnchoredPosInScrollBounds(targetPos: new Vector2(content.anchoredPosition.x - vector.x, content.anchoredPosition.y - vector.y), scrollView: m_CurScrollView, content: content);
								float duration = Mathf.Lerp(0.12f, 0.33f, Mathf.Clamp01(Mathf.InverseLerp(100f, 400f, vector.magnitude)));
								content.DOKill();
								content.DOAnchorPos(endValue, duration);
							}
						}
					}
				};
				lSel.onSelected.AddListener(unityAction);
				m_ScrollViewOnSelectMap.set_Item(lSel, unityAction);
			}
		}

		private void UnbindLScrollViewSelectables()
		{
			foreach (KeyValuePair<LSelectable, UnityAction> item in m_ScrollViewOnSelectMap)
			{
				if (item.Key != null)
				{
					item.Key.onSelected.RemoveListener(item.Value);
				}
			}
			m_CurScrollView = null;
			m_CurSelectableList.Clear();
			m_ScrollViewOnSelectMap.Clear();
		}

		private static Vector2 ClampAnchoredPosInScrollBounds(LScrollView scrollView, RectTransform content, Vector2 targetPos)
		{
			RectTransform rectTransform = ((scrollView.viewport != null) ? scrollView.viewport : (scrollView.transform as RectTransform));
			if (rectTransform == null)
			{
				return targetPos;
			}
			Vector2 vector = targetPos - content.anchoredPosition;
			if (vector.sqrMagnitude < 0.0001f)
			{
				return targetPos;
			}
			content.GetWorldCorners(s_ScrollBoundsCorners);
			Vector2 lhs = new Vector2(float.MaxValue, float.MaxValue);
			Vector2 lhs2 = new Vector2(float.MinValue, float.MinValue);
			for (int i = 0; i < 4; i++)
			{
				Vector3 vector2 = rectTransform.InverseTransformPoint(s_ScrollBoundsCorners[i]);
				lhs = Vector2.Min(lhs, vector2);
				lhs2 = Vector2.Max(lhs2, vector2);
			}
			Rect rect = rectTransform.rect;
			Vector2 zero = Vector2.zero;
			if (scrollView.vertical)
			{
				if (lhs2.y - lhs.y < rect.height)
				{
					zero.y = 0f - vector.y;
				}
				else
				{
					float num = lhs.y + vector.y;
					float num2 = lhs2.y + vector.y;
					if (num > rect.yMin)
					{
						zero.y = rect.yMin - num;
					}
					else if (num2 < rect.yMax)
					{
						zero.y = rect.yMax - num2;
					}
				}
			}
			if (scrollView.horizontal)
			{
				if (lhs2.x - lhs.x < rect.width)
				{
					zero.x = 0f - vector.x;
				}
				else
				{
					float num3 = lhs.x + vector.x;
					float num4 = lhs2.x + vector.x;
					if (num3 > rect.xMin)
					{
						zero.x = rect.xMin - num3;
					}
					else if (num4 < rect.xMax)
					{
						zero.x = rect.xMax - num4;
					}
				}
			}
			return targetPos + zero;
		}
	}

	public bool m_IsPage = true;

	public bool m_IsDisableByOtherPageOpen = true;

	public bool m_IsEnabledByDefault = true;

	public string m_ModuleName;

	public string m_DefaultSelectedName;

	[EnumString(typeof(EInputKeyType))]
	public string m_NavigationSubmitKeyName;

	public EInputKeyType m_NavigationSubmitKeyType;

	public NavigationArea[] m_NavigationAreas;

	private NavigationArea m_CurrentArea;

	private string m_PendingSelectedName;

	private bool m_Initialized;

	public bool m_ShowFocusKeyIcon;

	private GameObject m_CurrentSelectableObj;

	private GameObject m_FocusKeyIcon;

	private float m_FocusKeyIconScaleOverride = -1f;

	private bool m_isQuitting;

	private bool m_CachedNavigationEnabled = true;

	private bool m_IsDisabledByOtherPage;

	private bool m_NavigationEnabled = true;

	public bool m_UseSpecifiedHostPage;

	public string m_SpecifiedHostPageName;

	private string m_OwnerPageName;

	public bool IsInitialized => m_Initialized;

	public string currentAreaName => m_CurrentArea?.areaName ?? "";

	public float FocusKeyIconScaleOverride
	{
		get
		{
			return m_FocusKeyIconScaleOverride;
		}
		set
		{
			m_FocusKeyIconScaleOverride = value;
		}
	}

	public bool navigationEnabled
	{
		get
		{
			return m_NavigationEnabled;
		}
		set
		{
			m_NavigationEnabled = value;
			if (m_NavigationEnabled)
			{
				SelectArea(null);
			}
			else
			{
				DisableAllArea();
			}
		}
	}

	public string runtimePageName { get; set; }

	public bool isManagedByStateMachine { get; set; }

	public string OwnerPageName => m_OwnerPageName;

	public event Action<string> OnNavAreaChangeDelegate;

	public event Action OnInitCompleted;

	private void OnEnable()
	{
		m_IsDisabledByOtherPage = false;
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.RegisterEvent(EUIStatus.Hide, OnPageHide);
		if (!m_IsPage && !string.IsNullOrEmpty(runtimePageName))
		{
			Init();
		}
	}

	private void OnDisable()
	{
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnPageHide);
		Clear();
	}

	private void OnDestroy()
	{
		if (!m_isQuitting)
		{
			if (!m_IsPage)
			{
				UIPageAreaStateMachine.instance.RemoveModuleNavFromCachedStates(this);
			}
			UIPageAreaStateMachine.instance.RemoveByNavigationBinding(this);
		}
	}

	private void OnApplicationQuit()
	{
		m_isQuitting = true;
	}

	private void Update()
	{
		m_CurrentArea?.OnUpdate();
		UpdateCurrentPrompt();
	}

	private void OnPageShowed(EUIStatus id, VarList args)
	{
		string lifecyclePageName = GetLifecyclePageName();
		if (string.IsNullOrEmpty(lifecyclePageName))
		{
			return;
		}
		string text = args.GetString(0);
		if (!text.Equals(lifecyclePageName, StringComparison.CurrentCultureIgnoreCase))
		{
			if (m_IsDisableByOtherPageOpen && m_Initialized && navigationEnabled && !UIManager.gamepadConfigMap.IsIgnorePage(text) && IsMatchingCurrentState())
			{
				m_CurrentArea?.UpdateCurrentSelectable();
				m_IsDisabledByOtherPage = true;
				m_CachedNavigationEnabled = navigationEnabled;
				navigationEnabled = false;
			}
		}
		else
		{
			Init();
		}
	}

	private void OnPageHide(EUIStatus id, VarList args)
	{
		string lifecyclePageName = GetLifecyclePageName();
		if (string.IsNullOrEmpty(lifecyclePageName))
		{
			return;
		}
		string text = args.GetString(0);
		if (!text.Equals(lifecyclePageName, StringComparison.CurrentCultureIgnoreCase))
		{
			if (!m_IsDisableByOtherPageOpen || !m_Initialized || UIManager.gamepadConfigMap.IsIgnorePage(text))
			{
				return;
			}
			Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
			if (topPage != null && lifecyclePageName.Equals(topPage.name, StringComparison.CurrentCultureIgnoreCase) && m_IsDisabledByOtherPage && IsMatchingCurrentState())
			{
				m_IsDisabledByOtherPage = false;
				navigationEnabled = m_CachedNavigationEnabled;
				if (m_IsPage)
				{
					EnsurePageAreaStateRegistered();
					ResetCurrentArea(-1, -1, !InputManager.IsEnableGamePad);
				}
			}
		}
		else
		{
			Clear();
		}
	}

	private void Init()
	{
		if (m_Initialized)
		{
			return;
		}
		NavigationArea[] navigationAreas = m_NavigationAreas;
		for (int i = 0; i < navigationAreas.Length; i++)
		{
			navigationAreas[i].parent = this;
		}
		if (!isManagedByStateMachine)
		{
			navigationEnabled = m_IsPage && m_IsEnabledByDefault;
		}
		InputManager.AddAxisListener(InputManager.EInputAxisType.ENavigate, OnNavigate);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		BindToPageAreaState();
		if (m_ShowFocusKeyIcon)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "Submit", 4, transform as RectTransform, new Vector2(0f, 0f), 1f, LuaCallMode.Self);
			GameObject gameObject = LuaShitManager.ShortCutManager.DoFunc<object, string, GameObject>("getShortKey", this, "Submit");
			if ((bool)gameObject)
			{
				m_FocusKeyIcon = gameObject;
				m_FocusKeyIcon.SetActive(value: false);
			}
		}
		m_Initialized = true;
		OnInitCompleted?.Invoke();
	}

	private void Clear()
	{
		if (m_Initialized)
		{
			UIPageAreaStateMachine.instance.RemoveByNavigationBinding(this);
			navigationEnabled = false;
			if (m_CurrentArea != null && m_CurrentArea.CheckSelectedIsInArea())
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
			InputManager.RemoveAxisListener(InputManager.EInputAxisType.ENavigate, OnNavigate);
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			if (m_FocusKeyIcon != null)
			{
				LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
			}
			m_PendingSelectedName = null;
			m_CurrentSelectableObj = null;
			isManagedByStateMachine = false;
			m_Initialized = false;
		}
	}

	public void ResetData()
	{
		Clear();
		Init();
	}

	private void OnNavigate(Vector2 axis)
	{
		if (InputManager.IsEnableGamePad)
		{
			HandleCurrentAreaWithNoSelected();
			m_CurrentArea?.UpdateCurrentSelectable();
		}
	}

	private void HandleCurrentAreaWithNoSelected()
	{
		NavigationArea currentArea = m_CurrentArea;
		if (currentArea == null || !currentArea.navigationEnabled || !m_NavigationEnabled || RestoreCurrentStateSelectedIfNeeded() || isManagedByStateMachine || !EventSystem.current || EventSystem.current.alreadySelecting)
		{
			return;
		}
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if (!currentSelectedGameObject || !currentSelectedGameObject.activeInHierarchy)
		{
			if (currentSelectedGameObject != null && !currentSelectedGameObject.activeInHierarchy)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
			SelectArea(null);
		}
	}

	private bool RestoreCurrentStateSelectedIfNeeded()
	{
		NavigationArea currentArea = m_CurrentArea;
		if (!IsNavigationAreaActive(currentArea))
		{
			return false;
		}
		if (!InputManager.IsEnableGamePad || !EventSystem.current || EventSystem.current.alreadySelecting)
		{
			return false;
		}
		if (!(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || !UIManager.IsPageShowed(pageAreaState.pageName))
		{
			return false;
		}
		if (pageAreaState.navigationPageArea != currentArea && !pageAreaState.navigationModuleAreas.Contains(currentArea))
		{
			return false;
		}
		if (HasSelectedInState(pageAreaState))
		{
			return true;
		}
		RestoreAreaSelected(pageAreaState.navigationPageArea);
		if (UIPageAreaStateMachine.instance.CurrentState != pageAreaState || HasSelectedInState(pageAreaState))
		{
			return true;
		}
		foreach (NavigationArea item in pageAreaState.navigationModuleAreas.ToList())
		{
			RestoreAreaSelected(item);
			if (UIPageAreaStateMachine.instance.CurrentState != pageAreaState || HasSelectedInState(pageAreaState))
			{
				return true;
			}
		}
		return true;
	}

	private static bool IsNavigationAreaActive(NavigationArea area)
	{
		if (area != null && area.navigationEnabled && area.parent != null && area.parent.isActiveAndEnabled)
		{
			return area.parent.navigationEnabled;
		}
		return false;
	}

	private static bool HasSelectedInState(PageAreaState state)
	{
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if (!currentSelectedGameObject || !currentSelectedGameObject.activeInHierarchy)
		{
			return false;
		}
		Selectable component = currentSelectedGameObject.GetComponent<Selectable>();
		if (!component || !component.IsInteractable() || component.navigation.mode == Navigation.Mode.None)
		{
			return false;
		}
		if (IsNavigationAreaActive(state.navigationPageArea) && state.navigationPageArea.CheckSelectedIsInArea())
		{
			return true;
		}
		foreach (NavigationArea navigationModuleArea in state.navigationModuleAreas)
		{
			if (IsNavigationAreaActive(navigationModuleArea) && navigationModuleArea.CheckSelectedIsInArea())
			{
				return true;
			}
		}
		return false;
	}

	private static void RestoreAreaSelected(NavigationArea area)
	{
		if (!IsNavigationAreaActive(area))
		{
			return;
		}
		bool skipAutoSubmitOnRestoreSelected = area.skipAutoSubmitOnRestoreSelected;
		area.skipAutoSubmitOnRestoreSelected = true;
		try
		{
			area.RestoreSelected();
		}
		finally
		{
			area.skipAutoSubmitOnRestoreSelected = skipAutoSubmitOnRestoreSelected;
		}
	}

	private void BindToPageAreaState()
	{
		if (m_IsPage)
		{
			UIPageAreaStateMachine.instance.TryRestorePageAreaStates(runtimePageName);
		}
		UIPageAreaStateMachine.instance.AddByNavigationBinding(this);
	}

	public void OnModuleCreated()
	{
		if (!m_IsPage && gameObject.activeInHierarchy && enabled)
		{
			Init();
		}
	}

	public void OnModuleDestroyed()
	{
		if (!m_IsPage)
		{
			Clear();
			DisableAllArea(shouldCleanCachedSelected: true);
		}
	}

	public void SetSkipAutoSubmitOnRestoreSelected(bool skip)
	{
		if (m_NavigationAreas != null)
		{
			NavigationArea[] navigationAreas = m_NavigationAreas;
			for (int i = 0; i < navigationAreas.Length; i++)
			{
				navigationAreas[i].skipAutoSubmitOnRestoreSelected = skip;
			}
		}
	}

	public void SelectArea(string selectAreaName = null, params string[] enabledAreaName)
	{
		if (!navigationEnabled || m_NavigationAreas == null || m_NavigationAreas.Length == 0)
		{
			return;
		}
		if (string.IsNullOrEmpty(selectAreaName))
		{
			selectAreaName = (string.IsNullOrEmpty(m_PendingSelectedName) ? ((m_CurrentArea != null) ? m_CurrentArea.areaName : (string.IsNullOrEmpty(m_DefaultSelectedName) ? m_NavigationAreas[0].areaName : m_DefaultSelectedName)) : m_PendingSelectedName);
		}
		m_PendingSelectedName = null;
		NavigationArea[] navigationAreas = m_NavigationAreas;
		foreach (NavigationArea navigationArea in navigationAreas)
		{
			navigationArea.parent = this;
			if (string.Equals(navigationArea.areaName, selectAreaName, StringComparison.CurrentCultureIgnoreCase))
			{
				m_CurrentArea = navigationArea;
			}
			else
			{
				navigationArea.navigationEnabled = enabledAreaName.Contains(navigationArea.areaName);
			}
		}
		if (m_CurrentArea != null)
		{
			m_CurrentArea.navigationEnabled = true;
		}
		if (InputManager.IsEnableGamePad)
		{
			m_CurrentArea?.RestoreSelected();
		}
		if (m_CurrentArea != null)
		{
			OnNavAreaChangeDelegate?.Invoke(m_CurrentArea.areaName);
		}
	}

	public void EnableAndSelectArea(string selectAreaName = null, params string[] enabledAreaName)
	{
		if (gameObject.activeInHierarchy && enabled)
		{
			m_NavigationEnabled = true;
			SelectArea(selectAreaName, enabledAreaName);
		}
	}

	public void AddPendingArea(string selectAreaName = null, params string[] enabledAreaName)
	{
		if (navigationEnabled)
		{
			SelectArea(selectAreaName, enabledAreaName);
		}
		else if (!string.IsNullOrEmpty(selectAreaName))
		{
			m_PendingSelectedName = selectAreaName;
		}
	}

	public void DisableAllArea(bool shouldCleanCachedSelected = false)
	{
		if (this == null)
		{
			return;
		}
		if (m_CurrentArea != null && m_CurrentArea.CheckSelectedIsInArea())
		{
			EventSystem.current.SetSelectedGameObject(null);
		}
		NavigationArea[] navigationAreas = m_NavigationAreas;
		foreach (NavigationArea navigationArea in navigationAreas)
		{
			navigationArea.navigationEnabled = false;
			if (shouldCleanCachedSelected)
			{
				navigationArea.CurrentSelectableObj = null;
			}
		}
		if (shouldCleanCachedSelected)
		{
			m_CurrentArea = null;
		}
	}

	public void EnsurePageAreaStateRegistered()
	{
		if (!m_IsPage || string.IsNullOrEmpty(runtimePageName) || m_NavigationAreas == null || m_NavigationAreas.Length == 0)
		{
			return;
		}
		string areaName = (string.IsNullOrEmpty(m_DefaultSelectedName) ? m_NavigationAreas[0].areaName : m_DefaultSelectedName);
		PageAreaState pageAreaState = UIPageAreaStateMachine.instance.GetPageAreaState(runtimePageName, areaName);
		if (pageAreaState == null || pageAreaState.navigationPageArea == null || (object)pageAreaState.navigationPageArea.parent != this)
		{
			if (!m_Initialized)
			{
				Init();
			}
			else
			{
				BindToPageAreaState();
			}
		}
	}

	public void ResetCurrentArea(int index = 0, int subIndex = -1, bool ignoreRestore = false)
	{
		if (m_CurrentArea != null)
		{
			m_CurrentArea.Clear(!ignoreRestore);
			m_CurrentArea.Init();
			if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && pageAreaState.pageName == runtimePageName && m_CurrentArea.areaName == pageAreaState.areaName && !ignoreRestore)
			{
				m_CurrentArea.RestoreSelected(index, subIndex);
			}
		}
	}

	public void ResetArea(string pageName, string areaName)
	{
		if (!(runtimePageName != pageName))
		{
			NavigationArea navigationArea = FindAreaByName(areaName);
			if (navigationArea != null && navigationArea.parent != null)
			{
				navigationArea.Clear();
				navigationArea.Init();
			}
		}
	}

	public void SetSelectedIndex(int index, int targetSubIndex = -1)
	{
		m_CurrentArea?.RestoreSelected(index, targetSubIndex);
	}

	public void RemapCurrentSelectable(Selectable from, Selectable to)
	{
		if (m_CurrentArea != null && !(from == null) && !(to == null) && to.isActiveAndEnabled && !(m_CurrentArea.CurrentSelectableObj != from.gameObject))
		{
			m_CurrentArea.CurrentSelectableObj = to.gameObject;
			if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == from.gameObject)
			{
				to.Select();
			}
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RestoreCurrentStateSelectedIfNeeded();
		if (IsMatchingCurrentState())
		{
			if ((bool)m_FocusKeyIcon)
			{
				m_FocusKeyIcon.SetActive(InputManager.IsEnableGamePad);
			}
			UpdateCurrentPrompt();
		}
	}

	private void UpdateCurrentPrompt()
	{
		if (m_CurrentArea == null || m_CurrentSelectableObj == m_CurrentArea.CurrentSelectableObj || m_FocusKeyIcon == null)
		{
			return;
		}
		if (!navigationEnabled)
		{
			if (m_FocusKeyIcon.activeSelf)
			{
				m_FocusKeyIcon.SetActive(value: false);
				m_FocusKeyIcon.transform.SetParent(transform);
			}
		}
		else if (m_ShowFocusKeyIcon && m_CurrentArea.CurrentSelectableObj != null && InputManager.IsEnableGamePad)
		{
			NavigationBindingConfig navigationBindingConfig = m_CurrentArea.bindingConfigs?.FirstOrDefault((NavigationBindingConfig e) =>
			{
				GameObject gameObject = null;
				if (e.objectType == ENavigationObjectType.Selectable)
				{
					if (e.bindObject is LSelectable lSelectable)
					{
						gameObject = lSelectable.gameObject;
					}
				}
				else if (e.objectType == ENavigationObjectType.Container && e.bindObject is GameObject gameObject2)
				{
					return m_CurrentArea.CurrentSelectableObj.transform.IsChildOf(gameObject2.transform);
				}
				return (bool)gameObject && gameObject == m_CurrentArea.CurrentSelectableObj;
			});
			m_CurrentSelectableObj = m_CurrentArea.CurrentSelectableObj;
			float focusKeyIconScale = GetFocusKeyIconScale(navigationBindingConfig);
			LuaShitManager.ShortCutManager.DoAction("refreshShortKeyTransform", (object)this, "Submit", (int)(navigationBindingConfig?.focusKeyIconAnchorType ?? EAnchorType.Left), m_CurrentSelectableObj.transform as RectTransform, (Vector2)(navigationBindingConfig?.focusKeyIconOffset ?? Vector3.zero), focusKeyIconScale, LuaCallMode.Self);
			m_FocusKeyIcon.SetActive(value: true);
		}
		else
		{
			m_FocusKeyIcon.SetActive(value: false);
			m_FocusKeyIcon.transform.SetParent(transform);
		}
	}

	private void SetFocusKeyIconActive(bool active)
	{
		if (m_ShowFocusKeyIcon && m_FocusKeyIcon != null)
		{
			LuaShitManager.ShortCutManager.DoAction("setShortKeyActive", (object)this, "Submit", active && InputManager.IsEnableGamePad, LuaCallMode.Self);
		}
	}

	private float GetFocusKeyIconScale(NavigationBindingConfig config)
	{
		if (!(FocusKeyIconScaleOverride > 0f))
		{
			return config?.focusKeyIconScale ?? 1f;
		}
		return FocusKeyIconScaleOverride;
	}

	private bool IsMatchingCurrentState()
	{
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && pageAreaState.pageName == runtimePageName)
		{
			if (pageAreaState.isTempModuleArea)
			{
				return false;
			}
			if (pageAreaState.navigationPageArea == null && pageAreaState.navigationModuleAreas.Count == 0 && !isManagedByStateMachine)
			{
				return true;
			}
			return m_CurrentArea?.areaName == pageAreaState.areaName;
		}
		return false;
	}

	public NavigationArea FindAreaByName(string areaName)
	{
		return m_NavigationAreas.FirstOrDefault((NavigationArea config) => config.areaName == areaName);
	}

	public void TrySetCurrentSelectableObj(LSelectable selectable)
	{
		if (!(selectable == null))
		{
			TrySetCurrentSelectableObj(selectable.gameObject);
		}
	}

	public void TrySetCurrentSelectableObj(GameObject go)
	{
		if (!(EventSystem.current == null))
		{
			EventSystem.current.SetSelectedGameObject(go);
			m_CurrentArea?.UpdateCurrentSelectable();
		}
	}

	public void SetOneShotSelectedIndex(string areaName, int index)
	{
		FindAreaByName(areaName)?.SetOneShotSelectedIndex(index);
	}

	public void TrySetConfigDefaultSelectedIndex(string areaName, int configIndex, int newDefaultIndex)
	{
		NavigationArea navigationArea = FindAreaByName(areaName);
		if (navigationArea != null && !navigationArea.bindingConfigs.IndexOutOfList(configIndex))
		{
			navigationArea.bindingConfigs[configIndex].defaultSelectedIndex = newDefaultIndex;
		}
	}

	private bool IsGuideNavigationSelected()
	{
		LuaTable luaTable = LuaShitManager.GuideManager.DoFunc<LuaTable>("getGuideNavigationGo");
		if (luaTable != null)
		{
			GameObject gameObject = luaTable.SafeGet<GameObject>("submitGo");
			if (gameObject != null)
			{
				bool flag = luaTable.SafeGet<bool>("autoSubmit");
				if ((EventSystem.current != null && gameObject == EventSystem.current.currentSelectedGameObject) & flag)
				{
					ExecuteEvents.Execute(gameObject, new BaseEventData(EventSystem.current), ExecuteEvents.selectHandler);
				}
				TrySetCurrentSelectableObj(gameObject);
				return true;
			}
		}
		return false;
	}

	public void ClearSelectableObj(string areaName = null)
	{
		NavigationArea navigationArea = m_CurrentArea;
		if (!string.IsNullOrEmpty(areaName))
		{
			navigationArea = FindAreaByName(areaName);
		}
		navigationArea?.ClearSelectableObj();
	}

	public bool CheckSelectableIsManaged(Selectable selectable)
	{
		NavigationArea[] navigationAreas = m_NavigationAreas;
		for (int i = 0; i < navigationAreas.Length; i++)
		{
			if (navigationAreas[i].CheckSelectableIsManaged(selectable))
			{
				return true;
			}
		}
		return false;
	}

	public void InitCurrentAreaContainerCell(GameObject cell)
	{
		m_CurrentArea?.InitContainerCell(cell);
	}

	public string ResolveHostPageName(string defaultPageName)
	{
		return GamepadBindingHostPageUtility.ResolveHostPageName(!m_IsPage && m_UseSpecifiedHostPage, m_SpecifiedHostPageName, defaultPageName);
	}

	public void ApplyPageBinding(string ownerPageName)
	{
		m_OwnerPageName = ownerPageName;
		runtimePageName = ResolveHostPageName(ownerPageName);
	}

	internal string GetLifecyclePageName()
	{
		return GamepadBindingHostPageUtility.GetLifecyclePageName(m_OwnerPageName, runtimePageName);
	}
}
