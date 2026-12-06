using System;

namespace BehaviorDesigner.Runtime;

[Serializable]
public class NamedVariable : GenericVariable
{
	[SerializedField]
	public string name = string.Empty;
}
