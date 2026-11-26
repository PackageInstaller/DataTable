using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayNPCOptimization : BattleDebugAction
{
	public DisplayNPCOptimization()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayNPCOptimization";
		DisplayName = "开启NPC优化";
		ShortCut = KeyCode.F12;
		SubShortCut = KeyCode.LeftAlt;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
	}

	private void SetActive(bool active)
	{
		Macro.OPEN_NPC_OPTIMIZATION = active;
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			Entity entity = allEntity.entity;
			if (entity.data.entityType == EEntityType.NPC)
			{
				if (active)
				{
					(entity as NpcEntity).characterMovement.SetCMovementLod(EcMovementLod.NPC);
				}
				else
				{
					(entity as NpcEntity).characterMovement.SetCMovementLod(EcMovementLod.HighLevel);
				}
			}
			else if (entity.data.entityType == EEntityType.Monster)
			{
				if (active)
				{
					(entity as MonsterEntity).characterMovement.SetCMovementLod(EcMovementLod.NPC);
				}
				else
				{
					(entity as MonsterEntity).characterMovement.SetCMovementLod(EcMovementLod.HighLevel);
				}
			}
		}
	}

	private void Update(float dt)
	{
	}
}
