using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriTimeline.Mana;

[TrackColor(0.15f, 0.5f, 1f)]
[TrackBindingType(typeof(CriManaMovieMaterial))]
[TrackClipType(typeof(CriManaClip))]
public class CriManaTrack : TrackAsset
{
	public bool frameSync = true;

	public readonly Guid guid = Guid.NewGuid();

	private static Dictionary<int, Guid> bindDict = new Dictionary<int, Guid>();

	public override Playable CreateTrackMixer(PlayableGraph _1, GameObject _1, int _1)
	{
		ScriptPlayable<CriManaMixerBehaviour> scriptPlayable = ScriptPlayable<CriManaMixerBehaviour>.Create(_1, _1);
		PlayableDirector component = _1.GetComponent<PlayableDirector>();
		if (component != null)
		{
			CriManaMovieMaterial criManaMovieMaterial = component.GetGenericBinding(this) as CriManaMovieMaterial;
			CriManaMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.m_clips = GetClips();
			behaviour.m_PlayableDirector = component;
			behaviour.m_frameSync = frameSync;
			foreach (TimelineClip clip in behaviour.m_clips)
			{
				CriManaClip criManaClip = clip.asset as CriManaClip;
				criManaClip.m_clip = clip;
				string videoPath;
				if (criManaClip.m_movieData != null)
				{
					clip.displayName = criManaClip.m_movieData.name;
				}
				else if (!string.IsNullOrEmpty(videoPath = CriManaMixerBehaviour.GetVideoPath(criManaClip.m_moviePath)))
				{
					clip.displayName = Path.GetFileNameWithoutExtension(videoPath);
				}
			}
			if (criManaMovieMaterial != null)
			{
				int instanceID = criManaMovieMaterial.GetInstanceID();
				if (bindDict.ContainsKey(instanceID) && bindDict.get_Item(instanceID) != guid)
				{
					component.SetGenericBinding(this, null);
					criManaMovieMaterial = null;
					Debug.LogWarning("[CRIWARE] Binding the same movie controller to multiple tracks is not allowed. Operation has been cancelled.");
				}
				else
				{
					if (bindDict.ContainsKey(instanceID))
					{
						try
						{
							bindDict.Remove(instanceID);
						}
						catch
						{
							Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
						}
					}
					RemoveTrackFromBindDict(this);
					try
					{
						bindDict.Add(instanceID, guid);
					}
					catch
					{
						Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
					}
				}
			}
			else
			{
				RemoveTrackFromBindDict(this);
			}
			behaviour.m_boundMovieMaterial = criManaMovieMaterial;
		}
		return scriptPlayable;
	}

	private void OnDestroy()
	{
		RemoveTrackFromBindDict(this);
	}

	private static void RemoveTrackFromBindDict(CriManaTrack _1)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, Guid> item in bindDict)
		{
			if (item.Value == _1.guid)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			try
			{
				bindDict.Remove(item2);
			}
			catch
			{
				Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
			}
		}
		list.Clear();
	}
}
