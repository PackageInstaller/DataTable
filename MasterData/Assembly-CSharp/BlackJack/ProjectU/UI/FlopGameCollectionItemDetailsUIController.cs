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

	public void Show(FlopGameCollectionItemData _1)
	{
		isOpen = true;
		m_data = _1;
		m_rootStateCtrl.SetToUIStateExtra("Show", false, false);
		if (_1 != null)
		{
			m_itemImg.sprite = AssetUtility.GetSprite(_1.iconRes);
			m_getWayTxt.text = _1.howToGet;
			if (_1.isCollected)
			{
				m_nameTxt.text = _1.name;
				m_descTxt.text = _1.desc;
				m_itemImgStateCtrl.SetToUIStateExtra("Normal", true, false);
				m_rewardBtnStateCtrl.SetToUIStateExtra((_1.rewardState == FlopGameRewardState.CanGet) ? "WithReward" : "Normal", true, false);
			}
			else
			{
				m_nameTxt.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotCollected);
				m_descTxt.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotCollected);
				m_itemImgStateCtrl.SetToUIStateExtra("Unknown", true, false);
				m_rewardBtnStateCtrl.SetToUIStateExtra("Gray", true, false);
			}
		}
		else
		{
			m_itemImg.sprite = null;
			m_getWayTxt.text = string.Empty;
			m_nameTxt.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotCollected);
			m_descTxt.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotCollected);
			m_itemImgStateCtrl.SetToUIStateExtra("Unknown", true, false);
			m_rewardBtnStateCtrl.SetToUIStateExtra("Gray", true, false);
		}
		RefreshReward(_1);
	}

	public void Close()
	{
		isOpen = false;
		m_rootStateCtrl.SetToUIStateExtra("Close", _1: false, _1: false, delegate
		{
			gameObject.SetActive(value: false);
		});
	}

	private void RefreshReward(FlopGameCollectionItemData _1)
	{
		if (_1 == null || _1.rewardState != FlopGameRewardState.CanGet)
		{
			m_rewardObj1.SetActiveSafely(_1: false);
			m_rewardObj2.SetActiveSafely(_1: false);
			return;
		}
		if (m_rewards == null)
		{
			m_rewards = new List<BagItem>(1);
		}
		m_rewards.Clear();
		_1.GetReward(m_rewards);
		m_rewardObj1.SetActiveSafely(m_rewards.Count <= 1);
		if (m_rewards.Count == 1)
		{
			string text = BagItemHelper._0024lKB(m_rewards.get_Item(0).m_type, m_rewards.get_Item(0).m_itemId);
			m_rewardImg.sprite = AssetUtility.GetSprite(text);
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
			string text2 = BagItemHelper._0024lKB(m_rewards.get_Item(0).m_type, m_rewards.get_Item(0).m_itemId);
			m_rewardImg2A.sprite = AssetUtility.GetSprite(text2);
			m_rewardNumTxt2A.text = Mathf.Max(1, m_rewards.get_Item(0).m_count).ToString();
			string text3 = BagItemHelper._0024lKB(m_rewards.get_Item(1).m_type, m_rewards.get_Item(1).m_itemId);
			m_rewardImg2B.sprite = AssetUtility.GetSprite(text3);
			m_rewardNumTxt2B.text = Mathf.Max(1, m_rewards.get_Item(1).m_count).ToString();
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		Close();
	}

	private void OnRewardBtnClick(UIControllerBase _1)
	{
		if (EventOnGetReward != null)
		{
			EventOnGetReward(m_data);
		}
	}
}
