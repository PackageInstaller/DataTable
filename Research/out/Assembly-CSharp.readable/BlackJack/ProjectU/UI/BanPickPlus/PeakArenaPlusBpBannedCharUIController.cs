using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBpBannedCharUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroState;

	[AutoBind("./LevelBGGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./LevelBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityStateCtrl;

	public void FillInfo(int p1)
	{
		UIUtility.SetSmallHeadIcon(m_heroImg, null, p1);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		SetRarity(configDataCharacterInfo.Rarity, p1);
		m_heroState.SetToUIStateExtra("Show");
	}

	private void SetRarity(Rarity p1, int p2)
	{
		switch (p1)
		{
		case Rarity.Rarity_N:
			m_qualityStateCtrl.SetToUIStateExtra("N", p2: true, p3: false);
			break;
		case Rarity.Rarity_R:
			m_qualityStateCtrl.SetToUIStateExtra("R", p2: true, p3: false);
			break;
		case Rarity.Rarity_SR:
			m_qualityStateCtrl.SetToUIStateExtra("SR", p2: true, p3: false);
			break;
		case Rarity.Rarity_SSR:
			m_qualityStateCtrl.SetToUIStateExtra(CharacterUtil.IsURLCollectionChr(p2) ? "LLR" : "SSR", p2: true, p3: false);
			break;
		default:
			m_qualityStateCtrl.SetToUIStateExtra("N", p2: true, p3: false);
			break;
		}
	}
}
