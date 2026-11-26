namespace Gameplay.World.Units.World.RenderersEffect;

public class DissolveExecuteData : ExecuteData
{
	public bool isShow;

	public float delaySolveTime;

	protected override void OnClear()
	{
		isShow = false;
		delaySolveTime = 0f;
	}
}
