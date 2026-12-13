using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SeasonDataHistoryBestHeroUIController : UIControllerBase
{
	private Sprite m_defaultRarityImg;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImg;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImg;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_defaultRarityImg = m_rarityImg.sprite;
	}

	public void FillInfo(int _1)
	{
		if (_1 <= 0)
		{
			m_charImg.SetActiveSafely(_1: false);
			m_rarityImg.SetActiveSafely(m_defaultRarityImg);
			return;
		}
		m_charImg.SetActiveSafely(_1: true);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo();
		m_charImg.SetSpriteSafely(AssetUtility.GetSprite(characterShowInfo.CircleHead));
		UIUtility.SetCircleRarityImgByCharId(_1, configDataCharacterInfo.GetRarity(configDataCharacterInfo.InitStar), m_rarityImg);
	}
}
