using System;
using UnityEngine;

namespace Lens.RenderPipeline.Splines;

[Serializable]
public struct BakeNode
{
	public Vector3 point;

	public Vector3 rotate;

	public float scale;

	public float disFromStart;
}
