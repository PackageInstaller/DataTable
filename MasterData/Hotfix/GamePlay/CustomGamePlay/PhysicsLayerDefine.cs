using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class PhysicsLayerDefine
{
	private static int GetTraceFlag(PhysicTraceType type)
	{
		return 1 << (int)type;
	}

	public static int GetFlag(PhysicTraceType type)
	{
		return GetTraceFlag(type);
	}

	public static int GetMultiFlag(PhysicTraceType type1, PhysicTraceType type2)
	{
		return GetTraceFlag(type1) | GetTraceFlag(type2);
	}

	public static void AddTraceFlagTypeValues(ref int result, List<PhysicTraceType> types)
	{
		for (int i = 0; i < types.Count; i++)
		{
			PhysicTraceType type = types[i];
			AddTraceFlagTypeValue(ref result, type);
		}
	}

	public static void AddTraceFlagTypeValue(ref int result, PhysicTraceType type)
	{
		result |= GetTraceFlag(type);
	}

	public static int GetVisionAllFlag()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.World);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor_ProjectileBreak);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Vehicle);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Projectile);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Monster);
		return result;
	}

	public static int GetObstacleFlag()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.World);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor_ProjectileBreak);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Vehicle);
		return result;
	}

	public static int GetAoeObstacleFlag(ETeam eTeam)
	{
		int result = GetObstacleFlag();
		AddObstacleItemTraceFlagByTeam(ref result, eTeam);
		return result;
	}

	public static int GetMonsterVisionAllFlag()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor_ProjectileBreak);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Vehicle);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Pawn);
		return result;
	}

	public static int GetMonsterProceduralMovementFlag()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.World);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor_ProjectileBreak);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Vehicle);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Pawn);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.FirstPerson);
		return result;
	}

	public static int GetBulletCheckAllFlagBasic()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor_ProjectileBreak);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Vehicle);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Pawn);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Monster);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.FirstPerson);
		return result;
	}

	public static int GetBulletCheckEnvironmentFlagBasic()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor_ProjectileBreak);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Vehicle);
		return result;
	}

	public static int GetBulletCheckPawnFlagBasic()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Pawn);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Monster);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.FirstPerson);
		return result;
	}

	public static int GetBulletCheckAllFlag(ETeam eTeam, EBulletCheckLayerType bulletCheckLayerType = EBulletCheckLayerType.All)
	{
		int num = 0;
		num = bulletCheckLayerType switch
		{
			EBulletCheckLayerType.Environment => GetBulletCheckEnvironmentFlagBasic(), 
			EBulletCheckLayerType.Pawn => GetBulletCheckPawnFlagBasic(), 
			_ => GetBulletCheckAllFlagBasic(), 
		};
		AddObstacleItemTraceFlagByTeam(ref num, eTeam);
		return num;
	}

	public static void AddObstacleItemTraceFlagByTeam(ref int result, ETeam eTeam)
	{
		switch (eTeam)
		{
		case ETeam.TeamPlayer1:
			AddTraceFlagTypeValue(ref result, PhysicTraceType.ObstacleItemB);
			break;
		case ETeam.TeamPlayer2:
			AddTraceFlagTypeValue(ref result, PhysicTraceType.ObstacleItem);
			break;
		default:
			AddTraceFlagTypeValue(ref result, PhysicTraceType.ObstacleItem);
			AddTraceFlagTypeValue(ref result, PhysicTraceType.ObstacleItemB);
			break;
		}
	}

	public static int GetBulletCheckAllFlag(World world, Entity entity)
	{
		return GetBulletCheckAllFlag((ETeam)TeamUtils.GetTeamGroupId(world, entity));
	}

	public static int GetEnvironmentCheckAllFlag()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor_ProjectileBreak);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Vehicle);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.World);
		return result;
	}

	public static int GetEnemyDetectionCheckAllFlag(ETeam eTeam)
	{
		int num = 0;
		num = GetEnvironmentCheckAllFlag();
		AddObstacleItemTraceFlagByTeam(ref num, eTeam);
		return num;
	}

	public static int GetAoeCheckAllFlag(ETeam eTeam)
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Pawn);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Monster);
		AddObstacleItemTraceFlagByTeam(ref result, eTeam);
		return result;
	}

	public static int GetAoeGroundCheckFlag()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor_ProjectileBreak);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Vehicle);
		return result;
	}

	public static int GetLaserCheckAllFlag()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Vehicle);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Pawn);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Monster);
		return result;
	}

	public static int GetInteractCheckAllFlag()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Pawn);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Monster);
		return result;
	}

	public static int GetInteractCheckPawnFlag()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Pawn);
		return result;
	}

	public static int GetAttackCheckFlagBasic()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor_ProjectileBreak);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Vehicle);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Pawn);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Monster);
		return result;
	}

	public static int GetAttackCheckFlag(ETeam eTeam)
	{
		int result = GetAttackCheckFlagBasic();
		AddObstacleItemTraceFlagByTeam(ref result, eTeam);
		return result;
	}

	public static int GetAttackCheckFlag(World world, Entity entity)
	{
		return GetAttackCheckFlag((ETeam)TeamUtils.GetTeamGroupId(world, entity));
	}

	public static int GetAimPointCheckFlag()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor_ProjectileBreak);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Vehicle);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Pawn);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Monster);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Fire);
		return result;
	}

	public static int GetAimAssistCheckFlag_1st_V2()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.AimAssistance);
		return result;
	}

	public static int GetCapsuleAimAssistCheckFlag_1st_V3()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Monster);
		return result;
	}

	public static int GetAimAssistCheckFlag_2nd(ETeam eTeam = ETeam.NoTeam)
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor_ProjectileBreak);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Vehicle);
		AddObstacleItemTraceFlagByTeam(ref result, eTeam);
		return result;
	}

	public static int GetAutoFireCheckFlag()
	{
		int result = 0;
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor_ProjectileBreak);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Vehicle);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Pawn);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.Monster);
		AddTraceFlagTypeValue(ref result, PhysicTraceType.AutoFire);
		return result;
	}
}
