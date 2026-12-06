using System.Collections.Generic;
using UnityEngine;

public class SceneGridEffectTest : MonoBehaviour
{
	public List<Vector3Int> oldGridList = new List<Vector3Int>
	{
		new Vector3Int(0, 0, 0),
		new Vector3Int(0, 1, 0),
		new Vector3Int(1, 1, 0)
	};

	public List<Vector3Int> newGridList = new List<Vector3Int>
	{
		new Vector3Int(1, 0, 0)
	};

	public List<Vector3Int> removeGridList = new List<Vector3Int>
	{
		new Vector3Int(0, 0, 0)
	};

	public SceneGridEffectController controller;

	private void OnEnable()
	{
		controller = GetComponentInChildren<SceneGridEffectController>();
	}
}
