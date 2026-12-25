using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReviveAfterDeadWithSlaver : ActorBufTriggerable
{
	public bool ForceActive;

	public ActorBufReviveAfterDeadWithSlaver(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		if (m_owner._0024UGC() > 0)
		{
			FightCtx fightCtx = m_owner._0024ghC();
			AttackEffectInfo attackEffectInfo = null;
			AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
			if (currentAttackInfo != null)
			{
				AttackEffectInfo attackEffectInfo2 = currentAttackInfo._0024QYA(m_owner);
				if (attackEffectInfo2 != null && attackEffectInfo2.m_damageInfo != null && (attackEffectInfo2.m_damageInfo.m_damageFlag & 8) != 0)
				{
					attackEffectInfo = attackEffectInfo2;
				}
			}
			if (attackEffectInfo == null)
			{
				foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
				{
					AttackEffectInfo attackEffectInfo3 = mapPassiveSkillAttackInfo.Value._0024QYA(m_owner);
					if (attackEffectInfo3 != null && attackEffectInfo3.m_damageInfo != null && (attackEffectInfo3.m_damageInfo.m_damageFlag & 8) != 0)
					{
						attackEffectInfo = attackEffectInfo3;
						break;
					}
				}
			}
			if (attackEffectInfo != null && attackEffectInfo.m_damageInfo != null && (attackEffectInfo.m_damageInfo.m_damageFlag & 8) != 0)
			{
				return true;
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
		ForceActive = base._0024WlC();
		return ForceActive;
	}

	public override bool _0024WlC()
	{
		return ForceActive;
	}

	public override bool _0024OlC()
	{
		if (!base._0024OlC())
		{
			return false;
		}
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)m_owner)._0024OtC();
		int num = 0;
		foreach (BattleActorChar item in battleActorEnv._0024QVC())
		{
			if (_0024QR(item))
			{
				num++;
			}
		}
		if (num >= _0024RR())
		{
			return true;
		}
		return false;
	}

	protected bool _0024QR(BattleActorChar p1)
	{
		if (p1._0024iGC())
		{
			return false;
		}
		if (p1._0024kkC())
		{
			return false;
		}
		if (p1.MasterID != m_owner._0024wgC())
		{
			return false;
		}
		if (!p1._0024xhC(FightLogicFlag.FightLogicFlag_ReviveMaster))
		{
			return false;
		}
		int num = _0024sR();
		if (num > 0 && Grid2D._0024gFb(p1._0024GGC(), m_owner._0024GGC()) > num)
		{
			return false;
		}
		return true;
	}

	protected override void _0024FlC()
	{
		int num = m_owner._0024UGC();
		if (num <= 0)
		{
			return;
		}
		FightCtx fightCtx = m_owner._0024ghC();
		AttackEffectInfo attackEffectInfo = null;
		AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
		if (currentAttackInfo != null)
		{
			AttackEffectInfo attackEffectInfo2 = currentAttackInfo._0024QYA(m_owner);
			if (attackEffectInfo2 != null && attackEffectInfo2.m_damageInfo != null && (attackEffectInfo2.m_damageInfo.m_damageFlag & 8) != 0)
			{
				attackEffectInfo = attackEffectInfo2;
			}
		}
		if (attackEffectInfo == null)
		{
			foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
			{
				AttackEffectInfo attackEffectInfo3 = mapPassiveSkillAttackInfo.Value._0024QYA(m_owner);
				if (attackEffectInfo3 != null && attackEffectInfo3.m_damageInfo != null && (attackEffectInfo3.m_damageInfo.m_damageFlag & 8) != 0)
				{
					attackEffectInfo = attackEffectInfo3;
					break;
				}
			}
		}
		if (attackEffectInfo == null || attackEffectInfo.m_damageInfo == null || (attackEffectInfo.m_damageInfo.m_damageFlag & 8) == 0)
		{
			return;
		}
		attackEffectInfo.m_damageInfo.m_damageFlag &= -17;
		attackEffectInfo.m_damageInfo.m_damageFlag &= -9;
		double num2 = (double)num * (double)_0024rR() / 10000.0;
		int p = Math.Max(1, (int)num2);
		m_owner._0024li(p, _0024wK());
		m_owner._0024hhC();
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)m_owner)._0024OtC();
		int num3 = _0024RR();
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in battleActorEnv._0024QVC())
		{
			if (_0024QR(item))
			{
				list.Add(item);
			}
		}
		list.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			int num5 = battleActorChar.GetCurrHp() - battleActorChar2.GetCurrHp();
			if (num5 != 0)
			{
				return num5;
			}
			int num6 = Grid2D._0024gFb(battleActorChar._0024GGC(), m_owner._0024GGC());
			int num7 = Grid2D._0024gFb(battleActorChar2._0024GGC(), m_owner._0024GGC());
			int num8 = num6 - num7;
			return (num8 != 0) ? num8 : (battleActorChar._0024wgC() - battleActorChar2._0024wgC());
		});
		for (int num4 = 0; num4 < num3 && num4 < list.Count; num4++)
		{
			list.get_Item(num4)._0024KkC();
			list.get_Item(num4)._0024uAb(list.get_Item(num4), p3: true);
		}
	}

	protected int _0024rR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024RR()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024sR()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2);
		}
		return 0;
	}
}
