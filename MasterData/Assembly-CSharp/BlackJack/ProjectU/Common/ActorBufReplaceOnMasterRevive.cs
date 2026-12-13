using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceOnMasterRevive : ActorBufReviveAfterDead
{
	private static readonly List<BufCategory> _0024dj = new List<BufCategory>(1) { BufCategory.BufCategory_CopySkillNotInherit };

	public ActorBufReplaceOnMasterRevive(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024rkC()
	{
		if (!base._0024rkC())
		{
			return false;
		}
		return _0024Zr() != null;
	}

	protected override bool _0024jkC()
	{
		if (base._0024jkC())
		{
			return _0024Zr() != null;
		}
		return false;
	}

	protected override void _0024ikC()
	{
		int num = _0024FR();
		if (num > 0)
		{
			_0024El()._0024Cab();
			_0024El()._0024CAb(m_owner._0024AFC(), num);
			_0024El()._0024Cab();
		}
		DamageInfo damageInfo = _0024aR();
		BattleActorChar battleActorChar = _0024Zr();
		if (damageInfo != null && battleActorChar != null)
		{
			Grid2D grid2D = battleActorChar._0024lFC();
			BattleDir value = battleActorChar._0024LFC();
			int num2 = _0024fR(battleActorChar);
			List<ActorBufBase> list = _0024AR(battleActorChar);
			_0024BR();
			damageInfo.m_damageFlag &= -17;
			damageInfo.m_damageFlag &= -9;
			battleActorChar._0024OjC();
			_0024El()._0024fed(m_owner, grid2D, value);
			_0024El()._0024Cab();
			_0024El()._0024pab(battleActorChar, m_owner, _0024DR(), true, true, true);
			_0024El()._0024Cab();
			int num3 = Math.Max(1, (int)((long)m_owner._0024zFC() * (long)num2 / 10000));
			m_owner._0024li(num3, _0024wK());
			m_owner._0024lgC();
			_0024cR(list);
			_0024dR();
			_0024El()._0024rfd(new BattleEventOnActorMove(m_owner));
			_0024El()._0024Lfd();
			_0024El()._0024Cab();
		}
	}

	private BattleActorChar _0024Zr()
	{
		IBattleActorEnv battleActorEnv = _0024El();
		int num = _0024gR();
		BattleActorChar battleActorChar = null;
		foreach (BattleActorChar item in battleActorEnv._0024qUC())
		{
			if (item._0024MFC() || item._0024ojC() || item.MasterID != m_owner._0024AFC() || (num != 0 && !ActorBufTargetFilter._0024vT(m_owner, item, num, this)))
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
			if (hpPercent > hpPercent2 || (hpPercent == hpPercent2 && item._0024AFC() < battleActorChar._0024AFC()))
			{
				battleActorChar = item;
			}
		}
		return battleActorChar;
	}

	private DamageInfo _0024aR()
	{
		FightCtx fightCtx = m_owner._0024kgC();
		AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
		if (currentAttackInfo != null)
		{
			foreach (AttackEffectInfo item in currentAttackInfo._0024wyA())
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
			foreach (AttackEffectInfo item2 in mapPassiveSkillAttackInfo.Value._0024wyA())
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

	private List<ActorBufBase> _0024AR(BattleActorChar _1)
	{
		List<ActorBufBase> list = new List<ActorBufBase>();
		foreach (ActorBufBase item in _1._0024PgC())
		{
			if (_0024bR(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private bool _0024bR(ActorBufBase _1)
	{
		if (!_1._0024Dl(ActorBufTriggerHelper.InheritBufCategories))
		{
			return false;
		}
		if (_1._0024kl() || _1._0024Ol())
		{
			return false;
		}
		ActorBufBase actorBufBase = _1._0024zK();
		if (actorBufBase != null && actorBufBase._0024VK() == BufFuncType.BufFuncType_Pack)
		{
			return false;
		}
		if (_1 is ActorBufPack actorBufPack)
		{
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				if (item._0024kl() || item._0024Ol())
				{
					return false;
				}
			}
		}
		if (_1.SrcType == BufSrcType.BattleAssist || _1.SrcType == BufSrcType.AuraApply || _1.SrcType == BufSrcType.AreaApply)
		{
			return false;
		}
		if (_1._0024Dl(_0024dj))
		{
			return false;
		}
		KeyValuePair<int, ConfigDataCopySkillInheritBufFilterInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataCopySkillInheritBufFilterInfo().FirstOrDefault();
		if (keyValuePair.Value != null && keyValuePair.Value.BufFuncTypes.ContainsForBufFuncType(_1._0024VK()))
		{
			return false;
		}
		return true;
	}

	private void _0024BR()
	{
		List<ActorBufBase> list = m_owner._0024PgC().ToList();
		ActorBufBase actorBufBase = _0024zK();
		foreach (ActorBufBase item in list)
		{
			if (item != this && item != actorBufBase && item._0024Dl(ActorBufTriggerHelper.InheritBufCategories) && m_owner._0024PgC().Contains(item))
			{
				m_owner._0024fGC(item);
			}
		}
	}

	private void _0024cR(List<ActorBufBase> _1)
	{
		foreach (ActorBufBase item in _1)
		{
			_0024CR(item);
		}
	}

	private void _0024CR(ActorBufBase _1)
	{
		List<ActorBufBase> list = m_owner._0024PgC().ToList();
		BuffExtraLifeTimeSetByThisInfoWhenAttach buffExtraLifeTimeSetByThisInfoWhenAttach = new BuffExtraLifeTimeSetByThisInfoWhenAttach(_1._0024Il());
		m_owner._0024EGC(_1._0024wK(), _1._0024xK(), _1._0024Fl(), _1.SrcType, _1._0024bl(), _1._0024Bl(), _1._0024cl(), _1._0024Cl(), _1._0024Zl(), buffExtraLifeTimeSetByThisInfoWhenAttach);
		ActorBufBase actorBufBase = null;
		foreach (ActorBufBase item in m_owner._0024PgC())
		{
			if (item._0024wK() == _1._0024wK() && !list.Contains(item))
			{
				actorBufBase = item;
				break;
			}
		}
		if (actorBufBase == null)
		{
			actorBufBase = m_owner._0024mgC(_1._0024wK());
		}
		actorBufBase?._0024bL(_1, _1: false);
	}

	private void _0024dR()
	{
		int num = _0024eR();
		if (num > 0)
		{
			m_owner._0024EGC(num, _0024ER(), -1, BufSrcType.BuffApply, m_owner, null, null, this);
		}
	}

	private int _0024DR()
	{
		if (m_confInfo.FuncParams.Count <= 0)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024eR()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024ER()
	{
		if (m_confInfo.FuncParams.Count <= 2)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024fR(BattleActorChar _1)
	{
		int num = ((m_confInfo.FuncParams.Count > 3) ? m_confInfo.FuncParams.get_Item(3) : 0);
		if (num <= 0)
		{
			return _1.GetHpPercent();
		}
		return Math.Min(num, 10000);
	}

	private int _0024FR()
	{
		if (m_confInfo.FuncParams.Count <= 4)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024gR()
	{
		if (m_confInfo.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(5);
	}
}
