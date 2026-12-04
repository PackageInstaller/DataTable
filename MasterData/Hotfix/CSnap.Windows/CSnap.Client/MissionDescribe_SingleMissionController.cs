using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public sealed class MissionDescribe_SingleMissionController : IResetable
{
	private const string Anim_Refresh = "Ani_TaskDescribePanelController_Refresh";

	private const string Anim_Accomplish = "Ani_TaskDescribePanelController_Accomplish";

	private const string Anim_Failure = "Ani_TaskDescribePanelController_Failure";

	private Transform mTrans;

	private UIList mMissionDetailList;

	private MissionTitleController mMissionTitlePanelController;

	private MissionDetailController mDetailController;

	private Animation mAnimationCom;

	private bool mPlayingAnimation;

	private uint mMissionIndex;

	private long mMissionId = -1L;

	private ELevelMissionState mCurMissionState = ELevelMissionState.Clear;

	private LevelMission mXls_LevelMission;

	private int[] mMissionTips = new int[4];

	public void InitMono(Transform _trans)
	{
		mTrans = _trans;
		mMissionTitlePanelController = mTrans.GetComponent<MissionTitleController>();
		mMissionDetailList = mTrans.GetComponentInChildren<UIList>();
		mDetailController = mMissionDetailList.AddListItem().GetComponent<MissionDetailController>();
		mDetailController.InitMono();
		mAnimationCom = mTrans.GetComponent<Animation>();
	}

	private void ResetMono()
	{
		if (null != mAnimationCom)
		{
			StopAnimation();
			mAnimationCom = null;
		}
		if (null != mDetailController)
		{
			mDetailController.Clear();
			mDetailController = null;
		}
		if (null != mMissionDetailList)
		{
			mMissionDetailList.RemoveAll();
			mMissionDetailList = null;
		}
		if (null != mMissionTitlePanelController)
		{
			mMissionTitlePanelController.Clear();
			mMissionTitlePanelController = null;
		}
		mTrans = null;
	}

	public void InitData(World _world, LevelMissionData _levelMissionData, bool _isMissionChange)
	{
		if (mMissionIndex != _levelMissionData.Index)
		{
			ChangeMission(_world, _levelMissionData, _isMissionChange);
		}
		else
		{
			RefreshMission(_world, _levelMissionData);
		}
	}

	private void ResetData()
	{
		mMissionIndex = 0u;
		mMissionId = 0L;
		mXls_LevelMission = null;
		mCurMissionState = ELevelMissionState.Clear;
	}

	public void Reset()
	{
		ResetData();
		ResetMono();
	}

	private void ChangeMission(World _world, LevelMissionData _levelMissionData, bool _isMissionChange)
	{
		RemoveOldMission(_world);
		AddNewMission(_world, _levelMissionData, _isMissionChange);
	}

	private void RemoveOldMission(World _world)
	{
		if (mMissionIndex != 0)
		{
			LevelMissionData levelMissionData = _world.GetSingletonComponent<LevelMissionComponent>().GetLevelMissionData(mMissionIndex);
			if (levelMissionData != null && mCurMissionState == ELevelMissionState.Active && levelMissionData.State == ELevelMissionState.HangingUp)
			{
				ShowMissionStateChangeTips(_world, levelMissionData.State);
			}
			Transform trans = mTrans;
			ResetMono();
			ResetData();
			InitMono(trans);
		}
	}

	private void AddNewMission(World _world, LevelMissionData _levelMissionData, bool _isMissionChange)
	{
		mMissionIndex = _levelMissionData.Index;
		mMissionId = _levelMissionData.Id;
		InitConfig(_levelMissionData.Id);
		mMissionTitlePanelController.Init(this, _levelMissionData);
		mDetailController.ChangeMission(_world, _levelMissionData);
		SwitchMissionState(_world, _levelMissionData.State);
		if (_isMissionChange)
		{
			PlayMissionStateAnimation(_levelMissionData.State);
		}
	}

	private void RefreshMission(World _world, LevelMissionData _levelMissionData)
	{
		mDetailController.RefreshMission(_world, _levelMissionData);
		SwitchMissionState(_world, _levelMissionData.State);
	}

	private void InitConfig(long _missionId)
	{
		if (mMissionTips == null)
		{
			mMissionTips = new int[4];
		}
		mXls_LevelMission = PbConfigManager.GetTables().TbLevelMission.Get(_missionId);
		List<int> missionStateTips = mXls_LevelMission.MissionStateTips;
		int count = missionStateTips.Count;
		for (int i = 0; i < 4; i++)
		{
			if (i >= count || missionStateTips.get_Item(i) == 0)
			{
				mMissionTips[i] = 300 + i;
			}
			else
			{
				mMissionTips[i] = missionStateTips.get_Item(i);
			}
		}
	}

	private void SwitchMissionState(World _world, ELevelMissionState _missionState)
	{
		if (_missionState != mCurMissionState)
		{
			mCurMissionState = _missionState;
			ShowMissionStateChangeTips(_world, _missionState);
			PlayMissionStateAnimation(_missionState);
		}
	}

	private void ShowMissionStateChangeTips(World _world, ELevelMissionState _missionState)
	{
		int num = -1;
		switch (_missionState)
		{
		case ELevelMissionState.Active:
			num = 0;
			break;
		case ELevelMissionState.Success:
			num = 1;
			break;
		case ELevelMissionState.Failure:
			num = 2;
			break;
		case ELevelMissionState.HangingUp:
			num = 3;
			break;
		}
		if (-1 != num && mMissionTips[num] > 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(mMissionTips[num]);
		}
	}

	private void PlayMissionStateAnimation(ELevelMissionState _missionState)
	{
		if (_missionState == ELevelMissionState.Success && mXls_LevelMission.FinishGroup)
		{
			PlayAnimation("Ani_TaskDescribePanelController_Accomplish");
			return;
		}
		switch (_missionState)
		{
		case ELevelMissionState.Failure:
			PlayAnimation("Ani_TaskDescribePanelController_Failure");
			break;
		case ELevelMissionState.Active:
			PlayAnimation("Ani_TaskDescribePanelController_Refresh");
			break;
		}
	}

	public void PlayAnimation(string _animClipName)
	{
		if (null == mAnimationCom)
		{
			return;
		}
		AnimationClip clip = mAnimationCom.GetClip(_animClipName);
		if (!(null == clip))
		{
			if (mPlayingAnimation)
			{
				StopAnimation();
			}
			if (mAnimationCom.Play(_animClipName))
			{
				mPlayingAnimation = true;
			}
		}
	}

	public void StopAnimation()
	{
		if (mPlayingAnimation && !(null == mAnimationCom))
		{
			mAnimationCom.Stop();
			mPlayingAnimation = false;
		}
	}

	public void OnUpdate(World _world)
	{
		mDetailController?.OnUpdate(_world);
	}
}
