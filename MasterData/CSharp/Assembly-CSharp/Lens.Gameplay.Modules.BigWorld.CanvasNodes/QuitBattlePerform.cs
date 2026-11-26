using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("World/随机事件")]
[Name("从打架状态中恢复", 0)]
[Description("归巢结束后恢复部分打架改变的状态")]
public class QuitBattlePerform : ActionTask
{
	[Name("目标entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	protected override void OnExecute()
	{
		Entity entity = base.entity.entity;
		if (targetEntity.value.entity != null)
		{
			entity = targetEntity.value.entity.entity;
		}
		if (entity != null)
		{
			BaseData data = entity.data;
			if (data != null && data.gameplayTagContainer != null && entity.data.gameplayTagContainer.HasTag("Monster.QuitBattlePerform") && entity is MonsterEntity monsterEntity && monsterEntity.data.BelongGroup.CurrentEnemyState != EWorldEnemyState.Battle && monsterEntity.data.BelongGroup.CurrentEnemyState != EWorldEnemyState.EnteringBattle)
			{
				WorldHelper.WorldEnemyReset(monsterEntity.data.BelongGroup);
			}
		}
		EndAction();
	}
}
