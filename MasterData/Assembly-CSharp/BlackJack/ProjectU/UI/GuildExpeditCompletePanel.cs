using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditCompletePanel : MonoBehaviour
{
	private List<BagItem> m_lastItems;

	private CommonUIStateController m_stateCtrl;

	private Button m_closeBtn;

	private Transform m_itemParent;

	private void Awake()
	{
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_closeBtn = transform.Find("Detail/ClickButton").GetComponent<Button>();
		m_itemParent = transform.Find("Detail/ItemListScrollView/Viewport/Content");
		m_closeBtn.onClick.AddListener(OnCloseBtnClick);
	}

	public void ShowCompleteInfo(ConfigDataGuildExpeditionBossInfo p1, List<BagItem> p2)
	{
		transform.SetActiveSafely(p2: true);
		if (p1 == null || !(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024oyd() == null)
		{
			return;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = projectUPlayerContext.GamePlayer._0024oyd()._0024mBC()._0024VbC(p1.ID);
		if (iLBExpeditionBossBase == null)
		{
			return;
		}
		m_closeBtn.interactable = false;
		m_stateCtrl.SetToUIStateExtra(iLBExpeditionBossBase._0024ObC() ? "Success" : "Fail", p2: false, p3: true, OnStateFinished);
		m_lastItems = p2;
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemParent.gameObject, 0);
		if (p2 != null)
		{
			for (int i = 0; i < p2.Count; i++)
			{
				CommonItemIconUIController commonItemIconUIController = ((m_itemParent.childCount <= i) ? UIUtility.AttachCommonItemIconCtrl(m_itemParent, p2: true, p3: true) : m_itemParent.GetChild(i).GetComponent<CommonItemIconUIController>());
				commonItemIconUIController.SetItemInfo(p2.get_Item(i), p2.get_Item(i).m_count > 0);
			}
		}
	}

	private void OnCloseBtnClick()
	{
		transform.SetActiveSafely(p2: false);
	}

	private bool IsSameItemList(List<BagItem> p1)
	{
		if (m_lastItems == null || p1 == null)
		{
			return false;
		}
		return GuildNetworkUtil.IsSameIEnumerables(m_lastItems, p1, (BagItem item) => !p1.Contains(item), (BagItem item) => !m_lastItems.Contains(item));
	}

	private void OnStateFinished(bool p1)
	{
		m_closeBtn.interactable = true;
	}
}
