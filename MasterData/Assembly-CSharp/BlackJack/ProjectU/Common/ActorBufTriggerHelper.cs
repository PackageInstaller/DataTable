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

	public static void _0024xu(List<BattleActorBase> _1, int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorBufBase _1, bool _1 = false, bool _1 = true)
	{
		if (_1)
		{
			_1._0024wab(_1: true);
		}
		foreach (BattleActorBase item in _1.ToList())
		{
			_0024Xu(item, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		if (_1)
		{
			_1._0024wab(_1: false);
		}
	}

	public static void _0024Xu(BattleActorBase _1, int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorBufBase _1, bool _1 = true)
	{
		if (!(_1._0024MFC() & _1))
		{
			_1._0024EGC(_1, _1, _1, _1, _1, _1, null, _1, _1: false, null, _1: true, _1);
		}
	}

	public static void _0024yu(BattleActorBase _1, int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorBufBase _1, BuffExtraLifeTimeSetByThisInfoWhenAttach _1)
	{
		if (!_1._0024MFC())
		{
			_1._0024EGC(_1, _1, _1, BufSrcType.BuffApply, _1, null, null, _1, _1: false, _1);
		}
	}

	public static void _0024Yu(IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1, bool _1 = false)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024MFC())
			{
				_0024zu(item, _1, _1, _1, _1, _1);
			}
		}
	}

	public static int _0024zu(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null, bool _1 = false, bool _1 = true)
	{
		if (_1._0024MFC() & _1)
		{
			return 0;
		}
		return _1._0024hGC(_1, _1, _1, _1, _1);
	}

	public static void _0024Zu(IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024MFC())
			{
				_0024aU(item, _1, _1, _1, _1);
			}
		}
	}

	public static int _0024aU(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null)
	{
		if (!_1._0024MFC())
		{
			return _1._0024QGC(_1, _1, _1, _1);
		}
		return 0;
	}

	public static void _0024AU(IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, int _1, int _1, int _1, int _1, int _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024MFC())
			{
				item._0024iGC(_1, _1, _1, _1, _1, _1, _1);
			}
		}
	}

	public static void _0024bU(IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, int _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024MFC())
			{
				item._0024IGC(_1, _1, _1);
			}
		}
	}

	public static int _0024BU(BattleActorBase _1, IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, List<BattleActorBase> _1 = null)
	{
		int num = 0;
		foreach (BattleActorBase item in _1)
		{
			num += _1._0024rGC(item, _1, _1, _1);
		}
		return num;
	}

	public static void _0024cU(BattleActorChar _1, IEnumerable<BattleActorBase> _1, ActorSkillBase _1, int _1)
	{
		bool flag = false;
		foreach (BattleActorBase item in _1)
		{
			using (IEnumerator<ActorBufStoreValueDamageValueChangeTo> enumerator2 = item._0024sgC<ActorBufStoreValueDamageValueChangeTo>(BufFuncType.BufFuncType_StoreValueDamageValueChangeTo).GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					_1 = enumerator2.Current._0024MS();
				}
			}
			DamageSourceInfo damageSourceInfo = null;
			if (_1 != null)
			{
				damageSourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _1._0024XsC());
			}
			flag |= _0024CU(item, _1, _1, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, damageSourceInfo, null, false, _1, true, true);
		}
		if (flag)
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)_1)._0024qsC();
			battleActorEnv._0024zDd();
			battleActorEnv._0024Lfd();
		}
	}

	public static bool _0024CU(BattleActorBase _1, BattleActorBase _1, int _1, DamageInfo.DamageType _1 = DamageInfo.DamageType.Absolute, ActorSign _1 = ActorSign.ActorSign_None, DamageSourceInfo _1 = null, BattleActorBase _1 = null, bool _1 = false, ActorSkillBase _1 = null, bool _1 = false, bool _1 = false)
	{
		if (_1 == null)
		{
			_1 = DamageSourceInfo.None;
		}
		DamageInfo damageInfo = _0024dU(_1, _1, _1, _1, _1, _1, _1, _1, _1);
		_1._0024Qab(_1, _1._0024zFC(), _1.GetCurrHp());
		if (_1 is BattleActorChar battleActorChar && battleActorChar._0024VjC())
		{
			_1._0024vZA(_1);
		}
		AttackInfo attackInfo = new AttackInfo();
		attackInfo.m_srcActor = _1;
		attackInfo.m_srcSkill = _1;
		attackInfo._0024VyA(_1, damageInfo, null);
		_1._0024kgC()._0024RyA(damageInfo);
		_1._0024kgC()._0024OyA(attackInfo);
		bool flag = false;
		if (_1._0024Ki())
		{
			_1._0024oi(_1: true);
		}
		if (_1._0024MFC())
		{
			_1._0024pi(_1, _1);
			flag = true;
		}
		else
		{
			_1._0024NgC();
		}
		_1._0024Cab();
		if (flag && !_1)
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCharCompOwner)_1)._0024qsC();
			battleActorEnv._0024zDd();
			battleActorEnv._0024Lfd();
		}
		return flag;
	}

	public static DamageInfo _0024dU(BattleActorBase _1, int _1, DamageInfo.DamageType _1 = DamageInfo.DamageType.Absolute, ActorSign _1 = ActorSign.ActorSign_None, BattleActorBase _1 = null, DamageSourceInfo _1 = null, BattleActorBase _1 = null, bool _1 = false, bool _1 = false)
	{
		if (_1 == null)
		{
			_1 = DamageSourceInfo.None;
		}
		DamageInfo damageInfo = new DamageInfo(_1, _1, _1, _1, 0, _1, _1, 0, _1: false, _1: false, _1: false, _1, 0, _1, _1);
		if (_1 && _1._0024bGC(FightLogicFlag.FightLogicFlag_StoreValueDamageImmune) && (_1 == null || !_1._0024bGC(FightLogicFlag.FightLogicFlag_DamageIgnoreImmune)))
		{
			damageInfo.m_damageFlag |= 4;
			damageInfo.m_damage = 0;
			damageInfo.m_showDamage = 0;
		}
		_1?._0024lgC();
		if (_1 != _1)
		{
			_1._0024lgC();
		}
		_1._0024DgC(damageInfo);
		if (!damageInfo._0024kyA())
		{
			_1._0024Cab();
			_1._0024TZA(_1, damageInfo, 0, 0);
			_1._0024Cab();
			_1._0024sFC(new LogicEventDamage(damageInfo));
		}
		return damageInfo;
	}

	public static void _0024DU(BattleActorChar _1, BattleActorChar _1, int _1, bool _1 = true, HealInfo.HealFlag _1 = HealInfo.HealFlag.Normal, bool _1 = false)
	{
		HealInfo healInfo = new HealInfo(_1, _1, _1, _1, 0, _1, 0, _1, _1);
		_1._0024lgC();
		_1._0024egC(healInfo);
		_1._0024Cab();
		_1._0024xZA(_1, healInfo, 0, 0);
		_1._0024Cab();
	}

	public static int _0024eU(BattleActorChar _1)
	{
		int num = 0;
		List<AttackInfo> list = new List<AttackInfo>();
		FightCtx fightCtx = _1._0024kgC();
		list.AddRange(fightCtx.ActiveSkillAttackInfoList);
		list.AddRange(fightCtx.PassiveSkillAttackInfoList);
		foreach (AttackInfo item in list)
		{
			foreach (AttackEffectInfo item2 in item._0024wyA())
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

	public static bool _0024EU(this IActorBufRemoveCD _1)
	{
		if (!(_1 is ActorBufBase actorBufBase))
		{
			return false;
		}
		int num = _1._0024lkC();
		if (num == 0)
		{
			return false;
		}
		BattleActorChar battleActorChar = actorBufBase._0024al();
		if (num > 0)
		{
			return !battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_BanReduceCD4ActiveSkillAdditionally);
		}
		return !battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_BanIncreaseCD4ActiveSkillAdditionally);
	}

	public static void _0024fU(this ActorBufBase _1, Fix64 _1, List<BattleActorBase> _1, bool _1)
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
				num = item.GetCurrHp() - item._0024zFC();
			}
			else
			{
				int num2 = (int)(long)(new Fix64(item._0024zFC()) * _1 / Formula.Fix64_10000);
				num = item.GetCurrHp() - num2;
			}
			if (num > 0 || (num == 0 && _1._0024al()._0024AFC() == item._0024AFC()))
			{
				if (item.GetCurrHp() <= num)
				{
					num = item.GetCurrHp() - 1;
				}
				_0024dU(item, num, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, null, null, null, _1: true);
			}
			else if (num < 0 || (num == 0 && _1._0024al()._0024AFC() != item._0024AFC()))
			{
				BattleActorChar battleActorChar = (BattleActorChar)item;
				_0024DU(battleActorChar, battleActorChar, -num);
			}
		}
	}

	public static void _0024FU(BattleActorBase _1, BattleActorBase _1)
	{
		List<ActorBufBase> list = _1._0024PgC();
		foreach (ActorBufBase buf in _1._0024PgC())
		{
			if (!buf._0024kl() && !buf._0024Ol() && buf.SrcType != BufSrcType.AuraApply && buf.SrcType != BufSrcType.AreaApply && buf._0024Dl(InheritBufCategories) && !list.Exists((ActorBufBase actorBufBase) => actorBufBase._0024wK() == buf._0024wK()))
			{
				DebugUtility._0024qdb("[InheritBuf] step3 add srcActor Buf to replaceActor buf={0}", buf.ToString());
				_1._0024EGC(buf._0024wK(), buf._0024xK(), buf._0024Fl(), buf.SrcType, buf._0024bl(), buf._0024Bl(), buf._0024cl(), buf._0024Cl(), buf._0024Zl());
			}
		}
	}

	public static void _0024gU(BattleActorBase _1, BattleActorBase _1, bool _1 = false)
	{
		foreach (ActorBufBase item in _1._0024PgC().ToList())
		{
			ActorBufBase actorBufBase = _1._0024mgC(item._0024wK());
			if (actorBufBase != null)
			{
				item._0024bL(actorBufBase, _1);
			}
		}
	}

	public static void _0024GU(BattleActorChar _1, int _1, int _1)
	{
		switch (_1)
		{
		case 0:
			if (_1._0024AJC() < _1)
			{
				_1._0024bJC(_1);
			}
			break;
		case 1:
			if (_1._0024AJC() != -1)
			{
				_1._0024BJC(_1);
			}
			break;
		case 2:
			_1._0024bJC(-1);
			break;
		case 3:
			_1._0024cJC();
			if (_1._0024AJC() != -1)
			{
				_1._0024bJC(0);
			}
			break;
		}
		_1._0024vZA(_1);
	}

	public static void _0024hU(this ActorBufBase _1, int _1)
	{
		if (_1._0024al()._0024mgC(_1) == null)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
			if (configDataActorBufInfo != null && configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_StoreValueForShow)
			{
				_1._0024al()._0024EGC(_1, 1, -1, BufSrcType.BuffApply, null, null, null, null);
			}
		}
	}
}
