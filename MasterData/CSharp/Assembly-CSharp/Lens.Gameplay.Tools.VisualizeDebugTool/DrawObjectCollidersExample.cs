using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawObjectCollidersExample : MonoBehaviour
{
	public GameObject m_Cube;

	private Vector3 m_CubeInitialLocation;

	private float m_GridSize = 4f;

	private Vector3 m_Position;

	private float m_CubeSpawnTime = 2f;

	private float m_CubeSpawnTimeCounter;

	private void Start()
	{
		m_CubeInitialLocation = m_Cube.transform.position;
	}

	private void Update()
	{
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		m_Position = transform.position + new Vector3(0f, 0f, 0f);
		DrawDebugTools.DrawObjectColliders(gameObject, Color.green);
		m_CubeSpawnTimeCounter += Time.deltaTime;
		if (m_CubeSpawnTimeCounter > m_CubeSpawnTime)
		{
			Object.Instantiate(m_Cube, m_CubeInitialLocation + new Vector3(Random.value * 0.5f, 2f, Random.value * 0.5f), Quaternion.identity, transform);
			m_CubeSpawnTimeCounter = 0f;
		}
	}
}
