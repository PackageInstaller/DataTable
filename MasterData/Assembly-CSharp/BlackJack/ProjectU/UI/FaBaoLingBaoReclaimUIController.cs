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
		m_itemDummyPrefab.SetActiveSafely(p2: false);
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

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(List<BagItem> p1, bool p2 = true)
	{
		m_fromItems = p1;
		RefreshListViewItems(p2);
	}

	private void RefreshListViewItems(bool p1 = true)
	{
		int i = 0;
		if (m_fromItems != null)
		{
			for (int j = 0; j < m_fromItems.Count; j++)
			{
				for (int k = 0; k < m_fromItems.get_Item(j).m_count; k++)
				{
					FaBaoLingBaoReclaimItemUIController orCreateItem = GetOrCreateItem(i);
					orCreateItem.SetActiveSafely(p2: true);
					orCreateItem.Refresh(m_fromItems.get_Item(j));
					i++;
				}
			}
		}
		for (; i < m_itemCtrls.Count; i++)
		{
			m_itemCtrls.get_Item(i).SetActiveSafely(p2: false);
		}
		if (p1)
		{
			m_listView.horizontalNormalizedPosition = 0f;
		}
	}

	private FaBaoLingBaoReclaimItemUIController GetOrCreateItem(int p1)
	{
		if (p1 < m_itemCtrls.Count)
		{
			return m_itemCtrls.get_Item(p1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_itemDummyPrefab, m_contentObj.transform);
		gameObject.SetActiveSafely(p2: true);
		FaBaoSlotIconUIController p2 = FaBaoSlotIconUIController.CreateItemIcon(gameObject.transform);
		FaBaoLingBaoReclaimItemUIController faBaoLingBaoReclaimItemUIController = GameObjectUtility.AddControllerToGameObject<FaBaoLingBaoReclaimItemUIController>(gameObject);
		faBaoLingBaoReclaimItemUIController.Init(p2);
		m_itemCtrls.Add(faBaoLingBaoReclaimItemUIController);
		return faBaoLingBaoReclaimItemUIController;
	}
}
