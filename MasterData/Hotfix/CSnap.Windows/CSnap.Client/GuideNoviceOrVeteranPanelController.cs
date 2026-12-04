using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class GuideNoviceOrVeteranPanelController : APanelController
{
	private MonoGuideNoviceOrVeteranPanelController monoData;

	private string OpenPanelAudio = "play_ui_entertype_big";

	private string ClosePanelAudio = "play_ui_entertype_big";

	private string SelectAudio = "play_ui_ClickSmallType_select";

	protected override void OnOpen()
	{
		base.OnOpen();
		MonoSingleton<GuideManager>.Instance.NoviceOrVeteran = eNoviceOrVeteran.Novice;
		AudioManager.Instance.PostVFXEvent(OpenPanelAudio);
	}

	protected override void OnClose()
	{
		AudioManager.Instance.PostVFXEvent(ClosePanelAudio);
	}

	private void OnToggle1SelectClick(bool select)
	{
		if (select)
		{
			MonoSingleton<GuideManager>.Instance.NoviceOrVeteran = eNoviceOrVeteran.Novice;
			AudioManager.Instance.PostVFXEvent(SelectAudio);
		}
	}

	private void OnToggle2SelectClick(bool select)
	{
		if (select)
		{
			MonoSingleton<GuideManager>.Instance.NoviceOrVeteran = eNoviceOrVeteran.Veteran;
			AudioManager.Instance.PostVFXEvent(SelectAudio);
		}
	}

	private void OnBtnConfirmClick()
	{
		ModelFacade4All.GetModel<ModelPlayer>().CS_SetUserPowerLevel();
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoGuideNoviceOrVeteranPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.toggleInfo1.onValueChanged.AddListener(OnToggle1SelectClick);
		monoData.toggleInfo2.onValueChanged.AddListener(OnToggle2SelectClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
		monoData.toggleInfo1.onValueChanged.RemoveListener(OnToggle1SelectClick);
		monoData.toggleInfo2.onValueChanged.RemoveListener(OnToggle2SelectClick);
	}
}
