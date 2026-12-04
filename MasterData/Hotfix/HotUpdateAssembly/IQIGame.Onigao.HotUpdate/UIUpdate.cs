using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

namespace IQIGame.Onigao.HotUpdate;

public class UIUpdate
{
	private UpdateAlertPanel _alertPanel;

	public ExSlider progress { get; protected set; }

	public VideoPlayer video { get; protected set; }

	public ExButton buttonRestartVideo { get; protected set; }

	public ExButton buttonStopVideo { get; protected set; }

	public ExToggle toggleMute { get; protected set; }

	public AudioSource defaultAudio { get; protected set; }

	public GameObject alertPanel { get; protected set; }

	public TextMeshProUGUI textInfo { get; protected set; }

	public TextMeshProUGUI textSpeed { get; protected set; }

	public TextMeshProUGUI textError { get; protected set; }

	public TextMeshProUGUI textBtnRestart { get; protected set; }

	public TextMeshProUGUI textToggleMute { get; protected set; }

	public TextMeshProUGUI textBtnStop { get; protected set; }

	public GameObject gameObject { get; private set; }

	public virtual void InitBinding(ObjectBinding __binding)
	{
		__binding.TryGetVariableValue<ExSlider>("progress", out var value);
		progress = value;
		__binding.TryGetVariableValue<VideoPlayer>("video", out var value2);
		video = value2;
		__binding.TryGetVariableValue<ExButton>("buttonRestartVideo", out var value3);
		buttonRestartVideo = value3;
		__binding.TryGetVariableValue<ExButton>("buttonStopVideo", out var value4);
		buttonStopVideo = value4;
		__binding.TryGetVariableValue<ExToggle>("toggleMute", out var value5);
		toggleMute = value5;
		__binding.TryGetVariableValue<AudioSource>("defaultAudio", out var value6);
		defaultAudio = value6;
		__binding.TryGetVariableValue<GameObject>("alertPanel", out var value7);
		alertPanel = value7;
		__binding.TryGetVariableValue<TextMeshProUGUI>("textInfo", out var value8);
		textInfo = value8;
		__binding.TryGetVariableValue<TextMeshProUGUI>("textSpeed", out var value9);
		textSpeed = value9;
		__binding.TryGetVariableValue<TextMeshProUGUI>("textError", out var value10);
		textError = value10;
		__binding.TryGetVariableValue<TextMeshProUGUI>("textBtnRestart", out var value11);
		textBtnRestart = value11;
		__binding.TryGetVariableValue<TextMeshProUGUI>("textToggleMute", out var value12);
		textToggleMute = value12;
		__binding.TryGetVariableValue<TextMeshProUGUI>("textBtnStop", out var value13);
		textBtnStop = value13;
	}

	public void Init(GameObject gameObject, bool autoPlayVideo = false)
	{
		this.gameObject = gameObject;
		InitBinding(this.gameObject.GetComponent<ObjectBinding>());
		textBtnRestart.text = UpdateUIMgr.i18nAset.TextBtnRestart;
		textBtnStop.text = UpdateUIMgr.i18nAset.TextBtnStop;
		textToggleMute.text = UpdateUIMgr.i18nAset.TextToggleMute;
		_alertPanel = new UpdateAlertPanel();
		_alertPanel.Init(alertPanel);
		Clean();
		toggleMute.isOn = false;
		video.playOnAwake = false;
		AddListeners();
		if (autoPlayVideo)
		{
			RestartVideo();
		}
		else
		{
			OnClickBtnStopVideo();
		}
	}

	private void AddListeners()
	{
		video.started += OnVideoStarted;
		video.loopPointReached += OnVideoFinished;
		toggleMute.onValueChanged.AddListener(OnToggleMuteValueChanged);
		buttonRestartVideo.onClick.AddListener(OnClickBtnRestartVideo);
		buttonStopVideo.onClick.AddListener(OnClickBtnStopVideo);
	}

	private void RemoveListeners()
	{
		video.started -= OnVideoStarted;
		video.loopPointReached -= OnVideoFinished;
		toggleMute.onValueChanged.RemoveListener(OnToggleMuteValueChanged);
		buttonRestartVideo.onClick.RemoveListener(OnClickBtnRestartVideo);
		buttonStopVideo.onClick.RemoveListener(OnClickBtnStopVideo);
	}

	private void OnToggleMuteValueChanged(bool isOn)
	{
		video.SetDirectAudioMute(0, isOn);
		defaultAudio.mute = isOn;
	}

	private void OnClickBtnRestartVideo()
	{
		RestartVideo();
	}

	private void OnClickBtnStopVideo()
	{
		video.Stop();
		OnVideoFinished(video);
	}

	private void OnVideoStarted(VideoPlayer source)
	{
		buttonStopVideo.gameObject.SetActive(value: true);
		buttonRestartVideo.gameObject.SetActive(value: false);
		defaultAudio.enabled = false;
	}

	private void OnVideoFinished(VideoPlayer source)
	{
		video.gameObject.SetActive(value: false);
		buttonStopVideo.gameObject.SetActive(value: false);
		buttonRestartVideo.gameObject.SetActive(value: true);
		defaultAudio.enabled = true;
	}

	private void RestartVideo()
	{
		video.gameObject.SetActive(value: true);
		buttonRestartVideo.gameObject.SetActive(value: false);
		defaultAudio.enabled = false;
		video.Stop();
		video.Play();
	}

	public void ShowInfo(string msg)
	{
		textInfo.text = msg;
	}

	public void ShowCurCount(long curCount, long total)
	{
		if (total != 0L)
		{
			textInfo.text = string.Format(UpdateUIMgr.i18nAset.DownloadTxt, FormatTotalByte(total), curCount * 100 / total);
			progress.value = (float)((double)curCount / (double)total);
		}
	}

	public void ShowCurSpeed(double speed)
	{
		if (speed != 0.0 || !(textSpeed.text == ""))
		{
			textSpeed.text = string.Format(UpdateUIMgr.i18nAset.SpeedTxt, FormatSpeed(speed));
		}
	}

	public void ShowError(string errorMsg)
	{
		textError.text = errorMsg;
	}

	public UniTask<AlertResult> ShowAlert(string msg, string confirmText, string cancelText)
	{
		return _alertPanel.Show(msg, confirmText, cancelText);
	}

	public static string FormatSpeed(double bytesPerSecond)
	{
		if (bytesPerSecond >= 1073741824.0)
		{
			return $"{bytesPerSecond / 1073741824.0:F2} GB/s";
		}
		if (bytesPerSecond >= 1048576.0)
		{
			return $"{bytesPerSecond / 1048576.0:F2} MB/s";
		}
		if (bytesPerSecond >= 1024.0)
		{
			return $"{bytesPerSecond / 1024.0:F2} KB/s";
		}
		return $"{bytesPerSecond:F0} B/s";
	}

	public static string FormatTotalByte(long value)
	{
		if ((double)value >= 1073741824.0)
		{
			return $"{(double)value / 1073741824.0:F1}GB";
		}
		return $"{value / 1048576}MB";
	}

	public void Clean()
	{
		textSpeed.text = string.Empty;
		textInfo.text = string.Empty;
		textError.text = string.Empty;
		progress.value = 0f;
		_alertPanel.Hide();
	}

	public void Dispose()
	{
		RemoveListeners();
		_alertPanel.Dispose();
		Object.Destroy(gameObject);
		gameObject = null;
	}
}
