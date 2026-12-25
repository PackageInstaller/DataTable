using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Misc;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;
using BlackJack.ToolUtil;
using Google.Protobuf;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Battle;

public sealed class BattleLocalManager
{
	public static readonly BattleLocalManager Instance = new BattleLocalManager();

	public bool needSkipPerform;

	public bool canStopReplaying;

	private string m_userId;

	private string m_saveCompletePathFormat;

	private string m_saveRunningPathFormat;

	private string m_savePathStartFormat;

	private string m_saveFolderPathFormat;

	private bool m_isReplaying;

	private string m_dateTimeFormat = "yyyyMMddHHmmss";

	public bool IsReplaying
	{
		get
		{
			return m_isReplaying;
		}
		set
		{
			m_isReplaying = value;
		}
	}

	private BattleLocalManager()
	{
	}

	public void SetSaveFolderPathFormat(string p1)
	{
		m_saveFolderPathFormat = p1;
		m_saveCompletePathFormat = p1 + "Battle_{0}_{1}.bin";
		m_saveRunningPathFormat = p1 + "Battle_{0}.bin";
		m_savePathStartFormat = p1 + "Battle_{0}";
	}

	public void UpdateUserId()
	{
		m_userId = ((PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer as GamePlayer)._0024qkD();
	}

	public bool Save2Local(BattleLocal p1, bool p2 = true)
	{
		string p3 = (p2 ? GetRunningSavePath() : GetCompleteSavePath(p1.m_saveDateTime));
		return Save2Local(p1, p3);
	}

	public bool Save2Local(BattleLocal p1, string p2)
	{
		if (string.IsNullOrEmpty(p2))
		{
			return false;
		}
		ProBattleLocal message = PBTransformer._0024IWb(p1);
		return FileUtility.WriteBytes(p2, message.ToByteArray());
	}

	public bool TrySaveDiagnosticBattle(BattleBase p1, string p2, out string p3, out string p4)
	{
		p3 = string.Empty;
		p4 = string.Empty;
		if (p1 == null)
		{
			p4 = "当前没有可保存的战斗";
			return false;
		}
		if (string.IsNullOrEmpty(m_saveFolderPathFormat))
		{
			p4 = "本地战报保存目录尚未初始化";
			return false;
		}
		try
		{
			BattleRecord battleRecord = p1._0024HWA();
			if (battleRecord == null)
			{
				p4 = "当前战斗记录尚未初始化";
				return false;
			}
			BattleType battleType = battleRecord.m_battleType;
			if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle == p1)
			{
				BattleReplayContext replayContext = Singleton<BattleManager>.Instance.replayContext;
				if (replayContext != null && replayContext.isReplayReport && replayContext.battleRecord != null)
				{
					battleRecord = replayContext.battleRecord;
					battleType = replayContext.battleType;
				}
			}
			if (string.IsNullOrWhiteSpace(p2))
			{
				p2 = string.Format("Battle_{0}_{1}({2})_{3}_Timeout", m_userId, battleRecord.m_battleSceneId, battleRecord.m_randomSeed, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff"));
			}
			p2 = p2.Trim();
			if (p2.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || p2.Contains("/") || p2.Contains("\\") || p2 == "." || p2 == "..")
			{
				p4 = "请指定合法文件名，不要包含目录或路径";
				return false;
			}
			if (!p2.EndsWith(".bin", StringComparison.OrdinalIgnoreCase))
			{
				p2 += ".bin";
			}
			if (string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(p2)))
			{
				p4 = "保存文件名不能为空";
				return false;
			}
			p3 = Path.Combine(m_saveFolderPathFormat, p2);
			string runningSavePath = GetRunningSavePath();
			if (!string.IsNullOrEmpty(runningSavePath) && string.Equals(Path.GetFullPath(p3), Path.GetFullPath(runningSavePath), StringComparison.OrdinalIgnoreCase))
			{
				p4 = "诊断战报不能覆盖当前账号的续战文件";
				return false;
			}
			BattleLocal battleLocal = BattleLocal._0024jEb(battleType, battleRecord);
			if (p1 is Battle4PVEArena battle4PVEArena)
			{
				battleLocal.m_arenaLocalParams = new BattlePVE4ArenaLocalParams();
				battleLocal.m_arenaLocalParams.m_arenaBattleId = battle4PVEArena._0024aZA();
				battleLocal.m_arenaLocalParams.m_isAutoBattle = battle4PVEArena._0024kDd();
			}
			if (!Save2Local(battleLocal, p3))
			{
				p4 = "写入战报文件失败";
				return false;
			}
			BattleLogManager.Instance.FlushLogToStream();
			Debug.Log($"[BattleDiagnosticSave] path={p3}, randomSeed={battleRecord.m_randomSeed}, fightStep={p1._0024Jad()}, commandCount={battleRecord._0024gfb()}");
			return true;
		}
		catch (Exception ex)
		{
			p4 = ex.ToString();
			return false;
		}
	}

