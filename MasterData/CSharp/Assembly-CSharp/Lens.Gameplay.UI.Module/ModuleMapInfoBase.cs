using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;

namespace Lens.Gameplay.UI.Module;

public abstract class ModuleMapInfoBase : UIModule, IUpdateSystem
{
	public PageBigMap pageBigMap;

	private MapNodeBase node;

	protected bool m_isShown;

	private string m_lastPageAreaName;

	protected const string PAGE_TIPS_NAME = "pageInfoTip";

	protected const string GRP_NORMAL_NAME = "GroupNormal";

	protected const string GRP_DETAIL_NAME = "GroupDetail";

	public MapNodeBase Node => node;

	public override void Created()
	{
		if (parent is PageBigMap pageBigMap)
		{
			pageBigMap.onDetailPanelShownChanged = (Action<bool>)Delegate.Combine(pageBigMap.onDetailPanelShownChanged, new Action<bool>(OnDetailPanelShownChanged));
			pageBigMap.onDetailModuleGamepadEscCallback = (PageBigMap.HandleDetailModuleGamepadEscCallback)Delegate.Combine(pageBigMap.onDetailModuleGamepadEscCallback, new PageBigMap.HandleDetailModuleGamepadEscCallback(OnDetailModuleGamepadEscCallback));
		}
		m_isShown = true;
		InputManager.AddKeyListener(EInputKeyType.ECommonShowItemDetail, OnShowItemDetail);
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.RegisterEvent(EUIStatus.Hide, OnPageHide);
	}

	public override void Destroy()
	{
		if (parent is PageBigMap pageBigMap)
		{
			pageBigMap.onDetailPanelShownChanged = (Action<bool>)Delegate.Remove(pageBigMap.onDetailPanelShownChanged, new Action<bool>(OnDetailPanelShownChanged));
			pageBigMap.onDetailModuleGamepadEscCallback = (PageBigMap.HandleDetailModuleGamepadEscCallback)Delegate.Remove(pageBigMap.onDetailModuleGamepadEscCallback, new PageBigMap.HandleDetailModuleGamepadEscCallback(OnDetailModuleGamepadEscCallback));
		}
		InputManager.RemoveKeyListener(EInputKeyType.ECommonShowItemDetail, OnShowItemDetail);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnPageHide);
		base.Destroy();
	}

	public void SetPageParent(Page parent)
	{
		pageBigMap = parent as PageBigMap;
	}

	public void SetNode(MapNodeBase n)
	{
		node = n;
	}

	public abstract void InitModule();

	protected virtual void OnDetailPanelShownChanged(bool isShown)
	{
		m_isShown = isShown;
		if ((bool)inputActionBinding)
		{
			inputActionBinding.inputEnabled = isShown;
		}
		if (!isShown && (bool)navigationBinding)
		{
			navigationBinding.navigationEnabled = false;
		}
	}

	protected virtual void OnShowItemDetail(bool isPress)
	{
		if (!isPress || !m_isShown || !gameObject.activeInHierarchy || !navigationBinding || navigationBinding.navigationEnabled)
		{
			return;
		}
		navigationBinding.navigationEnabled = true;
		if ((bool)inputActionBinding)
		{
			inputActionBinding.inputEnabled = false;
			inputActionBinding.inputIconEnabled = false;
			if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { inputActionPageArea: not null } pageAreaState)
			{
				pageAreaState.inputActionPageArea.ClearIconBindConfigs();
			}
		}
		SetBottomCutsGroup("GroupDetail");
	}

	protected virtual bool OnDetailModuleGamepadEscCallback()
	{
		if (!m_isShown || !gameObject.activeInHierarchy)
		{
			return false;
		}
		if ((bool)navigationBinding && navigationBinding.navigationEnabled)
		{
			navigationBinding.navigationEnabled = false;
			if ((bool)inputActionBinding)
			{
				inputActionBinding.inputEnabled = true;
				inputActionBinding.inputIconEnabled = true;
				if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { inputActionPageArea: not null } pageAreaState)
				{
					pageAreaState.inputActionPageArea.InitIconBindConfigs();
				}
			}
			SetBottomCutsGroup("GroupNormal");
			return true;
		}
		return false;
	}

	protected virtual void OnPageShowed(EUIStatus id, VarList args)
	{
		if (m_isShown && gameObject.activeInHierarchy && args.GetString(0).Equals("pageInfoTip", StringComparison.CurrentCultureIgnoreCase) && (bool)navigationBinding)
		{
			navigationBinding.navigationEnabled = false;
		}
	}

	protected virtual void OnPageHide(EUIStatus id, VarList args)
	{
		if (m_isShown && gameObject.activeInHierarchy && args.GetString(0).Equals("pageInfoTip", StringComparison.CurrentCultureIgnoreCase) && (bool)navigationBinding)
		{
			navigationBinding.navigationEnabled = true;
		}
	}

	private void SetBottomCutsGroup(string grpName)
	{
		if ((bool)inputActionBinding)
		{
			inputActionBinding.SetBottomCutsGroupInitName(grpName, "Default", bDispatchEvent: true);
		}
	}

	public void OnUpdate(float time)
	{
		if (pageBigMap != null && pageBigMap.inputActionBinding.inputEnabled && m_isShown)
		{
			pageBigMap.RefreshGamepadInputActionBinding();
		}
		TrackPageAreaPopBackToDefaultAndRestoreInputIcons();
	}

	private void TrackPageAreaPopBackToDefaultAndRestoreInputIcons()
	{
		if (m_isShown && pageBigMap != null && !(inputActionBinding == null) && UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && string.Equals(pageAreaState.pageName, pageBigMap.name, StringComparison.OrdinalIgnoreCase))
		{
			string areaName = pageAreaState.areaName;
			if (areaName == "Default" && !string.IsNullOrEmpty(m_lastPageAreaName) && m_lastPageAreaName != "Default")
			{
				RestoreModuleInputIconsAfterSubAreaPop();
			}
			m_lastPageAreaName = areaName;
		}
	}

	private void RestoreModuleInputIconsAfterSubAreaPop()
	{
		if (!inputActionBinding.inputIconEnabled)
		{
			inputActionBinding.inputEnabled = true;
			inputActionBinding.inputIconEnabled = true;
		}
		string bottomCutsGroup = ((navigationBinding != null && navigationBinding.navigationEnabled) ? "GroupDetail" : "GroupNormal");
		SetBottomCutsGroup(bottomCutsGroup);
	}
}
