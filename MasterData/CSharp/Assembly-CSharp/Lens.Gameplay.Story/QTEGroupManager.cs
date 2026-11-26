using System.Collections.Generic;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public static class QTEGroupManager
{
	private class GroupState
	{
		public int totalCount;

		public readonly List<(QTEClipConfig config, bool hasSucceeded)> clipResults = new List<(QTEClipConfig, bool)>();
	}

	private static readonly Dictionary<(int, int), GroupState> s_Groups = new Dictionary<(int, int), GroupState>();

	public static void OnClipStart(PlayableDirector director, int qteGroup)
	{
		if (!(director == null))
		{
			(int, int) key = (director.GetInstanceID(), qteGroup);
			if (!s_Groups.TryGetValue(key, out var value))
			{
				value = new GroupState
				{
					totalCount = ScanTimelineForGroupCount(director, qteGroup)
				};
				s_Groups.set_Item(key, value);
			}
		}
	}

	public static void OnClipEnd(PlayableDirector director, int qteGroup, QTEClipConfig config, bool hasSucceeded)
	{
		if (!hasSucceeded)
		{
			ExecuteLogic(config, useSuccessLogic: false);
			return;
		}
		if (director == null)
		{
			ExecuteLogic(config, useSuccessLogic: true);
			return;
		}
		(int, int) key = (director.GetInstanceID(), qteGroup);
		if (!s_Groups.TryGetValue(key, out var value))
		{
			ExecuteLogic(config, useSuccessLogic: true);
			return;
		}
		value.clipResults.Add((config, hasSucceeded));
		if (value.totalCount > 0 && value.clipResults.Count < value.totalCount)
		{
			return;
		}
		bool useSuccessLogic = true;
		foreach (var clipResult in value.clipResults)
		{
			if (!clipResult.hasSucceeded)
			{
				useSuccessLogic = false;
				break;
			}
		}
		foreach (var clipResult2 in value.clipResults)
		{
			ExecuteLogic(clipResult2.config, useSuccessLogic);
		}
		s_Groups.Remove(key);
	}

	public static void ClearForDirector(PlayableDirector director)
	{
		if (director == null)
		{
			return;
		}
		int instanceID = director.GetInstanceID();
		List<(int, int)> list = new List<(int, int)>();
		foreach (KeyValuePair<(int, int), GroupState> s_Group in s_Groups)
		{
			if (s_Group.Key.Item1 == instanceID)
			{
				list.Add(s_Group.Key);
			}
		}
		foreach (var item in list)
		{
			s_Groups.Remove(item);
		}
	}

	private static int ScanTimelineForGroupCount(PlayableDirector director, int qteGroup)
	{
		if (!(director?.playableAsset is TimelineAsset timelineAsset))
		{
			return 0;
		}
		int num = 0;
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			if (!IsTrackEffective(outputTrack))
			{
				continue;
			}
			foreach (TimelineClip clip in outputTrack.GetClips())
			{
				if (clip.asset is QTEClip qTEClip && qTEClip.config.qteGroup == qteGroup)
				{
					num++;
				}
			}
			foreach (TrackAsset childTrack in outputTrack.GetChildTracks())
			{
				foreach (TimelineClip clip2 in childTrack.GetClips())
				{
					if (clip2.asset is QTEClip qTEClip2 && qTEClip2.config.qteGroup == qteGroup)
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	private static bool IsTrackEffective(TrackAsset track)
	{
		if (track == null)
		{
			return false;
		}
		TrackAsset trackAsset = track;
		while (trackAsset != null)
		{
			if (trackAsset.muted)
			{
				return false;
			}
			trackAsset = trackAsset.parent as TrackAsset;
		}
		return true;
	}

	private static void ExecuteLogic(QTEClipConfig config, bool useSuccessLogic)
	{
		List<QTELogicItem> list = (useSuccessLogic ? config.onSuccessLogicItems : config.onFailureLogicItems);
		if (list != null && list.Count > 0)
		{
			QTELogicExecutor.Execute(list);
		}
	}
}
