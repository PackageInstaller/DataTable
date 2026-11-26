using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public struct AnimationRuntimeBakedData
{
	public Vector3 position;

	public Vector3 scale;

	public Color colorTop;

	public Color colorBottom;

	public float alpha;

	public float flash;

	public float time;

	public Color darkenColor;

	public Vector4 sweepColor;

	public float sweepValue;

	public float sweepWidth;

	public float sweepInterval;

	public Vector4 mainColor;

	public Quaternion quaternion;
}
