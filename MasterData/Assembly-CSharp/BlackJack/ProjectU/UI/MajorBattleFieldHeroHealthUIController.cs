using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldHeroHealthUIController : UIControllerBase
{
	[AutoBind("./HeroIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_portrait;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_slotState;

	[AutoBind("./HealthBar", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_healthState;

	[AutoBind("./HealthBar/Blood", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_blood;

	[AutoBind("./HealthBar/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_percent;

	public void Refresh(int p1, MajorBattleFieldTeamInfo p2, string p3 = "Empty")
	{
		if (!p2.CharHpRemainPercent.TryGetValue(p1, out var value))
		{
			value = 10000;
		}
		value = Mathf.Clamp(value, 0, 10000);
		m_portrait.SetSpriteSafely((p1 == 0) ? null : ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1).GetCharacterCircleHeadIconPath());
		if (m_slotState != null)
		{
			m_slotState.SetToUIStateExtra((p1 != 0) ? "Normal" : p3);
		}
		if (p1 != 0)
		{
			m_healthState.SetToUIStateExtra((value < 5000) ? "Red" : "Green");
		}
		m_blood.fillAmount = (float)value / 10000f;
		m_percent.SetTextSafely((p1 == 0) ? string.Empty : (((float)value / 100f).ToString("0") + "%"));
	}
}
