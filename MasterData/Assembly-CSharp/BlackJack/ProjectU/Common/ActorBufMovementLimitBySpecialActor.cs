using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufMovementLimitBySpecialActor : ActorBufBase, IActorBufMovementLimit
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected BattleActorChar m_cachedTarget;

	public ActorBufMovementLimitBySpecialActor(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		base._0024lFC();
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024iP(), 0);
	}

	public bool _0024cHC(BattleGrid _1)
	{
		if (!_0024CgC())
		{
			return true;
		}
		BattleActorChar battleActorChar = _0024jP();
		if (battleActorChar == null)
		{
			return true;
		}
		if (battleActorChar._0024sEC() || battleActorChar._0024QbC())
		{
			return true;
		}
		return _0024HP(battleActorChar, _1);
	}

	protected bool _0024HP(BattleActorBase _1, BattleGrid _1)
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
		ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_owner)._0024qNC()._0024EPC(_1._0024WbC(), configDataBufRangeToForm.FormType, null);
		bool flag = listUsePool.Contains(_1);
		bool flag2 = listUsePool.Contains(m_owner._0024xbC());
		listUsePool._0024Hf();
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
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
		List<BattleActorBase> list = m_bufEffectTargetsCollector._0024YGC();
		if (list.Count > 0)
		{
			m_cachedTarget = list.First() as BattleActorChar;
		}
		return m_cachedTarget;
	}
}
