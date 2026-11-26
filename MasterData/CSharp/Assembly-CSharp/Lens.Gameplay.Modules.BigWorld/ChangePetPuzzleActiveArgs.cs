using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class ChangePetPuzzleActiveArgs : BaseEventArgs, ITransmitArgs
{
	public bool show;

	public List<int> puzzleAttrs;

	public override void OnReset()
	{
	}
}
