using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditDropItemGroup : MonoBehaviour
{
	public CommonUIStateController m_stateCtrl;

	public Button m_closeBtn;

	public GameObject m_itemParent;

	public GameObject m_item;

	private void Awake()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_closeBtn = transform.Find("ClickArea").GetComponent<Button>();
		m_itemParent = transform.Find("ItemGroup").gameObject;
		m_item = transform.Find("ItemGroup/Item").gameObject;
		UIUtility.AttachCommonItemIconCtrl(m_item.transform, p2: true, p3: false);
		m_closeBtn.onClick.AddListener(ClosePanel);
	}

	public void ShowRewardPreview(ConfigDataGuildExpeditionBossInfo p1)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		if (p1 == null)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.DropReward, out var p2);
		UIUtility.SetGameObjectChildrenActive(m_itemParent, p2.Count);
		for (int i = 0; i < p2.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = null;
			if (m_itemParent.transform.childCount <= i)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_item);
				gameObject.transform.SetParent(m_itemParent.transform, worldPositionStays: false);
				commonItemIconUIController = gameObject.transform.GetChild(0).GetComponent<CommonItemIconUIController>();
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			else
			{
				commonItemIconUIController = m_itemParent.transform.GetChild(i).transform.GetChild(0).GetComponent<CommonItemIconUIController>();
			}
			commonItemIconUIController.SetItemInfo(p2.get_Item(i), p2.get_Item(i).m_count > 0);
		}
	}

	private void ClosePanel()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
	}
}
