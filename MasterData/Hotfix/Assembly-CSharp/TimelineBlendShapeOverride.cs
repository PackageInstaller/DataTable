using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[RequireComponent(typeof(PlayableDirector))]
public class TimelineBlendShapeOverride : MonoBehaviour
{
	[Tooltip("Animation Track的名字列表")]
	public List<string> trackNames = new List<string> { "Animation Track" };

	private PlayableDirector EOAJPFMPHOC;

	private List<AnimationTrack> ICECCGGNOGH = new List<AnimationTrack>();

	private List<AnimationClip> FPMGCDHDABE = new List<AnimationClip>();

	private void LateUpdate()
	{
		if (EOAJPFMPHOC == null || ICECCGGNOGH.Count == 0)
		{
			return;
		}
		float time = (float)EOAJPFMPHOC.time;
		for (int i = 0; i < ICECCGGNOGH.Count; i++)
		{
			if (AGDBGEAKJCB(ICECCGGNOGH.get_Item(i)))
			{
				GameObject gameObject = DNMAFPECDDG(ICECCGGNOGH.get_Item(i));
				if (!(gameObject == null))
				{
					FPMGCDHDABE.get_Item(i).SampleAnimation(gameObject, time);
				}
			}
		}
	}

	private bool AGDBGEAKJCB(AnimationTrack ELNHEKLHDIE)
	{
		Object genericBinding = EOAJPFMPHOC.GetGenericBinding(ELNHEKLHDIE);
		if (genericBinding is Animator animator)
		{
			return animator != null;
		}
		if (genericBinding is GameObject gameObject)
		{
			return gameObject != null;
		}
		if (genericBinding is Component component)
		{
			return component != null;
		}
		return false;
	}

	private GameObject DNMAFPECDDG(AnimationTrack ELNHEKLHDIE)
	{
		Object genericBinding = EOAJPFMPHOC.GetGenericBinding(ELNHEKLHDIE);
		if (genericBinding is Animator animator)
		{
			return animator.gameObject;
		}
		if (genericBinding is GameObject result)
		{
			return result;
		}
		if (genericBinding is Component component)
		{
			return component.gameObject;
		}
		return null;
	}

	private void Awake()
	{
		EOAJPFMPHOC = GetComponent<PlayableDirector>();
	}

	private void Start()
	{
		TimelineAsset timelineAsset = EOAJPFMPHOC.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			Debug.LogError("[TimelineBlendShapeOverride] " + EOAJPFMPHOC.name + " 的 playableAsset 不是 TimelineAsset");
			enabled = false;
			return;
		}
		foreach (string trackName in trackNames)
		{
			if (string.IsNullOrEmpty(trackName))
			{
				Debug.LogWarning("[TimelineBlendShapeOverride] trackNames 中包含空名称，已跳过");
				continue;
			}
			AnimationTrack animationTrack = null;
			foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
			{
				if (outputTrack is AnimationTrack animationTrack2 && outputTrack.name == trackName)
				{
					animationTrack = animationTrack2;
					break;
				}
			}
			if (animationTrack == null)
			{
				Debug.LogWarning("[TimelineBlendShapeOverride] 未找到名为 '" + trackName + "' 的 Animation Track，请检查 trackNames 配置");
				continue;
			}
			if (animationTrack.infiniteClip == null)
			{
				Debug.LogWarning("[TimelineBlendShapeOverride] Track '" + trackName + "' 的 infiniteClip 为空，请确认已在该轨道上 key 了 blendshape 数值");
				continue;
			}
			if (!AGDBGEAKJCB(animationTrack))
			{
				Debug.LogError("[TimelineBlendShapeOverride] Track '" + trackName + "' 没有绑定任何对象，请在 Timeline 上为该轨道绑定 Animator");
				continue;
			}
			ICECCGGNOGH.Add(animationTrack);
			FPMGCDHDABE.Add(animationTrack.infiniteClip);
		}
		if (FPMGCDHDABE.Count == 0)
		{
			Debug.LogError("[TimelineBlendShapeOverride] 没有成功加载任何有效的 Animation Track，组件已禁用");
			enabled = false;
		}
	}
}
