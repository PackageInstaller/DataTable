using System.Collections.Generic;
using UnityEngine;

public class TestFog : MonoBehaviour
{
	public static float m_gridEdgeLength = 1f;

	public static int m_transitionFrame = 120;

	private List<NpcController> m_npc = new List<NpcController>();

	public void Awake()
	{
	}

	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.Alpha0))
		{
			new List<Vector3>
			{
				new Vector3(7f, 12f, 0f),
				new Vector3(7f, 13f, 0f),
				new Vector3(7f, 14f, 0f),
				new Vector3(7f, 15f, 0f),
				new Vector3(7f, 16f, 0f),
				new Vector3(6f, 13f, 0f),
				new Vector3(8f, 13f, 0f),
				new Vector3(6f, 15f, 0f),
				new Vector3(8f, 15f, 0f)
			};
		}
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			new List<Vector3>
			{
				new Vector3(6f, 15f, 0f),
				new Vector3(7f, 15f, 0f),
				new Vector3(8f, 15f, 0f),
				new Vector3(7f, 16f, 0f),
				new Vector3(7f, 12f, 1f),
				new Vector3(7f, 13f, 1f),
				new Vector3(7f, 14f, 1f),
				new Vector3(6f, 13f, 1f),
				new Vector3(8f, 13f, 1f)
			};
		}
		if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			new List<Vector3>
			{
				new Vector3(6f, 13f, 0f),
				new Vector3(7f, 13f, 0f),
				new Vector3(8f, 13f, 0f),
				new Vector3(7f, 12f, 0f),
				new Vector3(7f, 14f, 1f),
				new Vector3(7f, 15f, 1f),
				new Vector3(7f, 16f, 1f),
				new Vector3(6f, 15f, 1f),
				new Vector3(8f, 15f, 1f)
			};
		}
		if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			new List<Vector3>
			{
				new Vector3(12f, 7f, 0f),
				new Vector3(13f, 7f, 0f),
				new Vector3(14f, 7f, 0f),
				new Vector3(15f, 7f, 0f),
				new Vector3(16f, 7f, 0f),
				new Vector3(13f, 6f, 0f),
				new Vector3(13f, 8f, 0f),
				new Vector3(15f, 6f, 0f),
				new Vector3(15f, 8f, 0f)
			};
		}
		if (Input.GetKeyDown(KeyCode.Alpha4))
		{
			new List<Vector3>
			{
				new Vector3(15f, 6f, 0f),
				new Vector3(15f, 7f, 0f),
				new Vector3(15f, 8f, 0f),
				new Vector3(16f, 7f, 0f),
				new Vector3(12f, 7f, 1f),
				new Vector3(13f, 7f, 1f),
				new Vector3(14f, 7f, 1f),
				new Vector3(13f, 6f, 1f),
				new Vector3(13f, 8f, 1f)
			};
		}
		if (Input.GetKeyDown(KeyCode.Alpha5))
		{
			new List<Vector3>
			{
				new Vector3(13f, 6f, 0f),
				new Vector3(13f, 7f, 0f),
				new Vector3(13f, 8f, 0f),
				new Vector3(12f, 7f, 0f),
				new Vector3(14f, 7f, 1f),
				new Vector3(15f, 7f, 1f),
				new Vector3(16f, 7f, 1f),
				new Vector3(15f, 6f, 1f),
				new Vector3(15f, 8f, 1f)
			};
		}
	}
}
