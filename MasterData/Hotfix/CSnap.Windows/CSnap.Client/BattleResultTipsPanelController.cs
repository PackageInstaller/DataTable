using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class BattleResultTipsPanelController : APanelController
{
	private const string Ani_Victory = "Ani_BattlePVPResultPanelController_Victory_In";

	private const string Ani_Defeat = "Ani_BattlePVPResultPanelController_Fail_In";

	private const string Ani_Draw = "Ani_BattlePVPResultPanelController_Draw_In";

	private const string Sound_Victory = "play_ui_victory";

	private const string Sound_Defeat = "play_ui_failed";

	private const string Sound_Draw = "play_ui_draw";

	private MonoBattleResultTipsPanelController monoData;

	private CanvasGroup[] m_canvasGrps;

	private Animation m_ani;

	private Texture2D _screenTexture;

	private string _screenCaptureHandle;

	private uint _timer;

	protected override void OnOpen()
	{
		UIUtils.SetActive(monoData.rawImgScreen.gameObject, flag: false);
		if (Data != null)
		{
			BattleResData battleResData = Data as BattleResData;
			TipsConfig cfg = PbConfigManager.GetTables().TbTipsConfig.Get(battleResData.id);
			Draw(cfg);
		}
	}

	protected override void OnClose()
	{
		if (!string.IsNullOrEmpty(_screenCaptureHandle))
		{
			MonoSingleton<ScreenCaptureManager>.Instance.CancelScreenCapture(_screenCaptureHandle);
			_screenCaptureHandle = string.Empty;
		}
		if (_screenTexture != null)
		{
			Object.DestroyImmediate(_screenTexture);
			_screenTexture = null;
		}
		ClearTimer();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void ClearTimer()
	{
		if (_timer >= 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timer);
		}
	}

	private void Draw(TipsConfig cfg)
	{
		_ = cfg.Content.Value;
		string empty = string.Empty;
		string empty2 = string.Empty;
		BattleTipsController.Instance.AddAudio(cfg.AudioId[0]);
		switch (cfg.Id)
		{
		case 900:
			UIUtils.SetActive(m_canvasGrps[0].gameObject, flag: true);
			m_canvasGrps[1].alpha = 0f;
			m_canvasGrps[2].alpha = 0f;
			empty = "Ani_BattlePVPResultPanelController_Victory_In";
			empty2 = "play_ui_victory";
			break;
		case 1000:
			UIUtils.SetActive(m_canvasGrps[0].gameObject, flag: false);
			m_canvasGrps[1].alpha = 1f;
			m_canvasGrps[2].alpha = 0f;
			empty = "Ani_BattlePVPResultPanelController_Fail_In";
			empty2 = "play_ui_failed";
			break;
		default:
			UIUtils.SetActive(m_canvasGrps[0].gameObject, flag: false);
			m_canvasGrps[1].alpha = 0f;
			m_canvasGrps[2].alpha = 1f;
			empty = "Ani_BattlePVPResultPanelController_Draw_In";
			empty2 = "play_ui_draw";
			break;
		}
		if (m_ani != null)
		{
			m_ani.get_Item(empty).time = 0f;
			m_ani.Play(empty);
			ClearTimer();
			_timer = MonoSingleton<TimerManager>.Instance.AddTimer(OnAnimFinish, m_ani.get_Item(empty).length);
		}
		else
		{
			OnAnimFinish();
		}
		AudioManager.Instance.PostVFXEvent(empty2);
	}

	private void OnBtnCloseClick()
	{
	}

	private void OnAnimFinish()
	{
		ClearTimer();
		MonoSingleton<UIViewManager>.Instance.HideScreen("InGameWindowController");
		_screenCaptureHandle = MonoSingleton<ScreenCaptureManager>.Instance.RequestScreenCapture(OnRawScreenCaptureCompleted);
	}

	private void OnRawScreenCaptureCompleted(Texture2D tex)
	{
		_screenTexture = tex;
		monoData.rawImgScreen.texture = _screenTexture;
		UIUtils.SetActive(monoData.rawImgScreen.gameObject, flag: true);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResultTipsPanelController>();
			m_ani = monoData.Root.GetComponent<Animation>();
			m_canvasGrps = new CanvasGroup[3]
			{
				monoData.grpVictory.GetComponent<CanvasGroup>(),
				monoData.grpFail.GetComponent<CanvasGroup>(),
				monoData.grpDraw.GetComponent<CanvasGroup>()
			};
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
