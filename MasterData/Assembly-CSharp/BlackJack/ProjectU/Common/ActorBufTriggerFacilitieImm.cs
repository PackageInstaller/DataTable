using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTriggerFacilitieImm : ActorBufTriggerable
{
	private bool _0024a
	{
		get
		{
			if (m_confInfo.FuncParams.Count > 0)
			{
				return m_confInfo.FuncParams.get_Item(0) != 0;
			}
			return true;
		}
	}

	private bool _0024A
	{
		get
		{
			if (m_confInfo.FuncParams.Count > 1)
			{
				return m_confInfo.FuncParams.get_Item(1) != 0;
			}
			return true;
		}
	}

	private int _0024b
	{
		get
		{
			if (m_confInfo.FuncParams.Count > 2)
			{
				return m_confInfo.FuncParams.get_Item(2);
			}
			return 0;
		}
	}

	public ActorBufTriggerFacilitieImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		if (!(_0024al() is BattleActorFacilitie { CurrentState: not null } battleActorFacilitie))
		{
			return;
		}
		if (_0024A)
		{
			BattleActorChar battleActorChar = _0024bl();
			if (battleActorChar == null || battleActorChar._0024AFC() != battleActorFacilitie.MasterID)
			{
				return;
			}
		}
		if (_0024b <= 0 || battleActorFacilitie.Config.ID == _0024b)
		{
			battleActorFacilitie.CurrentState._0024RcA(_0024al(), !_0024a);
		}
	}
}
