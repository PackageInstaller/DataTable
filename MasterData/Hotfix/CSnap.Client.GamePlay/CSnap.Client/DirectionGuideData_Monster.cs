using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public sealed class DirectionGuideData_Monster : DirectionGuideDataBase
{
	protected override bool InitConfig()
	{
		if (!base.InitConfig())
		{
			return false;
		}
		Entity entity = mWorld.GetEntity(mTargetEntityId);
		if (entity == null)
		{
			mHangingUp = true;
		}
		return true;
	}

	protected override bool TryGetTarget()
	{
		return TryGetTarget_Mons();
	}

	private bool TryGetTarget_Mons()
	{
		INoneOfMatcher matcher = Matcher.AllOfTags(1003).NoneOfTags(17);
		Entity[] entities = mWorld.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		if (string.IsNullOrEmpty(mTargetEventName))
		{
			if (entities.Length == 0)
			{
				return false;
			}
			mTargetEntityId = entities[0].ID;
			mHangingUp = false;
			return true;
		}
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			if (!PawnUtil.IsDead(entity))
			{
				MonsterInstanceIdComponent component = entity.GetComponent<MonsterInstanceIdComponent>();
				if (component != null && string.Equals(component.EventName, mTargetEventName))
				{
					mTargetEntityId = entity.ID;
					mHangingUp = false;
					return true;
				}
			}
		}
		return false;
	}

	public override void CheckFinished(Vector3 _cameraPos)
	{
		base.CheckFinished(_cameraPos);
		if (mHangingUp && !TryGetTarget())
		{
			mFinished = false;
			return;
		}
		Entity entity = mWorld.GetEntity(mTargetEntityId);
		if (entity == null || PawnUtil.IsDead(entity))
		{
			mHangingUp = true;
			return;
		}
		Vector3 vector = PawnUtil.GetCombatActor(entity).GetLogicPos().ToVector3();
		mRealTargetPos = vector + TargetShift;
		float num = Vector3.SqrMagnitude(mRealTargetPos - _cameraPos);
		mFinished = mTargetRange > 0f && num < mTargetRange;
		mDistance = ((!mFinished) ? ((int)Mathf.Sqrt(num)) : 0);
	}
}
