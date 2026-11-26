using System;
using System.Collections.Generic;
using System.Reflection;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions;

public class TimelineUtility
{
	public static List<Light> timelineLightsCache = new List<Light>(16);

	public static void AddPlayableDirectorOnPlayed(PlayableDirector director, Action<PlayableDirector> playedCallback)
	{
		if (!(director == null))
		{
			director.played += playedCallback;
		}
	}

	public static void RemovePlayableDirectorOnPlayed(PlayableDirector director, Action<PlayableDirector> playedCallback)
	{
		if (!(director == null))
		{
			director.played -= playedCallback;
		}
	}

	public static void AddPlayableDirectorOnPaused(PlayableDirector director, Action<PlayableDirector> pausedCallback)
	{
		if (!(director == null))
		{
			director.paused += pausedCallback;
		}
	}

	public static void RemovePlayableDirectorOnPaused(PlayableDirector director, Action<PlayableDirector> pausedCallback)
	{
		if (!(director == null))
		{
			director.paused -= pausedCallback;
		}
	}

	public static void AddPlayableDirectorOnStoped(PlayableDirector director, Action<PlayableDirector> stoppedCallback)
	{
		if (!(director == null))
		{
			director.stopped += stoppedCallback;
		}
	}

	public static void RemovePlayableDirectorOnStoped(PlayableDirector director, Action<PlayableDirector> stoppedCallback)
	{
		if (!(director == null))
		{
			director.stopped -= stoppedCallback;
		}
	}

	public static int GetDirectorState(PlayableDirector director)
	{
		if (director == null)
		{
			return -1;
		}
		return (int)director.state;
	}

	public static bool IsHoldingAtEnd(PlayableDirector director)
	{
		if (director == null)
		{
			return false;
		}
		return director.time >= director.duration;
	}

	public static void InstantiateSubAssets(TimelineAsset timelineAsset, Type[] cloneTrackTypes = null, PlayableDirector director = null, List<UnityEngine.Object> newObjs = null)
	{
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
		Type type = timelineAsset.GetType();
		if (type.GetField("m_Tracks", bindingAttr).GetValue(timelineAsset) is List<ScriptableObject> tracks)
		{
			InternalCloneTracks(tracks, timelineAsset, cloneTrackTypes, director, newObjs);
			type.GetMethod("Invalidate", bindingAttr).Invoke(timelineAsset, null);
		}
	}

	private static bool IsTypeMatched(Type[] cloneTrackTypes, Type target)
	{
		if (cloneTrackTypes == null)
		{
			return true;
		}
		for (int i = 0; i < cloneTrackTypes.Length; i++)
		{
			if (cloneTrackTypes[i].IsAssignableFrom(target))
			{
				return true;
			}
		}
		return false;
	}

	private static void InternalCloneTracks(List<ScriptableObject> tracks, PlayableAsset parent, Type[] cloneTrackTypes = null, PlayableDirector director = null, List<UnityEngine.Object> newObjs = null, bool forceClone = false)
	{
		if (tracks == null)
		{
			return;
		}
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
		FieldInfo field = typeof(TrackAsset).GetField("m_Children", bindingAttr);
		FieldInfo field2 = typeof(TrackAsset).GetField("m_Parent", bindingAttr);
		for (int i = 0; i < tracks.Count; i++)
		{
			if (!tracks.get_Item(i))
			{
				continue;
			}
			TrackAsset trackAsset = tracks.get_Item(i) as TrackAsset;
			if (!trackAsset)
			{
				continue;
			}
			if (trackAsset is ControlTrack)
			{
				bool flag = forceClone || IsTypeMatched(cloneTrackTypes, trackAsset.GetType());
				if (flag)
				{
					string name = trackAsset.name;
					tracks.set_Item(i, (ScriptableObject)AssetManager.Instance.Instantiate("TimelineUtility Clone Track", trackAsset));
					tracks.get_Item(i).name = name;
					newObjs?.Add(tracks.get_Item(i));
					field2.SetValue(tracks.get_Item(i), parent);
					trackAsset = tracks.get_Item(i) as TrackAsset;
				}
				foreach (TimelineClip clip in trackAsset.GetClips())
				{
					if (clip != null && (bool)clip.asset && clip.asset is ControlPlayableAsset controlPlayableAsset && !(director == null))
					{
						PlayableDirector playableDirector = controlPlayableAsset.sourceGameObject.Resolve(director)?.GetComponent<PlayableDirector>();
						if (playableDirector != null)
						{
							CloneAndReBindTimelineAsset(playableDirector, cloneTrackTypes, newObjs);
						}
						if (flag)
						{
							string name2 = clip.asset.name;
							clip.asset = AssetManager.Instance.Instantiate("TimelineUtility Clone Clip Asset", clip.asset);
							clip.asset.name = name2;
							newObjs?.Add(clip.asset);
						}
					}
				}
				continue;
			}
			bool flag2 = trackAsset is GroupTrack;
			if (!(forceClone | flag2) && !IsTypeMatched(cloneTrackTypes, trackAsset.GetType()))
			{
				continue;
			}
			string name3 = trackAsset.name;
			tracks.set_Item(i, (ScriptableObject)AssetManager.Instance.Instantiate("TimelineUtility Clone Track", trackAsset));
			tracks.get_Item(i).name = name3;
			newObjs?.Add(tracks.get_Item(i));
			field2.SetValue(tracks.get_Item(i), parent);
			trackAsset = tracks.get_Item(i) as TrackAsset;
			if (flag2)
			{
				InternalCloneTracks(field.GetValue(trackAsset) as List<ScriptableObject>, trackAsset, cloneTrackTypes, director, newObjs, forceClone: true);
				continue;
			}
			foreach (TimelineClip clip2 in trackAsset.GetClips())
			{
				if (clip2 != null && (bool)clip2.asset)
				{
					string name4 = clip2.asset.name;
					clip2.asset = AssetManager.Instance.Instantiate("TimelineUtility Clone Clip Asset", clip2.asset);
					clip2.asset.name = name4;
					newObjs?.Add(clip2.asset);
				}
			}
		}
	}

