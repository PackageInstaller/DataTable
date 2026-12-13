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

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compFight = m_owner._0024RyC();
		m_compProcessQueue = m_owner._0024oyC();
		return true;
	}

	public void _0024iqC(BattleEvent _1)
	{
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			if (_1 is BattleEventOnBattleTurnStart)
			{
				_0024ZZC(m_moralConf.TurnStartAddPoint);
			}
		}
		else if (_1._0024FYA() == BattleEventType.BattleEventType_OnBattleTurnEnd && _1 is BattleEventOnBattleTurnEnd)
		{
			_0024ZZC(m_moralConf.TurnEndAddPoint);
		}
	}

	public bool _0024nbd()
	{
		return _0024bad();
	}

	public void _0024Nbd(int _1, bool _1)
	{
		ConfigDataBattleSceneMoraleInfo configDataBattleSceneMoraleInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneMoraleInfo(_1);
		if (configDataBattleSceneMoraleInfo != null)
		{
			m_moralConf = configDataBattleSceneMoraleInfo;
			int num = (_1 ? m_curMoral : m_moralConf.InitPoint);
			_0024aad(num);
			m_compProcessQueue._0024dAb(_1, m_curMoral);
		}
	}

	public int _0024yZC()
	{
		return m_curMoral;
	}

	public int _0024YZC()
	{
		return m_moralConf.MaxPoint;
	}

	public int _0024zZC()
	{
		return m_moralConf.MinPoint;
	}

	public void _0024ZZC(int _1)
	{
		if (_1 != 0)
		{
			int curMoral = m_curMoral;
			m_curMoral += _1;
			m_curMoral = MathUtility.Clamp(m_curMoral, _0024zZC(), _0024YZC());
			_1 = m_curMoral - curMoral;
			if (_1 != 0)
			{
				BattleEventChangeMoralePoint battleEventChangeMoralePoint = new BattleEventChangeMoralePoint(_1, m_curMoral);
				m_compFight._0024tvC(battleEventChangeMoralePoint);
				m_compProcessQueue._0024CAb(curMoral, m_curMoral, _1);
			}
		}
	}

	public void _0024aad(int _1)
	{
		int num = MathUtility.Clamp(_1, _0024zZC(), _0024YZC()) - m_curMoral;
		_0024ZZC(num);
	}

	public bool _0024bad()
	{
		return true;
	}

	public int _0024Bad()
	{
		return m_moralConf.ID;
	}
}
