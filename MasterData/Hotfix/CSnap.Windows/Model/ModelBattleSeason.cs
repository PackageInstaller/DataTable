#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg;
using cfg.common;

namespace Model;

public class ModelBattleSeason : ModelBase
{
	private int _curSeasonId;

	private int _userMaxDan;

	private int _maxDanId;

	private int _endSettleSeasonId;

	private int _startSettleSeasonId;

	private int _startSettleDan;

	private int _endSettleDan;

	private List<SeasonModeBaseInfo> _listCurSeasonInfo = new List<SeasonModeBaseInfo>();

	private List<SeasonModeInfo> _listAllSeasonInfo = new List<SeasonModeInfo>();

	public int CurSeasonId
	{
		get
		{
			if (_curSeasonId == 0)
			{
				Tables tables = PbConfigManager.GetTables();
				long serverTimeStampMs = Util.GetServerTimeStampMs();
				foreach (LadderTime data in tables.TbLadderTime.DataList)
				{
					long num = Util.TBConvertToUnixTimestampMs(data.StartTime, isLocalTime: true);
					long num2 = Util.TBConvertToUnixTimestampMs(data.EndTime, isLocalTime: true);
					if (serverTimeStampMs >= num && serverTimeStampMs <= num2)
					{
						_curSeasonId = data.ID;
						break;
					}
				}
			}
			return _curSeasonId;
		}
	}

	public int MaxDanId
	{
		get
		{
			if (_maxDanId == 0)
			{
				Tables tables = PbConfigManager.GetTables();
				int curSeasonId = CurSeasonId;
				int num = 0;
				LadderTier ladderTier = null;
				foreach (LadderTier data in tables.TbLadderTier.DataList)
				{
					if (data.SeasonID == curSeasonId && data.ScoreRange.Count > 1 && data.ScoreRange.get_Item(1) >= num)
					{
						num = data.ScoreRange.get_Item(1);
						ladderTier = data;
					}
				}
				if (ladderTier != null)
				{
					_maxDanId = ladderTier.ID;
				}
			}
			return _maxDanId;
		}
	}

	public int UserMaxDan
	{
		get
		{
			if (_userMaxDan == 0)
			{
				ModelConfig model = ModelFacade4All.GetModel<ModelConfig>();
				SeasonModeInfo seasonModeInfo = GetSeasonModeInfo(CurSeasonId, model.LobbyRankModeId);
				if (seasonModeInfo != null)
				{
					_userMaxDan = seasonModeInfo.MaxDan;
				}
			}
			return _userMaxDan;
		}
	}

	public bool IsCurLadderStart
	{
		get
		{
			LadderTime ladderTime = PbConfigManager.GetTables().TbLadderTime.Get(CurSeasonId);
			if (ladderTime != null)
			{
				long serverTimeStamp = Util.GetServerTimeStamp();
				long num = 0L;
				num = ((!string.IsNullOrEmpty(ladderTime.LadderStartTime)) ? Util.TBConvertToUnixTimestampMs(ladderTime.LadderStartTime, isLocalTime: true) : Util.TBConvertToUnixTimestampMs(ladderTime.StartTime, isLocalTime: true));
				return serverTimeStamp >= num;
			}
			return false;
		}
	}

	public bool IsCurLadderFinish
	{
		get
		{
			LadderTime ladderTime = PbConfigManager.GetTables().TbLadderTime.Get(CurSeasonId);
			if (ladderTime != null)
			{
				long serverTimeStamp = Util.GetServerTimeStamp();
				long num = 0L;
				num = ((!string.IsNullOrEmpty(ladderTime.LadderEndTime)) ? Util.TBConvertToUnixTimestampMs(ladderTime.LadderEndTime, isLocalTime: true) : Util.TBConvertToUnixTimestampMs(ladderTime.EndTime, isLocalTime: true));
				return serverTimeStamp >= num;
			}
			return true;
		}
	}

	public int EndSettleSeasonId => _endSettleSeasonId;

	public int StartSettleSeasonId => _startSettleSeasonId;

	public int StartSettleDan => _startSettleDan;

