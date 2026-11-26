using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class BoxOccluder : MonoBehaviour
{
	public Vector3 center = Vector3.zero;

	public Vector3 size = Vector3.one;

	public bool isPreView = true;

	private Mesh m_BoxMesh;

	private void OnEnable()
	{
		m_BoxMesh = null;
		OcclusionManager.RegisterOccluder(this, isStatic: false);
	}

	private void OnDisable()
	{
		OcclusionManager.UnRegisterOccluder(this);
	}

	private void OnDestroy()
	{
		if (m_BoxMesh != null)
		{
			Object.DestroyImmediate(m_BoxMesh);
		}
	}

	private void OnDrawGizmos()
	{
		if (isPreView)
		{
			if (m_BoxMesh == null)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				m_BoxMesh = gameObject.GetComponent<MeshFilter>().sharedMesh;
				Object.DestroyImmediate(gameObject);
			}
			Gizmos.color = new Color(1f, 0.2f, 0f, 0.3f);
			Matrix4x4 matrix4x = transform.localToWorldMatrix * Matrix4x4.TRS(center, Quaternion.identity, size);
			Gizmos.DrawMesh(m_BoxMesh, new Vector3(matrix4x.m03, matrix4x.m13, matrix4x.m23), matrix4x.rotation, matrix4x.lossyScale);
		}
	}
}
