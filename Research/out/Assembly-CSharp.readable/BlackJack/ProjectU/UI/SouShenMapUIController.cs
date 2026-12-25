using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenMapUIController : UIControllerBase
{
	private int m_areaId;

	private ConfigDataSouShenExploreAreaInfo m_areaConfig;

	public SouShenDateTimeUIController m_dateTimeUICtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Root/LeftTopGroup/RegionalProgress", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_progressButton;

	[AutoBind("./Root/LeftTopGroup/RegionalProgress", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_progressRoot;

	[AutoBind("./Root/LeftTopGroup/RegionalProgress/ChestButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardStateCtrl;

	[AutoBind("./Root/LeftTopGroup/RegionalProgress/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_progressSlider;

	[AutoBind("./Root/LeftTopGroup/RegionalProgress/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressText;

	[AutoBind("./Root/LeftBottomGroup/Joystick", AutoBindAttribute.InitState.NotInit, false)]
	public SimpleJoystick m_joystick;

	[AutoBind("./Root/LeftBottomGroup/Joystick", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_joystickStatCtrl;

	[AutoBind("./Root/RightTimeDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_dateTimeDummy;

	[AutoBind("./Root/NewArea", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_newAreaPlaceStateCtrl;

	[AutoBind("./Root/NewArea/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_newAreaPlaceName;

	[AutoBind("./Root/BacktoGuildHallButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backToHallButton;

	[AutoBind("./Root/BacktoGuildHallButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_backToHallButtonStateCtrl;

	[AutoBind("./Root/MiniMapButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_miniMapButton;

	[AutoBind("./Root/BookButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bookButton;

	[AutoBind("./Root/BacktoGuildHallButton/RedPointRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hallRedPointRoot;

	[AutoBind("./UIOrEffect", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_screenEffectUICtrl;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_dateTimeUICtrl = SouShenDateTimeUIController.CreateUIController(m_dateTimeDummy, p2: false);
		m_joystick.Initialize();
		m_joystick.EventOnDragBegin += OnJoystickDragBegin;
		m_joystick.EventOnDragEnd += OnJoystickDragEnd;
	}

	public void InitState(int p1)
	{
		ResetJoystickState();
		string p2 = "Normal";
		if (m_screenEffectUICtrl.GetUIStateDescByName(p1.ToString()) != null)
		{
			p2 = p1.ToString();
		}
		m_screenEffectUICtrl.SetToUIStateExtra(p2);
	}

	public void ResetJoystickState()
	{
		m_joystickStatCtrl.SetToUIStateExtra("Inactivate", p2: true);
		m_joystick.ResetPosition();
	}

	public void UpdateView(int p1, bool p2)
	{
		m_areaId = p1;
		m_areaConfig = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(m_areaId);
		UpdateAreaProgress();
		m_dateTimeUICtrl.UpdateView(m_areaId, p2);
		UpdateFunOpen();
	}

	public void UpdateFunOpen()
	{
		m_bookButton.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SouShenMentorVolume, p2: false));
		m_backToHallButtonStateCtrl.SetToUIStateExtra(m_areaConfig.HideLuanKongBtn ? "Gray" : "Normal");
		m_backToHallButton.SetActiveSafely(HallUtils.IsHallOpen(p1: false));
		m_hallRedPointRoot.SetActiveSafely(!m_areaConfig.HideLuanKongBtn);
	}

	public void ShowNewAreaPlace(string p1)
	{
		m_newAreaPlaceName.text = p1;
		m_newAreaPlaceStateCtrl.SetToUIStateExtra("Show");
	}

	public void Tick(bool p1)
	{
	}

	public void OnEventFinishedEnd()
	{
	}

	private void UpdateAreaProgress()
	{
		m_progressRoot.SetActiveSafely(p2: false);
	}

	private void OnJoystickDragBegin()
	{
		m_joystickStatCtrl.SetToUIStateExtra("Activate", p2: false, p3: false);
	}

	private void OnJoystickDragEnd()
	{
		m_joystickStatCtrl.SetToUIStateExtra("Inactivate", p2: false, p3: false);
	}
}
