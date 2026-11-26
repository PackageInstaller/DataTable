using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleRescueBtn : UIModule
{
	private RectTransform m_RescueSelfGo;

	private LButton m_RescueSelfArea;

	private bool m_RescueSelfDown;

	private RectTransform m_RescueOtherGo;

	private LButton m_RescueOtherArea;

	private bool m_RescueOtherDown;

	public override void Created()
	{
		m_RescueSelfGo = bind.GetComponent<RectTransform>("RescueSelfGo");
		m_RescueOtherGo = bind.GetComponent<RectTransform>("RescueOtherGo");
		m_RescueSelfArea = bind.GetComponent<LButton>("RescueSelfArea");
		m_RescueOtherArea = bind.GetComponent<LButton>("RescueOtherArea");
		EventAdapter<EBattleEvents>.instance.RegisterEvent(EBattleEvents.CanRescueOtherChange, OnCanRescueOtherChange);
		EventAdapter<EBattleEvents>.instance.RegisterEvent(EBattleEvents.CanRescueSelfChange, OnCanRescueSelfChange);
	}

	public override void Destroy()
	{
		EventAdapter<EBattleEvents>.instance.UnregisterEvent(EBattleEvents.CanRescueOtherChange, OnCanRescueOtherChange);
		EventAdapter<EBattleEvents>.instance.UnregisterEvent(EBattleEvents.CanRescueSelfChange, OnCanRescueSelfChange);
		base.Destroy();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		ConfigTouch(operate: true);
	}

	public override void OnClose()
	{
		base.OnClose();
		ConfigTouch(operate: false);
	}

	private void ConfigTouch(bool operate)
	{
		if (operate)
		{
			ScreenTouch.OnUI_Touch += OnTouch;
			ScreenTouch.On_TouchEnd += OnTouchEnd;
			ScreenTouch.OnUI_Click += OnClick;
		}
		else
		{
			ScreenTouch.OnUI_Touch -= OnTouch;
			ScreenTouch.On_TouchEnd -= OnTouchEnd;
			ScreenTouch.OnUI_Click -= OnClick;
		}
	}

	private void OnTouch(Gesture gesture)
	{
		ProcessRescueOther(gesture.go);
	}

	private void OnTouchEnd(Gesture gesture)
	{
		ProcessRescueOther(null);
	}

	private void OnClick(Gesture gesture)
	{
		if (gesture.go == m_RescueSelfArea.gameObject)
		{
			EventAdapter<EBattleEvents>.instance.DispatchEvent(EBattleEvents.RescueSelfBtnClick);
		}
	}

	private void ProcessRescueOther(GameObject go)
	{
		bool rescueOtherDown = m_RescueOtherDown;
		rescueOtherDown = ((go == m_RescueOtherArea.gameObject) ? true : false);
		if (rescueOtherDown != m_RescueOtherDown)
		{
			m_RescueOtherDown = rescueOtherDown;
			EventAdapter<EBattleEvents>.instance.DispatchEvent(EBattleEvents.RescueOtherBtnPress, VarList.Get() < m_RescueOtherDown);
		}
	}

	private void OnCanRescueOtherChange(EBattleEvents id, VarList args)
	{
		bool flag = BattleManager.rescueCenter.CurrentHelpTarget != null;
		if (flag != m_RescueOtherGo.gameObject.activeSelf)
		{
			m_RescueOtherGo.gameObject.SetActive(flag);
		}
	}

	private void OnCanRescueSelfChange(EBattleEvents id, VarList args)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		bool flag = controllingEntity != null && (controllingEntity.entity as AliveEntity).data.aliveState == EEntityAliveState.OverHurt;
		if (flag != m_RescueSelfGo.gameObject.activeSelf)
		{
			m_RescueSelfGo.gameObject.SetActive(flag);
		}
	}
}
