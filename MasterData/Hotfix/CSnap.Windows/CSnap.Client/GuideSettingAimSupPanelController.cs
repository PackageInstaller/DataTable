using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class GuideSettingAimSupPanelController : APanelController
{
	private MonoGuideSettingAimSupPanelController monoData;

	private UIImageCarousel rawCarousel1;

	private UIImageCarousel rawCarousel2;

	private bool smartAim = true;

	private string audioButtonSound = "play_ui_ClickSmallType_select";

	private string OpenPanelAudio = "play_ui_entertype_big";

	private string ClosePanelAudio = "play_ui_entertype_big";

	protected override void OnOpen()
	{
		base.OnOpen();
		UIUtils.SetActive(monoData.imgChoose1.gameObject, flag: false);
		UIUtils.SetActive(monoData.imgChoose2.gameObject, flag: false);
		rawCarousel1 = monoData.rawimgIcon1.GetComponent<UIImageCarousel>();
		rawCarousel2 = monoData.rawimgIcon2.GetComponent<UIImageCarousel>();
		smartAim = true;
		rawCarousel1?.InitAndPlay();
		rawCarousel2?.StopPlaying();
		AudioManager.Instance.PostVFXEvent(OpenPanelAudio);
	}

	protected override void OnClose()
	{
		base.OnClose();
		rawCarousel1?.StopPlaying();
		rawCarousel1 = null;
		rawCarousel2?.StopPlaying();
		rawCarousel2 = null;
		AudioManager.Instance.PostVFXEvent(ClosePanelAudio);
	}

	private void OnToggle1SelectClick(bool select)
	{
		if (select)
		{
			smartAim = true;
			UIUtils.SetActive(monoData.imgChoose1.gameObject, flag: true);
			UIUtils.SetActive(monoData.imgChoose2.gameObject, flag: false);
			rawCarousel1?.InitAndPlay();
			rawCarousel2?.StopPlaying();
			AudioManager.Instance.PostVFXEvent(audioButtonSound);
		}
	}

	private void OnToggle2SelectClick(bool select)
	{
		if (select)
		{
			smartAim = false;
			UIUtils.SetActive(monoData.imgChoose1.gameObject, flag: false);
			UIUtils.SetActive(monoData.imgChoose2.gameObject, flag: true);
			rawCarousel2?.InitAndPlay();
			rawCarousel1?.StopPlaying();
			AudioManager.Instance.PostVFXEvent(audioButtonSound);
		}
	}

	private void OnConfirm()
	{
		if (smartAim)
		{
			ModelFacade4All.GetModel<ModelSetting>()?.AimModeToSmartAim(forceChangeGlobalSetting: true);
		}
		else
		{
			ModelFacade4All.GetModel<ModelSetting>()?.AimModeToAutoAim(forceChangeGlobalSetting: true);
		}
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoGuideSettingAimSupPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnConfirm);
		monoData.toggleInfo1.onValueChanged.AddListener(OnToggle1SelectClick);
		monoData.toggleInfo2.onValueChanged.AddListener(OnToggle2SelectClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(OnConfirm);
		monoData.toggleInfo1.onValueChanged.RemoveListener(OnToggle1SelectClick);
		monoData.toggleInfo2.onValueChanged.RemoveListener(OnToggle2SelectClick);
	}
}
