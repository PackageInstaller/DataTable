using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime;

[Serializable]
public class VariableSerializationData
{
	[SerializedField]
	public List<int> variableStartIndex = new List<int>();

	[SerializedField]
	public string JSONSerialization = string.Empty;

	[SerializedField]
	public FieldSerializationData fieldSerializationData = new FieldSerializationData();
}
