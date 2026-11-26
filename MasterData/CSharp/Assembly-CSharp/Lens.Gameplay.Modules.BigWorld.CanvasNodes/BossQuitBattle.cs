using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("Boss脱战")]
[Name("Boss脱战", 0)]
public class BossQuitBattle : ActionTask
{
	protected override string info => "Boss脱战";

	protected override void OnExecute()
	{
		base.OnExecute();
		if (entity.entity is MonsterEntity monsterEntity)
		{
			ulong uUID = monsterEntity.data.BelongUnit.BelongGroup.UUID;
			EnemyUnitKey key = monsterEntity.data.BelongUnit.Key;
			EntityManager.RemoveEntityWithEntityId(entity.entity.data.entityId);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnBossQuitBattle, VarList.Get() < (int)key.ObjType < key.ObjID < key.ObjIndex);
			AzurWorld.service.entity.WorldCommonInfo.SendWorldCommonInfo(uUID, WorldConst.EWorldSyncCommonInfoKey.EnemyGroupRecreate, value: true);
		}
	}
}
