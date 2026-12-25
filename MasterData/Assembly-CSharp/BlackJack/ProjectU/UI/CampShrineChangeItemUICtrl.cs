using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampShrineChangeItemUICtrl : UIControllerBase
{
	private ConfigDataShrineShowInfo m_shrineShowInfo;

	private bool m_isUnlock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Dummy/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_rarityIcon;

	[AutoBind("./Dummy/Image/Item", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_itemIcon;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickBtn;

	[AutoBind("./SelecState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_selectState;

	public event Action<int> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.onClick.AddListener(OnClick);
	}

	public void UpdateInfo(ConfigDataShrineShowInfo p1, int p2)
	{
		m_shrineShowInfo = p1;
		int characterID = m_shrineShowInfo.CharacterID;
		string playerSmallHeadIconImageName = UIUtility.GetPlayerSmallHeadIconImageName(characterID);
		m_itemIcon.sprite = AssetUtility.GetSprite(playerSmallHeadIconImageName);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterID);
		if (configDataCharacterInfo != null)
		{
			UIUtility.SetCircleRarityImg((int)configDataCharacterInfo.Rarity, m_rarityIcon);
		}
		m_isUnlock = GameStaticVar.gamePlayer._0024rZD(p1.ID, out var _);
		string p4;
		if (p1.ID == p2)
		{
			p4 = "Selecting";
		}
		else
		{
			p4 = (m_isUnlock ? "Normal" : "Locked");
		}
		m_mainStateCtrl.SetToUIStateExtra(p4);
		UpdateSelectState(p2);
	}

	public void UpdateSelectState(int p1)
	{
		string p2 = ((p1 == m_shrineShowInfo.ID) ? "Select" : "Normal");
		m_selectState.SetToUIStateExtra(p2);
	}

	private void OnClick()
	{
		if (!m_isUnlock)
		{
			TipWindowUITask.ShowTipWindow(m_shrineShowInfo.UnlockDesc);
		}
		else if (EventOnClick != null)
		{
			EventOnClick(m_shrineShowInfo.ID);
		}
	}
}
