using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RedPointDataContainerBase : IRedPointDataContainerBase
{
	private RedPointDataSectionBase _0024EPb;

	public virtual void _0024xZd(RedPointDataSectionBase _1)
	{
		_0024EPb = _1;
	}

	public bool _0024eye()
	{
		return _0024EPb.m_redPointData.CharSetupInited;
	}

	public RedPointCharSetUpInfo _0024Eye()
	{
		return _0024EPb.m_redPointData.CharsSetUpInfo;
	}

	public void _0024fye(RedPointCharSetUpInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (!_0024EPb.m_redPointData.CharSetupInited)
		{
			_0024EPb.m_redPointData.CharSetupInited = true;
			_0024EPb.m_redPointData.CharsSetUpInfo = _1;
		}
		else
		{
			_0024EPb.m_redPointData.CharsSetUpInfo.CloseAllCharsRedPoint = _1.CloseAllCharsRedPoint;
			foreach (KeyValuePair<int, bool> item in _1.SpecialCharsRedPoint)
			{
				if (_1.CharSetupInfo.TryGetValue(item.Key, out var value) && value != null && value.Count != 0)
				{
					_0024EPb.m_redPointData.CharsSetUpInfo.SpecialCharsRedPoint.set_Item(item.Key, item.Value);
					_0024EPb.m_redPointData.CharsSetUpInfo.CharSetupInfo.set_Item(item.Key, value);
				}
			}
		}
		_0024EPb._0024scd();
	}
}
