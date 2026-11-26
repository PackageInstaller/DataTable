using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public abstract class HomeStoreModuleBase
{
	public virtual void OnInit()
	{
	}

	public virtual void OnSyncHomeStore(SCHomeSync data)
	{
	}

	public abstract void OnClear();
}
