using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;
using Protocal.Scene;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ReportStore : BaseStore
{
	private const int DEFAULT_REPORT_DESC_LIMIT = 150;

	private const string REPORT_DESC_LIMIT_KEY = "REPORT_USER_NUM";

	private const string REPORT_COOLDOWN_KEY = "REPORT_COOLDOWN";

	private const string REPORT_COOLDOWN_TIP_KEY = "notice_complain_02";

	private float _reportCooldownSeconds = 180f;

	private readonly Dictionary<EComplainType, float> m_lastReportTimeByType = new Dictionary<EComplainType, float>();

	public static ReportStore GetStore()
	{
		return StoreManager.GetStore<ReportStore>();
	}

	public override void Initialize()
	{
		m_lastReportTimeByType.Clear();
		if (int.TryParse(WorldAdapter.GetGameTblData("REPORT_COOLDOWN"), out var result))
		{
			_reportCooldownSeconds = result;
		}
	}

	public override void Clear()
	{
		m_lastReportTimeByType.Clear();
	}

	public void TryOpenReportPlayerBox(LuaTable table)
	{
		PageReportParams param = BuildPageParams(table);
		TryOpenReportPlayerBox(param);
	}

	public void TryOpenReportPlayerMultipleBox(List<string> reportObjects, EComplainType reportType, List<uint> playerIds = null, List<ulong> kiboGuids = null)
	{
		if (!IsReportTypeEnabled(reportType))
		{
			return;
		}
		if (IsReportInCooldown(reportType))
		{
			ShowReportCooldownTip();
			return;
		}
		PageReportParams pageReportParams = new PageReportParams
		{
			ReportType = reportType
		};
		if (playerIds != null)
		{
			pageReportParams.PlayerIds.AddRange(playerIds);
		}
		if (kiboGuids != null)
		{
			pageReportParams.KiboGuids.AddRange(kiboGuids);
		}
		pageReportParams.ReportObjects.AddRange(reportObjects);
		UIManager.Open("PageReportPlayerMultiple", pageReportParams);
	}

	public void TryOpenKiboDuelReportBox()
	{
		List<string> reportObjects = new List<string>();
		List<uint> list = new List<uint>();
		List<ulong> kiboGuids = new List<ulong>();
		FillKiboDuelReportParams(reportObjects, list, kiboGuids);
		if (list.Count > 0)
		{
			TryOpenReportPlayerMultipleBox(reportObjects, EComplainType.KiBoDuel, list, kiboGuids);
		}
	}

	public void TryOpenNestCoopReportBox(List<NestSettlementPlayerData> playerData = null, EComplainType reportType = EComplainType.CrisisHunt)
	{
		List<string> reportObjects = new List<string>();
		List<uint> playerIds = new List<uint>();
		if (TryBuildNestCoopReportParams(playerData, reportObjects, playerIds))
		{
			TryOpenReportPlayerMultipleBox(reportObjects, reportType, playerIds);
		}
	}

	public void TryOpenMultiBattleReportBox()
	{
		List<string> reportObjects = new List<string>();
		List<uint> list = new List<uint>();
		FillTeamReportParamsByTeamData(reportObjects, list);
		if (list.Count > 0)
		{
			TryOpenReportPlayerMultipleBox(reportObjects, GetMultiBattleReportType(), list);
		}
	}

	public void TryOpenMultiBattleReportBox(List<SettlementTeamMember> settlementMembers)
	{
		if (settlementMembers != null && settlementMembers.Count > 0)
		{
			List<string> reportObjects = new List<string>(settlementMembers.Count);
			List<uint> list = new List<uint>(settlementMembers.Count);
			FillTeamReportParamsBySettlementMembers(reportObjects, list, settlementMembers);
			if (list.Count > 0)
			{
				TryOpenReportPlayerMultipleBox(reportObjects, GetMultiBattleReportType(), list);
			}
		}
	}

	public void TryOpenMultiBattleReportBox(TeamEndData teamEndData)
	{
		if (teamEndData != null && teamEndData.m_PLayerSourceMap.Count > 0)
		{
			List<string> reportObjects = new List<string>(teamEndData.m_PLayerSourceMap.Count);
			List<uint> list = new List<uint>(teamEndData.m_PLayerSourceMap.Count);
			FillTeamReportParamsByTeamEndData(reportObjects, list, teamEndData);
			if (list.Count > 0)
			{
				TryOpenReportPlayerMultipleBox(reportObjects, GetMultiBattleReportType(), list);
			}
		}
	}

	public void ReqReportOnPlayers(PageReportParams reportParams, Action<int> callback)
	{
		CSReportOnPlayer cSReportOnPlayer = ProtoFactory.Get<CSReportOnPlayer>();
		cSReportOnPlayer.playerIDs = reportParams.PlayerIds.ToArray();
		cSReportOnPlayer.reportID = (uint)reportParams.ReportType;
		cSReportOnPlayer.reportEntryID = reportParams.ReportEntryId;
		cSReportOnPlayer.reason = reportParams.ReportText ?? string.Empty;
		if (reportParams.ReportType == EComplainType.Chat)
		{
			cSReportOnPlayer.specialData = reportParams.SpecialData ?? string.Empty;
		}
		if (reportParams.ReportType == EComplainType.KiBoDuel)
		{
			cSReportOnPlayer.kiboGuids = reportParams.KiboGuids.ToArray();
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoReportOnPlayer, cSReportOnPlayer, (int errorCode, object _) =>
		{
			callback?.Invoke(errorCode);
		});
	}

	public void RecordReportSuccess(EComplainType reportType)
	{
		m_lastReportTimeByType.set_Item(reportType, Time.realtimeSinceStartup);
	}

	public bool IsReportInCooldown(EComplainType reportType)
	{
		if (m_lastReportTimeByType.TryGetValue(reportType, out var value))
		{
			return Time.realtimeSinceStartup - value < _reportCooldownSeconds;
		}
		return false;
	}

	public void ShowReportCooldownTip()
	{
		AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("notice_complain_02"));
	}

	public bool IsReportTypeEnabled(EComplainType reportType)
	{
		TDComplainType data = TDBaseTable<TDComplainTypeTable, TDComplainType, int>.GetData((int)reportType);
		if (data != null)
		{
			return data.isShow;
		}
		return false;
	}

	public bool IsReportTypeEnabledById(int reportType)
	{
		return IsReportTypeEnabled((EComplainType)reportType);
	}

	public bool IsKiboDuelReportEnabled()
	{
		if (!IsReportTypeEnabled(EComplainType.KiBoDuel))
		{
			return false;
		}
		List<string> reportObjects = new List<string>();
		List<uint> list = new List<uint>();
		List<ulong> kiboGuids = new List<ulong>();
		FillKiboDuelReportParams(reportObjects, list, kiboGuids);
		return list.Count > 0;
	}

	public bool IsNestCoopReportEnabled(List<NestSettlementPlayerData> playerData = null, EComplainType reportType = EComplainType.CrisisHunt)
	{
		if (!IsReportTypeEnabled(reportType))
		{
			return false;
		}
		List<string> reportObjects = new List<string>();
		List<uint> playerIds = new List<uint>();
		return TryBuildNestCoopReportParams(playerData, reportObjects, playerIds);
	}

	public bool IsMultiBattleReportEnabled()
	{
		if (!IsReportTypeEnabled(GetMultiBattleReportType()))
		{
			return false;
		}
		List<string> reportObjects = new List<string>();
		List<uint> list = new List<uint>();
		FillTeamReportParamsByTeamData(reportObjects, list);
		return list.Count > 0;
	}

	public bool IsMultiBattleReportEnabled(List<SettlementTeamMember> settlementMembers)
	{
		if (IsReportTypeEnabled(GetMultiBattleReportType()))
		{
			return HasReportPlayer(settlementMembers);
		}
		return false;
	}

	public bool IsMultiBattleReportEnabled(TeamEndData teamEndData)
	{
		if (IsReportTypeEnabled(GetMultiBattleReportType()))
		{
			return HasReportPlayer(teamEndData);
		}
		return false;
	}

	private static EComplainType GetMultiBattleReportType()
	{
		if (AzurWorld.DungeonEntrustManager.store.GetCurChallengeType() != EDungeonEntrustChallengeType.MultiCrisiscrusade)
		{
			return EComplainType.Rogue;
		}
		return EComplainType.CrisisHunt;
	}

	public static void FillReasonEntryIds(List<int> reasonEntryIds, EComplainType reportType)
	{
		TDComplainType data = TDBaseTable<TDComplainTypeTable, TDComplainType, int>.GetData((int)reportType);
		if (!(data == null))
		{
			reasonEntryIds.AddRange(data.reportEntryID);
		}
	}

	public static string GetReasonName(int entryId)
	{
		TDComplainEntry data = TDBaseTable<TDComplainEntryTable, TDComplainEntry, int>.GetData(entryId);
		if (!(data == null))
		{
			return data.entryName.value;
		}
		return string.Empty;
	}

	public static int GetReportDescLimit()
	{
		if (int.TryParse(WorldAdapter.GetGameTblData("REPORT_USER_NUM", 150.ToString()), out var result))
		{
			return result;
		}
		return 150;
	}

	private PageReportParams BuildPageParams(LuaTable table)
	{
		EComplainType eComplainType = (EComplainType)ReadInt(table, "reportType");
		PageReportParams pageReportParams = new PageReportParams
		{
			ReportType = ((eComplainType == 0) ? EComplainType.Player : eComplainType),
			CancelCallback = ReadAction(table, "cancelCallback"),
			CloseCallback = ReadAction(table, "closeCallback"),
			SpecialData = ReadString(table, "specialData")
		};
		uint num = ReadUint(table, "pid");
		if (num != 0)
		{
			pageReportParams.PlayerIds.Add(num);
		}
		string text = ReadString(table, "name");
		if (!string.IsNullOrEmpty(text))
		{
			pageReportParams.ReportObjects.Add(text);
		}
		ReadLuaPlayerIds(table, pageReportParams.PlayerIds);
		ReadLuaReportObjects(table, pageReportParams.ReportObjects);
		return pageReportParams;
	}

	private void TryOpenReportPlayerBox(PageReportParams param)
	{
		if (IsReportTypeEnabled(param.ReportType))
		{
			if (IsReportInCooldown(param.ReportType))
			{
				ShowReportCooldownTip();
			}
			else
			{
				UIManager.Open("PageReportPlayerSingle", param);
			}
		}
	}

	private void FillKiboDuelReportParams(List<string> reportObjects, List<uint> playerIds, List<ulong> kiboGuids)
	{
		if (!AzurWorld.KiboArenaSystemMgr.isInArena || AzurWorld.KiboArenaSystemMgr.isPVE)
		{
			return;
		}
		kiboGuids.AddRange(StoreManager.GetStore<KiboArenaStore>().allEnemyPetGuid);
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		foreach (KiboDuelPVPPlayerInfo playerInfo in AzurWorld.KiboDuelArenaMgr.playerInfos)
		{
			uint playerId = playerInfo.playerId;
			if (playerId != 0 && playerId != myPlayerId)
			{
				playerIds.Add(playerId);
				reportObjects.Add(playerInfo.name);
			}
		}
	}

	private bool TryBuildNestCoopReportParams(List<NestSettlementPlayerData> playerData, List<string> reportObjects, List<uint> playerIds)
	{
		if (playerData != null)
		{
			foreach (NestSettlementPlayerData playerDatum in playerData)
			{
				ulong playerId = playerDatum.PlayerId;
				if (playerId != 0L && !playerDatum.IsSelf && !playerDatum.isNpc)
				{
					playerIds.Add(Convert.ToUInt32(playerId));
					reportObjects.Add(playerDatum.Name);
				}
			}
		}
		if (playerData == null)
		{
			FillTeamReportParamsByTeamData(reportObjects, playerIds);
		}
		return playerIds.Count > 0;
	}

	private void FillTeamReportParamsByTeamData(List<string> reportObjects, List<uint> playerIds)
	{
		List<MultTeamNumData> dataList = new List<MultTeamNumData>();
		StoreManager.GetStore<MultiTeamStore>().GetAllTeamData(ref dataList);
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		foreach (MultTeamNumData item in dataList)
		{
			int playerId = item.PlayerId;
			if (playerId > 0)
			{
				uint num = Convert.ToUInt32(playerId);
				if (num != myPlayerId)
				{
					playerIds.Add(num);
					reportObjects.Add(item.PlayerName);
				}
			}
		}
	}

	private void FillTeamReportParamsBySettlementMembers(List<string> reportObjects, List<uint> playerIds, List<SettlementTeamMember> settlementMembers)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		for (int i = 0; i < settlementMembers.Count; i++)
		{
			InitMapMember teamMember = settlementMembers.get_Item(i).teamMember;
			uint pid = teamMember.pid;
			if (pid != 0 && pid != myPlayerId)
			{
				playerIds.Add(pid);
				reportObjects.Add(teamMember.data.name);
			}
		}
	}

	private void FillTeamReportParamsByTeamEndData(List<string> reportObjects, List<uint> playerIds, TeamEndData teamEndData)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		foreach (KeyValuePair<ulong, float> item in teamEndData.m_PLayerSourceMap)
		{
			ulong key = item.Key;
			if (key != 0L && key != myPlayerId && teamEndData.m_HeroNames.TryGetValue(key, out var value))
			{
				playerIds.Add(Convert.ToUInt32(key));
				reportObjects.Add(value);
			}
		}
	}

	private bool HasReportPlayer(List<SettlementTeamMember> settlementMembers)
	{
		if (settlementMembers == null || settlementMembers.Count <= 0)
		{
			return false;
		}
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		for (int i = 0; i < settlementMembers.Count; i++)
		{
			uint pid = settlementMembers.get_Item(i).teamMember.pid;
			if (pid != 0 && pid != myPlayerId)
			{
				return true;
			}
		}
		return false;
	}

	private bool HasReportPlayer(TeamEndData teamEndData)
	{
		if (teamEndData == null || teamEndData.m_PLayerSourceMap.Count <= 0)
		{
			return false;
		}
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		foreach (KeyValuePair<ulong, float> item in teamEndData.m_PLayerSourceMap)
		{
			ulong key = item.Key;
			if (key != 0L && key != myPlayerId)
			{
				return true;
			}
		}
		return false;
	}

	private void ReadLuaReportObjects(LuaTable table, List<string> reportObjects)
	{
		if (table != null && table.ContainsKey("reportObjects"))
		{
			table.Get<LuaTable>("reportObjects")?.ForEach((int _, string reportObject) =>
			{
				reportObjects.Add(reportObject);
			});
		}
	}

	private void ReadLuaPlayerIds(LuaTable table, List<uint> playerIds)
	{
		if (table != null && table.ContainsKey("playerIds"))
		{
			table.Get<LuaTable>("playerIds")?.ForEach((int _, double playerId) =>
			{
				playerIds.Add(Convert.ToUInt32(playerId));
			});
		}
	}

	private int ReadInt(LuaTable table, string key)
	{
		if (table == null || !table.ContainsKey(key))
		{
			return 0;
		}
		return Convert.ToInt32(table.Get<double>(key));
	}

	private uint ReadUint(LuaTable table, string key)
	{
		if (table == null || !table.ContainsKey(key))
		{
			return 0u;
		}
		return Convert.ToUInt32(table.Get<double>(key));
	}

	private string ReadString(LuaTable table, string key)
	{
		if (table == null || !table.ContainsKey(key))
		{
			return string.Empty;
		}
		return table.Get<string>(key);
	}

	private Action ReadAction(LuaTable table, string key)
	{
		if (table == null || !table.ContainsKey(key))
		{
			return null;
		}
		return table.Get<Action>(key);
	}
}
