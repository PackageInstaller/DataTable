using System;
using Azur.Gameplay.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class ItemHandler : AliveHandler
{
	public event Action<int> onStateEnterHandler;

	public event Action<int> onStateExitHandler;

	public event Action<VarList> onPuzzleDamageHandler;

	public void InvokeOnStateEnterHandler(int index)
	{
		onStateEnterHandler?.Invoke(index);
	}

	public void InvokeOnStateExitHandler(int index)
	{
		onStateExitHandler?.Invoke(index);
	}

	public void InvokeOnPuzzleDamageHandler(VarList varList)
	{
		onPuzzleDamageHandler?.Invoke(varList);
	}

	public override void OnReset()
	{
		base.OnReset();
		onStateEnterHandler = null;
		onStateExitHandler = null;
		onPuzzleDamageHandler = null;
	}
}