	public void Save2Local(bool p1 = true)
	{
		if (BattleStaticVar.isReviewBattle())
		{
			return;
		}
		BattleLocal battleLocal = null;
		if (!Singleton<BattleManager>.HasInstance)
		{
			if (!p1 && NeedReconnectBattle())
			{
				battleLocal = LoadFromLocal();
			}
		}
		else
		{
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			if (mainBattle == null)
			{
				return;
			}
			BattleType battleType = BattleStaticVar.battleType;
			BattleRecord p2 = mainBattle._0024HWA();
			BattleReplayContext replayContext = Singleton<BattleManager>.Instance.replayContext;
			if (replayContext != null && replayContext.isReplayReport && replayContext.battleRecord != null)
			{
				battleType = replayContext.battleType;
				p2 = replayContext.battleRecord;
			}
			battleLocal = BattleLocal._0024jEb(battleType, p2);
			if (mainBattle is Battle4PVEArena)
			{
				Battle4PVEArena battle4PVEArena = mainBattle as Battle4PVEArena;
				battleLocal.m_arenaLocalParams = new BattlePVE4ArenaLocalParams();
				battleLocal.m_arenaLocalParams.m_arenaBattleId = battle4PVEArena._0024aZA();
				battleLocal.m_arenaLocalParams.m_isAutoBattle = battle4PVEArena._0024kDd();
			}
		}
		if (battleLocal != null)
		{
			Save2Local(battleLocal, p1);
		}
	}

	public bool NeedReconnectBattle()
	{
		string runningSavePath = GetRunningSavePath();
		if (string.IsNullOrEmpty(runningSavePath) || !FileUtility.IsFileExist(runningSavePath))
		{
			return false;
		}
		BattleLocal battleLocal = LoadFromLocal();
		if (battleLocal == null)
		{
			Debug.LogError("[BattleLocalManager] localInfo is null");
			return false;
		}
		if (battleLocal.m_battleRecord == null)
		{
			Debug.LogError("[BattleLocalManager] battleRecord is null");
			return false;
		}
		if (battleLocal.m_battleRecord.m_version != ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value)
		{
			Debug.LogError("[BattleLocalManager]wrong version");
			return false;
		}
		return true;
	}

	public BattleLocal LoadFromLocal()
	{
		return LoadLocalByPath(GetRunningSavePath());
	}

	public BattleLocal LoadFromLocal(string p1)
	{
		return LoadLocalByPath(m_saveFolderPathFormat + p1);
	}

	private BattleLocal LoadLocalByPath(string p1)
	{
		DebugUtility._0024VDb("[BattleLocalManager] BattleLocalData load start " + p1);
		if (string.IsNullOrEmpty(p1))
		{
			return null;
		}
		try
		{
			if (p1.EndsWith(".bin"))
			{
				return PBTransformer._0024iWb(ProtobufGoogleHelper.DeserializeObject<ProBattleLocal>(FileUtility.ReadBytes(p1)));
			}
			if (p1.EndsWith(".json"))
			{
				BattleRecord battleRecord = DeserializeBattleRecordJson(FileUtility.ReadText(p1), out var p2);
				return new BattleLocal
				{
					m_battleRecord = battleRecord,
					m_battleType = ((!p2 || battleRecord == null) ? BattleType.BattleType_WayPointEvent : battleRecord.m_battleType)
				};
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024VDb("[BattleLocalManager] BattleLocalData load fail " + ex);
		}
		return null;
	}

	private static BattleRecord DeserializeBattleRecordJson(string p1, out bool p2)
	{
		string text = NormalizeBattleRecordJson(p1);
		JObject jObject = JObject.Parse(text);
		p2 = jObject.get_Item("Cmds") != null && jObject.get_Item("Formations") != null;
		if (!p2)
		{
			return JsonConvert.DeserializeObject<BattleRecord>(text);
		}
		DebugUtility._0024VDb("[BattleLocalManager] load DBCollectionBattleRecord json");
		return ConvertDBBattleRecord(jObject);
	}

	private static string NormalizeBattleRecordJson(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return p1;
		}
		if (!p1.TrimStart().StartsWith("{"))
		{
			Match match = Regex.Match(p1, "(?m)^[ \\t]*\\{[ \\t\\r\\n]*\"_id\"[ \\t]*:");
			if (match.Success)
			{
				int num = p1.IndexOf('{', match.Index);
				if (num >= 0)
				{
					p1 = p1.Substring(num);
				}
			}
		}
		return Regex.Replace(p1, "NumberLong\\(\\s*\"?(-?\\d+)\"?\\s*\\)", "$1");
	}

