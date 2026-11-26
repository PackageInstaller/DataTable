using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("服务器结果监听")]
[Name("服务器结果监听", 0)]
public class DoCheckServerEnd : ActionTask
{
	[Name("(set)战斗结果", 0)]
	public BBParameter<int> boardFinishType;

	[Name("初始检测", 0)]
	public bool initCheck;

	protected override string info => "服务器结果监听";

	protected override void OnExecute()
	{
		boardFinishType.value = -1;
	}

	private void OnBattleServerActionEnd(EBattlerServerFinishType state)
	{
		boardFinishType.value = (int)state;
		RemoveAction();
		EndAction(success: true);
	}

	private void RemoveAction()
	{
		ownerSystem.entity.GetEntity<BattleFieldEntity>().handler.onServerEndHandler.Remove(OnBattleServerActionEnd);
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
