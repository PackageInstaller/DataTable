using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickChildPathButton)]
public class GuideActionClickChildPathButton : GuideActionClickBase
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
			if (num < 0)
			{
				return;
			}
			transform = guideObject.transform.GetChild(num);
		}
		Transform transform2 = (string.IsNullOrEmpty(text) ? transform : transform.Find(text));
		if (!(transform2 == null))
		{
			CheckAndHandleButtonEx(transform2);
			HandleCommonParamsFrom(3);
			Singleton<EventManager>.Instance._0024VNb(EventID.GuideTouchMaskShowByRect, transform2 as RectTransform);
		}
	}
}
