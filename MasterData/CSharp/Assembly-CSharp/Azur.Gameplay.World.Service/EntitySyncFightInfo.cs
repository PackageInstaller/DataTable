using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service;

public class EntitySyncFightInfo
{
	public struct ShieldInfo
	{
		public uint id;

		public int value;
	}

	public class EntityFightInfo : IClass
	{
		public List<ShieldInfo> shieldInfos = new List<ShieldInfo>();

		private uint m_breakValue;

		private uint m_weakBreakTimes;

		private int m_breakMaxValue;

		private uint m_weakState;

		private ulong m_breakChangeTime;

		public List<uint> triggered_players = new List<uint>();

		public List<MonsterData.BreakCombinePlayerInfo> break_combine_triggered_players = new List<MonsterData.BreakCombinePlayerInfo>();

		private bool m_hasBreakValue;

		private bool m_hasWeakBreakTimes;

		private bool m_hasBreakMaxValue;

		private bool m_hasWeakState;

		private bool m_hasBreakChangeTime;

		public ulong breakTime { get; private set; }

		public uint phase { get; private set; }

		public uint base_hp { get; private set; }

		public uint extra_hp { get; private set; }

		public uint max_hp { get; private set; }

		public uint break_stage { get; private set; }

		public ulong break_endTime { get; private set; }

		public ulong breaking_startTime { get; private set; }

		public ulong break_combine_endTime { get; private set; }

		public int break_combine_playerNum { get; private set; }

		public uint objIndex { get; set; }

		public int version { get; set; }

		public bool GetBreakValue(out uint breakValue)
		{
			breakValue = m_breakValue;
			return m_hasBreakValue;
		}

		public bool GetWeakBreakTimes(out uint weakBreakTimes)
		{
			weakBreakTimes = m_weakBreakTimes;
			return m_hasWeakBreakTimes;
		}

		public bool GetBreakMaxValue(out int breakMaxValue)
		{
			breakMaxValue = m_breakMaxValue;
			return m_hasBreakMaxValue;
		}

		public bool GetWeakState(out uint weakState)
		{
			weakState = m_weakState;
			return m_hasWeakState;
		}

		public bool GetBreakChangeTime(out ulong breakChangeTime)
		{
			breakChangeTime = m_breakChangeTime;
			return m_hasBreakChangeTime;
		}

		public virtual void OnReset()
		{
			shieldInfos?.Clear();
			breakTime = 0uL;
			m_breakValue = 0u;
			m_hasBreakValue = false;
			m_breakMaxValue = 0;
			m_hasBreakMaxValue = false;
			m_weakState = 0u;
			m_hasWeakState = false;
			m_breakChangeTime = 0uL;
			m_hasBreakChangeTime = false;
			m_weakBreakTimes = 0u;
			m_hasWeakBreakTimes = false;
			phase = 0u;
			base_hp = 0u;
			extra_hp = 0u;
			max_hp = 0u;
			break_stage = 0u;
			break_endTime = 0uL;
			triggered_players?.Clear();
			breaking_startTime = 0uL;
			break_combine_endTime = 0uL;
			break_combine_playerNum = 0;
			break_combine_triggered_players?.Clear();
		}

		public void SetBreakCombineEndTime(ulong endTime)
		{
			break_combine_endTime = endTime;
		}

		public void SetBreakCombinePlayerNum(int playerNum)
		{
			break_combine_playerNum = playerNum;
		}

		public void SetBreakValue(uint _breakValue)
		{
			m_breakValue = _breakValue;
			m_hasBreakValue = true;
		}

		public void SetWeakBreakTimes(uint weakBreakTimes)
		{
			m_weakBreakTimes = weakBreakTimes;
			m_hasWeakBreakTimes = true;
		}

		public void SetBreakMaxValue(int breakMaxValue)
		{
			m_breakMaxValue = breakMaxValue;
			m_hasBreakMaxValue = true;
		}

		public void SetWeakState(uint weakState)
		{
			m_weakState = weakState;
			if (weakState == 0)
			{
				m_hasWeakState = false;
			}
			else
			{
				m_hasWeakState = true;
			}
		}

		public void SetBreakChangeTime(ulong breakChangeTime)
		{
			m_breakChangeTime = breakChangeTime;
			m_hasBreakChangeTime = true;
		}

		public void SetBreakTime(ulong _breakTime)
		{
			breakTime = _breakTime;
		}

		public void SetPhase(uint _phase)
		{
			phase = _phase;
		}

		public void SetBaseHp(uint _base_hp)
		{
			base_hp = _base_hp;
		}

		public void SetExtraHp(uint _extra_hp)
		{
			extra_hp = _extra_hp;
		}

		public void SetMaxHp(uint _max_hp)
		{
			max_hp = _max_hp;
		}

