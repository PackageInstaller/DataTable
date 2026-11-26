using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupBattleContext : IClass
{
	public int BattleEnemyNum;

	public Dictionary<FightSetInfo, float> LeaveBattlePassTimeDict = new Dictionary<FightSetInfo, float>();

	public Dictionary<FightSetInfo, float> ForceLeaveBattlePassTimeDict = new Dictionary<FightSetInfo, float>();

	private Vector3 m_InitMonsterPos;

	private List<WorldEnemySlotData> m_SlotDataList = new List<WorldEnemySlotData>();

	private WorldEnemySlotData m_DefaultSlotData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public WorldEnemySlotData DefaultSlotData => m_DefaultSlotData;

	public float LeaveBattleNeedTime { get; set; }

	public ELeaveBattleReason LeaveBattleReason { get; set; }

	public Vector3 InitMonsterPosition { get; set; }

	public Vector3 GroupPosition { get; set; }

	public Vector3 BattleCenterPos { get; set; }

	public float CheckLeaveRadius { get; set; }

	public float CheckLeaveHeight { get; set; }

	public int LastDeadMonsterEntityID { get; set; }

	public bool NeedShowLastDeadAnim { get; set; } = true;

	public void InitBattleInfoByEnemyCount(int enemyCount)
	{
		ClearSlotData();
		BattleEnemyNum = enemyCount;
		InitDefaultSlotData();
		LeaveBattleReason = ELeaveBattleReason.MonsterLosePatience;
	}

	public void InitDefaultSlotData()
	{
		m_DefaultSlotData.position = GroupPosition;
		Vector3 forward = AzurWorld.playerMgr.myPlayerData.playerBirthPos - m_DefaultSlotData.position;
		m_DefaultSlotData.rotation = Quaternion.LookRotation(forward, Vector3.up);
	}

	public void ClearSlotData()
	{
		m_SlotDataList.Clear();
	}

	public void AddSlotData(WorldEnemySlotData slotData)
	{
		m_SlotDataList.Add(slotData);
	}

	public WorldEnemySlotData GetSlotData(int index)
	{
		if (index < m_SlotDataList.Count)
		{
			return m_SlotDataList.get_Item(index);
		}
		return m_DefaultSlotData;
	}

	public void ResetBattleLeaveTime(FightSetInfo set)
	{
		if (LeaveBattlePassTimeDict.ContainsKey(set))
		{
			LeaveBattlePassTimeDict.set_Item(set, 0f);
		}
	}

	public virtual void OnReset()
	{
		NeedShowLastDeadAnim = true;
		LastDeadMonsterEntityID = 0;
		ClearSlotData();
	}
}
