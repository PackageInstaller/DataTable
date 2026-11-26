using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class KiBoVersusRestrainComponent3D : CommonBarComponent3D
{
	public int type;

	public CanvasGroup CanvasGroup;

	private bool m_showRestrainRegistered;

	public override void Init(IHeadInfoComponent parent)
	{
		base.Init(parent);
		gameObject.SetActive(value: false);
		CanvasGroup.alpha = 1f;
		RegisterShowRestrain();
	}

	public override void Release()
	{
		UnregisterShowRestrain();
		if (gameObject != null)
		{
			gameObject.SetActive(value: false);
		}
		if (CanvasGroup != null)
		{
			CanvasGroup.alpha = 1f;
		}
		base.Release();
	}

	private void RegisterShowRestrain()
	{
		if (!m_showRestrainRegistered)
		{
			SmartTriggerManager.RegisterEventTrigger(ETriggerType.ShowRestrain, ShowRestrain);
			m_showRestrainRegistered = true;
		}
	}

	private void UnregisterShowRestrain()
	{
		if (m_showRestrainRegistered)
		{
			SmartTriggerManager.UnregisterEventTrigger(ETriggerType.ShowRestrain, ShowRestrain);
			m_showRestrainRegistered = false;
		}
	}

	private new void OnDestroy()
	{
		if (m_showRestrainRegistered)
		{
			int valueOrDefault = (m_aliveEntity?.entity?.data?.entityId).GetValueOrDefault();
			UnregisterShowRestrain();
			MJLog.LogError("[KIBO_DUEL][HUD] KiBoVersusRestrainComponent3D 未调用 Release 就被销毁，已兜底注销 ShowRestrain。entityId={0}, instanceId={1}", valueOrDefault, GetInstanceID(), ELogModule.KiboArena);
		}
	}

	private void ShowRestrain(BaseTriggerParams obj)
	{
		if (obj is ShowRestrainTP showRestrainTP && m_aliveEntity != null && m_aliveEntity.entity != null && m_aliveEntity.entity.data != null && showRestrainTP.entityId == m_aliveEntity.entity.data.entityId && gameObject != null)
		{
			gameObject.SetActive(showRestrainTP.type == type);
		}
	}

	public override void OnReceiveOtherComponentEvent(EBattleHeadInfoEventType type)
	{
		base.OnReceiveOtherComponentEvent(type);
		switch (type)
		{
		case EBattleHeadInfoEventType.KiBoVersusUltraSkillStart:
			CanvasGroup.alpha = 0f;
			break;
		case EBattleHeadInfoEventType.KiBoVersusUltraSkillStop:
			CanvasGroup.alpha = 1f;
			break;
		}
	}
}
