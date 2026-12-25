using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapWayPointRelateDesc : MonoBehaviour
{
	[Header("相关路点ID")]
	[SerializeField]
	public int m_id;

	public int WayPointId => m_id;
}
