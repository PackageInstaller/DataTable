using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompHpInherit : BattleCompBase, IBattleCompHpInherit, IBattleCompBase
{
	protected Dictionary<int, int> m_actorId2HpRemainPercent;

	protected Dictionary<int, int> m_charId2HpRemainPercent;

	public Dictionary<int, int> m_actorId2HpRemainValue = new Dictionary<int, int>();

	public Dictionary<int, int> m_charId2HpRemainValue = new Dictionary<int, int>();

	public BattleCompHpInherit(IBattleCompOwner _1, Dictionary<int, int> _1, Dictionary<int, int> _1, Dictionary<int, int> _1, Dictionary<int, int> _1)
		: base(_1)
	{
		m_actorId2HpRemainPercent = new Dictionary<int, int>(_1);
		m_charId2HpRemainPercent = new Dictionary<int, int>(_1);
		m_actorId2HpRemainValue = new Dictionary<int, int>(_1);
		m_charId2HpRemainValue = new Dictionary<int, int>(_1);
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		BattleRecord battleRecord = m_owner._0024vCd()._0024XAd();
		battleRecord.m_actorId2HpRemainPercent.Clear();
		battleRecord.m_charId2HpRemainPercent.Clear();
		battleRecord.m_actorId2HpRemainValue.Clear();
		battleRecord.m_charId2HpRemainValue.Clear();
		battleRecord.m_actorId2HpRemainPercent = new Dictionary<int, int>(m_actorId2HpRemainPercent);
		battleRecord.m_charId2HpRemainPercent = new Dictionary<int, int>(m_charId2HpRemainPercent);
		battleRecord.m_actorId2HpRemainValue = new Dictionary<int, int>(m_actorId2HpRemainValue);
		battleRecord.m_charId2HpRemainValue = new Dictionary<int, int>(m_charId2HpRemainValue);
		return true;
	}

	public Dictionary<int, int> _0024oFd()
	{
		return m_actorId2HpRemainPercent;
	}

	public Dictionary<int, int> _0024OFd()
	{
		return m_actorId2HpRemainValue;
	}
}
