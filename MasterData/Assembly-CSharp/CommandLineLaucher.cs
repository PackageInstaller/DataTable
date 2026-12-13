using UnityEngine;

public class CommandLineLaucher : MonoBehaviour
{
	public GameObject mPrefab;

	private void Start()
	{
		if (mPrefab != null)
		{
			Object.Instantiate(mPrefab);
		}
	}
}
