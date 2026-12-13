using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleCompMoralePoint : BattleCompBase, IBattleCompMoralePoint, IBattleCompBase, IBattleMoralPoint, IBattleEventProcessor
{
	protected ConfigDataBattleSceneMoraleInfo m_moralConf;

	protected int m_curMoral;

	protected IBattleCompFightBase m_compFight;

	protected IBattleCompProcessQueue m_compProcessQueue;

	public BattleCompMoralePoint(IBattleCompOwner _1, ConfigDataBattleSceneMoraleInfo _1)
		: base(_1)
	{
		m_moralConf = _1;
		m_curMoral = m_moralConf.InitPoint;
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_compFight = m_owner._0024TCd();
		m_compProcessQueue = m_owner._0024qCd();
		return true;
	}

	public void _0024KUC(BattleEvent _1)
	{
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			if (_1 is BattleEventOnBattleTurnStart)
			{
				_0024BEd(m_moralConf.TurnStartAddPoint);
			}
		}
		else if (_1._0024GYA() == BattleEventType.BattleEventType_OnBattleTurnEnd && _1 is BattleEventOnBattleTurnEnd)
		{
			_0024BEd(m_moralConf.TurnEndAddPoint);
		}
	}

	public bool _0024pFd()
	{
		return _0024dEd();
	}

	public void _0024PFd(int _1, bool _1)
	{
		ConfigDataBattleSceneMoraleInfo configDataBattleSceneMoraleInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneMoraleInfo(_1);
		if (configDataBattleSceneMoraleInfo != null)
		{
			m_moralConf = configDataBattleSceneMoraleInfo;
			int num = (_1 ? m_curMoral : m_moralConf.InitPoint);
			_0024cEd(num);
			m_compProcessQueue._0024EAb(_1, m_curMoral);
		}
	}

	public int _0024aEd()
	{
		return m_curMoral;
	}

	public int _0024AEd()
	{
		return m_moralConf.MaxPoint;
	}

	public int _0024bEd()
	{
		return m_moralConf.MinPoint;
	}

	public void _0024BEd(int _1)
	{
		if (_1 != 0)
		{
			int curMoral = m_curMoral;
			m_curMoral += _1;
			m_curMoral = MathUtility.Clamp(m_curMoral, _0024bEd(), _0024AEd());
			_1 = m_curMoral - curMoral;
			if (_1 != 0)
			{
				BattleEventChangeMoralePoint battleEventChangeMoralePoint = new BattleEventChangeMoralePoint(_1, m_curMoral);
				m_compFight._0024vZC(battleEventChangeMoralePoint);
				m_compProcessQueue._0024eAb(curMoral, m_curMoral, _1);
			}
		}
	}

	public void _0024cEd(int _1)
	{
		int num = MathUtility.Clamp(_1, _0024bEd(), _0024AEd()) - m_curMoral;
		_0024BEd(num);
	}

	public bool _0024dEd()
	{
		return true;
	}

	public int _0024DEd()
	{
		return m_moralConf.ID;
	}
}