	private static BattleRecord ConvertDBBattleRecord(JObject p1)
	{
		BattleRecord battleRecord = new BattleRecord
		{
			m_sign = GetDBValue(p1, "Sign", 0),
			m_battleType = (BattleType)GetDBValue(p1, "BattleType", 0),
			m_version = GetDBValue(p1, "Version", 0),
			m_randomSeed = GetDBValue(p1, "Seed", 0),
			m_battleSceneId = GetDBValue(p1, "SceneId", 0),
			m_isAllAlive = GetDBValue(p1, "IsAllAlive", p3: false),
			m_isGiveUp = GetDBValue(p1, "IsGiveUp", p3: false),
			m_battleState = GetDBValue(p1, "BattleState", 0),
			m_star = GetDBValue(p1, "Star", 0)
		};
		JToken jToken = p1.get_Item("WinTeam");
		if (jToken != null && jToken.Type != JTokenType.Null)
		{
			battleRecord.m_winTeam = (BattleTeamType)jToken.ToObject<int>();
		}
		AddDBFightCmds(battleRecord, p1.get_Item("Cmds") as JArray);
		AddDBFormations(battleRecord, p1.get_Item("Formations") as JArray);
		AddDBIntValues(battleRecord.m_attackCampBattleAssist, p1.get_Item("AttackBattleAssist") as JArray);
		AddDBIntValues(battleRecord.m_defendCampBattleAssist, p1.get_Item("DefendBattleAssist") as JArray);
		AddDBParticularBufInfos(battleRecord.m_attackCampParticularBufInfos, p1.get_Item("AttackParticularBufInfos") as JArray);
		AddDBParticularBufInfos(battleRecord.m_defendCampParticularBufInfos, p1.get_Item("DefendParticularBufInfos") as JArray);
		AddDBPlayerEnvironmentInfos(battleRecord.m_playerEnvironmentInfos, p1.get_Item("PlayerEnvironmentInfos") as JArray);
		AddDBIntValues(battleRecord.m_eventTriggerIds, p1.get_Item("EventTriggerIds") as JArray);
		AddDBIntValues(battleRecord.m_achievements, p1.get_Item("CompleteAchievements") as JArray);
		AddDBIntValues(battleRecord.m_treasureBoxIds, p1.get_Item("GainedTreasureBoxIds") as JArray);
		AddDBIntValues(battleRecord.m_attackerKillEnemyList, p1.get_Item("AttackerKilledEnemys") as JArray);
		battleRecord.m_controlTypes.Clear();
		if (p1.get_Item("ControlTypes") is JArray jArray)
		{
			foreach (JToken item in jArray)
			{
				battleRecord.m_controlTypes.Add((BattleControlType)item.ToObject<int>());
			}
		}
		battleRecord.m_actorId2HpRemainPercent = ConvertDBIntDictionary<int>(p1.get_Item("ActorId2HpRemainPercent"));
		battleRecord.m_charId2HpRemainPercent = ConvertDBIntDictionary<int>(p1.get_Item("CharId2HpRemainPercent"));
		battleRecord.m_actorId2HpRemainValue = ConvertDBIntDictionary<int>(p1.get_Item("ActorId2HpRemainValue"));
		battleRecord.m_charId2HpRemainValue = ConvertDBIntDictionary<int>(p1.get_Item("CharId2HpRemainValue"));
		JToken jToken2 = p1.get_Item("ExtraInfo");
		if (jToken2 != null && jToken2.Type != JTokenType.Null)
		{
			DebugUtility._0024wDb("[BattleLocalManager] DBCollectionBattleRecord ExtraInfo is not supported");
		}
		return battleRecord;
	}

	private static void AddDBFightCmds(BattleRecord p1, JArray p2)
	{
		if (p2 == null)
		{
			return;
		}
		foreach (JObject item in p2)
		{
			FightCmd fightCmd = new FightCmd
			{
				m_actorId = GetDBValue(item, "ActorId", 0),
				m_moveTo = ConvertDBGrid(item.get_Item("MoveTo") as JObject),
				m_cmdType = (FightCmdType)GetDBValue(item, "CmdType", 0),
				m_param1 = GetDBValue(item, "Param1", 0),
				m_param2 = GetDBValue(item, "Param2", 0),
				m_param3 = GetDBValue(item, "Param3", 0),
				m_param4 = GetDBValue(item, "Param4", 0),
				m_strParam = GetDBValue<string>(item, "StrParam")
			};
			AddDBIntValues(fightCmd.m_paramList, item.get_Item("ParamList") as JArray);
			if (item.get_Item("ExtraInfo") is JObject p3)
			{
				fightCmd.m_extraInfo.m_curTurn = GetDBValue(p3, "CurTurm", 0);
				fightCmd.m_extraInfo.m_battleTeamType = (BattleTeamType)GetDBValue(p3, "TeamType", 0);
				fightCmd.m_extraInfo.m_isForce = GetDBValue(p3, "IsForce", p3: false);
			}
			p1._0024Efb(fightCmd);
		}
	}

