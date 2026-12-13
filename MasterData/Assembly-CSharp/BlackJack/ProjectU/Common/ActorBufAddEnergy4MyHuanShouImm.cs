using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAddEnergy4MyHuanShouImm : ActorBufTriggerable
{
	public ActorBufAddEnergy4MyHuanShouImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		BattleTeamBase battleTeamBase = m_owner._0024KbC();
		BattleActorHuanShou battleActorHuanShou = null;
		foreach (BattleActorBase item in battleTeamBase._0024MHA())
		{
			if (item._0024ebC() == BattleActorType.HuanShou)
			{
				battleActorHuanShou = item as BattleActorHuanShou;
				break;
			}
		}
		if (battleActorHuanShou == null)
		{
			DebugUtility._0024Odb("no huan shou in team");
			return;
		}
		int num = _0024KJ();
		if (num > 0)
		{
			battleActorHuanShou._0024Lj(num);
		}
		else
		{
			battleActorHuanShou._0024lj(-num);
		}
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	private int _0024KJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
