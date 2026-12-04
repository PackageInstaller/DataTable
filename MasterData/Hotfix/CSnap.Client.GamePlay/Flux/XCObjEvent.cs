using System;
using CSnap.Client;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Math;
using CustomGamePlay;
using FluxEnum;
using UnityEngine;
using UnityEngine.Serialization;

namespace Flux;

[Serializable]
public class XCObjEvent : XCEvent
{
	public bool isEffect;

	[FormerlySerializedAs("transfromType")]
	public ETransformType transformType;

	public string FirePointName = string.Empty;

	public GameObject LoadObj;

	public Vector3 playerOffset;

	public Vector3 startPos = Vector3.zero;

	public Vector3 startRotation = Vector3.zero;

	public Vector3 startScale = Vector3.one;

	public int PointDistributionId;

	public int VFXId;

	public bool ManuallyRecycle;

	public long RuntimeVFXIndex;

	public override void Init(SkillOwner owner, XCEventsTrack eventOwner)
	{
		base.Init(owner, eventOwner);
		RuntimeVFXIndex = 0L;
	}

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		if ((bool)LoadObj)
		{
			SetObjectFirstPos(context);
			LoadObj.SetActive(value: true);
		}
		if (isEffect)
		{
			SpawnParticle(context);
		}
		base.OnTrigger(timeSinceTrigger, context);
	}

	private void SpawnParticle(XCEventsRunnerContext context)
	{
		if (VFXId == 0)
		{
			return;
		}
		TransformTypeHelper.GetLocationAndRotation(context, transformType, skillOwner.AttackerTF, skillOwner, startPos, startRotation, out var spawnLocation, out var spawnRotation, out var _, out var _, FirePointName, 0, ContextEventBehavior);
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXTypeId = 0u;
		oneObject.VFXIndexId = VFXId;
		oneObject.Position = new float3(spawnLocation.x, spawnLocation.y, spawnLocation.z);
		oneObject.Rotation = spawnRotation.ToQuaternion();
		oneObject.Scale = new float3(startScale.x, startScale.y, startScale.z);
		oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = skillOwner.OwnerEntityId);
		oneObject.CompletedAction += (IVFX vfx) =>
		{
			if (vfx is VFXBase vFXBase)
			{
				LoadObj = vFXBase.gameObject;
			}
			if (!(LoadObj == null))
			{
				TransformTypeHelper.SetLocationAndRotation(context, transformType, LoadObj.transform, skillOwner.AttackerTF, skillOwner, spawnLocation, spawnRotation, FirePointName);
			}
		};
		RuntimeVFXIndex = VFXUtils.SpawnAsyncVFX(skillOwner.OwnerWorld, oneObject);
	}

	private void SetObjectFirstPos(XCEventsRunnerContext context)
	{
		if ((bool)LoadObj)
		{
			TransformTypeHelper.GetLocationAndRotation(context, transformType, skillOwner.AttackerTF, skillOwner, startPos, startRotation, out var location, out var rotationEuler, out var _, out var _, FirePointName, 0, ContextEventBehavior);
			TransformTypeHelper.SetLocationAndRotation(context, transformType, LoadObj.transform, skillOwner.AttackerTF, skillOwner, location, rotationEuler, FirePointName);
			LoadObj.transform.localScale = startScale;
		}
	}

	public override void OnFinish()
	{
		base.OnFinish();
		if ((bool)LoadObj && !isEffect)
		{
			LoadObj.SetActive(value: false);
		}
	}

	public void CheckReCycle()
	{
		if (ManuallyRecycle || !LoadObj)
		{
			return;
		}
		if (skillOwner.OwnerWorld != null)
		{
			if (isEffect)
			{
				if (RuntimeVFXIndex >= 0)
				{
					VFXUtils.DeSpawnVFX(skillOwner.OwnerWorld, RuntimeVFXIndex);
					RuntimeVFXIndex = 0L;
				}
			}
			else if (skillOwner.OwnerWorld.GetService<IService>("NewPoolService") is PoolService poolService)
			{
				poolService.GetDefault().Release(LoadObj);
			}
		}
		LoadObj = null;
	}
}