	private static void AddDBFormations(BattleRecord p1, JArray p2)
	{
		if (p2 == null)
		{
			return;
		}
		foreach (JObject item in p2)
		{
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = new PlayerTeamBattleFormationInfo
			{
				m_playerCtxKey = GetDBValue<string>(item, "CtxKey"),
				m_battleCamp = (BattleCamp)GetDBValue(item, "BattleCamp", 0),
				m_controllerId = (ControllerId)GetDBValue(item, "ControllerId", 0),
				IsRealPlayer = GetDBValue(item, "IsRealPlayer", p3: true),
				m_initBattleAssist = GetDBValue(item, "InitBattleAssist", 0),
				m_fabaoCarryId = GetDBValue(item, "FabaoCarryId", 0),
				m_fabaoRuleId = GetDBValue(item, "FabaoRuleId", 0),
				m_fabaoAttachEnergyId = GetDBValue(item, "FabaoAttachEnergyId", 0)
			};
			if (item.get_Item("PlayerInfo") is JObject jObject2)
			{
				playerTeamBattleFormationInfo.m_playerInfo = jObject2.ToObject<FormationPlayerInfo>();
			}
			if (item.get_Item("Members") is JArray jArray)
			{
				foreach (JObject item2 in jArray)
				{
					playerTeamBattleFormationInfo.m_members.Add(ConvertDBFormationMember(item2));
				}
			}
			if (item.get_Item("ReInforceItems") is JArray jArray2)
			{
				foreach (JObject item3 in jArray2)
				{
					playerTeamBattleFormationInfo.m_reforceItems.Add(new PlayerTeamBattleFormationInfo.ReInforceItem
					{
						m_charId = GetDBValue(item3, "CharId", 0),
						m_skillId = GetDBValue(item3, "SkillId", 0),
						m_skinId = GetDBValue(item3, "SkinId", 0),
						m_star = GetDBValue(item3, "Star", 0)
					});
				}
			}
			playerTeamBattleFormationInfo.m_fabaoCustomized = ConvertDBIntDictionary<int>(item.get_Item("FabaoCustomized"));
			p1.m_playerFormationList.Add(playerTeamBattleFormationInfo);
		}
	}

	private static PlayerTeamBattleFormationInfo.Item ConvertDBFormationMember(JObject p1)
	{
		PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item
		{
			m_actorId = GetDBValue(p1, "ActorId", 0),
			m_actionValue = GetDBValue(p1, "ActionValue", 0),
			m_aiTacticId = GetDBValue(p1, "AiTacticId", 0),
			m_charIntanceInfo = ConvertDBCharInstanceInfo(p1.get_Item("CharInsInfo") as JObject)
		};
		if (GetDBValue(p1, "IsLocation", p3: false))
		{
			item.m_location = ConvertDBGrid(p1.get_Item("Location") as JObject);
		}
		return item;
	}

