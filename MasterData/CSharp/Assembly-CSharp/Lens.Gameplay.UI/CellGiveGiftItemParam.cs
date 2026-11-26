using System;
using UnityEngine;

namespace Lens.Gameplay.UI;

public struct CellGiveGiftItemParam
{
	public int itemId;

	public string name;

	public int favourValue;

	public int itemNum;

	public int bFavour;

	public Action<int, RectTransform> callback;
}
