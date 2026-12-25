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
		Singleton<EventManager>.Instance._0024wob(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	protected override void UnRegisterListener()
	{
		base.UnRegisterListener();
		Singleton<EventManager>.Instance._0024Yob(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	private void OnBtnClicked()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.GuideTouchMaskHide);
		End();
	}

	protected override void OnTickAction(float p1)
	{
		string param = GetParam<string>(0);
		int param2 = GetParam<int>(1);
		GameObject guideObject = Singleton<GuideManager>.Instance.GetGuideObject(param);
		if (!(guideObject == null) && (CheckRollScroll(guideObject, param2, out var p2) || CheckEnhanceScroll(guideObject, param2, out p2)))
		{
			Transform handlerChild = GuideUIUtility.GetHandlerChild(p2);
			if (!(handlerChild == null))
			{
				CheckAndHandleButtonEx(handlerChild);
				HandleCommonParamsFrom(2);
				Singleton<EventManager>.Instance._0024BOb(EventID.GuideTouchMaskShowByRect, handlerChild as RectTransform);
			}
		}
	}

	private bool CheckRollScroll(GameObject p1, int p2, out Transform p3)
	{
		RollScrollView component = p1.GetComponent<RollScrollView>();
		if (component != null)
		{
			RollScrollItem itemByRealIndex = component.GetItemByRealIndex(p2);
			if (itemByRealIndex != null)
			{
				p3 = itemByRealIndex.transform;
				return true;
			}
		}
		p3 = null;
		return false;
	}

	private bool CheckEnhanceScroll(GameObject p1, int p2, out Transform p3)
	{
		EnhanceScrollView component = p1.GetComponent<EnhanceScrollView>();
		if (component != null)
		{
			EnhanceItem itemByRealIndex = component.GetItemByRealIndex(p2);
			if (itemByRealIndex != null)
			{
				p3 = itemByRealIndex.transform;
				return true;
			}
		}
		p3 = null;
		return true;
	}
}
