using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class MultipleRouletteArgs : BaseModuleEventArgs
{
	public EMultipleRouletteFunc eFunc;

	public override void OnReset()
	{
		eFunc = EMultipleRouletteFunc.None;
	}
}
