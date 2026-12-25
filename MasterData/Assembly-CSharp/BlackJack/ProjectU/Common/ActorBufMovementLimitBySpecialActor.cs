using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufMovementLimitBySpecialActor : ActorBufBase, IActorBufMovementLimit
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected BattleActorChar m_cachedTarget;

	public ActorBufMovementLimitBySpecialActor(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		base._0024flC();
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024iP(), 0);
	}

	public bool _0024wMC(BattleGrid p1)
	{
		if (!_0024WlC())
		{
			return true;
		}
		BattleActorChar battleActorChar = _0024jP();
		if (battleActorChar == null)
		{
			return true;
		}
		if (battleActorChar._0024kkC() || battleActorChar._0024iGC())
		{
			return true;
		}
		return _0024HP(battleActorChar, p1);
	}

	protected bool _0024HP(BattleActorBase p1, BattleGrid p2)
	{
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024IP());
		if (configDataBufRangeToForm == null)
		{
			return false;
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			return true;
		}
		ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_owner)._0024LtC()._0024BvC(p1._0024oGC(), configDataBufRangeToForm.FormType, null);
		bool flag = listUsePool.Contains(p2);
		bool flag2 = listUsePool.Contains(m_owner._0024OGC());
		listUsePool._0024if();
		if (flag)
		{
			return true;
		}
		return !flag2;
	}

	protected int _0024iP()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024IP()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected BattleActorChar _0024jP()
	{
		if (m_cachedTarget != null)
		{
			return m_cachedTarget;
		}
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
		List<BattleActorBase> list = m_bufEffectTargetsCollector._0024SmC();
		if (list.Count > 0)
		{
			m_cachedTarget = list.First() as BattleActorChar;
		}
		return m_cachedTarget;
	}
}
