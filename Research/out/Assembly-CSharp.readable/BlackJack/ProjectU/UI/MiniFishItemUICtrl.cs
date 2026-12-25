using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishItemUICtrl : UIControllerBase
{
	public ConfigDataFishInfo m_fishInfo;

	public int m_val;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fishingRod;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./ImageFish", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageFish;

	[AutoBind("./ImageFishLight", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageFishLight;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public void ShowView(ConfigDataFishInfo p1, int p2)
	{
		m_fishInfo = p1;
		m_val = p2;
		m_text.text = p2.ToString();
		if (!string.IsNullOrEmpty(p1.Icon))
		{
			m_imageFish.sprite = AssetUtility.GetSprite(p1.Icon);
			m_imageFishLight.sprite = AssetUtility.GetSprite(p1.Icon);
		}
		m_image.sprite = FishGameUtils.GetFishSpriteByRarity(p1.Rarity);
		m_fishingRod.SetToUIStateExtra("Normal");
	}

	public void ShowGetState()
	{
		m_fishingRod.SetToUIStateExtra("Light");
	}
}
