using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class PageAreaState : IState
{
	private static readonly List<CanvasGroup> s_canvasGroupCache = new List<CanvasGroup>();

	private static readonly List<Selectable> s_selectableCache = new List<Selectable>();

	public string pageName;

	public string areaName;

	public UIInputActionBinding.BindAreaConfig inputActionPageArea;

	public UINavigationBinding.NavigationArea navigationPageArea;

	public HashSet<UIInputActionBinding.BindAreaConfig> inputActionModuleAreas = new HashSet<UIInputActionBinding.BindAreaConfig>();

	public HashSet<UINavigationBinding.NavigationArea> navigationModuleAreas = new HashSet<UINavigationBinding.NavigationArea>();

	public bool isSwitchPushed;

	public bool isTempModuleArea;

	private Selectable m_prevSelectable;

	public void OnEnter(TransitionReason reason)
	{
		Init();
	}

	public void OnResume(TransitionReason reason)
	{
		Init();
	}

	public void OnPause(TransitionReason reason)
	{
		Clear(EConfigChangeReason.AreaStatePause);
	}

	public void OnExit(TransitionReason reason)
	{
		Clear(EConfigChangeReason.AreaStateExit);
	}

	public bool TryAddModuleInputActionArea(UIInputActionBinding.BindAreaConfig moduleArea)
	{
		if (moduleArea == null)
		{
			return false;
		}
		if (areaName == "Default" && moduleArea.areaName == "Default")
		{
			if (pageName != moduleArea.parent.runtimePageName)
			{
				return false;
			}
		}
		else
		{
			AreaBindConfig areaBindConfig = null;
			if (inputActionPageArea?.areaBindConfigs != null)
			{
				AreaBindConfig[] areaBindConfigs = inputActionPageArea.areaBindConfigs;
				foreach (AreaBindConfig areaBindConfig2 in areaBindConfigs)
				{
					if (areaBindConfig2.moduleName == moduleArea.parent.m_ModuleName && areaBindConfig2.areaName == moduleArea.areaName)
					{
						areaBindConfig = areaBindConfig2;
						break;
					}
				}
			}
			if (areaBindConfig == null && navigationPageArea?.areaBindConfigs != null)
			{
				AreaBindConfig[] areaBindConfigs = navigationPageArea.areaBindConfigs;
				foreach (AreaBindConfig areaBindConfig3 in areaBindConfigs)
				{
					if (areaBindConfig3.moduleName == moduleArea.parent.m_ModuleName && areaBindConfig3.areaName == moduleArea.areaName)
					{
						areaBindConfig = areaBindConfig3;
						break;
					}
				}
			}
			if (areaBindConfig == null)
			{
				return false;
			}
		}
		inputActionModuleAreas.Add(moduleArea);
		if (UIPageAreaStateMachine.instance.CurrentState == this && moduleArea.parent.enabled)
		{
			moduleArea.Init();
		}
		UINavigationBinding uINavigationBinding = ((moduleArea.inputAreaBindConfigs.Length != 0) ? moduleArea.parent.GetComponent<UINavigationBinding>() : null);
		UIInputActionBinding.InputAreaBindConfig[] inputAreaBindConfigs = moduleArea.inputAreaBindConfigs;
		foreach (UIInputActionBinding.InputAreaBindConfig inputAreaBindConfig in inputAreaBindConfigs)
		{
			UIInputActionBinding.BindAreaConfig areaConfig = moduleArea.parent.FindAreaByName(inputAreaBindConfig.areaInfo.areaName);
			UINavigationBinding.NavigationArea navigationArea = null;
			if ((bool)uINavigationBinding)
			{
				navigationArea = uINavigationBinding.FindAreaByName(inputAreaBindConfig.areaInfo.areaName);
			}
			string runtimePageName = moduleArea.parent.runtimePageName;
			string runtimeAreaName = inputAreaBindConfig.areaInfo.runtimeAreaName;
			UIPageAreaStateMachine.instance.AddTempModuleArea(runtimePageName, runtimeAreaName, areaConfig, navigationArea);
		}
		return true;
	}

	public bool TryAddModuleNavigationArea(UINavigationBinding.NavigationArea moduleArea)
	{
		if (moduleArea == null)
		{
			return false;
		}
		if (areaName == "Default" && moduleArea.areaName == "Default")
		{
			if (pageName != moduleArea.parent.runtimePageName)
			{
				return false;
			}
		}
		else
		{
			AreaBindConfig areaBindConfig = null;
			if (inputActionPageArea?.areaBindConfigs != null)
			{
				AreaBindConfig[] areaBindConfigs = inputActionPageArea.areaBindConfigs;
				foreach (AreaBindConfig areaBindConfig2 in areaBindConfigs)
				{
					if (areaBindConfig2.moduleName == moduleArea.parent.m_ModuleName && areaBindConfig2.areaName == moduleArea.areaName)
					{
						areaBindConfig = areaBindConfig2;
						break;
					}
				}
			}
			if (areaBindConfig == null && navigationPageArea?.areaBindConfigs != null)
			{
				AreaBindConfig[] areaBindConfigs = navigationPageArea.areaBindConfigs;
				foreach (AreaBindConfig areaBindConfig3 in areaBindConfigs)
				{
					if (areaBindConfig3.moduleName == moduleArea.parent.m_ModuleName && areaBindConfig3.areaName == moduleArea.areaName)
					{
						areaBindConfig = areaBindConfig3;
						break;
					}
				}
			}
			if (areaBindConfig == null)
			{
				return false;
			}
		}
		navigationModuleAreas.Add(moduleArea);
		if (UIPageAreaStateMachine.instance.CurrentState == this && moduleArea.parent.enabled)
		{
			InitNavArea(moduleArea);
		}
		if (moduleArea.dropdownConfigs != null)
		{
			UIInputActionBinding uIInputActionBinding = ((moduleArea.dropdownConfigs.Length != 0) ? moduleArea.parent.GetComponent<UIInputActionBinding>() : null);
			UINavigationBinding.DropdownConfig[] dropdownConfigs = moduleArea.dropdownConfigs;
			foreach (UINavigationBinding.DropdownConfig dropdownConfig in dropdownConfigs)
			{
				UINavigationBinding.NavigationArea navigationArea = moduleArea.parent.FindAreaByName(dropdownConfig.contentAreaName);
				if (navigationArea != null)
				{
					UIInputActionBinding.BindAreaConfig areaConfig = null;
					if ((bool)uIInputActionBinding)
					{
						areaConfig = uIInputActionBinding.FindAreaByName(dropdownConfig.contentAreaName);
					}
					string runtimePageName = moduleArea.parent.runtimePageName;
					string runtimeAreaName = UIPageAreaStateMachine.BuildModuleRuntimeAreaName(moduleArea.parent.m_ModuleName, navigationArea.areaName, isTempModuleArea: true);
					UIPageAreaStateMachine.instance.AddTempModuleArea(runtimePageName, runtimeAreaName, areaConfig, navigationArea);
				}
			}
		}
		return true;
	}

	public void RemoveByInputActionBinding(UIInputActionBinding binding)
	{
		HashSet<UIInputActionBinding.BindAreaConfig> hashSet = new HashSet<UIInputActionBinding.BindAreaConfig>();
		foreach (UIInputActionBinding.BindAreaConfig inputActionModuleArea in inputActionModuleAreas)
		{
			if (inputActionModuleArea.parent == binding)
			{
				hashSet.Add(inputActionModuleArea);
			}
		}
		inputActionModuleAreas.ExceptWith(hashSet);
		if (UIPageAreaStateMachine.instance.CurrentState != this)
		{
			return;
		}
		foreach (UIInputActionBinding.BindAreaConfig item in hashSet)
		{
			item.Clear(EConfigChangeReason.ScriptDisable);
		}
	}

	public void RemoveByNavigationBinding(UINavigationBinding binding)
	{
		HashSet<UINavigationBinding.NavigationArea> hashSet = new HashSet<UINavigationBinding.NavigationArea>();
		foreach (UINavigationBinding.NavigationArea navigationModuleArea in navigationModuleAreas)
		{
			if (navigationModuleArea.parent == binding)
			{
				hashSet.Add(navigationModuleArea);
			}
		}
		navigationModuleAreas.ExceptWith(hashSet);
		if (UIPageAreaStateMachine.instance.CurrentState != this)
		{
			return;
		}
		foreach (UINavigationBinding.NavigationArea item in hashSet)
		{
			item.Clear();
		}
	}

	public void SetSelectedIndex(int index, int targetSubIndex = -1)
	{
		navigationPageArea?.parent.SetSelectedIndex(index, targetSubIndex);
		foreach (UINavigationBinding.NavigationArea navigationModuleArea in navigationModuleAreas)
		{
			navigationModuleArea.parent.SetSelectedIndex(index, targetSubIndex);
		}
	}

	public bool IsAllowedToSwitch(bool requireNavAvailable = false, bool requireInputAvailable = false)
	{
		if (requireNavAvailable && !HasAnyValidSelectableTarget())
		{
			return false;
		}
		if (requireInputAvailable && !HasAnyInputConfig())
		{
			return false;
		}
		if (!requireNavAvailable && !requireInputAvailable)
		{
			if (!HasAnyValidSelectableTarget())
			{
				return HasAnyInputConfig();
			}
			return true;
		}
		return true;
	}

	public bool HasAnyValidSelectableTarget()
	{
		if (navigationPageArea != null && HasValidSelectableTargetInNavArea(navigationPageArea))
		{
			return true;
		}
		foreach (UINavigationBinding.NavigationArea navigationModuleArea in navigationModuleAreas)
		{
			if (HasValidSelectableTargetInNavArea(navigationModuleArea))
			{
				return true;
			}
		}
		return false;
	}

	private bool HasValidSelectableTargetInNavArea(UINavigationBinding.NavigationArea navArea)
	{
		if (navArea == null || navArea.bindingConfigs == null)
		{
			return false;
		}
		if (!navArea.CheckHasAnyValidSelectable())
		{
			return false;
		}
		Func<CanvasGroup, float> func = (CanvasGroup canvasGroup) =>
		{
			float num2 = canvasGroup.alpha;
			if (num2 > 0f && !canvasGroup.ignoreParentGroups)
			{
				Transform parent = canvasGroup.transform.parent;
				if ((bool)parent && parent.TryGetComponent<CanvasGroup>(out var component2))
				{
					if (component2.alpha <= 0f)
					{
						return 0f;
					}
					num2 *= component2.alpha;
				}
			}
			return num2;
		};
		UINavigationBinding.NavigationBindingConfig[] bindingConfigs = navArea.bindingConfigs;
		foreach (UINavigationBinding.NavigationBindingConfig navigationBindingConfig in bindingConfigs)
		{
			if (navigationBindingConfig.objectType == ENavigationObjectType.Selectable)
			{
				if (!(navigationBindingConfig.bindObject is ILNavigation iLNavigation) || !(iLNavigation is Component { gameObject: { activeInHierarchy: not false } } component))
				{
					continue;
				}
				component.GetComponentsInParent(includeInactive: false, s_canvasGroupCache);
				bool flag = false;
				foreach (CanvasGroup item in s_canvasGroupCache)
				{
					if (func(item) <= 0f)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return true;
				}
			}
			else
			{
				if (navigationBindingConfig.objectType != ENavigationObjectType.Container || !(navigationBindingConfig.bindObject is GameObject { activeInHierarchy: not false } gameObject2))
				{
					continue;
				}
				gameObject2.GetComponentsInParent(includeInactive: false, s_canvasGroupCache);
				bool flag2 = false;
				foreach (CanvasGroup item2 in s_canvasGroupCache)
				{
					if (func(item2) <= 0f)
					{
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					continue;
				}
				gameObject2.GetComponentsInChildren(includeInactive: false, s_selectableCache);
				foreach (Selectable item3 in s_selectableCache)
				{
					if (item3 is ILNavigation iLNavigation2 && iLNavigation2.ShouldBeManaged() && item3.gameObject.activeInHierarchy)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool HasAnyInputConfig()
	{
		if (inputActionPageArea != null && HasValidConfigInInputArea(inputActionPageArea))
		{
			return true;
		}
		if (inputActionModuleAreas != null)
		{
			foreach (UIInputActionBinding.BindAreaConfig inputActionModuleArea in inputActionModuleAreas)
			{
				if (HasValidConfigInInputArea(inputActionModuleArea))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool HasValidConfigInInputArea(UIInputActionBinding.BindAreaConfig inputArea)
	{
		if (inputArea != null)
		{
			if (inputArea.inputBindConfigs != null && inputArea.inputBindConfigs.Length != 0)
			{
				return true;
			}
			if (inputArea.inputIconBindConfigs != null && inputArea.inputIconBindConfigs.Length != 0)
			{
				return true;
			}
			if (inputArea.inputAreaBindConfigs != null && inputArea.inputAreaBindConfigs.Length != 0)
			{
				return true;
			}
			if (!string.IsNullOrEmpty(inputArea.bottomCutsGroupInitName))
			{
				return true;
			}
		}
		return false;
	}

	private void Init()
	{
		UIInputActionBinding.BindAreaConfig bindAreaConfig = inputActionPageArea;
		if (bindAreaConfig != null && bindAreaConfig.parent.enabled)
		{
			inputActionPageArea?.Init();
		}
		foreach (UIInputActionBinding.BindAreaConfig inputActionModuleArea in inputActionModuleAreas)
		{
			if (inputActionModuleArea.parent.enabled)
			{
				inputActionModuleArea.Init();
			}
		}
		if (navigationPageArea != null)
		{
			navigationPageArea.parent.isManagedByStateMachine = true;
			navigationPageArea.navigationEnabled = true;
		}
		navigationPageArea?.parent.EnableAndSelectArea(navigationPageArea.areaName);
		foreach (UINavigationBinding.NavigationArea item in navigationModuleAreas.ToList())
		{
			InitNavArea(item);
		}
		HandleDropdownConfigAtInit();
		if (!TryApplyOneShotSelected() && !TakeOneShotApplied() && InputManager.IsEnableGamePad && (bool)m_prevSelectable && m_prevSelectable.isActiveAndEnabled && m_prevSelectable.navigation.mode != Navigation.Mode.None && (bool)EventSystem.current && EventSystem.current.currentSelectedGameObject != m_prevSelectable.gameObject)
		{
			m_prevSelectable.Select();
		}
	}

	private bool TryApplyOneShotSelected()
	{
		if (navigationPageArea != null && navigationPageArea.TryApplyOneShotSelected())
		{
			return true;
		}
		if (navigationModuleAreas == null)
		{
			return false;
		}
		foreach (UINavigationBinding.NavigationArea navigationModuleArea in navigationModuleAreas)
		{
			if (navigationModuleArea != null && navigationModuleArea.TryApplyOneShotSelected())
			{
				return true;
			}
		}
		return false;
	}

	private bool TakeOneShotApplied()
	{
		if (navigationPageArea != null && navigationPageArea.TakeOneShotApplied())
		{
			return true;
		}
		if (navigationModuleAreas == null)
		{
			return false;
		}
		foreach (UINavigationBinding.NavigationArea navigationModuleArea in navigationModuleAreas)
		{
			if (navigationModuleArea != null && navigationModuleArea.TakeOneShotApplied())
			{
				return true;
			}
		}
		return false;
	}

	private void Clear(EConfigChangeReason reason)
	{
		inputActionPageArea?.Clear(reason);
		foreach (UIInputActionBinding.BindAreaConfig inputActionModuleArea in inputActionModuleAreas)
		{
			inputActionModuleArea.Clear(reason);
		}
		if ((navigationPageArea != null || navigationModuleAreas.Count > 0) && (bool)EventSystem.current && (bool)EventSystem.current.currentSelectedGameObject)
		{
			m_prevSelectable = EventSystem.current.currentSelectedGameObject.GetComponent<Selectable>();
		}
		else
		{
			m_prevSelectable = null;
		}
		if (navigationPageArea != null)
		{
			navigationPageArea.navigationEnabled = false;
		}
		foreach (UINavigationBinding.NavigationArea item in navigationModuleAreas.ToList())
		{
			item.navigationEnabled = false;
		}
		if ((bool)EventSystem.current)
		{
			EventSystem.current.SetSelectedGameObject(null);
		}
	}

	private void HandleDropdownConfigAtInit()
	{
		if (navigationPageArea != null && navigationPageArea.dropdownConfigs != null)
		{
			UINavigationBinding.DropdownConfig[] dropdownConfigs = navigationPageArea.dropdownConfigs;
			foreach (UINavigationBinding.DropdownConfig config in dropdownConfigs)
			{
				HideDropdownContent(config);
			}
		}
		if (navigationModuleAreas == null)
		{
			return;
		}
		foreach (UINavigationBinding.NavigationArea navigationModuleArea in navigationModuleAreas)
		{
			if (navigationModuleArea.dropdownConfigs != null)
			{
				UINavigationBinding.DropdownConfig[] dropdownConfigs = navigationModuleArea.dropdownConfigs;
				foreach (UINavigationBinding.DropdownConfig config2 in dropdownConfigs)
				{
					HideDropdownContent(config2);
				}
			}
		}
	}

	private void HideDropdownContent(UINavigationBinding.DropdownConfig config)
	{
		if (!config.dropdownContent || !config.dropdownContent.activeInHierarchy || !config.controlObject)
		{
			return;
		}
		if (config.controlObject is LButton lButton)
		{
			switch ((ELButtonInputBinderType)config.controlMethod)
			{
			case ELButtonInputBinderType.onClick:
				lButton.onClick?.Invoke();
				break;
			case ELButtonInputBinderType.onDoubleClick:
				lButton.onDoubleClick?.Invoke();
				break;
			case ELButtonInputBinderType.onLongClick:
				lButton.onLongClick?.Invoke();
				break;
			case ELButtonInputBinderType.onLongPress:
				lButton.onLongPress?.Invoke();
				break;
			case ELButtonInputBinderType.onPointerEnter:
				lButton.onPointerEnter?.Invoke();
				break;
			case ELButtonInputBinderType.OnPointerLeave:
				lButton.onPointerExit?.Invoke();
				break;
			}
		}
		else if (config.controlObject is LToggle lToggle)
		{
			switch ((UIInputActionBinding.ELToggleInputBinderType)config.controlMethod)
			{
			case UIInputActionBinding.ELToggleInputBinderType.OnValueChanged:
				lToggle.Set(!lToggle.isOn);
				break;
			case UIInputActionBinding.ELToggleInputBinderType.On:
				lToggle.Set(value: true);
				break;
			case UIInputActionBinding.ELToggleInputBinderType.Off:
				lToggle.Set(value: false);
				break;
			}
		}
	}

	public bool IsContentInCurrentNavArea(GameObject dropdownContent)
	{
		if (!dropdownContent)
		{
			return false;
		}
		if (navigationPageArea != null && CheckContentInConfigs(dropdownContent, navigationPageArea.bindingConfigs))
		{
			return true;
		}
		if (navigationModuleAreas != null)
		{
			foreach (UINavigationBinding.NavigationArea navigationModuleArea in navigationModuleAreas)
			{
				if (CheckContentInConfigs(dropdownContent, navigationModuleArea.bindingConfigs))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool CheckContentInConfigs(GameObject dropdownContent, UINavigationBinding.NavigationBindingConfig[] bindingConfigs)
	{
		if (bindingConfigs == null)
		{
			return false;
		}
		for (int i = 0; i < bindingConfigs.Length; i++)
		{
			if (bindingConfigs[i].bindObject is GameObject gameObject && gameObject.transform.IsChildOf(dropdownContent.transform))
			{
				return true;
			}
		}
		return false;
	}

	public void InitNavArea(UINavigationBinding.NavigationArea navArea)
	{
		if (navArea != null)
		{
			navArea.parent.isManagedByStateMachine = true;
			navArea.navigationEnabled = true;
			navArea.parent.EnableAndSelectArea(navArea.areaName);
		}
	}

	public void ClearPrevSelectable()
	{
		m_prevSelectable = null;
	}
}
