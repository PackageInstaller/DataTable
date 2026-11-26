using System;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageRaisingScenarioDayChange")]
public class PageRaisingScenarioDayChange : Page, IEscSystem, IUISystem
{
	protected const string IMG_DAY = "img_day";

	protected const string TXT_DAY = "txt_day";

	protected const string LIST_POINT = "list_point";

	protected const string BTN_HIT_AREA = "btn_hitArea";

	protected const string TOGGLE_DAYSHOW = "toggle_dayshow";

	protected const string LIST_ATTRIBUTE = "list_attribute";

	protected const string ADAPT_SCALE = "adapt_scale";

	protected LImageBinderWrap<string> m_imgDay;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDay;

	protected LListBinderModuleWrap<CellScenarioDayChangeDay> m_listPoint;

	protected LButtonBinderWrap<UnityAction> m_btnHitArea;

	protected LToggleBinderWrapBool m_toggleDayshow;

	protected LListBinderModuleWrap<CellScenarioAttrDayChange> m_listAttribute;

	protected RectTransformBinderWrapVector3 m_adaptScale;

	protected const string SUPER_WIDTH_CTRL = "super_width_ctrl";

	protected LStatusCtrl m_superWidthCtrl;

	private Action _onCloseAction;

	private TimerComponent m_timerComponent;

	protected virtual string PathImgDay => "UI/Texture/Scenario/RaisingMain/DayChange/tex_cul101010_transition_text_0{0}.png";

	public override void BindComponent()
	{
		base.BindComponent();
		m_superWidthCtrl = bind.GetComponent<LStatusCtrl>("super_width_ctrl");
		m_imgDay = new LImageBinderWrap<string>("img_day", bind);
		m_txtDay = new LTextMeshProUGUIBinderWrap<string>("txt_day", bind);
		m_listPoint = new LListBinderModuleWrap<CellScenarioDayChangeDay>("list_point", bind, this);
		m_btnHitArea = new LButtonBinderWrap<UnityAction>("btn_hitArea", bind);
		m_toggleDayshow = new LToggleBinderWrapBool("toggle_dayshow", bind);
		m_listAttribute = new LListBinderModuleWrap<CellScenarioAttrDayChange>("list_attribute", bind, this);
		m_adaptScale = new RectTransformBinderWrapVector3("adapt_scale", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPoint.Dispose();
		m_listAttribute.Dispose();
	}

	public override void Created()
	{
		m_superWidthCtrl?.Bind(bind);
		m_superWidthCtrl?.ChangeStatus(ResolutionUtility.CheckSuperWidthScreen() ? 1 : 0);
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_adaptScale.Value = Vector3.one;
		}
		m_btnHitArea.Add = BtnHandle_OnHitArea;
		m_listAttribute.SetOnAddAction(OnAddAttribute);
		m_timerComponent = AddComponent<TimerComponent>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		int leftDay = AzurWorld.scenarioManager.RuntimeData.LeftDay;
		m_listPoint.Count = AzurWorld.scenarioManager.RuntimeData.TravalCount;
		m_imgDay.Value = string.Format(PathImgDay, leftDay);
		GetLeftDayDesc(leftDay);
		m_toggleDayshow.Value = true;
	}

	public override void OnClose()
	{
		_onCloseAction?.Invoke();
	}

	protected virtual void BtnHandle_OnHitArea()
	{
		if (m_toggleDayshow.Value)
		{
			m_toggleDayshow.Value = false;
			m_listAttribute.Count = AzurWorld.scenarioManager.RuntimeData.attributeKeys.Length;
			PlayAttributeAnimations();
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_Clear_Switch");
		}
		else
		{
			AzurWorld.scenarioManager.StateMachine.ChangeState(EStateType.StateMain);
		}
	}

	private void PlayAttributeAnimations()
	{
		m_timerComponent.AddTimerOnce("AttributeAnimDelay", (float _) =>
		{
			int num = AzurWorld.scenarioManager.RuntimeData.attributeKeys.Length;
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				int cellIndex = num2;
				float interval = (float)(num - 1 - num2) * 0.033f;
				m_timerComponent.AddTimerOnce($"CellAnim_{cellIndex}", (float num3) =>
				{
					if (m_listAttribute.ModuleTable.TryGetCell(cellIndex, out var cell))
					{
						cell.gameObject.SetActive(value: true);
						cell.PlayAnimation(cellIndex);
					}
				}, interval);
			}
		}, 0.1f);
	}

	private void OnAddAttribute(GameObject go, int index, bool _, CellScenarioAttrDayChange cell)
	{
		int[] attributeKeys = AzurWorld.scenarioManager.RuntimeData.attributeKeys;
		int attrId = attributeKeys[Math.Clamp(index, 0, attributeKeys.Length - 1)];
		cell.Init(attrId);
		cell.gameObject.SetActive(value: false);
	}

	public void OnEsc()
	{
		BtnHandle_OnHitArea();
	}

	protected void GetLeftDayDesc(int dayLeft)
	{
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60002)
		{
			m_txtDay.Value = TDWordsTable.Get("Cul104001_pageScenarioTravel_cul104001_1053", dayLeft);
		}
		else
		{
			m_txtDay.Value = TDWordsTable.Get("ui_cul_101010_foot_tips", dayLeft);
		}
	}
}
