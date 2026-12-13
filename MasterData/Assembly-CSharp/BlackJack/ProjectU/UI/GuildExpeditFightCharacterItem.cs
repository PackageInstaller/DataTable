using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditFightCharacterItem : MonoBehaviour
{
	public CommonUIStateController m_stateCtrl;

	public Image m_headImage;

	public Image m_qualityImage;

	private void Awake()
	{
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_headImage = transform.Find("HeroIconImage").GetComponent<Image>();
		m_qualityImage = transform.Find("QualityImage").GetComponent<Image>();
	}

	public void ShowCharacterHeadImage(string _1, int _1)
	{
		bool flag = GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024PeD() == _1;
		m_stateCtrl.SetToUIStateExtra((_1 > 0) ? "Hero" : "Empty");
		if (_1 > 0)
		{
			if (flag)
			{
				UIUtility.SetSmallHeadIcon(m_headImage, m_qualityImage, _1);
				return;
			}
			ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo(1);
			m_headImage.sprite = AssetUtility.GetSprite(GuildUIUtil.GetCircleHeadPath(_1));
			m_qualityImage.sprite = ((configDataRarityInfo != null) ? AssetUtility.GetSprite(configDataRarityInfo.HeroCircleBg) : m_qualityImage.sprite);
		}
	}
}
