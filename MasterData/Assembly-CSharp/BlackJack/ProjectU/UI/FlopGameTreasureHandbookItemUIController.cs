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

	public void SetSelect(bool _1)
	{
		m_select.SetActiveSafely(_1);
	}

	public void SetSelect(int _1)
	{
		m_select.SetActiveSafely(m_itemData != null && _1 == m_itemData.id);
	}

	public void Refresh(FlopGameTreasureHandbookItemData _1)
	{
		m_itemData = _1;
		FlopGameRewardState flopGameRewardState = _1?.rewardState ?? FlopGameRewardState.CanNotGet;
		m_redPointObj.SetActiveSafely(flopGameRewardState == FlopGameRewardState.CanGet);
		if (_1 != null)
		{
			m_itemImg.sprite = AssetUtility.GetSprite(_1.iconRes);
			m_qualityImg.sprite = AssetUtility.GetSprite(UIUtility.GetItemFrame(_1.rarity));
			m_rootStateCtrl.SetToUIStateExtra(_1.isOwned ? "Normal" : "Unknown", true, false);
			m_functionGroup.SetActiveSafely(_1.isOwned);
			if (_1.isOwned)
			{
				m_functionImg.sprite = AssetUtility.GetSprite(_1.funcIcon);
			}
		}
		else
		{
			m_itemImg.sprite = null;
			m_qualityImg.sprite = null;
			m_rootStateCtrl.SetToUIStateExtra("Unknown", true, false);
			m_functionGroup.SetActiveSafely(_1: false);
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
