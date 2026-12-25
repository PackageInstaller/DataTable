using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class PushDataContainerBase : IPushDataContainerBase
{
	private PushDataSectionBase _0024WSb;

	public virtual void _0024agE(PushDataSectionBase p1)
	{
		_0024WSb = p1;
	}

	public bool _0024WFE(SystemPushType p1)
	{
		if (_0024WSb.m_openPushTypes.Add(p1))
		{
			_0024WSb._0024wHd();
			return true;
		}
		return false;
	}

	public bool _0024xFE(SystemPushType p1)
	{
		if (_0024WSb.m_openPushTypes.Remove(p1))
		{
			_0024WSb._0024wHd();
			return true;
		}
		return false;
	}

	public HashSet<SystemPushType> _0024XFE()
	{
		return _0024WSb.m_openPushTypes;
	}

	public bool _0024yFE(SystemPushType p1)
	{
		if (_0024WSb.m_newPushTypes.Add(p1))
		{
			_0024WSb._0024wHd();
			return true;
		}
		return false;
	}

	public HashSet<SystemPushType> _0024YFE()
	{
		return _0024WSb.m_newPushTypes;
	}

	public bool _0024zFE()
	{
		return _0024WSb.m_isAlreadyGotReward;
	}

	public void _0024ZFE()
	{
		_0024WSb.m_isAlreadyGotReward = true;
		_0024WSb._0024wHd();
	}
}
