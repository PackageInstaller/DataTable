using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class VisiableLayerAsset : PlayableBehaviour
{
	[SerializeField]
	public LayerMask Layer = new LayerMask
	{
		value = Convert.ToInt32("1111111010010010000", 2)
	};

	private int defaultCullingMask;

	private Camera camera;

	private bool isFirstFrame = true;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		camera = playerData as Camera;
		if (camera == null)
		{
			camera = Camera.main;
		}
		if (isFirstFrame)
		{
			isFirstFrame = false;
			defaultCullingMask = camera.cullingMask;
		}
		camera.cullingMask = Layer.value | 0x40000;
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
	}
}
