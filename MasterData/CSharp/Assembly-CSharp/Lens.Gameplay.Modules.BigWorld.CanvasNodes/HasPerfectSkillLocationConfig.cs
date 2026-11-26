using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("宠物最佳施法角度是否配置", 0)]
[Category("Entity/宠物")]
public class HasPerfectSkillLocationConfig : ConditionTask
{
	protected override bool OnCheck()
	{
		PetEntity petEntity = entity?.GetEntity<PetEntity>();
		if (petEntity != null && BattleConfigManager.PetSkillPerfectLocationConfig.TryGetValue(petEntity.data.unitPropertyConfig.followId, out var _))
		{
			return true;
		}
		return false;
	}
}
