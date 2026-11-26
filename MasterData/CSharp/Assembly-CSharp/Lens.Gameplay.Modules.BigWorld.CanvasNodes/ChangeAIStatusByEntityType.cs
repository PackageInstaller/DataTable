using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("根据更改AI状态")]
[Name("根据更改AI状态", 0)]
public class ChangeAIStatusByEntityType : ActionTask
{
	[Name("entity类型", 0)]
	public BBParameter<EEntityTypeFilter> entityTypeFilter;

	[Name("是否开启", 0)]
	public BBParameter<bool> isActive;

	protected override string info => "根据更改AI状态";

	protected override void OnExecute()
	{
		foreach (EntityHandle monsterEntity2 in ownerSystem.entity.GetEntity<BattleFieldEntity>().data.monsterEntityList)
		{
			MonsterEntity monsterEntity = monsterEntity2.GetEntity<MonsterEntity>();
			if (monsterEntity.data.aliveState != EEntityAliveState.Alive || ((1 << (int)monsterEntity.data.entityType) & (int)entityTypeFilter.value) <= 0)
			{
				continue;
			}
			BehaviourTreeOwner ai = monsterEntity.ai;
			if (ai != null && ai.isRunning != isActive.value)
			{
				if (isActive.value)
				{
					ai.StartBehaviour();
				}
				else
				{
					ai.StopBehaviour();
				}
			}
		}
		if ((0x800 & (int)entityTypeFilter.value) > 0)
		{
			(EntityManager.ControllingPetEntity?.GetEntity<PetEntity>())?.data.SetIsManualStopBT(!isActive.value);
		}
		EndAction(success: true);
	}
}
