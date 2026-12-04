using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.PlayParticleDurationEvent, typeof(LogicTimelinePlayParticleTrack), 10)]
public class TimelinePlayParticleEvent : LogicTimelineDurationEventBase
{
	public TimelinePlayParticleEventParam ParticleParam;

	private long RuntimeVFXIndex;

	private GameObject LoadObj;

	private Transform ownerTF;

	private Vector3 spawnLocation;

	private Vector3 spawnRotation;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
		base.OnInit(world, durationEventArgs);
		RuntimeVFXIndex = 0L;
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelinePlayParticleEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelinePlayParticleEvent>();
		oneObject.ParticleParam = ParticleParam;
		return oneObject;
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		SpawnParticle();
	}

	private void SpawnParticle()
	{
		int vFXId = ParticleParam.VFXId;
		if (vFXId != 0 && LogicTimelineHelper.TryGetOwnerTransForm(OwnerWorld, OwnerEntityID, out ownerTF))
		{
			LogicTimelineHelper.GetLocationAndRotation(ParticleParam.transformType, ownerTF, OwnerWorld, OwnerEntityID, ParticleParam.startPos, ParticleParam.startRotation, out spawnLocation, out spawnRotation, out var _, out var _, ParticleParam.FirePointName);
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXTypeId = 0u;
			oneObject.VFXIndexId = vFXId;
			oneObject.Position = new float3(spawnLocation.x, spawnLocation.y, spawnLocation.z);
			oneObject.Rotation = spawnRotation.ToQuaternion();
			oneObject.Scale = new float3(ParticleParam.startScale.x, ParticleParam.startScale.y, ParticleParam.startScale.z);
			oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = OwnerEntityID);
			oneObject.CompletedAction += AfterSpawnEffect;
			RuntimeVFXIndex = VFXUtils.SpawnAsyncVFX(OwnerWorld, oneObject);
		}
	}

	private void AfterSpawnEffect(IVFX vfxObj)
	{
		if (vfxObj != null)
		{
			LoadObj = (vfxObj as BaseMonoBehaviour)?.gameObject;
			if (!(LoadObj == null))
			{
				LogicTimelineHelper.SetLocationAndRotation(ParticleParam.transformType, LoadObj.transform, ownerTF, OwnerWorld, OwnerEntityID, spawnLocation, spawnRotation, ParticleParam.FirePointName);
			}
		}
	}

	protected override void OnFinish()
	{
		base.OnFinish();
		if (!ParticleParam.ManuallyRecycle)
		{
			if (RuntimeVFXIndex > 0)
			{
				VFXUtils.DeSpawnVFX(OwnerWorld, RuntimeVFXIndex);
				RuntimeVFXIndex = 0L;
			}
			LoadObj = null;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		ParticleParam = default;
		RuntimeVFXIndex = 0L;
		LoadObj = null;
		ownerTF = null;
		spawnLocation = Vector3.zero;
		spawnRotation = Vector3.forward;
	}
}
