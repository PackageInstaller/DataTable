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

	public void UpdateInfo(ConfigDataShrineShowInfo _1, int _1)
	{
		m_shrineShowInfo = _1;
		int characterID = m_shrineShowInfo.CharacterID;
		string playerSmallHeadIconImageName = UIUtility.GetPlayerSmallHeadIconImageName(characterID);
		m_itemIcon.sprite = AssetUtility.GetSprite(playerSmallHeadIconImageName);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterID);
		if (configDataCharacterInfo != null)
		{
			UIUtility.SetCircleRarityImg((int)configDataCharacterInfo.Rarity, m_rarityIcon);
		}
		m_isUnlock = GameStaticVar.gamePlayer._0024XtD(_1.ID, out var _);
		string text;
		if (_1.ID == _1)
		{
			text = "Selecting";
		}
		else
		{
			text = (m_isUnlock ? "Normal" : "Locked");
		}
		m_mainStateCtrl.SetToUIStateExtra(text);
		UpdateSelectState(_1);
	}

	public void UpdateSelectState(int _1)
	{
		string text = ((_1 == m_shrineShowInfo.ID) ? "Select" : "Normal");
		m_selectState.SetToUIStateExtra(text);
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
