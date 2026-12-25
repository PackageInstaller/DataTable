using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AbyssChallengeLevelPassIconInfo : UIControllerBase
{
	private int m_charId;

	public Action<int> ActionOnPassHeroIconClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImg;

	[AutoBind("./CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_passHeroIconBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_passHeroIconBtn.AddClickListener(OnPassHeroIconClick);
	}

	public void SetItemInfo(int p1)
	{
		m_charId = p1;
		if (p1 >= 0)
		{
			m_mainState.SetToUIStateExtra("CharImage");
			UIUtility.SetHeadIcon(m_heroImg, p1);
			UIUtility.SetCircleRarityImg((int)UIUtility.GetItemRarity(p1, ItemType.ItemType_Character), m_rarityImg);
		}
		else
		{
			m_mainState.SetToUIStateExtra("Default");
		}
	}

	private void OnPassHeroIconClick()
	{
		if (ActionOnPassHeroIconClick != null && m_charId > 0)
		{
			ActionOnPassHeroIconClick(m_charId);
		}
	}
}
