using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare.CriTimeline.Mana;

[TrackColor(0.15f, 0.5f, 1f)]
[TrackBindingType(typeof(CriManaMovieMaterialBase))]
[TrackClipType(typeof(CriManaClipBase))]
public class CriManaTrack : TrackAsset
{
	public bool frameSync;

	public bool checkPosWithinClip = true;

	public readonly Guid guid = Guid.NewGuid();

	private static Dictionary<int, Guid> bindDict = new Dictionary<int, Guid>();

	private static void NILFBAAOGKD(CriManaTrack IHHBGAMECID)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, Guid> item in bindDict)
		{
			if (item.Value == IHHBGAMECID.guid)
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

	private void OnDestroy()
	{
		NILFBAAOGKD(this);
	}

	public override Playable CreateTrackMixer(PlayableGraph AGPJGJBJACB, GameObject PJIBLJBPEAO, int BGHMDGKALIC)
	{
		ScriptPlayable<CriManaMixerBehaviour> scriptPlayable = ScriptPlayable<CriManaMixerBehaviour>.Create(AGPJGJBJACB, BGHMDGKALIC);
		PlayableDirector component = PJIBLJBPEAO.GetComponent<PlayableDirector>();
		if (component != null)
		{
			CriManaMovieMaterialBase criManaMovieMaterialBase = component.GetGenericBinding(this) as CriManaMovieMaterialBase;
			CriManaMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.m_clips = GetClips() as TimelineClip[];
			if (behaviour.m_clips == null)
			{
				behaviour.m_clips = GetClips().ToArray();
			}
			behaviour.m_PlayableDirector = component;
			behaviour.m_frameSync = frameSync;
			TimelineClip[] array = behaviour.m_clips;
			foreach (TimelineClip timelineClip in array)
			{
				CriManaClipBase criManaClipBase = timelineClip.asset as CriManaClipBase;
				criManaClipBase.m_clip = timelineClip;
				timelineClip.displayName = criManaClipBase.MovieName;
			}
			if (criManaMovieMaterialBase != null)
			{
				int instanceID = criManaMovieMaterialBase.GetInstanceID();
				if (bindDict.ContainsKey(instanceID) && bindDict.get_Item(instanceID) != guid)
				{
					component.SetGenericBinding(this, null);
					criManaMovieMaterialBase = null;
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
					NILFBAAOGKD(this);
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
				NILFBAAOGKD(this);
			}
			behaviour.m_boundMovieMaterial = criManaMovieMaterialBase;
			behaviour.m_CheckPosWithinClip = checkPosWithinClip;
		}
		return scriptPlayable;
	}
}
