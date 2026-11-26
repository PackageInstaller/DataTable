using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class VisibleRangeChecker : BaseRangeChecker
{
	private float m_VisionDistance;

	private static readonly Vector3[] s_CheckOffsets = new Vector3[5]
	{
		new Vector3(0f, 0f, 0f),
		new Vector3(0.5f, 0f, 0f),
		new Vector3(-0.5f, 0f, 0f),
		new Vector3(0f, 0.5f, 0f),
		new Vector3(0f, -0.5f, 0f)
	};

	private int m_CheckCount = 3;

	private string m_StartNode = "Neck";

	private Transform m_StartTrans;

	private RaycastHit m_HitInfo;

	private CapsuleCollider m_Collider;

	public void Init(float distance, EntityHandle entity)
	{
		m_VisionDistance = distance;
		ModelControl modelControl = entity.GetEntity<AliveEntity>().model as ModelControl;
		if (modelControl != null)
		{
			m_StartTrans = modelControl.GetTransByName(m_StartNode);
		}
	}

	public override bool IsInRange(Vector3 targetPosition)
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null)
		{
			return false;
		}
		m_Collider = controllingHeroEntity.entity.transform.gameObject.GetComponent<CapsuleCollider>();
		if (m_StartTrans != null && m_Collider != null)
		{
			Vector3 position = m_StartTrans.position;
			float radius = m_Collider.radius;
			float halfHeight = m_Collider.height / 2f;
			Vector3 center = m_Collider.center;
			string text = null;
			bool flag = false;
			int num = 0;
			for (int i = 0; i < s_CheckOffsets.Length; i++)
			{
				Vector3 vector = targetPosition + GetOffsetPos(s_CheckOffsets[i], radius, halfHeight, center);
				if (Physics.Raycast(position, vector - position, out m_HitInfo, m_VisionDistance))
				{
					if (!flag)
					{
						text = m_Collider.name;
						flag = true;
					}
					if (m_HitInfo.collider.name == text)
					{
						num++;
					}
					if (num >= m_CheckCount)
					{
						return true;
					}
				}
				if (num + s_CheckOffsets.Length - i - 1 < m_CheckCount)
				{
					return false;
				}
			}
		}
		return false;
	}

	public new virtual void OnReset()
	{
		m_StartTrans = null;
		m_HitInfo = default;
		m_Collider = null;
	}

	private static Vector3 GetOffsetPos(Vector3 offset, float radius, float halfHeight, Vector3 center)
	{
		offset.x = ((offset.x >= 0f) ? Mathf.Min(radius - 0.01f, offset.x) : Mathf.Max(0f - radius + 0.01f, offset.x));
		offset.z = ((offset.z >= 0f) ? Mathf.Min(radius - 0.01f, offset.z) : Mathf.Max(0f - radius + 0.01f, offset.z));
		offset.y = ((offset.y >= 0f) ? Mathf.Min(halfHeight - 0.01f, offset.y) : Mathf.Max(0f - halfHeight + 0.01f, offset.y));
		return center + offset;
	}
}
