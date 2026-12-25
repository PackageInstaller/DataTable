using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SeasonDataAchievementTag4LoadingUIController : UIControllerBase
{
	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tagImg;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tagText;

	public int TagId { get; private set; }

	public void UpdateInfo(int p1)
	{
		if (p1 <= 0)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		TagId = p1;
		ConfigDataPeakArenaAchieveTagInfo configDataPeakArenaAchieveTagInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaAchieveTagInfo(p1);
		if (!string.IsNullOrEmpty(configDataPeakArenaAchieveTagInfo.TagImage))
		{
			m_tagImg.SetSpriteSafely(AssetUtility.GetSprite(configDataPeakArenaAchieveTagInfo.TagImage));
		}
		m_tagText.SetTextSafely(configDataPeakArenaAchieveTagInfo.TagContent);
		m_tagText.SetOutlinesColor(configDataPeakArenaAchieveTagInfo.OutlineColor);
	}
}
