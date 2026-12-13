using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CliqueManualDataContainerBase : ICliqueManualDataContainerBase
{
	private CliqueManualDataSectionBase _0024TOb;

	public bool _0024EPe(int _1)
	{
		return _0024TOb._0024oqc(_1);
	}

	public void _0024fPe(int _1)
	{
		_0024TOb._0024Oqc(_1);
	}

	public bool _0024FPe(int _1)
	{
		return _0024TOb._0024Pqc(_1);
	}

	public void _0024gPe(int _1)
	{
		_0024TOb._0024qqc(_1);
	}

	public bool _0024GPe(int _1)
	{
		return _0024TOb._0024rqc(_1);
	}

	public void _0024hPe(int _1, bool _1)
	{
		CliqueMissionState cliqueMissionState = CliqueMissionState.Accept;
		if (_1)
		{
			cliqueMissionState = CliqueMissionState.Completed;
		}
		_0024TOb._0024Rqc(_1, cliqueMissionState);
	}

	public void _0024HPe(int _1)
	{
		CliqueMissionInfo cliqueMissionInfo = _0024TOb._0024sqc(_1);
		if (cliqueMissionInfo != null && cliqueMissionInfo.State == CliqueMissionState.Accept)
		{
			cliqueMissionInfo.State = CliqueMissionState.Completed;
			_0024TOb._0024scd();
		}
	}

	public void _0024iPe(int _1)
	{
		CliqueMissionInfo cliqueMissionInfo = _0024TOb._0024sqc(_1);
		if (cliqueMissionInfo != null && cliqueMissionInfo.State == CliqueMissionState.Completed)
		{
			cliqueMissionInfo.State = CliqueMissionState.GainReward;
			_0024TOb._0024scd();
		}
	}

	public bool _0024IPe(int _1)
	{
		CliqueMissionInfo cliqueMissionInfo = _0024TOb._0024sqc(_1);
		if (cliqueMissionInfo == null)
		{
			return false;
		}
		return cliqueMissionInfo.State == CliqueMissionState.Completed;
	}

	public CliqueMissionInfo _0024jPe(int _1)
	{
		return _0024TOb._0024sqc(_1);
	}

	public IEnumerable<int> _0024JPe()
	{
		List<int> list = new List<int>();
		foreach (CliqueMissionInfo item in _0024TOb._0024Sqc())
		{
			if (item.State == CliqueMissionState.Accept)
			{
				list.Add(item.Id);
			}
		}
		return list;
	}

	public virtual void _0024fZd(CliqueManualDataSectionBase _1)
	{
		_0024TOb = _1;
	}
}
