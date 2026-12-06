using GameLogic.Helper;
using UnityEngine;

public class IncreaseNumber : MonoBehaviour
{
	public delegate void Delegate_phaseChange(float in_phase);

	private static readonly float _TIME_INCREASE = 0.5f;

	private UILabel _label;

	private string _formatStr;

	private long _numFrom;

	private long _numTo;

	private bool _isTime;

	private float _beginTime;

	private Delegate_phaseChange _callBack_phaseChange;

	private void Update()
	{
		if (_label != null && _label.alpha != 1f)
		{
			_beginTime = Time.realtimeSinceStartup;
		}
		else
		{
			if (_beginTime == 0f)
			{
				return;
			}
			float num = Time.realtimeSinceStartup - _beginTime;
			if (num > _TIME_INCREASE)
			{
				_beginTime = 0f;
				if (!_isTime)
				{
					_label.text = string.Format(_formatStr, GLMisc.FormDigitString(_numTo));
				}
				else
				{
					_label.text = string.Format(_formatStr, GLMisc.FormTimeStringInHour(_numTo));
				}
				if (_callBack_phaseChange != null)
				{
					_callBack_phaseChange(1f);
				}
				return;
			}
			float value = num / _TIME_INCREASE;
			value = Mathf.Clamp01(value);
			int num2 = (int)Mathf.Lerp(_numFrom, _numTo, value);
			if (!_isTime)
			{
				_label.text = string.Format(_formatStr, GLMisc.FormDigitString(num2));
			}
			else
			{
				_label.text = string.Format(_formatStr, GLMisc.FormTimeStringInHour(num2));
			}
			if (_callBack_phaseChange != null)
			{
				_callBack_phaseChange(value);
			}
		}
	}

	public void SetNumber(UILabel in_label, string in_formatStr, long in_from, long in_to, Delegate_phaseChange in_cb = null, float in_delayTime = 0f)
	{
		if (!(in_label == null))
		{
			_isTime = false;
			_label = in_label;
			_formatStr = in_formatStr;
			_numFrom = in_from;
			_numTo = in_to;
			_label.text = string.Format(_formatStr, GLMisc.FormDigitString(_numFrom));
			_beginTime = Time.realtimeSinceStartup + in_delayTime;
			_callBack_phaseChange = in_cb;
			if (_callBack_phaseChange != null)
			{
				_callBack_phaseChange(0f);
			}
		}
	}

	public void SetTime(UILabel in_label, string in_formatStr, int in_fromSec, int in_toSec, Delegate_phaseChange in_cb = null, float in_delayTime = 0f)
	{
		_isTime = true;
		SetNumber(in_label, in_formatStr, in_fromSec, in_toSec, null, in_delayTime);
		_label.text = string.Format(_formatStr, GLMisc.FormTimeStringInHour(_numFrom));
	}
}
