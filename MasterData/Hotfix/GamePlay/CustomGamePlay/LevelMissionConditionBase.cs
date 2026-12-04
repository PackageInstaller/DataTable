#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg;
using cfg.Level;
using cfg.common;

namespace CustomGamePlay;

public class LevelMissionConditionBase
{
	protected World mWorld;

	protected long mId;

	protected uint mIndex;

	protected int mGroupIndex;

	protected LevelMissionData mMission;

	protected EventCondition mConditionType;

	protected bool mNeedCheckEventName;

	protected List<string> mTargetEventNameList;

	protected LevelMissionConditionParams mConditionXls;

	protected LevelMissionNavigation mNavigationXls;

	protected uint mTargetEntityId;

	protected int mCnt;

	protected bool mIsSuccessCondition;

	protected bool mDirty;

	protected bool mListen;

	protected bool mRet;

	protected int mTargetNum;

	protected int mCurNum;

	protected float mCreateTime;

	protected float mTotalTime = -1f;

	protected bool mHangingUp;

	protected float3? lastPos;

	protected quaternion? lastRot;

	public long Id => mId;

	public uint Index => mIndex;

	public int GroupIndex => mGroupIndex;

	public uint MissionIndex => mMission.Index;

	public EventCondition ConditionType => mConditionType;

	public int TargetNum => mTargetNum;

	public int CurNum => mCurNum;

	public float CreateTime => mCreateTime;

	public float TotalTime => mTotalTime;

	public bool Dirty => mDirty;

	public bool Listen => mListen;

	public bool Finished => mRet;

	public bool IsSuccessCondition => mIsSuccessCondition;

	public uint TargetEntityId => mTargetEntityId;

	public LevelMissionConditionParams ConditionXls => mConditionXls;

	public LevelMissionNavigation NavigationXls => mNavigationXls;

	public bool Init(World _world, uint _index, int _groupIndex, LevelMissionData _levelMission, LevelMissionConditionParams _conditionParamsXls, int _cnt, bool _isSuccessCondition)
	{
		mWorld = _world;
		mConditionXls = _conditionParamsXls;
		mId = _conditionParamsXls.ID;
		mIndex = _index;
		mGroupIndex = _groupIndex;
		mMission = _levelMission;
		mCnt = _cnt;
		mCreateTime = _levelMission.CreateTime;
		mRet = false;
		mDirty = false;
		mIsSuccessCondition = _isSuccessCondition;
		mConditionType = _conditionParamsXls.ConditionType;
		mTargetNum = 0;
		mCurNum = 0;
		mHangingUp = _levelMission.State == ELevelMissionState.HangingUp;
		if (!InitConfig(_conditionParamsXls))
		{
			return false;
		}
		AddListeners();
		return true;
	}

	public bool Init(World _world, LevelMissionData _levelMissionData, LevelMissionConditionNotifyData _conditionNotifyData)
	{
		mWorld = _world;
		mMission = _levelMissionData;
		IPbConfigService service = _world.GetService<IPbConfigService>(EServiceType.PbConfig);
		if (service == null)
		{
			Log.Publish("[LevelMissionError]LevelMissionConditionBase Init ConfigService Is Null!!!");
		}
		Tables tables = service.GetTables();
		if (tables == null)
		{
			Log.Publish("[LevelMissionError]LevelMissionConditionBase Init ConfigService.GetTables() Is Null!!!");
		}
		if (tables.TbLevelMissionConditionParams == null)
		{
			Log.Publish("[LevelMissionError]LevelMissionConditionBase Init ConfigService.GetTables().TbLevelMissionConditionParams Is Null!!!");
		}
		mConditionXls = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLevelMissionConditionParams.Get(_conditionNotifyData.Id);
		if (mConditionXls == null)
		{
			string text = $"{_conditionNotifyData.Id:E}";
			Log.Publish("==========================" + text);
			Log.Publish($"[LevelMissionError]LevelMissionConditionBase Init mConditionXls Is Null!!! _conditionNotifyData.Id : 【{_conditionNotifyData.Id}】");
		}
		if (mConditionXls.NavigationId == 0)
		{
			mNavigationXls = null;
		}
		else
		{
			if (_world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLevelMissionNavigation == null)
			{
				Log.Publish("[LevelMissionError]LevelMissionConditionBase Init ConfigService.GetTables().TbLevelMissionNavigation Is Null!!!");
			}
			_ = mConditionXls.NavigationId;
			mNavigationXls = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLevelMissionNavigation.Get(mConditionXls.NavigationId);
		}
		Modify(_conditionNotifyData);
		return true;
	}

	protected virtual bool InitConfig(LevelMissionConditionParams _conditionParamsXls)
	{
		mTargetEventNameList = _conditionParamsXls.EvnetNameParam;
		mNeedCheckEventName = mTargetEventNameList.Count > 0;
		InitTargetEntityId();
		return true;
	}

