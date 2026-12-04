using CSnap.Math;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Core;

[Name("跟随目标", 0)]
[Category("CustomMovement/Pathfinding")]
public class BATA_FollowTarget : BT_ActionTask
{
	public NavMeshPathStatus navMeshPathStatus = NavMeshPathStatus.PathPartial;

	[Name("目标位置", 0)]
	public BBParameter<Vector3> TargetPos;

	[Name("停止距离", 0)]
	public BBParameter<float> KeepDistance = 1f;

	[Name("强制重新寻路距离", 0)]
	public BBParameter<float> ForceReTriggerDis = 5f;

	private float mCheckArrivalDis;

	private float mCheckForcecReTriggerDis;

	private float3? mLastTarget;

	protected int _pathId;

	protected override void OnExecute()
	{
		base.OnExecute();
		mCheckArrivalDis = KeepDistance.value * KeepDistance.value;
		mCheckForcecReTriggerDis = ForceReTriggerDis.value * ForceReTriggerDis.value;
	}

	protected override void OnUpdate()
	{
		World attachedEntityWorld = Context.AttachedEntityWorld;
		if (LevelUtils.ChecKWorldValid(attachedEntityWorld))
		{
			float3? targetPos = CalcTargetPos();
			if (CheckArrive(mLastTarget))
			{
				EndAction(success: true);
			}
			else if (CheckAutoReTrigger(targetPos))
			{
				TriggerPathFind(attachedEntityWorld, targetPos.Value);
			}
		}
	}

	private void TriggerPathFind(World _world, float3 _tmpTarget)
	{
		if (!Context.AICommand.ComputePath(_tmpTarget, out _pathId, (int)navMeshPathStatus))
		{
			EndAction(success: false);
		}
		else
		{
			mLastTarget = _tmpTarget;
		}
	}

	private bool CheckAutoReTrigger(float3? _targetPos)
	{
		if (!_targetPos.HasValue)
		{
			return false;
		}
		if (!CalcSelfPos().HasValue)
		{
			return false;
		}
		if (!mLastTarget.HasValue)
		{
			return true;
		}
		if (!Context.AICommand.HasPath())
		{
			return true;
		}
		if (math.sqrMagnitude(mLastTarget.Value - _targetPos.Value) > mCheckForcecReTriggerDis)
		{
			return true;
		}
		return false;
	}

	private bool CheckArrive(float3? _targetPos)
	{
		if (!_targetPos.HasValue)
		{
			return false;
		}
		float3? float5 = CalcSelfPos();
		if (!float5.HasValue)
		{
			return false;
		}
		if (!Context.AICommand.HasPath())
		{
			return true;
		}
		return math.sqrMagnitude(_targetPos.Value - float5.Value) < mCheckArrivalDis;
	}

	private float3? CalcTargetPos()
	{
		if (TargetPos != null)
		{
			return TargetPos.value.ToFloat3();
		}
		return null;
	}

	private float3? CalcSelfPos()
	{
		return PawnUtil.GetCombatActor(Context.OwnerEntity)?.GetLogicPos();
	}

	protected override void OnPause()
	{
		OnStop();
	}

	protected override void OnStop()
	{
		if (mLastTarget.HasValue && Context.OwnerEntity != null)
		{
			Context.AICommand.ClearNavMeshPath(_pathId);
		}
		mLastTarget = null;
	}
}
