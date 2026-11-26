using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard/Lists")]
public class ClearList : ActionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<IList> targetList;

	protected override string info => $"Clear List {targetList}";

	protected override void OnExecute()
	{
		targetList.value.Clear();
		EndAction(success: true);
	}
}
