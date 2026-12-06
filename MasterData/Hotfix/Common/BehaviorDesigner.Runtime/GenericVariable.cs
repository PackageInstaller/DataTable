using System;

namespace BehaviorDesigner.Runtime;

[Serializable]
public class GenericVariable
{
	[SerializedField]
	public string type = "SharedString";

	[SerializedField]
	public SharedVariable value;

	public GenericVariable()
	{
		value = Activator.CreateInstance(TaskUtility.GetTypeWithinAssembly("BehaviorDesigner.Runtime.SharedString")) as SharedVariable;
	}
}
