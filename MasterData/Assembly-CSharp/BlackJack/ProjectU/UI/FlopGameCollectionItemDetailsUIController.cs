using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameCollectionItemDetailsUIController : UIControllerBase
{
	private FlopGameCollectionItemData m_data;

	private List<BagItem> m_rewards;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGBtn;

	[AutoBind("./LeftPanel/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./LeftPanel/BgGroup/TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./LeftPanel/PatternGroup/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImg;

	[AutoBind("./LeftPanel/PatternGroup/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemImgStateCtrl;

	[AutoBind("./LeftPanel/AccessGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_getWayTxt;

	[AutoBind("./RightPanel/Viewport/Group/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	[AutoBind("./RightPanel/ReadButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./RightPanel/ReadButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardBtnStateCtrl;

	[AutoBind("./RightPanel/ReadButton/FirstShareReward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardObj1;

	[AutoBind("./RightPanel/ReadButton/FirstShareReward/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardImg;

	[AutoBind("./RightPanel/ReadButton/FirstShareReward/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardNumTxt;

	[AutoBind("./RightPanel/ReadButton/FirstShareReward1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardObj2;

	[AutoBind("./RightPanel/ReadButton/FirstShareReward1/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardImg2A;

	[AutoBind("./RightPanel/ReadButton/FirstShareReward1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardNumTxt2A;

	[AutoBind("./RightPanel/ReadButton/FirstShareReward1/IconImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardImg2B;

	[AutoBind("./RightPanel/ReadButton/FirstShareReward1/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardNumTxt2B;

	public bool isOpen { get; private set; }

	public FlopGameCollectionItemData data => m_data;

	public event Action<FlopGameCollectionItemData> EventOnGetReward;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		SetButtonClickListener("m_blackBGBtn", OnCloseBtnClick);
		SetButtonClickListener("m_rewardBtn", OnRewardBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnGetReward = null;
		m_data = null;
		m_rewards = null;
		isOpen = false;
	}

	public void Show(FlopGameCollectionItemData p1)
	{
		isOpen = true;
		m_data = p1;
		m_rootStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		if (p1 != null)
		{
			m_itemImg.sprite = AssetUtility.GetSprite(p1.iconRes);
			m_getWayTxt.text = p1.howToGet;
			if (p1.isCollected)
			{
				m_nameTxt.text = p1.name;
				m_descTxt.text = p1.desc;
				m_itemImgStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_rewardBtnStateCtrl.SetToUIStateExtra((p1.rewardState == FlopGameRewardState.CanGet) ? "WithReward" : "Normal", p2: true, p3: false);
			}
			else
			{
				m_nameTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_NotCollected);
				m_descTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_NotCollected);
				m_itemImgStateCtrl.SetToUIStateExtra("Unknown", p2: true, p3: false);
				m_rewardBtnStateCtrl.SetToUIStateExtra("Gray", p2: true, p3: false);
			}
		}
		else
		{
			m_itemImg.sprite = null;
			m_getWayTxt.text = string.Empty;
			m_nameTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_NotCollected);
			m_descTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_NotCollected);
			m_itemImgStateCtrl.SetToUIStateExtra("Unknown", p2: true, p3: false);
			m_rewardBtnStateCtrl.SetToUIStateExtra("Gray", p2: true, p3: false);
		}
		RefreshReward(p1);
	}

	public void Close()
	{
		isOpen = false;
		m_rootStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false, (bool p1) =>
		{
			gameObject.SetActive(value: false);
		});
	}

	private void RefreshReward(FlopGameCollectionItemData p1)
	{
		if (p1 == null || p1.rewardState != FlopGameRewardState.CanGet)
		{
			m_rewardObj1.SetActiveSafely(p2: false);
			m_rewardObj2.SetActiveSafely(p2: false);
			return;
		}
		if (m_rewards == null)
		{
			m_rewards = new List<BagItem>(1);
		}
		m_rewards.Clear();
		p1.GetReward(m_rewards);
		m_rewardObj1.SetActiveSafely(m_rewards.Count <= 1);
		if (m_rewards.Count == 1)
		{
			string p2 = BagItemHelper._0024SmB(m_rewards.get_Item(0).m_type, m_rewards.get_Item(0).m_itemId);
			m_rewardImg.sprite = AssetUtility.GetSprite(p2);
			m_rewardNumTxt.text = Mathf.Max(1, m_rewards.get_Item(0).m_count).ToString();
		}
		else
		{
			m_rewardImg.sprite = null;
			m_rewardNumTxt.text = string.Empty;
		}
		m_rewardObj2.SetActiveSafely(m_rewards.Count > 1);
		if (m_rewards.Count > 1)
		{
			string p3 = BagItemHelper._0024SmB(m_rewards.get_Item(0).m_type, m_rewards.get_Item(0).m_itemId);
			m_rewardImg2A.sprite = AssetUtility.GetSprite(p3);
			m_rewardNumTxt2A.text = Mathf.Max(1, m_rewards.get_Item(0).m_count).ToString();
			string p4 = BagItemHelper._0024SmB(m_rewards.get_Item(1).m_type, m_rewards.get_Item(1).m_itemId);
			m_rewardImg2B.sprite = AssetUtility.GetSprite(p4);
			m_rewardNumTxt2B.text = Mathf.Max(1, m_rewards.get_Item(1).m_count).ToString();
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		Close();
	}

	private void OnRewardBtnClick(UIControllerBase p1)
	{
		if (EventOnGetReward != null)
		{
			EventOnGetReward(m_data);
		}
	}
}
