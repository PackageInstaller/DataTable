using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillReplace : ActorSkillNonNormalAttackBase
{
	private BattleActorChar _0024kp;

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

	public ActorSkillReplace(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	public override bool _0024bTC(out int p1, List<int> p2 = null)
	{
		if (!base._0024bTC(out p1, p2))
		{
			return false;
		}
		if (!_0024HUC(m_owner._0024oGC()))
		{
			p1 = 1033;
			return false;
		}
		return true;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		m_charOwner._0024KkC();
		m_charOwner._0024uAb(m_charOwner, p3: false);
		BattleGrid p4 = m_charOwner._0024oGC();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorBase battleActorBase = _0024hUC(p4);
		if (battleActorBase != null)
		{
			_0024kp = battleActorBase as BattleActorChar;
			m_owner._0024QAb(m_owner, battleActorBase, actionProcessAttackBase.m_id);
			battleActorBase._0024ZfC();
			if (!_0024jgA())
			{
				battleActorBase._0024UgC(0);
			}
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		_0024wdA()._0024Ngd();
	}

	protected virtual BattleActorBase _0024hUC(BattleGrid p1)
	{
		Dictionary<PropertiesId, Fix64> p2 = null;
		PropertyUtil._0024Rf(out p2, _0024IgA(), InheritProperty);
		BattleActorBase p3 = (_0024JgA() ? m_owner.Master : null);
		if (m_env._0024ERC()._0024fgd(_0024HgA(), m_charOwner._0024WgC(), _0024igA(), (int)m_charOwner._0024BGC(), m_charOwner._0024bGC(), p1._0024DH().m_x, p1._0024DH().m_y, p2, out var p4, out var _, p3))
		{
			m_charOwner._0024EjC(p4 as BattleActorChar);
			return p4;
		}
		return null;
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (!base._0024fTC(p1))
		{
			return false;
		}
		return _0024HUC(p1);
	}

	protected virtual bool _0024HUC(BattleGrid p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_0024HgA());
		if (!p1._0024gH(configDataCharacterInfo.MoveType))
		{
			return false;
		}
		return true;
	}

	protected int _0024HgA()
	{
		return m_conf.FuncParams.get_Item(0);
	}

	protected int _0024igA()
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

	protected BattleActorChar _0024IgA()
	{
		if (m_conf.FuncParams.Count > 4 && m_conf.FuncParams.get_Item(4) != 0 && m_charOwner.Master != null)
		{
			return m_charOwner.Master;
		}
		return m_charOwner;
	}

	protected bool _0024jgA()
	{
		if (m_conf.FuncParams.Count > 5 && m_conf.FuncParams.get_Item(5) != 0)
		{
			return false;
		}
		return true;
	}

	protected bool _0024JgA()
	{
		if (m_conf.FuncParams.Count > 6 && m_conf.FuncParams.get_Item(6) != 0)
		{
			return true;
		}
		return false;
	}
}
