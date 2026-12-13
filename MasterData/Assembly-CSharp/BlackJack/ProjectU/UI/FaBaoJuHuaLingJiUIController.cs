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

	public void Refresh(FaBaoActor _1, ConfigDataFaBaoForgeSlotInfo _1)
	{
		m_forgeCfg = _1;
		if (_1 != null)
		{
			ItemInfo itemInfo = null;
			if (_1.ActiveNeedItems != null && _1.ActiveNeedItems.Count > 0)
			{
				itemInfo = _1.ActiveNeedItems.get_Item(0);
				UIUtility.SetItemIcon(m_itemImg, itemInfo.ItemId, itemInfo.ItemType);
			}
			if (_1 != null && _1._0024tNC(_1.ID))
			{
				m_rootStateCtrl.SetToUIStateExtra("Normal", true, false);
			}
			else if (itemInfo != null && BagUtilty.GetItemNum(itemInfo.ItemId) >= itemInfo.Count)
			{
				m_rootStateCtrl.SetToUIStateExtra("Add", true, false);
			}
			else
			{
				m_rootStateCtrl.SetToUIStateExtra("Gray", true, false);
			}
		}
		else
		{
			m_rootStateCtrl.SetToUIStateExtra("Gray", true);
		}
	}

	private void OnItemBtnClick(UIControllerBase _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}
