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

	protected override bool _0024MFC()
	{
		if (m_owner._0024dBC() > 0)
		{
			FightCtx fightCtx = m_owner._0024OBC();
			AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
			if (currentAttackInfo != null)
			{
				foreach (AttackEffectInfo item in currentAttackInfo._0024UyA())
				{
					if (item.m_destActor == m_owner && item.m_damageInfo != null && (item.m_damageInfo.m_damageFlag & 8) != 0)
					{
						return true;
					}
				}
			}
			foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
			{
				foreach (AttackEffectInfo item2 in mapPassiveSkillAttackInfo.Value._0024UyA())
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

	protected override bool _0024uFC()
	{
		return true;
	}

	protected override void _0024EgC()
	{
		base._0024EgC();
		IsBreakWhenOwnerIsDead = false;
	}

	public override bool _0024hgC()
	{
		if (_0024kl() || _0024Ol())
		{
			ForceActive = false;
		}
		else
		{
			ForceActive = base._0024CgC();
		}
		return ForceActive;
	}

	public override bool _0024CgC()
	{
		return ForceActive;
	}

	protected override void _0024LFC()
	{
		int num = m_owner._0024dBC();
		if (num <= 0)
		{
			return;
		}
		FightCtx fightCtx = m_owner._0024OBC();
		AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
		if (currentAttackInfo != null)
		{
			foreach (AttackEffectInfo item in currentAttackInfo._0024UyA())
			{
				if (item.m_destActor == m_owner && item.m_damageInfo != null && (item.m_damageInfo.m_damageFlag & 8) != 0)
				{
					item.m_damageInfo.m_damageFlag &= -17;
					item.m_damageInfo.m_damageFlag &= -9;
					double num2 = (double)num * (double)_0024PR() / 10000.0;
					int num3 = Math.Max(1, (int)num2);
					m_owner._0024li(num3, _0024wK());
					m_owner._0024PBC();
					return;
				}
			}
		}
		foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
		{
			foreach (AttackEffectInfo item2 in mapPassiveSkillAttackInfo.Value._0024UyA())
			{
				if (item2.m_destActor == m_owner && item2.m_damageInfo != null && (item2.m_damageInfo.m_damageFlag & 8) != 0)
				{
					item2.m_damageInfo.m_damageFlag &= -17;
					item2.m_damageInfo.m_damageFlag &= -9;
					double num4 = (double)num * (double)_0024PR() / 10000.0;
					int num5 = Math.Max(1, (int)num4);
					m_owner._0024li(num5, _0024wK());
					m_owner._0024PBC();
					return;
				}
			}
		}
	}

	protected int _0024PR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