	private static CharInstanceInfo ConvertDBCharInstanceInfo(JObject p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = new CharInstanceInfo
		{
			m_charId = GetDBValue(p1, "CharId", 0),
			m_level = GetDBValue(p1, "Level", 0),
			m_star = GetDBValue(p1, "StarLevel", 0),
			m_hpPercent = GetDBValue(p1, "HP", 0),
			m_hpValue = GetDBValue(p1, "HPValue", 0),
			m_btName = GetDBValue<string>(p1, "BtName"),
			m_battlePower = GetDBValue(p1, "BattlePower", 0),
			m_currentKillEffectId = GetDBValue(p1, "CurrentKillEffectId", 0),
			m_currentSkin = GetDBValue(p1, "CurrentSkin", 0),
			m_currentSkillEffectId = GetDBValue(p1, "CurrentSkillEffectId", 0),
			m_selectBigStarStepId = GetDBValue(p1, "SelectBigStarStepId", 0),
			SourceFrom = (CharInstanceSourceFrom)GetDBValue(p1, "SourceFrom", 0),
			PVPBloodTitleId = GetDBValue(p1, "PVPBloodTitleId", 0)
		};
		AddDBIntValues(charInstanceInfo.m_selectedSkillIds, p1.get_Item("SAS") as JArray);
		AddDBIntValues(charInstanceInfo.m_selectedPassiveSkillIds, p1.get_Item("SPS") as JArray);
		JArray p2 = (p1.get_Item("ReInforceIds") as JArray) ?? (p1.get_Item("ReinforceIds") as JArray);
		AddDBIntValues(charInstanceInfo.m_reinforceIds, p2);
		AddDBEquipInfos(charInstanceInfo, p1.get_Item("Equip") as JArray);
		charInstanceInfo.m_weapon = ConvertDBWeaponInfo(p1.get_Item("Weapon") as JObject, charInstanceInfo.m_charId);
		charInstanceInfo.m_innerPowerInfo = ConvertDBInnerPowerInfo(p1.get_Item("InnerPower") as JObject);
		AddDBObjectValues(charInstanceInfo.m_stargazingInfos, p1.get_Item("StargazingStepInfos") as JArray);
		AddDBObjectValues(charInstanceInfo.m_bigStarStepInfos, p1.get_Item("BigStarStepInfos") as JArray);
		AddDBObjectValues(charInstanceInfo.m_fettersInfos, p1.get_Item("FetterInfo") as JArray);
		charInstanceInfo.m_starCrystalInfo = ConvertDBStarCrystalInfo(p1.get_Item("StarCrystalInfo") as JObject);
		charInstanceInfo.m_divineWeaponUnitInfo = ConvertDBDivineWeaponInfo(p1.get_Item("UnitInfos") as JArray);
		charInstanceInfo.GodDemonInfo = ConvertDBGodDemonInfo(p1.get_Item("GodDemonInfo") as JObject);
		return charInstanceInfo;
	}

	private static void AddDBEquipInfos(CharInstanceInfo p1, JArray p2)
	{
		if (p2 == null)
		{
			return;
		}
		foreach (JObject item in p2)
		{
			p1.m_equips.Add(new CharacterEquipInstanceInfo
			{
				m_charId = GetDBValue(item, "CharId", 0),
				m_equipType = (CharacterEquipType)GetDBValue(item, "EquipType", 0),
				m_section = GetDBValue(item, "Section", 0),
				m_scrollInfo = ConvertDBInstanceBagItem(item.get_Item("ScrollInfo") as JObject)
			});
		}
	}

	private static WeaponInstanceInfo ConvertDBWeaponInfo(JObject p1, int p2)
	{
		if (p1 == null)
		{
			return null;
		}
		WeaponInstanceInfo weaponInstanceInfo = new WeaponInstanceInfo
		{
			CharId = p2,
			WeaponId = GetDBValue(p1, "Id", 0),
			EnhanceLevel = GetDBValue(p1, "EnhanceLevel", 0),
			Grade = GetDBValue(p1, "Grade", 0)
		};
		if (p1.get_Item("SoulInfo") is JArray jArray)
		{
			int num = Math.Min(weaponInstanceInfo.SoulItemInfos.Length, jArray.Count);
			for (int i = 0; i < num; i++)
			{
				weaponInstanceInfo.SoulItemInfos[i] = ConvertDBSoulInfo(jArray.get_Item(i) as JObject);
			}
		}
		if (p1.get_Item("OutSideEnhanceInfo") is JObject jObject)
		{
			weaponInstanceInfo.OutSideEnhance = new WeaponOutSideEnhanceInstanceInfo
			{
				Source = (GameFunctionType)GetDBValue(jObject, "Source", 0),
				SourceExtInfo = ConvertDBIntDictionary<int>(jObject.get_Item("SourceExtInfo"))
			};
			AddDBIntValues(weaponInstanceInfo.OutSideEnhance.BufIds, jObject.get_Item("BufIds") as JArray);
		}
		return weaponInstanceInfo;
	}

	private static SoulItemInfo ConvertDBSoulInfo(JObject p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SoulItemInfo soulItemInfo = new SoulItemInfo
		{
			m_type = (ItemType)GetDBValue(p1, "ItemType", 0),
			m_itemId = GetDBValue(p1, "ID", 0),
			m_count = GetDBValue(p1, "Count", 0),
			InstanceId = GetDBValue(p1, "InstanceId", 0L),
			IsLocked = GetDBValue(p1, "IsLocked", p3: false),
			Level = GetDBValue(p1, "Level", 0),
			Exp = GetDBValue(p1, "Exp", 0),
			PreDiscard = GetDBValue(p1, "PreDiscard", p3: false),
			Label = GetDBValue(p1, "Label", 0),
			m_redefineLockPropertyId = GetDBValue(p1, "LockPropertyId", -1)
		};
		if (p1.get_Item("AdvanceProperties") is JArray jArray)
		{
			foreach (JObject item in jArray)
			{
				soulItemInfo.AdvanceProperties.Add(new CommonPropertyInfo
				{
					Id = (PropertiesId)GetDBValue(item, "_id", 0),
					Value = GetDBValue(item, "Value", 0)
				});
			}
		}
		return soulItemInfo;
	}

