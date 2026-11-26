using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.TeamMatch.Material;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Rendering;
using XLua;

namespace Lens.Gameplay.UI;

public class MultiTeamStore : BaseStore
{
	private readonly Dictionary<int, string> m_PosToTimerNameMap = new Dictionary<int, string>
	{
		{ 0, "invite_timer_0" },
		{ 1, "invite_timer_1" },
		{ 2, "invite_timer_2" }
	};

	private List<int> m_TmpAddIdList = new List<int>();

	private long PlayBeginTime;

	private uint m_EableEndTime;

	private EMultiTeamType m_CurrentMultiTeamType;

	private MultiEnumChange m_MultiEnumChange = new MultiEnumChange();

	private int m_LastKnownTeamLeaderPlayerId;

	private int m_CurrentLevelId;

	private int m_CurrentSiteId;

	private int m_CurMatchingLevelId;

	private bool m_IsMatching;

	private int m_PendingCreateTeamLevelId;

	private WorldMapSceneType m_PendingCreateTeamSceneType = WorldMapSceneType.WmstMultiCampaign;

	private bool m_NeedReady;

	private List<EMultiTeamPlayerState> m_PlayerStates = new List<EMultiTeamPlayerState> { EMultiTeamPlayerState.InWorld };

	private List<TeamEnterData> m_TeamEnterData = new List<TeamEnterData>();

	private bool m_EnterRedDot;

	private readonly Dictionary<EMultiTeamType, int> m_MultiTeamNumberMaxMap = new Dictionary<EMultiTeamType, int>
	{
		{
			EMultiTeamType.MultiBattle,
			3
		},
		{
			EMultiTeamType.MultiNest,
			3
		}
	};

	public MultiTeamUrgeData m_MultiTeamUrgeData;

	public CountTimer m_MultiTeamTimer = new CountTimer();

	public MultiTeamMatchState m_MultiTeamMatchState = new MultiTeamMatchState();

	public TeamEndData m_TeamEndData = new TeamEndData();

	private NestTeamSettingData m_NestTeamSetting = new NestTeamSettingData();

	private Dictionary<int, List<int>> m_LikeMap = new Dictionary<int, List<int>>();

	public MultiLimitEntrust m_MultiLimitEntrust = new MultiLimitEntrust();

	public Dictionary<int, bool> m_changeTargetAcceptMap = new Dictionary<int, bool>(3);

	public int targetDungeonId;

	private MultiEnumChange m_enumChange = new MultiEnumChange();

	public MultiTeamUIControl m_MultiTeamUIControl = new MultiTeamUIControl();

	private readonly HashSet<string> m_MultiStatePageSet = new HashSet<string> { "pageMainCity", "pageEntrustChallenge", "pageEntrustTaskEntrance" };

	private Action m_ExitTeamCallback;

	private bool m_IsShowBoss;

	public int m_CurrentTeamId { get; private set; }

	private Dictionary<int, MultTeamNumData> m_MultiTeamMap => StoreManager.GetStore<TeamMatchStore>().Beh.BattleData.GetTeamMap();

	public Dictionary<EMultiTeamType, int> MultiTeamNumberMaxMap => m_MultiTeamNumberMaxMap;

