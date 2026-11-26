using Azur.Gameplay.Task;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.ActWait;

public class ActWaitQueEnd
{
	public EDialogType dialogType;

	public virtual void Clear()
	{
		dialogType = EDialogType.None;
	}

	public virtual void Execute()
	{
		AzurWorld.actWaitMgr.ShowDialogType(dialogType);
	}
}
