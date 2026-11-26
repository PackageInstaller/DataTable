using System;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Tools.ModelComponents;

public class DuangManualComponent : MonoBehaviour
{
	public Transform target;

	public float duration = 1f;

	public float maxAngle = 20f;

	public bool autoDestroy;

	public Action onStop;

	private float m_timeElapsed;

	private Vector3 m_dir;

	public bool isRuning { get; private set; }

	public void PlayAnim(Vector3 dir)
	{
		if (dir.magnitude == 0f)
		{
			MJLog.LogError("input param dir length == 0");
		}
		else if (!isRuning)
		{
			m_timeElapsed = 0f;
			m_dir = dir.normalized;
			isRuning = true;
			if (target == null)
			{
				target = transform;
			}
		}
	}

	public void StopAnim()
	{
		m_timeElapsed = duration;
		isRuning = false;
		DoStop();
	}

	private void DoStop()
	{
		onStop?.Invoke();
		if (autoDestroy)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void Update()
	{
		if (!(target == null))
		{
			if (m_timeElapsed < duration)
			{
				float num = m_timeElapsed / duration;
				float num2 = Mathf.Lerp(maxAngle, 0f, num);
				float num3 = Mathf.Sin(num * MathF.PI * 1f);
				Quaternion localRotation = Quaternion.AngleAxis(num2 * num3, m_dir);
				target.transform.localRotation = localRotation;
				m_timeElapsed += Time.deltaTime;
			}
			else
			{
				target.transform.localRotation = Quaternion.identity;
				isRuning = false;
				DoStop();
			}
		}
	}
}
