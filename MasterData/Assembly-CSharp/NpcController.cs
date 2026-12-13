using UnityEngine;

public class NpcController : MonoBehaviour
{
	public int m_currentTransitionFrame;

	public int m_targetTransitionFrame;

	public int m_range;

	public Vector2Int m_location;

	public int Id => m_location.x * 1000 + m_location.y;

	public void Update()
	{
		transform.position = new Vector3((float)m_location.x * TestFog.m_gridEdgeLength, transform.position.y, (float)m_location.y * TestFog.m_gridEdgeLength);
	}
}
