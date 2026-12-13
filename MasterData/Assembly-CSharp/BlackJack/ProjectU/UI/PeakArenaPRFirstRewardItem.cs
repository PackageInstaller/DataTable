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
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_cfg.FirstDanRewardDropId, out var );
		for (int i = 0; i < .Count; i++)
		{
			m_BonusItemLst.CreateItem().Create(.get_Item(i));
		}
	}

	public void Create(ConfigDataPeakArenaDanInfo _1)
	{
		this.SetActiveSafely(_1: true);
		m_cfg = _1;
		PeakArenaUtils.AttachGradeIcon(_1.ID, m_goIconRoot.transform, _1: true);
	}

	public void OnClickGet()
	{
		if (onRegGet != null)
		{
			onRegGet(this);
		}
	}

	public void SetNormal(bool _1)
	{
		if (_1)
		{
			m_panelState.SetToUIStateExtra("HighLight", true);
		}
		else
		{
			m_panelState.SetToUIStateExtra("Normal", true);
		}
		m_goIconRoot.SetActiveSafely(_1: true);
	}

	public void SetItemCanGet()
	{
		CanGet = true;
		if (m_itemBonusState != null)
		{
			m_itemBonusState.SetToUIStateExtra("CanGet", true);
		}
		for (int i = 0; i < m_BonusItemLst.m_ItemList.Count; i++)
		{
			m_BonusItemLst.m_ItemList.get_Item(i).Show(_1: true);
		}
	}

	public void SetItemNormal()
	{
		CanGet = false;
		if (m_itemBonusState != null)
		{
			m_itemBonusState.SetToUIStateExtra("Normal", true);
		}
		for (int i = 0; i < m_BonusItemLst.m_ItemList.Count; i++)
		{
			m_BonusItemLst.m_ItemList.get_Item(i).Show(_1: false);
		}
	}

	public void SetItemGetted()
	{
		CanGet = false;
		if (m_itemBonusState != null)
		{
			m_itemBonusState.SetToUIStateExtra("Gotten", true);
		}
		for (int i = 0; i < m_BonusItemLst.m_ItemList.Count; i++)
		{
			m_BonusItemLst.m_ItemList.get_Item(i).Show(_1: false);
		}
		switch (Time.frameCount % 3)
		{
		case 0:
			m_getImgState.SetToUIStateExtra("1", true);
			break;
		case 1:
			m_getImgState.SetToUIStateExtra("2", true);
			break;
		default:
			m_getImgState.SetToUIStateExtra("3", true);
			break;
		}
	}
}
