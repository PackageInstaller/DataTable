using UnityEngine;

namespace IQIGame.Onigao.Framework;

[DisallowMultipleComponent]
public class ExProgressBar : ExUIMono
{
	public enum ExProgressBarValueType
	{
		[Tooltip("自定义")]
		None,
		[Tooltip("百分号-2小数")]
		Percentage,
		[Tooltip("百分号-无小数")]
		PercentageF0,
		[Tooltip("当前值/最大值")]
		ValueMax
	}

	public ExProgressBarValueType valueType;

	[SerializeField]
	private ExImage _backGround;

	[SerializeField]
	private ExImage _progressBar;

	[SerializeField]
	private ExImage _progressPreviewBar;

	[SerializeField]
	private ExText _textTitle;

	[SerializeField]
	private ExText _textValue;

	private string _titleText;

	private string _text;

	private float _value = -1f;

	private float _rate;

	private float _valuePreview = -1f;

	private float _ratePreview;

	public ExImage backGround
	{
		get
		{
			return _backGround;
		}
		set
		{
			_backGround = value;
		}
	}

	public ExImage progressBar
	{
		get
		{
			return _progressBar;
		}
		set
		{
			_progressBar = value;
		}
	}

	public ExImage progressPreviewBar
	{
		get
		{
			return _progressPreviewBar;
		}
		set
		{
			_progressPreviewBar = value;
		}
	}

	public ExText textTitle
	{
		get
		{
			return _textTitle;
		}
		set
		{
			_textTitle = value;
		}
	}

	public ExText textValue
	{
		get
		{
			return _textValue;
		}
		set
		{
			_textValue = value;
		}
	}

	public string titleText
	{
		get
		{
			return _titleText;
		}
		set
		{
			if (!string.Equals(_titleText, value))
			{
				_titleText = value;
				if (textTitle != null)
				{
					textTitle.text = value;
				}
			}
		}
	}

	public string text
	{
		get
		{
			return _text;
		}
		set
		{
			if (!string.Equals(_text, value))
			{
				_text = value;
				if (textValue != null)
				{
					textValue.text = value;
				}
			}
		}
	}

	public float minValue { get; set; }

	public float maxValue { get; set; } = 1f;

	public float value
	{
		get
		{
			return _value;
		}
		set
		{
			float min = Mathf.Min(minValue, maxValue);
			float max = Mathf.Max(minValue, maxValue);
			float num = Mathf.Clamp(value, min, max);
			bool flag = _value != num;
			_value = num;
			float num2 = NormalizeRate(num, min, max);
			bool num3 = flag || _rate != num2;
			_rate = num2;
			if (num3 && progressBar != null)
			{
				progressBar.fillAmount = num2;
			}
			OnValueChange();
		}
	}

	public float valuePreview
	{
		get
		{
			return _valuePreview;
		}
		set
		{
			float min = Mathf.Min(minValue, maxValue);
			float max = Mathf.Max(minValue, maxValue);
			float num = Mathf.Clamp(value, min, max);
			bool flag = _valuePreview != num;
			_valuePreview = num;
			float num2 = NormalizeRate(num, min, max);
			bool num3 = flag || _ratePreview != num2;
			_ratePreview = num2;
			if (num3 && progressPreviewBar != null)
			{
				progressPreviewBar.fillAmount = num2;
			}
		}
	}

	protected ExProgressBar()
	{
	}

	private static float NormalizeRate(float value, float min, float max)
	{
		float num = max - min;
		if (num == 0f)
		{
			return 0f;
		}
		return (value - min) / num;
	}

	private void OnValueChange()
	{
		ResetTextValue();
	}

	private void ResetTextValue()
	{
		switch (valueType)
		{
		case ExProgressBarValueType.Percentage:
		case ExProgressBarValueType.PercentageF0:
		{
			float min = Mathf.Min(minValue, maxValue);
			float max = Mathf.Max(minValue, maxValue);
			float num = NormalizeRate(value, min, max) * 100f;
			string text = ((valueType == ExProgressBarValueType.Percentage) ? num.ToString("F2") : num.ToString("F0"));
			this.text = text + "%";
			break;
		}
		case ExProgressBarValueType.ValueMax:
			this.text = $"{value}/{maxValue}";
			break;
		case ExProgressBarValueType.None:
			break;
		}
	}

	public ExProgressBar SetMinMax(float min, float max)
	{
		if (min > max)
		{
			float num = min;
			min = max;
			max = num;
		}
		minValue = min;
		maxValue = max;
		return this;
	}

	public ExProgressBar SetValue(float value, float max, float min = 0f)
	{
		SetMinMax(min, max);
		this.value = value;
		return this;
	}

	public ExProgressBar SetPreviewValue(float value)
	{
		valuePreview = value;
		return this;
	}
}
