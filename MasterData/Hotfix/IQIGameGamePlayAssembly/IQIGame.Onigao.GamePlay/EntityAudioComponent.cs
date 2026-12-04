using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class EntityAudioComponent : TReusableEvtComponent
{
	private CriAudioSource _mainLoopSource;

	private CriAudioSource _onOffEfxSource;

	private int _playingLoopAudio;

	public override uint MaxStore => 100u;

	public override void OnComponentEvent<T>(TComponentEvent eventType, T arg)
	{
		switch (eventType)
		{
		case TComponentEvent.OnEntityObjectLoaded:
			OnEnabled();
			break;
		case TComponentEvent.OnEntityObjectHided:
			OnDisabled();
			break;
		case TComponentEvent.OnEntityObjectVisible:
			OnEnabled();
			break;
		case TComponentEvent.OnEntityObjectInvisible:
			OnDisabled();
			break;
		case TComponentEvent.OnEntityObjectStartHide:
			break;
		}
	}

	protected abstract void PlayBuildInLoopAudio();

	protected abstract GameObject GetGameObject();

	protected void OnEnabled()
	{
		PlayBuildInLoopAudio();
	}

	protected void OnDisabled()
	{
		OnDestroyLoopAudio();
	}

	protected void OnDestroyLoopAudio()
	{
		StopLoopAudio();
	}

	protected void PlayAudio(int audioCid, ref CriAudioSource source, bool isLoop)
	{
		if (audioCid == 0)
		{
			return;
		}
		GameObject gameObject = GetGameObject();
		if (gameObject == null)
		{
			LogGame.LogError($"播放音效{audioCid}失败，找不到GameObject，实体可能还未加载完毕。");
			return;
		}
		if (source == null)
		{
			CriAudioSource.AudioType type = ((!isLoop) ? CriAudioSource.AudioType.NormalAcyclic : CriAudioSource.AudioType.NormalLoop);
			source = ManagerCenter.Audio.GetAudioSourcesOnEntity(gameObject, type);
			if (source == null)
			{
				source = ManagerCenter.Audio.AddAudioSourceOnEntity(gameObject, type);
			}
		}
		if (!AudioManager.TableVisitorAudio(audioCid, out var cueName, out var sheetName, out var AudioSourceType, out var selector, out var label, out var _))
		{
			LogGame.LogError($"找不到Audio.id: {audioCid}, 实体mcid: {_entity.mcid}");
			return;
		}
		if (AudioSourceType != AudioSourceType.Entity)
		{
			LogGame.LogError($"Audio.Type 错误。实体mcid: {_entity.mcid}, Audio.Id: {audioCid}，如果要用于实体，Type应该 == 5(Entity)，实际 == {(int)AudioSourceType}({AudioSourceType})");
		}
		source.PlayAudioWithLabel(cueName, sheetName, AudioSourceType.Entity, selector, label);
	}

	public void PlayLoopAudio(int audioCid)
	{
		if (_playingLoopAudio != audioCid)
		{
			StopLoopAudio();
			_playingLoopAudio = audioCid;
			PlayAudio(audioCid, ref _mainLoopSource, isLoop: true);
		}
	}

	public void StopLoopAudio(bool removeSource = false, int externalLoopAudioCid = 0)
	{
		if (externalLoopAudioCid != 0 && externalLoopAudioCid != _playingLoopAudio)
		{
			return;
		}
		_playingLoopAudio = 0;
		if (_mainLoopSource != null)
		{
			if (removeSource)
			{
				_mainLoopSource.Dispose();
				_mainLoopSource = null;
			}
			else
			{
				_mainLoopSource.StopSource();
			}
		}
	}

	public void PlaySoundEffect(int audioCid)
	{
		PlayAudio(audioCid, ref _onOffEfxSource, isLoop: false);
	}

	public override void OnPoolReset()
	{
		StopLoopAudio(removeSource: true);
		_mainLoopSource = null;
		if (_onOffEfxSource != null)
		{
			_onOffEfxSource.Dispose();
			_onOffEfxSource = null;
		}
	}
}
