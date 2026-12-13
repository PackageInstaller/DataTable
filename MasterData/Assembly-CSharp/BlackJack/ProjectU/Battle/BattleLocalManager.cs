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

	public void SetSaveFolderPathFormat(string _1)
	{
		m_saveFolderPathFormat = _1;
		m_saveCompletePathFormat = _1 + "Battle_{0}_{1}.bin";
		m_saveRunningPathFormat = _1 + "Battle_{0}.bin";
		m_savePathStartFormat = _1 + "Battle_{0}";
	}

	public void UpdateUserId()
	{
		m_userId = ((PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer as GamePlayer)._0024ojD();
	}

	public bool Save2Local(BattleLocal _1, bool _1 = true)
	{
		string text = (_1 ? GetRunningSavePath() : GetCompleteSavePath(_1.m_saveDateTime));
		return Save2Local(_1, text);
	}

	public bool Save2Local(BattleLocal _1, string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		ProBattleLocal message = PBTransformer._0024bwb(_1);
		return FileUtility.WriteBytes(_1, message.ToByteArray());
	}

	public bool TrySaveDiagnosticBattle(BattleBase _1, string _1, out string _1, out string _1)
	{
		_1 = string.Empty;
		_1 = string.Empty;
		if (_1 == null)
		{
			_1 = "当前没有可保存的战斗";
			return false;
		}
		if (string.IsNullOrEmpty(m_saveFolderPathFormat))
		{
			_1 = "本地战报保存目录尚未初始化";
			return false;
		}
		try
		{
			BattleRecord battleRecord = _1._0024NwA();
			if (battleRecord == null)
			{
				_1 = "当前战斗记录尚未初始化";
				return false;
			}
			BattleType battleType = battleRecord.m_battleType;
			if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle == _1)
			{
				BattleReplayContext replayContext = Singleton<BattleManager>.Instance.replayContext;
				if (replayContext != null && replayContext.isReplayReport && replayContext.battleRecord != null)
				{
					battleRecord = replayContext.battleRecord;
					battleType = replayContext.battleType;
				}
			}
			if (string.IsNullOrWhiteSpace(_1))
			{
				_1 = string.Format("Battle_{0}_{1}({2})_{3}_Timeout", m_userId, battleRecord.m_battleSceneId, battleRecord.m_randomSeed, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff"));
			}
			_1 = _1.Trim();
			if (_1.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || _1.Contains("/") || _1.Contains("\\") || _1 == "." || _1 == "..")
			{
				_1 = "请指定合法文件名，不要包含目录或路径";
				return false;
			}
			if (!_1.EndsWith(".bin", StringComparison.OrdinalIgnoreCase))
			{
				_1 += ".bin";
			}
			if (string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(_1)))
			{
				_1 = "保存文件名不能为空";
				return false;
			}
			_1 = Path.Combine(m_saveFolderPathFormat, _1);
			string runningSavePath = GetRunningSavePath();
			if (!string.IsNullOrEmpty(runningSavePath) && string.Equals(Path.GetFullPath(_1), Path.GetFullPath(runningSavePath), StringComparison.OrdinalIgnoreCase))
			{
				_1 = "诊断战报不能覆盖当前账号的续战文件";
				return false;
			}
			BattleLocal battleLocal = BattleLocal._0024Deb(battleType, battleRecord);
			if (_1 is Battle4PVEArena battle4PVEArena)
			{
				battleLocal.m_arenaLocalParams = new BattlePVE4ArenaLocalParams();
				battleLocal.m_arenaLocalParams.m_arenaBattleId = battle4PVEArena._0024VYA();
				battleLocal.m_arenaLocalParams.m_isAutoBattle = battle4PVEArena._0024iCd();
			}
			if (!Save2Local(battleLocal, _1))
			{
				_1 = "写入战报文件失败";
				return false;
			}
			BattleLogManager.Instance.FlushLogToStream();
			Debug.Log($"[BattleDiagnosticSave] path={_1}, randomSeed={battleRecord.m_randomSeed}, fightStep={_1._0024IzC()}, commandCount={battleRecord._0024aEb()}");
			return true;
		}
		catch (Exception ex)
		{
			_1 = ex.ToString();
			return false;
		}
	}

	public void Save2Local(bool _1 = true)
	{
		if (BattleStaticVar.isReviewBattle())
		{
			return;
		}
		BattleLocal battleLocal = null;
		if (!Singleton<BattleManager>.HasInstance)
		{
			if (!_1 && NeedReconnectBattle())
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
			BattleRecord battleRecord = mainBattle._0024NwA();
			BattleReplayContext replayContext = Singleton<BattleManager>.Instance.replayContext;
			if (replayContext != null && replayContext.isReplayReport && replayContext.battleRecord != null)
			{
				battleType = replayContext.battleType;
				battleRecord = replayContext.battleRecord;
			}
			battleLocal = BattleLocal._0024Deb(battleType, battleRecord);
			if (mainBattle is Battle4PVEArena)
			{
				Battle4PVEArena battle4PVEArena = mainBattle as Battle4PVEArena;
				battleLocal.m_arenaLocalParams = new BattlePVE4ArenaLocalParams();
				battleLocal.m_arenaLocalParams.m_arenaBattleId = battle4PVEArena._0024VYA();
				battleLocal.m_arenaLocalParams.m_isAutoBattle = battle4PVEArena._0024iCd();
			}
		}
		if (battleLocal != null)
		{
			Save2Local(battleLocal, _1);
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

	public BattleLocal LoadFromLocal(string _1)
	{
		return LoadLocalByPath(m_saveFolderPathFormat + _1);
	}

	private BattleLocal LoadLocalByPath(string _1)
	{
		DebugUtility._0024qdb("[BattleLocalManager] BattleLocalData load start " + _1);
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		try
		{
			if (_1.EndsWith(".bin"))
			{
				return PBTransformer._0024Awb(ProtobufGoogleHelper.DeserializeObject<ProBattleLocal>(FileUtility.ReadBytes(_1)));
			}
			if (_1.EndsWith(".json"))
			{
				BattleRecord battleRecord = DeserializeBattleRecordJson(FileUtility.ReadText(_1), out var _2);
				return new BattleLocal
				{
					m_battleRecord = battleRecord,
					m_battleType = ((!_2 || battleRecord == null) ? BattleType.BattleType_WayPointEvent : battleRecord.m_battleType)
				};
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024qdb("[BattleLocalManager] BattleLocalData load fail " + ex);
		}
		return null;
	}

	private static BattleRecord DeserializeBattleRecordJson(string _1, out bool _1)
	{
		string text = NormalizeBattleRecordJson(_1);
		JObject jObject = JObject.Parse(text);
		_1 = jObject.get_Item("Cmds") != null && jObject.get_Item("Formations") != null;
		if (!_1)
		{
			return JsonConvert.DeserializeObject<BattleRecord>(text);
		}
		DebugUtility._0024qdb("[BattleLocalManager] load DBCollectionBattleRecord json");
		return ConvertDBBattleRecord(jObject);
	}

	private static string NormalizeBattleRecordJson(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return _1;
		}
		if (!_1.TrimStart().StartsWith("{"))
		{
			Match match = Regex.Match(_1, "(?m)^[ \\t]*\\{[ \\t\\r\\n]*\"_id\"[ \\t]*:");
			if (match.Success)
			{
				int num = _1.IndexOf('{', match.Index);
				if (num >= 0)
				{
					_1 = _1.Substring(num);
				}
			}
		}
		return Regex.Replace(_1, "NumberLong\\(\\s*\"?(-?\\d+)\"?\\s*\\)", "$1");
	}

	private static BattleRecord ConvertDBBattleRecord(JObject _1)
	{
		BattleRecord battleRecord = new BattleRecord
		{
			m_sign = GetDBValue(_1, "Sign", 0),
			m_battleType = (BattleType)GetDBValue(_1, "BattleType", 0),
			m_version = GetDBValue(_1, "Version", 0),
			m_randomSeed = GetDBValue(_1, "Seed", 0),
			m_battleSceneId = GetDBValue(_1, "SceneId", 0),
			m_isAllAlive = GetDBValue(_1, "IsAllAlive", _1: false),
			m_isGiveUp = GetDBValue(_1, "IsGiveUp", _1: false),
			m_battleState = GetDBValue(_1, "BattleState", 0),
			m_star = GetDBValue(_1, "Star", 0)
		};
		JToken jToken = _1.get_Item("WinTeam");
		if (jToken != null && jToken.Type != JTokenType.Null)
		{
			battleRecord.m_winTeam = (BattleTeamType)jToken.ToObject<int>();
		}
		AddDBFightCmds(battleRecord, _1.get_Item("Cmds") as JArray);
		AddDBFormations(battleRecord, _1.get_Item("Formations") as JArray);
		AddDBIntValues(battleRecord.m_attackCampBattleAssist, _1.get_Item("AttackBattleAssist") as JArray);
		AddDBIntValues(battleRecord.m_defendCampBattleAssist, _1.get_Item("DefendBattleAssist") as JArray);
		AddDBParticularBufInfos(battleRecord.m_attackCampParticularBufInfos, _1.get_Item("AttackParticularBufInfos") as JArray);
		AddDBParticularBufInfos(battleRecord.m_defendCampParticularBufInfos, _1.get_Item("DefendParticularBufInfos") as JArray);
		AddDBPlayerEnvironmentInfos(battleRecord.m_playerEnvironmentInfos, _1.get_Item("PlayerEnvironmentInfos") as JArray);
		AddDBIntValues(battleRecord.m_eventTriggerIds, _1.get_Item("EventTriggerIds") as JArray);
		AddDBIntValues(battleRecord.m_achievements, _1.get_Item("CompleteAchievements") as JArray);
		AddDBIntValues(battleRecord.m_treasureBoxIds, _1.get_Item("GainedTreasureBoxIds") as JArray);
		AddDBIntValues(battleRecord.m_attackerKillEnemyList, _1.get_Item("AttackerKilledEnemys") as JArray);
		battleRecord.m_controlTypes.Clear();
		if (_1.get_Item("ControlTypes") is JArray jArray)
		{
			foreach (JToken item in jArray)
			{
				battleRecord.m_controlTypes.Add((BattleControlType)item.ToObject<int>());
			}
		}
		battleRecord.m_actorId2HpRemainPercent = ConvertDBIntDictionary<int>(_1.get_Item("ActorId2HpRemainPercent"));
		battleRecord.m_charId2HpRemainPercent = ConvertDBIntDictionary<int>(_1.get_Item("CharId2HpRemainPercent"));
		battleRecord.m_actorId2HpRemainValue = ConvertDBIntDictionary<int>(_1.get_Item("ActorId2HpRemainValue"));
		battleRecord.m_charId2HpRemainValue = ConvertDBIntDictionary<int>(_1.get_Item("CharId2HpRemainValue"));
		JToken jToken2 = _1.get_Item("ExtraInfo");
		if (jToken2 != null && jToken2.Type != JTokenType.Null)
		{
			DebugUtility._0024Qdb("[BattleLocalManager] DBCollectionBattleRecord ExtraInfo is not supported");
		}
		return battleRecord;
	}

	private static void AddDBFightCmds(BattleRecord _1, JArray _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (JObject item in _1)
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
			if (item.get_Item("ExtraInfo") is JObject jObject2)
			{
				fightCmd.m_extraInfo.m_curTurn = GetDBValue(jObject2, "CurTurm", 0);
				fightCmd.m_extraInfo.m_battleTeamType = (BattleTeamType)GetDBValue(jObject2, "TeamType", 0);
				fightCmd.m_extraInfo.m_isForce = GetDBValue(jObject2, "IsForce", _1: false);
			}
			_1._0024Yeb(fightCmd);
		}
	}

	private static void AddDBFormations(BattleRecord _1, JArray _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (JObject item in _1)
		{
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = new PlayerTeamBattleFormationInfo
			{
				m_playerCtxKey = GetDBValue<string>(item, "CtxKey"),
				m_battleCamp = (BattleCamp)GetDBValue(item, "BattleCamp", 0),
				m_controllerId = (ControllerId)GetDBValue(item, "ControllerId", 0),
				IsRealPlayer = GetDBValue(item, "IsRealPlayer", _1: true),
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
			_1.m_playerFormationList.Add(playerTeamBattleFormationInfo);
		}
	}

	private static PlayerTeamBattleFormationInfo.Item ConvertDBFormationMember(JObject _1)
	{
		PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item
		{
			m_actorId = GetDBValue(_1, "ActorId", 0),
			m_actionValue = GetDBValue(_1, "ActionValue", 0),
			m_aiTacticId = GetDBValue(_1, "AiTacticId", 0),
			m_charIntanceInfo = ConvertDBCharInstanceInfo(_1.get_Item("CharInsInfo") as JObject)
		};
		if (GetDBValue(_1, "IsLocation", _1: false))
		{
			item.m_location = ConvertDBGrid(_1.get_Item("Location") as JObject);
		}
		return item;
	}

	private static CharInstanceInfo ConvertDBCharInstanceInfo(JObject _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = new CharInstanceInfo
		{
			m_charId = GetDBValue(_1, "CharId", 0),
			m_level = GetDBValue(_1, "Level", 0),
			m_star = GetDBValue(_1, "StarLevel", 0),
			m_hpPercent = GetDBValue(_1, "HP", 0),
			m_hpValue = GetDBValue(_1, "HPValue", 0),
			m_btName = GetDBValue<string>(_1, "BtName"),
			m_battlePower = GetDBValue(_1, "BattlePower", 0),
			m_currentKillEffectId = GetDBValue(_1, "CurrentKillEffectId", 0),
			m_currentSkin = GetDBValue(_1, "CurrentSkin", 0),
			m_currentSkillEffectId = GetDBValue(_1, "CurrentSkillEffectId", 0),
			m_selectBigStarStepId = GetDBValue(_1, "SelectBigStarStepId", 0),
			SourceFrom = (CharInstanceSourceFrom)GetDBValue(_1, "SourceFrom", 0),
			PVPBloodTitleId = GetDBValue(_1, "PVPBloodTitleId", 0)
		};
		AddDBIntValues(charInstanceInfo.m_selectedSkillIds, _1.get_Item("SAS") as JArray);
		AddDBIntValues(charInstanceInfo.m_selectedPassiveSkillIds, _1.get_Item("SPS") as JArray);
		JArray jArray = (_1.get_Item("ReInforceIds") as JArray) ?? (_1.get_Item("ReinforceIds") as JArray);
		AddDBIntValues(charInstanceInfo.m_reinforceIds, jArray);
		AddDBEquipInfos(charInstanceInfo, _1.get_Item("Equip") as JArray);
		charInstanceInfo.m_weapon = ConvertDBWeaponInfo(_1.get_Item("Weapon") as JObject, charInstanceInfo.m_charId);
		charInstanceInfo.m_innerPowerInfo = ConvertDBInnerPowerInfo(_1.get_Item("InnerPower") as JObject);
		AddDBObjectValues(charInstanceInfo.m_stargazingInfos, _1.get_Item("StargazingStepInfos") as JArray);
		AddDBObjectValues(charInstanceInfo.m_bigStarStepInfos, _1.get_Item("BigStarStepInfos") as JArray);
		AddDBObjectValues(charInstanceInfo.m_fettersInfos, _1.get_Item("FetterInfo") as JArray);
		charInstanceInfo.m_starCrystalInfo = ConvertDBStarCrystalInfo(_1.get_Item("StarCrystalInfo") as JObject);
		charInstanceInfo.m_divineWeaponUnitInfo = ConvertDBDivineWeaponInfo(_1.get_Item("UnitInfos") as JArray);
		charInstanceInfo.GodDemonInfo = ConvertDBGodDemonInfo(_1.get_Item("GodDemonInfo") as JObject);
		return charInstanceInfo;
	}

	private static void AddDBEquipInfos(CharInstanceInfo _1, JArray _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (JObject item in _1)
		{
			_1.m_equips.Add(new CharacterEquipInstanceInfo
			{
				m_charId = GetDBValue(item, "CharId", 0),
				m_equipType = (CharacterEquipType)GetDBValue(item, "EquipType", 0),
				m_section = GetDBValue(item, "Section", 0),
				m_scrollInfo = ConvertDBInstanceBagItem(item.get_Item("ScrollInfo") as JObject)
			});
		}
	}

	private static WeaponInstanceInfo ConvertDBWeaponInfo(JObject _1, int _1)
	{
		if (_1 == null)
		{
			return null;
		}
		WeaponInstanceInfo weaponInstanceInfo = new WeaponInstanceInfo
		{
			CharId = _1,
			WeaponId = GetDBValue(_1, "Id", 0),
			EnhanceLevel = GetDBValue(_1, "EnhanceLevel", 0),
			Grade = GetDBValue(_1, "Grade", 0)
		};
		if (_1.get_Item("SoulInfo") is JArray jArray)
		{
			int num = Math.Min(weaponInstanceInfo.SoulItemInfos.Length, jArray.Count);
			for (int i = 0; i < num; i++)
			{
				weaponInstanceInfo.SoulItemInfos[i] = ConvertDBSoulInfo(jArray.get_Item(i) as JObject);
			}
		}
		if (_1.get_Item("OutSideEnhanceInfo") is JObject jObject)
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

	private static SoulItemInfo ConvertDBSoulInfo(JObject _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SoulItemInfo soulItemInfo = new SoulItemInfo
		{
			m_type = (ItemType)GetDBValue(_1, "ItemType", 0),
			m_itemId = GetDBValue(_1, "ID", 0),
			m_count = GetDBValue(_1, "Count", 0),
			InstanceId = GetDBValue(_1, "InstanceId", 0L),
			IsLocked = GetDBValue(_1, "IsLocked", _1: false),
			Level = GetDBValue(_1, "Level", 0),
			Exp = GetDBValue(_1, "Exp", 0),
			PreDiscard = GetDBValue(_1, "PreDiscard", _1: false),
			Label = GetDBValue(_1, "Label", 0),
			m_redefineLockPropertyId = GetDBValue(_1, "LockPropertyId", -1)
		};
		if (_1.get_Item("AdvanceProperties") is JArray jArray)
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

	private static InstanceBagItem ConvertDBInstanceBagItem(JObject _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new InstanceBagItem
		{
			m_type = (ItemType)GetDBValue(_1, "ItemType", 0),
			m_itemId = GetDBValue(_1, "ID", 0),
			m_count = GetDBValue(_1, "Count", 0),
			InstanceId = GetDBValue(_1, "InstanceId", 0L),
			IsLocked = GetDBValue(_1, "IsLocked", _1: false)
		};
	}

	private static CharInstanceInnerPowerInfo ConvertDBInnerPowerInfo(JObject _1)
	{
		CharInstanceInnerPowerInfo charInstanceInnerPowerInfo = new CharInstanceInnerPowerInfo();
		if (_1 == null)
		{
			return charInstanceInnerPowerInfo;
		}
		charInstanceInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Main, GetDBValue(_1, "Main", 0));
		charInstanceInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support1, GetDBValue(_1, "Support1", 0));
		charInstanceInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support2, GetDBValue(_1, "Support2", 0));
		if (_1.get_Item("InnerForceInfo") is JObject jObject)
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

	private static CharInstanceStarCrystalInfo ConvertDBStarCrystalInfo(JObject _1)
	{
		CharInstanceStarCrystalInfo charInstanceStarCrystalInfo = new CharInstanceStarCrystalInfo();
		if (_1 != null)
		{
			charInstanceStarCrystalInfo.StarCrystalSlot = ConvertDBIntDictionary<int>(_1.get_Item("StarCrystalSlot"));
		}
		return charInstanceStarCrystalInfo;
	}

	private static CharInstanceDivineWeaponInfo ConvertDBDivineWeaponInfo(JArray _1)
	{
		CharInstanceDivineWeaponInfo charInstanceDivineWeaponInfo = new CharInstanceDivineWeaponInfo();
		if (_1 == null)
		{
			return charInstanceDivineWeaponInfo;
		}
		foreach (JObject item in _1)
		{
			charInstanceDivineWeaponInfo.UnitInfos.Add(new CharacterDivineWeaponEnhanceUnitInfo(GetDBValue(item, "UnitId", 0), GetDBValue(item, "Level", 0)));
		}
		return charInstanceDivineWeaponInfo;
	}

	private static CharInstanceGodDemonRefInfo ConvertDBGodDemonInfo(JObject _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = new CharInstanceGodDemonRefInfo();
		if (_1 == null)
		{
			return charInstanceGodDemonRefInfo;
		}
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary = ConvertDBGodDemonLinks(_1.get_Item("GodDemonAttackLinks"));
		if (dictionary.Count > 0)
		{
			charInstanceGodDemonRefInfo.GodDemonAttackLinks = dictionary;
		}
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary2 = ConvertDBGodDemonLinks(_1.get_Item("GodDemonDefendLinks"));
		if (dictionary2.Count > 0)
		{
			charInstanceGodDemonRefInfo.GodDemonDefendLinks = dictionary2;
		}
		return charInstanceGodDemonRefInfo;
	}

	private static Dictionary<int, CharInstanceGodDemonSlotInfo> ConvertDBGodDemonLinks(JToken _1)
	{
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
		foreach (KeyValuePair<int, JToken> dBIntDictionaryEntry in GetDBIntDictionaryEntries(_1))
		{
			if (dBIntDictionaryEntry.Value is JObject jObject)
			{
				dictionary.set_Item(dBIntDictionaryEntry.Key, new CharInstanceGodDemonSlotInfo
				{
					SlotId = GetDBValue(jObject, "SlotId", 0),
					JoinCharId = GetDBValue(jObject, "JoinCharId", 0),
					SlotRatioId = GetDBValue(jObject, "SlotRatioId", 0),
					DisplayOrder = GetDBValue(jObject, "DisplayOrder", 0)
				});
			}
		}
		return dictionary;
	}

	private static void AddDBParticularBufInfos(List<ParticularBufInfo> _1, JArray _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (JObject item in _1)
		{
			_1.Add(new ParticularBufInfo
			{
				CharId = GetDBValue(item, "CharId", 0),
				BufId = GetDBValue(item, "BufId", 0),
				BufSrcType = (BufSrcType)GetDBValue(item, "BufSrcType", 0)
			});
		}
	}

	private static void AddDBPlayerEnvironmentInfos(List<PlayerEnvironmentInfo> _1, JArray _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (JObject item in _1)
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
			_1.Add(playerEnvironmentInfo);
		}
	}

	private static Grid2D ConvertDBGrid(JObject _1)
	{
		if (_1 != null)
		{
			return new Grid2D(GetDBValue(_1, "X", 0), GetDBValue(_1, "Y", 0));
		}
		return default;
	}

	private static void AddDBIntValues(List<int> _1, JArray _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (JToken item in _1)
		{
			_1.Add(item.ToObject<int>());
		}
	}

	private static void AddDBObjectValues<T>(List<T> _1, JArray _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (JToken item in _1)
		{
			_1.Add(item.ToObject<T>());
		}
	}

	private static Dictionary<int, TValue> ConvertDBIntDictionary<TValue>(JToken _1)
	{
		Dictionary<int, TValue> dictionary = new Dictionary<int, TValue>();
		foreach (KeyValuePair<int, JToken> dBIntDictionaryEntry in GetDBIntDictionaryEntries(_1))
		{
			dictionary.set_Item(dBIntDictionaryEntry.Key, dBIntDictionaryEntry.Value.ToObject<TValue>());
		}
		return dictionary;
	}

	private static List<KeyValuePair<int, JToken>> GetDBIntDictionaryEntries(JToken _1)
	{
		List<KeyValuePair<int, JToken>> list = new List<KeyValuePair<int, JToken>>();
		if (_1 is JArray jArray)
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
		if (_1 is JObject jObject2)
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

	private static TValue GetDBValue<TValue>(JObject _1, string _1, TValue _1 = default(TValue))
	{
		if (_1 == null)
		{
			return _1;
		}
		JToken jToken = _1.get_Item(_1);
		if (jToken == null || jToken.Type == JTokenType.Null)
		{
			return _1;
		}
		return jToken.ToObject<TValue>();
	}

	public void DelFromLocal()
	{
		Debug.Log("[BattleLocalManager] DelFromLocal");
		Save2Local(_1: false);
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
		list.Sort((FileSystemInfo fileSystemInfo3, FileSystemInfo fileSystemInfo2) => fileSystemInfo2.LastWriteTime.CompareTo(fileSystemInfo3.LastWriteTime));
		return list;
	}

	public void CleanOldBattleLocalFiles(int _1)
	{
		List<FileSystemInfo> battleLocalFiles = GetBattleLocalFiles();
		int num = 10;
		DateTime dateTime = DateTime.Now.AddDays(-num);
		for (int i = 0; i < battleLocalFiles.Count; i++)
		{
			FileSystemInfo fileSystemInfo = battleLocalFiles.get_Item(i);
			if (i >= _1 || fileSystemInfo.LastWriteTime < dateTime)
			{
				fileSystemInfo.Delete();
			}
		}
	}

	public Dictionary<string, string> GetNearestFilePathList(int _1)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<FileSystemInfo> battleLocalFiles = GetBattleLocalFiles();
		int num = 0;
		foreach (FileSystemInfo item in battleLocalFiles)
		{
			if (num >= _1)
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

	public Dictionary<string, string> GetFilePathListByMinTime(DateTime _1)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (FileSystemInfo battleLocalFile in GetBattleLocalFiles())
		{
			if (!(battleLocalFile.LastWriteTime < _1) && !dictionary.ContainsKey(battleLocalFile.Name))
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
				string text = battleLocalFile.FullName.Replace(".bin", $"_{battleLocal.m_saveDateTime.ToString(m_dateTimeFormat)}.bin");
				Save2Local(battleLocal, text);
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

	public string GetCompleteSavePath(DateTime _1)
	{
		if (string.IsNullOrEmpty(m_userId))
		{
			return string.Empty;
		}
		string blBinSamePart = BattleLogManager.Instance.GetBlBinSamePart();
		return string.Format(m_saveCompletePathFormat, blBinSamePart, _1.ToString("HHmmss"));
	}

	public string GetSavePathStartStr()
	{
		return string.Format(m_savePathStartFormat, m_userId);
	}
}
