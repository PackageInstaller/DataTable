using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueEnterUIController : UIControllerBase
{
	private int m_curSelectDifficultID;

	private int m_maxUnlockDifficultID;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/PlayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playBtn;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_hintBtn;

	[AutoBind("./Root/BottomGroup/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_talentBtn;

	[AutoBind("./Root/BottomGroup/Button1/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_talentRedMark;

	[AutoBind("./Root/BottomGroup/Button2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achieveBtn;

	[AutoBind("./Root/BottomGroup/Button2/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_redMark;

	[AutoBind("./Root/BottomGroup/Button3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bossBtn;

	[AutoBind("./Root/BottomGroup/GotoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_startBtn;

	[AutoBind("./Root/DifficultySelection", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_difficultParent;

	[AutoBind("./Root/DifficultySelection/TipsButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_difficultBtn;

	[AutoBind("./Root/DifficultySelection/SelectGroup/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftBtn;

	[AutoBind("./Root/DifficultySelection/SelectGroup/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightBtn;

	[AutoBind("./Root/DifficultySelection/SelectGroup/NewText", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_difficultNew;

	[AutoBind("./Root/DifficultySelection/SelectGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultLevelTxt;

	[AutoBind("./Root/DifficultySelection/TipsScrollView/ViewPort/TipsGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultDescTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_leftBtn.OnClick.AddListener(OnDifficultLeftBtnClick);
		m_rightBtn.OnClick.AddListener(OnDifficultRightBtnClick);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanelInfo(bool p1)
	{
		m_curSelectDifficultID = XiYouRogueEnterUIUtil.GetLocalGameDifficult();
		UpdateDifficultInfo();
		m_redMark.SetActiveSafely(XiYouRogueEnterUIUtil.IsMissionComplete());
		m_talentRedMark.SetActiveSafely(XiYouRogueTalentUITask.HasCanStudyTalent());
	}

	private void UpdateDifficultInfo()
	{
		int redpointMaxDifficult = XiYouRogueEnterUIUtil.GetRedpointMaxDifficult();
		m_maxUnlockDifficultID = XiYouRogueEnterUIUtil.MaxUnlockDifficultID;
		m_difficultParent.SetActiveSafely(m_maxUnlockDifficultID > ConfigDataXiyouConstInfo.ConstValue.DefaultDifficultID);
		m_difficultNew.SetActiveSafely(redpointMaxDifficult < m_maxUnlockDifficultID);
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(m_curSelectDifficultID);
		m_difficultLevelTxt.text = ((configDataXiyouDifficultyEffectInfo != null) ? configDataXiyouDifficultyEffectInfo.Name : "0");
		int num = ((m_curSelectDifficultID <= ConfigDataXiyouConstInfo.ConstValue.DefaultDifficultID) ? m_curSelectDifficultID : (ConfigDataXiyouConstInfo.ConstValue.DefaultDifficultID + 1));
		StringBuilder stringBuilder = new StringBuilder();
		for (int num2 = m_curSelectDifficultID; num2 >= num; num2--)
		{
			ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo2 = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(num2);
			if (configDataXiyouDifficultyEffectInfo2 != null)
			{
				stringBuilder.AppendLine(configDataXiyouDifficultyEffectInfo2.Desc);
			}
		}
		m_difficultDescTxt.text = stringBuilder.ToString();
		XiYouRogueEnterUIUtil.SetLocalGameDifficult(m_curSelectDifficultID);
		XiYouRogueEnterUIUtil.SetRedpointMaxDifficult(Mathf.Max(m_curSelectDifficultID, redpointMaxDifficult));
	}

	private void OnDifficultLeftBtnClick()
	{
		if (m_curSelectDifficultID > ConfigDataXiyouConstInfo.ConstValue.DefaultDifficultID)
		{
			m_curSelectDifficultID--;
		}
		UpdateDifficultInfo();
	}

	private void OnDifficultRightBtnClick()
	{
		if (m_curSelectDifficultID < m_maxUnlockDifficultID)
		{
			m_curSelectDifficultID++;
		}
		UpdateDifficultInfo();
	}
}
