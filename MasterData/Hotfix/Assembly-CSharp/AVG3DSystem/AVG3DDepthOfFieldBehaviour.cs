using System;
using UnityEngine.Playables;

namespace AVG3DSystem;

[Serializable]
public class AVG3DDepthOfFieldBehaviour : PlayableBehaviour
{
	public float FocusDistance;

	public float FocalLength;

	public float Aperture;

	public bool RenderAfterTransparent;
}
