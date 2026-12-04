using System;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using cfg.common;

namespace CSnap.Server;

[Name("Bot AimTarget", 0)]
[Category("行为树/Bot")]
public class BTAT_AimTarget : BT_ActionTask
{
	public BBParameter<int> targetEntityId;

	private float3 _logicRotation;

	private float3 _logicAimRotation;

	private AiAttr _aiAttr;

	protected override void OnExecute()
	{
		base.OnExecute();
		RoleAvatarInfoComponent component = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		_aiAttr = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld).GetAIRoleAttrConfigWithAiID(component.AiId);
	}

	protected override void OnUpdate()
	{
		if (Context.OwnerEntity != null)
		{
			Entity entity = Context.AttachedEntityWorld.GetEntity((uint)targetEntityId.value);
			if (entity == null || !PawnUtil.IsAlive(entity))
			{
				EndAction(success: true);
				return;
			}
			TransformPositionComponent component = Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>();
			TransformPositionComponent component2 = entity.GetComponent<TransformPositionComponent, Game>();
			float3 float5 = math.normalize(component2.LogicPosition - component.LogicPosition);
			float3 float6 = (_logicRotation = math.degrees(quaternion.LookRotation(float5, float3.up).ToEular()));
			PlayerCurrentWeaponComponent component3 = Context.OwnerEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
			if (component3 != null)
			{
				Entity entity2 = Context.AttachedEntityWorld.GetEntity(component3.CurrentWeaponEntityId);
				if (entity2 != null)
				{
					WeaponTagComponent component4 = entity2.GetComponent<WeaponTagComponent, Game>();
					CustomGamePlay.WeaponType weaponType = WeaponTypeUtil.GetWeaponType(component4.WeaponId);
					MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(component4.WeaponId);
					if (weaponType == CustomGamePlay.WeaponType.MainWeapon && mainWeaponSubType == MainWeaponSubType2.SniperGun)
					{
						float3 logicPosition = component2.LogicPosition;
						float3 logicPosition2 = component.LogicPosition;
						logicPosition.y++;
						logicPosition2.y += 1.62f;
						float6 = math.degrees(quaternion.LookRotation(math.normalize(logicPosition - logicPosition2), float3.up).ToEular());
						float5 = logicPosition - logicPosition2;
					}
					if (entity2.GetComponent<BaseCombatActorComponent>().BaseCombatActor is CombatActorWeapon combatActorWeapon)
					{
						float3 startPositionForFiringTrace = CameraUtil.GetStartPositionForFiringTrace(Context.AttachedEntityWorld, combatActorWeapon, isFromMuzzleSocket: true, isSimulate: false);
						IPhysicsService service = Context.AttachedEntityWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
						int bulletCheckAllFlagBasic = PhysicsLayerDefine.GetBulletCheckAllFlagBasic();
						ImpactInfo impactInfo = new ImpactInfo();
						if (service.SingleLineCheck(distance: math.length(float5) + 10f, world: Context.AttachedEntityWorld, startTrace: startPositionForFiringTrace, direction: float5, traceFlag: bulletCheckAllFlagBasic, impactInfo: ref impactInfo) && (uint)impactInfo.HitEntityId == 0)
						{
							float3 logicPosition3 = component2.LogicPosition;
							logicPosition3.y += 1.62f;
							float6 = math.degrees(quaternion.LookRotation(math.normalize(logicPosition3 - startPositionForFiringTrace), float3.up).ToEular());
							float5 = logicPosition3 - startPositionForFiringTrace;
						}
					}
				}
			}
			float x = RandomUtil.worldRandomFloat(0f, MathF.PI * 2f);
			float num = RandomUtil.worldRandomFloat(1f, 2f);
			if (_aiAttr != null)
			{
				float min = (float)_aiAttr.AimOffsetRadius.get_Item(0) * 0.001f;
				float max = (float)_aiAttr.AimOffsetRadius.get_Item(1) * 0.001f;
				num = RandomUtil.worldRandomFloat(min, max);
			}
			float2 float7 = math.float2(math.cos(x), math.sin(x)) * num;
			float3 logicAimRotation = float6 + new float3(float7.y, float7.x, 0f);
			logicAimRotation.x = math.clamp(logicAimRotation.x, -89f, 89f);
			logicAimRotation.y = math.fmod(logicAimRotation.y + 180f, 360f) - 180f;
			_logicAimRotation = logicAimRotation;
		}
		TransformRotationComponent component5 = Context.OwnerEntity.GetComponent<TransformRotationComponent, Game>();
		float3 zero = float3.zero;
		if (component5 != null)
		{
			zero = component5.LogicRotation;
			PlayerAimViewComponent component6 = Context.OwnerEntity.GetComponent<PlayerAimViewComponent, Game>();
			float3 zero2 = float3.zero;
			if (component6 != null)
			{
				zero2 = component6.LogicAimRotation;
				float maxDelta = BotUtility.GetRotateSpeed(Context.AttachedEntityWorld, Context.OwnerEntity, zero.y, _logicRotation.y) * Context.AttachedEntityWorld.ConstantCommandFrameInterval;
				zero.y = Mathf.MoveTowardsAngle(zero.y, _logicRotation.y, maxDelta);
				component5.LogicRotation = zero;
				zero2.y = Mathf.MoveTowardsAngle(zero2.y, _logicAimRotation.y, maxDelta);
				zero2.x = Mathf.MoveTowardsAngle(zero2.x, _logicAimRotation.x, maxDelta);
				component6.LogicAimRotation = zero2;
				float num2 = math.abs(component5.LogicRotation.y - _logicRotation.y);
				float num3 = math.abs(component6.LogicAimRotation.y - _logicAimRotation.y);
				if (num2 <= 1f && num3 <= 1f)
				{
					EndAction(success: true);
				}
			}
			else
			{
				EndAction(success: false);
			}
		}
		else
		{
			EndAction(success: false);
		}
	}
}
