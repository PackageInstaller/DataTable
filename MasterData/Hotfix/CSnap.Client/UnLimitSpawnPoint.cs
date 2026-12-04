using UnityEngine;

[ExecuteInEditMode]
public class UnLimitSpawnPoint : SpawnPoint
{
	[Header("刷新间隔")]
	public float _SpawnLoopTime;

	[Header("总共波次")]
	public int _TotalWellen;
}
