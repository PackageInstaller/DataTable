using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.Level;

namespace CSnap.Client;

public class MissionDescribe_ConditionProxy : IResetable
{
	private UIList mSingleDetailParentList;

	private MissionDescribe_SpecialDetailController mParentController;

	private uint mConditionIndex;

	private List<MissionSpecialDetailInfoItem> mAllItemCtrlList = new List<MissionSpecialDetailInfoItem>();

	public void InitMono(UIList _uiList)
	{
		mSingleDetailParentList = _uiList;
	}

	private void ResetMono()
	{
		mSingleDetailParentList = null;
	}

	public void InitData(World _world, MissionDescribe_SpecialDetailController _specialDetailController, LevelMissionData _levelMissionData, LevelMissionConditionBase _conditionBase)
	{
		mParentController = _specialDetailController;
		mConditionIndex = _conditionBase.Index;
		List<string> evnetNameParam = _conditionBase.ConditionXls.EvnetNameParam;
		if (evnetNameParam.Count == 0)
		{
			InitConditionSingleEventName(_world, _levelMissionData.Id, _conditionBase, -1);
			return;
		}
		for (int i = 0; i < evnetNameParam.Count; i++)
		{
			InitConditionSingleEventName(_world, _levelMissionData.Id, _conditionBase, i);
		}
	}

	private void ResetData(World _world)
	{
		foreach (MissionSpecialDetailInfoItem mAllItemCtrl in mAllItemCtrlList)
		{
			mAllItemCtrl.ResetData(_world);
			mSingleDetailParentList.IdleItem(mAllItemCtrl.gameObject);
		}
		mAllItemCtrlList.Clear();
		mParentController = null;
		mConditionIndex = 0u;
	}

	public void Reset()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		ResetData(world);
		ResetMono();
	}

	private void InitConditionSingleEventName(World _world, long _parentMissionId, LevelMissionConditionBase _conditionBase, int _cnt)
	{
		InitNavigationDetail(_world, _parentMissionId, _conditionBase, _cnt);
		InitTimeCountDetail(_world, _parentMissionId, _conditionBase, _cnt);
	}

	private void InitNavigationDetail(World _world, long _parentMissionId, LevelMissionConditionBase _conditionBase, int _cnt)
	{
		EDirectionGuideTargetType directionGuideTargetType = LevelMissionUtils.GetDirectionGuideTargetType(_conditionBase);
		if (directionGuideTargetType == EDirectionGuideTargetType.None)
		{
			return;
		}
		GameObject gameObject = mSingleDetailParentList.AddListItem();
		MissionSpecialDetailInfoItem component = gameObject.GetComponent<MissionSpecialDetailInfoItem>();
		if (!component.InitData(_world, _parentMissionId, _conditionBase, EMissionSpecialDetailType.NavigationDetail, directionGuideTargetType, _cnt))
		{
			component.ResetData(_world);
			mSingleDetailParentList.IdleItem(gameObject);
			return;
		}
		if (!component.HasDescText)
		{
			gameObject.SetActive(value: false);
		}
		mAllItemCtrlList.Add(component);
	}

	private void InitTimeCountDetail(World _world, long _parentMissionId, LevelMissionConditionBase _conditionBase, int _cnt)
	{
		if (EventCondition.GuardTarget == _conditionBase.ConditionType || EventCondition.TimeCount == _conditionBase.ConditionType)
		{
			MissionSpecialDetailInfoItem component = mSingleDetailParentList.AddListItem().GetComponent<MissionSpecialDetailInfoItem>();
			component.InitData(_world, _parentMissionId, _conditionBase, EMissionSpecialDetailType.TimeCountDetail, EDirectionGuideTargetType.None, _cnt);
			mAllItemCtrlList.Add(component);
		}
	}

	public void RefreshData(World _world, LevelMissionConditionBase _conditionBase = null)
	{
		LevelMissionConditionBase levelMissionConditionBase = _conditionBase;
		if (levelMissionConditionBase == null)
		{
			LevelMissionComponent singletonComponent = _world.GetSingletonComponent<LevelMissionComponent>(createNew: false);
			if (singletonComponent == null)
			{
				return;
			}
			levelMissionConditionBase = singletonComponent.GetLeveLMissionConditionData(mConditionIndex);
			if (levelMissionConditionBase == null)
			{
				return;
			}
		}
		foreach (MissionSpecialDetailInfoItem mAllItemCtrl in mAllItemCtrlList)
		{
			mAllItemCtrl.RefreshData(_world, levelMissionConditionBase);
			UIUtils.SetActive(mAllItemCtrl.gameObject, mAllItemCtrl.CheckShow(_world));
		}
	}
}
