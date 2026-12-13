using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickButton)]
public class GuideActionClickButton : GuideActionClickBase
{
	protected override void RegisterListener()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	protected override void UnRegisterListener()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	private void OnBtnClicked()
	{
		Singleton<EventManager>.Instance._0024RNb(EventID.GuideTouchMaskHide);
		End();
	}

	protected override void OnTickAction(float _1)
	{
		string param = GetParam<string>(0);
		GameObject guideObject = Singleton<GuideManager>.Instance.GetGuideObject(param);
		if (!(guideObject == null))
		{
			Transform handlerChild = GuideUIUtility.GetHandlerChild(guideObject.transform);
			if (!(handlerChild == null))
			{
				CheckAndHandleButtonEx(handlerChild);
				HandleCommonParamsFrom(1);
				Singleton<EventManager>.Instance._0024sNb(EventID.GuideTouchMaskShowByRect, handlerChild as RectTransform);
			}
		}
	}
}
