using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioEndlessInfo")]
public class PageScenarioEndlessInfo : Page
{
	protected const string TXT_TRIAL_NAME = "txt_trialName";

	protected const string TXT_MOST_COUNT = "txt_mostCount";

	protected const string TXT_BEST_SCORE = "txt_bestScore";

	protected const string TXT_RANKING = "txt_ranking";

	protected const string LIST_ATTR = "list_attr";

	protected const string IMG_ACTOR = "img_actor";

	protected const string IMG_RANK = "img_rank";

	protected const string TXT_END_NAME = "txt_endName";

	protected const string BTN_CHANGE = "btn_change";

	protected const string BTN_ENTER = "btn_enter";

	protected const string TXT_NUM = "txt_num";

	protected const string GO_SS_ONEMPTY = "go_ssOnempty";

	protected const string GO_TXT_RANKING = "go_txt_ranking";

	protected const string TXT_NO_RANK_DESC = "txt_NoRankDesc";

	protected const string GO_TXT_NO_RANK_DESC = "go_txt_NoRankDesc";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTrialName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMostCount;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBestScore;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRanking;

	protected LListBinderModuleWrap<CellScenarioActorAttr> m_listAttr;

	protected LImageBinderWrap<string> m_imgActor;

	protected LImageBinderWrap<string> m_imgRank;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEndName;

	protected LButtonBinderWrap<UnityAction> m_btnChange;

	protected LButtonBinderWrap<UnityAction> m_btnEnter;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected GameObjectBinderWrapBool m_goSsOnempty;

	protected GameObjectBinderWrapBool m_goTxtRanking;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNoRankDesc;

	protected GameObjectBinderWrapBool m_goTxtNoRankDesc;

	private int _saveId;

	private int _activityId;

	private int _endId;

	private int _trialId;

	private int bestCount;

	private ulong bestScore;

	private int _ranking;

	private ulong _saveScore;

	private bool _returnToActivityMainOnClose = true;

	private int _endRank;

	private string _endName;

	private string _trialName;

	private const int SS_RATING = 7;

	private Dictionary<int, int> _attrIds = new Dictionary<int, int>();

	private const float INFO_CHANGE_DELAY = 0.43f;

	private const float ATTR_CELL_IN_INTERVAL = 0.066f;

	private int _infoSwitchVersion;

	private static string EndlessTrialSavePageName
	{
		get
		{
			if (AzurWorld.scenarioManager.GlobalData.CurSelectionID != 60002)
			{
				return "PageScenarioEndlessTrialSave";
			}
			return "PageScenarioEndlessTrialSave_Qiandai";
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTrialName = new LTextMeshProUGUIBinderWrap<string>("txt_trialName", bind);
		m_txtMostCount = new LTextMeshProUGUIBinderWrap<string>("txt_mostCount", bind);
		m_txtBestScore = new LTextMeshProUGUIBinderWrap<string>("txt_bestScore", bind);
		m_txtRanking = new LTextMeshProUGUIBinderWrap<string>("txt_ranking", bind);
		m_listAttr = new LListBinderModuleWrap<CellScenarioActorAttr>("list_attr", bind, this);
		m_imgActor = new LImageBinderWrap<string>("img_actor", bind);
		m_imgRank = new LImageBinderWrap<string>("img_rank", bind);
		m_txtEndName = new LTextMeshProUGUIBinderWrap<string>("txt_endName", bind);
		m_btnChange = new LButtonBinderWrap<UnityAction>("btn_change", bind);
		m_btnEnter = new LButtonBinderWrap<UnityAction>("btn_enter", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_goSsOnempty = new GameObjectBinderWrapBool("go_ssOnempty", bind);
		m_goTxtRanking = new GameObjectBinderWrapBool("go_txt_ranking", bind);
		m_txtNoRankDesc = new LTextMeshProUGUIBinderWrap<string>("txt_NoRankDesc", bind);
		m_goTxtNoRankDesc = new GameObjectBinderWrapBool("go_txt_NoRankDesc", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listAttr.Dispose();
	}

	public override void Created()
	{
		if (options is PageScenarioEndlessInfoOption pageScenarioEndlessInfoOption)
		{
			_saveId = pageScenarioEndlessInfoOption.saveId;
			_returnToActivityMainOnClose = pageScenarioEndlessInfoOption.returnToActivityMainOnClose;
		}
		m_listAttr.SetOnAddAction(ListHandle_Attr);
		m_btnChange.Add = BtnHandle_Change;
		m_btnEnter.Add = BtnHandle_Enter;
		Init();
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataEndlessSave, OnDataSave);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVRankRequestCompleted, OnRankRequestCompleted);
		PlayInfoSwitchAnimation();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (options is PageScenarioEndlessInfoOption pageScenarioEndlessInfoOption)
		{
			_saveId = pageScenarioEndlessInfoOption.saveId;
			_returnToActivityMainOnClose = pageScenarioEndlessInfoOption.returnToActivityMainOnClose;
		}
		if (bind != null)
		{
			Init();
			PlayInfoSwitchAnimation();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		_ranking = AzurWorld.scenarioManager.EndlessTrial.Data.RequestRank(_activityId);
		_RefreshRank();
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataEndlessSave, OnDataSave);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVRankRequestCompleted, OnRankRequestCompleted);
		if (_returnToActivityMainOnClose)
		{
			UIManager.Open<PageActivityScenarioMain>();
		}
	}

