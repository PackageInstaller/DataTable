using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Framework.Utility;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class DPSRecordManager : Singleton<DPSRecordManager>
{
	public class DPSRecordData
	{
		public int skillId;

		public Dictionary<int, DPSRecord> dpsRecords;
	}

	public struct DPSRecord
	{
		public float dmg;

		public float time;
	}

	public class DpsRecordContext
	{
		public int skillId;

		public int elementId;

		public int damage;

		public float rDamage;

		public float time;

		public float atk;

		public float pDef;

		public float pDmgUp;

		public float pDefUp;

		public float dmgUp;

		public float sDmgUp;

		public float criticalValue;

		public float realCriValue;

		public int criticalRandom;

		public float criticalRateDef;

		public float masteryCriValue;

		public bool isCritical;

		public float critDmg;

		public float critDef;

		public float skillDmgUp;

		public float weaknessRatioUp;

		public float restraintValue;

		public float attackerRestraintDamageRate;

		public float executorBeRestraintDamageRate;

		public float restraintDamageRate;

		public string unitName;

		public string skillType;

		public string formula;

		public float baseAtk;

		public bool isBreakState;

		public float breakDmgUp;

		public float breakDirectDmgUp;

		public float mastery;

		public float masteryConstant = TDGameExtend.floatVal(TDGameTable.GetData("MASTERY_CONSTANT"));

		public EDamageType damageType;

		public EDamageElementalType damageElementalType;

		public float levelpressure;

		public float weaknessSkillDmgUp;

		public float weaknessTypeDmgUp;

		public float weaknessDmgUp;

		public float weaknessDamageRate;

		public float breakValue;

		public float maxBreakValue;

		public float minBreakValue;

		public bool isMasteryCrit;

		public float breakAbility;

		public float breakLevelPressure;

		public int hitInterruptionLevel;

		public int interruptionLevel;

		public bool isShielded;

		public float shieldedValue;

		public bool isLockBlood;

		public string hpLockDesc;

		public float hpRequested;

		public float hpBefore;

		public float miscellaneous;

		public ulong elementUniqueId;

		public string appendixCategory;

		public string appendixDetails;

		public void OutputRecordContext(int attackLv, int hitLv, int attackerId = 0, int executorId = 0, int sourceId = 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			float num = (float)(attackLv * 5 + 500) / ((float)(attackLv * 5 + 500) + pDef);
			float num2 = Math.Max(0f, 1f + pDmgUp - pDefUp);
			float num3 = Math.Max(0f, 1f + dmgUp - sDmgUp);
			string valueOrDefault = damageDesc.GetValueOrDefault(damageType, "");
			int num4 = ((!isMasteryCrit) ? 1 : 2);
			stringBuilder.AppendLine(valueOrDefault ?? "");
			stringBuilder.AppendLine($"[技能ID] = {skillId}, [元素ID] = {elementId}, [元素uid] = {elementUniqueId}, [真实伤害] = {rDamage}, [最终伤害] = {damage}, 伤害类型 = {valueOrDefault}, 伤害元素类型 = {elementDesc.get_Item(damageElementalType)}");
			stringBuilder.AppendLine("攻击者 = " + GetEntityFormatName(attackerId) + ", 受击者 = " + GetEntityFormatName(executorId) + ", 属性来源 = " + GetEntityFormatName(sourceId));
			stringBuilder.Append("");
			stringBuilder.AppendLine((damageType != EDamageType.StackOverLimit) ? $"[伤害计算过程] {rDamage} = {baseAtk} * {num} * {num2} * {num3} * (1 + {mastery} / {masteryConstant}) * {criticalValue} * {weaknessRatioUp} * (1 + {restraintValue} + {restraintDamageRate}) * {levelpressure} * (1 + {breakDmgUp}) * (1 + {breakDirectDmgUp})" : $"[伤害计算过程] {rDamage} = {baseAtk} * {num} * {num2} * {num3} * {num4} * (1 + {mastery} / {masteryConstant}) * (1 + {restraintValue} + {restraintDamageRate}) * {levelpressure} * (1 + {breakDmgUp}) * (1 + {breakDirectDmgUp})");
			stringBuilder.AppendLine($"[攻击力] = {atk}, [最终攻击乘区] = {baseAtk}");
			stringBuilder.AppendLine("[最终攻击乘区计算过程] = " + formula);
			stringBuilder.AppendLine($"[属性克制] = {restraintValue}, [克制伤害倍率] = {attackerRestraintDamageRate}, [被克制伤害倍率] = {executorBeRestraintDamageRate}, [克制额外伤害倍率] = {restraintDamageRate}");
			stringBuilder.AppendLine($"[减伤] = {num}, [计算过程] {attackLv} * 5 + 500 / {attackLv} * 5 + 500 + {pDef}");
			stringBuilder.AppendLine($"[是否命中护盾] = {isShielded}, [护盾减免] = {shieldedValue}");
			stringBuilder.AppendLine($"[技能增幅] = {skillDmgUp}");
			stringBuilder.AppendLine($"[全局系数] = {miscellaneous}");
			stringBuilder.AppendLine($"[是否锁血] = {isLockBlood}");
			if (isLockBlood && !string.IsNullOrEmpty(hpLockDesc))
			{
				stringBuilder.AppendLine("[锁血详情] " + hpLockDesc);
			}
			if ((float)damage != hpRequested && hpRequested != 0f)
			{
				stringBuilder.AppendLine($"[血量截断] 欲变更 = {hpRequested}, 实际 = {damage}, 变更前hp = {hpBefore}, 变更后hp = {hpBefore - (float)damage}");
			}
			stringBuilder.AppendLine($"[最终属性增幅] = {num2}, [属性增伤] = {pDmgUp}, [属性减伤] = {pDefUp}, [计算过程] = 1 + {pDmgUp} - {pDefUp}");
			stringBuilder.AppendLine($"[最终增伤] = {num3}, [伤害增幅] = {dmgUp}, [受伤减免] = {sDmgUp}, [计算过程] = 1 + {dmgUp} - {sDmgUp}");
			stringBuilder.AppendLine($"[是否暴击] = {isCritical}, [暴击种子] = {criticalRandom}, [暴击率] = {realCriValue}, [暴击抵抗] = {criticalRateDef}, [最终暴击增伤] = {criticalValue}, ");
			stringBuilder.Append(isCritical ? $"[暴击伤害] = {critDmg}, [暴击减伤] = {critDef}, [计算过程] = 1 + {critDmg} - {critDef}" : "");
			stringBuilder.AppendLine((damageType == EDamageType.StackOverLimit) ? string.Format("[暴击判定] 种子 = {0}, 调谐暴击率 = {1}, 判定 = {2}", criticalRandom, masteryCriValue, ((float)criticalRandom < masteryCriValue) ? "调谐暴击" : "未暴击") : string.Format("[暴击判定] 种子 = {0}, 阈值 = {1}, 判定 = {2}", criticalRandom, realCriValue - criticalRateDef, ((float)criticalRandom < realCriValue - criticalRateDef) ? "暴击" : "未暴击"));
			stringBuilder.AppendLine($"[弱点系数] = {weaknessRatioUp}");
			AppendBreakDamageContext(stringBuilder);
			stringBuilder.AppendLine($"[破韧值] = {breakAbility}, [break值] = {breakValue}, [最大break值] = {maxBreakValue}, [最小break值] = {minBreakValue}");
			stringBuilder.AppendLine($"[破韧等级压制] = {breakLevelPressure}");
			stringBuilder.AppendLine($"[break值计算] = {breakAbility} * ({weaknessDamageRate} / 10000) * {weaknessDmgUp} * {breakLevelPressure} * {weaknessTypeDmgUp} * {weaknessSkillDmgUp}");
			stringBuilder.AppendLine($"[break倍率] = {weaknessDamageRate / 10000f} [break效率] = {weaknessSkillDmgUp} [break吸收效率] = {weaknessTypeDmgUp} [break克制倍率] = {weaknessDmgUp} [break等级压制] = {breakLevelPressure}");
			stringBuilder.AppendLine($"[是否调谐/失序超限] = {damageType == EDamageType.StackOverLimit} ");
			stringBuilder.AppendLine($"[是否调谐同步] = {isMasteryCrit}");
			stringBuilder.AppendLine((damageType == EDamageType.StackOverLimit) ? $" [调谐强度] = {mastery} [调谐参数] = {masteryConstant}" : $"[超限强度] = {mastery}, [超限强度常数] = {masteryConstant}, [超限乘区] = (1 + {mastery} / {masteryConstant})");
			stringBuilder.AppendLine($"[受击者抗击力] = {interruptionLevel} [元素打击力] = {hitInterruptionLevel}");
			stringBuilder.AppendLine($"[等级压制计算] = {levelpressure}");
			stringBuilder.Append("攻击者属性:" + GetEntityAttrDesc(attackerId));
			stringBuilder.Append("受击者属性:" + GetEntityAttrDesc(executorId));
			stringBuilder.Append("");
		}

		public void OutputRealRecordContext(int atkLevel, int attackerId = 0, int executorId = 0, int sourceId = 0)
		{
			string valueOrDefault = damageDesc.GetValueOrDefault(damageType, "");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(valueOrDefault ?? "");
			stringBuilder.AppendLine($"[技能ID] = {skillId}, [元素ID] = {elementId}, [元素uid] = {elementUniqueId}, [最终伤害] = {damage}, 伤害类型 = {valueOrDefault}, 伤害元素类型 = {elementDesc.get_Item(damageElementalType)}");
			stringBuilder.AppendLine("攻击者 = " + GetEntityFormatName(attackerId) + ", 受击者 = " + GetEntityFormatName(executorId) + ", 属性来源 = " + GetEntityFormatName(sourceId));
			stringBuilder.Append("");
			stringBuilder.AppendLine($"[攻击力] = {atk}");
			stringBuilder.AppendLine("[最终伤害计算过程] = " + formula);
			stringBuilder.AppendLine($"[伤害计算过程] {damage} = {baseAtk} * {weaknessRatioUp} * (1 + {mastery} / {masteryConstant}) * (1 + {breakDmgUp}) * (1 + {breakDirectDmgUp}) * (1 + {dmgUp}) * (1 + {pDmgUp})");
			stringBuilder.AppendLine($"[伤害增幅] = {dmgUp}, [属性增幅] = {pDmgUp}");
			stringBuilder.AppendFormat("[是否命中护盾] = {0}, [护盾减免] = {1}", isShielded, shieldedValue).AppendLine();
			stringBuilder.AppendLine($"[是否锁血] = {isLockBlood}");
			if (isLockBlood && !string.IsNullOrEmpty(hpLockDesc))
			{
				stringBuilder.AppendLine("[锁血详情] " + hpLockDesc);
			}
			if ((float)damage != hpRequested && hpRequested != 0f)
			{
				stringBuilder.AppendLine($"[血量截断] 欲变更 = {hpRequested}, 实际 = {damage}, 变更前hp = {hpBefore}, 变更后hp = {hpBefore - (float)damage}");
			}
			stringBuilder.AppendLine($"[超限强度] = {mastery}, [超限强度常数] = {masteryConstant}, [超限乘区] = (1 + {mastery} / {masteryConstant})");
			stringBuilder.AppendLine($"[弱点系数] = {weaknessRatioUp}");
			AppendBreakDamageContext(stringBuilder);
			stringBuilder.AppendLine($"[破韧值] = {breakAbility} [break值] = {breakValue}, [最大break值] = {maxBreakValue}, [最小break值] = {minBreakValue}");
			stringBuilder.AppendLine($"[break值计算] = {breakAbility} * ({weaknessDamageRate} / 10000) * {weaknessDmgUp} * (1 + {weaknessTypeDmgUp}) * (1 + {weaknessSkillDmgUp})");
			stringBuilder.Append("攻击者属性:" + GetEntityAttrDesc(attackerId));
			stringBuilder.Append("受击者属性:" + GetEntityAttrDesc(executorId));
			stringBuilder.Append("");
		}

		private void AppendBreakDamageContext(StringBuilder strb)
		{
			strb.AppendFormat("[break增幅系数] = {0}", breakDmgUp).AppendLine();
			strb.AppendFormat("[计算时Break状态] = {0}, [是否超限伤害] = {1}, [非超限Break增幅属性] = {2}, [非超限Break生效增幅] = {3}, [Break最终乘区] = {4}", isBreakState, damageType == EDamageType.StackOverLimit, 234, breakDirectDmgUp, (1f + breakDmgUp) * (1f + breakDirectDmgUp)).AppendLine();
		}

		public void OutputAppendixContext(int attackerId, int executorId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[结算附加|" + appendixCategory + "] ");
			stringBuilder.Append($"[技能ID] = {skillId}, [元素ID] = {elementId}, [元素uid] = {elementUniqueId}, ");
			stringBuilder.Append("攻击者 = " + GetEntityFormatName(attackerId) + ", 受击者 = " + GetEntityFormatName(executorId) + ", ");
			stringBuilder.Append(appendixDetails);
			if (appendixCategory == "零伤害跳")
			{
				stringBuilder.AppendLine();
				AppendBreakDamageContext(stringBuilder);
			}
		}

		private string GetEntityFormatName(int entityId, EntityHandle entityHandle = null)
		{
			AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>() ?? EntityManager.GetEntity(entityId)?.GetEntity<AliveEntity>();
			return $"[{aliveEntity?.data.entityId}-{aliveEntity?.data.configId}-{aliveEntity?.data.configName}]";
		}

		private string GetEntityAttrDesc(int entityId, EntityHandle entityHandle = null)
		{
			AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>() ?? EntityManager.GetEntity(entityId)?.GetEntity<AliveEntity>();
			if (aliveEntity == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			AliveData data = aliveEntity.data;
			stringBuilder.Append($"[攻击力] = {GetAliveValue(1, data)}, ");
			stringBuilder.Append($" [物防] = {GetAliveValue(3, data)}, ");
			stringBuilder.Append($" [当前生命值] = {aliveEntity.data.aliveProperty.hp}, ");
			stringBuilder.Append($" [最大生命值] = {aliveEntity.data.aliveProperty.maxHp}, ");
			stringBuilder.Append($" [暴击率] = {GetAliveValue(7, data, isRatio: true)}, ");
			stringBuilder.Append($" [暴击伤害] = {GetAliveValue(8, data, isRatio: true)}, ");
			stringBuilder.AppendLine($" [弱点值上限] = {GetAliveValue(201, data)}, ");
			return stringBuilder.ToString();
		}

		private float GetAliveValue(int propertyId, AliveData data, bool isRatio = false)
		{
			return data.aliveProperty.GetBattlePropertyCurrentValue(propertyId, isRatio);
		}
	}

	public struct EditorDpsRecordData
	{
		public float totalTime;

		public float totalDmg;

		public float avgDmg;

		public Dictionary<int, List<DpsRecordContext>> dpsRecords;

		public List<float> heroList;

		public List<float> petList;
	}

	public const int PLAYER_OTHER_DAMAGE = -114514;

	public const int ENEMY_OTHER_DAMAGE = -1919810;

	public int fightRecordTime;

	public float startRecordTime;

	public float lastRecordTime;

	private Dictionary<int, List<DPSRecordData>> m_dpsRecord = new Dictionary<int, List<DPSRecordData>>();

	private Dictionary<int, List<DpsRecordContext>> m_dpsRecordNew = new Dictionary<int, List<DpsRecordContext>>();

	private bool m_isRecording;

	public static bool outputConsole = false;

	private List<string> tableFieldName = new List<string>
	{
		"元素ID", "技能ID", "来源单位", "时间", "技能类型", "最终伤害", "攻击力", "物理防御", "魔法防御", "属性增幅",
		"属性抵抗", "物理伤害增幅", "物理伤害抵抗", "魔法伤害增幅", "魔法伤害抵抗", "伤害增幅", "易伤", "暴击伤害倍率", "技能增幅", "部位弱点系数",
		"属性克制", "克制伤害倍率", "被克制伤害倍率", "克制额外伤害倍率", "Break伤害增幅"
	};

	public static List<string> operators = new List<string>
	{
		">", "<", "=", ">=", "<=", "!=", "+", "-", "*", "/",
		"&", "|"
	};

	public static List<string> functions = new List<string>
	{
		"IF", "F_MAX", "F_MIN", "AND", "OR", "RANDOM", "WORLD_LEVEL", "FLOOR", "CEILING", "ROUND",
		"ACTIVITY_ATTR"
	};

	private static Dictionary<EDamageElementalType, string> elementDesc = new Dictionary<EDamageElementalType, string>
	{
		{
			EDamageElementalType.Fire,
			"火"
		},
		{
			EDamageElementalType.Wind,
			"风"
		},
		{
			EDamageElementalType.Earth,
			"地"
		},
		{
			EDamageElementalType.Wood,
			"木"
		},
		{
			EDamageElementalType.Ice,
			"冰"
		},
		{
			EDamageElementalType.Aqua,
			"水"
		},
		{
			EDamageElementalType.Thunder,
			"雷"
		},
		{
			EDamageElementalType.Lumiere,
			"光"
		},
		{
			EDamageElementalType.Dark,
			"暗"
		},
		{
			EDamageElementalType.None,
			"无属性"
		},
		{
			EDamageElementalType.All,
			"无属性"
		}
	};

	private static Dictionary<EDamageType, string> damageDesc = new Dictionary<EDamageType, string>
	{
		{
			EDamageType.MeleeMagic,
			"魔法"
		},
		{
			EDamageType.RangeMagic,
			"魔法"
		},
		{
			EDamageType.MeleePhysical,
			"物理"
		},
		{
			EDamageType.RangePhysical,
			"物理"
		},
		{
			EDamageType.Heal,
			"治疗"
		},
		{
			EDamageType.Real,
			"真实"
		},
		{
			EDamageType.Dot,
			"持续"
		},
		{
			EDamageType.Weakness,
			"弱点"
		},
		{
			EDamageType.StackOverLimit,
			"失序爆发"
		}
	};

	private Dictionary<int, EditorDpsRecordData> m_elementRecordByTime = new Dictionary<int, EditorDpsRecordData>();

	private Dictionary<int, HashSet<int>> m_TempDamagedMap = new Dictionary<int, HashSet<int>>();

	private Dictionary<int, float> m_TempDamageSumMap = new Dictionary<int, float>();

	private List<(int, float)> m_orderedDamageRecord = new List<(int, float)>();

	private const string recordTxtPath = "../../Config/battle/ElementDpsRecord{0}.txt";

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
	}

	public override void EnterGame()
	{
		base.EnterGame();
		StopRecord();
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.ExitBattle, OnExitBattle);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		StopRecord();
	}

	private void OnExitBattle(BaseTriggerParams obj)
	{
		ClearTempData();
	}

	public override void Dispose()
	{
		StopRecord();
		base.Dispose();
	}

	public static float GetRecordTime()
	{
		return Singleton<DPSRecordManager>.p_instance.startRecordTime;
	}

	public static float GetLastRecordTime()
	{
		return Singleton<DPSRecordManager>.p_instance.lastRecordTime;
	}

	public static bool GetIsRecording()
	{
		return Singleton<DPSRecordManager>.p_instance.m_isRecording;
	}

	public static Dictionary<int, List<DpsRecordContext>> GetDpsRecordNew()
	{
		return Singleton<DPSRecordManager>.p_instance.m_dpsRecordNew;
	}

	public static Dictionary<int, EditorDpsRecordData> GetDpsRecordByTime()
	{
		if (Singleton<DPSRecordManager>.p_instance == null)
		{
			return null;
		}
		return Singleton<DPSRecordManager>.p_instance.m_elementRecordByTime;
	}

	public static EditorDpsRecordData GetDpsRecordByTime(int timeStamp)
	{
		if (Singleton<DPSRecordManager>.p_instance == null || !Singleton<DPSRecordManager>.p_instance.m_elementRecordByTime.ContainsKey(timeStamp))
		{
			return default;
		}
		return Singleton<DPSRecordManager>.p_instance.m_elementRecordByTime.get_Item(timeStamp);
	}

	public static float GetAvgDmgByTime(int timeStamp)
	{
		if (Singleton<DPSRecordManager>.p_instance == null || !Singleton<DPSRecordManager>.p_instance.m_elementRecordByTime.ContainsKey(timeStamp))
		{
			return 0f;
		}
		return Singleton<DPSRecordManager>.p_instance.m_elementRecordByTime.get_Item(timeStamp).avgDmg;
	}

	public static List<string> GetTableFieldName()
	{
		return Singleton<DPSRecordManager>.p_instance.tableFieldName;
	}

	public static float CalDmg(Dictionary<int, List<DPSRecordData>> dpsRecord, int entityId, float time)
	{
		if (dpsRecord.TryGetValue(entityId, out var value))
		{
			float num = 0f;
			{
				foreach (DPSRecordData item in value)
				{
					foreach (KeyValuePair<int, DPSRecord> dpsRecord2 in item.dpsRecords)
					{
						if (Time.unscaledTime - dpsRecord2.Value.time <= time)
						{
							num += dpsRecord2.Value.dmg;
						}
					}
				}
				return num;
			}
		}
		return 0f;
	}

	public static float CalDmg(int entityId, float time)
	{
		if (Singleton<DPSRecordManager>.p_instance == null)
		{
			return 0f;
		}
		return CalDmg(Singleton<DPSRecordManager>.p_instance.m_dpsRecord, entityId, time);
	}

	public static float CalAvgDmg(int entityId)
	{
		if (Singleton<DPSRecordManager>.p_instance == null)
		{
			return 0f;
		}
		float num = float.MaxValue;
		if (Singleton<DPSRecordManager>.p_instance.m_dpsRecord.TryGetValue(entityId, out var value))
		{
			float num2 = 0f;
			foreach (DPSRecordData item in value)
			{
				foreach (KeyValuePair<int, DPSRecord> dpsRecord in item.dpsRecords)
				{
					if (dpsRecord.Value.time <= num)
					{
						num = dpsRecord.Value.time;
					}
					num2 += dpsRecord.Value.dmg;
				}
			}
			return num2 / (Time.unscaledTime - Singleton<DPSRecordManager>.p_instance.startRecordTime);
		}
		return 0f;
	}

	public static float CalDmgInRange(int entityId, float startTime, float endTime)
	{
		if (Singleton<DPSRecordManager>.p_instance == null)
		{
			return 0f;
		}
		if (Singleton<DPSRecordManager>.p_instance.m_dpsRecord.TryGetValue(entityId, out var value))
		{
			float num = 0f;
			{
				foreach (DPSRecordData item in value)
				{
					foreach (KeyValuePair<int, DPSRecord> dpsRecord in item.dpsRecords)
					{
						if (dpsRecord.Value.time >= startTime && dpsRecord.Value.time < endTime)
						{
							num += dpsRecord.Value.dmg;
						}
					}
				}
				return num;
			}
		}
		return 0f;
	}

	public static float CalDmgByTime(int entityId, int time)
	{
		if (Singleton<DPSRecordManager>.p_instance == null)
		{
			return 0f;
		}
		if (time == -1)
		{
			return CalDmg(entityId, float.MaxValue);
		}
		if (Singleton<DPSRecordManager>.p_instance.m_dpsRecord.TryGetValue(entityId, out var value))
		{
			float num = 0f;
			{
				foreach (DPSRecordData item in value)
				{
					if (item.dpsRecords.TryGetValue(time, out var value2))
					{
						num += value2.dmg;
					}
				}
				return num;
			}
		}
		return 0f;
	}

	public static void Record(int entityId, float dmg, int skillid)
	{
		if (Singleton<DPSRecordManager>.p_instance == null)
		{
			return;
		}
		Singleton<DPSRecordManager>.p_instance.lastRecordTime = Time.unscaledTime;
		if (Singleton<DPSRecordManager>.p_instance.m_dpsRecord.TryGetValue(entityId, out var value))
		{
			bool flag = false;
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).skillId == skillid)
				{
					flag = true;
					int key = Mathf.RoundToInt(Time.unscaledTime);
					if (value.get_Item(i).dpsRecords.ContainsKey(key))
					{
						DPSRecord value2 = value.get_Item(i).dpsRecords.get_Item(key);
						value2.dmg += dmg;
						value.get_Item(i).dpsRecords.set_Item(key, value2);
					}
					else
					{
						value.get_Item(i).dpsRecords.Add(key, new DPSRecord
						{
							dmg = dmg,
							time = Time.unscaledTime
						});
					}
					break;
				}
			}
			if (!flag)
			{
				DPSRecordData dPSRecordData = new DPSRecordData();
				dPSRecordData.skillId = skillid;
				dPSRecordData.dpsRecords = new Dictionary<int, DPSRecord>();
				int key2 = Mathf.RoundToInt(Time.unscaledTime);
				dPSRecordData.dpsRecords.Add(key2, new DPSRecord
				{
					dmg = dmg,
					time = Time.unscaledTime
				});
				value.Add(dPSRecordData);
			}
		}
		else
		{
			DPSRecordData dPSRecordData2 = new DPSRecordData();
			dPSRecordData2.skillId = skillid;
			dPSRecordData2.dpsRecords = new Dictionary<int, DPSRecord>();
			int key3 = Mathf.RoundToInt(Time.unscaledTime);
			dPSRecordData2.dpsRecords.Add(key3, new DPSRecord
			{
				dmg = dmg,
				time = Time.unscaledTime
			});
			List<DPSRecordData> list = new List<DPSRecordData>();
			list.Add(dPSRecordData2);
			Singleton<DPSRecordManager>.p_instance.m_dpsRecord.Add(entityId, list);
		}
	}

	public static void RecordNew(int entityId, DpsRecordContext dpsRecordContext)
	{
		Singleton<DPSRecordManager>.p_instance.lastRecordTime = Time.unscaledTime;
		float time = Singleton<DPSRecordManager>.p_instance.lastRecordTime - Singleton<DPSRecordManager>.p_instance.startRecordTime;
		if (Singleton<DPSRecordManager>.p_instance.m_dpsRecordNew.TryGetValue(entityId, out var value))
		{
			dpsRecordContext.time = time;
			dpsRecordContext.skillType = GetInspectorName((ESkillTagType)TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(dpsRecordContext.skillId).skillTag.get_Item(0));
			dpsRecordContext.unitName = EntityManager.GetEntity(entityId).entity.data.configName;
			value.Add(dpsRecordContext);
		}
		else
		{
			dpsRecordContext.time = time;
			dpsRecordContext.skillType = GetInspectorName((ESkillTagType)TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(dpsRecordContext.skillId).skillTag.get_Item(0));
			dpsRecordContext.unitName = EntityManager.GetEntity(entityId).entity.data.configName;
			List<DpsRecordContext> value2 = new List<DpsRecordContext> { dpsRecordContext };
			Singleton<DPSRecordManager>.p_instance.m_dpsRecordNew.Add(entityId, value2);
		}
	}

	public static void StartRecord()
	{
		Singleton<DPSRecordManager>.p_instance.m_isRecording = true;
		Singleton<DPSRecordManager>.p_instance.fightRecordTime = (int)TimeUtility.Now;
		Singleton<DPSRecordManager>.p_instance.startRecordTime = Time.unscaledTime;
		Singleton<DPSRecordManager>.p_instance.lastRecordTime = Time.unscaledTime;
	}

	public static void StopRecord()
	{
		Singleton<DPSRecordManager>.p_instance.m_isRecording = false;
		Singleton<DPSRecordManager>.p_instance.fightRecordTime = 0;
		ClearRecord();
	}

	public static void RemoveRecord(int entityId)
	{
		if (Singleton<DPSRecordManager>.p_instance != null && Singleton<DPSRecordManager>.p_instance.m_dpsRecord.ContainsKey(entityId))
		{
			Singleton<DPSRecordManager>.p_instance.m_dpsRecord.Remove(entityId);
		}
	}

	public static void ClearRecord()
	{
		Singleton<DPSRecordManager>.p_instance.m_dpsRecord.Clear();
		Singleton<DPSRecordManager>.p_instance.m_dpsRecordNew.Clear();
		Singleton<DPSRecordManager>.p_instance.startRecordTime = Time.unscaledTime;
		Singleton<DPSRecordManager>.p_instance.lastRecordTime = Time.unscaledTime;
	}

	private static string GetInspectorName(Enum enumValue)
	{
		FieldInfo field = enumValue.GetType().GetField(enumValue.ToString());
		if (field == null)
		{
			return null;
		}
		InspectorNameAttribute inspectorNameAttribute = (InspectorNameAttribute)Attribute.GetCustomAttribute(field, typeof(InspectorNameAttribute));
		if (inspectorNameAttribute == null)
		{
			return enumValue.ToString();
		}
		return inspectorNameAttribute.displayName;
	}

	public static void ClearTempData()
	{
		Singleton<DPSRecordManager>.p_instance.m_TempDamagedMap.Clear();
		Singleton<DPSRecordManager>.p_instance.m_TempDamageSumMap.Clear();
	}

	public static void AddTempDamageRecord(int attackerID, int receiverID, float value)
	{
		if (!Singleton<DPSRecordManager>.p_instance.m_TempDamageSumMap.TryAdd(attackerID, value))
		{
			Singleton<DPSRecordManager>.p_instance.m_TempDamageSumMap.get_Item(attackerID) += value;
		}
		if (!Singleton<DPSRecordManager>.p_instance.m_TempDamagedMap.ContainsKey(receiverID))
		{
			Singleton<DPSRecordManager>.p_instance.m_TempDamagedMap.Add(receiverID, new HashSet<int>());
		}
		Singleton<DPSRecordManager>.p_instance.m_TempDamagedMap.get_Item(receiverID).Add(attackerID);
	}

	public static HashSet<int> GetDamaged(int attackerID)
	{
		if (!Singleton<DPSRecordManager>.p_instance.m_TempDamagedMap.TryGetValue(attackerID, out var value))
		{
			return new HashSet<int>();
		}
		return value;
	}

	public static List<(int, float)> GetOrderedDamageEntity()
	{
		Singleton<DPSRecordManager>.p_instance.m_orderedDamageRecord.Clear();
		foreach (KeyValuePair<int, float> item in Singleton<DPSRecordManager>.p_instance.m_TempDamageSumMap)
		{
			Singleton<DPSRecordManager>.p_instance.m_orderedDamageRecord.Add((item.Key, item.Value));
		}
		Singleton<DPSRecordManager>.p_instance.m_orderedDamageRecord.Sort(((int, float) x, (int, float) y) => y.Item2.CompareTo(x.Item2));
		return Singleton<DPSRecordManager>.p_instance.m_orderedDamageRecord;
	}

	public static int TempRecord()
	{
		EditorDpsRecordData value = new EditorDpsRecordData
		{
			dpsRecords = new Dictionary<int, List<DpsRecordContext>>(),
			totalTime = Singleton<DPSRecordManager>.p_instance.lastRecordTime - Singleton<DPSRecordManager>.p_instance.startRecordTime,
			heroList = new List<float>(),
			petList = new List<float>()
		};
		List<int> list = new List<int>();
		List<EntityHandle> allHeroes = EntityManager.GetAllHeroes();
		List<EntityHandle> allPets = EntityManager.GetAllPets();
		foreach (EntityHandle item in allHeroes)
		{
			HeroEntity entity = item.GetEntity<HeroEntity>();
			float num = CalDmg(Singleton<DPSRecordManager>.p_instance.m_dpsRecord, entity.data.entityId, float.MaxValue);
			value.heroList.Add(entity.data.heroConfig.id);
			value.heroList.Add(entity.data.entityId);
			value.heroList.Add(num);
			value.totalDmg += num;
			list.Add(item.entity.data.entityId);
		}
		foreach (EntityHandle item2 in allPets)
		{
			if (item2.entity.data.campType == ECampType.Player)
			{
				PetEntity entity2 = item2.GetEntity<PetEntity>();
				float num2 = CalDmg(Singleton<DPSRecordManager>.p_instance.m_dpsRecord, entity2.data.entityId, float.MaxValue);
				value.petList.Add(entity2.data.config.id);
				value.petList.Add(entity2.data.entityId);
				value.petList.Add(num2);
				value.totalDmg += num2;
				list.Add(item2.entity.data.entityId);
			}
		}
		foreach (KeyValuePair<int, List<DpsRecordContext>> item3 in Singleton<DPSRecordManager>.p_instance.m_dpsRecordNew)
		{
			value.dpsRecords.Add(item3.Key, item3.Value);
		}
		float num3 = 0f;
		for (int i = 0; i < list.Count; i++)
		{
			num3 += CalAvgDmg(list.get_Item(i));
		}
		value.avgDmg = num3;
		Singleton<DPSRecordManager>.p_instance.m_elementRecordByTime.Add(Singleton<DPSRecordManager>.p_instance.fightRecordTime, value);
		int result = Singleton<DPSRecordManager>.p_instance.fightRecordTime;
		Singleton<DPSRecordManager>.p_instance.fightRecordTime = (int)TimeUtility.Now;
		ClearRecord();
		return result;
	}

	public static void OutputRecord(int timeStamp)
	{
		if (Singleton<DPSRecordManager>.p_instance.m_elementRecordByTime.TryGetValue(timeStamp, out var value))
		{
			StringBuilder stringBuilder = new StringBuilder();
			BuildRecord(value, stringBuilder);
			FileUtility.WriteTextFile(Path.GetFullPath(Path.Combine(Application.dataPath, string.Format("../../Config/battle/ElementDpsRecord{0}.txt", TimeUtility.GetTimeStringWithFormat(timeStamp, "yyyy-MM-dd_HH-mm-ss")))), stringBuilder.ToString());
		}
	}

	public static void BuildRecord(EditorDpsRecordData record, StringBuilder strb)
	{
		strb.AppendLine($"战斗时长:{record.totalTime}");
		strb.AppendLine($"总输出量:{record.totalDmg}");
		strb.AppendLine($"平均输出:{record.avgDmg}");
		for (int i = 0; i < record.heroList.Count; i += 3)
		{
			strb.AppendLine($"角色{record.heroList.get_Item(i)} 实体ID{record.heroList.get_Item(i + 1)} 输出量:{record.heroList.get_Item(i + 2)}");
		}
		for (int j = 0; j < record.petList.Count; j += 3)
		{
			strb.AppendLine($"宠物{record.petList.get_Item(j)} 实体ID{record.petList.get_Item(j + 1)} 输出量:{record.petList.get_Item(j + 2)}");
		}
	}
}
