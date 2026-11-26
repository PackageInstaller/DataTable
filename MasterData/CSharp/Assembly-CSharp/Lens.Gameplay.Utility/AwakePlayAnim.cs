using System.Collections;
using UnityEngine;

namespace Lens.Gameplay.Utility;

public class AwakePlayAnim : MonoBehaviour
{
	[SerializeField]
	private Animation anim;

	[SerializeField]
	[Min(0f)]
	private float waitTime;

	private Coroutine waitEvent;

	private void OnEnable()
	{
		if (!(anim == null))
		{
			waitEvent = StartCoroutine(WaitAndPlay());
		}
	}

	private void OnDisable()
	{
		if (waitEvent != null)
		{
			StopCoroutine(waitEvent);
		}
		waitEvent = null;
	}

	private IEnumerator WaitAndPlay()
	{
		yield return new WaitForSeconds(waitTime);
		if (anim != null)
		{
			anim.Play();
		}
	}

	private void OnValidate()
	{
		anim = GetComponent<Animation>();
		if (!(anim == null))
		{
			anim.playAutomatically = false;
		}
	}
}
