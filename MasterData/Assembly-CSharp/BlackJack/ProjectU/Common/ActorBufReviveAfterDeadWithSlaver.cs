using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReviveAfterDeadWithSlaver : ActorBufTriggerable
{
	public bool ForceActive;

	public ActorBufReviveAfterDeadWithSlaver(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MFC()
	{
		if (m_owner._0024dBC() > 0)
		{
			FightCtx fightCtx = m_owner._0024OBC();
			AttackEffectInfo attackEffectInfo = null;
			AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
			if (currentAttackInfo != null)
			{
				AttackEffectInfo attackEffectInfo2 = currentAttackInfo._0024vyA(m_owner);
				if (attackEffectInfo2 != null && attackEffectInfo2.m_damageInfo != null && (attackEffectInfo2.m_damageInfo.m_damageFlag & 8) != 0)
				{
					attackEffectInfo = attackEffectInfo2;
				}
			}
			if (attackEffectInfo == null)
			{
				foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
				{
					AttackEffectInfo attackEffectInfo3 = mapPassiveSkillAttackInfo.Value._0024vyA(m_owner);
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
		ForceActive = base._0024CgC();
		return ForceActive;
	}

	public override bool _0024CgC()
	{
		return ForceActive;
	}

	public override bool _0024UFC()
	{
		if (!base._0024UFC())
		{
			return false;
		}
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)m_owner)._0024tNC();
		int num = 0;
		foreach (BattleActorChar item in battleActorEnv._0024NqC())
		{
			if (_0024qR(item))
			{
				num++;
			}
		}
		if (num >= _0024rR())
		{
			return true;
		}
		return false;
	}

	protected bool _0024qR(BattleActorChar _1)
	{
		if (_1._0024QbC())
		{
			return false;
		}
		if (_1._0024sEC())
		{
			return false;
		}
		if (_1.MasterID != m_owner._0024EbC())
		{
			return false;
		}
		if (!_1._0024FcC(FightLogicFlag.FightLogicFlag_ReviveMaster))
		{
			return false;
		}
		int num = _0024RR();
		if (num > 0 && Grid2D._0024YEb(_1._0024pbC(), m_owner._0024pbC()) > num)
		{
			return false;
		}
		return true;
	}

	protected override void _0024LFC()
	{
		int num = m_owner._0024dBC();
		if (num <= 0)
		{
			return;
		}
		FightCtx fightCtx = m_owner._0024OBC();
		AttackEffectInfo attackEffectInfo = null;
		AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
		if (currentAttackInfo != null)
		{
			AttackEffectInfo attackEffectInfo2 = currentAttackInfo._0024vyA(m_owner);
			if (attackEffectInfo2 != null && attackEffectInfo2.m_damageInfo != null && (attackEffectInfo2.m_damageInfo.m_damageFlag & 8) != 0)
			{
				attackEffectInfo = attackEffectInfo2;
			}
		}
		if (attackEffectInfo == null)
		{
			foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
			{
				AttackEffectInfo attackEffectInfo3 = mapPassiveSkillAttackInfo.Value._0024vyA(m_owner);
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
		double num2 = (double)num * (double)_0024QR() / 10000.0;
		int num3 = Math.Max(1, (int)num2);
		m_owner._0024li(num3, _0024wK());
		m_owner._0024PBC();
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)m_owner)._0024tNC();
		int num4 = _0024rR();
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in battleActorEnv._0024NqC())
		{
			if (_0024qR(item))
			{
				list.Add(item);
			}
		}
		list.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			int num6 = battleActorChar.GetCurrHp() - battleActorChar2.GetCurrHp();
			if (num6 != 0)
			{
				return num6;
			}
			int num7 = Grid2D._0024YEb(battleActorChar._0024pbC(), m_owner._0024pbC());
			int num8 = Grid2D._0024YEb(battleActorChar2._0024pbC(), m_owner._0024pbC());
			int num9 = num7 - num8;
			return (num9 != 0) ? num9 : (battleActorChar._0024EbC() - battleActorChar2._0024EbC());
		});
		for (int num5 = 0; num5 < num4 && num5 < list.Count; num5++)
		{
			list.get_Item(num5)._0024SEC();
			list.get_Item(num5)._0024oab(list.get_Item(num5), true);
		}
	}

	protected int _0024QR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024rR()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024RR()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2);
		}
		return 0;
	}
}
