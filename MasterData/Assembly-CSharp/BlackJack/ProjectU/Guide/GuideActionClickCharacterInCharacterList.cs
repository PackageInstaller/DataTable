using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickCharacterInCharacterList)]
public class GuideActionClickCharacterInCharacterList : GuideActionClickBase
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
		int param = GetParam<int>(0);
		if (!(UIManager.Instance.FindUITaskWithName(typeof(CharacterListUITask).Name) is CharacterListUITask characterListUITask))
		{
			return;
		}
		GameObject heroIconObj = characterListUITask.GetHeroIconObj(param);
		if (!(heroIconObj == null))
		{
			Transform handlerChild = GuideUIUtility.GetHandlerChild(heroIconObj.transform);
			if (!(handlerChild == null))
			{
				CheckAndHandleButtonEx(handlerChild);
				HandleCommonParamsFrom(1);
				Singleton<EventManager>.Instance._0024BOb(EventID.GuideTouchMaskShowByRect, handlerChild as RectTransform);
			}
		}
	}
}
