using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class SplineMoveMixer : PlayableBehaviour
{
	private struct clipData
	{
		public float weight;

		public Vector3 poisition;

		public Quaternion rotation;

		public bool controlRotation;
	}

	internal PlayableDirector m_Director;

	internal IEnumerable<TimelineClip> m_Clips;

	internal Transform m_Go;

	private List<clipData> availableData = new List<clipData>();

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		availableData.Clear();
		int num = 0;
		foreach (TimelineClip clip in m_Clips)
		{
			SplineMoveBehaviour behaviour = ((ScriptPlayable<SplineMoveBehaviour>)playable.GetInput(num)).GetBehaviour();
			if (behaviour != null)
			{
				SplineMoveClip splineMoveClip = clip.asset as SplineMoveClip;
				float inputWeight = playable.GetInputWeight(num);
				if (inputWeight > 0f)
				{
					availableData.Add(new clipData
					{
						weight = inputWeight,
						poisition = behaviour.GetCurrentPosition(),
						rotation = behaviour.GetCurrentRotation(),
						controlRotation = splineMoveClip.controlRotation
					});
				}
				num++;
			}
		}
		if (availableData.Count <= 0)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		Quaternion quaternion = Quaternion.identity;
		foreach (clipData availableDatum in availableData)
		{
			zero += availableDatum.poisition * availableDatum.weight;
			quaternion = Quaternion.Lerp(quaternion, availableDatum.rotation, availableDatum.controlRotation ? availableDatum.weight : 0f);
		}
		m_Go.position = zero;
		m_Go.rotation = quaternion;
	}
}
