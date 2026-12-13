using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_PointChildPathTrans)]
public class GuideActionPointChildPathTrans : GuideAction
{
	private const string m_inputLockName = "GuideActionPointChildPathTrans";

	private const int m_commonParamStartIndex = 3;

	private const int m_showDurationParamIndex = 6;

	private bool m_isPointMaskShowing;

	private bool m_isInputLocked;

	protected override void OnHandle()
	{
		TryShowPointMask();
	}

	protected override void OnTick(float _1)
	{
		TryShowPointMask();
	}

	private void TryShowPointMask()
	{
		if (m_isPointMaskShowing)
		{
			return;
		}
		string param = GetParam<string>(0);
		int param2 = GetParam<int>(1);
		string text = GetParam<string>(2);
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Replace('|', '/');
		}
		GameObject guideObject = Singleton<GuideManager>.Instance.GetGuideObject(param);
		if (guideObject == null)
		{
			return;
		}
		Transform transform = guideObject.transform;
		if (param2 >= 0)
		{
			int activeChildRealIndex = GetActiveChildRealIndex(guideObject.transform, param2);
			if (activeChildRealIndex < 0)
			{
				return;
			}
			transform = guideObject.transform.GetChild(activeChildRealIndex);
		}
		RectTransform rectTransform = (string.IsNullOrEmpty(text) ? transform : transform.Find(text)) as RectTransform;
		if (!(rectTransform == null))
		{
			ShowCommonParamsFrom(3);
			Singleton<EventManager>.Instance._0024VNb(EventID.GuideTouchMaskShowByRect, rectTransform);
			m_isPointMaskShowing = true;
			float param3 = GetParam<float>(6);
			if (param3 <= 0f)
			{
				End();
				return;
			}
			UIManager.Instance.GlobalUIInputEnable("GuideActionPointChildPathTrans", _1: false);
			m_isInputLocked = true;
			StartTimer(param3, End);
		}
	}

	private int GetActiveChildRealIndex(Transform _1, int _1)
	{
		int num = 0;
		for (int i = 0; i < _1.childCount; i++)
		{
			if (_1.GetChild(i).gameObject.activeSelf)
			{
				if (num == _1)
				{
					return i;
				}
				num++;
			}
		}
		return -1;
	}

	private void ShowCommonParamsFrom(int _1)
	{
		int param = GetParam<int>(_1);
		int param2 = GetParam<int>(_1 + 1);
		int param3 = GetParam<int>(_1 + 2);
		Singleton<EventManager>.Instance._0024VNb(EventID.GuideHintShowNextClick, param);
		Singleton<EventManager>.Instance._0024WNb(EventID.GuideTipShowNextClick, param2, param3, 0);
	}

	protected override void OnEnd()
	{
		ClearPointMask();
		base.OnEnd();
	}

	public override void OnRelease()
	{
		ClearPointMask();
		base.OnRelease();
	}

	private void ClearPointMask()
	{
		if (m_isPointMaskShowing)
		{
			Singleton<EventManager>.Instance._0024vNb(EventID.GuideTouchMaskHide);
			m_isPointMaskShowing = false;
		}
		if (m_isInputLocked)
		{
			UIManager.Instance.GlobalUIInputBlockClear("GuideActionPointChildPathTrans");
			m_isInputLocked = false;
		}
	}
}
