using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoLingBaoReclaimUIController : UIControllerBase
{
	private List<BagItem> m_fromItems;

	private List<FaBaoLingBaoReclaimItemUIController> m_itemCtrls = new List<FaBaoLingBaoReclaimItemUIController>(4);

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/Scroll View", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_listView;

	[AutoBind("./Detail/Scroll View/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contentObj;

	[AutoBind("./Detail/Scroll View/Viewport/Content/MagicWeaponItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummyPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemDummyPrefab.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		m_fromItems = null;
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			if (m_itemCtrls.get_Item(i) != null)
			{
				m_itemCtrls.get_Item(i).Clear();
			}
		}
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(List<BagItem> _1, bool _1 = true)
	{
		m_fromItems = _1;
		RefreshListViewItems(_1);
	}

	private void RefreshListViewItems(bool _1 = true)
	{
		int i = 0;
		if (m_fromItems != null)
		{
			for (int j = 0; j < m_fromItems.Count; j++)
			{
				for (int k = 0; k < m_fromItems.get_Item(j).m_count; k++)
				{
					FaBaoLingBaoReclaimItemUIController orCreateItem = GetOrCreateItem(i);
					orCreateItem.SetActiveSafely(_1: true);
					orCreateItem.Refresh(m_fromItems.get_Item(j));
					i++;
				}
			}
		}
		for (; i < m_itemCtrls.Count; i++)
		{
			m_itemCtrls.get_Item(i).SetActiveSafely(_1: false);
		}
		if (_1)
		{
			m_listView.horizontalNormalizedPosition = 0f;
		}
	}

	private FaBaoLingBaoReclaimItemUIController GetOrCreateItem(int _1)
	{
		if (_1 < m_itemCtrls.Count)
		{
			return m_itemCtrls.get_Item(_1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_itemDummyPrefab, m_contentObj.transform);
		gameObject.SetActiveSafely(_1: true);
		FaBaoSlotIconUIController faBaoSlotIconUIController = FaBaoSlotIconUIController.CreateItemIcon(gameObject.transform);
		FaBaoLingBaoReclaimItemUIController faBaoLingBaoReclaimItemUIController = GameObjectUtility.AddControllerToGameObject<FaBaoLingBaoReclaimItemUIController>(gameObject);
		faBaoLingBaoReclaimItemUIController.Init(faBaoSlotIconUIController);
		m_itemCtrls.Add(faBaoLingBaoReclaimItemUIController);
		return faBaoLingBaoReclaimItemUIController;
	}
}
