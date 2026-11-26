using System;
using UnityEngine;

namespace Lens.Gameplay.UI;

[Serializable]
public struct BottomGamepadCutsConfig
{
	public bool enableBg;

	public Color bgColor;

	public Vector2 anchorOffset;

	public float spacing;

	public BottomGamepadCutsInfo[] infos;
}
