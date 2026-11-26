using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("通过ConfigID选择英雄")]
[Name("通过ConfigID选择英雄", 0)]
public class SelectHeroByConfigID : ActionTask
{
	[Name("ConfigID", 0)]
	public int configID;

	[Name("目标实体", 0)]
	public BBParameter<EntityHandle> targetEntity;

	protected override void OnExecute()
	{
		foreach (EntityHandle allHero in EntityManager.GetAllHeroes())
		{
			if (allHero.entity.data.configId == configID)
			{
				targetEntity.value = allHero;
				break;
			}
		}
		EndAction(success: true);
	}
}
