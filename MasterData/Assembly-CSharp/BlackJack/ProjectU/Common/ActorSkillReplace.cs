using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillReplace : ActorSkillNonNormalAttackBase
{
	private BattleActorChar _0024hp;

	protected int InheritProperty
	{
		get
		{
			if (m_conf.FuncParams.Count <= 3)
			{
				return 0;
			}
			return m_conf.FuncParams.get_Item(3);
		}
	}

	public ActorSkillReplace(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	public override bool _0024FoC(out int _1, List<int> _1 = null)
	{
		if (!base._0024FoC(out _1, _1))
		{
			return false;
		}
		if (!_0024KpC(m_owner._0024WbC()))
		{
			_1 = 1033;
			return false;
		}
		return true;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		m_charOwner._0024SEC();
		m_charOwner._0024oab(m_charOwner, false);
		BattleGrid battleGrid = m_charOwner._0024WbC();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorBase battleActorBase = _0024kpC(battleGrid);
		if (battleActorBase != null)
		{
			_0024hp = battleActorBase as BattleActorChar;
			m_owner._0024Kab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
			battleActorBase._0024IaC();
			if (!_0024ZFA())
			{
				battleActorBase._0024dbC(0);
			}
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		_0024TdA()._0024JAd();
	}

	protected virtual BattleActorBase _0024kpC(BattleGrid _1)
	{
		Dictionary<PropertiesId, Fix64> _2 = null;
		PropertyUtil._0024rf(out _2, _0024zFA(), InheritProperty);
		BattleActorBase battleActorBase = (_0024agA() ? m_owner.Master : null);
		if (m_env._0024JmC()._0024bAd(_0024yFA(), m_charOwner._0024fbC(), _0024YFA(), (int)m_charOwner._0024kbC(), m_charOwner._0024JbC(), _1._0024dH().m_x, _1._0024dH().m_y, _2, out var _3, out var _, battleActorBase))
		{
			m_charOwner._0024nDC(_3 as BattleActorChar);
			return _3;
		}
		return null;
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (!base._0024JoC(_1))
		{
			return false;
		}
		return _0024KpC(_1);
	}

	protected virtual bool _0024KpC(BattleGrid _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_0024yFA());
		if (!_1._0024FH(configDataCharacterInfo.MoveType))
		{
			return false;
		}
		return true;
	}

	protected int _0024yFA()
	{
		return m_conf.FuncParams.get_Item(0);
	}

	protected int _0024YFA()
	{
		if (m_conf.FuncParams.Count > 2)
		{
			if (m_conf.FuncParams.get_Item(2) == 0)
			{
				return m_owner.GetHpPercent();
			}
			if (m_conf.FuncParams.get_Item(2) > 0)
			{
				return m_conf.FuncParams.get_Item(2);
			}
		}
		return 10000;
	}

	protected BattleActorChar _0024zFA()
	{
		if (m_conf.FuncParams.Count > 4 && m_conf.FuncParams.get_Item(4) != 0 && m_charOwner.Master != null)
		{
			return m_charOwner.Master;
		}
		return m_charOwner;
	}

	protected bool _0024ZFA()
	{
		if (m_conf.FuncParams.Count > 5 && m_conf.FuncParams.get_Item(5) != 0)
		{
			return false;
		}
		return true;
	}

	protected bool _0024agA()
	{
		if (m_conf.FuncParams.Count > 6 && m_conf.FuncParams.get_Item(6) != 0)
		{
			return true;
		}
		return false;
	}
}
