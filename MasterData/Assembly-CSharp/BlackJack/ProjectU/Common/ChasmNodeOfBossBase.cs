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

	public string _0024UCd()
	{
		return m_killerUserId;
	}

	public override bool _0024sCd()
	{
		if (!base._0024sCd())
		{
			return false;
		}
		if (string.IsNullOrEmpty(_0024UCd()))
		{
			return false;
		}
		return true;
	}

	public void _0024vCd(string _1)
	{
		m_killerUserId = _1;
	}

	public bool _0024VCd()
	{
		return !string.IsNullOrEmpty(m_killerUserId);
	}

	public int _0024wCd()
	{
		if (_0024pCd().NodeParam.Count >= 1)
		{
			return _0024pCd().NodeParam.get_Item(0);
		}
		return 0;
	}
}
