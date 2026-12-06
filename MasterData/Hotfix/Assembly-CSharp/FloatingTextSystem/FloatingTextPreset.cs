using System;
using UnityEngine;

namespace FloatingTextSystem;

[Serializable]
public class FloatingTextPreset
{
	public string id = Guid.NewGuid().ToString();

	public string name = "New Preset";

	[Header("Style")]
	public Font font;

	public Color textColor = Color.white;

	public bool useOutline = true;

	public Color outlineColor = Color.black;

	[Range(0f, 10f)]
	public float outlineWidth = 1f;

	public FloatingTextPreset MIAONEDPMMA()
	{
		return new FloatingTextPreset
		{
			id = Guid.NewGuid().ToString(),
			name = name + "_Copy",
			font = font,
			textColor = textColor,
			useOutline = useOutline,
			outlineColor = outlineColor,
			outlineWidth = outlineWidth
		};
	}
}
