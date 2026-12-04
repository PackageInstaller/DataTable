using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public sealed class DirectionGuideData_Turret : DirectionGuideDataBase
{
	private const float WarningTime = 3f;

	public uint GroupId;

	public bool IsTeamate;

	public bool IsMainBase;

	public bool CanAttack;

	private uint _takeDamageFrame;

	private uint _disappearFrame;

	public uint TakeDamageFrame
	{
		set
		{
			_takeDamageFrame = value;
			_disappearFrame = _takeDamageFrame + (uint)(3f * (float)mWorld.CommandFrameRate);
		}
	}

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
			return false;
		}
		GroupId = TeamUtils.GetTeamGroupId(mWorld, entity);
		IsTeamate = TeamUtils.IsLocalTeamMate(mWorld, entity);
		TurretAvatarInfoComponent component = entity.GetComponent<TurretAvatarInfoComponent, Game>();
		if (component != null)
		{
			IsMainBase = component.IsMainBase;
		}
		Vector3 vector = PawnUtil.GetCombatActor(entity).GetLogicPos().ToVector3();
		mRealTargetPos = vector + TargetShift;
		return true;
	}

	protected override bool TryGetTarget()
	{
		return true;
	}

	public override void CheckFinished(Vector3 _cameraPos)
	{
		mFinished = true;
		if (IsTeamate)
		{
			if (mWorld.CommandFrame < _disappearFrame)
			{
				mFinished = false;
			}
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(mWorld);
		if (entity != null && entity.GetEntityActor<IEntityActor>() is IViewExtend viewExtend)
		{
			HashSet<uint> enemyEntitiesInFrustum = viewExtend.GetEnemyEntitiesInFrustum();
			if (enemyEntitiesInFrustum != null && enemyEntitiesInFrustum.Contains(mTargetEntityId))
			{
				mFinished = true;
			}
			else
			{
				mFinished = false;
			}
			if (!mFinished)
			{
				float num = Vector3.SqrMagnitude(mRealTargetPos - _cameraPos);
				mFinished = mTargetRange > 0f && num < mTargetRange;
				mDistance = -1;
			}
		}
	}
}
