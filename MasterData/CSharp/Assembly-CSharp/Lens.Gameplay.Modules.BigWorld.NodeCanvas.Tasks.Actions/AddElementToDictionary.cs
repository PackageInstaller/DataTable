using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard/Dictionaries")]
public class AddElementToDictionary<T> : ActionTask
{
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<Dictionary<string, T>> dictionary;

	public BBParameter<string> key;

	public BBParameter<T> value;

	protected override string info => $"{dictionary}[{key}] = {value}";

	protected override void OnExecute()
	{
		if (dictionary.value == null)
		{
			EndAction(success: false);
			return;
		}
		dictionary.value.set_Item(key.value, value.value);
		EndAction();
	}
}
