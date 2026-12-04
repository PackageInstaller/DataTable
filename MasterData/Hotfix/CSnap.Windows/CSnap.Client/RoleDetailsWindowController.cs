using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class RoleDetailsWindowController : AWindowController
{
	private enum LanguageConst
	{
		TitleMain = 179,
		TitleRoleSkin = 707,
		TitleWeaponSkin = 708,
		TitleDeco = 961,
		TitleTrailEffect = 110236,
		TitleUpgrad = 53300
	}

	private class FuncInfo
	{
		public int icon_on;

		public int icon_off;

		public ulong txtId;

		public Action<bool> onClickFunc;

		public string redType;

		public int redRes;

		public bool isOn;

		public UIToggleEx toggle;

		public MonoRoleDetailsTabListToggle monoData;
	}

	[SerializeField]
	private CanvasGroup scrollListCanvasGroup;

	[SerializeField]
	private CanvasGroup comTitleBarCanvasGroup;

	private ModelRedDot _modelRedDot;

	private ModelRole _modelRole;

	private int _roleId;

	private RoleDetailsScrollListItem _roleScrollListItem;

	private List<RoleSort> roleList4Show;

	private bool isPassiveOpen;

	public ComTitleBar _comTitleBar;

	private List<CommonTabData> funcList;

	private Dictionary<int, CommonTabData> funcDic;

	private Dictionary<int, Action<int, int, bool>> funcCbDic;

	private int _curSelectFuncTabIdx;

	private MonoRoleDetailsWindowController monoData;

	protected override void OnOpen()
	{
		if (_modelRedDot == null)
		{
			_modelRedDot = ModelFacade4All.GetModel<ModelRedDot>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		_roleScrollListItem = monoData.transRoleDetailsScrollListItem.GetComponent<RoleDetailsScrollListItem>();
		_comTitleBar = monoData.transComTitleBar.GetComponent<ComTitleBar>();
		_comTitleBar.SetReturnCallBack(OnReturnBtnClick);
		Signals.Get<RoleTrialExpiredSignal>().AddListener(OnRoleExpired);
		Signals.Get<RoleSelectRoleChanged>().AddListener(OnRoleSelectChanged);
		Signals.Get<RoleUITransparentChanged>().AddListener(SetCanvasGroup);
		Signals.Get<RoleGradeUpSignal>().AddListener(OnRoleGradeUp);
		Signals.Get<SetRoleSkinUIHide>().AddListener(CanvasGroupByAnimStart);
		Signals.Get<SetRoleSkinUIShow>().AddListener(CanvasGroupByAnimStop);
		Signals.Get<ScreenTopTabChangeSignal>().AddListener(OnScreenTopTabChangeSignal);
		Signals.Get<OnRoleNavigateChanged>().AddListener(OnRoleFunctionChanged);
		roleList4Show = CollectionPool<List<RoleSort>, RoleSort>.Get();
		if (Data != null)
		{
			RoleSelectData roleSelectData = (RoleSelectData)Data;
			_curSelectFuncTabIdx = (int)roleSelectData.openWindowType;
			isPassiveOpen = false;
			_modelRole.UI_RoleData.skinId = 0;
		}
		else
		{
			isPassiveOpen = true;
		}
		_roleId = _modelRole.UI_RoleData.roleId;
		_comTitleBar.SetFuncDesId(30);
		CanvasGroupByAnimStop();
		OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(OutTransitionBegin, new Action<IUIScreenController>(OnOutTransitionBegin));
	}

	protected override void OnReset()
	{
		_roleScrollListItem.OnReset();
		Refresh(_modelRole.UI_RoleData.roleId);
		InitFuncList();
	}

	private void Refresh(int roleId)
	{
		_roleScrollListItem.Refresh(roleId);
	}

	private void OnOutTransitionBegin(IUIScreenController uiScreen)
	{
	}

	protected override void OnClose()
	{
		OutTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(OutTransitionBegin, new Action<IUIScreenController>(OnOutTransitionBegin));
		Signals.Get<RoleTrialExpiredSignal>().RemoveListener(OnRoleExpired);
		Signals.Get<RoleSelectRoleChanged>().RemoveListener(OnRoleSelectChanged);
		Signals.Get<RoleUITransparentChanged>().RemoveListener(SetCanvasGroup);
		Signals.Get<RoleGradeUpSignal>().RemoveListener(OnRoleGradeUp);
		Signals.Get<SetRoleSkinUIHide>().RemoveListener(CanvasGroupByAnimStart);
		Signals.Get<SetRoleSkinUIShow>().RemoveListener(CanvasGroupByAnimStop);
		Signals.Get<ScreenTopTabChangeSignal>().RemoveListener(OnScreenTopTabChangeSignal);
		Signals.Get<OnRoleNavigateChanged>().RemoveListener(OnRoleFunctionChanged);
		if (funcDic != null)
		{
			CollectionPool<Dictionary<int, CommonTabData>, KeyValuePair<int, CommonTabData>>.Release(funcDic);
			funcDic = null;
		}
		if (funcCbDic != null)
		{
			CollectionPool<Dictionary<int, Action<int, int, bool>>, KeyValuePair<int, Action<int, int, bool>>>.Release(funcCbDic);
			funcCbDic = null;
		}
		if (funcList != null)
		{
			CollectionPool<List<CommonTabData>, CommonTabData>.Release(funcList);
			funcList = null;
		}
		if (roleList4Show != null)
		{
			CollectionPool<List<RoleSort>, RoleSort>.Release(roleList4Show);
			roleList4Show = null;
		}
		_comTitleBar.ScrollClear();
	}

	private void OnReturnBtnClick()
	{
		CloseUI();
	}

	private void InitFuncList()
	{
		if (funcDic == null)
		{
			funcDic = CollectionPool<Dictionary<int, CommonTabData>, KeyValuePair<int, CommonTabData>>.Get();
		}
		else
		{
			funcDic.Clear();
		}
		if (funcCbDic == null)
		{
			funcCbDic = CollectionPool<Dictionary<int, Action<int, int, bool>>, KeyValuePair<int, Action<int, int, bool>>>.Get();
		}
		else
		{
			funcCbDic.Clear();
		}
		if (funcList == null)
		{
			funcList = CollectionPool<List<CommonTabData>, CommonTabData>.Get();
		}
		else
		{
			funcList.Clear();
		}
		int num = 1;
		CommonTabData commonTabData = new CommonTabData(num, 707uL, 2115);
		commonTabData.SetTabRedDot("MAIN_ROLE/ROLE/MUL_ROLE", OnRoleSkinRedRefresh, _roleId);
		funcDic.Add(num, commonTabData);
		funcCbDic.Add(num, OnButtonSkinClick);
		int num2 = 2;
		CommonTabData commonTabData2 = new CommonTabData(num2, 708uL, 2116);
		commonTabData2.SetTabRedDot("MAIN_ROLE/ROLE/MUL_ROLE", OnRoleWeaponSkinRedRefresh, _roleId);
		funcDic.Add(num2, commonTabData2);
		funcCbDic.Add(num2, OnButtonWeaponAttrClick);
		int num3 = 3;
		CommonTabData commonTabData3 = new CommonTabData(num3, 961uL, 2117);
		commonTabData3.SetTabRedDot("MAIN_ROLE/DECORATION/AVATARDECORATION");
		funcDic.Add(num3, commonTabData3);
		funcCbDic.Add(num3, OnButtonAvatarDecorationClick);
		int num4 = 5;
		CommonTabData commonTabData4 = new CommonTabData(num4, 110236uL, 2117);
		commonTabData4.SetTabRedDot("MAIN_ROLE/DECORATION/AVATARTRAILING");
		funcDic.Add(num4, commonTabData4);
		funcCbDic.Add(num4, OnButtonTrailingEffectClick);
		_comTitleBar.SetTitle(290);
		funcList = funcDic.Values.OrderBy((CommonTabData info) => info.index).ToList();
		if (Data != null)
		{
			foreach (int key in funcDic.Keys)
			{
				if (_curSelectFuncTabIdx != key)
				{
					funcCbDic.get_Item(key)(_curSelectFuncTabIdx, key, arg3: false);
				}
			}
		}
		int defIndex = 0;
		for (int num5 = 0; num5 < funcList.Count; num5++)
		{
			if (funcList.get_Item(num5).index == _curSelectFuncTabIdx)
			{
				defIndex = num5;
				break;
			}
		}
		_comTitleBar.ScrollClear();
		_comTitleBar.SetSelectChangeCallback(OnFuncSelectChange);
		_comTitleBar.UpdateScrollView(funcList, defIndex);
	}

	private void OnFuncSelectChange(int oldIndex, int newIndex)
	{
		if (oldIndex != newIndex)
		{
			int num = ((oldIndex >= 0) ? funcList.get_Item(oldIndex).index : (-1));
			int num2 = ((newIndex >= 0) ? funcList.get_Item(newIndex).index : (-1));
			if (oldIndex != -1)
			{
				funcCbDic.get_Item(num)(num, num2, arg3: false);
			}
			if (funcDic.ContainsKey(num2))
			{
				funcCbDic.get_Item(num2)(num, num2, arg3: true);
				isPassiveOpen = false;
				SetCanvasGroup();
			}
			switch ((EUIRoleOpenWindowType)funcList.get_Item(newIndex).index)
			{
			case EUIRoleOpenWindowType.RoleWeapon:
				Signals.Get<SceneLightChange>().Dispatch(eLightMode.Weapon_Skin);
				break;
			default:
				Signals.Get<SceneLightChange>().Dispatch(eLightMode.RoleDetails);
				break;
			case EUIRoleOpenWindowType.RoleDeco:
				break;
			}
		}
	}

	private void ShowRoleListScreen(int index, bool isOn)
	{
		if (isOn)
		{
			_curSelectFuncTabIdx = index;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsMainWindowController", "RoleDetailsWindowController");
		}
		else
		{
			Signals.Get<RoleDetailsFunctionClose>().Dispatch(index);
			MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("RoleDetailsMainWindowController");
		}
	}

	private void OnButtonSkinClick(int oldTabIdx, int newTabIdx, bool isOn)
	{
		if (isOn)
		{
			_curSelectFuncTabIdx = newTabIdx;
			_modelRole.UI_RoleData.uiType = 0;
			UISkinData uISkinData = new UISkinData();
			uISkinData.roleId = _modelRole.UI_RoleData.roleId;
			uISkinData.uiType = 0;
			uISkinData.entry = 0;
			uISkinData.sortOrder = (int)_modelRole.UI_RoleData.sortOrder;
			uISkinData.sortType = (int)_modelRole.UI_RoleData.sortType;
			uISkinData.skinId = _modelRole.UI_RoleData.skinId;
			if (uISkinData.skinId == 0)
			{
				uISkinData.skinId = _modelRole.GetDefaultRoleSkin(_modelRole.UI_RoleData.roleId);
			}
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("RoleSkinPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("SkinSkipAnimPanelController");
				MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleSkinPanelController", isPassiveOpen ? null : uISkinData, "RoleDetailsWindowController");
			}
			else
			{
				uISkinData.isReturn = isPassiveOpen;
				Signals.Get<RoleSkinWindowRefresh>().Dispatch(uISkinData);
			}
		}
		else
		{
			Signals.Get<RoleDetailsFunctionClose>().Dispatch(oldTabIdx);
			MonoSingleton<UIViewManager>.Instance.CloseScreen("RoleSkinPanelController");
			_modelRole.UI_RoleData.skinId = 0;
		}
	}

	private void OnButtonWeaponAttrClick(int oldTabIdx, int newTabIdx, bool isOn)
	{
		if (isOn)
		{
			_curSelectFuncTabIdx = newTabIdx;
			UISkinData uISkinData = new UISkinData();
			_modelRole.UI_RoleData.uiType = 1;
			uISkinData.roleId = _modelRole.UI_RoleData.roleId;
			uISkinData.uiType = 1;
			uISkinData.entry = 0;
			uISkinData.sortOrder = (int)_modelRole.UI_RoleData.sortOrder;
			uISkinData.sortType = (int)_modelRole.UI_RoleData.sortType;
			uISkinData.skinId = _modelRole.UI_RoleData.skinId;
			if (uISkinData.skinId == 0)
			{
				uISkinData.skinId = _modelRole.GetDefaultWeaponSkin(_modelRole.UI_RoleData.roleId);
			}
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("WeaponSkinPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("SkinSkipAnimPanelController");
				MonoSingleton<UIViewManager>.Instance.OpenScreen("WeaponSkinPanelController", isPassiveOpen ? null : uISkinData, "RoleDetailsWindowController");
			}
			else
			{
				uISkinData.isReturn = isPassiveOpen;
				Signals.Get<RoleSkinWindowRefresh>().Dispatch(uISkinData);
			}
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("WeaponSkinPanelController");
			_modelRole.UI_RoleData.skinId = 0;
		}
	}

	private void OnButtonAvatarDecorationClick(int oldTabIdx, int newTabIdx, bool isOn)
	{
		if (isOn)
		{
			_curSelectFuncTabIdx = newTabIdx;
			UIAvatarDecorationData uIAvatarDecorationData = new UIAvatarDecorationData();
			_modelRole.UI_RoleData.uiType = 0;
			uIAvatarDecorationData.roleId = _modelRole.UI_RoleData.roleId;
			uIAvatarDecorationData.skinId = _modelRole.UI_RoleData.skinId;
			uIAvatarDecorationData.partId = ((_modelRole.UI_RoleData.partId == 0) ? 1 : _modelRole.UI_RoleData.partId);
			uIAvatarDecorationData.roleDecorationType = RoleDecorationType.AvatarDecoration;
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("RoleAvatarDecorationPanelController"))
			{
				Signals.Get<RoleAvatarDecorationTypeChanged>().Dispatch((int)uIAvatarDecorationData.roleDecorationType);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("RoleAvatarDecorationPanelController", uIAvatarDecorationData, "RoleDetailsWindowController");
			}
		}
		else if (newTabIdx != 5)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("RoleAvatarDecorationPanelController");
		}
	}

	private void OnButtonTrailingEffectClick(int oldTabIdx, int newTabIdx, bool isOn)
	{
		if (isOn)
		{
			_curSelectFuncTabIdx = newTabIdx;
			UIAvatarDecorationData uIAvatarDecorationData = new UIAvatarDecorationData();
			_modelRole.UI_RoleData.uiType = 0;
			uIAvatarDecorationData.roleId = _modelRole.UI_RoleData.roleId;
			uIAvatarDecorationData.skinId = _modelRole.UI_RoleData.skinId;
			uIAvatarDecorationData.partId = ((_modelRole.UI_RoleData.partId == 0) ? 1 : _modelRole.UI_RoleData.partId);
			uIAvatarDecorationData.roleDecorationType = RoleDecorationType.TrailingEffect;
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("RoleAvatarDecorationPanelController"))
			{
				Signals.Get<RoleAvatarDecorationTypeChanged>().Dispatch((int)uIAvatarDecorationData.roleDecorationType);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("RoleAvatarDecorationPanelController", uIAvatarDecorationData, "RoleDetailsWindowController");
			}
		}
		else if (newTabIdx != 3)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("RoleAvatarDecorationPanelController");
		}
	}

	private void OnButtonStrategyUpgradeClick(int oldIdx, int index, bool isOn)
	{
		if (isOn)
		{
			_curSelectFuncTabIdx = index;
			_modelRole.UI_RoleData.uiType = 0;
			RoleGradeData roleGradeData = GenericPool<RoleGradeData>.Get();
			roleGradeData.roleId = _modelRole.UI_RoleData.roleId;
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("RoleDetailsStrategyViewPanelController", roleGradeData, "RoleDetailsWindowController");
			GenericPool<RoleGradeData>.Release(roleGradeData, collectionCheck: false);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("RoleDetailsStrategyViewPanelController");
		}
	}

	private void OnRoleFunctionChanged()
	{
		_curSelectFuncTabIdx = (int)_modelRole.UI_RoleData.openWindowType;
		OnReset();
	}

	private void OnRoleExpired(RoleExpiredData roleExpiredData)
	{
		if (roleExpiredData.weaponSkinId == 0 && roleExpiredData.skinId == 0)
		{
			_roleScrollListItem.RefreshRoleListUI(_roleId, refreshRole: false);
		}
	}

	private void SetCanvasGroup()
	{
		Canvas component = _roleScrollListItem.GetComponent<Canvas>();
		Canvas component2 = gameObject.GetComponent<Canvas>();
		component.sortingOrder = SortingOrder + 2;
		string screenId = "";
		switch (_curSelectFuncTabIdx)
		{
		case 0:
			screenId = "RoleDetailsMainWindowController";
			break;
		case 1:
			screenId = "RoleSkinPanelController";
			break;
		case 2:
			screenId = "WeaponSkinPanelController";
			break;
		case 3:
			screenId = "RoleAvatarDecorationPanelController";
			break;
		}
		if (MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen(screenId, out var ctl))
		{
			component.sortingOrder = ctl.SortingOrder + 2;
		}
		component.sortingLayerID = component2.sortingLayerID;
		SetCanvasGroup(1f, true);
	}

	private void OnRoleSelectChanged(int roleId)
	{
		_roleId = roleId;
		RefreshFuncRed();
	}

	private void RefreshFuncRed()
	{
		if (funcDic != null)
		{
			int num = 0;
			funcDic.get_Item(funcList.get_Item(num).index).SetTabRedDot("MAIN_ROLE/ROLE/MUL_ROLE", OnRoleSkinRedRefresh, _roleId);
			_comTitleBar.RefreshRedDotBinding(num);
			funcDic.get_Item(funcList.get_Item(++num).index).SetTabRedDot("MAIN_ROLE/ROLE/MUL_ROLE", OnRoleWeaponSkinRedRefresh, _roleId);
			_comTitleBar.RefreshRedDotBinding(num);
		}
	}

	private void OnRoleGradeUp(RoleGradeData roleGradeData)
	{
		Refresh(roleGradeData.roleId);
	}

	private int OnRoleSkinRedRefresh(int result)
	{
		return result & 4;
	}

	private int OnRoleWeaponSkinRedRefresh(int result)
	{
		return result & 8;
	}

	private int OnRoleStageUpRedRefresh(int result)
	{
		return result & 2;
	}

	private void OnScreenTopTabChangeSignal(string screenId, int tabIndex)
	{
		if (!(screenId == ScreenId))
		{
			return;
		}
		for (int i = 0; i < funcList.Count; i++)
		{
			if (funcList.get_Item(i).index == tabIndex)
			{
				_comTitleBar.SetSelect(i);
			}
		}
	}

	private void CanvasGroupByAnimStart(bool needHide)
	{
		SetCanvasGroupByAnim(needHide);
	}

	private void CanvasGroupByAnimStop()
	{
		SetCanvasGroupByAnim(needHide: false);
	}

	private void SetCanvasGroupByAnim(bool needHide)
	{
		if (scrollListCanvasGroup != null)
		{
			scrollListCanvasGroup.alpha = ((!needHide) ? 1 : 0);
			scrollListCanvasGroup.blocksRaycasts = !needHide;
		}
		if (comTitleBarCanvasGroup != null)
		{
			comTitleBarCanvasGroup.alpha = (needHide ? 0.7f : 1f);
		}
	}

	protected override void AddMonoData()
	{
		base.AddMonoData();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoRoleDetailsWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
