using System;
using System.Diagnostics;

namespace Sirenix.OdinInspector.ColoredBoxGroup;

[Conditional("UNITY_EDITOR")]
[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = true)]
public class ColoredBoxGroupAttribute : BoxGroupAttribute
{
	public readonly float R;

	public readonly float G;

	public readonly float B;

	public readonly float A;

	public readonly bool BoldLabel;

	public readonly int MarginTop;

	public readonly int MarginBottom;

	public ColoredBoxGroupAttribute(string group, float r = 0f, float g = 0f, float b = 0f, float a = 1f, int marginTop = 0, int marginBottom = 0, bool showLabel = true, bool centerLabel = false, bool boldLabel = false, float order = 0f)
		: base(group, showLabel, centerLabel, order)
	{
		R = r;
		G = g;
		B = b;
		A = a;
		MarginTop = marginTop;
		MarginBottom = marginBottom;
		BoldLabel = boldLabel;
	}

	public ColoredBoxGroupAttribute(string group, string label, float r = 0f, float g = 0f, float b = 0f, float a = 1f, int marginTop = 0, int marginBottom = 0, bool showLabel = true, bool centerLabel = false, bool boldLabel = false, float order = 0f)
		: base(group, showLabel, centerLabel, order)
	{
		R = r;
		G = g;
		B = b;
		A = a;
		MarginTop = marginTop;
		MarginBottom = marginBottom;
		LabelText = label;
		BoldLabel = boldLabel;
	}
}
