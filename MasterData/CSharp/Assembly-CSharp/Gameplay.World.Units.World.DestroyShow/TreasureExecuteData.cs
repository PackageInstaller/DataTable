namespace Gameplay.World.Units.World.DestroyShow;

public class TreasureExecuteData : ExecuteData
{
	public string effectName;

	protected override void Clear()
	{
		effectName = string.Empty;
	}
}
