using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard/Dictionaries")]
public class GetDictionaryElement<T> : ActionTask
{
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<Dictionary<string, T>> dictionary;

	public BBParameter<string> key;

	[BlackboardOnly]
	public BBParameter<T> saveAs;

	protected override string info => $"{saveAs} = {dictionary}[{key}]";

	protected override void OnExecute()
	{
		if (dictionary.value == null)
		{
			EndAction(success: false);
			return;
		}
		saveAs.value = dictionary.value.get_Item(key.value);
		EndAction();
	}
}
