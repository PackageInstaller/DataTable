using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DunHuangMuralDataContainerBase : IDunHuangMuralDataContainerBase
{
	private DunHuangMuralDataSectionBase _0024Tsb;

	public virtual void _0024GFD(DunHuangMuralDataSectionBase p1)
	{
		_0024Tsb = p1;
	}

	public List<int> _0024pYe()
	{
		return _0024Tsb.m_muralInfo.UnlockedColors;
	}

	public bool _0024PYe(int p1)
	{
		return _0024Tsb.m_muralInfo.UnlockedColors.Contains(p1);
	}

	public void _0024qYe(int p1)
	{
		if (!_0024PYe(p1))
		{
			_0024Tsb.m_muralInfo.UnlockedColors.Add(p1);
			_0024Tsb._0024wHd();
		}
	}

	public DunHuangMuralRegionInfo _0024QYe(int p1)
	{
		return _0024Tsb.m_muralInfo.PaintRegionInfos.Find((DunHuangMuralRegionInfo dunHuangMuralRegionInfo) => dunHuangMuralRegionInfo.RegionId == p1);
	}

	public void _0024rYe(List<DunHuangMuralRegionInfo> p1)
	{
		foreach (DunHuangMuralRegionInfo regionInfo in p1)
		{
			DunHuangMuralRegionInfo dunHuangMuralRegionInfo = _0024Tsb.m_muralInfo.PaintRegionInfos.Find((DunHuangMuralRegionInfo dunHuangMuralRegionInfo2) => dunHuangMuralRegionInfo2.RegionId == regionInfo.RegionId);
			if (dunHuangMuralRegionInfo == null)
			{
				_0024Tsb.m_muralInfo.PaintRegionInfos.Add(regionInfo._0024BHb());
				continue;
			}
			dunHuangMuralRegionInfo.SelectedColorId = regionInfo.SelectedColorId;
			dunHuangMuralRegionInfo.CurrentColor = regionInfo.CurrentColor.Copy();
		}
		_0024Tsb._0024wHd();
	}

	public void _0024RYe(List<int> p1)
	{
		if (_0024Tsb.m_muralInfo.PaintRegionInfos.RemoveAll((DunHuangMuralRegionInfo dunHuangMuralRegionInfo) => p1.Contains(dunHuangMuralRegionInfo.RegionId)) > 0)
		{
			_0024Tsb._0024wHd();
		}
	}

	public bool _0024sYe(IEnumerable<int> p1)
	{
		foreach (int item in p1)
		{
			if (_0024Tsb.m_muralInfo.SharedMuralIds.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public void _0024SYe(int p1)
	{
		if (!_0024Tsb.m_muralInfo.SharedMuralIds.Contains(p1))
		{
			_0024Tsb.m_muralInfo.SharedMuralIds.Add(p1);
			_0024Tsb._0024wHd();
		}
	}
}
