#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;

namespace CSnap.Gameplay;

public abstract class TPSBaseEntityActor : EntityActor, ITPSBaseActor, IEntityActor, IBeAttackAble, IBeAttackAbleColliderDetailHandler, IAnimatorProxy, ITransformView
{
	public virtual Entity AttackAbleEntity => OwnerEntity;

	public virtual Action<ApplyDamageInfo> OnTakenDamage { get; set; }

	protected override void OnInit(World world, Entity ownerEntity)
	{
		OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor.OnInitialize();
	}

	protected override void OnShutdown()
	{
		OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor.OnShutDown();
	}

	public override void Execute()
	{
		base.Execute();
		if (IsExecute)
		{
			OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor.OnExecute();
		}
	}

	public override void MonoUpdate(float deltaTime)
	{
		base.MonoUpdate(deltaTime);
		OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor.OnMonoUpdate(deltaTime);
	}

	public override void NetExecute()
	{
		base.NetExecute();
		OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor.OnNetExecute();
	}

	public virtual void OnTakenDamageActor(ApplyDamageInfo damageInfo)
	{
	}

	public virtual void OnTakenDamageActor_Client(ApplyDamageInfo damageInfo)
	{
	}

	public virtual void OnTakenPointDamageActor(ApplyPointDamageInfo pointDamageInfo)
	{
	}

	public virtual void OnTakenRadialDamageActor(ApplyRadialDamageInfo radialDamageInfo)
	{
	}

	public virtual void OnKilled(BattleKillNotifyKeyMsg msg)
	{
	}

	public virtual void OnRespawn()
	{
	}

	public virtual bool SingleLineCheckDetails(World world, uint detailEntityID, float3 startTrace, float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo)
	{
		Log.Error($"[TPSBaseEntityActor] SingleLineCheckDetails failed. type:{GetType()}  detailEntityID:{detailEntityID}");
		return false;
	}

	public virtual bool MultiLineCheckDetails(World world, uint detailEntityID, float3 startTrace, float3 direction, float distance, int traceFlag, ref List<ImpactInfo> impactList)
	{
		Log.Error($"[TPSBaseEntityActor] MultiLineCheckDetails failed. type:{GetType()}  detailEntityID:{detailEntityID}");
		return false;
	}

	public virtual void GetQualityUpdateFrequency(int distanceLOD, out int updateFrameGroupCount)
	{
		updateFrameGroupCount = 0;
	}

	public virtual void AnimationUpdate(float deltaTime, bool lowUpdateRateEnabled = false)
	{
	}

	public virtual void MonoUpdateAnimationJob(float deltaTime)
	{
	}

	public virtual byte PlayMontage(string montageName, byte overrideAnimLayer = 0, float speed = 1f, int abilityID = 0)
	{
		return 0;
	}

	public string GetCurrentMontageNameByLayer(byte layerIndex)
	{
		return string.Empty;
	}

	public virtual void ForceResetAnimation()
	{
	}

	public virtual void ForceRebindAndAnimate()
	{
	}

	public virtual void PlayMontageThroughLogicSocket(string animationClipPath, float fadeDuration, float speed, byte AIMontageType, float timeSinceTrigger)
	{
	}

	public virtual void StopMotageThroughLogicSocket(byte AIMontageType)
	{
	}

	public virtual void ChangeAnimatorCullingMode(CAnimatorCullingMode newMode)
	{
	}

	public virtual void ResetAnimatorCullingMode()
	{
	}

	public virtual CAnimatorCullingMode GetAnimatorCullingMode()
	{
		return CAnimatorCullingMode.AlwaysAnimate;
	}

	public virtual void SetPosition(float3 position)
	{
		CachedTransform.position = position.ToVector3();
	}

	public virtual void SetRotationEuler(float3 rotation)
	{
		CachedTransform.rotation = rotation.ToQuaternion();
	}

	public virtual void SetRotation(quaternion rotation)
	{
		CachedTransform.rotation = rotation.ToQuaternion();
	}

	public virtual void SetAvatarPosition(float3 position)
	{
	}

	public virtual void SetAvatarRotation(quaternion rotation)
	{
	}

	public virtual float3 GetAvatarPosition()
	{
		return GetPosition();
	}

	public virtual void SetEnable(bool isEnable)
	{
	}

	public virtual void SetVisual(bool value)
	{
		CachedTransform.gameObject.SetActive(value);
	}

	public virtual float3 GetPosition()
	{
		return CachedTransform.position.ToFloat3();
	}

	public virtual float3 GetRotationEuler()
	{
		return CachedTransform.rotation.eulerAngles.ToFloat3();
	}

	public virtual quaternion GetRotation()
	{
		return CachedTransform.rotation.ToQuaternion();
	}

	public virtual float3 GetForward()
	{
		return CachedTransform.forward.ToFloat3();
	}
}
