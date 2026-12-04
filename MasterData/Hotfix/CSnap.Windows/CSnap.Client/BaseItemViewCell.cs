using System.Collections;
using System.Collections.Generic;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class BaseItemViewCell : AUILoopCell
{
	[SerializeField]
	private ComItem m_itemView;

	[SerializeField]
	private GameObject hasGet;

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
				m_itemView.ShowItemView(data);
				SetHasGetActive((int)data.id);
			}
			else if (dataList is List<ItemInfo>)
			{
				ItemInfo itemInfo = (dataList as List<ItemInfo>).get_Item(index);
				m_itemView.ShowItemView(itemInfo);
				SetHasGetActive((int)itemInfo.id);
			}
			else
			{
				SetHasGetActive(0);
			}
		}
	}

	public void SetHasGetActive(int itemId)
	{
		if (!(hasGet == null))
		{
			if (itemId <= 0)
			{
				UIUtils.SetActive(hasGet, flag: false);
			}
			else
			{
				hasGet.SetActive(ModelFacade4All.GetModel<ModelItem>().CheckHaveImportantItem(itemId));
			}
		}
	}
}
