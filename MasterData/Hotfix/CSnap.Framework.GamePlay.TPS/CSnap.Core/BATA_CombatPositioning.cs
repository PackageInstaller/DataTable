using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using cfg.common;

namespace CSnap.Core;

[Name("Bot CombatPosition", 0)]
[Category("行为树/Bot")]
public class BATA_CombatPositioning : BT_ActionTask
{
	private enum DodgeStateType
	{
		STEADY_ON,
		SLIDE_LEFT,
		SLIDE_RIGHT,
		JUMP,
		NUM_ATTACK_STATES
	}

	public BBParameter<int> targetEntityId;

	private DodgeStateType dodgeState;

	private float nextDodgeStateTimestamp;

	private bool firstDodge = true;

	private const float dodgeRange = 80f;

	private const float jumpChance = 40f;

	private float3 _lastPosition;

	private static List<float3> directions = new List<float3>
	{
		new float3(0f, 0f, -1f),
		new float3(1f, 0f, -1f),
		new float3(-1f, 0f, -1f),
		new float3(1f, 0f, 0f),
		new float3(-1f, 0f, 0f),
		new float3(1f, 0f, 1f),
		new float3(-1f, 0f, 1f)
	};

	private int _pathId;

	private BotPositionInfo targetPositionInfo;

	private float nextDetectTime;

	private float intervalTime;

	private float detectDistance;

	private AiAttr selfAiAttr;

	private float shootDistance;

	private uint _turretId;

	private float3 _turretCenter = float3.zero;

	private float _turretRadius;

	private bool nearTurret;

	private const float HorizontalSpeed = 5.5f;

	private int environmentFlag;

	private bool checkVertical;

	protected override string OnInit()
	{
		firstDodge = true;
		nextDodgeStateTimestamp = 0f;
		dodgeState = DodgeStateType.STEADY_ON;
		return base.OnInit();
	}

