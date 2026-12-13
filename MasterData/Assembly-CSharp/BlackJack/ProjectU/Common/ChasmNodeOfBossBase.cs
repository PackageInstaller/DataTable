using System;

namespace BlackJack.ProjectU.Common;

public class ChasmNodeOfBossBase : ChasmNodeBase, IChasmNodeOfBossBase, IChasmNodeBase
{
	protected string m_killerUserId;

	public ChasmNodeOfBossBase(IGlobalEventOfChasmBase _1, int _1, bool _1, DateTime _1, string _1)
		: base(_1, _1, _1, _1)
	{
		m_killerUserId = _1;
	}

	public string _0024Whd()
	{
		return m_killerUserId;
	}

	public override bool _0024uhd()
	{
		if (!base._0024uhd())
		{
			return false;
		}
		if (string.IsNullOrEmpty(_0024Whd()))
		{
			return false;
		}
		return true;
	}

	public void _0024xhd(string _1)
	{
		m_killerUserId = _1;
	}

	public bool _0024Xhd()
	{
		return !string.IsNullOrEmpty(m_killerUserId);
	}

	public int _0024yhd()
	{
		if (_0024rhd().NodeParam.Count >= 1)
		{
			return _0024rhd().NodeParam.get_Item(0);
		}
		return 0;
	}
}
