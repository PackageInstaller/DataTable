using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickChildButton)]
public class GuideActionClickChildButton : GuideActionClickBase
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
		if (guideObject == null)
		{
			return;
		}
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < guideObject.transform.childCount; i++)
		{
			if (guideObject.transform.GetChild(i).gameObject.activeSelf)
			{
				if (num2 == param2)
				{
					num = i;
					break;
				}
				num2++;
			}
		}
		if (num >= 0)
		{
			Transform handlerChild = GuideUIUtility.GetHandlerChild(guideObject.transform.GetChild(num));
			if (!(handlerChild == null))
			{
				CheckAndHandleButtonEx(handlerChild);
				HandleCommonParamsFrom(2);
				Singleton<EventManager>.Instance._0024VNb(EventID.GuideTouchMaskShowByRect, handlerChild as RectTransform);
			}
		}
	}
}
