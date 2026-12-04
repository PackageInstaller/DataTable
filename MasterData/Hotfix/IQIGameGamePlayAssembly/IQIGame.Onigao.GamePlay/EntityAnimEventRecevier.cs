using System.Collections;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EntityAnimEventRecevier : MonoBehaviour
{
	public EntityDriver entityDriver { get; private set; }

	private void Awake()
	{
		if (transform.parent != null)
		{
			entityDriver = transform.parent.GetComponent<EntityDriver>();
		}
	}

	public void ActiveObject(int index)
	{
		if (entityDriver != null)
		{
			entityDriver.ActiveObject(index);
		}
	}

	public void DeactiveObject(int index)
	{
		if (entityDriver != null)
		{
			entityDriver.DeactiveObject(index);
		}
	}

	private void PlayAudio(int audioId)
	{
		if (entityDriver != null)
		{
			StartCoroutine(PlayAudioLater(audioId));
		}
	}

	public void PlayAudioImmediately(int audioId)
	{
		if (entityDriver != null)
		{
			entityDriver.PlayAudio(audioId);
		}
	}

	private IEnumerator PlayAudioLater(int audioId)
	{
		yield return null;
		if (entityDriver != null)
		{
			entityDriver.PlayAudio(audioId);
		}
	}

	public void PlayFootStep(int index)
	{
		if (entityDriver != null)
		{
			entityDriver.PlayFootStep(index);
		}
	}
}
