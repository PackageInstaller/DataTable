using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBottomGamepadCutParam
{
	public EPageBottomGamepadCutsPos cutPos;

	public Vector2 anchorOffset;

	public bool keepLastOffset;

	public List<CellBottomGamepadCutParam> cellParams;

	public bool enableBg;

	public Color bgColor;
}