		public void SetBreakStage(uint _break_stage)
		{
			break_stage = _break_stage - 1;
		}

		public void SetBreakEndTime(ulong _break_endTime)
		{
			break_endTime = _break_endTime;
		}

		public void SetBreakingStartTime(ulong _breaking_startTime)
		{
			breaking_startTime = _breaking_startTime;
		}
	}

	private Dictionary<ulong, EntityFightInfo> m_entityFightInfo = new Dictionary<ulong, EntityFightInfo>();

	public void Init()
	{
	}

	public void SetMonsterPhaseInfo(ObjBattlePhaseInfo objBattlePhaseInfo)
	{
		if (objBattlePhaseInfo != null)
		{
			if (!m_entityFightInfo.TryGetValue(objBattlePhaseInfo.uuid, out var value))
			{
				value = ClassManager.Get<EntityFightInfo>();
				m_entityFightInfo.Add(objBattlePhaseInfo.uuid, value);
			}
			value.SetPhase(objBattlePhaseInfo.phase);
			value.SetBaseHp(objBattlePhaseInfo.baseHp);
			value.SetExtraHp(objBattlePhaseInfo.extraHp);
			value.SetMaxHp(objBattlePhaseInfo.maxHp);
		}
	}

	public void SetCombineAttackState(ulong uuid, MonsterCombineAttackState monsterCombineAttackState)
	{
		if (!m_entityFightInfo.TryGetValue(uuid, out var value))
		{
			value = ClassManager.Get<EntityFightInfo>();
			m_entityFightInfo.Add(uuid, value);
		}
		value.SetBreakStage(monsterCombineAttackState.breakStage);
		value.SetBreakEndTime(monsterCombineAttackState.breakStageEndTime);
		value.SetBreakingStartTime(monsterCombineAttackState.breakStageBeginTriggerTime);
		value.triggered_players.Clear();
		uint[] triggeredPlayers = monsterCombineAttackState.triggeredPlayers;
		if (triggeredPlayers != null && triggeredPlayers.Length > 0)
		{
			triggeredPlayers = monsterCombineAttackState.triggeredPlayers;
			foreach (uint item in triggeredPlayers)
			{
				value.triggered_players.Add(item);
			}
		}
	}

	public void SetBreakCombineAttackState(ulong uuid, MonsterBreakCombineAttackState state)
	{
		if (WeakBreakSystem.UseLocalBreakLogic)
		{
			return;
		}
		if (!m_entityFightInfo.TryGetValue(uuid, out var value))
		{
			value = ClassManager.Get<EntityFightInfo>();
			m_entityFightInfo.Add(uuid, value);
		}
		value.SetBreakCombineEndTime(state.endTime);
		value.SetBreakCombinePlayerNum((int)state.playerNum);
		value.break_combine_triggered_players.Clear();
		foreach (MonsterBreakCombineTriggered triggered in state.triggereds)
		{
			value.break_combine_triggered_players.Add(new MonsterData.BreakCombinePlayerInfo
			{
				playerUuid = triggered.playerId,
				heroUUID = triggered.uuid,
				heroId = triggered.heroId
			});
		}
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(uuid);
		if (aliveEntityByUUID == null || !aliveEntityByUUID.IsValid() || !(aliveEntityByUUID.GetEntity<AliveEntity>() is MonsterEntity monsterEntity))
		{
			return;
		}
		monsterEntity.data.SetBreakCombineCoolDownEndTime(state.endTime);
		monsterEntity.data.IsInBreakCombineState = state.endTime != 0;
		monsterEntity.data.BreakCombinePlayerNum = (int)state.playerNum;
		foreach (MonsterBreakCombineTriggered triggered2 in state.triggereds)
		{
			monsterEntity.data.AddPlayerTriggeredBreakCombine(triggered2.playerId, triggered2.uuid, triggered2.heroId);
		}
	}

	public void SetBreakCombinePendingState(ulong uuid, ulong endTime, int playerNum)
	{
		if (!WeakBreakSystem.UseLocalBreakLogic)
		{
			if (!m_entityFightInfo.TryGetValue(uuid, out var value))
			{
				value = ClassManager.Get<EntityFightInfo>();
				m_entityFightInfo.Add(uuid, value);
			}
			value.SetBreakCombineEndTime(endTime);
			value.SetBreakCombinePlayerNum(playerNum);
		}
	}

