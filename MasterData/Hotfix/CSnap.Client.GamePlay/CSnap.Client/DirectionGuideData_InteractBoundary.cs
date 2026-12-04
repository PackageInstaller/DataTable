#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public sealed class DirectionGuideData_InteractBoundary : DirectionGuideDataBase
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
			return true;
		}
		InteractNetDataComponent component = entity.GetComponent<InteractNetDataComponent>();
		if (component == null)
		{
			Log.Error($"[DirectionGuide][DirectionGuideData_InteractBoundary]Create DirectionGuide Error!!! Target Entity Dont Has InteractNetDataComponent!!! TargetEntityId: [{mTargetEntityId}] NavigationId: [{mId}] NavigationType: [{mNavigationType}] SourceId:[{mSourceId}] SubSourceId:[{mSubSourceId}] LevelType : [{mLevelType}]");
			return false;
		}
		Vector3 vector = PawnUtil.GetCombatActor(entity).GetLogicPos().ToVector3();
		mRealTargetPos = vector + mTargetShift;
		return true;
	}

	protected override bool TryGetTarget()
	{
		IAllOfMatcher matcher = Matcher.AllOfTags((int)mTargetTagType);
		Entity[] entities = mWorld.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		if (string.IsNullOrEmpty(mTargetEventName))
		{
			if (entities.Length == 0)
			{
				return false;
			}
			mTargetEntityId = entities[0].ID;
			Vector3 vector = PawnUtil.GetCombatActor(entities[0]).GetLogicPos().ToVector3();
			mRealTargetPos = vector + mTargetShift;
			mHangingUp = false;
			return true;
		}
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			InteractNetDataComponent component = entity.GetComponent<InteractNetDataComponent>();
			if (component != null && string.Equals(component.EventName, mTargetEventName))
			{
				Vector3 vector2 = PawnUtil.GetCombatActor(entity).GetLogicPos().ToVector3();
				mRealTargetPos = vector2 + mTargetShift;
				mTargetEntityId = entity.ID;
				mHangingUp = false;
				return true;
			}
		}
		return false;
	}

	public override bool CheckGuideActive(Vector3 _cameraPos)
	{
		if (mActiveDistance <= 0)
		{
			return true;
		}
		return mDistance < mActiveDistance;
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
		if (entity == null)
		{
			mFinished = true;
			return;
		}
		Entity entity2 = PawnUtil.LocalRoleEntity(mWorld);
		if (entity2 == null)
		{
			mFinished = true;
			return;
		}
		BoundaryListenerComponent component = entity.GetComponent<BoundaryListenerComponent>();
		if (component == null)
		{
			mFinished = true;
			return;
		}
		mFinished = component.StayEntitySet.Contains(entity2.ID);
		float f = Vector3.SqrMagnitude(mRealTargetPos - _cameraPos);
		mDistance = ((!mFinished) ? ((int)Mathf.Sqrt(f)) : 0);
	}
}
