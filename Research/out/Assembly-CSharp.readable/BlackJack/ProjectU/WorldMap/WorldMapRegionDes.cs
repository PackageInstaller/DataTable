using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

[ExecuteInEditMode]
public class WorldMapRegionDes : MonoBehaviour
{
	[Header("区域ID")]
	public int m_id;

	public void Initlize(int p1)
	{
		m_id = p1;
	}

	private void OnDrawGizmos()
	{
	}
}
