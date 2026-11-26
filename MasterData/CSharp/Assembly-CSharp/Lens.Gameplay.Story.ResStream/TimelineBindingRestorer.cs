using Azur.Gameplay.Log;
using Lens.Gameplay.Story.Identity;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story.ResStream;

public static class TimelineBindingRestorer
{
	public static PlayableDirector ResolveDirector(StoryObjectRegistry registry, in BindingRecord b)
	{
		if (registry == null)
		{
			return null;
		}
		Transform transform = registry.ResolveRef(in b.director);
		if (!(transform != null))
		{
			return null;
		}
		return transform.GetComponent<PlayableDirector>();
	}

	public static bool RestoreRecord(in BindingRecord b, PlayableDirector director, StoryObjectRegistry registry)
	{
		if (director == null || registry == null)
		{
			return false;
		}
		Transform transform = registry.ResolveRef(in b.target);
		if (transform == null)
		{
			return false;
		}
		Object obj = ResolveTargetObject(transform, b.targetComp);
		if (obj == null)
		{
			return false;
		}
		switch (b.kind)
		{
		case BindKind.Exposed:
			return RestoreExposed(director, b.exposedName, obj);
		case BindKind.GenericTrack:
		{
			TrackAsset trackAsset = PathResolver.ResolveTrack(director.playableAsset as TimelineAsset, b.trackPath);
			if (trackAsset == null)
			{
				MJLog.LogError("[StoryProject][f{0}]:【绑定还原】轨道解不到 director={1} timeline={2} target={3} track={4}", Time.frameCount, PathResolver.PathToString(b.director.localPath), (director.playableAsset != null) ? director.playableAsset.name : "<null>", PathResolver.PathToString(b.target.localPath), PathResolver.PathToString(b.trackPath), ELogModule.Story);
				return false;
			}
			return RestoreGeneric(director, trackAsset, obj);
		}
		default:
			return false;
		}
	}

	public static bool RestoreExposed(PlayableDirector director, PropertyName exposedName, Object value)
	{
		if (director == null || value == null)
		{
			return false;
		}
		director.SetReferenceValue(exposedName, value);
		return true;
	}

	public static bool RestoreGeneric(PlayableDirector director, TrackAsset track, Object value)
	{
		if (director == null || track == null || value == null)
		{
			return false;
		}
		director.SetGenericBinding(track, value);
		return true;
	}

	private static Object ResolveTargetObject(Transform target, TargetComp comp)
	{
		if (target == null)
		{
			return null;
		}
		switch (comp)
		{
		case TargetComp.GameObject:
			return target.gameObject;
		case TargetComp.Transform:
			return target;
		case TargetComp.Animator:
			return target.GetComponent<Animator>();
		case TargetComp.StoryAnimancerControl:
			return target.GetComponent<StoryAnimancerControl>();
		case TargetComp.SkeletonGraphic:
			return target.GetComponent<SkeletonGraphic>();
		default:
			MJLog.LogError("[StoryProject][f{0}]:【绑定还原】未支持的 TargetComp comp={1}", Time.frameCount, comp, ELogModule.Story);
			return null;
		}
	}
}
