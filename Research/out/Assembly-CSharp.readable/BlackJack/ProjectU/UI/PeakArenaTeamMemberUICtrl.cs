using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaTeamMemberUICtrl : UIControllerBase
{
	private string m_stateName;

	private ConfigDataCharacterInfo m_charInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./KillNumberGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_killGroup;

	[AutoBind("./KillNumberGroup/Num/Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_killNumText;

	public ConfigDataCharacterInfo CharInfo => m_charInfo;

	public void UpdateView(PeakArenaTeamCharInfo p1, PeakArenaMvpInfo p2)
	{
		m_stateName = GetStateName(p1, p2);
		m_killGroup.SetActiveSafely(p2: false);
		if (p1 != null)
		{
			m_charInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
			if (p1.KillNum > 0)
			{
				m_killGroup.SetActiveSafely(p2: true);
				m_killNumText.SetTextSafely(p1.KillNum);
			}
		}
	}

	public void SetState()
	{
		m_stateCtrl.SetToUIStateExtra(m_stateName);
	}

	public void SetAnchoredPosition(Vector2 p1)
	{
		RectTransform component = GetComponent<RectTransform>();
		if (component != null)
		{
			component.anchoredPosition = p1;
		}
	}

	private string GetStateName(PeakArenaTeamCharInfo p1, PeakArenaMvpInfo p2)
	{
		if (p1 == null)
		{
			return "None";
		}
		switch (p1.SpecialTag)
		{
		case PeakArenaSpecialTag.MVP:
			if (p2 != null && p2.MvpType == PeakArenaMvpType.DefendMvp)
			{
				return "BiLeiGroup";
			}
			return "KanWangGroup";
		case PeakArenaSpecialTag.TopDamage:
			return "MaxDamage";
		case PeakArenaSpecialTag.TopDefend:
			return "MaxDamageTakenGroup";
		case PeakArenaSpecialTag.TopHeal:
			return "MaxiTreatmentGroup";
		default:
			return "None";
		}
	}
}
