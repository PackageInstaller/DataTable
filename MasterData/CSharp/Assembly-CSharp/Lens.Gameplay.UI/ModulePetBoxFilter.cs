using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class ModulePetBoxFilter : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "modulePetBoxFilter";
	}

	public void InitPetBoxFilterModule(PetBoxFilterEntrance entrance, Action<int> onSelectCallback)
	{
		if (scriptObject != null)
		{
			scriptObject.DoAction("initPetBoxFilterModule", (int)entrance, onSelectCallback);
		}
	}

	public void ChangeIndexOutside(int index)
	{
		if (scriptObject != null)
		{
			scriptObject.DoAction("changeIndexOutside", index);
		}
	}
}
