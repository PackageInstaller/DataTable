using UnityEngine;
using UnityEngine.UI;

namespace GameLogic.UI;

public class SpringVerticalPicture : MonoBehaviour
{
	public int To;

	public int RandomOffset;

	public float CircleTime = 0.5f;

	private Image _image;

	private UI2DSprite _sprite;

	private float _time;

	private int _begin;

	private int _nowFrom;

	private int _nowTo;

	private int counter;

	private void Awake()
	{
		_image = GetComponent<Image>();
		_sprite = GetComponent<UI2DSprite>();
		To = Mathf.Max(To, 0);
		RandomOffset = Mathf.Min(RandomOffset, To);
		_begin = 0;
		_nowFrom = _begin;
		_nowTo = To;
		CircleTime = Mathf.Max(0.1f, CircleTime);
		setHeight(_nowFrom);
		counter = 0;
	}

	private void Update()
	{
		if (CircleTime <= 0f)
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
			int height = (int)Mathf.Lerp(_nowFrom, _nowTo, num);
			setHeight(height);
			return;
		}
		counter++;
		_time = 0f;
		setHeight(_nowTo);
		_nowFrom = _nowTo;
		if (counter % 2 == 1)
		{
			_nowTo = _begin + Random.Range(0, RandomOffset);
			_nowTo = Mathf.Max(_nowTo, 0);
		}
		else
		{
			_nowTo = To - Random.Range(0, RandomOffset);
			_nowTo = Mathf.Max(_nowTo, 0);
		}
	}

	private void setHeight(int in_hight)
	{
		if (in_hight >= 0)
		{
			if (_image != null)
			{
				_image.rectTransform.sizeDelta = new Vector2(_image.rectTransform.sizeDelta.x, in_hight);
			}
			else if (_sprite != null)
			{
				_sprite.height = in_hight;
			}
		}
	}
}
