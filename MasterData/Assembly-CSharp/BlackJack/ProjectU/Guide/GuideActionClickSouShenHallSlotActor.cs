using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickSouShenHallSlotActor)]
public class GuideActionClickSouShenHallSlotActor : GuideActionClickBase
{
	private HallCharSlotSetting m_slot;

	public override void OnRelease()
	{
		base.OnRelease();
		m_slot = null;
	}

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
		if (CampMapTask.Instance != null)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.Hall_MonsterCharClick, m_slot);
		}
	}

	protected override void OnTickAction(float _1)
	{
		int param = GetParam<int>(0);
		int param2 = GetParam<int>(1);
		if (UIManager.Instance.FindUITaskWithName(typeof(HallUITask).Name) is HallUITask hallUITask)
		{
			m_slot = hallUITask.GetHallSlot((E_HallCharPosType)param, param2);
			Collider collider = ((m_slot != null) ? m_slot.GetComponentInChildren<Collider>() : null);
			if (!(m_slot == null) && !(collider == null))
			{
				HandleCommonParamsFrom(1);
				Singleton<EventManager>.Instance._0024VNb(EventID.GuideTouchMaskShowByBounds, collider.bounds);
			}
		}
	}
}
