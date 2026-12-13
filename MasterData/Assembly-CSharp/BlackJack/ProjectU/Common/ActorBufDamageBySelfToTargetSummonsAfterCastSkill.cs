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

	public ActorBufDamageBySelfToTargetSummonsAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MFC()
	{
		if (!base._0024MFC())
		{
			return false;
		}
		AttackInfo activeSkillAttackInfo = _0024El()._0024SYC().ActiveSkillAttackInfo;
		if (activeSkillAttackInfo == null)
		{
			return false;
		}
		return _0024Mn(activeSkillAttackInfo).Count > 0;
	}

	protected override void _0024LFC()
	{
		FightCtx fightCtx = _0024El()._0024SYC();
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
		DamageInfo.DamageType damageType = damageInfo?.m_damgeType ?? DamageInfo.DamageType.Absolute;
		ActorSign actorSign = damageInfo?.m_damageSign ?? ActorSign.ActorSign_None;
		DamageSourceInfo damageSourceInfo = ((activeSkill != null) ? new DamageSourceInfo(DamageSourceType.Skill, activeSkill._0024AoC()) : null);
		int num2 = _0024Qn();
		bool flag = false;
		foreach (SummonDamageEntry item in list)
		{
			if (_0024On(item.Actor))
			{
				int num3 = _0024pn(item.Damage, num2);
				if (num3 > 0)
				{
					flag |= ActorBufTriggerHelper._0024dU(item.Actor, m_owner, num3, damageType, actorSign, damageSourceInfo, null, _1: false, activeSkill, _1: true);
				}
			}
		}
		if (flag)
		{
			IBattleActorEnv battleActorEnv = _0024El();
			battleActorEnv._0024xzC();
			battleActorEnv._0024JAd();
		}
	}

	private Dictionary<int, SummonDamageEntry> _0024Mn(AttackInfo _1)
	{
		Dictionary<int, SummonDamageEntry> dictionary = new Dictionary<int, SummonDamageEntry>();
		foreach (AttackEffectInfo item in _1._0024UyA())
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

	private void _0024nn(Dictionary<int, SummonDamageEntry> _1, BattleActorBase _1, int _1)
	{
		foreach (BattleActorChar item in _0024El()._0024NqC())
		{
			if (_0024On(item) && item.MasterID == _1._0024EbC())
			{
				_0024Nn(_1, item, _1);
			}
		}
	}

	private static void _0024Nn(Dictionary<int, SummonDamageEntry> _1, BattleActorBase _1, int _1)
	{
		int key = _1._0024EbC();
		if (_1.TryGetValue(key, out var value))
		{
			value.Damage += _1;
			return;
		}
		_1.set_Item(key, new SummonDamageEntry
		{
			Actor = _1,
			Damage = _1
		});
	}

	private void _0024on(Dictionary<int, SummonDamageEntry> _1)
	{
		List<int> list = null;
		int num = _0024Qn();
		foreach (KeyValuePair<int, SummonDamageEntry> item in _1)
		{
			SummonDamageEntry value = item.Value;
			if (!_0024On(value.Actor) || _0024pn(value.Damage, num) <= 0)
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
			_1.Remove(item2);
		}
	}

	private bool _0024On(BattleActorBase _1)
	{
		if (_1 == null || _1 == m_owner || _1._0024QbC() || _1._0024Ci())
		{
			return false;
		}
		if (_1 is BattleActorChar battleActorChar && battleActorChar._0024sEC())
		{
			return false;
		}
		return true;
	}

	private static int _0024pn(int _1, int _1)
	{
		return (int)(long)(new Fix64(_1) * new Fix64(_1) / Formula.Fix64_10000);
	}

	private static DamageInfo _0024Pn(AttackInfo _1)
	{
		foreach (AttackEffectInfo item in _1._0024UyA())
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
