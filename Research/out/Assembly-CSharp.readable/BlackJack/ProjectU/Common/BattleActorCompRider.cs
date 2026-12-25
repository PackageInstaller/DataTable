using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompRider : BattleActorCompBase, IBattleActorCompRider, IBattleActorComp, ICommonActorComp, IBattleActorRider, ILogicEventListener
{
	protected ConfigDataBattleActorRiderInfo m_configRiderInfo;

	private IBattleActorBufContainer _0024do;

	protected IBattleActorCompMoveable m_compMoveable;

	protected int m_lastDamageSkillId;

	protected int m_preActionMoveDistance;

	protected bool m_delayGetOffRider;

	public BattleActorCompRider(IBattleActorCompOwner p1, int p2)
		: base(p1)
	{
		m_configRiderInfo = ConfigDataLoader.Instance.GetConfigDataBattleActorRiderInfo(p2);
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024do = m_owner._0024stC();
		m_compMoveable = ((IBattleActorCharCompOwner)m_owner)._0024KtC();
		m_owner._0024ptC()._0024MGC(this);
		return true;
	}

	public bool _0024alC()
	{
		int riderBufId = m_configRiderInfo.RiderBufId;
		return _0024do._0024ihC(riderBufId) != null;
	}

	public int _0024AlC()
	{
		int shiBufId = m_configRiderInfo.ShiBufId;
		return _0024do._0024ihC(shiBufId)?._0024xK() ?? 0;
	}

	public void _0024osC()
	{
		int p = m_compMoveable._0024AkC() - m_preActionMoveDistance;
		_0024bBA(p);
		m_preActionMoveDistance = 0;
		_0024XbA();
	}

	public void _0024OsC(BattleActorChar p1)
	{
		m_lastDamageSkillId = 0;
		_0024zbA();
	}

	public void _0024psC()
	{
		int num = m_compMoveable._0024YJC();
		_0024bBA(num);
		if (num > 0)
		{
			m_preActionMoveDistance += num;
		}
	}

	public LogicEventCategory _0024UPC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	public void _0024vPC(LogicEvent p1)
	{
		if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_OnEnterBattle)
		{
			_0024xbA();
		}
		else if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_OnHit)
		{
			DamageInfo damageInfo = (p1 as LogicEventOnHit).DamageInfo;
			_0024ybA(damageInfo);
		}
		else if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BufDetach)
		{
			LogicEventBufDetach logicEventBufDetach = p1 as LogicEventBufDetach;
			if (logicEventBufDetach.Buf._0024wK() == m_configRiderInfo.ShiBufId && !logicEventBufDetach.IsReplace && m_owner is BattleActorChar battleActorChar)
			{
				m_delayGetOffRider = true;
				battleActorChar._0024rbb(battleActorChar._0024wgC(), -1 * m_configRiderInfo.MaxShiLevel);
			}
		}
		else if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BufAttach)
		{
			LogicEventBufAttach logicEventBufAttach = p1 as LogicEventBufAttach;
			if (logicEventBufAttach.Buf._0024wK() == m_configRiderInfo.ShiBufId && m_owner is BattleActorChar battleActorChar2)
			{
				int p2 = logicEventBufAttach.Buf._0024xK();
				battleActorChar2._0024rbb(battleActorChar2._0024wgC(), 0, p2);
				if (m_owner._0024OtC()._0024kEd() != m_owner)
				{
					_0024XbA();
				}
			}
		}
		else if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_ActorLeaveBattle)
		{
			BattleActorChar actor = (p1 as LogicEventActorLeaveBattle).Actor;
			if (actor._0024wgC() == m_owner._0024PtC()._0024wgC() && actor._0024kkC() && !actor._0024iGC())
			{
				_0024zbA();
			}
		}
	}

	protected void _0024xbA()
	{
		BattleActorChar p = (BattleActorChar)m_owner;
		if (m_configRiderInfo.RiderBufId > 0)
		{
			_0024ZbA(p1: true);
		}
		if (m_configRiderInfo.ShiBufId > 0 && m_configRiderInfo.InitShiLevel > 0)
		{
			_0024do._0024AHC(m_configRiderInfo.ShiBufId, m_configRiderInfo.InitShiLevel, -1, BufSrcType.TalentPassiveSkill, p, null, null, null);
			if (m_owner is BattleActorChar battleActorChar)
			{
				battleActorChar._0024rbb(battleActorChar._0024wgC(), m_configRiderInfo.InitShiLevel);
			}
		}
	}

	protected void _0024XbA()
	{
		if (!_0024alC() && _0024AlC() >= m_configRiderInfo.MaxShiLevel)
		{
			_0024ZbA(p1: false);
		}
	}

	protected void _0024ybA(DamageInfo p1)
	{
		if (p1.m_destActor == m_owner && !_0024YbA(p1) && !_0024do._0024xhC(FightLogicFlag.FightLogicFlag_ImmuneRemoveShiOnHit, p2: true))
		{
			_0024ABA(-m_configRiderInfo.RemoveShiInRiderWhenAttacked);
			if (_0024alC() && _0024AlC() <= 0)
			{
				m_delayGetOffRider = true;
			}
		}
	}

	protected bool _0024YbA(DamageInfo p1)
	{
		if (p1.m_damage == 0 && (p1.m_destActor == null || !p1.m_destActor._0024Ki() || p1.m_showDamage <= p1.m_shieldDamage))
		{
			return true;
		}
		if (p1.m_sourceInfo == null)
		{
			return false;
		}
		if (p1.m_sourceInfo.m_srcType != DamageSourceType.Skill)
		{
			return true;
		}
		if ((p1.m_damageFlag & 0x400) != 0 || (p1.m_damageFlag & 0x40) != 0 || (p1.m_damageFlag & 4) != 0)
		{
			return true;
		}
		if ((p1.m_damageFlag & 0x200) != 0 && m_owner._0024OtC()._0024Wed().ActionInitiatorActiveSkill is ActorSkillNormalAttackBase actorSkillNormalAttackBase && !actorSkillNormalAttackBase._0024FHA())
		{
			return true;
		}
		if (m_lastDamageSkillId == 0)
		{
			m_lastDamageSkillId = p1.m_sourceInfo.m_srcParam1;
			return false;
		}
		if (m_lastDamageSkillId == p1.m_sourceInfo.m_srcParam1 && (p1.m_damageFlag & 0x80) == 0 && (p1.m_damageFlag & 0x100) == 0)
		{
			return true;
		}
		return false;
	}

	protected void _0024zbA()
	{
		if (m_delayGetOffRider)
		{
			_0024aBA();
			m_delayGetOffRider = false;
		}
	}

	protected void _0024ZbA(bool p1)
	{
		BattleActorChar p2 = (BattleActorChar)m_owner;
		_0024do._0024AHC(m_configRiderInfo.RiderBufId, 1, -1, BufSrcType.TalentPassiveSkill, p2, null, null, null);
		if (p1)
		{
			return;
		}
		foreach (int getOnRiderAttachBuf in m_configRiderInfo.GetOnRiderAttachBufList)
		{
			_0024do._0024AHC(getOnRiderAttachBuf, 1, -1, BufSrcType.BuffApply, p2, null, null, null);
		}
	}

	protected void _0024aBA()
	{
		ActorBufBase actorBufBase = _0024do._0024ihC(m_configRiderInfo.RiderBufId);
		if (actorBufBase == null)
		{
			return;
		}
		_0024do._0024bHC(actorBufBase);
		BattleActorChar p = (BattleActorChar)m_owner;
		foreach (int getOffRiderAttachBuf in m_configRiderInfo.GetOffRiderAttachBufList)
		{
			_0024do._0024AHC(getOffRiderAttachBuf, 1, -1, BufSrcType.BuffApply, p, null, null, null);
		}
		int num = _0024AlC();
		if (num > 0)
		{
			_0024ABA(-num);
		}
		m_owner._0024OtC()._0024mfd();
	}

	protected void _0024ABA(int p1)
	{
		if (p1 == 0)
		{
			return;
		}
		int shiBufId = m_configRiderInfo.ShiBufId;
		ActorBufBase actorBufBase = _0024do._0024ihC(shiBufId);
		if (actorBufBase != null)
		{
			int num = actorBufBase._0024xK() + p1;
			if (num <= 0)
			{
				_0024do._0024bHC(actorBufBase);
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
				battleActorChar._0024rbb(battleActorChar._0024wgC(), p1);
			}
		}
		else if (p1 >= 0)
		{
			int p2 = Math.Min(p1, m_configRiderInfo.MaxShiLevel);
			_0024do._0024AHC(m_configRiderInfo.ShiBufId, p2, -1, BufSrcType.TalentPassiveSkill, (BattleActorChar)m_owner, null, null, null);
		}
	}

	protected void _0024bBA(int p1)
	{
		if (!m_delayGetOffRider && p1 > 0)
		{
			int num = (_0024alC() ? m_configRiderInfo.MoveLengthToGetShiInRider : m_configRiderInfo.MoveLengthToGetShiInNoRider);
			int p2 = p1 / num;
			_0024ABA(p2);
		}
	}
}
