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
		UIUtility.AttachCommonItemIconCtrl(m_item.transform, true, false);
		m_closeBtn.onClick.AddListener(ClosePanel);
	}

	public void ShowRewardPreview(ConfigDataGuildExpeditionBossInfo _1)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		if (_1 == null)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.DropReward, out var _2);
		UIUtility.SetGameObjectChildrenActive(m_itemParent, _2.Count);
		for (int i = 0; i < _2.Count; i++)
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
			commonItemIconUIController.SetItemInfo(_2.get_Item(i), _2.get_Item(i).m_count > 0);
		}
	}

	private void ClosePanel()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
	}
}
