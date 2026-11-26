using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleNestGeneInfoList : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "modulePetGeneSkillsNestCoopTips";
	}

	public void Init(LuaTable table)
	{
		scriptObject.DoAction("Init", table);
	}
}
