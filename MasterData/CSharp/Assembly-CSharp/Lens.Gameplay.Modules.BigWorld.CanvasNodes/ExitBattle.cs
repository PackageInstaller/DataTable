using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("退出战斗")]
[Name("退出战斗", 0)]
public class ExitBattle : ActionTask
{
	public BBParameter<int> finishType;

	[Name("是否是模拟器退出", 0)]
	public bool isDebug;

	protected override string info => "退出战斗";

	protected override void OnExecute()
	{
		base.OnExecute();
		BattleFieldEntity battleFieldEntity = ownerSystem.entity.GetEntity<BattleFieldEntity>();
		using (ExitBattleTriggerParams exitBattleTriggerParams = ClassManager.Get<ExitBattleTriggerParams>())
		{
			exitBattleTriggerParams.fieldEntityId = battleFieldEntity.data.entityId;
			exitBattleTriggerParams.exitBattleType = (EBattlerServerFinishType)finishType.value;
			SmartTriggerManager.Trigger(ETriggerType.ExitBattle, exitBattleTriggerParams);
		}
		battleFieldEntity.OnExitBattle();
		ServerBattleFinishEventArgs e = ClassManager.Get<ServerBattleFinishEventArgs>();
		e.finishType = (EBattlerServerFinishType)finishType.value;
		if (isDebug)
		{
			List<EntityHandle> monsterEntityList = battleFieldEntity.data.monsterEntityList;
			for (int num = monsterEntityList.Count - 1; num >= 0; num--)
			{
				EntityManager.RemoveImmediateEntityWithEntityId(monsterEntityList.get_Item(num).entity.data.entityId);
			}
		}
		else
		{
			ExternalManager.DispatchEvent(EExternalEventType.BattleExit, e);
		}
		ClassManager.Free(e);
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
