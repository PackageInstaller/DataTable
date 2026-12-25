using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorChuanGongHeroUI : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./QualityState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityImage;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	public void RefreshUI(ConfigDataCharacterInfo p1)
	{
		if (p1 == null)
		{
			m_mainUIState.SetToUIStateExtra("Empty", p2: true);
			return;
		}
		m_mainUIState.SetToUIStateExtra("Normal", p2: true);
		switch (p1.Rarity)
		{
		case Rarity.Rarity_R:
			m_qualityImage.SetToUIStateExtra("R", p2: true);
			break;
		case Rarity.Rarity_SR:
			m_qualityImage.SetToUIStateExtra("SR", p2: true);
			break;
		case Rarity.Rarity_SSR:
			m_qualityImage.SetToUIStateExtra(CharacterUtil.IsURLCollectionChr(p1.ID) ? "LLR" : "SSR", p2: true);
			break;
		}
		string characterCircleHeadIconPath = p1.GetCharacterCircleHeadIconPath();
		m_iconImage.sprite = AssetUtility.GetSprite(characterCircleHeadIconPath);
	}
}
