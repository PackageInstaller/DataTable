using EZ_Pooling;
using UnityEngine;

public class test_sandbox : MonoBehaviour
{
	public Transform[] prefabs;

	private Transform mSpawnObj;

	private void OnGUI()
	{
		if (GUI.Button(new Rect(10f, 70f, 100f, 30f), "Spawn"))
		{
			mSpawnObj = EZ_PoolManager.Spawn(prefabs[0], Random.insideUnitSphere * 4f, Random.rotation);
		}
		if (GUI.Button(new Rect(10f, 100f, 100f, 30f), "DeSpawn"))
		{
			EZ_PoolManager.Despawn(mSpawnObj);
		}
	}
}
