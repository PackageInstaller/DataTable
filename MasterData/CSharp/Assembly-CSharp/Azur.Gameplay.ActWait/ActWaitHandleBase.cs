using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.ActWait;

public class ActWaitHandleBase : IWaitHandle
{
	protected T GetActWaitHandle<T>() where T : IWaitHandle
	{
		return AzurWorld.actWaitMgr.GetActWaitHandle<T>(this);
	}

	public virtual void OnCreate()
	{
	}

	public virtual void OnInit()
	{
	}

	public virtual void OnUpdate(float deltaTime)
	{
	}

	public virtual void OnDestroy()
	{
	}
}
