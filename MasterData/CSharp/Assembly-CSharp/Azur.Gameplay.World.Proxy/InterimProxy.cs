using Azur.Gameplay.Core;

namespace Azur.Gameplay.World.Proxy;

public class InterimProxy : SceneProxy
{
	protected override void OnCreate()
	{
		base.OnCreate();
	}

	protected override void OnDispose(VarList varList)
	{
		base.OnDispose(varList);
	}

	protected override void OnScenePrepared(VarList args)
	{
		base.OnScenePrepared(args);
	}

	protected override void OnStart()
	{
	}

	private void PlayStory()
	{
	}

	private void OnPlayerCustomData(int errorcode, object msgdata)
	{
	}
}
