using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Lens.Gameplay.Tools.DialogueSystem;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Gameplay.Tools.TimelineSplitTool;

public class TimelineSpliteHelper
{
	public static void SetDirectorBinding(PlayableDirector director, string streamName, GameObject gameObject)
	{
		if (director == null || director.playableAsset == null || string.IsNullOrEmpty(streamName))
		{
			return;
		}
		foreach (PlayableBinding output in director.playableAsset.outputs)
		{
			if (output.streamName == streamName)
			{
				SetDirectorBinding(director, output, gameObject);
				break;
			}
		}
	}

	public static void SetDirectorBinding(PlayableDirector director, PlayableBinding output, GameObject gameObject)
	{
		Type outputTargetType = output.outputTargetType;
		if (typeof(Component).IsAssignableFrom(outputTargetType))
		{
			Component component = gameObject.GetComponent(output.outputTargetType);
			if (component != null)
			{
				director.SetGenericBinding(output.sourceObject, component);
			}
		}
		else if (typeof(GameObject).IsAssignableFrom(outputTargetType))
		{
			director.SetGenericBinding(output.sourceObject, gameObject);
		}
	}

	public static void SetDirectorBindingByTrackName(PlayableDirector director, string trackName, GameObject gameObject, bool allowAddAnimator = false)
	{
		if (director == null)
		{
			return;
		}
		TimelineAsset timelineAsset = director.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		foreach (PlayableBinding output in timelineAsset.outputs)
		{
			if (!(output.sourceObject == null) && !(output.streamName != trackName))
			{
				if (allowAddAnimator && output.sourceObject is AnimationTrack && output.outputTargetType == typeof(Animator) && gameObject.GetComponent<Animator>() == null)
				{
					gameObject.AddComponent<Animator>();
				}
				SetDirectorBinding(director, output, gameObject);
			}
		}
	}

	public static AvatarAnimationTrack GetAvatarAnimationTrack(PlayableDirector director, TimelineAsset timelineAsset, string trackName)
	{
		return GetCustomTrackAsset<AvatarAnimationTrack>(director, timelineAsset, trackName);
	}

	public static TrackAsset GetTrackAsset(PlayableDirector director, TimelineAsset timelineAsset, string trackName)
	{
		return GetCustomTrackAsset<TrackAsset>(director, timelineAsset, trackName);
	}

	public static TimelineClip GetFirstClip(TrackAsset track)
	{
		using (IEnumerator<TimelineClip> enumerator = track.GetClips().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return null;
	}

	public static GameObject GetActorNodeByBindingInfo(GameObject go, ActorPlayerPartInfo info)
	{
		if (go == null || info == null)
		{
			return null;
		}
		BiologyAvatar biologyAvatar = go.GetComponent<BiologyAvatar>();
		if (biologyAvatar == null)
		{
			ModelControl component = go.GetComponent<ModelControl>();
			if ((bool)component)
			{
				biologyAvatar = component.GetComponentByType(typeof(BiologyAvatar)) as BiologyAvatar;
			}
		}
		if (biologyAvatar == null)
		{
			return go.transform.Find(info.relativePath)?.gameObject;
		}
		return biologyAvatar.transform.Find(info.relativePath)?.gameObject;
	}

	public static GameObject GetActorNodeByBindingInfo(GameObject go, TimelineDynamicBindData info)
	{
		if (go == null || info == null)
		{
			return null;
		}
		BiologyAvatar biologyAvatar = go.GetComponent<BiologyAvatar>();
		if (biologyAvatar == null)
		{
			ModelControl component = go.GetComponent<ModelControl>();
			if ((bool)component)
			{
				biologyAvatar = component.GetComponentByType(typeof(BiologyAvatar)) as BiologyAvatar;
			}
		}
		if (biologyAvatar == null)
		{
			return go.transform.Find(info.nodePath)?.gameObject;
		}
		return biologyAvatar.transform.Find(info.nodePath)?.gameObject;
	}

	public static T GetCustomTrackAsset<T>(PlayableDirector director, TimelineAsset timelineAsset, string trackName) where T : TrackAsset
	{
		if (director == null || timelineAsset == null)
		{
			return null;
		}
		IEnumerable<PlayableBinding> outputs = timelineAsset.outputs;
		T result = null;
		foreach (PlayableBinding item in outputs)
		{
			if (item.streamName == trackName)
			{
				result = item.sourceObject as T;
				return result;
			}
		}
		return result;
	}

	public static void SetAttactEffectBindings(PlayableDirector director, TimelineAsset timelineAsset, Dictionary<string, GameObject> playableBindingsGameObjects)
	{
		if (director == null || timelineAsset == null || playableBindingsGameObjects == null)
		{
			return;
		}
		foreach (PlayableBinding output in timelineAsset.outputs)
		{
			if (!output.streamName.StartsWith("AttachEffectTrack") || !playableBindingsGameObjects.ContainsKey(output.streamName))
			{
				continue;
			}
			GameObject gameObject = playableBindingsGameObjects.get_Item(output.streamName);
			if (output.sourceObject == null || gameObject == null)
			{
				continue;
			}
			AttachEffectTrack attachEffectTrack = output.sourceObject as AttachEffectTrack;
			if (!attachEffectTrack)
			{
				continue;
			}
			foreach (TimelineClip clip in attachEffectTrack.GetClips())
			{
				AttachEffectClip attachEffectClip = clip.asset as AttachEffectClip;
				if ((bool)attachEffectClip)
				{
					director.SetReferenceValue(attachEffectClip.unitParent.exposedName, gameObject.transform);
				}
			}
		}
	}

	public static void SetDirectorBindings(PlayableDirector director, TimelineAsset timelineAsset, Dictionary<string, GameObject> playableBindingsGameObjects)
	{
		if (director == null || timelineAsset == null || playableBindingsGameObjects == null)
		{
			return;
		}
		foreach (PlayableBinding output in timelineAsset.outputs)
		{
			if (playableBindingsGameObjects.ContainsKey(output.streamName))
			{
				GameObject gameObject = playableBindingsGameObjects.get_Item(output.streamName);
				if (!(output.sourceObject == null) && !(gameObject == null))
				{
					SetDirectorBinding(director, output, gameObject);
				}
			}
		}
	}

	public static void SetDirectorBindings(PlayableDirector director, TimelineAsset timelineAsset, Dictionary<string, string> playableBindingsPath, GameObject gameObject)
	{
		if (director == null || timelineAsset == null || playableBindingsPath == null)
		{
			return;
		}
		foreach (PlayableBinding output in timelineAsset.outputs)
		{
			if (!playableBindingsPath.ContainsKey(output.streamName))
			{
				continue;
			}
			string text = playableBindingsPath.get_Item(output.streamName);
			if (!(output.sourceObject == null))
			{
				GameObject gameObject2 = null;
				gameObject2 = ((!string.IsNullOrEmpty(text)) ? gameObject.transform.Find(text)?.gameObject : gameObject);
				if (!(gameObject2 == null))
				{
					SetDirectorBinding(director, output, gameObject2);
				}
			}
		}
	}
}
