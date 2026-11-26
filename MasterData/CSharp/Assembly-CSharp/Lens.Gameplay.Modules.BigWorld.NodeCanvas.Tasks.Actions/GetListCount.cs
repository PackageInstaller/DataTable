using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard/Lists")]
public class GetListCount : ActionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<IList> targetList;

	[BlackboardOnly]
	public BBParameter<int> saveAs;

	protected override string info => $"{saveAs} = {targetList}.Count";

	protected override void OnExecute()
	{
		saveAs.value = targetList.value.Count;
		EndAction(success: true);
	}
}
