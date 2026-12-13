using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DunHuangMuralDataContainerBase : IDunHuangMuralDataContainerBase
{
	private DunHuangMuralDataSectionBase _0024xRb;

	public virtual void _0024EED(DunHuangMuralDataSectionBase _1)
	{
		_0024xRb = _1;
	}

	public List<int> _0024aXe()
	{
		return _0024xRb.m_muralInfo.UnlockedColors;
	}

	public bool _0024AXe(int _1)
	{
		return _0024xRb.m_muralInfo.UnlockedColors.Contains(_1);
	}

	public void _0024bXe(int _1)
	{
		if (!_0024AXe(_1))
		{
			_0024xRb.m_muralInfo.UnlockedColors.Add(_1);
			_0024xRb._0024uGd();
		}
	}

	public DunHuangMuralRegionInfo _0024BXe(int _1)
	{
		return _0024xRb.m_muralInfo.PaintRegionInfos.Find((DunHuangMuralRegionInfo dunHuangMuralRegionInfo) => dunHuangMuralRegionInfo.RegionId == _1);
	}

	public void _0024cXe(List<DunHuangMuralRegionInfo> _1)
	{
		foreach (DunHuangMuralRegionInfo regionInfo in _1)
		{
			DunHuangMuralRegionInfo dunHuangMuralRegionInfo = _0024xRb.m_muralInfo.PaintRegionInfos.Find((DunHuangMuralRegionInfo dunHuangMuralRegionInfo2) => dunHuangMuralRegionInfo2.RegionId == regionInfo.RegionId);
			if (dunHuangMuralRegionInfo == null)
			{
				_0024xRb.m_muralInfo.PaintRegionInfos.Add(regionInfo._0024VGb());
				continue;
			}
			dunHuangMuralRegionInfo.SelectedColorId = regionInfo.SelectedColorId;
			dunHuangMuralRegionInfo.CurrentColor = regionInfo.CurrentColor.Copy();
		}
		_0024xRb._0024uGd();
	}

	public void _0024CXe(List<int> _1)
	{
		if (_0024xRb.m_muralInfo.PaintRegionInfos.RemoveAll((DunHuangMuralRegionInfo dunHuangMuralRegionInfo) => _1.Contains(dunHuangMuralRegionInfo.RegionId)) > 0)
		{
			_0024xRb._0024uGd();
		}
	}

	public bool _0024dXe(IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			if (_0024xRb.m_muralInfo.SharedMuralIds.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public void _0024DXe(int _1)
	{
		if (!_0024xRb.m_muralInfo.SharedMuralIds.Contains(_1))
		{
			_0024xRb.m_muralInfo.SharedMuralIds.Add(_1);
			_0024xRb._0024uGd();
		}
	}
}
