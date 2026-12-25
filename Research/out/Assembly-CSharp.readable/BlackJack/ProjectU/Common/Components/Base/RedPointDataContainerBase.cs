using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RedPointDataContainerBase : IRedPointDataContainerBase
{
	private RedPointDataSectionBase _0024XSb;

	public virtual void _0024WFD(RedPointDataSectionBase p1)
	{
		_0024XSb = p1;
	}

	public bool _0024dgE()
	{
		return _0024XSb.m_redPointData.CharSetupInited;
	}

	public RedPointCharSetUpInfo _0024DgE()
	{
		return _0024XSb.m_redPointData.CharsSetUpInfo;
	}

	public void _0024egE(RedPointCharSetUpInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (!_0024XSb.m_redPointData.CharSetupInited)
		{
			_0024XSb.m_redPointData.CharSetupInited = true;
			_0024XSb.m_redPointData.CharsSetUpInfo = p1;
		}
		else
		{
			_0024XSb.m_redPointData.CharsSetUpInfo.CloseAllCharsRedPoint = p1.CloseAllCharsRedPoint;
			foreach (KeyValuePair<int, bool> item in p1.SpecialCharsRedPoint)
			{
				if (p1.CharSetupInfo.TryGetValue(item.Key, out var value) && value != null && value.Count != 0)
				{
					_0024XSb.m_redPointData.CharsSetUpInfo.SpecialCharsRedPoint.set_Item(item.Key, item.Value);
					_0024XSb.m_redPointData.CharsSetUpInfo.CharSetupInfo.set_Item(item.Key, value);
				}
			}
		}
		_0024XSb._0024wHd();
	}
}
