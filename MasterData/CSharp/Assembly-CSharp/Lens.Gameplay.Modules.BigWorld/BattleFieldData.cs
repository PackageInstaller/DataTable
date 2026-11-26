using System;
using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Core.Enum;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleFieldData : AliveData, IGetFsmPath
{
	public EntityManager.CreateBattleFieldData createBattleFieldData;

	public List<EntityHandle> monsterEntityList = new List<EntityHandle>();

	[FormerlySerializedAs("monsterEntityDic")]
	public Dictionary<int, EntityHandle> staticMonsterEntityDic = new Dictionary<int, EntityHandle>();

	[Obsolete("无大世界管理", true)]
	public Dictionary<int, EntityHandle> worldMonsterEntityDic = new Dictionary<int, EntityHandle>();

	public List<EntityHandle> itemEntityList = new List<EntityHandle>();

	public Dictionary<int, EntityHandle> itemEntityDic = new Dictionary<int, EntityHandle>();

	public EBattleFieldState battleFieldState { get; private set; }

	public EBattlerServerFinishType battleServerFinishType { get; private set; }

	public EBattleFieldType battleType { get; private set; }

	public bool enterTimelinePlaying { get; private set; }

	public Vector3 centerPos { get; private set; }

	public Vector3 centerRot { get; private set; }

	public float fieldRadius { get; private set; }

	public float limitedTime { get; private set; }

	public void CreateBattleFieldWithCreateData(EntityManager.CreateBattleFieldData createBattleFieldData)
	{
		this.createBattleFieldData = createBattleFieldData;
	}

	public string GetFsmPath()
	{
		return createBattleFieldData.path;
	}

	public void SetFieldState(EBattleFieldState battleFieldState)
	{
		this.battleFieldState = battleFieldState;
	}

	public EBattleFieldState GetFieldState()
	{
		return battleFieldState;
	}

	public void SetBattleType(EBattleFieldType battleType)
	{
		this.battleType = battleType;
	}

	public void SetServerFinishType(EBattlerServerFinishType serverFinishType)
	{
		battleServerFinishType = serverFinishType;
	}

	public void EnterTimelinePlaying(bool timelinePlaying)
	{
		enterTimelinePlaying = timelinePlaying;
	}

	public void SetCenterPosAndRot(Vector3 centerPos, Vector3 centerRot)
	{
		this.centerPos = centerPos;
		this.centerRot = centerRot;
	}

	public void SetFieldRadius(float value)
	{
		fieldRadius = value;
	}

	public void SetLimtiedTime(int value)
	{
		limitedTime = value;
	}

	public override void Init(int entityId)
	{
		battleFieldState = EBattleFieldState.None;
		battleServerFinishType = EBattlerServerFinishType.None;
		base.Init(entityId);
	}

	public override void OnReset()
	{
		battleFieldState = EBattleFieldState.None;
		battleServerFinishType = EBattlerServerFinishType.None;
		battleType = EBattleFieldType.WorldImmediateBattle;
		createBattleFieldData = default;
		monsterEntityList.Clear();
		staticMonsterEntityDic.Clear();
		itemEntityList.Clear();
		itemEntityDic.Clear();
		enterTimelinePlaying = false;
		centerPos = Vector3.zero;
		centerRot = Vector3.zero;
		fieldRadius = 0f;
		limitedTime = 0f;
		base.OnReset();
	}
}
