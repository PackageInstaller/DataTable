using UnityEngine;

namespace GameLogic.UI;

public class SpringLine : MonoBehaviour
{
	public float To;

	public float MaxOffset = 0.2f;

	public float CircleTime = 0.5f;

	private UI2DSprite _sprite;

	private float _time;

	private float _begin;

	private float _nowFrom;

	private float _nowTo;

	private int counter;

	private void Awake()
	{
		_sprite = GetComponent<UI2DSprite>();
		To = Mathf.Clamp01(To);
		CircleTime = Mathf.Max(0.1f, CircleTime);
		MaxOffset = Mathf.Clamp(MaxOffset, 0f, 0.5f);
		if (_sprite != null)
		{
			_begin = _sprite.fillAmount;
			_nowFrom = _begin;
		}
		_nowTo = To;
		counter = 0;
	}

	private void Update()
	{
		if (_sprite == null || CircleTime <= 0f)
		{
			return;
		}
		if (_time == 0f)
		{
			_time = Time.time;
		}
		float num = (Time.time - _time) / CircleTime;
		if (num < 1f)
		{
			float fillAmount = Mathf.Lerp(_nowFrom, _nowTo, num);
			_sprite.fillAmount = fillAmount;
			return;
		}
		counter++;
		_time = 0f;
		_sprite.fillAmount = _nowTo;
		_nowFrom = _nowTo;
		if (counter % 2 == 1)
		{
			_nowTo = _begin + Random.Range(-1f * MaxOffset, MaxOffset);
			_nowTo = Mathf.Clamp01(_nowTo);
		}
		else
		{
			_nowTo = To + Random.Range(-1f * MaxOffset, MaxOffset);
			_nowTo = Mathf.Clamp01(_nowTo);
		}
	}
}
