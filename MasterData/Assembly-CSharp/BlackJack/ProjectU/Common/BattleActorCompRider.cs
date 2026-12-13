using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompRider : BattleActorCompBase, IBattleActorCompRider, IBattleActorComp, ICommonActorComp, IBattleActorRider, ILogicEventListener
{
	protected ConfigDataBattleActorRiderInfo m_configRiderInfo;

	private IBattleActorBufContainer _0024co;

	protected IBattleActorCompMoveable m_compMoveable;

	protected int m_lastDamageSkillId;

	protected int m_preActionMoveDistance;

	protected bool m_delayGetOffRider;

	public BattleActorCompRider(IBattleActorCompOwner _1, int _1)
		: base(_1)
	{
		m_configRiderInfo = ConfigDataLoader.Instance.GetConfigDataBattleActorRiderInfo(_1);
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024co = m_owner._0024WNC();
		m_compMoveable = ((IBattleActorCharCompOwner)m_owner)._0024pNC();
		m_owner._0024TNC()._0024vbC(this);
		return true;
	}

	public bool _0024gFC()
	{
		int riderBufId = m_configRiderInfo.RiderBufId;
		return _0024co._0024QBC(riderBufId) != null;
	}

	public int _0024GFC()
	{
		int shiBufId = m_configRiderInfo.ShiBufId;
		return _0024co._0024QBC(shiBufId)?._0024xK() ?? 0;
	}

	public void _0024tMC()
	{
		int num = m_compMoveable._0024IEC() - m_preActionMoveDistance;
		_0024YbA(num);
		m_preActionMoveDistance = 0;
		_0024vbA();
	}

	public void _0024TMC(BattleActorChar _1)
	{
		m_lastDamageSkillId = 0;
		_0024WbA();
	}

	public void _0024uMC()
	{
		int num = m_compMoveable._0024GEC();
		_0024YbA(num);
		if (num > 0)
		{
			m_preActionMoveDistance = num;
		}
	}

	public LogicEventCategory _0024ZkC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	public void _0024aKC(LogicEvent _1)
	{
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_OnEnterBattle)
		{
			_0024UbA();
		}
		else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_OnHit)
		{
			DamageInfo damageInfo = (_1 as LogicEventOnHit).DamageInfo;
			_0024VbA(damageInfo);
		}
		else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BufDetach)
		{
			LogicEventBufDetach logicEventBufDetach = _1 as LogicEventBufDetach;
			if (logicEventBufDetach.Buf._0024wK() == m_configRiderInfo.ShiBufId && !logicEventBufDetach.IsReplace && m_owner is BattleActorChar battleActorChar)
			{
				m_delayGetOffRider = true;
				battleActorChar._0024KAb(battleActorChar._0024EbC(), -1 * m_configRiderInfo.MaxShiLevel);
			}
		}
		else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BufAttach)
		{
			LogicEventBufAttach logicEventBufAttach = _1 as LogicEventBufAttach;
			if (logicEventBufAttach.Buf._0024wK() == m_configRiderInfo.ShiBufId && m_owner is BattleActorChar battleActorChar2)
			{
				int num = logicEventBufAttach.Buf._0024xK();
				battleActorChar2._0024KAb(battleActorChar2._0024EbC(), 0, num);
				if (m_owner._0024tNC()._0024gzC() != m_owner)
				{
					_0024vbA();
				}
			}
		}
		else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_ActorLeaveBattle)
		{
			BattleActorChar actor = (_1 as LogicEventActorLeaveBattle).Actor;
			if (actor._0024EbC() == m_owner._0024uNC()._0024EbC() && actor._0024sEC() && !actor._0024QbC())
			{
				_0024WbA();
			}
		}
	}

	protected void _0024UbA()
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (m_configRiderInfo.RiderBufId > 0)
		{
			_0024xbA(_1: true);
		}
		if (m_configRiderInfo.ShiBufId > 0 && m_configRiderInfo.InitShiLevel > 0)
		{
			_0024co._0024jcC(m_configRiderInfo.ShiBufId, m_configRiderInfo.InitShiLevel, -1, BufSrcType.TalentPassiveSkill, battleActorChar, null, null, null);
			if (m_owner is BattleActorChar battleActorChar2)
			{
				battleActorChar2._0024KAb(battleActorChar2._0024EbC(), m_configRiderInfo.InitShiLevel);
			}
		}
	}

	protected void _0024vbA()
	{
		if (!_0024gFC() && _0024GFC() >= m_configRiderInfo.MaxShiLevel)
		{
			_0024xbA(_1: false);
		}
	}

	protected void _0024VbA(DamageInfo _1)
	{
		if (_1.m_destActor == m_owner && !_0024wbA(_1) && !_0024co._0024FcC(FightLogicFlag.FightLogicFlag_ImmuneRemoveShiOnHit, _1: true))
		{
			_0024ybA(-m_configRiderInfo.RemoveShiInRiderWhenAttacked);
			if (_0024gFC() && _0024GFC() <= 0)
			{
				m_delayGetOffRider = true;
			}
		}
	}

	protected bool _0024wbA(DamageInfo _1)
	{
		if (_1.m_damage == 0)
		{
			return true;
		}
		if (_1.m_sourceInfo == null)
		{
			return false;
		}
		if (_1.m_sourceInfo.m_srcType != DamageSourceType.Skill)
		{
			return true;
		}
		if ((_1.m_damageFlag & 0x400) != 0 || (_1.m_damageFlag & 0x40) != 0 || (_1.m_damageFlag & 4) != 0)
		{
			return true;
		}
		if ((_1.m_damageFlag & 0x200) != 0 && m_owner._0024tNC()._0024SYC().ActionInitiatorActiveSkill is ActorSkillNormalAttackBase actorSkillNormalAttackBase && !actorSkillNormalAttackBase._0024uhA())
		{
			return true;
		}
		if (m_lastDamageSkillId == 0)
		{
			m_lastDamageSkillId = _1.m_sourceInfo.m_srcParam1;
			return false;
		}
		if (m_lastDamageSkillId == _1.m_sourceInfo.m_srcParam1 && (_1.m_damageFlag & 0x80) == 0 && (_1.m_damageFlag & 0x100) == 0)
		{
			return true;
		}
		return false;
	}

	protected void _0024WbA()
	{
		if (m_delayGetOffRider)
		{
			_0024XbA();
			m_delayGetOffRider = false;
		}
	}

	protected void _0024xbA(bool _1)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		_0024co._0024jcC(m_configRiderInfo.RiderBufId, 1, -1, BufSrcType.TalentPassiveSkill, battleActorChar, null, null, null);
		if (_1)
		{
			return;
		}
		foreach (int getOnRiderAttachBuf in m_configRiderInfo.GetOnRiderAttachBufList)
		{
			_0024co._0024jcC(getOnRiderAttachBuf, 1, -1, BufSrcType.BuffApply, battleActorChar, null, null, null);
		}
	}

	protected void _0024XbA()
	{
		ActorBufBase actorBufBase = _0024co._0024QBC(m_configRiderInfo.RiderBufId);
		if (actorBufBase == null)
		{
			return;
		}
		_0024co._0024JcC(actorBufBase);
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		foreach (int getOffRiderAttachBuf in m_configRiderInfo.GetOffRiderAttachBufList)
		{
			_0024co._0024jcC(getOffRiderAttachBuf, 1, -1, BufSrcType.BuffApply, battleActorChar, null, null, null);
		}
		int num = _0024GFC();
		if (num > 0)
		{
			_0024ybA(-num);
		}
		m_owner._0024tNC()._0024iZC();
	}

	protected void _0024ybA(int _1)
	{
		if (_1 == 0)
		{
			return;
		}
		int shiBufId = m_configRiderInfo.ShiBufId;
		ActorBufBase actorBufBase = _0024co._0024QBC(shiBufId);
		if (actorBufBase != null)
		{
			int num = actorBufBase._0024xK() + _1;
			if (num <= 0)
			{
				_0024co._0024JcC(actorBufBase);
			}
			else
			{
				if (num > m_configRiderInfo.MaxShiLevel)
				{
					num = m_configRiderInfo.MaxShiLevel;
				}
				actorBufBase._0024XK(num);
			}
			if (m_owner is BattleActorChar battleActorChar)
			{
				battleActorChar._0024KAb(battleActorChar._0024EbC(), _1);
			}
		}
		else if (_1 >= 0)
		{
			int num2 = Math.Min(_1, m_configRiderInfo.MaxShiLevel);
			_0024co._0024jcC(m_configRiderInfo.ShiBufId, num2, -1, BufSrcType.TalentPassiveSkill, (BattleActorChar)m_owner, null, null, null);
		}
	}

	protected void _0024YbA(int _1)
	{
		if (!m_delayGetOffRider && _1 > 0)
		{
			int num = (_0024gFC() ? m_configRiderInfo.MoveLengthToGetShiInRider : m_configRiderInfo.MoveLengthToGetShiInNoRider);
			int num2 = _1 / num;
			_0024ybA(num2);
		}
	}
}