	public static void CloneAndReBindTimelineAsset(PlayableDirector director, Type[] cloneTrackTypes = null, List<UnityEngine.Object> newObjs = null)
	{
		if (director == null || director.playableAsset == null)
		{
			return;
		}
		TimelineAsset timelineAsset = director.playableAsset as TimelineAsset;
		IEnumerable<TrackAsset> outputTracks = timelineAsset.GetOutputTracks();
		List<UnityEngine.Object> list = new List<UnityEngine.Object>();
		foreach (TrackAsset item in outputTracks)
		{
			list.Add((item == null) ? null : director.GetGenericBinding(item));
		}
		string name = timelineAsset.name;
		timelineAsset = AssetManager.Instance.Instantiate("TimelineUtility Clone Timeline", timelineAsset);
		timelineAsset.name = name;
		newObjs?.Add(timelineAsset);
		InstantiateSubAssets(timelineAsset, cloneTrackTypes, director, newObjs);
		director.playableAsset = timelineAsset;
		IEnumerable<TrackAsset> outputTracks2 = timelineAsset.GetOutputTracks();
		int num = -1;
		foreach (TrackAsset item2 in outputTracks2)
		{
			num++;
			if (!(item2 == null) && !(list.get_Item(num) == null))
			{
				director.SetGenericBinding(item2, list.get_Item(num));
			}
		}
		list.Clear();
		list = null;
	}

	public static void GetAllSubTracks(TrackAsset track, List<TrackAsset> result)
	{
		foreach (TrackAsset childTrack in track.GetChildTracks())
		{
			result.Add(childTrack);
			GetAllSubTracks(childTrack, result);
		}
	}

	public static bool GTE(double l, double r)
	{
		if (l >= r)
		{
			return true;
		}
		if (l > r)
		{
			return true;
		}
		if (Mathf.Approximately((float)l, (float)r))
		{
			return true;
		}
		return false;
	}

	public static bool LTE(double l, double r)
	{
		if (l <= r)
		{
			return true;
		}
		if (l < r)
		{
			return true;
		}
		if (Mathf.Approximately((float)l, (float)r))
		{
			return true;
		}
		return false;
	}

	public static T SeekTimelineCurves<T>(AnimationClip curves, T template, double time) where T : class, IPlayableBehaviour, new()
	{
		PlayableGraph graph = PlayableGraph.Create();
		graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
		ScriptPlayable<T> scriptPlayable = ScriptPlayable<T>.Create(graph, template);
		scriptPlayable.SetAnimatedProperties(curves);
		ScriptPlayableOutput.Create(graph, string.Empty).SetSourcePlayable(scriptPlayable);
		scriptPlayable.SetTime(time);
		graph.Evaluate();
		T behaviour = scriptPlayable.GetBehaviour();
		graph.Destroy();
		return behaviour;
	}
}
