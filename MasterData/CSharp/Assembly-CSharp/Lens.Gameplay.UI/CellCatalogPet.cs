using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class CellCatalogPet : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "cellCatalogPet";
	}

	public void SetDataContent(int petId, bool isSelected, bool hideRedDot)
	{
		scriptObject.DoAction("setDataContent", petId, isSelected, hideRedDot, LuaCallMode.Self);
	}
}
