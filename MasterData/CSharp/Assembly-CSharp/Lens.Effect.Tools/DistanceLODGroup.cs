using UnityEngine;

namespace Lens.Effect.Tools;

[ExecuteAlways]
[DefaultExecutionOrder(-10)]
public class DistanceLODGroup : MonoBehaviour
{
	[HideInInspector]
	public float[] lodDistance = new float[4] { 12f, 50f, 100f, 200f };

	[Header("Global")]
	public static bool useGameCamera = false;

	public static bool updateData = true;

	[SerializeField]
	[HideInInspector]
	protected DistanceLOD[] m_LODs;

	protected int m_CurrentLOD = -1;

	public int CurrentLOD
	{
		get
		{
			return m_CurrentLOD;
		}
		set
		{
			m_CurrentLOD = value;
		}
	}

	public int lodCount
	{
		get
		{
			if (m_LODs != null)
			{
				return m_LODs.Length;
			}
			return 0;
		}
	}

	private void AWake()
	{
	}

	public void Update()
	{
		if (m_LODs == null || m_LODs.Length == 0)
		{
			return;
		}
		Camera camera = null;
		camera = Camera.main;
		int num = lodCount - 1;
		float distance = GetDistance(camera);
		for (int i = 0; i < lodCount; i++)
		{
			if (distance < m_LODs[i].distance)
			{
				num = i;
				break;
			}
		}
		CurrentLOD = (updateData ? num : 0);
		UpdateLOD(num);
	}

	public virtual void UpdateLOD(int level)
	{
	}

	public void SetLODs(DistanceLOD[] lods)
	{
		if (lods != null && lods.Length != 0)
		{
			m_LODs = lods;
		}
	}

	public DistanceLOD[] GetLODs()
	{
		return m_LODs;
	}

	public float GetDistance(Camera camera)
	{
		return (camera.transform.position - gameObject.transform.position).magnitude;
	}

	public float GetDistanceRate(Camera camera)
	{
		return GetDistance(camera) / m_LODs[m_LODs.Length - 1].maxDistance;
	}
}
