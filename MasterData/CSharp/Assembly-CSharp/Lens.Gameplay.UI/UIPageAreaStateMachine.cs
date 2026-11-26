using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI;

public class UIPageAreaStateMachine : StackStateMachine
{
	private static UIPageAreaStateMachine p_instance;

	public bool isPopping;

	public bool isPushing;

	private HashSet<PageAreaState> m_pageAreaStates = new HashSet<PageAreaState>();

	private HashSet<ModuleAreaCache> m_moduleAreaCaches = new HashSet<ModuleAreaCache>();

	private Dictionary<string, Stack<PageAreaState>> m_pageAreaCache = new Dictionary<string, Stack<PageAreaState>>();

	private HashSet<AreaKeyBinding> m_areaKeyBindings = new HashSet<AreaKeyBinding>();

	private HashSet<AreaKeyBindingToRemove> m_areaKeyBindingToRemoves = new HashSet<AreaKeyBindingToRemove>();

	private bool m_initialized;

	private static AreaStateInfo s_swtichInfo = new AreaStateInfo();

	private static readonly List<string> s_areaNameCache = new List<string>();

	private static readonly List<ModuleAreaCache> s_moduleDefaultAreaCache = new List<ModuleAreaCache>();

	private static readonly List<EInputKeyType> s_directionKeyTypes = new List<EInputKeyType>();

	private const string ACTION_SUBMIT = "UI/Submit";

	private InputAction m_submitStateAction;

	private bool m_isAllowedToSubmit;

	public const int INVOKE_ACTION_INTERVAL = 2;

	public static UIPageAreaStateMachine instance
	{
		get
		{
			if (p_instance == null)
			{
				p_instance = Activator.CreateInstance<UIPageAreaStateMachine>();
				p_instance.Init();
			}
			return p_instance;
		}
	}

	public bool IsAllowedToSubmit => m_isAllowedToSubmit;

	public int LastActionInvokedFrame { get; private set; }

	public bool IsAllowedToInvokeAction => Time.frameCount - LastActionInvokedFrame >= 2;

	public void Init()
	{
		UIManager.RegisterEvent(EUIStatus.Hide, OnPageHide);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		SetSubmitStateListener(isEnabled: true);
		m_initialized = true;
	}

	~UIPageAreaStateMachine()
	{
		if (m_initialized)
		{
			UIManager.UnregisterEvent(EUIStatus.Hide, OnPageHide);
			UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
			SetSubmitStateListener(isEnabled: false);
		}
	}

	private void OnPageHide(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (!UIManager.gamepadConfigMap.IsIgnorePage(text))
		{
			PopAllPageAreas(text);
		}
	}

	private void OnPageClosed(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (!UIManager.gamepadConfigMap.IsIgnorePage(text))
		{
			ClearAllPageAreaCaches(text);
		}
	}

	public override void Push(IState newState, TransitionReason reason = TransitionReason.Pushed)
	{
		SetIsAllowedToSubmit(value: false);
		isPushing = true;
		base.Push(newState, reason);
		isPushing = false;
	}

	public override void Pop(TransitionReason reason = TransitionReason.Popped)
	{
		SetIsAllowedToSubmit(value: false);
		isPopping = true;
		base.Pop(reason);
		isPopping = false;
	}

	public override void Insert(int index, IState newState, TransitionReason reason = TransitionReason.Special)
	{
		base.Insert(index, newState, reason);
	}

	public override void Replace(IState newState, TransitionReason reason = TransitionReason.Replaced)
	{
		SetIsAllowedToSubmit(value: false);
		base.Replace(newState, reason);
	}

	public override void Remove(IState target, TransitionReason reason = TransitionReason.Removed)
	{
		if (target == null)
		{
			return;
		}
		isPopping = true;
		int num = stateList.IndexOf(target);
		if (num >= 0)
		{
			NotifyPreStateChange(reason);
			bool flag = num == stateList.Count - 1;
			IState state = stateList.get_Item(num);
			stateList.RemoveAt(num);
			state.OnExit(reason);
			if (flag)
			{
				CurrentState?.OnResume(reason);
			}
			NotifyPostStateChange(reason);
			isPopping = false;
		}
	}

