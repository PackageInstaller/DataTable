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

	public ActorBufTriggerFacilitieImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		if (!(_0024al() is BattleActorFacilitie { CurrentState: not null } battleActorFacilitie))
		{
			return;
		}
		if (_0024A)
		{
			BattleActorChar battleActorChar = _0024bl();
			if (battleActorChar == null || battleActorChar._0024wgC() != battleActorFacilitie.MasterID)
			{
				return;
			}
		}
		if (_0024b <= 0 || battleActorFacilitie.Config.ID == _0024b)
		{
			battleActorFacilitie.CurrentState._0024WcA(_0024al(), !_0024a);
		}
	}
}
