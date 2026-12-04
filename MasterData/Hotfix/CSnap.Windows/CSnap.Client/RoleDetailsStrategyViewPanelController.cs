using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsStrategyViewPanelController : APanelController
{
	private MonoRoleDetailsStrategyViewPanelController monoData;

	private ModelRole _modelRole;

	private int _roleId;

	private int _curGrade;

	[SerializeField]
	private RoleDetailsStrategyInfoItem _strategyInfoItem;

	private uint _trialTimer;

	protected override void OnOpen()
	{
		InitData();
		InitListeners();
	}

	protected override void OnClose()
	{
		ClearListeners();
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (Data != null)
		{
			RoleGradeData roleGradeData = Data as RoleGradeData;
			_roleId = roleGradeData.roleId;
		}
		if (_roleId != _modelRole.UI_RoleData.roleId)
		{
			_roleId = _modelRole.UI_RoleData.roleId;
		}
		RefreshRoleInfo(_roleId);
	}

	private void InitData()
	{
		if (_strategyInfoItem == null)
		{
			_strategyInfoItem = monoData.transRoleDetailsStrategyInfoItem.GetComponent<RoleDetailsStrategyInfoItem>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		InitCamera();
	}

	private void InitCamera()
	{
		FormationCamera roleUpgradeMainCameraData = TbFormationCamera.Instance.GetRoleUpgradeMainCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(roleUpgradeMainCameraData, 0f);
		FormationCamera roleUpgradeMainAvatarData = TbFormationCamera.Instance.GetRoleUpgradeMainAvatarData();
		RoleDetailsGoController.Instance.UpdateRolePos(roleUpgradeMainAvatarData);
	}

	private void InitListeners()
	{
		Signals.Get<RoleSelectRoleChanged>().AddListener(RefreshRoleInfo);
		Signals.Get<RoleTrialExpiredSignal>().AddListener(OnRoleExpired);
	}

	private void ClearListeners()
	{
		Signals.Get<RoleSelectRoleChanged>().RemoveListener(RefreshRoleInfo);
		Signals.Get<RoleTrialExpiredSignal>().RemoveListener(OnRoleExpired);
	}

	private void OnRoleExpired(RoleExpiredData roleExpiredData)
	{
		if (roleExpiredData.weaponSkinId == 0 && roleExpiredData.skinId == 0 && _roleId == roleExpiredData.roleId)
		{
			RefreshBtn(_roleId);
		}
		if (_roleId == roleExpiredData.roleId)
		{
			RoleDetailsGoController.Instance.ChangeRoleSkin(_roleId, 0, null, null, loadRoleSubpackage: false);
		}
	}

	private void RefreshRoleInfo(int roleId)
	{
		_roleId = roleId;
		RoleDetailsGoController.Instance.ChangeRoleSkin(roleId, 0, null, null, loadRoleSubpackage: false);
		bool flag = _modelRole.TryGetRole(roleId, out var role);
		RefreshStragetyInfo(roleId, flag ? role.grade : 0);
		RefreshBtn(roleId, flag, role);
	}

	private void RefreshBtn(int roleId)
	{
		bool owned = _modelRole.TryGetRole(roleId, out var role);
		RefreshBtn(roleId, owned, role);
	}

	private void RefreshBtn(int roleId, bool owned, RoleInfo roleInfo = null)
	{
		DestroyTrialTimer();
		(ERoleUpgradeStatus, List<RoleUpgradeItem>) roleGradeStatus = _modelRole.GetRoleGradeStatus(roleId);
		bool flag = roleGradeStatus.Item1 == ERoleUpgradeStatus.RoleLocked;
		bool flag2 = roleGradeStatus.Item1 == ERoleUpgradeStatus.InTrial;
		bool flag3 = roleGradeStatus.Item1 == ERoleUpgradeStatus.Max;
		UIUtils.SetActive(monoData.goMaxFavorable, flag3);
		UIUtils.SetActive(monoData.goUpFavorable, !flag3 && !flag && !flag2);
		UIUtils.SetActive(monoData.goObtainRole, flag | flag2);
		UIUtils.SetActive(monoData.goTrialCard, flag2);
		UIUtils.SetActive(monoData.goComFrmRedDotItem, _modelRole.IsStrategyUpgradeHasRed(roleId));
		if (flag2)
		{
			monoData.txtExpiredTime.SetTBText(555);
			_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTrialTime, 0f, -1, 0.2f);
		}
		if (flag3 || flag || flag2)
		{
			return;
		}
		int nextKeyRewardGrade = _modelRole.GetNextKeyRewardGrade(roleId);
		UIUtils.SetActive(monoData.btnRewardShow.gameObject, nextKeyRewardGrade > -1);
		if (nextKeyRewardGrade <= -1)
		{
			return;
		}
		if (LocalizationManager.Instance.TryGetLanguage(53301uL, out var value))
		{
			string text = "";
			try
			{
				text = string.Format(value, nextKeyRewardGrade);
			}
			catch (FormatException)
			{
				text = "";
			}
			monoData.txtRewardCondition.SetText(text);
		}
		using Dictionary<int, int>.Enumerator enumerator = PbConfigManager.GetTables().TbRoleGrade.Get(roleId, nextKeyRewardGrade).KeyRewardPreview.GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<int, int> current = enumerator.Current;
			RewardData data = new RewardData((uint)current.Key, current.Value);
			monoData.transComItem.GetComponent<ComItem>().ShowItemView(data);
		}
	}

	private void RefreshStragetyInfo(int roleId, int grade)
	{
		if (!(_strategyInfoItem == null))
		{
			RoleGradeData roleGradeData = GenericPool<RoleGradeData>.Get();
			roleGradeData.roleId = roleId;
			roleGradeData.beforeGrade = 0;
			roleGradeData.afterGrade = grade;
			roleGradeData.windowType = 3;
			_strategyInfoItem.Refresh(roleGradeData);
			GenericPool<RoleGradeData>.Release(roleGradeData);
		}
	}

	private void RefreshTrialTime()
	{
		if (_modelRole.TryGetRole(_roleId, out var role) && role.IsInTrial())
		{
			UIUtils.SetActive(monoData.goTrialCard, flag: true);
			monoData.txtExpiredTime.SetText(UIUtils.GetLanguageText(553) + role.GetTrialTime());
		}
		else
		{
			DestroyTrialTimer();
		}
	}

	private void DestroyTrialTimer()
	{
		if (_trialTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_trialTimer);
			_trialTimer = 0u;
		}
	}

	private void OnBtnRewardShowClick()
	{
		RoleGradeData roleGradeData = GenericPool<RoleGradeData>.Get();
		roleGradeData.roleId = _roleId;
		_modelRole.TryGetRole(_roleId, out var _);
		roleGradeData.beforeGrade = 0;
		roleGradeData.windowType = 0;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsStrategyUpgradeWindowController", roleGradeData);
		GenericPool<RoleGradeData>.Release(roleGradeData);
	}

	private void OnBtnUpFavorableClick()
	{
		RoleGradeData roleGradeData = GenericPool<RoleGradeData>.Get();
		roleGradeData.roleId = _roleId;
		bool flag = _modelRole.TryGetRole(_roleId, out var role);
		roleGradeData.beforeGrade = (flag ? role.grade : 0);
		roleGradeData.afterGrade = roleGradeData.beforeGrade + 1;
		roleGradeData.windowType = 1;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsStrategyUpgradeWindowController", roleGradeData);
		GenericPool<RoleGradeData>.Release(roleGradeData);
	}

	private void OnBtnBuyRoleClick()
	{
		_modelRole.GoToBuyRole(_roleId, monoData.btnGoShopByRole.transform);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsStrategyViewPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnRewardShow.onClick.AddListener(OnBtnRewardShowClick);
		monoData.btnUpFavorable.onClick.AddListener(OnBtnUpFavorableClick);
		monoData.btnGoShopByRole.onClick.AddListener(OnBtnBuyRoleClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnRewardShow.onClick.RemoveListener(OnBtnRewardShowClick);
		monoData.btnUpFavorable.onClick.RemoveListener(OnBtnUpFavorableClick);
		monoData.btnGoShopByRole.onClick.RemoveListener(OnBtnBuyRoleClick);
	}
}
