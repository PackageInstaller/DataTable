using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompHpInherit : BattleCompBase, IBattleCompHpInherit, IBattleCompBase
{
	protected Dictionary<int, int> m_actorId2HpRemainPercent;

	protected Dictionary<int, int> m_charId2HpRemainPercent;

	public Dictionary<int, int> m_actorId2HpRemainValue = new Dictionary<int, int>();

	public Dictionary<int, int> m_charId2HpRemainValue = new Dictionary<int, int>();

	public BattleCompHpInherit(IBattleCompOwner p1, Dictionary<int, int> p2, Dictionary<int, int> p3, Dictionary<int, int> p4, Dictionary<int, int> p5)
		: base(p1)
	{
		m_actorId2HpRemainPercent = new Dictionary<int, int>(p2);
		m_charId2HpRemainPercent = new Dictionary<int, int>(p3);
		m_actorId2HpRemainValue = new Dictionary<int, int>(p4);
		m_charId2HpRemainValue = new Dictionary<int, int>(p5);
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		BattleRecord battleRecord = m_owner._0024xDd()._0024YBd();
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

	public Dictionary<int, int> _0024qGd()
	{
		return m_actorId2HpRemainPercent;
	}

	public Dictionary<int, int> _0024QGd()
	{
		return m_actorId2HpRemainValue;
	}
}
