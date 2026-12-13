using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class ActivityEventDecorate : EventDecorateBase
{
	private ILBOperationalActivityBase _0024QTb;

	public static bool _0024lwc(int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo.Groups == null || configDataWayPointEventInfo.Groups.Count == 0)
		{
			return false;
		}
		return configDataWayPointEventInfo.Groups.FindIndex((ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo) => configDataWayPointEventGroupInfo.ActivityId > 0) > -1;
	}

	public ActivityEventDecorate(IPointEvent _1)
		: base(_1)
	{
		_0024QTb = _0024Lwc();
	}

	public override bool _0024jME(out int _1, int _1 = 0)
	{
		if (_0024QTb == null)
		{
			_0024QTb = _0024Lwc();
			if (_0024QTb == null)
			{
				_1 = 6906;
				return false;
			}
		}
		DateTime dateTime = _0024NME()._0024IME()._0024Hqe();
		if (dateTime < _0024QTb._0024RIe())
		{
			_1 = 6915;
			return false;
		}
		if (dateTime > _0024QTb._0024sIe())
		{
			_1 = 6916;
			return false;
		}
		return base._0024jME(out _1, _1);
	}

	public override bool _0024kME(byte _1 = 0)
	{
		if (_0024QTb == null)
		{
			_0024QTb = _0024Lwc();
			if (_0024QTb == null)
			{
				return false;
			}
		}
		DateTime dateTime = _0024NME()._0024IME()._0024Hqe();
		if (dateTime < _0024QTb._0024RIe())
		{
			return false;
		}
		if (dateTime > _0024QTb._0024sIe())
		{
			return true;
		}
		return base._0024kME(_1);
	}

	public ILBOperationalActivityBase _0024Lwc()
	{
		if (_0024mME().Groups != null)
		{
			foreach (ConfigDataWayPointEventGroupInfo group in _0024mME().Groups)
			{
				if (group.ActivityId > 0)
				{
					_0024QTb = _0024NME()._0024IME()._0024Jqe(group.ActivityId);
					break;
				}
			}
		}
		return _0024QTb;
	}
}