	private void PushAreaInternal(PageAreaState state, int targetIndex = -1, int targetSubIndex = -1)
	{
		if (state == null)
		{
			return;
		}
		if (CurrentState == state)
		{
			if (targetIndex >= 0)
			{
				state.SetSelectedIndex(targetIndex, targetSubIndex);
			}
			return;
		}
		state.isSwitchPushed = false;
		bool flag = true;
		string value = null;
		if (CurrentState is PageAreaState pageAreaState && UIManager.GetPageConfig(state.pageName).group == EUIGroup.Stack)
		{
			Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
			if (topPage != null && !string.Equals(state.pageName, topPage.name, StringComparison.OrdinalIgnoreCase) && string.Equals(pageAreaState.pageName, topPage.name, StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
				value = topPage.name;
			}
		}
		if (flag)
		{
			Push(state);
		}
		else
		{
			int value2 = 0;
			for (int num = stateList.Count - 2; num >= 0; num--)
			{
				if (stateList.get_Item(num) is PageAreaState pageAreaState2 && !pageAreaState2.pageName.Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					value2 = num + 1;
					break;
				}
			}
			value2 = Math.Clamp(value2, 0, StackCount - 1);
			Insert(value2, state);
		}
		if (targetIndex >= 0)
		{
			state.SetSelectedIndex(targetIndex, targetSubIndex);
		}
	}

	private void ReplaceAreaInternal(PageAreaState state, int targetIndex = -1, int targetSubIndex = -1)
	{
		if (state == null)
		{
			return;
		}
		if (CurrentState == state)
		{
			if (targetIndex >= 0)
			{
				state.SetSelectedIndex(targetIndex, targetSubIndex);
			}
			return;
		}
		if (Contains(state))
		{
			Remove(state);
		}
		state.isSwitchPushed = CurrentState is PageAreaState pageAreaState && pageAreaState.isSwitchPushed;
		Replace(state);
		if (targetIndex >= 0)
		{
			state.SetSelectedIndex(targetIndex, targetSubIndex);
		}
	}

	private bool PopAreaInternal(PageAreaState state)
	{
		if (state == null)
		{
			return false;
		}
		if (CurrentState == state)
		{
			Pop();
			return true;
		}
		return false;
	}

	public void PushArea(string pageName, string areaName, int targetIndex = -1, int targetSubIndex = -1)
	{
		PageAreaState pageAreaState = GetPageAreaState(pageName, areaName);
		if (pageAreaState != null)
		{
			PushAreaInternal(pageAreaState, targetIndex, targetSubIndex);
		}
	}

	public void ReplaceArea(string pageName, string areaName, int targetIndex = -1, int targetSubIndex = -1)
	{
		PageAreaState pageAreaState = GetPageAreaState(pageName, areaName);
		if (pageAreaState != null)
		{
			ReplaceAreaInternal(pageAreaState, targetIndex, targetSubIndex);
		}
	}

	public bool PopArea(string pageName, string areaName)
	{
		PageAreaState pageAreaState = GetPageAreaState(pageName, areaName);
		if (pageAreaState == null)
		{
			return false;
		}
		return PopAreaInternal(pageAreaState);
	}

	public bool PushModuleArea(string moduleName, string moduleAreaName, int targetIndex = -1, int targetSubIndex = -1)
	{
		PageAreaState pageAreaStateByModuleArea = GetPageAreaStateByModuleArea(moduleName, moduleAreaName);
		if (pageAreaStateByModuleArea == null)
		{
			return false;
		}
		PushAreaInternal(pageAreaStateByModuleArea, targetIndex, targetSubIndex);
		return true;
	}

	public bool ReplaceModuleArea(string moduleName, string moduleAreaName, int targetIndex = -1, int targetSubIndex = -1)
	{
		PageAreaState pageAreaStateByModuleArea = GetPageAreaStateByModuleArea(moduleName, moduleAreaName);
		if (pageAreaStateByModuleArea == null)
		{
			return false;
		}
		ReplaceAreaInternal(pageAreaStateByModuleArea, targetIndex, targetSubIndex);
		return true;
	}

	public bool PopModuleArea(string moduleName, string moduleAreaName)
	{
		PageAreaState pageAreaStateByModuleArea = GetPageAreaStateByModuleArea(moduleName, moduleAreaName);
		if (pageAreaStateByModuleArea == null)
		{
			return false;
		}
		return PopAreaInternal(pageAreaStateByModuleArea);
	}

	public bool TryRestorePageAreaStates(string pageName)
	{
		bool result = false;
		for (PageAreaState pageAreaState = PopPageAreaCache(pageName); pageAreaState != null; pageAreaState = PopPageAreaCache(pageName))
		{
			result = true;
			m_pageAreaStates.Add(pageAreaState);
			Push(pageAreaState);
		}
		return result;
	}

	public void PopAllPageAreas(string pageName, bool pushAreaCache = true)
	{
		List<PageAreaState> list = new List<PageAreaState>();
		for (int i = 0; i < stateList.Count; i++)
		{
			if (stateList.get_Item(i) is PageAreaState pageAreaState && pageName.Equals(pageAreaState.pageName, StringComparison.CurrentCultureIgnoreCase))
			{
				list.Add(pageAreaState);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			PageAreaState pageAreaState2 = list.get_Item(num);
			if (pushAreaCache)
			{
				PushPageAreaCache(pageName, pageAreaState2);
			}
			Remove(pageAreaState2);
		}
	}

	private void ClearAllPageAreaCaches(string pageName)
	{
		m_pageAreaCache.Remove(pageName);
	}

	public bool HasPageAreaInStack(string pageName)
	{
		return stateList.Any((IState state) => state is PageAreaState pageAreaState && string.Equals(pageAreaState.pageName, pageName, StringComparison.OrdinalIgnoreCase));
	}

	private void CacheHiddenPageAreasBeforeUnbind(string pageName)
	{
		if (!UIManager.gamepadConfigMap.IsIgnorePage(pageName) && UIManager.GetPageStatus(pageName) == EUIStatus.Hide)
		{
			PopAllPageAreas(pageName);
		}
	}

	private void PushPageAreaCache(string pageName, PageAreaState state)
	{
		if (!m_pageAreaCache.ContainsKey(pageName))
		{
			m_pageAreaCache.Add(pageName, new Stack<PageAreaState>());
		}
		m_pageAreaCache.get_Item(pageName).Push(state);
	}

	private PageAreaState PopPageAreaCache(string pageName)
	{
		if (!m_pageAreaCache.ContainsKey(pageName))
		{
			return null;
		}
		PageAreaState result = default;
		if (!m_pageAreaCache.get_Item(pageName).TryPop(ref result))
		{
			return null;
		}
		return result;
	}

	public void RequireSwitchArea(string pageName, AreaStateInfo areaInfo, bool isPop = false, bool ignoreSwitchCheck = false, bool popTargetArea = true)
	{
		if (isPop)
		{
			if (IsAreaInStack(pageName, areaInfo.runtimeAreaName))
			{
				PopUntilArea(pageName, areaInfo.runtimeAreaName, popTargetArea);
			}
			return;
		}
		PageAreaState pageAreaState = GetPageAreaState(pageName, areaInfo.runtimeAreaName);
		if (pageAreaState != null && (ignoreSwitchCheck || pageAreaState.IsAllowedToSwitch(areaInfo.requireTargetNavAvailable, areaInfo.requireTargetInputAvailable)))
		{
			if (areaInfo.isReplace)
			{
				ReplaceArea(pageName, areaInfo.runtimeAreaName, areaInfo.targetIndex, areaInfo.targetSubIndex);
			}
			else
			{
				PushArea(pageName, areaInfo.runtimeAreaName, areaInfo.targetIndex, areaInfo.targetSubIndex);
			}
			if (CurrentState is PageAreaState pageAreaState2 && !areaInfo.isReplace)
			{
				pageAreaState2.isSwitchPushed = true;
			}
		}
	}

	private bool IsAreaInStack(string pageName, string areaName)
	{
		for (int num = stateList.Count - 1; num >= 0; num--)
		{
			if (stateList.get_Item(num) is PageAreaState pageAreaState && pageAreaState.pageName == pageName && pageAreaState.areaName == areaName)
			{
				return true;
			}
		}
		return false;
	}

	private void PopUntilArea(string pageName, string areaName, bool popTargetArea = true)
	{
		PageAreaState pageAreaState = CurrentState as PageAreaState;
		if (pageAreaState != null)
		{
			while (pageAreaState != null && pageAreaState.pageName == pageName && pageAreaState.areaName != areaName)
			{
				Pop();
				pageAreaState = CurrentState as PageAreaState;
			}
			if (popTargetArea && pageAreaState != null && pageAreaState.pageName == pageName && pageAreaState.areaName == areaName)
			{
				Pop();
			}
		}
	}

	public void RequireSwitchArea(string pageName, string areaName, bool isReplace = false, int targetIndex = -1, int targetSubIndex = -1, bool isPop = false, bool ignoreSwitchCheck = false, bool popTargetArea = true)
	{
		s_swtichInfo.areaName = areaName;
		s_swtichInfo.runtimeAreaName = areaName;
		s_swtichInfo.isReplace = isReplace;
		s_swtichInfo.targetIndex = targetIndex;
		s_swtichInfo.targetSubIndex = targetSubIndex;
		RequireSwitchArea(pageName, s_swtichInfo, isPop, ignoreSwitchCheck, popTargetArea);
	}

	public void RequireSwitchAreaByModule(string moduleName, string moduleAreaName, bool isReplace = false, int targetIndex = -1, int targetSubIndex = -1, bool isPop = false, bool ignoreSwitchCheck = false, bool popTargetArea = true)
	{
		PageAreaState pageAreaStateByModuleArea = GetPageAreaStateByModuleArea(moduleName, moduleAreaName);
		if (pageAreaStateByModuleArea != null)
		{
			RequireSwitchArea(pageAreaStateByModuleArea.pageName, pageAreaStateByModuleArea.areaName, isReplace, targetIndex, targetSubIndex, isPop, ignoreSwitchCheck, popTargetArea);
		}
	}

	public bool OnPageEsc(string pageName)
	{
		if (!(CurrentState is PageAreaState pageAreaState))
		{
			return false;
		}
		if (pageName.Equals(pageAreaState.pageName, StringComparison.CurrentCultureIgnoreCase) && pageAreaState.isSwitchPushed)
		{
			IState currentState = CurrentState;
			pageAreaState.inputActionPageArea?.TryInvokeKeyCallbacksFor(EInputKeyType.EBack);
			pageAreaState.inputActionPageArea?.TryInvokeKeyCallbacksFor(EInputKeyType.ECancel);
			foreach (UIInputActionBinding.BindAreaConfig item in pageAreaState.inputActionModuleAreas.ToList())
			{
				item.TryInvokeKeyCallbacksFor(EInputKeyType.EBack);
				item.TryInvokeKeyCallbacksFor(EInputKeyType.ECancel);
			}
			foreach (AreaKeyBinding areaKeyBinding in m_areaKeyBindings)
			{
				if (!(areaKeyBinding.pageName == pageAreaState.pageName) || !(areaKeyBinding.areaName == pageAreaState.areaName) || (areaKeyBinding.keyType != EInputKeyType.EBack && areaKeyBinding.keyType != EInputKeyType.ECancel))
				{
					continue;
				}
				foreach (InputManager.KeyCallback keyCallback in areaKeyBinding.keyCallbacks)
				{
					keyCallback?.Invoke(isPress: true);
				}
			}
			bool flag = IsBanDefaultAreaPop(pageAreaState);
			if (CurrentState == currentState && !flag)
			{
				Pop();
			}
			if (CurrentState is PageAreaState pageAreaState2)
			{
				return pageAreaState2.pageName.Equals(pageName, StringComparison.CurrentCultureIgnoreCase);
			}
			return false;
		}
		return false;
	}

	public bool HasBanDefaultESC(string pageName)
	{
		if (!InputManager.IsEnableGamePad)
		{
			return false;
		}
		if (!(CurrentState is PageAreaState { inputActionPageArea: var inputActionPageArea }))
		{
			return false;
		}
		return (inputActionPageArea?.parent)?.m_IsBanDefaultEsc ?? false;
	}

	private static bool IsBanDefaultAreaPop(PageAreaState state)
	{
		if (state.inputActionPageArea != null)
		{
			return state.inputActionPageArea.isBanDefaultAreaPop;
		}
		return false;
	}

	public void AddByInputActionBinding(UIInputActionBinding binding)
	{
		SetIsAllowedToSubmit(value: false);
		if (binding.m_IsPage)
		{
			foreach (UIInputActionBinding.BindAreaConfig bindingAreaConfig in binding.m_BindingAreaConfigs)
			{
				PageAreaState state = AddInputActionPageArea(bindingAreaConfig);
				if (bindingAreaConfig.areaName == "Default")
				{
					foreach (ModuleAreaCache item in GetModuleDefaultAreaCache(binding.runtimePageName))
					{
						item.TryBindToState(state, binding.runtimePageName);
					}
				}
				AreaBindConfig[] areaBindConfigs = bindingAreaConfig.areaBindConfigs;
				foreach (AreaBindConfig areaBindConfig in areaBindConfigs)
				{
					GetModuleAreaCache(areaBindConfig.moduleName, areaBindConfig.areaName, shouldCreateIfNotExists: false, binding.runtimePageName)?.TryBindToState(state, binding.runtimePageName);
				}
			}
			return;
		}
		foreach (UIInputActionBinding.BindAreaConfig bindingAreaConfig2 in binding.m_BindingAreaConfigs)
		{
			ModuleAreaCache moduleAreaCache = GetModuleAreaCache(bindingAreaConfig2.parent.m_ModuleName, bindingAreaConfig2.areaName, shouldCreateIfNotExists: true, binding.runtimePageName);
			moduleAreaCache.inputActionArea = bindingAreaConfig2;
			List<PageAreaState> pageAreaStates = GetPageAreaStates(bindingAreaConfig2.parent.runtimePageName);
			bool flag = false;
			foreach (PageAreaState item2 in pageAreaStates)
			{
				bool flag2 = item2.TryAddModuleInputActionArea(bindingAreaConfig2);
				flag |= flag2;
			}
			if (flag)
			{
				moduleAreaCache.pageName = bindingAreaConfig2.parent.runtimePageName;
			}
		}
	}

	public void RemoveByInputActionBinding(UIInputActionBinding binding)
	{
		if (binding.m_IsPage)
		{
			CacheHiddenPageAreasBeforeUnbind(binding.runtimePageName);
			HashSet<PageAreaState> hashSet = new HashSet<PageAreaState>();
			foreach (PageAreaState pageAreaState in m_pageAreaStates)
			{
				if (pageAreaState.pageName == binding.runtimePageName && pageAreaState.inputActionPageArea != null && pageAreaState.inputActionPageArea.parent == binding)
				{
					hashSet.Add(pageAreaState);
				}
			}
			m_pageAreaStates.ExceptWith(hashSet);
			RefreshStack();
			return;
		}
		foreach (PageAreaState pageAreaState2 in m_pageAreaStates)
		{
			pageAreaState2.RemoveByInputActionBinding(binding);
		}
		string moduleName = binding.m_ModuleName;
		HashSet<ModuleAreaCache> hashSet2 = new HashSet<ModuleAreaCache>();
		foreach (ModuleAreaCache moduleAreaCache in m_moduleAreaCaches)
		{
			if (moduleAreaCache.moduleName == moduleName && moduleAreaCache.inputActionArea?.parent == binding)
			{
				hashSet2.Add(moduleAreaCache);
			}
		}
		m_moduleAreaCaches.ExceptWith(hashSet2);
	}

	public void RemoveModuleInputFromCachedStates(UIInputActionBinding binding)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<string, Stack<PageAreaState>> item in m_pageAreaCache)
		{
			Enumerator<PageAreaState> enumerator2 = item.Value.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					enumerator2.Current.RemoveByInputActionBinding(binding);
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
			}
		}
	}

	public void RemoveModuleNavFromCachedStates(UINavigationBinding binding)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<string, Stack<PageAreaState>> item in m_pageAreaCache)
		{
			Enumerator<PageAreaState> enumerator2 = item.Value.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					enumerator2.Current.RemoveByNavigationBinding(binding);
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
			}
		}
	}

	private PageAreaState AddInputActionPageArea(UIInputActionBinding.BindAreaConfig areaConfig)
	{
		if (!areaConfig.parent.m_IsPage)
		{
			return null;
		}
		string runtimePageName = areaConfig.parent.runtimePageName;
		string areaName = areaConfig.areaName;
		PageAreaState pageAreaState = GetPageAreaState(runtimePageName, areaName);
		if (pageAreaState == null)
		{
			pageAreaState = new PageAreaState
			{
				pageName = runtimePageName,
				areaName = areaName,
				inputActionPageArea = areaConfig
			};
			m_pageAreaStates.Add(pageAreaState);
		}
		else
		{
			pageAreaState.inputActionPageArea = areaConfig;
		}
		return pageAreaState;
	}

	public bool TryGetRuntimeAreaName(UIInputActionBinding.BindAreaConfig areaConfig, out string runtimeAreaName)
	{
		if (areaConfig.parent.m_IsPage)
		{
			runtimeAreaName = areaConfig.areaName;
			return true;
		}
		List<PageAreaState> pageAreaStates = GetPageAreaStates(areaConfig.parent.runtimePageName);
		string value = areaConfig.parent.m_ModuleName + "_" + areaConfig.areaName;
		foreach (PageAreaState item in pageAreaStates)
		{
			if (item.areaName.Equals(areaConfig.areaName) || item.areaName.Equals(value))
			{
				runtimeAreaName = item.areaName;
				return true;
			}
		}
		runtimeAreaName = null;
		return false;
	}

	public List<string> FindPageAreaNamesByModule(string pageName, string moduleName, string moduleAreaName)
	{
		s_areaNameCache.Clear();
		foreach (PageAreaState pageAreaState in GetPageAreaStates(pageName))
		{
			if (pageAreaState.inputActionModuleAreas == null)
			{
				continue;
			}
			foreach (UIInputActionBinding.BindAreaConfig inputActionModuleArea in pageAreaState.inputActionModuleAreas)
			{
				if (string.Equals(inputActionModuleArea.parent.m_ModuleName, moduleName) && string.Equals(inputActionModuleArea.areaName, moduleAreaName))
				{
					s_areaNameCache.Add(pageAreaState.areaName);
					break;
				}
			}
		}
		return s_areaNameCache;
	}

	public static string BuildModuleRuntimeAreaName(string moduleName, string areaName, bool isTempModuleArea = false)
	{
		if (isTempModuleArea)
		{
			return moduleName + "_" + areaName;
		}
		return areaName;
	}

	public void AddKeyListener(string pageName, string areaName, EInputKeyType keyType, InputManager.KeyCallback keyCallback)
	{
		AreaKeyBinding bind = null;
		foreach (AreaKeyBinding areaKeyBinding in m_areaKeyBindings)
		{
			if (areaKeyBinding.pageName == pageName && areaKeyBinding.areaName == areaName && areaKeyBinding.keyType == keyType)
			{
				bind = areaKeyBinding;
				break;
			}
		}
		if (bind == null)
		{
			bind = new AreaKeyBinding
			{
				pageName = pageName,
				areaName = areaName,
				keyType = keyType
			};
			bind.inputManagerCallback = (bool isPressed) =>
			{
				if (CurrentState is PageAreaState pageAreaState && pageAreaState.pageName.Equals(pageName) && pageAreaState.areaName.Equals(areaName) && (bind.keyType != EInputKeyType.ESubmit || instance.IsAllowedToSubmit) && instance.IsAllowedToInvokeAction)
				{
					foreach (InputManager.KeyCallback keyCallback2 in bind.keyCallbacks)
					{
						keyCallback2?.Invoke(isPressed);
						if (keyCallback2 != null)
						{
							instance.UpdateLastActionInvokedFrame();
						}
					}
					foreach (AreaKeyBindingToRemove areaKeyBindingToRemove in m_areaKeyBindingToRemoves)
					{
						RemoveKeyListener(areaKeyBindingToRemove.pageName, areaKeyBindingToRemove.areaName, areaKeyBindingToRemove.keyType, areaKeyBindingToRemove.keyCallback);
					}
					m_areaKeyBindingToRemoves.Clear();
				}
			};
			InputManager.AddKeyListener(bind.keyType, bind.inputManagerCallback);
			m_areaKeyBindings.Add(bind);
		}
		bind.keyCallbacks.Add(keyCallback);
	}

	public void AddKeyListener(UIInputActionBinding.BindAreaConfig config, EInputKeyType keyType, InputManager.KeyCallback keyCallback)
	{
		AddKeyListener(config.parent.runtimePageName, config.areaName, keyType, keyCallback);
		if (!config.parent.m_IsPage)
		{
			AddKeyListener(config.parent.runtimePageName, config.parent.m_ModuleName + "_" + config.areaName, keyType, keyCallback);
		}
	}

	public void AddKeyListener(string pageName, string moduleName, string moduleAreaName, EInputKeyType keyType, InputManager.KeyCallback keyCallback)
	{
		foreach (string item in FindPageAreaNamesByModule(pageName, moduleName, moduleAreaName))
		{
			AddKeyListener(pageName, item, keyType, keyCallback);
		}
	}

	public void RemoveKeyListener(string pageName, string areaName, EInputKeyType keyType, InputManager.KeyCallback keyCallback)
	{
		AreaKeyBinding areaKeyBinding = null;
		foreach (AreaKeyBinding areaKeyBinding2 in m_areaKeyBindings)
		{
			if (areaKeyBinding2.pageName == pageName && areaKeyBinding2.areaName == areaName && areaKeyBinding2.keyType == keyType)
			{
				areaKeyBinding = areaKeyBinding2;
				break;
			}
		}
		if (areaKeyBinding != null)
		{
			areaKeyBinding.keyCallbacks.Remove(keyCallback);
			if (areaKeyBinding.keyCallbacks.Count == 0)
			{
				InputManager.RemoveKeyListener(areaKeyBinding.keyType, areaKeyBinding.inputManagerCallback);
				m_areaKeyBindings.Remove(areaKeyBinding);
			}
		}
	}

	public void RemoveKeyListener(UIInputActionBinding.BindAreaConfig config, EInputKeyType keyType, InputManager.KeyCallback keyCallback)
	{
		RemoveKeyListener(config.parent.runtimePageName, config.areaName, keyType, keyCallback);
		if (!config.parent.m_IsPage)
		{
			RemoveKeyListener(config.parent.runtimePageName, config.parent.m_ModuleName + "_" + config.areaName, keyType, keyCallback);
		}
	}

	public void RemoveKeyListener(string pageName, string moduleName, string moduleAreaName, EInputKeyType keyType, InputManager.KeyCallback keyCallback)
	{
		foreach (string item in FindPageAreaNamesByModule(pageName, moduleName, moduleAreaName))
		{
			RemoveKeyListener(pageName, item, keyType, keyCallback);
		}
	}

	public void RemoveKeyListenerDeferred(string pageName, string areaName, EInputKeyType keyType, InputManager.KeyCallback keyCallback)
	{
		m_areaKeyBindingToRemoves.Add(new AreaKeyBindingToRemove
		{
			pageName = pageName,
			areaName = areaName,
			keyType = keyType,
			keyCallback = keyCallback
		});
	}

	public void AddTempModuleArea(string pageName, string runtimeAreaName, UIInputActionBinding.BindAreaConfig areaConfig, UINavigationBinding.NavigationArea navigationArea)
	{
		string text = null;
		string text2 = null;
		if (areaConfig != null && areaConfig.parent != null)
		{
			text = areaConfig.parent.m_ModuleName;
			text2 = areaConfig.areaName;
		}
		else if (navigationArea != null && navigationArea.parent != null)
		{
			text = navigationArea.parent.m_ModuleName;
			text2 = navigationArea.areaName;
		}
		PageAreaState pageAreaState = null;
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
		{
			pageAreaState = GetFirstPageAreaStateBoundToModule(pageName, text, text2);
		}
		if (pageAreaState != null)
		{
			return;
		}
		if (pageAreaState == null)
		{
			pageAreaState = GetPageAreaState(pageName, runtimeAreaName);
		}
		if (pageAreaState == null)
		{
			pageAreaState = new PageAreaState
			{
				pageName = pageName,
				areaName = runtimeAreaName,
				isTempModuleArea = true
			};
			m_pageAreaStates.Add(pageAreaState);
		}
		if (areaConfig != null)
		{
			pageAreaState.inputActionModuleAreas.Add(areaConfig);
		}
		if (navigationArea != null)
		{
			pageAreaState.navigationModuleAreas.Add(navigationArea);
			if (pageAreaState == CurrentState)
			{
				pageAreaState.InitNavArea(navigationArea);
			}
		}
	}

	public void AddByNavigationBinding(UINavigationBinding binding)
	{
		UINavigationBinding.NavigationArea[] navigationAreas;
		if (binding.m_IsPage)
		{
			navigationAreas = binding.m_NavigationAreas;
			foreach (UINavigationBinding.NavigationArea navigationArea in navigationAreas)
			{
				PageAreaState state = AddNavigationPageArea(navigationArea);
				if (navigationArea.areaName == "Default")
				{
					foreach (ModuleAreaCache item in GetModuleDefaultAreaCache(binding.runtimePageName))
					{
						item.TryBindToState(state, binding.runtimePageName);
					}
				}
				AreaBindConfig[] areaBindConfigs = navigationArea.areaBindConfigs;
				foreach (AreaBindConfig areaBindConfig in areaBindConfigs)
				{
					GetModuleAreaCache(areaBindConfig.moduleName, areaBindConfig.areaName, shouldCreateIfNotExists: false, binding.runtimePageName)?.TryBindToState(state, binding.runtimePageName);
				}
			}
			return;
		}
		navigationAreas = binding.m_NavigationAreas;
		foreach (UINavigationBinding.NavigationArea navigationArea2 in navigationAreas)
		{
			ModuleAreaCache moduleAreaCache = GetModuleAreaCache(navigationArea2.parent.m_ModuleName, navigationArea2.areaName, shouldCreateIfNotExists: true, binding.runtimePageName);
			moduleAreaCache.navigationArea = navigationArea2;
			List<PageAreaState> pageAreaStates = GetPageAreaStates(navigationArea2.parent.runtimePageName);
			bool flag = false;
			foreach (PageAreaState item2 in pageAreaStates)
			{
				bool flag2 = item2.TryAddModuleNavigationArea(navigationArea2);
				flag |= flag2;
			}
			if (flag)
			{
				moduleAreaCache.pageName = navigationArea2.parent.runtimePageName;
			}
		}
	}

	public void RemoveByNavigationBinding(UINavigationBinding binding)
	{
		if (binding.m_IsPage)
		{
			CacheHiddenPageAreasBeforeUnbind(binding.runtimePageName);
			HashSet<PageAreaState> hashSet = new HashSet<PageAreaState>();
			foreach (PageAreaState pageAreaState in m_pageAreaStates)
			{
				if (pageAreaState.pageName == binding.runtimePageName && pageAreaState.navigationPageArea != null && pageAreaState.navigationPageArea.parent == binding)
				{
					hashSet.Add(pageAreaState);
				}
			}
			m_pageAreaStates.ExceptWith(hashSet);
			RefreshStack();
			return;
		}
		foreach (PageAreaState pageAreaState2 in m_pageAreaStates)
		{
			pageAreaState2.RemoveByNavigationBinding(binding);
		}
		string moduleName = binding.m_ModuleName;
		HashSet<ModuleAreaCache> hashSet2 = new HashSet<ModuleAreaCache>();
		foreach (ModuleAreaCache moduleAreaCache in m_moduleAreaCaches)
		{
			if (moduleAreaCache.moduleName == moduleName && moduleAreaCache.navigationArea?.parent == binding)
			{
				hashSet2.Add(moduleAreaCache);
			}
		}
		m_moduleAreaCaches.ExceptWith(hashSet2);
	}

	public PageAreaState AddNavigationPageArea(UINavigationBinding.NavigationArea areaConfig)
	{
		string runtimePageName = areaConfig.parent.runtimePageName;
		string areaName = areaConfig.areaName;
		PageAreaState pageAreaState = GetPageAreaState(runtimePageName, areaName);
		if (pageAreaState == null)
		{
			pageAreaState = new PageAreaState
			{
				pageName = runtimePageName,
				areaName = areaName,
				navigationPageArea = areaConfig
			};
			m_pageAreaStates.Add(pageAreaState);
		}
		else
		{
			pageAreaState.navigationPageArea = areaConfig;
		}
		return pageAreaState;
	}

	private void RefreshStack()
	{
		for (int num = stateList.Count - 1; num >= 0; num--)
		{
			if (stateList.get_Item(num) is PageAreaState pageAreaState)
			{
				bool flag = false;
				foreach (PageAreaState pageAreaState2 in m_pageAreaStates)
				{
					if (pageAreaState2.pageName == pageAreaState.pageName && pageAreaState2.areaName == pageAreaState.areaName)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					Remove(stateList.get_Item(num));
				}
			}
		}
	}

	public PageAreaState GetPageAreaState(string pageName, string areaName)
	{
		foreach (PageAreaState pageAreaState in m_pageAreaStates)
		{
			if (pageAreaState.pageName == pageName && pageAreaState.areaName == areaName)
			{
				return pageAreaState;
			}
		}
		return null;
	}

	public PageAreaState GetFirstPageAreaStateBoundToModule(string pageName, string moduleName, string moduleAreaName)
	{
		foreach (PageAreaState pageAreaState in m_pageAreaStates)
		{
			if (!(pageAreaState.pageName == pageName))
			{
				continue;
			}
			AreaBindConfig[] areaBindConfigs;
			if (pageAreaState.inputActionPageArea?.areaBindConfigs != null)
			{
				areaBindConfigs = pageAreaState.inputActionPageArea.areaBindConfigs;
				foreach (AreaBindConfig areaBindConfig in areaBindConfigs)
				{
					if (areaBindConfig.moduleName == moduleName && areaBindConfig.areaName == moduleAreaName)
					{
						return pageAreaState;
					}
				}
			}
			if (pageAreaState.navigationPageArea?.areaBindConfigs == null)
			{
				continue;
			}
			areaBindConfigs = pageAreaState.navigationPageArea.areaBindConfigs;
			foreach (AreaBindConfig areaBindConfig2 in areaBindConfigs)
			{
				if (areaBindConfig2.moduleName == moduleName && areaBindConfig2.areaName == moduleAreaName)
				{
					return pageAreaState;
				}
			}
		}
		return null;
	}

	public List<PageAreaState> GetPageAreaStates(string pageName)
	{
		List<PageAreaState> list = new List<PageAreaState>();
		foreach (PageAreaState pageAreaState in m_pageAreaStates)
		{
			if (pageAreaState.pageName == pageName)
			{
				list.Add(pageAreaState);
			}
		}
		return list;
	}

	private ModuleAreaCache GetModuleAreaCache(string moduleName, string areaName, bool shouldCreateIfNotExists = false, string requiringPageName = null)
	{
		ModuleAreaCache moduleAreaCache = null;
		foreach (ModuleAreaCache moduleAreaCache2 in m_moduleAreaCaches)
		{
			if ((string.IsNullOrEmpty(moduleAreaCache2.pageName) || moduleAreaCache2.pageName == requiringPageName) && moduleAreaCache2.moduleName == moduleName && moduleAreaCache2.areaName == areaName)
			{
				moduleAreaCache = moduleAreaCache2;
				break;
			}
		}
		if ((moduleAreaCache == null) & shouldCreateIfNotExists)
		{
			moduleAreaCache = new ModuleAreaCache
			{
				moduleName = moduleName,
				areaName = areaName
			};
			m_moduleAreaCaches.Add(moduleAreaCache);
		}
		return moduleAreaCache;
	}

	private List<ModuleAreaCache> GetModuleDefaultAreaCache(string requiringPageName = null)
	{
		s_moduleDefaultAreaCache.Clear();
		foreach (ModuleAreaCache moduleAreaCache in m_moduleAreaCaches)
		{
			if ((string.IsNullOrEmpty(moduleAreaCache.pageName) || moduleAreaCache.pageName == requiringPageName) && moduleAreaCache.areaName == "Default")
			{
				s_moduleDefaultAreaCache.Add(moduleAreaCache);
			}
		}
		return s_moduleDefaultAreaCache;
	}

	public PageAreaState GetPageAreaStateByModuleArea(string moduleName, string moduleAreaName)
	{
		foreach (PageAreaState pageAreaState in m_pageAreaStates)
		{
			foreach (UIInputActionBinding.BindAreaConfig inputActionModuleArea in pageAreaState.inputActionModuleAreas)
			{
				if (inputActionModuleArea.parent.m_ModuleName == moduleName && inputActionModuleArea.areaName == moduleAreaName)
				{
					return pageAreaState;
				}
			}
		}
		return null;
	}

	public bool IsCurrentArea(string pageName, string areaName)
	{
		if (CurrentState is PageAreaState pageAreaState)
		{
			if (pageAreaState.pageName == pageName)
			{
				return pageAreaState.areaName == areaName;
			}
			return false;
		}
		return false;
	}

	public bool IsCurrentAreaByModule(string moduleName, string moduleAreaName)
	{
		if (CurrentState is PageAreaState pageAreaState)
		{
			foreach (UIInputActionBinding.BindAreaConfig inputActionModuleArea in pageAreaState.inputActionModuleAreas)
			{
				if (inputActionModuleArea.parent.m_ModuleName == moduleName && inputActionModuleArea.areaName == moduleAreaName)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsBindingInCurrentArea(UIInputActionBinding binding, bool isPage = false)
	{
		if ((bool)binding && CurrentState is PageAreaState pageAreaState)
		{
			if (isPage)
			{
				return pageAreaState.inputActionPageArea?.parent == binding;
			}
			if (pageAreaState.inputActionModuleAreas != null)
			{
				foreach (UIInputActionBinding.BindAreaConfig inputActionModuleArea in pageAreaState.inputActionModuleAreas)
				{
					if (inputActionModuleArea.parent == binding)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool IsBindingInCurrentArea(UINavigationBinding binding, bool isPage = false)
	{
		if ((bool)binding && CurrentState is PageAreaState pageAreaState)
		{
			if (isPage)
			{
				return pageAreaState.navigationPageArea?.parent == binding;
			}
			if (pageAreaState.navigationModuleAreas != null)
			{
				foreach (UINavigationBinding.NavigationArea navigationModuleArea in pageAreaState.navigationModuleAreas)
				{
					if (navigationModuleArea.parent == binding)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void TrySwitchToNextArea(MoveDirection moveDirection)
	{
		if (moveDirection == MoveDirection.None || !(CurrentState is PageAreaState pageAreaState))
		{
			return;
		}
		AreaSwitchConfig areaSwitchConfig = null;
		string text = null;
		if (pageAreaState.navigationPageArea != null && pageAreaState.navigationPageArea.areaSwitchConfigs != null)
		{
			AreaSwitchConfig[] areaSwitchConfigs = pageAreaState.navigationPageArea.areaSwitchConfigs;
			foreach (AreaSwitchConfig areaSwitchConfig2 in areaSwitchConfigs)
			{
				if (areaSwitchConfig2.areaSwitchType == EAreaSwitchType.None || areaSwitchConfig2.moveDirection != moveDirection)
				{
					continue;
				}
				if (string.IsNullOrEmpty(areaSwitchConfig2.areaName) && areaSwitchConfig2.areaSwitchType == EAreaSwitchType.Pop)
				{
					areaSwitchConfig = areaSwitchConfig2;
					break;
				}
				if (!string.IsNullOrEmpty(areaSwitchConfig2.areaName))
				{
					PageAreaState pageAreaState2 = GetPageAreaState(pageAreaState.pageName, areaSwitchConfig2.areaName);
					if (pageAreaState2 != null && pageAreaState2.HasAnyValidSelectableTarget())
					{
						text = pageAreaState2.areaName;
						areaSwitchConfig = areaSwitchConfig2;
						break;
					}
				}
			}
		}
		if (areaSwitchConfig == null)
		{
			return;
		}
		s_directionKeyTypes.Clear();
		switch (moveDirection)
		{
		case MoveDirection.Left:
			s_directionKeyTypes.Add(EInputKeyType.EGamepadUI_NavigateLeft);
			s_directionKeyTypes.Add(EInputKeyType.EGamepadUI_DpadLeft);
			s_directionKeyTypes.Add(EInputKeyType.EGamepadUI_LStickLeft);
			break;
		case MoveDirection.Right:
			s_directionKeyTypes.Add(EInputKeyType.EGamepadUI_NavigateRight);
			s_directionKeyTypes.Add(EInputKeyType.EGamepadUI_DpadRight);
			s_directionKeyTypes.Add(EInputKeyType.EGamepadUI_LStickRight);
			break;
		case MoveDirection.Up:
			s_directionKeyTypes.Add(EInputKeyType.EGamepadUI_NavigateUp);
			s_directionKeyTypes.Add(EInputKeyType.EGamepadUI_DpadUp);
			s_directionKeyTypes.Add(EInputKeyType.EGamepadUI_LStickUp);
			break;
		case MoveDirection.Down:
			s_directionKeyTypes.Add(EInputKeyType.EGamepadUI_NavigateDown);
			s_directionKeyTypes.Add(EInputKeyType.EGamepadUI_DpadDown);
			s_directionKeyTypes.Add(EInputKeyType.EGamepadUI_LStickDown);
			break;
		}
		foreach (EInputKeyType s_directionKeyType in s_directionKeyTypes)
		{
			pageAreaState.inputActionPageArea?.TryInvokeKeyCallbacksFor(s_directionKeyType);
			foreach (UIInputActionBinding.BindAreaConfig inputActionModuleArea in pageAreaState.inputActionModuleAreas)
			{
				inputActionModuleArea.TryInvokeKeyCallbacksFor(s_directionKeyType);
			}
			foreach (AreaKeyBinding areaKeyBinding in m_areaKeyBindings)
			{
				if (!(areaKeyBinding.pageName == pageAreaState.pageName) || !(areaKeyBinding.areaName == pageAreaState.areaName) || areaKeyBinding.keyType != s_directionKeyType)
				{
					continue;
				}
				foreach (InputManager.KeyCallback keyCallback in areaKeyBinding.keyCallbacks)
				{
					keyCallback?.Invoke(isPress: true);
				}
			}
		}
		switch (areaSwitchConfig.areaSwitchType)
		{
		case EAreaSwitchType.Push:
		case EAreaSwitchType.Replace:
			if (!string.IsNullOrEmpty(text))
			{
				AreaStateInfo areaInfo = new AreaStateInfo
				{
					runtimeAreaName = text,
					isReplace = (areaSwitchConfig.areaSwitchType == EAreaSwitchType.Replace),
					targetIndex = areaSwitchConfig.targetIndex,
					targetSubIndex = areaSwitchConfig.targetSubIndex
				};
				RequireSwitchArea(pageAreaState.pageName, areaInfo);
			}
			break;
		case EAreaSwitchType.Pop:
			OnPageEsc(pageAreaState.pageName);
			break;
		}
	}

	public void NotifyDropdownContentActive(GameObject dropdownContent, bool isActive)
	{
		if (!dropdownContent || !(CurrentState is PageAreaState pageAreaState))
		{
			return;
		}
		if (isActive)
		{
			string text = null;
			if (pageAreaState.navigationModuleAreas != null)
			{
				foreach (UINavigationBinding.NavigationArea navigationModuleArea in pageAreaState.navigationModuleAreas)
				{
					text = FindDropdownContentArea(navigationModuleArea.dropdownConfigs, dropdownContent, pageAreaState, isPageArea: false);
					if (!string.IsNullOrEmpty(text))
					{
						break;
					}
				}
			}
			if (string.IsNullOrEmpty(text) && pageAreaState.navigationPageArea != null && pageAreaState.navigationPageArea.dropdownConfigs != null)
			{
				text = FindDropdownContentArea(pageAreaState.navigationPageArea.dropdownConfigs, dropdownContent, pageAreaState, isPageArea: true);
			}
			if (!string.IsNullOrEmpty(text))
			{
				AreaStateInfo areaInfo = new AreaStateInfo
				{
					runtimeAreaName = text,
					isReplace = false,
					targetIndex = -1
				};
				RequireSwitchArea(pageAreaState.pageName, areaInfo, isPop: false, ignoreSwitchCheck: true);
			}
		}
		else if (pageAreaState.IsContentInCurrentNavArea(dropdownContent))
		{
			OnPageEsc(pageAreaState.pageName);
		}
	}

	private string FindDropdownContentArea(UINavigationBinding.DropdownConfig[] dropdownConfigs, GameObject dropdownContent, PageAreaState currentAreaState, bool isPageArea)
	{
		if (dropdownConfigs == null || !dropdownContent)
		{
			return null;
		}
		string result = null;
		foreach (UINavigationBinding.DropdownConfig dropdownConfig in dropdownConfigs)
		{
			if (!(dropdownConfig.dropdownContent == dropdownContent) || string.IsNullOrEmpty(dropdownConfig.contentAreaName))
			{
				continue;
			}
			PageAreaState pageAreaState = null;
			if (isPageArea)
			{
				pageAreaState = GetPageAreaState(currentAreaState.pageName, dropdownConfig.contentAreaName);
			}
			else
			{
				foreach (PageAreaState pageAreaState2 in GetPageAreaStates(currentAreaState.pageName))
				{
					foreach (UINavigationBinding.NavigationArea navigationModuleArea in pageAreaState2.navigationModuleAreas)
					{
						if (navigationModuleArea.areaName == dropdownConfig.contentAreaName)
						{
							pageAreaState = pageAreaState2;
							break;
						}
					}
				}
			}
			if (pageAreaState != null)
			{
				result = pageAreaState.areaName;
				break;
			}
		}
		return result;
	}

	public static void RefreshSubmitStateListener()
	{
		p_instance?.SetSubmitStateListener(isEnabled: true);
	}

	private void SetSubmitStateListener(bool isEnabled)
	{
		if (m_submitStateAction != null)
		{
			m_submitStateAction.started -= OnSubmitActionStateChange;
			m_submitStateAction.canceled -= OnSubmitActionStateChange;
		}
		m_submitStateAction = (isEnabled ? InputManager.GetAction("UI/Submit") : null);
		SetIsAllowedToSubmit(value: false);
		if (m_submitStateAction != null)
		{
			m_submitStateAction.started += OnSubmitActionStateChange;
			m_submitStateAction.canceled += OnSubmitActionStateChange;
		}
	}

	private void OnSubmitActionStateChange(InputAction.CallbackContext context)
	{
		if (InputManager.IsEnableGamePad)
		{
			if (context.started)
			{
				SetIsAllowedToSubmit(value: true);
			}
			else if (context.canceled)
			{
				SetIsAllowedToSubmit(value: false);
			}
		}
		else
		{
			SetIsAllowedToSubmit(value: false);
		}
	}

	public void SetIsAllowedToSubmit(bool value)
	{
		m_isAllowedToSubmit = value;
	}

	public void UpdateLastActionInvokedFrame()
	{
		LastActionInvokedFrame = Time.frameCount;
	}

	public void ClearPrevSelectable(string pageName, string areaName)
	{
		GetPageAreaState(pageName, areaName)?.ClearPrevSelectable();
	}
}