	public void Modify(LevelMissionConditionNotifyData _conditionNotifyData)
	{
		mId = _conditionNotifyData.Id;
		mIndex = _conditionNotifyData.Index;
		mGroupIndex = _conditionNotifyData.GroupIndex;
		mIsSuccessCondition = _conditionNotifyData.IsSuccessCondition;
		mTargetNum = _conditionNotifyData.TargetNum;
		mCurNum = _conditionNotifyData.CurNum;
		mCreateTime = _conditionNotifyData.CreateTime;
		mTotalTime = _conditionNotifyData.TotalTime;
		mConditionType = (EventCondition)_conditionNotifyData.ConditionType;
		mTargetEntityId = _conditionNotifyData.TargetEntityId;
		mRet = _conditionNotifyData.Finished;
	}

	public virtual void Clear()
	{
		RemoveListeners();
		mDirty = false;
		mWorld = null;
		mMission = null;
		mId = -1L;
		mIndex = 0u;
		mGroupIndex = 0;
		mCnt = 0;
		mTargetEventNameList = null;
		mNeedCheckEventName = false;
		mIsSuccessCondition = false;
		mRet = false;
		mTargetEntityId = 0u;
		mTargetNum = 0;
		mCurNum = 0;
		mHangingUp = false;
		mConditionXls = null;
		mNavigationXls = null;
	}

	public virtual void DoHangingUp(bool _clear)
	{
		mHangingUp = true;
	}

	public virtual void DoHangingUpEnd(bool _preClear)
	{
		mHangingUp = false;
		mDirty = true;
	}

	public void ChangeCreateTime(float _time)
	{
		mCreateTime = _time;
		OnChangeCreateTime();
	}

	protected virtual void OnChangeCreateTime()
	{
	}

	protected virtual void AddListeners()
	{
	}

	protected virtual void RemoveListeners()
	{
	}

	public float3 GetConditionRootPos()
	{
		if (lastPos.HasValue)
		{
			return lastPos.Value;
		}
		return default;
	}

	public quaternion GetConditionRootRot()
	{
		if (lastRot.HasValue)
		{
			return lastRot.Value;
		}
		return default;
	}

	public float GetTargetDistance()
	{
		return float.MaxValue;
	}

	public void ResetDirty()
	{
		mDirty = false;
	}

	public virtual bool Check()
	{
		return false;
	}

	public bool CheckEventName(string _eventName)
	{
		if (!mNeedCheckEventName)
		{
			return true;
		}
		foreach (string mTargetEventName in mTargetEventNameList)
		{
			if (string.Equals(mTargetEventName, _eventName))
			{
				return true;
			}
		}
		return false;
	}

	protected LevelModuleDataImpl_Ai GetLevelAiImpl()
	{
		return LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(mWorld, EModuleCfgType.AI);
	}

	protected LevelModuleDataImpl_Interact GetLevelInteractImpl()
	{
		return LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Interact>(mWorld, EModuleCfgType.Interact);
	}

	protected void InitTargetEntityId()
	{
		mTargetEntityId = 0u;
		if (mConditionXls.EvnetNameParam.Count == 0)
		{
			return;
		}
		string text = mConditionXls.EvnetNameParam[0];
		if (mConditionType == EventCondition.GuardTarget)
		{
			LevelModuleDataImpl_Ai levelAiImpl = GetLevelAiImpl();
			if (levelAiImpl == null || !levelAiImpl.AllMonsterID.TryGetValue(text, out Dictionary<int, List<uint>> value))
			{
				return;
			}
			{
				foreach (List<uint> value3 in value.Values)
				{
					if (value3.Count > 0)
					{
						mTargetEntityId = value3[0];
						break;
					}
				}
				return;
			}
		}
		if (mConditionType == EventCondition.MoveToTarget || mConditionType == EventCondition.StrongHoldStateChange || mConditionType == EventCondition.CheckAreaEnemyNumGreater || mConditionType == EventCondition.CheckAreaEnemyNumLess || mConditionType == EventCondition.CheckAreaPlayerNumGreater || mConditionType == EventCondition.CheckAreaPlayerNumLess)
		{
			LevelModuleDataImpl_Interact levelInteractImpl = GetLevelInteractImpl();
			if (levelInteractImpl != null)
			{
				Entity entity = levelInteractImpl?.GetEntityByEventName(text);
				if (entity != null)
				{
					mTargetEntityId = entity.ID;
				}
			}
		}
		else if (mConditionType == EventCondition.OccupationArea)
		{
			LevelModuleDataImpl_Interact levelInteractImpl2 = GetLevelInteractImpl();
			if (levelInteractImpl2 != null)
			{
				Entity entityByEventName = levelInteractImpl2.GetEntityByEventName(text);
				if (entityByEventName != null)
				{
					mTargetEntityId = entityByEventName.ID;
				}
			}
		}
		else
		{
			if (mConditionType != EventCondition.AllKill)
			{
				return;
			}
			LevelModuleDataImpl_Ai levelAiImpl2 = GetLevelAiImpl();
			if (levelAiImpl2 == null || !levelAiImpl2.AllMonsterID.TryGetValue(text, out Dictionary<int, List<uint>> value2))
			{
				return;
			}
			foreach (List<uint> value4 in value2.Values)
			{
				if (value4.Count > 0)
				{
					mTargetEntityId = value4[0];
					break;
				}
			}
		}
	}

	public virtual bool NeedCheckListen()
	{
		return Dirty;
	}
}
