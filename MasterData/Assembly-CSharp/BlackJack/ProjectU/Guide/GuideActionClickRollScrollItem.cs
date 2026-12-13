using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickRollScrollItem)]
public class GuideActionClickRollScrollItem : GuideActionClickBase
{
	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024qNb(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	protected override void UnRegisterListener()
	{
		base.UnRegisterListener();
		Singleton<EventManager>.Instance._0024SNb(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	private void OnBtnClicked()
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.GuideTouchMaskHide);
		End();
	}

	protected override void OnTickAction(float _1)
	{
		string param = GetParam<string>(0);
		int param2 = GetParam<int>(1);
		GameObject guideObject = Singleton<GuideManager>.Instance.GetGuideObject(param);
		if (!(guideObject == null) && (CheckRollScroll(guideObject, param2, out var _2) || CheckEnhanceScroll(guideObject, param2, out _2)))
		{
			Transform handlerChild = GuideUIUtility.GetHandlerChild(_2);
			if (!(handlerChild == null))
			{
				CheckAndHandleButtonEx(handlerChild);
				HandleCommonParamsFrom(2);
				Singleton<EventManager>.Instance._0024VNb(EventID.GuideTouchMaskShowByRect, handlerChild as RectTransform);
			}
		}
	}

	private bool CheckRollScroll(GameObject _1, int _1, out Transform _1)
	{
		RollScrollView component = _1.GetComponent<RollScrollView>();
		if (component != null)
		{
			RollScrollItem itemByRealIndex = component.GetItemByRealIndex(_1);
			if (itemByRealIndex != null)
			{
				_1 = itemByRealIndex.transform;
				return true;
			}
		}
		_1 = null;
		return false;
	}

	private bool CheckEnhanceScroll(GameObject _1, int _1, out Transform _1)
	{
		EnhanceScrollView component = _1.GetComponent<EnhanceScrollView>();
		if (component != null)
		{
			EnhanceItem itemByRealIndex = component.GetItemByRealIndex(_1);
			if (itemByRealIndex != null)
			{
				_1 = itemByRealIndex.transform;
				return true;
			}
		}
		_1 = null;
		return true;
	}
}
