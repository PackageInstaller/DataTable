using System;
using System.Collections.Generic;
using Azur.Gameplay.Abyss;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Settlement;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using XLua;

namespace Azur.Gameplay.UI;

public class AbbysStore : BaseStore
{
	public enum AbbysRewardMode
	{
		Level = 1,
		Star
	}

	public enum EAbbysSettleStatus
	{
		None = -1,
		Fail,
		Victory
	}

	public enum EAbbysEnemyType
	{
		Boss = 1,
		Elite,
		Normal
	}

	private sealed class DungeonFormationSnapshot
	{
		public readonly long requestId;

		public readonly AbyssModeType mode;

		public readonly uint levelId;

		public readonly uint rotationId;

		public readonly List<AbbysChallengeData> teams;

		private readonly Dictionary<int, ulong> m_sourcePetGuids;

		public DungeonFormationSnapshot(long requestId, AbyssModeType mode, uint levelId, uint rotationId, List<AbyssChallengeNode> challenges)
		{
			this.requestId = requestId;
			this.mode = mode;
			this.levelId = levelId;
			this.rotationId = rotationId;
			teams = new List<AbbysChallengeData>(challenges.Count);
			m_sourcePetGuids = new Dictionary<int, ulong>(challenges.Count * 3);
			for (int i = 0; i < challenges.Count; i++)
			{
				AbbysChallengeData abbysChallengeData = new AbbysChallengeData();
				abbysChallengeData.Populate(challenges.get_Item(i));
				teams.Add(abbysChallengeData);
				for (int j = 0; j < abbysChallengeData.teamSlots.Count; j++)
				{
					ulong heroGuid = abbysChallengeData.teamSlots.get_Item(j).heroGuid;
					HeroData heroData = ((heroGuid != 0L) ? AzurWorld.heroMgr.GetHero(heroGuid) : null);
					if (heroData != null)
					{
						m_sourcePetGuids.set_Item(heroData.configId, abbysChallengeData.teamSlots.get_Item(j).petGuid);
					}
				}
			}
		}

		public ulong GetPetGuid(int heroConfigId)
		{
			if (!m_sourcePetGuids.TryGetValue(heroConfigId, out var value))
			{
				return 0uL;
			}
			return value;
		}

		public bool MatchesHeroSync(SCAbyssHeroInfoSync data)
		{
			bool result = false;
			for (int i = 0; i < data.heros.Count; i++)
			{
				HeroItemInfo heroItemInfo = data.heros.get_Item(i);
				if (heroItemInfo != null && heroItemInfo.guid != 0L && heroItemInfo.confId != 0)
				{
					if (!m_sourcePetGuids.ContainsKey((int)heroItemInfo.confId))
					{
						return false;
					}
					result = true;
				}
			}
			return result;
		}
	}

	private const string ABBYS_SHOPENDTIME = "ABBYS_SHOPENDTIME";

	private const int AbyssRoleCount = 3;

	private AbbysLevelData m_abbysLevelData = new AbbysLevelData();

	private AbbysRootNode m_abbysRootNode;

	private AbbysCurLevelInfo m_curLevelInfo;

	private Dictionary<string, int> RDName2AbbysStarRewardTreeId;

	private Dictionary<string, int> RDName2AbbysLevelRewardTreeId;

	private bool m_isBrowsedRoattionMode;

	private bool m_isBrowsedAbbysShop;

	private int m_currtenEditTeamIndex = -1;

	private const string TimeFormat = "yyyyMMdd-HHmmss";

	private const string RotationKey = "AbbysRotationMode";

	private const string AbbysShopKey = "AbbysShop";

	public const string HAS_SHOWED_BUFF = "HAS_SHOWED_BUFF";

	private bool m_hasRotateViewFlag;

	private bool m_rotationRefreshFlag;

	private static readonly AbyssModeType[] s_modes = new AbyssModeType[3]
	{
		AbyssModeType.AbyssModeNewer,
		AbyssModeType.AbyssModePersistant,
		AbyssModeType.AbyssModeRotation
	};

	private readonly Dictionary<ulong, uint> m_dungeonHeroLevels = new Dictionary<ulong, uint>(6);

	private readonly Dictionary<ulong, uint> m_dungeonPetLevels = new Dictionary<ulong, uint>(6);

	private readonly Dictionary<ulong, ulong> m_dungeonHeroPets = new Dictionary<ulong, ulong>(6);

	private readonly Dictionary<int, ulong> m_dungeonSnapshotHeroGuids = new Dictionary<int, ulong>(6);

	private long m_dungeonFormationRequestId;

	private DungeonFormationSnapshot m_pendingDungeonFormation;

	private DungeonFormationSnapshot m_currentDungeonFormation;

	public AbbysLevelData AbbysLevelData => m_abbysLevelData;

	public bool HasRotateViewFlag => m_hasRotateViewFlag;

	public bool RotationRefreshFlag
	{
		get
		{
			return m_rotationRefreshFlag;
		}
		set
		{
			m_rotationRefreshFlag = value;
		}
	}

	public AbbysCurLevelInfo CurLevelInfo => m_curLevelInfo;

	public AbyssProgressState AbyssProgressState { get; private set; } = new AbyssProgressState();

	public AbbysRootNode AbbysRootNode => m_abbysRootNode;

	public int currtenEditTeamIndex
	{
		get
		{
			return m_currtenEditTeamIndex;
		}
		set
		{
			m_currtenEditTeamIndex = value;
		}
	}

	public bool IsBrowsedRoattionMode
	{
		get
		{
			m_isBrowsedRoattionMode = GameUtil.GetLocalBoolValue("AbbysRotationMode");
			return m_isBrowsedRoattionMode;
		}
		set
		{
			m_isBrowsedRoattionMode = value;
			GameUtil.SetLocalBoolValue("AbbysRotationMode", m_isBrowsedRoattionMode);
		}
	}

	public bool IsBrowsedAbbysShop
	{
		get
		{
			m_isBrowsedAbbysShop = GameUtil.GetLocalBoolValue("AbbysShop");
			return m_isBrowsedAbbysShop;
		}
		set
		{
			m_isBrowsedAbbysShop = value;
			GameUtil.SetLocalBoolValue("AbbysShop", m_isBrowsedAbbysShop);
		}
	}

	public bool editPresetTeam { get; set; }

	public TDAbbysLevel curFightLevelCfg { get; set; }

	public uint CurrentFightRotationId { get; private set; }

	public int editSlotIndex { get; set; }

	public int editLastSlotIndex { get; set; }

	public int editTeamMode { get; set; }

	public void ReqLevelData(Action callback)
	{
		CSAbyssData data = ProtoFactory.Get<CSAbyssData>();
		NetManager.SendMessage(CSProtoIDType.CSProtoAbyssData, data, (int errorCode, object msgData) =>
		{
			if (errorCode <= 0 && msgData is SCAbyssData data2)
			{
				SyncAbbysLevelData(data2);
				callback?.Invoke();
			}
		});
	}

	public void ReqStarReward(AbyssModeType mode, Action callback)
	{
		CSAbyssGetStarReward cSAbyssGetStarReward = ProtoFactory.Get<CSAbyssGetStarReward>();
		cSAbyssGetStarReward.mode = mode;
		NetManager.SendMessage(CSProtoIDType.CSProtoAbyssGetStarReward, cSAbyssGetStarReward, (int errorCode, object msgData) =>
		{
			if (errorCode <= 0 && msgData is SCAbyssGetStarReward sCAbyssGetStarReward)
			{
				m_abbysLevelData.SyncStarRewardInfo(sCAbyssGetStarReward.mode, sCAbyssGetStarReward.rewardInfo);
				string key = $"Abbys_Mode{(int)sCAbyssGetStarReward.mode}_Star";
				AzurWorld.RedDotMgr.RegistRedDotWithPrefix(key, CheckAbbysModeStarRewardReddot, isRefresh: true, 1700);
				AzurWorld.RedDotMgr.MarkDirty("DungeonEntrustAbbys");
				callback?.Invoke();
			}
		});
	}

