public class WMBaseScene : HotBehaviour
{
	public WMSceneData sceneData;

	public virtual void OnSceneCreated()
	{
	}

	public virtual void OnSceneForwarded()
	{
	}

	public virtual void OnSceneWillDestroy()
	{
	}

	public virtual void OnSceneWillReturn(CallBackBool allow)
	{
		allow(value: true);
	}

	public virtual void OnSceneWillLeave(CallBackBool allow)
	{
		allow(value: true);
	}

	public virtual void OnSceneHideAnimFinish()
	{
	}
}
