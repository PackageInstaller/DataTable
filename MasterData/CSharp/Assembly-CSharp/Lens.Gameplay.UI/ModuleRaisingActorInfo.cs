using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleRaisingActorInfo : UIModule
{
	protected const string TXT_ACTOR_RANK = "txt_actorRank";

	protected const string BTN_RANK_TIP = "btn_RankTip";

	protected const string LIST_ACTOR_ATTRIBUTES = "list_actorAttributes";

	protected const string LIST_ACTOR_STATUS = "list_actorStatus";

	protected const string BTN_MOOD = "btn_mood";

	protected const string IGM_STAMINA_FILL = "igm_staminaFill";

	protected const string IGM_STAMINA_PREVIEW = "igm_staminaPreview";

	protected const string IMG_EMOJI_BG = "img_EmojiBg";

	protected const string IMG_EMOJI_ICON = "img_EmojiIcon";

	protected const string IMG_EMOJI_ARROW = "img_EmojiArrow";

	protected const string GO_TALENT_PANEL = "go_talentPanel";

	protected const string TXT_STAMINA = "txt_stamina";

	protected const string COLOR_STAMINA = "color_stamina";

	protected LTextMeshProUGUIBinderWrap<string> m_txtActorRank;

	protected LButtonBinderWrap<UnityAction> m_btnRankTip;

	protected LListBinderModuleWrap<CellRaisingActorAttributeTrainPre> m_listActorAttributes;

	protected LListBinderModuleWrap<CellRaisingActorTalent> m_listActorStatus;

	protected LButtonBinderWrap<UnityAction> m_btnMood;

	protected LImageBinderWrapFloat m_igmStaminaFill;

	protected LImageBinderWrapFloat m_igmStaminaPreview;

	protected LImageBinderWrap<string> m_imgEmojiBg;

	protected LImageBinderWrap<string> m_imgEmojiIcon;

	protected LImageBinderWrap<string> m_imgEmojiArrow;

	protected GameObjectBinderWrapBool m_goTalentPanel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtStamina;

	protected LImageBinderWrapColor m_colorStamina;

	private int _stamina;

	private int _maxStamina = 1;

	private int _rank;

	private List<int> buffTrain = new List<int>();

	private Tween tweener;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtActorRank = new LTextMeshProUGUIBinderWrap<string>("txt_actorRank", bind);
		m_btnRankTip = new LButtonBinderWrap<UnityAction>("btn_RankTip", bind);
		m_listActorAttributes = new LListBinderModuleWrap<CellRaisingActorAttributeTrainPre>("list_actorAttributes", bind, this);
		m_listActorStatus = new LListBinderModuleWrap<CellRaisingActorTalent>("list_actorStatus", bind, this);
		m_btnMood = new LButtonBinderWrap<UnityAction>("btn_mood", bind);
		m_igmStaminaFill = new LImageBinderWrapFloat("igm_staminaFill", bind);
		m_igmStaminaPreview = new LImageBinderWrapFloat("igm_staminaPreview", bind);
		m_imgEmojiBg = new LImageBinderWrap<string>("img_EmojiBg", bind);
		m_imgEmojiIcon = new LImageBinderWrap<string>("img_EmojiIcon", bind);
		m_imgEmojiArrow = new LImageBinderWrap<string>("img_EmojiArrow", bind);
		m_goTalentPanel = new GameObjectBinderWrapBool("go_talentPanel", bind);
		m_txtStamina = new LTextMeshProUGUIBinderWrap<string>("txt_stamina", bind);
		m_colorStamina = new LImageBinderWrapColor("color_stamina", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listActorAttributes.Dispose();
		m_listActorStatus.Dispose();
	}

	public override void Created()
	{
		m_listActorAttributes.SetOnAddAction(ListHandle_Attribute);
		m_listActorStatus.SetOnAddAction(ListHandle_Status);
		m_btnRankTip.Add = BtnHandle_RankTip;
		m_btnMood.Add = BtnHandle_MoodTip;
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
		tweener?.Kill();
		tweener = null;
	}

	private void RegisterEvents()
	{
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVTrainReadyPreChoose, OnTrainReadyPreChoose);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVStateChanged, OnStateChanged);
	}

	private void UnregisterEvents()
	{
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVTrainReadyPreChoose, OnTrainReadyPreChoose);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVStateChanged, OnStateChanged);
	}

	private void InitData()
	{
		_stamina = AzurWorld.scenarioManager.RuntimeData.Stamina;
		_maxStamina = AzurWorld.scenarioManager.RuntimeData.StaminaMax;
		_rank = AzurWorld.scenarioManager.RuntimeData.GetSubRank();
	}

	private void InitView()
	{
		m_txtActorRank.Value = TDWordsTable.Get("ui_cul_101010_rank") + _rank;
		m_listActorAttributes.Count = AzurWorld.scenarioManager.RuntimeData.attributeKeys.Length;
		m_igmStaminaPreview.Value = 0f;
		RefreshView_Stamina();
		RefreshView_Mood();
	}

	private void OnDataChange(EScenarioEvent id, VarList args)
	{
		RefreshView_Mood();
		RefreshView_Stamina();
		m_txtActorRank.Value = TDWordsTable.Get("ui_cul_101010_rank") + _rank;
	}

	private void OnTrainReadyPreChoose(EScenarioEvent id, VarList args)
	{
		TrainingData trainingData = args.GetObject(0) as TrainingData;
		int staminaResult = trainingData.GetStaminaResult();
		if (staminaResult < 0)
		{
			m_igmStaminaPreview.Value = (float)_stamina / Mathf.Max(_maxStamina, 0.01f);
			tweener?.Kill();
			tweener = DOTween.To(() => m_igmStaminaPreview.Value, (float x) =>
			{
				m_igmStaminaFill.Value = x;
			}, (float)(_stamina + staminaResult) / Mathf.Max(_maxStamina, 0.01f), 0.5f).SetEase(Ease.OutQuad);
		}
		else
		{
			m_igmStaminaFill.Value = (float)_stamina / Mathf.Max(_maxStamina, 0.01f);
			tweener?.Kill();
			tweener = DOTween.To(() => m_igmStaminaFill.Value, (float x) =>
			{
				m_igmStaminaPreview.Value = x;
			}, (float)(_stamina + staminaResult) / Mathf.Max(_maxStamina, 0.01f), 0.5f).SetEase(Ease.OutQuad);
		}
		trainingData.IsBondTrain();
		foreach (KeyValuePair<GameObject, CellRaisingActorAttributeTrainPre> cell in m_listActorAttributes.ModuleTable.GetCells())
		{
			CellRaisingActorAttributeTrainPre value = cell.Value;
			trainingData.Result.TryGetValue(value.AttributeID, out var value2);
			value.SetAddValue(value2);
		}
	}

	private void OnStateChanged(EScenarioEvent id, VarList args)
	{
		if (GetCanUpdateShow())
		{
			RefreshView_Stamina();
		}
		EStateType curStateType = AzurWorld.scenarioManager.StateMachine.curStateType;
		if (curStateType == EStateType.StateTrainReady || curStateType == EStateType.StateRaisingMainTrain)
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
			m_listActorStatus.Count = buffTrain.Count;
			m_goTalentPanel.Value = buffTrain.Count > 0;
		}
		if (curStateType == EStateType.StateTraining)
		{
			m_igmStaminaPreview.Value = 0f;
			m_igmStaminaFill.Value = (float)_stamina / Mathf.Max(_maxStamina, 0.01f);
		}
		if (curStateType != EStateType.StateRaisingMainTrain)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellRaisingActorAttributeTrainPre> cell in m_listActorAttributes.ModuleTable.GetCells())
		{
			cell.Value.SetAddValue(0);
		}
	}

	private void RefreshView_Stamina()
	{
		m_igmStaminaPreview.Value = 0f;
		_stamina = AzurWorld.scenarioManager.RuntimeData.Stamina;
		_maxStamina = AzurWorld.scenarioManager.RuntimeData.StaminaMax;
		m_igmStaminaFill.Value = (float)_stamina / (float)_maxStamina;
		m_txtStamina.Value = $"{_stamina}/{_maxStamina}";
		m_colorStamina.Value = AzurWorld.scenarioManager.GetStaminaColor(_stamina, _maxStamina);
	}

	private void RefreshView_Mood()
	{
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		int moodLevel = AzurWorld.scenarioManager.RuntimeData.MoodLevel;
		TDGameEventsCulMood data = TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance().GetData(activityID, moodLevel);
		if (data != null)
		{
			m_imgEmojiIcon.Value = data.iconEmoji[0];
			m_imgEmojiBg.Value = data.iconBg[0];
			m_imgEmojiArrow.Value = data.iconArrow[0];
		}
	}

	private void BtnHandle_RankTip()
	{
		if (!AzurWorld.scenarioManager.DataHelper.TipShow)
		{
			int subAttrValue = AzurWorld.scenarioManager.RuntimeData.GetSubAttrValue();
			int num = _rank + 1;
			int subAttrValueWithTargetRank = AzurWorld.scenarioManager.RuntimeData.GetSubAttrValueWithTargetRank(num);
			UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
			uITipBubbleParams.prefabPath = "UI/CommonModules/moduleCommonTipBubbleText.prefab";
			uITipBubbleParams.moduleType = typeof(ModuleCommonTipBubbleText);
			uITipBubbleParams.trans = bind.Get<LButton>("btn_RankTip").transform;
			uITipBubbleParams.pointTo = 3;
			uITipBubbleParams.bCanTouch = false;
			uITipBubbleParams.alpha = 1f;
			uITipBubbleParams.bHideArrow = false;
			CommonTipBubbleTextParams commonTipBubbleTextParams = ClassManager.Get<CommonTipBubbleTextParams>();
			commonTipBubbleTextParams.txtDesc = TDWordsTable.Get("ui_cul_101010_rank_tips", subAttrValue, num, subAttrValueWithTargetRank);
			uITipBubbleParams.moduleOptions = commonTipBubbleTextParams;
			UIManager.Open<PageTipBubbleNew>(uITipBubbleParams);
		}
	}

	private void BtnHandle_MoodTip()
	{
		if (!AzurWorld.scenarioManager.DataHelper.TipShow)
		{
			UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
			uITipBubbleParams.bCanTouch = true;
			uITipBubbleParams.bHideArrow = false;
			uITipBubbleParams.alpha = 1f;
			uITipBubbleParams.trans = bind.Get<LButton>("btn_mood").gameObject.transform;
			uITipBubbleParams.prefabPath = "UI/Pages/Scenario/Tips/moduleRaisingTipMood.prefab";
			uITipBubbleParams.moduleType = typeof(ModuleRaisingTipMood);
			uITipBubbleParams.pointTo = 3;
			uITipBubbleParams.posOffset = new Vector3(-20f, -10f, 0f);
			uITipBubbleParams.bubbleOffset = new Vector2(0f, 8f);
			uITipBubbleParams.borderDistance = new Vector2(25f, 20f);
			UIManager.Open<PageTipBubbleNew>(uITipBubbleParams);
		}
	}

	private void ListHandle_Attribute(GameObject go, int index, bool isReload, CellRaisingActorAttributeTrainPre cell)
	{
		int attribute = AzurWorld.scenarioManager.RuntimeData.attributeKeys[index];
		cell.SetAttribute(attribute);
		cell.SetAddValue(0);
	}

	private void ListHandle_Status(GameObject go, int index, bool isReload, CellRaisingActorTalent cell)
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
}
