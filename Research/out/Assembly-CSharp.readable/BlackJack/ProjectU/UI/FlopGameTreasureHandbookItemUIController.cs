using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTreasureHandbookItemUIController : UIControllerBase
{
	public Action<FlopGameTreasureHandbookItemUIController> EventOnItemClick;

	private FlopGameTreasureHandbookItemData m_itemData;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImg;

	[AutoBind("./Quailty", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImg;

	[AutoBind("./OccupationGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_functionGroup;

	[AutoBind("./OccupationGroup/OccupationImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_functionImg;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_select;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointObj;

	public FlopGameTreasureHandbookItemData itemData => m_itemData;

	public void OnCreate()
	{
		if ((bool)m_itemBtn)
		{
			m_itemBtn.AddClickListener(OnItemBtnClick);
		}
	}

	public override void Clear()
	{
		base.Clear();
		EventOnItemClick = null;
		m_itemData = null;
	}

	public void SetSelect(bool p1)
	{
		m_select.SetActiveSafely(p1);
	}

	public void SetSelect(int p1)
	{
		m_select.SetActiveSafely(m_itemData != null && p1 == m_itemData.id);
	}

	public void Refresh(FlopGameTreasureHandbookItemData p1)
	{
		m_itemData = p1;
		FlopGameRewardState flopGameRewardState = p1?.rewardState ?? FlopGameRewardState.CanNotGet;
		m_redPointObj.SetActiveSafely(flopGameRewardState == FlopGameRewardState.CanGet);
		if (p1 != null)
		{
			m_itemImg.sprite = AssetUtility.GetSprite(p1.iconRes);
			m_qualityImg.sprite = AssetUtility.GetSprite(UIUtility.GetItemFrame(p1.rarity));
			m_rootStateCtrl.SetToUIStateExtra(p1.isOwned ? "Normal" : "Unknown", p2: true, p3: false);
			m_functionGroup.SetActiveSafely(p1.isOwned);
			if (p1.isOwned)
			{
				m_functionImg.sprite = AssetUtility.GetSprite(p1.funcIcon);
			}
		}
		else
		{
			m_itemImg.sprite = null;
			m_qualityImg.sprite = null;
			m_rootStateCtrl.SetToUIStateExtra("Unknown", p2: true, p3: false);
			m_functionGroup.SetActiveSafely(p2: false);
		}
	}

	private void OnItemBtnClick()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}
}
