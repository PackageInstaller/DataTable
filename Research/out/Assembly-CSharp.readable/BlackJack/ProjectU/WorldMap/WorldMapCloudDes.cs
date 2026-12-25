using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapCloudDes : MonoBehaviour
{
	[Header("章节ID")]
	[SerializeField]
	private int m_id;

	public int ChapterId => m_id;
}
