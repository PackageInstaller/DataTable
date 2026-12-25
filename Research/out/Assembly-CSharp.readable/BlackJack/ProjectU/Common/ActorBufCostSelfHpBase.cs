using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufCostSelfHpBase : ActorBufTriggerable
{
	protected ActorBufCostSelfHpBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		if (m_confInfo.FuncParams.get_Item(0) == 0)
		{
			int p = (int)(long)Fix64.Floor(new Fix64(_0024aM()) * new Fix64(m_owner.GetCurrHp()) / Formula.Fix64_10000);
			_0024Zm(p);
		}
		else if (m_confInfo.FuncParams.get_Item(0) == 1)
		{
			int p2 = (int)(long)Fix64.Floor(new Fix64(_0024aM()) * new Fix64(m_owner._0024UGC()) / Formula.Fix64_10000);
			_0024Zm(p2);
		}
	}

	private void _0024Zm(int p1)
	{
		if (p1 > 0)
		{
			if (p1 >= m_owner.GetCurrHp())
			{
				p1 = m_owner.GetCurrHp() - 1;
			}
			if (_0024AM())
			{
				m_owner._0024ghC()?.ActiveSkill?._0024MdA(p1);
			}
			((IBattleActorCompOwner)_0024al())._0024OtC()._0024Wed().ActionInitiatorBloodCost += p1;
			ActorBufTriggerHelper._0024EU(m_owner, p1, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, m_owner, null, m_owner, p8: true);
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
