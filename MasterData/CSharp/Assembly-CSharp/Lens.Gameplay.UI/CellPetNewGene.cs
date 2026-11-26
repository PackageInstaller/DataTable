using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class CellPetNewGene : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "cellPetNewGene";
	}

	public void RefreshDataWithSkillId(int skillId)
	{
		scriptObject.DoAction("refreshDataWithSkillId", skillId);
	}

	public void RefreshDataWithSkillId(int skillId, bool isRemoved)
	{
		scriptObject.DoAction("refreshDataWithSkillId", skillId, isRemoved, LuaCallMode.Self);
	}

	public void ShowTipBubbleWithCurrentInfo(int bubbleDir)
	{
		scriptObject.DoAction("showTipBubbleWithCurrentInfo", bubbleDir);
	}
}
