using System;
using UnityEngine;

namespace Flux;

[Serializable]
public struct FTriggerInfo
{
	public LayerMask triggerLayer;

	public float damage;
}
