using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RedPointDataContainerBase : IRedPointDataContainerBase
{
	private RedPointDataSectionBase _0024bSb;

	public virtual void _0024UED(RedPointDataSectionBase _1)
	{
		_0024bSb = _1;
	}

	public bool _0024MEE()
	{
		return _0024bSb.m_redPointData.CharSetupInited;
	}

	public RedPointCharSetUpInfo _0024nEE()
	{
		return _0024bSb.m_redPointData.CharsSetUpInfo;
	}

	public void _0024NEE(RedPointCharSetUpInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (!_0024bSb.m_redPointData.CharSetupInited)
		{
			_0024bSb.m_redPointData.CharSetupInited = true;
			_0024bSb.m_redPointData.CharsSetUpInfo = _1;
		}
		else
		{
			_0024bSb.m_redPointData.CharsSetUpInfo.CloseAllCharsRedPoint = _1.CloseAllCharsRedPoint;
			foreach (KeyValuePair<int, bool> item in _1.SpecialCharsRedPoint)
			{
				if (_1.CharSetupInfo.TryGetValue(item.Key, out var value) && value != null && value.Count != 0)
				{
					_0024bSb.m_redPointData.CharsSetUpInfo.SpecialCharsRedPoint.set_Item(item.Key, item.Value);
					_0024bSb.m_redPointData.CharsSetUpInfo.CharSetupInfo.set_Item(item.Key, value);
				}
			}
		}
		_0024bSb._0024uGd();
	}
}