	private void Init()
	{
		InitData();
		InitView();
	}

	private void OnDataSave(EScenarioEvent id, VarList args)
	{
		Init();
	}

	private void OnRankRequestCompleted(EScenarioEvent id, VarList args)
	{
		_ranking = AzurWorld.scenarioManager.EndlessTrial.Data.GetHighestGlobalRank(_activityId);
		_RefreshRank();
	}

	private void InitData()
	{
		_attrIds.Clear();
		_activityId = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		foreach (KeyValuePair<int, TDGameEventsCulAttr> item in TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance())
		{
			if (item.Value.systemId == _activityId)
			{
				_attrIds.set_Item(item.Key, 0);
			}
		}
		if (!AzurWorld.scenarioManager.EndlessTrial.Data.TryGetEndlessSaveData(_activityId, _saveId, out var data))
		{
			return;
		}
		_activityId = data.ActivityId;
		_endId = data.EndingId;
		_trialId = AzurWorld.scenarioManager.EndlessTrial.TrialId;
		if (AzurWorld.scenarioManager.EndlessTrial.Data.TryGetActivitySave(_activityId, out var data2))
		{
			bestCount = data2.MaxWave;
			bestScore = (ulong)data2.EndlessMaxScore;
		}
		_ranking = AzurWorld.scenarioManager.EndlessTrial.Data.GetHighestGlobalRank(_activityId);
		_saveScore = data.FinalScore;
		_endRank = data.GetRank();
		foreach (KeyValuePair<int, TrainEndlessAttrSave> item2 in data.AttributeDic)
		{
			_attrIds.set_Item(item2.Key, item2.Value.Value);
		}
		TDGameEventsCulEnd data3 = TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetData(_endId);
		if (data3 != null && data3.systemId == _activityId)
		{
			_endName = data3.endingName.value;
		}
		TDGameEventsCulTrial data4 = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetData(_trialId);
		if (data4 != null && data4.systemId == _activityId)
		{
			_trialName = data4.trialName.value;
		}
	}

	private void InitView()
	{
		m_txtTrialName.Value = _trialName;
		m_txtMostCount.Value = bestCount.ToString();
		m_txtBestScore.Value = FormatScoreRichText(bestScore);
		_RefreshRank();
		m_listAttr.Count = _attrIds.Count;
		TDGameEventsCulEnd data = TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetData(_endId);
		if (data != null && data.systemId == _activityId && data.endingPic != null && data.endingPic.Length > 2)
		{
			_endName = data.endingName.value;
			m_imgActor.Value = data.endingPic[2];
		}
		m_imgRank.Value = GetImgByLevel(_activityId, _endRank);
		m_goSsOnempty.Value = IsSSRank(_activityId, _endRank);
		m_txtEndName.Value = _endName;
		m_txtNum.Value = _saveScore.ToString();
	}

