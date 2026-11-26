using Lens.Gameplay.UI.EndingSelection;

namespace Lens.Gameplay.UI;

public class ModuleEndingCardList_Qiandai : ModuleEndingCardListBase
{
	public override void Created()
	{
		InitializeCards<CellEndingCard_Qiandai>();
	}
}
