using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufCostSelfHpBase : ActorBufTriggerable
{
	protected ActorBufCostSelfHpBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		if (m_confInfo.FuncParams.get_Item(0) == 0)
		{
			int num = (int)(long)Fix64.Floor(new Fix64(_0024aM()) * new Fix64(m_owner.GetCurrHp()) / Formula.Fix64_10000);
			_0024Zm(num);
		}
		else if (m_confInfo.FuncParams.get_Item(0) == 1)
		{
			int num2 = (int)(long)Fix64.Floor(new Fix64(_0024aM()) * new Fix64(m_owner._0024dBC()) / Formula.Fix64_10000);
			_0024Zm(num2);
		}
	}

	private void _0024Zm(int _1)
	{
		if (_1 > 0)
		{
			if (_1 >= m_owner.GetCurrHp())
			{
				_1 = m_owner.GetCurrHp() - 1;
			}
			if (_0024AM())
			{
				m_owner._0024OBC()?.ActiveSkill?._0024kdA(_1);
			}
			((IBattleActorCompOwner)_0024al())._0024tNC()._0024SYC().ActionInitiatorBloodCost += _1;
			ActorBufTriggerHelper._0024DU(m_owner, _1, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, m_owner, null, m_owner, _1: true);
		}
	}

	private int _0024aM()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private bool _0024AM()
	{
		return m_confInfo.FuncParams.get_Item(2) == 1;
	}
}
