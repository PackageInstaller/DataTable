using UnityEngine;

namespace Lens.Gameplay.World.Tools;

public abstract class AbsCeilWindow
{
	public Rect position;

	public int windowIndex;

	public abstract void OnCeil_Init();

	public abstract void OnCeil_GUI();
}
