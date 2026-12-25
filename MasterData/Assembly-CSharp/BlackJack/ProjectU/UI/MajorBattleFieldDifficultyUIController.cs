using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldDifficultyUIController : UIControllerBase
{
	[AutoBind("./Root/Detail/DiffcultyGroup/TipText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tip;

	[AutoBind("./Root/Detail/ResetButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_resetLabel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_background;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_close;

	[AutoBind("./Root/Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirm;

	[AutoBind("./Root/Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public UIGraphicGrayComponent m_confirmGray;

	[AutoBind("./Root/Detail/ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reset;

	[AutoBind("./Root/Detail/DiffcultyGroup/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_currentState;

	[AutoBind("./Root/Detail/DiffcultyGroup/ButtonGroup/NormalGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_normal;

	[AutoBind("./Root/Detail/DiffcultyGroup/ButtonGroup/NormalGroup", AutoBindAttribute.InitState.NotInit, false)]
	public UIGraphicGrayComponent m_normalGray;

	[AutoBind("./Root/Detail/DiffcultyGroup/ButtonGroup/NormalGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_normalState;

	[AutoBind("./Root/Detail/DiffcultyGroup/ButtonGroup/NormalGroup/LevelGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_normalLevel;

	[AutoBind("./Root/Detail/DiffcultyGroup/ButtonGroup/HardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_hard;

	[AutoBind("./Root/Detail/DiffcultyGroup/ButtonGroup/HardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public UIGraphicGrayComponent m_hardGray;

	[AutoBind("./Root/Detail/DiffcultyGroup/ButtonGroup/HardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_hardState;

	[AutoBind("./Root/Detail/DiffcultyGroup/ButtonGroup/HardGroup/LevelGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hardLevel;

	[AutoBind("./Root/Detail/DiffcultyGroup/ButtonGroup/ChallengeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_challenge;

	[AutoBind("./Root/Detail/DiffcultyGroup/ButtonGroup/ChallengeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public UIGraphicGrayComponent m_challengeGray;

	[AutoBind("./Root/Detail/DiffcultyGroup/ButtonGroup/ChallengeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_challengeState;

	[AutoBind("./Root/Detail/DiffcultyGroup/ButtonGroup/ChallengeGroup/LevelGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_challengeLevel;

	public UIProcess CreateShowPanelState(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void Refresh(List<int> p1, int p2, int p3)
	{
		RefreshOption(m_normal, m_normalGray, m_normalState, m_normalLevel, p1, 0, p2, p3);
		RefreshOption(m_hard, m_hardGray, m_hardState, m_hardLevel, p1, 1, p2, p3);
		RefreshOption(m_challenge, m_challengeGray, m_challengeState, m_challengeLevel, p1, 2, p2, p3);
		int num = p1.IndexOf(p2);
		if (num >= 0 && num < 3)
		{
			m_currentState.SetToUIStateExtra(num switch
			{
				1 => "Hard", 
				0 => "Normal", 
				_ => "Challenge", 
			}, p2: true);
		}
		m_confirm.interactable = p2 > 0 && p3 < p2 && p1.Contains(p3);
		m_confirmGray.SetGrayState(!m_confirm.interactable);
		m_reset.interactable = p2 > 0;
	}

	private void RefreshOption(ButtonEx p1, UIGraphicGrayComponent p2, CommonUIStateController p3, Text p4, List<int> p5, int p6, int p7, int p8)
	{
		int num = ((p6 < p5.Count) ? p5.get_Item(p6) : 0);
		p4.SetTextSafely((num == 0) ? string.Empty : num.ToString());
		p1.interactable = num > 0 && num <= p7;
		p3.SetToUIStateExtra((num > 0 && num == p8) ? "Select" : "UnSelect", p2: true);
		p2.SetGrayState(!p1.interactable);
	}
}
