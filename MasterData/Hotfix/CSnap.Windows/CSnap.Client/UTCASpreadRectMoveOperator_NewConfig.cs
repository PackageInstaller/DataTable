using System;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class UTCASpreadRectMoveOperator_NewConfig : IUTCAMonoOperator<UTCASpreadParam>, IUTCAMonoOperatorBase, IResetable
{
	public UTCASpreadRectMoveConfig config;

	private Vector3 leftSpreadLocation;

	private Vector3 rightSpreadLocation;

	private Vector3 leftNormalLocation;

	private Vector3 rightNormalLocation;

	private Vector3 topNormalLocation;

	private Vector3 botNormalLocation;

	private Vector3 leftTopFrameNormalLocation;

	private Vector3 leftDownFrameNormalLocation;

	private Vector3 rightTopFrameNormalLocation;

	private Vector3 rightDownFrameNormalLocation;

	private Vector3 ScaleSpreadSize;

	public void Init()
	{
		if (config.trans_leftSpread != null)
		{
			leftSpreadLocation = config.trans_leftSpread.localPosition;
		}
		if (config.trans_rightSpread != null)
		{
			rightSpreadLocation = config.trans_rightSpread.localPosition;
		}
		if (config.trans_left != null)
		{
			leftNormalLocation = config.trans_left.localPosition;
		}
		if (config.trans_right != null)
		{
			rightNormalLocation = config.trans_right.localPosition;
		}
		if (config.trans_top != null)
		{
			topNormalLocation = config.trans_top.localPosition;
		}
		if (config.trans_bot != null)
		{
			botNormalLocation = config.trans_bot.localPosition;
		}
		if (config.trans_leftTopFrame != null)
		{
			leftTopFrameNormalLocation = config.trans_leftTopFrame.localPosition;
		}
		if (config.trans_leftDownFrame != null)
		{
			leftDownFrameNormalLocation = config.trans_leftDownFrame.localPosition;
		}
		if (config.trans_rightTopFrame != null)
		{
			rightTopFrameNormalLocation = config.trans_rightTopFrame.localPosition;
		}
		if (config.trans_rightDownFrame != null)
		{
			rightDownFrameNormalLocation = config.trans_rightDownFrame.localPosition;
		}
		if (config.trans_ScaleSpread != null)
		{
			ScaleSpreadSize = config.trans_ScaleSpread.sizeDelta;
		}
		if (config.EnableAlphaChange)
		{
			SetAllAlpha(0f);
		}
	}

	public void OperateMono(UTCASpreadParam param)
	{
		float num = Mathf.Clamp(config.SpreadCoeff * param.m_TotalSpread_Final, 0f, config.SpreadOffsetMax);
		if (config.EnableAlphaChange && param.m_TotalSpread_Final >= config.SpreadAlphaActiveRange.x && param.m_TotalSpread_Final <= config.SpreadAlphaActiveRange.y)
		{
			float value = Mathf.InverseLerp(config.SpreadAlphaActiveRange.x, config.SpreadAlphaActiveRange.y, param.m_TotalSpread_Final);
			float allAlpha = Mathf.InverseLerp(config.SpreadAlphaValueRange.x, config.SpreadAlphaValueRange.y, value);
			SetAllAlpha(allAlpha);
		}
		else if (config.EnableAlphaChange && param.m_TotalSpread_Final < config.SpreadAlphaActiveRange.x)
		{
			SetAllAlpha(config.SpreadAlphaValueRange.x);
		}
		else if (config.EnableAlphaChange && param.m_TotalSpread_Final > config.SpreadAlphaActiveRange.y)
		{
			SetAllAlpha(config.SpreadAlphaValueRange.y);
		}
		if (config.EnableAlphaChange && param.m_TotalSpread_Final < config.SpreadValueLimitMin)
		{
			SetAllAlpha(0f);
		}
		Vector3 vector = new Vector3(num, 0f, 0f);
		float num2 = num * Mathf.Cos(MathF.PI / 4f);
		float num3 = num * Mathf.Sin(MathF.PI / 4f);
		UpdateTransformPosition(ref config.trans_leftSpread, ref leftSpreadLocation, -vector);
		UpdateTransformPosition(ref config.trans_rightSpread, ref rightSpreadLocation, vector);
		Vector3 offset = new Vector3(0f - num, 0f, 0f);
		Vector3 offset2 = new Vector3(num, 0f, 0f);
		Vector3 offset3 = new Vector3(0f, 0f - num, 0f);
		Vector3 offset4 = new Vector3(0f, num, 0f);
		Vector3 offset5 = new Vector3(0f - num2, 0f - num3, 0f);
		Vector3 offset6 = new Vector3(0f - num2, num3, 0f);
		Vector3 offset7 = new Vector3(num2, 0f - num3, 0f);
		Vector3 offset8 = new Vector3(num2, num3, 0f);
		Vector3 offset9 = new Vector3(num, num, 0f);
		UpdateTransformPosition(ref config.trans_left, ref leftNormalLocation, offset);
		UpdateTransformPosition(ref config.trans_right, ref rightNormalLocation, offset2);
		UpdateTransformPosition(ref config.trans_top, ref topNormalLocation, offset4);
		UpdateTransformPosition(ref config.trans_bot, ref botNormalLocation, offset3);
		UpdateTransformPosition(ref config.trans_leftTopFrame, ref leftTopFrameNormalLocation, offset6);
		UpdateTransformPosition(ref config.trans_leftDownFrame, ref leftDownFrameNormalLocation, offset5);
		UpdateTransformPosition(ref config.trans_rightTopFrame, ref rightTopFrameNormalLocation, offset8);
		UpdateTransformPosition(ref config.trans_rightDownFrame, ref rightDownFrameNormalLocation, offset7);
		UpdateTransformScale(ref config.trans_ScaleSpread, ref ScaleSpreadSize, offset9);
	}

	private void SetAllAlpha(float alpha)
	{
		SetAlpha(config.trans_leftSpread, alpha);
		SetAlpha(config.trans_rightSpread, alpha);
		SetAlpha(config.trans_left, alpha);
		SetAlpha(config.trans_right, alpha);
		SetAlpha(config.trans_top, alpha);
		SetAlpha(config.trans_bot, alpha);
		SetAlpha(config.trans_leftTopFrame, alpha);
		SetAlpha(config.trans_leftDownFrame, alpha);
		SetAlpha(config.trans_rightTopFrame, alpha);
		SetAlpha(config.trans_rightDownFrame, alpha);
	}

	private void SetAlpha(RectTransform rect, float alpha)
	{
		if (!(rect == null))
		{
			CanvasGroup component = rect.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = alpha;
			}
		}
	}

	private void UpdateTransformScale(ref RectTransform transform, ref Vector3 originalPos, Vector3 offset)
	{
		if (transform != null)
		{
			transform.sizeDelta = originalPos + offset;
		}
	}

	private void UpdateTransformPosition(ref RectTransform transform, ref Vector3 originalPos, Vector3 offset)
	{
		if (transform != null)
		{
			transform.localPosition = originalPos + offset;
		}
	}

	public void Dispose()
	{
		ResetTransformPosition(ref config.trans_leftSpread, ref leftSpreadLocation);
		ResetTransformPosition(ref config.trans_rightSpread, ref rightSpreadLocation);
		ResetTransformPosition(ref config.trans_left, ref leftNormalLocation);
		ResetTransformPosition(ref config.trans_right, ref rightNormalLocation);
		ResetTransformPosition(ref config.trans_top, ref topNormalLocation);
		ResetTransformPosition(ref config.trans_bot, ref botNormalLocation);
		ResetTransformPosition(ref config.trans_leftTopFrame, ref leftTopFrameNormalLocation);
		ResetTransformPosition(ref config.trans_leftDownFrame, ref leftDownFrameNormalLocation);
		ResetTransformPosition(ref config.trans_rightTopFrame, ref rightTopFrameNormalLocation);
		ResetTransformPosition(ref config.trans_rightDownFrame, ref rightDownFrameNormalLocation);
		ResetSize(ref config.trans_ScaleSpread, ref ScaleSpreadSize);
		leftSpreadLocation = Vector3.zero;
		rightSpreadLocation = Vector3.zero;
		leftNormalLocation = Vector3.zero;
		rightNormalLocation = Vector3.zero;
		topNormalLocation = Vector3.zero;
		botNormalLocation = Vector3.zero;
		leftTopFrameNormalLocation = Vector3.zero;
		leftDownFrameNormalLocation = Vector3.zero;
		rightTopFrameNormalLocation = Vector3.zero;
		rightDownFrameNormalLocation = Vector3.zero;
		ScaleSpreadSize = Vector3.one;
	}

	private void ResetSize(ref RectTransform transform, ref Vector3 originalSize)
	{
		if (transform != null)
		{
			transform.sizeDelta = originalSize;
		}
	}

	private void ResetTransformPosition(ref RectTransform transform, ref Vector3 originalPos)
	{
		if (transform != null)
		{
			transform.localPosition = originalPos;
		}
	}

	public void Reset()
	{
	}
}
