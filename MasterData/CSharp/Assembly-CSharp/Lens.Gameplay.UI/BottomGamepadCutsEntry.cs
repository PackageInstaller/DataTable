using System;
using UnityEngine;

namespace Lens.Gameplay.UI;

[Serializable]
public struct BottomGamepadCutsEntry
{
	public bool enableBg;

	public Color bgColor;

	public Vector2 anchorOffset;

	public string[] cutNames;
}
