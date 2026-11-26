using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Cysharp.Text;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story.Identity;

public static class PathResolver
{
	public static Transform ResolveTransform(Transform root, PathSeg[] path, Object context = null)
	{
		if (root == null)
		{
			return null;
		}
		if (path == null || path.Length == 0)
		{
			return root;
		}
		Transform transform = root;
		for (int i = 0; i < path.Length; i++)
		{
			PathSeg pathSeg = path[i];
			Transform transform2 = FindNthChild(transform, pathSeg.name, pathSeg.nthOfName);
			if (transform2 == null)
			{
				return null;
			}
			transform = transform2;
		}
		return transform;
	}

	public static Transform ResolveTransformSilent(Transform root, PathSeg[] path)
	{
		if (root == null)
		{
			return null;
		}
		if (path == null || path.Length == 0)
		{
			return root;
		}
		Transform transform = root;
		for (int i = 0; i < path.Length; i++)
		{
			transform = FindNthChild(transform, path[i].name, path[i].nthOfName);
			if (transform == null)
			{
				return null;
			}
		}
		return transform;
	}

	public static Transform FindNthChild(Transform parent, string name, int nth)
	{
		int num = 0;
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (IsNameMatch(child.name, name))
			{
				if (num == nth)
				{
					return child;
				}
				num++;
			}
		}
		return null;
	}

	private static bool IsNameMatch(string childName, string name)
	{
		if (childName.MEquals(name))
		{
			return true;
		}
		if (IsMainPlayerName(name))
		{
			return IsMainPlayerName(childName);
		}
		return false;
	}

	private static bool IsMainPlayerName(string name)
	{
		if (!name.MEquals("pre_1_15_199002"))
		{
			return name.MEquals("pre_1_06_199001");
		}
		return true;
	}

	public static TrackAsset ResolveTrack(TimelineAsset timeline, PathSeg[] path)
	{
		if (timeline == null || path == null || path.Length == 0)
		{
			MJLog.LogError("[StoryProject][f{0}]:【路径解析】Track 路径无效 hasTimeline={1} path={2}", Time.frameCount, timeline != null, PathToString(path), ELogModule.Story);
			return null;
		}
		TrackAsset trackAsset = null;
		for (int i = 0; i < path.Length; i++)
		{
			PathSeg pathSeg = path[i];
			trackAsset = FindNthTrack((i == 0) ? timeline.GetRootTracks() : trackAsset.GetChildTracks(), pathSeg.name, pathSeg.nthOfName);
			if (trackAsset == null)
			{
				MJLog.LogError("[StoryProject][f{0}]:【路径解析】Track 失配 seg={1} name={2} nth={3} path={4}", Time.frameCount, i, pathSeg.name, pathSeg.nthOfName, PathToString(path), ELogModule.Story);
				return null;
			}
		}
		return trackAsset;
	}

	private static TrackAsset FindNthTrack(IEnumerable<TrackAsset> sibs, string name, int nth)
	{
		int num = 0;
		foreach (TrackAsset sib in sibs)
		{
			if (sib.name.MEquals(name))
			{
				if (num == nth)
				{
					return sib;
				}
				num++;
			}
		}
		return null;
	}

	public static PathSeg[] EncodeTransform(Transform root, Transform target)
	{
		List<PathSeg> list = new List<PathSeg>();
		Transform transform = target;
		while (transform != null && transform != root)
		{
			list.Add(new PathSeg
			{
				name = transform.name,
				nthOfName = NthAmongSameName(transform)
			});
			transform = transform.parent;
		}
		list.Reverse();
		return list.ToArray();
	}

	public static int NthAmongSameName(Transform t)
	{
		Transform parent = t.parent;
		if (parent == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (child == t)
			{
				break;
			}
			if (child.name.MEquals(t.name))
			{
				num++;
			}
		}
		return num;
	}

	public static PathSeg[] EncodeTrack(TrackAsset track)
	{
		List<PathSeg> list = new List<PathSeg>();
		TrackAsset trackAsset = track;
		while (trackAsset != null)
		{
			list.Add(new PathSeg
			{
				name = trackAsset.name,
				nthOfName = NthAmongSameNameTrack(trackAsset)
			});
			trackAsset = trackAsset.parent as TrackAsset;
		}
		list.Reverse();
		return list.ToArray();
	}

	private static int NthAmongSameNameTrack(TrackAsset t)
	{
		PlayableAsset parent = t.parent;
		IEnumerable<TrackAsset> enumerable;
		if (parent is TimelineAsset timelineAsset)
		{
			enumerable = timelineAsset.GetRootTracks();
		}
		else
		{
			if (!(parent is TrackAsset trackAsset))
			{
				return 0;
			}
			enumerable = trackAsset.GetChildTracks();
		}
		int num = 0;
		foreach (TrackAsset item in enumerable)
		{
			if (item == t)
			{
				break;
			}
			if (item.name.MEquals(t.name))
			{
				num++;
			}
		}
		return num;
	}

	public static string PathToString(PathSeg[] path)
	{
		if (path == null)
		{
			return "<null>";
		}
		if (path.Length == 0)
		{
			return "<root>";
		}
		using Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder(notNested: true);
		for (int i = 0; i < path.Length; i++)
		{
			if (i > 0)
			{
				utf16ValueStringBuilder.Append('/');
			}
			utf16ValueStringBuilder.Append(path[i].name);
			if (path[i].nthOfName > 0)
			{
				utf16ValueStringBuilder.Append('#');
				utf16ValueStringBuilder.Append(path[i].nthOfName);
			}
		}
		return utf16ValueStringBuilder.ToString();
	}
}
