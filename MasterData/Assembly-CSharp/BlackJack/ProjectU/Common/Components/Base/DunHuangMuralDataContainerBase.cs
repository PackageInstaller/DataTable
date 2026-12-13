using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DunHuangMuralDataContainerBase : IDunHuangMuralDataContainerBase
{
	private DunHuangMuralDataSectionBase _0024Apb;

	public virtual void _0024hZd(DunHuangMuralDataSectionBase _1)
	{
		_0024Apb = _1;
	}

	public List<int> _0024gre()
	{
		return _0024Apb.m_muralInfo.UnlockedColors;
	}

	public bool _0024Gre(int _1)
	{
		return _0024Apb.m_muralInfo.UnlockedColors.Contains(_1);
	}

	public void _0024hre(int _1)
	{
		if (!_0024Gre(_1))
		{
			_0024Apb.m_muralInfo.UnlockedColors.Add(_1);
			_0024Apb._0024scd();
		}
	}

	public DunHuangMuralRegionInfo _0024Hre(int _1)
	{
		return _0024Apb.m_muralInfo.PaintRegionInfos.Find((DunHuangMuralRegionInfo dunHuangMuralRegionInfo) => dunHuangMuralRegionInfo.RegionId == _1);
	}

	public void _0024ire(List<DunHuangMuralRegionInfo> _1)
	{
		foreach (DunHuangMuralRegionInfo regionInfo in _1)
		{
			DunHuangMuralRegionInfo dunHuangMuralRegionInfo = _0024Apb.m_muralInfo.PaintRegionInfos.Find((DunHuangMuralRegionInfo dunHuangMuralRegionInfo2) => dunHuangMuralRegionInfo2.RegionId == regionInfo.RegionId);
			if (dunHuangMuralRegionInfo == null)
			{
				_0024Apb.m_muralInfo.PaintRegionInfos.Add(regionInfo._0024tGb());
				continue;
			}
			dunHuangMuralRegionInfo.SelectedColorId = regionInfo.SelectedColorId;
			dunHuangMuralRegionInfo.CurrentColor = regionInfo.CurrentColor.Copy();
		}
		_0024Apb._0024scd();
	}

	public void _0024Ire(List<int> _1)
	{
		if (_0024Apb.m_muralInfo.PaintRegionInfos.RemoveAll((DunHuangMuralRegionInfo dunHuangMuralRegionInfo) => _1.Contains(dunHuangMuralRegionInfo.RegionId)) > 0)
		{
			_0024Apb._0024scd();
		}
	}

	public bool _0024jre(IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			if (_0024Apb.m_muralInfo.SharedMuralIds.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public void _0024Jre(int _1)
	{
		if (!_0024Apb.m_muralInfo.SharedMuralIds.Contains(_1))
		{
			_0024Apb.m_muralInfo.SharedMuralIds.Add(_1);
			_0024Apb._0024scd();
		}
	}
}
