using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("激活当前主控的PetAI")]
[Name("激活当前主控的PetAI", 0)]
public class OperateHeroPetAI : ActionTask
{
	protected override string info => "激活当前主控的PetAI";

	protected override void OnExecute()
	{
		List<EntityHandle> allHeroes = EntityManager.GetAllHeroes();
		for (int i = 0; i < allHeroes.Count; i++)
		{
			if (!allHeroes.get_Item(i).IsValid())
			{
				HeroEntity heroEntity = allHeroes.get_Item(i).GetEntity<HeroEntity>();
				if (heroEntity.data.entityId == EntityManager.ControllingHeroEntity.entity.data.entityId && heroEntity.data.petEntity != null && heroEntity.data.petEntity.IsValid())
				{
					heroEntity.data.petEntity.GetEntity<PetEntity>().ResumeAI();
				}
			}
		}
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
