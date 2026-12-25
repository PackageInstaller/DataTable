using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MoziRoadRecommandHeroItemUIController : UIControllerBase
{
	private int m_configId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_button;

	[AutoBind("./CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rareImage;

	[AutoBind("./CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./AddGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./AddGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText2;

	public event Action<int> EventOnButtonClick;

	public void Init()
	{
		if (m_button != null)
		{
			m_button.onClick.RemoveListener(OnButtonClick);
			m_button.onClick.AddListener(OnButtonClick);
		}
	}

	public void UpdateItem(int p1)
	{
		m_configId = p1;
		ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossRecommendCharacterInfo(p1);
		UIUtility.SetSmallHeadIcon(m_heroImage, m_rareImage, configDataMoziBossRecommendCharacterInfo.CharId);
		m_scoreText.SetTextSafely($"+{configDataMoziBossRecommendCharacterInfo.ScoreOfReward}");
		m_scoreText2.SetTextSafely($"+{configDataMoziBossRecommendCharacterInfo.ScoreOfReward}");
		m_scoreText.SetActiveSafely(configDataMoziBossRecommendCharacterInfo.IsSpecial);
		m_scoreText2.SetActiveSafely(!configDataMoziBossRecommendCharacterInfo.IsSpecial);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_configId);
		}
	}
}
