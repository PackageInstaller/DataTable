using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillCDManager : Singleton<SkillCDManager>
{
	private static Dictionary<ulong, Dictionary<int, (float, int)>> m_SkillCastTimeMap = new Dictionary<ulong, Dictionary<int, (float, int)>>();

	private static Dictionary<ulong, Dictionary<int, float>> m_SelfCdMap = new Dictionary<ulong, Dictionary<int, float>>();

	private static Dictionary<ulong, float> m_GCDMap = new Dictionary<ulong, float>();

	private static MyDictionary<int, float> m_PublicCdMap = new MyDictionary<int, float>();

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
	}

	public override void EnterGame()
	{
		base.EnterGame();
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
		m_SkillCastTimeMap.Clear();
		m_PublicCdMap.Clear();
	}

	private static SkillProperty.Skill GetSkillFromData(AliveData data, int skillId)
	{
		return data?.skillProperty?.GetSkill(skillId, ignoreMapped: true);
	}

	private static SkillProperty GetSkillPropertyFromData(AliveData data)
	{
		return data?.skillProperty;
	}

	public static void RecordSkillCDTime(ulong uuid, int skillID, float cd, int count)
	{
		if (!Macro.IsBattleSimulator && !Macro.IsKiboRingSimulator)
		{
			if (!m_SkillCastTimeMap.TryGetValue(uuid, out var value))
			{
				value = AzurCollectionPool<Dictionary<int, (float, int)>, KeyValuePair<int, (float, int)>>.Get();
				m_SkillCastTimeMap.Add(uuid, value);
			}
			value.set_Item(skillID, (TimeManager.globalTime + cd, count));
		}
	}

	public static (float, int) GetSkillCDTime(ulong uuid, int skillID)
	{
		if (m_SkillCastTimeMap.TryGetValue(uuid, out var value) && value.TryGetValue(skillID, out var value2))
		{
			return value2;
		}
		return (-1f, -1);
	}

	public static void ClearSkillCD(ulong uuid, int skillCD)
	{
		if (m_SkillCastTimeMap.TryGetValue(uuid, out var value))
		{
			value.Remove(skillCD, out var _);
		}
	}

	public static void ClearCD(ulong uuid)
	{
		if (m_SkillCastTimeMap.TryGetValue(uuid, out var value))
		{
			value.Clear();
			AzurCollectionPool<Dictionary<int, (float, int)>, KeyValuePair<int, (float, int)>>.Release(value);
			m_SkillCastTimeMap.Remove(uuid);
		}
		if (m_SelfCdMap.TryGetValue(uuid, out var value2))
		{
			value2.Clear();
			AzurCollectionPool<Dictionary<int, float>, KeyValuePair<int, float>>.Release(value2);
			m_SelfCdMap.Remove(uuid);
		}
		m_GCDMap.Remove(uuid);
	}

	private static void OnServerTimeSync(EWorldEvent et, VarList data)
	{
		foreach (KeyValuePair<ulong, Dictionary<int, (ulong, int)>> item in SkillService.bufferedSkillCDMap)
		{
			Dictionary<int, (ulong, int)> value = item.Value;
			foreach (KeyValuePair<int, (ulong, int)> item2 in value)
			{
				float num = (float)item2.Value.Item1 - (float)TimeUtility.NowMillisecond;
				RecordSkillCDTime(item.Key, item2.Key, num / 1000f, item2.Value.Item2);
			}
			value.Clear();
			AzurCollectionPool<Dictionary<int, (ulong, int)>, KeyValuePair<int, (ulong, int)>>.Release(value);
		}
		SkillService.bufferedSkillCDMap.Clear();
	}

	public static void SyncSkillCD(ulong uuid, List<SkillCD> skillCds)
	{
		ulong num = (ulong)TimeUtility.NowMillisecond;
		foreach (SkillCD skillCd in skillCds)
		{
			ulong num2 = skillCd.beginTime + skillCd.cd;
			ulong num3 = ((num2 > num) ? (num2 - num) : 0);
			RecordSkillCDTime(uuid, (int)skillCd.skillId, (float)num3 / 1000f, (int)skillCd.segment);
			TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData((int)skillCd.skillId);
			if (data == null)
			{
				continue;
			}
			if (skillCd.publicCd != 0)
			{
				ulong num4 = ((skillCd.publicCd > num) ? (skillCd.publicCd - num) : 0);
				if (num4 != 0)
				{
					float num5 = TimeManager.globalTime + (float)num4 / 1000f;
					if (!TryGetPublicGroupCD(data.publicCDGroup, out var recoverTime) || num5 > recoverTime)
					{
						SetPublicGroupCD(data.publicCDGroup, num5);
					}
				}
			}
			if (skillCd.selfCd != 0)
			{
				ulong num6 = ((skillCd.selfCd > num) ? (skillCd.selfCd - num) : 0);
				if (num6 != 0)
				{
					float num7 = TimeManager.globalTime + (float)num6 / 1000f;
					if (!m_SelfCdMap.TryGetValue(uuid, out var value))
					{
						value = AzurCollectionPool<Dictionary<int, float>, KeyValuePair<int, float>>.Get();
						m_SelfCdMap.Add(uuid, value);
					}
					if (!value.TryGetValue(data.selfCDGroup, out var value2) || num7 > value2)
					{
						value.set_Item(data.selfCDGroup, num7);
					}
				}
			}
			if (skillCd.gcd == 0)
			{
				continue;
			}
			ulong num8 = ((skillCd.gcd > num) ? (skillCd.gcd - num) : 0);
			if (num8 != 0)
			{
				float num9 = TimeManager.globalTime + (float)num8 / 1000f;
				if (!m_GCDMap.TryGetValue(uuid, out var value3) || num9 > value3)
				{
					m_GCDMap.set_Item(uuid, num9);
				}
			}
		}
	}

	public static void CastSkillCD(AliveData data, int skillId, bool costHint = true)
	{
		SkillProperty.Skill skillFromData = GetSkillFromData(data, skillId);
		if (skillFromData != null)
		{
			skillFromData.coolDown.Cast(costHint);
			RecordSkillCDTime(data.UUID, skillId, skillFromData.coolDown.coolTime, skillFromData.coolDown.currentChargeCount);
		}
	}

	public static void SetSkillCoolTime(AliveData data, int skillId, float coolTime)
	{
		SkillProperty.Skill skillFromData = GetSkillFromData(data, skillId);
		if (skillFromData != null)
		{
			skillFromData.coolDown.SetCurrentCoolTime(coolTime);
			RecordSkillCDTime(data.UUID, skillId, skillFromData.coolDown.coolTime, skillFromData.coolDown.currentChargeCount);
		}
	}

	public static void SyncSkillCoolDown(AliveData data, int skillId, float coolTime, int chargeCount)
	{
		if (data != null)
		{
			RecordSkillCDTime(data.UUID, skillId, coolTime, chargeCount);
			SkillProperty.Skill skillFromData = GetSkillFromData(data, skillId);
			if (skillFromData != null)
			{
				skillFromData.coolDown.currentChargeCount = chargeCount;
				skillFromData.coolDown.SetCoolTime(coolTime);
			}
		}
	}

	public static void SetSkillBaseCoolDown(AliveData data, int skillId, float baseCd)
	{
		GetSkillFromData(data, skillId)?.coolDown.SetCoolDown(baseCd);
	}

	public static void InitSkillCoolDown(AliveData data, int skillId, float baseCd, float initCoolTime, int chargeCount = -1)
	{
		SkillProperty.Skill skillFromData = GetSkillFromData(data, skillId);
		if (skillFromData != null)
		{
			skillFromData.coolDown.SetCoolDown(baseCd);
			skillFromData.coolDown.SetCoolTime(initCoolTime);
			if (chargeCount >= 0)
			{
				skillFromData.coolDown.currentChargeCount = chargeCount;
			}
			RecordSkillCDTime(data.UUID, skillId, skillFromData.coolDown.coolTime, skillFromData.coolDown.currentChargeCount);
		}
	}

	public static void InitSkillCoolDownFromConfig(AliveData data, SkillProperty.Skill skill, TDSkillsubLogic logicConfig, int slot = 0)
	{
		ulong uUID = data.UUID;
		EEntityType entityType = data.entityType;
		if (BattleManager.IsInKiBoBattle())
		{
			MyFloat coolDown = logicConfig.kiBoVersusCoolDown.ToFloat() / 1000.ToFloat();
			(float, int) skillCDTime = GetSkillCDTime(uUID, skill.id);
			skill.coolDown.SetCoolDown(coolDown);
			skill.coolDown.SetCoolTime(logicConfig.kiBoCoolDownDefault.ToFloat() / 1000.ToFloat());
			if (skillCDTime.Item2 >= 0)
			{
				skill.coolDown.currentChargeCount = skillCDTime.Item2;
			}
		}
		else if (entityType != EEntityType.Independent)
		{
			skill.coolDown.SetCoolDown(logicConfig.coolDown.ToFloat() / 1000.ToFloat());
			int v = logicConfig.coolDownDefault;
			if (logicConfig.coolDownDefault < logicConfig.rndCoolDownDefaultMax)
			{
				v = Random.Range(logicConfig.coolDownDefault, logicConfig.rndCoolDownDefaultMax);
			}
			(float, int) skillCDTime2 = GetSkillCDTime(uUID, skill.id);
			if (skillCDTime2.Item2 >= 0)
			{
				skill.coolDown.currentChargeCount = skillCDTime2.Item2;
			}
			float num = skillCDTime2.Item1 - TimeManager.globalTime;
			skill.coolDown.SetCoolTime((skillCDTime2.Item1 < 0f || num < 0f) ? (v.ToFloat() / 1000.ToFloat()) : ((MyFloat)num));
		}
		switch (slot)
		{
		case 206:
			skill.coolDown.coolDownCDSlotType = 158;
			break;
		default:
		{
			int num2 = slot + 115;
			if (num2 <= 120)
			{
				skill.coolDown.coolDownCDSlotType = num2;
			}
			break;
		}
		case 0:
			break;
		}
		if (logicConfig.coolDownHint == -1)
		{
			skill.coolDown.coolDownType = ECoolDownType.FixedUseCount;
			skill.coolDown.chargeMaxCount = logicConfig.coolDownCount;
			(float, int) skillCDTime3 = GetSkillCDTime(uUID, skill.id);
			skill.coolDown.currentChargeCount = ((skillCDTime3.Item2 > 0) ? skillCDTime3.Item2 : logicConfig.coolDownCountDefault);
			if (skill.coolDown.coolTime > 0)
			{
				skill.coolDown.currentChargeCount = Mathf.Max(0, skill.coolDown.currentChargeCount - 1);
			}
		}
		else if (logicConfig.coolDownCount > 0)
		{
			skill.coolDown.coolDownType = ((logicConfig.coolDownHint <= 0) ? ECoolDownType.Charge : ECoolDownType.Hint);
			skill.coolDown.chargeMaxCount = logicConfig.coolDownCount;
			(float, int) skillCDTime4 = GetSkillCDTime(uUID, skill.id);
			skill.coolDown.currentChargeCount = ((skillCDTime4.Item2 > 0) ? skillCDTime4.Item2 : logicConfig.coolDownCountDefault);
			skill.coolDown.coolDownHintTime = (float)logicConfig.coolDownHint / 1000f;
			if (skill.coolDown.coolTime > 0)
			{
				skill.coolDown.currentChargeCount = Mathf.Max(0, skill.coolDown.currentChargeCount - 1);
			}
		}
		else
		{
			skill.coolDown.coolDownType = ECoolDownType.Default;
		}
		RecordSkillCDTime(uUID, skill.id, skill.coolDown.coolTime, skill.coolDown.currentChargeCount);
	}

	public static void ClearSkillCoolDown(AliveData data, int skillId)
	{
		SkillProperty.Skill skillFromData = GetSkillFromData(data, skillId);
		if (skillFromData != null)
		{
			skillFromData.coolDown.SetCoolTime(0);
			skillFromData.coolDown.currentChargeCount = skillFromData.coolDown.chargeMaxCount;
			ClearSkillCD(data.UUID, skillId);
		}
	}

	public static void ClearAllSkillCoolDown(AliveData data)
	{
		SkillProperty skillPropertyFromData = GetSkillPropertyFromData(data);
		if (skillPropertyFromData == null)
		{
			return;
		}
		foreach (SkillProperty.Skill skill in skillPropertyFromData.skills)
		{
			skill.coolDown.SetCoolTime(0);
			skill.coolDown.currentChargeCount = skill.coolDown.chargeMaxCount;
		}
		ClearCD(data.UUID);
	}

	public static void ResetSkillCoolDown(AliveData data, int skillId)
	{
		SkillProperty.Skill skillFromData = GetSkillFromData(data, skillId);
		if (skillFromData != null)
		{
			TDSkill data2 = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillId);
			if (data2 != null && data2.skillShowResponse == 1)
			{
				skillFromData.coolDown.SetCurrentCoolTime(skillFromData.config.coolDown.ToFloat() / 1000.ToFloat());
				RecordSkillCDTime(data.UUID, skillId, skillFromData.coolDown.coolTime, skillFromData.coolDown.currentChargeCount);
			}
		}
	}

	public static void MakeSkillReady(AliveData data, int skillId)
	{
		SkillProperty.Skill skillFromData = GetSkillFromData(data, skillId);
		if (skillFromData != null)
		{
			if (Singleton<RecordInputManager>.Instance.IsRecordOrReplayEntity(skillFromData.coolDown.ownerEntityId))
			{
				skillFromData.coolDown.RefreshCoolTimeRecord(skillFromData.coolDown.coolDown);
			}
			else
			{
				skillFromData.coolDown.RefreshCoolTime(skillFromData.coolDown.coolDown);
			}
			ClearSkillCD(data.UUID, skillId);
		}
	}

	public static void SetSkillRndCDTime(AliveData data, SkillProperty skillProperty)
	{
		if (skillProperty == null)
		{
			return;
		}
		foreach (SkillProperty.Skill skill in skillProperty.skills)
		{
			if (skill is SkillProperty.PassiveSkill)
			{
				continue;
			}
			TDSkillsubLogic data2 = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skill.config.skillId);
			int num = data2.coolDownDefault;
			if (num > 0)
			{
				if (data2.coolDownDefault < data2.rndCoolDownDefaultMax)
				{
					num = Random.Range(data2.coolDownDefault, data2.rndCoolDownDefaultMax);
				}
				skill.coolDown.SetCoolTime(num.ToFloat() / 1000.ToFloat());
				RecordSkillCDTime(data.UUID, skill.id, skill.coolDown.coolTime, skill.coolDown.currentChargeCount);
			}
		}
	}

	public static void SetPublicGroupCD(int publicCDGroup, float recoverTime)
	{
		m_PublicCdMap[publicCDGroup] = recoverTime;
	}

	public static bool TryGetPublicGroupCD(int publicCDGroup, out float recoverTime)
	{
		return m_PublicCdMap.TryGetValueNoRef(publicCDGroup, out recoverTime);
	}

	public static bool IsPublicGroupInCD(int publicCDGroup)
	{
		if (m_PublicCdMap.TryGetValueNoRef(publicCDGroup, out var value))
		{
			return value > TimeManager.globalTime;
		}
		return false;
	}

	public static void SetSelfGroupCD(ulong uuid, int selfCDGroup, float recoverTime)
	{
		if (!m_SelfCdMap.TryGetValue(uuid, out var value))
		{
			value = AzurCollectionPool<Dictionary<int, float>, KeyValuePair<int, float>>.Get();
			m_SelfCdMap.Add(uuid, value);
		}
		value.set_Item(selfCDGroup, recoverTime);
	}

	public static float GetSelfGroupCD(ulong uuid, int selfCDGroup)
	{
		if (m_SelfCdMap.TryGetValue(uuid, out var value) && value.TryGetValue(selfCDGroup, out var value2))
		{
			return value2;
		}
		return 0f;
	}

	public static bool IsSelfGroupInCD(ulong uuid, int selfCDGroup)
	{
		return GetSelfGroupCD(uuid, selfCDGroup) > TimeManager.globalTime;
	}

	public static void SetGCD(ulong uuid, float recoverTime)
	{
		m_GCDMap.set_Item(uuid, recoverTime);
	}

	public static float GetGCD(ulong uuid)
	{
		if (!m_GCDMap.TryGetValue(uuid, out var value))
		{
			return 0f;
		}
		return value;
	}

	public static bool IsInGCD(ulong uuid)
	{
		if (m_GCDMap.TryGetValue(uuid, out var value))
		{
			return value > TimeManager.globalTime;
		}
		return false;
	}

	public static bool OnAISkillCast(EntityHandle entity, SkillProperty.Skill skill)
	{
		if (skill.publicCDGroup > 0 && IsPublicGroupInCD(skill.publicCDGroup))
		{
			return false;
		}
		ulong uUID = entity.GetEntity<AliveEntity>().data.UUID;
		if (skill.publicCDGroup > 0)
		{
			SetPublicGroupCD(skill.publicCDGroup, TimeManager.globalTime + skill.publicCD);
		}
		if (skill.selfCDGroup > 0)
		{
			SetSelfGroupCD(uUID, skill.selfCDGroup, TimeManager.globalTime + skill.selfCD);
		}
		if (skill.GCD > 0)
		{
			SetGCD(uUID, TimeManager.globalTime + skill.GCD);
		}
		return true;
	}

	public static bool IsSkillBlockedByGroupCD(EntityHandle entity, SkillProperty.Skill skill)
	{
		if (skill.publicCDGroup > 0 && IsPublicGroupInCD(skill.publicCDGroup))
		{
			return true;
		}
		ulong uUID = entity.GetEntity<AliveEntity>().data.UUID;
		if (skill.selfCDGroup > 0 && IsSelfGroupInCD(uUID, skill.selfCDGroup))
		{
			return true;
		}
		if (IsInGCD(uUID))
		{
			return true;
		}
		return false;
	}
}
