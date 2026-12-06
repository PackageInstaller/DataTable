using System.Collections;
using UnityEngine;

public class EffectAutoDestroy : HotBehaviour
{
	public float delay = 5f;

	private void Start()
	{
		StartCoroutine(DelayDestroy());
	}

	private IEnumerator DelayDestroy()
	{
		yield return new WaitForSeconds(delay);
		Object.Destroy(gameObject);
	}
}
