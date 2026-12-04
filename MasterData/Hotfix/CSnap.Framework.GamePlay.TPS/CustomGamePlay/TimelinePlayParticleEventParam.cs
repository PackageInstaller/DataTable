using FluxEnum;
using UnityEngine;

namespace CustomGamePlay;

public struct TimelinePlayParticleEventParam
{
	public ETransformType transformType;

	public string FirePointName;

	public int PointDistributionId;

	public int VFXId;

	public bool ManuallyRecycle;

	public Vector3 startPos;

	public Vector3 startRotation;

	public Vector3 startScale;
}
