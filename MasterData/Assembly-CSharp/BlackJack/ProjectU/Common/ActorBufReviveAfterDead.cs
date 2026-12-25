using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReviveAfterDead : ActorBufTriggerable
{
	public bool ForceActive;

	[CompilerGenerated]
	private bool _0024Ej;

	public bool IsRevivePending
	{
		[CompilerGenerated]
		get
		{
			return _0024Ej;
		}
		[CompilerGenerated]
		set
		{
			_0024Ej = value;
		}
	}

	public ActorBufReviveAfterDead(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		if (m_owner._0024UGC() > 0)
		{
			FightCtx fightCtx = m_owner._0024ghC();
			AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
			if (currentAttackInfo != null)
			{
				foreach (AttackEffectInfo item in currentAttackInfo._0024qYA())
				{
					if (item.m_destActor == m_owner && item.m_damageInfo != null && (item.m_damageInfo.m_damageFlag & 8) != 0)
					{
						return true;
					}
				}
			}
			foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
			{
				foreach (AttackEffectInfo item2 in mapPassiveSkillAttackInfo.Value._0024qYA())
				{
					if (item2.m_destActor == m_owner && item2.m_damageInfo != null && (item2.m_damageInfo.m_damageFlag & 8) != 0)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	protected override bool _0024olC()
	{
		return true;
	}

	protected override void _0024YlC()
	{
		base._0024YlC();
		IsBreakWhenOwnerIsDead = false;
	}

	public override bool _0024bLC()
	{
		if (_0024kl() || _0024Ol())
		{
			ForceActive = false;
		}
		else
		{
			ForceActive = base._0024WlC();
		}
		return ForceActive;
	}

	public override bool _0024WlC()
	{
		return ForceActive;
	}

	protected override void _0024FlC()
	{
		int num = m_owner._0024UGC();
		if (num <= 0)
		{
			return;
		}
		FightCtx fightCtx = m_owner._0024ghC();
		AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
		if (currentAttackInfo != null)
		{
			foreach (AttackEffectInfo item in currentAttackInfo._0024qYA())
			{
				if (item.m_destActor == m_owner && item.m_damageInfo != null && (item.m_damageInfo.m_damageFlag & 8) != 0)
				{
					item.m_damageInfo.m_damageFlag &= -17;
					item.m_damageInfo.m_damageFlag &= -9;
					double num2 = (double)num * (double)_0024qR() / 10000.0;
					int p = Math.Max(1, (int)num2);
					m_owner._0024li(p, _0024wK());
					m_owner._0024hhC();
					return;
				}
			}
		}
		foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
		{
			foreach (AttackEffectInfo item2 in mapPassiveSkillAttackInfo.Value._0024qYA())
			{
				if (item2.m_destActor == m_owner && item2.m_damageInfo != null && (item2.m_damageInfo.m_damageFlag & 8) != 0)
				{
					item2.m_damageInfo.m_damageFlag &= -17;
					item2.m_damageInfo.m_damageFlag &= -9;
					double num3 = (double)num * (double)_0024qR() / 10000.0;
					int p2 = Math.Max(1, (int)num3);
					m_owner._0024li(p2, _0024wK());
					m_owner._0024hhC();
					return;
				}
			}
		}
	}

	protected int _0024qR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
