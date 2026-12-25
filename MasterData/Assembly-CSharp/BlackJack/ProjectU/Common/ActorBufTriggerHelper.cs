using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public static class ActorBufTriggerHelper
{
	public static readonly List<BufCategory> InheritBufCategories = new List<BufCategory>(2)
	{
		BufCategory.BufCategory_Enhance,
		BufCategory.BufCategory_Weak
	};

	public static void _0024Yu(List<BattleActorBase> p1, int p2, int p3, int p4, BufSrcType p5, BattleActorChar p6, ActorSkillBase p7, ActorBufBase p8, bool p9 = false, bool p10 = true)
	{
		if (p9)
		{
			p6._0024Abb(p2: true);
		}
		foreach (BattleActorBase item in p1.ToList())
		{
			_0024zu(item, p2, p3, p4, p5, p6, p7, p8, p10);
		}
		if (p9)
		{
			p6._0024Abb(p2: false);
		}
	}

	public static void _0024zu(BattleActorBase p1, int p2, int p3, int p4, BufSrcType p5, BattleActorChar p6, ActorSkillBase p7, ActorBufBase p8, bool p9 = true)
	{
		if (!(p1._0024iGC() & p9))
		{
			p1._0024AHC(p2, p3, p4, p5, p6, p7, null, p8, p9: false, null, p11: true, p9);
		}
	}

	public static void _0024Zu(BattleActorBase p1, int p2, int p3, int p4, BufSrcType p5, BattleActorChar p6, ActorSkillBase p7, ActorBufBase p8, BuffExtraLifeTimeSetByThisInfoWhenAttach p9)
	{
		if (!p1._0024iGC())
		{
			p1._0024AHC(p2, p3, p4, BufSrcType.BuffApply, p6, null, null, p8, p9: false, p9);
		}
	}

	public static void _0024aU(IEnumerable<BattleActorBase> p1, IEnumerable<BufCategory> p2, int p3, bool p4, BattleActorChar p5, bool p6 = false)
	{
		foreach (BattleActorBase item in p1)
		{
			if (!item._0024iGC())
			{
				_0024AU(item, p2, p3, p4, p5, p6);
			}
		}
	}

	public static int _0024AU(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3, bool p4, BattleActorChar p5 = null, bool p6 = false, bool p7 = true)
	{
		if (p1._0024iGC() & p7)
		{
			return 0;
		}
		return p1._0024dHC(p2, p3, p4, p5, p6);
	}

	public static void _0024bU(IEnumerable<BattleActorBase> p1, IEnumerable<BufCategory> p2, int p3, bool p4, BattleActorChar p5)
	{
		foreach (BattleActorBase item in p1)
		{
			if (!item._0024iGC())
			{
				_0024BU(item, p2, p3, p4, p5);
			}
		}
	}

	public static int _0024BU(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3, bool p4, BattleActorChar p5 = null)
	{
		if (!p1._0024iGC())
		{
			return p1._0024MHC(p2, p3, p4, p5);
		}
		return 0;
	}

	public static void _0024cU(IEnumerable<BattleActorBase> p1, IEnumerable<BufCategory> p2, int p3, int p4, int p5, int p6, int p7, int p8)
	{
		foreach (BattleActorBase item in p1)
		{
			if (!item._0024iGC())
			{
				item._0024eHC(p2, p3, p4, p5, p6, p7, p8);
			}
		}
	}

	public static void _0024CU(IEnumerable<BattleActorBase> p1, IEnumerable<BufCategory> p2, int p3, int p4)
	{
		foreach (BattleActorBase item in p1)
		{
			if (!item._0024iGC())
			{
				item._0024EHC(p2, p3, p4);
			}
		}
	}

	public static int _0024dU(BattleActorBase p1, IEnumerable<BattleActorBase> p2, IEnumerable<BufCategory> p3, int p4, List<BattleActorBase> p5 = null)
	{
		int num = 0;
		foreach (BattleActorBase item in p2)
		{
			num += p1._0024nHC(item, p3, p4, p5);
		}
		return num;
	}

	public static void _0024DU(BattleActorChar p1, IEnumerable<BattleActorBase> p2, ActorSkillBase p3, int p4)
	{
		bool flag = false;
		foreach (BattleActorBase item in p2)
		{
			using (IEnumerator<ActorBufStoreValueDamageValueChangeTo> enumerator2 = item._0024ohC<ActorBufStoreValueDamageValueChangeTo>(BufFuncType.BufFuncType_StoreValueDamageValueChangeTo).GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					p4 = enumerator2.Current._0024NS();
				}
			}
			DamageSourceInfo p5 = null;
			if (p3 != null)
			{
				p5 = new DamageSourceInfo(DamageSourceType.Skill, p3._0024wtC());
			}
			flag |= _0024eU(item, p1, p4, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, p5, null, p8: false, p3, p10: true, p11: true);
		}
		if (flag)
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)p1)._0024OtC();
			battleActorEnv._0024bfd();
			battleActorEnv._0024Ngd();
		}
	}

	public static bool _0024eU(BattleActorBase p1, BattleActorBase p2, int p3, DamageInfo.DamageType p4 = DamageInfo.DamageType.Absolute, ActorSign p5 = ActorSign.ActorSign_None, DamageSourceInfo p6 = null, BattleActorBase p7 = null, bool p8 = false, ActorSkillBase p9 = null, bool p10 = false, bool p11 = false)
	{
		if (p6 == null)
		{
			p6 = DamageSourceInfo.None;
		}
		DamageInfo damageInfo = _0024EU(p1, p3, p4, p5, p2, p6, p7, p8, p11);
		p1._0024vAb(p1, p1._0024UGC(), p1.GetCurrHp());
		if (p1 is BattleActorChar battleActorChar && battleActorChar._0024TkC())
		{
			p1._0024Zab(p1);
		}
		AttackInfo attackInfo = new AttackInfo();
		attackInfo.m_srcActor = p2;
		attackInfo.m_srcSkill = p9;
		attackInfo._0024PYA(p1, damageInfo, null);
		p1._0024ghC()._0024LYA(damageInfo);
		p1._0024ghC()._0024IYA(attackInfo);
		bool flag = false;
		if (p1._0024Ki())
		{
			p1._0024oi(p1: true);
		}
		if (p1._0024iGC())
		{
			p1._0024pi(p2, p6);
			flag = true;
		}
		else
		{
			p1._0024JhC();
		}
		p1._0024hAb();
		if (flag && !p10)
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCharCompOwner)p1)._0024OtC();
			battleActorEnv._0024bfd();
			battleActorEnv._0024Ngd();
		}
		return flag;
	}

	public static DamageInfo _0024EU(BattleActorBase p1, int p2, DamageInfo.DamageType p3 = DamageInfo.DamageType.Absolute, ActorSign p4 = ActorSign.ActorSign_None, BattleActorBase p5 = null, DamageSourceInfo p6 = null, BattleActorBase p7 = null, bool p8 = false, bool p9 = false)
	{
		if (p6 == null)
		{
			p6 = DamageSourceInfo.None;
		}
		DamageInfo damageInfo = new DamageInfo(p5, p1, p3, p4, 0, p2, p2, 0, p9: false, p10: false, p11: false, p7, 0, p6, p8);
		if (p9 && p1._0024xhC(FightLogicFlag.FightLogicFlag_StoreValueDamageImmune) && (p5 == null || !p5._0024xhC(FightLogicFlag.FightLogicFlag_DamageIgnoreImmune)))
		{
			damageInfo.m_damageFlag |= 4;
			damageInfo.m_damage = 0;
			damageInfo.m_showDamage = 0;
		}
		p5?._0024hhC();
		if (p1 != p5)
		{
			p1._0024hhC();
		}
		p1._0024zGC(damageInfo);
		if (!damageInfo._0024eYA())
		{
			p1._0024hAb();
			p1._0024yab(p1, damageInfo, 0, 0);
			p1._0024hAb();
			p1._0024NGC(new LogicEventDamage(damageInfo));
		}
		return damageInfo;
	}

	public static void _0024fU(BattleActorChar p1, BattleActorChar p2, int p3, bool p4 = true, HealInfo.HealFlag p5 = HealInfo.HealFlag.Normal, bool p6 = false)
	{
		HealInfo healInfo = new HealInfo(p1, p2, p4, p3, 0, p3, 0, p5, p6);
		p2._0024hhC();
		p2._0024ahC(healInfo);
		p2._0024hAb();
		p2._0024BAb(p2, healInfo, 0, 0);
		p2._0024hAb();
	}

	public static int _0024FU(BattleActorChar p1)
	{
		int num = 0;
		List<AttackInfo> list = new List<AttackInfo>();
		FightCtx fightCtx = p1._0024ghC();
		list.AddRange(fightCtx.ActiveSkillAttackInfoList);
		list.AddRange(fightCtx.PassiveSkillAttackInfoList);
		foreach (AttackInfo item in list)
		{
			foreach (AttackEffectInfo item2 in item._0024qYA())
			{
				DamageInfo damageInfo = item2.m_damageInfo;
				if (damageInfo != null && damageInfo.m_destActor == p1)
				{
					num += item2.m_damageInfo.AllDamageOverFlow;
				}
			}
		}
		return num;
	}

	public static bool _0024gU(this IActorBufRemoveCD p1)
	{
		if (!(p1 is ActorBufBase actorBufBase))
		{
			return false;
		}
		int num = p1._0024IlC();
		if (num == 0)
		{
			return false;
		}
		BattleActorChar battleActorChar = actorBufBase._0024al();
		if (num > 0)
		{
			return !battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanReduceCD4ActiveSkillAdditionally);
		}
		return !battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanIncreaseCD4ActiveSkillAdditionally);
	}

	public static void _0024GU(this ActorBufBase p1, Fix64 p2, List<BattleActorBase> p3, bool p4)
	{
		foreach (BattleActorBase item in p3)
		{
			if (p4 && item == p1._0024al())
			{
				continue;
			}
			int num = 0;
			if (p2 - Formula.Fix64_10000 > Fix64.Zero)
			{
				num = item.GetCurrHp() - item._0024UGC();
			}
			else
			{
				int num2 = (int)(long)(new Fix64(item._0024UGC()) * p2 / Formula.Fix64_10000);
				num = item.GetCurrHp() - num2;
			}
			if (num > 0 || (num == 0 && p1._0024al()._0024wgC() == item._0024wgC()))
			{
				if (item.GetCurrHp() <= num)
				{
					num = item.GetCurrHp() - 1;
				}
				_0024EU(item, num, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, null, null, null, p8: true);
			}
			else if (num < 0 || (num == 0 && p1._0024al()._0024wgC() != item._0024wgC()))
			{
				BattleActorChar battleActorChar = (BattleActorChar)item;
				_0024fU(battleActorChar, battleActorChar, -num);
			}
		}
	}

	public static void _0024hU(BattleActorBase p1, BattleActorBase p2)
	{
		List<ActorBufBase> list = p2._0024LhC();
		foreach (ActorBufBase buf in p1._0024LhC())
		{
			if (!buf._0024kl() && !buf._0024Ol() && buf.SrcType != BufSrcType.AuraApply && buf.SrcType != BufSrcType.AreaApply && buf._0024Dl(InheritBufCategories) && !list.Exists((ActorBufBase actorBufBase) => actorBufBase._0024wK() == buf._0024wK()))
			{
				DebugUtility._0024VDb("[InheritBuf] step3 add srcActor Buf to replaceActor buf={0}", buf.ToString());
				p2._0024AHC(buf._0024wK(), buf._0024xK(), buf._0024Fl(), buf.SrcType, buf._0024bl(), buf._0024Bl(), buf._0024cl(), buf._0024Cl(), buf._0024Zl());
			}
		}
	}

	public static void _0024HU(BattleActorBase p1, BattleActorBase p2, bool p3 = false)
	{
		IEnumerable<ActorBufBase> p4 = from actorBufBase in p1._0024LhC()
			where actorBufBase._0024zK() == null
			select actorBufBase;
		List<ActorBufBase> p5 = (from actorBufBase in p2._0024LhC()
			where actorBufBase._0024zK() == null
			select actorBufBase).ToList();
		_0024Ux(p4, p5, p3);
	}

	private static void _0024Ux(IEnumerable<ActorBufBase> p1, IEnumerable<ActorBufBase> p2, bool p3)
	{
		Dictionary<int, Queue<ActorBufBase>> dictionary = new Dictionary<int, Queue<ActorBufBase>>();
		foreach (ActorBufBase item in p1)
		{
			if (!dictionary.TryGetValue(item._0024wK(), out var value))
			{
				value = new Queue<ActorBufBase>();
				dictionary.Add(item._0024wK(), value);
			}
			value.Enqueue(item);
		}
		foreach (ActorBufBase item2 in p2)
		{
			if (dictionary.TryGetValue(item2._0024wK(), out var value2) && value2.Count != 0)
			{
				ActorBufBase actorBufBase = value2.Dequeue();
				item2._0024bL(actorBufBase, p3);
				ActorBufPack actorBufPack = actorBufBase as ActorBufPack;
				ActorBufPack actorBufPack2 = item2 as ActorBufPack;
				if (actorBufPack != null && actorBufPack2 != null)
				{
					_0024Ux(actorBufPack._0024pP(), actorBufPack2._0024pP().ToList(), p3);
				}
			}
		}
	}

	public static void _0024iU(BattleActorChar p1, int p2, int p3)
	{
		switch (p2)
		{
		case 0:
			if (p1._0024YkC() < p3)
			{
				p1._0024zkC(p3);
			}
			break;
		case 1:
			if (p1._0024YkC() != -1)
			{
				p1._0024ZkC(p3);
			}
			break;
		case 2:
			p1._0024zkC(-1);
			break;
		case 3:
			p1._0024aKC();
			if (p1._0024YkC() != -1)
			{
				p1._0024zkC(0);
			}
			break;
		}
		p1._0024Zab(p1);
	}

	public static void _0024IU(this ActorBufBase p1, int p2)
	{
		if (p1._0024al()._0024ihC(p2) == null)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p2);
			if (configDataActorBufInfo != null && configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_StoreValueForShow)
			{
				p1._0024al()._0024AHC(p2, 1, -1, BufSrcType.BuffApply, null, null, null, null);
			}
		}
	}
}
