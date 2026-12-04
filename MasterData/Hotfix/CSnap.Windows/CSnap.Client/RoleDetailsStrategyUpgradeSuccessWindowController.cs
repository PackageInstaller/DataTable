using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsStrategyUpgradeSuccessWindowController : AWindowController
{
	private MonoRoleDetailsStrategyUpgradeSuccessWindowController monoData;

	[SerializeField]
	private RoleDetailsStrategyInfoItem _strategyInfoItem;

	private ModelRole _modelRole;

	private RoleGradeData _roleGradeData;

	private uint _blockUITimer;

	private uint _attrTimer;

	private uint _rewardTimer;

	protected override void OnOpen()
	{
		if (_strategyInfoItem == null)
		{
			_strategyInfoItem = monoData.transRoleDetailsStrategyInfoItem.GetComponent<RoleDetailsStrategyInfoItem>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		if (Data != null)
		{
			_roleGradeData = Data as RoleGradeData;
		}
		InitCamera();
		AudioManager.Instance.PostVFXEvent("play_ui_outside_proficency_risesucceed");
		SetRoleRandomAnimPlay(triggerRandom: false);
		DestoryLockUITimer();
		if (Data != null)
		{
			MonoSingleton<UIViewManager>.Instance.LockUITouch();
			_blockUITimer = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				MonoSingleton<UIViewManager>.Instance.UnLockUITouch();
			}, 1.5f);
		}
	}

	private void DestoryLockUITimer()
	{
		if (_blockUITimer != 0)
		{
			MonoSingleton<UIViewManager>.Instance.UnLockUITouch();
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_blockUITimer);
			_blockUITimer = 0u;
		}
	}

	private void InitCamera()
	{
		FormationCamera roleUpgradeSuccessCameraData = TbFormationCamera.Instance.GetRoleUpgradeSuccessCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(roleUpgradeSuccessCameraData, 0f);
		FormationCamera roleUpgradeSuccessAvatarData = TbFormationCamera.Instance.GetRoleUpgradeSuccessAvatarData();
		RoleDetailsGoController.Instance.UpdateRolePos(roleUpgradeSuccessAvatarData);
		RoleDetailsGoController.Instance.ChangeRoleSkin(_roleGradeData.roleId);
	}

	private void SetRoleRandomAnimPlay(bool triggerRandom)
	{
		if (RoleDetailsGoController.Instance.GObjInfo != null && RoleDetailsGoController.Instance.GObjInfo.IsRoleLoaded())
		{
			RoleDetailsGoController.Instance.GObjInfo.role.animatorState.SetRandomIdleStatus(triggerRandom);
			RoleDetailsGoController.Instance.GObjInfo.role.PlayIdleAnim();
			if (!triggerRandom)
			{
				RoleDetailsGoController.Instance.GObjInfo.role.PostVOByType(RoleVoiceType.LvUp);
			}
			else
			{
				RoleDetailsGoController.Instance.GObjInfo.role.StopVO();
			}
		}
	}

	protected override void OnClose()
	{
		SetRoleRandomAnimPlay(triggerRandom: true);
		DestoryLockUITimer();
		if (_strategyInfoItem != null)
		{
			_strategyInfoItem.RemoveTimer();
		}
		if (_attrTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_attrTimer);
			_attrTimer = 0u;
		}
		if (_rewardTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_rewardTimer);
			_rewardTimer = 0u;
		}
	}

	protected override void OnReset()
	{
		_strategyInfoItem.Refresh(_roleGradeData);
		monoData.txtUpgradeSuccess.SetText(IntToStringCache.ToStringCached(_roleGradeData.afterGrade));
		if (Data != null)
		{
			_strategyInfoItem.HideAttr();
			_strategyInfoItem.HideReward();
			_attrTimer = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				_strategyInfoItem.PlayeAttrAnim();
				MonoSingleton<TimerManager>.Instance.RemoveTimer(_attrTimer);
				_attrTimer = 0u;
			}, 0.3f);
			_rewardTimer = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				_strategyInfoItem.PlayRewardAnim();
				MonoSingleton<TimerManager>.Instance.RemoveTimer(_rewardTimer);
				_rewardTimer = 0u;
			}, 0.8f);
		}
	}

	private void OnBtnUpgradeSuccessClick()
	{
		CloseUI();
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsStrategyUpgradeSuccessWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnUpgradeSuccess.onClick.AddListener(OnBtnUpgradeSuccessClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnUpgradeSuccess.onClick.RemoveListener(OnBtnUpgradeSuccessClick);
	}
}