	public void ReqLevelPassReward(AbyssModeType mode, int levelId, Action callback)
	{
		if (levelId == 0)
		{
			return;
		}
		CSAbyssGetPassReward cSAbyssGetPassReward = ProtoFactory.Get<CSAbyssGetPassReward>();
		cSAbyssGetPassReward.mode = mode;
		NetManager.SendMessage(CSProtoIDType.CSProtoAbyssGetPassReward, cSAbyssGetPassReward, (int errorCode, object msgData) =>
		{
			if (errorCode <= 0 && msgData is SCAbyssGetPassReward sCAbyssGetPassReward)
			{
				List<RewardData> list = new List<RewardData>();
				foreach (AbyssLevelInfo levelInfo in sCAbyssGetPassReward.levelInfoes)
				{
					m_abbysLevelData.SyncSingleLevelInfo(sCAbyssGetPassReward.mode, levelInfo);
					string levelReward = TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetData((int)levelInfo.curLevel).levelReward;
					if (!string.IsNullOrEmpty(levelReward))
					{
						foreach (RewardData item in DataUtil.ParseRewardConfig(levelReward))
						{
							bool flag = false;
							for (int i = 0; i < list.Count; i++)
							{
								RewardData value = list.get_Item(i);
								if (value.itemId == item.itemId)
								{
									value.itemNum += item.itemNum;
									list.set_Item(i, value);
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								list.Add(item);
							}
						}
					}
				}
				UpdateAbyssProgressByLevelData();
				AzurWorld.abbysManager.DispatchLevelInfoUpdate();
				callback?.Invoke();
				if (list.Count != 0)
				{
					List<RewardData> list2 = AbbysLevelData.SortRewardsByRarity(list);
					LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
					LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
					luaOptions.Set("itemList", luaTable);
					for (int j = 0; j < list2.Count; j++)
					{
						RewardData rewardData = list2.get_Item(j);
						LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
						luaTable2.Set("itemId", rewardData.itemId);
						luaTable2.Set("itemType", rewardData.itemType);
						luaTable2.Set("txt_count", rewardData.itemNum.ToString());
						luaTable.Set(j + 1, luaTable2);
					}
					UIManager.Open("pageReward", luaOptions);
					string key = $"Abbys_Mode{(int)mode}_Level";
					AzurWorld.RedDotMgr.RegistRedDotWithPrefix(key, CheckAbbysModeLevelRewardReddot, isRefresh: true, 1700);
					AzurWorld.RedDotMgr.MarkDirty("DungeonEntrustAbbys");
				}
			}
		});
	}

	public void ReqBattleStart(AbyssModeType mode, uint levelId, List<AbyssChallengeNode> challengeList, Action callback, long formationRequestId = 0L)
	{
		CSAbyssChallenge cSAbyssChallenge = ProtoFactory.Get<CSAbyssChallenge>();
		cSAbyssChallenge.mode = mode;
		cSAbyssChallenge.abyssLevel = levelId;
		cSAbyssChallenge.challengeLists.Clear();
		foreach (AbyssChallengeNode challenge in challengeList)
		{
			cSAbyssChallenge.challengeLists.Add(challenge);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoAbyssChallenge, cSAbyssChallenge, (int errorCode, object msgData) =>
		{
			if (errorCode != 0)
			{
				CancelPendingDungeonFormation(formationRequestId);
			}
			else if (formationRequestId == 0L || ConfirmDungeonFormation(formationRequestId))
			{
				callback?.Invoke();
			}
		});
	}

	public bool TryStartInterRoomProgressChallenge(Action callback = null)
	{
		if (!TryGetInterRoomProgress(out var mode, out var levelId))
		{
			return false;
		}
		TDAbbysLevel data = TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetData((int)levelId);
		if (data == null || data.mode != (int)mode)
		{
			return false;
		}
		return TryStartAbyssChallenge(data, OnGetCurLevelIndex(data) + 1, callback, preferRuntimeNode: false);
	}

	public bool TryStartAbyssChallenge(TDAbbysLevel levelCfg, int level, Action callback = null, bool preferRuntimeNode = true, bool needRestoreMainUI = true)
	{
		if (!TryBuildAbyssChallenges(levelCfg, level, preferRuntimeNode, out var abyssChallenges))
		{
			return false;
		}
		long formationRequestId = CachePendingDungeonFormation((AbyssModeType)levelCfg.mode, (uint)levelCfg.id, abyssChallenges);
		ReqBattleStart((AbyssModeType)levelCfg.mode, (uint)levelCfg.id, abyssChallenges, () =>
		{
			if (needRestoreMainUI && !AzurWorld.abyssMgr.isInAbyss)
			{
				PageAbbysMainOptions pageAbbysMainOptions = ClassManager.Get<PageAbbysMainOptions>();
				pageAbbysMainOptions.abbysMode = (AbyssModeType)levelCfg.mode;
				AzurWorld.UIRestoreMgr.TagUIRestoreData("pageAbbysMain", pageAbbysMainOptions);
				UIRestoreData uIRestoreData = AzurWorld.UIRestoreMgr.GetUIRestoreData("pageAbbysMain");
				AzurWorld.UIRestoreMgr.UpdateUIRestoreData(uIRestoreData, clearOnReconnect: true);
			}
			curFightLevelCfg = levelCfg;
			CurrentFightRotationId = 0u;
			if (levelCfg.mode == 3)
			{
				CurrentFightRotationId = m_abbysLevelData.rotationModeBaseData.rotation_id;
			}
			callback?.Invoke();
		}, formationRequestId);
		return true;
	}

	private bool TryBuildAbyssChallenges(TDAbbysLevel levelCfg, int level, bool preferRuntimeNode, out List<AbyssChallengeNode> abyssChallenges)
	{
		abyssChallenges = new List<AbyssChallengeNode>();
		if (levelCfg == null || levelCfg.dungeonId == null)
		{
			return false;
		}
		AbyssModeType mode = (AbyssModeType)levelCfg.mode;
		AbbysLevelItemData singleLevelInfo = AbbysLevelData.GetSingleLevelInfo(mode, (uint)levelCfg.id);
		for (int i = 0; i < levelCfg.dungeonId.Count; i++)
		{
			AbbysChallengeData abbysChallengeData = singleLevelInfo?.GetChallengeDataByIndex(i);
			AbyssChallengeNode abyssChallengeNode = ProtoFactory.Get<AbyssChallengeNode>();
			abyssChallengeNode.dungeonId = (uint)levelCfg.dungeonId.get_Item(i);
			bool flag = false;
			for (int j = 0; j < 3; j++)
			{
				TeamSlotData serverSlotData = abbysChallengeData?.GetTeamSlotData(j);
				ulong num = AbbysRootNode.ResolveSlotHeroGuid(mode, level, i, j, serverSlotData, preferRuntimeNode);
				ulong petGuid = AbbysRootNode.ResolveSlotPetGuid(mode, level, i, j, serverSlotData, preferRuntimeNode);
				if (num != 0L)
				{
					flag = true;
				}
				if (j == 0)
				{
					abyssChallengeNode.control = num;
				}
				AbyssHeroUnit abyssHeroUnit = ProtoFactory.Get<AbyssHeroUnit>();
				abyssHeroUnit.index = (uint)j;
				CSWearPet cSWearPet = ProtoFactory.Get<CSWearPet>();
				cSWearPet.petGuid = petGuid;
				cSWearPet.heroGuid = num;
				abyssHeroUnit.hero = cSWearPet;
				abyssChallengeNode.heros.Add(abyssHeroUnit);
			}
			if (!flag)
			{
				return false;
			}
			abyssChallengeNode.buffId = ((mode == AbyssModeType.AbyssModeRotation) ? ((uint)AbbysRootNode.ResolveTeamBuffId(mode, level, i, abbysChallengeData, preferRuntimeNode)) : 0u);
			abyssChallengeNode.win = false;
			abyssChallengeNode.battleTime = 0u;
			abyssChallengeNode.deadHeroNum = 0u;
			abyssChallenges.Add(abyssChallengeNode);
		}
		return abyssChallenges.Count > 0;
	}

	public void ReqAbyssGlobalView(OnNetMsgCallback callback = null)
	{
		if (!StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1700))
		{
			return;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoAbyssGlobalView, null, (int errorCode, object msgData) =>
		{
			if (!(msgData is SCAbyssGlobalView sCAbyssGlobalView))
			{
				callback?.Invoke(errorCode, msgData);
			}
			else
			{
				m_abbysLevelData.rotationModeBaseData.rotation_id = sCAbyssGlobalView.rotationId;
				m_abbysLevelData.rotationModeBaseData.rotation_mode_end_time = sCAbyssGlobalView.rotationModeEndTime;
				m_abbysLevelData.rotationModeBaseData.cur_level = sCAbyssGlobalView.curLevel;
				m_abbysLevelData.rotationModeBaseData.total_star = sCAbyssGlobalView.totalStar;
				SetRotateViewFlag(sCAbyssGlobalView.inheritNotifyFlag);
				callback?.Invoke(errorCode, sCAbyssGlobalView);
			}
		});
	}