	private void _RefreshRank()
	{
		if (!AzurWorld.scenarioManager.EndlessTrial.Data.CanShowRank(_activityId))
		{
			m_txtNoRankDesc.Value = TDWordsTable.GetValue("gameevents_cul_endless_out");
			m_goTxtRanking.Value = false;
			m_goTxtNoRankDesc.Value = true;
			return;
		}
		m_goTxtRanking.Value = true;
		m_goTxtNoRankDesc.Value = false;
		if (_ranking > 0)
		{
			m_txtRanking.Value = StringTool.Format("{0}<size=36>%</size>", _ranking);
		}
		else
		{
			m_txtRanking.Value = TDWordsTable.GetValue("gameevents_cul_endless_out");
		}
	}

	private void BtnHandle_Enter()
	{
		AzurWorld.scenarioManager.EndlessTrial.EnterTrial(_saveId);
	}

	private void BtnHandle_Change()
	{
		PageScenarioEndlessTrialSaveOptions pageScenarioEndlessTrialSaveOptions = new PageScenarioEndlessTrialSaveOptions
		{
			SelectedSaveId = _saveId
		};
		UIManager.Open(EndlessTrialSavePageName, pageScenarioEndlessTrialSaveOptions);
	}

	private void BtnHandle_SkillEnter()
	{
	}

	private void ListHandle_Attr(GameObject arg0, int index, bool arg2, CellScenarioActorAttr cell)
	{
		int num = _attrIds.Keys.ToList().get_Item(index);
		int value = _attrIds.get_Item(num);
		cell.Init(num, value, refresh: false, isLast: true, 1);
	}

	protected virtual string GetImgByLevel(int activityId, int level)
	{
		TDGameEventsCulFinalrecord data = TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetData(activityId, level);
		if (data != null && data.resource != null && data.resource.Length != 0)
		{
			return data.resource[0];
		}
		return level switch
		{
			1 => "UI/Icon/ScenarioIcon/tex_cul101010_trial_word_0d.PNG", 
			2 => "UI/Icon/ScenarioIcon/tex_cul101010_trial_word_0c.PNG", 
			3 => "UI/Icon/ScenarioIcon/tex_cul101010_trial_word_0b.PNG", 
			4 => "UI/Icon/ScenarioIcon/tex_cul101010_trial_word_0a.PNG", 
			5 => "UI/Icon/ScenarioIcon/tex_cul101010_trial_word_0s.PNG", 
			6 => "UI/Icon/ScenarioIcon/tex_cul101010_trial_word_0ss.PNG", 
			_ => "", 
		};
	}

	private bool IsSSRank(int activityId, int level)
	{
		TDGameEventsCulFinalrecord data = TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetData(activityId, level);
		if (data != null)
		{
			return data.rating == 7;
		}
		return false;
	}

	public static string FormatScoreRichText(ulong number, int lastThreeSize = 40)
	{
		string text = number.ToString("N0");
		int num = text.LastIndexOf(',');
		if (num == -1)
		{
			return text;
		}
		string arg = text.Substring(0, num + 1);
		string arg2 = text.Substring(num + 1);
		return $"{arg}<size={lastThreeSize}>{arg2}</size>";
	}

	private void PlayInfoSwitchAnimation()
	{
		int version = ++_infoSwitchVersion;
		PlayAttrCellsHideAnimations(version);
		TimerMgr.instance.Once((float time) =>
		{
			if (version == _infoSwitchVersion)
			{
				PlayAttrCellsInAnimations(version);
			}
		}, 0.43f);
	}

	private void PlayAttrCellsInAnimations(int version)
	{
		int count = m_listAttr.Count;
		if (count <= 0)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			int attrIndex = i;
			float interval = 0.066f * (float)i;
			TimerMgr.instance.Once((float time) =>
			{
				if (version == _infoSwitchVersion && m_listAttr.Count != 0 && attrIndex >= 0 && attrIndex < m_listAttr.Count && m_listAttr.ModuleTable.TryGetCell(attrIndex, out var cell))
				{
					cell.PlayShowAnim();
				}
			}, interval);
		}
	}

	private void PlayAttrCellsHideAnimations(int version)
	{
		int count = m_listAttr.Count;
		if (count <= 0)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			int attrIndex = i;
			float interval = 0.066f * (float)i;
			TimerMgr.instance.Once((float time) =>
			{
				if (version == _infoSwitchVersion && m_listAttr.Count != 0 && attrIndex >= 0 && attrIndex < m_listAttr.Count && m_listAttr.ModuleTable.TryGetCell(attrIndex, out var cell))
				{
					cell.PlayHideAnim();
				}
			}, interval);
		}
	}
}
