using System;
using CriWare;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class CriAudioSource : IDisposable
{
	public enum AudioType
	{
		Default,
		NormalAcyclic,
		NormalLoop
	}

	private CriAtomSource m_source;

	private float _sourceVolume;

	private float _volumeAmplification;

	public CriAtomSource Source => m_source;

	public AudioType type { get; private set; }

	public CriAudioSource(CriAtomSource source, AudioType type)
	{
		m_source = source;
		m_source.use3dPositioning = true;
		this.type = type;
		_volumeAmplification = 1f;
		_sourceVolume = source.volume;
	}

	public AudioPlayback PlayAudio(string cueName, string cueSheetName, AudioSourceType sourceType, int startTimeMilliSec = 0)
	{
		ManagerCenter.Audio.GetOrAddCueSheet(cueSheetName, sourceType);
		m_source.cueSheet = cueSheetName;
		m_source.cueName = cueName;
		m_source.startTime = startTimeMilliSec;
		m_source.player?.ClearSelectorLabels();
		if (sourceType == AudioSourceType.BgmSource)
		{
			m_source.player?.SetFirstBlockIndex(0);
		}
		CriAtomExPlayback playback = m_source.Play();
		AudioPlayback audioPlayback = ClassPool.Get<AudioPlayback>();
		audioPlayback.Initialize(playback, m_source);
		ManagerCenter.Audio.AddPlayback(audioPlayback);
		return audioPlayback;
	}

	public AudioPlayback PlayAudioWithLabel(string cueName, string cueSheetName, AudioSourceType sourceType, string selector, string label, int startTimeMilliSec = 0, int block = 0)
	{
		ManagerCenter.Audio.GetOrAddCueSheet(cueSheetName, sourceType);
		bool num = !string.IsNullOrEmpty(selector) && !string.IsNullOrEmpty(label);
		m_source.cueSheet = cueSheetName;
		m_source.cueName = cueName;
		m_source.player?.ClearSelectorLabels();
		if (num)
		{
			m_source.player?.SetSelectorLabel(selector, label);
		}
		if (sourceType == AudioSourceType.BgmSource)
		{
			m_source.player?.SetFirstBlockIndex(block);
		}
		m_source.startTime = startTimeMilliSec;
		CriAtomExPlayback playback = m_source.Play();
		AudioPlayback audioPlayback = ClassPool.Get<AudioPlayback>();
		audioPlayback.Initialize(playback, m_source);
		ManagerCenter.Audio.AddPlayback(audioPlayback);
		return audioPlayback;
	}

	public void StopSource()
	{
		if (!string.IsNullOrEmpty(m_source.cueName))
		{
			m_source.cueName = string.Empty;
			m_source.Stop();
			ManagerCenter.Audio.RemovePlayBack(m_source);
		}
	}

	public void ReleaseSource()
	{
		ManagerCenter.Audio.GetPlayback(m_source)?.ReleaseSource();
	}

	public void PauseSource(bool sw)
	{
		m_source.Pause(sw);
	}

	public void SetSelectorLabel(string selector, string label)
	{
		m_source.player.SetSelectorLabel(selector, label);
		m_source.player.UpdateAll();
	}

	public void SetAisacControl(string controlName, float value)
	{
		m_source.SetAisacControl(controlName, value);
	}

	public void SetVolumeAmplification(float amplification)
	{
		_volumeAmplification = amplification;
		ApplySourceVolume();
	}

	public void SetVolume(float volume)
	{
		_sourceVolume = volume;
		ApplySourceVolume();
	}

	protected void ApplySourceVolume()
	{
		m_source.volume = _sourceVolume * _volumeAmplification;
	}

	public void Dispose()
	{
		CriAtomSource source = m_source;
		DisposeOnComponentDestroy();
		UnityEngine.Object.Destroy(source);
	}

	public void DisposeOnComponentDestroy()
	{
		if (!(m_source == null))
		{
			GameObject gameObject = m_source.gameObject;
			StopSource();
			ManagerCenter.Audio.RemoveEntityAudioSource(gameObject);
		}
	}
}
