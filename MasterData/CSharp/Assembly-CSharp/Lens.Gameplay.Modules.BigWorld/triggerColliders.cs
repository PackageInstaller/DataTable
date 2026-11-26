using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public struct triggerColliders
{
	public List<Collider> colliders;

	public List<EBodyPart> bodyParts;

	public List<float> shakeTimes;

	public List<float> shakeRanges;

	public List<float> weights;
}
