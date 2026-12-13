using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSummonBeastConfirm : ModeBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		if (Grid2D._0024ZEb(_1.TargetGrid, Grid2D.Null))
		{
			Debug.LogError("当前选择的召唤幻兽目标格子为null");
		}
		else if (!BattleHelper._0024rUb(_1.ActiveControllerId, _1.ActiveHuanShouId, _1.TargetGrid))
		{
			Debug.LogError("召唤幻兽目标格子无效");
		}
		else if (!Grid2D._0024afb(_1.TargetGrid, _1))
		{
			_1.StartSummonBeast();
		}
	}
}
