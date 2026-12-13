using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameAtlasPoolFishUIController : MonoBehaviour
{
	public Image m_qualityImage;

	public Image m_icon;

	public Text m_nameTxt;

	public Text m_numTxt;

	public void Awake()
	{
		Init();
	}

	private void Init()
	{
		if (!(m_nameTxt != null))
		{
			m_qualityImage = transform.Find("IconGroup/QualityImage").GetComponent<Image>();
			m_icon = transform.Find("IconGroup/FishImage").GetComponent<Image>();
			m_nameTxt = transform.Find("TitleText").GetComponent<Text>();
			m_numTxt = transform.Find("NumText").GetComponent<Text>();
		}
	}

	public void UpdateView(int _1)
	{
		Init();
		ConfigDataFishInfo configDataFishInfo = ConfigDataLoader.Instance.GetConfigDataFishInfo(_1);
		if (configDataFishInfo != null)
		{
			m_numTxt.text = "+" + configDataFishInfo.Score;
			m_qualityImage.sprite = FishGameUtils.GetFishSpriteByRarity(configDataFishInfo.Rarity);
			m_icon.sprite = AssetUtility.GetSprite(configDataFishInfo.Icon);
			m_nameTxt.text = ConfigDataUtils._0024MGb(configDataFishInfo.NameStrKey);
		}
	}

	public void UpdateView(int _1, int _1)
	{
		UpdateView(_1);
		m_numTxt.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FishGameResultRecord2), _1);
	}
}
