public class CannotDestroyBlockBreakData : BattlePerformData
{
	public MapGridItemCtrl Grid;

	public CannotDestroyBlockBreakData()
	{
		HadDuration = true;
	}

	public override void OnPerform()
	{
		if (Grid.block == null)
		{
			HadDuration = false;
			return;
		}
		Grid.CannotDestroyBlockBroken();
		WMTimer.Delay(2f, () =>
		{
			HadDuration = false;
		});
	}

	public override void Clear()
	{
		base.Clear();
		Grid = null;
		HadDuration = true;
	}
}
