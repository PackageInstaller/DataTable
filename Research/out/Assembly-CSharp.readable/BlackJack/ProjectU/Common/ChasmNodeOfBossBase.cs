using System;

namespace BlackJack.ProjectU.Common;

public class ChasmNodeOfBossBase : ChasmNodeBase, IChasmNodeOfBossBase, IChasmNodeBase
{
	protected string m_killerUserId;

	public ChasmNodeOfBossBase(IGlobalEventOfChasmBase p1, int p2, bool p3, DateTime p4, string p5)
		: base(p1, p2, p3, p4)
	{
		m_killerUserId = p5;
	}

	public string _0024Yid()
	{
		return m_killerUserId;
	}

	public override bool _0024wid()
	{
		if (!base._0024wid())
		{
			return false;
		}
		if (string.IsNullOrEmpty(_0024Yid()))
		{
			return false;
		}
		return true;
	}

	public void _0024zid(string p1)
	{
		m_killerUserId = p1;
	}

	public bool _0024Zid()
	{
		return !string.IsNullOrEmpty(m_killerUserId);
	}

	public int _0024aId()
	{
		if (_0024tid().NodeParam.Count >= 1)
		{
			return _0024tid().NodeParam.get_Item(0);
		}
		return 0;
	}
}
