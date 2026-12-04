using CustomGamePlay;
using Flux.AbilityTrack;
using FluxEnum;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/(怪物)特效", typeof(FAbilityPlayParticleTrack))]
public class FAbilityPlayParticleEvent : FAbilityDurationEvent
{
	public ETransformType transformType;

	public string FirePointName = string.Empty;

	[Tooltip("暂时没用上")]
	public int PointDistributionId;

	public int VFXId;

	[Header("特效大小,默认请填写(1,1,1)")]
	public Vector3 EffectScale;

	[Header("位置偏移")]
	public Vector3 PositionBias;

	[Header("旋转")]
	public Vector3 Rotation;

	public bool ManuallyRecycle;

	public override string Text => VFXId.ToString();

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		TimelinePlayParticleEventParam particleParam = new TimelinePlayParticleEventParam
		{
			transformType = transformType,
			FirePointName = FirePointName,
			PointDistributionId = PointDistributionId,
			VFXId = VFXId,
			ManuallyRecycle = ManuallyRecycle,
			startPos = PositionBias,
			startRotation = Rotation,
			startScale = EffectScale
		};
		if (particleParam.startScale.Equals(Vector3.zero))
		{
			particleParam.startScale = Vector3.one;
		}
		return new TimelinePlayParticleEvent
		{
			StartFrame = Start,
			EndFrame = End,
			ParticleParam = particleParam
		};
	}
}
