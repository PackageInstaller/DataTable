public class WorldCameraRouterArray : MonoBehaviourArray<WorldCameraRouter>
{
	public int initRouter;

	public WorldCameraRouter[] Routers => array;

	protected override void Init()
	{
	}

	protected override void Term()
	{
	}
}
