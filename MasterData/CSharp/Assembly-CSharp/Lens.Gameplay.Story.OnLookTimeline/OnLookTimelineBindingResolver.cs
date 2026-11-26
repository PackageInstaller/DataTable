using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story.OnLookTimeline;

public sealed class OnLookTimelineBindingResolver
{
	public struct DynamicBindingEntry
	{
		public string TrackId;

		public string TypeName;

		public long Arg0;

		public long Arg1;

		public string ChildPath;

		public bool AutoPauseAi;
	}

	private sealed class TrackMapSnapshot
	{
		public readonly List<string> TrackIds;

		public readonly List<TrackAsset> OutputTracks;

		public TrackMapSnapshot(List<string> trackIds, List<TrackAsset> outputTracks)
		{
			TrackIds = trackIds;
			OutputTracks = outputTracks;
		}
	}

	private readonly Dictionary<PlayableDirector, TrackMapSnapshot> m_TrackMaps = new Dictionary<PlayableDirector, TrackMapSnapshot>();

	public static List<DynamicBindingEntry> Decode(string raw)
	{
		List<DynamicBindingEntry> list = new List<DynamicBindingEntry>();
		if (string.IsNullOrEmpty(raw))
		{
			return list;
		}
		char separator = '|';
		char separator2 = '#';
		string[] array = raw.Split(separator);
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				string[] array2 = text.Split(separator2);
				if (array2.Length >= 4 && !string.IsNullOrEmpty(array2[0]))
				{
					long.TryParse(array2[2], out var result);
					long.TryParse(array2[3], out var result2);
					bool autoPauseAi = array2.Length >= 6 && array2[5] == "1";
					list.Add(new DynamicBindingEntry
					{
						TrackId = array2[0],
						TypeName = array2[1],
						Arg0 = result,
						Arg1 = result2,
						ChildPath = ((array2.Length >= 5) ? array2[4] : string.Empty),
						AutoPauseAi = autoPauseAi
					});
				}
			}
		}
		return list;
	}

	public void SetTrackMap(PlayableDirector director, List<string> trackMap)
	{
		TimelineAsset timeline = ((director != null) ? (director.playableAsset as TimelineAsset) : null);
		SetTrackMap(director, trackMap, OnLookTimelineTrackMapUtility.GetMappableOutputTracks(timeline));
	}

	public void SetTrackMap(PlayableDirector director, List<string> trackMap, List<TrackAsset> outputTracks)
	{
		if (!(director == null))
		{
			List<string> trackIds = ((trackMap == null) ? new List<string>() : new List<string>(trackMap));
			List<TrackAsset> outputTracks2 = ((outputTracks == null) ? new List<TrackAsset>() : new List<TrackAsset>(outputTracks));
			m_TrackMaps.set_Item(director, new TrackMapSnapshot(trackIds, outputTracks2));
		}
	}

	public bool SetTrackBinding(PlayableDirector director, string trackId, GameObject target, string childPath = null)
	{
		if (director == null || string.IsNullOrEmpty(trackId))
		{
			return false;
		}
		if (!TryGetMappedTrack(director, trackId, out var _, out var track))
		{
			return false;
		}
		director.SetGenericBinding(track, ResolveBindTarget(target, track, childPath));
		return true;
	}

	public IReadOnlyList<string> GetTrackIds(PlayableDirector director)
	{
		if (director != null && m_TrackMaps.TryGetValue(director, out var value))
		{
			return value.TrackIds;
		}
		return Array.Empty<string>();
	}

	public bool TryGetMappedTrack(PlayableDirector director, string trackId, out int trackMapIndex, out TrackAsset track)
	{
		return TryResolveTrack(director, trackId, out trackMapIndex, out track);
	}

	public bool HasTrack(PlayableDirector director, string trackId)
	{
		if (director == null || string.IsNullOrEmpty(trackId))
		{
			return false;
		}
		if (!m_TrackMaps.TryGetValue(director, out var value))
		{
			return false;
		}
		return value.TrackIds.Contains(trackId);
	}

	public void ClearBindings(PlayableDirector director)
	{
		if (!(director == null))
		{
			m_TrackMaps.Remove(director);
		}
	}

	public void ClearAll()
	{
		m_TrackMaps.Clear();
	}

	private bool TryResolveTrack(PlayableDirector director, string trackId, out int flatIndex, out TrackAsset track)
	{
		flatIndex = -1;
		track = null;
		if (!m_TrackMaps.TryGetValue(director, out var value))
		{
			return false;
		}
		flatIndex = value.TrackIds.IndexOf(trackId);
		if (flatIndex < 0)
		{
			return false;
		}
		if (flatIndex >= value.OutputTracks.Count)
		{
			return false;
		}
		track = value.OutputTracks.get_Item(flatIndex);
		return track != null;
	}

	private static UnityEngine.Object ResolveBindTarget(GameObject target, TrackAsset track, string childPath = null)
	{
		if (target == null || track == null)
		{
			return target;
		}
		bool flag = !string.IsNullOrEmpty(childPath);
		if (flag)
		{
			if ((object)target == null)
			{
				MJLog.LogError("[OnLookTimeline] BindingResolver.ResolveBindTarget: track '{0}' 指定 childPath '{1}',但 target 不是 GameObject(是 {2})。binding 放弃。", track.name, childPath, target.GetType().Name, ELogModule.Story);
				return null;
			}
			GameObject gameObject = target;
			Transform transform = gameObject.transform.Find(childPath);
			if (transform == null)
			{
				MJLog.LogError("[OnLookTimeline] BindingResolver.ResolveBindTarget: track '{0}' 指定 childPath '{1}',GO '{2}' 下找不到该子节点。binding 放弃。", track.name, childPath, gameObject.name, ELogModule.Story);
				return null;
			}
			target = transform.gameObject;
		}
		Type type = null;
		using (IEnumerator<PlayableBinding> enumerator = track.outputs.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				type = enumerator.Current.outputTargetType;
			}
		}
		if (type == null)
		{
			return target;
		}
		if (type.IsInstanceOfType(target))
		{
			return target;
		}
		if ((object)target != null)
		{
			GameObject gameObject2 = target;
			if (typeof(Component).IsAssignableFrom(type))
			{
				Component component = gameObject2.GetComponent(type);
				if (component == null && !flag)
				{
					component = gameObject2.GetComponentInChildren(type, includeInactive: true);
					_ = component != null;
				}
				if (component == null && flag)
				{
					MJLog.LogError("[OnLookTimeline] BindingResolver.ResolveBindTarget: track '{0}' 在 path '{1}' 节点 '{2}' 上找不到 {3}。binding 放弃。", track.name, childPath, gameObject2.name, type.Name, ELogModule.Story);
				}
				return component;
			}
		}
		return target;
	}
}
