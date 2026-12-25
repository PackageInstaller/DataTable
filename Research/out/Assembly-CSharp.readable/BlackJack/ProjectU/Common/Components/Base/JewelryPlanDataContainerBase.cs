using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class JewelryPlanDataContainerBase : IJewelryPlanDataContainerBase
{
	private JewelryPlanDataSectionBase _0024PSb;

	public virtual void _0024qFD(JewelryPlanDataSectionBase p1)
	{
		_0024PSb = p1;
	}

	public List<JewelryPlanInfo> _0024bCE(int p1)
	{
		return _0024PSb.m_jewelryPlanInfoList.FindAll((JewelryPlanInfo jewelryPlanInfo) => jewelryPlanInfo.m_charId == p1);
	}

	public JewelryPlanInfo _0024BCE(int p1)
	{
		throw new NotImplementedException();
	}

	public JewelryPlanInfo _0024cCE(int p1, int p2)
	{
		return _0024PSb.m_jewelryPlanInfoList.Find((JewelryPlanInfo jewelryPlanInfo) => jewelryPlanInfo.m_charId == p1 && jewelryPlanInfo.m_index == p2);
	}

	public bool _0024CCE(JewelryPlanInfo p1)
	{
		int charId = p1.m_charId;
		int index = p1.m_index;
		if (_0024cCE(charId, index) != null)
		{
			_0024PSb.m_jewelryPlanInfoList.RemoveAll((JewelryPlanInfo jewelryPlanInfo) => jewelryPlanInfo.m_charId == charId && jewelryPlanInfo.m_index == index);
		}
		_0024PSb.m_jewelryPlanInfoList.Add(p1);
		_0024PSb._0024wHd();
		return true;
	}

	public bool _0024dCE(int p1, int p2)
	{
		throw new NotImplementedException();
	}
}
