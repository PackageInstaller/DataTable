using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class BackpackWarehouseItemView : MonoBehaviour
{
	public MonoBackpackWarehouseItem monoData;

	public EBackPackItemType eBackPackItemType;

	public int itemId;

	private ComItem m_baseItemView;

	public void Init()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBackpackWarehouseItem>();
		}
		if (m_baseItemView == null)
		{
			m_baseItemView = monoData.transItem.GetComponent<ComItem>();
			m_baseItemView.SetClickItemAction(() =>
			{
			});
		}
		UIUtils.SetActive(monoData.transItem.gameObject, flag: false);
	}

	public void InitData(EBackPackItemType eBackPackItemType, int itemId, long count)
	{
		this.eBackPackItemType = eBackPackItemType;
		this.itemId = itemId;
		if (itemId == 0)
		{
			UIUtils.SetActive(monoData.transItem.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.transItem.gameObject, flag: true);
		if (m_baseItemView != null)
		{
			m_baseItemView.ShowItemView(itemId, count, hideName: true);
		}
	}
}
