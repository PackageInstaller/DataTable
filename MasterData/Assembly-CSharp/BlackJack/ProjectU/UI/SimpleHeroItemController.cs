using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SimpleHeroItemController : UIControllerBase
{
	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_rarityImage;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_headImage;

	public void UpdateInfo(BattleActorChar p1)
	{
		ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)p1._0024aGC());
		if (configDataRarityInfo != null)
		{
			m_rarityImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataRarityInfo.HeroCircleBg);
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1._0024IJC());
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
		m_headImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataCharacterShowInfo.CircleHead);
	}

	public void UpdateInfo(int p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		Rarity rarity = configDataCharacterInfo.Rarity;
		m_headImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
		UIUtility.SetCircleRarityImgByCharId(p1, rarity, m_rarityImage);
	}
}
