using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core.Easing;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class LCustomTween : MonoBehaviour
{
	private readonly Dictionary<int, CustomTweenData> m_customTweenDic = new Dictionary<int, CustomTweenData>();

	private readonly Dictionary<int, float> m_passedTimeDic = new Dictionary<int, float>();

	private readonly List<CustomTweenData> m_deleteList = new List<CustomTweenData>();

	private void AddTween(CustomTweenData data)
	{
		int tweenType = (int)data.TweenType;
		m_customTweenDic.set_Item(tweenType, data);
		m_passedTimeDic.set_Item(tweenType, 0f);
	}

	private void RemoveTween(CustomTweenData data)
	{
		int tweenType = (int)data.TweenType;
		if (m_customTweenDic.ContainsKey(tweenType))
		{
			m_customTweenDic.Remove(tweenType);
			m_passedTimeDic.Remove(tweenType);
		}
	}

	private void Update()
	{
		if (m_customTweenDic != null)
		{
			foreach (KeyValuePair<int, CustomTweenData> item in m_customTweenDic)
			{
				ProcessTween(item.Value);
			}
		}
		if (m_deleteList != null && m_deleteList.Count > 0)
		{
			for (int i = 0; i < m_deleteList.Count; i++)
			{
				CustomTweenData data = m_deleteList.get_Item(i);
				RemoveTween(data);
				data.FinishAction?.Invoke();
			}
			m_deleteList.Clear();
		}
	}

	private void ProcessTween(CustomTweenData data)
	{
		float t = ProcessLerpTime(data.EaseType, data.Duration, data.TweenType);
		float num = m_passedTimeDic.get_Item((int)data.TweenType);
		switch (data.TweenType)
		{
		case CustomTweenType.LocalPosition:
			transform.localPosition = Vector3.Lerp(data.StartVector3, data.EndVector3, t);
			if (num >= data.Duration)
			{
				m_deleteList.Add(data);
			}
			break;
		case CustomTweenType.Scale:
			transform.localScale = Vector3.Lerp(data.StartVector3, data.EndVector3, t);
			if (num >= data.Duration)
			{
				m_deleteList.Add(data);
			}
			break;
		case CustomTweenType.CanvasGroupAlpha:
		{
			CanvasGroup canvasGroup = data.TargetBehaviour as CanvasGroup;
			if ((bool)canvasGroup)
			{
				canvasGroup.alpha = Mathf.Lerp(data.StartValue, data.EndValue, t);
			}
			if (num >= data.Duration)
			{
				m_deleteList.Add(data);
			}
			break;
		}
		case (CustomTweenType)3:
			break;
		}
	}

	private float ProcessLerpTime(Ease easeType, float duration, CustomTweenType customTweenType)
	{
		float num = m_passedTimeDic.get_Item((int)customTweenType);
		num += Time.deltaTime;
		m_passedTimeDic.set_Item((int)customTweenType, num);
		return EaseManager.Evaluate(easeType, null, num, duration, 0f, 0f);
	}

	public void DoKill_NoGCAlloc()
	{
		m_customTweenDic.Clear();
		m_passedTimeDic.Clear();
		m_deleteList.Clear();
	}

	public void DOLocalMoveX_NoGCAlloc(float endValue, float duration, Action finishAction = null, Ease easeType = Ease.OutQuad)
	{
		Vector3 localPosition = transform.localPosition;
		CustomTweenData data = new CustomTweenData
		{
			EaseType = easeType,
			Duration = duration,
			TweenType = CustomTweenType.LocalPosition,
			FinishAction = finishAction,
			StartVector3 = localPosition,
			EndVector3 = new Vector3(endValue, localPosition.y, localPosition.z)
		};
		AddTween(data);
	}

	public void DOLocalMoveY_NoGCAlloc(float endValue, float duration, Action finishAction = null, Ease easeType = Ease.OutQuad)
	{
		Vector3 localPosition = transform.localPosition;
		CustomTweenData data = new CustomTweenData
		{
			EaseType = easeType,
			Duration = duration,
			TweenType = CustomTweenType.LocalPosition,
			FinishAction = finishAction,
			StartVector3 = localPosition,
			EndVector3 = new Vector3(localPosition.x, endValue, localPosition.z)
		};
		AddTween(data);
	}

	public void DOLocalMoveZ_NoGCAlloc(float endValue, float duration, Action finishAction = null, Ease easeType = Ease.OutQuad)
	{
		Vector3 localPosition = transform.localPosition;
		CustomTweenData data = new CustomTweenData
		{
			EaseType = easeType,
			Duration = duration,
			TweenType = CustomTweenType.LocalPosition,
			FinishAction = finishAction,
			StartVector3 = localPosition,
			EndVector3 = new Vector3(localPosition.x, localPosition.y, endValue)
		};
		AddTween(data);
	}

	public void DOLocalMove_NoGCAlloc(Vector3 endValue, float duration, Action finishAction = null, Ease easeType = Ease.OutQuad)
	{
		Vector3 localPosition = transform.localPosition;
		CustomTweenData data = new CustomTweenData
		{
			EaseType = easeType,
			Duration = duration,
			TweenType = CustomTweenType.LocalPosition,
			FinishAction = finishAction,
			StartVector3 = localPosition,
			EndVector3 = endValue
		};
		AddTween(data);
	}

	public void DOScale_NoGCAlloc(float endValue, float duration, Action finishAction = null, Ease easeType = Ease.OutQuad)
	{
		Vector3 localScale = transform.localScale;
		CustomTweenData data = new CustomTweenData
		{
			EaseType = easeType,
			Duration = duration,
			TweenType = CustomTweenType.Scale,
			FinishAction = finishAction,
			StartVector3 = localScale,
			EndVector3 = new Vector3(endValue, endValue, endValue)
		};
		AddTween(data);
	}

	public void DOFade_NoGCAlloc(CanvasGroup canvasGroup, float endValue, float duration, Action finishAction = null, Ease easeType = Ease.OutQuad)
	{
		CustomTweenData data = new CustomTweenData
		{
			EaseType = easeType,
			Duration = duration,
			TweenType = CustomTweenType.CanvasGroupAlpha,
			FinishAction = finishAction,
			StartValue = canvasGroup.alpha,
			EndValue = endValue,
			TargetBehaviour = canvasGroup
		};
		AddTween(data);
	}
}
