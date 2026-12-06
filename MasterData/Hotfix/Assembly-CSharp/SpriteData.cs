using System;
using UnityEngine;

[Serializable]
public struct SpriteData
{
	public bool useLightColor;

	public bool useRotation;

	public int index;

	public Rect block;

	public float scale;

	[Range(-1.5f, 1f)]
	public float offset;

	[ColorUsage(true, true)]
	public Color color;
}
