using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OldRegionTeamRecCharUIController : UIControllerBase
{
	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./Image1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image1;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	public void UpdateCharInfo(ConfigDataCharacterInfo p1)
	{
		Rarity rarity = p1.Rarity;
		m_iconImage.sprite = AssetUtility.GetSprite(p1.GetCharacterCircleHeadIconPath());
		ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)rarity);
		if (configDataRarityInfo != null)
		{
			m_qualityImage.sprite = AssetUtility.GetSprite(configDataRarityInfo.HeroCircleBg);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
