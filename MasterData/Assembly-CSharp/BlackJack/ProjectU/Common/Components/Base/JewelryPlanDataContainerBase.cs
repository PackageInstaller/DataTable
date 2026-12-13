using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class JewelryPlanDataContainerBase : IJewelryPlanDataContainerBase
{
	private JewelryPlanDataSectionBase _0024Wpb;

	public virtual void _0024QZd(JewelryPlanDataSectionBase _1)
	{
		_0024Wpb = _1;
	}

	public List<JewelryPlanInfo> _0024sUe(int _1)
	{
		return _0024Wpb.m_jewelryPlanInfoList.FindAll((JewelryPlanInfo jewelryPlanInfo) => jewelryPlanInfo.m_charId == _1);
	}

	public JewelryPlanInfo _0024SUe(int _1)
	{
		throw new NotImplementedException();
	}

	public JewelryPlanInfo _0024tUe(int _1, int _1)
	{
		return _0024Wpb.m_jewelryPlanInfoList.Find((JewelryPlanInfo jewelryPlanInfo) => jewelryPlanInfo.m_charId == _1 && jewelryPlanInfo.m_index == _1);
	}

	public bool _0024TUe(JewelryPlanInfo _1)
	{
		int charId = _1.m_charId;
		int index = _1.m_index;
		if (_0024tUe(charId, index) != null)
		{
			_0024Wpb.m_jewelryPlanInfoList.RemoveAll((JewelryPlanInfo jewelryPlanInfo) => jewelryPlanInfo.m_charId == charId && jewelryPlanInfo.m_index == index);
		}
		_0024Wpb.m_jewelryPlanInfoList.Add(_1);
		_0024Wpb._0024scd();
		return true;
	}

	public bool _0024uUe(int _1, int _1)
	{
		throw new NotImplementedException();
	}
}
