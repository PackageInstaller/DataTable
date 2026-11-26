using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class CellTravelEvent : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_TIMES = "txt_times";

	protected const string ON_CLICK = "onClick";

	protected const string GO_SELECT = "go_select";

	protected const string TXT_NAME = "txt_name";

	protected const string GO_MASK = "go_mask";

	protected const string GO_DAYS = "go_days";

	protected LPhotoImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTimes;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_goSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_goMask;

	protected GameObjectBinderWrapBool m_goDays;

	protected const string STYLE_STATE = "styleState";

	protected const string ANIM = "anim";

	protected LUIStateController m_styleState;

	protected Animation m_anim;

	private const string HIDE_ANIM = "anim_scenario_travel_cell_event_out";

	private int curEventID;

	private bool isEventActive;

	public int CurEventID => curEventID;

	public override void BindComponent()
	{
		base.BindComponent();
		m_styleState = bind.GetComponent<LUIStateController>("styleState");
		m_anim = bind.GetComponent<Animation>("anim");
		m_imgIcon = new LPhotoImageBinderWrap<string>("img_icon", bind);
		m_txtTimes = new LTextMeshProUGUIBinderWrap<string>("txt_times", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_goMask = new GameObjectBinderWrapBool("go_mask", bind);
		m_goDays = new GameObjectBinderWrapBool("go_days", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
	}

	public void PlayShowAnim()
	{
		m_anim.Play(GetShowAnimName());
	}

	public float PlayHideAnim()
	{
		SetEventActive(active: false);
		m_anim.Play("anim_scenario_travel_cell_event_out");
		AnimationState animationState = m_anim.get_Item("anim_scenario_travel_cell_event_out");
		if (!(animationState != null))
		{
			return 0f;
		}
		return animationState.length;
	}

	private string GetShowAnimName()
	{
		if (!TDGameEventsCulEventWantedTable.IsWantedEvent(curEventID))
		{
			return "anim_scenario_travel_cell_event_in";
		}
		return "anim_scenario_travel_cell_event_bounty_in";
	}

	public void SetEvent(int eventID, int duration)
	{
		curEventID = eventID;
		TDGameEventsCulEvent data = TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetData(eventID);
		SetEventActive(data != null);
		if (data == null)
		{
			return;
		}
		m_txtName.Value = data.iconName.value;
		m_goMask.Value = data.heroId > 0;
		LPhotoImage lPhotoImage = m_imgIcon.bindData.obj as LPhotoImage;
		if (data.heroId > 0)
		{
			lPhotoImage.maskable = true;
			if (AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(data.heroId, out var value))
			{
				AzurWorld.scenarioManager.SetAssistIcon(lPhotoImage, value);
			}
			else
			{
				AzurWorld.scenarioManager.SetAssistIcon(lPhotoImage, data.heroId);
			}
		}
		else if (data.icon.Length != 0)
		{
			lPhotoImage.maskable = false;
			m_imgIcon.Value = data.icon[0];
		}
		m_goDays.Value = duration > 0 && duration < 100;
		m_txtTimes.Value = duration.ToString();
		m_styleState.ChangeStatus(data.icontype);
	}

	public void ClearEvent()
	{
		SetEventActive(active: false);
	}

	private void SetEventActive(bool active)
	{
		isEventActive = active;
		if (m_onClick.bindData.obj is LButton lButton)
		{
			lButton.SetShouldBeManaged(active);
			if (!active)
			{
				lButton.SetNavigation(enabled: false);
			}
		}
	}

	public void SetSelection(bool selection)
	{
		m_goSelect.Value = selection;
	}

	private void OnClick()
	{
		if (isEventActive && curEventID != 0)
		{
			Emit(EModuleScenarioEvent.OnTravelEventSelectClick, curEventID);
		}
	}
}
