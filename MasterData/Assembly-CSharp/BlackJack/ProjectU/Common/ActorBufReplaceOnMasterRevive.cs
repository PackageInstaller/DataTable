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

	public override bool _0024UFC()
	{
		if (!base._0024UFC())
		{
			return false;
		}
		return _0024aR() != null;
	}

	protected override bool _0024MFC()
	{
		if (base._0024MFC())
		{
			return _0024aR() != null;
		}
		return false;
	}

	protected override void _0024LFC()
	{
		int num = _0024gR();
		if (num > 0)
		{
			_0024El()._0024bab();
			_0024El()._0024bAb(m_owner._0024EbC(), num);
			_0024El()._0024bab();
		}
		DamageInfo damageInfo = _0024AR();
		BattleActorChar battleActorChar = _0024aR();
		if (damageInfo != null && battleActorChar != null)
		{
			Grid2D grid2D = battleActorChar._0024pbC();
			BattleDir value = battleActorChar._0024PbC();
			int num2 = _0024FR(battleActorChar);
			List<ActorBufBase> list = _0024bR(battleActorChar);
			_0024cR();
			damageInfo.m_damageFlag &= -17;
			damageInfo.m_damageFlag &= -9;
			battleActorChar._0024SEC();
			_0024El()._0024dZC(m_owner, grid2D, value);
			_0024El()._0024bab();
			_0024El()._0024Nab(battleActorChar, m_owner, _0024eR(), true, true, true);
			_0024El()._0024bab();
			int num3 = Math.Max(1, (int)((long)m_owner._0024dBC() * (long)num2 / 10000));
			m_owner._0024li(num3, _0024wK());
			m_owner._0024PBC();
			_0024CR(list);
			_0024DR();
			_0024El()._0024pAd(new BattleEventOnActorMove(m_owner));
			_0024El()._0024JAd();
			_0024El()._0024bab();
		}
	}

	private BattleActorChar _0024aR()
	{
		IBattleActorEnv battleActorEnv = _0024El();
		int num = _0024GR();
		BattleActorChar battleActorChar = null;
		foreach (BattleActorChar item in battleActorEnv._0024NqC())
		{
			if (item._0024QbC() || item._0024sEC() || item.MasterID != m_owner._0024EbC() || (num != 0 && !ActorBufTargetFilter._0024VT(m_owner, item, num, this)))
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
			if (hpPercent > hpPercent2 || (hpPercent == hpPercent2 && item._0024EbC() < battleActorChar._0024EbC()))
			{
				battleActorChar = item;
			}
		}
		return battleActorChar;
	}

	private DamageInfo _0024AR()
	{
		FightCtx fightCtx = m_owner._0024OBC();
		AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
		if (currentAttackInfo != null)
		{
			foreach (AttackEffectInfo item in currentAttackInfo._0024UyA())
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
			foreach (AttackEffectInfo item2 in mapPassiveSkillAttackInfo.Value._0024UyA())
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

	private List<ActorBufBase> _0024bR(BattleActorChar _1)
	{
		List<ActorBufBase> list = new List<ActorBufBase>();
		foreach (ActorBufBase item in _1._0024uBC())
		{
			if (_0024BR(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private bool _0024BR(ActorBufBase _1)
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

	private void _0024cR()
	{
		List<ActorBufBase> list = m_owner._0024uBC().ToList();
		ActorBufBase actorBufBase = _0024zK();
		foreach (ActorBufBase item in list)
		{
			if (item != this && item != actorBufBase && item._0024Dl(ActorBufTriggerHelper.InheritBufCategories) && m_owner._0024uBC().Contains(item))
			{
				m_owner._0024JcC(item);
			}
		}
	}

	private void _0024CR(List<ActorBufBase> _1)
	{
		foreach (ActorBufBase item in _1)
		{
			_0024dR(item);
		}
	}

	private void _0024dR(ActorBufBase _1)
	{
		List<ActorBufBase> list = m_owner._0024uBC().ToList();
		BuffExtraLifeTimeSetByThisInfoWhenAttach buffExtraLifeTimeSetByThisInfoWhenAttach = new BuffExtraLifeTimeSetByThisInfoWhenAttach(_1._0024Il());
		m_owner._0024jcC(_1._0024wK(), _1._0024xK(), _1._0024Fl(), _1.SrcType, _1._0024bl(), _1._0024Bl(), _1._0024cl(), _1._0024Cl(), _1._0024Zl(), buffExtraLifeTimeSetByThisInfoWhenAttach);
		ActorBufBase actorBufBase = null;
		foreach (ActorBufBase item in m_owner._0024uBC())
		{
			if (item._0024wK() == _1._0024wK() && !list.Contains(item))
			{
				actorBufBase = item;
				break;
			}
		}
		if (actorBufBase == null)
		{
			actorBufBase = m_owner._0024QBC(_1._0024wK());
		}
		actorBufBase?._0024bL(_1, _1: false);
	}

	private void _0024DR()
	{
		int num = _0024ER();
		if (num > 0)
		{
			m_owner._0024jcC(num, _0024fR(), -1, BufSrcType.BuffApply, m_owner, null, null, this);
		}
	}

	private int _0024eR()
	{
		if (m_confInfo.FuncParams.Count <= 0)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024ER()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024fR()
	{
		if (m_confInfo.FuncParams.Count <= 2)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024FR(BattleActorChar _1)
	{
		int num = ((m_confInfo.FuncParams.Count > 3) ? m_confInfo.FuncParams.get_Item(3) : 0);
		if (num <= 0)
		{
			return _1.GetHpPercent();
		}
		return Math.Min(num, 10000);
	}

	private int _0024gR()
	{
		if (m_confInfo.FuncParams.Count <= 4)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024GR()
	{
		if (m_confInfo.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(5);
	}
}
