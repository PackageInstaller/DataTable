#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public class LocalPlayerVaultMoveSystem : PreExecuteSystemBase<Game>
{
	private static bool IsDebugMode;

	private const float drawLineDuration = 15f;

	private List<ImpactInfo> _impactInfos = new List<ImpactInfo>();

	public override bool ExecuteInOBMode => false;

	public LocalPlayerVaultMoveSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1002);
	}

	protected override void PreExecute(Entity entity)
	{
		if (GetSingletonComponent<ReplicatedSessionComponent>().ConnectionState != EConnectionState.Connected)
		{
			return;
		}
		World world = GetWorld();
		if (!world.IsRunningClient() || !entity.IsAutonomousEntity(world))
		{
			return;
		}
		if (!PreCheck(world, entity))
		{
			ClearVaultTargetInfo(entity);
			return;
		}
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		VaultMoveConfig vaultMoveConfig = null;
		if (!(entity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor is CombatBasePawnActor combatBasePawnActor))
		{
			Log.Error($"[LocalPlayerVaultMove] entity{entity.ID} combatActor is null");
			return;
		}
		MovementConfigBase moveConfigByState = combatBasePawnActor.GetMoveConfigByState(EMoveState.VaultMove);
		if (!(moveConfigByState is VaultMoveConfig))
		{
			return;
		}
		vaultMoveConfig = moveConfigByState as VaultMoveConfig;
		if (GetCurrentObstacleType(world, entity, service, vaultMoveConfig, out var moveTargetInfo))
		{
			ProcessVaultTargetInfo(entity, vaultMoveConfig, ref moveTargetInfo);
			vaultMoveConfig.SetTargetInfo(moveTargetInfo);
			if (AbilityUtils.TryTriggerAbilitySlot(world, entity.ID, EAbilitySlotType.VaultMove))
			{
				MoveUtil.TryChangeServerMoveState_Vault(world, entity, moveTargetInfo);
				MoveUtil.ChangeMoveState(world, entity, entity.ID, vaultMoveConfig);
				ClearVaultTargetInfo(entity);
			}
		}
	}

	private bool PreCheck(World world, Entity entity)
	{
		if (GameModeUtils.IsPVPMode(world))
		{
			SpecialMoveComponent component = entity.GetComponent<SpecialMoveComponent, Game>();
			if (component == null || !component.AutoVault)
			{
				return false;
			}
		}
		VelocityComponent component2 = entity.GetComponent<VelocityComponent, Game>();
		if (component2 == null || !component2.IsGrounded || component2.DesiredVelocity.Equals(float3.zero))
		{
			return false;
		}
		MovementFSMComponent component3 = entity.GetComponent<MovementFSMComponent, Game>();
		ESubMoveState subMoveState = component3.SubMoveState;
		if (subMoveState != ESubMoveState.Walk_Sprint && subMoveState != ESubMoveState.Walk_Gallop)
		{
			return false;
		}
		if (component3.AirState != EAirState.Grounded)
		{
			return false;
		}
		bool flag = AbilityUtils.CheckVirtualAbilityAvailableBySlot(world, entity.ID, EAbilitySlotType.VaultMove);
		return (byte)(1u & (flag ? 1u : 0u)) != 0;
	}

	private float DistancePointToPlane(float3 point, float3 planeNormal, float3 planePoint)
	{
		return math.dot(planeNormal, point - planePoint);
	}

	private void ClearVaultTargetInfo(Entity entity)
	{
		SpecialMoveComponent component = entity.GetComponent<SpecialMoveComponent, Game>();
		if (component == null)
		{
			Log.Error($"目标{entity.ID}身上没有specialMoveComponent仍然尝试翻越？");
			return;
		}
		component.VaultTargetInstanceID = 0;
		component.DetectedVaultTargetTime = 0f;
	}

	private bool GetCurrentObstacleType(World world, Entity entity, IPhysicsService physicsService, VaultMoveConfig vaultMoveConfig, out VaultMoveTargetInfo moveTargetInfo)
	{
		moveTargetInfo = default;
		if (!(entity.GetEntityActor<IEntityActor>() is IKinematicCharacterControllerProxy kinematicCharacterControllerProxy))
		{
			return false;
		}
		Collider groundCollider = kinematicCharacterControllerProxy.GetGroundCollider();
		if (groundCollider == null)
		{
			return false;
		}
		VaultMovePawnSettingStruct pawnSettingStruct = vaultMoveConfig.pawnSetting.PawnSettingStruct;
		TransformPositionComponent component = entity.GetComponent<TransformPositionComponent, Game>();
		TransformRotationComponent component2 = entity.GetComponent<TransformRotationComponent, Game>();
		float3 to = math.normalize(MoveUtil.ProjectOnPlane(entity.GetComponent<VelocityComponent, Game>().DesiredVelocity, float3.up));
		float3 float5 = math.mul(quaternion.Euler(math.radians(component2.LogicRotation)), float3.forward);
		int obstacleFlag = PhysicsLayerDefine.GetObstacleFlag();
		float startVaultAngle = pawnSettingStruct.StartVaultAngle;
		int i = 0;
		ObstacleTypeConfig obstacleTypeConfig = default;
		ImpactInfo impactInfo = new ImpactInfo();
		ImpactInfo target = new ImpactInfo();
		for (; i < 4; i++)
		{
			ObstacleHeight obstacleHeight = (ObstacleHeight)i;
			if (!pawnSettingStruct.ObstacleTypeDict.TryGetValue(obstacleHeight, out var value))
			{
				break;
			}
			float3 float6 = component.LogicPosition + new float3(0f, value.Height, 0f);
			float num = pawnSettingStruct.DetectedObstacleDistance;
			float num2 = math.cos(math.radians(pawnSettingStruct.StartVaultAngle));
			if (num2 > 0f)
			{
				num /= num2;
			}
			bool flag = physicsService.SingleLineCheck(world, float6, float5, num, obstacleFlag, ref impactInfo);
			if (flag)
			{
				if (impactInfo.InstanceId.Equals(groundCollider.GetInstanceID()))
				{
					_ = IsDebugMode;
					flag = false;
				}
				if (i > 0 && !impactInfo.InstanceId.Equals(target.InstanceId))
				{
					_ = IsDebugMode;
					flag = false;
				}
			}
			if (flag)
			{
				ProcessHitNormal(ref impactInfo.HitNormal);
				if (!(DistancePointToPlane(float6, impactInfo.HitNormal, impactInfo.HitLocation) <= pawnSettingStruct.DetectedObstacleDistance))
				{
					_ = IsDebugMode;
					ClearVaultTargetInfo(entity);
					return false;
				}
				float3 float7 = -1f * impactInfo.HitNormal;
				bool flag2 = math.AngleBetween(float7, to) <= (double)startVaultAngle;
				bool flag3 = math.AngleBetween(float7, float5) <= (double)startVaultAngle;
				if (!flag2 || !flag3)
				{
					_ = IsDebugMode;
					ClearVaultTargetInfo(entity);
					return false;
				}
				ImpactInfo.Copy(impactInfo, ref target);
				obstacleTypeConfig = value;
				continue;
			}
			if (i == 0)
			{
				ClearVaultTargetInfo(entity);
				return false;
			}
			if (target.InstanceId == 0)
			{
				break;
			}
			if (entity.GetComponent<MovementFSMComponent, Game>().SubMoveState != ESubMoveState.Walk_Gallop)
			{
				SpecialMoveComponent component3 = entity.GetComponent<SpecialMoveComponent, Game>();
				if (target.InstanceId != component3.VaultTargetInstanceID)
				{
					component3.VaultTargetInstanceID = target.InstanceId;
					component3.DetectedVaultTargetTime = world.CommandFrameTime;
					return false;
				}
				if (world.CommandFrameTime - component3.DetectedVaultTargetTime < vaultMoveConfig.detectedVaultContinuousTime)
				{
					return false;
				}
			}
			ProcessHitNormal(ref target.HitNormal);
			if (!(DistancePointToPlane(target.StartPosition, target.HitNormal, target.HitLocation) <= pawnSettingStruct.ObstacleStraightLineDistance))
			{
				_ = IsDebugMode;
				return false;
			}
			float num3 = 0f;
			float3 float8 = float5;
			float3 float9 = target.HitLocation + -1f * float8 * pawnSettingStruct.BodyRadius;
			if (physicsService.SingleLineCheck(world, float9, float3.down, pawnSettingStruct.DownRayLength, obstacleFlag, ref impactInfo))
			{
				moveTargetInfo.StartPoint = impactInfo.HitLocation;
				if (math.abs(component.LogicPosition.y - impactInfo.HitLocation.y) > pawnSettingStruct.StartPointYMaxOffset)
				{
					num3 = float9.y - component.LogicPosition.y;
					moveTargetInfo.StartPoint.y = component.LogicPosition.y;
				}
				else
				{
					num3 = float9.y - impactInfo.HitLocation.y;
				}
				if (IsDebugMode)
				{
					physicsService.DrawLine(target.HitLocation, float9, DebugColor.kColorWhite, 15f);
					physicsService.DrawLine(float9, impactInfo.HitLocation, DebugColor.kColorGreen, 15f);
				}
				ProcessHitNormal(ref impactInfo.HitNormal);
				float3 float10 = target.HitLocation + float8 * pawnSettingStruct.EdgeOffset;
				float y = value.Height - obstacleTypeConfig.Height;
				float3 float11 = float10 + new float3(0f, y, 0f);
				if (physicsService.SingleLineCheck(world, float11, float10, obstacleFlag, ref impactInfo))
				{
					float3 float12 = new float3(0f, pawnSettingStruct.BodyRadius + 0.05f, 0f);
					if (CheckRayStartPointIsInWall(world, physicsService, impactInfo.HitLocation + float12, obstacleFlag, pawnSettingStruct.BodyRadius))
					{
						_ = IsDebugMode;
						return false;
					}
					moveTargetInfo.EdgePoint = impactInfo.HitLocation;
					float x = (float)math.AngleBetween(-1f * target.HitNormal, float5);
					float num4 = value.VaultalbeWidth;
					float num5 = math.cos(math.radians(x));
					if (num5 > 0f)
					{
						num4 /= num5;
					}
					_ = IsDebugMode;
					bool flag4 = obstacleTypeConfig.IsVaultable;
					if (flag4)
					{
						float3 float13 = target.HitLocation + float8 * num4;
						float3 float14 = float13 + new float3(0f, y, 0f);
						bool flag5 = CheckRayStartPointIsInWall(world, physicsService, float14, obstacleFlag);
						if (!flag5)
						{
							bool flag6 = physicsService.SingleLineCheck(world, float14, float11, obstacleFlag, ref impactInfo);
							flag5 |= flag6;
							if (IsDebugMode)
							{
								physicsService.DrawLine(float14, float11, DebugColor.kColorRed, 2f);
							}
							if (!flag5)
							{
								flag5 = physicsService.SingleLineCheck(world, float14, float13, obstacleFlag, ref impactInfo);
								if (IsDebugMode)
								{
									physicsService.DrawLine(float14, float13, DebugColor.kColorYellow, 2f);
								}
							}
							_ = IsDebugMode;
						}
						flag4 &= !flag5;
					}
					bool isClimbable = obstacleTypeConfig.IsClimbable;
					moveTargetInfo.VaultMoveType = (flag4 ? VaultMoveType.VaultMove : (isClimbable ? VaultMoveType.ClimbMove : VaultMoveType.None));
					_ = IsDebugMode;
					if (moveTargetInfo.VaultMoveType == VaultMoveType.None)
					{
						_ = IsDebugMode;
						return false;
					}
					if (flag4)
					{
						float3 float15 = target.HitLocation + float8 * num4;
						float3 hitLocation = target.HitLocation;
						if (CheckRayStartPointIsInWall(world, physicsService, float15, obstacleFlag))
						{
							if (!physicsService.SingleLineCheck(world, hitLocation, float15, obstacleFlag, ref impactInfo))
							{
								_ = IsDebugMode;
								return false;
							}
							float15 = impactInfo.HitLocation;
						}
						if (!physicsService.SingleLineCheck(world, float15, hitLocation, obstacleFlag, ref impactInfo))
						{
							if (IsDebugMode)
							{
								physicsService.DrawLine(float15, hitLocation, DebugColor.kColorcyan, 15f);
							}
							return false;
						}
						float3 hitLocation2 = impactInfo.HitLocation;
						float3 hitNormal = impactInfo.HitNormal;
						ProcessHitNormal(ref hitNormal);
						float num6 = ((num5 > 0f) ? (pawnSettingStruct.BodyRadius / num5) : pawnSettingStruct.BodyRadius);
						float3 float16 = hitLocation2 + float8 * (pawnSettingStruct.EndOffset + num6);
						bool flag7;
						if (!CheckRayStartPointIsInWall(world, physicsService, float16, obstacleFlag, pawnSettingStruct.BodyRadius))
						{
							flag7 = physicsService.SphereCheck(world, float16, float3.down, pawnSettingStruct.BodyRadius, num3, obstacleFlag, ref impactInfo);
						}
						else
						{
							if (!pawnSettingStruct.ObstacleTypeDict.TryGetValue(obstacleHeight + 1, out var value2))
							{
								if (IsDebugMode)
								{
									physicsService.DrawLine(float16, _impactInfos[0].HitObjPosition, DebugColor.kColorcyan, 15f);
								}
								return false;
							}
							float num7 = value2.Height - value.Height;
							float3 float17 = float16 + new float3(0f, num7, 0f);
							if (CheckRayStartPointIsInWall(world, physicsService, float17, obstacleFlag, pawnSettingStruct.BodyRadius))
							{
								if (IsDebugMode)
								{
									physicsService.DrawLine(float16, _impactInfos[0].HitObjPosition, DebugColor.kColorcyan, 15f);
								}
								return false;
							}
							num3 += num7;
							flag7 = physicsService.SphereCheck(world, float17, float3.down, pawnSettingStruct.BodyRadius, num3, obstacleFlag, ref impactInfo);
							if (flag7)
							{
								if (impactInfo.HitLocation.y > moveTargetInfo.StartPoint.y + pawnSettingStruct.MaxVaultStepHeight)
								{
									if (IsDebugMode)
									{
										physicsService.DrawLine(float17, impactInfo.HitLocation, DebugColor.kColorcyan, 15f);
									}
									return false;
								}
							}
							else if (IsDebugMode)
							{
								physicsService.DrawLine(float17, float17 + float3.down * num3, DebugColor.kColorRed, 15f);
							}
						}
						if (flag7)
						{
							moveTargetInfo.EndPoint = impactInfo.HitLocation;
						}
						else
						{
							moveTargetInfo.EndPoint = float16 + float3.down * num3;
							if (IsDebugMode)
							{
								physicsService.DrawLine(float16, moveTargetInfo.EndPoint, DebugColor.kColorGreen, 15f);
							}
						}
					}
					else if (isClimbable)
					{
						float3 float18 = target.HitLocation + pawnSettingStruct.BodyRadius * pawnSettingStruct.BodyRadius;
						float3 float19 = float18 + new float3(0f, y, 0f);
						if (CheckRayStartPointIsInWall(world, physicsService, float19, obstacleFlag))
						{
							_ = IsDebugMode;
							return false;
						}
						bool flag8 = physicsService.SingleLineCheck(world, float19, float18, obstacleFlag, ref impactInfo);
						if (IsDebugMode)
						{
							physicsService.DrawLine(float19, float18, DebugColor.kColorcyan, 15f);
						}
						if (!flag8)
						{
							return false;
						}
						moveTargetInfo.EndPoint = impactInfo.HitLocation;
					}
					if (IsDebugMode)
					{
						physicsService.DrawLine(moveTargetInfo.StartPoint, moveTargetInfo.EdgePoint, DebugColor.kColorBlue, 15f);
						physicsService.DrawLine(moveTargetInfo.EndPoint, moveTargetInfo.EdgePoint, DebugColor.kColorYellow, 15f);
					}
					break;
				}
				_ = IsDebugMode;
				return false;
			}
			_ = IsDebugMode;
			return false;
		}
		if (i > 0 && i < 4)
		{
			moveTargetInfo.ObstacleType = (ObstacleHeight)(i - 1);
			if (moveTargetInfo.VaultMoveType == VaultMoveType.None)
			{
				Log.Error("[LocalPlayerVaultMove]翻越成功但翻越type为none？");
				return false;
			}
			return true;
		}
		return false;
	}

	private void ProcessHitNormal(ref float3 hitNormal)
	{
		hitNormal.y = 0f;
	}

	private bool CheckRayStartPointIsInWall(World world, IPhysicsService physicsService, float3 checkObstacleVaultableStartPoint, int traceFlag, float sphereRaidus = 0.1f)
	{
		return physicsService.OverlapSphereNonAlloc(world, checkObstacleVaultableStartPoint, sphereRaidus, traceFlag, ref _impactInfos, 1, bIsIgnoreDetailCheck: false, isDrawDebug: true, DebugColor.kColorMagenta, 15f) > 0;
	}

	private void ProcessVaultTargetInfo(Entity entity, VaultMoveConfig vaultMoveConfig, ref VaultMoveTargetInfo vaultMoveTargetInfo)
	{
		vaultMoveTargetInfo.VisualEdgePoint = vaultMoveTargetInfo.EdgePoint;
		if (vaultMoveTargetInfo.VaultMoveType == VaultMoveType.VaultMove)
		{
			float x = (vaultMoveTargetInfo.StartPoint.y + vaultMoveTargetInfo.EndPoint.y) * 0.5f;
			vaultMoveTargetInfo.EdgePoint.y = math.max(x, vaultMoveTargetInfo.EdgePoint.y - vaultMoveConfig.animBaseHeight);
		}
	}
}