	protected override void OnExecute()
	{
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)targetEntityId.value);
		if (entity == null || PawnUtil.IsDead(entity))
		{
			EndAction(success: false);
			return;
		}
		RoleAvatarInfoComponent component = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		AiAttr aIRoleAttrConfigWithAiID = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld).GetAIRoleAttrConfigWithAiID(component.AiId);
		if (aIRoleAttrConfigWithAiID == null)
		{
			EndAction(success: false);
			return;
		}
		environmentFlag = PhysicsLayerDefine.GetEnvironmentCheckAllFlag();
		_lastPosition = AIUtility.InvalidLocation;
		selfAiAttr = aIRoleAttrConfigWithAiID;
		intervalTime = (float)aIRoleAttrConfigWithAiID.IntervalTime * 0.001f;
		detectDistance = (float)aIRoleAttrConfigWithAiID.TargetMoving * 0.001f;
		checkVertical = false;
		nextDetectTime = Context.AttachedEntityWorld.CommandFrameTime + intervalTime;
		float3 float5 = PawnUtil.GetCombatActor(entity)?.GetLogicPos() ?? float3.zero;
		float3 y = PawnUtil.GetCombatActor(Context.OwnerEntity)?.GetLogicPos() ?? float3.zero;
		targetPositionInfo = new BotPositionInfo
		{
			EntityId = (uint)targetEntityId.value,
			Position = float5,
			Distance = math.distance(float5, y)
		};
		shootDistance = math.distance(float5, y);
		BotUtility.SearchForEnemyTurret(Context.AttachedEntityWorld, Context.OwnerEntity, out _turretId, out _turretCenter, out _turretRadius);
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		float commandFrameTime = Context.AttachedEntityWorld.CommandFrameTime;
		if (Context.AICommand.HasPath())
		{
			Context.AICommand?.SetRotateMode(AIRotationMode.Aiming, (uint)targetEntityId.value);
			return;
		}
		Context.AICommand?.SetRotateMode(AIRotationMode.Velocity);
		int value = targetEntityId.value;
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)value);
		if (entity == null || PawnUtil.IsDead(entity))
		{
			EndAction(success: false);
			return;
		}
		float3 float5 = PawnUtil.GetCombatActor(entity)?.GetLogicPos() ?? float3.zero;
		float3 float6 = PawnUtil.GetCombatActor(Context.OwnerEntity)?.GetLogicPos() ?? float3.zero;
		float num = math.distance(float5, float6);
		if (commandFrameTime > nextDetectTime)
		{
			checkVertical = true;
			float combatShootRange = BotUtility.GetCombatShootRange(Context.AttachedEntityWorld, entity);
			float combatShootRange2 = BotUtility.GetCombatShootRange(Context.AttachedEntityWorld, Context.OwnerEntity);
			if (combatShootRange2 < combatShootRange)
			{
				float num2 = (float)selfAiAttr.CombatShootRange.get_Item(0) * 0.001f;
				float num3 = num2 + (combatShootRange2 - num2) * 0.5f;
				if (!Mathf.Approximately(math.clamp(shootDistance, num2, num3), shootDistance))
				{
					shootDistance = RandomUtil.worldRandomFloat(num2, num3);
					targetPositionInfo = new BotPositionInfo
					{
						EntityId = (uint)value,
						Position = float5,
						Distance = num
					};
				}
			}
			else
			{
				bool flag = math.distance(float5, targetPositionInfo.Position) <= detectDistance;
				bool flag2 = num < targetPositionInfo.Distance && !flag;
				float a = math.clamp(shootDistance, combatShootRange, combatShootRange2);
				if (flag | flag2)
				{
					if (!Mathf.Approximately(a, shootDistance))
					{
						shootDistance = RandomUtil.worldRandomFloat(combatShootRange, combatShootRange2);
					}
					if (flag2)
					{
						targetPositionInfo = new BotPositionInfo
						{
							EntityId = (uint)value,
							Position = float5,
							Distance = num
						};
					}
				}
				else
				{
					float num4 = (float)selfAiAttr.CombatShootRange.get_Item(0) * 0.001f;
					float max = num4 + (combatShootRange2 - num4) * 0.5f;
					a = RandomUtil.worldRandomFloat(num4, max);
					shootDistance = math.min(a, num);
					targetPositionInfo = new BotPositionInfo
					{
						EntityId = (uint)value,
						Position = float5,
						Distance = num
					};
				}
			}
			nextDetectTime = commandFrameTime + intervalTime;
		}
		nearTurret = false;
		Entity entity2 = Context.AttachedEntityWorld.GetEntity(_turretId);
		if (entity2 == null || PawnUtil.IsDead(entity2))
		{
			BotUtility.SearchForEnemyTurret(Context.AttachedEntityWorld, Context.OwnerEntity, out _turretId, out _turretCenter, out _turretRadius);
		}
		if (_turretId != 0 && math.distance(float6, _turretCenter) < _turretRadius + 1f)
		{
			nearTurret = true;
			float3 x = float5 - float6;
			float3 y = float6 - _turretCenter;
			if (math.dot(x, y) <= 0f)
			{
				shootDistance = math.max(shootDistance, (float)selfAiAttr.ShootRange * 0.001f);
				shootDistance = math.max(shootDistance, num + 1f);
			}
			else
			{
				shootDistance = math.distance(float6, float5) - 1f;
			}
		}
		MoveCombatPositioning();
	}

	protected void MoveCombatPositioning()
	{
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)targetEntityId.value);
		if (entity == null || PawnUtil.IsDead(entity))
		{
			EndAction(success: false);
			return;
		}
		float2 InputAxisMove = float2.zero;
		bool flag = false;
		AiAttr aiAttr = Context.OwnerEntity.GetComponent<BotTagComponent, Game>().aiAttr;
		float3 logicPosition = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		float3 logicPosition2 = Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		float num = math.distance(logicPosition, logicPosition2);
		float3 logicRotation = Context.OwnerEntity.GetComponent<TransformRotationComponent, Game>().LogicRotation;
		float num2 = RandomUtil.worldRandomFloat(8f, 11f);
		if (aiAttr != null)
		{
			num2 = GamePlayStaticUtils.GetFinalPropertyValue(Context.AttachedEntityWorld, Context.OwnerEntity.ID, EPropertyEnum.CombatShootRange) * 0.001f;
		}
		if (num > shootDistance + 0.5f)
		{
			InputAxisMove.y = 1f;
		}
		else if (num < shootDistance - 0.5f)
		{
			InputAxisMove.y = -1f;
			if (math.lengthsq(logicPosition2 - _lastPosition) <= 0.01f && DirectionTest(logicRotation, logicPosition2))
			{
				return;
			}
		}
		else
		{
			checkVertical = false;
		}
		_lastPosition = logicPosition2;
		float time = Time.time;
		if (nearTurret || num > 80f)
		{
			dodgeState = DodgeStateType.STEADY_ON;
			nextDodgeStateTimestamp = 0f;
		}
		else if (time >= nextDodgeStateTimestamp)
		{
			int num3 = 0;
			int num4 = (int)dodgeState;
			int num5 = 4;
			if (num > num2)
			{
				float combatShootRange = BotUtility.GetCombatShootRange(Context.AttachedEntityWorld, entity);
				if (num2 <= combatShootRange)
				{
					num3 = ((!firstDodge) ? ((dodgeState != DodgeStateType.SLIDE_LEFT) ? 1 : 2) : ((RandomUtil.worldRandomInt(0, 100) >= 50) ? 1 : 2));
				}
			}
			else
			{
				do
				{
					bool flag2 = Context.OwnerEntity.GetComponent<MovementFSMComponent, Game>().MoveState == EMoveState.Walk;
					int num6 = RandomUtil.worldRandomInt(0, 100);
					float num7 = 40f;
					if (aiAttr != null)
					{
						num7 *= (float)aiAttr.JumpProbability * 0.001f;
					}
					num3 = ((!(((float)num6 < num7) & flag2)) ? RandomUtil.worldRandomInt(0, num5 - 1) : RandomUtil.worldRandomInt(0, num5));
				}
				while (!firstDodge && num3 == num4);
			}
			dodgeState = (DodgeStateType)num3;
			nextDodgeStateTimestamp = time + RandomUtil.worldRandomFloat(0.3f, 1f);
			firstDodge = false;
		}
		switch (dodgeState)
		{
		case DodgeStateType.SLIDE_LEFT:
			InputAxisMove.x = -1f;
			break;
		case DodgeStateType.SLIDE_RIGHT:
			InputAxisMove.x = 1f;
			break;
		case DodgeStateType.JUMP:
			flag = true;
			break;
		}
		HorizontalInputDetect(logicRotation, logicPosition2, logicPosition, ref InputAxisMove);
		Context.AttachedEntityWorld.GetEntity(Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId).GetComponent<PlayerInputComponent, Game>().InputAxisMove = InputAxisMove;
		SpecialMoveComponent component = Context.OwnerEntity.GetComponent<SpecialMoveComponent, Game>();
		component.IsJumpList.Clear();
		if (flag)
		{
			component.IsJumpList.Add(flag);
		}
		float a = math.clamp(shootDistance, num - 0.5f, num + 0.5f);
		float commandFrameTime = Context.AttachedEntityWorld.CommandFrameTime;
		if (Mathf.Approximately(a, shootDistance) && commandFrameTime >= nextDetectTime)
		{
			EndAction(success: true);
		}
	}

	protected override void OnStop(bool interrupted)
	{
		base.OnStop(interrupted);
		Context.AICommand?.SetRotateMode(AIRotationMode.Velocity);
		if (interrupted)
		{
			Context.AICommand?.ClearNavMeshPath(_pathId);
		}
	}

	private bool DirectionTest(float3 logicRotation, float3 logicPosition)
	{
		if (Context.AICommand == null)
		{
			return false;
		}
		quaternion q = quaternion.Euler(math.radians(logicRotation));
		foreach (float3 direction in directions)
		{
			float3 float5 = math.rotate(q, direction);
			float3 float6 = logicPosition + float5 * 3f;
			if (_turretId != 0)
			{
				List<float3> paths = CollectionPool<List<float3>, float3>.Get();
				Context.AttachedEntityWorld.GetService<INavMeshService>(EServiceType.ServiceExtend7).CalculatePath(logicPosition, float6, ref paths);
				CollectionPool<List<float3>, float3>.Release(paths);
				if (BotUtility.CheckAcrossCircle(paths, _turretCenter, _turretRadius))
				{
					continue;
				}
			}
			if (Context.AICommand.ComputePath(float6, out _pathId, 0))
			{
				return true;
			}
		}
		return false;
	}

	private void HorizontalInputDetect(float3 logicRotation, float3 fromPos, float3 toPos, ref float2 InputAxisMove)
	{
		if (!(InputAxisMove.y <= 0f))
		{
			return;
		}
		float3 float5 = float3.zero;
		if (InputAxisMove.x < 0f)
		{
			float5 = math.rotate(quaternion.Euler(math.radians(logicRotation)), new float3(-1f, 0f, 0f));
		}
		else if (InputAxisMove.x > 0f)
		{
			float5 = math.rotate(quaternion.Euler(math.radians(logicRotation)), new float3(1f, 0f, 0f));
		}
		if (math.lengthsq(float5) > 0f)
		{
			float3 startTrace = fromPos + float5 * 5.5f * Context.AttachedEntityWorld.ConstantCommandFrameInterval;
			IPhysicsService service = Context.AttachedEntityWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
			ImpactInfo impactInfo = new ImpactInfo();
			if (service.SingleLineCheck(Context.AttachedEntityWorld, startTrace, toPos, environmentFlag, ref impactInfo))
			{
				InputAxisMove.x = 0f;
			}
		}
	}
}