	public int EndSettleDan => _endSettleDan;

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_SeasonModeLoginInfo), On_SC_SeasonModeLogIn);
		BindServerMessage(typeof(SC_GetSeasonModeInfo), On_SC_GetSeasonModeInfo);
		BindServerMessage(typeof(SC_SeasonSettleInfo), On_SC_SeasonSettleInfo);
		BindServerMessage(typeof(SC_GainLadderTierReward), On_SC_GainLadderTierReward);
		BindServerMessage(typeof(SC_ConfirmSeasonSettlement), On_SC_ConfirmSeasonSettlement);
		BindServerMessage(typeof(SC_QueryTargetSeasonStatistic), On_SC_QueryTargetSeasonStatistic);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_SeasonModeLoginInfo), On_SC_SeasonModeLogIn);
		UnbindServerMessage(typeof(SC_GetSeasonModeInfo), On_SC_GetSeasonModeInfo);
		UnbindServerMessage(typeof(SC_SeasonSettleInfo), On_SC_SeasonSettleInfo);
		UnbindServerMessage(typeof(SC_GainLadderTierReward), On_SC_GainLadderTierReward);
		UnbindServerMessage(typeof(SC_ConfirmSeasonSettlement), On_SC_ConfirmSeasonSettlement);
		UnbindServerMessage(typeof(SC_QueryTargetSeasonStatistic), On_SC_QueryTargetSeasonStatistic);
	}

	protected override void OnReset()
	{
		ClearModeSeasonInfo();
		_listCurSeasonInfo.Clear();
		_curSeasonId = (_endSettleSeasonId = (_startSettleSeasonId = 0));
		_maxDanId = 0;
		_userMaxDan = 0;
	}

	private void ClearModeSeasonInfo()
	{
		_listAllSeasonInfo.Clear();
		_listCurSeasonInfo.Clear();
	}

	public long GetModelScore(int lobbyGameModeId)
	{
		foreach (SeasonModeBaseInfo item in _listCurSeasonInfo)
		{
			if (item.LobbyModeId == lobbyGameModeId)
			{
				return item.Score;
			}
		}
		return 0L;
	}

	public long GetRankModeScore()
	{
		ModelConfig model = ModelFacade4All.GetModel<ModelConfig>();
		return GetModelScore(model.LobbyRankModeId);
	}

	public int GetCurDan()
	{
		long rankModeScore = GetRankModeScore();
		Tables tables = PbConfigManager.GetTables();
		int result = 0;
		foreach (LadderTier data in tables.TbLadderTier.DataList)
		{
			if (data.SeasonID == CurSeasonId && data.ScoreRange.Count >= 2 && rankModeScore >= data.ScoreRange.get_Item(0))
			{
				result = data.ID;
			}
		}
		return result;
	}

	public LadderTier GetCurDanTb()
	{
		long rankModeScore = GetRankModeScore();
		return GetDanTb(rankModeScore);
	}

	public LadderTier GetDanTb(long score)
	{
		LadderTier result = null;
		foreach (LadderTier data in PbConfigManager.GetTables().TbLadderTier.DataList)
		{
			if (data.SeasonID == CurSeasonId && data.ScoreRange.Count >= 2 && score >= data.ScoreRange.get_Item(0))
			{
				result = data;
			}
		}
		return result;
	}

	public SeasonModeInfo GetSeasonModeInfo(int seasonId, int lobbyModeId)
	{
		foreach (SeasonModeInfo item in _listAllSeasonInfo)
		{
			if (item.SeasonId == seasonId && item.LobbyModeId == lobbyModeId)
			{
				return item;
			}
		}
		return null;
	}

	public bool IsDanRewardReceived(int dan)
	{
		ModelConfig model = ModelFacade4All.GetModel<ModelConfig>();
		foreach (SeasonModeBaseInfo item in _listCurSeasonInfo)
		{
			if (item.LobbyModeId == model.LobbyRankModeId)
			{
				return item.HasGainedDanReward.Contains(dan);
			}
		}
		return false;
	}

	public bool IsLadderOpen()
	{
		int curSeasonId = CurSeasonId;
		if (curSeasonId == 0)
		{
			return false;
		}
		LadderTime ladderTime = PbConfigManager.GetTables().TbLadderTime.Get(curSeasonId);
		if (ladderTime == null)
		{
			return false;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		long num = Util.TBConvertToUnixTimestampMs(ladderTime.LadderStartTime, isLocalTime: true);
		long num2 = Util.TBConvertToUnixTimestampMs(ladderTime.LadderEndTime, isLocalTime: true);
		if (serverTimeStampMs >= num)
		{
			return serverTimeStampMs < num2;
		}
		return false;
	}

	public LadderTier GetUserMaxDanTb()
	{
		return PbConfigManager.GetTables().TbLadderTier.Get(UserMaxDan);
	}

	public bool HasSeasonReward()
	{
		long rankModeScore = GetRankModeScore();
		Tables tables = PbConfigManager.GetTables();
		bool result = false;
		int i = 0;
		for (int count = tables.TbLadderTier.DataList.Count; i < count; i++)
		{
			LadderTier ladderTier = tables.TbLadderTier.DataList.get_Item(i);
			if (ladderTier.ReachingReward.Count != 0 && ladderTier.SeasonID == CurSeasonId && ladderTier.ScoreRange.Count >= 2 && rankModeScore >= ladderTier.ScoreRange.get_Item(0) && !IsDanRewardReceived(ladderTier.ID))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void CS_GetSeasonModeInfo(int seasonId, int lobbyModeId)
	{
		CS_GetSeasonModeInfo cS_GetSeasonModeInfo = GenericPool<ProtoCsmsg.CS_GetSeasonModeInfo>.Get();
		cS_GetSeasonModeInfo.SeasonId = seasonId;
		cS_GetSeasonModeInfo.LobbyModeId = lobbyModeId;
		NetManager.Instance.Send(cS_GetSeasonModeInfo);
		GenericPool<ProtoCsmsg.CS_GetSeasonModeInfo>.Release(cS_GetSeasonModeInfo);
	}

	public void CS_GainLadderTierReward(int danId)
	{
		CS_GainLadderTierReward cS_GainLadderTierReward = GenericPool<ProtoCsmsg.CS_GainLadderTierReward>.Get();
		cS_GainLadderTierReward.DanId = danId;
		NetManager.Instance.Send(cS_GainLadderTierReward);
		GenericPool<ProtoCsmsg.CS_GainLadderTierReward>.Release(cS_GainLadderTierReward);
	}

	public void CS_ConfirmSeasonSettlement(int seasonId)
	{
		CS_ConfirmSeasonSettlement cS_ConfirmSeasonSettlement = GenericPool<ProtoCsmsg.CS_ConfirmSeasonSettlement>.Get();
		cS_ConfirmSeasonSettlement.SeasonId = seasonId;
		NetManager.Instance.Send(cS_ConfirmSeasonSettlement);
		GenericPool<ProtoCsmsg.CS_ConfirmSeasonSettlement>.Release(cS_ConfirmSeasonSettlement);
	}

	public void CS_QueryTargetSeasonStatistic(uint userId, int seasonId, int lobbyModeId)
	{
		CS_QueryTargetSeasonStatistic cS_QueryTargetSeasonStatistic = GenericPool<ProtoCsmsg.CS_QueryTargetSeasonStatistic>.Get();
		cS_QueryTargetSeasonStatistic.UserId = userId;
		cS_QueryTargetSeasonStatistic.SeasonId = seasonId;
		cS_QueryTargetSeasonStatistic.LobbyModeId = lobbyModeId;
		NetManager.Instance.Send(cS_QueryTargetSeasonStatistic);
		GenericPool<ProtoCsmsg.CS_QueryTargetSeasonStatistic>.Release(cS_QueryTargetSeasonStatistic);
	}

	private void On_SC_SeasonModeLogIn(IMessage iMsg)
	{
		if (!(iMsg is SC_SeasonModeLoginInfo sC_SeasonModeLoginInfo))
		{
			return;
		}
		ClearModeSeasonInfo();
		foreach (SeasonModeBaseInfo item in sC_SeasonModeLoginInfo.SeasonModeInfo)
		{
			_listCurSeasonInfo.Add(item);
			Signals.Get<CurSeasonScoreUpdateSignal>().Dispatch(CurSeasonId, item.LobbyModeId);
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.SeasonReward);
		ModelConfig model = ModelFacade4All.GetModel<ModelConfig>();
		CS_GetSeasonModeInfo(CurSeasonId, model.LobbyRankModeId);
	}

	private void On_SC_GetSeasonModeInfo(IMessage iMsg)
	{
		if (!(iMsg is SC_GetSeasonModeInfo { SeasonModeInfo: not null } sC_GetSeasonModeInfo))
		{
			return;
		}
		int num = _listAllSeasonInfo.FindIndex(SeasonModeInfoMatch);
		if (num != -1)
		{
			_listAllSeasonInfo.set_Item(num, sC_GetSeasonModeInfo.SeasonModeInfo);
		}
		else
		{
			_listAllSeasonInfo.Add(sC_GetSeasonModeInfo.SeasonModeInfo);
		}
		Signals.Get<SeasonModeInfoUpdateSignal>().Dispatch();
		ModelConfig model = ModelFacade4All.GetModel<ModelConfig>();
		if (sC_GetSeasonModeInfo.SeasonModeInfo.LobbyModeId == model.LobbyRankModeId)
		{
			_userMaxDan = sC_GetSeasonModeInfo.SeasonModeInfo.MaxDan;
		}
		foreach (SeasonModeBaseInfo item in _listCurSeasonInfo)
		{
			if (item.LobbyModeId == sC_GetSeasonModeInfo.LobbyModeId && sC_GetSeasonModeInfo.SeasonId == CurSeasonId)
			{
				item.Score = sC_GetSeasonModeInfo.SeasonModeInfo.Score;
			}
		}
		Signals.Get<CurSeasonScoreUpdateSignal>().Dispatch(sC_GetSeasonModeInfo.SeasonId, sC_GetSeasonModeInfo.LobbyModeId);
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.SeasonReward);
	}

	private bool SeasonModeInfoMatch(SeasonModeInfo sMI)
	{
		foreach (SeasonModeInfo item in _listAllSeasonInfo)
		{
			if (item.SeasonId == sMI.SeasonId && item.LobbyModeId == sMI.LobbyModeId)
			{
				return true;
			}
		}
		return false;
	}

	private void On_SC_SeasonSettleInfo(IMessage iMsg)
	{
		if (!(iMsg is SC_SeasonSettleInfo sC_SeasonSettleInfo))
		{
			return;
		}
		if (sC_SeasonSettleInfo.CurSeasonId < 0)
		{
			CSnapLogInstance.Publish("[Season] Has No Season！");
			return;
		}
		_endSettleSeasonId = sC_SeasonSettleInfo.CurSeasonId;
		_startSettleSeasonId = sC_SeasonSettleInfo.SettleSeasonId;
		SeasonModeSettlementInfo seasonModeSettlementInfo = ((sC_SeasonSettleInfo.SeasonSettleInfo.Count > 0) ? sC_SeasonSettleInfo.SeasonSettleInfo.get_Item(0) : null);
		_startSettleDan = seasonModeSettlementInfo?.OrgDan ?? 0;
		_endSettleDan = seasonModeSettlementInfo?.CurDan ?? 0;
		ModelCommand model = ModelFacade4All.GetModel<ModelCommand>();
		if (model != null && model.TryAddSingleCommand(CommandConst.CommandPriority.BattleSeasonResult, 1))
		{
			CommandBattleSeasonResult command = CommandPool.Instance.GetCommand<CommandBattleSeasonResult>();
			command.Init();
			ModelCommand.AddEasyCommand(command, CommandConst.CommandPriority.BattleSeasonResult);
		}
	}

	private void On_SC_GainLadderTierReward(IMessage iMsg)
	{
		SC_GainLadderTierReward sC_GainLadderTierReward = iMsg as SC_GainLadderTierReward;
		if (sC_GainLadderTierReward.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GainLadderTierReward.ErrorCode);
			return;
		}
		foreach (SeasonModeBaseInfo item in _listCurSeasonInfo)
		{
			item.HasGainedDanReward.Add(sC_GainLadderTierReward.DanId);
		}
		Signals.Get<GainLadderTierRewardSignal>().Dispatch(sC_GainLadderTierReward.DanId);
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.SeasonReward);
	}

	private void On_SC_ConfirmSeasonSettlement(IMessage iMsg)
	{
		if (!(iMsg is SC_ConfirmSeasonSettlement))
		{
			CSnapLogInstance.Error("SC_ConfirmSeasonSettlement Error");
		}
		else
		{
			Signals.Get<ConfirmSeasonSettlementSignal>().Dispatch();
		}
	}

	private void On_SC_QueryTargetSeasonStatistic(IMessage iMsg)
	{
		SC_QueryTargetSeasonStatistic sC_QueryTargetSeasonStatistic = iMsg as SC_QueryTargetSeasonStatistic;
		if (sC_QueryTargetSeasonStatistic.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_QueryTargetSeasonStatistic.ErrorCode);
			return;
		}
		UserSeasonStatistic arg = new UserSeasonStatistic
		{
			userId = sC_QueryTargetSeasonStatistic.UserId,
			seasonId = sC_QueryTargetSeasonStatistic.SeasonId,
			lobbyModeId = sC_QueryTargetSeasonStatistic.LobbyModeId,
			seasonStatisticsInfo = sC_QueryTargetSeasonStatistic.SeasonStatistics,
			mapRoleSeasonInfo = sC_QueryTargetSeasonStatistic.SeasonRolesStatistics
		};
		Signals.Get<QueryTargetSeasonStatisticSignal>().Dispatch(arg);
	}
}
