using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramEnterHeroItemCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charImage;

	[AutoBind("./HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_headFrameDummy;

	public void ShowItem(int _1)
	{
		if (_1 == 0)
		{
			m_ctrl.SetToUIStateExtra("Empty", true);
			return;
		}
		m_ctrl.SetToUIStateExtra("Normal", true);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		m_charImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath());
		UIUtility.SetCircleRarityImgByCharId(_1, configDataCharacterInfo.Rarity, m_rarityImage);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
