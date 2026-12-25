using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapWayPointDes : MonoBehaviour
{
	[Header("路点ID")]
	public int m_id;

	[Header("停留的路点")]
	[SerializeField]
	private Transform m_stayPoint;

	public Transform StayPoint
	{
		get
		{
			if (!(m_stayPoint == null))
			{
				return m_stayPoint;
			}
			return transform;
		}
	}

	public void Initlize(int p1)
	{
		m_id = p1;
		m_stayPoint = transform.Find("StayPoint");
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawCube(gameObject.transform.position, Vector3.one * 0.5f);
	}
}
