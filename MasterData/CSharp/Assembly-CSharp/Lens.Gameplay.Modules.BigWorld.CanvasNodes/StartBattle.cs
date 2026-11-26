using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("开始战斗")]
[Name("开始战斗", 0)]
public class StartBattle : ActionTask
{
	private IFieldState iFieldState;

	protected override string info => "开始战斗";

	protected override void OnExecute()
	{
		ExternalManager.DispatchEvent(EExternalEventType.BattleStart);
		iFieldState = entity.GetEntity<BattleFieldEntity>();
		iFieldState.OnStartBattle();
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
