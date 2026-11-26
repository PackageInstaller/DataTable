using Lens.Gameplay.Modules.Azur;

namespace Gameplay.Modules.HomeDorm;

public abstract class BaseHomeDormPlayCtrl
{
	public bool isStart { get; private set; }

	public virtual void StartPlay()
	{
		isStart = true;
	}

	public virtual void EndPlay()
	{
		isStart = false;
		AzurWorld.HomeDormPlayMgr.RemoveDormPlayCtrl(GetType());
	}
}
