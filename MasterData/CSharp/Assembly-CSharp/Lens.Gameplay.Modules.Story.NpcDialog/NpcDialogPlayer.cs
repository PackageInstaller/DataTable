using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Lens.Gameplay.Modules.Story.NpcDialog;

public class NpcDialogPlayer
{
	private NpcDialogController _controller;

	private Action _onComplete;

	private int _currentIndex;

	private NpcDialogItemData _currentData;

	private INpcDialogHandler _currentHandler;

	private AudioSourceWrap _voiceSource;

	private AudioSourceWrap _soundSource;

	private float _voiceRemainingTime;

	private bool _writerEnd;

	private bool _voiceEnd = true;

	private bool _isPaused;

	public void OnEnter(NpcDialogController controller, Action onComplete)
	{
		_controller = controller;
		_onComplete = onComplete;
		_currentIndex = 0;
		EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.StoryStart, VarList.Get() < GetStoryId());
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnStoryStart);
		PlayDialog(_controller.data.dialogIdList.get_Item(0));
	}

	public void OnExit()
	{
		StopAudio();
		_currentHandler?.Stop();
		EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.StoryEnd, VarList.Get() < GetStoryId());
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnStoryEnd);
		_controller = null;
		_onComplete = null;
	}

	public void OnUpdate(float deltaTime)
	{
		_currentHandler?.OnUpdate(deltaTime);
		if (!(_voiceRemainingTime > 0f))
		{
			return;
		}
		_voiceRemainingTime = Mathf.Max(0f, _voiceRemainingTime - deltaTime);
		if (_voiceRemainingTime <= 0f)
		{
			_voiceEnd = true;
			if (AzurWorld.StoryMgr.IsAutoPlay())
			{
				TryPlayNextDialog();
			}
		}
	}

	public void SetPause(bool isPause)
	{
		_isPaused = isPause;
	}

	public void PlayNext()
	{
		if (_currentHandler != null && !_currentHandler.CanPlayNext())
		{
			return;
		}
		StopAudio();
		if (_currentData.nextId != -1)
		{
			int nextId = _currentData.nextId;
			if (_controller.data.dialogDataDict.ContainsKey(nextId))
			{
				_currentIndex = _controller.data.dialogIdList.IndexOf(nextId);
				PlayDialog(nextId);
				return;
			}
		}
		if (_currentData.tagId > 0)
		{
			_onComplete?.Invoke();
			return;
		}
		_currentIndex++;
		if (_currentIndex >= _controller.data.dialogIdList.Count)
		{
			_onComplete?.Invoke();
		}
		else
		{
			PlayDialog(_controller.data.dialogIdList.get_Item(_currentIndex));
		}
	}

	public void JumpToDialog(int dialogId)
	{
		if (_controller.data.dialogDataDict.ContainsKey(dialogId))
		{
			_currentIndex = _controller.data.dialogIdList.IndexOf(dialogId);
			PlayDialog(dialogId);
		}
	}

	public void SkipNpcDialog()
	{
		HashSet<int> hashSet = new HashSet<int>();
		while (_currentIndex < _controller.data.dialogIdList.Count && hashSet.Add(_currentIndex))
		{
			_currentData = _controller.data.GetDataById(_controller.data.dialogIdList.get_Item(_currentIndex));
			_controller.endTag = _currentData.tagId;
			if (_currentData.HasOptions())
			{
				int gotoId = _currentData.options.get_Item(0).gotoId;
				if (_controller.data.dialogDataDict.ContainsKey(gotoId))
				{
					int num = _controller.data.dialogIdList.IndexOf(gotoId);
					if (num >= 0)
					{
						_currentIndex = num;
						continue;
					}
				}
			}
			if (_currentData.nextId != -1 && _controller.data.dialogDataDict.ContainsKey(_currentData.nextId))
			{
				int num2 = _controller.data.dialogIdList.IndexOf(_currentData.nextId);
				if (num2 >= 0)
				{
					_currentIndex = num2;
					continue;
				}
			}
			if (_currentData.tagId <= 0)
			{
			}
			break;
		}
		_onComplete?.Invoke();
	}

	private void PlayDialog(int dialogId)
	{
		StopAudio();
		_currentHandler?.Stop();
		_writerEnd = false;
		_voiceEnd = true;
		_currentData = _controller.data.GetDataById(dialogId);
		_controller.endTag = _currentData.tagId;
		_currentHandler = CreateHandler(_currentData);
		_currentHandler?.Play();
	}

	private INpcDialogHandler CreateHandler(NpcDialogItemData data)
	{
		return data.npcDialogType switch
		{
			ENpcDialogType.Dialog => (INpcDialogHandler)new NpcDialogHandler(this, data), 
			ENpcDialogType.Book => new NpcBookHandler(this, data), 
			_ => new NpcDialogHandler(this, data), 
		};
	}

	public int GetStoryId()
	{
		return _controller.storyId;
	}

	public NpcDialogController GetController()
	{
		return _controller;
	}

	public NpcDialogItemData GetCurrentData()
	{
		return _currentData;
	}

	public bool HasDialog(int dialogId)
	{
		return _controller.data.dialogDataDict.ContainsKey(dialogId);
	}

	public void PlayVoiceAudio(string voiceEventId)
	{
		if (!string.IsNullOrEmpty(voiceEventId))
		{
			string voiceEventIdBySex = StoryRuntimeHelper.GetVoiceEventIdBySex(AzurWorld.StoryMgr.IsMale, voiceEventId);
			_voiceSource = AudioManager.Play(voiceEventIdBySex);
			_voiceRemainingTime = GetAudioLength(voiceEventIdBySex);
			_voiceEnd = _voiceRemainingTime <= 0f;
		}
	}

	public void PlayVoiceAudio3D(string voiceEventId, EVoiceNpcType voiceNpcType, List<int> voiceNpcId)
	{
		if (!string.IsNullOrEmpty(voiceEventId))
		{
			string voiceEventIdBySex = StoryRuntimeHelper.GetVoiceEventIdBySex(AzurWorld.StoryMgr.IsMale, voiceEventId);
			GameObject voiceNpcGameObject = StoryRuntimeHelper.GetVoiceNpcGameObject(voiceNpcType, voiceNpcId);
			_voiceSource = AudioManager.Play(voiceEventIdBySex, voiceNpcGameObject);
			_voiceRemainingTime = GetAudioLength(voiceEventIdBySex);
			_voiceEnd = _voiceRemainingTime <= 0f;
		}
	}

	private void StopVoice()
	{
		if (_voiceSource.IsValid())
		{
			_voiceSource.Stop();
			AudioManager.FreeSource(_voiceSource);
			_voiceSource = default;
		}
	}

	public void PlaySoundAudio(string sound)
	{
		if (!string.IsNullOrEmpty(sound))
		{
			_soundSource = AudioManager.Play(sound);
		}
	}

	private void StopSound()
	{
		if (_soundSource.IsValid())
		{
			_soundSource.Stop();
			AudioManager.FreeSource(_soundSource);
			_soundSource = default;
		}
	}

	private void StopAudio()
	{
		StopVoice();
		StopSound();
		_voiceRemainingTime = 0f;
	}

	private static float GetAudioLength(string eventName)
	{
		if (string.IsNullOrEmpty(eventName))
		{
			return 0f;
		}
		int eventInfoIndex = AudioManager.GetEventInfoIndex(eventName);
		if (eventInfoIndex < 0)
		{
			return 0f;
		}
		string text = I18NManager.CurAudioLanguage.ToString().ToLower();
		if (text.Equals(I18NConst.ELanguage.Cht.ToString()))
		{
			text = I18NConst.ELanguage.Chs.ToString();
		}
		if (!SoundBankRuntimeUtil.EnumTryParseWwiseLanguage(text, out var lang))
		{
			return 0f;
		}
		return AudioManager.GetEventInfo(eventInfoIndex).GetDurationMaxByType(lang);
	}

	public void OnWriterEnd()
	{
		_writerEnd = true;
	}

	public void TryPlayNextDialog()
	{
		if (!_isPaused && IsWaitToNextDialog() && !AzurWorld.DialogueInteractMgr.HasDialogueInteract())
		{
			PlayNext();
		}
	}

	private bool IsWaitToNextDialog()
	{
		if (_writerEnd)
		{
			return _voiceEnd;
		}
		return false;
	}
}
