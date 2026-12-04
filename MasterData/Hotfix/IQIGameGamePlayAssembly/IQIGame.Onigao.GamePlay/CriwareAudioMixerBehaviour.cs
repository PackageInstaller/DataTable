using System;
using System.Collections.Generic;
using CriWare.CriTimeline.Atom;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class CriwareAudioMixerBehaviour : CriAtomMixerBehaviour
{
	[NonSerialized]
	private TimelineClip[] _clips;

	[NonSerialized]
	private HashSet<string> _audioSheets = new HashSet<string>();

	public void Initialize(TimelineClip[] clips)
	{
		_clips = clips;
		InitializeAudioSheets(clips);
	}

	private void InitializeAudioSheets(TimelineClip[] clips)
	{
		ReleaseAudioSheets();
		try
		{
			for (int i = 0; i < clips.Length; i++)
			{
				if (clips[i].asset is CriwareAudioClip criwareAudioClip && !string.IsNullOrEmpty(criwareAudioClip.cueSheet) && _audioSheets.Add(criwareAudioClip.cueSheet))
				{
					try
					{
						ManagerCenter.Timeline.AddAudioSfxSheet(criwareAudioClip.cueSheet);
					}
					catch
					{
						_audioSheets.Remove(criwareAudioClip.cueSheet);
						throw;
					}
				}
			}
		}
		catch
		{
			ReleaseAudioSheets();
			throw;
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		try
		{
			base.OnPlayableDestroy(playable);
		}
		finally
		{
			ReleaseAudioSheets();
		}
	}

	private void ReleaseAudioSheets()
	{
		if (ManagerCenter.Timeline != null)
		{
			foreach (string audioSheet in _audioSheets)
			{
				ManagerCenter.Timeline.RemoveAudioSfxSheet(audioSheet);
			}
		}
		_audioSheets.Clear();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		TimelineClip[] clips = _clips;
		Dictionary<TimelineClip, double> dictionary = null;
		if (clips != null)
		{
			TimelineClip[] array = clips;
			foreach (TimelineClip timelineClip in array)
			{
				CriwareAudioClip criwareAudioClip = timelineClip.asset as CriwareAudioClip;
				if (criwareAudioClip != null && criwareAudioClip.followTimeScale)
				{
					if (dictionary == null)
					{
						dictionary = new Dictionary<TimelineClip, double>();
					}
					dictionary.set_Item(timelineClip, timelineClip.timeScale);
					timelineClip.timeScale *= Time.timeScale;
				}
			}
		}
		base.ProcessFrame(playable, info, playerData);
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<TimelineClip, double> item in dictionary)
		{
			item.Key.timeScale = item.Value;
		}
	}
}
