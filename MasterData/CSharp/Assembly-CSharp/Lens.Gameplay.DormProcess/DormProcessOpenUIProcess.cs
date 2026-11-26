using Azur.Gameplay.Core;

namespace Lens.Gameplay.DormProcess;

public class DormProcessOpenUIProcess : DormProcessProcess
{
	public override void OnReset()
	{
		base.OnReset();
	}

	protected override void OnStart(VarList args = null)
	{
		state = EDormProcessProcessState.Ready;
	}

	private void OnLoadComplete(bool isOpen)
	{
		state = EDormProcessProcessState.Ready;
	}

	public void CloseUI()
	{
		state = EDormProcessProcessState.Complete;
	}

	private void OnDialogWindowClosed()
	{
		state = EDormProcessProcessState.Complete;
	}
}
