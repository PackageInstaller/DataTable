using CSnap.Core;
using CustomGamePlay;
using TMPro;
using UnityEngine;

namespace CSnap.Client;

public sealed class MissionDetailController : MonoBehaviour
{
	[Header("一般描述文本")]
	public TextMeshProUGUI MissionNormalDetail;

	[Header("特殊描述文本列表")]
	public UIList MissionSpecialDetailList;

	private LevelMissionData mLevelMissionData;

	private MissionDescribe_NormalDetailController mNormalDetailController;

	private MissionDescribe_SpecialDetailController mSpecialDetailController;

	public void InitMono()
	{
		mNormalDetailController = CommonObjectPool.Instance().GetOneObject<MissionDescribe_NormalDetailController>();
		mNormalDetailController.InitMono(MissionNormalDetail);
		mNormalDetailController.InitData(this);
		mSpecialDetailController = CommonObjectPool.Instance().GetOneObject<MissionDescribe_SpecialDetailController>();
		mSpecialDetailController.InitMono(MissionSpecialDetailList);
	}

	public void ResetMono()
	{
		if (mNormalDetailController != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref mNormalDetailController);
			mNormalDetailController = null;
		}
		if (mSpecialDetailController != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref mSpecialDetailController);
			mSpecialDetailController = null;
		}
	}

	public void Clear()
	{
		ResetMono();
		mLevelMissionData = null;
	}

	public void ChangeMission(World _world, LevelMissionData _levelMissionData)
	{
		mLevelMissionData = _levelMissionData;
		mNormalDetailController.ChangeMission(_world, _levelMissionData);
		mSpecialDetailController.ChangeMission(_world, this, _levelMissionData);
	}

	public void RefreshMission(World _world, LevelMissionData _levelMissionData)
	{
		mLevelMissionData = _levelMissionData;
		mNormalDetailController.RefreshMission(_world, _levelMissionData);
		mSpecialDetailController.RefreshMission(_world, _levelMissionData);
	}

	public void OnUpdate(World _world)
	{
		mSpecialDetailController.OnUpdate(_world);
	}
}
