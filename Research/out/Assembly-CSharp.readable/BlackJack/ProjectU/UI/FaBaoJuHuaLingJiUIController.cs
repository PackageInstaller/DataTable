using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoJuHuaLingJiUIController : UIControllerBase
{
	public Action<FaBaoJuHuaLingJiUIController> EventOnClick;

	private ConfigDataFaBaoForgeSlotInfo m_forgeCfg;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImg;

	public ConfigDataFaBaoForgeSlotInfo forgeCfg => m_forgeCfg;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_itemBtn", OnItemBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnClick = null;
	}

	public void Refresh(FaBaoActor p1, ConfigDataFaBaoForgeSlotInfo p2)
	{
		m_forgeCfg = p2;
		if (p2 != null)
		{
			ItemInfo itemInfo = null;
			if (p2.ActiveNeedItems != null && p2.ActiveNeedItems.Count > 0)
			{
				itemInfo = p2.ActiveNeedItems.get_Item(0);
				UIUtility.SetItemIcon(m_itemImg, itemInfo.ItemId, itemInfo.ItemType);
			}
			if (p1 != null && p1._0024ROC(p2.ID))
			{
				m_rootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			}
			else if (itemInfo != null && BagUtilty.GetItemNum(itemInfo.ItemId) >= itemInfo.Count)
			{
				m_rootStateCtrl.SetToUIStateExtra("Add", p2: true, p3: false);
			}
			else
			{
				m_rootStateCtrl.SetToUIStateExtra("Gray", p2: true, p3: false);
			}
		}
		else
		{
			m_rootStateCtrl.SetToUIStateExtra("Gray", p2: true);
		}
	}

	private void OnItemBtnClick(UIControllerBase p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}
