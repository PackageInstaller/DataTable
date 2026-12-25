using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaMvpResultAchieveUICtrl : UIControllerBase
{
	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bGImage;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	public void UpdateView(int p1)
	{
		if (p1 < 0)
		{
			return;
		}
		ConfigDataPeakArenaAchieveTagInfo configDataPeakArenaAchieveTagInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaAchieveTagInfo(p1);
		if (configDataPeakArenaAchieveTagInfo != null)
		{
			m_text.SetTextSafely(configDataPeakArenaAchieveTagInfo.TagContent);
			m_text.SetOutlinesColor(configDataPeakArenaAchieveTagInfo.OutlineColor);
			if (!string.IsNullOrEmpty(configDataPeakArenaAchieveTagInfo.TagImage))
			{
				m_bGImage.SetSpriteSafely(AssetUtility.GetSprite(configDataPeakArenaAchieveTagInfo.TagImage));
			}
		}
	}
}
