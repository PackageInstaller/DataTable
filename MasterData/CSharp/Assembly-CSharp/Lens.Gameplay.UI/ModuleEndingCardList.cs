using Lens.Gameplay.UI.EndingSelection;

namespace Lens.Gameplay.UI;

public class ModuleEndingCardList : ModuleEndingCardListBase
{
	public override void Created()
	{
		InitializeCards<CellEndingCard>();
	}
}
