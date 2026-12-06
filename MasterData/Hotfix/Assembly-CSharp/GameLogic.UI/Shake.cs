using UnityEngine;

namespace GameLogic.UI;

public class Shake : MonoBehaviour
{
	public ControlButton button;

	private static readonly float _SHAKE_TIME = 0.2f;

	private float _shakeStart;

	private void Update()
	{
		if (_shakeStart > 0f)
		{
			if (Time.realtimeSinceStartup - _shakeStart > _SHAKE_TIME)
			{
				_shakeStart = 0f;
				transform.localScale = Vector3.one;
			}
			else if (Time.realtimeSinceStartup - _shakeStart < _SHAKE_TIME / 2f)
			{
				transform.localScale = new Vector3(Mathf.Lerp(1f, 1.1f, Time.realtimeSinceStartup - _shakeStart / _SHAKE_TIME / 2f), Mathf.Lerp(1f, 1.1f, Time.realtimeSinceStartup - _shakeStart / _SHAKE_TIME / 2f), 0f);
			}
			else
			{
				transform.localScale = new Vector3(Mathf.Lerp(1.1f, 1f, (Time.realtimeSinceStartup - _shakeStart - _SHAKE_TIME / 2f) / _SHAKE_TIME / 2f), Mathf.Lerp(1.1f, 1f, (Time.realtimeSinceStartup - _shakeStart - _SHAKE_TIME / 2f) / _SHAKE_TIME / 2f), 0f);
			}
		}
	}

	public void Go()
	{
		_shakeStart = Time.realtimeSinceStartup;
	}
}
