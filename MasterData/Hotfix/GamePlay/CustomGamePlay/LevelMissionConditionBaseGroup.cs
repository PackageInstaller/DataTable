using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class LevelMissionConditionBaseGroup
{
	private LevelMissionData mMission;

	private int mGroupIndex;

	private List<LevelMissionConditionBase> mConditionBaseList;

	private bool mFinished;

	private bool mInited;

	public LevelMissionData ParentMission => mMission;

	public int Index => mGroupIndex;

	public List<LevelMissionConditionBase> ConditionBaseList => mConditionBaseList;

	public bool Inited => mInited;

	public bool Init(LevelMissionData _parentMission, int _index, List<long> _conditionIdList)
	{
		World world = _parentMission.World;
		mMission = _parentMission;
		mGroupIndex = _index;
		mConditionBaseList = CollectionPool<List<LevelMissionConditionBase>, LevelMissionConditionBase>.Get();
		for (int i = 0; i < _conditionIdList.Count; i++)
		{
			if (!LevelMissionUtils.CreateLevelMissionCondition(world, this, _conditionIdList[i]))
			{
				return false;
			}
		}
		mInited = true;
		return true;
	}

	public void Init(LevelMissionData _parentMission, int _index)
	{
		mMission = _parentMission;
		mGroupIndex = _index;
		mConditionBaseList = CollectionPool<List<LevelMissionConditionBase>, LevelMissionConditionBase>.Get();
		mInited = true;
	}

	public void Clear()
	{
		if (mConditionBaseList != null)
		{
			foreach (LevelMissionConditionBase mConditionBase in mConditionBaseList)
			{
				LevelMissionUtils.PushLevelMissionConditionData(mConditionBase.GetType(), mConditionBase);
			}
			mConditionBaseList.Clear();
			CollectionPool<List<LevelMissionConditionBase>, LevelMissionConditionBase>.Release(mConditionBaseList);
			mConditionBaseList = null;
		}
		mFinished = false;
		mInited = false;
		mGroupIndex = 0;
		mMission = null;
	}

	public void DoHangingUp(bool _clear)
	{
		if (mConditionBaseList == null)
		{
			return;
		}
		foreach (LevelMissionConditionBase mConditionBase in mConditionBaseList)
		{
			mConditionBase?.DoHangingUp(_clear);
		}
	}

	public void DoHangingUpEnd(bool _preClear)
	{
		if (mConditionBaseList == null)
		{
			return;
		}
		foreach (LevelMissionConditionBase mConditionBase in mConditionBaseList)
		{
			mConditionBase?.DoHangingUpEnd(_preClear);
		}
	}

	public void ChangeCreateTime(float _time)
	{
		if (mConditionBaseList == null)
		{
			return;
		}
		foreach (LevelMissionConditionBase mConditionBase in mConditionBaseList)
		{
			mConditionBase?.ChangeCreateTime(_time);
		}
	}

	public LevelMissionConditionBase GetLevelMissionCondition(uint _index)
	{
		if (mConditionBaseList == null)
		{
			return null;
		}
		foreach (LevelMissionConditionBase conditionBase in ConditionBaseList)
		{
			if (_index == conditionBase.Index)
			{
				return conditionBase;
			}
		}
		return null;
	}

	public float GetSqrDis(World _world, float3 _fromPos)
	{
		float num = float.MaxValue;
		if (mConditionBaseList == null)
		{
			return num;
		}
		foreach (LevelMissionConditionBase mConditionBase in mConditionBaseList)
		{
			Entity entity = _world.GetEntity(mConditionBase.TargetEntityId);
			if (entity == null)
			{
				continue;
			}
			CombatActor combatActor = PawnUtil.GetCombatActor(entity);
			if (combatActor != null)
			{
				float num2 = math.lengthsq(_fromPos - combatActor.GetLogicPos());
				if (num2 < num)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	public int GetAllTargetNum()
	{
		int num = 0;
		if (mConditionBaseList == null)
		{
			return num;
		}
		foreach (LevelMissionConditionBase mConditionBase in mConditionBaseList)
		{
			num += mConditionBase.TargetNum;
		}
		return num;
	}

	public int GetAllCurNum()
	{
		int num = 0;
		if (mConditionBaseList == null)
		{
			return num;
		}
		foreach (LevelMissionConditionBase mConditionBase in mConditionBaseList)
		{
			num += mConditionBase.CurNum;
		}
		return num;
	}

	public float GetProgress()
	{
		if (GetAllTargetNum() == 0)
		{
			return 0f;
		}
		return (float)GetAllCurNum() / (float)GetAllTargetNum();
	}

	public bool TryDropItem(World _world, LevelModuleDataImpl_DropItem _impl, List<int> _drop)
	{
		if (!CheckFinished())
		{
			return false;
		}
		if (mConditionBaseList == null)
		{
			return false;
		}
		if (mConditionBaseList.Count == 0)
		{
			return false;
		}
		float3 conditionRootPos = mConditionBaseList[0].GetConditionRootPos();
		quaternion conditionRootRot = mConditionBaseList[0].GetConditionRootRot();
		_impl.SpawnDropItemByPlanID(_world, conditionRootPos, conditionRootRot, 0u, _drop);
		return true;
	}

	public void SetFinished()
	{
		mFinished = true;
	}

	public bool CheckFinished()
	{
		return mFinished;
	}

	public bool CheckIsSuccessGroup()
	{
		return mGroupIndex > 0;
	}

	public bool CheckIsFailureGroup()
	{
		return mGroupIndex < 0;
	}
}
