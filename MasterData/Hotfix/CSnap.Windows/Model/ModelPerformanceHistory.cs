using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;

namespace Model;

public class ModelPerformanceHistory : ModelBase
{
	public const int K_UIPERFORMANCE_HISTORY_NUM = 50;

	private uint _performanceUserId;

	private Dictionary<int, List<FSettlementBaseShow>> _dicPerformanceData = new Dictionary<int, List<FSettlementBaseShow>>();

	public Dictionary<int, List<FSettlementBaseShow>> DicPerformanceData => _dicPerformanceData;

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_QueryPerformanceHistory), On_SC_QueryPerformanceHistory);
		BindServerMessage(typeof(SC_QuerySettlementDetail), On_SC_QuerySettlementDetail);
		BindServerMessage(typeof(SC_BattleSettleProhibitedView), On_SC_BattleSettleProhibitedView);
		BindServerMessage(typeof(SC_UserBase), On_SC_UserBase);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_QueryPerformanceHistory), On_SC_QueryPerformanceHistory);
		UnbindServerMessage(typeof(SC_QuerySettlementDetail), On_SC_QuerySettlementDetail);
		UnbindServerMessage(typeof(SC_BattleSettleProhibitedView), On_SC_BattleSettleProhibitedView);
		UnbindServerMessage(typeof(SC_UserBase), On_SC_UserBase);
	}

	protected override void OnReset()
	{
		ClearPerformanceData();
	}

	public void ClearPerformanceData()
	{
		foreach (KeyValuePair<int, List<FSettlementBaseShow>> dicPerformanceDatum in _dicPerformanceData)
		{
			foreach (FSettlementBaseShow item in dicPerformanceDatum.Value)
			{
				item.Release();
			}
			CollectionPool<List<FSettlementBaseShow>, FSettlementBaseShow>.Release(dicPerformanceDatum.Value);
		}
		_dicPerformanceData.Clear();
	}

	public void GetPerformanceData(int gameModeGroupId, ref List<FSettlementBaseShow> list)
	{
		if (_dicPerformanceData.TryGetValue(gameModeGroupId, out var value))
		{
			list.AddRange(value);
		}
	}

	public void CS_QueryPerformanceHistory(uint uid, int groupId, int startIndex, int endIndex)
	{
		if (_performanceUserId != uid)
		{
			_performanceUserId = uid;
			ClearPerformanceData();
		}
		CS_QueryPerformanceHistory cS_QueryPerformanceHistory = GenericPool<ProtoCsmsg.CS_QueryPerformanceHistory>.Get();
		cS_QueryPerformanceHistory.UserId = uid;
		cS_QueryPerformanceHistory.GameModeLobbyGroupId = groupId;
		cS_QueryPerformanceHistory.StartIndex = startIndex;
		cS_QueryPerformanceHistory.EndIndex = endIndex;
		NetManager.Instance.Send(cS_QueryPerformanceHistory);
		GenericPool<ProtoCsmsg.CS_QueryPerformanceHistory>.Release(cS_QueryPerformanceHistory);
	}

	public void CS_QuerySettlementDetail(uint uid, ulong settlementGuid)
	{
		CS_QuerySettlementDetail cS_QuerySettlementDetail = GenericPool<ProtoCsmsg.CS_QuerySettlementDetail>.Get();
		cS_QuerySettlementDetail.UserId = uid;
		cS_QuerySettlementDetail.SettlementGuid = settlementGuid;
		NetManager.Instance.Send(cS_QuerySettlementDetail);
		GenericPool<ProtoCsmsg.CS_QuerySettlementDetail>.Release(cS_QuerySettlementDetail);
	}

	public void CS_BattleSettleProhibitedView(bool ban)
	{
		CS_BattleSettleProhibitedView cS_BattleSettleProhibitedView = GenericPool<ProtoCsmsg.CS_BattleSettleProhibitedView>.Get();
		cS_BattleSettleProhibitedView.Ban = ban;
		NetManager.Instance.Send(cS_BattleSettleProhibitedView);
		GenericPool<ProtoCsmsg.CS_BattleSettleProhibitedView>.Release(cS_BattleSettleProhibitedView, collectionCheck: false);
	}

	public void CS_UserBase(uint userId)
	{
		CS_UserBase cS_UserBase = GenericPool<ProtoCsmsg.CS_UserBase>.Get();
		cS_UserBase.UserId = userId;
		NetManager.Instance.Send(cS_UserBase);
		GenericPool<ProtoCsmsg.CS_UserBase>.Release(cS_UserBase, collectionCheck: false);
	}

	private void On_SC_QueryPerformanceHistory(IMessage iMsg)
	{
		SC_QueryPerformanceHistory sC_QueryPerformanceHistory = iMsg as SC_QueryPerformanceHistory;
		if (sC_QueryPerformanceHistory.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_QueryPerformanceHistory.ErrorCode);
			return;
		}
		if (_dicPerformanceData.TryGetValue(sC_QueryPerformanceHistory.GameModeLobbyGroupId, out var value))
		{
			for (int i = sC_QueryPerformanceHistory.StartIndex; i < sC_QueryPerformanceHistory.TotalCount; i++)
			{
				SettlementBaseShow pbData = sC_QueryPerformanceHistory.History.get_Item(i - sC_QueryPerformanceHistory.StartIndex);
				if (i >= value.Count)
				{
					FSettlementBaseShow item = new FSettlementBaseShow(pbData);
					value.Add(item);
				}
				else
				{
					value.get_Item(i).Release();
					value.set_Item(i, new FSettlementBaseShow(pbData));
				}
			}
		}
		else
		{
			value = CollectionPool<List<FSettlementBaseShow>, FSettlementBaseShow>.Get();
			foreach (SettlementBaseShow item3 in sC_QueryPerformanceHistory.History)
			{
				FSettlementBaseShow item2 = new FSettlementBaseShow(item3);
				value.Add(item2);
			}
			_dicPerformanceData.set_Item(sC_QueryPerformanceHistory.GameModeLobbyGroupId, value);
		}
		Signals.Get<QueryPerformanceHistorySignal>().Dispatch();
	}

	private void On_SC_QuerySettlementDetail(IMessage iMsg)
	{
		SC_QuerySettlementDetail sC_QuerySettlementDetail = iMsg as SC_QuerySettlementDetail;
		if (sC_QuerySettlementDetail.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_QuerySettlementDetail.ErrorCode);
			return;
		}
		ModelFacade4All.GetModel<ModelBattleSettle>().ShowPerformanceHisDetail(sC_QuerySettlementDetail.UserId, sC_QuerySettlementDetail.SettlementGuid, sC_QuerySettlementDetail.RoomSettlement);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultMainWindowController");
	}

	private void On_SC_BattleSettleProhibitedView(IMessage iMsg)
	{
		SC_BattleSettleProhibitedView sC_BattleSettleProhibitedView = iMsg as SC_BattleSettleProhibitedView;
		if (sC_BattleSettleProhibitedView.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_BattleSettleProhibitedView.ErrorCode);
		}
		else
		{
			Signals.Get<ShowPerformanceHistorySignal>().Dispatch(sC_BattleSettleProhibitedView.Ban);
		}
	}

	private void On_SC_UserBase(IMessage iMsg)
	{
		SC_UserBase sC_UserBase = iMsg as SC_UserBase;
		if (sC_UserBase.ErrCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_UserBase.ErrCode);
			return;
		}
		FPHUserBase arg = new FPHUserBase
		{
			phProhibited = sC_UserBase.BaseInfo.StatisticData.ProhibitedViewByOthers
		};
		Signals.Get<UserPHProhibitSignal>().Dispatch(arg);
	}
}
