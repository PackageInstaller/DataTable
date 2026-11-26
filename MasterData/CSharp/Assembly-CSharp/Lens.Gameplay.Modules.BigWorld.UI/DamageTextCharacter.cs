using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DamageTextCharacter : IClass
{
	public DamageTextCharacterType characterType;

	public int uvIndex;

	public int rampUvIndex;

	public Vector4 uv;

	public Matrix4x4 matrix;

	public float alpha;

	public float spaceX;

	public int useRamp;

	public int useSamllTex;

	public Vector4 mainColor;

	public float flash;

	public Vector4 sweepColor;

	public Vector4 darkenColor;

	public float sweepValue;

	public float sweepWidth;

	public float sweepInterval;

	public Color colorTop;

	public Color colorBot;

	public Vector3 offset;

	public Vector4 rampUV;

	public Vector3 sizeScale;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		offset = Vector3.zero;
		useRamp = 0;
		mainColor = Color.white;
		useSamllTex = 0;
	}
}
