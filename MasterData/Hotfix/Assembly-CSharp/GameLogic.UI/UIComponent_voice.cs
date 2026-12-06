using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_voice : UIComponentBase
{
	private static readonly string LOCAL_PLAY_RECORD = "ArchiveVoice";

	public UI2DSprite uiSprite_prog;

	public UILabel uiLabel_name;

	public UIWidget uiWidget_play;

	public UIWidget uiWidget_stop;

	public GameObject uiObj_lock;

	public GameObject uiObj_unlock;

	public GameObject uiObj_new;

	private GameData_CharacterVoice _data;

	private bool _lock;

	private bool _isPlaying;

	private string _recordKey = string.Empty;

	private Action _voiceEnd;

	private TweenFillAmount _tween;

	public override void Reset()
	{
		_data = null;
		_lock = false;
		_isPlaying = false;
		_recordKey = string.Empty;
		_voiceEnd = null;
	}

	public override void DoClick()
	{
		base.DoClick();
		if (_data == null || _lock || string.IsNullOrEmpty(_data.voice))
		{
			return;
		}
		GameData_CharacterVoice data = _data;
		_isPlaying = !_isPlaying;
		if (_tween != null)
		{
			_tween.Finish();
			_tween = null;
			uiSprite_prog.fillAmount = 1f;
		}
		RefreshState();
		if (_isPlaying)
		{
			_voiceEnd = () =>
			{
				_isPlaying = false;
				RefreshState();
				Singleton<SignalManager>.Get().Find<Signal_Archive_VoiceWordsEnd>()?.Invoke(data);
				if (_tween != null)
				{
					_tween.Finish();
					_tween = null;
					uiSprite_prog.fillAmount = 1f;
				}
			};
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().PlayVoice(data.voice, _voiceEnd, PlayDurationAnim);
				Singleton<SignalManager>.Get().Find<Signal_Archive_VoiceWordsStart>()?.Invoke(data);
			}
		}
		else
		{
			_voiceEnd = null;
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				Singleton<SignalManager>.Get().Find<Signal_Archive_VoiceWordsEnd>()?.Invoke(data);
				MonoSingleton<WwiseAudioMgr>.Get().StopVoice();
				if (_tween != null)
				{
					_tween.Finish();
					_tween = null;
					uiSprite_prog.fillAmount = 1f;
				}
			}
		}
		GLMisc.SetActive(uiObj_new, in_enable: false);
		GLMisc.SetTagNotValid(_recordKey);
		SSReport.VoiceCheck(_data);
	}

	public void RefreshData(GameData_CharacterVoice data, Buddy ownBuddy, bool isPlaying)
	{
		if (data != null)
		{
			_data = data;
			_isPlaying = isPlaying;
			_recordKey = ownBuddy.ID + LOCAL_PLAY_RECORD + _data.scene;
			uiLabel_name.text = data.name;
			RefreshState();
			SetLock(unlock: true);
		}
	}

	public void SetLock(bool unlock)
	{
		_lock = !unlock;
		if (!_lock)
		{
			GLMisc.SetActive(uiObj_lock, in_enable: false);
			GLMisc.SetActive(uiObj_unlock, in_enable: true);
			if (!string.IsNullOrEmpty(_recordKey))
			{
				bool flag = GLMisc.CheckTagNotValid(_recordKey);
				GLMisc.SetActive(uiObj_new, !flag);
			}
			else
			{
				GLMisc.SetActive(uiObj_new, in_enable: false);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_lock, in_enable: true);
			GLMisc.SetActive(uiObj_unlock, in_enable: false);
			GLMisc.SetActive(uiObj_new, in_enable: false);
		}
	}

	private void RefreshState()
	{
		if (_isPlaying)
		{
			uiWidget_play.alpha = 0f;
			uiWidget_stop.alpha = 1f;
		}
		else
		{
			uiWidget_play.alpha = 1f;
			uiWidget_stop.alpha = 0f;
		}
	}

	private void PlayDurationAnim(float duration)
	{
		_tween = UITweener.Begin<TweenFillAmount>(uiSprite_prog.gameObject, duration);
		_tween.from = 0f;
		_tween.to = 1f;
		_tween.ignoreTimeScale = false;
	}
}
