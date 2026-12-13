using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class JewelryPlanDataContainerBase : IJewelryPlanDataContainerBase
{
	private JewelryPlanDataSectionBase _0024tsb;

	public virtual void _0024oED(JewelryPlanDataSectionBase _1)
	{
		_0024tsb = _1;
	}

	public List<JewelryPlanInfo> _0024mbE(int _1)
	{
		return _0024tsb.m_jewelryPlanInfoList.FindAll((JewelryPlanInfo jewelryPlanInfo) => jewelryPlanInfo.m_charId == _1);
	}

	public JewelryPlanInfo _0024MbE(int _1)
	{
		throw new NotImplementedException();
	}

	public JewelryPlanInfo _0024nbE(int _1, int _1)
	{
		return _0024tsb.m_jewelryPlanInfoList.Find((JewelryPlanInfo jewelryPlanInfo) => jewelryPlanInfo.m_charId == _1 && jewelryPlanInfo.m_index == _1);
	}

	public bool _0024NbE(JewelryPlanInfo _1)
	{
		int charId = _1.m_charId;
		int index = _1.m_index;
		if (_0024nbE(charId, index) != null)
		{
			_0024tsb.m_jewelryPlanInfoList.RemoveAll((JewelryPlanInfo jewelryPlanInfo) => jewelryPlanInfo.m_charId == charId && jewelryPlanInfo.m_index == index);
		}
		_0024tsb.m_jewelryPlanInfoList.Add(_1);
		_0024tsb._0024uGd();
		return true;
	}

	public bool _0024obE(int _1, int _1)
	{
		throw new NotImplementedException();
	}
}
