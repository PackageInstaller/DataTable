using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CliqueManualDataContainerBase : ICliqueManualDataContainerBase
{
	private CliqueManualDataSectionBase _0024Msb;

	public bool _0024Nxe(int p1)
	{
		return _0024Msb._0024eVc(p1);
	}

	public void _0024oxe(int p1)
	{
		_0024Msb._0024EVc(p1);
	}

	public bool _0024Oxe(int p1)
	{
		return _0024Msb._0024FVc(p1);
	}

	public void _0024pxe(int p1)
	{
		_0024Msb._0024gVc(p1);
	}

	public bool _0024Pxe(int p1)
	{
		return _0024Msb._0024hVc(p1);
	}

	public void _0024qxe(int p1, bool p2)
	{
		CliqueMissionState p3 = CliqueMissionState.Accept;
		if (p2)
		{
			p3 = CliqueMissionState.Completed;
		}
		_0024Msb._0024HVc(p1, p3);
	}

	public void _0024Qxe(int p1)
	{
		CliqueMissionInfo cliqueMissionInfo = _0024Msb._0024iVc(p1);
		if (cliqueMissionInfo != null && cliqueMissionInfo.State == CliqueMissionState.Accept)
		{
			cliqueMissionInfo.State = CliqueMissionState.Completed;
			_0024Msb._0024wHd();
		}
	}

	public void _0024rxe(int p1)
	{
		CliqueMissionInfo cliqueMissionInfo = _0024Msb._0024iVc(p1);
		if (cliqueMissionInfo != null && cliqueMissionInfo.State == CliqueMissionState.Completed)
		{
			cliqueMissionInfo.State = CliqueMissionState.GainReward;
			_0024Msb._0024wHd();
		}
	}

	public bool _0024Rxe(int p1)
	{
		CliqueMissionInfo cliqueMissionInfo = _0024Msb._0024iVc(p1);
		if (cliqueMissionInfo == null)
		{
			return false;
		}
		return cliqueMissionInfo.State == CliqueMissionState.Completed;
	}

	public CliqueMissionInfo _0024sxe(int p1)
	{
		return _0024Msb._0024iVc(p1);
	}

	public IEnumerable<int> _0024Sxe()
	{
		List<int> list = new List<int>();
		foreach (CliqueMissionInfo item in _0024Msb._0024IVc())
		{
			if (item.State == CliqueMissionState.Accept)
			{
				list.Add(item.Id);
			}
		}
		return list;
	}

	public virtual void _0024EFD(CliqueManualDataSectionBase p1)
	{
		_0024Msb = p1;
	}
}
