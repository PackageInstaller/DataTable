using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard")]
[Description("Saves the blackboard variables in the provided key and to be loaded later on")]
public class SaveBlackboard : ActionTask<Blackboard>
{
	[RequiredField]
	public BBParameter<string> saveKey;

	protected override string info => $"Save Blackboard [{saveKey.ToString()}]";

	protected override void OnExecute()
	{
		agent.Save(saveKey.value);
		EndAction();
	}
}
