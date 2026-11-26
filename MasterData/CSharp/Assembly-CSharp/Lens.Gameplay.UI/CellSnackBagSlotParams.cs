using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellSnackBagSlotParams : UIOptions
{
	public int slotId;

	public int roleType;

	public Vector2 slotPosition;

	public int bagType;

	public override void OnReset()
	{
		base.OnReset();
	}
}
