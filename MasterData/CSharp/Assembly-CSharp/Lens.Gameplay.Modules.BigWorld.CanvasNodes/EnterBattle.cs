using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("进入战斗")]
[Name("进入战斗", 0)]
public class EnterBattle : ActionTask
{
	private EntityHandle m_battleFieldEntity;

	protected override string info => "刚进入战斗，还没开始战斗";

	protected override void OnExecute()
	{
		BattleFieldEntity battleFieldEntity = ownerSystem.entity.GetEntity<BattleFieldEntity>();
		battleFieldEntity.SetFieldState(EBattleFieldState.EnterState);
		battleFieldEntity.OnEnterBattle();
		ExternalManager.DispatchEvent(EExternalEventType.BattleEnter);
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
