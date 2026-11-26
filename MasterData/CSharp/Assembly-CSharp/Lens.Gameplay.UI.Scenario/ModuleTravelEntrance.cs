using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleTravelEntrance : UIModule
{
	protected const string TXT_DESC = "txt_desc";

	protected const string ON_CLICK_ENTER = "onClick_enter";

	protected const string ON_CLICK_LEAVE = "onClick_leave";

	protected const string TXT_ENERGY = "txt_energy";

	protected const string IMG_EVENT = "img_event";

	protected const string GO_EVENT = "go_event";

	protected const string COLOR_IMG_ENERGY = "color_img_energy";

	protected const string COLOR_TXT_ENERGY = "color_txt_energy";

	protected const string TXT_ENTER = "txt_enter";

	protected const string TXT_LEAVE = "txt_leave";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LButtonBinderWrap<UnityAction> m_onClickEnter;

	protected LButtonBinderWrap<UnityAction> m_onClickLeave;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEnergy;

	protected LImageBinderWrap<string> m_imgEvent;

	protected GameObjectBinderWrapBool m_goEvent;

	protected LImageBinderWrapColor m_colorImgEnergy;

	protected LTextMeshProUGUIBinderWrapColor m_colorTxtEnergy;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEnter;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLeave;

	private int curEventID;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_onClickEnter = new LButtonBinderWrap<UnityAction>("onClick_enter", bind);
		m_onClickLeave = new LButtonBinderWrap<UnityAction>("onClick_leave", bind);
		m_txtEnergy = new LTextMeshProUGUIBinderWrap<string>("txt_energy", bind);
		m_imgEvent = new LImageBinderWrap<string>("img_event", bind);
		m_goEvent = new GameObjectBinderWrapBool("go_event", bind);
		m_colorImgEnergy = new LImageBinderWrapColor("color_img_energy", bind);
		m_colorTxtEnergy = new LTextMeshProUGUIBinderWrapColor("color_txt_energy", bind);
		m_txtEnter = new LTextMeshProUGUIBinderWrap<string>("txt_enter", bind);
		m_txtLeave = new LTextMeshProUGUIBinderWrap<string>("txt_leave", bind);
	}

	public override void Created()
	{
		m_onClickEnter.Add = OnClickEnter;
		m_onClickLeave.Add = OnClickLeave;
		m_txtEnter.Value = TDWordsTable.Get("ui_cul_event_goto");
		m_txtLeave.Value = TDWordsTable.Get("ui_cul_event_out");
	}

	private void OnClickEnter()
	{
		if (AzurWorld.scenarioManager.RuntimeData.TravalCount == 0)
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.Get("gameevents_cul_event_counts_tips");
			pageCommonTipParams.confirmCallback = OnConfirmExit;
			pageCommonTipParams.cancelCallback = OnClickLeave;
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			Emit(EModuleScenarioEvent.OnTravelEventEnterClick);
		}
	}

	private void OnClickLeave()
	{
		Emit(EModuleScenarioEvent.OnTravelEventLeavelClick);
		if (!(GetParentPageName() != "PageScenarioTravel_Qiandai"))
		{
			UIPageAreaStateMachine instance = UIPageAreaStateMachine.instance;
			PageAreaState pageAreaState = instance.GetPageAreaState("PageScenarioTravel_Qiandai", "Default");
			if (pageAreaState != null && instance.Contains(pageAreaState))
			{
				instance.PopUntil(pageAreaState);
			}
		}
	}

	private void OnConfirmExit()
	{
		if (GetParentPageName() == "PageScenarioTravel_Qiandai")
		{
			UIPageAreaStateMachine.instance.PopAllPageAreas("PageScenarioTravel_Qiandai");
		}
		AzurWorld.scenarioManager.StateMachine.ChangeState(EStateType.StateMain);
	}

	public void SetEvent(int eventID)
	{
		TDGameEventsCulEvent data = TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetData(eventID);
		if (data != null)
		{
			curEventID = eventID;
			m_txtDesc.Value = data.eventDesc.value;
			m_txtEnergy.Value = $"{AzurWorld.scenarioManager.RuntimeData.TravalCount}/{AzurWorld.scenarioManager.RuntimeData.ExpeditionMax}";
			if (AzurWorld.scenarioManager.RuntimeData.TravalCount > 0)
			{
				m_colorTxtEnergy.Value = Color.white;
			}
			else if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001)
			{
				m_colorTxtEnergy.Value = new Color(252f / 255f, 163f / 255f, 182f / 255f, 1f);
			}
			else
			{
				m_colorTxtEnergy.Value = new Color(1f, 137f / 255f, 147f / 255f);
			}
			if (data.pic != null && data.pic.Length != 0)
			{
				m_goEvent.Value = true;
				m_imgEvent.Value = data.pic[0];
			}
			else
			{
				m_goEvent.Value = false;
			}
		}
		else
		{
			MJLog.LogError("eventID Not Found: {0}", eventID);
		}
	}
}
