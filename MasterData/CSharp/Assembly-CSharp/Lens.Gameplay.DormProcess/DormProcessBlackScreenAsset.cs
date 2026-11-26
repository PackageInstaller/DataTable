using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.UI;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessBlackScreenAsset : PlayableBehaviour
{
	public BlackScreenMode mode;

	public AnimationCurve animationCurve;

	public Color color = Color.black;

	public bool ignorePlayerClick;

	[HideInInspector]
	public double currentTime;

	private List<GraphicRaycaster> raycasters = new List<GraphicRaycaster>();

	public float GetWeight(double duration)
	{
		float result = 0f;
		if (duration > 0.0)
		{
			float time = (float)(currentTime / duration);
			if (animationCurve != null)
			{
				result = animationCurve.Evaluate(time);
			}
		}
		return result;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		currentTime = playable.GetTime();
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (ignorePlayerClick)
		{
			GraphicRaycaster[] array = UnityEngine.Object.FindObjectsOfType<GraphicRaycaster>(includeInactive: true);
			foreach (GraphicRaycaster graphicRaycaster in array)
			{
				if (graphicRaycaster.enabled)
				{
					graphicRaycaster.enabled = false;
					raycasters.Add(graphicRaycaster);
				}
			}
		}
		else if (raycasters != null)
		{
			raycasters.Clear();
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (raycasters == null || raycasters.Count <= 0)
		{
			return;
		}
		foreach (GraphicRaycaster raycaster in raycasters)
		{
			if (raycaster != null)
			{
				raycaster.enabled = true;
			}
		}
		raycasters.Clear();
	}
}
