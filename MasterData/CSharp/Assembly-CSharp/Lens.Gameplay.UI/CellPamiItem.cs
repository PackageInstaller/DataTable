using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellPamiItem : UIModule
{
	private CellIconCircle p_iconCircle;

	private const string RECT_CELL_ICON_CIRCLE = "rectCellIconCircle";

	public override void Created()
	{
		p_iconCircle = AddModule<CellIconCircle, GameObject>(this, bind.GetComponent<RectTransform>("rectCellIconCircle").gameObject);
	}

	public void Refresh(List<int> reward, bool isClaimed)
	{
		if (reward != null && reward.Count >= 3)
		{
			int type = reward.get_Item(0);
			int id = reward.get_Item(1);
			int num = reward.get_Item(2);
			CellIconCircle.CellIconCircleParams param = new CellIconCircle.CellIconCircleParams
			{
				itemNumTxt = num.ToString(),
				state = (isClaimed ? CellIconCircle.STATE.CLAIMED : CellIconCircle.STATE.CLAIMABLE),
				noTip = true
			};
			p_iconCircle.SetGeneralContent(type, id, param);
		}
	}
}
