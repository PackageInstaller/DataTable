using System;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
[AddComponentMenu("怪物编辑/添加组")]
public class EnemyGroup : MonoBehaviour
{
	public int GroupID = 1;

	public bool IsEnemyGenerator;

	public int ExpandWaveId;

	public bool PreDeploymentDisplay;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
