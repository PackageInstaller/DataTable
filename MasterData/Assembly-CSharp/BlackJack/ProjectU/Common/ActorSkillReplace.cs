using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillReplace : ActorSkillNonNormalAttackBase
{
	private BattleActorChar _0024Bp;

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

	public override bool _0024CSC(out int _1, List<int> _1 = null)
	{
		if (!base._0024CSC(out _1, _1))
		{
			return false;
		}
		if (!_0024hTC(m_owner._0024SFC()))
		{
			_1 = 1033;
			return false;
		}
		return true;
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		m_charOwner._0024OjC();
		m_charOwner._0024Pab(m_charOwner, false);
		BattleGrid battleGrid = m_charOwner._0024SFC();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorBase battleActorBase = _0024GTC(battleGrid);
		if (battleActorBase != null)
		{
			_0024Bp = battleActorBase as BattleActorChar;
			m_owner._0024mab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
			battleActorBase._0024eEC();
			if (!_0024xFA())
			{
				battleActorBase._0024zfC(0);
			}
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		_0024rdA()._0024Lfd();
	}

	protected virtual BattleActorBase _0024GTC(BattleGrid _1)
	{
		Dictionary<PropertiesId, Fix64> _2 = null;
		PropertyUtil._0024Rf(out _2, _0024WFA(), InheritProperty);
		BattleActorBase battleActorBase = (_0024XFA() ? m_owner.Master : null);
		if (m_env._0024gQC()._0024dfd(_0024VFA(), m_charOwner._0024bFC(), _0024wFA(), (int)m_charOwner._0024gFC(), m_charOwner._0024FFC(), _1._0024DH().m_x, _1._0024DH().m_y, _2, out var _3, out var _, battleActorBase))
		{
			m_charOwner._0024IiC(_3 as BattleActorChar);
			return _3;
		}
		return null;
	}

	protected override bool _0024GSC(BattleGrid _1)
	{
		if (!base._0024GSC(_1))
		{
			return false;
		}
		return _0024hTC(_1);
	}

	protected virtual bool _0024hTC(BattleGrid _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_0024VFA());
		if (!_1._0024gH(configDataCharacterInfo.MoveType))
		{
			return false;
		}
		return true;
	}

	protected int _0024VFA()
	{
		return m_conf.FuncParams.get_Item(0);
	}

	protected int _0024wFA()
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

	protected BattleActorChar _0024WFA()
	{
		if (m_conf.FuncParams.Count > 4 && m_conf.FuncParams.get_Item(4) != 0 && m_charOwner.Master != null)
		{
			return m_charOwner.Master;
		}
		return m_charOwner;
	}

	protected bool _0024xFA()
	{
		if (m_conf.FuncParams.Count > 5 && m_conf.FuncParams.get_Item(5) != 0)
		{
			return false;
		}
		return true;
	}

	protected bool _0024XFA()
	{
		if (m_conf.FuncParams.Count > 6 && m_conf.FuncParams.get_Item(6) != 0)
		{
			return true;
		}
		return false;
	}
}
