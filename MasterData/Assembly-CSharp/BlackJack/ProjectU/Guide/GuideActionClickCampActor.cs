using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickCampActor)]
public class GuideActionClickCampActor : GuideActionClickBase
{
	private CampCharacter m_campActor;

	public override void OnRelease()
	{
		base.OnRelease();
		m_campActor = null;
	}

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024MNb(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	protected override void UnRegisterListener()
	{
		base.UnRegisterListener();
		Singleton<EventManager>.Instance._0024pNb(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	private void OnBtnClicked()
	{
		Singleton<EventManager>.Instance._0024RNb(EventID.GuideTouchMaskHide);
		End();
		if (CampMapTask.Instance != null)
		{
			m_campActor.OnInteraction();
		}
	}

	protected override void OnTickAction(float _1)
	{
		int param = GetParam<int>(0);
		if (CampMapTask.Instance != null)
		{
			m_campActor = CampMapTask.Instance.FindCharacter(param);
			if (m_campActor != null && !(m_campActor.GetShowCharObj == null) && CampMapTask.Instance.CanInteractionWithScene())
			{
				HandleCommonParamsFrom(1);
				Singleton<EventManager>.Instance._0024sNb(EventID.GuideTouchMaskShowByBounds, m_campActor.GetShowCharObj.GetComponentInChildren<Collider>().bounds);
			}
		}
	}
}
