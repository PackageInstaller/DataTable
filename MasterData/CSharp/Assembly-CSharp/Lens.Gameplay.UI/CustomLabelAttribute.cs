using UnityEngine;

namespace Lens.Gameplay.UI;

public class CustomLabelAttribute : PropertyAttribute
{
	public string label;

	public CustomLabelAttribute(string label)
	{
		this.label = label;
	}
}
