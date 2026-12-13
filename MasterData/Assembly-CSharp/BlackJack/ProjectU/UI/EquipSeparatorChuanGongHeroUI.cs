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

	public void RefreshUI(ConfigDataCharacterInfo _1)
	{
		if (_1 == null)
		{
			m_mainUIState.SetToUIStateExtra("Empty", true);
			return;
		}
		m_mainUIState.SetToUIStateExtra("Normal", true);
		switch (_1.Rarity)
		{
		case Rarity.Rarity_R:
			m_qualityImage.SetToUIStateExtra("R", true);
			break;
		case Rarity.Rarity_SR:
			m_qualityImage.SetToUIStateExtra("SR", true);
			break;
		case Rarity.Rarity_SSR:
			m_qualityImage.SetToUIStateExtra(CharacterUtil.IsURLCollectionChr(_1.ID) ? "LLR" : "SSR", true);
			break;
		}
		string characterCircleHeadIconPath = _1.GetCharacterCircleHeadIconPath();
		m_iconImage.sprite = AssetUtility.GetSprite(characterCircleHeadIconPath);
	}
}
