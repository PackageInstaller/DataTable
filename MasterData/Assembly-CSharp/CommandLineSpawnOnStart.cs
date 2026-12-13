using UnityEngine;

public class CommandLineSpawnOnStart : MonoBehaviour
{
	public GameObject prefab;

	private void Start()
	{
		Object.Instantiate(prefab);
	}
}