	public void SetMonsterBaseData(ulong uuid, MonsterBaseData data)
	{
		if (data == null)
		{
			return;
		}
		if (!m_entityFightInfo.TryGetValue(uuid, out var value))
		{
			value = ClassManager.Get<EntityFightInfo>();
			m_entityFightInfo.Add(uuid, value);
		}
		value.SetBreakTime(data.breakTime);
		if (data.ShouldSerializeBreakVal())
		{
			value.SetBreakValue(data.breakVal);
		}
		SetBreakData(uuid, data.breakInfo);
		if (data.info != null)
		{
			SetMonsterPhaseInfo(data.info);
		}
		if (data.combineAttackState != null)
		{
			SetCombineAttackState(uuid, data.combineAttackState);
		}
		if (data.breakCombineAttackState != null)
		{
			value.SetBreakCombineEndTime(data.breakCombineAttackState.endTime);
			value.SetBreakCombinePlayerNum((int)data.breakCombineAttackState.playerNum);
			value.break_combine_triggered_players.Clear();
			foreach (MonsterBreakCombineTriggered triggered in data.breakCombineAttackState.triggereds)
			{
				value.break_combine_triggered_players.Add(new MonsterData.BreakCombinePlayerInfo
				{
					playerUuid = triggered.playerId,
					heroUUID = triggered.uuid,
					heroId = triggered.heroId
				});
			}
			SetBreakCombineAttackState(uuid, data.breakCombineAttackState);
		}
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(uuid);
		if (aliveEntityByUUID == null || !aliveEntityByUUID.IsValid())
		{
			return;
		}
		AliveEntity entity = aliveEntityByUUID.GetEntity<AliveEntity>();
		if (data.breakInfo != null)
		{
			entity.GetSystem<WeakBreakSystem>()?.ApplyServerBreakData(data.breakInfo, playTransitionPerformance: false);
		}
		if (!WeakBreakSystem.UseLocalBreakLogic && entity is MonsterEntity monsterEntity)
		{
			monsterEntity.data.WeaknessPointIdx = (int)value.break_stage;
			monsterEntity.data.ServerCoolDownEndTime = value.break_endTime;
			monsterEntity.data.EnterBreakStateStartTime = value.breaking_startTime;
			uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
			foreach (uint triggered_player in value.triggered_players)
			{
				if (myPlayerId == triggered_player)
				{
					monsterEntity.data.IsReleaseJointStrike = true;
					break;
				}
			}
		}
		if (entity.data.aliveProperty.hpIndex != value.phase)
		{
			entity.data.aliveProperty.SetHpIndex((int)value.phase);
			if (entity is MonsterEntity monsterEntity2)
			{
				monsterEntity2.data.OnHpIndexChange((int)value.phase);
			}
			else if (entity is KiBoBossEntity kiBoBossEntity)
			{
				kiBoBossEntity.data.OnHpIndexChange((int)value.phase);
			}
		}
	}

	internal void SetBreakData(ulong uuid, BreakVal data)
	{
		if (data != null)
		{
			if (!m_entityFightInfo.TryGetValue(uuid, out var value))
			{
				value = ClassManager.Get<EntityFightInfo>();
				m_entityFightInfo.Add(uuid, value);
			}
			if (data.ShouldSerializeVal())
			{
				value.SetBreakValue((data.val >= 0) ? ((uint)data.val) : 0u);
			}
			if (data.ShouldSerializeWeakBreakTimes())
			{
				value.SetWeakBreakTimes(data.weakBreakTimes);
			}
			if (data.ShouldSerializeMaxVal())
			{
				value.SetBreakMaxValue(data.maxVal);
			}
			if (data.ShouldSerializeWeakState())
			{
				value.SetWeakState(data.weakState);
			}
			if (data.ShouldSerializeChgTimeP())
			{
				value.SetBreakChangeTime(data.chgTimeP);
			}
		}
	}

	public void SetFightData(ulong uuid, FightObjBaseData data)
	{
		if (data != null && data.shields != null)
		{
			if (!m_entityFightInfo.TryGetValue(uuid, out var value))
			{
				value = ClassManager.Get<EntityFightInfo>();
				m_entityFightInfo.Add(uuid, value);
			}
			value.shieldInfos.Clear();
			for (int i = 0; i < data.shields.Count; i++)
			{
				value.shieldInfos.Add(new ShieldInfo
				{
					id = data.shields.get_Item(i).id,
					value = data.shields.get_Item(i).val
				});
			}
		}
	}

	public void OnReset()
	{
		ClearData();
	}

	public void ClearData()
	{
		foreach (EntityFightInfo value in m_entityFightInfo.Values)
		{
			ClassManager.Free(value);
		}
		m_entityFightInfo.Clear();
	}

	public bool TryGetEntityFightInfo(ulong uuid, out EntityFightInfo entityFightInfo)
	{
		return m_entityFightInfo.TryGetValue(uuid, out entityFightInfo);
	}

	public void RemoveFightData(ulong uuid)
	{
		if (m_entityFightInfo.Remove(uuid, out var value))
		{
			ClassManager.Free(value);
		}
	}
}
