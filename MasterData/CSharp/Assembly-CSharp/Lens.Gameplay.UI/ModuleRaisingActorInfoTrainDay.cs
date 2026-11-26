using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleRaisingActorInfoTrainDay : UIModule, IModuleEventSystem<EModuleScenarioEvent, int>, IUISystem
{
	protected const string IMG_RANK1 = "img_rank1";

	protected const string IMG_RANK2 = "img_rank2";

	protected const string BTN_RANK_TIP = "btn_rankTip";

	protected const string BTN_EMOJ = "btn_Emoj";

	protected const string LIST_ATTR = "list_attr";

	protected const string LIST_STATUS = "list_status";

	protected const string IMG_EMOJ_ICON = "img_EmojIcon";

	protected const string IMG_EMOJ_BG = "img_EmojBg";

	protected const string GO_NO_STATUS = "go_noStatus";

	protected const string BTN_STATUS = "btn_status";

	protected const string GO_IMG_COVER_LEFT_ZERO = "go_imgCoverLeftZero";

	protected const string GO_IMG_COVER_LEFT_ONE = "go_imgCoverLeftOne";

	protected const string GO_IMG_COVER_RIGHT_ZERO = "go_imgCoverRightZero";

	protected const string GO_IMG_COVER_RIGHT_ONE = "go_imgCoverRightOne";

	protected const string GO_RANK1 = "go_rank1";

	protected const string GO_RANK_ZERO = "go_rankZero";

	protected const string TXT_STAMINA = "txt_stamina";

	protected const string STAMINA_FILL_COLOR = "stamina_fill_color";

	protected const string TXT_RANK = "txt_rank";

	protected LImageBinderWrap<string> m_imgRank1;

	protected LImageBinderWrap<string> m_imgRank2;

	protected LButtonBinderWrap<UnityAction> m_btnRankTip;

	protected LButtonBinderWrap<UnityAction> m_btnEmoj;

	protected LListBinderModuleWrap<CellScenarioActorAttrTrainDay> m_listAttr;

	protected LListBinderModuleWrap<CellRaisingActorTalentTrainDay> m_listStatus;

	protected LImageBinderWrap<string> m_imgEmojIcon;

	protected LImageBinderWrap<string> m_imgEmojBg;

	protected GameObjectBinderWrapBool m_goNoStatus;

	protected LButtonBinderWrap<UnityAction> m_btnStatus;

	protected GameObjectBinderWrapBool m_goImgCoverLeftZero;

	protected GameObjectBinderWrapBool m_goImgCoverLeftOne;

	protected GameObjectBinderWrapBool m_goImgCoverRightZero;

	protected GameObjectBinderWrapBool m_goImgCoverRightOne;

	protected GameObjectBinderWrapBool m_goRank1;

	protected GameObjectBinderWrapBool m_goRankZero;

	protected LTextMeshProUGUIBinderWrap<string> m_txtStamina;

	protected LImageBinderWrapColor m_staminaFillColor;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRank;

	protected const string IMG_STAMINA_FILL = "imgStaminaFill";

	protected RectTransform m_imgStaminaFill;

	private int _stamina;

	private int _maxStamina = 1;

	private int _rank;

	private int _curTrialId;

	private List<int> buffTrain = new List<int>();

	private const string RankImgPath_60001 = "Scenario/tex_cul101010_trial02_word_{0:D2}.PNG";

	private const string RankImgPath_60002 = "Scenario_Cul104001/tex_cul104001_trial02_word_{0:D2}.PNG";

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgStaminaFill = bind.GetComponent<RectTransform>("imgStaminaFill");
		m_imgRank1 = new LImageBinderWrap<string>("img_rank1", bind);
		m_imgRank2 = new LImageBinderWrap<string>("img_rank2", bind);
		m_btnRankTip = new LButtonBinderWrap<UnityAction>("btn_rankTip", bind);
		m_btnEmoj = new LButtonBinderWrap<UnityAction>("btn_Emoj", bind);
		m_listAttr = new LListBinderModuleWrap<CellScenarioActorAttrTrainDay>("list_attr", bind, this);
		m_listStatus = new LListBinderModuleWrap<CellRaisingActorTalentTrainDay>("list_status", bind, this);
		m_imgEmojIcon = new LImageBinderWrap<string>("img_EmojIcon", bind);
		m_imgEmojBg = new LImageBinderWrap<string>("img_EmojBg", bind);
		m_goNoStatus = new GameObjectBinderWrapBool("go_noStatus", bind);
		m_btnStatus = new LButtonBinderWrap<UnityAction>("btn_status", bind);
		m_goImgCoverLeftZero = new GameObjectBinderWrapBool("go_imgCoverLeftZero", bind);
		m_goImgCoverLeftOne = new GameObjectBinderWrapBool("go_imgCoverLeftOne", bind);
		m_goImgCoverRightZero = new GameObjectBinderWrapBool("go_imgCoverRightZero", bind);
		m_goImgCoverRightOne = new GameObjectBinderWrapBool("go_imgCoverRightOne", bind);
		m_goRank1 = new GameObjectBinderWrapBool("go_rank1", bind);
		m_goRankZero = new GameObjectBinderWrapBool("go_rankZero", bind);
		m_txtStamina = new LTextMeshProUGUIBinderWrap<string>("txt_stamina", bind);
		m_staminaFillColor = new LImageBinderWrapColor("stamina_fill_color", bind);
		m_txtRank = new LTextMeshProUGUIBinderWrap<string>("txt_rank", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listAttr.Dispose();
		m_listStatus.Dispose();
	}

	public override void Created()
	{
		m_listAttr.SetOnAddAction(ListHandle_Attribute);
		m_listStatus.SetOnAddAction(ListHandle_Status);
		m_btnRankTip.Add = BtnHandle_RankTip;
		m_btnEmoj.Add = BtnHandle_MoodTip;
		m_btnStatus.Add = BtnHandle_Status;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
		InitData();
		InitView();
	}

	public override void OnClose()
	{
		base.OnClose();
		UnregisterEvents();
	}

	private void RegisterEvents()
	{
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnActorMoodChange);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnStaminaChange);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnRankChange);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnStatusChange);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVStateChanged, OnStateChanged);
	}

	private void UnregisterEvents()
	{
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnActorMoodChange);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnStaminaChange);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnRankChange);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnStatusChange);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVStateChanged, OnStateChanged);
	}

	private void InitData()
	{
		_stamina = AzurWorld.scenarioManager.RuntimeData.Stamina;
		_maxStamina = AzurWorld.scenarioManager.RuntimeData.StaminaMax;
		_rank = AzurWorld.scenarioManager.RuntimeData.GetSubRank();
		_curTrialId = AzurWorld.scenarioManager.RuntimeData.GetCurTrialID();
	}

	private void InitView()
	{
		m_listAttr.Count = AzurWorld.scenarioManager.RuntimeData.attributeKeys.Length;
		RefreshView_Rank();
		RefreshView_Stamina();
		RefreshView_Mood();
		RefreshView_Status();
	}

	private void OnStaminaChange(EScenarioEvent id, VarList args)
	{
		if (GetCanUpdateShow())
		{
			RefreshView_Stamina();
		}
	}

	private void OnActorMoodChange(EScenarioEvent id, VarList args)
	{
		if (GetCanUpdateShow())
		{
			RefreshView_Mood();
		}
	}

	private void OnRankChange(EScenarioEvent id, VarList args)
	{
		if (GetCanUpdateShow())
		{
			RefreshView_Rank();
		}
	}

	private void OnStatusChange(EScenarioEvent id, VarList args)
	{
		if (GetCanUpdateShow())
		{
			RefreshView_Status();
		}
	}

	private void OnStateChanged(EScenarioEvent id, VarList args)
	{
		if (GetCanUpdateShow())
		{
			RefreshView_Stamina();
			RefreshView_Mood();
			RefreshView_Rank();
			RefreshView_Status();
		}
	}

	public void OnModuleEvent(UIEntity sender, EModuleScenarioEvent eve, int args_id)
	{
	}

	private void RefreshView_Stamina()
	{
		_stamina = AzurWorld.scenarioManager.RuntimeData.Stamina;
		_maxStamina = AzurWorld.scenarioManager.RuntimeData.StaminaMax;
		float num = ((_maxStamina > 0) ? (280f * (1f - (float)_stamina / (float)_maxStamina)) : 280f);
		m_imgStaminaFill.offsetMax = new Vector2(0f - num, m_imgStaminaFill.offsetMax.y);
		m_txtStamina.Value = $"{_stamina}/{_maxStamina}";
		m_staminaFillColor.Value = AzurWorld.scenarioManager.GetStaminaColor(_stamina, _maxStamina);
	}

	private void RefreshView_Rank()
	{
		_rank = AzurWorld.scenarioManager.RuntimeData.GetSubRank();
		var (value, value2) = GetRankImgs(_rank);
		m_imgRank1.Value = value2;
		m_imgRank2.Value = value;
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		if (runtimeData.StartId <= 0)
		{
			return;
		}
		_curTrialId = runtimeData.GetCurTrialID();
		TDGameEventsCulTrial value3;
		if (_curTrialId == 0)
		{
			value3 = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetTrialByDifAndStage(runtimeData.ActivityID, runtimeData.StartId, runtimeData.Difficult, 1);
		}
		else
		{
			value3 = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetData(_curTrialId);
			if (value3 != null && value3.systemId == runtimeData.ActivityID && AzurWorld.scenarioManager.StateMachine.curStateType != EStateType.StateRaisingMainTrial)
			{
				value3 = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetTrialByDifAndStage(runtimeData.ActivityID, runtimeData.StartId, runtimeData.Difficult, value3.phase + 1);
			}
		}
		if (value3 != null && value3.systemId == runtimeData.ActivityID)
		{
			if (runtimeData.ActivityID == 60001)
			{
				m_txtRank.Value = TDWordsTable.Get("ui_cul_101010_nexttrailrank", value3.rankLevel);
			}
			else
			{
				m_txtRank.Value = TDWordsTable.Get("ui_cul_104001_nexttrailrank", value3.rankLevel);
			}
		}
	}

	private void RefreshView_Mood()
	{
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		int moodLevel = AzurWorld.scenarioManager.RuntimeData.MoodLevel;
		TDGameEventsCulMood data = TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance().GetData(activityID, moodLevel);
		if (data != null)
		{
			m_imgEmojIcon.Value = data.iconEmoji[0];
			m_imgEmojBg.Value = data.iconBg[0];
		}
	}

	private void RefreshView_Status()
	{
		buffTrain.Clear();
		foreach (int statusBuff in AzurWorld.scenarioManager.RuntimeData.statusBuffList)
		{
			TDGameEventsCulStatus data = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(statusBuff);
			if (data != null && (data.showtype == "all" || data.showtype == "trait"))
			{
				buffTrain.Add(statusBuff);
			}
		}
		m_listStatus.Count = buffTrain.Count;
		m_goNoStatus.Value = buffTrain.Count == 0;
		GameObject gameObject = bind.Get<LButton>("btn_status").gameObject;
		if ((bool)gameObject)
		{
			gameObject.SetActive(!m_goNoStatus.Value);
		}
	}

	private void BtnHandle_RankTip()
	{
		if (AzurWorld.scenarioManager.DataHelper.TipShow)
		{
			return;
		}
		UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
		uITipBubbleParams.bCanTouch = true;
		uITipBubbleParams.bHideArrow = false;
		uITipBubbleParams.alpha = 1f;
		uITipBubbleParams.trans = bind.Get<LButton>("btn_rankTip").gameObject.transform;
		uITipBubbleParams.prefabPath = "UI/Pages/Scenario/Tips/cellRaisingTipText.prefab";
		uITipBubbleParams.moduleType = typeof(CellRaisingTipText);
		uITipBubbleParams.pointTo = 1;
		uITipBubbleParams.posOffset = new Vector3(0f, -15f, 0f);
		uITipBubbleParams.bubbleOffset = new Vector2(0f, -2f);
		uITipBubbleParams.borderDistance = new Vector2(25f, 20f);
		CellRaisingTipTextParams cellRaisingTipTextParams = ClassManager.Get<CellRaisingTipTextParams>();
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		int subRank = runtimeData.GetSubRank();
		int subAttrValue = runtimeData.GetSubAttrValue();
		string text = $"<color=#479939>{subAttrValue}</color>";
		bool flag = true;
		foreach (var (_, tDGameEventsCulRank2) in TDBaseTable<TDGameEventsCulRankTable, TDGameEventsCulRank, int>.GetInstance())
		{
			if (tDGameEventsCulRank2.systemid == runtimeData.ActivityID && tDGameEventsCulRank2.rank > subRank)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			string key = ((runtimeData.ActivityID == 60001) ? "Cul104001_pageScenarioTravel_cul104001_1092" : "Cul104001_pageScenarioTravel_cul104001_1091");
			cellRaisingTipTextParams.txtDesc = TDWordsTable.Get(key, text);
		}
		else
		{
			int num2 = subRank + 1;
			int subAttrValueWithTargetRank = runtimeData.GetSubAttrValueWithTargetRank(num2);
			string key2 = ((runtimeData.ActivityID == 60001) ? "ui_cul_101010_rank_tips" : "Cul104001_pageScenarioTravel_cul104001_1066");
			string arg = $"<color=#e7782d>RANK{num2}</color>";
			string arg2 = $"<color=#e7782d>{subAttrValueWithTargetRank}</color>";
			cellRaisingTipTextParams.txtDesc = TDWordsTable.Get(key2, text, arg, arg2);
		}
		uITipBubbleParams.moduleOptions = cellRaisingTipTextParams;
		UIManager.Open<PageTipBubbleNew>(uITipBubbleParams);
	}

	private void BtnHandle_MoodTip()
	{
		if (!AzurWorld.scenarioManager.DataHelper.TipShow)
		{
			UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
			uITipBubbleParams.bCanTouch = true;
			uITipBubbleParams.bHideArrow = false;
			uITipBubbleParams.alpha = 1f;
			uITipBubbleParams.trans = bind.Get<LButton>("btn_Emoj").gameObject.transform;
			uITipBubbleParams.prefabPath = "UI/Pages/Scenario/Tips/moduleRaisingTipMood.prefab";
			uITipBubbleParams.moduleType = typeof(ModuleRaisingTipMood);
			uITipBubbleParams.pointTo = 2;
			uITipBubbleParams.posOffset = new Vector3(-9f, -5f, 0f);
			uITipBubbleParams.borderDistance = new Vector2(25f, 20f);
			UIManager.Open<PageTipBubbleNew>(uITipBubbleParams);
		}
	}

	private void BtnHandle_Status()
	{
		if (!AzurWorld.scenarioManager.DataHelper.TipShow && buffTrain.Count != 0)
		{
			UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
			uITipBubbleParams.bCanTouch = true;
			uITipBubbleParams.bHideArrow = false;
			uITipBubbleParams.alpha = 1f;
			uITipBubbleParams.trans = bind.Get<LButton>("btn_status").gameObject.transform;
			uITipBubbleParams.prefabPath = "UI/Pages/Scenario/Tips/moduleRaisingTipTalent.prefab";
			uITipBubbleParams.moduleType = typeof(ModuleRaisingTipTalent);
			uITipBubbleParams.pointTo = 2;
			uITipBubbleParams.posOffset = new Vector3(520f, -30f, 0f);
			uITipBubbleParams.borderDistance = new Vector2(0f, 30f);
			ModuleRaisingTipTalentParams moduleRaisingTipTalentParams = ClassManager.Get<ModuleRaisingTipTalentParams>();
			moduleRaisingTipTalentParams.showType = "trait";
			uITipBubbleParams.moduleOptions = moduleRaisingTipTalentParams;
			UIManager.Open<PageTipBubbleNew>(uITipBubbleParams);
		}
	}

	private void ListHandle_Attribute(GameObject go, int index, bool isReload, CellScenarioActorAttrTrainDay cell)
	{
		int num = AzurWorld.scenarioManager.RuntimeData.attributeKeys[index];
		AzurWorld.scenarioManager.RuntimeData.attributeValue.TryGetValue(num, out var value);
		cell.Init(num, value, refresh: true, isLast: false, 1);
	}

	private void ListHandle_Status(GameObject go, int index, bool isReload, CellRaisingActorTalentTrainDay cell)
	{
		if (index < buffTrain.Count)
		{
			int talentId = buffTrain.get_Item(index);
			cell.Init(talentId, index);
		}
		else
		{
			cell.Init(-1, index);
		}
	}

	private bool GetCanUpdateShow()
	{
		if (AzurWorld.scenarioManager.StateMachine.curStateType == EStateType.StateRaisingMainTrain || AzurWorld.scenarioManager.StateMachine.curStateType == EStateType.StateRaisingMainTrial)
		{
			return true;
		}
		return false;
	}

	private (string leftImg, string rightImg) GetRankImgs(int level)
	{
		int num = level / 10;
		int num2 = level % 10;
		m_goImgCoverLeftOne.Value = false;
		m_goImgCoverLeftZero.Value = false;
		m_goImgCoverRightZero.Value = false;
		m_goImgCoverRightOne.Value = false;
		m_goRank1.Value = false;
		m_goRankZero.Value = false;
		if (level >= 1 && level <= 9)
		{
			m_goImgCoverLeftZero.Value = true;
			m_goRankZero.Value = true;
		}
		else if (level >= 10 && level <= 19)
		{
			m_goImgCoverLeftOne.Value = true;
			m_goRank1.Value = true;
		}
		else if (level % 10 == 0)
		{
			m_goImgCoverLeftZero.Value = true;
			m_goRankZero.Value = true;
		}
		string format = ((AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001) ? "Scenario/tex_cul101010_trial02_word_{0:D2}.PNG" : "Scenario_Cul104001/tex_cul104001_trial02_word_{0:D2}.PNG");
		string item = string.Format(format, num);
		string item2 = string.Format(format, num2);
		return (leftImg: item, rightImg: item2);
	}
}
