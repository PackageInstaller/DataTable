using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TeamLevelUpUIController : UIControllerBase
{
	protected enum TeamLevekShowState
	{
		Show,
		ShowEnd
	}

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickButton;

	[AutoBind("./Detail/HeroAndEngryGroup/EngryText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_engryAddText;

	[AutoBind("./Detail/HeroAndEngryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_engryAddGroup;

	[AutoBind("./Detail/HeroLevel/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelAddText;

	[AutoBind("./Detail/HeroLevel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelAddGroup;

	[AutoBind("./Detail/TeamLevelGroup/AfterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_afterText;

	[AutoBind("./Detail/TeamLevelGroup/BeforeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_beforeText;

	[AutoBind("./Detail/TeamLevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamLevel;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bGButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_showEndButton;

	[AutoBind("./Detail/EngryUpperLimitGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_engryUpperLimitGroup;

	[AutoBind("./Detail/EngryUpperLimitGroup/EngryText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_engryLimtText;

	private Action m_actionOnEnd;

	protected TeamLevekShowState m_isOpenUIState;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(Action p1 = null)
	{
		m_actionOnEnd = p1;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			m_isOpenUIState = TeamLevekShowState.Show;
			int num = projectUPlayerContext.GamePlayer._0024wjD();
			m_panelState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
			{
				m_isOpenUIState = TeamLevekShowState.ShowEnd;
			});
			AudioPlayUtility.PlaySoundIndependently("UI_LevelUpWindow_Show");
			m_beforeText.text = (num - 1).ToString();
			m_afterText.text = num.ToString();
			if (projectUPlayerContext.GamePlayer._0024wjD() == projectUPlayerContext.GamePlayer._0024WjD())
			{
				m_levelAddGroup.SetActiveSafely(p2: false);
			}
			else
			{
				m_levelAddGroup.SetActiveSafely(p2: true);
			}
			m_engryAddGroup.SetActiveSafely(p2: false);
			ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(num - 1);
			ConfigDataPlayerLevelInfo configDataPlayerLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(num);
			m_engryAddText.text = "0";
			if (configDataPlayerLevelInfo2 != null)
			{
				m_engryAddText.text = configDataPlayerLevelInfo2.Energy.ToString();
				m_engryAddGroup.SetActiveSafely(configDataPlayerLevelInfo2.Energy > 0);
			}
			m_engryUpperLimitGroup.SetActiveSafely(p2: false);
			if (configDataPlayerLevelInfo2 != null && configDataPlayerLevelInfo != null)
			{
				int num2 = configDataPlayerLevelInfo2.EnergyLimited - configDataPlayerLevelInfo.EnergyLimited;
				m_engryUpperLimitGroup.SetActiveSafely(num2 > 0);
				m_engryLimtText.text = num2.ToString();
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickButton.OnClick.AddListener(OnQuitCb);
		m_showEndButton.onClick.AddListener(OnShowEnd);
		m_bGButton.OnClick.AddListener(OnQuitCb);
	}

	private void OnQuitCb()
	{
		if (m_isOpenUIState != TeamLevekShowState.ShowEnd)
		{
			return;
		}
		LockUITask.ShowLockUI(LockUIType.GameLock);
		m_panelState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			LockUITask.HideLockUI();
			gameObject.SetActiveSafely(p2: false);
			if (m_actionOnEnd != null)
			{
				Action actionOnEnd = m_actionOnEnd;
				m_actionOnEnd = null;
				actionOnEnd();
			}
		});
	}

	private void OnShowEnd()
	{
		m_isOpenUIState = TeamLevekShowState.ShowEnd;
		m_panelState.SetToUIStateExtra("ShowEnd", p2: false, p3: true, (bool p1) =>
		{
		});
	}
}
