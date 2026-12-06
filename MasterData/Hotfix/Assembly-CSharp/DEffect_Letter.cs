using System;
using System.Text;
using UnityEngine;

public class DEffect_Letter : MonoBehaviour
{
	public static readonly string PERCENT = "%";

	private UILabel _uiLabel_text;

	private float _from;

	private float _to;

	private string _prefix = string.Empty;

	private string _suffix = string.Empty;

	private float _interval;

	private StringBuilder _builder = new StringBuilder(10);

	private void Awake()
	{
		_uiLabel_text = gameObject.GetComponent<UILabel>();
	}

	private void OnDestroy()
	{
		_prefix = string.Empty;
		_suffix = string.Empty;
		_builder.Clear();
	}

	public void Begin(float from, float to, float duration, float interval, string prefix = null, string suffix = null, Action finish = null)
	{
		if (_uiLabel_text == null)
		{
			return;
		}
		_from = from;
		_to = to;
		_prefix = prefix;
		_suffix = suffix;
		_interval = 0f;
		GameTimer.Create(duration, (float pass, float delta) =>
		{
			if (_interval > interval)
			{
				_interval -= interval;
				_from = (int)Mathf.Floor(pass / duration * (to - from) + from);
				if (!Print())
				{
					_from = _to;
				}
			}
			_interval += delta;
		}, () =>
		{
			_from = _to;
			Print();
			finish?.Invoke();
		});
	}

	public void Begin(float from, float to, float duration, float interval, Action<float> update, Action finish = null)
	{
		if (_uiLabel_text == null)
		{
			return;
		}
		_from = from;
		_to = to;
		_interval = 0f;
		GameTimer.Create(duration, (float pass, float delta) =>
		{
			if (_interval > interval)
			{
				_interval -= interval;
				_from = (int)Mathf.Floor(pass / duration * (to - from) + from);
				Print();
				update?.Invoke(_from);
			}
			_interval += delta;
		}, () =>
		{
			_from = _to;
			Print();
			update?.Invoke(_from);
			finish?.Invoke();
		});
	}

	private bool Print()
	{
		bool result = false;
		_builder.Append(_prefix);
		_builder.Append(_from);
		_builder.Append(_suffix);
		if (_uiLabel_text != null)
		{
			result = true;
			_uiLabel_text.text = _builder.ToString();
		}
		_builder.Clear();
		return result;
	}
}
