using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[RequireComponent(typeof(LText))]
public class LTextNumAnim : MonoBehaviour
{
	[Header("缓动曲线")]
	public AnimationCurve curve;

	[Header("缓动时间")]
	public float duration;

	[Header("自动补齐")]
	public bool autoPadZeros = true;

	[Header("强制补齐最大值")]
	public bool forcePadZerosWithMax;

	private LText m_textComp;

	public bool fromUseCurrentText;

	private readonly string[] m_padZerosNumMap = new string[9] { "", "0", "00", "000", "0000", "00000", "000000", "0000000", "00000000" };

	private Tween m_tween;

	private int m_bestPadZerosNum;

	public UnityAction animFinishedCallback;

	[NonSerialized]
	public int fixedPadZerosNum = -1;

	private int m_startValue;

	[NonSerialized]
	public bool enableAnim = true;

	private int m_endValue;

	private LText m_text => m_textComp ?? (m_textComp = GetComponent<LText>());

	public int from
	{
		get
		{
			int result = m_startValue;
			if (fromUseCurrentText)
			{
				int.TryParse(m_text.text, out result);
			}
			return result;
		}
		set
		{
			m_startValue = value;
		}
	}

	public int to
	{
		get
		{
			return m_endValue;
		}
		set
		{
			m_endValue = value;
			PlayAnim();
		}
	}

	private void OnDisable()
	{
		ClearTween();
	}

	private void ClearTween()
	{
		if (m_tween != null)
		{
			m_tween.Kill();
			m_tween = null;
		}
	}

	public void PlayAnim()
	{
		ClearTween();
		if (enableAnim)
		{
			CalculateBestPadZeros();
			int fromValue = from;
			m_tween = DOTween.To(() => 0f, (float value) =>
			{
				int num = (int)((float)fromValue + value * (float)(to - fromValue));
				m_text.text = ((autoPadZeros || forcePadZerosWithMax) ? GetPaddedNumStr(num.ToString()) : num.ToString());
			}, 1f, duration).SetEase(curve).OnComplete(() =>
			{
				animFinishedCallback?.Invoke();
			});
		}
	}

	private string GetPaddedNumStr(string str)
	{
		if (str.Length < m_bestPadZerosNum)
		{
			int num = m_bestPadZerosNum - str.Length;
			string text = ((num < m_padZerosNumMap.Length) ? m_padZerosNumMap[num] : null);
			if (!string.IsNullOrEmpty(text))
			{
				str = text + str;
			}
		}
		return str;
	}

	private void CalculateBestPadZeros()
	{
		int length = from.ToString().Length;
		int length2 = to.ToString().Length;
		int num = Mathf.Max(length, length2);
		int num2 = Mathf.Min(length, length2);
		int num3 = (int)Mathf.Pow(10f, num2);
		if (fixedPadZerosNum > 0)
		{
			m_bestPadZerosNum = fixedPadZerosNum;
			return;
		}
		if (autoPadZeros)
		{
			int num4 = 0;
			for (int i = 0; i < num - num2 + 1; i++)
			{
				int num5;
				if (i != 0)
				{
					num5 = ((i != num - num2) ? (9 * num3) : (to - num3 + 1));
				}
				else
				{
					num5 = num3 - from;
				}
				num3 *= 10;
				if (num4 < num5)
				{
					num4 = num5;
					m_bestPadZerosNum = num2 + i;
				}
			}
		}
		if (forcePadZerosWithMax)
		{
			m_bestPadZerosNum = num;
		}
	}
}
