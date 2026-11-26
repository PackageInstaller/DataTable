using System;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessLookAtParam
{
	[SerializeField]
	public bool IsExitRevert;

	[SerializeField]
	public float TotalWeight = 1f;

	public float BodyWeight;

	public float HeadWeight = 1f;

	public float EyesWeight = 1f;
}
