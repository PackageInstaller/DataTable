using System;
using System.Collections.Generic;
using Animancer;
using AnimancerFSM.Framework;
using UnityEngine;

namespace GF.DarKov;

[Serializable]
[CreateAssetMenu(fileName = "AnimancerClipsConfig", menuName = "ScriptableObject/DarKov_Amimancer_Clip配置")]
public class AnimancerClipsConfig : ScriptableObject
{
	[SerializeField]
	private List<TransitionEntry> _transitions = new List<TransitionEntry>();

	[SerializeField]
	private List<TagFadeData> _fadeDatas = new List<TagFadeData>();

	[SerializeField]
	private List<TransitionAudioData> _audioDatas = new List<TransitionAudioData>();

	[Range(30f, 90f)]
	public float RotateAngle = 90f;

	public float AimMoveFacingResponseTime = 0.03f;

	[Range(0f, 90f)]
	public float AimMoveFacingSmallAngle = 45f;

	public float AimMoveTurnSpeed = 900f;

	public float AimMoveExitGrace = 0.2f;

	public List<TransitionEntry> Transitions => _transitions;

	public IReadOnlyList<TransitionAudioData> AudioDatas => _audioDatas;

	public bool HBILGNGBCIP(string LPDCEFFGEMM, string MBBGBFIJHPA, out float MKLGCENPBKL)
	{
		foreach (TagFadeData fadeData in _fadeDatas)
		{
			if (fadeData.FromTag == LPDCEFFGEMM && fadeData.ToTag == MBBGBFIJHPA)
			{
				MKLGCENPBKL = fadeData.FadeDuration;
				return true;
			}
		}
		MKLGCENPBKL = 0f;
		return false;
	}

	public bool HBILGNGBCIP(string LCHEENAAGGA, out ITransitionDetailed PLDNADKNAIA)
	{
		foreach (TransitionEntry transition in _transitions)
		{
			if (transition.Tag == LCHEENAAGGA)
			{
				PLDNADKNAIA = transition.Transition;
				return true;
			}
		}
		PLDNADKNAIA = null;
		return false;
	}

	public float KPHLGPELAPL(string LCHEENAAGGA)
	{
		foreach (TransitionEntry transition in _transitions)
		{
			if (transition.Tag == LCHEENAAGGA)
			{
				return (transition.Speed > 0f) ? transition.Speed : 1f;
			}
		}
		return 1f;
	}

	public bool NIDOADCNDKH(string LCHEENAAGGA, out TransitionAudioData KFLOCINDAAA)
	{
		foreach (TransitionAudioData audioData in _audioDatas)
		{
			if (audioData.Tag == LCHEENAAGGA)
			{
				KFLOCINDAAA = audioData;
				return true;
			}
		}
		KFLOCINDAAA = null;
		return false;
	}
}
