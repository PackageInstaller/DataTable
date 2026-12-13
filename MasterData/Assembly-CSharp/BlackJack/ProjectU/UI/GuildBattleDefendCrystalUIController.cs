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

	public void UpdateItem(int _1, bool _1)
	{
		int num = 10000 - _1;
		num = ((num >= 0) ? num : 0);
		if (_1 || num <= 0)
		{
			m_hpText.text = "0%";
			m_blueHpImage.SetActiveSafely(_1: false);
			m_yellowHpImage.SetActiveSafely(_1: false);
			return;
		}
		float num2 = (float)ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCrystalHpRecoverPercent) * 1f / 10000f;
		m_blueHpImage.fillAmount = num2;
		float num3 = (float)num * 1f / 10000f;
		m_yellowHpImage.fillAmount = num3;
		m_hpText.text = $"{(int)(num3 * 100f)}%";
		m_blueHpImage.SetActiveSafely(_1: true);
		m_yellowHpImage.SetActiveSafely(num3 > num2);
	}

	public void SetUnknown()
	{
		float fillAmount = (float)ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCrystalHpRecoverPercent) * 1f / 10000f;
		m_hpText.text = "? ? ?";
		m_blueHpImage.fillAmount = fillAmount;
		m_blueHpImage.SetActiveSafely(_1: true);
		m_yellowHpImage.fillAmount = 1f;
		m_yellowHpImage.SetActiveSafely(_1: true);
		m_blueHpImage.fillAmount = 1f;
		m_yellowHpImage.fillAmount = 1f;
	}
}
