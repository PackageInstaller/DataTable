using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleTravelPanel : UIModule, IModuleEventSystem<EModuleScenarioEvent>, IUISystem
{
	protected const string ENTRANCE = "entrance";

	protected const string MODULE_ENTRANCE = "module_entrance";

	protected const string MODULE_CONTENT = "module_content";

	protected const string TXT_NAME = "txt_name";

	protected LToggleBinderWrapBool m_entrance;

	protected UIBindingBinderWrap<ModuleTravelEntrance> m_moduleEntrance;

	protected UIBindingBinderWrap<ModuleTravelContent> m_moduleContent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected const string ANIM = "anim";

	protected Animation m_anim;

	private const string DEFAULT_AREA = "Default";

	private const string OPTION_AREA = "OptionArea";

	private const string INFO_AREA = "InfoArea";

	private int curEventID;

	private string animIn;

	private string animOut;

	private string animfresh;

	public bool IsEntrance => m_entrance.Value;

	public int CurEventID => curEventID;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_entrance = new LToggleBinderWrapBool("entrance", bind);
		m_moduleEntrance = new UIBindingBinderWrap<ModuleTravelEntrance>("module_entrance", bind, this);
		m_moduleContent = new UIBindingBinderWrap<ModuleTravelContent>("module_content", bind, this);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleEntrance.Dispose();
		m_moduleContent.Dispose();
	}

	public override void Created()
	{
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		animIn = ((activityID == 60001) ? "anim_scenario_travel_panel_in" : "anim_scenario_travel_panel_in_cul104001");
		animOut = ((activityID == 60001) ? "anim_scenario_travel_panel_out" : "anim_scenario_travel_panel_out_cul104001");
		animfresh = ((activityID == 60001) ? "anim_scenario_travel_panel_fresh" : "anim_scenario_travel_panel_fresh_cul104001");
	}

	public void OnBackClick()
	{
		if (m_entrance.Value)
		{
			if (curEventID > 0)
			{
				PlayAnimation(animOut);
				AudioManager.Play("Play_SFX_System_UI_Cul_101010_Journey_Adventure_Close");
			}
			curEventID = 0;
		}
		GetParentPage().navigationBinding.ResetCurrentArea();
	}

	public void SetEvent(int eventID)
	{
		if (curEventID != 0)
		{
			if (!m_entrance.Value)
			{
				return;
			}
			StopAnimation(animfresh);
			PlayAnimation(animfresh);
		}
		else
		{
			PlayAnimation(animIn);
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Journey_Adventure_Open");
		}
		curEventID = eventID;
		m_moduleEntrance.Value.SetEvent(eventID);
		m_moduleContent.Value.SetEvent(eventID);
		if (AzurWorld.scenarioManager.RuntimeData.LastEventID != 0 && AzurWorld.scenarioManager.RuntimeData.LastEventID == eventID)
		{
			m_entrance.Value = false;
			m_moduleContent.Value.ResumeFromEventInfo(curEventID, AzurWorld.scenarioManager.RuntimeData.LastEventStep, AzurWorld.scenarioManager.RuntimeData.LastEventOptions);
			Emit(EModuleScenarioEvent.OnTravelEventEnterClick);
			if (GetParentPage().name == "PageScenarioTravel_Qiandai")
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea("PageScenarioTravel_Qiandai", "OptionArea");
				GetParentPage().navigationBinding.ResetCurrentArea();
			}
		}
		else
		{
			m_entrance.Value = true;
			if (GetParentPage().name == "PageScenarioTravel_Qiandai")
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea("PageScenarioTravel_Qiandai", "InfoArea");
			}
		}
		TDGameEventsCulEvent data = TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetData(eventID);
		if (data != null)
		{
			m_txtName.Value = data.eventName.value;
		}
	}

	public void OnModuleEvent(UIEntity sender, EModuleScenarioEvent eve, BaseModuleEventArgs args = null)
	{
		switch (eve)
		{
		case EModuleScenarioEvent.OnTravelEventEnterClick:
		{
			if (!m_entrance.Value)
			{
				break;
			}
			m_moduleContent.Value.CaptureSnapshot();
			int num = -1;
			foreach (KeyValuePair<int, TDGameEventsCulEventstep> item in TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance())
			{
				if (item.Value.systemId != curEventID || item.Value.isFirstStep != 1)
				{
					continue;
				}
				foreach (int item2 in item.Value.option)
				{
					if (item2 != 999)
					{
						num = item2;
						break;
					}
				}
				break;
			}
			if (num >= 0)
			{
				int enteringEventID = curEventID;
				m_entrance.Value = false;
				if (!m_moduleContent.Value.TrySubmitOption(num, showDice: false, () =>
				{
					OnEnterRequestFailed(enteringEventID);
				}))
				{
					OnEnterRequestFailed(enteringEventID);
				}
				else
				{
					Emit(EModuleScenarioEvent.OnTravelEventEnterClick);
				}
			}
			break;
		}
		case EModuleScenarioEvent.OnTravelEventLeavelClick:
			curEventID = 0;
			PlayAnimation(animOut);
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Journey_Adventure_Close");
			Emit(EModuleScenarioEvent.OnTravelEventLeavelClick);
			GetParentPage().navigationBinding.ResetCurrentArea();
			break;
		case EModuleScenarioEvent.OnTravelEventOptionsListRefreshed:
			Emit(EModuleScenarioEvent.OnTravelEventOptionsListRefreshed);
			break;
		case EModuleScenarioEvent.OnTravelEventSelectClick:
		case EModuleScenarioEvent.OnTravelEventOptionSelection:
			break;
		}
	}

	private void OnEnterRequestFailed(int eventID)
	{
		if (curEventID != eventID)
		{
			return;
		}
		m_entrance.Value = true;
		Page parentPage = GetParentPage();
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && !(pageAreaState.pageName != parentPage.name))
		{
			if (parentPage.name == "PageScenarioTravel_Qiandai")
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(parentPage.name, "InfoArea", isReplace: true);
			}
			parentPage.navigationBinding.ResetCurrentArea();
		}
	}

	public void ResetPanel()
	{
		if (curEventID != 0)
		{
			StopAnimation("anim_scenario_travel_panel_in");
			StopAnimation("anim_scenario_travel_panel_fresh");
			PlayAnimation("anim_scenario_travel_panel_out");
		}
		curEventID = 0;
		m_entrance.Value = false;
		m_moduleContent.Value?.ResetContent();
	}
}
