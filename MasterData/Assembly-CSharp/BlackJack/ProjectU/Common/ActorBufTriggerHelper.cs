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

	public static void _0024Xu(List<BattleActorBase> _1, int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorBufBase _1, bool _1 = false, bool _1 = true)
	{
		if (_1)
		{
			_1._0024Uab(_1: true);
		}
		foreach (BattleActorBase item in _1.ToList())
		{
			_0024yu(item, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		if (_1)
		{
			_1._0024Uab(_1: false);
		}
	}

	public static void _0024yu(BattleActorBase _1, int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorBufBase _1, bool _1 = true)
	{
		if (!(_1._0024QbC() & _1))
		{
			_1._0024jcC(_1, _1, _1, _1, _1, _1, null, _1, _1: false, null, _1: true, _1);
		}
	}

	public static void _0024Yu(BattleActorBase _1, int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorBufBase _1, BuffExtraLifeTimeSetByThisInfoWhenAttach _1)
	{
		if (!_1._0024QbC())
		{
			_1._0024jcC(_1, _1, _1, BufSrcType.BuffApply, _1, null, null, _1, _1: false, _1);
		}
	}

	public static void _0024zu(IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1, bool _1 = false)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024QbC())
			{
				_0024Zu(item, _1, _1, _1, _1, _1);
			}
		}
	}

	public static int _0024Zu(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null, bool _1 = false, bool _1 = true)
	{
		if (_1._0024QbC() & _1)
		{
			return 0;
		}
		return _1._0024LcC(_1, _1, _1, _1, _1);
	}

	public static void _0024aU(IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024QbC())
			{
				_0024AU(item, _1, _1, _1, _1);
			}
		}
	}

	public static int _0024AU(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null)
	{
		if (!_1._0024QbC())
		{
			return _1._0024vcC(_1, _1, _1, _1);
		}
		return 0;
	}

	public static void _0024bU(IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, int _1, int _1, int _1, int _1, int _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024QbC())
			{
				item._0024McC(_1, _1, _1, _1, _1, _1, _1);
			}
		}
	}

	public static void _0024BU(IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, int _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024QbC())
			{
				item._0024ncC(_1, _1, _1);
			}
		}
	}

	public static int _0024cU(BattleActorBase _1, IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, List<BattleActorBase> _1 = null)
	{
		int num = 0;
		foreach (BattleActorBase item in _1)
		{
			num += _1._0024VcC(item, _1, _1, _1);
		}
		return num;
	}

	public static void _0024CU(BattleActorChar _1, IEnumerable<BattleActorBase> _1, ActorSkillBase _1, int _1)
	{
		bool flag = false;
		foreach (BattleActorBase item in _1)
		{
			using (IEnumerator<ActorBufStoreValueDamageValueChangeTo> enumerator2 = item._0024WBC<ActorBufStoreValueDamageValueChangeTo>(BufFuncType.BufFuncType_StoreValueDamageValueChangeTo).GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					_1 = enumerator2.Current._0024nS();
				}
			}
			DamageSourceInfo damageSourceInfo = null;
			if (_1 != null)
			{
				damageSourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _1._0024AoC());
			}
			flag |= _0024dU(item, _1, _1, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, damageSourceInfo, null, false, _1, true, true);
		}
		if (flag)
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)_1)._0024tNC();
			battleActorEnv._0024xzC();
			battleActorEnv._0024JAd();
		}
	}

	public static bool _0024dU(BattleActorBase _1, BattleActorBase _1, int _1, DamageInfo.DamageType _1 = DamageInfo.DamageType.Absolute, ActorSign _1 = ActorSign.ActorSign_None, DamageSourceInfo _1 = null, BattleActorBase _1 = null, bool _1 = false, ActorSkillBase _1 = null, bool _1 = false, bool _1 = false)
	{
		if (_1 == null)
		{
			_1 = DamageSourceInfo.None;
		}
		DamageInfo damageInfo = _0024DU(_1, _1, _1, _1, _1, _1, _1, _1, _1);
		_1._0024pab(_1, _1._0024dBC(), _1.GetCurrHp());
		if (_1 is BattleActorChar battleActorChar && battleActorChar._0024ZEC())
		{
			_1._0024TZA(_1);
		}
		AttackInfo attackInfo = new AttackInfo();
		attackInfo.m_srcActor = _1;
		attackInfo.m_srcSkill = _1;
		attackInfo._0024uyA(_1, damageInfo, null);
		_1._0024OBC()._0024qyA(damageInfo);
		_1._0024OBC()._0024nyA(attackInfo);
		bool flag = false;
		if (_1._0024Ki())
		{
			_1._0024oi(_1: true);
		}
		if (_1._0024QbC())
		{
			_1._0024pi(_1, _1);
			flag = true;
		}
		else
		{
			_1._0024sBC();
		}
		_1._0024bab();
		if (flag && !_1)
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCharCompOwner)_1)._0024tNC();
			battleActorEnv._0024xzC();
			battleActorEnv._0024JAd();
		}
		return flag;
	}

	public static DamageInfo _0024DU(BattleActorBase _1, int _1, DamageInfo.DamageType _1 = DamageInfo.DamageType.Absolute, ActorSign _1 = ActorSign.ActorSign_None, BattleActorBase _1 = null, DamageSourceInfo _1 = null, BattleActorBase _1 = null, bool _1 = false, bool _1 = false)
	{
		if (_1 == null)
		{
			_1 = DamageSourceInfo.None;
		}
		DamageInfo damageInfo = new DamageInfo(_1, _1, _1, _1, 0, _1, _1, 0, _1: false, _1: false, _1: false, _1, 0, _1, _1);
		if (_1 && _1._0024FcC(FightLogicFlag.FightLogicFlag_StoreValueDamageImmune) && (_1 == null || !_1._0024FcC(FightLogicFlag.FightLogicFlag_DamageIgnoreImmune)))
		{
			damageInfo.m_damageFlag |= 4;
			damageInfo.m_damage = 0;
			damageInfo.m_showDamage = 0;
		}
		_1?._0024PBC();
		if (_1 != _1)
		{
			_1._0024PBC();
		}
		_1._0024HBC(damageInfo);
		if (!damageInfo._0024IyA())
		{
			_1._0024bab();
			_1._0024sZA(_1, damageInfo, 0, 0);
			_1._0024bab();
			_1._0024wbC(new LogicEventDamage(damageInfo));
		}
		return damageInfo;
	}

	public static void _0024eU(BattleActorChar _1, BattleActorChar _1, int _1, bool _1 = true, HealInfo.HealFlag _1 = HealInfo.HealFlag.Normal, bool _1 = false)
	{
		HealInfo healInfo = new HealInfo(_1, _1, _1, _1, 0, _1, 0, _1, _1);
		_1._0024PBC();
		_1._0024IBC(healInfo);
		_1._0024bab();
		_1._0024VZA(_1, healInfo, 0, 0);
		_1._0024bab();
	}

	public static int _0024EU(BattleActorChar _1)
	{
		int num = 0;
		List<AttackInfo> list = new List<AttackInfo>();
		FightCtx fightCtx = _1._0024OBC();
		list.AddRange(fightCtx.ActiveSkillAttackInfoList);
		list.AddRange(fightCtx.PassiveSkillAttackInfoList);
		foreach (AttackInfo item in list)
		{
			foreach (AttackEffectInfo item2 in item._0024UyA())
			{
				DamageInfo damageInfo = item2.m_damageInfo;
				if (damageInfo != null && damageInfo.m_destActor == _1)
				{
					num += item2.m_damageInfo.AllDamageOverFlow;
				}
			}
		}
		return num;
	}

	public static bool _0024fU(this IActorBufRemoveCD _1)
	{
		if (!(_1 is ActorBufBase actorBufBase))
		{
			return false;
		}
		int num = _1._0024OFC();
		if (num == 0)
		{
			return false;
		}
		BattleActorChar battleActorChar = actorBufBase._0024al();
		if (num > 0)
		{
			return !battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanReduceCD4ActiveSkillAdditionally);
		}
		return !battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanIncreaseCD4ActiveSkillAdditionally);
	}

	public static void _0024FU(this ActorBufBase _1, Fix64 _1, List<BattleActorBase> _1, bool _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (_1 && item == _1._0024al())
			{
				continue;
			}
			int num = 0;
			if (_1 - Formula.Fix64_10000 > Fix64.Zero)
			{
				num = item.GetCurrHp() - item._0024dBC();
			}
			else
			{
				int num2 = (int)(long)(new Fix64(item._0024dBC()) * _1 / Formula.Fix64_10000);
				num = item.GetCurrHp() - num2;
			}
			if (num > 0 || (num == 0 && _1._0024al()._0024EbC() == item._0024EbC()))
			{
				if (item.GetCurrHp() <= num)
				{
					num = item.GetCurrHp() - 1;
				}
				_0024DU(item, num, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, null, null, null, _1: true);
			}
			else if (num < 0 || (num == 0 && _1._0024al()._0024EbC() != item._0024EbC()))
			{
				BattleActorChar battleActorChar = (BattleActorChar)item;
				_0024eU(battleActorChar, battleActorChar, -num);
			}
		}
	}

	public static void _0024gU(BattleActorBase _1, BattleActorBase _1)
	{
		List<ActorBufBase> list = _1._0024uBC();
		foreach (ActorBufBase buf in _1._0024uBC())
		{
			if (!buf._0024kl() && !buf._0024Ol() && buf.SrcType != BufSrcType.AuraApply && buf.SrcType != BufSrcType.AreaApply && buf._0024Dl(InheritBufCategories) && !list.Exists((ActorBufBase actorBufBase) => actorBufBase._0024wK() == buf._0024wK()))
			{
				DebugUtility._0024Odb("[InheritBuf] step3 add srcActor Buf to replaceActor buf={0}", buf.ToString());
				_1._0024jcC(buf._0024wK(), buf._0024xK(), buf._0024Fl(), buf.SrcType, buf._0024bl(), buf._0024Bl(), buf._0024cl(), buf._0024Cl(), buf._0024Zl());
			}
		}
	}

	public static void _0024GU(BattleActorBase _1, BattleActorBase _1, bool _1 = false)
	{
		foreach (ActorBufBase item in _1._0024uBC().ToList())
		{
			ActorBufBase actorBufBase = _1._0024QBC(item._0024wK());
			if (actorBufBase != null)
			{
				item._0024bL(actorBufBase, _1);
			}
		}
	}

	public static void _0024hU(BattleActorChar _1, int _1, int _1)
	{
		switch (_1)
		{
		case 0:
			if (_1._0024EfC() < _1)
			{
				_1._0024ffC(_1);
			}
			break;
		case 1:
			if (_1._0024EfC() != -1)
			{
				_1._0024FfC(_1);
			}
			break;
		case 2:
			_1._0024ffC(-1);
			break;
		case 3:
			_1._0024gfC();
			if (_1._0024EfC() != -1)
			{
				_1._0024ffC(0);
			}
			break;
		}
		_1._0024TZA(_1);
	}

	public static void _0024HU(this ActorBufBase _1, int _1)
	{
		if (_1._0024al()._0024QBC(_1) == null)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
			if (configDataActorBufInfo != null && configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_StoreValueForShow)
			{
				_1._0024al()._0024jcC(_1, 1, -1, BufSrcType.BuffApply, null, null, null, null);
			}
		}
	}
}
