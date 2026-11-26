using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("初始化奇波的bluePlayer和tower")]
[Name("初始化奇波的bluePlayer", 0)]
public class InitKiBoPlayer : ActionTask
{
	protected override string info => "初始化奇波的bluePlayer";

	protected override void OnExecute()
	{
		KiBoFieldEntity kiBoFieldEntity = entity.GetEntity<KiBoFieldEntity>();
		kiBoFieldEntity.data.bluePlayer = EntityManager.MainPlayer;
		PlayerEntity playerEntity = kiBoFieldEntity.data.bluePlayer.GetEntity<PlayerEntity>();
		playerEntity.data.SetPlayerCamp(ECampType.Blue);
		playerEntity.RefreshShellNameWithCampType();
		playerEntity.RefreshTransformParent();
		playerEntity.RefreshSkillCoolDown();
		playerEntity.AddSystem(ClassManager.Get<KiBoPlayerSkillEffectSystem>());
		List<EntityHandle> list = new List<EntityHandle>();
		EntityManager.GetKiBoList(list, EEntityType.BaseTower);
		foreach (EntityHandle item in list)
		{
			if (item.entity.data.campType == ECampType.Red)
			{
				kiBoFieldEntity.data.redBaseTower = item;
			}
			else if (item.entity.data.campType == ECampType.Blue)
			{
				kiBoFieldEntity.data.blueBaseTower = item;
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
