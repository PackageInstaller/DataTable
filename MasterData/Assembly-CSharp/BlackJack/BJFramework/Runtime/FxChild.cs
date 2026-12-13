using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

public class FxChild : MonoBehaviour
{
	public GameObject m_prefab;

	public bool m_visible = true;

	private bool m_animationVisible;

	private GameObject m_childGameObject;

	private void Awake()
	{
		if (m_prefab != null)
		{
			m_childGameObject = GameObjectInstanteUtil.Instantiate(m_prefab);
			m_childGameObject.transform.SetParent(transform, worldPositionStays: false);
			m_childGameObject.SetActive(value: false);
		}
		m_animationVisible = false;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		if (m_childGameObject != null)
		{
			m_childGameObject.SetActive(value: false);
		}
		m_animationVisible = false;
	}

	private void OnDrawGizmosSelected()
	{
		if (m_visible)
		{
			Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
			Vector3 vector = localToWorldMatrix.GetColumn(0);
			Vector3 vector2 = localToWorldMatrix.GetColumn(1);
			Vector3 vector3 = localToWorldMatrix.GetColumn(2);
			Vector3 vector4 = localToWorldMatrix.GetColumn(3);
			Gizmos.color = Color.red;
			Gizmos.DrawLine(vector4, vector4 + vector);
			Gizmos.color = Color.green;
			Gizmos.DrawLine(vector4, vector4 + vector2);
			Gizmos.color = Color.blue;
			Gizmos.DrawLine(vector4, vector4 + vector3);
		}
	}

	private void Update()
	{
		if (!(m_childGameObject == null) && m_childGameObject.activeSelf != m_animationVisible)
		{
			m_childGameObject.SetActive(m_animationVisible);
		}
	}

	private void LateUpdate()
	{
		m_animationVisible = m_visible;
	}
}
