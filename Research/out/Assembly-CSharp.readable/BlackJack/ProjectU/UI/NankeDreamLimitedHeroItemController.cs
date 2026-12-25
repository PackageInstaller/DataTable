using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NankeDreamLimitedHeroItemController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroImageButton;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	public event Action EventOnLimitedHeroBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroImageButton.onClick.AddListener(OnLimitedHeroBtnClick);
	}

	public void ShowInfo(int p1)
	{
		if (p1 == 0)
		{
			m_mainUIStateController.SetToUIStateExtra("Empty", p2: true);
			return;
		}
		m_mainUIStateController.SetToUIStateExtra("Normal");
		UIUtility.SetSmallHeadIconWithoutSkin(m_charImage, m_rarityImage, p1);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		UIUtility.SetCircleRarityImgByCharId(p1, configDataCharacterInfo.Rarity, m_rarityImage);
	}

	private void OnLimitedHeroBtnClick()
	{
		if (EventOnLimitedHeroBtnClick != null)
		{
			EventOnLimitedHeroBtnClick();
		}
	}
}
