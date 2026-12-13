using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class PushDataContainerBase : IPushDataContainerBase
{
	private PushDataSectionBase _0024DPb;

	public virtual void _0024bye(PushDataSectionBase _1)
	{
		_0024DPb = _1;
	}

	public bool _0024XXe(SystemPushType _1)
	{
		if (_0024DPb.m_openPushTypes.Add(_1))
		{
			_0024DPb._0024scd();
			return true;
		}
		return false;
	}

	public bool _0024yXe(SystemPushType _1)
	{
		if (_0024DPb.m_openPushTypes.Remove(_1))
		{
			_0024DPb._0024scd();
			return true;
		}
		return false;
	}

	public HashSet<SystemPushType> _0024YXe()
	{
		return _0024DPb.m_openPushTypes;
	}

	public bool _0024zXe(SystemPushType _1)
	{
		if (_0024DPb.m_newPushTypes.Add(_1))
		{
			_0024DPb._0024scd();
			return true;
		}
		return false;
	}

	public HashSet<SystemPushType> _0024ZXe()
	{
		return _0024DPb.m_newPushTypes;
	}

	public bool _0024aye()
	{
		return _0024DPb.m_isAlreadyGotReward;
	}

	public void _0024Aye()
	{
		_0024DPb.m_isAlreadyGotReward = true;
		_0024DPb._0024scd();
	}
}
