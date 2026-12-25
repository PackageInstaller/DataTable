using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSummonBeastConfirm : ModeBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		if (Grid2D._0024hFb(p1.TargetGrid, Grid2D.Null))
		{
			Debug.LogError("当前选择的召唤幻兽目标格子为null");
		}
		else if (!BattleHelper._0024dVb(p1.ActiveControllerId, p1.ActiveHuanShouId, p1.TargetGrid))
		{
			Debug.LogError("召唤幻兽目标格子无效");
		}
		else if (!Grid2D._0024HFb(p1.TargetGrid, p2))
		{
			p1.StartSummonBeast();
		}
	}
}
