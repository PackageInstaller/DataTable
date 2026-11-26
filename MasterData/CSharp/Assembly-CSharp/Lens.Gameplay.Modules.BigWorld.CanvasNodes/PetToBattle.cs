using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("随行宠物战斗状态变更(废弃)")]
[Name("随行宠物战斗状态变更（废弃）", 0)]
public class PetToBattle : ActionTask
{
	[Name("设置战斗模式", 0)]
	public bool isBattle;

	protected override string info => "随行宠物战斗状态变更（正式废弃 仅模拟器使用）";

	protected override void OnExecute()
	{
		if (!Macro.IsBattleSimulator && !Macro.IsLevelSimulator)
		{
			EndAction();
			return;
		}
		List<EntityHandle> allHeroes = EntityManager.GetAllHeroes();
		for (int i = 0; i < allHeroes.Count; i++)
		{
			HeroEntity heroEntity = allHeroes.get_Item(i).GetEntity<HeroEntity>();
			if (allHeroes.get_Item(i).IsValid() && heroEntity.data.petEntity != null && heroEntity.data.petEntity.IsValid())
			{
				if (isBattle)
				{
					heroEntity.data.petEntity.GetEntity<PetEntity>().EnterBattle();
				}
				else
				{
					heroEntity.data.petEntity.GetEntity<PetEntity>().ExitBattle();
				}
			}
		}
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
