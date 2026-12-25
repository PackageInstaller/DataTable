using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WithDrawSnapShotPlayerHeroItemUI : UIControllerBase
{
	[AutoBind("./QualityBG", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityBG;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	public void RefreshUI(WithDrawSnapShotActorData p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharacterId);
		if (configDataCharacterInfo != null)
		{
			int iD = configDataCharacterInfo.GetCharacterShowInfo(p1.CharacterShowConfigId).ID;
			m_heroImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(iD));
			string p2 = "";
			switch (configDataCharacterInfo.Rarity)
			{
			case Rarity.Rarity_N:
				p2 = "N";
				break;
			case Rarity.Rarity_R:
				p2 = "R";
				break;
			case Rarity.Rarity_SR:
				p2 = "SR";
				break;
			case Rarity.Rarity_SSR:
				p2 = "SSR";
				break;
			}
			m_qualityBG.SetToUIStateExtra(p2, p2: true);
		}
	}
}
