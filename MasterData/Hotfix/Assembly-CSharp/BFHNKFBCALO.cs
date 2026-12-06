using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class BFHNKFBCALO
{
	private float NNGMBEAHCCB = -1f;

	private float APMIMDDJENN;

	private List<AnimationMixerPlayable> KICKBKLNFLK = new List<AnimationMixerPlayable>();

	public BFHNKFBCALO(PlayableDirector FEJNILNCPEL, PlayableDirector BHPNAHLMIHE, float MKLGCENPBKL, Dictionary<string, string> KAEMJKEILPB)
	{
		NNGMBEAHCCB = MKLGCENPBKL;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> item in KAEMJKEILPB)
		{
			dictionary.set_Item(item.Value, item.Key);
		}
		Dictionary<string, AnimationTrack> dictionary2 = new Dictionary<string, AnimationTrack>();
		Animator animator = null;
		foreach (PlayableBinding output2 in FEJNILNCPEL.playableAsset.outputs)
		{
			if (!(output2.sourceObject is AnimationTrack { muted: false } animationTrack))
			{
				continue;
			}
			Object genericBinding = FEJNILNCPEL.GetGenericBinding(output2.sourceObject);
			if (genericBinding != null)
			{
				string key = BIMHIAPDNGO.PIMONAKJDED(genericBinding.name, JNICACFKOOD: false);
				dictionary2.set_Item(key, animationTrack);
				if (animator == null)
				{
					animator = genericBinding as Animator;
				}
			}
		}
		Vector3 position = Vector3.zero;
		Quaternion rotation = Quaternion.identity;
		if (animator != null)
		{
			position = animator.transform.position;
			rotation = animator.transform.rotation;
		}
		BHPNAHLMIHE.Play();
		if (animator != null)
		{
			animator.transform.SetPositionAndRotation(position, rotation);
		}
		KICKBKLNFLK.Clear();
		PlayableGraph playableGraph = BHPNAHLMIHE.playableGraph;
		int outputCount = playableGraph.GetOutputCount();
		for (int i = 0; i < outputCount; i++)
		{
			PlayableOutput output = playableGraph.GetOutput(i);
			if (!(output.GetReferenceObject() is AnimationTrack { muted: false } animationTrack2))
			{
				continue;
			}
			Object genericBinding2 = BHPNAHLMIHE.GetGenericBinding(animationTrack2);
			if (genericBinding2 == null)
			{
				continue;
			}
			string key2 = BIMHIAPDNGO.PIMONAKJDED(genericBinding2.name, JNICACFKOOD: false);
			if (dictionary.TryGetValue(key2, out var value) && dictionary2.TryGetValue(value, out var value2))
			{
				Playable playable = AKOKGHPMGBB(value2, (float)FEJNILNCPEL.time, playableGraph);
				if (playable.IsValid())
				{
					int sourceOutputPort = output.GetSourceOutputPort();
					Playable input = output.GetSourcePlayable().GetInput(sourceOutputPort);
					Playable input2 = input.GetInput(0);
					AnimationMixerPlayable animationMixerPlayable = AnimationMixerPlayable.Create(playableGraph, 2);
					input.DisconnectInput(0);
					animationMixerPlayable.ConnectInput(0, input2, 0);
					animationMixerPlayable.SetInputWeight(0, 0f);
					animationMixerPlayable.ConnectInput(1, playable, 0);
					animationMixerPlayable.SetInputWeight(1, 1f);
					input.ConnectInput(0, animationMixerPlayable, 0);
					KICKBKLNFLK.Add(animationMixerPlayable);
				}
			}
		}
		playableGraph.Evaluate((float)BHPNAHLMIHE.time);
	}

	private static string BBIHBFGMJLJ(Transform IEELGIJIDAL, Transform NNBBCNJPFJK)
	{
		Transform transform = IEELGIJIDAL;
		while (transform != null && transform != NNBBCNJPFJK)
		{
			transform = transform.parent;
		}
		if (transform != NNBBCNJPFJK)
		{
			return null;
		}
		string text = IEELGIJIDAL.name;
		transform = IEELGIJIDAL.parent;
		while (transform != NNBBCNJPFJK)
		{
			text = transform.name + "/" + text;
			transform = transform.parent;
		}
		return text;
	}

	public void NIJCKENBIHJ()
	{
		if (!(NNGMBEAHCCB > 0f))
		{
			return;
		}
		NNGMBEAHCCB = -1f;
		foreach (AnimationMixerPlayable item in KICKBKLNFLK)
		{
			if (item.IsValid())
			{
				Playable output = item.GetOutput(0);
				Playable input = item.GetInput(0);
				if (output.IsValid() && input.IsValid())
				{
					item.DisconnectInput(0);
					output.DisconnectInput(0);
					output.ConnectInput(0, input, 0);
				}
				item.Destroy();
			}
		}
	}

	private static void KDOIDFGPBCL(AnimationClip LPGLJLFKGKP, string LJOKKHADJFE, string PDEEOEDOEGA, Quaternion HFPNIAIPPMH, float MCDAKDBJJPP)
	{
		LPGLJLFKGKP.SetCurve(LJOKKHADJFE, typeof(Transform), PDEEOEDOEGA + ".x", AnimationCurve.Constant(0f, MCDAKDBJJPP, HFPNIAIPPMH.x));
		LPGLJLFKGKP.SetCurve(LJOKKHADJFE, typeof(Transform), PDEEOEDOEGA + ".y", AnimationCurve.Constant(0f, MCDAKDBJJPP, HFPNIAIPPMH.y));
		LPGLJLFKGKP.SetCurve(LJOKKHADJFE, typeof(Transform), PDEEOEDOEGA + ".z", AnimationCurve.Constant(0f, MCDAKDBJJPP, HFPNIAIPPMH.z));
		LPGLJLFKGKP.SetCurve(LJOKKHADJFE, typeof(Transform), PDEEOEDOEGA + ".w", AnimationCurve.Constant(0f, MCDAKDBJJPP, HFPNIAIPPMH.w));
	}

	public static void BFMKCDAGKLC(AnimationClip LPGLJLFKGKP, Transform DHDMIDDLJAO)
	{
		Animator componentInChildren = DHDMIDDLJAO.GetComponentInChildren<Animator>();
		Transform transform = DHDMIDDLJAO.Find("root");
		string text = BBIHBFGMJLJ(transform, componentInChildren.transform);
		if (!string.IsNullOrEmpty(text))
		{
			float length = LPGLJLFKGKP.length;
			KDOIDFGPBCL(LPGLJLFKGKP, text, "m_LocalPosition", transform.localPosition, length);
			KDOIDFGPBCL(LPGLJLFKGKP, text, "m_LocalRotation", transform.localRotation, length);
			KDOIDFGPBCL(LPGLJLFKGKP, text, "m_LocalScale", transform.localScale, length);
		}
	}

	public bool Update()
	{
		if (APMIMDDJENN < NNGMBEAHCCB)
		{
			APMIMDDJENN += Time.deltaTime;
			float num = Mathf.Clamp01(APMIMDDJENN / NNGMBEAHCCB);
			float num2 = 1f - (1f - num) * (1f - num);
			foreach (AnimationMixerPlayable item in KICKBKLNFLK)
			{
				if (item.IsValid())
				{
					item.SetInputWeight(0, num2);
					item.SetInputWeight(1, 1f - num2);
				}
			}
			return false;
		}
		NIJCKENBIHJ();
		return true;
	}

	public static Playable AKOKGHPMGBB(AnimationTrack ELNHEKLHDIE, float LMPKNNDBFFF, PlayableGraph AGPJGJBJACB)
	{
		foreach (TimelineClip clip in ELNHEKLHDIE.GetClips())
		{
			if (clip.start <= (double)LMPKNNDBFFF && (double)LMPKNNDBFFF <= clip.end)
			{
				AnimationPlayableAsset animationPlayableAsset = (AnimationPlayableAsset)clip.asset;
				AnimationClipPlayable animationClipPlayable = AnimationClipPlayable.Create(AGPJGJBJACB, animationPlayableAsset.clip);
				animationClipPlayable.SetTime((double)LMPKNNDBFFF - clip.start);
				animationClipPlayable.SetTime((double)LMPKNNDBFFF - clip.start);
				return animationClipPlayable;
			}
		}
		return Playable.Null;
	}

	private static void KDOIDFGPBCL(AnimationClip LPGLJLFKGKP, string LJOKKHADJFE, string PDEEOEDOEGA, Vector3 NECKPKCEBJM, float MCDAKDBJJPP)
	{
		LPGLJLFKGKP.SetCurve(LJOKKHADJFE, typeof(Transform), PDEEOEDOEGA + ".x", AnimationCurve.Constant(0f, MCDAKDBJJPP, NECKPKCEBJM.x));
		LPGLJLFKGKP.SetCurve(LJOKKHADJFE, typeof(Transform), PDEEOEDOEGA + ".y", AnimationCurve.Constant(0f, MCDAKDBJJPP, NECKPKCEBJM.y));
		LPGLJLFKGKP.SetCurve(LJOKKHADJFE, typeof(Transform), PDEEOEDOEGA + ".z", AnimationCurve.Constant(0f, MCDAKDBJJPP, NECKPKCEBJM.z));
	}
}
