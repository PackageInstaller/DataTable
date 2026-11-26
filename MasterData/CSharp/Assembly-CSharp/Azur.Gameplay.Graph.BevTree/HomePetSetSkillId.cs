using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("设置家园技能id", 0)]
[Description("设置家园技能id")]
public class HomePetSetSkillId : HomeOneBaseAction
{
	public BBParameter<int> skillId;

	public int targetSkillId;

	protected override bool OnPlay()
	{
		skillId.SetValue(targetSkillId);
		return true;
	}
}
