using UnityEngine;

namespace CSnap.Performance;

public class LabelAttribute : PropertyAttribute
{
	public string Label { get; }

	public LabelAttribute(string label)
	{
		Label = label;
	}
}
