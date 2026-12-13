using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompTaiWuXiShuai : GamePlayerCompTaiWuXiShuaiBase, IGamePlayerCompTaiWuXiShuai, IGamePlayerCompTaiWuXiShuaiBase, IGamePlayerComp, IGamePlayerTaiWuXiShuaiBase, IGamePlayerTaiWuXiShuai
{
	private static readonly DateTime _0024Tfb = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	private ITaiWuXiShuaiDataContainer _0024ufb;

	private IGamePlayerCompBag _0024Ufb;

	private IGamePlayerCompEventPipeBase _0024vfb;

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
		_0024ufb = _0024fQB()._0024wQd() as ITaiWuXiShuaiDataContainer;
		_0024Ufb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		_0024vfb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		return true;
	}

	public int _0024cCD()
	{
		double num = _0024ufb._0024kfD();
		return (int)(DateTime.SpecifyKind(DateTime.SpecifyKind(m_compBasicCtxBase._0024NTd(), DateTimeKind.Unspecified).AddHours(0.0 - num), DateTimeKind.Utc) - GamePlayerCompTaiWuXiShuaiBase.InitUnixEpoch).TotalSeconds;
	}

	public void _0024CCD(int _1, int _1, int _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiToolInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo != null && configDataTaiWuXiShuaiToolInfo != null && _1 > 0)
		{
			int num = _0024CJB(configDataTaiWuXiShuaiToolInfo, _1);
			if (num > 0 && configDataTaiWuXiShuaiEntryInfo.CurrencyItemId > 0)
			{
				_0024Ufb._0024MhD(ItemType.ItemType_Item, configDataTaiWuXiShuaiEntryInfo.CurrencyItemId, num, GameFunctionType.GameFunctionType_TaiWuXiShuai);
			}
			_0024ufb._0024JIE(_1, _1, _1);
		}
	}

	public void _0024dCD(TaiWuXiShuaiCaptureStartResult _1)
	{
		if (_1 != null && _1.CatchNodeState != null && _1.CaptureSessionInfo != null)
		{
			_0024ufb._0024QIE(_1.EntryId, _1.CaptureSessionInfo);
			_0024ufb._0024FIE(_1.EntryId, _1.CatchNodeState);
		}
	}

	public void _0024DCD(int _1, TaiWuXiShuaiCaptureToolUseResult _1)
	{
		if (_1 == null)
		{
			return;
		}
		switch (_1)
		{
		case 16161:
		case 16162:
			_0024bJB(_1.EntryId, _1.SessionId);
			break;
		case 0:
		{
			_0024ufb._0024jIE(_1.EntryId, _1.ToolId, _1.ToolCount);
			TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = _0024ufb._0024rIE(_1.EntryId);
			if (taiWuXiShuaiCaptureSessionInfo != null && taiWuXiShuaiCaptureSessionInfo.SessionId == _1.SessionId)
			{
				ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiToolInfo(_1.ToolId);
				if (configDataTaiWuXiShuaiToolInfo != null)
				{
					taiWuXiShuaiCaptureSessionInfo.UsedToolCounts.set_Item(_1.ToolId, _1.UsedCount);
					GamePlayerCompTaiWuXiShuaiBase._0024HJc(taiWuXiShuaiCaptureSessionInfo, configDataTaiWuXiShuaiToolInfo);
					_0024ufb._0024QIE(_1.EntryId, taiWuXiShuaiCaptureSessionInfo);
				}
			}
			break;
		}
		}
	}

	public void _0024eCD(int _1, TaiWuXiShuaiCaptureCommitResult _1)
	{
		if (_1 == null)
		{
			return;
		}
		switch (_1)
		{
		case 16161:
		case 16162:
			_0024bJB(_1.EntryId, _1.SessionId);
			break;
		case 0:
			if (_1.CricketInfo != null)
			{
				_0024ufb._0024lIE(_1.EntryId, _1.CricketInfo);
				_0024ufb._0024MIE(_1.EntryId, _1.CricketInfo, _0024cJB(_1.CricketInfo.GotTime));
				_0024dJB(MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook, _1.EntryId);
			}
			_0024ufb._0024eIE(_1.EntryId, _1.CricketLuck);
			_0024bJB(_1.EntryId, _1.SessionId);
			break;
		}
	}

	private void _0024bJB(int _1, long _1)
	{
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = _0024ufb._0024rIE(_1);
		if (taiWuXiShuaiCaptureSessionInfo != null && taiWuXiShuaiCaptureSessionInfo.SessionId == _1)
		{
			_0024ufb._0024RIE(_1);
		}
	}

	public void _0024ECD(int _1)
	{
		_0024ufb._0024RIE(_1);
	}

	public void _0024fCD(int _1, IEnumerable<long> _1, IEnumerable<BagItem> _1)
	{
		if (_1 != null)
		{
			foreach (long item in _1)
			{
				_0024ufb._0024mIE(_1, item);
			}
		}
		if (_1 != null)
		{
			_0024Ufb._0024Ptd(_1, GameFunctionType.GameFunctionType_TaiWuXiShuai);
		}
	}

	public void _0024FCD(int _1, IEnumerable<BagItem> _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo entryCfg = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (entryCfg != null)
		{
			foreach (TaiWuXiShuaiCricketInfo item in (from taiWuXiShuaiCricketInfo in _0024ufb._0024GIE(_1)
				where taiWuXiShuaiCricketInfo != null && taiWuXiShuaiCricketInfo.Grade <= entryCfg.AutoSellMaxGrade
				orderby taiWuXiShuaiCricketInfo.CricketUid
				select taiWuXiShuaiCricketInfo).ToList())
			{
				_0024ufb._0024mIE(_1, item.CricketUid);
			}
		}
		if (_1 != null)
		{
			_0024Ufb._0024Ptd(_1, GameFunctionType.GameFunctionType_TaiWuXiShuai);
		}
	}

	public void _0024gCD(int _1, IEnumerable<long> _1)
	{
		_0024ufb._0024iIE(_1, _1);
	}

	public void _0024GCD(TaiWuXiShuaiIdentifyResult _1)
	{
		if (_1 == null)
		{
			return;
		}
		_0024BJB(_1);
		if (!_1.Success)
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = _0024ufb._0024gIE(_1.EntryId, _1.SourceCricketUid);
			if (taiWuXiShuaiCricketInfo != null)
			{
				taiWuXiShuaiCricketInfo.Identified = true;
				_0024ufb._0024LIE(_1.EntryId, taiWuXiShuaiCricketInfo);
			}
		}
		else if (_1.NewCricketInfo != null)
		{
			_0024ufb._0024LIE(_1.EntryId, _1.NewCricketInfo);
			_0024ufb._0024eIE(_1.EntryId, _1.CricketLuck);
			_0024ufb._0024MIE(_1.EntryId, _1.NewCricketInfo, _0024cJB(_1.NewCricketInfo.GotTime));
			_0024dJB(MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook, _1.EntryId);
		}
	}

	private void _0024BJB(TaiWuXiShuaiIdentifyResult _1)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1.EntryId);
		TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = _0024ufb._0024gIE(_1.EntryId, _1.SourceCricketUid);
		if (configDataTaiWuXiShuaiEntryInfo == null || taiWuXiShuaiCricketInfo == null || configDataTaiWuXiShuaiEntryInfo.CurrencyItemId <= 0)
		{
			return;
		}
		ConfigDataTaiWuXiShuaiIdentifyInfo configDataTaiWuXiShuaiIdentifyInfo = _0024dJc(taiWuXiShuaiCricketInfo.Grade);
		if (configDataTaiWuXiShuaiIdentifyInfo != null && configDataTaiWuXiShuaiIdentifyInfo.CostItemCount > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId);
			if (configDataItemInfo != null)
			{
				_0024Ufb._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataTaiWuXiShuaiIdentifyInfo.CostItemCount, GameFunctionType.GameFunctionType_TaiWuXiShuai);
			}
		}
	}

	public void _0024hCD(int _1, int _1, IEnumerable<BagItem> _1)
	{
		_0024ufb._0024oIE(_1, _1);
		if (_1 != null)
		{
			_0024Ufb._0024Ptd(_1);
		}
	}

	public void _0024HCD(int _1, int _1, bool _1, IEnumerable<BagItem> _1)
	{
		if (_1)
		{
			_0024ufb._0024pIE(_1, _1);
			_0024dJB(MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiMasterWin, _1);
		}
		if (_1 != null)
		{
			_0024Ufb._0024Ptd(_1);
		}
	}

	public void _0024iCD(int _1, int _1, IEnumerable<BagItem> _1)
	{
		_0024ufb._0024qIE(_1, _1);
		if (_1 != null)
		{
			_0024Ufb._0024Ptd(_1);
		}
	}

	private static int _0024cJB(DateTime _1)
	{
		if (_1 == default(DateTime))
		{
			return 0;
		}
		return (int)(((_1.Kind == DateTimeKind.Utc) ? _1 : _1.ToUniversalTime()) - _0024Tfb).TotalSeconds;
	}

	private static int _0024CJB(ConfigDataTaiWuXiShuaiToolInfo _1, int _1)
	{
		if (_1 == null || _1 <= 0 || _1.CostItemCount <= 0)
		{
			return 0;
		}
		return _1.CostItemCount * _1;
	}

	private void _0024dJB(MissionCompleteCondType _1, int _1)
	{
		if (_0024vfb != null)
		{
			int num = 0;
			switch (_1)
			{
			default:
				return;
			case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook:
				num = _0024cfe(_1, 0, 0);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiMasterWin:
				num = _0024Cfe(_1);
				break;
			}
			_0024vfb._0024QsD(new GameEventDefault(GameEventIdDefine.TaiWuXiShuaiProgress, (int)_1, _1, num));
		}
	}
}
