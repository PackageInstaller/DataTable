using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class PushDataContainerBase : IPushDataContainerBase
{
	private PushDataSectionBase _0024aSb;

	public virtual void _0024JEE(PushDataSectionBase _1)
	{
		_0024aSb = _1;
	}

	public bool _0024gEE(SystemPushType _1)
	{
		if (_0024aSb.m_openPushTypes.Add(_1))
		{
			_0024aSb._0024uGd();
			return true;
		}
		return false;
	}

	public bool _0024GEE(SystemPushType _1)
	{
		if (_0024aSb.m_openPushTypes.Remove(_1))
		{
			_0024aSb._0024uGd();
			return true;
		}
		return false;
	}

	public HashSet<SystemPushType> _0024hEE()
	{
		return _0024aSb.m_openPushTypes;
	}

	public bool _0024HEE(SystemPushType _1)
	{
		if (_0024aSb.m_newPushTypes.Add(_1))
		{
			_0024aSb._0024uGd();
			return true;
		}
		return false;
	}

	public HashSet<SystemPushType> _0024iEE()
	{
		return _0024aSb.m_newPushTypes;
	}

	public bool _0024IEE()
	{
		return _0024aSb.m_isAlreadyGotReward;
	}

	public void _0024jEE()
	{
		_0024aSb.m_isAlreadyGotReward = true;
		_0024aSb._0024uGd();
	}
}
