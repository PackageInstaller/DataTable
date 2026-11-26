using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleRaisingScenarioTrialInfo : UIModule
{
	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_RECOM_LEVEL = "txt_recomLevel";

	protected const string BTN_DIFF_TIP = "btn_diffTip";

	protected const string BTN_SWEEP = "btn_sweep";

	protected const string BTN_ENTER = "btn_enter";

	protected const string GO_SWEEP_BTN = "go_sweepBtn";

	protected const string IMG_NAME_BG = "img_nameBg";

	protected const string GO_VX = "go_vx";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRecomLevel;

	protected LButtonBinderWrap<UnityAction> m_btnDiffTip;

	protected LButtonBinderWrap<UnityAction> m_btnSweep;

	protected LButtonBinderWrap<UnityAction> m_btnEnter;

	protected GameObjectBinderWrapBool m_goSweepBtn;

	protected LImageBinderWrap<string> m_imgNameBg;

	protected GameObjectBinderWrapBool m_goVx;

	protected const string ANIM_SWEEP = "anim_sweep";

	protected const string STATE_CTRL = "stateCtrl";

	protected Animator m_animSweep;

	protected LUIStateController m_stateCtrl;

	private int _trialId;

	private int _levelGap;

	private int _rank;

	private bool _canSweep;

	private int animTriggerIn = Animator.StringToHash("playIn");

	private int animTriggerLoop = Animator.StringToHash("playLoop");

	public override void BindComponent()
	{
		base.BindComponent();
		m_animSweep = bind.GetComponent<Animator>("anim_sweep");
		m_stateCtrl = bind.GetComponent<LUIStateController>("stateCtrl");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtRecomLevel = new LTextMeshProUGUIBinderWrap<string>("txt_recomLevel", bind);
		m_btnDiffTip = new LButtonBinderWrap<UnityAction>("btn_diffTip", bind);
		m_btnSweep = new LButtonBinderWrap<UnityAction>("btn_sweep", bind);
		m_btnEnter = new LButtonBinderWrap<UnityAction>("btn_enter", bind);
		m_goSweepBtn = new GameObjectBinderWrapBool("go_sweepBtn", bind);
		m_imgNameBg = new LImageBinderWrap<string>("img_nameBg", bind);
		m_goVx = new GameObjectBinderWrapBool("go_vx", bind);
	}

	public override void Created()
	{
		m_btnDiffTip.Add = Btn_DiffTip;
		m_btnSweep.Add = Btn_Sweep;
		m_btnEnter.Add = Btn_Enter;
		RefreshData();
		RefreshView();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVStateChanged, OnStateChange);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVTrialSweepTipClosed, OnSweepTipClosed);
	}

	public override void OnShow()
	{
		base.OnShow();
		m_goVx.Value = false;
		m_animSweep?.SetTrigger(animTriggerLoop);
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVStateChanged, OnStateChange);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVTrialSweepTipClosed, OnSweepTipClosed);
	}

	private void OnStateChange(EScenarioEvent id, VarList args)
	{
		RefreshData();
		RefreshView();
	}

	private void OnDataChange(EScenarioEvent id, VarList args)
	{
		RefreshData();
		RefreshView();
	}

	private void OnSweepTipClosed(EScenarioEvent id, VarList args)
	{
		if (_canSweep)
		{
			m_animSweep?.SetTrigger(animTriggerIn);
		}
	}

	public void RefreshData()
	{
		if (AzurWorld.scenarioManager.StateMachine.curStateType == EStateType.StateRaisingMainTrial)
		{
			_trialId = AzurWorld.scenarioManager.RuntimeData.GetCurTrialID();
			_rank = AzurWorld.scenarioManager.RuntimeData.GetSubRank();
			_canSweep = AzurWorld.scenarioManager.RuntimeData.CanGoSweep;
		}
	}

	private void RefreshView()
	{
		if (AzurWorld.scenarioManager.StateMachine.curStateType != EStateType.StateRaisingMainTrial)
		{
			return;
		}
		TDGameEventsCulTrial data = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetData(_trialId);
		if (data == null)
		{
			MJLog.LogError("未获取到试炼配置，ID:{0}", _trialId);
			return;
		}
		m_txtTitle.Value = data.trialName.value;
		m_goSweepBtn.Value = _canSweep;
		_levelGap = _rank - data.rankLevel;
		m_imgNameBg.Value = (AzurWorld.scenarioManager.RuntimeData.IsLastTrialDay ? "UI/Atlas/Scenario/tex_cul101010_trial02_bg_05.png" : "UI/Atlas/Scenario/tex_cul101010_trial02_bg_09.png");
		bool flag = AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001;
		string key = (flag ? "ui_cul_101010_rank_desc_0" : "ui_cul104001_recommend_level");
		string arg = "#FFFFFF";
		if (_levelGap > 0)
		{
			arg = (flag ? "#82ff9a" : "#b7eb8c");
		}
		else if (_levelGap < 0)
		{
			arg = (flag ? "#ff6970" : "#ff9287");
		}
		m_txtRecomLevel.Value = TDWordsTable.Get(key, arg, data.rankLevel);
		int index = (AzurWorld.scenarioManager.RuntimeData.IsLastTrialDay ? 1 : 0);
		m_stateCtrl?.ChangeStatus(index);
	}

	private void Btn_DiffTip()
	{
		AzurWorld.scenarioManager.RuntimeData.GetCurTrialID();
		AzurWorld.scenarioManager.RuntimeData.GetSubAttrValue();
		int targetRank = _rank + 1;
		AzurWorld.scenarioManager.RuntimeData.GetSubAttrValueWithTargetRank(targetRank);
		TDGameEventsCulTrial data = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetData(_trialId);
		string empty = string.Empty;
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001)
		{
			if (AzurWorld.scenarioManager.RuntimeData.CanGoSweep)
			{
				empty = TDWordsTable.Get("ui_cul_101010_rank_desc_4", _rank, data.rankLevel);
			}
			else if (_rank > data.rankLevel)
			{
				empty = TDWordsTable.Get("ui_cul_101010_rank_desc_3", _rank, data.rankLevel);
			}
			else
			{
				empty = ((_rank != data.rankLevel) ? TDWordsTable.Get("ui_cul_101010_rank_desc_1", _rank, data.rankLevel) : TDWordsTable.Get("ui_cul_101010_rank_desc_2", _rank, data.rankLevel));
			}
		}
		else if (AzurWorld.scenarioManager.RuntimeData.CanGoSweep)
		{
			empty = TDWordsTable.Get("Cul104001_pageScenarioTravel_cul104001_1076", _rank, data.rankLevel);
		}
		else if (_rank > data.rankLevel)
		{
			empty = TDWordsTable.Get("Cul104001_pageScenarioTravel_cul104001_1075", _rank, data.rankLevel);
		}
		else
		{
			empty = ((_rank != data.rankLevel) ? TDWordsTable.Get("Cul104001_pageScenarioTravel_cul104001_1073", _rank, data.rankLevel) : TDWordsTable.Get("Cul104001_pageScenarioTravel_cul104001_1074", _rank, data.rankLevel));
		}
		bool flag = AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001;
		UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
		uITipBubbleParams.prefabPath = "UI/Pages/Scenario/Tips/cellRaisingTipTextShow.prefab";
		uITipBubbleParams.moduleType = typeof(CellRaisingTipText);
		uITipBubbleParams.trans = bind.Get<LButton>("btn_diffTip").transform;
		uITipBubbleParams.pointTo = ((!flag) ? 1 : 3);
		uITipBubbleParams.bCanTouch = false;
		uITipBubbleParams.alpha = 1f;
		uITipBubbleParams.borderDistance = new Vector2(20f, 20f);
		uITipBubbleParams.bubbleOffset = (flag ? new Vector2(0f, 10f) : new Vector2(0f, -5f));
		uITipBubbleParams.transSize = (flag ? new Vector2(0f, -60f) : Vector2.zero);
		uITipBubbleParams.posOffset = (flag ? new Vector3(0f, -80f) : ((Vector3)Vector2.zero));
		uITipBubbleParams.bHideArrow = false;
		CellRaisingTipTextParams cellRaisingTipTextParams = ClassManager.Get<CellRaisingTipTextParams>();
		cellRaisingTipTextParams.txtDesc = empty;
		uITipBubbleParams.moduleOptions = cellRaisingTipTextParams;
		UIManager.Open<PageTipBubbleNew>(uITipBubbleParams);
	}

	private void Btn_Sweep()
	{
		AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.VCTrialSweep);
	}

	private void Btn_Enter()
	{
		AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.VCTrialOpen);
	}
}
