using System;
using UnityEngine;

namespace Lens.Gameplay.UI;

[Serializable]
public struct BottomGamepadCutsGroupOverride
{
	public string targetGroupName;

	public bool overrideEnableBg;

	public bool enableBg;

	public bool overrideBgColor;

	public Color bgColor;

	public bool overrideAnchorOffset;

	public Vector2 anchorOffset;
}
