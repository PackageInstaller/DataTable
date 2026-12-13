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

	public void RefreshUI(WithDrawSnapShotActorData _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharacterId);
		if (configDataCharacterInfo != null)
		{
			int iD = configDataCharacterInfo.GetCharacterShowInfo(_1.CharacterShowConfigId).ID;
			m_heroImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(iD));
			string text = "";
			switch (configDataCharacterInfo.Rarity)
			{
			case Rarity.Rarity_N:
				text = "N";
				break;
			case Rarity.Rarity_R:
				text = "R";
				break;
			case Rarity.Rarity_SR:
				text = "SR";
				break;
			case Rarity.Rarity_SSR:
				text = "SSR";
				break;
			}
			m_qualityBG.SetToUIStateExtra(text, true);
		}
	}
}
