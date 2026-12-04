using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public sealed class MissionDescribe_SpecialDetailController : IResetable
{
	private UIList mSingleDetailParentList;

	private MissionDetailController mParentCtrl;

	private Dictionary<uint, MissionDescribe_ConditionProxy> mConditionProxyDic = new Dictionary<uint, MissionDescribe_ConditionProxy>();

	public void InitMono(UIList _rootList)
	{
		mSingleDetailParentList = _rootList;
	}

	private void ResetMono()
	{
		mSingleDetailParentList = null;
	}

	private void InitData(World _world, MissionDetailController _missionDetailController, LevelMissionData _levelMissionData)
	{
		mParentCtrl = _missionDetailController;
		foreach (LevelMissionConditionBaseGroup successCondition in _levelMissionData.SuccessConditionList)
		{
			foreach (LevelMissionConditionBase conditionBase in successCondition.ConditionBaseList)
			{
				CreateConditionProxy(_world, _levelMissionData, conditionBase);
			}
		}
	}

	private void ResetData()
	{
		RemoveAllConditionProxy();
		mParentCtrl = null;
	}

	public void Reset()
	{
		ResetData();
		ResetMono();
	}

	private void CreateConditionProxy(World _world, LevelMissionData _levelMissionData, LevelMissionConditionBase _conditionBase)
	{
		if (!_conditionBase.Finished)
		{
			MissionDescribe_ConditionProxy oneObject = CommonObjectPool.Instance().GetOneObject<MissionDescribe_ConditionProxy>();
			oneObject.InitMono(mSingleDetailParentList);
			oneObject.InitData(_world, this, _levelMissionData, _conditionBase);
			mConditionProxyDic.Add(_conditionBase.Index, oneObject);
		}
	}

	private void RemoveConditionProxy(World _world, LevelMissionData _levelMissionData, LevelMissionConditionBase _conditionBase)
	{
		MissionDescribe_ConditionProxy obj = GetConditionProxy(_conditionBase.Index);
		if (obj != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref obj);
			mConditionProxyDic.Remove(_conditionBase.Index);
		}
	}

	private void RemoveAllConditionProxy()
	{
		foreach (KeyValuePair<uint, MissionDescribe_ConditionProxy> item in mConditionProxyDic)
		{
			MissionDescribe_ConditionProxy obj = item.Value;
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		mConditionProxyDic.Clear();
	}

	private MissionDescribe_ConditionProxy GetConditionProxy(uint _conditionIndex)
	{
		if (mConditionProxyDic.TryGetValue(_conditionIndex, out var value))
		{
			return value;
		}
		return null;
	}

	public void ChangeMission(World _world, MissionDetailController _missionDetailController, LevelMissionData _levelMissionData)
	{
		ResetData();
		InitData(_world, _missionDetailController, _levelMissionData);
	}

	public void RefreshMission(World _world, LevelMissionData _levelMissionData)
	{
		foreach (LevelMissionConditionBaseGroup successCondition in _levelMissionData.SuccessConditionList)
		{
			foreach (LevelMissionConditionBase conditionBase in successCondition.ConditionBaseList)
			{
				MissionDescribe_ConditionProxy conditionProxy = GetConditionProxy(conditionBase.Index);
				if (conditionProxy != null)
				{
					if (conditionBase.Finished)
					{
						RemoveConditionProxy(_world, _levelMissionData, conditionBase);
					}
					else
					{
						conditionProxy.RefreshData(_world, conditionBase);
					}
				}
			}
		}
	}

	public void OnUpdate(World _world)
	{
		foreach (MissionDescribe_ConditionProxy value in mConditionProxyDic.Values)
		{
			value.RefreshData(_world);
		}
	}
}
