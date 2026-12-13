using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickButtonUp)]
public class GuideActionClickButtonUp : GuideActionClickBase
{
	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024qNb(EventID.GuideCenterBtnClickedUp, OnBtnClicked);
	}

	protected override void UnRegisterListener()
	{
		base.UnRegisterListener();
		Singleton<EventManager>.Instance._0024SNb(EventID.GuideCenterBtnClickedUp, OnBtnClicked);
	}

	private void OnBtnClicked()
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.GuideTouchMaskHide);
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
				HandleCommonParamsFrom(1);
				Singleton<EventManager>.Instance._0024VNb(EventID.GuideTouchMaskShowByRect, handlerChild as RectTransform);
			}
		}
	}
}
