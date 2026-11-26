using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ExecuteKnockBackArgs : IClass
{
	public BaseData attackerData;

	public BaseData executeData;

	public EntityHandle executor;

	public Vector3 attackerPosition;

	public TDamageElementParams.EEntityRotateType entityRotateType;

	public TDamageElementParams.EDamageRotateType rotateType;

	public bool useAttackerCacheInfo;

	public Vector3 attackerForward;

	public float displacementRotation;

	public int knockBackId;

	public int knockBackForce;

	public Vector3 groundCurveRatio;

	public int elementConfigId;

	public int skillId;

	public bool isModifyKnockBackConfig;

	public Vector3 airCurveRatio;

	public bool isLimitHeight;

	public float limitHeight;

	public float limitFallSpeed;

	public TDamageElementParams.HitType hitType;

	public bool hitIgnoreTimeScale;

	public ulong elementUniqueId;

	public bool isPreHit;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetValue(BaseData attackerData, BaseData executeData, EntityHandle executor, Vector3 attackerPosition, TDamageElementParams.EEntityRotateType entityRotateType, TDamageElementParams.EDamageRotateType rotateType, bool useAttackerCacheInfo, Vector3 attackerForward, float displacementRotation, int knockBackId, int knockBackForce, Vector3 groundCurveRatio, int elementConfigId, int skillId, bool isModifyKnockBackConfig, Vector3 airCurveRatio, bool isLimitHeight, float limitHeight, float limitFallSpeed, TDamageElementParams.HitType hitType, bool hitIgnoreTimeScale, ulong elementUniqueId, bool isPreHit = false)
	{
		this.attackerData = attackerData;
		this.executeData = executeData;
		this.executor = executor;
		this.attackerPosition = attackerPosition;
		this.entityRotateType = entityRotateType;
		this.rotateType = rotateType;
		this.useAttackerCacheInfo = useAttackerCacheInfo;
		this.attackerForward = attackerForward;
		this.displacementRotation = displacementRotation;
		this.knockBackId = knockBackId;
		this.knockBackForce = knockBackForce;
		this.groundCurveRatio = groundCurveRatio;
		this.elementConfigId = elementConfigId;
		this.skillId = skillId;
		this.isModifyKnockBackConfig = isModifyKnockBackConfig;
		this.airCurveRatio = airCurveRatio;
		this.isLimitHeight = isLimitHeight;
		this.limitHeight = limitHeight;
		this.limitFallSpeed = limitFallSpeed;
		this.hitType = hitType;
		this.hitIgnoreTimeScale = hitIgnoreTimeScale;
		this.elementUniqueId = elementUniqueId;
		this.isPreHit = isPreHit;
	}

	public void OnReset()
	{
		isPreHit = false;
	}
}
