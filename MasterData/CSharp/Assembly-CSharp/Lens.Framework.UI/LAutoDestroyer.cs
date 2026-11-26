using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Framework.UI;

public class LAutoDestroyer : MonoBehaviour
{
	public float destroyTime;

	public bool supportPause;

	public Action<GameObject> customDestoryFunc;

	private float lastTime;

	private void Awake()
	{
	}

	private void OnEnable()
	{
		lastTime = destroyTime;
	}

	public void SetLastTime(float time)
	{
		lastTime = time;
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
		if (!(lastTime > 0f))
		{
			return;
		}
		float num = ((!supportPause) ? Time.deltaTime : TimeManager.globalDeltaTime);
		lastTime -= num;
		if (lastTime <= 0f)
		{
			if (customDestoryFunc != null)
			{
				gameObject.SetActive(value: false);
				customDestoryFunc(gameObject);
			}
			else
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}
}