	public void ReqAbyssChallengeRetry(OnNetMsgCallback callback = null)
	{
		AzurWorld.abyssMgr?.DispatchEvent(EAbyssEvent.AbyssWorldMapClean);
		BattleService.SendBattleInfoDatas(isForce: true);
		NetManager.SendMessage(CSProtoIDType.CSProtoAbyssChallengeRetry, null, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				UpdateAbyssProgressByDungeonInfo(curFightLevelCfg, (uint)AzurWorld.abyssMgr.dungeonId);
				callback?.Invoke(errorCode, msgData);
			}
		});
	}

	public void ReqAbyssChallengeNext(OnNetMsgCallback callback = null)
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoAbyssChallengeNext, null, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
		});
	}

	public void ReqAbyssChallengeQuit(OnNetMsgCallback callback = null)
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoAbyssChallengeQuit, null, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
		});
	}

	public void ReqAbyssChallengeReset(AbyssModeType mode, uint levelId, OnNetMsgCallback callback = null)
	{
		AzurWorld.abyssMgr?.DispatchEvent(EAbyssEvent.AbyssWorldMapClean);
		BattleService.SendBattleInfoDatas(isForce: true);
		CSAbyssChallengeReset cSAbyssChallengeReset = ProtoFactory.Get<CSAbyssChallengeReset>();
		cSAbyssChallengeReset.mode = mode;
		cSAbyssChallengeReset.abyssLevel = levelId;
		NetManager.SendMessage(CSProtoIDType.CSProtoAbyssChallengeReset, cSAbyssChallengeReset, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
		});
	}

	public void ResetAbyssUIRestoreDataToMain(bool showRotationResetNotice = false)
	{
		if (!AzurWorld.abyssMgr.isInAbyss)
		{
			return;
		}
		UIRestoreData uIRestoreData = AzurWorld.UIRestoreMgr.GetUIRestoreData("pageAbbysMain");
		if (!string.IsNullOrEmpty(uIRestoreData.UIName))
		{
			if (uIRestoreData.UIdata != null)
			{
				ClassManager.Free(uIRestoreData.UIdata);
			}
			PageAbbysMainOptions pageAbbysMainOptions = null;
			if (showRotationResetNotice)
			{
				pageAbbysMainOptions = ClassManager.Get<PageAbbysMainOptions>();
				pageAbbysMainOptions.ShowRotationResetNotice = true;
			}
			uIRestoreData.UIdata = pageAbbysMainOptions;
			AzurWorld.UIRestoreMgr.UpdateUIRestoreData(uIRestoreData, clearOnReconnect: true);
		}
	}

	public void PrepareAbyssQuitUIRestoreData(bool forceMain = false, bool showRotationResetNotice = false)
	{
		if (AzurWorld.abyssMgr.isInAbyss)
		{
			bool flag = IsCurFightRotationExpired();
			if (forceMain || flag || HasInterRoomProgress())
			{
				ResetAbyssUIRestoreDataToMain(showRotationResetNotice | flag);
			}
		}
	}

	public void ReqResetInterRoomProgress(OnNetMsgCallback callback = null)
	{
		if (!TryGetInterRoomProgress(out var mode, out var levelId) && !TryGetCurrentAbyssResetTarget(out mode, out levelId))
		{
			callback?.Invoke(0, null);
			return;
		}
		ReqAbyssChallengeReset(mode, levelId, (int errorCode, object msgData) =>
		{
			if (errorCode <= 0)
			{
				ClearAbyssProgress();
			}
			callback?.Invoke(errorCode, msgData);
		});
	}

	private bool TryGetCurrentAbyssResetTarget(out AbyssModeType mode, out uint levelId)
	{
		mode = AbyssModeType.AbyssModeNull;
		levelId = 0u;
		if (!AzurWorld.abyssMgr.isInAbyss || curFightLevelCfg == null || curFightLevelCfg.id == 0)
		{
			return false;
		}
		mode = (AbyssModeType)curFightLevelCfg.mode;
		levelId = (uint)curFightLevelCfg.id;
		return true;
	}

	public void ReqDeregisterRotateFlag()
	{
		if (!HasRotateViewFlag)
		{
			return;
		}
		CSAbyssGlobalView cSAbyssGlobalView = ProtoFactory.Get<CSAbyssGlobalView>();
		cSAbyssGlobalView.clearInheritFlag = true;
		NetManager.SendMessage(CSProtoIDType.CSProtoAbyssGlobalView, cSAbyssGlobalView, (int errorCode, object msgData) =>
		{
			if (errorCode <= 0 && msgData is SCAbyssGlobalView data)
			{
				SyncAbbysBaseData(data);
			}
		});
	}

	public void SyncAbbysBaseData(SCAbyssGlobalView data)
	{
		if (data != null)
		{
			m_abbysLevelData.SyncRotationInfo(data);
			SetRotateViewFlag(data.inheritNotifyFlag);
		}
	}

	public void SyncAbbysLevelData(SCAbyssData data)
	{
		if (data == null)
		{
			return;
		}
		m_abbysLevelData.Populate(data);
		UpdateAbyssProgressByLevelData();
		foreach (KeyValuePair<AbyssModeType, List<AbbysLevelItemData>> item in m_abbysLevelData.levelInfo)
		{
			string key = $"Abbys_Mode{(int)item.Key}_Star";
			string key2 = $"Abbys_Mode{(int)item.Key}_Level";
			if (!RDName2AbbysStarRewardTreeId.ContainsKey(key))
			{
				RDName2AbbysStarRewardTreeId.Add(key, (int)item.Key);
			}
			if (!RDName2AbbysLevelRewardTreeId.ContainsKey(key2))
			{
				RDName2AbbysLevelRewardTreeId.Add(key2, (int)item.Key);
			}
			AzurWorld.RedDotMgr.RegistRedDotWithPrefix(key, CheckAbbysModeStarRewardReddot, isRefresh: true, 1700);
			AzurWorld.RedDotMgr.RegistRedDotWithPrefix(key2, CheckAbbysModeLevelRewardReddot, isRefresh: true, 1700);
			AzurWorld.RedDotMgr.MarkDirty("DungeonEntrustAbbys");
		}
	}

	private bool CheckAbbysModeStarRewardReddot(RedDotNode node)
	{
		if (!StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1700))
		{
			return false;
		}
		if (!RDName2AbbysStarRewardTreeId.TryGetValue(node.name, out var value))
		{
			return false;
		}
		foreach (AbbysLevelRewardData startReward in GetStartRewardList((AbyssModeType)value))
		{
			if (startReward.isCanReward)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckAbbysModeLevelRewardReddot(RedDotNode node)
	{
		if (!StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1700))
		{
			return false;
		}
		if (!RDName2AbbysLevelRewardTreeId.TryGetValue(node.name, out var value))
		{
			return false;
		}
		List<int> list = null;
		if (value == 3)
		{
			if (!CheckRotationModeIsOpen())
			{
				return false;
			}
			list = GetRotateModeTimeCfg().level;
		}
		else
		{
			list = TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>.GetData(value).level;
		}
		if (list == null)
		{
			return false;
		}
		foreach (int item in list)
		{
			AbbysLevelItemData singleLevelInfo = AbbysLevelData.GetSingleLevelInfo((AbyssModeType)value, (uint)item);
			if (GetRewardState(singleLevelInfo) == DataConst.RewardState.CanReward)
			{
				return true;
			}
		}
		return false;
	}

	private DataConst.RewardState GetRewardState(AbbysLevelItemData m_protoData)
	{
		if (m_protoData == null)
		{
			return DataConst.RewardState.UnReached;
		}
		DataConst.RewardState rewardState = ((!m_protoData.hasReward) ? DataConst.RewardState.UnReached : DataConst.RewardState.HasRewarded);
		if (m_protoData.hasPass && rewardState == DataConst.RewardState.UnReached)
		{
			rewardState = DataConst.RewardState.CanReward;
		}
		return rewardState;
	}

	public void OnLevelInfoUpdate(int errorCode, SCAbyssLevelInfoUpdate msgData)
	{
		if (errorCode <= 0 && msgData != null)
		{
			m_abbysLevelData.SyncSingleLevelInfo(msgData.mode, msgData.levelInfo);
			UpdateAbyssProgressByLevelInfo(msgData.mode, msgData.levelInfo);
			AzurWorld.abbysManager.DispatchLevelInfoUpdate();
		}
	}

	public void OnRotateInfoUpdate(int errorCode, SCAbyssGlobalView msgData)
	{
		if (errorCode <= 0 && msgData != null)
		{
			m_abbysLevelData.SyncRotationInfo(msgData);
			SetRotateViewFlag(msgData.inheritNotifyFlag);
			m_abbysRootNode.RemoveRotationModeAllTeamData();
			AzurWorld.abbysManager.DispatchRotationUpdate();
			IsBrowsedRoattionMode = false;
			RegistRotationReddot();
		}
	}

	public void RegistRotationReddot()
	{
		string key = $"Abbys_Mode{3}_RotationModeEnter";
		AzurWorld.RedDotMgr.RegistRedDotWithPrefix(key, CheckAbyssModeRotationReddot, isRefresh: true, 1700);
		AzurWorld.RedDotMgr.MarkDirty("DungeonEntrustAbbys");
	}

	public void RegistAbbysShopReddot(int abbysShopEndTime)
	{
		int localIntVal = GameUtil.GetLocalIntVal("ABBYS_SHOPENDTIME");
		if (abbysShopEndTime != localIntVal)
		{
			GameUtil.SetLocalValue("ABBYS_SHOPENDTIME", abbysShopEndTime);
			IsBrowsedAbbysShop = false;
		}
		AzurWorld.RedDotMgr.RegistRedDotWithPrefix("Abbys_AbbysMainShop_ShopEnter", CheckAbyssShopReddot, isRefresh: true, 1700);
		AzurWorld.RedDotMgr.MarkDirty("DungeonEntrustAbbys");
	}

	private bool CheckAbyssShopReddot(RedDotNode node)
	{
		if (!StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1700))
		{
			return false;
		}
		return !IsBrowsedAbbysShop;
	}

	private bool CheckAbyssModeRotationReddot(RedDotNode node)
	{
		bool systemIsOpen = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1700);
		if (!((CheckRotationModeIsOpen() && CheckModeIsUnlock(AbyssModeType.AbyssModeRotation)) & systemIsOpen))
		{
			return false;
		}
		return !IsBrowsedRoattionMode;
	}

	public void OnAbyssDungeonEnd(int errorCode, SCAbyssDungeonEndSync msgData)
	{
		if (errorCode > 0 || msgData == null || msgData.state != CampaignStatusType.CstWin)
		{
			return;
		}
		AbbysInsideSingleSettleOption option = new AbbysInsideSingleSettleOption
		{
			m_Dungeon_CurLevelTime = (int)msgData.costTime,
			m_Dungeon_AllLevelTime = (int)msgData.totalCostTime,
			m_list_heros = msgData.heros,
			m_starNum = (int)msgData.star
		};
		if (msgData.taskTagsLists != null)
		{
			int num = 0;
			for (int i = 0; i < msgData.taskTagsLists.Count; i++)
			{
				ChallengeTaskNode challengeTaskNode = msgData.taskTagsLists.get_Item(i);
				num |= ((challengeTaskNode.status == ChallengeTaskStatus.ChallengeTaskStatusCompleted) ? (1 << i) : 0);
			}
			option.m_starNum = num;
		}
		if (msgData.lastDungeon)
		{
			SettlementCompletedData settlementCompletedData = ClassManager.Get<SettlementCompletedData>();
			settlementCompletedData.OnClose = () =>
			{
				UIManager.Open("pageAbbysDungeonSettlement", option);
			};
			AzurWorld.SettlementMgr.OpenWinSettle(ESettleType.AbyssWinLast, ESettleCondition.SkillEnd, settlementCompletedData);
		}
		else
		{
			AzurWorld.SettlementMgr.OpenWinSettle(ESettleType.AbyssWin, ESettleCondition.SkillEnd, option);
		}
	}

	public void OnAbyssData(int errorCode, SCAbyssData msgData)
	{
		if (errorCode <= 0 && msgData != null)
		{
			SyncAbbysLevelData(msgData);
			RegistRotationReddot();
		}
	}

	public TDAbbysMode GetAbbysMode(AbyssModeType mode)
	{
		return TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>.GetData((int)mode);
	}

	public bool CheckModeIsUnlock(AbyssModeType mode)
	{
		TDAbbysMode abbysMode = GetAbbysMode(mode);
		if (abbysMode == default(TDAbbysMode))
		{
			return false;
		}
		string condition = abbysMode.condition;
		if (string.IsNullOrEmpty(condition))
		{
			return true;
		}
		string[] array = condition.Split('#');
		List<int> list = new List<int>(array.Length);
		string[] array2 = array;
		foreach (string s in array2)
		{
			list.Add(int.Parse(s));
		}
		return AzurWorld.ConditionMgr.CheckCond(list);
	}

	public bool CheckRotationModeIsOpen()
	{
		AbbysRotationModeBaseData abbysRotationModeBaseData = AbbysLevelData?.rotationModeBaseData;
		if (abbysRotationModeBaseData != null)
		{
			return abbysRotationModeBaseData.rotation_id != 0;
		}
		return false;
	}

	public TDAbbysTime GetRotateModeTimeCfg()
	{
		uint valueOrDefault = (AbbysLevelData?.rotationModeBaseData?.rotation_id).GetValueOrDefault();
		if (valueOrDefault == 0)
		{
			return default;
		}
		return TDBaseTable<TDAbbysTimeTable, TDAbbysTime, int>.GetData((int)valueOrDefault);
	}

	public string GetRotateModeTimeStr(bool isLimit = true)
	{
		TDAbbysTime rotateModeTimeCfg = GetRotateModeTimeCfg();
		if (rotateModeTimeCfg == null || rotateModeTimeCfg.id == 0)
		{
			return string.Empty;
		}
		if (isLimit && !CheckModeIsUnlock(AbyssModeType.AbyssModeRotation))
		{
			return string.Empty;
		}
		double nowServer = TimeUtility.NowServer;
		double num;
		if (AbbysLevelData != null && AbbysLevelData.rotationModeBaseData != null && AbbysLevelData.rotationModeBaseData.rotation_mode_end_time != 0)
		{
			num = AbbysLevelData.rotationModeBaseData.rotation_mode_end_time;
			num -= nowServer;
			if (num < 0.0)
			{
				num = 0.0;
			}
			return AbbysSecondToString((float)num);
		}
		num = TimeUtility.TimeStringToTimestamp(rotateModeTimeCfg.endTime, "yyyyMMdd-HHmmss") - nowServer;
		if (num < 0.0)
		{
			num = 0.0;
		}
		return AbbysSecondToString((float)num);
	}

	public string AbbysSecondToString(float second)
	{
		TimeUtility.TimeInfo secondInfo = TimeUtility.GetSecondInfo(second);
		if (secondInfo.day > 0)
		{
			return TDWordsTable.Get("ui_notice_abbys_entrance_time", $"{secondInfo.day}", $"{secondInfo.hour}");
		}
		if (secondInfo.hour > 0)
		{
			return TDWordsTable.Get("ui_common_time_02", $"{secondInfo.hour}", $"{secondInfo.minute}");
		}
		if (secondInfo.minute > 0)
		{
			return TDWordsTable.Get("ui_common_time_03", $"{secondInfo.minute}", $"{secondInfo.second}");
		}
		return TDWordsTable.Get("ui_common_time_04", $"{secondInfo.second}");
	}

	public TDAbbysLevel GetRotateLevelCfg(int levelId)
	{
		foreach (TDAbbysLevel modeLevel in GetModeLevelList(AbyssModeType.AbyssModeRotation))
		{
			if (modeLevel.id == levelId)
			{
				return modeLevel;
			}
		}
		return default;
	}

	public bool IsCurFightRotationExpired()
	{
		TDAbbysLevel value = curFightLevelCfg;
		if (value == null || value.mode != 3)
		{
			return false;
		}
		AbbysRotationModeBaseData abbysRotationModeBaseData = AbbysLevelData?.rotationModeBaseData;
		if (CurrentFightRotationId != 0 && abbysRotationModeBaseData != null && CurrentFightRotationId != abbysRotationModeBaseData.rotation_id)
		{
			return true;
		}
		return false;
	}

	public List<TDAbbysLevel> GetModeLevelList(AbyssModeType mode)
	{
		List<TDAbbysLevel> list = new List<TDAbbysLevel>();
		List<int> level;
		if (mode == AbyssModeType.AbyssModeRotation)
		{
			TDAbbysTime rotateModeTimeCfg = GetRotateModeTimeCfg();
			if (rotateModeTimeCfg == null || rotateModeTimeCfg.id == 0)
			{
				return null;
			}
			level = rotateModeTimeCfg.level;
		}
		else
		{
			level = GetAbbysMode(mode).level;
		}
		if (level == null || level.Count == 0)
		{
			return null;
		}
		foreach (int item in level)
		{
			list.Add(TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetData(item));
		}
		return list;
	}

	public TDAbbysLevel OnGetNextLevel(TDAbbysLevel levelConfig)
	{
		List<TDAbbysLevel> modeLevelList = GetModeLevelList((AbyssModeType)levelConfig.mode);
		TDAbbysLevel result = default;
		int num = 0;
		for (int i = 0; i < modeLevelList.Count; i++)
		{
			if (modeLevelList.get_Item(i).id == levelConfig.id)
			{
				num = i;
				break;
			}
		}
		int num2 = num + 1;
		if (modeLevelList != null && num2 < modeLevelList.Count)
		{
			return modeLevelList.get_Item(num2);
		}
		return result;
	}

	public int OnGetCurLevelIndex(TDAbbysLevel levelConfig)
	{
		List<TDAbbysLevel> modeLevelList = GetModeLevelList((AbyssModeType)levelConfig.mode);
		int result = 0;
		for (int i = 0; i < modeLevelList.Count; i++)
		{
			if (modeLevelList.get_Item(i).id == levelConfig.id)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public AbbysRewardMode OnGetCurrentModeRewardState(AbyssModeType mode)
	{
		if (!OnGetCurrentLevelRewardState(mode))
		{
			if (!OnGetCurrentStarRewardState(mode))
			{
				return AbbysRewardMode.Level;
			}
			return AbbysRewardMode.Star;
		}
		return AbbysRewardMode.Level;
	}

	public List<AbbysLevelRewardData> GetStartRewardList(AbyssModeType mode)
	{
		int num = 0;
		switch (mode)
		{
		case AbyssModeType.AbyssModeNewer:
		case AbyssModeType.AbyssModePersistant:
			num = TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>.GetData((int)mode).reward;
			break;
		case AbyssModeType.AbyssModeRotation:
			num = GetRotateModeTimeCfg().reward;
			break;
		}
		List<AbbysLevelRewardData> list = new List<AbbysLevelRewardData>();
		List<AbbysStarRewardData> list2 = m_abbysLevelData.OnGetStarRewardByModeType(mode);
		List<TDAbbysReward> list3 = new List<TDAbbysReward>();
		foreach (KeyValuePair<int, TDAbbysReward> item2 in TDBaseTable<TDAbbysRewardTable, TDAbbysReward, int>.GetInstance())
		{
			if (item2.Value.groupId == num)
			{
				list3.Add(item2.Value);
			}
		}
		for (int i = 0; i < list3.Count; i++)
		{
			TDAbbysReward tDAbbysReward = list3.get_Item(i);
			List<RewardData> list4 = DataUtil.ParseRewardConfig(TDBaseTable<TDAbbysRewardTable, TDAbbysReward, int>.GetData(tDAbbysReward.id).reward);
			AbbysLevelRewardData abbysLevelRewardData = new AbbysLevelRewardData();
			abbysLevelRewardData.rewardList = new List<AbbysLevelRewardItemData>();
			for (int j = 0; j < list4.Count; j++)
			{
				AbbysLevelRewardItemData item = new AbbysLevelRewardItemData
				{
					itemType = list4.get_Item(j).itemType,
					itemId = list4.get_Item(j).itemId,
					num = list4.get_Item(j).itemNum,
					received = false
				};
				abbysLevelRewardData.rewardList.Add(item);
			}
			abbysLevelRewardData.received = list2 != null && list2.Count > i && list2.get_Item(i).hasReward;
			abbysLevelRewardData.isStar = true;
			abbysLevelRewardData.number = tDAbbysReward.num.ToString();
			abbysLevelRewardData.isSelect = false;
			abbysLevelRewardData.isCanReward = false;
			int num2 = (abbysLevelRewardData.allStar = OnGetCurrentModeLevelAllStarNum(mode));
			bool flag = tDAbbysReward.num <= num2;
			if (list2 != null && list2.Count > i)
			{
				abbysLevelRewardData.isSelect = flag && !list2.get_Item(i).hasReward;
				abbysLevelRewardData.isCanReward = flag && !list2.get_Item(i).hasReward;
			}
			else
			{
				abbysLevelRewardData.isSelect = flag;
				abbysLevelRewardData.isCanReward = flag;
			}
			list.Add(abbysLevelRewardData);
		}
		return list;
	}

	public bool OnGetCurrentStarRewardState(AbyssModeType mode)
	{
		List<AbbysStarRewardData> list = m_abbysLevelData.OnGetStarRewardByModeType(mode);
		if (list == null)
		{
			return false;
		}
		foreach (AbbysStarRewardData item in list)
		{
			if (!item.hasReward)
			{
				return true;
			}
		}
		return false;
	}

	public int OnGetCurrentstarRewardPos(AbyssModeType mode)
	{
		m_abbysLevelData.OnGetModeInfoByModeType(mode);
		List<AbbysStarRewardData> list = m_abbysLevelData.OnGetStarRewardByModeType(mode);
		if (list == null)
		{
			return -1;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (!list.get_Item(i).hasReward)
			{
				return i;
			}
		}
		return -1;
	}

	public bool HasLevelUnlocked(int levelId)
	{
		if (levelId == 0)
		{
			return false;
		}
		TDAbbysLevel data = TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetData(levelId);
		if (data == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(data.condition))
		{
			return true;
		}
		if (AbbysLevelData == null)
		{
			return false;
		}
		string[] array = data.condition.Split('#');
		List<int> list = new List<int>(array.Length);
		string[] array2 = array;
		foreach (string s in array2)
		{
			list.Add(int.Parse(s));
		}
		return HasLevelPassed(list.get_Item(1));
	}

	public bool HasLevelPassed(int levelId)
	{
		if (levelId == 0)
		{
			return false;
		}
		if (TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetData(levelId) == null)
		{
			return false;
		}
		if (AbbysLevelData == null)
		{
			return false;
		}
		return AbbysLevelData.hasLevelPassed(levelId);
	}

	public bool OnGetCurrentLevelRewardState(AbyssModeType mode)
	{
		foreach (AbbysLevelItemData item in m_abbysLevelData.OnGetModeInfoByModeType(mode))
		{
			if (!item.hasPass || !item.hasReward)
			{
				return true;
			}
		}
		return false;
	}

	public int OnGetCurrentModeLevelAllStarNum(AbyssModeType mode)
	{
		uint num = 0u;
		foreach (AbbysLevelItemData item in m_abbysLevelData.OnGetModeInfoByModeType(mode))
		{
			if (!item.hasPass)
			{
				break;
			}
			num += item.maxStar;
		}
		return (int)num;
	}

	public int OnGetModeAvailableStarNum(AbyssModeType mode)
	{
		int num = 0;
		List<TDAbbysLevel> modeLevelList = GetModeLevelList(mode);
		if (modeLevelList == null || modeLevelList.Count == 0)
		{
			return num;
		}
		foreach (TDAbbysLevel item in modeLevelList)
		{
			num += item.star;
		}
		return num;
	}

	public bool GetIsModeFullStar(AbyssModeType mode)
	{
		int num = OnGetCurrentModeLevelAllStarNum(mode);
		int num2 = OnGetModeAvailableStarNum(mode);
		return num >= num2;
	}

	public int GetPassedLvCountByModeType(AbyssModeType mode)
	{
		List<AbbysLevelItemData> list = m_abbysLevelData?.OnGetModeInfoByModeType(mode);
		if (list == null)
		{
			return 0;
		}
		int num = 0;
		foreach (AbbysLevelItemData item in list)
		{
			if (item != null && item.hasPass)
			{
				num++;
			}
		}
		return num;
	}

	public int GetFullStarPassedLvCountByModeType(AbyssModeType mode)
	{
		List<AbbysLevelItemData> list = AbbysLevelData.OnGetModeInfoByModeType(mode);
		if (list == null || list.Count == 0)
		{
			return 0;
		}
		int num = 0;
		TDAbbysLevelTable instance = TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance();
		foreach (AbbysLevelItemData item in list)
		{
			if (item == null)
			{
				continue;
			}
			int levelId = (int)item.levelId;
			if (instance.HasKey(levelId))
			{
				TDAbbysLevel data = TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetData(levelId);
				if (item.maxStar >= data.star)
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool GetIsModeLastLevelFullStar(AbyssModeType mode)
	{
		List<TDAbbysLevel> modeLevelList = GetModeLevelList(mode);
		if (modeLevelList == null || modeLevelList.Count == 0)
		{
			return false;
		}
		TDAbbysLevel tDAbbysLevel = modeLevelList.get_Item(modeLevelList.Count - 1);
		int id = tDAbbysLevel.id;
		if (!TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().HasKey(id))
		{
			return false;
		}
		AbbysLevelItemData singleLevelInfo = AbbysLevelData.GetSingleLevelInfo(mode, (uint)id);
		if (singleLevelInfo == null)
		{
			return false;
		}
		return singleLevelInfo.maxStar >= tDAbbysLevel.star;
	}

	public AbbysLevelItemData GetLevelData(int levelId)
	{
		if (levelId <= 0)
		{
			return null;
		}
		foreach (AbbysLevelItemData item in m_abbysLevelData.OnGetModeInfoByModeType(AbyssModeType.AbyssModeNewer))
		{
			if (item.levelId == levelId)
			{
				return item;
			}
		}
		foreach (AbbysLevelItemData item2 in m_abbysLevelData.OnGetModeInfoByModeType(AbyssModeType.AbyssModePersistant))
		{
			if (item2.levelId == levelId)
			{
				return item2;
			}
		}
		foreach (AbbysLevelItemData item3 in m_abbysLevelData.OnGetModeInfoByModeType(AbyssModeType.AbyssModeRotation))
		{
			if (item3.levelId == levelId)
			{
				return item3;
			}
		}
		return null;
	}

	public int OnLevelMaxStar(int levelId)
	{
		return (int)(GetLevelData(levelId)?.maxStar ?? 0);
	}

	public AbyssModeType GetAbyssEntranceProgressMode(bool preferRotationMode)
	{
		if (preferRotationMode && CheckRotationModeIsOpen())
		{
			return AbyssModeType.AbyssModeRotation;
		}
		if (HasModeAllPass(AbyssModeType.AbyssModeNewer))
		{
			return AbyssModeType.AbyssModePersistant;
		}
		return AbyssModeType.AbyssModeNewer;
	}

	public int GetAbyssModePassedProgress(AbyssModeType mode)
	{
		return GetPassedLvCountByModeType(mode);
	}

	public string GetAbyssModeName(AbyssModeType mode)
	{
		TDAbbysMode abbysMode = GetAbbysMode(mode);
		if (!(abbysMode == default(TDAbbysMode)))
		{
			return abbysMode.name.value;
		}
		return string.Empty;
	}

	public string GetAbyssModeProgressText(AbyssModeType mode)
	{
		string abyssModeName = GetAbyssModeName(mode);
		int abyssModePassedProgress = GetAbyssModePassedProgress(mode);
		if (!string.IsNullOrEmpty(abyssModeName))
		{
			return StringTool.Format(TDWordsTable.Get("abbys_floor_with_prefix"), abyssModeName, abyssModePassedProgress);
		}
		return StringTool.Format(TDWordsTable.Get("abbys_floor"), abyssModePassedProgress);
	}

	public string GetAbyssEntryIconPath(AbyssModeType mode)
	{
		string[] icon = GetAbbysMode(mode).icon;
		if (icon == null || icon.Length == 0)
		{
			return string.Empty;
		}
		return icon[0] ?? string.Empty;
	}

	private bool HasModePassRecord(AbyssModeType mode)
	{
		List<AbbysLevelItemData> list = m_abbysLevelData?.OnGetModeInfoByModeType(mode);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		foreach (AbbysLevelItemData item in list)
		{
			if (item != null && item.hasPass)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasModeAllPass(AbyssModeType mode)
	{
		int abyssModePassedProgress = GetAbyssModePassedProgress(mode);
		List<TDAbbysLevel> modeLevelList = GetModeLevelList(mode);
		if (modeLevelList != null && modeLevelList.Count > 0)
		{
			return abyssModePassedProgress >= modeLevelList.Count;
		}
		return false;
	}

	public int GetTeamIndexByGUID(ulong guid)
	{
		if (m_curLevelInfo == null)
		{
			return -1;
		}
		return AbbysRootNode.GetTeamNodeByGUID(m_curLevelInfo.mode, m_curLevelInfo.levelId, guid)?.NodeName ?? (-1);
	}

	public int GetGroupTeamIndex(PresetTeam group)
	{
		if (m_curLevelInfo == null)
		{
			return -1;
		}
		List<TeamSlotData> slotDatas = group.slotDatas;
		if (group.IsTeamEmpty())
		{
			return -1;
		}
		List<AbbysTeamNode> allTeamNodeByLevel = AbbysRootNode.GetAllTeamNodeByLevel(m_curLevelInfo.mode, m_curLevelInfo.levelId);
		if (allTeamNodeByLevel == null)
		{
			return -1;
		}
		for (int i = 0; i < allTeamNodeByLevel.Count; i++)
		{
			AbbysTeamNode abbysTeamNode = allTeamNodeByLevel.get_Item(i);
			bool flag = true;
			for (int j = 0; j < slotDatas.Count; j++)
			{
				if (slotDatas.get_Item(j).heroGuid != abbysTeamNode.GetSlotNode(j).HeroSlot?.Guid)
				{
					flag = false;
					break;
				}
				if (slotDatas.get_Item(j).petGuid != abbysTeamNode.GetSlotNode(j).PetSlot?.Guid)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return abbysTeamNode.NodeName;
			}
		}
		return -1;
	}

	public void OnUsePresetTeam(PresetTeam team)
	{
		List<TeamSlotData> slotDatas = team.slotDatas;
		if (m_curLevelInfo != null && slotDatas != null && slotDatas.Count != 0)
		{
			AbbysModeNode modeNode = AbbysRootNode.GetModeNode(m_curLevelInfo.mode);
			AbbysLevelNode abbysLevelNode = modeNode?.GetLevelNode(m_curLevelInfo.levelId);
			AbbysTeamNode abbysTeamNode = abbysLevelNode?.GetTeamNode(m_currtenEditTeamIndex);
			if (modeNode != null && abbysLevelNode != null && abbysTeamNode != null)
			{
				UpdateTeamSlotNodes(abbysTeamNode, slotDatas);
				AzurWorld.abbysManager.DispatchSelectPresetTeam(m_currtenEditTeamIndex, slotDatas);
				AzurWorld.abbysManager.DispatchRefreshPrestTeamState(m_currtenEditTeamIndex);
			}
		}
	}

	public bool IsTeamSlotDataIdentical(PresetTeam team)
	{
		List<TeamSlotData> slotDatas = team.slotDatas;
		if (m_curLevelInfo == null)
		{
			return false;
		}
		AbbysModeNode modeNode = AbbysRootNode.GetModeNode(m_curLevelInfo.mode);
		AbbysLevelNode abbysLevelNode = modeNode?.GetLevelNode(m_curLevelInfo.levelId);
		AbbysTeamNode abbysTeamNode = abbysLevelNode?.GetTeamNode(m_currtenEditTeamIndex);
		if (modeNode == null || abbysLevelNode == null || abbysTeamNode == null)
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < slotDatas.Count; i++)
		{
			if (slotDatas.get_Item(i).heroGuid != 0L)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		for (int j = 0; j < slotDatas.Count; j++)
		{
			TeamSlotData teamSlotData = slotDatas.get_Item(j);
			AbbysSlotNode slotNode = abbysTeamNode.GetSlotNode((int)teamSlotData.index);
			if (teamSlotData.heroGuid != slotNode.HeroSlot.Guid || teamSlotData.petGuid != slotNode.PetSlot.Guid || teamSlotData.index != j)
			{
				return false;
			}
		}
		return true;
	}

	private void UpdateTeamSlotNodes(AbbysTeamNode teamNode, List<TeamSlotData> slotDatas)
	{
		foreach (TeamSlotData slotData in slotDatas)
		{
			AbbysRootNode.AddOrUpdateSlotNode(m_curLevelInfo.mode, m_curLevelInfo.levelId, teamNode.NodeName, (int)slotData.index, slotData.heroGuid, slotData.petGuid);
		}
	}

	public void SetCurrentLevelInfo(AbyssModeType mode, int levelId)
	{
		if (m_curLevelInfo == null)
		{
			m_curLevelInfo = new AbbysCurLevelInfo();
		}
		m_curLevelInfo.mode = mode;
		m_curLevelInfo.levelId = levelId;
	}

	public void ResetCurrentLevelInfo()
	{
		if (m_curLevelInfo != null)
		{
			m_curLevelInfo.Reset();
		}
	}

	public bool TryGetInterRoomProgress(out AbyssModeType mode, out uint levelId)
	{
		mode = AbyssModeType.AbyssModeNull;
		levelId = 0u;
		if (!AbyssProgressState.HasInterRoomProgress)
		{
			return false;
		}
		mode = AbyssProgressState.mode;
		levelId = AbyssProgressState.levelId;
		return true;
	}

	public bool TryGetInterRoomProgress(out AbyssModeType mode, out uint levelId, out int roadIndex)
	{
		roadIndex = 0;
		if (!TryGetInterRoomProgress(out mode, out levelId))
		{
			return false;
		}
		roadIndex = AbyssProgressState.roadIndex;
		return true;
	}

	public bool HasInterRoomProgress()
	{
		return AbyssProgressState.HasInterRoomProgress;
	}

	public bool IsAbyssProgressLevel(AbyssModeType mode, uint levelId)
	{
		if (AbyssProgressState.valid && AbyssProgressState.mode == mode)
		{
			return AbyssProgressState.levelId == levelId;
		}
		return false;
	}

	public void ClearAbyssProgress()
	{
		AbyssProgressState.Reset();
	}

	public void UpdateAbyssProgressByDungeonInfo(TDAbbysLevel levelCfg, uint dungeonId)
	{
		if (!(levelCfg == null) && levelCfg.id != 0 && dungeonId != 0)
		{
			curFightLevelCfg = levelCfg;
			int roadIndexByDungeonId = GetRoadIndexByDungeonId(levelCfg, dungeonId);
			AbyssProgressState.Set((AbyssModeType)levelCfg.mode, (uint)levelCfg.id, roadIndexByDungeonId);
		}
	}

	public void UpdateAbyssProgressByLevelData()
	{
		ClearAbyssProgress();
		AbyssModeType[] array = s_modes;
		foreach (AbyssModeType abyssModeType in array)
		{
			List<AbbysLevelItemData> list = m_abbysLevelData?.OnGetModeInfoByModeType(abyssModeType);
			if (list == null)
			{
				continue;
			}
			foreach (AbbysLevelItemData item in list)
			{
				if (item == null)
				{
					MJLog.LogError("levelData is null");
					continue;
				}
				int roadIndexByChallengeData = GetRoadIndexByChallengeData(item);
				if (!HasInterRoomProgress(item.levelId, roadIndexByChallengeData))
				{
					continue;
				}
				AbyssProgressState.Set(abyssModeType, item.levelId, roadIndexByChallengeData);
				return;
			}
		}
	}

	public void UpdateAbyssProgressByLevelInfo(AbyssModeType mode, AbyssLevelInfo levelInfo)
	{
		if (levelInfo != null)
		{
			int roadIndexByChallengeList = GetRoadIndexByChallengeList(levelInfo);
			if (HasInterRoomProgress(levelInfo.curLevel, roadIndexByChallengeList))
			{
				AbyssProgressState.Set(mode, levelInfo.curLevel, roadIndexByChallengeList);
			}
			else if (IsAbyssProgressLevel(mode, levelInfo.curLevel))
			{
				ClearAbyssProgress();
			}
		}
	}

	private int GetRoadIndexByDungeonId(TDAbbysLevel levelCfg, uint dungeonId)
	{
		if (levelCfg == null || levelCfg.dungeonId == null)
		{
			return 0;
		}
		for (int i = 0; i < levelCfg.dungeonId.Count; i++)
		{
			if (levelCfg.dungeonId.get_Item(i) == (int)dungeonId)
			{
				return i;
			}
		}
		return 0;
	}

	private int GetRoadIndexByChallengeList(AbyssLevelInfo levelInfo)
	{
		if (levelInfo?.challengeLists == null)
		{
			return 0;
		}
		int num = 0;
		foreach (AbyssChallengeNode challengeList in levelInfo.challengeLists)
		{
			if (challengeList != null && challengeList.win)
			{
				num++;
			}
		}
		return num;
	}

	private int GetRoadIndexByChallengeData(AbbysLevelItemData levelData)
	{
		if (levelData?.challengeData == null)
		{
			return 0;
		}
		int num = 0;
		foreach (AbbysChallengeData challengeDatum in levelData.challengeData)
		{
			if (challengeDatum != null && challengeDatum.challengeSuccessed)
			{
				num++;
			}
		}
		return num;
	}

	private bool HasInterRoomProgress(uint levelId, int roadIndex)
	{
		if (roadIndex <= 0)
		{
			return false;
		}
		TDAbbysLevel data = TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetData((int)levelId);
		if (data != null && data.dungeonId != null)
		{
			return roadIndex < data.dungeonId.Count;
		}
		return false;
	}

	public string SecondsToMinuteSecondString(double totalSeconds)
	{
		if (totalSeconds < 0.0)
		{
			return "0:00";
		}
		int num = (int)Math.Floor(totalSeconds / 60.0);
		int num2 = (int)Math.Floor(totalSeconds) % 60;
		return $"{num}:{num2:D2}";
	}

	public void SetRotateViewFlag(bool flag)
	{
		m_hasRotateViewFlag = flag;
	}

	public List<AbbysLevelRewardData> OnGetCurStarRewardDataByModeType(AbyssModeType mode)
	{
		List<AbbysLevelRewardData> list = new List<AbbysLevelRewardData>();
		List<AbbysLevelRewardData> startRewardList = GetStartRewardList(mode);
		List<AbbysStarRewardData> list2 = m_abbysLevelData.OnGetCurStarRewardDataByModeType(mode);
		for (int i = 0; i < startRewardList.Count; i++)
		{
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2.get_Item(j).starNum == (uint)int.Parse(startRewardList.get_Item(i).number))
				{
					list.Add(startRewardList.get_Item(i));
				}
			}
		}
		return list;
	}

	public AbyssModeType GetCurrentDirectEnterMode()
	{
		AbyssModeType lastChallengeMode = AbbysLevelData.lastChallengeMode;
		if (lastChallengeMode == AbyssModeType.AbyssModeNull)
		{
			return AbyssModeType.AbyssModeNull;
		}
		bool isModeFullStar = GetIsModeFullStar(AbyssModeType.AbyssModeNewer);
		bool isModeFullStar2 = GetIsModeFullStar(AbyssModeType.AbyssModePersistant);
		GetIsModeFullStar(AbyssModeType.AbyssModeRotation);
		bool flag = CheckRotationModeIsOpen() && CheckModeIsUnlock(AbyssModeType.AbyssModeRotation);
		switch (lastChallengeMode)
		{
		case AbyssModeType.AbyssModeNewer:
			if (isModeFullStar2)
			{
				if (!flag)
				{
					return AbyssModeType.AbyssModePersistant;
				}
				return AbyssModeType.AbyssModeRotation;
			}
			if (isModeFullStar)
			{
				return AbyssModeType.AbyssModePersistant;
			}
			return AbyssModeType.AbyssModeNewer;
		case AbyssModeType.AbyssModePersistant:
			if (isModeFullStar2)
			{
				if (!flag)
				{
					return AbyssModeType.AbyssModePersistant;
				}
				return AbyssModeType.AbyssModeRotation;
			}
			return AbyssModeType.AbyssModePersistant;
		case AbyssModeType.AbyssModeRotation:
			if (!flag)
			{
				return AbyssModeType.AbyssModePersistant;
			}
			return AbyssModeType.AbyssModeRotation;
		default:
			return AbyssModeType.AbyssModeNull;
		}
	}

	private long CachePendingDungeonFormation(AbyssModeType mode, uint levelId, List<AbyssChallengeNode> challenges)
	{
		long num = ++m_dungeonFormationRequestId;
		m_pendingDungeonFormation = new DungeonFormationSnapshot(num, mode, levelId, (mode == AbyssModeType.AbyssModeRotation) ? m_abbysLevelData.rotationModeBaseData.rotation_id : 0u, challenges);
		return num;
	}

	private bool ConfirmDungeonFormation(long requestId)
	{
		if (m_pendingDungeonFormation == null)
		{
			if (m_currentDungeonFormation != null)
			{
				return GetDungeonFormationSnapshotVersion(m_currentDungeonFormation.mode, m_currentDungeonFormation.levelId) == requestId;
			}
			return false;
		}
		if (m_pendingDungeonFormation.requestId != requestId)
		{
			return false;
		}
		if (m_pendingDungeonFormation.mode == AbyssModeType.AbyssModeRotation && m_pendingDungeonFormation.rotationId != m_abbysLevelData.rotationModeBaseData.rotation_id)
		{
			m_pendingDungeonFormation = null;
			return false;
		}
		m_currentDungeonFormation = m_pendingDungeonFormation;
		m_pendingDungeonFormation = null;
		return true;
	}

	private void CancelPendingDungeonFormation(long requestId)
	{
		if (m_pendingDungeonFormation != null && m_pendingDungeonFormation.requestId == requestId)
		{
			m_pendingDungeonFormation = null;
		}
	}

	private bool HasNewDungeonHeroSnapshot(SCAbyssHeroInfoSync data)
	{
		for (int i = 0; i < data.heros.Count; i++)
		{
			HeroItemInfo heroItemInfo = data.heros.get_Item(i);
			if (heroItemInfo != null && heroItemInfo.guid != 0L)
			{
				m_dungeonHeroPets.TryGetValue(heroItemInfo.guid, out var value);
				if (!m_dungeonHeroLevels.ContainsKey(heroItemInfo.guid) || value != heroItemInfo.petId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public long GetDungeonFormationSnapshotVersion(AbyssModeType mode, uint levelId)
	{
		if (m_currentDungeonFormation == null || m_currentDungeonFormation.mode != mode || m_currentDungeonFormation.levelId != levelId || (mode == AbyssModeType.AbyssModeRotation && m_currentDungeonFormation.rotationId != m_abbysLevelData.rotationModeBaseData.rotation_id))
		{
			return 0L;
		}
		return m_currentDungeonFormation.requestId;
	}

	public IReadOnlyList<AbbysChallengeData> GetDungeonFormationSnapshot(AbyssModeType mode, uint levelId)
	{
		if (GetDungeonFormationSnapshotVersion(mode, levelId) == 0L)
		{
			return null;
		}
		return m_currentDungeonFormation.teams;
	}

	public ulong GetDungeonFormationPetGuid(ulong heroGuid)
	{
		HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (hero == null)
		{
			return 0uL;
		}
		if (m_currentDungeonFormation != null && GetDungeonFormationSnapshotVersion(m_currentDungeonFormation.mode, m_currentDungeonFormation.levelId) != 0L)
		{
			return m_currentDungeonFormation.GetPetGuid(hero.configId);
		}
		if (curFightLevelCfg == null)
		{
			return 0uL;
		}
		AbyssModeType mode = (AbyssModeType)curFightLevelCfg.mode;
		if (mode == AbyssModeType.AbyssModeRotation && CurrentFightRotationId != 0 && CurrentFightRotationId != m_abbysLevelData.rotationModeBaseData.rotation_id)
		{
			return 0uL;
		}
		AbbysLevelItemData singleLevelInfo = m_abbysLevelData.GetSingleLevelInfo(mode, (uint)curFightLevelCfg.id);
		for (int i = 0; i < curFightLevelCfg.dungeonId.Count; i++)
		{
			AbbysChallengeData abbysChallengeData = singleLevelInfo?.GetChallengeDataByIndex(i);
			if (abbysChallengeData == null)
			{
				continue;
			}
			for (int j = 0; j < abbysChallengeData.teamSlots.Count; j++)
			{
				TeamSlotData teamSlotData = abbysChallengeData.teamSlots.get_Item(j);
				HeroData heroData = ((teamSlotData != null) ? AzurWorld.heroMgr.GetHero(teamSlotData.heroGuid) : null);
				if (heroData != null && heroData.configId == hero.configId)
				{
					return teamSlotData.petGuid;
				}
			}
		}
		return 0uL;
	}

	public override void Initialize()
	{
		InitField();
	}

	public override void Clear()
	{
		m_pendingDungeonFormation = null;
		m_currentDungeonFormation = null;
		m_dungeonFormationRequestId++;
		m_dungeonHeroLevels.Clear();
		m_dungeonPetLevels.Clear();
		m_dungeonHeroPets.Clear();
		m_dungeonSnapshotHeroGuids.Clear();
	}

	public void SyncDungeonLevelSnapshot(SCAbyssHeroInfoSync data)
	{
		if (data == null)
		{
			return;
		}
		if (m_pendingDungeonFormation != null && m_pendingDungeonFormation.MatchesHeroSync(data) && HasNewDungeonHeroSnapshot(data))
		{
			ConfirmDungeonFormation(m_pendingDungeonFormation.requestId);
		}
		m_dungeonHeroLevels.Clear();
		m_dungeonPetLevels.Clear();
		m_dungeonHeroPets.Clear();
		m_dungeonSnapshotHeroGuids.Clear();
		foreach (HeroItemInfo hero in data.heros)
		{
			if (hero != null && hero.guid != 0L)
			{
				m_dungeonHeroLevels.set_Item(hero.guid, hero.heroLv);
				if (hero.confId != 0)
				{
					m_dungeonSnapshotHeroGuids.set_Item((int)hero.confId, hero.guid);
				}
				if (hero.ShouldSerializePetId())
				{
					m_dungeonHeroPets.set_Item(hero.guid, hero.petId);
				}
			}
		}
		foreach (PetbaseInfo pet in data.pets)
		{
			if (pet != null && pet.guid != 0L)
			{
				m_dungeonPetLevels.set_Item(pet.guid, pet.lv);
			}
		}
	}

	public uint GetDungeonHeroLevel(ulong heroGuid)
	{
		heroGuid = GetDungeonSnapshotHeroGuid(heroGuid);
		if (!m_dungeonHeroLevels.TryGetValue(heroGuid, out var value))
		{
			return 0u;
		}
		return value;
	}

	public uint GetDungeonPetLevel(ulong heroGuid, ulong petGuid)
	{
		heroGuid = GetDungeonSnapshotHeroGuid(heroGuid);
		if (m_dungeonHeroPets.TryGetValue(heroGuid, out var value))
		{
			petGuid = value;
		}
		if (!m_dungeonPetLevels.TryGetValue(petGuid, out var value2))
		{
			return 0u;
		}
		return value2;
	}

	private ulong GetDungeonSnapshotHeroGuid(ulong heroGuid)
	{
		if (m_dungeonHeroLevels.ContainsKey(heroGuid))
		{
			return heroGuid;
		}
		HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (hero == null || !m_dungeonSnapshotHeroGuids.TryGetValue(hero.configId, out var value))
		{
			return 0uL;
		}
		return value;
	}

	private void InitField()
	{
		if (m_abbysRootNode == null)
		{
			m_abbysRootNode = new AbbysRootNode();
		}
		if (RDName2AbbysStarRewardTreeId == null)
		{
			RDName2AbbysStarRewardTreeId = new Dictionary<string, int>();
		}
		if (RDName2AbbysLevelRewardTreeId == null)
		{
			RDName2AbbysLevelRewardTreeId = new Dictionary<string, int>();
		}
	}
}
