using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompTaiWuXiShuai : GamePlayerCompTaiWuXiShuaiBase, IGamePlayerCompTaiWuXiShuai, IGamePlayerCompTaiWuXiShuaiBase, IGamePlayerComp, IGamePlayerTaiWuXiShuaiBase, IGamePlayerTaiWuXiShuai
{
	private static readonly DateTime _0024xdb = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	private ITaiWuXiShuaiDataContainer _0024Xdb;

	private IGamePlayerCompBag _0024ydb;

	private IGamePlayerCompEventPipeBase _0024Ydb;

	public GamePlayerCompTaiWuXiShuai(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Xdb = _0024kPB()._0024tmd() as ITaiWuXiShuaiDataContainer;
		_0024ydb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		_0024Ydb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		return true;
	}

	public int _0024sXd()
	{
		double num = _0024Xdb._0024MaD();
		return (int)(DateTime.SpecifyKind(DateTime.SpecifyKind(m_compBasicCtxBase._0024Jpd(), DateTimeKind.Unspecified).AddHours(0.0 - num), DateTimeKind.Utc) - GamePlayerCompTaiWuXiShuaiBase.InitUnixEpoch).TotalSeconds;
	}

	public void _0024SXd(int _1, int _1, int _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiToolInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo != null && configDataTaiWuXiShuaiToolInfo != null && _1 > 0)
		{
			int num = _0024QIB(configDataTaiWuXiShuaiToolInfo, _1);
			if (num > 0 && configDataTaiWuXiShuaiEntryInfo.CurrencyItemId > 0)
			{
				_0024ydb._0024ocD(ItemType.ItemType_Item, configDataTaiWuXiShuaiEntryInfo.CurrencyItemId, num, GameFunctionType.GameFunctionType_TaiWuXiShuai);
			}
			_0024Xdb._0024bcE(_1, _1, _1);
		}
	}

	public void _0024tXd(TaiWuXiShuaiCaptureStartResult _1)
	{
		if (_1 != null && _1.CatchNodeState != null && _1.CaptureSessionInfo != null)
		{
			_0024Xdb._0024icE(_1.EntryId, _1.CaptureSessionInfo);
			_0024Xdb._0024xBE(_1.EntryId, _1.CatchNodeState);
		}
	}

	public void _0024TXd(int _1, TaiWuXiShuaiCaptureToolUseResult _1)
	{
		if (_1 == null)
		{
			return;
		}
		switch (_1)
		{
		case 16161:
		case 16162:
			_0024pIB(_1.EntryId, _1.SessionId);
			break;
		case 0:
		{
			_0024Xdb._0024AcE(_1.EntryId, _1.ToolId, _1.ToolCount);
			TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = _0024Xdb._0024IcE(_1.EntryId);
			if (taiWuXiShuaiCaptureSessionInfo != null && taiWuXiShuaiCaptureSessionInfo.SessionId == _1.SessionId)
			{
				ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiToolInfo(_1.ToolId);
				if (configDataTaiWuXiShuaiToolInfo != null)
				{
					taiWuXiShuaiCaptureSessionInfo.UsedToolCounts.set_Item(_1.ToolId, _1.UsedCount);
					GamePlayerCompTaiWuXiShuaiBase._0024ihc(taiWuXiShuaiCaptureSessionInfo, configDataTaiWuXiShuaiToolInfo);
					_0024Xdb._0024icE(_1.EntryId, taiWuXiShuaiCaptureSessionInfo);
				}
			}
			break;
		}
		}
	}

	public void _0024uXd(int _1, TaiWuXiShuaiCaptureCommitResult _1)
	{
		if (_1 == null)
		{
			return;
		}
		switch (_1)
		{
		case 16161:
		case 16162:
			_0024pIB(_1.EntryId, _1.SessionId);
			break;
		case 0:
			if (_1.CricketInfo != null)
			{
				_0024Xdb._0024CcE(_1.EntryId, _1.CricketInfo);
				_0024Xdb._0024ecE(_1.EntryId, _1.CricketInfo, _0024qIB(_1.CricketInfo.GotTime));
				_0024rIB(MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook, _1.EntryId);
			}
			_0024Xdb._0024VBE(_1.EntryId, _1.CricketLuck);
			_0024pIB(_1.EntryId, _1.SessionId);
			break;
		}
	}

	private void _0024pIB(int _1, long _1)
	{
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = _0024Xdb._0024IcE(_1);
		if (taiWuXiShuaiCaptureSessionInfo != null && taiWuXiShuaiCaptureSessionInfo.SessionId == _1)
		{
			_0024Xdb._0024jcE(_1);
		}
	}

	public void _0024UXd(int _1)
	{
		_0024Xdb._0024jcE(_1);
	}

	public void _0024vXd(int _1, IEnumerable<long> _1, IEnumerable<BagItem> _1)
	{
		if (_1 != null)
		{
			foreach (long item in _1)
			{
				_0024Xdb._0024DcE(_1, item);
			}
		}
		if (_1 != null)
		{
			_0024ydb._0024LOd(_1, GameFunctionType.GameFunctionType_TaiWuXiShuai);
		}
	}

	public void _0024VXd(int _1, IEnumerable<BagItem> _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo entryCfg = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (entryCfg != null)
		{
			foreach (TaiWuXiShuaiCricketInfo item in (from taiWuXiShuaiCricketInfo in _0024Xdb._0024yBE(_1)
				where taiWuXiShuaiCricketInfo != null && taiWuXiShuaiCricketInfo.Grade <= entryCfg.AutoSellMaxGrade
				orderby taiWuXiShuaiCricketInfo.CricketUid
				select taiWuXiShuaiCricketInfo).ToList())
			{
				_0024Xdb._0024DcE(_1, item.CricketUid);
			}
		}
		if (_1 != null)
		{
			_0024ydb._0024LOd(_1, GameFunctionType.GameFunctionType_TaiWuXiShuai);
		}
	}

	public void _0024wXd(int _1, IEnumerable<long> _1)
	{
		_0024Xdb._0024ZBE(_1, _1);
	}

	public void _0024WXd(TaiWuXiShuaiIdentifyResult _1)
	{
		if (_1 == null)
		{
			return;
		}
		_0024PIB(_1);
		if (!_1.Success)
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = _0024Xdb._0024XBE(_1.EntryId, _1.SourceCricketUid);
			if (taiWuXiShuaiCricketInfo != null)
			{
				taiWuXiShuaiCricketInfo.Identified = true;
				_0024Xdb._0024dcE(_1.EntryId, taiWuXiShuaiCricketInfo);
			}
		}
		else if (_1.NewCricketInfo != null)
		{
			_0024Xdb._0024dcE(_1.EntryId, _1.NewCricketInfo);
			_0024Xdb._0024VBE(_1.EntryId, _1.CricketLuck);
			_0024Xdb._0024ecE(_1.EntryId, _1.NewCricketInfo, _0024qIB(_1.NewCricketInfo.GotTime));
			_0024rIB(MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook, _1.EntryId);
		}
	}

	private void _0024PIB(TaiWuXiShuaiIdentifyResult _1)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1.EntryId);
		TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = _0024Xdb._0024XBE(_1.EntryId, _1.SourceCricketUid);
		if (configDataTaiWuXiShuaiEntryInfo == null || taiWuXiShuaiCricketInfo == null || configDataTaiWuXiShuaiEntryInfo.CurrencyItemId <= 0)
		{
			return;
		}
		ConfigDataTaiWuXiShuaiIdentifyInfo configDataTaiWuXiShuaiIdentifyInfo = _0024Dhc(taiWuXiShuaiCricketInfo.Grade);
		if (configDataTaiWuXiShuaiIdentifyInfo != null && configDataTaiWuXiShuaiIdentifyInfo.CostItemCount > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId);
			if (configDataItemInfo != null)
			{
				_0024ydb._0024ocD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataTaiWuXiShuaiIdentifyInfo.CostItemCount, GameFunctionType.GameFunctionType_TaiWuXiShuai);
			}
		}
	}

	public void _0024xXd(int _1, int _1, IEnumerable<BagItem> _1)
	{
		_0024Xdb._0024FcE(_1, _1);
		if (_1 != null)
		{
			_0024ydb._0024LOd(_1);
		}
	}

	public void _0024XXd(int _1, int _1, bool _1, IEnumerable<BagItem> _1)
	{
		if (_1)
		{
			_0024Xdb._0024GcE(_1, _1);
			_0024rIB(MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiMasterWin, _1);
		}
		if (_1 != null)
		{
			_0024ydb._0024LOd(_1);
		}
	}

	public void _0024yXd(int _1, int _1, IEnumerable<BagItem> _1)
	{
		_0024Xdb._0024HcE(_1, _1);
		if (_1 != null)
		{
			_0024ydb._0024LOd(_1);
		}
	}

	private static int _0024qIB(DateTime _1)
	{
		if (_1 == default(DateTime))
		{
			return 0;
		}
		return (int)(((_1.Kind == DateTimeKind.Utc) ? _1 : _1.ToUniversalTime()) - _0024xdb).TotalSeconds;
	}

	private static int _0024QIB(ConfigDataTaiWuXiShuaiToolInfo _1, int _1)
	{
		if (_1 == null || _1 <= 0 || _1.CostItemCount <= 0)
		{
			return 0;
		}
		return _1.CostItemCount * _1;
	}

	private void _0024rIB(MissionCompleteCondType _1, int _1)
	{
		if (_0024Ydb != null)
		{
			int num = 0;
			switch (_1)
			{
			default:
				return;
			case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook:
				num = _0024eZD(_1, 0, 0);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiMasterWin:
				num = _0024EZD(_1);
				break;
			}
			_0024Ydb._0024AnD(new GameEventDefault(GameEventIdDefine.TaiWuXiShuaiProgress, (int)_1, _1, num));
		}
	}
}
