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

	public void UpdateView(PeakArenaTeamCharInfo _1, PeakArenaMvpInfo _1)
	{
		m_stateName = GetStateName(_1, _1);
		m_killGroup.SetActiveSafely(_1: false);
		if (_1 != null)
		{
			m_charInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharId);
			if (_1.KillNum > 0)
			{
				m_killGroup.SetActiveSafely(_1: true);
				m_killNumText.SetTextSafely(_1.KillNum);
			}
		}
	}

	public void SetState()
	{
		m_stateCtrl.SetToUIStateExtra(m_stateName);
	}

	public void SetAnchoredPosition(Vector2 _1)
	{
		RectTransform component = GetComponent<RectTransform>();
		if (component != null)
		{
			component.anchoredPosition = _1;
		}
	}

	private string GetStateName(PeakArenaTeamCharInfo _1, PeakArenaMvpInfo _1)
	{
		if (_1 == null)
		{
			return "None";
		}
		switch (_1.SpecialTag)
		{
		case PeakArenaSpecialTag.MVP:
			if (_1 != null && _1.MvpType == PeakArenaMvpType.DefendMvp)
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
