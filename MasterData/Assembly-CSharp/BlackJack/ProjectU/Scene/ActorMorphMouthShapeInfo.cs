using System;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

[Serializable]
public class ActorMorphMouthShapeInfo
{
	public string blendShapeName = string.Empty;

	[Range(0f, 1f)]
	public float value = 1f;
}