	private static InstanceBagItem ConvertDBInstanceBagItem(JObject p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new InstanceBagItem
		{
			m_type = (ItemType)GetDBValue(p1, "ItemType", 0),
			m_itemId = GetDBValue(p1, "ID", 0),
			m_count = GetDBValue(p1, "Count", 0),
			InstanceId = GetDBValue(p1, "InstanceId", 0L),
			IsLocked = GetDBValue(p1, "IsLocked", p3: false)
		};
	}

	private static CharInstanceInnerPowerInfo ConvertDBInnerPowerInfo(JObject p1)
	{
		CharInstanceInnerPowerInfo charInstanceInnerPowerInfo = new CharInstanceInnerPowerInfo();
		if (p1 == null)
		{
			return charInstanceInnerPowerInfo;
		}
		charInstanceInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Main, GetDBValue(p1, "Main", 0));
		charInstanceInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support1, GetDBValue(p1, "Support1", 0));
		charInstanceInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support2, GetDBValue(p1, "Support2", 0));
		if (p1.get_Item("InnerForceInfo") is JObject jObject)
		{
			CharInstanceInnerForceInfo charInstanceInnerForceInfo = new CharInstanceInnerForceInfo
			{
				Point = GetDBValue(jObject, "Point", 0)
			};
			foreach (KeyValuePair<int, JToken> dBIntDictionaryEntry in GetDBIntDictionaryEntries(jObject.get_Item("TotalProperties")))
			{
				charInstanceInnerForceInfo.TotalProperties.set_Item((PropertiesId)dBIntDictionaryEntry.Key, dBIntDictionaryEntry.Value.ToObject<int>());
			}
			AddDBIntValues(charInstanceInnerForceInfo.ActiveArcaneSkillIds, jObject.get_Item("ActiveSkills") as JArray);
			AddDBIntValues(charInstanceInnerForceInfo.PassiveArcaneSkillIds, jObject.get_Item("PassiveSkills") as JArray);
			charInstanceInnerPowerInfo.InnerForceInfo = charInstanceInnerForceInfo;
		}
		return charInstanceInnerPowerInfo;
	}

	private static CharInstanceStarCrystalInfo ConvertDBStarCrystalInfo(JObject p1)
	{
		CharInstanceStarCrystalInfo charInstanceStarCrystalInfo = new CharInstanceStarCrystalInfo();
		if (p1 != null)
		{
			charInstanceStarCrystalInfo.StarCrystalSlot = ConvertDBIntDictionary<int>(p1.get_Item("StarCrystalSlot"));
		}
		return charInstanceStarCrystalInfo;
	}

	private static CharInstanceDivineWeaponInfo ConvertDBDivineWeaponInfo(JArray p1)
	{
		CharInstanceDivineWeaponInfo charInstanceDivineWeaponInfo = new CharInstanceDivineWeaponInfo();
		if (p1 == null)
		{
			return charInstanceDivineWeaponInfo;
		}
		foreach (JObject item in p1)
		{
			charInstanceDivineWeaponInfo.UnitInfos.Add(new CharacterDivineWeaponEnhanceUnitInfo(GetDBValue(item, "UnitId", 0), GetDBValue(item, "Level", 0)));
		}
		return charInstanceDivineWeaponInfo;
	}

	private static CharInstanceGodDemonRefInfo ConvertDBGodDemonInfo(JObject p1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = new CharInstanceGodDemonRefInfo();
		if (p1 == null)
		{
			return charInstanceGodDemonRefInfo;
		}
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary = ConvertDBGodDemonLinks(p1.get_Item("GodDemonAttackLinks"));
		if (dictionary.Count > 0)
		{
			charInstanceGodDemonRefInfo.GodDemonAttackLinks = dictionary;
		}
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary2 = ConvertDBGodDemonLinks(p1.get_Item("GodDemonDefendLinks"));
		if (dictionary2.Count > 0)
		{
			charInstanceGodDemonRefInfo.GodDemonDefendLinks = dictionary2;
		}
		return charInstanceGodDemonRefInfo;
	}

	private static Dictionary<int, CharInstanceGodDemonSlotInfo> ConvertDBGodDemonLinks(JToken p1)
	{
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
		foreach (KeyValuePair<int, JToken> dBIntDictionaryEntry in GetDBIntDictionaryEntries(p1))
		{
			if (dBIntDictionaryEntry.Value is JObject p2)
			{
				dictionary.set_Item(dBIntDictionaryEntry.Key, new CharInstanceGodDemonSlotInfo
				{
					SlotId = GetDBValue(p2, "SlotId", 0),
					JoinCharId = GetDBValue(p2, "JoinCharId", 0),
					SlotRatioId = GetDBValue(p2, "SlotRatioId", 0),
					DisplayOrder = GetDBValue(p2, "DisplayOrder", 0)
				});
			}
		}
		return dictionary;
	}

	private static void AddDBParticularBufInfos(List<ParticularBufInfo> p1, JArray p2)
	{
		if (p2 == null)
		{
			return;
		}
		foreach (JObject item in p2)
		{
			p1.Add(new ParticularBufInfo
			{
				CharId = GetDBValue(item, "CharId", 0),
				BufId = GetDBValue(item, "BufId", 0),
				BufSrcType = (BufSrcType)GetDBValue(item, "BufSrcType", 0)
			});
		}
	}

	private static void AddDBPlayerEnvironmentInfos(List<PlayerEnvironmentInfo> p1, JArray p2)
	{
		if (p2 == null)
		{
			return;
		}
		foreach (JObject item in p2)
		{
			PlayerEnvironmentInfo playerEnvironmentInfo = new PlayerEnvironmentInfo
			{
				UserId = GetDBValue<string>(item, "UserId")
			};
			if (item.get_Item("EnvBuffs") is JArray jArray)
			{
				foreach (JObject item2 in jArray)
				{
					playerEnvironmentInfo.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
					{
						BuffId = GetDBValue(item2, "BuffId", 0),
						SrcType = (BufSrcType)GetDBValue(item2, "SrcType", 0)
					});
				}
			}
			AddDBIntValues(playerEnvironmentInfo.HXSkins, item.get_Item("HXSkins") as JArray);
			foreach (KeyValuePair<int, JToken> dBIntDictionaryEntry in GetDBIntDictionaryEntries(item.get_Item("ExtParams")))
			{
				playerEnvironmentInfo.ExtParams.set_Item((PlayerEnvExtType)dBIntDictionaryEntry.Key, dBIntDictionaryEntry.Value.ToObject<int>());
			}
			p1.Add(playerEnvironmentInfo);
		}
	}

	private static Grid2D ConvertDBGrid(JObject p1)
	{
		if (p1 != null)
		{
			return new Grid2D(GetDBValue(p1, "X", 0), GetDBValue(p1, "Y", 0));
		}
		return default;
	}

	private static void AddDBIntValues(List<int> p1, JArray p2)
	{
		if (p2 == null)
		{
			return;
		}
		foreach (JToken item in p2)
		{
			p1.Add(item.ToObject<int>());
		}
	}

	private static void AddDBObjectValues<T>(List<T> p1, JArray p2)
	{
		if (p2 == null)
		{
			return;
		}
		foreach (JToken item in p2)
		{
			p1.Add(item.ToObject<T>());
		}
	}

	private static Dictionary<int, TValue> ConvertDBIntDictionary<TValue>(JToken p1)
	{
		Dictionary<int, TValue> dictionary = new Dictionary<int, TValue>();
		foreach (KeyValuePair<int, JToken> dBIntDictionaryEntry in GetDBIntDictionaryEntries(p1))
		{
			dictionary.set_Item(dBIntDictionaryEntry.Key, dBIntDictionaryEntry.Value.ToObject<TValue>());
		}
		return dictionary;
	}

	private static List<KeyValuePair<int, JToken>> GetDBIntDictionaryEntries(JToken p1)
	{
		List<KeyValuePair<int, JToken>> list = new List<KeyValuePair<int, JToken>>();
		if (p1 is JArray jArray)
		{
			{
				foreach (JObject item in jArray)
				{
					JToken jToken = item.get_Item("v");
					if (jToken != null)
					{
						list.Add(new KeyValuePair<int, JToken>(GetDBValue(item, "k", 0), jToken));
					}
				}
				return list;
			}
		}
		if (p1 is JObject jObject2)
		{
			foreach (JProperty item2 in jObject2.Properties())
			{
				if (int.TryParse(item2.Name, out var result))
				{
					list.Add(new KeyValuePair<int, JToken>(result, item2.Value));
				}
			}
		}
		return list;
	}

	private static TValue GetDBValue<TValue>(JObject p1, string p2, TValue p3 = default(TValue))
	{
		if (p1 == null)
		{
			return p3;
		}
		JToken jToken = p1.get_Item(p2);
		if (jToken == null || jToken.Type == JTokenType.Null)
		{
			return p3;
		}
		return jToken.ToObject<TValue>();
	}

	public void DelFromLocal()
	{
		Debug.Log("[BattleLocalManager] DelFromLocal");
		Save2Local(p1: false);
		string runningSavePath = GetRunningSavePath();
		if (!string.IsNullOrEmpty(runningSavePath) && FileUtility.IsFileExist(runningSavePath))
		{
			FileUtility.DeleteFile(runningSavePath);
		}
		CleanOldBattleLocalFiles(100);
	}

	public List<FileSystemInfo> GetBattleLocalFiles()
	{
		string savePathStartStr = GetSavePathStartStr();
		string value = string.Empty;
		if (!string.IsNullOrEmpty(savePathStartStr))
		{
			int num = savePathStartStr.LastIndexOf("/");
			if (num < 0)
			{
				num = savePathStartStr.LastIndexOf("\\");
			}
			value = ((num >= 0) ? savePathStartStr.Substring(num + 1) : savePathStartStr);
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(m_saveFolderPathFormat);
		List<FileSystemInfo> list = new List<FileSystemInfo>();
		FileSystemInfo[] fileSystemInfos = directoryInfo.GetFileSystemInfos();
		foreach (FileSystemInfo fileSystemInfo in fileSystemInfos)
		{
			if (fileSystemInfo.Extension == ".bin" && fileSystemInfo.Name.StartsWith(value))
			{
				list.Add(fileSystemInfo);
			}
		}
		list.Sort((FileSystemInfo p1, FileSystemInfo p2) => p2.LastWriteTime.CompareTo(p1.LastWriteTime));
		return list;
	}

	public void CleanOldBattleLocalFiles(int p1)
	{
		List<FileSystemInfo> battleLocalFiles = GetBattleLocalFiles();
		int num = 10;
		DateTime dateTime = DateTime.Now.AddDays(-num);
		for (int i = 0; i < battleLocalFiles.Count; i++)
		{
			FileSystemInfo fileSystemInfo = battleLocalFiles.get_Item(i);
			if (i >= p1 || fileSystemInfo.LastWriteTime < dateTime)
			{
				fileSystemInfo.Delete();
			}
		}
	}

	public Dictionary<string, string> GetNearestFilePathList(int p1)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<FileSystemInfo> battleLocalFiles = GetBattleLocalFiles();
		int num = 0;
		foreach (FileSystemInfo item in battleLocalFiles)
		{
			if (num >= p1)
			{
				break;
			}
			if (!dictionary.ContainsKey(item.Name))
			{
				dictionary.Add(item.Name, item.FullName);
				num++;
			}
		}
		return dictionary;
	}

	public Dictionary<string, string> GetFilePathListByMinTime(DateTime p1)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (FileSystemInfo battleLocalFile in GetBattleLocalFiles())
		{
			if (!(battleLocalFile.LastWriteTime < p1) && !dictionary.ContainsKey(battleLocalFile.Name))
			{
				dictionary.Add(battleLocalFile.Name, battleLocalFile.FullName);
			}
		}
		return dictionary;
	}

	public void DelAllLocal()
	{
		Debug.Log("[BattleLocalManager] DelAllLocal");
		foreach (FileSystemInfo battleLocalFile in GetBattleLocalFiles())
		{
			BattleLocal battleLocal = LoadLocalByPath(battleLocalFile.FullName);
			if (battleLocal != null && battleLocalFile.Name.Split('_').Length < 6)
			{
				string p = battleLocalFile.FullName.Replace(".bin", $"_{battleLocal.m_saveDateTime.ToString(m_dateTimeFormat)}.bin");
				Save2Local(battleLocal, p);
				battleLocalFile.Delete();
			}
		}
	}

	public string GetRunningSavePath()
	{
		if (string.IsNullOrEmpty(m_userId))
		{
			return string.Empty;
		}
		return string.Format(m_saveRunningPathFormat, m_userId);
	}

	public string GetCompleteSavePath(DateTime p1)
	{
		if (string.IsNullOrEmpty(m_userId))
		{
			return string.Empty;
		}
		string blBinSamePart = BattleLogManager.Instance.GetBlBinSamePart();
		return string.Format(m_saveCompletePathFormat, blBinSamePart, p1.ToString("HHmmss"));
	}

	public string GetSavePathStartStr()
	{
		return string.Format(m_savePathStartFormat, m_userId);
	}
}
