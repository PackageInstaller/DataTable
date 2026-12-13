using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CliqueManualDataContainerBase : ICliqueManualDataContainerBase
{
	private CliqueManualDataSectionBase _0024qRb;

	public bool _0024YVe(int _1)
	{
		return _0024qRb._0024jUc(_1);
	}

	public void _0024zVe(int _1)
	{
		_0024qRb._0024JUc(_1);
	}

	public bool _0024ZVe(int _1)
	{
		return _0024qRb._0024KUc(_1);
	}

	public void _0024awe(int _1)
	{
		_0024qRb._0024lUc(_1);
	}

	public bool _0024Awe(int _1)
	{
		return _0024qRb._0024mUc(_1);
	}

	public void _0024bwe(int _1, bool _1)
	{
		CliqueMissionState cliqueMissionState = CliqueMissionState.Accept;
		if (_1)
		{
			cliqueMissionState = CliqueMissionState.Completed;
		}
		_0024qRb._0024MUc(_1, cliqueMissionState);
	}

	public void _0024Bwe(int _1)
	{
		CliqueMissionInfo cliqueMissionInfo = _0024qRb._0024nUc(_1);
		if (cliqueMissionInfo != null && cliqueMissionInfo.State == CliqueMissionState.Accept)
		{
			cliqueMissionInfo.State = CliqueMissionState.Completed;
			_0024qRb._0024uGd();
		}
	}

	public void _0024cwe(int _1)
	{
		CliqueMissionInfo cliqueMissionInfo = _0024qRb._0024nUc(_1);
		if (cliqueMissionInfo != null && cliqueMissionInfo.State == CliqueMissionState.Completed)
		{
			cliqueMissionInfo.State = CliqueMissionState.GainReward;
			_0024qRb._0024uGd();
		}
	}

	public bool _0024Cwe(int _1)
	{
		CliqueMissionInfo cliqueMissionInfo = _0024qRb._0024nUc(_1);
		if (cliqueMissionInfo == null)
		{
			return false;
		}
		return cliqueMissionInfo.State == CliqueMissionState.Completed;
	}

	public CliqueMissionInfo _0024dwe(int _1)
	{
		return _0024qRb._0024nUc(_1);
	}

	public IEnumerable<int> _0024Dwe()
	{
		List<int> list = new List<int>();
		foreach (CliqueMissionInfo item in _0024qRb._0024NUc())
		{
			if (item.State == CliqueMissionState.Accept)
			{
				list.Add(item.Id);
			}
		}
		return list;
	}

	public virtual void _0024CED(CliqueManualDataSectionBase _1)
	{
		_0024qRb = _1;
	}
}
