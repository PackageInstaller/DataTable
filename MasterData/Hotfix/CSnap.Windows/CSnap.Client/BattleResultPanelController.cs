using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class BattleResultPanelController : APanelController
{
	private const string Ani_Victory = "Ani_BattlePVEResultPanelController_In_V";

	private const string Ani_Defeat = "Ani_BattlePVEResultPanelController_In_S";

	private MonoBattleResultPanelController monoData;

	private const string Sound_Victory = "play_ui_victory";

	private const string Sound_Defeat = "play_ui_failed";

	private Texture2D _screenTexture;

	private string _screenCaptureHandle;

	protected override void OnOpen()
	{
		UIUtils.SetActive(monoData.rawImgScreen.gameObject, flag: false);
		if (Data != null)
		{
			BattleResData battleResData = Data as BattleResData;
			Draw(battleResData.id);
		}
	}

	private void OnFadeInFinish(IUIScreenController obj)
	{
		_screenCaptureHandle = MonoSingleton<ScreenCaptureManager>.Instance.RequestScreenCapture(OnRawScreenCaptureCompleted);
	}

	private void OnRawScreenCaptureCompleted(Texture2D tex)
	{
		_screenTexture = tex;
		monoData.rawImgScreen.texture = _screenTexture;
		UIUtils.SetActive(monoData.rawImgScreen.gameObject, flag: true);
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Draw(int tipsId)
	{
		TipsConfig tipsConfig = PbConfigManager.GetTables().TbTipsConfig.Get(tipsId);
		if (tipsConfig.AudioId.Length != 0)
		{
			BattleTipsController.Instance.AddAudio(tipsConfig.AudioId[0]);
		}
		UIUtils.SetActive(monoData.goVictory, tipsId == 1200);
		UIUtils.SetActive(monoData.goStop, tipsId == 1300);
		switch (tipsConfig.Id)
		{
		case 1200:
			AudioManager.Instance.PostVFXEvent("play_ui_victory");
			AnimName_fadeIn = "Ani_BattlePVEResultPanelController_In_V";
			break;
		case 1300:
			AudioManager.Instance.PostVFXEvent("play_ui_failed");
			AnimName_fadeIn = "Ani_BattlePVEResultPanelController_In_S";
			break;
		}
	}

	private void OnBtnMaskClick()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResultPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnMask.onClick.AddListener(OnBtnMaskClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnMask.onClick.RemoveListener(OnBtnMaskClick);
	}
}
