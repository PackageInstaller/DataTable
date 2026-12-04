using System;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class UTCASpreadOperator_OctoDirectional : IUTCAMonoOperator<UTCASpreadParam>, IUTCAMonoOperatorBase, IResetable
{
	public bool EnableAlphaChange;

	public float SpreadCoeff = 15f;

	public float SpreadOffsetMax = 100f;

	public Vector2 SpreadAlphaActiveRange = new Vector2(0.1f, 0.4f);

	public Vector2 SpreadAlphaValueRange = new Vector2(0f, 1f);

	public float SpreadValueLimitMin = 0.1f;

	public RectTransform trans_leftSpread;

	public RectTransform trans_rightSpread;

	public RectTransform trans_left;

	public RectTransform trans_right;

	public RectTransform trans_top;

	public RectTransform trans_bot;

	public RectTransform trans_leftTopFrame;

	public RectTransform trans_leftDownFrame;

	public RectTransform trans_rightTopFrame;

	public RectTransform trans_rightDownFrame;

	public RectTransform trans_ScaleSpread;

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
		if (trans_leftSpread != null)
		{
			leftSpreadLocation = trans_leftSpread.localPosition;
		}
		if (trans_rightSpread != null)
		{
			rightSpreadLocation = trans_rightSpread.localPosition;
		}
		if (trans_left != null)
		{
			leftNormalLocation = trans_left.localPosition;
		}
		if (trans_right != null)
		{
			rightNormalLocation = trans_right.localPosition;
		}
		if (trans_top != null)
		{
			topNormalLocation = trans_top.localPosition;
		}
		if (trans_bot != null)
		{
			botNormalLocation = trans_bot.localPosition;
		}
		if (trans_leftTopFrame != null)
		{
			leftTopFrameNormalLocation = trans_leftTopFrame.localPosition;
		}
		if (trans_leftDownFrame != null)
		{
			leftDownFrameNormalLocation = trans_leftDownFrame.localPosition;
		}
		if (trans_rightTopFrame != null)
		{
			rightTopFrameNormalLocation = trans_rightTopFrame.localPosition;
		}
		if (trans_rightDownFrame != null)
		{
			rightDownFrameNormalLocation = trans_rightDownFrame.localPosition;
		}
		if (trans_ScaleSpread != null)
		{
			ScaleSpreadSize = trans_ScaleSpread.sizeDelta;
		}
		if (EnableAlphaChange)
		{
			SetAllAlpha(0f);
		}
	}

	public void OperateMono(UTCASpreadParam param)
	{
		float num = Mathf.Clamp(SpreadCoeff * param.m_TotalSpread_Final, 0f, SpreadOffsetMax);
		if (EnableAlphaChange && param.m_TotalSpread_Final >= SpreadAlphaActiveRange.x && param.m_TotalSpread_Final <= SpreadAlphaActiveRange.y)
		{
			float value = Mathf.InverseLerp(SpreadAlphaActiveRange.x, SpreadAlphaActiveRange.y, param.m_TotalSpread_Final);
			float allAlpha = Mathf.InverseLerp(SpreadAlphaValueRange.x, SpreadAlphaValueRange.y, value);
			SetAllAlpha(allAlpha);
		}
		else if (EnableAlphaChange && param.m_TotalSpread_Final < SpreadAlphaActiveRange.x)
		{
			SetAllAlpha(SpreadAlphaValueRange.x);
		}
		else if (EnableAlphaChange && param.m_TotalSpread_Final > SpreadAlphaActiveRange.y)
		{
			SetAllAlpha(SpreadAlphaValueRange.y);
		}
		if (EnableAlphaChange && param.m_TotalSpread_Final < SpreadValueLimitMin)
		{
			SetAllAlpha(0f);
		}
		Vector3 vector = new Vector3(num, 0f, 0f);
		float num2 = num * Mathf.Cos(MathF.PI / 4f);
		float num3 = num * Mathf.Sin(MathF.PI / 4f);
		UpdateTransformPosition(ref trans_leftSpread, ref leftSpreadLocation, -vector);
		UpdateTransformPosition(ref trans_rightSpread, ref rightSpreadLocation, vector);
		Vector3 offset = new Vector3(0f - num, 0f, 0f);
		Vector3 offset2 = new Vector3(num, 0f, 0f);
		Vector3 offset3 = new Vector3(0f, 0f - num, 0f);
		Vector3 offset4 = new Vector3(0f, num, 0f);
		Vector3 offset5 = new Vector3(0f - num2, 0f - num3, 0f);
		Vector3 offset6 = new Vector3(0f - num2, num3, 0f);
		Vector3 offset7 = new Vector3(num2, 0f - num3, 0f);
		Vector3 offset8 = new Vector3(num2, num3, 0f);
		Vector3 offset9 = new Vector3(num, num, 0f);
		UpdateTransformPosition(ref trans_left, ref leftNormalLocation, offset);
		UpdateTransformPosition(ref trans_right, ref rightNormalLocation, offset2);
		UpdateTransformPosition(ref trans_top, ref topNormalLocation, offset4);
		UpdateTransformPosition(ref trans_bot, ref botNormalLocation, offset3);
		UpdateTransformPosition(ref trans_leftTopFrame, ref leftTopFrameNormalLocation, offset6);
		UpdateTransformPosition(ref trans_leftDownFrame, ref leftDownFrameNormalLocation, offset5);
		UpdateTransformPosition(ref trans_rightTopFrame, ref rightTopFrameNormalLocation, offset8);
		UpdateTransformPosition(ref trans_rightDownFrame, ref rightDownFrameNormalLocation, offset7);
		UpdateTransformScale(ref trans_ScaleSpread, ref ScaleSpreadSize, offset9);
	}

	private void SetAllAlpha(float alpha)
	{
		SetAlpha(trans_leftSpread, alpha);
		SetAlpha(trans_rightSpread, alpha);
		SetAlpha(trans_left, alpha);
		SetAlpha(trans_right, alpha);
		SetAlpha(trans_top, alpha);
		SetAlpha(trans_bot, alpha);
		SetAlpha(trans_leftTopFrame, alpha);
		SetAlpha(trans_leftDownFrame, alpha);
		SetAlpha(trans_rightTopFrame, alpha);
		SetAlpha(trans_rightDownFrame, alpha);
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
		ResetTransformPosition(ref trans_leftSpread, ref leftSpreadLocation);
		ResetTransformPosition(ref trans_rightSpread, ref rightSpreadLocation);
		ResetTransformPosition(ref trans_left, ref leftNormalLocation);
		ResetTransformPosition(ref trans_right, ref rightNormalLocation);
		ResetTransformPosition(ref trans_top, ref topNormalLocation);
		ResetTransformPosition(ref trans_bot, ref botNormalLocation);
		ResetTransformPosition(ref trans_leftTopFrame, ref leftTopFrameNormalLocation);
		ResetTransformPosition(ref trans_leftDownFrame, ref leftDownFrameNormalLocation);
		ResetTransformPosition(ref trans_rightTopFrame, ref rightTopFrameNormalLocation);
		ResetTransformPosition(ref trans_rightDownFrame, ref rightDownFrameNormalLocation);
		ResetSize(ref trans_ScaleSpread, ref ScaleSpreadSize);
		trans_leftSpread = null;
		trans_rightSpread = null;
		trans_left = null;
		trans_right = null;
		trans_top = null;
		trans_bot = null;
		trans_leftTopFrame = null;
		trans_leftDownFrame = null;
		trans_rightTopFrame = null;
		trans_rightDownFrame = null;
		trans_ScaleSpread = null;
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
