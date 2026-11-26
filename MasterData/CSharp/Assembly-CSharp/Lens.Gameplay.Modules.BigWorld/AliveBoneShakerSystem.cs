using System;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveBoneShakerSystem : ISystem, IClass, ITransmit
{
	private EntityHandle m_aliveEntity;

	private BoneShaker m_boneShaker;

	private int bodyPartMask;

	public string className { get; set; } = "AliveIKControlSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_aliveEntity = entity;
		m_boneShaker = m_aliveEntity.GetEntity<AliveEntity>().model?.Get<BoneShaker>();
		if (m_boneShaker != null && m_boneShaker.triggerColliders.colliders.Count == 0)
		{
			m_boneShaker.triggerColliders.colliders.Add((m_aliveEntity.GetEntity<AliveEntity>().model as ICollider).GetCollider(0));
			m_boneShaker.triggerColliders.bodyParts.Add(EBodyPart.UpperBody);
			m_boneShaker.triggerColliders.shakeTimes.Add(0.2f);
			m_boneShaker.triggerColliders.shakeRanges.Add(0.2f);
			m_boneShaker.triggerColliders.weights.Add(0.2f);
		}
	}

	void IClass.OnReset()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		try
		{
			switch (type)
			{
			case ETransmitType.ReceiveDamage:
			{
				ReceiveDamageTransmitArgs obj = args as ReceiveDamageTransmitArgs;
				Vector3 dir = obj.dir;
				Collider collider = obj.collider;
				float ratio = obj.ratio;
				bool valueOrDefault = m_boneShaker?.IK?.solver?.initiated == true;
				bool valueOrDefault2 = m_boneShaker?.m_fabrIk?.solver?.initiated == true;
				if ((valueOrDefault || valueOrDefault2) && m_boneShaker.Contains(collider, out var bodyPart) && ((1 << (int)bodyPart) & bodyPartMask) == 0)
				{
					m_boneShaker.StartShake(dir, collider, ratio);
					int configId = m_aliveEntity.GetEntity<AliveEntity>().data.configId;
					if (configId == 500314 || configId == 500315)
					{
						MediaPackUtility.MediaPackPlayAudioByMediaPack(m_aliveEntity?.GetEntity<AliveEntity>().model.gameObject, "Play_SFX_World_GPO_QiboChallenge_XJZY_BeHit", m_aliveEntity?.GetEntity<AliveEntity>().model.gameObject.transform, EntityUtility.IsPlayerCampMainControl(m_aliveEntity?.GetEntity<AliveEntity>()?.data));
					}
				}
				break;
			}
			case ETransmitType.BoneShaker:
			{
				BoneShakeTransmitArgs obj2 = args as BoneShakeTransmitArgs;
				EBodyPart bodyPart2 = obj2.bodyPart;
				Vector3 dir2 = obj2.dir;
				float shakeTime = obj2.shakeTime;
				float shakeRange = obj2.shakeRange;
				if (!(m_boneShaker == null))
				{
					m_boneShaker.StartShakeByType(dir2, bodyPart2, shakeTime, shakeRange);
				}
				break;
			}
			case ETransmitType.ForbiddenBoneShake:
				if (!(m_boneShaker == null))
				{
					ForbiddenBoneShake forbiddenBoneShake = args as ForbiddenBoneShake;
					if (forbiddenBoneShake.active)
					{
						bodyPartMask |= forbiddenBoneShake.forbiddenBodyPart;
						m_boneShaker.StopShake(bodyPartMask);
					}
					else
					{
						bodyPartMask &= ~forbiddenBoneShake.forbiddenBodyPart;
					}
				}
				break;
			}
		}
		catch (Exception arg)
		{
			AliveEntity aliveEntity = m_aliveEntity?.GetEntity<AliveEntity>();
			string arg2 = ((aliveEntity?.transform != null) ? aliveEntity.transform.gameObject.name : "null");
			MJLog.LogError($"[BoneShaker] OnTransmit exception entity={arg2} ex={arg}", ELogModule.Entity);
		}
	}
}
