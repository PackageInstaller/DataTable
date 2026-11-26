using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public struct ColorfulData
{
	public Color colorRgb1;

	public Color colorRgb2;

	public Color flowColor;

	public Color tintColor;

	public Vector3 colorHsv;

	public Texture texture;

	public float tintRange;

	public float rimPower;
}
