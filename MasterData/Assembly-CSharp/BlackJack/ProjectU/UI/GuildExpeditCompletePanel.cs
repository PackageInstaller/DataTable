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

	public void ShowCompleteInfo(ConfigDataGuildExpeditionBossInfo _1, List<BagItem> _1)
	{
		transform.SetActiveSafely(_1: true);
		if (_1 == null || !(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024mxd() == null)
		{
			return;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = projectUPlayerContext.GamePlayer._0024mxd()._0024rAC()._0024AAC(_1.ID);
		if (iLBExpeditionBossBase == null)
		{
			return;
		}
		m_closeBtn.interactable = false;
		m_stateCtrl.SetToUIStateExtra(iLBExpeditionBossBase._0024TaC() ? "Success" : "Fail", _1: false, _1: true, OnStateFinished);
		m_lastItems = _1;
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemParent.gameObject, 0);
		if (_1 != null)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				CommonItemIconUIController commonItemIconUIController = ((m_itemParent.childCount <= i) ? UIUtility.AttachCommonItemIconCtrl(m_itemParent, true, true) : m_itemParent.GetChild(i).GetComponent<CommonItemIconUIController>());
				commonItemIconUIController.SetItemInfo(_1.get_Item(i), _1.get_Item(i).m_count > 0);
			}
		}
	}

	private void OnCloseBtnClick()
	{
		transform.SetActiveSafely(_1: false);
	}

	private bool IsSameItemList(List<BagItem> _1)
	{
		if (m_lastItems == null || _1 == null)
		{
			return false;
		}
		return GuildNetworkUtil.IsSameIEnumerables(m_lastItems, _1, (BagItem item) => !_1.Contains(item), (BagItem item) => !m_lastItems.Contains(item));
	}

	private void OnStateFinished(bool _1)
	{
		m_closeBtn.interactable = true;
	}
}
