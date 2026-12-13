using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReviveAfterDead : ActorBufTriggerable
{
	public bool ForceActive;

	[CompilerGenerated]
	private bool _0024ej;

	public bool IsRevivePending
	{
		[CompilerGenerated]
		get
		{
			return _0024ej;
		}
		[CompilerGenerated]
		set
		{
			_0024ej = value;
		}
	}

	public ActorBufReviveAfterDead(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024jkC()
	{
		if (m_owner._0024zFC() > 0)
		{
			FightCtx fightCtx = m_owner._0024kgC();
			AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
			if (currentAttackInfo != null)
			{
				foreach (AttackEffectInfo item in currentAttackInfo._0024wyA())
				{
					if (item.m_destActor == m_owner && item.m_damageInfo != null && (item.m_damageInfo.m_damageFlag & 8) != 0)
					{
						return true;
					}
				}
			}
			foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
			{
				foreach (AttackEffectInfo item2 in mapPassiveSkillAttackInfo.Value._0024wyA())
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

	protected override bool _0024QkC()
	{
		return true;
	}

	protected override void _0024bKC()
	{
		base._0024bKC();
		IsBreakWhenOwnerIsDead = false;
	}

	public override bool _0024DKC()
	{
		if (_0024kl() || _0024Ol())
		{
			ForceActive = false;
		}
		else
		{
			ForceActive = base._0024zkC();
		}
		return ForceActive;
	}

	public override bool _0024zkC()
	{
		return ForceActive;
	}

	protected override void _0024ikC()
	{
		int num = m_owner._0024zFC();
		if (num <= 0)
		{
			return;
		}
		FightCtx fightCtx = m_owner._0024kgC();
		AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
		if (currentAttackInfo != null)
		{
			foreach (AttackEffectInfo item in currentAttackInfo._0024wyA())
			{
				if (item.m_destActor == m_owner && item.m_damageInfo != null && (item.m_damageInfo.m_damageFlag & 8) != 0)
				{
					item.m_damageInfo.m_damageFlag &= -17;
					item.m_damageInfo.m_damageFlag &= -9;
					double num2 = (double)num * (double)_0024pR() / 10000.0;
					int num3 = Math.Max(1, (int)num2);
					m_owner._0024li(num3, _0024wK());
					m_owner._0024lgC();
					return;
				}
			}
		}
		foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
		{
			foreach (AttackEffectInfo item2 in mapPassiveSkillAttackInfo.Value._0024wyA())
			{
				if (item2.m_destActor == m_owner && item2.m_damageInfo != null && (item2.m_damageInfo.m_damageFlag & 8) != 0)
				{
					item2.m_damageInfo.m_damageFlag &= -17;
					item2.m_damageInfo.m_damageFlag &= -9;
					double num4 = (double)num * (double)_0024pR() / 10000.0;
					int num5 = Math.Max(1, (int)num4);
					m_owner._0024li(num5, _0024wK());
					m_owner._0024lgC();
					return;
				}
			}
		}
	}

	protected int _0024pR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
