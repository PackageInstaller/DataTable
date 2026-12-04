using UnityEngine;

public class SerializedPropertyAttribute : PropertyAttribute
{
	public string Name { get; private set; }

	public bool IsDirty { get; set; }

	public SerializedPropertyAttribute(string name)
	{
		Name = name;
	}
}
