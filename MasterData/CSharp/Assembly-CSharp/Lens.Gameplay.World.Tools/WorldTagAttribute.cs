using System;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

[AttributeUsage(AttributeTargets.Field)]
public class WorldTagAttribute : Attribute
{
	public string name;

	public Color color;

	public string explain;

	public WorldTagAttribute(string name, Color color, string explain)
	{
		this.name = name;
		this.explain = explain;
		this.color = color;
	}

	public WorldTagAttribute(string name, string strColor, string explain)
	{
		this.name = name;
		this.explain = explain;
		ColorUtility.TryParseHtmlString(strColor, out color);
	}

	public WorldTagAttribute(string explain, string color)
		: this(explain, color, explain)
	{
	}

	public WorldTagAttribute(string explain)
		: this(explain, Color.red, explain)
	{
	}
}
