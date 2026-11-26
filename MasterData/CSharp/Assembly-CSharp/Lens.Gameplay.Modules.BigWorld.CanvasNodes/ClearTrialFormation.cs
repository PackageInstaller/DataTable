using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("清理临时编队")]
[Name("清理临时编队", 0)]
public class ClearTrialFormation : ActionTask
{
	public BBParameter<int> mid;

	protected override string info => "清理临时编队";

	protected override void OnExecute()
	{
		AzurWorld.formationMgr.ClearAllTemporaryFormations();
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
