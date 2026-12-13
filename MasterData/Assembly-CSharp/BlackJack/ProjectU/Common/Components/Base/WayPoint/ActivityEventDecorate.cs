using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class ActivityEventDecorate : EventDecorateBase
{
	private ILBOperationalActivityBase _0024TQb;

	public static bool _0024pRc(int _1)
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
		_0024TQb = _0024PRc();
	}

	public override bool _0024SfE(out int _1, int _1 = 0)
	{
		if (_0024TQb == null)
		{
			_0024TQb = _0024PRc();
			if (_0024TQb == null)
			{
				_1 = 6906;
				return false;
			}
		}
		DateTime dateTime = _0024xfE()._0024sfE()._0024NJe();
		if (dateTime < _0024TQb._0024FCe())
		{
			_1 = 6915;
			return false;
		}
		if (dateTime > _0024TQb._0024gCe())
		{
			_1 = 6916;
			return false;
		}
		return base._0024SfE(out _1, _1);
	}

	public override bool _0024TfE(byte _1 = 0)
	{
		if (_0024TQb == null)
		{
			_0024TQb = _0024PRc();
			if (_0024TQb == null)
			{
				return false;
			}
		}
		DateTime dateTime = _0024xfE()._0024sfE()._0024NJe();
		if (dateTime < _0024TQb._0024FCe())
		{
			return false;
		}
		if (dateTime > _0024TQb._0024gCe())
		{
			return true;
		}
		return base._0024TfE(_1);
	}

	public ILBOperationalActivityBase _0024PRc()
	{
		if (_0024VfE().Groups != null)
		{
			foreach (ConfigDataWayPointEventGroupInfo group in _0024VfE().Groups)
			{
				if (group.ActivityId > 0)
				{
					_0024TQb = _0024xfE()._0024sfE()._0024PJe(group.ActivityId);
					break;
				}
			}
		}
		return _0024TQb;
	}
}
