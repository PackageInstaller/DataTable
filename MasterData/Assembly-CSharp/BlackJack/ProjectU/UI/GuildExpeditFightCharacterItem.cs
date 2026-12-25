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

	public void ShowCharacterHeadImage(string p1, int p2)
	{
		bool flag = GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024qkD() == p1;
		m_stateCtrl.SetToUIStateExtra((p2 > 0) ? "Hero" : "Empty");
		if (p2 > 0)
		{
			if (flag)
			{
				UIUtility.SetSmallHeadIcon(m_headImage, m_qualityImage, p2);
				return;
			}
			ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo(1);
			m_headImage.sprite = AssetUtility.GetSprite(GuildUIUtil.GetCircleHeadPath(p2));
			m_qualityImage.sprite = ((configDataRarityInfo != null) ? AssetUtility.GetSprite(configDataRarityInfo.HeroCircleBg) : m_qualityImage.sprite);
		}
	}
}
