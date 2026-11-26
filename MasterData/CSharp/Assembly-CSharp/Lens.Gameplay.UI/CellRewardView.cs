using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRewardView : UIModule
{
	private CellIconCircle iconCircle;

	private const string rectCellIconCircle = "rectCellIconCircle";

	public override void Created()
	{
		iconCircle = AddModule<CellIconCircle, GameObject>(this, bind.GetComponent<RectTransform>("rectCellIconCircle").gameObject);
	}

	public override void OnOpen()
	{
	}

	public override void Destroy()
	{
	}

	public void Refresh(int _itemType, int _itemId)
	{
		iconCircle.SetGeneralContent(_itemType, _itemId, new CellIconCircle.CellIconCircleParams());
	}
}
