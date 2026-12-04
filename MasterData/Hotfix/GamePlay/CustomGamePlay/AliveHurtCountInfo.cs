using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class AliveHurtCountInfo
{
	public int lifeCount;

	public float firstDamageFrame;

	public Dictionary<int, List<HealCounter>> BeHealRecord = new Dictionary<int, List<HealCounter>>();

	public Dictionary<int, List<AliveCounter>> AttackRecord = new Dictionary<int, List<AliveCounter>>();

	public Dictionary<int, List<AliveCounter>> DamageRecord = new Dictionary<int, List<AliveCounter>>();

	public Dictionary<int, List<AliveCounter>> TotalDamageRecord = new Dictionary<int, List<AliveCounter>>();

	public Dictionary<int, List<AliveCounter>> WeaponDamageRecord = new Dictionary<int, List<AliveCounter>>();

	public Dictionary<int, List<AliveCounter>> ActiveSkillDamageRecord = new Dictionary<int, List<AliveCounter>>();

	public Dictionary<int, List<AliveCounter>> PassiveSkillDamageRecord = new Dictionary<int, List<AliveCounter>>();

	public Dictionary<int, List<AliveCounter>> AssistRecord = new Dictionary<int, List<AliveCounter>>();

	public Dictionary<int, List<AliveCounter>> KillRecord = new Dictionary<int, List<AliveCounter>>();

	public void OnReset()
	{
		foreach (List<HealCounter> value in BeHealRecord.Values)
		{
			value.Clear();
		}
		foreach (List<AliveCounter> value2 in AttackRecord.Values)
		{
			value2.Clear();
		}
		foreach (List<AliveCounter> value3 in DamageRecord.Values)
		{
			value3.Clear();
		}
		foreach (List<AliveCounter> value4 in TotalDamageRecord.Values)
		{
			value4.Clear();
		}
		foreach (List<AliveCounter> value5 in WeaponDamageRecord.Values)
		{
			value5.Clear();
		}
		foreach (List<AliveCounter> value6 in ActiveSkillDamageRecord.Values)
		{
			value6.Clear();
		}
		foreach (List<AliveCounter> value7 in PassiveSkillDamageRecord.Values)
		{
			value7.Clear();
		}
		foreach (List<AliveCounter> value8 in AssistRecord.Values)
		{
			value8.Clear();
		}
		foreach (List<AliveCounter> value9 in KillRecord.Values)
		{
			value9.Clear();
		}
		BeHealRecord.Clear();
		AttackRecord.Clear();
		DamageRecord.Clear();
		TotalDamageRecord.Clear();
		WeaponDamageRecord.Clear();
		ActiveSkillDamageRecord.Clear();
		PassiveSkillDamageRecord.Clear();
		AssistRecord.Clear();
		KillRecord.Clear();
	}

	public void RecordBeHealData(int lifeCount, HealCounter counter)
	{
		if (!BeHealRecord.TryGetValue(lifeCount, out List<HealCounter> value))
		{
			value = new List<HealCounter>();
			BeHealRecord.Add(lifeCount, value);
		}
		value.Add(new HealCounter(counter));
	}

	public void RecordAttackData(int lifeCount, AliveCounter counter)
	{
		if (!AttackRecord.TryGetValue(lifeCount, out List<AliveCounter> value))
		{
			value = new List<AliveCounter>();
			AttackRecord.Add(lifeCount, value);
		}
		value.Add(new AliveCounter(counter));
	}

	public bool GetAttackRecord(int lifeCount, out List<AliveCounter> aliveCounters)
	{
		return AttackRecord.TryGetValue(lifeCount, out aliveCounters);
	}

	public bool GetBeHealRecord(int lifeCount, out List<HealCounter> aliveCounters)
	{
		return BeHealRecord.TryGetValue(lifeCount, out aliveCounters);
	}

	public void RecordFirstDamageTime(World world)
	{
		if (firstDamageFrame == 0f)
		{
			firstDamageFrame = world.CommandFrameTime;
		}
	}

	public void RecordDamageData(int lifeCount, AliveCounter counter)
	{
		if (!DamageRecord.TryGetValue(lifeCount, out List<AliveCounter> value))
		{
			value = new List<AliveCounter>();
			DamageRecord.Add(lifeCount, value);
		}
		value.Add(new AliveCounter(counter));
	}

	public bool GetDamgeRecord(int lifeCount, out List<AliveCounter> aliveCounters)
	{
		return DamageRecord.TryGetValue(lifeCount, out aliveCounters);
	}

	public void RecordTotalDamageData(int lifeCount, AliveCounter counter)
	{
		if (!TotalDamageRecord.TryGetValue(lifeCount, out List<AliveCounter> value))
		{
			value = new List<AliveCounter>();
			TotalDamageRecord.Add(lifeCount, value);
		}
		value.Add(new AliveCounter(counter));
	}

	public bool GetTotalDamageRecord(int lifeCount, out List<AliveCounter> aliveCounters)
	{
		return TotalDamageRecord.TryGetValue(lifeCount, out aliveCounters);
	}

	public void RecordWeaponDamageData(int lifeCount, AliveCounter counter)
	{
		if (!WeaponDamageRecord.TryGetValue(lifeCount, out List<AliveCounter> value))
		{
			value = new List<AliveCounter>();
			if (counter.DamageWay == EDamageWay.EntityBullet || counter.DamageWay == EDamageWay.RayBullet || counter.DamageWay == EDamageWay.EntityLaser)
			{
				WeaponDamageRecord.Add(lifeCount, value);
			}
		}
		if (counter.DamageWay == EDamageWay.EntityBullet || counter.DamageWay == EDamageWay.RayBullet || counter.DamageWay == EDamageWay.EntityLaser)
		{
			value.Add(new AliveCounter(counter));
		}
	}

	public bool GetWeaponDamageRecord(int lifeCount, out List<AliveCounter> aliveCounters)
	{
		return WeaponDamageRecord.TryGetValue(lifeCount, out aliveCounters);
	}

	public void RecordActiveSkillDamageData(int lifeCount, AliveCounter counter)
	{
		if (counter.BDSource.SourceType == EBDSourceType.Ability)
		{
			if (!ActiveSkillDamageRecord.TryGetValue(lifeCount, out List<AliveCounter> value))
			{
				value = new List<AliveCounter>();
				ActiveSkillDamageRecord.Add(lifeCount, value);
			}
			value.Add(new AliveCounter(counter));
		}
	}

	public bool GetActiveSkillDamageRecord(int lifeCount, out List<AliveCounter> aliveCounters)
	{
		return ActiveSkillDamageRecord.TryGetValue(lifeCount, out aliveCounters);
	}

	public void RecordPassiveSkillDamageData(int lifeCount, AliveCounter counter)
	{
		if (!PassiveSkillDamageRecord.TryGetValue(lifeCount, out List<AliveCounter> value))
		{
			value = new List<AliveCounter>();
			if (counter.DamageWay == EDamageWay.PassiveSkill)
			{
				PassiveSkillDamageRecord.Add(lifeCount, value);
			}
		}
		if (counter.DamageWay == EDamageWay.PassiveSkill)
		{
			value.Add(new AliveCounter(counter));
		}
	}

	public bool GetPassiveSkillDamageRecord(int lifeCount, out List<AliveCounter> aliveCounters)
	{
		return PassiveSkillDamageRecord.TryGetValue(lifeCount, out aliveCounters);
	}

	public void RecordAssistData(int lifeCount, AliveCounter counter)
	{
		if (!AssistRecord.TryGetValue(lifeCount, out List<AliveCounter> value))
		{
			value = new List<AliveCounter>();
			AssistRecord.Add(lifeCount, value);
		}
		value.Add(new AliveCounter(counter));
	}

	public bool GetAssistRecord(int lifeCount, out List<AliveCounter> aliveCounters)
	{
		return AssistRecord.TryGetValue(lifeCount, out aliveCounters);
	}

	public void RecordKillData(int lifeCount, AliveCounter counter)
	{
		if (!KillRecord.TryGetValue(lifeCount, out List<AliveCounter> value))
		{
			value = new List<AliveCounter>();
			KillRecord.Add(lifeCount, value);
		}
		value.Add(new AliveCounter(counter));
	}

	public bool GetKillRecord(int lifeCount, out List<AliveCounter> aliveCounters)
	{
		return KillRecord.TryGetValue(lifeCount, out aliveCounters);
	}

	private int GetTargetValue(uint targetEntityID, Dictionary<int, List<AliveCounter>> AttackRecord, bool ignoreEntity = false, Func<AliveCounter, bool> filerFunc = null, EDAMAGE_STATISTIC_TYPE type = EDAMAGE_STATISTIC_TYPE.All)
	{
		float num = 0f;
		foreach (List<AliveCounter> value in AttackRecord.Values)
		{
			foreach (AliveCounter item in value)
			{
				if (((item.AttackEntityID == targetEntityID) | ignoreEntity) && (filerFunc == null || filerFunc(item)))
				{
					num = type switch
					{
						EDAMAGE_STATISTIC_TYPE.Armor => num + item.DamageArmor, 
						EDAMAGE_STATISTIC_TYPE.Health => num + item.DamageHealth, 
						_ => num + item.Counter, 
					};
				}
			}
		}
		return (int)math.ceil(num);
	}

	public int GetTargetValue(uint targetEntityID, CounterType itype, bool ignoreEntity = false, EDAMAGE_STATISTIC_TYPE damageStatisticType = EDAMAGE_STATISTIC_TYPE.All)
	{
		int result = 0;
		switch (itype)
		{
		case CounterType.Attack:
			result = GetTargetValue(targetEntityID, AttackRecord, ignoreEntity, null, damageStatisticType);
			break;
		case CounterType.AttackToPlayer:
			result = GetTargetValue(targetEntityID, AttackRecord, ignoreEntity, BothRoleFilter, damageStatisticType);
			break;
		case CounterType.AttackToTurret:
			result = GetTargetValue(targetEntityID, AttackRecord, ignoreEntity, BothTurretFilter, damageStatisticType);
			break;
		case CounterType.Damage:
			result = GetTargetValue(targetEntityID, DamageRecord, ignoreEntity, null, damageStatisticType);
			break;
		case CounterType.TotalDamage:
			result = GetTargetValue(targetEntityID, TotalDamageRecord, ignoreEntity, null, damageStatisticType);
			break;
		case CounterType.WeaponDamage:
			result = GetTargetValue(targetEntityID, WeaponDamageRecord, ignoreEntity, null, damageStatisticType);
			break;
		case CounterType.ActiveSkillDamage:
			result = GetTargetValue(targetEntityID, ActiveSkillDamageRecord, ignoreEntity, null, damageStatisticType);
			break;
		case CounterType.PassiveSkillDamage:
			result = GetTargetValue(targetEntityID, PassiveSkillDamageRecord, ignoreEntity, null, damageStatisticType);
			break;
		case CounterType.Assist:
			result = GetTargetValue(targetEntityID, AssistRecord, ignoreEntity, null, damageStatisticType);
			break;
		case CounterType.Kill:
			result = GetTargetValue(targetEntityID, KillRecord, ignoreEntity, null, damageStatisticType);
			break;
		case CounterType.AttackToSoldier:
			result = GetTargetValue(targetEntityID, AttackRecord, ignoreEntity, AttackSoldierFilter, damageStatisticType);
			break;
		case CounterType.AttackToMonster:
			result = GetTargetValue(targetEntityID, AttackRecord, ignoreEntity, AttackMonsterFilter, damageStatisticType);
			break;
		case CounterType.AttackToZako:
			result = GetTargetValue(targetEntityID, AttackRecord, ignoreEntity, AttackZakoFilter, damageStatisticType);
			break;
		case CounterType.AttackToNormal:
			result = GetTargetValue(targetEntityID, AttackRecord, ignoreEntity, AttackNormalFilter, damageStatisticType);
			break;
		case CounterType.AttackToElite:
			result = GetTargetValue(targetEntityID, AttackRecord, ignoreEntity, AttackEliteFilter, damageStatisticType);
			break;
		case CounterType.AttackToBoss:
			result = GetTargetValue(targetEntityID, AttackRecord, ignoreEntity, AttackBossFilter, damageStatisticType);
			break;
		case CounterType.DamageTakenFromPlayer:
			result = GetTargetValue(targetEntityID, DamageRecord, ignoreEntity, BothRoleFilter, damageStatisticType);
			break;
		case CounterType.DamageTakenFromTurret:
			result = GetTargetValue(targetEntityID, DamageRecord, ignoreEntity, TakenFromTurretFilter, damageStatisticType);
			break;
		case CounterType.DamageTakenFromSoldier:
			result = GetTargetValue(targetEntityID, DamageRecord, ignoreEntity, TakenFromSoldierFilter, damageStatisticType);
			break;
		case CounterType.DamageTakenFromZako:
			result = GetTargetValue(targetEntityID, DamageRecord, ignoreEntity, TakenFromZakoFilter, damageStatisticType);
			break;
		case CounterType.DamageTakenFromNormal:
			result = GetTargetValue(targetEntityID, DamageRecord, ignoreEntity, TakenFromNormalFilter, damageStatisticType);
			break;
		case CounterType.DamageTakenFromElite:
			result = GetTargetValue(targetEntityID, DamageRecord, ignoreEntity, TakenFromEliteFilter, damageStatisticType);
			break;
		case CounterType.DamageTakenFromBoss:
			result = GetTargetValue(targetEntityID, DamageRecord, ignoreEntity, TakenFromBossFilter, damageStatisticType);
			break;
		}
		return result;
	}

	private bool BothRoleFilter(AliveCounter counter)
	{
		if (PawnUtil.IsEntityRole(counter.AttackEntityID))
		{
			return PawnUtil.IsEntityRole(counter.CasualtyEntityID);
		}
		return false;
	}

	private bool BothTurretFilter(AliveCounter counter)
	{
		if (PawnUtil.IsEntityRole(counter.AttackEntityID))
		{
			return counter.DamageEntityType == EDamageEntityType.Turret;
		}
		return false;
	}

	private bool AttackSoldierFilter(AliveCounter counter)
	{
		return counter.DamageEntityType == EDamageEntityType.Soldier;
	}

	private bool AttackMonsterFilter(AliveCounter counter)
	{
		if ((int)counter.DamageEntityType > 3)
		{
			return (int)counter.DamageEntityType < 13;
		}
		return false;
	}

	private bool AttackZakoFilter(AliveCounter counter)
	{
		return counter.DamageEntityType == EDamageEntityType.Zako;
	}

	private bool AttackNormalFilter(AliveCounter counter)
	{
		return counter.DamageEntityType == EDamageEntityType.Normal;
	}

	private bool AttackEliteFilter(AliveCounter counter)
	{
		return counter.DamageEntityType == EDamageEntityType.Elite;
	}

	private bool AttackBossFilter(AliveCounter counter)
	{
		return counter.DamageEntityType == EDamageEntityType.Boss;
	}

	private bool TakenFromZakoFilter(AliveCounter counter)
	{
		return counter.AttackEntityType == EDamageEntityType.Zako;
	}

	private bool TakenFromNormalFilter(AliveCounter counter)
	{
		return counter.AttackEntityType == EDamageEntityType.Normal;
	}

	private bool TakenFromEliteFilter(AliveCounter counter)
	{
		return counter.AttackEntityType == EDamageEntityType.Elite;
	}

	private bool TakenFromBossFilter(AliveCounter counter)
	{
		return counter.AttackEntityType == EDamageEntityType.Boss;
	}

	private bool TakenFromTurretFilter(AliveCounter counter)
	{
		return counter.AttackEntityType == EDamageEntityType.Turret;
	}

	private bool TakenFromSoldierFilter(AliveCounter counter)
	{
		return counter.AttackEntityType == EDamageEntityType.Soldier;
	}

	public int GetTargetValue(CounterType itype, EDAMAGE_STATISTIC_TYPE damageStatisticType = EDAMAGE_STATISTIC_TYPE.All)
	{
		return GetTargetValue(0u, itype, ignoreEntity: true, damageStatisticType);
	}

	public void SaveToRoleStatisDetail(World world, RoleStatisDetail roleStatisDetail, bool isGameEnd)
	{
		roleStatisDetail.StatisList[4] += GetTargetValue(CounterType.Attack);
		roleStatisDetail.StatisList[6] += GetTargetValue(CounterType.Damage);
		roleStatisDetail.StatisList[14] += GetTargetValue(CounterType.Damage);
		roleStatisDetail.StatisList[19] += GetTargetValue(CounterType.TotalDamage);
		roleStatisDetail.StatisList[20] += GetTargetValue(CounterType.AttackToPlayer);
		roleStatisDetail.StatisList[21] += GetTargetValue(CounterType.AttackToTurret);
		roleStatisDetail.StatisList[22] += GetTargetValue(CounterType.WeaponDamage);
		roleStatisDetail.StatisList[23] += GetTargetValue(CounterType.ActiveSkillDamage);
		roleStatisDetail.StatisList[25] += GetTargetValue(CounterType.PassiveSkillDamage);
		roleStatisDetail.StatisList[3] += GetTargetValue(CounterType.Assist);
		roleStatisDetail.StatisList[36] += GetTargetValue(CounterType.AttackToSoldier);
		roleStatisDetail.StatisList[37] += GetTargetValue(CounterType.DamageTakenFromPlayer);
		roleStatisDetail.StatisList[38] += GetTargetValue(CounterType.DamageTakenFromTurret);
		roleStatisDetail.StatisList[39] += GetTargetValue(CounterType.DamageTakenFromSoldier);
		roleStatisDetail.StatisList[40] += GetTargetValue(CounterType.DamageTakenFromZako);
		roleStatisDetail.StatisList[41] += GetTargetValue(CounterType.DamageTakenFromNormal);
		roleStatisDetail.StatisList[42] += GetTargetValue(CounterType.DamageTakenFromElite);
		roleStatisDetail.StatisList[43] += GetTargetValue(CounterType.DamageTakenFromBoss);
		roleStatisDetail.StatisList[52] += GetTargetValue(CounterType.TotalDamage, EDAMAGE_STATISTIC_TYPE.Armor);
		roleStatisDetail.StatisList[53] += GetTargetValue(CounterType.AttackToPlayer, EDAMAGE_STATISTIC_TYPE.Armor);
		roleStatisDetail.StatisList[55] += GetTargetValue(CounterType.AttackToSoldier, EDAMAGE_STATISTIC_TYPE.Armor);
		roleStatisDetail.StatisList[54] += GetTargetValue(CounterType.AttackToTurret, EDAMAGE_STATISTIC_TYPE.Armor);
		roleStatisDetail.StatisList[56] += GetTargetValue(CounterType.TotalDamage, EDAMAGE_STATISTIC_TYPE.Health);
		roleStatisDetail.StatisList[57] += GetTargetValue(CounterType.AttackToPlayer, EDAMAGE_STATISTIC_TYPE.Health);
		roleStatisDetail.StatisList[59] += GetTargetValue(CounterType.AttackToSoldier, EDAMAGE_STATISTIC_TYPE.Health);
		roleStatisDetail.StatisList[58] += GetTargetValue(CounterType.AttackToTurret, EDAMAGE_STATISTIC_TYPE.Health);
		roleStatisDetail.StatisList[60] += GetTargetValue(CounterType.AttackToMonster);
		roleStatisDetail.StatisList[61] += GetTargetValue(CounterType.AttackToZako);
		roleStatisDetail.StatisList[62] += GetTargetValue(CounterType.AttackToNormal);
		roleStatisDetail.StatisList[63] += GetTargetValue(CounterType.AttackToElite);
		roleStatisDetail.StatisList[64] += GetTargetValue(CounterType.AttackToBoss);
		if (!isGameEnd || ((EntityIdentity)roleStatisDetail.EntityId).EntityType != 12)
		{
			return;
		}
		Entity entity = world.GetEntity(roleStatisDetail.EntityId);
		PassiveSkillComponent passiveSkillComponent = ((entity != null) ? entity.GetComponent<PassiveSkillComponent>() : null);
		if (passiveSkillComponent == null)
		{
			return;
		}
		roleStatisDetail.StatisBDList.Clear();
		foreach (PassiveSkillBase allSkill in passiveSkillComponent.PassiveSkillComp.AllSkillList)
		{
			if (allSkill.GetCasterId() == roleStatisDetail.EntityId && allSkill.BDSource.SourceType == EBDSourceType.PassiveGroup && !roleStatisDetail.StatisBDList.Contains(allSkill.BDSource.BDSourceId))
			{
				roleStatisDetail.StatisBDList.Add(allSkill.BDSource.BDSourceId);
			}
		}
	}

	public void RoundSettleClear()
	{
		BeHealRecord.Clear();
		AttackRecord.Clear();
	}
}