	public void ReqEnterSingleMaterialDungeon(int dungeonId)
	{
		CSMultiCampaignStart cSMultiCampaignStart = ProtoFactory.Get<CSMultiCampaignStart>();
		cSMultiCampaignStart.dungeonId = (uint)dungeonId;
		cSMultiCampaignStart.sceneType = 12u;
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignCreate, cSMultiCampaignStart, null, isMask: false);
	}

	public void ReqEnterLevel(int levelId, EMultiTeamType teamType = EMultiTeamType.MultiBattle, int siteId = 0)
	{
		CSMultiCampaignStart cSMultiCampaignStart = ProtoFactory.Get<CSMultiCampaignStart>();
		cSMultiCampaignStart.dungeonId = (uint)levelId;
		m_MultiEnumChange.ChangeSystemToWorldEnum(teamType, out var worldType);
		cSMultiCampaignStart.sceneType = (uint)worldType;
		if (teamType == EMultiTeamType.MultiNest)
		{
			cSMultiCampaignStart.dungeonSite = (uint)siteId;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignCreate, cSMultiCampaignStart, null, isMask: false);
	}

	public void ReqCreateTeam(int levelId, WorldMapSceneType sceneType = WorldMapSceneType.WmstMultiCampaign)
	{
		if (m_IsMatching && m_CurMatchingLevelId > 0)
		{
			m_PendingCreateTeamLevelId = levelId;
			m_PendingCreateTeamSceneType = sceneType;
			ReqStartMatch(start: false, m_CurMatchingLevelId);
		}
		else
		{
			CSCreateMatchTeam cSCreateMatchTeam = ProtoFactory.Get<CSCreateMatchTeam>();
			cSCreateMatchTeam.dungeonId = (uint)levelId;
			cSCreateMatchTeam.sceneType = (uint)sceneType;
			NetManager.SendMessage(CSProtoIDType.CSProtoCreateMatchTeam, cSCreateMatchTeam, null, isMask: false);
		}
	}

	public void TryStopMatch()
	{
		if (GetIsMatchingState())
		{
			ReqStartMatch(start: false, 0);
		}
	}

	public void ReqStartMatch(bool start, int LevelId)
	{
		int num = 0;
		PlayBeginTime = 0L;
		foreach (KeyValuePair<int, string> item in m_PosToTimerNameMap)
		{
			if (m_MultiTeamTimer.IsTimerRunning(item.Value))
			{
				num++;
			}
		}
		if (num + GetTeamCurrentNum() >= 3)
		{
			return;
		}
		bool isMatching = m_IsMatching;
		m_IsMatching = start;
		VarList varList = VarList.Get();
		varList.AddBool(m_IsMatching);
		if (start)
		{
			if (isMatching && m_CurMatchingLevelId > 0 && m_CurMatchingLevelId != LevelId)
			{
				m_MultiTeamTimer.ClearTimer(MultiTeamConst.C_MATCH);
			}
			m_CurMatchingLevelId = LevelId;
			CSCreateMatchTeam cSCreateMatchTeam = ProtoFactory.Get<CSCreateMatchTeam>();
			cSCreateMatchTeam.dungeonId = (uint)LevelId;
			cSCreateMatchTeam.sceneType = 12u;
			NetManager.SendMessage(CSProtoIDType.CSProtoStartMatch, cSCreateMatchTeam, null, isMask: false);
		}
		else
		{
			m_CurMatchingLevelId = 0;
			NetManager.SendMessage(CSProtoIDType.CSProtoStopMatch, null, null, isMask: false);
		}
		foreach (KeyValuePair<int, MultTeamNumData> item2 in m_MultiTeamMap)
		{
			item2.Value.ChangeIsMatching(m_IsMatching);
		}
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamIsMatching, varList);
		if (!m_IsMatching)
		{
			m_MultiTeamTimer.ClearTimer(MultiTeamConst.C_MATCH);
		}
		m_MultiTeamMatchState.ChangeMatchState(m_IsMatching);
	}

	public void SyncStartMatch(bool status, uint reason)
	{
		SetIsMatchingState(status, reason);
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamMatchStateUpdate, VarList.Get().AddBool(status));
	}

	public void SetPlayMatchTime(ulong startMatchTime)
	{
		PlayBeginTime = ToBeginTime((long)startMatchTime);
	}

	public int GetPlayTimeLenSec()
	{
		if (PlayBeginTime == 0L)
		{
			return 0;
		}
		return Mathf.FloorToInt((float)((TimeUtility.NowMillisecond - (double)PlayBeginTime) * 0.0010000000474974513));
	}

	private long ToBeginTime(long starTime)
	{
		if (TimeUtility.NowMillisecond - (double)starTime >= 1000.0)
		{
			return starTime;
		}
		return (long)TimeUtility.NowMillisecond;
	}

	public void SetType(MatchTeamData team)
	{
		m_MultiEnumChange.ChangeWorldToSystemEnum((WorldMapSceneType)team.sceneType, out m_CurrentMultiTeamType);
	}

	public void SyncTeamNumberChange(MatchTeamData team, uint reason)
	{
		if (team == null)
		{
			return;
		}
		m_TmpAddIdList.Clear();
		for (int i = 0; i < team.members.Count; i++)
		{
			if (team.members.get_Item(i) != null && !IsTeamMember(team.members.get_Item(i).pid))
			{
				m_TmpAddIdList.Add((int)team.members.get_Item(i).pid);
			}
		}
		AddAllTeamData(team, reason);
		if (GetSelfData(out var data))
		{
			if (m_TmpAddIdList.Contains(data.PlayerId) && !data.IsLeader)
			{
				int teamLeaderPlayerId = GetTeamLeaderPlayerId();
				if (GetTeamDataByPlayerId(teamLeaderPlayerId, out var data2))
				{
					string value = TDWordsTable.GetValue("notice_pageMultiDungeonMatching_22");
					value = string.Format(value, data2.PlayerName);
					AzurWorld.FlymsgManager.ShowNormalMsg(value);
				}
			}
			else
			{
				for (int j = 0; j < m_TmpAddIdList.Count; j++)
				{
					if (m_TmpAddIdList.get_Item(j) != data.PlayerId && GetTeamDataByPlayerId(m_TmpAddIdList.get_Item(j), out var data3))
					{
						string value2 = TDWordsTable.GetValue("notice_pageMultiDungeonMatching_23");
						value2 = string.Format(value2, data3.PlayerName);
						AzurWorld.FlymsgManager.ShowNormalMsg(value2);
					}
				}
			}
			m_MultiTeamMatchState.Init(data.IsLeader);
		}
		SetNestTeamLimit(team.limit);
	}

	public void ReqStartReady()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoMatchedReady, null, null, isMask: false);
	}

	public void RspStartReady(int levelId, bool ret)
	{
	}

	public void SyncStartReady(int levelId, bool ready)
	{
		SetNeedReadyState(needReady: true);
	}

	public void ReqChangeReady(int pLayerId, bool ready)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (ready ? 1u : 0u);
		bool flag = true;
		if (ready)
		{
			List<int> value;
			using (AzurCollectionPool<List<int>, int>.Get(out value))
			{
				value.Add(70002);
				flag = AzurWorld.ConditionMgr.SafeQuickCheck(value);
			}
		}
		if (flag)
		{
			if (CheckTeamMemberReadyCond())
			{
				NetManager.SendMessage(CSProtoIDType.CSProtoReplyMatchedReady, cSUint, null, isMask: false);
			}
		}
		else
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("residual_code_multiteamaction_01"));
		}
	}

	public void RspChangeReady(int playerId, bool isReady)
	{
		if (TryGetTeamDatByPlayerId(playerId, out var data) && data.IsReady != isReady)
		{
			data.ChangeIsReady(isReady);
			VarList varList = VarList.Get();
			varList.AddInt(playerId);
			EventAdapter<EMultiTeamEvents>.instance?.Dispatch(EMultiTeamEvents.MultiTeamIsReady, varList);
			if (GetReadyCount() == GetTeamCount() && m_CurrentMultiTeamType == EMultiTeamType.MultiBattle && m_MultiTeamTimer.IsTimerRunning(MultiTeamConst.C_READY))
			{
				m_MultiTeamTimer.ClearTimer(MultiTeamConst.C_READY, immediateExecute: true);
			}
		}
	}

	public void SyncReadyChange(int playerId, int levelId, bool ready)
	{
	}

	public void ReqChangeLevelId(int levelId, bool isAsk, EMultiTeamType teamType, int siteId)
	{
		if (isAsk)
		{
			m_changeTargetAcceptMap.Clear();
			m_changeTargetAcceptMap.Add(GetTeamLeaderPlayerId(), value: true);
			targetDungeonId = levelId;
		}
		CSCreateMatchTeam cSCreateMatchTeam = ProtoFactory.Get<CSCreateMatchTeam>();
		cSCreateMatchTeam.dungeonId = (uint)levelId;
		m_enumChange.ChangeSystemToWorldEnum(teamType, out var worldType);
		cSCreateMatchTeam.sceneType = (uint)worldType;
		cSCreateMatchTeam.dungeonSite = 0u;
		if (teamType == EMultiTeamType.MultiNest)
		{
			cSCreateMatchTeam.dungeonSite = (uint)siteId;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoChangeDungeon, cSCreateMatchTeam, null, isMask: false);
	}

	public void RspChangeLevelId(int levelId, bool ask)
	{
	}

	public void SyncChangeLevelId(int levelId, bool ask)
	{
		VarList varList = VarList.Get();
		varList.AddInt(levelId);
		varList.AddBool(ask);
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamChangeTarget, varList);
		if (!ask)
		{
			ChangeCurrentLevelId(levelId);
			m_MultiTeamTimer.ClearTimer(MultiTeamConst.C_MATCH);
			if (GetSelfTeamData(out var data))
			{
				data.ChangeMatchTime(0uL);
			}
		}
	}

	public void ReqAcceptLevelChange(int playerId, bool accept)
	{
		ReplyChangeDungeon replyChangeDungeon = ProtoFactory.Get<ReplyChangeDungeon>();
		replyChangeDungeon.accept = accept;
		NetManager.SendMessage(CSProtoIDType.CSProtoReplyChangeDungeon, replyChangeDungeon, null, isMask: false);
	}

	public void RspAcceptLevelChange(int playerId, bool accept)
	{
		if (accept)
		{
			if (!m_changeTargetAcceptMap.ContainsKey(playerId))
			{
				m_changeTargetAcceptMap.Add(playerId, value: true);
			}
			if (m_changeTargetAcceptMap.Count == m_MultiTeamMap.Count)
			{
				ChangeDungeonSync changeDungeonSync = ProtoFactory.Get<ChangeDungeonSync>();
				changeDungeonSync.dungeonId = (uint)targetDungeonId;
				changeDungeonSync.ask = false;
				NetManager.SendMessage(CSProtoIDType.CSProtoChangeDungeon, changeDungeonSync, null, isMask: false);
			}
		}
	}

	public void SyncAcceptLevelChange(int levelId, bool ret)
	{
	}

	public void ReqInvitePlayer(int playerId, int position)
	{
		CSInviteJoin cSInviteJoin = ProtoFactory.Get<CSInviteJoin>();
		cSInviteJoin.pid = (uint)playerId;
		cSInviteJoin.position = (uint)position;
		cSInviteJoin.isQuit = false;
		cSInviteJoin.dungeonId = (uint)m_CurrentLevelId;
		NetManager.SendMessage(CSProtoIDType.CSProtoInviteJoin, cSInviteJoin, null, isMask: false);
		VarList varList = VarList.Get();
		varList.AddInt(position);
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiInviteFriend, varList);
	}

	public void ReqAcceptPlayer(ulong teamId, bool isAccepted)
	{
		CSReplyInviteJoin cSReplyInviteJoin = ProtoFactory.Get<CSReplyInviteJoin>();
		cSReplyInviteJoin.inviteId = teamId;
		cSReplyInviteJoin.isAccept = isAccepted;
		NetManager.SendMessage(CSProtoIDType.CSProtoReplyInviteJoin, cSReplyInviteJoin, null, isMask: false);
	}

	public void ReqExitTeam(bool isLeader, Action callback = null)
	{
		m_ExitTeamCallback = callback;
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (isLeader ? 1u : 0u);
		NetManager.SendMessage(CSProtoIDType.CSProtoLeaveMatchTeam, cSUint, null, isMask: false);
	}

	public void RspExitTeam(int levelId)
	{
	}

	public void ReqPlayerStateChange(EMultiTeamPlayerState state)
	{
	}

	public void ReqLeaderChange(int playerId)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)playerId;
		NetManager.SendMessage(CSProtoIDType.CSProtoMatchTeamChangeCaptain, cSUint, null, isMask: false);
	}

	public void RspLeaderChange(int playerId, bool ret)
	{
	}

	public void ReqTeamPlayerUIState(int stateUI)
	{
	}

	public void RspTeamPlayerUIState(int player, int stateUI)
	{
		if (TryGetTeamDatByPlayerId(player, out var data) && data.PlayerState != (EMultiTeamPlayerState)stateUI)
		{
			data.ChangePlayerState((EMultiTeamPlayerState)stateUI);
			VarList varList = VarList.Get();
			varList.AddInt(player);
			EventAdapter<EMultiTeamEvents>.instance?.Dispatch(EMultiTeamEvents.MultiTeamUIStateChange, varList);
		}
	}

	public void ReqTeamLike(uint[] m_tmp_player_ids)
	{
		CSPlayerLikeList cSPlayerLikeList = ProtoFactory.Get<CSPlayerLikeList>();
		cSPlayerLikeList.likePlayerIds = m_tmp_player_ids;
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignPlayerLikeList, cSPlayerLikeList, null, isMask: false);
	}

	public void SyncTeamLike(int playerId, uint[] likeTargetPlayerIds, WorldMapSceneType type)
	{
		UpdateLikeMap(playerId, likeTargetPlayerIds, type);
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamLikeChange);
		EventAdapter<ENestMultiCoopEvent>.instance.Dispatch(ENestMultiCoopEvent.SettlementLike);
	}

	public void KickOutTeam(int playerId)
	{
		CSKickOutMatchTeam cSKickOutMatchTeam = ProtoFactory.Get<CSKickOutMatchTeam>();
		cSKickOutMatchTeam.pid = (uint)playerId;
		NetManager.SendMessage(CSProtoIDType.CSProtoKickOutMatchTeam, cSKickOutMatchTeam, null, isMask: false);
	}

	public void ReqEnterTeam(int TeamId, MultiTeamApplySrc src = MultiTeamApplySrc.None)
	{
		EWorldType proxyType = AzurWorld.proxyCenter.curProxy.proxyType;
		if (proxyType == EWorldType.Dungeon || proxyType == EWorldType.KiboDuel || proxyType == EWorldType.MultiDungeon || proxyType == EWorldType.CulTrial || proxyType == EWorldType.NestCoop || proxyType == EWorldType.Rogue || proxyType == EWorldType.Abyss || AzurWorld.DungeonMgr.CheckIsInTeaching())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_cannot_goscene"));
			return;
		}
		CSTeamApplyEnter cSTeamApplyEnter = ProtoFactory.Get<CSTeamApplyEnter>();
		cSTeamApplyEnter.teamId = (uint)TeamId;
		cSTeamApplyEnter.src = (uint)src;
		NetManager.SendMessage(CSProtoIDType.CSProtoApplyEnterTeam, cSTeamApplyEnter, null, isMask: false);
	}

	public void ReqApproveTeam(ulong PLayerId)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)PLayerId;
		NetManager.SendMessage(CSProtoIDType.CSProtoApproveEnterTeam, cSUint, null, isMask: false);
	}

	public void PushTeamWord(int levelId, EMultiTeamType teamType = EMultiTeamType.MultiBattle)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(levelId);
		stringBuilder.Append(":");
		stringBuilder.Append(m_CurrentTeamId);
		stringBuilder.Append(":");
		string value = "";
		if (GetSelfData(out var data))
		{
			value = data.PlayerName;
		}
		stringBuilder.Append(value);
		string t = stringBuilder.ToString();
		int t2 = LuaShitManager.L_ChatStore.DoFunc<int>("getCurrentWorldChannelId");
		int num = 5;
		num = ((teamType != EMultiTeamType.MultiBattle) ? 6 : 5);
		LuaShitManager.L_ChatStore.DoAction("req_multiChatInfo", t2, 2, num, t, TDWordsTable.GetValue("residual_code_multiteamaction_02"));
	}

	public void ReqTeamUrge()
	{
	}

	public void RspTeamUrge(uint playerId, ulong endTime)
	{
		if (GetSelfTeamData(out var data) && GetTeamDataByPlayerId((int)playerId, out var data2))
		{
			if (data.IsLeader)
			{
				if (!UIManager.IsPageShowed("pageNestTeam"))
				{
					if (AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanShowMultiFlyMsg())
					{
						AzurWorld.FlymsgManager.Enqueue("multiTeamUrge_flyMsg", (playerId, data2.PlayerName));
					}
				}
				else
				{
					EventAdapter<EMultiTeamEvents>.instance?.Dispatch(EMultiTeamEvents.MultiTeamUrge);
				}
			}
			else
			{
				if (m_MultiTeamTimer.IsTimerRunning(MultiTeamConst.C_URGECD))
				{
					m_MultiTeamTimer.ClearTimer(MultiTeamConst.C_URGECD, immediateExecute: true);
				}
				if (m_MultiTeamUrgeData == null)
				{
					m_MultiTeamUrgeData = ClassManager.Get<MultiTeamUrgeData>();
				}
				m_MultiTeamUrgeData.startTime = TimeUtility.NowServer;
				m_MultiTeamUrgeData.endTime = endTime;
				m_MultiTeamUrgeData.playerId = playerId;
				int repeatCount = (int)((double)endTime - TimeUtility.NowServer) + 1;
				m_MultiTeamTimer.StartTimer(MultiTeamConst.C_URGECD, 1, (float time) =>
				{
					m_MultiTeamUrgeData.SetCurrentCd(time);
				}, () =>
				{
					ClassManager.Free(m_MultiTeamUrgeData);
					m_MultiTeamUrgeData = null;
					EventAdapter<EMultiTeamEvents>.instance?.Dispatch(EMultiTeamEvents.MultiTeamUrge);
				}, repeatCount, 0, isIncrement: true, immediateExecute: true);
				m_MultiTeamTimer.AddSelfRemoveTimer(MultiTeamConst.C_URGECD);
			}
			EventAdapter<EMultiTeamEvents>.instance?.Dispatch(EMultiTeamEvents.MultiTeamUrge);
		}
		else
		{
			MJLog.LogError("获取队伍数据失败 {0}", playerId);
		}
	}

	public void SyncTeamLoadingInfo(uint sceneTypeId, ulong teamId)
	{
		AzurWorld.MultiTeamMgr.NtfTeamLoading(sceneTypeId, teamId);
	}

	public void SyncCreateTeamFailed(CSMultiCampaignStart info)
	{
		AzurWorld.MultiTeamMgr.NtfCreateTeamFailed(info);
	}

	private void ChangeMultiTeamType(EMultiTeamType multiTeamType)
	{
		if (multiTeamType != m_CurrentMultiTeamType)
		{
			if (multiTeamType != EMultiTeamType.None)
			{
				ClearTeamData();
			}
			m_CurrentMultiTeamType = multiTeamType;
		}
	}

	private void ClearMultiTeamType()
	{
		m_CurrentMultiTeamType = EMultiTeamType.None;
	}

	private EMultiTeamType GetMultiTeamType()
	{
		return m_CurrentMultiTeamType;
	}

	private void ChangeLevelId(int levelId)
	{
		if (m_CurrentLevelId != levelId)
		{
			m_CurrentLevelId = levelId;
			EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamMemberUpdate);
		}
	}

	private void ChangeSiteId(int siteId)
	{
		if (m_CurrentSiteId != siteId)
		{
			m_CurrentSiteId = siteId;
			EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamMemberUpdate);
		}
	}

	public int GetLevelId()
	{
		return m_CurrentLevelId;
	}

	private int GetSiteId()
	{
		return m_CurrentSiteId;
	}

	private int GetMatchingLevelId()
	{
		return m_CurMatchingLevelId;
	}

	private void ClearLevelId()
	{
		m_CurrentLevelId = 0;
	}

	private bool AddTeamData(int Pos, MatchTeamMemberData NemberData, ulong matchStartTime)
	{
		if (Pos < 0 || NemberData == null)
		{
			MJLog.LogError("多人组队: 添加队伍信息失败, 位置:{0}或玩家ID:{1}错误", Pos, NemberData);
			return false;
		}
		_ = m_MultiTeamMap.Count;
		if (m_MultiTeamMap.TryGetValue(Pos, out var value))
		{
			AddTeamData(Pos, NemberData, matchStartTime, ref value);
		}
		else
		{
			value = ClassManager.Get<MultTeamNumData>();
			AddTeamData(Pos, NemberData, matchStartTime, ref value);
			m_MultiTeamMap.Add(value.TeamPos, value);
		}
		return true;
	}

	private void AddTeamData(int pos, MatchTeamMemberData netData, ulong startMatchTime, ref MultTeamNumData localData)
	{
		localData.ChangePlayerId((int)netData.pid);
		localData.ChangeTeamPos(pos);
		localData.ChangePlayerName(netData.name);
		localData.ChangeLevel((int)netData.lv);
		localData.ChangeMainHeroId((int)netData.controlHero);
		localData.ChangeMatchTime(startMatchTime);
		localData.ChangeNetState(ResolveDisplayPing(netData.pid, netData.ping));
		EMultiTeamPlayerState state = EMultiTeamPlayerState.InTeam;
		if (netData.uiStatus != 0)
		{
			state = (EMultiTeamPlayerState)netData.uiStatus;
		}
		localData.ChangePlayerState(state);
		localData.SetHeroList(netData.heros, netData.clothes, netData.wardrobe);
	}

	public int ResolveDisplayPing(uint playerId, uint fallbackPing)
	{
		bool num = AzurWorld.popperPartyMgr != null && AzurWorld.popperPartyMgr.IsInPopperPary();
		bool flag = AzurWorld.playerMgr != null;
		uint ping = 0u;
		bool flag2 = flag && AzurWorld.playerMgr.TryGetCampaignPing(playerId, out ping);
		if ((num & flag2) && ping != 0)
		{
			return (int)ping;
		}
		return (int)fallbackPing;
	}

	private bool RemoveTeamData(int Pos, bool IsEvent = true)
	{
		bool result = false;
		if (Pos < 0)
		{
			MJLog.LogError("多人组队: 删除队伍信息失败, 位置:{0}错误", Pos);
			return result;
		}
		ulong playerId = 0uL;
		if (m_MultiTeamMap.TryGetValue(Pos, out var value))
		{
			playerId = (ulong)value.PlayerId;
			ClassManager.Free(m_MultiTeamMap.get_Item(Pos));
			m_MultiTeamMap.Remove(Pos);
			result = true;
		}
		if (m_MultiTeamMap.Count == 0)
		{
			VarList varList = VarList.Get();
			varList.AddBool(value: false);
			EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamInOutTeam, varList);
			UIManager.Close<PageMultiTeam>();
			m_MultiTeamUIControl.Close();
			ClearTeamData();
			m_MultiTeamTimer.StopAllTimers();
			m_MultiTeamUIControl.Close();
		}
		m_TeamEndData?.RemovePlayer(playerId);
		if (IsEvent)
		{
			EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamMemberUpdate);
		}
		return result;
	}

	private void SortTeamData()
	{
		if (!GetTeamMaxNum(EMultiTeamType.MultiBattle, out var maxNum))
		{
			return;
		}
		List<MultTeamNumData> value;
		using (AzurCollectionPool<List<MultTeamNumData>, MultTeamNumData>.Get(out value))
		{
			for (int i = 0; i < maxNum; i++)
			{
				if (m_MultiTeamMap.ContainsKey(i))
				{
					value.Add(m_MultiTeamMap.get_Item(i));
				}
				else
				{
					value.Add(null);
				}
			}
			m_MultiTeamMap.Clear();
			int num = 0;
			for (int j = 0; j < value.Count; j++)
			{
				if (value.get_Item(j) != null)
				{
					m_MultiTeamMap.Add(num, value.get_Item(j));
					value.get_Item(j).ChangeTeamPos(num);
					num++;
				}
			}
		}
	}

	private void RemoveAllTeamData()
	{
		List<int> value;
		using (AzurCollectionPool<List<int>, int>.Get(out value))
		{
			foreach (KeyValuePair<int, MultTeamNumData> item in m_MultiTeamMap)
			{
				value.Add(item.Key);
			}
			foreach (int item2 in value)
			{
				RemoveTeamData(item2);
			}
		}
	}

	private bool GetTeamData(int Pos, out MultTeamNumData data)
	{
		return m_MultiTeamMap.TryGetValue(Pos, out data);
	}

	private bool GetTeamDataByPlayerId(int PlayerId, out MultTeamNumData data)
	{
		foreach (KeyValuePair<int, MultTeamNumData> item in m_MultiTeamMap)
		{
			if (item.Value.PlayerId == PlayerId)
			{
				data = item.Value;
				return true;
			}
		}
		data = null;
		return false;
	}

	private void GetTeamAllData(ref List<MultTeamNumData> dataList)
	{
		if (dataList == null)
		{
			dataList = new List<MultTeamNumData>();
		}
		if (!m_MultiTeamNumberMaxMap.TryGetValue(EMultiTeamType.MultiBattle, out var value))
		{
			return;
		}
		for (int i = 0; i < value; i++)
		{
			if (GetTeamData(i, out var data))
			{
				dataList.Add(data);
			}
		}
	}

	private bool GetSelfData(out MultTeamNumData data)
	{
		LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
		int myPlayerId = (int)AzurWorld.playerMgr.myPlayerId;
		return GetTeamDataByPlayerId(myPlayerId, out data);
	}

	private void ClearTeamData()
	{
		foreach (MultTeamNumData value in m_MultiTeamMap.Values)
		{
			if (value != null)
			{
				ClassManager.Free(value);
			}
		}
		m_MultiTeamMap.Clear();
		m_PlayerStates.Clear();
		m_PlayerStates.Add(EMultiTeamPlayerState.InWorld);
		RemoveAllTeamEnterData();
		ClearCurrentMultiTeamType();
		m_MultiTeamMatchState.Clear();
		ClearLevelId();
		m_IsMatching = false;
	}

	private bool GetTeamMaxNum(EMultiTeamType type, out int maxNum)
	{
		bool flag = m_MultiTeamNumberMaxMap.TryGetValue(type, out maxNum);
		if (!flag)
		{
			maxNum = 0;
		}
		return flag;
	}

	private int GetTeamCurrentNum()
	{
		int result = 0;
		if (m_MultiTeamMap != null)
		{
			result = m_MultiTeamMap.Count;
		}
		return result;
	}

	private int GetTeamReadyNum()
	{
		int num = 0;
		if (m_MultiTeamMap != null)
		{
			foreach (MultTeamNumData value in m_MultiTeamMap.Values)
			{
				if (value.IsReady || value.IsLeader)
				{
					num++;
				}
			}
		}
		return num;
	}

	private int GetPosByTime(int playerId, List<MatchTeamMemberData> data)
	{
		List<ulong> value;
		using (AzurCollectionPool<List<ulong>, ulong>.Get(out value))
		{
			foreach (MatchTeamMemberData datum in data)
			{
				value.Add(datum.pid);
			}
			int result = 0;
			value.Sort((ulong a, ulong b) => GetTimeByPlayerId(a, data).CompareTo(GetTimeByPlayerId(b, data)));
			for (int num = 0; num < value.Count; num++)
			{
				if (value.get_Item(num) == (ulong)playerId)
				{
					result = num;
					break;
				}
			}
			return result;
		}
	}

	private ulong GetTimeByPlayerId(ulong playerId, List<MatchTeamMemberData> data)
	{
		for (int i = 0; i < data.Count; i++)
		{
			if (data.get_Item(i).pid == playerId)
			{
				return data.get_Item(i).ts;
			}
		}
		return 0uL;
	}

	public override void Initialize()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnDungeonEntrustChestAcquire, OnDungeonEntrustChestSettle);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiDungeonTeamAttributeChange, UpdateHpAndMp);
		m_MultiTeamUIControl.Init();
	}

	public override void Clear()
	{
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiDungeonTeamAttributeChange, UpdateHpAndMp);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnDungeonEntrustChestAcquire, OnDungeonEntrustChestSettle);
		ClearTeamData();
		ClearMultiTeamType();
		ClearLevelId();
		m_LastKnownTeamLeaderPlayerId = 0;
		m_MultiLimitEntrust.ClearData();
		m_MultiTeamUIControl.Destroy();
		m_ExitTeamCallback = null;
	}

	public void ChangeCurrentMultiTeamType(EMultiTeamType newMultiTeamType)
	{
		ChangeMultiTeamType(newMultiTeamType);
	}

	public void SetEndTime(uint time)
	{
		m_EableEndTime = time;
	}

	public uint GetEndTime()
	{
		return m_EableEndTime;
	}

	public void ClearCurrentMultiTeamType()
	{
		ClearMultiTeamType();
	}

	public EMultiTeamType GetCurrentMultiTeamType()
	{
		return GetMultiTeamType();
	}

	public void ChangeCurrentLevelId(int levelId)
	{
		ChangeLevelId(levelId);
	}

	public void ChangeCurrentSiteId(int siteId)
	{
		ChangeSiteId(siteId);
	}

	public int GetCurrentLevelId()
	{
		return GetLevelId();
	}

	public int GetCurrentSiteId()
	{
		return GetSiteId();
	}

	public int GetCurrentMatchingLevelId()
	{
		return GetMatchingLevelId();
	}

	public void ClearCurrentLevelId()
	{
		ClearLevelId();
	}

	public int GetLastKnownTeamLeaderPlayerId()
	{
		return m_LastKnownTeamLeaderPlayerId;
	}

	public bool IsTeamMember(ulong playerId)
	{
		List<MultTeamNumData> value;
		using (UnityEngine.Rendering.ListPool<MultTeamNumData>.Get(out value))
		{
			GetTeamAllData(ref value);
			bool result = false;
			foreach (MultTeamNumData item in value)
			{
				if (item.PlayerId == (int)playerId)
				{
					result = true;
					break;
				}
			}
			return result;
		}
	}

	public void AddAllTeamData(MatchTeamData data, uint reason)
	{
		if (data != null)
		{
			SetTeamId((int)data.teamId);
			ChangeLevelId((int)data.dungeonId);
			ChangeSiteId((int)data.siteId);
			SetEndTime((uint)data.dungeonEndTime);
			m_LastKnownTeamLeaderPlayerId = (int)data.captain;
			List<int> value;
			using (UnityEngine.Rendering.ListPool<int>.Get(out value))
			{
				GetTeamMaxNum(EMultiTeamType.MultiBattle, out var maxNum);
				for (int i = 0; i < maxNum; i++)
				{
					value.Add(i);
				}
				int count = m_MultiTeamMap.Count;
				if (data.members != null)
				{
					foreach (MatchTeamMemberData member in data.members)
					{
						int posByTime = GetPosByTime((int)member.pid, data.members);
						AddTeamData(posByTime, member, data.matchStartTime);
						value.Remove(posByTime);
						AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>()?.CreateEndData(member.pid);
					}
				}
				foreach (int item in value)
				{
					TryRemoveTeamData(item, isEvent: false);
				}
				if (GetTeamDataByPlayerId((int)data.captain, out var data2))
				{
					data2.ChangeIsLeader(isLeader: true);
				}
				if (data.readyPlayers != null)
				{
					List<MultTeamNumData> value2;
					using (UnityEngine.Rendering.ListPool<MultTeamNumData>.Get(out value2))
					{
						GetTeamAllData(ref value2);
						foreach (MultTeamNumData item2 in value2)
						{
							MultTeamNumData data4;
							if (data.readyPlayers.Contains((uint)item2.PlayerId))
							{
								if (GetTeamDataByPlayerId(item2.PlayerId, out var data3))
								{
									data3.ChangeIsReady(isReady: true);
								}
							}
							else if (GetTeamDataByPlayerId(item2.PlayerId, out data4))
							{
								data4.ChangeIsReady(isReady: false);
							}
						}
					}
				}
				if (data.onlinePlayers != null)
				{
					List<MultTeamNumData> value3;
					using (UnityEngine.Rendering.ListPool<MultTeamNumData>.Get(out value3))
					{
						GetTeamAllData(ref value3);
						foreach (MultTeamNumData item3 in value3)
						{
							int playerId = item3.PlayerId;
							if (data.onlinePlayers.Contains((uint)playerId))
							{
								item3.SetOnLine(isOnLine: true);
							}
							else
							{
								item3.SetOnLine(isOnLine: false);
							}
						}
					}
				}
				if (count == 0 && m_MultiTeamMap.Count != 0 && reason != 1)
				{
					if (m_CurrentMultiTeamType == EMultiTeamType.MultiBattle)
					{
						if (!CheckTeamMemberReadyCond())
						{
							return;
						}
						VarList.Get().AddBool(value: true);
						UIManager.Open<PageMultiTeam>();
					}
					else if (m_CurrentMultiTeamType == EMultiTeamType.MultiNest && !CheckTeamMemberReadyCond())
					{
						return;
					}
				}
			}
		}
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamMemberUpdate);
	}

	public bool TryAddTeamData(int pos, MatchTeamMemberData data)
	{
		return AddTeamData(pos, data, 0uL);
	}

	public bool TryRemoveTeamData(int pos, bool isEvent = true)
	{
		return RemoveTeamData(pos, isEvent);
	}

	public bool TryGetTeamData(int pos, out MultTeamNumData data)
	{
		return GetTeamData(pos, out data);
	}

	public bool TryGetTeamDatByPlayerId(int playerId, out MultTeamNumData data)
	{
		return GetTeamDataByPlayerId(playerId, out data);
	}

	public void GetAllTeamData(ref List<MultTeamNumData> dataList)
	{
		GetTeamAllData(ref dataList);
	}

	public bool GetSelfTeamData(out MultTeamNumData data)
	{
		return GetSelfData(out data);
	}

	public bool TryGetCurrentTeamMaxNum(out int maxNum)
	{
		return GetTeamMaxNum(m_CurrentMultiTeamType, out maxNum);
	}

	public int GetTeamCount()
	{
		return GetTeamCurrentNum();
	}

	public int GetReadyCount()
	{
		return GetTeamReadyNum();
	}

	public bool TryGetTeamMaxNum(EMultiTeamType type, out int maxNum)
	{
		return GetTeamMaxNum(type, out maxNum);
	}

	public int GetTeamLeaderPlayerId()
	{
		foreach (MultTeamNumData value in m_MultiTeamMap.Values)
		{
			if (value.IsLeader)
			{
				return value.PlayerId;
			}
		}
		return 0;
	}

	public void ClearEndData()
	{
		m_LikeMap.Clear();
	}

	public void SetIsMatchingState(bool isMatching, uint reason)
	{
		bool isMatching2 = m_IsMatching;
		m_IsMatching = isMatching;
		VarList varList = VarList.Get();
		varList.AddBool(m_IsMatching);
		if (isMatching2 != m_IsMatching)
		{
			EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamIsMatching, varList);
		}
		if (!m_IsMatching)
		{
			m_MultiTeamTimer.ClearTimer(MultiTeamConst.C_MATCH);
			if (GetSelfTeamData(out var data))
			{
				data.ChangeMatchTime(0uL);
			}
			int pendingCreateTeamLevelId = m_PendingCreateTeamLevelId;
			WorldMapSceneType pendingCreateTeamSceneType = m_PendingCreateTeamSceneType;
			bool flag = pendingCreateTeamLevelId > 0;
			if (flag)
			{
				m_PendingCreateTeamLevelId = 0;
				m_PendingCreateTeamSceneType = WorldMapSceneType.WmstMultiCampaign;
			}
			else if (reason == 1)
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_pageMultiDungeonMatching_24"));
			}
			m_MultiTeamMatchState.ChangeMatchState(m_IsMatching);
			if (flag)
			{
				ReqCreateTeam(pendingCreateTeamLevelId, pendingCreateTeamSceneType);
			}
		}
		else
		{
			m_MultiTeamMatchState.ChangeMatchState(m_IsMatching);
		}
	}

	public bool GetIsMatchingState()
	{
		return m_IsMatching;
	}

	public void SetNeedReadyState(bool needReady)
	{
		if (m_NeedReady != needReady)
		{
			m_NeedReady = needReady;
			VarList.Get();
			EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamNeedReady);
		}
	}

	public bool GetNeedReadyState()
	{
		return m_NeedReady;
	}

	public bool CheckTeamPageOpenCond()
	{
		int condId = AzurWorld.ConditionMgr.CreateCond(new List<int> { 70001 }, null);
		if (!AzurWorld.ConditionMgr.CheckCond(condId))
		{
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
			if (cond != null)
			{
				WorldAdapter.ShowFlyMsg(cond.ShowMsg());
			}
			return false;
		}
		return true;
	}

	public bool CheckTeamMemberReadyCond()
	{
		int condId = AzurWorld.ConditionMgr.CreateCond(new List<int> { 70003 }, null);
		if (!AzurWorld.ConditionMgr.CheckCond(condId))
		{
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
			if (cond != null)
			{
				WorldAdapter.ShowFlyMsg(cond.ShowMsg());
			}
			return false;
		}
		return true;
	}

	public void SetEnterRedDot(bool redDot)
	{
		bool enterRedDot = m_EnterRedDot;
		m_EnterRedDot = redDot;
		if (enterRedDot != m_EnterRedDot)
		{
			VarList varList = VarList.Get();
			varList.AddBool(m_EnterRedDot);
			EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiEnterRedDot, varList);
		}
	}

	public void KickOutPlayerInDungeon(uint ts, uint delay)
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon)
		{
			DelayTipData delayTipData = ClassManager.Get<DelayTipData>();
			delayTipData.Delay = (int)delay;
			delayTipData.OnClose = ExitMultiDungeon;
			string value = TDWordsTable.GetValue("notice_MultiDungeon_Kicked");
			if (value != null)
			{
				int num = value.IndexOf("{}");
				delayTipData.Forward = value.Substring(0, num);
				delayTipData.Backward = value.Substring(num + 2);
				UIManager.Open<PageDelayTip>(delayTipData);
				UIManager.Close<PageCommonDungeonTimer>();
			}
			else
			{
				MJLog.LogError("notice_MultiDungeon_Kicked 在words表中没有配置", ELogModule.MultiTeam);
			}
		}
	}

	public bool GetEnterRedDot()
	{
		return m_EnterRedDot;
	}

	public void SetTeamId(int teamId)
	{
		m_CurrentTeamId = teamId;
	}

	public List<int> GetAllMemberId()
	{
		List<int> list = new List<int>();
		foreach (MultTeamNumData value in m_MultiTeamMap.Values)
		{
			list.Add(value.PlayerId);
		}
		return list;
	}

	public void ChangePlayerState(EMultiTeamPlayerState newPlayerState)
	{
		if (!m_PlayerStates.Contains(newPlayerState))
		{
			m_PlayerStates.Add(newPlayerState);
			ReqTeamPlayerUIState((int)newPlayerState);
		}
	}

	public void ClosePlayerState(EMultiTeamPlayerState newPlayerState)
	{
		if (m_PlayerStates.Contains(newPlayerState))
		{
			m_PlayerStates.Remove(newPlayerState);
			if (m_PlayerStates.Count == 0)
			{
				ReqTeamPlayerUIState(1);
				return;
			}
			List<EMultiTeamPlayerState> playerStates = m_PlayerStates;
			ReqTeamPlayerUIState((int)playerStates.get_Item(playerStates.Count - 1));
		}
	}

	public void DismissTeam()
	{
		bool num = GetSelfData(out var data) && data.IsLeader;
		int teamLeaderPlayerId = GetTeamLeaderPlayerId();
		string arg = (GetTeamDataByPlayerId(teamLeaderPlayerId, out var data2) ? data2.PlayerName : "null");
		RemoveAllTeamData();
		if (!num)
		{
			string value = TDWordsTable.GetValue("notice_pageMultiDungeonMatching_19");
			value = string.Format(value, arg);
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
		InvokeExitTeamCallBack();
	}

	public void CastReady()
	{
		if (GetSelfTeamData(out var _))
		{
			m_MultiTeamUIControl.Open();
		}
		m_MultiTeamMatchState.ChangeStartReaderState(isStartReader: true);
		m_MultiTeamTimer.StartTimer(MultiTeamConst.C_READY, 1, null, StopStartReadyCallBack, 30, 30, isIncrement: false, immediateExecute: true);
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamNeedReady);
	}

	private void StopStartReadyCallBack()
	{
		m_MultiTeamMatchState.ChangeStartReaderState(isStartReader: false);
		m_MultiTeamUIControl.Close();
	}

	public void LeaveTeam(int partId, int newCaptainId)
	{
		if (TryGetTeamDatByPlayerId(partId, out var data))
		{
			if ((int)LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId") == partId)
			{
				RemoveAllTeamData();
			}
			else
			{
				if (newCaptainId != 0)
				{
					data.ChangeIsLeader(isLeader: false);
					m_LastKnownTeamLeaderPlayerId = newCaptainId;
					if (TryGetTeamDatByPlayerId(newCaptainId, out var data2))
					{
						data2.ChangeIsLeader(isLeader: true);
					}
					string empty = string.Empty;
					empty = TDWordsTable.GetValue("notice_MultiDungeon_Transfer");
					empty = string.Format(empty, data2.PlayerName);
					AzurWorld.FlymsgManager.ShowNormalMsg(empty);
				}
				string playerName = data.PlayerName;
				RemoveTeamData(data.TeamPos);
				SortTeamData();
				EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamMemberUpdate);
				string value = TDWordsTable.GetValue("notice_pageMultiDungeonMatching_20");
				value = string.Format(value, playerName);
				AzurWorld.FlymsgManager.ShowNormalMsg(value);
				if (GetSelfTeamData(out var data3))
				{
					m_MultiTeamMatchState.Init(data3.IsLeader);
					m_MultiTeamMatchState.ChangeStartReaderState(isStartReader: false);
				}
			}
		}
		else
		{
			if (UIManager.IsPageShowed("pageMultiTeam"))
			{
				UIManager.Close<PageMultiTeam>();
			}
			if (UIManager.IsPageShowed("PageMultiTeamState"))
			{
				m_MultiTeamUIControl.Close();
			}
		}
		m_ExitTeamCallback?.Invoke();
		m_ExitTeamCallback = null;
	}

	public void InvokeExitTeamCallBack()
	{
		m_ExitTeamCallback?.Invoke();
		m_ExitTeamCallback = null;
	}

	public void KickPlayer(int playerId)
	{
		if (TryGetTeamDatByPlayerId(playerId, out var data))
		{
			if ((int)LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId") == playerId)
			{
				RemoveAllTeamData();
			}
			else
			{
				RemoveTeamData(data.TeamPos);
				SortTeamData();
			}
			EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamMemberUpdate);
		}
	}

	public void ChangeLeader(int playerId)
	{
		List<MultTeamNumData> value;
		using (UnityEngine.Rendering.ListPool<MultTeamNumData>.Get(out value))
		{
			GetAllTeamData(ref value);
			int num = 0;
			foreach (MultTeamNumData item in value)
			{
				if (item.IsLeader)
				{
					num = item.PlayerId;
					break;
				}
			}
			if (num != playerId)
			{
				bool flag = TryGetTeamDatByPlayerId(num, out var data);
				bool flag2 = TryGetTeamDatByPlayerId(playerId, out var data2);
				if (flag & flag2)
				{
					data2.ChangeIsLeader(isLeader: true);
					m_LastKnownTeamLeaderPlayerId = playerId;
					data.ChangeIsLeader(isLeader: false);
					EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamMemberUpdate);
					EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamLeaderChange);
					VarList varList = VarList.Get();
					varList.AddInt(playerId);
					EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamUIStateChange, varList);
					string empty = string.Empty;
					empty = TDWordsTable.GetValue("notice_MultiDungeon_Transfer");
					empty = string.Format(empty, data2.PlayerName);
					AzurWorld.FlymsgManager.ShowNormalMsg(empty);
					GetSelfTeamData(out var data3);
					m_MultiTeamMatchState.Init(data3.IsLeader);
					m_MultiTeamMatchState.ChangeStartReaderState(isStartReader: false);
				}
			}
		}
	}

	public bool IsShowBossHp()
	{
		return m_IsShowBoss;
	}

	public void SetShowBossHp(bool show)
	{
		m_IsShowBoss = show;
	}

	public int GetCurTeamUrgeCd()
	{
		if (m_MultiTeamUrgeData == null)
		{
			return 0;
		}
		return m_MultiTeamUrgeData.GetCurrentCd();
	}

	public void AddTeamData(ulong playerId, string name, int PrefixTitle, int suffixTitle, int level, int icon)
	{
		bool flag = false;
		foreach (TeamEnterData teamEnterDatum in m_TeamEnterData)
		{
			if (teamEnterDatum.PlayerId == playerId)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		TeamEnterData teamEnterData = ClassManager.Get<TeamEnterData>();
		teamEnterData.PlayerId = playerId;
		teamEnterData.PlayerName = name;
		teamEnterData.Prefix = PrefixTitle;
		teamEnterData.Suffix = suffixTitle;
		teamEnterData.PrefixTitle = TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetData(PrefixTitle).name.value;
		teamEnterData.suffixTitle = TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetData(suffixTitle).name.value;
		if ((PrefixTitle == 0 || PrefixTitle == 171000) && (suffixTitle == 0 || suffixTitle == 172000))
		{
			teamEnterData.AllTitle = teamEnterData.PrefixTitle;
		}
		else if (PrefixTitle == 0 || PrefixTitle == 171000)
		{
			teamEnterData.AllTitle = teamEnterData.suffixTitle;
		}
		else if (suffixTitle == 0 || suffixTitle == 172000)
		{
			teamEnterData.AllTitle = teamEnterData.PrefixTitle;
		}
		else
		{
			teamEnterData.AllTitle = teamEnterData.PrefixTitle + teamEnterData.suffixTitle;
		}
		teamEnterData.level = level;
		teamEnterData.Icon = string.Empty;
		m_TeamEnterData.Add(teamEnterData);
		PlayerQueryReq playerQueryReq = ProtoFactory.Get<PlayerQueryReq>();
		playerQueryReq.types = new uint[1];
		playerQueryReq.playerIds = new uint[1] { (uint)playerId };
		SetEnterRedDot(redDot: true);
		ulong id = playerId;
		LuaShitManager.L_FriendManager.DoAction<ulong, Action<string, Texture2D>>("getPlayerHeadTex", id, (string str, Texture2D tex) =>
		{
			if (string.IsNullOrEmpty(str))
			{
				Sprite sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f));
				if (GetEnterDataByPlayerId(id, out var data))
				{
					data.sprite = sprite;
				}
			}
			else
			{
				str = "Assets/ResourcesAssets/" + str;
				if (GetEnterDataByPlayerId(id, out var data2))
				{
					data2.Icon = str;
				}
			}
		});
	}

	private bool GetEnterDataByPlayerId(ulong playerId, out TeamEnterData data)
	{
		data = null;
		bool result = false;
		for (int i = 0; i < m_TeamEnterData.Count; i++)
		{
			if (m_TeamEnterData.get_Item(i).PlayerId == playerId)
			{
				data = m_TeamEnterData.get_Item(i);
				result = true;
				break;
			}
		}
		return result;
	}

	public void RemoveTeamData(ulong playerId)
	{
		foreach (TeamEnterData teamEnterDatum in m_TeamEnterData)
		{
			if (teamEnterDatum.PlayerId == playerId)
			{
				m_TeamEnterData.Remove(teamEnterDatum);
				ClassManager.Free(teamEnterDatum);
				break;
			}
		}
	}

	public void RemoveAllTeamEnterData()
	{
		foreach (TeamEnterData teamEnterDatum in m_TeamEnterData)
		{
			ClassManager.Free(teamEnterDatum);
		}
		m_TeamEnterData.Clear();
	}

	public bool TryGetEnterData(ref List<TeamEnterData> data)
	{
		if (m_TeamEnterData.Count == 0)
		{
			return false;
		}
		data.Clear();
		for (int num = m_TeamEnterData.Count - 1; num >= 0; num--)
		{
			data.Add(m_TeamEnterData.get_Item(num));
		}
		return true;
	}

	public ulong GetMvp()
	{
		return m_TeamEndData.m_MvpPlayerId;
	}

	public float GetScore(ulong playerId)
	{
		float value = 0f;
		m_TeamEndData.m_PLayerSourceMap?.TryGetValue(playerId, out value);
		return value;
	}

	public void SetMvp(ulong playerId)
	{
		m_TeamEndData.InitMvp(playerId);
	}

	public void SetScore(ulong playerId, float score, int level, int heroId, string name, int clothingId)
	{
		m_TeamEndData.AddPlayer(playerId, score, level, heroId, name, clothingId);
	}

	public void UpdateLikeMap(int playerId, uint[] likeTargetPlayerIds, WorldMapSceneType type)
	{
		if (likeTargetPlayerIds == null)
		{
			return;
		}
		if (!m_LikeMap.TryGetValue(playerId, out var value))
		{
			value = new List<int>();
			m_LikeMap.set_Item(playerId, value);
		}
		for (int i = 0; i < likeTargetPlayerIds.Length; i++)
		{
			value.Add((int)likeTargetPlayerIds[i]);
			if (type == WorldMapSceneType.WmstNestCoop && likeTargetPlayerIds[i] == AzurWorld.playerMgr.myPlayerId && AzurWorld.proxyCenter.curProxy.proxyType != EWorldType.NestCoop)
			{
				string value2 = TDWordsTable.GetValue("nestcoop_thumb_tips");
				KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
				int playerPos = store.GetPlayerPos(playerId);
				MatchTeamMemberData nestTeamMemberData = store.GetNestTeamMemberData(playerPos);
				if (!string.IsNullOrEmpty(value2))
				{
					WorldAdapter.ShowFlyMsg(string.Format(value2, nestTeamMemberData.name));
				}
			}
		}
	}

	public int GetPlayerGetLikeNumber(ulong playerId)
	{
		int num = 0;
		foreach (KeyValuePair<int, List<int>> item in m_LikeMap)
		{
			foreach (int item2 in item.Value)
			{
				if (item2 == (int)playerId)
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool TryGetIsLike(int otherPlayeId)
	{
		if (otherPlayeId == 0)
		{
			return false;
		}
		int key = (int)LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
		if (m_LikeMap.TryGetValue(key, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i) == otherPlayeId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void CheckPageMultiTeamFormation(int playerId)
	{
		MultiTeamUIData multiTeamUIData = ClassManager.Get<MultiTeamUIData>();
		multiTeamUIData.List.Clear();
		if (TryGetTeamDatByPlayerId(playerId, out var data))
		{
			for (int i = 0; i < data.Heroes.Count; i++)
			{
				multiTeamUIData.List.Add(new MultiTeamSingleData
				{
					HeroID = data.Heroes.get_Item(i).HeroId,
					ClothingId = data.Heroes.get_Item(i).ClothingId,
					PetID = data.Heroes.get_Item(i).KiboId,
					PetSpecial = data.Heroes.get_Item(i).KiboSpecial,
					PetStarColorId = data.Heroes.get_Item(i).KiboStarColorId,
					IsFlash = data.Heroes.get_Item(i).KiboIsFlashed,
					clothesInfo = data.Heroes.get_Item(i).clothesInfo,
					wardrobe = data.Heroes.get_Item(i).wardrobe
				});
			}
			UIManager.Open<PageMultiTeamFormation>(multiTeamUIData);
			ClassManager.Free(multiTeamUIData);
		}
	}

	private void SetNestTeamLimit(MatchTeamLimitData limit)
	{
		if (limit != null)
		{
			m_NestTeamSetting.ChangeSrcLimit((int)limit.src);
			m_NestTeamSetting.ChangeLevelLimit((int)limit.lv);
		}
	}

	public int GetNestTeamSettingSrc()
	{
		return m_NestTeamSetting.src;
	}

	public int GetNestTeamSettingLevelLimit()
	{
		return m_NestTeamSetting.limitLevel;
	}

	public string GetPlayerIcon(bool isMale, bool IsBig)
	{
		string result = string.Empty;
		if (isMale & IsBig)
		{
			result = "Assets/ResourcesAssets/UI/Texture/Mod/default_malehead2.png";
		}
		else if (isMale && !IsBig)
		{
			result = "Assets/ResourcesAssets/UI/Texture/Mod/default_malehead1.png";
		}
		else if (!isMale & IsBig)
		{
			result = "Assets/ResourcesAssets/UI/Texture/Mod/default_femalehead2.png";
		}
		else if (!isMale && !IsBig)
		{
			result = "Assets/ResourcesAssets/UI/Texture/Mod/default_femalehead1.png";
		}
		return result;
	}

	public void GetPlayerIcon(ulong playerId, int type, Action<Texture2D> callback, int heroId)
	{
		LuaShitManager.L_FriendManager.DoAction<ulong, int, Action<Texture2D>, int, Action<LuaTable>>("loadHeroHeadTexTimeLater", playerId, type, callback, heroId, null);
	}

	public void GetPlayerIconData(ulong playerId, int type, Action<Texture2D> callback, int heroId, Action<LuaTable> databack)
	{
		LuaShitManager.L_FriendManager.DoAction("loadHeroHeadTexTimeLater", playerId, type, callback, heroId, databack);
	}

	public string GetPlayerIconUrl(ulong playerId, int type, int heroId)
	{
		return LuaShitManager.L_FriendManager.DoFunc<ulong, int, int, string>("getloadHeroHeadTexUrl", playerId, type, heroId);
	}

	private void OnDungeonEntrustChestSettle(EWorldEvent id, VarList args)
	{
	}

	public void UpdateHpAndMp(EMultiTeamEvents id, VarList varList)
	{
		if (AzurWorld.MultipleDungeonMgr.CurBattleAdapter.GetMatchType() == MatchType.TeamMatch)
		{
			return;
		}
		long num = varList.GetLong(0);
		float newHp = varList.GetFloat(1);
		float newEnergy = varList.GetFloat(2);
		int damage = varList.GetInt(3);
		int bossDamage = varList.GetInt(6);
		if (!TryGetTeamDatByPlayerId((int)num, out var data))
		{
			return;
		}
		foreach (KeyValuePair<int, TeamFormationData> hero in data.Heroes)
		{
			if (hero.Value.HeroId == data.MainHeroPos)
			{
				hero.Value.ChangeHp(newHp);
				hero.Value.ChangeEnergy(newEnergy);
			}
		}
		data.ChangeDamage(damage);
		data.ChangeBossDamage(bossDamage);
	}

	private void OnPageClosed(EUIStatus status, VarList args)
	{
	}

	private void ExitMultiDungeon()
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon)
		{
			AzurWorld.MultipleDungeonMgr.QuitDungeon();
		}
	}
}
