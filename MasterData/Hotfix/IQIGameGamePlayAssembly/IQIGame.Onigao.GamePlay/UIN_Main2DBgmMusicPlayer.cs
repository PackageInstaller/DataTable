using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Main2DBgmMusicPlayer : UIBaseNode
{
	protected class UIB_UIN_Main2DBgmMusicPlayer
	{
		public RectTransform discRotateNode { get; protected set; }

		public ExImage icon { get; protected set; }

		public ExText textName { get; protected set; }

		public ExSlider timeSlider { get; protected set; }

		public ExText textTime { get; protected set; }

		public ExButton btnPrev { get; protected set; }

		public ExButton btnNext { get; protected set; }

		public ExButton btnPlay { get; protected set; }

		public ExButton btnSingleLoop { get; protected set; }

		public ExButton btnSequence { get; protected set; }

		public ExButton btnRandom { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("discRotateNode", out var value);
			discRotateNode = value;
			__binding.TryGetVariableValue<ExImage>("icon", out var value2);
			icon = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<ExSlider>("timeSlider", out var value4);
			timeSlider = value4;
			__binding.TryGetVariableValue<ExText>("textTime", out var value5);
			textTime = value5;
			__binding.TryGetVariableValue<ExButton>("btnPrev", out var value6);
			btnPrev = value6;
			__binding.TryGetVariableValue<ExButton>("btnNext", out var value7);
			btnNext = value7;
			__binding.TryGetVariableValue<ExButton>("btnPlay", out var value8);
			btnPlay = value8;
			__binding.TryGetVariableValue<ExButton>("btnSingleLoop", out var value9);
			btnSingleLoop = value9;
			__binding.TryGetVariableValue<ExButton>("btnSequence", out var value10);
			btnSequence = value10;
			__binding.TryGetVariableValue<ExButton>("btnRandom", out var value11);
			btnRandom = value11;
		}
	}

	private const float DiscRotateSpeed = 18f;

	private bool _isPlaying;

	private bool _isListMusic;

	private int _TotalDuration;

	private float _updateProgressTimer;

	private bool _isDragingSlider;

	private float _waitingSetTimeValue;

	protected UIB_UIN_Main2DBgmMusicPlayer ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public int musicCid { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Main2DBgmMusicPlayer();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.timeSlider.onValueChanged.AddListener(OnTimeSliderValueChanged);
		ui.timeSlider.onPointerUp.AddListener(OnTimeSliderPointerUp);
		ui.btnPlay.onClick.AddListener(OnClickBtnPlay);
		ui.btnPrev.onClick.AddListener(OnClickBtnPrev);
		ui.btnNext.onClick.AddListener(OnClickBtnNext);
		ui.btnSequence.onClick.AddListener(OnClickBtnLoopMode);
		ui.btnSingleLoop.onClick.AddListener(OnClickBtnLoopMode);
		ui.btnRandom.onClick.AddListener(OnClickBtnLoopMode);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<bool>(MsgEventType.PlayingLibMusicChanged, OnMusicChanged);
		uiMsgDispatcher.AddListener<MusicPlaylistNextMode>(MsgEventType.MusicPlaylistNextModeChanged, OnPlaylistNextModeChanged);
	}

	protected override void OnDispose()
	{
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		if (!_isPlaying)
		{
			return;
		}
		Vector3 eulerAngles = ui.discRotateNode.transform.rotation.eulerAngles;
		float z = eulerAngles.z;
		z -= 18f * dt;
		z %= -360f;
		eulerAngles.z = z;
		ui.discRotateNode.transform.rotation = Quaternion.Euler(eulerAngles);
		_updateProgressTimer += unscaledDt;
		if (_updateProgressTimer > 1f && !_isDragingSlider)
		{
			float num = Singleton<MusicLibraryModule>.Instance.GetPlayedMilliSec().MillisecToSec();
			if (_waitingSetTimeValue > 0f && num < _waitingSetTimeValue)
			{
				num = _waitingSetTimeValue;
			}
			else
			{
				_waitingSetTimeValue = 0f;
			}
			ui.timeSlider.SetValueWithoutNotify(num / (float)_TotalDuration);
			ui.textTime.text = APICommon.SecondsToHMS2((int)num);
			_updateProgressTimer = 0f;
		}
	}

	private void OnMusicChanged(bool isPlaylist)
	{
		SetMusic(musicCid, isPlaylist);
	}

	private void OnPlaylistNextModeChanged(MusicPlaylistNextMode loopMode)
	{
		RefreshLoopMode(loopMode);
	}

	public void SetMusic(int musicCid, bool isListMusic)
	{
		if (this.musicCid != musicCid)
		{
			_waitingSetTimeValue = 0f;
		}
		this.musicCid = musicCid;
		_isListMusic = isListMusic;
		_isPlaying = musicCid == Singleton<MusicLibraryModule>.Instance.playingMusic;
		CfgMusic cfgMusic = TableCenter.music.Get(musicCid);
		_TotalDuration = cfgMusic.Duration;
		if (_isPlaying)
		{
			_TotalDuration = (int)Singleton<MusicLibraryModule>.Instance.curMusicTotalTime.MillisecToSec();
		}
		AdjustDiscRotation();
		SetImageSprite(ui.icon, cfgMusic.Icon_fullPath);
		ui.textName.text = cfgMusic.Name;
		float num = 0f;
		if (_isPlaying)
		{
			num = Singleton<MusicLibraryModule>.Instance.GetPlayedMilliSec().MillisecToSec();
		}
		ui.timeSlider.SetValueWithoutNotify(num / (float)_TotalDuration);
		ui.textTime.text = APICommon.SecondsToHMS2((int)num);
		RefreshLoopMode();
	}

	private void AdjustDiscRotation()
	{
		if (!_isPlaying)
		{
			ui.discRotateNode.transform.rotation = Quaternion.identity;
		}
	}

	private void OnTimeSliderValueChanged(float value)
	{
		_isDragingSlider = true;
	}

	private void OnTimeSliderPointerUp()
	{
		_isDragingSlider = false;
		if (musicCid == Singleton<MusicLibraryModule>.Instance.playingMusic)
		{
			Singleton<MusicLibraryModule>.Instance.SetCurMusicStartTime(ui.timeSlider.value);
			_waitingSetTimeValue = ui.timeSlider.value * (float)_TotalDuration;
			ui.textTime.text = APICommon.SecondsToHMS2((int)_waitingSetTimeValue);
		}
	}

	private void OnClickBtnPlay()
	{
		if (Singleton<MusicLibraryModule>.Instance.playingMusic != musicCid)
		{
			if (musicCid == 0)
			{
				LogGame.LogError("music id == 0");
			}
			else if (_isListMusic)
			{
				Singleton<MusicLibraryModule>.Instance.PlayMusicInPlaylist(musicCid, 0);
			}
			else
			{
				Singleton<MusicLibraryModule>.Instance.PlayMusicInLib(musicCid, 0);
			}
		}
	}

	private void OnClickBtnPrev()
	{
		if (_isListMusic)
		{
			Singleton<MusicLibraryModule>.Instance.ToPrevPlaylistMusic();
		}
		else
		{
			Singleton<MusicLibraryModule>.Instance.PlayMusicInLib(musicCid, -1);
		}
	}

	private void OnClickBtnNext()
	{
		if (_isListMusic)
		{
			Singleton<MusicLibraryModule>.Instance.ToNextPlaylistMusic();
		}
		else
		{
			Singleton<MusicLibraryModule>.Instance.PlayMusicInLib(musicCid, 1);
		}
	}

	private void OnClickBtnLoopMode()
	{
		Singleton<MusicLibraryModule>.Instance.SwitchNextMode();
	}

	private void RefreshLoopMode()
	{
		RefreshLoopMode(Singleton<MusicLibraryModule>.Instance.playlistLoopMode);
	}

	private void RefreshLoopMode(MusicPlaylistNextMode loopMode)
	{
		ui.btnSequence.gameObject.SetActive(_isListMusic && loopMode == MusicPlaylistNextMode.Sequence);
		ui.btnSingleLoop.gameObject.SetActive(_isListMusic && loopMode == MusicPlaylistNextMode.SingleLoop);
		ui.btnRandom.gameObject.SetActive(_isListMusic && loopMode == MusicPlaylistNextMode.Random);
	}
}
