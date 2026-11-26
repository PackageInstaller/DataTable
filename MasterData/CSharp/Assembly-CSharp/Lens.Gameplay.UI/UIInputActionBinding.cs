using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.Guide;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class UIInputActionBinding : MonoBehaviour
{
	public delegate bool KeyCallback(bool isPressed);

	[Serializable]
	public class InputBindConfig
	{
		[EnumString(typeof(EInputKeyType))]
		public string inputKeyTypeName;

		public UnityEngine.Object bindObject;

		public int bindMethod;

		public bool invokeWhenInactive;

		public KeyCallback keyCallback;

		public List<InputBindConfig_Condtion> conditionList = new List<InputBindConfig_Condtion>();

		public bool CheckConditions()
		{
			foreach (InputBindConfig_Condtion condition in conditionList)
			{
				if (!condition.Verify())
				{
					return false;
				}
			}
			return true;
		}
	}

	[Serializable]
	public class InputIconBindConfig
	{
		public EIconInputType iconInputType = EIconInputType.Key;

		[EnumString(typeof(EInputKeyType))]
		public string inputKeyTypeName;

		[EnumString(typeof(InputManager.EInputSingleAxisType))]
		public string inputSingleAxisTypeName;

		[EnumString(typeof(InputManager.EInputAxisType))]
		public string inputAxisTypeName;

		public string inputSpecialTypeName;

		public EAnchorType anchorType;

		public UnityEngine.Object bindObject;

		public int bindMethod;

		public Vector3 offset;

		public float scale;
	}

	[Serializable]
	public class ActiveControlConfig
	{
		public GameObject bindObject;

		public EActiveControlType controlType;
	}

	public enum EInputBindConfig_ConditionType
	{
		IsActive,
		IsSelected
	}

	[Serializable]
	public class InputBindConfig_Condtion
	{
		public EInputBindConfig_ConditionType type;

		public GameObject targetObject;

		public bool bInverse;

		public bool Verify()
		{
			if (targetObject == null)
			{
				return false;
			}
			bool flag = false;
			switch (type)
			{
			case EInputBindConfig_ConditionType.IsActive:
				flag = targetObject.activeSelf;
				break;
			case EInputBindConfig_ConditionType.IsSelected:
				if (!EventSystem.current)
				{
					return false;
				}
				flag = EventSystem.current.currentSelectedGameObject == targetObject;
				break;
			default:
				return true;
			}
			if (!bInverse)
			{
				return flag;
			}
			return !flag;
		}
	}

	[Serializable]
	public class InputAreaBindConfig
	{
		public EInputAreaBindType bindType;

		[EnumString(typeof(EInputKeyType))]
		public string inputKeyTypeName;

		public UnityEngine.Object bindObject;

		public int bindMethod;

		public int containerComponentType;

		public AreaStateInfo areaInfo;

		public bool isPop;

		public List<InputBindConfig_Condtion> conditionList = new List<InputBindConfig_Condtion>();

		public InputManager.KeyCallback callback;

		[NonSerialized]
		private List<Action> m_areaBindUnregisterActions = new List<Action>();

		[NonSerialized]
		private List<Action> m_popUnregisterActions = new List<Action>();

		[NonSerialized]
		private HashSet<Component> m_boundComponents = new HashSet<Component>();

		[NonSerialized]
		private List<Action> m_componentUnregisterActions = new List<Action>();

		public List<Action> areaBindUnregisterActions => m_areaBindUnregisterActions;

		public List<Action> popUnregisterActions => m_popUnregisterActions;

		public HashSet<Component> boundComponents => m_boundComponents;

		public List<Action> componentUnregisterActions => m_componentUnregisterActions;

		public bool CheckConditions()
		{
			if (conditionList == null || conditionList.Count == 0)
			{
				return true;
			}
			foreach (InputBindConfig_Condtion condition in conditionList)
			{
				if (!condition.Verify())
				{
					return false;
				}
			}
			return true;
		}
	}

	[Serializable]
	public class BindAreaConfig
	{
		public string areaName;

		public bool isInputBindDisabled;

		public bool isInputIconBindDisabled;

		public InputBindConfig[] inputBindConfigs;

		public InputIconBindConfig[] inputIconBindConfigs;

		public InputAreaBindConfig[] inputAreaBindConfigs;

		public AreaBindConfig[] areaBindConfigs;

		public string bottomCutsGroupInitName;

		public string bottomCutsGroupClearName;

		public bool isShowVirtualMouse;

		public bool canControlVirtualMouse;

		public bool isBanDefaultAreaPop;

		private Dictionary<string, InputManager.KeyCallback> m_keyCallbacks = new Dictionary<string, InputManager.KeyCallback>();

		private Dictionary<string, List<KeyCallback>> m_keyBindCallbacks = new Dictionary<string, List<KeyCallback>>();

		private bool m_IsInitialized;

		private BottomGamepadCutsEventArgs m_bottomInfoArgs = new BottomGamepadCutsEventArgs();

		[NonSerialized]
		private List<Action> m_iconBindUnregisterActions = new List<Action>();

		private const string ICON_PREFAB_NAME = "partShortKey";

		private static Dictionary<LTabGroup, LTabItem[]> m_LTabGroupCache = new Dictionary<LTabGroup, LTabItem[]>();

		private static Dictionary<LTabGroup, int> m_LTabGroupCurIdxCache = new Dictionary<LTabGroup, int>();

		[NonSerialized]
		private HashSet<LTabGroup> m_LTabGroupLListCacheRefreshBound = new HashSet<LTabGroup>();

		private Dictionary<LToggleGroup, LToggle[]> m_LToggleGroupCache = new Dictionary<LToggleGroup, LToggle[]>();

		private Dictionary<LToggleGroup, int> m_LToggleGroupCurIdxCache = new Dictionary<LToggleGroup, int>();

		public RectTransform m_ScrollRectTransform;

		[Range(0.1f, 10f)]
		public float m_ScrollSpeed = 1f;

		private const float SCROLL_RATIO = 1000f;

		private bool m_IsRStickAuthorized = true;

		private Vector2 m_RawNavigateAxis = Vector2.zero;

		private float m_CurScrollVal;

		private LScrollRect m_ScrollRect;

		private LScrollView m_ScrollView;

		private LSelectable m_CurSelectable;

		private CellOnUseDelegate m_cellOnUseDelegate;

		private Dictionary<LSelectable, UnityAction> m_SelectableOnSelectMap = new Dictionary<LSelectable, UnityAction>();

		public UIInputActionBinding parent { get; set; }

		public List<Action> iconBindUnregisterActions => m_iconBindUnregisterActions;

		public bool TryInvokeKeyCallbacksFor(EInputKeyType keyType)
		{
			string key = keyType.ToString();
			if (m_keyBindCallbacks != null && m_keyBindCallbacks.TryGetValue(key, out var value))
			{
				foreach (KeyCallback item in value)
				{
					if (item(isPressed: true))
					{
						return true;
					}
				}
			}
			return false;
		}

		public void Update()
		{
			HandleRStickUpdate();
		}

		public void Init()
		{
			if (m_IsInitialized || parent == null || !parent.m_IsGamepadRuntimeInitialized)
			{
				return;
			}
			if (!parent.m_IsPage)
			{
				InputManager.SetGamepadUIInputMap(parent.m_ModuleName, isEnable: true);
			}
			InitBindConfigs();
			if (parent != null)
			{
				isInputIconBindDisabled = !parent.inputIconEnabled;
			}
			InitIconBindConfigs();
			InitAreaBindConfigs();
			InitRStickScroll();
			if (parent.m_BindingAreaConfigs.IndexOf(this) != 0)
			{
				RefreshBottomCutsGroup();
			}
			else
			{
				if (string.IsNullOrEmpty(bottomCutsGroupInitName))
				{
					bottomCutsGroupInitName = parent.GetDefaultBottomCutsGroupName();
				}
				RefreshBottomCutsGroup();
			}
			m_IsInitialized = true;
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			RefreshIconActive();
			ApplyVirtualMouseControl();
		}

		public void ApplyVirtualMouseControl()
		{
			if (parent != null && !parent.m_IsPage)
			{
				return;
			}
			ResolveVirtualMouseSettings(out var flag, out var flag2);
			if (!flag || !InputManager.IsEnableGamePad)
			{
				return;
			}
			if (flag2)
			{
				if (!InputManager.IsEnableVirtualMouse)
				{
					InputManager.SetVirtualMouseEnable(isEnable: true);
				}
				InputManager.SetVirtualCursorVisible(isEnable: true);
			}
			else if (InputManager.IsEnableVirtualMouse)
			{
				InputManager.SetVirtualCursorVisible(isEnable: false);
			}
		}

		private void ResolveVirtualMouseSettings(out bool canControlVirtualMouse, out bool isShowVirtualMouse)
		{
			canControlVirtualMouse = false;
			isShowVirtualMouse = false;
			if (!(parent == null) && parent.m_IsPage)
			{
				canControlVirtualMouse = this.canControlVirtualMouse;
				isShowVirtualMouse = this.isShowVirtualMouse;
				if (!(parent == null) && parent.m_BindingAreaConfigs != null && parent.m_BindingAreaConfigs.Count != 0 && parent.m_BindingAreaConfigs.get_Item(0) == this && !(areaName != parent.m_FirstAreaName))
				{
					canControlVirtualMouse = parent.m_CanControlVirtualMouse;
					isShowVirtualMouse = parent.m_IsShowVirtualMouse;
				}
			}
		}

		public void Clear(EConfigChangeReason reason = EConfigChangeReason.None)
		{
			if (reason == EConfigChangeReason.AreaStateExit || reason == EConfigChangeReason.ScriptDisable)
			{
				ClearPopAreaBindCallbacks();
			}
			if (m_IsInitialized)
			{
				if (!parent.m_IsPage)
				{
					InputManager.SetGamepadUIInputMap(parent.m_ModuleName, isEnable: false);
				}
				ClearBindConfigs();
				ClearIconBindConfigs();
				ClearAreaBindConfigs(reason);
				ClearRStickScroll();
				int num;
				switch (reason)
				{
				case EConfigChangeReason.ScriptDisable:
					num = (parent.m_IsPage ? 1 : 0);
					break;
				default:
					num = 0;
					break;
				case EConfigChangeReason.AreaStatePause:
				case EConfigChangeReason.AreaStateExit:
					num = 1;
					break;
				}
				bool bDispatchWhenEmpty = (byte)num != 0;
				RefreshBottomCutsGroup(isClear: true, bDispatchWhenEmpty);
				m_IsInitialized = false;
				ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			}
		}

		private void InitBindConfigs()
		{
			if (isInputBindDisabled)
			{
				return;
			}
			InputBindConfig[] array = inputBindConfigs;
			foreach (InputBindConfig inputBindConfig in array)
			{
				if (inputBindConfig.bindObject is LTabGroup)
				{
					InitLTabGroupChildren(inputBindConfig);
				}
				if (inputBindConfig.bindObject is LToggleGroup)
				{
					InitLToggleGroupChildren(inputBindConfig);
				}
				inputBindConfig.keyCallback = (bool isPressed) =>
				{
					if (!InputManager.IsEnableGamePad)
					{
						return false;
					}
					bool result = false;
					if (inputBindConfig.bindObject is LButton)
					{
						result = HandleLButtonCallback(inputBindConfig);
					}
					if (inputBindConfig.bindObject is LToggle)
					{
						result = HandleLToggleCallback(inputBindConfig);
					}
					if (inputBindConfig.bindObject is LTabGroup)
					{
						result = HandleLTabGroupCallback(inputBindConfig);
					}
					if (inputBindConfig.bindObject is LToggleGroup)
					{
						result = HandleLToggleGroupCallback(inputBindConfig);
					}
					if (inputBindConfig.bindObject is LSlider)
					{
						result = HandleLSliderCallback(inputBindConfig);
					}
					return result;
				};
				if (!m_keyBindCallbacks.ContainsKey(inputBindConfig.inputKeyTypeName))
				{
					m_keyBindCallbacks.Add(inputBindConfig.inputKeyTypeName, new List<KeyCallback>());
				}
				m_keyBindCallbacks.get_Item(inputBindConfig.inputKeyTypeName).Add(inputBindConfig.keyCallback);
			}
			foreach (KeyValuePair<string, List<KeyCallback>> keyBindCallback in m_keyBindCallbacks)
			{
				if (!EnumTools.TryParseEnum<EInputKeyType>(keyBindCallback.Key, out var keyType))
				{
					continue;
				}
				InputManager.KeyCallback value = (bool isPressed) =>
				{
					if ((keyType == EInputKeyType.ESubmit && !UIPageAreaStateMachine.instance.IsAllowedToSubmit) || !UIPageAreaStateMachine.instance.IsAllowedToInvokeAction)
					{
						return;
					}
					foreach (KeyCallback item in keyBindCallback.Value)
					{
						if (item(isPressed))
						{
							UIPageAreaStateMachine.instance.UpdateLastActionInvokedFrame();
							break;
						}
					}
				};
				m_keyCallbacks.set_Item(keyBindCallback.Key, value);
				InputManager.AddKeyListener(keyType, m_keyCallbacks.get_Item(keyBindCallback.Key));
			}
		}

		public void ReInitLTabGroupChildren()
		{
			InputBindConfig[] array = inputBindConfigs;
			foreach (InputBindConfig inputBindConfig in array)
			{
				if (inputBindConfig.bindObject is LTabGroup)
				{
					InitLTabGroupChildren(inputBindConfig);
				}
			}
		}

		private void ClearBindConfigs()
		{
			ClearLTabGroupCache();
			ClearLToggleGroupCache();
			foreach (KeyValuePair<string, InputManager.KeyCallback> keyCallback in m_keyCallbacks)
			{
				if (EnumTools.TryParseEnum<EInputKeyType>(keyCallback.Key, out var result))
				{
					InputManager.RemoveKeyListener(result, keyCallback.Value);
				}
			}
			InputBindConfig[] array = inputBindConfigs;
			foreach (InputBindConfig inputBindConfig in array)
			{
				if (inputBindConfig.bindObject is LSlider)
				{
					ClearLSlider(inputBindConfig);
				}
			}
			m_keyCallbacks.Clear();
			m_keyBindCallbacks.Clear();
		}

		public void InitIconBindConfigs()
		{
			if (isInputIconBindDisabled || inputIconBindConfigs == null || inputIconBindConfigs.Length == 0)
			{
				return;
			}
			InputIconBindConfig[] array = inputIconBindConfigs;
			foreach (InputIconBindConfig inputIconBindConfig in array)
			{
				if (inputIconBindConfig != null && (bool)inputIconBindConfig.bindObject)
				{
					bool flag = true;
					if (inputIconBindConfig.bindObject is LTabGroup tabGroup)
					{
						flag = InitLTabGroupIconBindLListRefresh(inputIconBindConfig, tabGroup);
					}
					if (flag)
					{
						TryAddIconBindConfig(inputIconBindConfig);
					}
				}
			}
		}

		private bool CheckInputIconBindConditions(string areaName, EIconInputType iconInputType, string iconKeyName)
		{
			if (!(parent == null))
			{
				return parent.CheckInputIconBindConditions(areaName, iconInputType, iconKeyName);
			}
			return true;
		}

		private void TryAddIconBindConfig(InputIconBindConfig config)
		{
			GameObject iconBindGameObject = GetIconBindGameObject(config);
			if ((bool)iconBindGameObject)
			{
				string iconBindKeyName = GetIconBindKeyName(config);
				if (!string.IsNullOrEmpty(iconBindKeyName) && CheckInputIconBindConditions(areaName, config.iconInputType, GetIconBindKey(config)))
				{
					LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)config, iconBindKeyName, (int)config.anchorType, iconBindGameObject.transform as RectTransform, config.offset, config.scale, LuaCallMode.Self);
				}
			}
		}

		private string GetIconBindKey(InputIconBindConfig config)
		{
			return config.iconInputType switch
			{
				EIconInputType.Key => config.inputKeyTypeName, 
				EIconInputType.SingleAxis => config.inputSingleAxisTypeName, 
				EIconInputType.Axis => config.inputAxisTypeName, 
				EIconInputType.Special => config.inputSpecialTypeName, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		private string GetIconBindKeyName(InputIconBindConfig config)
		{
			switch (config.iconInputType)
			{
			case EIconInputType.Key:
			{
				EnumTools.TryParseEnum<EInputKeyType>(config.inputKeyTypeName, out var result3);
				return GetInputKeyName(result3);
			}
			case EIconInputType.SingleAxis:
			{
				EnumTools.TryParseEnum<InputManager.EInputSingleAxisType>(config.inputSingleAxisTypeName, out var result2);
				GuideConst.InputSingleAxisKey2ActionMap.TryGetValue(result2, out var value2);
				return value2;
			}
			case EIconInputType.Axis:
			{
				EnumTools.TryParseEnum<InputManager.EInputAxisType>(config.inputAxisTypeName, out var result);
				GuideConst.InputAxisKey2ActionMap.TryGetValue(result, out var value);
				return value;
			}
			case EIconInputType.Special:
				return config.inputSpecialTypeName;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		public void ClearIconBindConfigs()
		{
			if (inputIconBindConfigs != null)
			{
				InputIconBindConfig[] array = inputIconBindConfigs;
				foreach (InputIconBindConfig inputIconBindConfig in array)
				{
					if (inputIconBindConfig != null)
					{
						LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)inputIconBindConfig, LuaCallMode.Self);
					}
				}
			}
			foreach (Action iconBindUnregisterAction in m_iconBindUnregisterActions)
			{
				iconBindUnregisterAction?.Invoke();
			}
			m_iconBindUnregisterActions.Clear();
		}

		private void OnControlSchemeChange(BaseEventArgs param)
		{
			if (m_IsInitialized && (bool)parent && parent.isActiveAndEnabled)
			{
				RefreshIconActive();
				ApplyVirtualMouseControl();
			}
		}

		private void RefreshIconActive()
		{
			if (isInputIconBindDisabled)
			{
				return;
			}
			InputIconBindConfig[] array = inputIconBindConfigs;
			if (array == null || array.Length == 0)
			{
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				InputIconBindConfig inputIconBindConfig = array[i];
				if (inputIconBindConfig == null)
				{
					continue;
				}
				try
				{
					if ((bool)GetIconBindGameObject(inputIconBindConfig) && inputIconBindConfig.iconInputType == EIconInputType.Key && EnumTools.TryParseEnum<EInputKeyType>(inputIconBindConfig.inputKeyTypeName, out var result) && (result == EInputKeyType.EBack || result == EInputKeyType.ESubmit))
					{
						LuaShitManager.ShortCutManager.DoAction("setShortKeyActive", (object)inputIconBindConfig, GetInputKeyName(result), InputManager.IsEnableGamePad, LuaCallMode.Self);
					}
				}
				catch (Exception arg)
				{
					UIInputActionBinding uIInputActionBinding = parent;
					MJLog.LogError("[UIInputActionBinding] 图标热切换刷新失败 page={0}, module={1}, area={2}, iconIndex={3}, key={4}, exception={5}", uIInputActionBinding ? uIInputActionBinding.runtimePageName : "<destroyed>", uIInputActionBinding ? uIInputActionBinding.m_ModuleName : string.Empty, areaName, i, inputIconBindConfig.inputKeyTypeName, arg, ELogModule.Input);
				}
			}
		}

		public void InitRuntimeAreaBindNames()
		{
			InputAreaBindConfig[] array = inputAreaBindConfigs;
			foreach (InputAreaBindConfig inputAreaBindConfig in array)
			{
				string text = (inputAreaBindConfig.isPop ? areaName : inputAreaBindConfig.areaInfo.areaName);
				inputAreaBindConfig.areaInfo.runtimeAreaName = (parent.m_IsPage ? text : (parent.m_ModuleName + "_" + text));
			}
		}

		public void InitAreaBindConfigs()
		{
			InputAreaBindConfig[] array = inputAreaBindConfigs;
			foreach (InputAreaBindConfig inputAreaBindConfig in array)
			{
				if (!parent.m_IsPage)
				{
					PageAreaState firstPageAreaStateBoundToModule = UIPageAreaStateMachine.instance.GetFirstPageAreaStateBoundToModule(parent.runtimePageName, parent.m_ModuleName, inputAreaBindConfig.isPop ? areaName : inputAreaBindConfig.areaInfo.areaName);
					if (firstPageAreaStateBoundToModule != null)
					{
						inputAreaBindConfig.areaInfo.runtimeAreaName = firstPageAreaStateBoundToModule.areaName;
					}
				}
				switch (inputAreaBindConfig.bindType)
				{
				case EInputAreaBindType.Object:
					InitObjectAreaBind(inputAreaBindConfig);
					break;
				case EInputAreaBindType.Container:
					InitContainerAreaBind(inputAreaBindConfig);
					break;
				default:
					InitInputKeyAreaBind(inputAreaBindConfig);
					break;
				}
			}
		}

		private void TrySwitchAreaByConfig(InputAreaBindConfig config)
		{
			if (config.CheckConditions())
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(parent.runtimePageName, config.areaInfo, config.isPop);
			}
		}

		private void InitInputKeyAreaBind(InputAreaBindConfig config)
		{
			config.callback = (bool pressed) =>
			{
				if (config.CheckConditions())
				{
					UIPageAreaStateMachine.instance.RequireSwitchArea(parent.runtimePageName, config.areaInfo, config.isPop);
				}
			};
			EInputKeyType result2;
			if (config.isPop)
			{
				if (!EnumTools.TryParseEnum<EInputKeyType>(config.inputKeyTypeName, out var result))
				{
					return;
				}
				InputManager.AddKeyListener(result, config.callback);
				config.popUnregisterActions.Add(() =>
				{
					if (EnumTools.TryParseEnum<EInputKeyType>(config.inputKeyTypeName, out var result3))
					{
						InputManager.RemoveKeyListener(result3, config.callback);
					}
				});
			}
			else if (EnumTools.TryParseEnum<EInputKeyType>(config.inputKeyTypeName, out result2))
			{
				InputManager.AddKeyListener(result2, config.callback);
			}
		}

		public void ClearAreaBindConfigs(EConfigChangeReason reason = EConfigChangeReason.None)
		{
			InputAreaBindConfig[] array = inputAreaBindConfigs;
			foreach (InputAreaBindConfig inputAreaBindConfig in array)
			{
				if (!inputAreaBindConfig.isPop || (reason != EConfigChangeReason.AreaStatePause && reason != EConfigChangeReason.AreaStateExit))
				{
					EInputAreaBindType bindType = inputAreaBindConfig.bindType;
					if ((uint)(bindType - 1) <= 1u)
					{
						ClearComponentAreaBind(inputAreaBindConfig);
					}
					else
					{
						ClearInputKeyAreaBind(inputAreaBindConfig);
					}
				}
			}
		}

		private void ClearInputKeyAreaBind(InputAreaBindConfig config)
		{
			if (EnumTools.TryParseEnum<EInputKeyType>(config.inputKeyTypeName, out var result))
			{
				InputManager.RemoveKeyListener(result, config.callback);
			}
		}

		private void ClearPopAreaBindCallbacks()
		{
			InputAreaBindConfig[] array = inputAreaBindConfigs;
			foreach (InputAreaBindConfig inputAreaBindConfig in array)
			{
				if (!inputAreaBindConfig.isPop)
				{
					continue;
				}
				foreach (Action popUnregisterAction in inputAreaBindConfig.popUnregisterActions)
				{
					popUnregisterAction?.Invoke();
				}
				inputAreaBindConfig.popUnregisterActions.Clear();
				foreach (Action componentUnregisterAction in inputAreaBindConfig.componentUnregisterActions)
				{
					componentUnregisterAction?.Invoke();
				}
				inputAreaBindConfig.componentUnregisterActions.Clear();
				inputAreaBindConfig.boundComponents.Clear();
			}
		}

		private GameObject GetIconBindGameObject(InputIconBindConfig inputIconBindConfig)
		{
			if (inputIconBindConfig == null || !inputIconBindConfig.bindObject)
			{
				return null;
			}
			GameObject gameObject = inputIconBindConfig.bindObject as GameObject;
			if (!gameObject)
			{
				Component component = inputIconBindConfig.bindObject as Component;
				if (!component)
				{
					return null;
				}
				if (component is LTabGroup)
				{
					return GetLTabGroupBindGameObject(inputIconBindConfig);
				}
				if (component is LToggleGroup)
				{
					return GetLToggleGroupBindGameObject(inputIconBindConfig);
				}
				return component.gameObject;
			}
			return gameObject;
		}

		private string GetInputKeyName(EInputKeyType inputKeyType)
		{
			GuideConst.InputKey2ActionMap.TryGetValue(inputKeyType, out var value);
			return value;
		}

		public bool IsEmpty()
		{
			if (inputBindConfigs.Length == 0 && inputIconBindConfigs.Length == 0)
			{
				return m_ScrollRectTransform == null;
			}
			return false;
		}

		private void RefreshBottomCutsGroup(bool isClear = false, bool bDispatchWhenEmpty = false)
		{
			m_bottomInfoArgs.changeGroupName = (isClear ? bottomCutsGroupClearName : bottomCutsGroupInitName);
			if (string.IsNullOrEmpty(m_bottomInfoArgs.changeGroupName))
			{
				if (bDispatchWhenEmpty)
				{
					ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange);
				}
			}
			else
			{
				string text = (parent.m_IsPage ? parent.runtimePageName : parent.m_ModuleName);
				bool flag = !string.IsNullOrEmpty(text) && BottomGamepadCutsDataAsset.HasGroup(text, m_bottomInfoArgs.changeGroupName);
				m_bottomInfoArgs.moduleOrPageName = ((flag && !parent.m_IsPage) ? parent.m_ModuleName : parent.runtimePageName);
				ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, m_bottomInfoArgs);
			}
		}

		public void SetBottomCutsGroupInitName(string groupName, bool bDispatchEvent = false)
		{
			bottomCutsGroupInitName = groupName;
			if (bDispatchEvent && m_IsInitialized)
			{
				RefreshBottomCutsGroup(isClear: false, bDispatchWhenEmpty: true);
			}
		}

		private void InitObjectAreaBind(InputAreaBindConfig config)
		{
			if (config.bindObject is Component comp)
			{
				Action callback = CreateAreaSwitchCallback(config);
				List<Action> unregisterActions = (config.isPop ? config.popUnregisterActions : config.areaBindUnregisterActions);
				AddComponentListener(comp, config.bindMethod, callback, unregisterActions);
			}
		}

		private void InitContainerAreaBind(InputAreaBindConfig config)
		{
			GameObject gameObject = config.bindObject as GameObject;
			if (gameObject == null && config.bindObject is Component component)
			{
				gameObject = component.gameObject;
			}
			if (gameObject == null)
			{
				return;
			}
			Type componentTypeFromContainerType = GetComponentTypeFromContainerType(config.containerComponentType);
			if (componentTypeFromContainerType == null)
			{
				return;
			}
			Action callback = CreateAreaSwitchCallback(config);
			List<Action> unregisterList = (config.isPop ? config.popUnregisterActions : config.areaBindUnregisterActions);
			LList lList = null;
			LScrollRect lScrollRect = null;
			if (config.bindObject is GameObject gameObject2)
			{
				lList = gameObject2.GetComponent<LList>();
				lScrollRect = gameObject2.GetComponent<LScrollRect>();
			}
			else if (config.bindObject is Component component2)
			{
				lList = component2 as LList;
				if (lList == null)
				{
					lList = component2.GetComponent<LList>();
				}
				lScrollRect = component2 as LScrollRect;
				if (lScrollRect == null)
				{
					lScrollRect = component2.GetComponent<LScrollRect>();
				}
			}
			if (lList != null)
			{
				InitLListContainerAreaBind(config, lList, componentTypeFromContainerType, callback, unregisterList);
			}
			else if (lScrollRect != null)
			{
				InitLScrollRectContainerAreaBind(config, lScrollRect, componentTypeFromContainerType, callback, unregisterList);
			}
			else
			{
				BindContainerChildren(gameObject, componentTypeFromContainerType, config.bindMethod, callback, config.componentUnregisterActions, config.boundComponents);
			}
		}

		private void InitLListContainerAreaBind(InputAreaBindConfig config, LList list, Type targetType, Action callback, List<Action> unregisterList)
		{
			Action onLoadComplete = () =>
			{
				ClearComponentBindings(config);
				BindContainerChildren(list.gameObject, targetType, config.bindMethod, callback, config.componentUnregisterActions, config.boundComponents);
			};
			LList lList = list;
			lList.onLoadCompleteHandler = (Action)Delegate.Combine(lList.onLoadCompleteHandler, onLoadComplete);
			unregisterList.Add(() =>
			{
				if ((bool)list)
				{
					LList lList2 = list;
					lList2.onLoadCompleteHandler = (Action)Delegate.Remove(lList2.onLoadCompleteHandler, onLoadComplete);
				}
			});
			if (!list.IsFrameLoading() && list.isLoaded)
			{
				BindContainerChildren(list.gameObject, targetType, config.bindMethod, callback, config.componentUnregisterActions, config.boundComponents);
			}
		}

		private void InitLScrollRectContainerAreaBind(InputAreaBindConfig config, LScrollRect scrollRect, Type targetType, Action callback, List<Action> unregisterList)
		{
			if (!scrollRect.IsReloadingOrRefreshing())
			{
				BindContainerChildren(scrollRect.gameObject, targetType, config.bindMethod, callback, config.componentUnregisterActions, config.boundComponents);
			}
			CellOnUseDelegate cellDelegate = (LTableViewCell cell, bool isStart, bool isReload) =>
			{
				if ((bool)cell)
				{
					BindContainerChildren(cell.gameObject, targetType, config.bindMethod, callback, config.componentUnregisterActions, config.boundComponents);
				}
			};
			LScrollRect lScrollRect = scrollRect;
			lScrollRect.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(lScrollRect.cellOnUseDelegate, cellDelegate);
			unregisterList.Add(() =>
			{
				if ((bool)scrollRect)
				{
					LScrollRect lScrollRect3 = scrollRect;
					lScrollRect3.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(lScrollRect3.cellOnUseDelegate, cellDelegate);
				}
			});
			RefreshCellsFinish refreshFinish = () =>
			{
				if ((bool)scrollRect)
				{
					ClearComponentBindings(config);
					BindContainerChildren(scrollRect.gameObject, targetType, config.bindMethod, callback, config.componentUnregisterActions, config.boundComponents);
				}
			};
			LScrollRect lScrollRect2 = scrollRect;
			lScrollRect2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(lScrollRect2.refreshCellsFinish, refreshFinish);
			unregisterList.Add(() =>
			{
				if ((bool)scrollRect)
				{
					LScrollRect lScrollRect3 = scrollRect;
					lScrollRect3.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(lScrollRect3.refreshCellsFinish, refreshFinish);
				}
			});
		}

		private void BindContainerChildren(GameObject containerObj, Type targetType, int bindMethod, Action callback, List<Action> unregisterList, HashSet<Component> boundComponents)
		{
			Component[] componentsInChildren = containerObj.GetComponentsInChildren(targetType, includeInactive: true);
			if (componentsInChildren == null || componentsInChildren.Length == 0)
			{
				return;
			}
			Component[] array = componentsInChildren;
			foreach (Component component in array)
			{
				if ((object)component != null)
				{
					Component component2 = component;
					if (!boundComponents.Contains(component2) && !UINavigationBinding.NavigationBindingConfig.HasZeroScaleParent(component2.transform) && (!(component2 is ILNavigation iLNavigation) || iLNavigation.ShouldBeManaged()))
					{
						AddComponentListener(component2, bindMethod, callback, unregisterList);
						boundComponents.Add(component2);
					}
				}
			}
		}

		private Type GetComponentTypeFromContainerType(int containerType)
		{
			return containerType switch
			{
				0 => typeof(LButton), 
				1 => typeof(LToggle), 
				2 => typeof(LTabItem), 
				_ => null, 
			};
		}

		private Action CreateAreaSwitchCallback(InputAreaBindConfig config)
		{
			return () =>
			{
				TrySwitchAreaByConfig(config);
			};
		}

		private void ClearComponentAreaBind(InputAreaBindConfig config)
		{
			if (config.areaBindUnregisterActions == null)
			{
				return;
			}
			foreach (Action areaBindUnregisterAction in config.areaBindUnregisterActions)
			{
				areaBindUnregisterAction?.Invoke();
			}
			config.areaBindUnregisterActions.Clear();
			foreach (Action componentUnregisterAction in config.componentUnregisterActions)
			{
				componentUnregisterAction?.Invoke();
			}
			config.componentUnregisterActions.Clear();
			config.boundComponents.Clear();
		}

		private void ClearComponentBindings(InputAreaBindConfig config)
		{
			if (config.componentUnregisterActions == null)
			{
				return;
			}
			foreach (Action componentUnregisterAction in config.componentUnregisterActions)
			{
				componentUnregisterAction?.Invoke();
			}
			config.componentUnregisterActions.Clear();
			config.boundComponents.Clear();
		}

		private void AddComponentListener(Component comp, int bindMethod, Action callback, List<Action> unregisterActions)
		{
			if (!(comp is LButton lButton))
			{
				if (!(comp is LToggle lToggle))
				{
					if (comp is LTabItem lTabItem)
					{
						AddLTabItemListener(lTabItem, bindMethod, callback, unregisterActions);
					}
				}
				else
				{
					AddLToggleListener(lToggle, bindMethod, callback, unregisterActions);
				}
			}
			else
			{
				AddLButtonListener(lButton, bindMethod, callback, unregisterActions);
			}
		}

		private void AddLButtonListener(LButton lButton, int bindMethod, Action callback, List<Action> unregisterActions)
		{
			switch ((ELButtonInputBinderType)bindMethod)
			{
			case ELButtonInputBinderType.onClick:
			{
				UnityAction ua6 = () =>
				{
					callback();
				};
				lButton.onClick.AddListener(ua6);
				unregisterActions.Add(() =>
				{
					if ((bool)lButton)
					{
						lButton.onClick.RemoveListener(ua6);
					}
				});
				break;
			}
			case ELButtonInputBinderType.onDoubleClick:
			{
				UnityAction ua5 = () =>
				{
					callback();
				};
				lButton.onDoubleClick.AddListener(ua5);
				unregisterActions.Add(() =>
				{
					if ((bool)lButton)
					{
						lButton.onDoubleClick.RemoveListener(ua5);
					}
				});
				break;
			}
			case ELButtonInputBinderType.onLongClick:
			{
				UnityAction ua4 = () =>
				{
					callback();
				};
				lButton.onLongClick.AddListener(ua4);
				unregisterActions.Add(() =>
				{
					if ((bool)lButton)
					{
						lButton.onLongClick.RemoveListener(ua4);
					}
				});
				break;
			}
			case ELButtonInputBinderType.onLongPress:
			{
				UnityAction ua3 = () =>
				{
					callback();
				};
				lButton.onLongPress.AddListener(ua3);
				unregisterActions.Add(() =>
				{
					if ((bool)lButton)
					{
						lButton.onLongPress.RemoveListener(ua3);
					}
				});
				break;
			}
			case ELButtonInputBinderType.onPointerEnter:
			{
				UnityAction ua2 = () =>
				{
					callback();
				};
				lButton.onPointerEnter.AddListener(ua2);
				unregisterActions.Add(() =>
				{
					if ((bool)lButton)
					{
						lButton.onPointerEnter.RemoveListener(ua2);
					}
				});
				break;
			}
			case ELButtonInputBinderType.OnPointerLeave:
			{
				UnityAction ua = () =>
				{
					callback();
				};
				lButton.onPointerExit.AddListener(ua);
				unregisterActions.Add(() =>
				{
					if ((bool)lButton)
					{
						lButton.onPointerExit.RemoveListener(ua);
					}
				});
				break;
			}
			}
		}

		private void AddLToggleListener(LToggle lToggle, int bindMethod, Action callback, List<Action> unregisterActions)
		{
			switch ((ELToggleInputBinderType)bindMethod)
			{
			case ELToggleInputBinderType.OnValueChanged:
			{
				UnityAction<bool> ua3 = (bool _) =>
				{
					callback();
				};
				lToggle.onValueChanged.AddListener(ua3);
				unregisterActions.Add(() =>
				{
					if ((bool)lToggle)
					{
						lToggle.onValueChanged.RemoveListener(ua3);
					}
				});
				break;
			}
			case ELToggleInputBinderType.On:
			{
				UnityAction ua2 = () =>
				{
					callback();
				};
				lToggle.on.AddListener(ua2);
				unregisterActions.Add(() =>
				{
					if ((bool)lToggle)
					{
						lToggle.on.RemoveListener(ua2);
					}
				});
				break;
			}
			case ELToggleInputBinderType.Off:
			{
				UnityAction ua = () =>
				{
					callback();
				};
				lToggle.off.AddListener(ua);
				unregisterActions.Add(() =>
				{
					if ((bool)lToggle)
					{
						lToggle.off.RemoveListener(ua);
					}
				});
				break;
			}
			}
		}

		private void AddLTabItemListener(LTabItem lTabItem, int bindMethod, Action callback, List<Action> unregisterActions)
		{
			if (bindMethod != 0)
			{
				return;
			}
			UnityAction ua = () =>
			{
				callback();
			};
			lTabItem.onClick.AddListener(ua);
			unregisterActions.Add(() =>
			{
				if ((bool)lTabItem)
				{
					lTabItem.onClick.RemoveListener(ua);
				}
			});
		}

		private bool HandleLButtonCallback(InputBindConfig inputBindConfig)
		{
			bool result = false;
			if (!IsLButtonEnabled(inputBindConfig))
			{
				return result;
			}
			LButton lButton = inputBindConfig.bindObject as LButton;
			switch ((ELButtonInputBinderType)inputBindConfig.bindMethod)
			{
			case ELButtonInputBinderType.onClick:
				lButton.TryPlayAudio(LTriggerAudioType.CLICK);
				lButton.onClick?.Invoke();
				result = true;
				break;
			case ELButtonInputBinderType.onDoubleClick:
				lButton.TryPlayAudio(LTriggerAudioType.DOUBLE_CLICK);
				lButton.onDoubleClick?.Invoke();
				result = true;
				break;
			case ELButtonInputBinderType.onLongClick:
				lButton.TryPlayAudio(LTriggerAudioType.LONG_CLICK);
				lButton.onLongClick?.Invoke();
				result = true;
				break;
			case ELButtonInputBinderType.onLongPress:
				lButton.TryPlayAudio(LTriggerAudioType.LONG_PRESS);
				lButton.onLongPress?.Invoke();
				result = true;
				break;
			case ELButtonInputBinderType.onPointerEnter:
				lButton.onPointerEnter?.Invoke();
				result = true;
				break;
			case ELButtonInputBinderType.OnPointerLeave:
				lButton.onPointerExit?.Invoke();
				result = true;
				break;
			}
			return result;
		}

		private bool IsLButtonEnabled(InputBindConfig inputBindConfig)
		{
			LButton lButton = inputBindConfig.bindObject as LButton;
			if (!lButton || !parent.inputEnabled || !lButton.interactable)
			{
				return false;
			}
			if (inputBindConfig.invokeWhenInactive)
			{
				return true;
			}
			if (!inputBindConfig.CheckConditions())
			{
				return false;
			}
			bool flag = true;
			flag &= lButton.IsActive();
			float num = 1f;
			Transform transform = lButton.transform;
			while (transform != null)
			{
				if (transform.TryGetComponent<CanvasGroup>(out var component))
				{
					num *= component.alpha;
					if (num <= 0f)
					{
						flag = false;
						break;
					}
				}
				transform = transform.parent;
			}
			return flag & (num > 0.001f);
		}

		private bool HandleLSliderCallback(InputBindConfig inputBindConfig)
		{
			bool result = false;
			if (!IsLSliderEnabled(inputBindConfig))
			{
				return result;
			}
			LSlider lSlider = inputBindConfig.bindObject as LSlider;
			switch ((ELSliderInputBinderType)inputBindConfig.bindMethod)
			{
			case ELSliderInputBinderType.Increase:
				lSlider.SetAutoDeltaValue(1f * lSlider.GamepadStepSize);
				result = true;
				break;
			case ELSliderInputBinderType.Decrease:
				lSlider.SetAutoDeltaValue(-1f * lSlider.GamepadStepSize);
				result = true;
				break;
			case ELSliderInputBinderType.Off:
				lSlider.SetAutoDeltaValue(0f);
				result = true;
				break;
			}
			return result;
		}

		private bool IsLSliderEnabled(InputBindConfig inputBindConfig)
		{
			LSlider lSlider = inputBindConfig.bindObject as LSlider;
			if (!lSlider || !parent.inputEnabled || !lSlider.interactable)
			{
				return false;
			}
			if (inputBindConfig.invokeWhenInactive)
			{
				return true;
			}
			if (!inputBindConfig.CheckConditions())
			{
				return false;
			}
			bool flag = true;
			flag &= lSlider.IsActive();
			float num = 1f;
			Transform transform = lSlider.transform;
			while (transform != null)
			{
				if (transform.TryGetComponent<CanvasGroup>(out var component))
				{
					num *= component.alpha;
					if (num <= 0f)
					{
						flag = false;
						break;
					}
				}
				transform = transform.parent;
			}
			return flag & (num > 0.001f);
		}

		private void ClearLSlider(InputBindConfig inputBindConfig)
		{
			if (inputBindConfig.bindObject is LSlider lSlider)
			{
				lSlider.SetAutoDeltaValue(0f);
			}
		}

		private void InitLTabGroupChildren(InputBindConfig inputBindConfig)
		{
			LTabGroup lTabGroup = inputBindConfig.bindObject as LTabGroup;
			if ((bool)lTabGroup)
			{
				InitLTabGroupLListCacheRefresh(lTabGroup);
				LTabItem[] componentsInChildren = lTabGroup.GetComponentsInChildren<LTabItem>(includeInactive: true);
				int num = ((componentsInChildren.Length == 0) ? (-1) : 0);
				if (!m_LTabGroupCache.ContainsKey(lTabGroup) || !m_LTabGroupCurIdxCache.ContainsKey(lTabGroup) || componentsInChildren.Length == 0 || m_LTabGroupCache.get_Item(lTabGroup).Length == 0 || !Enumerable.SequenceEqual(componentsInChildren, m_LTabGroupCache.get_Item(lTabGroup)) || m_LTabGroupCurIdxCache.get_Item(lTabGroup) != num)
				{
					m_LTabGroupCache.set_Item(lTabGroup, componentsInChildren);
					m_LTabGroupCurIdxCache.set_Item(lTabGroup, num);
				}
			}
		}

		private void ClearLTabGroupCache()
		{
		}

		public void ClearStaticLTabGroupCache()
		{
			InputBindConfig[] array = inputBindConfigs;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].bindObject is LTabGroup key)
				{
					m_LTabGroupCache.Remove(key);
					m_LTabGroupCurIdxCache.Remove(key);
				}
			}
		}

		private bool HandleLTabGroupCallback(InputBindConfig inputBindConfig)
		{
			bool result = false;
			if (!IsLTabGroupEnabled(inputBindConfig))
			{
				return result;
			}
			LTabGroup lTabGroup = inputBindConfig.bindObject as LTabGroup;
			int num = m_LTabGroupCurIdxCache.get_Item(lTabGroup);
			LTabItem[] array = m_LTabGroupCache.get_Item(lTabGroup);
			int num2 = 0;
			LTabItem[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i].gameObject.activeInHierarchy)
				{
					num2++;
				}
			}
			if (num2 == 0)
			{
				return result;
			}
			int num3 = Array.IndexOf(array, lTabGroup.SelectedItem);
			if (num3 >= 0)
			{
				num = num3;
			}
			switch ((ELTabGroupInputBinderType)inputBindConfig.bindMethod)
			{
			case ELTabGroupInputBinderType.onNext:
				num = ((num == num2 - 1) ? num : (num + 1));
				result = true;
				break;
			case ELTabGroupInputBinderType.onPrev:
				num = ((num == 0) ? num : (num - 1));
				result = true;
				break;
			case ELTabGroupInputBinderType.onNextCycle:
				num = ((num != num2 - 1) ? (num + 1) : 0);
				result = true;
				break;
			case ELTabGroupInputBinderType.onPrevCycle:
				num = ((num == 0) ? (num2 - 1) : (num - 1));
				result = true;
				break;
			}
			m_LTabGroupCurIdxCache.set_Item(lTabGroup, num);
			if (num == num3)
			{
				return false;
			}
			LTabItem item = array[num];
			lTabGroup.SelectItemHandle(item);
			return result;
		}

		private GameObject GetLTabGroupBindGameObject(InputIconBindConfig inputIconBindConfig)
		{
			LTabGroup lTabGroup = inputIconBindConfig.bindObject as LTabGroup;
			if (!lTabGroup)
			{
				return null;
			}
			if (!m_LTabGroupCache.TryGetValue(lTabGroup, out var value))
			{
				return null;
			}
			if (value == null || value.Length == 0)
			{
				return null;
			}
			switch ((ELTabGroupInputBinderType)inputIconBindConfig.bindMethod)
			{
			case ELTabGroupInputBinderType.onNext:
			case ELTabGroupInputBinderType.onNextCycle:
				return value.LastOrDefault((LTabItem child) => (bool)child && child.gameObject.activeInHierarchy)?.gameObject;
			case ELTabGroupInputBinderType.onPrev:
			case ELTabGroupInputBinderType.onPrevCycle:
				return value.FirstOrDefault((LTabItem child) => (bool)child && child.gameObject.activeInHierarchy)?.gameObject;
			default:
				return null;
			}
		}

		private bool IsLTabGroupEnabled(InputBindConfig inputBindConfig)
		{
			LTabGroup lTabGroup = inputBindConfig.bindObject as LTabGroup;
			if (!lTabGroup || !parent.inputEnabled)
			{
				return false;
			}
			int num = (m_LTabGroupCurIdxCache.ContainsKey(lTabGroup) ? m_LTabGroupCurIdxCache.get_Item(lTabGroup) : (-1));
			LTabItem[] array = (m_LTabGroupCache.ContainsKey(lTabGroup) ? m_LTabGroupCache.get_Item(lTabGroup) : null);
			if (num < 0 || array == null)
			{
				return false;
			}
			if (inputBindConfig.invokeWhenInactive)
			{
				return true;
			}
			if (!inputBindConfig.CheckConditions())
			{
				return false;
			}
			bool flag = true;
			flag &= lTabGroup.isActiveAndEnabled;
			float num2 = 1f;
			Transform transform = lTabGroup.transform;
			while (transform != null)
			{
				if (transform.TryGetComponent<CanvasGroup>(out var component))
				{
					num2 *= component.alpha;
					if (num2 <= 0f)
					{
						flag = false;
						break;
					}
				}
				transform = transform.parent;
			}
			return flag & (num2 > 0.001f);
		}

		private bool InitLTabGroupIconBindLListRefresh(InputIconBindConfig config, LTabGroup tabGroup)
		{
			bool result = InitLTabGroupLListCacheRefresh(tabGroup);
			LList lList = tabGroup.GetComponent<LList>();
			if ((bool)lList)
			{
				Action onLoadComplete = () =>
				{
					TryRemoveIconBindConfig(config);
					TryAddIconBindConfig(config);
				};
				LList lList2 = lList;
				lList2.onLoadCompleteHandler = (Action)Delegate.Combine(lList2.onLoadCompleteHandler, onLoadComplete);
				m_iconBindUnregisterActions.Add(() =>
				{
					if ((bool)lList)
					{
						LList lList3 = lList;
						lList3.onLoadCompleteHandler = (Action)Delegate.Remove(lList3.onLoadCompleteHandler, onLoadComplete);
					}
				});
			}
			return result;
		}

		private bool InitLTabGroupLListCacheRefresh(LTabGroup tabGroup)
		{
			LList lList = tabGroup.GetComponent<LList>();
			if (!lList)
			{
				return true;
			}
			if (!m_LTabGroupLListCacheRefreshBound.Add(tabGroup))
			{
				if (!lList.IsFrameLoading())
				{
					return lList.isLoaded;
				}
				return false;
			}
			Action onLoadComplete = () =>
			{
				RefreshLTabGroupChildrenCache(tabGroup);
			};
			LList lList2 = lList;
			lList2.onLoadCompleteHandler = (Action)Delegate.Combine(lList2.onLoadCompleteHandler, onLoadComplete);
			m_iconBindUnregisterActions.Add(() =>
			{
				if ((bool)lList)
				{
					LList lList3 = lList;
					lList3.onLoadCompleteHandler = (Action)Delegate.Remove(lList3.onLoadCompleteHandler, onLoadComplete);
				}
				m_LTabGroupLListCacheRefreshBound.Remove(tabGroup);
			});
			if (!lList.IsFrameLoading())
			{
				return lList.isLoaded;
			}
			return false;
		}

		private void RefreshLTabGroupChildrenCache(LTabGroup tabGroup)
		{
			if ((bool)tabGroup)
			{
				m_LTabGroupCache.set_Item(tabGroup, tabGroup.GetComponentsInChildren<LTabItem>(includeInactive: false));
				int value = ((m_LTabGroupCache.get_Item(tabGroup).Length == 0) ? (-1) : 0);
				m_LTabGroupCurIdxCache.set_Item(tabGroup, value);
			}
		}

		private void TryRemoveIconBindConfig(InputIconBindConfig config)
		{
			LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)config, LuaCallMode.Self);
			GameObject iconBindGameObject = GetIconBindGameObject(config);
			if (!iconBindGameObject)
			{
				return;
			}
			for (int i = 0; i < iconBindGameObject.transform.childCount; i++)
			{
				Transform child = iconBindGameObject.transform.GetChild(i);
				if (child.name.StartsWith("partShortKey"))
				{
					UnityEngine.Object.Destroy(child.gameObject);
				}
			}
		}

		private bool HandleLToggleCallback(InputBindConfig inputBindConfig)
		{
			bool result = false;
			if (!IsLToggleEnabled(inputBindConfig))
			{
				return result;
			}
			LToggle lToggle = inputBindConfig.bindObject as LToggle;
			switch ((ELToggleInputBinderType)inputBindConfig.bindMethod)
			{
			case ELToggleInputBinderType.OnValueChanged:
				lToggle.OnSubmit(null);
				result = true;
				break;
			case ELToggleInputBinderType.On:
				lToggle.TryPlayDownAudio();
				lToggle.Set(value: true);
				result = true;
				break;
			case ELToggleInputBinderType.Off:
				lToggle.TryPlayDownAudio();
				lToggle.Set(value: false);
				result = true;
				break;
			}
			return result;
		}

		private bool IsLToggleEnabled(InputBindConfig inputBindConfig)
		{
			LToggle lToggle = inputBindConfig.bindObject as LToggle;
			if (!lToggle || !parent.inputEnabled || !lToggle.interactable)
			{
				return false;
			}
			if (inputBindConfig.invokeWhenInactive)
			{
				return true;
			}
			if (!inputBindConfig.CheckConditions())
			{
				return false;
			}
			bool flag = true;
			flag &= lToggle.IsActive();
			float num = 1f;
			Transform transform = lToggle.transform;
			while (transform != null)
			{
				if (transform.TryGetComponent<CanvasGroup>(out var component))
				{
					num *= component.alpha;
					if (num <= 0f)
					{
						flag = false;
						break;
					}
				}
				transform = transform.parent;
			}
			return flag & (num > 0.001f);
		}

		private void InitLToggleGroupChildren(InputBindConfig inputBindConfig)
		{
			LToggleGroup lToggleGroup = inputBindConfig.bindObject as LToggleGroup;
			if ((bool)lToggleGroup && !m_LToggleGroupCache.ContainsKey(lToggleGroup))
			{
				LToggle[] componentsInChildren = lToggleGroup.GetComponentsInChildren<LToggle>();
				int value = ((componentsInChildren.Length == 0) ? (-1) : 0);
				m_LToggleGroupCache.set_Item(lToggleGroup, componentsInChildren);
				m_LToggleGroupCurIdxCache.set_Item(lToggleGroup, value);
			}
		}

		private void ClearLToggleGroupCache()
		{
			m_LToggleGroupCache.Clear();
			m_LToggleGroupCurIdxCache.Clear();
		}

		private bool HandleLToggleGroupCallback(InputBindConfig inputBindConfig)
		{
			bool flag = false;
			if (!IsLToggleGroupEnabled(inputBindConfig))
			{
				return flag;
			}
			LToggleGroup lToggleGroup = inputBindConfig.bindObject as LToggleGroup;
			int num = m_LToggleGroupCurIdxCache.get_Item(lToggleGroup);
			LToggle[] array = m_LToggleGroupCache.get_Item(lToggleGroup);
			bool flag2 = false;
			switch ((ELToggleGroupInputBinderType)inputBindConfig.bindMethod)
			{
			case ELToggleGroupInputBinderType.onNext:
				flag = lToggleGroup.SwitchToggle(toNext: true, isCycle: false);
				if (!flag)
				{
					num = ((num == array.Length - 1) ? num : (num + 1));
					flag2 = true;
					flag = true;
				}
				break;
			case ELToggleGroupInputBinderType.onPrev:
				flag = lToggleGroup.SwitchToggle(toNext: false, isCycle: false);
				if (!flag)
				{
					num = ((num == 0) ? num : (num - 1));
					flag2 = true;
					flag = true;
				}
				break;
			case ELToggleGroupInputBinderType.onNextCycle:
				flag = lToggleGroup.SwitchToggle(toNext: true, isCycle: true);
				if (!flag)
				{
					num = ((num != array.Length - 1) ? (num + 1) : 0);
					flag2 = true;
					flag = true;
				}
				break;
			case ELToggleGroupInputBinderType.onPrevCycle:
				flag = lToggleGroup.SwitchToggle(toNext: false, isCycle: true);
				if (!flag)
				{
					num = ((num == 0) ? (array.Length - 1) : (num - 1));
					flag2 = true;
					flag = true;
				}
				break;
			}
			if (flag2)
			{
				LToggle lToggle = array[num];
				if (lToggle != null && !lToggle.isOn)
				{
					lToggle.OnSubmit(null);
				}
			}
			else
			{
				num = lToggleGroup.GetIndexOfToggleIsOn();
			}
			m_LToggleGroupCurIdxCache.set_Item(lToggleGroup, num);
			return flag;
		}

		private GameObject GetLToggleGroupBindGameObject(InputIconBindConfig inputIconBindConfig)
		{
			LToggleGroup lToggleGroup = inputIconBindConfig.bindObject as LToggleGroup;
			if (!lToggleGroup)
			{
				return null;
			}
			if (!m_LToggleGroupCache.TryGetValue(lToggleGroup, out var value))
			{
				return null;
			}
			if (value == null || value.Length == 0)
			{
				return null;
			}
			LToggle lToggle;
			switch ((ELToggleGroupInputBinderType)inputIconBindConfig.bindMethod)
			{
			case ELToggleGroupInputBinderType.onNext:
			case ELToggleGroupInputBinderType.onNextCycle:
				lToggle = value[^1];
				break;
			case ELToggleGroupInputBinderType.onPrev:
			case ELToggleGroupInputBinderType.onPrevCycle:
				lToggle = value[0];
				break;
			default:
				lToggle = null;
				break;
			}
			LToggle lToggle2 = lToggle;
			if (!lToggle2)
			{
				return null;
			}
			return lToggle2.gameObject;
		}

		private bool IsLToggleGroupEnabled(InputBindConfig inputBindConfig)
		{
			LToggleGroup lToggleGroup = inputBindConfig.bindObject as LToggleGroup;
			if (!lToggleGroup || !parent.inputEnabled)
			{
				return false;
			}
			int valueOrDefault = m_LToggleGroupCurIdxCache.GetValueOrDefault(lToggleGroup, -1);
			LToggle[] array = (m_LToggleGroupCache.TryGetValue(lToggleGroup, out var value) ? value : null);
			if (valueOrDefault < 0 || array == null)
			{
				return false;
			}
			if (inputBindConfig.invokeWhenInactive)
			{
				return true;
			}
			if (!inputBindConfig.CheckConditions())
			{
				return false;
			}
			bool flag = true;
			flag &= lToggleGroup.isActiveAndEnabled;
			float num = 1f;
			Transform transform = lToggleGroup.transform;
			while (transform != null)
			{
				if (transform.TryGetComponent<CanvasGroup>(out var component))
				{
					num *= component.alpha;
					if (num <= 0f)
					{
						flag = false;
						break;
					}
				}
				transform = transform.parent;
			}
			return flag & (num > 0.001f);
		}

		public void SetScrollRectTransform(RectTransform rect)
		{
			m_ScrollRectTransform = rect;
		}

		private void InitRStickScroll()
		{
			InputManager.AddAxisListener(InputManager.EInputAxisType.ECommonScrollText, HandleOnScroll);
			InputManager.AddAxisListener(InputManager.EInputAxisType.EGamepadUI_Navigate, HandleOnNavigate);
			if (!m_ScrollRectTransform)
			{
				return;
			}
			m_ScrollRect = m_ScrollRectTransform.GetComponentInParent<LScrollRect>(includeInactive: true);
			if (m_ScrollRect != null)
			{
				m_ScrollRectTransform = m_ScrollRect.content;
				if (!m_ScrollRect.FirstFrameLoader.enabled || !m_ScrollRect.IsReloadingOrRefreshing())
				{
					LSelectable[] componentsInChildren = m_ScrollRect.GetComponentsInChildren<LSelectable>(includeInactive: true);
					BindLScrollRectCell(componentsInChildren);
				}
				m_cellOnUseDelegate = (LTableViewCell cell, bool isStart, bool isReload) =>
				{
					LSelectable[] componentsInChildren3 = m_ScrollRect.GetComponentsInChildren<LSelectable>(includeInactive: true);
					BindLScrollRectCell(componentsInChildren3, cell);
				};
				LScrollRect scrollRect = m_ScrollRect;
				scrollRect.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(scrollRect.cellOnUseDelegate, m_cellOnUseDelegate);
			}
			m_ScrollView = m_ScrollRectTransform.GetComponent<LScrollView>();
			if (!m_ScrollView)
			{
				m_ScrollView = m_ScrollRectTransform.GetComponentInParent<LScrollView>(includeInactive: true);
			}
			if ((bool)m_ScrollView)
			{
				m_ScrollRectTransform = m_ScrollView.content;
				LSelectable[] componentsInChildren2 = m_ScrollView.GetComponentsInChildren<LSelectable>(includeInactive: true);
				BindLScrollViewLSelectable(componentsInChildren2);
			}
		}

		private void ClearRStickScroll()
		{
			if ((bool)m_ScrollRect)
			{
				LScrollRect scrollRect = m_ScrollRect;
				scrollRect.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(scrollRect.cellOnUseDelegate, m_cellOnUseDelegate);
				foreach (KeyValuePair<LSelectable, UnityAction> item in m_SelectableOnSelectMap)
				{
					item.Key.onSelected.RemoveListener(item.Value);
				}
				m_SelectableOnSelectMap.Clear();
				m_ScrollRect = null;
			}
			if ((bool)m_ScrollView)
			{
				foreach (KeyValuePair<LSelectable, UnityAction> item2 in m_SelectableOnSelectMap)
				{
					item2.Key.onSelected.RemoveListener(item2.Value);
				}
				m_SelectableOnSelectMap.Clear();
				m_ScrollView = null;
			}
			InputManager.RemoveAxisListener(InputManager.EInputAxisType.ECommonScrollText, HandleOnScroll);
			InputManager.RemoveAxisListener(InputManager.EInputAxisType.EGamepadUI_Navigate, HandleOnNavigate);
			m_CurScrollVal = 0f;
			m_IsRStickAuthorized = true;
			m_RawNavigateAxis = Vector2.zero;
		}

		private void HandleRStickUpdate()
		{
			if (!parent || !parent.m_InputEnabled || !parent.enableRStickScroll || !m_ScrollRectTransform || !m_ScrollRectTransform.gameObject.activeInHierarchy)
			{
				return;
			}
			if (parent.useLeftStickScroll)
			{
				Gamepad gamepad = InputManager.GetCurrentDevice(includeVirtualMouse: false) as Gamepad;
				SetScrollAxis((InputManager.IsEnableGamePad && gamepad != null) ? gamepad.leftStick.ReadValue() : Vector2.zero);
			}
			else if (CheckAndResolveNavigateConflict())
			{
				return;
			}
			if ((bool)m_ScrollRect)
			{
				LScrollbar scrollbar = m_ScrollRect.scrollbar;
				if ((bool)scrollbar && !scrollbar.gameObject.activeInHierarchy)
				{
					return;
				}
			}
			else if ((bool)m_ScrollView)
			{
				Scrollbar scrollbar2 = ((m_ScrollView.ContentLayoutMode == LScrollView.ViewLayout.HORIZONTAL) ? m_ScrollView.horizontalScrollbar : m_ScrollView.verticalScrollbar);
				if ((bool)scrollbar2 && !scrollbar2.gameObject.activeInHierarchy)
				{
					return;
				}
			}
			if (Mathf.Abs(m_CurScrollVal) == 0f)
			{
				return;
			}
			float num = m_CurScrollVal * Time.deltaTime * 1000f * m_ScrollSpeed;
			Vector2 anchoredPosition = m_ScrollRectTransform.anchoredPosition;
			if ((bool)m_ScrollRect || (bool)m_ScrollView)
			{
				bool flag = true;
				if ((bool)m_ScrollRect)
				{
					if (!m_ScrollRect.enabled)
					{
						return;
					}
					flag = m_ScrollRect.direction == LScrollRect.Direction.Horizontal;
					if (m_ScrollRect.direction == LScrollRect.Direction.Horizontal)
					{
						anchoredPosition.x += num;
					}
					else
					{
						anchoredPosition.y += num;
					}
				}
				else
				{
					if (!m_ScrollView.enabled)
					{
						return;
					}
					flag = m_ScrollView.ContentLayoutMode == LScrollView.ViewLayout.HORIZONTAL;
					switch (m_ScrollView.ContentLayoutMode)
					{
					case LScrollView.ViewLayout.DEFAULT:
						return;
					case LScrollView.ViewLayout.VERTICAL:
						if (!m_ScrollView.vertical)
						{
							return;
						}
						anchoredPosition.y += num;
						break;
					case LScrollView.ViewLayout.HORIZONTAL:
						if (!m_ScrollView.horizontal)
						{
							return;
						}
						anchoredPosition.x += num;
						break;
					default:
						throw new ArgumentOutOfRangeException();
					}
				}
				m_ScrollRectTransform.anchoredPosition = anchoredPosition;
				if (!m_CurSelectable)
				{
					return;
				}
				RectTransform target = m_CurSelectable.transform as RectTransform;
				RectTransform viewport = (m_ScrollRect ? m_ScrollRect.viewport : m_ScrollView.viewport);
				RectVisibleEdges visibleInViewport = target.GetVisibleInViewport(viewport);
				if (visibleInViewport == RectVisibleEdges.All)
				{
					return;
				}
				if (flag)
				{
					if (num < 0f)
					{
						if ((visibleInViewport & RectVisibleEdges.Left) != RectVisibleEdges.Left)
						{
							m_CurSelectable.FindSelectableOnRight()?.Select();
						}
					}
					else if ((visibleInViewport & RectVisibleEdges.Right) != RectVisibleEdges.Right)
					{
						m_CurSelectable.FindSelectableOnLeft()?.Select();
					}
				}
				else if (num < 0f)
				{
					if ((visibleInViewport & RectVisibleEdges.Bottom) != RectVisibleEdges.Bottom)
					{
						m_CurSelectable.FindSelectableOnUp()?.Select();
					}
				}
				else if ((visibleInViewport & RectVisibleEdges.Top) != RectVisibleEdges.Top)
				{
					m_CurSelectable.FindSelectableOnDown()?.Select();
				}
			}
			else
			{
				anchoredPosition.y += num;
				m_ScrollRectTransform.anchoredPosition = anchoredPosition;
			}
		}

		private void HandleOnScroll(Vector2 axis)
		{
			if (!parent || !parent.useLeftStickScroll)
			{
				SetScrollAxis(axis);
			}
		}

		private void SetScrollAxis(Vector2 axis)
		{
			float defaultDeadzoneMin = InputSystem.settings.defaultDeadzoneMin;
			if ((bool)m_ScrollRect)
			{
				float num = ((m_ScrollRect.direction == LScrollRect.Direction.Horizontal) ? (0f - axis.x) : (0f - axis.y));
				m_CurScrollVal = ((Mathf.Abs(num) > defaultDeadzoneMin) ? num : 0f);
			}
			else if ((bool)m_ScrollView)
			{
				switch (m_ScrollView.ContentLayoutMode)
				{
				case LScrollView.ViewLayout.VERTICAL:
					m_CurScrollVal = ((Mathf.Abs(axis.y) > defaultDeadzoneMin) ? (0f - axis.y) : 0f);
					break;
				case LScrollView.ViewLayout.HORIZONTAL:
					m_CurScrollVal = ((Mathf.Abs(axis.x) > defaultDeadzoneMin) ? (0f - axis.x) : 0f);
					break;
				default:
					throw new ArgumentOutOfRangeException();
				case LScrollView.ViewLayout.DEFAULT:
					break;
				}
			}
			else
			{
				m_CurScrollVal = ((Mathf.Abs(axis.y) > defaultDeadzoneMin) ? (0f - axis.y) : 0f);
			}
		}

		private void HandleOnNavigate(Vector2 axis)
		{
			m_RawNavigateAxis = axis;
		}

		private bool CheckAndResolveNavigateConflict()
		{
			if (Mathf.Abs(m_RawNavigateAxis.x) > 0f || Mathf.Abs(m_RawNavigateAxis.y) > 0f)
			{
				m_IsRStickAuthorized = false;
				return true;
			}
			if (!m_IsRStickAuthorized)
			{
				if (Mathf.Abs(m_CurScrollVal) == 0f)
				{
					m_IsRStickAuthorized = true;
				}
				return true;
			}
			return false;
		}

		private void BindLScrollRectCell(LSelectable[] selectables, LTableViewCell parentCell = null)
		{
			foreach (LSelectable sel in selectables)
			{
				if ((bool)(parentCell ? parentCell : sel.GetComponentInParent<LTableViewCell>()))
				{
					if (m_SelectableOnSelectMap.TryGetValue(sel, out var value))
					{
						sel.onSelected.RemoveListener(value);
					}
					UnityAction unityAction = () =>
					{
						m_CurSelectable = sel;
					};
					sel.onSelected.AddListener(unityAction);
					m_SelectableOnSelectMap.set_Item(sel, unityAction);
				}
			}
		}

		private void BindLScrollViewLSelectable(LSelectable[] selectables)
		{
			foreach (LSelectable sel in selectables)
			{
				if (m_SelectableOnSelectMap.TryGetValue(sel, out var value))
				{
					sel.onSelected.RemoveListener(value);
				}
				UnityAction unityAction = () =>
				{
					m_CurSelectable = sel;
				};
				sel.onSelected.AddListener(unityAction);
				m_SelectableOnSelectMap.set_Item(sel, unityAction);
			}
		}
	}

	public delegate bool InputIconBindCondition(string areaName, EIconInputType iconInputType, string iconKeyName);

	private readonly struct InputIconBindConditionKey(string areaName, EIconInputType iconInputType, string iconKeyName) : IEquatable<InputIconBindConditionKey>
	{
		private readonly string m_AreaName = areaName ?? string.Empty;

		private readonly EIconInputType m_IconInputType = iconInputType;

		private readonly string m_IconKeyName = iconKeyName ?? string.Empty;

		public bool Equals(InputIconBindConditionKey other)
		{
			if (string.Equals(m_AreaName, other.m_AreaName, StringComparison.Ordinal) && m_IconInputType == other.m_IconInputType)
			{
				return string.Equals(m_IconKeyName, other.m_IconKeyName, StringComparison.Ordinal);
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is InputIconBindConditionKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(m_AreaName, m_IconInputType, m_IconKeyName);
		}
	}

	[Serializable]
	public class FocusLockConfig
	{
		public GameObject focusObject;

		public bool dynamicFocusLock;

		public UnityEngine.Object bindObject;

		public int bindMethod;

		public bool checkNoneNavigation;

		[NonSerialized]
		public Delegate CachedCallback;
	}

	[InputBinder(typeof(LToggle))]
	public enum ELToggleInputBinderType
	{
		On,
		Off,
		OnValueChanged
	}

	[InputBinder(typeof(LSlider))]
	public enum ELSliderInputBinderType
	{
		Increase,
		Decrease,
		Off
	}

	public bool m_IsPage = true;

	public bool m_IsDisableByOtherPageOpen = true;

	public bool m_IsBanDefaultEsc;

	public string m_ModuleName;

	public bool m_UseSpecifiedHostPage;

	public string m_SpecifiedHostPageName;

	public bool m_IsInputBindDisabled;

	public InputBindConfig[] m_InputBindConfigs;

	public bool m_IsInputIconBindDisabled;

	public InputIconBindConfig[] m_InputIconBindConfigs;

	public bool m_IsActiveControlDisabled;

	public ActiveControlConfig[] m_ActiveControlConfigs;

	private bool m_InputEnabled;

	private bool m_IsRStickScrollEnabled = true;

	private bool m_InputIconEnabled;

	private bool m_Initialized;

	private bool m_IsGamepadRuntimeInitialized;

	private bool m_CachedInputEnabled;

	private bool m_IsDisabledByOtherPage;

	private bool m_isAppQuitting;

	public const string DEFAULT_AREA_NAME = "Default";

	public const string NONE_GRP_NAME = "None";

	public string m_FirstAreaName = "Default";

	public string m_DefaultAreaName = "Default";

	public bool m_ShouldPushDefaultArea = true;

	public List<BindAreaConfig> m_BindingAreaConfigs = new List<BindAreaConfig>();

	public InputAreaBindConfig[] m_InputAreaBindConfigs;

	public AreaBindConfig[] m_areaBindConfigs;

	public string m_BottomCutsGroupInitName;

	public string m_BottomCutsGroupClearName;

	public bool m_IsShowVirtualMouse;

	public bool m_CanControlVirtualMouse;

	public bool m_IsBanDefaultAreaPop;

	private BindAreaConfig m_DefaultBindingAreaConfig;

	private readonly Dictionary<InputIconBindConditionKey, List<InputIconBindCondition>> m_inputIconBindConditions = new Dictionary<InputIconBindConditionKey, List<InputIconBindCondition>>();

	[SerializeField]
	private bool m_isNoListenControlChange;

	[SerializeField]
	private BottomGamepadCutsGroup[] m_groups;

	[SerializeField]
	private bool m_initNoShow;

	private bool m_isBottomGamepadCutsActiveActive;

	public FocusLockConfig[] focusConfigs;

	private GameObject m_previousSelection;

	private List<LSelectable> m_selectables = new List<LSelectable>();

	private bool m_isFocusLockActive;

	private GameObject m_currentSelection;

	private string m_OwnerPageName;

	[SerializeField]
	private RectTransform m_ScrollRectTransform;

	[SerializeField]
	[Range(0.1f, 10f)]
	private float m_ScrollSpeed = 1f;

	public bool hasInputBindConfigs
	{
		get
		{
			if (m_InputBindConfigs != null)
			{
				return m_InputBindConfigs.Length != 0;
			}
			return false;
		}
	}

	public bool inputEnabled
	{
		get
		{
			return m_InputEnabled;
		}
		set
		{
			m_InputEnabled = value;
		}
	}

	public bool enableRStickScroll
	{
		get
		{
			return m_IsRStickScrollEnabled;
		}
		set
		{
			m_IsRStickScrollEnabled = value;
		}
	}

	public bool inputIconEnabled
	{
		get
		{
			return m_InputIconEnabled;
		}
		set
		{
			m_InputIconEnabled = value;
			BindAreaConfig currentArea = GetCurrentArea();
			if (currentArea != null)
			{
				currentArea.isInputIconBindDisabled = !m_InputIconEnabled;
			}
			currentArea?.ClearIconBindConfigs();
			if (m_InputIconEnabled)
			{
				currentArea?.InitIconBindConfigs();
			}
		}
	}

	public string runtimePageName { get; set; }

	public string OwnerPageName => m_OwnerPageName;

	public bool useLeftStickScroll { get; set; }

	public event Action OnInitFinished;

	private void FocusLockActive()
	{
		if (focusConfigs == null || focusConfigs.Length == 0)
		{
			return;
		}
		InputManager.AddKeyListener(EInputKeyType.EBack, BackPress);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnFocusLockControlSchemeChange);
		FocusLockConfig[] array = focusConfigs;
		foreach (FocusLockConfig focusLockConfig in array)
		{
			if (focusLockConfig.dynamicFocusLock || focusLockConfig.bindObject == null)
			{
				continue;
			}
			UnityEngine.Object bindObject = focusLockConfig.bindObject;
			if (!(bindObject is LButton))
			{
				if (bindObject is LToggle)
				{
					RegisterLToggleCallback(focusLockConfig);
				}
			}
			else
			{
				RegisterLButtonCallback(focusLockConfig);
			}
		}
	}

	private void FocusLockDeActive()
	{
		if (focusConfigs.Length == 0)
		{
			return;
		}
		FocusLockConfig[] array = focusConfigs;
		foreach (FocusLockConfig focusLockConfig in array)
		{
			if (focusLockConfig.dynamicFocusLock)
			{
				continue;
			}
			UnityEngine.Object bindObject = focusLockConfig.bindObject;
			if (!(bindObject is LButton))
			{
				if (bindObject is LToggle)
				{
					UnregisterLToggleCallback(focusLockConfig);
				}
			}
			else
			{
				UnregisterLButtonCallback(focusLockConfig);
			}
		}
		UnLock();
		InputManager.RemoveKeyListener(EInputKeyType.EBack, BackPress);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnFocusLockControlSchemeChange);
	}

	private void BottomGamepadCutsActive()
	{
		string text = (m_IsPage ? runtimePageName : m_ModuleName);
		if (string.IsNullOrEmpty(text) || (!BottomGamepadCutsDataAsset.TryGetPageEntry(text, out var entry) && (m_groups.Length == 0 || !RuntimeMigrate(text, out entry))))
		{
			return;
		}
		PageBottonGamepadCutsOptions pageBottonGamepadCutsOptions = BuildOptionsFromDataAsset(entry);
		pageBottonGamepadCutsOptions.initNoShow |= GetCurrentArea() == null;
		if (pageBottonGamepadCutsOptions.paramDic.Count != 0)
		{
			Page page = UIManager.GetPage("pageBottomGamepadCuts");
			if (!(page is PageBottomGamepadCuts pageBottomGamepadCuts) || !page.bOpen)
			{
				UIManager.Open("pageBottomGamepadCuts", pageBottonGamepadCutsOptions);
			}
			else
			{
				pageBottomGamepadCuts.SetOptions(pageBottonGamepadCutsOptions);
				pageBottomGamepadCuts.RefreshData();
			}
			m_isBottomGamepadCutsActiveActive = true;
		}
	}

	private void BottomGamepadCutsDeActive()
	{
		if (m_isBottomGamepadCutsActiveActive && UIManager.GetPage("pageBottomGamepadCuts") is PageBottomGamepadCuts pageBottomGamepadCuts)
		{
			string moduleOrPageName = (m_IsPage ? runtimePageName : m_ModuleName);
			string changeModuleOrPageName = UIManager.GetTopPage(EUIGroup.Stack)?.name;
			pageBottomGamepadCuts.ClearData(moduleOrPageName, changeModuleOrPageName);
		}
	}

	private void OnEnable()
	{
		m_IsDisabledByOtherPage = false;
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.RegisterEvent(EUIStatus.Hide, OnPageHide);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		if (!m_IsPage && !string.IsNullOrEmpty(runtimePageName))
		{
			Init();
		}
		FocusLockActive();
		if (!m_IsActiveControlDisabled)
		{
			ActiveControlConfig[] activeControlConfigs = m_ActiveControlConfigs;
			if (activeControlConfigs != null && activeControlConfigs.Length > 0)
			{
				RefreshActiveControlObjects();
			}
		}
	}

	private void OnDisable()
	{
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnPageHide);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		Clear();
		FocusLockDeActive();
	}

	private void OnDestroy()
	{
		if (!m_isAppQuitting)
		{
			m_BindingAreaConfigs.ForEach((BindAreaConfig e) =>
			{
				e.ClearStaticLTabGroupCache();
			});
			if (!m_IsPage)
			{
				UIPageAreaStateMachine.instance.RemoveModuleInputFromCachedStates(this);
			}
			UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
			UIManager.UnregisterEvent(EUIStatus.Hide, OnPageHide);
			UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
			if (!m_IsPage)
			{
				InputManager.SetGamepadUIInputMap(m_ModuleName, isEnable: false);
			}
			Clear();
			FocusLockDeActive();
		}
	}

	private void OnApplicationQuit()
	{
		m_isAppQuitting = true;
	}

	private void Update()
	{
		foreach (BindAreaConfig bindingAreaConfig in m_BindingAreaConfigs)
		{
			bindingAreaConfig.Update();
		}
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
			if (m_IsDisableByOtherPageOpen && m_Initialized && (inputEnabled || !m_IsGamepadRuntimeInitialized) && !UIManager.gamepadConfigMap.IsIgnorePage(text) && IsDisableInputNeeded(text))
			{
				if (m_IsGamepadRuntimeInitialized)
				{
					m_CachedInputEnabled = inputEnabled;
					inputEnabled = false;
				}
				m_IsDisabledByOtherPage = true;
			}
		}
		else
		{
			m_IsDisabledByOtherPage = false;
			Init();
		}
	}

	private void OnPageHide(EUIStatus id, VarList args)
	{
		string lifecyclePageName = GetLifecyclePageName();
		if (!string.IsNullOrEmpty(lifecyclePageName))
		{
			string text = args.GetString(0);
			if (!text.Equals(lifecyclePageName, StringComparison.CurrentCultureIgnoreCase))
			{
				TryRestoreInputWhenOtherPageHides(text);
			}
			else
			{
				Clear();
			}
		}
	}

	private void OnPageClosed(EUIStatus id, VarList args)
	{
		string lifecyclePageName = GetLifecyclePageName();
		if (!string.IsNullOrEmpty(lifecyclePageName))
		{
			string text = args.GetString(0);
			if (text.Equals(lifecyclePageName, StringComparison.CurrentCultureIgnoreCase))
			{
				Clear();
			}
			else
			{
				TryRestoreInputWhenOtherPageHides(text);
			}
		}
	}

	private void TryRestoreInputWhenOtherPageHides(string hidingPageName)
	{
		if (!m_IsDisableByOtherPageOpen || !m_Initialized || UIManager.gamepadConfigMap.IsIgnorePage(hidingPageName))
		{
			return;
		}
		string lifecyclePageName = GetLifecyclePageName();
		if ((!GamepadBindingHostPageUtility.ShouldRestoreInputWhenOtherPageHides(lifecyclePageName, hidingPageName) && UIManager.GetPageConfig(lifecyclePageName).group != EUIGroup.Freedom) || !m_IsDisabledByOtherPage)
		{
			return;
		}
		m_IsDisabledByOtherPage = false;
		if (m_IsGamepadRuntimeInitialized)
		{
			inputEnabled = m_CachedInputEnabled;
			if (m_IsPage)
			{
				InputManager.SetGamepadUIInputMap(lifecyclePageName, isEnable: true);
			}
		}
		else
		{
			InitGamepadRuntime();
		}
	}

	private void Init()
	{
		if (!m_Initialized)
		{
			InitBindingAreaConfigs();
			m_Initialized = true;
			InitGamepadRuntime();
			OnInitFinished?.Invoke();
		}
	}

	private void InitGamepadRuntime()
	{
		if (m_Initialized && !m_IsGamepadRuntimeInitialized && !m_IsDisabledByOtherPage && InputManager.IsEnableGamePad)
		{
			m_IsGamepadRuntimeInitialized = true;
			EUIStatus pageStatus = UIManager.GetPageStatus("pageBottomGamepadCuts");
			if (pageStatus == EUIStatus.None || pageStatus == EUIStatus.Closed)
			{
				UIManager.Open("pageBottomGamepadCuts");
			}
			if (!m_IsPage)
			{
				InputManager.SetGamepadUIInputMap(m_ModuleName, isEnable: true);
			}
			m_InputIconEnabled = true;
			inputEnabled = true;
			BottomGamepadCutsActive();
			BindAreaConfig bindAreaConfig = GetCurrentArea();
			if (bindAreaConfig == null && !m_IsPage && UIPageAreaStateMachine.instance.StackCount == 0 && m_BindingAreaConfigs.Count > 0)
			{
				bindAreaConfig = FindAreaByName(m_DefaultAreaName) ?? m_BindingAreaConfigs.get_Item(0);
			}
			bindAreaConfig?.Init();
		}
	}

	private void Clear()
	{
		if (m_Initialized)
		{
			if (m_IsGamepadRuntimeInitialized && !m_IsPage)
			{
				InputManager.SetGamepadUIInputMap(m_ModuleName, isEnable: false);
			}
			inputEnabled = false;
			if (m_IsGamepadRuntimeInitialized)
			{
				BottomGamepadCutsDeActive();
			}
			ClearBindingAreaConfigs();
			m_IsGamepadRuntimeInitialized = false;
			m_Initialized = false;
		}
	}

	public void OnNavAreaChange()
	{
	}

	public void ResetData()
	{
		Clear();
		Init();
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshActiveControlObjects();
		if (InputManager.IsEnableGamePad)
		{
			InitGamepadRuntime();
		}
	}

	public void RefreshActiveControlObjects()
	{
		if (m_IsActiveControlDisabled || m_ActiveControlConfigs == null)
		{
			return;
		}
		ActiveControlConfig[] activeControlConfigs = m_ActiveControlConfigs;
		foreach (ActiveControlConfig activeControlConfig in activeControlConfigs)
		{
			if (activeControlConfig.bindObject != null)
			{
				bool active = true;
				switch (activeControlConfig.controlType)
				{
				case EActiveControlType.HideForKeyboard:
					active = InputManager.IsEnableGamePad;
					break;
				case EActiveControlType.HideForGamePad:
					active = !InputManager.IsEnableGamePad;
					break;
				case EActiveControlType.HideForGamePadMobile:
					active = !InputManager.IsEnableGamePad || !AppConfigManager.IsMobilePlatformForUI;
					break;
				case EActiveControlType.HideForNotGamePadMobile:
					active = InputManager.IsEnableGamePad || !AppConfigManager.IsMobilePlatformForUI;
					break;
				case EActiveControlType.HideForGamePadOrMobile:
					active = !InputManager.IsEnableGamePad && !AppConfigManager.IsMobilePlatformForUI;
					break;
				}
				activeControlConfig.bindObject.SetActive(active);
			}
		}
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
		}
	}

	private bool IsDisableInputNeeded(string newShowedPageName)
	{
		bool flag = true;
		string lifecyclePageName = GetLifecyclePageName();
		if (string.IsNullOrEmpty(lifecyclePageName))
		{
			return flag;
		}
		PageConfig pageConfig = UIManager.GetPageConfig(lifecyclePageName);
		if (pageConfig.group == EUIGroup.Stack)
		{
			Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
			flag = topPage == null || !lifecyclePageName.Equals(topPage.name, StringComparison.OrdinalIgnoreCase);
			if (flag && topPage != null)
			{
				string value = GamepadBindingHostPageUtility.TryGetHostPageName(topPage);
				if (!string.IsNullOrEmpty(value) && lifecyclePageName.Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
				}
			}
		}
		else if (pageConfig.group == EUIGroup.Freedom)
		{
			flag = UIManager.GetPageConfig(newShowedPageName).group != EUIGroup.Freedom;
		}
		return flag;
	}

	public void RestoreInputEnabled()
	{
		m_IsDisabledByOtherPage = false;
		m_CachedInputEnabled = true;
		if (m_Initialized)
		{
			if (!m_IsGamepadRuntimeInitialized)
			{
				InitGamepadRuntime();
			}
			else
			{
				inputEnabled = true;
			}
		}
	}

	private void InitBindingAreaConfigs()
	{
		foreach (BindAreaConfig bindingAreaConfig in m_BindingAreaConfigs)
		{
			bindingAreaConfig.parent = this;
			bindingAreaConfig.InitRuntimeAreaBindNames();
		}
		if (m_DefaultBindingAreaConfig == null)
		{
			m_DefaultBindingAreaConfig = new BindAreaConfig
			{
				areaName = m_FirstAreaName,
				inputBindConfigs = m_InputBindConfigs,
				isInputBindDisabled = m_IsInputBindDisabled,
				inputIconBindConfigs = m_InputIconBindConfigs,
				isInputIconBindDisabled = m_IsInputIconBindDisabled,
				inputAreaBindConfigs = m_InputAreaBindConfigs,
				areaBindConfigs = m_areaBindConfigs,
				m_ScrollRectTransform = m_ScrollRectTransform,
				m_ScrollSpeed = m_ScrollSpeed,
				bottomCutsGroupInitName = m_BottomCutsGroupInitName,
				isShowVirtualMouse = m_IsShowVirtualMouse,
				canControlVirtualMouse = m_CanControlVirtualMouse,
				isBanDefaultAreaPop = m_IsBanDefaultAreaPop,
				parent = this
			};
			m_DefaultBindingAreaConfig.InitRuntimeAreaBindNames();
			m_BindingAreaConfigs.Insert(0, m_DefaultBindingAreaConfig);
		}
		if (m_IsPage)
		{
			bool flag = UIPageAreaStateMachine.instance.TryRestorePageAreaStates(runtimePageName);
			UIPageAreaStateMachine.instance.AddByInputActionBinding(this);
			if (!flag && m_ShouldPushDefaultArea && !UIPageAreaStateMachine.instance.HasPageAreaInStack(runtimePageName))
			{
				UIPageAreaStateMachine.instance.PushArea(runtimePageName, m_DefaultAreaName);
			}
		}
		else
		{
			UIPageAreaStateMachine.instance.AddByInputActionBinding(this);
		}
	}

	private void ClearBindingAreaConfigs()
	{
		UIPageAreaStateMachine.instance.RemoveByInputActionBinding(this);
	}

	private BindAreaConfig GetCurrentArea()
	{
		if (!(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState))
		{
			return null;
		}
		if (pageAreaState.inputActionPageArea == null || !(pageAreaState.inputActionPageArea.parent == this))
		{
			return pageAreaState.inputActionModuleAreas.FirstOrDefault((BindAreaConfig config) => config.parent == this);
		}
		return pageAreaState.inputActionPageArea;
	}

	public BindAreaConfig FindAreaByName(string areaName)
	{
		return m_BindingAreaConfigs.FirstOrDefault((BindAreaConfig config) => config.areaName == areaName);
	}

	public void SetBottomCutsGroupInitName(string groupName, string areaName = "Default", bool bDispatchEvent = false)
	{
		if (areaName == "Default")
		{
			m_BottomCutsGroupInitName = groupName;
			m_DefaultBindingAreaConfig?.SetBottomCutsGroupInitName(groupName, bDispatchEvent);
		}
		else
		{
			FindAreaByName(areaName)?.SetBottomCutsGroupInitName(groupName, bDispatchEvent);
		}
	}

	public Action RegisterInputIconBindCondition(string areaName, EIconInputType iconInputType, string iconKeyName, InputIconBindCondition condition)
	{
		if (condition == null)
		{
			return null;
		}
		InputIconBindConditionKey key = new InputIconBindConditionKey(areaName, iconInputType, iconKeyName);
		if (!m_inputIconBindConditions.TryGetValue(key, out var value))
		{
			value = new List<InputIconBindCondition>();
			m_inputIconBindConditions.Add(key, value);
		}
		value.Add(condition);
		return () =>
		{
			UnregisterInputIconBindCondition(areaName, iconInputType, iconKeyName, condition);
		};
	}

	public void UnregisterInputIconBindCondition(string areaName, EIconInputType iconInputType, string iconKeyName, InputIconBindCondition condition)
	{
		if (condition == null)
		{
			return;
		}
		InputIconBindConditionKey key = new InputIconBindConditionKey(areaName, iconInputType, iconKeyName);
		if (m_inputIconBindConditions.TryGetValue(key, out var value))
		{
			value.Remove(condition);
			if (value.Count == 0)
			{
				m_inputIconBindConditions.Remove(key);
			}
		}
	}

	public void ClearInputIconBindConditions()
	{
		m_inputIconBindConditions.Clear();
	}

	public bool CheckInputIconBindConditions(string areaName, EIconInputType iconInputType, string iconKeyName)
	{
		InputIconBindConditionKey key = new InputIconBindConditionKey(areaName, iconInputType, iconKeyName);
		if (!m_inputIconBindConditions.TryGetValue(key, out var value))
		{
			return true;
		}
		foreach (InputIconBindCondition item in value)
		{
			if (item != null && !item(areaName, iconInputType, iconKeyName))
			{
				return false;
			}
		}
		return true;
	}

	internal static void ResolveActionsAndSeparators(BottomGamepadActionEntry[] entries, EBottomGamepadCutSeparator[] seps, out List<string> actionNames, out List<string> separators)
	{
		actionNames = new List<string>();
		separators = new List<string>();
		if (entries == null)
		{
			return;
		}
		for (int i = 0; i < entries.Length; i++)
		{
			string text = TryGetActionName(entries[i]);
			if (text != null)
			{
				if (actionNames.Count > 0)
				{
					separators.Add(BottomGamepadCutSeparators.ToChar(seps[i - 1]));
				}
				actionNames.Add(text);
			}
		}
	}

	internal static string TryGetActionName(BottomGamepadActionEntry entry)
	{
		switch (entry.activeField)
		{
		case BottomGamepadActionEntry.EActiveField.InputKeyType:
		{
			if (EnumTools.TryParseEnum<EInputKeyType>(entry.inputKeyTypeName, out var result2) && GuideConst.InputKey2ActionMap.TryGetValue(result2, out var value2))
			{
				return value2;
			}
			return null;
		}
		case BottomGamepadActionEntry.EActiveField.InputAxisType:
		{
			if (EnumTools.TryParseEnum<InputManager.EInputAxisType>(entry.inputAxisTypeName, out var result) && GuideConst.InputAxisKey2ActionMap.TryGetValue(result, out var value))
			{
				return value;
			}
			return null;
		}
		case BottomGamepadActionEntry.EActiveField.SpecialType:
			return entry.specialTypeName;
		default:
			return null;
		}
	}

	private PageBottonGamepadCutsOptions BuildOptionsFromDataAsset(BottomGamepadCutsPageEntry pageEntry)
	{
		PageBottonGamepadCutsOptions pageBottonGamepadCutsOptions = new PageBottonGamepadCutsOptions
		{
			isNoListenControlChange = pageEntry.isNoListenControlChange,
			initNoShow = pageEntry.initNoShow
		};
		string arg = (m_IsPage ? runtimePageName : m_ModuleName);
		if (pageEntry.groups == null)
		{
			return pageBottonGamepadCutsOptions;
		}
		foreach (BottomGamepadCutsGroupEntry group in pageEntry.groups)
		{
			if (!BottomGamepadCutsDataAsset.IsPlatformMatched(group.platform))
			{
				continue;
			}
			string key = $"{arg}.{group.groupName}";
			if (!pageBottonGamepadCutsOptions.paramDic.ContainsKey(key))
			{
				pageBottonGamepadCutsOptions.paramDic.set_Item(key, new List<ModuleBottomGamepadCutParam>());
			}
			BottomGamepadCutsEntry cutsEntry = group.cutsEntry;
			if (!string.IsNullOrEmpty(group.overrideFrom.targetGroupName) && BottomGamepadCutsDataAsset.TryGetCommonGroup(group.overrideFrom.targetGroupName, out var entry))
			{
				cutsEntry = entry.cutsEntry;
				BottomGamepadCutsGroupOverride overrideFrom = group.overrideFrom;
				if (overrideFrom.overrideEnableBg)
				{
					cutsEntry.enableBg = overrideFrom.enableBg;
				}
				if (overrideFrom.overrideBgColor)
				{
					cutsEntry.bgColor = overrideFrom.bgColor;
				}
				if (overrideFrom.overrideAnchorOffset)
				{
					cutsEntry.anchorOffset = overrideFrom.anchorOffset;
				}
			}
			ModuleBottomGamepadCutParam moduleBottomGamepadCutParam = new ModuleBottomGamepadCutParam
			{
				cutPos = (EPageBottomGamepadCutsPos)group.position,
				enableBg = cutsEntry.enableBg,
				bgColor = cutsEntry.bgColor,
				anchorOffset = cutsEntry.anchorOffset
			};
			if (cutsEntry.cutNames != null && cutsEntry.cutNames.Length != 0)
			{
				moduleBottomGamepadCutParam.cellParams = new List<CellBottomGamepadCutParam>();
				string[] cutNames = cutsEntry.cutNames;
				for (int i = 0; i < cutNames.Length; i++)
				{
					if (BottomGamepadCutsDataAsset.TryGetCutEntry(cutNames[i], out var entry2))
					{
						ResolveActionsAndSeparators(entry2.inputActionEntries, entry2.separators, out var actionNames, out var separators);
						moduleBottomGamepadCutParam.cellParams.Add(new CellBottomGamepadCutParam
						{
							textKey = entry2.key,
							inputActionNames = actionNames,
							separators = separators
						});
					}
				}
			}
			pageBottonGamepadCutsOptions.paramDic.get_Item(key).Add(moduleBottomGamepadCutParam);
		}
		return pageBottonGamepadCutsOptions;
	}

	private string GetDefaultBottomCutsGroupName()
	{
		string text = (m_IsPage ? runtimePageName : m_ModuleName);
		if (!string.IsNullOrEmpty(text) && BottomGamepadCutsDataAsset.TryGetPageEntry(text, out var entry))
		{
			if (entry.initNoShow || entry.groups == null)
			{
				return null;
			}
			foreach (BottomGamepadCutsGroupEntry group in entry.groups)
			{
				if (BottomGamepadCutsDataAsset.IsPlatformMatched(group.platform))
				{
					return group.groupName;
				}
			}
			return null;
		}
		if (m_initNoShow || m_groups == null || m_groups.Length == 0)
		{
			return null;
		}
		return m_groups[0].groupName;
	}

	private bool RuntimeMigrate(string prefabKey, out BottomGamepadCutsPageEntry entry)
	{
		List<BottomGamepadCutsGroupEntry> list = BottomGamepadCutsDataAsset.ConvertGroupsFromLegacy(m_groups);
		if (list.Count == 0)
		{
			entry = default;
			return false;
		}
		entry = new BottomGamepadCutsPageEntry
		{
			prefabKey = prefabKey,
			initNoShow = m_initNoShow,
			isNoListenControlChange = m_isNoListenControlChange,
			groups = list
		};
		BottomGamepadCutsDataAsset.RegisterMigratedEntry(prefabKey, entry);
		return true;
	}

	public void RegisterLToggleCallback(FocusLockConfig focusConfig)
	{
		LToggle lToggle = focusConfig.bindObject as LToggle;
		if (lToggle == null)
		{
			return;
		}
		GameObject focusObject = focusConfig.focusObject;
		switch ((ELToggleInputBinderType)focusConfig.bindMethod)
		{
		case ELToggleInputBinderType.On:
		{
			UnityAction unityAction3 = () =>
			{
				Lock(focusObject, focusConfig.checkNoneNavigation);
			};
			focusConfig.CachedCallback = unityAction3;
			lToggle.on.AddListener(unityAction3);
			break;
		}
		case ELToggleInputBinderType.Off:
		{
			UnityAction unityAction2 = () =>
			{
				Lock(focusObject, focusConfig.checkNoneNavigation);
			};
			focusConfig.CachedCallback = unityAction2;
			lToggle.off.AddListener(unityAction2);
			break;
		}
		case ELToggleInputBinderType.OnValueChanged:
		{
			UnityAction<bool> unityAction = (bool isOn) =>
			{
				if (isOn)
				{
					Lock(focusObject, focusConfig.checkNoneNavigation);
				}
				else
				{
					UnLock();
				}
			};
			focusConfig.CachedCallback = unityAction;
			lToggle.onValueChanged.AddListener(unityAction);
			break;
		}
		default:
			throw new ArgumentOutOfRangeException($"invalid focus config bind method for LToggle: {focusConfig.bindMethod}");
		}
	}

	public void UnregisterLToggleCallback(FocusLockConfig focusConfig)
	{
		LToggle lToggle = focusConfig.bindObject as LToggle;
		if (lToggle == null || (object)focusConfig.CachedCallback == null)
		{
			return;
		}
		switch ((ELToggleInputBinderType)focusConfig.bindMethod)
		{
		case ELToggleInputBinderType.On:
			if (focusConfig.CachedCallback is UnityAction call2)
			{
				lToggle.on.RemoveListener(call2);
			}
			break;
		case ELToggleInputBinderType.Off:
			if (focusConfig.CachedCallback is UnityAction call3)
			{
				lToggle.off.RemoveListener(call3);
			}
			break;
		case ELToggleInputBinderType.OnValueChanged:
			if (focusConfig.CachedCallback is UnityAction<bool> call)
			{
				lToggle.onValueChanged.RemoveListener(call);
			}
			break;
		default:
			throw new ArgumentOutOfRangeException($"invalid focus config bind method for LToggle: {focusConfig.bindMethod}");
		}
		focusConfig.CachedCallback = null;
	}

	public void RegisterLButtonCallback(FocusLockConfig focusConfig)
	{
		LButton lButton = focusConfig.bindObject as LButton;
		if (!(lButton == null))
		{
			GameObject focusObject = focusConfig.focusObject;
			UnityAction unityAction = () =>
			{
				Lock(focusObject, focusConfig.checkNoneNavigation);
			};
			focusConfig.CachedCallback = unityAction;
			switch ((ELButtonInputBinderType)focusConfig.bindMethod)
			{
			case ELButtonInputBinderType.onClick:
				lButton.onClick?.AddListener(unityAction);
				break;
			case ELButtonInputBinderType.onDoubleClick:
				lButton.onDoubleClick?.AddListener(unityAction);
				break;
			case ELButtonInputBinderType.onLongPress:
				lButton.onLongPress?.AddListener(unityAction);
				break;
			case ELButtonInputBinderType.onLongClick:
				lButton.onLongClick?.AddListener(unityAction);
				break;
			default:
				throw new ArgumentOutOfRangeException($"invalid focus config bind method for LButton: {focusConfig.bindMethod}");
			}
		}
	}

	public void UnregisterLButtonCallback(FocusLockConfig focusConfig)
	{
		LButton lButton = focusConfig.bindObject as LButton;
		if (!(lButton == null) && (object)focusConfig.CachedCallback != null && focusConfig.CachedCallback is UnityAction call)
		{
			switch ((ELButtonInputBinderType)focusConfig.bindMethod)
			{
			case ELButtonInputBinderType.onClick:
				lButton.onClick?.RemoveListener(call);
				break;
			case ELButtonInputBinderType.onDoubleClick:
				lButton.onDoubleClick?.RemoveListener(call);
				break;
			case ELButtonInputBinderType.onLongPress:
				lButton.onLongPress?.RemoveListener(call);
				break;
			case ELButtonInputBinderType.onLongClick:
				lButton.onLongClick?.RemoveListener(call);
				break;
			default:
				throw new ArgumentOutOfRangeException($"invalid focus config bind method for LButton: {focusConfig.bindMethod}");
			}
			focusConfig.CachedCallback = null;
		}
	}

	public void ExternalLock()
	{
		if (m_selectables.Count > 0 && m_currentSelection != null)
		{
			EventSystem.current?.SetSelectedGameObject(m_currentSelection.gameObject);
			return;
		}
		FocusLockConfig[] array = focusConfigs;
		foreach (FocusLockConfig focusLockConfig in array)
		{
			Lock(focusLockConfig.focusObject, focusLockConfig.checkNoneNavigation);
		}
	}

	private void OnFocusLockControlSchemeChange(BaseEventArgs param)
	{
		if (!InputManager.IsEnableGamePad)
		{
			UnLock();
		}
	}

	private void BackPress(bool isPress)
	{
		UnLock();
	}

	private void Lock(GameObject focusObject, bool checkNoneNavigation)
	{
		if (m_isFocusLockActive || focusObject == null)
		{
			return;
		}
		m_previousSelection = EventSystem.current?.currentSelectedGameObject;
		List<LSelectable> list = new List<LSelectable>();
		list.Clear();
		focusObject.GetComponentsInChildren(list);
		list.RemoveAll((LSelectable selectable) => selectable == null || !selectable.interactable || ((selectable.navigation.mode == Navigation.Mode.None) & checkNoneNavigation));
		int count = list.Count;
		if (count <= 1)
		{
			switch (count)
			{
			case 0:
				return;
			case 1:
				list.get_Item(0).navigation = new Navigation
				{
					mode = Navigation.Mode.Explicit,
					selectOnUp = list.get_Item(0),
					selectOnDown = list.get_Item(0),
					selectOnLeft = list.get_Item(0),
					selectOnRight = list.get_Item(0)
				};
				break;
			}
		}
		else
		{
			for (int num = 0; num < list.Count; num++)
			{
				int index = (num - 1 + list.Count) % list.Count;
				int index2 = (num + 1) % list.Count;
				list.get_Item(num).navigation = new Navigation
				{
					mode = Navigation.Mode.Explicit,
					selectOnUp = list.get_Item(index),
					selectOnDown = list.get_Item(index2),
					selectOnLeft = list.get_Item(index),
					selectOnRight = list.get_Item(index2)
				};
			}
		}
		if (!(EventSystem.current == null) && list.Count > 0)
		{
			EventSystem.current.SetSelectedGameObject(list.get_Item(0).gameObject);
			m_currentSelection = list.get_Item(0).gameObject;
			m_selectables.Clear();
			m_selectables.AddRange(list);
			m_isFocusLockActive = true;
		}
	}

	private void UnLock()
	{
		if (!m_isFocusLockActive)
		{
			return;
		}
		EventSystem.current?.SetSelectedGameObject(m_previousSelection);
		m_previousSelection = null;
		foreach (LSelectable selectable in m_selectables)
		{
			selectable.navigation = new Navigation
			{
				mode = Navigation.Mode.None
			};
		}
		m_selectables.Clear();
		m_currentSelection = null;
		m_isFocusLockActive = false;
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
