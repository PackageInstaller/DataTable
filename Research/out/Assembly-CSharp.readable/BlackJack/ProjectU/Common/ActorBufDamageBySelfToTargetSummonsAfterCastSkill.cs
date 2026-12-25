using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageBySelfToTargetSummonsAfterCastSkill : ActorBufTriggerable
{
	private class SummonDamageEntry
	{
		public BattleActorBase Actor;

		public int Damage;
	}

	public ActorBufDamageBySelfToTargetSummonsAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		if (!base._0024GlC())
		{
			return false;
		}
		AttackInfo activeSkillAttackInfo = _0024El()._0024Wed().ActiveSkillAttackInfo;
		if (activeSkillAttackInfo == null)
		{
			return false;
		}
		return _0024Mn(activeSkillAttackInfo).Count > 0;
	}

	protected override void _0024FlC()
	{
		FightCtx fightCtx = _0024El()._0024Wed();
		AttackInfo activeSkillAttackInfo = fightCtx.ActiveSkillAttackInfo;
		if (activeSkillAttackInfo == null)
		{
			return;
		}
		ActorSkillBase activeSkill = fightCtx.ActiveSkill;
		Dictionary<int, SummonDamageEntry> dictionary = _0024Mn(activeSkillAttackInfo);
		if (dictionary.Count == 0)
		{
			return;
		}
		int num = _0024qn();
		List<SummonDamageEntry> list;
		if (num <= 0 || num >= dictionary.Count)
		{
			list = dictionary.Values.ToList();
		}
		else
		{
			list = dictionary.Values.OrderBy((SummonDamageEntry summonDamageEntry) => summonDamageEntry.Actor.GetCurrHp()).ToList();
			list = list.Take(num).ToList();
		}
		DamageInfo damageInfo = _0024Pn(activeSkillAttackInfo);
		DamageInfo.DamageType p = damageInfo?.m_damgeType ?? DamageInfo.DamageType.Absolute;
		ActorSign p2 = damageInfo?.m_damageSign ?? ActorSign.ActorSign_None;
		DamageSourceInfo p3 = ((activeSkill != null) ? new DamageSourceInfo(DamageSourceType.Skill, activeSkill._0024wtC()) : null);
		int p4 = _0024Qn();
		bool flag = false;
		foreach (SummonDamageEntry item in list)
		{
			if (_0024On(item.Actor))
			{
				int num2 = _0024pn(item.Damage, p4);
				if (num2 > 0)
				{
					flag |= ActorBufTriggerHelper._0024eU(item.Actor, m_owner, num2, p, p2, p3, null, p8: false, activeSkill, p10: true);
				}
			}
		}
		if (flag)
		{
			IBattleActorEnv battleActorEnv = _0024El();
			battleActorEnv._0024bfd();
			battleActorEnv._0024Ngd();
		}
	}

	private Dictionary<int, SummonDamageEntry> _0024Mn(AttackInfo p1)
	{
		Dictionary<int, SummonDamageEntry> dictionary = new Dictionary<int, SummonDamageEntry>();
		foreach (AttackEffectInfo item in p1._0024qYA())
		{
			BattleActorBase destActor = item.m_destActor;
			if (destActor == null)
			{
				continue;
			}
			DamageInfo damageInfo = item.m_damageInfo;
			if (damageInfo == null)
			{
				continue;
			}
			int allDamageOverFlow = damageInfo.AllDamageOverFlow;
			if (allDamageOverFlow > 0)
			{
				BattleActorChar master = destActor.Master;
				if (_0024On(master))
				{
					_0024Nn(dictionary, master, allDamageOverFlow);
				}
				_0024nn(dictionary, destActor, allDamageOverFlow);
			}
		}
		_0024on(dictionary);
		return dictionary;
	}

	private void _0024nn(Dictionary<int, SummonDamageEntry> p1, BattleActorBase p2, int p3)
	{
		foreach (BattleActorChar item in _0024El()._0024QVC())
		{
			if (_0024On(item) && item.MasterID == p2._0024wgC())
			{
				_0024Nn(p1, item, p3);
			}
		}
	}

	private static void _0024Nn(Dictionary<int, SummonDamageEntry> p1, BattleActorBase p2, int p3)
	{
		int key = p2._0024wgC();
		if (p1.TryGetValue(key, out var value))
		{
			value.Damage += p3;
			return;
		}
		p1.set_Item(key, new SummonDamageEntry
		{
			Actor = p2,
			Damage = p3
		});
	}

	private void _0024on(Dictionary<int, SummonDamageEntry> p1)
	{
		List<int> list = null;
		int p2 = _0024Qn();
		foreach (KeyValuePair<int, SummonDamageEntry> item in p1)
		{
			SummonDamageEntry value = item.Value;
			if (!_0024On(value.Actor) || _0024pn(value.Damage, p2) <= 0)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item.Key);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item2 in list)
		{
			p1.Remove(item2);
		}
	}

	private bool _0024On(BattleActorBase p1)
	{
		if (p1 == null || p1 == m_owner || p1._0024iGC() || p1._0024di())
		{
			return false;
		}
		if (p1 is BattleActorChar battleActorChar && battleActorChar._0024kkC())
		{
			return false;
		}
		return true;
	}

	private static int _0024pn(int p1, int p2)
	{
		return (int)(long)(new Fix64(p1) * new Fix64(p2) / Formula.Fix64_10000);
	}

	private static DamageInfo _0024Pn(AttackInfo p1)
	{
		foreach (AttackEffectInfo item in p1._0024qYA())
		{
			if (item.m_damageInfo != null)
			{
				return item.m_damageInfo;
			}
		}
		return null;
	}

	private int _0024qn()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Qn()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
