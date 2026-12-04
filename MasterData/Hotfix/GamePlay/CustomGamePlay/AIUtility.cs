using System;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public static class AIUtility
{
	public static bool OpenAISensesDebug = false;

	public static bool OpenAILerpDebug = false;

	public const string SelfName = "Self";

	public const string SelfId = "SelfId";

	public const string PlayerName = "Player";

	public const string PlayerTransformName = "PlayerTransform";

	public const string CurrentTargetName = "CurrentTarget";

	public const string CurrentTargetId = "CurrentTargetId";

	public const string InvalidLocationName = "InvalidLocation";

	public const string LastSenseTargetLocationName = "LastSenseLocation";

	public const string MoveLocationName = "MoveLocation";

	public const string FollowPlayerSpeedLimitName = "FollowPlayerSpeedLimit";

	public const string MaxDistanceToPlayerName = "MaxDistanceToPlayer";

	public const string PlayerCameraGameObjectName = "PlayerCameraGameObject";

	public const string MaintainCombatDistanceMinName = "MaintainCombatDistanceMin";

	public const string MaintainCombatDistanceMaxName = "MaintainCombatDistanceMax";

	public const string AbsoluteAreaRadiusName = "AbsoluteAreaRadius";

	public static readonly float3 InvalidLocation = new float3(2147483);

	public const float PI = MathF.PI;

	public const float InvalidRange = -1f;

	public const float NavMeshSampleMaxDistance = 2f;

	public const float EQSNavMeshSampleMaxDistance = 3f;

	public const float NavMeshSampleAlwaysSuccessDistance = 100f;

	public const float CoverSafeTraceLength = 2f;

	public const float AttackHeightRate = 0.75f;

	public const string WalkableAreaName = "Walkable";

	public const string JumpAreaName = "Jump";

	public const string NotWalkableAreaName = "Not Walkable";

	public const string FlyAreaName = "Fly";

	public const string HighStageName = "HighStage";

	public const string DefaultLayerName = "Default";

	public const string CharacterLayerName = "Character";

	public const string IgnoreRaycastLayerName = "Ignore Raycast";

	public const string WaypointTagName = "Waypoint";

	public const string FirePointName = "FirePoint";

	public const string WeaponSocketName = "Weapon_Socket";

	public const string CloseSightTag = "CloseSight";

	public const string BodyPartLayer = "BodyPartLayer";

	public const string Bip001Spine1 = "Bip001Spine1";

	public const string AimAssistBoxName = "AimAssistBox";

	public const string AutoFireBoxName = "AutoFireBox";

	public const string MainSkillCooldownName = "主要技能冷却时间";

	public const string CombatDistanceAName = "战斗距离1";

	public const string CombatDistanceBName = "战斗距离2";

	public const string ChaseDistanceName = "追逐距离";

	public const string DisengagementDistance = "保底脱战距离";

	public const string AICoolDownReduceRate = "aiCoolDownReduceRate";

	public const string BodyPartID = "BodyPartID";

	public const string BossPhase = "BossPhase";

	public const string MonsterForm = "MonsterForm";

	public const string InitializeSubTreeName = "InitializeSubTree";

	public const string DecisionSubTreeName = "DecisionSubTree";

	public const string CombatGuardSubTreeName = "CombatGuardSubTree";

	public const string PatrolSubTreeName = "PatrolSubTree";

	public const string CombatSubTreeName = "CombatSubTree";

	public const string ReadySubTreeName = "ReadySubTree";

	public const string LeftArmCombatSubTree = "leftArmCombatSubTree";

	public const string RightArmCombatSubTree = "rightArmCombatSubTree";

	public const string NoneArmCombatSubTree = "noneArmCombatSubTree";

	public const string LegCombatSubTree = "legCombatSubTree";

	public const string ExtraCombatSubTree = "extraCombatSubTree";

	public const PerceptionSourceType PrimarySense = (PerceptionSourceType)14;

	public const string NoticeBankName = "play_enemy_notice";

	public const string MoveBankName = "play_enemy_move";

	public const string RunBankName = "play_enemy_run";

	public const string HitWeaknessBankName = "play_ui_hit_weakness";

	public const string NormalKillBankName = "play_ui_normal_shoot";

	public const string WeaknessKillBankName = "play_ui_sophisticated_shoot";

	public const string BiologyArmorBreakBankName = "play_enemy_biology_under_atk_without_armor";

	public const string MechanicalArmorBreakBankName = "play_enemy_mechanical_under_atk_without_armor";

	public static bool IsValidLocation(float3 inLocation)
	{
		if (0f - InvalidLocation.x < inLocation.x && inLocation.x < InvalidLocation.x && 0f - InvalidLocation.y < inLocation.y && inLocation.y < InvalidLocation.y && 0f - InvalidLocation.z < inLocation.z)
		{
			return inLocation.z < InvalidLocation.z;
		}
		return false;
	}

	public static bool IsHidePerformance(EntityDeathType deathType)
	{
		if (deathType != EntityDeathType.SilentRemove)
		{
			return deathType == EntityDeathType.Suicide;
		}
		return true;
	}

	public static bool IsDisableAI(World world)
	{
		return world.GetSingletonComponent<GameStateComponent>().DisableAI != 0;
	}

	public static bool ValidateAlly(World world, Entity source, Entity target, float range = -1f)
	{
		if (source == null || target == null)
		{
			return false;
		}
		if (PawnUtil.IsDead(target))
		{
			return false;
		}
		if (TeamUtils.IsHostile(world, source, target))
		{
			return false;
		}
		if (range > 0f)
		{
			TransformPositionComponent component = target.GetComponent<TransformPositionComponent, Game>();
			if (component == null)
			{
				return false;
			}
			TransformPositionComponent component2 = source.GetComponent<TransformPositionComponent, Game>();
			if (component2 == null)
			{
				return false;
			}
			if (math.sqrMagnitude(component.LogicPosition - component2.LogicPosition) > range * range)
			{
				return false;
			}
		}
		return true;
	}
}
