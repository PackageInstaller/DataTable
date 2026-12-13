using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProLevelPassIconInfo : UIControllerBase
{
	private CharSimpleInfo m_charInfo;

	public Action<CharSimpleInfo> ActionOnPassHeroIconClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImg;

	[AutoBind("./CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_passHeroIconBtn;

	[AutoBind("./CharImage/YongBingGroup", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_yongBingGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_passHeroIconBtn.AddClickListener(OnPassHeroIconClick);
	}

	public void SetItemInfo(CharSimpleInfo _1)
	{
		m_charInfo = _1;
		m_yongBingGroup.SetActiveSafely(_1: false);
		if (m_charInfo != null)
		{
			m_mainState.SetToUIStateExtra("CharImage");
			UIUtility.SetHeadIcon(m_heroImg, m_charInfo.CharId);
			UIUtility.SetCircleRarityImg((int)UIUtility.GetItemRarity(m_charInfo.CharId, ItemType.ItemType_Character), m_rarityImg);
			m_yongBingGroup.SetActiveSafely(m_charInfo.BattlePower == 0);
		}
		else
		{
			m_mainState.SetToUIStateExtra("Default");
		}
	}

	private void OnPassHeroIconClick()
	{
		if (m_charInfo != null && m_charInfo.BattlePower > 0)
		{
			ActionOnPassHeroIconClick?.Invoke(m_charInfo);
		}
	}
}
