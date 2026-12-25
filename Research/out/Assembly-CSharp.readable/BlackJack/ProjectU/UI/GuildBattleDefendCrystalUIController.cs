using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleDefendCrystalUIController : UIControllerBase
{
	private const int s_totalHp = 10000;

	[AutoBind("./ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_blueHpImage;

	[AutoBind("./YellowProcessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_yellowHpImage;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hpText;

	public void UpdateItem(int p1, bool p2)
	{
		int num = 10000 - p1;
		num = ((num >= 0) ? num : 0);
		if (p2 || num <= 0)
		{
			m_hpText.text = "0%";
			m_blueHpImage.SetActiveSafely(p2: false);
			m_yellowHpImage.SetActiveSafely(p2: false);
			return;
		}
		float num2 = (float)ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCrystalHpRecoverPercent) * 1f / 10000f;
		m_blueHpImage.fillAmount = num2;
		float num3 = (float)num * 1f / 10000f;
		m_yellowHpImage.fillAmount = num3;
		m_hpText.text = $"{(int)(num3 * 100f)}%";
		m_blueHpImage.SetActiveSafely(p2: true);
		m_yellowHpImage.SetActiveSafely(num3 > num2);
	}

	public void SetUnknown()
	{
		float fillAmount = (float)ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCrystalHpRecoverPercent) * 1f / 10000f;
		m_hpText.text = "? ? ?";
		m_blueHpImage.fillAmount = fillAmount;
		m_blueHpImage.SetActiveSafely(p2: true);
		m_yellowHpImage.fillAmount = 1f;
		m_yellowHpImage.SetActiveSafely(p2: true);
		m_blueHpImage.fillAmount = 1f;
		m_yellowHpImage.fillAmount = 1f;
	}
}
