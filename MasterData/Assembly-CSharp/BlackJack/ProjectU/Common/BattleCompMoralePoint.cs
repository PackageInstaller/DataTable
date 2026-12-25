using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleCompMoralePoint : BattleCompBase, IBattleCompMoralePoint, IBattleCompBase, IBattleMoralPoint, IBattleEventProcessor
{
	protected ConfigDataBattleSceneMoraleInfo m_moralConf;

	protected int m_curMoral;

	protected IBattleCompFightBase m_compFight;

	protected IBattleCompProcessQueue m_compProcessQueue;

	public BattleCompMoralePoint(IBattleCompOwner p1, ConfigDataBattleSceneMoraleInfo p2)
		: base(p1)
	{
		m_moralConf = p2;
		m_curMoral = m_moralConf.InitPoint;
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compFight = m_owner._0024VDd();
		m_compProcessQueue = m_owner._0024sDd();
		return true;
	}

	public void _0024lVC(BattleEvent p1)
	{
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			if (p1 is BattleEventOnBattleTurnStart)
			{
				_0024DFd(m_moralConf.TurnStartAddPoint);
			}
		}
		else if (p1._0024bzA() == BattleEventType.BattleEventType_OnBattleTurnEnd && p1 is BattleEventOnBattleTurnEnd)
		{
			_0024DFd(m_moralConf.TurnEndAddPoint);
		}
	}

	public bool _0024rGd()
	{
		return _0024fFd();
	}

	public void _0024RGd(int p1, bool p2)
	{
		ConfigDataBattleSceneMoraleInfo configDataBattleSceneMoraleInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneMoraleInfo(p1);
		if (configDataBattleSceneMoraleInfo != null)
		{
			m_moralConf = configDataBattleSceneMoraleInfo;
			int p3 = (p2 ? m_curMoral : m_moralConf.InitPoint);
			_0024eFd(p3);
			m_compProcessQueue._0024Jbb(p1, m_curMoral);
		}
	}

	public int _0024cFd()
	{
		return m_curMoral;
	}

	public int _0024CFd()
	{
		return m_moralConf.MaxPoint;
	}

	public int _0024dFd()
	{
		return m_moralConf.MinPoint;
	}

	public void _0024DFd(int p1)
	{
		if (p1 != 0)
		{
			int curMoral = m_curMoral;
			m_curMoral += p1;
			m_curMoral = MathUtility.Clamp(m_curMoral, _0024dFd(), _0024CFd());
			p1 = m_curMoral - curMoral;
			if (p1 != 0)
			{
				BattleEventChangeMoralePoint p2 = new BattleEventChangeMoralePoint(p1, m_curMoral);
				m_compFight._0024wAd(p2);
				m_compProcessQueue._0024Ibb(curMoral, m_curMoral, p1);
			}
		}
	}

	public void _0024eFd(int p1)
	{
		int p2 = MathUtility.Clamp(p1, _0024dFd(), _0024CFd()) - m_curMoral;
		_0024DFd(p2);
	}

	public bool _0024fFd()
	{
		return true;
	}

	public int _0024FFd()
	{
		return m_moralConf.ID;
	}
}
