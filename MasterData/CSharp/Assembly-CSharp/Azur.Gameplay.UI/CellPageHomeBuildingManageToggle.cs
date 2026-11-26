using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellPageHomeBuildingManageToggle : UIModule
{
	private const string ON_CLICK_TOGGLE = "onClick_toggle";

	private const string ACTIVE_SELF = "active_self";

	private const string TEXT_NAME1 = "text_name1";

	private const string TEXT_NAME2 = "text_name2";

	private const string GO_ON = "go_on";

	private const string GO_OFF = "go_off";

	private LButtonBinderWrap<UnityAction> m_onClickToggle;

	private GameObjectBinderWrapBool m_activeSelf;

	private LTextMeshProUGUIBinderWrap<string> m_textName1;

	private LTextMeshProUGUIBinderWrap<string> m_textName2;

	private GameObjectBinderWrapBool m_goOn;

	private GameObjectBinderWrapBool m_goOff;

	private const string ON_ANIM = "onAnim";

	private const string OFF_ANIM = "offAnim";

	private Animation m_onAnim;

	private Animation m_offAnim;

	public int m_Index { get; private set; }

	public PageHomeBuildingManageToggleConfig m_Cfg { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_onAnim = bind.GetComponent<Animation>("onAnim");
		m_offAnim = bind.GetComponent<Animation>("offAnim");
		m_onClickToggle = new LButtonBinderWrap<UnityAction>("onClick_toggle", bind);
		m_activeSelf = new GameObjectBinderWrapBool("active_self", bind);
		m_textName1 = new LTextMeshProUGUIBinderWrap<string>("text_name1", bind);
		m_textName2 = new LTextMeshProUGUIBinderWrap<string>("text_name2", bind);
		m_goOn = new GameObjectBinderWrapBool("go_on", bind);
		m_goOff = new GameObjectBinderWrapBool("go_off", bind);
	}

	public override void Created()
	{
		m_onClickToggle.Add = OnClickToggle;
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnClose()
	{
		base.OnClose();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshGamepadLayout();
	}

	private void OnClickToggle()
	{
		Emit(PageHomeBuildingManager.E_Event.PageToggle, m_Index);
	}

	public void RefreshView(PageHomeBuildingManageToggleConfig data, int index)
	{
		m_Index = index;
		m_Cfg = data;
		m_textName1.Value = data.ToggleName;
		m_textName2.Value = data.ToggleName;
		RefreshSystemUnlock();
		RefreshGamepadLayout();
	}

	private void RefreshSystemUnlock()
	{
		m_activeSelf.Value = AzurWorld.IntegrateMgr.SystemUnlockModule.Check(m_Cfg.SystemId);
	}

	public bool SystemUnlocked()
	{
		return AzurWorld.IntegrateMgr.SystemUnlockModule.Check(m_Cfg.SystemId);
	}

	public void PlayInactive()
	{
		m_onAnim.Stop();
		m_goOn.Value = false;
		m_goOff.Value = true;
		m_offAnim.Play("anim_homecenter_build_cell_off");
		RefreshGamepadLayout();
	}

	public void PlayActove()
	{
		m_offAnim.Stop();
		m_goOn.Value = true;
		m_goOff.Value = false;
		m_onAnim.Play("anim_homecenter_build_cell_on");
		RefreshGamepadLayout();
	}

	public void RefreshGamepadLayout()
	{
		if (InputManager.IsEnableGamePad)
		{
			LButton lButton = m_onClickToggle.bindData.obj as LButton;
			if ((bool)lButton)
			{
				PointerEventData eventData = new PointerEventData(EventSystem.current);
				lButton.OnPointerEnter(eventData);
			}
		}
		else
		{
			LButton lButton2 = m_onClickToggle.bindData.obj as LButton;
			if ((bool)lButton2)
			{
				PointerEventData eventData2 = new PointerEventData(EventSystem.current);
				lButton2.OnPointerExit(eventData2);
			}
		}
	}
}
