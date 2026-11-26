using System;

namespace UnityEngine.Rendering.Azur;

[AttributeUsage(AttributeTargets.Field)]
public class CustomEnumAttribute : PropertyAttribute
{
	public string Text { get; }

	public string Name { get; }

	public string[] Strs0 { get; }

	public string[] Strs1 { get; }

	public string[] Strs2 { get; }

	public string[] Strs3 { get; }

	public CustomEnumAttribute(string name, string text, string[] strs0, string[] strs1, string[] strs2, string[] strs3)
	{
		Text = text;
		Name = name;
		Strs0 = strs0;
		Strs1 = strs1;
		Strs2 = strs2;
		Strs3 = strs3;
	}

	public CustomEnumAttribute(string name, string text, string[] strs0, string[] strs1)
		: this(name, text, strs0, strs1, new string[0], new string[0])
	{
	}

	public CustomEnumAttribute(string name, string text, string[] strs0, string[] strs1, string[] strs2)
		: this(name, text, strs0, strs1, strs2, new string[0])
	{
	}
}
