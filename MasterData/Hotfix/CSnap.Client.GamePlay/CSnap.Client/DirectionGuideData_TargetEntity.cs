using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public sealed class DirectionGuideData_TargetEntity : DirectionGuideDataBase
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
		if (!TryGetTarget_Interact())
		{
			return TryGetTarget_Mons();
		}
		return true;
	}

	private bool TryGetTarget_Interact()
	{
		if (mTargetTagType != GameTagEnumExtend.InteractTag)
		{
			return false;
		}
		INoneOfMatcher matcher = Matcher.AllOfTags(1009).NoneOfTags(17, 18);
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
			InteractNetDataComponent component = entity.GetComponent<InteractNetDataComponent>();
			if (component != null && string.Equals(component.EventName, mTargetEventName))
			{
				mTargetEntityId = entity.ID;
				mHangingUp = false;
				return true;
			}
		}
		return false;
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
		}
		else
		{
			CalStateAndDis(_cameraPos);
		}
	}

	public override bool CheckGuideActive(Vector3 _cameraPos)
	{
		CalStateAndDis(_cameraPos);
		if (mActiveDistance <= 0)
		{
			return true;
		}
		return mDistance < mActiveDistance;
	}

	private void CalStateAndDis(Vector3 _cameraPos)
	{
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
