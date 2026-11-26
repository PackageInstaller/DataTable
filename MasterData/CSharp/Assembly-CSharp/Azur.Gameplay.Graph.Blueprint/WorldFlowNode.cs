namespace Azur.Gameplay.Graph.Blueprint;

public abstract class WorldFlowNode : WorldFlowNodeBase
{
	public sealed override void OnGraphStarted()
	{
		base.OnGraphStarted();
	}

	public sealed override void OnGraphStoped()
	{
		base.OnGraphStoped();
	}

	public sealed override void OnGraphPaused()
	{
		base.OnGraphPaused();
	}

	public sealed override void OnGraphUnpaused()
	{
		base.OnGraphUnpaused();
	}
}
