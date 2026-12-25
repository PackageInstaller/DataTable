using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceOnMasterRevive : ActorBufReviveAfterDead
{
	private static readonly List<BufCategory> _0024Dj = new List<BufCategory>(1) { BufCategory.BufCategory_CopySkillNotInherit };

	public ActorBufReplaceOnMasterRevive(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override bool _0024OlC()
	{
		if (!base._0024OlC())
		{
			return false;
		}
		return _0024AR() != null;
	}

	protected override bool _0024GlC()
	{
		if (base._0024GlC())
		{
			return _0024AR() != null;
		}
		return false;
	}

	protected override void _0024FlC()
	{
		int num = _0024GR();
		if (num > 0)
		{
			_0024El()._0024hAb();
			_0024El()._0024hbb(m_owner._0024wgC(), num);
			_0024El()._0024hAb();
		}
		DamageInfo damageInfo = _0024bR();
		BattleActorChar battleActorChar = _0024AR();
		if (damageInfo != null && battleActorChar != null)
		{
			Grid2D p = battleActorChar._0024GGC();
			BattleDir value = battleActorChar._0024hGC();
			int num2 = _0024gR(battleActorChar);
			List<ActorBufBase> p2 = _0024BR(battleActorChar);
			_0024CR();
			damageInfo.m_damageFlag &= -17;
			damageInfo.m_damageFlag &= -9;
			battleActorChar._0024KkC();
			_0024El()._0024hfd(m_owner, p, value);
			_0024El()._0024hAb();
			_0024El()._0024TAb(battleActorChar, m_owner, _0024ER(), p5: true, p6: true, p7: true);
			_0024El()._0024hAb();
			int p3 = Math.Max(1, (int)((long)m_owner._0024UGC() * (long)num2 / 10000));
			m_owner._0024li(p3, _0024wK());
			m_owner._0024hhC();
			_0024dR(p2);
			_0024eR();
			_0024El()._0024tgd(new BattleEventOnActorMove(m_owner));
			_0024El()._0024Ngd();
			_0024El()._0024hAb();
		}
	}

	private BattleActorChar _0024AR()
	{
		IBattleActorEnv battleActorEnv = _0024El();
		int num = _0024hR();
		BattleActorChar battleActorChar = null;
		foreach (BattleActorChar item in battleActorEnv._0024QVC())
		{
			if (item._0024iGC() || item._0024kkC() || item.MasterID != m_owner._0024wgC() || (num != 0 && !ActorBufTargetFilter._0024vx(m_owner, item, num, this)))
			{
				continue;
			}
			if (battleActorChar == null)
			{
				battleActorChar = item;
				continue;
			}
			int hpPercent = item.GetHpPercent();
			int hpPercent2 = battleActorChar.GetHpPercent();
			if (hpPercent > hpPercent2 || (hpPercent == hpPercent2 && item._0024wgC() < battleActorChar._0024wgC()))
			{
				battleActorChar = item;
			}
		}
		return battleActorChar;
	}

	private DamageInfo _0024bR()
	{
		FightCtx fightCtx = m_owner._0024ghC();
		AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
		if (currentAttackInfo != null)
		{
			foreach (AttackEffectInfo item in currentAttackInfo._0024qYA())
			{
				DamageInfo damageInfo = item.m_damageInfo;
				if (item.m_destActor == m_owner && damageInfo != null && (damageInfo.m_damageFlag & 8) != 0)
				{
					return damageInfo;
				}
			}
		}
		foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
		{
			foreach (AttackEffectInfo item2 in mapPassiveSkillAttackInfo.Value._0024qYA())
			{
				DamageInfo damageInfo2 = item2.m_damageInfo;
				if (item2.m_destActor == m_owner && damageInfo2 != null && (damageInfo2.m_damageFlag & 8) != 0)
				{
					return damageInfo2;
				}
			}
		}
		return null;
	}

	private List<ActorBufBase> _0024BR(BattleActorChar p1)
	{
		List<ActorBufBase> list = new List<ActorBufBase>();
		foreach (ActorBufBase item in p1._0024LhC())
		{
			if (_0024cR(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private bool _0024cR(ActorBufBase p1)
	{
		if (!p1._0024Dl(ActorBufTriggerHelper.InheritBufCategories))
		{
			return false;
		}
		if (p1._0024kl() || p1._0024Ol())
		{
			return false;
		}
		ActorBufBase actorBufBase = p1._0024zK();
		if (actorBufBase != null && actorBufBase._0024VK() == BufFuncType.BufFuncType_Pack)
		{
			return false;
		}
		if (p1 is ActorBufPack actorBufPack)
		{
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				if (item._0024kl() || item._0024Ol())
				{
					return false;
				}
			}
		}
		if (p1.SrcType == BufSrcType.BattleAssist || p1.SrcType == BufSrcType.AuraApply || p1.SrcType == BufSrcType.AreaApply)
		{
			return false;
		}
		if (p1._0024Dl(_0024Dj))
		{
			return false;
		}
		KeyValuePair<int, ConfigDataCopySkillInheritBufFilterInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataCopySkillInheritBufFilterInfo().FirstOrDefault();
		if (keyValuePair.Value != null && keyValuePair.Value.BufFuncTypes.ContainsForBufFuncType(p1._0024VK()))
		{
			return false;
		}
		return true;
	}

	private void _0024CR()
	{
		List<ActorBufBase> list = m_owner._0024LhC().ToList();
		ActorBufBase actorBufBase = _0024zK();
		foreach (ActorBufBase item in list)
		{
			if (item != this && item != actorBufBase && item._0024Dl(ActorBufTriggerHelper.InheritBufCategories) && m_owner._0024LhC().Contains(item))
			{
				m_owner._0024bHC(item);
			}
		}
	}

	private void _0024dR(List<ActorBufBase> p1)
	{
		foreach (ActorBufBase item in p1)
		{
			_0024DR(item);
		}
	}

	private void _0024DR(ActorBufBase p1)
	{
		List<ActorBufBase> list = m_owner._0024LhC().ToList();
		BuffExtraLifeTimeSetByThisInfoWhenAttach p2 = new BuffExtraLifeTimeSetByThisInfoWhenAttach(p1._0024Il());
		m_owner._0024AHC(p1._0024wK(), p1._0024xK(), p1._0024Fl(), p1.SrcType, p1._0024bl(), p1._0024Bl(), p1._0024cl(), p1._0024Cl(), p1._0024Zl(), p2);
		ActorBufBase actorBufBase = null;
		foreach (ActorBufBase item in m_owner._0024LhC())
		{
			if (item._0024wK() == p1._0024wK() && !list.Contains(item))
			{
				actorBufBase = item;
				break;
			}
		}
		if (actorBufBase == null)
		{
			actorBufBase = m_owner._0024ihC(p1._0024wK());
		}
		actorBufBase?._0024bL(p1, p2: false);
	}

	private void _0024eR()
	{
		int num = _0024fR();
		if (num > 0)
		{
			m_owner._0024AHC(num, _0024FR(), -1, BufSrcType.BuffApply, m_owner, null, null, this);
		}
	}

	private int _0024ER()
	{
		if (m_confInfo.FuncParams.Count <= 0)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024fR()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024FR()
	{
		if (m_confInfo.FuncParams.Count <= 2)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024gR(BattleActorChar p1)
	{
		int num = ((m_confInfo.FuncParams.Count > 3) ? m_confInfo.FuncParams.get_Item(3) : 0);
		if (num <= 0)
		{
			return p1.GetHpPercent();
		}
		return Math.Min(num, 10000);
	}

	private int _0024GR()
	{
		if (m_confInfo.FuncParams.Count <= 4)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024hR()
	{
		if (m_confInfo.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(5);
	}
}
