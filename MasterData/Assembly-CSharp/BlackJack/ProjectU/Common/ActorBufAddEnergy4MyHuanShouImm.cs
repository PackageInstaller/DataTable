using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAddEnergy4MyHuanShouImm : ActorBufTriggerable
{
	public ActorBufAddEnergy4MyHuanShouImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		BattleTeamBase battleTeamBase = m_owner._0024cGC();
		BattleActorHuanShou battleActorHuanShou = null;
		foreach (BattleActorBase item in battleTeamBase._0024yHA())
		{
			if (item._0024VgC() == BattleActorType.HuanShou)
			{
				battleActorHuanShou = item as BattleActorHuanShou;
				break;
			}
		}
		if (battleActorHuanShou == null)
		{
			DebugUtility._0024VDb("no huan shou in team");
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

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	private int _0024KJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
