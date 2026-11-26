using System;
using AK.Wwise;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Item;

public class StonePotLeaf : MonoBehaviour
{
	public StonePotPerformMono stonePot;

	public Collider groundCollider;

	public Transform[] IkRelatedRoot;

	[Range(0f, 1f)]
	public float[] IkRelatedWeight;

	public Vector3 DonwDestination;

	[Range(0f, 10f)]
	public float DownSpeed = 1f;

	[Range(0f, 10f)]
	public float RecoverSpeed = 1f;

	private Vector3[] IkRootLocal;

	private float m_CurrentAlpha;

	private Vector3 m_StartOffset;

	private Vector3 m_CurrentOffset;

	private float m_CurveRatio = 1f;

	private bool IsSomethingOn;

	private IKinematicProvider m_Provider;

	private void Update()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null)
		{
			if (!groundCollider.isTrigger && controllingEntity.entity is HeroEntity heroEntity)
			{
				if (heroEntity.characterMovement.currentGround.collider == groundCollider)
				{
					TryEnter(heroEntity.characterMovement.collider);
				}
				else
				{
					TryLeave(heroEntity.characterMovement.collider);
				}
			}
		}
		else
		{
			TryLeave(null);
		}
		if (!(m_CurrentAlpha >= 1f) && IkRootLocal != null)
		{
			if (IsSomethingOn)
			{
				m_CurrentAlpha += DownSpeed * TimeManager.globalDeltaTime;
				m_CurrentAlpha = Math.Min(m_CurrentAlpha, 1f);
				float val = stonePot.DownCurve.Evaluate(m_CurrentAlpha) * m_CurveRatio;
				val = Math.Min(val, 1f);
				m_CurrentOffset = m_StartOffset + (DonwDestination / m_CurveRatio - m_StartOffset) * val;
			}
			else
			{
				m_CurrentAlpha += RecoverSpeed * TimeManager.globalDeltaTime;
				m_CurrentAlpha = Math.Min(m_CurrentAlpha, 1f);
				float num = stonePot.RecoverCurve.Evaluate(m_CurrentAlpha);
				m_CurrentOffset = m_StartOffset + (Vector3.zero - m_StartOffset) * num;
			}
			for (int i = 0; i < IkRelatedRoot.Length; i++)
			{
				IkRelatedRoot[i].localPosition = IkRootLocal[i] + m_CurrentOffset * IkRelatedWeight[i];
			}
		}
	}

	private void TryEnter(Collider other)
	{
		if (IsSomethingOn)
		{
			return;
		}
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(other);
		if (entityFromCollider.entityHandle == EntityManager.ControllingEntity)
		{
			AliveEntity entity = entityFromCollider.entityHandle.GetEntity<AliveEntity>();
			if (entity != null && !(entity.transform.position.y < groundCollider.bounds.center.y) && !((entity.characterMovement?.velocity ?? Vector3.zero).y > 0.1f))
			{
				IsSomethingOn = true;
				OnCharacterOn();
			}
		}
	}

	private void TryLeave(Collider other)
	{
		if (!IsSomethingOn)
		{
			return;
		}
		if (other == null)
		{
			IsSomethingOn = false;
			OnCharacterLeave();
			return;
		}
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(other);
		if (other == null || entityFromCollider.entityHandle == EntityManager.ControllingEntity)
		{
			IsSomethingOn = false;
			OnCharacterLeave();
		}
	}

	private void OnCharacterOn()
	{
		if (IkRootLocal == null)
		{
			IkRootLocal = new Vector3[IkRelatedRoot.Length];
			for (int i = 0; i < IkRelatedRoot.Length; i++)
			{
				IkRootLocal[i] = IkRelatedRoot[i].localPosition;
			}
			CalculateCurveRatio();
		}
		m_CurrentAlpha = 0f;
		m_StartOffset = m_CurrentOffset;
		string text = TDGameTable.QueryString(ConstType.STEP_ON_STONE_POT_LEAF_SOUND);
		if (!string.IsNullOrEmpty(text))
		{
			AudioManager.Play(text, gameObject);
		}
	}

	private void CalculateCurveRatio()
	{
		float num = 0f;
		Keyframe[] keys = stonePot.DownCurve.keys;
		foreach (Keyframe keyframe in keys)
		{
			float num2 = math.abs(keyframe.value);
			if (num2 > num)
			{
				num = num2;
			}
		}
		if (num > 0f)
		{
			m_CurveRatio = 1f / num;
		}
	}

	private void OnCharacterLeave()
	{
		m_CurrentAlpha = 0f;
		m_StartOffset = m_CurrentOffset;
	}
}
