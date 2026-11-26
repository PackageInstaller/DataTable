using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class CellPetGetGene : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "cellPetGetGene";
	}

	public void Init(string skillName, int geneId, int rarity, int genePos = -1)
	{
		scriptObject.DoAction("refreshInfo", skillName, geneId, rarity, genePos);
	}

	public void AddAction(Action action)
	{
		scriptObject.DoAction("addAction", action);
	}
}
