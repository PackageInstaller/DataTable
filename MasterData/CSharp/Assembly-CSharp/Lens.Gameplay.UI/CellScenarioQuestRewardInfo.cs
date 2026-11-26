using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellScenarioQuestRewardInfo : UIModule
{
	protected const string IMG_BG = "img_Bg";

	protected const string IMG_BG_PROGRESS = "img_BgProgress";

	protected const string IMG_BG_PROGRESS_FILL = "img_BgProgressFill";

	protected const string TXT_NUM = "txt_Num";

	protected const string BTN_GET_REWARD = "btn_GetReward";

	protected const string GO_GET_REWARD_BTN = "go_GetRewardBtn";

	protected const string GO_REWARD_STATE = "go_RewardState";

	protected const string TXT_REWARD_STATE = "txt_RewardState";

	protected const string GRID_REWARDS_DETAIL = "grid_RewardsDetail";

	protected const string GO_CPT_MASK = "go_cptMask";

	protected const string IMG_REWARD_STATE = "img_RewardState";

	protected const string IMG_GET_REWARD = "img_GetReward";

	protected const string GO_CAN_GET = "go_canGet";

	protected const string STATUS_IMG_TILTE = "status_imgTilte";

	protected const string STATUS_IMG_LINE = "status_imgLine";

	protected const string STATUS_REAWRD_DESC = "status_reawrdDesc";

	protected const string STATUS_TXT_NUM = "status_txtNum";

	protected const string STATUS_TXT_GET_REWARD = "status_txtGetReward";

	protected const string STATUS_TXT_REWARD_STATE = "status_txtRewardState";

	protected const string STATUS_IMG_MASK = "status_imgMask";

	protected const string STATUS_TITLE_DECO = "status_titleDeco";

	protected const string TXT_REWARD_DESC = "txt_RewardDesc";

	protected const string IMG_SEL = "img_Sel";

	protected const string IMG_REWARD_STATE_DECO = "img_RewardStateDeco";

	protected const string IMG_GET_REWARD_DECO = "img_GetRewardDeco";

	protected const string STATUS_LINE_COLOR = "status_lineColor";

	protected const string IMG_COLOR_REWARD_STATE = "img_colorRewardState";

	protected const string BTN_GAMEPAD_CLICK = "btn_gamepad_click";

	protected LImageBinderWrap<string> m_imgBg;

	protected LImageBinderWrap<string> m_imgBgProgress;

	protected LImageBinderWrapFloat m_imgBgProgressFill;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LButtonBinderWrap<UnityAction> m_btnGetReward;

	protected GameObjectBinderWrapBool m_goGetRewardBtn;

	protected GameObjectBinderWrapBool m_goRewardState;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardState;

	protected LGridViewBinderModuleWrap<CellBasicItem> m_gridRewardsDetail;

	protected GameObjectBinderWrapBool m_goCptMask;

	protected LImageBinderWrap<string> m_imgRewardState;

	protected LImageBinderWrap<string> m_imgGetReward;

	protected GameObjectBinderWrapBool m_goCanGet;

	protected LImageBinderWrapColor m_statusImgTilte;

	protected LImageBinderWrapColor m_statusImgLine;

	protected LTextMeshProUGUIBinderWrapColor m_statusReawrdDesc;

	protected LTextMeshProUGUIBinderWrapColor m_statusTxtNum;

	protected GameObjectBinderWrapBool m_statusTxtGetReward;

	protected LTextMeshProUGUIBinderWrapColor m_statusTxtRewardState;

	protected LImageBinderWrapColor m_statusImgMask;

	protected LImageBinderWrapColor m_statusTitleDeco;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardDesc;

	protected LImageBinderWrap<string> m_imgSel;

	protected LImageBinderWrap<string> m_imgRewardStateDeco;

	protected LImageBinderWrap<string> m_imgGetRewardDeco;

	protected LImageBinderWrapColor m_statusLineColor;

	protected LImageBinderWrapColor m_imgColorRewardState;

	protected LButtonBinderWrap<UnityAction> m_btnGamepadClick;

	protected const string BTN_GAMEPAD = "btn_gamepad";

	protected const string ANIM_MASK = "anim_mask";

	protected const string ANIMATION_ROOT = "animation_root";

	protected const string TXT_GET_REWARD_COLOR = "txt_GetRewardColor";

	protected const string GO_REWARD_CANVAS_GROUP = "go_RewardCanvasGroup";

	protected const string STATUS_CTRL = "statusCtrl";

	protected LButton m_btnGamepad;

	protected Animation m_animMask;

	protected Animation m_animationRoot;

	protected LTextMeshProUGUI m_txtGetRewardColor;

	protected CanvasGroup m_goRewardCanvasGroup;

	protected LStatusCtrl m_statusCtrl;

	private const string GET_REWARD_TEXT_KEY = "puzzle_interact_2";

	private const string GO_SUBMIT_ICON_ROOT = "go_submit_icon_root";

	private const string QIANDAI_PAGE_NAME = "pageScenarioQuestReward_Qiandai";

	private PageScenarioQuestReward.RewardInfo m_rewardInfo;

	private Color m_defaultGetRewardColor;

	private int _timerId = -1;

	private CellBasicItem firstReward;

	private bool IsQiandaiPage => GetParentPageName() == "pageScenarioQuestReward_Qiandai";

	public override void BindComponent()
	{
		base.BindComponent();
		BindCommonComponents();
		if (IsQiandaiPage)
		{
			BindQiandaiComponents();
		}
	}

	private void BindCommonComponents()
	{
		m_btnGamepad = bind.GetComponent<LButton>("btn_gamepad");
		m_animMask = bind.GetComponent<Animation>("anim_mask");
		m_animationRoot = bind.GetComponent<Animation>("animation_root");
		m_txtGetRewardColor = bind.GetComponent<LTextMeshProUGUI>("txt_GetRewardColor");
		m_goRewardCanvasGroup = bind.GetComponent<CanvasGroup>("go_RewardCanvasGroup");
		m_statusCtrl = bind.GetComponent<LStatusCtrl>("statusCtrl");
		m_imgBg = new LImageBinderWrap<string>("img_Bg", bind);
		m_imgBgProgress = new LImageBinderWrap<string>("img_BgProgress", bind);
		m_imgBgProgressFill = new LImageBinderWrapFloat("img_BgProgressFill", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_Num", bind);
		m_btnGetReward = new LButtonBinderWrap<UnityAction>("btn_GetReward", bind);
		m_goGetRewardBtn = new GameObjectBinderWrapBool("go_GetRewardBtn", bind);
		m_goRewardState = new GameObjectBinderWrapBool("go_RewardState", bind);
		m_txtRewardState = new LTextMeshProUGUIBinderWrap<string>("txt_RewardState", bind);
		m_gridRewardsDetail = new LGridViewBinderModuleWrap<CellBasicItem>("grid_RewardsDetail", bind, this);
		m_goCptMask = new GameObjectBinderWrapBool("go_cptMask", bind);
		m_imgRewardState = new LImageBinderWrap<string>("img_RewardState", bind);
		m_imgGetReward = new LImageBinderWrap<string>("img_GetReward", bind);
		m_goCanGet = new GameObjectBinderWrapBool("go_canGet", bind);
		m_statusImgTilte = new LImageBinderWrapColor("status_imgTilte", bind);
		m_statusImgLine = new LImageBinderWrapColor("status_imgLine", bind);
		m_statusReawrdDesc = new LTextMeshProUGUIBinderWrapColor("status_reawrdDesc", bind);
		m_statusTxtNum = new LTextMeshProUGUIBinderWrapColor("status_txtNum", bind);
		m_statusTxtGetReward = new GameObjectBinderWrapBool("status_txtGetReward", bind);
		m_statusTxtRewardState = new LTextMeshProUGUIBinderWrapColor("status_txtRewardState", bind);
		m_statusImgMask = new LImageBinderWrapColor("status_imgMask", bind);
		m_statusTitleDeco = new LImageBinderWrapColor("status_titleDeco", bind);
		m_txtRewardDesc = new LTextMeshProUGUIBinderWrap<string>("txt_RewardDesc", bind);
		m_imgSel = new LImageBinderWrap<string>("img_Sel", bind);
		m_btnGamepadClick = new LButtonBinderWrap<UnityAction>("btn_gamepad_click", bind);
	}

	private void BindQiandaiComponents()
	{
		m_imgRewardStateDeco = new LImageBinderWrap<string>("img_RewardStateDeco", bind);
		m_imgGetRewardDeco = new LImageBinderWrap<string>("img_GetRewardDeco", bind);
		m_statusLineColor = new LImageBinderWrapColor("status_lineColor", bind);
		m_imgColorRewardState = new LImageBinderWrapColor("img_colorRewardState", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_gridRewardsDetail.Dispose();
	}

	public override void Created()
	{
		m_btnGetReward.Add = OnBtnGetReward;
		m_gridRewardsDetail.SetOnAddAction(OnRewardsDetail);
		m_statusCtrl.Bind(bind);
		m_defaultGetRewardColor = m_txtGetRewardColor.color;
		m_btnGamepadClick.Add = OnClickGamepad;
		m_btnGamepad?.onSelected.AddListener(OnSelectGamepad);
		m_btnGamepad?.onDeselected.AddListener(OnDeselectGamepad);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnGamepad?.onSelected.RemoveListener(OnSelectGamepad);
		m_btnGamepad?.onDeselected.RemoveListener(OnDeselectGamepad);
		TimerMgr.instance.Stop(_timerId);
		_timerId = -1;
	}

	private void OnBtnGetReward()
	{
		if (m_rewardInfo != null && m_rewardInfo.state == ActivityRewardState.ArsFinish)
		{
			CellScenarioQuestRewardEventArgs e = ClassManager.Get<CellScenarioQuestRewardEventArgs>();
			e.id = m_rewardInfo.id;
			Emit(EScenarioQuestPageEvent.OnCellClick, (BaseModuleEventArgs)e);
			m_animationRoot.Play(GetFinishAnimName());
		}
	}

	private string GetFinishAnimName()
	{
		bool flag = m_rewardInfo.groupId == AzurWorld.scenarioManager.GlobalData.EventsRewardGroup;
		if (IsQiandaiPage)
		{
			if (!flag)
			{
				return "anim_ScenarioQuestcul104001_cell_finish_red";
			}
			return "anim_ScenarioQuestcul104001_cell_finish_blue";
		}
		if (!flag)
		{
			return "anim_ScenarioQuest_cell_finish_red";
		}
		return "anim_ScenarioQuest_cell_finish_blue";
	}

	public void OnDataRefresh()
	{
		m_goCptMask.Value = m_rewardInfo.state == ActivityRewardState.ArsRewarded;
		m_goRewardState.Value = m_rewardInfo.state != ActivityRewardState.ArsFinish;
		m_txtRewardState.Value = GetRewardState(m_rewardInfo.state);
		m_goCanGet.Value = m_rewardInfo.state == ActivityRewardState.ArsFinish;
		m_goRewardCanvasGroup.alpha = ((m_rewardInfo.state == ActivityRewardState.ArsRewarded) ? 0.6f : 1f);
		bind.SetBool("go_submit_icon_root", m_rewardInfo.state == ActivityRewardState.ArsFinish);
		RefreshPlayMaskAnim();
		ResetAnim();
	}

	private void OnRewardsDetail(GameObject go, int index, bool isAnim, CellBasicItem cell)
	{
		if (m_rewardInfo != null && index >= 0 && index < m_rewardInfo.rewards.Count)
		{
			RewardData rewardData = m_rewardInfo.rewards.get_Item(index);
			CellBasicItemParams data = new CellBasicItemParams
			{
				itemId = rewardData.itemId,
				itemType = rewardData.itemType,
				itemNum = rewardData.itemNum,
				hasGet = (m_rewardInfo.state == ActivityRewardState.ArsRewarded)
			};
			cell.SetDataContent(data, index);
			if (index == m_rewardInfo.rewards.Count - 1)
			{
				firstReward = cell;
				SyncFirstRewardBindingWithSelection();
			}
		}
	}

	private void RefreshLastRewardCell()
	{
		firstReward = null;
		if (m_rewardInfo != null && m_rewardInfo.rewards.Count > 0)
		{
			int index = m_rewardInfo.rewards.Count - 1;
			if (m_gridRewardsDetail.ModuleTable != null && m_gridRewardsDetail.ModuleTable.TryGetCell(index, out var cell))
			{
				firstReward = cell;
			}
		}
	}

	public void SetData(PageScenarioQuestReward.RewardInfo rewardInfo)
	{
		if (rewardInfo != null)
		{
			m_animationRoot.Stop();
			m_rewardInfo = rewardInfo;
			m_gridRewardsDetail.Count = m_rewardInfo.rewards.Count;
			TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(m_rewardInfo.id);
			m_txtRewardDesc.Value = ((data != null) ? data.description.value : string.Empty);
			m_txtGetRewardColor.text = TDWordsTable.Get("puzzle_interact_2");
			m_txtGetRewardColor.color = m_defaultGetRewardColor;
			RefreshVisualBeforeState();
			OnDataRefresh();
			RefreshVisualAfterState();
			SetProgress();
			int index = ((rewardInfo.groupId != AzurWorld.scenarioManager.GlobalData.EventsRewardGroup) ? 1 : 0);
			m_statusCtrl.ChangeStatus(index);
			m_goGetRewardBtn.Value = m_rewardInfo.state == ActivityRewardState.ArsFinish;
			RefreshLastRewardCell();
			SyncGamepadBindingsWithSelection();
		}
	}

	private void RefreshPlayMaskAnim()
	{
		if (m_rewardInfo.state == ActivityRewardState.ArsFinish)
		{
			m_animMask.Play();
		}
		else
		{
			m_animMask.Stop();
		}
	}

	private void SetProgress()
	{
		m_imgBgProgressFill.Value = 0f;
		TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(m_rewardInfo.id);
		if (data != null)
		{
			int conditionId = AzurWorld.scenarioManager.DataHelper.GetConditionId(data.finishCondition);
			int num = 0;
			int num2 = 0;
			if (conditionId != 80008)
			{
				(num, num2) = AzurWorld.scenarioManager.DataHelper.GetRewardProgressByConditionId(data.finishCondition);
			}
			else
			{
				num = ((m_rewardInfo.state != ActivityRewardState.ArsNone) ? 1 : 0);
				num2 = 1;
			}
			m_txtNum.Value = StringTool.Format("{0}/{1}", num, num2);
			m_imgBgProgressFill.Value = (float)num / (float)num2;
		}
	}

	private string GetRewardState(ActivityRewardState state)
	{
		return state switch
		{
			ActivityRewardState.ArsRewarded => TDWordsTable.Get("ui_novicetask_alreadyreceived"), 
			ActivityRewardState.ArsNone => TDWordsTable.Get("ui_novice_task_inprogress"), 
			_ => string.Empty, 
		};
	}

	private void RefreshVisualBeforeState()
	{
		bool flag = m_rewardInfo.groupId == AzurWorld.scenarioManager.GlobalData.EventsRewardGroup;
		bool isMobilePlatformForUI = AppConfigManager.IsMobilePlatformForUI;
		if (IsQiandaiPage)
		{
			m_txtGetRewardColor.color = Color.white;
			ColorUtility.TryParseHtmlString("#627783", out var color);
			ColorUtility.TryParseHtmlString("#b9777b", out var color2);
			RefreshGetRewardTextEffect(flag ? color : color2);
			if (flag)
			{
				m_imgGetRewardDeco.Value = "UI/Atlas/Scenario_Cul104001/tex_cul104001_dec_blue_05.PNG";
				m_imgRewardStateDeco.Value = "UI/Atlas/Scenario_Cul104001/tex_cul104001_dec_blue_05.PNG";
				m_imgBg.Value = (isMobilePlatformForUI ? "UI/Texture/scenario_Cul104001/QuestReward_cul104001/tex_cul104001_task_bg_06.PNG" : "UI/Texture/scenario_Cul104001/QuestReward_cul104001/tex_cul104001_task_bg_08.PNG");
				m_imgSel.Value = "UI/Atlas/Scenario_Cul104001/tex_cul104001_task_frame_s.png";
				m_imgBgProgress.Value = (isMobilePlatformForUI ? "UI/Texture/scenario_Cul104001/QuestReward_cul104001/tex_cul104001_task_bg_03.PNG" : "UI/Texture/scenario_Cul104001/QuestReward_cul104001/tex_cul104001_task_bg_07.PNG");
			}
			else
			{
				m_imgGetRewardDeco.Value = "UI/Atlas/Scenario_Cul104001/tex_cul104001_dec_red_06.PNG";
				m_imgRewardStateDeco.Value = "UI/Atlas/Scenario_Cul104001/tex_cul104001_dec_red_06.PNG";
				m_imgBg.Value = (isMobilePlatformForUI ? "UI/Texture/Scenario_Cul104001/QuestReward_cul104001/tex_cul104001_task_bg_04.PNG" : "UI/Texture/Scenario_Cul104001/QuestReward_cul104001/tex_cul104001_task_bg_09.PNG");
				m_imgSel.Value = "UI/Atlas/Scenario_Cul104001/tex_cul104004_task_frame02_s.png";
				m_imgBgProgress.Value = (isMobilePlatformForUI ? "UI/Texture/scenario_Cul104001/QuestReward_cul104001/tex_cul104001_task_bg_05.PNG" : "UI/Texture/scenario_Cul104001/QuestReward_cul104001/tex_cul104001_task_bg_10.PNG");
			}
		}
		else
		{
			ColorUtility.TryParseHtmlString("#5e6fa6", out var color3);
			ColorUtility.TryParseHtmlString("#c25b75", out var color4);
			color3.a = 0.6f;
			RefreshGetRewardTextEffect(flag ? color3 : color4);
			if (flag)
			{
				m_imgBg.Value = (isMobilePlatformForUI ? "UI/Texture/Scenario/QuestReward/tex_cul101010_task_bg_03_s.PNG" : "UI/Texture/Scenario/QuestReward/tex_cul101010_task_bg_03.PNG");
				m_imgSel.Value = "UI/Atlas/Scenario/tex_cul101010_task_frame02_s.png";
				m_imgBgProgress.Value = (isMobilePlatformForUI ? "UI/Texture/Scenario/QuestReward/tex_cul101010_task_bg_04_s.PNG" : "UI/Texture/Scenario/QuestReward/tex_cul101010_task_bg_04.PNG");
			}
			else
			{
				m_imgBg.Value = (isMobilePlatformForUI ? "UI/Texture/Scenario/QuestReward/tex_cul101010_task_bg_01_s.PNG" : "UI/Texture/Scenario/QuestReward/tex_cul101010_task_bg_01.PNG");
				m_imgSel.Value = "UI/Atlas/Scenario/tex_cul101010_task_frame_s.png";
				m_imgBgProgress.Value = (isMobilePlatformForUI ? "UI/Texture/Scenario/QuestReward/tex_cul101010_task_bg_02_s.PNG" : "UI/Texture/Scenario/QuestReward/tex_cul101010_task_bg_02.PNG");
			}
		}
	}

	private void RefreshVisualAfterState()
	{
		bool flag = m_rewardInfo.groupId == AzurWorld.scenarioManager.GlobalData.EventsRewardGroup;
		string value;
		if (IsQiandaiPage)
		{
			value = (flag ? "UI/Atlas/Scenario_Cul104001/tex_cul104001_task_dec_flower_02.PNG" : "UI/Atlas/Scenario_Cul104001/tex_cul104001_task_dec_flower_01.PNG");
		}
		else
		{
			value = (flag ? "UI/Atlas/Scenario/tex_cul101010_task_dec_flower_02.PNG" : "UI/Atlas/Scenario/tex_cul101010_task_dec_flower_03.PNG");
		}
		m_imgGetReward.Value = value;
		m_imgRewardState.Value = value;
	}

	private void RefreshGetRewardTextEffect(Color getRewardEffectColor)
	{
		if (m_txtGetRewardColor.style != null && m_txtGetRewardColor.style.useUnderlay)
		{
			m_txtGetRewardColor.style.underlayColor = getRewardEffectColor;
			m_txtGetRewardColor.RefreshStyle();
		}
		else
		{
			m_txtGetRewardColor.outlineColor = getRewardEffectColor;
		}
	}

	private void ResetAnim()
	{
		m_animationRoot.Stop();
		string finishAnimName = GetFinishAnimName();
		AnimationState animationState = m_animationRoot.get_Item(finishAnimName);
		if (animationState != null)
		{
			animationState.time = 0f;
			animationState.enabled = true;
			animationState.weight = 1f;
			m_animationRoot.Sample();
			animationState.enabled = false;
		}
	}

	private void OnDeselectGamepad()
	{
		if (!UIPageAreaStateMachine.instance.isPushing)
		{
			SetGamepadBindingsEnabled(enabled: false);
		}
	}

	private void OnSelectGamepad()
	{
		SetGamepadBindingsEnabled(enabled: true);
	}

	private void SyncGamepadBindingsWithSelection()
	{
		if (!(m_btnGamepad == null) && !IsGamepadSelected())
		{
			SetGamepadBindingsEnabled(enabled: false);
		}
	}

	private void SyncFirstRewardBindingWithSelection()
	{
		if (!(m_btnGamepad == null) && !(firstReward?.inputActionBinding == null))
		{
			firstReward.inputActionBinding.enabled = IsGamepadSelected();
		}
	}

	private bool IsGamepadSelected()
	{
		EventSystem current = EventSystem.current;
		if (current != null)
		{
			return current.currentSelectedGameObject == m_btnGamepad.gameObject;
		}
		return false;
	}

	private void SetGamepadBindingsEnabled(bool enabled)
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.enabled = enabled;
		}
		if (navigationBinding != null)
		{
			navigationBinding.enabled = enabled;
		}
		if (firstReward?.inputActionBinding != null)
		{
			firstReward.inputActionBinding.enabled = enabled;
		}
	}

	private void OnClickGamepad()
	{
		if (InputManager.IsEnableGamePad)
		{
			OnBtnGetReward();
		}
	}
}
