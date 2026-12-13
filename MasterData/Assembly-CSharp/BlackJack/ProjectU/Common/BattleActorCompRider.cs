using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompRider : BattleActorCompBase, IBattleActorCompRider, IBattleActorComp, ICommonActorComp, IBattleActorRider, ILogicEventListener
{
	protected ConfigDataBattleActorRiderInfo m_configRiderInfo;

	private IBattleActorBufContainer _0024XN;

	protected IBattleActorCompMoveable m_compMoveable;

	protected int m_lastDamageSkillId;

	protected int m_preActionMoveDistance;

	protected bool m_delayGetOffRider;

	public BattleActorCompRider(IBattleActorCompOwner _1, int _1)
		: base(_1)
	{
		m_configRiderInfo = ConfigDataLoader.Instance.GetConfigDataBattleActorRiderInfo(_1);
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024XN = m_owner._0024TsC();
		m_compMoveable = ((IBattleActorCharCompOwner)m_owner)._0024msC();
		m_owner._0024QsC()._0024rFC(this);
		return true;
	}

	public bool _0024CkC()
	{
		int riderBufId = m_configRiderInfo.RiderBufId;
		return _0024XN._0024mgC(riderBufId) != null;
	}

	public int _0024dkC()
	{
		int shiBufId = m_configRiderInfo.ShiBufId;
		return _0024XN._0024mgC(shiBufId)?._0024xK() ?? 0;
	}

	public void _0024PrC()
	{
		int num = m_compMoveable._0024EjC() - m_preActionMoveDistance;
		_0024xbA(num);
		m_preActionMoveDistance = 0;
		_0024TbA();
	}

	public void _0024qrC(BattleActorChar _1)
	{
		m_lastDamageSkillId = 0;
		_0024vbA();
	}

	public void _0024QrC()
	{
		int num = m_compMoveable._0024CjC();
		_0024xbA(num);
		if (num > 0)
		{
			m_preActionMoveDistance = num;
		}
	}

	public LogicEventCategory _0024wOC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	public void _0024WOC(LogicEvent _1)
	{
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_OnEnterBattle)
		{
			_0024tbA();
		}
		else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_OnHit)
		{
			DamageInfo damageInfo = (_1 as LogicEventOnHit).DamageInfo;
			_0024ubA(damageInfo);
		}
		else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BufDetach)
		{
			LogicEventBufDetach logicEventBufDetach = _1 as LogicEventBufDetach;
			if (logicEventBufDetach.Buf._0024wK() == m_configRiderInfo.ShiBufId && !logicEventBufDetach.IsReplace && m_owner is BattleActorChar battleActorChar)
			{
				m_delayGetOffRider = true;
				battleActorChar._0024mAb(battleActorChar._0024AFC(), -1 * m_configRiderInfo.MaxShiLevel);
			}
		}
		else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BufAttach)
		{
			LogicEventBufAttach logicEventBufAttach = _1 as LogicEventBufAttach;
			if (logicEventBufAttach.Buf._0024wK() == m_configRiderInfo.ShiBufId && m_owner is BattleActorChar battleActorChar2)
			{
				int num = logicEventBufAttach.Buf._0024xK();
				battleActorChar2._0024mAb(battleActorChar2._0024AFC(), 0, num);
				if (m_owner._0024qsC()._0024iDd() != m_owner)
				{
					_0024TbA();
				}
			}
		}
		else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_ActorLeaveBattle)
		{
			BattleActorChar actor = (_1 as LogicEventActorLeaveBattle).Actor;
			if (actor._0024AFC() == m_owner._0024rsC()._0024AFC() && actor._0024ojC() && !actor._0024MFC())
			{
				_0024vbA();
			}
		}
	}

	protected void _0024tbA()
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (m_configRiderInfo.RiderBufId > 0)
		{
			_0024VbA(_1: true);
		}
		if (m_configRiderInfo.ShiBufId > 0 && m_configRiderInfo.InitShiLevel > 0)
		{
			_0024XN._0024EGC(m_configRiderInfo.ShiBufId, m_configRiderInfo.InitShiLevel, -1, BufSrcType.TalentPassiveSkill, battleActorChar, null, null, null);
			if (m_owner is BattleActorChar battleActorChar2)
			{
				battleActorChar2._0024mAb(battleActorChar2._0024AFC(), m_configRiderInfo.InitShiLevel);
			}
		}
	}

	protected void _0024TbA()
	{
		if (!_0024CkC() && _0024dkC() >= m_configRiderInfo.MaxShiLevel)
		{
			_0024VbA(_1: false);
		}
	}

	protected void _0024ubA(DamageInfo _1)
	{
		if (_1.m_destActor == m_owner && !_0024UbA(_1) && !_0024XN._0024bGC(FightLogicFlag.FightLogicFlag_ImmuneRemoveShiOnHit, _1: true))
		{
			_0024WbA(-m_configRiderInfo.RemoveShiInRiderWhenAttacked);
			if (_0024CkC() && _0024dkC() <= 0)
			{
				m_delayGetOffRider = true;
			}
		}
	}

	protected bool _0024UbA(DamageInfo _1)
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
		if ((_1.m_damageFlag & 0x200) != 0 && m_owner._0024qsC()._0024Udd().ActionInitiatorActiveSkill is ActorSkillNormalAttackBase actorSkillNormalAttackBase && !actorSkillNormalAttackBase._0024rhA())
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

	protected void _0024vbA()
	{
		if (m_delayGetOffRider)
		{
			_0024wbA();
			m_delayGetOffRider = false;
		}
	}

	protected void _0024VbA(bool _1)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		_0024XN._0024EGC(m_configRiderInfo.RiderBufId, 1, -1, BufSrcType.TalentPassiveSkill, battleActorChar, null, null, null);
		if (_1)
		{
			return;
		}
		foreach (int getOnRiderAttachBuf in m_configRiderInfo.GetOnRiderAttachBufList)
		{
			_0024XN._0024EGC(getOnRiderAttachBuf, 1, -1, BufSrcType.BuffApply, battleActorChar, null, null, null);
		}
	}

	protected void _0024wbA()
	{
		ActorBufBase actorBufBase = _0024XN._0024mgC(m_configRiderInfo.RiderBufId);
		if (actorBufBase == null)
		{
			return;
		}
		_0024XN._0024fGC(actorBufBase);
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		foreach (int getOffRiderAttachBuf in m_configRiderInfo.GetOffRiderAttachBufList)
		{
			_0024XN._0024EGC(getOffRiderAttachBuf, 1, -1, BufSrcType.BuffApply, battleActorChar, null, null, null);
		}
		int num = _0024dkC();
		if (num > 0)
		{
			_0024WbA(-num);
		}
		m_owner._0024qsC()._0024ked();
	}

	protected void _0024WbA(int _1)
	{
		if (_1 == 0)
		{
			return;
		}
		int shiBufId = m_configRiderInfo.ShiBufId;
		ActorBufBase actorBufBase = _0024XN._0024mgC(shiBufId);
		if (actorBufBase != null)
		{
			int num = actorBufBase._0024xK() + _1;
			if (num <= 0)
			{
				_0024XN._0024fGC(actorBufBase);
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
				battleActorChar._0024mAb(battleActorChar._0024AFC(), _1);
			}
		}
		else if (_1 >= 0)
		{
			int num2 = Math.Min(_1, m_configRiderInfo.MaxShiLevel);
			_0024XN._0024EGC(m_configRiderInfo.ShiBufId, num2, -1, BufSrcType.TalentPassiveSkill, (BattleActorChar)m_owner, null, null, null);
		}
	}

	protected void _0024xbA(int _1)
	{
		if (!m_delayGetOffRider && _1 > 0)
		{
			int num = (_0024CkC() ? m_configRiderInfo.MoveLengthToGetShiInRider : m_configRiderInfo.MoveLengthToGetShiInNoRider);
			int num2 = _1 / num;
			_0024WbA(num2);
		}
	}
}
