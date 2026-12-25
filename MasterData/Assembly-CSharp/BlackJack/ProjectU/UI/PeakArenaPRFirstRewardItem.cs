using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaPRFirstRewardItem : UIControllerBase
{
	public bool CanGet;

	public Action<PeakArenaPRFirstRewardItem> onRegGet;

	public ConfigDataPeakArenaDanInfo m_cfg;

	public UIItemList<PeakArenaPRFirstRewardBonusItem> m_BonusItemLst = new UIItemList<PeakArenaPRFirstRewardBonusItem>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClick;

	[AutoBind("./DetailState/GetTipsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGetClick;

	[AutoBind("./DetailState/GetImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getImgState;

	[AutoBind("./DetailState/IconGroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goIconRoot;

	[AutoBind("./DetailState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemBonusState;

	[AutoBind("./DetailState/ItemScrollView/Viewport/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemBonusRoot;

	[AutoBind("./DetailState/ItemScrollView/Viewport/ItemGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemBonusProtype;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnClick.AddClickListener(OnClickGet);
		m_btnGetClick.AddClickListener(OnClickGet);
		m_BonusItemLst.Create(m_itemBonusRoot, m_itemBonusRoot.transform, m_itemBonusProtype, 5);
	}

	public void ClearItem()
	{
		m_BonusItemLst.ClearItem();
	}

	public void CreateItem()
	{
		ClearItem();
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_cfg.FirstDanRewardDropId, out var p);
		for (int i = 0; i < p.Count; i++)
		{
			m_BonusItemLst.CreateItem().Create(p.get_Item(i));
		}
	}

	public void Create(ConfigDataPeakArenaDanInfo p1)
	{
		this.SetActiveSafely(p2: true);
		m_cfg = p1;
		PeakArenaUtils.AttachGradeIcon(p1.ID, m_goIconRoot.transform, p3: true);
	}

	public void OnClickGet()
	{
		if (onRegGet != null)
		{
			onRegGet(this);
		}
	}

	public void SetNormal(bool p1)
	{
		if (p1)
		{
			m_panelState.SetToUIStateExtra("HighLight", p2: true);
		}
		else
		{
			m_panelState.SetToUIStateExtra("Normal", p2: true);
		}
		m_goIconRoot.SetActiveSafely(p2: true);
	}

	public void SetItemCanGet()
	{
		CanGet = true;
		if (m_itemBonusState != null)
		{
			m_itemBonusState.SetToUIStateExtra("CanGet", p2: true);
		}
		for (int i = 0; i < m_BonusItemLst.m_ItemList.Count; i++)
		{
			m_BonusItemLst.m_ItemList.get_Item(i).Show(p1: true);
		}
	}

	public void SetItemNormal()
	{
		CanGet = false;
		if (m_itemBonusState != null)
		{
			m_itemBonusState.SetToUIStateExtra("Normal", p2: true);
		}
		for (int i = 0; i < m_BonusItemLst.m_ItemList.Count; i++)
		{
			m_BonusItemLst.m_ItemList.get_Item(i).Show(p1: false);
		}
	}

	public void SetItemGetted()
	{
		CanGet = false;
		if (m_itemBonusState != null)
		{
			m_itemBonusState.SetToUIStateExtra("Gotten", p2: true);
		}
		for (int i = 0; i < m_BonusItemLst.m_ItemList.Count; i++)
		{
			m_BonusItemLst.m_ItemList.get_Item(i).Show(p1: false);
		}
		switch (Time.frameCount % 3)
		{
		case 0:
			m_getImgState.SetToUIStateExtra("1", p2: true);
			break;
		case 1:
			m_getImgState.SetToUIStateExtra("2", p2: true);
			break;
		default:
			m_getImgState.SetToUIStateExtra("3", p2: true);
			break;
		}
	}
}
