using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

[CSPage("PageScenarioSettlementEndInfo")]
public class PageScenarioSettlementEndInfo : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	protected const string IMG_LEVEL = "img_level";

	protected const string TXT_ENDING_NAME = "txt_endingName";

	protected const string TXT_ENDING_DESC = "txt_endingDesc";

	protected const string BTN_ENDLESS = "btn_endless";

	protected const string BTN_QUIT = "btn_quit";

	protected const string TXT_SCORE = "txt_score";

	protected const string LIST_ATTR = "list_attr";

	protected const string LIST_TRIAL_INFO = "list_trialInfo";

	protected const string TABLE_CHAR = "table_char";

	protected const string GO_BTNS = "go_btns";

	protected const string TXT_ENDING_NAME2 = "txt_endingName2";

	protected const string GO_MAX_SCORE = "go_MaxScore";

	protected const string GO_EMPTY_LAYOUT_D = "go_emptyLayoutD";

	protected const string GO_EMPTY_LAYOUT_SS = "go_emptyLayoutSS";

	protected const string GO_BG_K = "go_bgK";

	protected const string GO_BG_N = "go_bgN";

	protected const string GO_ENDLESS = "go_endless";

	protected LImageBinderWrap<string> m_imgLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEndingName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEndingDesc;

	protected LButtonBinderWrap<UnityAction> m_btnEndless;

	protected LButtonBinderWrap<UnityAction> m_btnQuit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtScore;

	protected LListBinderModuleWrap<CellScenarioActorAttr> m_listAttr;

	protected LListBinderModuleWrap<CellScenarioTrialSettlementScore> m_listTrialInfo;

	protected LTableViewBinderWrapTable m_tableChar;

	protected GameObjectBinderWrapBool m_goBtns;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEndingName2;

	protected GameObjectBinderWrapBool m_goMaxScore;

	protected GameObjectBinderWrapBool m_goEmptyLayoutD;

	protected GameObjectBinderWrapBool m_goEmptyLayoutSs;

	protected GameObjectBinderWrapBool m_goBgK;

	protected GameObjectBinderWrapBool m_goBgN;

	protected GameObjectBinderWrapBool m_goEndless;

	private UnityAction<GameObject, int, bool, CellTrainHelpEnd> m_table_char_CellTrainHelpEnd_action;

	private TableComponent<CellTrainHelpEnd> m_table_charCellTrainHelpEndTable;

	private PageScenarioSettlementEndingOption _uiOp;

	protected int _endId;

	private int[] _endAchievementIds;

	private int _level;

	private int _saveIndex;

	private bool _canGoEndless;

	private ulong _score;

	private bool _isMaxScore;

	private int _activityID;

	private TDGameEventsCulEnd _cfgDataEnd;

	private Dictionary<int, bool> _assistChars = new Dictionary<int, bool>();

	private List<CulAssistCharData> _assistCharList = new List<CulAssistCharData>();

	private Dictionary<int, int> _attrIds = new Dictionary<int, int>();

	private List<TrialInfo> _trialInfos = new List<TrialInfo>();

	protected PageScenarioSettlementEndingOption.EndInfoType _infoType;

	private bool _isGoingToEndlessSave;

	private void AddtableCharAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellTrainHelp_end")
		{
			CellTrainHelpEnd arg = m_table_charCellTrainHelpEndTable.Spawn(go, index);
			m_table_char_CellTrainHelpEnd_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgLevel = new LImageBinderWrap<string>("img_level", bind);
		m_txtEndingName = new LTextMeshProUGUIBinderWrap<string>("txt_endingName", bind);
		m_txtEndingDesc = new LTextMeshProUGUIBinderWrap<string>("txt_endingDesc", bind);
		m_btnEndless = new LButtonBinderWrap<UnityAction>("btn_endless", bind);
		m_btnQuit = new LButtonBinderWrap<UnityAction>("btn_quit", bind);
		m_txtScore = new LTextMeshProUGUIBinderWrap<string>("txt_score", bind);
		m_listAttr = new LListBinderModuleWrap<CellScenarioActorAttr>("list_attr", bind, this);
		m_listTrialInfo = new LListBinderModuleWrap<CellScenarioTrialSettlementScore>("list_trialInfo", bind, this);
		m_tableChar = new LTableViewBinderWrapTable("table_char", bind);
		m_goBtns = new GameObjectBinderWrapBool("go_btns", bind);
		m_txtEndingName2 = new LTextMeshProUGUIBinderWrap<string>("txt_endingName2", bind);
		m_goMaxScore = new GameObjectBinderWrapBool("go_MaxScore", bind);
		m_goEmptyLayoutD = new GameObjectBinderWrapBool("go_emptyLayoutD", bind);
		m_goEmptyLayoutSs = new GameObjectBinderWrapBool("go_emptyLayoutSS", bind);
		m_goBgK = new GameObjectBinderWrapBool("go_bgK", bind);
		m_goBgN = new GameObjectBinderWrapBool("go_bgN", bind);
		m_goEndless = new GameObjectBinderWrapBool("go_endless", bind);
		m_table_charCellTrainHelpEndTable = AddComponent<TableComponent<CellTrainHelpEnd>>();
		m_tableChar.SetOnAddAction(AddtableCharAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listAttr.Dispose();
		m_listTrialInfo.Dispose();
	}

	public override void Created()
	{
		if (options is PageScenarioSettlementEndingOption pageScenarioSettlementEndingOption)
		{
			_uiOp = pageScenarioSettlementEndingOption;
			_infoType = pageScenarioSettlementEndingOption.Type;
		}
		_activityID = ((_infoType == PageScenarioSettlementEndingOption.EndInfoType.EndBook) ? AzurWorld.scenarioManager.GlobalData.CurSelectionID : AzurWorld.scenarioManager.RuntimeData.ActivityID);
		m_btnEndless.Add = OnClick_GoEndless;
		m_btnQuit.Add = OnClick_Quit;
		m_table_char_CellTrainHelpEnd_action = ListHandle_Char;
		m_listAttr.SetOnAddAction(ListHandle_Attr);
		m_listTrialInfo.SetOnAddAction(ListHandle_TrialInfo);
		InitData();
		InitView();
	}

	public override void OnClose()
	{
		bool isGoingToEndlessSave = _isGoingToEndlessSave;
		_isGoingToEndlessSave = false;
		base.OnClose();
		if (_infoType == PageScenarioSettlementEndingOption.EndInfoType.Runtime && !isGoingToEndlessSave)
		{
			AzurWorld.scenarioManager.Dispatch(EScenarioEvent.VCQuitGameSettlement);
		}
	}

	internal void PrepareForEndlessSaveClose()
	{
		_isGoingToEndlessSave = true;
	}

	public void OnEsc()
	{
		CloseHandle();
	}

	private void InitData()
	{
		InitData_EndCfg();
		InitData_AssistCharData();
		InitData_Attr();
		InitData_TrialInfo();
		InitData_Score();
		RefreshCanEndless();
		RefreshIsMaxScore();
	}

	private void InitData_Score()
	{
		switch (_infoType)
		{
		case PageScenarioSettlementEndingOption.EndInfoType.Runtime:
			_score = AzurWorld.scenarioManager.RuntimeData.FinalScore;
			_level = AzurWorld.scenarioManager.DataHelper.GetFinalRankByScore(_activityID, _score);
			break;
		case PageScenarioSettlementEndingOption.EndInfoType.EndBook:
		{
			EndBookSave endBookData = AzurWorld.scenarioManager.GlobalData.GetEndBookData(_activityID, _endId);
			if (endBookData != null)
			{
				_score = endBookData.HistoryTopRating;
				_level = endBookData.GetRank();
			}
			break;
		}
		default:
			_trialInfos = AzurWorld.scenarioManager.RuntimeData.GetTrialInfos.Values.ToList();
			break;
		}
	}

	private void InitData_TrialInfo()
	{
		switch (_infoType)
		{
		case PageScenarioSettlementEndingOption.EndInfoType.Runtime:
			_trialInfos = AzurWorld.scenarioManager.RuntimeData.GetTrialInfos.Values.ToList();
			while (_trialInfos.Count < AzurWorld.scenarioManager.RuntimeData.MaxStage)
			{
				_trialInfos.Add(default);
			}
			break;
		case PageScenarioSettlementEndingOption.EndInfoType.EndBook:
		{
			EndBookSave endBookData = AzurWorld.scenarioManager.GlobalData.GetEndBookData(_activityID, _endId);
			if (endBookData != null)
			{
				_attrIds = endBookData.AttrDic;
				_trialInfos = endBookData.TrialInfos;
			}
			while (_trialInfos.Count < AzurWorld.scenarioManager.RuntimeData.MaxStage)
			{
				_trialInfos.Add(default);
			}
			break;
		}
		default:
			_trialInfos = AzurWorld.scenarioManager.RuntimeData.GetTrialInfos.Values.ToList();
			break;
		}
	}

	private void InitData_Attr()
	{
		switch (_infoType)
		{
		case PageScenarioSettlementEndingOption.EndInfoType.Runtime:
			_attrIds = AzurWorld.scenarioManager.RuntimeData.attributeValue;
			break;
		case PageScenarioSettlementEndingOption.EndInfoType.EndBook:
		{
			EndBookSave endBookData = AzurWorld.scenarioManager.GlobalData.GetEndBookData(_activityID, _endId);
			if (endBookData != null)
			{
				_attrIds = endBookData.AttrDic;
			}
			break;
		}
		default:
			_attrIds = AzurWorld.scenarioManager.RuntimeData.attributeValue;
			break;
		}
	}

	private void InitData_AssistCharData()
	{
		switch (_infoType)
		{
		case PageScenarioSettlementEndingOption.EndInfoType.Runtime:
			Init_Runtime();
			break;
		case PageScenarioSettlementEndingOption.EndInfoType.EndBook:
			Init_EndBook();
			break;
		default:
			Init_Runtime();
			break;
		}
		void Init_EndBook()
		{
			EndBookSave endBookData = AzurWorld.scenarioManager.GlobalData.GetEndBookData(_activityID, _endId);
			if (endBookData != null)
			{
				foreach (CulAssistCharData @char in endBookData.Chars)
				{
					_assistChars.set_Item(@char.id, true);
					_assistCharList.Add(@char);
				}
			}
		}
		void Init_Runtime()
		{
			int activityID = _activityID;
			if (!AzurWorld.scenarioManager.GlobalData.TryGetStartingId(activityID, out var startingId))
			{
				MJLog.LogError("结算协助角色初始化失败，活动{0}缺少当前开局数据", activityID);
				return;
			}
			List<int> list = new List<int>();
			TDGameEventsCulStarting data = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData(startingId);
			if (data != null)
			{
				if (data.systemId != activityID)
				{
					return;
				}
				List<int> lockCharacter = data.lockCharacter;
				if (lockCharacter != null)
				{
					list.AddRange(lockCharacter);
				}
			}
			_assistChars.Clear();
			_assistCharList.Clear();
			foreach (KeyValuePair<int, CulAssistCharData> assistCharDatum in AzurWorld.scenarioManager.RuntimeData.assistCharData)
			{
				int key = assistCharDatum.Key;
				int value = assistCharDatum.Value.value;
				int level = assistCharDatum.Value.level;
				bool isBondTrain = assistCharDatum.Value.isBondTrain;
				_assistChars.set_Item(key, true);
				_assistCharList.Add(new CulAssistCharData
				{
					id = key,
					value = value,
					level = level,
					isBondTrain = isBondTrain
				});
			}
		}
	}

	private void InitData_EndCfg()
	{
		_endId = 0;
		switch (_infoType)
		{
		case PageScenarioSettlementEndingOption.EndInfoType.Runtime:
			Init_RuntimeSettlement();
			break;
		case PageScenarioSettlementEndingOption.EndInfoType.EndBook:
			Init_EndBook();
			break;
		default:
			Init_RuntimeSettlement();
			break;
		}
		void Init_EndBook()
		{
			_endId = _uiOp.EndBookId;
			_cfgDataEnd = TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetData(_endId);
			if (_cfgDataEnd == null || _cfgDataEnd.systemId != _activityID)
			{
				MJLog.LogError("PageScenarioSettlementEnding: end config not found, ID:{0}", _endId);
			}
		}
		void Init_RuntimeSettlement()
		{
			foreach (KeyValuePair<int, TDGameEventsCulEnd> item in TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetInstance())
			{
				if (item.Value.systemId == _activityID)
				{
					int difficult = AzurWorld.scenarioManager.RuntimeData.Difficult;
					item.Value.trial.TryGetValue(difficult, out var value);
					if (value == AzurWorld.scenarioManager.RuntimeData.LastTrialID)
					{
						_endId = item.Value.endingId;
						break;
					}
				}
			}
			_cfgDataEnd = TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetData(_endId);
		}
	}

	private void InitView()
	{
		m_goEndless.Value = _canGoEndless;
		m_tableChar.Count = _assistChars.Count;
		m_listAttr.Count = _attrIds.Count;
		m_listTrialInfo.Count = _trialInfos.Count;
		if (_cfgDataEnd != null && _cfgDataEnd.systemId == _activityID && _cfgDataEnd.endingName != null && _cfgDataEnd.endingName.value.Length > 1)
		{
			m_txtEndingName.Value = _cfgDataEnd.endingName.value.Substring(0, 1);
			m_txtEndingName2.Value = _cfgDataEnd.endingName.value.Substring(1, _cfgDataEnd.endingName.value.Length - 1);
		}
		if (_cfgDataEnd != null && _cfgDataEnd.systemId == _activityID)
		{
			m_txtEndingDesc.Value = _cfgDataEnd.endingDesc?.value;
		}
		m_goBtns.Value = _infoType == PageScenarioSettlementEndingOption.EndInfoType.Runtime && AzurWorld.scenarioManager.RuntimeData.PlayDone;
		m_imgLevel.Value = GetImgByLevel(_level);
		m_goEmptyLayoutD.Value = _level == 2;
		m_goEmptyLayoutSs.Value = _level == 7;
		m_txtScore.Value = _score.ToString();
		m_goMaxScore.Value = _isMaxScore;
		if (ResolutionUtility.CheckSuperWidthScreen())
		{
			m_goBgK.Value = true;
			m_goBgN.Value = false;
		}
		else
		{
			m_goBgK.Value = false;
			m_goBgN.Value = true;
		}
	}

	private void OnClick_Quit()
	{
		CloseHandle();
	}

	private void OnClick_GoEndless()
	{
		if (!_canGoEndless)
		{
			LuaShitManager.FlyMsgManager.DoFunc<string, string>("showNormalMsg", TDWordsTable.Get("settlement_not_enough_points"));
		}
		else
		{
			GotoSaveEndless();
		}
	}

	private void ListHandle_TrialInfo(GameObject go, int index, bool arg2, CellScenarioTrialSettlementScore cell)
	{
		if (index >= 0 && index < _trialInfos.Count)
		{
			cell.Init(_activityID, index + 1, _trialInfos.get_Item(index));
		}
	}

	private void ListHandle_Attr(GameObject go, int index, bool arg2, CellScenarioActorAttr cell)
	{
		if (index >= 0 && index < _attrIds.Count)
		{
			int num = _attrIds.Keys.ToList().get_Item(index);
			int value = _attrIds.get_Item(num);
			cell.Init(num, value, refresh: false, index == _attrIds.Count - 1, 1);
		}
	}

	private void ListHandle_Char(GameObject go, int index, bool arg2, CellTrainHelpEnd cell)
	{
		if (index >= 0 && index < _assistCharList.Count)
		{
			cell.SetHeroAssistEnding(_assistCharList.get_Item(index));
		}
	}

	private void GotoSaveEndless()
	{
		AzurWorld.scenarioManager.Dispatch(EScenarioEvent.VCGoSaveEndless);
	}

	private void RefreshCanEndless()
	{
		if (_infoType != PageScenarioSettlementEndingOption.EndInfoType.Runtime || !AzurWorld.scenarioManager.RuntimeData.PlayDone)
		{
			_canGoEndless = false;
			return;
		}
		TDGameEventsCul data = TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(_activityID);
		if (data == null)
		{
			_canGoEndless = false;
			return;
		}
		int endless = data.endless;
		ulong finalScore = AzurWorld.scenarioManager.RuntimeData.FinalScore;
		int num = 0;
		foreach (KeyValuePair<int, TDGameEventsCulFinalrecord> item in TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance())
		{
			if (_activityID == item.Value.activityid)
			{
				int needScore = item.Value.needScore;
				int rating = item.Value.rating;
				if (finalScore >= (ulong)needScore && rating > num)
				{
					num = rating;
				}
			}
		}
		_canGoEndless = num >= endless;
	}

	private void RefreshIsMaxScore()
	{
		_isMaxScore = false;
		if (_infoType == PageScenarioSettlementEndingOption.EndInfoType.Runtime)
		{
			EndBookSave highestEnding = AzurWorld.scenarioManager.GlobalData.GetHighestEnding(_activityID);
			_isMaxScore = highestEnding == null || highestEnding.HistoryTopRating < _score;
		}
	}

	private void CloseHandle()
	{
		UIManager.Close(name);
	}

	private string GetImgByLevel(int level)
	{
		TDGameEventsCulFinalrecord data = TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetData(_activityID, level);
		if (data != null)
		{
			string[] resource = data.resource;
			if (resource != null && resource.Length != 0)
			{
				return resource[0];
			}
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

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(CloseHandle);
	}
}
