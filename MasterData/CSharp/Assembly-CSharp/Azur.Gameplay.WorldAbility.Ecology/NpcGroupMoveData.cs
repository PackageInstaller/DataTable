using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;

namespace Azur.Gameplay.WorldAbility.Ecology;

public class NpcGroupMoveData : IEcologyData, IClass
{
	public const float C_TARGET_RVO_OFFSET_FACTOR = 1.5f;

	public int ecologyId { get; private set; }

	public int starterWorldMapId { get; private set; }

	public int npcGroupId { get; private set; }

	public ENpcGroupMovePathLoopType pathLoopType { get; private set; }

	public float moveSpeed { get; private set; }

	public EWorldMoveSpeedType moveType { get; private set; }

	public float arriveThreshold { get; private set; } = 2f;

	public Action finishCallback { get; set; }

	public float findPathInternalTime { get; private set; } = 500f;

	public float maxStuckTime { get; private set; } = 5f;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EcologyActionType GetEcologyActionType()
	{
		return EcologyActionType.NpcGroupMove;
	}

	public int GetEcologyId()
	{
		return ecologyId;
	}

	public void SetEcologyId(int id)
	{
		ecologyId = id;
	}

	public void SetData(int configNpcGroupId, int tStarterWorldMapId, ENpcGroupMovePathLoopType tLoopType, IReadOnlyList<NpcGroupMovePerformData> performData, float tMoveSpeed, EWorldMoveSpeedType tMoveType, float tArriveThreshold, Action tOnceFinishCallback = null)
	{
		npcGroupId = configNpcGroupId;
		starterWorldMapId = tStarterWorldMapId;
		pathLoopType = tLoopType;
		moveSpeed = tMoveSpeed;
		moveType = tMoveType;
		arriveThreshold = tArriveThreshold;
		finishCallback = tOnceFinishCallback;
	}

	public void OnReset()
	{
		ecologyId = 0;
		npcGroupId = 0;
		moveSpeed = 0f;
		moveType = EWorldMoveSpeedType.Walk;
		arriveThreshold = 2f;
	}
}
