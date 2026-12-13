using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleBuildMissionItemController : ScrollItemBaseUIController
{
	private ConfigDataMissionInfo m_curMission;

	[AutoBind("./StateGroup/GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoBtn;

	[AutoBind("./StateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnStateCtrl;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	[AutoBind("./ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueTxt;

	[AutoBind("./ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progessBar;

	public event Action<int> EventOnGotoClick;

	private void Awake()
	{
		m_gotoBtn.OnClick.AddListener(OnGotoBtnClick);
	}

	public void UpdateInfo(int _1)
	{
		m_curMission = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_valueTxt.text = $"<size=40><color=#F19149FF>{_1}</color></size>/{100}";
		if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && m_curMission != null)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024mxD(_1);
			bool flag = iLBGamePlayerProcessingMissionBase?._0024tHe() ?? false;
			float num = m_curMission._0024tjb(0);
			float num2 = ((iLBGamePlayerProcessingMissionBase != null) ? ((float)iLBGamePlayerProcessingMissionBase._0024THe() * 1f) : num);
			bool flag2 = m_curMission.CompleteCondList.Count > 0 && !IsNotGotoMission(m_curMission.CompleteCondList.get_Item(0));
			m_btnStateCtrl.SetToUIStateExtra(flag ? "Done" : "Goto");
			m_gotoBtn.SetActiveSafely(!flag & flag2);
			if (m_curMission != null)
			{
				string text = ConfigDataUtils._0024MGb(m_curMission.TitleStrKey);
				m_titleTxt.text = text;
			}
			m_progessBar.fillAmount = num2 / num;
			m_valueTxt.text = $"<size=40><color=#F19149FF>{num2}</color></size>/{num}";
		}
	}

	private bool IsNotGotoMission(MissionCompleteCondInfo _1)
	{
		return _1.CondType == MissionCompleteCondType.MissionCompleteCondType_PlayerLoginDays;
	}

	private void OnGotoBtnClick()
	{
		if (EventOnGotoClick != null)
		{
			EventOnGotoClick((m_curMission != null) ? m_curMission.ID : ItemIndex);
		}
	}
}
