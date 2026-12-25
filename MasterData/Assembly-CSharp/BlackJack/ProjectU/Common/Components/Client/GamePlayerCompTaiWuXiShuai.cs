using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompTaiWuXiShuai : GamePlayerCompTaiWuXiShuaiBase, IGamePlayerCompTaiWuXiShuai, IGamePlayerCompTaiWuXiShuaiBase, IGamePlayerComp, IGamePlayerTaiWuXiShuaiBase, IGamePlayerTaiWuXiShuai
{
	private static readonly DateTime _0024rFb = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	private ITaiWuXiShuaiDataContainer _0024RFb;

	private IGamePlayerCompBag _0024sFb;

	private IGamePlayerCompEventPipeBase _0024SFb;

	public GamePlayerCompTaiWuXiShuai(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024RFb = _0024NrB()._0024yRd() as ITaiWuXiShuaiDataContainer;
		_0024sFb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		_0024SFb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		return true;
	}

	public int _0024eDD()
	{
		double num = _0024RFb._0024mgD();
		return (int)(DateTime.SpecifyKind(DateTime.SpecifyKind(m_compBasicCtxBase._0024PUd(), DateTimeKind.Unspecified).AddHours(0.0 - num), DateTimeKind.Utc) - GamePlayerCompTaiWuXiShuaiBase.InitUnixEpoch).TotalSeconds;
	}

	public void _0024EDD(int p1, int p2, int p3)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiToolInfo(p2);
		if (configDataTaiWuXiShuaiEntryInfo != null && configDataTaiWuXiShuaiToolInfo != null && p3 > 0)
		{
			int num = _0024lkB(configDataTaiWuXiShuaiToolInfo, p3);
			if (num > 0 && configDataTaiWuXiShuaiEntryInfo.CurrencyItemId > 0)
			{
				_0024sFb._0024OiD(ItemType.ItemType_Item, configDataTaiWuXiShuaiEntryInfo.CurrencyItemId, num, GameFunctionType.GameFunctionType_TaiWuXiShuai);
			}
			_0024RFb._0024akE(p1, p2, p3);
		}
	}

	public void _0024fDD(TaiWuXiShuaiCaptureStartResult p1)
	{
		if (p1 != null && p1.CatchNodeState != null && p1.CaptureSessionInfo != null)
		{
			_0024RFb._0024hkE(p1.EntryId, p1.CaptureSessionInfo);
			_0024RFb._0024wJE(p1.EntryId, p1.CatchNodeState);
		}
	}

	public void _0024FDD(int p1, TaiWuXiShuaiCaptureToolUseResult p2)
	{
		if (p2 == null)
		{
			return;
		}
		switch (p1)
		{
		case 16161:
		case 16162:
			_0024JkB(p2.EntryId, p2.SessionId);
			break;
		case 0:
		{
			_0024RFb._0024ZJE(p2.EntryId, p2.ToolId, p2.ToolCount);
			TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = _0024RFb._0024HkE(p2.EntryId);
			if (taiWuXiShuaiCaptureSessionInfo != null && taiWuXiShuaiCaptureSessionInfo.SessionId == p2.SessionId)
			{
				ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiToolInfo(p2.ToolId);
				if (configDataTaiWuXiShuaiToolInfo != null)
				{
					taiWuXiShuaiCaptureSessionInfo.UsedToolCounts.set_Item(p2.ToolId, p2.UsedCount);
					GamePlayerCompTaiWuXiShuaiBase._0024Vkc(taiWuXiShuaiCaptureSessionInfo, configDataTaiWuXiShuaiToolInfo);
					_0024RFb._0024hkE(p2.EntryId, taiWuXiShuaiCaptureSessionInfo);
				}
			}
			break;
		}
		}
	}

	public void _0024gDD(int p1, TaiWuXiShuaiCaptureCommitResult p2)
	{
		if (p2 == null)
		{
			return;
		}
		switch (p1)
		{
		case 16161:
		case 16162:
			_0024JkB(p2.EntryId, p2.SessionId);
			break;
		case 0:
			if (p2.CricketInfo != null)
			{
				_0024RFb._0024BkE(p2.EntryId, p2.CricketInfo);
				_0024RFb._0024dkE(p2.EntryId, p2.CricketInfo, _0024KkB(p2.CricketInfo.GotTime));
				_0024LkB(MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook, p2.EntryId);
			}
			_0024RFb._0024UJE(p2.EntryId, p2.CricketLuck);
			_0024JkB(p2.EntryId, p2.SessionId);
			break;
		}
	}

	private void _0024JkB(int p1, long p2)
	{
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = _0024RFb._0024HkE(p1);
		if (taiWuXiShuaiCaptureSessionInfo != null && taiWuXiShuaiCaptureSessionInfo.SessionId == p2)
		{
			_0024RFb._0024ikE(p1);
		}
	}

	public void _0024GDD(int p1)
	{
		_0024RFb._0024ikE(p1);
	}

	public void _0024hDD(int p1, IEnumerable<long> p2, IEnumerable<BagItem> p3)
	{
		if (p2 != null)
		{
			foreach (long item in p2)
			{
				_0024RFb._0024CkE(p1, item);
			}
		}
		if (p3 != null)
		{
			_0024sFb._0024Rud(p3, GameFunctionType.GameFunctionType_TaiWuXiShuai);
		}
	}

	public void _0024HDD(int p1, IEnumerable<BagItem> p2)
	{
		ConfigDataTaiWuXiShuaiEntryInfo entryCfg = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		if (entryCfg != null)
		{
			foreach (TaiWuXiShuaiCricketInfo item in (from taiWuXiShuaiCricketInfo in _0024RFb._0024xJE(p1)
				where taiWuXiShuaiCricketInfo != null && taiWuXiShuaiCricketInfo.Grade <= entryCfg.AutoSellMaxGrade
				orderby taiWuXiShuaiCricketInfo.CricketUid
				select taiWuXiShuaiCricketInfo).ToList())
			{
				_0024RFb._0024CkE(p1, item.CricketUid);
			}
		}
		if (p2 != null)
		{
			_0024sFb._0024Rud(p2, GameFunctionType.GameFunctionType_TaiWuXiShuai);
		}
	}

	public void _0024iDD(int p1, IEnumerable<long> p2)
	{
		_0024RFb._0024YJE(p1, p2);
	}

	public void _0024IDD(TaiWuXiShuaiIdentifyResult p1)
	{
		if (p1 == null)
		{
			return;
		}
		_0024kkB(p1);
		if (!p1.Success)
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = _0024RFb._0024WJE(p1.EntryId, p1.SourceCricketUid);
			if (taiWuXiShuaiCricketInfo != null)
			{
				taiWuXiShuaiCricketInfo.Identified = true;
				_0024RFb._0024ckE(p1.EntryId, taiWuXiShuaiCricketInfo);
			}
		}
		else if (p1.NewCricketInfo != null)
		{
			_0024RFb._0024ckE(p1.EntryId, p1.NewCricketInfo);
			_0024RFb._0024UJE(p1.EntryId, p1.CricketLuck);
			_0024RFb._0024dkE(p1.EntryId, p1.NewCricketInfo, _0024KkB(p1.NewCricketInfo.GotTime));
			_0024LkB(MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook, p1.EntryId);
		}
	}

	private void _0024kkB(TaiWuXiShuaiIdentifyResult p1)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1.EntryId);
		TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = _0024RFb._0024WJE(p1.EntryId, p1.SourceCricketUid);
		if (configDataTaiWuXiShuaiEntryInfo == null || taiWuXiShuaiCricketInfo == null || configDataTaiWuXiShuaiEntryInfo.CurrencyItemId <= 0)
		{
			return;
		}
		ConfigDataTaiWuXiShuaiIdentifyInfo configDataTaiWuXiShuaiIdentifyInfo = _0024rkc(taiWuXiShuaiCricketInfo.Grade);
		if (configDataTaiWuXiShuaiIdentifyInfo != null && configDataTaiWuXiShuaiIdentifyInfo.CostItemCount > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId);
			if (configDataItemInfo != null)
			{
				_0024sFb._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataTaiWuXiShuaiIdentifyInfo.CostItemCount, GameFunctionType.GameFunctionType_TaiWuXiShuai);
			}
		}
	}

	public void _0024jDD(int p1, int p2, IEnumerable<BagItem> p3)
	{
		_0024RFb._0024EkE(p1, p2);
		if (p3 != null)
		{
			_0024sFb._0024Rud(p3);
		}
	}

	public void _0024JDD(int p1, int p2, bool p3, IEnumerable<BagItem> p4)
	{
		if (p3)
		{
			_0024RFb._0024FkE(p1, p2);
			_0024LkB(MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiMasterWin, p1);
		}
		if (p4 != null)
		{
			_0024sFb._0024Rud(p4);
		}
	}

	public void _0024kDD(int p1, int p2, IEnumerable<BagItem> p3)
	{
		_0024RFb._0024GkE(p1, p2);
		if (p3 != null)
		{
			_0024sFb._0024Rud(p3);
		}
	}

	private static int _0024KkB(DateTime p1)
	{
		if (p1 == default(DateTime))
		{
			return 0;
		}
		return (int)(((p1.Kind == DateTimeKind.Utc) ? p1 : p1.ToUniversalTime()) - _0024rFb).TotalSeconds;
	}

	private static int _0024lkB(ConfigDataTaiWuXiShuaiToolInfo p1, int p2)
	{
		if (p1 == null || p2 <= 0 || p1.CostItemCount <= 0)
		{
			return 0;
		}
		return p1.CostItemCount * p2;
	}

	private void _0024LkB(MissionCompleteCondType p1, int p2)
	{
		if (_0024SFb != null)
		{
			int num = 0;
			switch (p1)
			{
			default:
				return;
			case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook:
				num = _0024Kge(p2, 0, 0);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiMasterWin:
				num = _0024lge(p2);
				break;
			}
			_0024SFb._0024StD(new GameEventDefault(GameEventIdDefine.TaiWuXiShuaiProgress, (int)p1, p2, num));
		}
	}
}
