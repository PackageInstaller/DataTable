using UnityEngine;

public class NotDestroyObject : MonoBehaviour
{
	private void Awake()
	{
		Object.DontDestroyOnLoad(gameObject);
	}
}
