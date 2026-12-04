using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class NoNameBaseItemViewCell : UILoopCell
{
	[SerializeField]
	private ComItem m_itemView;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (m_itemView == null)
		{
			m_itemView = GetComponent<ComItem>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		if (!(m_itemView == null))
		{
			if (dataList is List<RewardData>)
			{
				RewardData data = (dataList as List<RewardData>).get_Item(index);
				m_itemView.ShowItemView(data, hideName: true);
			}
			else if (dataList is List<ItemInfo>)
			{
				ItemInfo data2 = (dataList as List<ItemInfo>).get_Item(index);
				m_itemView.ShowItemView(data2, hideName: true);
			}
		}
	}
}
