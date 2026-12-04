#define LOG_PUBLISH
using System;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public static class GameModeUtils
{
	public static bool IsPVEMode(World world)
	{
		return GameConfigManager.GetCurModeConfigData(world).IsPveMode;
	}

	public static bool IsPVEMode(EGameMode gameMode)
	{
		if ((gameMode == EGameMode.GM_PVE_Tower || gameMode == EGameMode.GM_PVE_POI || gameMode == EGameMode.GM_PVE_LITE) ? true : false)
		{
			return true;
		}
		return false;
	}

	public static bool IsTeamMatchMode(EGameMode gameMode)
	{
		if ((uint)(gameMode - 2001) <= 3u)
		{
			return true;
		}
		return false;
	}

	public static void ResetSingletonRoundEntity(World world)
	{
		IComponent[] components = world.GetSingletonEntity().GetComponents();
		foreach (IComponent component in components)
		{
			Type type = component.GetType();
			if (type.IsDefined(typeof(ResetSingletonRoundAttribute), inherit: false))
			{
				if (component is BaseComponent baseComponent)
				{
					baseComponent.ResetInRound();
					Log.Publish("[OnConnected]:" + type.Name + " ResetInRound");
				}
				else
				{
					Log.Publish("[OnConnected]:[Warning]:" + type.Name + " ResetInRound false ,not BaseComponent");
				}
			}
		}
	}

	public static bool IsPVPMode(World world)
	{
		return !GameConfigManager.GetCurModeConfigData(world).IsPveMode;
	}

	public static bool IsPVPMode(EGameMode gameMode)
	{
		switch (gameMode)
		{
		case EGameMode.GM_TDM:
		case EGameMode.GM_TDMGuide1:
		case EGameMode.GM_TDMGuide2:
		case EGameMode.GM_TDMGuide3:
		case EGameMode.GM_GR:
		case EGameMode.GM_ARAM:
		case EGameMode.GM_ARAM_GUIDE1:
		case EGameMode.GM_ARAM_Rank:
		case EGameMode.GM_Occupy:
		case EGameMode.GM_OccupyMultiRound:
		case EGameMode.GM_Payload:
			return true;
		default:
			return false;
		}
	}

	public static bool IsSingleMode(World _world)
	{
		return GameConfigManager.GetCurModeConfigData(_world).IsSingleMode;
	}

	public static bool IsSingleMode(EGameMode gameMode)
	{
		if ((gameMode == EGameMode.GM_PVENewGuide || (uint)(gameMode - 1004) <= 1u) ? true : false)
		{
			return true;
		}
		return false;
	}

	public static bool IsNewGuideMode(World world)
	{
		EGameMode gameMode = world.GetSingletonComponent<GameStateComponent>().GameMode;
		if ((gameMode == EGameMode.GM_PVENewGuide || gameMode == EGameMode.GM_NewGuide) ? true : false)
		{
			return true;
		}
		return false;
	}

	public static bool IsGRMode(World world)
	{
		if (world.GetSingletonComponent<GameStateComponent>().GameMode == EGameMode.GM_GR)
		{
			return true;
		}
		return false;
	}

	public static bool IsTDMMode(World world)
	{
		return IsTeamMatchMode(world.GetSingletonComponent<GameStateComponent>().GameMode);
	}

	public static bool IsARAMMode(World world)
	{
		EGameMode gameMode = world.GetSingletonComponent<GameStateComponent>().GameMode;
		if ((uint)(gameMode - 4001) <= 1u)
		{
			return true;
		}
		return false;
	}

	public static bool IsARAMRankMode(World world)
	{
		if (world.GetSingletonComponent<GameStateComponent>().GameMode == EGameMode.GM_ARAM_Rank)
		{
			return true;
		}
		return false;
	}

	public static bool IsARAMorARAMRankMode(World world)
	{
		EGameMode gameMode = world.GetSingletonComponent<GameStateComponent>().GameMode;
		if (((uint)(gameMode - 4001) <= 1u || gameMode == EGameMode.GM_ARAM_Rank) ? true : false)
		{
			return true;
		}
		return false;
	}

	public static bool IsPayloadMode(World _world)
	{
		return _world.GetSingletonComponent<GameStateComponent>().GameMode == EGameMode.GM_Payload;
	}

	public static bool IsOccupyMode(World _world)
	{
		EGameMode gameMode = _world.GetSingletonComponent<GameStateComponent>().GameMode;
		if ((uint)(gameMode - 5001) <= 1u)
		{
			return true;
		}
		return false;
	}

	public static bool IsMatchGameMode(World world, EGameMode mode)
	{
		if (world.GetSingletonComponent<GameStateComponent>().GameMode == mode)
		{
			return true;
		}
		return false;
	}

	public static bool IsFiringRangeMode(World world)
	{
		if (world.GetSingletonComponent<GameStateComponent>().GameMode == EGameMode.GM_FiringRange)
		{
			return true;
		}
		return false;
	}
}
