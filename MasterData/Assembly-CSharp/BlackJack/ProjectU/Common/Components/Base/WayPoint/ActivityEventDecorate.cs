using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class ActivityEventDecorate : EventDecorateBase
{
	private ILBOperationalActivityBase _0024nub;

	public static bool _0024gxc(int p1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
		if (configDataWayPointEventInfo.Groups == null || configDataWayPointEventInfo.Groups.Count == 0)
		{
			return false;
		}
		return configDataWayPointEventInfo.Groups.FindIndex((ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo) => configDataWayPointEventGroupInfo.ActivityId > 0) > -1;
	}

	public ActivityEventDecorate(IPointEvent p1)
		: base(p1)
	{
		_0024nub = _0024Gxc();
	}

	public override bool _0024AoE(out int p1, int p2 = 0)
	{
		if (_0024nub == null)
		{
			_0024nub = _0024Gxc();
			if (_0024nub == null)
			{
				p1 = 6906;
				return false;
			}
		}
		DateTime dateTime = _0024foE()._0024aoE()._0024Wre();
		if (dateTime < _0024nub._0024Gke())
		{
			p1 = 6915;
			return false;
		}
		if (dateTime > _0024nub._0024hke())
		{
			p1 = 6916;
			return false;
		}
		return base._0024AoE(out p1, p2);
	}

	public override bool _0024BoE(byte p1 = 0)
	{
		if (_0024nub == null)
		{
			_0024nub = _0024Gxc();
			if (_0024nub == null)
			{
				return false;
			}
		}
		DateTime dateTime = _0024foE()._0024aoE()._0024Wre();
		if (dateTime < _0024nub._0024Gke())
		{
			return false;
		}
		if (dateTime > _0024nub._0024hke())
		{
			return true;
		}
		return base._0024BoE(p1);
	}

	public ILBOperationalActivityBase _0024Gxc()
	{
		if (_0024DoE().Groups != null)
		{
			foreach (ConfigDataWayPointEventGroupInfo group in _0024DoE().Groups)
			{
				if (group.ActivityId > 0)
				{
					_0024nub = _0024foE()._0024aoE()._0024Yre(group.ActivityId);
					break;
				}
			}
		}
		return _0024nub;
	}
}
