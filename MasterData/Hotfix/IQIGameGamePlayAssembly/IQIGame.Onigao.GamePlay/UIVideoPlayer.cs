using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIVideoPlayer : UIEntityWindow
{
	protected class UIB_UIVideoPlayer
	{
		public ExRawImage videoPlayer { get; protected set; }

		public CanvasGroup alpha { get; protected set; }

		public ExButton skip { get; protected set; }

		public ExText skipCountdown { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExRawImage>("videoPlayer", out var value);
			videoPlayer = value;
			__binding.TryGetVariableValue<CanvasGroup>("alpha", out var value2);
			alpha = value2;
			__binding.TryGetVariableValue<ExButton>("skip", out var value3);
			skip = value3;
			__binding.TryGetVariableValue<ExText>("skipCountdown", out var value4);
			skipCountdown = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIVideoPlayer",
		layer = EUILayer.Middle,
		businessType = 2
	};

	private VideoPlayerForUI videoPlayer;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIVideoPlayer ui { get; set; }

	public ExRawImage panel => ui.videoPlayer;

	public CanvasGroup alphaCtrl => ui.alpha;

	protected override void BeforeInit()
	{
		ui = new UIB_UIVideoPlayer();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.skip.onClick.AddListener(OnSkipClicked);
		SetSkipActive(active: false);
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
		SetSkipActive(active: false);
	}

	protected override void OnDispose()
	{
		ui.skip.onClick.RemoveListener(OnSkipClicked);
	}

	private void OnSkipClicked()
	{
		Singleton<CommonVideoPlayManager>.Instance.SkipVideo();
	}

	public void SetSkipActive(bool active)
	{
		ui.skipCountdown.SetActive(isActive: false);
		ui.skip.gameObject.SetActive(active);
	}

	public void SetSkipCountdown(int seconds)
	{
		ui.skip.gameObject.SetActive(value: false);
		ui.skipCountdown.text = APICommon.GetVideoSkipCountdownText(seconds);
		ui.skipCountdown.SetActive(isActive: true);
	}

	public async UniTask Play(string videoPath, bool loop = false, float speed = 1f, bool useAlpha = false)
	{
		videoPlayer = ManagerCenter.Video.GetVideoPlayerForUI(useAlpha);
		ui.videoPlayer.gameObject.SetActive(value: true);
		videoPlayer.SetVideoTarget(ui.videoPlayer);
		await videoPlayer.Play(videoPath, loop, speed);
	}
}
