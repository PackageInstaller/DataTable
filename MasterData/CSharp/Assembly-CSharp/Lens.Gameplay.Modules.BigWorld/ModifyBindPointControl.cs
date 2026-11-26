using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ModifyBindPointControl : IClass
{
	public enum EUpdateState
	{
		None,
		Normal,
		ToNormal
	}

	private ModifyBindBoneInfo m_modifyBindBoneInfo;

	private EUpdateState m_state;

	private float m_curToNormalTime;

	private Transform targetBindPoint;

	private const string s_targetBone = "HitPoint";

	private const string s_targetBone1 = "Global";

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EUpdateState state
	{
		get
		{
			return m_state;
		}
		set
		{
			m_state = value;
		}
	}

	public Transform bindPoint => m_modifyBindBoneInfo.bindBone;

	public void OnReset()
	{
	}

	public void Update(float deltaTime)
	{
		if (m_state == EUpdateState.Normal)
		{
			UpdateNormalModifyBone();
		}
		else if (m_state == EUpdateState.ToNormal)
		{
			UpdateToNormalModifyBone();
			m_curToNormalTime += deltaTime;
			if (m_curToNormalTime * 1000f >= (float)m_modifyBindBoneInfo.exitBlendTime)
			{
				m_state = EUpdateState.None;
			}
		}
	}

	public void ModifyBindPoint(ModifyBindBoneInfo modifyBindBoneInfo, bool isNew)
	{
		if (isNew)
		{
			m_modifyBindBoneInfo = modifyBindBoneInfo;
		}
		else
		{
			m_modifyBindBoneInfo.xBindBoneInfo = modifyBindBoneInfo.xBindBoneInfo;
			m_modifyBindBoneInfo.yBindBoneInfo = modifyBindBoneInfo.yBindBoneInfo;
			m_modifyBindBoneInfo.zBindBoneInfo = modifyBindBoneInfo.zBindBoneInfo;
			m_modifyBindBoneInfo.target = modifyBindBoneInfo.target;
			m_modifyBindBoneInfo.modifyBindBoneType = modifyBindBoneInfo.modifyBindBoneType;
			m_modifyBindBoneInfo.exitBlendTime = modifyBindBoneInfo.exitBlendTime;
		}
		m_state = EUpdateState.Normal;
		m_curToNormalTime = 0f;
		SetTarget();
		UpdateNormalModifyBone();
	}

	public void ModifyBindPoint(EntityHandle target)
	{
		m_state = EUpdateState.Normal;
		m_modifyBindBoneInfo.target = target;
		m_curToNormalTime = 0f;
		SetTarget();
		UpdateNormalModifyBone();
	}

	private void SetTarget()
	{
		if (m_modifyBindBoneInfo.modifyBindBoneType == SpecialStateBehaviorData.EModifyBindBoneType.LookAtTarget && m_modifyBindBoneInfo.target != null && m_modifyBindBoneInfo.target.IsValid())
		{
			IModel model = m_modifyBindBoneInfo.target.GetEntity<AliveEntity>().model;
			targetBindPoint = model.GetTransform("HitPoint");
			if (targetBindPoint == null)
			{
				targetBindPoint = model.GetTransform("Global");
			}
			if (targetBindPoint == null)
			{
				targetBindPoint = model.transform;
			}
		}
	}

	private void UpdateNormalModifyBone()
	{
		if (m_modifyBindBoneInfo.modifyBindBoneType == SpecialStateBehaviorData.EModifyBindBoneType.ModifyRot)
		{
			m_modifyBindBoneInfo.bindBone.localRotation = Quaternion.Euler(new Vector3(m_modifyBindBoneInfo.xBindBoneInfo.eurAngle, m_modifyBindBoneInfo.yBindBoneInfo.eurAngle, m_modifyBindBoneInfo.zBindBoneInfo.eurAngle));
		}
		else
		{
			if (m_modifyBindBoneInfo.modifyBindBoneType != SpecialStateBehaviorData.EModifyBindBoneType.LookAtTarget)
			{
				return;
			}
			if (m_modifyBindBoneInfo.target == null || !m_modifyBindBoneInfo.target.IsValid())
			{
				m_state = EUpdateState.ToNormal;
			}
			else if (targetBindPoint != null)
			{
				Transform transform = targetBindPoint;
				Vector3.Distance(transform.position, m_modifyBindBoneInfo.bindBone.position);
				m_modifyBindBoneInfo.bindBone.rotation = Quaternion.LookRotation(transform.position - m_modifyBindBoneInfo.bindBone.position);
				Vector3 eulerAngles = m_modifyBindBoneInfo.bindBone.localRotation.eulerAngles;
				if (eulerAngles.x > 180f)
				{
					eulerAngles.x -= 360f;
				}
				if (eulerAngles.y > 180f)
				{
					eulerAngles.y -= 360f;
				}
				if (eulerAngles.z > 180f)
				{
					eulerAngles.z -= 360f;
				}
				if (m_modifyBindBoneInfo.xBindBoneInfo.enable)
				{
					eulerAngles.x = Mathf.Clamp(eulerAngles.x, m_modifyBindBoneInfo.xBindBoneInfo.minAngle, m_modifyBindBoneInfo.xBindBoneInfo.maxAngle);
				}
				else
				{
					eulerAngles.x = 0f;
				}
				if (m_modifyBindBoneInfo.yBindBoneInfo.enable)
				{
					eulerAngles.y = Mathf.Clamp(eulerAngles.y, m_modifyBindBoneInfo.yBindBoneInfo.minAngle, m_modifyBindBoneInfo.yBindBoneInfo.maxAngle);
				}
				else
				{
					eulerAngles.y = 0f;
				}
				if (m_modifyBindBoneInfo.zBindBoneInfo.enable)
				{
					eulerAngles.z = Mathf.Clamp(eulerAngles.z, m_modifyBindBoneInfo.zBindBoneInfo.minAngle, m_modifyBindBoneInfo.zBindBoneInfo.maxAngle);
				}
				else
				{
					eulerAngles.z = 0f;
				}
				m_modifyBindBoneInfo.bindBone.localRotation = Quaternion.Euler(eulerAngles);
			}
		}
	}

	private void UpdateToNormalModifyBone()
	{
		Quaternion quaternion = Quaternion.Euler(Vector3.zero);
		if (m_modifyBindBoneInfo.exitBlendTime == 0)
		{
			m_modifyBindBoneInfo.bindBone.localRotation = quaternion;
			return;
		}
		Quaternion localRotation = m_modifyBindBoneInfo.bindBone.localRotation;
		localRotation = Quaternion.Lerp(localRotation, quaternion, m_curToNormalTime / ((float)m_modifyBindBoneInfo.exitBlendTime / 1000f));
		m_modifyBindBoneInfo.bindBone.localRotation = localRotation;
	}
}
