using System;

namespace UnityEngine.Rendering.Azur;

[AttributeUsage(AttributeTargets.Field)]
public class WeatherHelpBoxAttribute : PropertyAttribute
{
	public string Text { get; }

	public Rect Rect { get; }

	public string Name { get; }

	public WeatherHelpBoxAttribute(string name, string text, float x, float y, float width, float height)
	{
		Text = text;
		Name = name;
		Rect = new Rect(x, y, width, height);
	}

	public WeatherHelpBoxAttribute(string name, string text, float x, float y)
		: this(name, text, x, y, 1f, 1f)
	{
	}

	public WeatherHelpBoxAttribute(string name, string text)
		: this(name, text, 0f, 0f, 1f, 1f)
	{
	}
}
