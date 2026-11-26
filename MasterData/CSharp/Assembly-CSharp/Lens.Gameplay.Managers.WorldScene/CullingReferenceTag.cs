using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class CullingReferenceTag : MonoBehaviour, ICustomLodMono
{
	[SerializeField]
	private ECullingMode m_cullingMode;

	[SerializeField]
	private Vector3 m_center;

	[SerializeField]
	private Vector3 m_size = Vector3.one;

	[SerializeField]
	private float m_radius = 4f;

	private ICustomLodMono _customLodMonoImplementation;

	[SerializeField]
	public GameObject target;

	private static Mesh tempPrimitiveCubeMesh;

	private static Mesh tempPrimitiveSphereMesh;

	public ECullingMode cullingMode => m_cullingMode;

	public Vector3 center
	{
		get
		{
			return m_center;
		}
		set
		{
			m_center = value;
		}
	}

	public Vector3 position
	{
		get
		{
			return transform.position;
		}
		set
		{
			transform.position = value;
		}
	}

	public GameObject obj
	{
		get
		{
			return gameObject;
		}
		set
		{
		}
	}

	public Vector3 size
	{
		get
		{
			if (m_cullingMode == ECullingMode.Box)
			{
				return m_size;
			}
			return new Vector3(m_radius * 2f, m_radius * 2f, m_radius * 2f);
		}
		set
		{
			m_size = value;
		}
	}

	public float radius => m_radius;

	public Component GetTargetComponent()
	{
		if (target != null)
		{
			Renderer component = target.GetComponent<Renderer>();
			CullingPrefabTag component2 = target.GetComponent<CullingPrefabTag>();
			Light component3 = target.GetComponent<Light>();
			if (component2 != null)
			{
				return component2;
			}
			if (component != null)
			{
				return component;
			}
			if (component3 != null)
			{
				return component3;
			}
		}
		return null;
	}

	private void OnDrawGizmos()
	{
		if (tempPrimitiveCubeMesh == null)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			tempPrimitiveCubeMesh = gameObject.GetComponent<MeshFilter>().sharedMesh;
			Object.DestroyImmediate(gameObject);
		}
		if (tempPrimitiveSphereMesh == null)
		{
			GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			tempPrimitiveSphereMesh = gameObject2.GetComponent<MeshFilter>().sharedMesh;
			Object.DestroyImmediate(gameObject2);
		}
		Color color = Gizmos.color;
		Gizmos.color = Color.red;
		if (m_cullingMode == ECullingMode.Box)
		{
			Gizmos.DrawWireMesh(tempPrimitiveCubeMesh, transform.position + m_center, transform.rotation, Vector3.Scale(m_size, transform.lossyScale));
		}
		else if (m_cullingMode == ECullingMode.Sphere)
		{
			Gizmos.DrawWireMesh(tempPrimitiveSphereMesh, transform.position + m_center, transform.rotation, radius * transform.lossyScale);
		}
		Gizmos.color = color;
	}
}
