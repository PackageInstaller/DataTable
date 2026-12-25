using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickXianJianCampActor)]
public class GuideActionClickXianJianCampActor : GuideActionClickBase
{
	private ActivityCampCharacter m_campActor;

	public override void OnRelease()
	{
		base.OnRelease();
		m_campActor = null;
	}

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
		if (ActivityCampMapTask.Instance != null)
		{
			m_campActor.OnInteraction();
		}
	}

	protected override void OnTickAction(float p1)
	{
		int param = GetParam<int>(0);
		if (ActivityCampMapTask.Instance != null)
		{
			m_campActor = ActivityCampMapTask.Instance.FindCharacter(param);
			if (m_campActor != null && !(m_campActor.GetShowCharObj == null) && ActivityCampMapTask.Instance.CanInteractionWithScene())
			{
				HandleCommonParamsFrom(1);
				Singleton<EventManager>.Instance._0024BOb(EventID.GuideTouchMaskShowByBounds, m_campActor.GetShowCharObj.GetComponentInChildren<Collider>().bounds);
			}
		}
	}
}
