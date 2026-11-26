using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioEndlessTrialSave")]
public class PageScenarioEndlessTrialSave : Page, ITopBarRefreshable, IEscSystem, IUISystem
{
	protected const string BTN_SKILL_ENTER = "btn_skillEnter";

	protected const string IMG_RANK = "img_rank";

	protected const string LIST_END = "list_end";

	protected const string TAB_ID = "tab_id";

	protected const string TAB_ON_SELECT = "tab_onSelect";

	protected const string LIST_ATTR = "list_attr";

	protected const string BTN_ENTER = "btn_enter";

	protected const string TXT_NUM = "txt_num";

	protected const string LIST_INDEX_POINT = "list_indexPoint";

	protected const string TAB_INDEX_POINT_ID = "tab_indexPointId";

	protected const string TAB_INDEX_POINT_SELECT = "tab_indexPointSelect";

	protected const string GO_SAVE_BTNS = "go_saveBtns";

	protected const string BTN_GIVEUP = "btn_giveup";

	protected const string BTN_SAVE = "btn_save";

	protected const string TXT_GIVEUP = "txt_giveup";

	protected const string TXT_SAVE = "txt_save";

	protected const string GO_SAVE_TIP = "go_saveTip";

	protected const string GO_SS_ONEMPTY = "go_ssOnempty";

	protected LButtonBinderWrap<UnityAction> m_btnSkillEnter;

	protected LImageBinderWrap<string> m_imgRank;

	protected LListBinderModuleWrap<CellScenarioEndSimple> m_listEnd;

	protected LTabGroupBinderWrapInt m_tabId;

	protected LTabGroupBinderWrap<UnityAction<int>> m_tabOnSelect;

	protected LListBinderModuleWrap<CellScenarioActorAttr> m_listAttr;

	protected LButtonBinderWrap<UnityAction> m_btnEnter;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LListBinderModuleWrap<CellScenarioEndlessTrialSaveIndex> m_listIndexPoint;

	protected LTabGroupBinderWrapInt m_tabIndexPointId;

	protected LTabGroupBinderWrap<UnityAction<int>> m_tabIndexPointSelect;

	protected GameObjectBinderWrapBool m_goSaveBtns;

	protected LButtonBinderWrap<UnityAction> m_btnGiveup;

	protected LButtonBinderWrap<UnityAction> m_btnSave;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGiveup;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSave;

	protected GameObjectBinderWrapBool m_goSaveTip;

	protected GameObjectBinderWrapBool m_goSsOnempty;

	protected const string RECT_ATTR_INFOS_ROOT = "rect_attrInfosRoot";

	protected const string LIST_ENDS_SELECTOR = "list_endsSelector";

	protected const string ANIM_ATTR_INFOS_ROOT = "anim_attrInfosRoot";

	protected RectTransform m_rectAttrInfosRoot;

	protected HorizontalCenterSelector m_listEndsSelector;

	protected Animation m_animAttrInfosRoot;

	private int _curUsingSaveId;

	private Dictionary<int, ScenarioEndlessSave> _saves;

	private List<int> _archiveIds = new List<int>();

	private List<int> _attributeIds = new List<int>();

	private int _curShowSaveId;

	private bool _forSave;

	private int _selectedSaveId;

	private bool _endSelectorInited;

	private bool _isApplyingSelection;

	private bool _cellAnimationLocked;

	private readonly Dictionary<int, string> _waitingAnimation = new Dictionary<int, string>();

	private bool _hasHiddenOnce;

	private const string INFO_OUT_ANIM_NAME = "anim_scenario_endlesstrial_save_info_out";

	private const string INFO_CHANGE_ANIM_NAME = "anim_scenario_endlesstrial_save_info_change";

	private const string INFO_IN_ANIM_NAME = "anim_scenario_endlesstrial_save_info_in";

	private const float INFO_CHANGE_DELAY = 0.5f;

	private const float ATTR_CELL_IN_INTERVAL = 0.066f;

	private const int SS_RATING = 7;

	private int _infoSwitchVersion;

	private RectTransform _followRankRoot;

	private bool _followAttrInfos;

	private bool _hasExitSaveMode;

	private const string SAVE_AREA_NAME = "SaveArea";

	private Action _onInputInitFinishedHandler;

	private static string EndlessInfoPageName
	{
		get
		{
			if (AzurWorld.scenarioManager.GlobalData.CurSelectionID != 60002)
			{
				return "PageScenarioEndlessInfo";
			}
			return "PageScenarioEndlessInfo_Qiandai";
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectAttrInfosRoot = bind.GetComponent<RectTransform>("rect_attrInfosRoot");
		m_listEndsSelector = bind.GetComponent<HorizontalCenterSelector>("list_endsSelector");
		m_animAttrInfosRoot = bind.GetComponent<Animation>("anim_attrInfosRoot");
		m_btnSkillEnter = new LButtonBinderWrap<UnityAction>("btn_skillEnter", bind);
		m_imgRank = new LImageBinderWrap<string>("img_rank", bind);
		m_listEnd = new LListBinderModuleWrap<CellScenarioEndSimple>("list_end", bind, this);
		m_tabId = new LTabGroupBinderWrapInt("tab_id", bind);
		m_tabOnSelect = new LTabGroupBinderWrap<UnityAction<int>>("tab_onSelect", bind);
		m_listAttr = new LListBinderModuleWrap<CellScenarioActorAttr>("list_attr", bind, this);
		m_btnEnter = new LButtonBinderWrap<UnityAction>("btn_enter", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_listIndexPoint = new LListBinderModuleWrap<CellScenarioEndlessTrialSaveIndex>("list_indexPoint", bind, this);
		m_tabIndexPointId = new LTabGroupBinderWrapInt("tab_indexPointId", bind);
		m_tabIndexPointSelect = new LTabGroupBinderWrap<UnityAction<int>>("tab_indexPointSelect", bind);
		m_goSaveBtns = new GameObjectBinderWrapBool("go_saveBtns", bind);
		m_btnGiveup = new LButtonBinderWrap<UnityAction>("btn_giveup", bind);
		m_btnSave = new LButtonBinderWrap<UnityAction>("btn_save", bind);
		m_txtGiveup = new LTextMeshProUGUIBinderWrap<string>("txt_giveup", bind);
		m_txtSave = new LTextMeshProUGUIBinderWrap<string>("txt_save", bind);
		m_goSaveTip = new GameObjectBinderWrapBool("go_saveTip", bind);
		m_goSsOnempty = new GameObjectBinderWrapBool("go_ssOnempty", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listEnd.Dispose();
		m_listAttr.Dispose();
		m_listIndexPoint.Dispose();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (!(options is PageScenarioEndlessTrialSaveOptions op))
		{
			return;
		}
		ApplyOptions(op);
		if (bind != null)
		{
			m_goSaveTip.Value = _forSave;
			m_goSaveBtns.Value = _forSave;
			if (_selectedSaveId > 0 && _saves != null && _saves.ContainsKey(_selectedSaveId))
			{
				ApplyShowSaveId(_selectedSaveId, updateEndTab: true, updatePointTab: true, updateSelector: true, selectorAnimated: false);
			}
		}
	}

	public override void Created()
	{
		if (options is PageScenarioEndlessTrialSaveOptions op)
		{
			ApplyOptions(op);
		}
		m_listEnd.SetOnAddAction(ListHandle_Ends);
		m_listAttr.SetOnAddAction(ListHandle_Attr);
		m_listIndexPoint.SetOnAddAction(ListHandle_IndexPoint);
		m_btnSkillEnter.Add = OnClick_SkillEnter;
		m_tabOnSelect.Add = Tab_EndSelect;
		m_btnEnter.Add = Btn_EnterTrail;
		m_tabIndexPointSelect.Add = Tab_IndexSelect;
		m_btnGiveup.Add = Btn_GiveupSave;
		m_btnSave.Add = Btn_SaveTrial;
		InitEndSelectorIfNeeded();
		m_txtGiveup.Value = TDWordsTable.GetValue("ui_common_save_giveup");
		m_txtSave.Value = TDWordsTable.GetValue("ui_common_save_cover");
		m_goSaveTip.Value = _forSave;
		if (AzurWorld.scenarioManager.EndlessTrial.Data.ScenarioSaves.TryGetValue(AzurWorld.scenarioManager.GlobalData.CurSelectionID, out var value))
		{
			_saves = value.ArchiveDic;
		}
		if (_saves != null)
		{
			foreach (KeyValuePair<int, ScenarioEndlessSave> safe in _saves)
			{
				_archiveIds.Add(safe.Key);
			}
			if (_archiveIds.Count > 0)
			{
				_curUsingSaveId = ((_archiveIds.Count > 0) ? _archiveIds.get_Item(0) : 0);
				_curShowSaveId = ((_archiveIds.Count > 0) ? _archiveIds.get_Item(0) : 0);
				if (_selectedSaveId > 0 && _saves.ContainsKey(_selectedSaveId))
				{
					_curUsingSaveId = _selectedSaveId;
					_curShowSaveId = _selectedSaveId;
				}
				m_listEnd.Count = _archiveIds.Count;
				m_listIndexPoint.Count = _archiveIds.Count;
				m_tabId.Value = _curShowSaveId;
				m_tabIndexPointId.Value = _curShowSaveId;
				SetPointShow(_curShowSaveId);
				if (m_listEndsSelector != null)
				{
					m_listEndsSelector.RefreshItems(keepSelected: false, centerImmediately: true);
					if (_selectedSaveId > 0 && _saves.ContainsKey(_selectedSaveId))
					{
						ApplyShowSaveId(_selectedSaveId, updateEndTab: true, updatePointTab: true, updateSelector: true, selectorAnimated: false);
					}
					else
					{
						SyncEndSelectorToCurrentShowId(animated: false);
					}
				}
				ReparentAttrInfosToCurrentCell();
				RefreshCurData();
				SetCellRankRoot();
				PlayAllCellInAnimations(isIn: true);
			}
			else
			{
				m_tabId.Value = 0;
				m_tabIndexPointId.Value = 0;
			}
		}
		else
		{
			m_tabId.Value = 0;
			m_tabIndexPointId.Value = 0;
		}
		foreach (KeyValuePair<int, TDGameEventsCulAttr> item in TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance())
		{
			_attributeIds.Add(item.Key);
		}
		m_goSaveBtns.Value = _forSave;
		SubscribeInputAreaState();
		bool isMobilePlatformForUI = AppConfigManager.IsMobilePlatformForUI;
		m_listEndsSelector.Spacing = (isMobilePlatformForUI ? 45f : 123f);
	}

	private void ApplyOptions(PageScenarioEndlessTrialSaveOptions op)
	{
		_forSave = op.ForSave;
		_selectedSaveId = op.SelectedSaveId;
	}

	public override void OnHide()
	{
		base.OnHide();
		_hasHiddenOnce = true;
		ClearCellAnimationLock(resample: true);
	}

	public override void OnShow()
	{
		base.OnShow();
		ReparentAttrInfosToCurrentCell();
		PlayInfoRootAnimation("anim_scenario_endlesstrial_save_info_in");
		PlayAttrCellsInAnimations(++_infoSwitchVersion);
		if (_hasHiddenOnce)
		{
			PlayAllCellInAnimations(isIn: false);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		UnsubscribeInputAreaState();
		ClearCellAnimationLock(resample: false);
		UnInitEndSelector();
		UIManager.Close(EndlessInfoPageName);
		if (_hasExitSaveMode)
		{
			UIManager.Open<PageActivityScenarioMain>();
		}
	}

	private void RefreshForSave(bool forSave)
	{
		_forSave = forSave;
		m_goSaveTip.Value = forSave;
		m_goSaveBtns.Value = forSave;
	}

	private void SubscribeInputAreaState()
	{
		if (!(inputActionBinding == null))
		{
			if (_onInputInitFinishedHandler == null)
			{
				_onInputInitFinishedHandler = ApplyInputAreaState;
			}
			inputActionBinding.OnInitFinished -= _onInputInitFinishedHandler;
			inputActionBinding.OnInitFinished += _onInputInitFinishedHandler;
		}
	}

	private void UnsubscribeInputAreaState()
	{
		if (!(inputActionBinding == null) && _onInputInitFinishedHandler != null)
		{
			inputActionBinding.OnInitFinished -= _onInputInitFinishedHandler;
		}
	}

	private void ApplyInputAreaState()
	{
		if (_forSave)
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "SaveArea", isReplace: false, -1, -1, isPop: false, ignoreSwitchCheck: true);
		}
	}

	private void PopSaveInputArea()
	{
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, "SaveArea", isReplace: false, -1, -1, isPop: true);
	}

	private void RefreshCurData()
	{
		if (_saves != null && _saves.TryGetValue(_curShowSaveId, out var value) && TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetData(value.EndingId) != null)
		{
			int rank = value.GetRank();
			int activityId = value.ActivityId;
			m_imgRank.Value = GetImgByLevel(activityId, rank);
			m_goSsOnempty.Value = IsSSRank(activityId, rank);
			m_txtNum.Value = value.FinalScore.ToString();
			m_listAttr.Count = value.Attributes.Count;
		}
	}

	private void ListHandle_Attr(GameObject go, int index, bool isReload, CellScenarioActorAttr cell)
	{
		if (_saves != null && _saves.TryGetValue(_curShowSaveId, out var value) && index >= 0 && index < value.Attributes.Count)
		{
			int iD = value.Attributes.get_Item(index).ID;
			int value2 = value.AttributeDic.get_Item(iD).Value;
			cell.Init(iD, value2, refresh: false, isLast: true, 1);
		}
	}

	private void ListHandle_Ends(GameObject go, int index, bool isReload, CellScenarioEndSimple cell)
	{
		if (index >= 0 && index < _archiveIds.Count)
		{
			int id = _archiveIds.get_Item(index);
			cell.OneShotAnimationEnd = OnCellOneShotAnimationEnd;
			cell.SetID(id, _curUsingSaveId);
			float cellSelectProgress = GetCellSelectProgress(index);
			cell.SetSelectProgress(cellSelectProgress, force: true);
		}
	}

	private void ListHandle_IndexPoint(GameObject go, int index, bool arg2, CellScenarioEndlessTrialSaveIndex cell)
	{
		if (index >= 0 && index < _archiveIds.Count)
		{
			int data = _archiveIds.get_Item(index);
			cell.SetData(data);
		}
	}

	private void Tab_EndSelect(int id)
	{
		StartSelectPresentation(id, setTab: true, setPoint: false);
	}

	private void Tab_IndexSelect(int id)
	{
		StartSelectPresentation(id, setTab: false, setPoint: false);
	}

	private void Btn_EnterTrail()
	{
		_curUsingSaveId = _curShowSaveId;
		foreach (CellScenarioEndSimple item in m_listEnd.ModuleTable)
		{
			item.SetCurTipId(_curUsingSaveId);
		}
		if (_saves != null && _saves.ContainsKey(_curUsingSaveId))
		{
			PageScenarioEndlessInfoOption pageScenarioEndlessInfoOption = new PageScenarioEndlessInfoOption();
			pageScenarioEndlessInfoOption.saveId = _curUsingSaveId;
			pageScenarioEndlessInfoOption.returnToActivityMainOnClose = false;
			UIManager.Open(EndlessInfoPageName, pageScenarioEndlessInfoOption);
		}
	}

	private void Btn_SaveTrial()
	{
		if (!_hasExitSaveMode)
		{
			AzurWorld.scenarioManager.Dispatch(EScenarioEvent.VCSaveEndless, VarList.Get() < _curShowSaveId < name);
		}
	}

	private void Btn_GiveupSave()
	{
		if (!_hasExitSaveMode)
		{
			_hasExitSaveMode = true;
			AzurWorld.scenarioManager.Dispatch(EScenarioEvent.VCSaveEndless);
			RefreshForSave(forSave: false);
			PopSaveInputArea();
		}
	}

	private void OnClick_SkillEnter()
	{
		PageScenarioSkillTreeOptions pageScenarioSkillTreeOptions = ClassManager.Get<PageScenarioSkillTreeOptions>();
		pageScenarioSkillTreeOptions.SaveId = _curShowSaveId;
		pageScenarioSkillTreeOptions.ActivityId = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		switch (AzurWorld.scenarioManager.GlobalData.CurSelectionID)
		{
		case 60001:
			UIManager.Open<PageScenarioSkillTree>(pageScenarioSkillTreeOptions);
			break;
		case 60002:
			UIManager.Open<PageScenarioSkillTree_Qiandai>(pageScenarioSkillTreeOptions);
			break;
		}
	}

	private void PlayAllCellInAnimations(bool isIn)
	{
		if (_archiveIds == null || _archiveIds.Count == 0)
		{
			return;
		}
		BeginCellAnimationLock();
		int archiveIndexBySaveId = GetArchiveIndexBySaveId(_curShowSaveId);
		for (int i = 0; i < _archiveIds.Count; i++)
		{
			if (!m_listEnd.ModuleTable.TryGetCell(i, out var cell))
			{
				continue;
			}
			int id = _archiveIds.get_Item(i);
			float cellSelectProgress = GetCellSelectProgress(i);
			cell.SetSelectProgress(cellSelectProgress, force: true);
			int num;
			string text;
			if (!isIn)
			{
				num = ((archiveIndexBySaveId == i) ? 1 : 0);
				if (num != 0)
				{
					text = "anim_scenario_endlesstrial_save_cell_endsimple_show";
					goto IL_007a;
				}
			}
			else
			{
				num = 0;
			}
			text = "anim_scenario_endlesstrial_save_cell_endsimple_in";
			goto IL_007a;
			IL_007a:
			string animName = text;
			AddWaitingAnimation(id, animName);
			if (!((num != 0) ? cell.PlayShowAnimation() : cell.PlayInAnimation()))
			{
				RemoveWaitingAnimation(id, animName);
			}
		}
		if (_waitingAnimation.Count <= 0)
		{
			FinishCellAnimationLock(resample: true);
		}
	}

	private void BeginCellAnimationLock()
	{
		ClearCellAnimationLock(resample: false);
		_cellAnimationLocked = true;
		_waitingAnimation.Clear();
		if (m_listEndsSelector != null)
		{
			m_listEndsSelector.SetInteractionEnabled(enabled: false);
		}
	}

	private void AddWaitingAnimation(int id, string animName)
	{
		if (id > 0 && !string.IsNullOrEmpty(animName))
		{
			_waitingAnimation.set_Item(id, animName);
		}
	}

	private bool RemoveWaitingAnimation(int id, string animName)
	{
		if (id <= 0)
		{
			return false;
		}
		if (string.IsNullOrEmpty(animName))
		{
			return false;
		}
		if (!_waitingAnimation.TryGetValue(id, out var value))
		{
			return false;
		}
		if (value != animName)
		{
			return false;
		}
		return _waitingAnimation.Remove(id);
	}

	private void OnCellOneShotAnimationEnd(int id, string animName)
	{
		if (_cellAnimationLocked && RemoveWaitingAnimation(id, animName) && _waitingAnimation.Count <= 0)
		{
			FinishCellAnimationLock(resample: true);
		}
	}

	private void FinishCellAnimationLock(bool resample)
	{
		if (resample)
		{
			ResampleAllCellSelectProgress();
		}
		_waitingAnimation.Clear();
		_cellAnimationLocked = false;
		if (m_listEndsSelector != null)
		{
			m_listEndsSelector.SetInteractionEnabled(enabled: true, stopMotion: false);
		}
	}

	private void ClearCellAnimationLock(bool resample)
	{
		if (resample)
		{
			ResampleAllCellSelectProgress();
		}
		_waitingAnimation.Clear();
		_cellAnimationLocked = false;
		if (m_listEndsSelector != null)
		{
			m_listEndsSelector.SetInteractionEnabled(enabled: true, stopMotion: false);
		}
	}

	private void ResampleAllCellSelectProgress()
	{
		if (_archiveIds == null || _archiveIds.Count == 0)
		{
			return;
		}
		for (int i = 0; i < _archiveIds.Count; i++)
		{
			if (m_listEnd.ModuleTable.TryGetCell(i, out var cell))
			{
				float cellSelectProgress = GetCellSelectProgress(i);
				cell.SetSelectProgress(cellSelectProgress, force: true);
			}
		}
	}

	private float GetCellSelectProgress(int index)
	{
		if (index < 0 || index >= _archiveIds.Count)
		{
			return 0f;
		}
		if (m_listEndsSelector != null && index >= 0 && index < m_listEndsSelector.ItemCount)
		{
			return m_listEndsSelector.GetAnimationProgress(index);
		}
		if (_archiveIds.get_Item(index) != _curShowSaveId)
		{
			return 0f;
		}
		return 1f;
	}

	private void InitEndSelectorIfNeeded()
	{
		if (!_endSelectorInited && !(m_listEndsSelector == null))
		{
			m_listEndsSelector.OnSelectedIndexUpdate += OnEndSelectorIndexUpdate;
			m_listEndsSelector.OnSelectedIndexConfirmed += OnEndSelectorIndexConfirmed;
			m_listEndsSelector.OnItemAnimationProgress += OnEndSelectorItemAnimationProgress;
			_endSelectorInited = true;
		}
	}

	private void UnInitEndSelector()
	{
		if (_endSelectorInited)
		{
			if (m_listEndsSelector != null)
			{
				m_listEndsSelector.OnSelectedIndexUpdate -= OnEndSelectorIndexUpdate;
				m_listEndsSelector.OnSelectedIndexConfirmed -= OnEndSelectorIndexConfirmed;
				m_listEndsSelector.OnItemAnimationProgress -= OnEndSelectorItemAnimationProgress;
			}
			_endSelectorInited = false;
		}
	}

	private int GetArchiveIndexBySaveId(int saveId)
	{
		return _archiveIds.IndexOf(saveId);
	}

	private int GetSaveIdByArchiveIndex(int index)
	{
		if (index < 0 || index >= _archiveIds.Count)
		{
			return 0;
		}
		return _archiveIds.get_Item(index);
	}

	private void OnEndSelectorIndexUpdate(int index)
	{
		if (!_cellAnimationLocked && index >= 0 && index < _archiveIds.Count)
		{
			int saveIdByArchiveIndex = GetSaveIdByArchiveIndex(index);
			ApplyShowSaveId(saveIdByArchiveIndex, updateEndTab: true, updatePointTab: true, updateSelector: false, selectorAnimated: false);
		}
	}

	private void OnEndSelectorIndexConfirmed(int index)
	{
		if (!_cellAnimationLocked && index >= 0 && index < _archiveIds.Count)
		{
			int saveIdByArchiveIndex = GetSaveIdByArchiveIndex(index);
			ApplyShowSaveId(saveIdByArchiveIndex, updateEndTab: true, updatePointTab: true, updateSelector: false, selectorAnimated: false);
		}
	}

	private void OnEndSelectorItemAnimationProgress(int index, float progress)
	{
		if (!_cellAnimationLocked && index >= 0 && index < m_listEnd.Count && m_listEnd.ModuleTable.TryGetCell(index, out var cell))
		{
			cell.SetSelectProgress(progress);
		}
	}

	private void SyncEndSelectorToCurrentShowId(bool animated)
	{
		if (!(m_listEndsSelector == null))
		{
			int archiveIndexBySaveId = GetArchiveIndexBySaveId(_curShowSaveId);
			if (archiveIndexBySaveId >= 0)
			{
				m_listEndsSelector.Select(archiveIndexBySaveId, animated);
			}
		}
	}

	private void StartSelectPresentation(int saveId, bool setTab, bool setPoint)
	{
		if (_isApplyingSelection)
		{
			m_tabId.Value = _curShowSaveId;
			m_tabIndexPointId.Value = _curShowSaveId;
		}
		else if (_cellAnimationLocked)
		{
			m_tabId.Value = _curShowSaveId;
			m_tabIndexPointId.Value = _curShowSaveId;
		}
		else
		{
			if (_saves == null || !_saves.ContainsKey(saveId))
			{
				return;
			}
			int archiveIndexBySaveId = GetArchiveIndexBySaveId(saveId);
			if (archiveIndexBySaveId >= 0)
			{
				if (_curShowSaveId == saveId)
				{
					SyncEndSelectorToCurrentShowId(animated: true);
				}
				else if (m_listEndsSelector != null)
				{
					m_listEndsSelector.Select(archiveIndexBySaveId, animated: true);
				}
				else
				{
					ApplyShowSaveId(saveId, updateEndTab: true, updatePointTab: true, updateSelector: false, selectorAnimated: false);
				}
			}
		}
	}

	private void ApplyShowSaveId(int saveId, bool updateEndTab, bool updatePointTab, bool updateSelector, bool selectorAnimated)
	{
		if (_cellAnimationLocked || _isApplyingSelection || _saves == null || !_saves.ContainsKey(saveId))
		{
			return;
		}
		if (_curShowSaveId == saveId)
		{
			if (updateSelector)
			{
				SyncEndSelectorToCurrentShowId(selectorAnimated);
			}
			return;
		}
		_isApplyingSelection = true;
		_curShowSaveId = saveId;
		m_tabId.Value = _curShowSaveId;
		m_tabIndexPointId.Value = _curShowSaveId;
		if (updateEndTab)
		{
			m_tabId.Value = saveId;
		}
		if (updatePointTab)
		{
			SetPointShow(saveId);
		}
		if (updateSelector)
		{
			SyncEndSelectorToCurrentShowId(selectorAnimated);
		}
		PlayInfoSwitchAnimation();
		_isApplyingSelection = false;
	}

	protected virtual string GetImgByLevel(int activityId, int level)
	{
		TDGameEventsCulFinalrecord data = TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetData(activityId, level);
		if (data != null && data.resource != null && data.resource.Length != 0)
		{
			return data.resource[0];
		}
		return "";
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

	private void SetPointShow(int id)
	{
		foreach (CellScenarioEndlessTrialSaveIndex item in m_listIndexPoint.ModuleTable)
		{
			item.RefreshShow(item.GetId == id);
		}
	}

	private void PlayInfoSwitchAnimation()
	{
		int version = ++_infoSwitchVersion;
		SetCellRankRoot();
		PlayInfoRootAnimation("anim_scenario_endlesstrial_save_info_out");
		ReparentAttrInfosToCurrentCell();
		RefreshCurData();
		PlayAttrCellsInAnimations(version);
		PlayInfoRootAnimation("anim_scenario_endlesstrial_save_info_change");
	}

	private void SetCellRankRoot()
	{
		int num = ((m_listEndsSelector != null) ? m_listEndsSelector.SelectedIndex : GetArchiveIndexBySaveId(_curShowSaveId));
		for (int i = 0; i < _archiveIds.Count; i++)
		{
			if (m_listEnd.ModuleTable.TryGetCell(i, out var cell))
			{
				bool rankRoot = i != num;
				cell.SetRankRoot(rankRoot);
			}
		}
	}

	private void PlayInfoRootAnimation(string animName)
	{
		if (!(m_animAttrInfosRoot == null) && !string.IsNullOrEmpty(animName))
		{
			AnimationState animationState = m_animAttrInfosRoot.get_Item(animName);
			if (animationState == null)
			{
				MJLog.LogError("PageScenarioEndlessTrialSave 找不到动画: {0}", animName);
				return;
			}
			m_animAttrInfosRoot.Stop();
			animationState.enabled = true;
			animationState.weight = 1f;
			animationState.speed = 1f;
			animationState.normalizedTime = 0f;
			animationState.wrapMode = WrapMode.Once;
			m_animAttrInfosRoot.Play(animName);
			m_animAttrInfosRoot.Sample();
		}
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
			if (m_listAttr.ModuleTable.TryGetCell(attrIndex, out var cell))
			{
				cell.PlayHideAnim();
			}
			if (i == 0)
			{
				cell.PlayShowAnim();
				continue;
			}
			TimerMgr.instance.Once((float time) =>
			{
				if (version == _infoSwitchVersion && m_listAttr.Count != 0 && attrIndex >= 0 && attrIndex < m_listAttr.Count)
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

	private bool TryGetEndCellBySaveId(int saveId, out CellScenarioEndSimple cell)
	{
		cell = null;
		int archiveIndexBySaveId = GetArchiveIndexBySaveId(saveId);
		if (archiveIndexBySaveId < 0)
		{
			return false;
		}
		return m_listEnd.ModuleTable.TryGetCell(archiveIndexBySaveId, out cell);
	}

	private void ReparentAttrInfosToCurrentCell()
	{
		if (!(m_rectAttrInfosRoot == null) && TryGetEndCellBySaveId(_curShowSaveId, out var cell) && cell != null && !(cell.RankRoot == null) && !(m_rectAttrInfosRoot.parent == cell.RankRoot))
		{
			m_rectAttrInfosRoot.SetParent(cell.RankRoot, worldPositionStays: false);
			m_rectAttrInfosRoot.anchoredPosition = Vector2.zero;
		}
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.setTopBarCloseFunc(CloseFunc);
	}

	public void OnEsc()
	{
		CloseFunc();
	}

	private void CloseFunc()
	{
		if (_forSave && !_hasExitSaveMode)
		{
			RefreshForSave(forSave: false);
			PopSaveInputArea();
			_hasExitSaveMode = true;
			AzurWorld.scenarioManager.Dispatch(EScenarioEvent.VCSaveEndless);
		}
		else
		{
			UIManager.Close(name);
		}
	}

	public override bool GamepadEsc()
	{
		if (!InputManager.IsEnableGamePad)
		{
			return false;
		}
		if (_forSave && !_hasExitSaveMode)
		{
			Btn_GiveupSave();
			return true;
		}
		return UIPageAreaStateMachine.instance.OnPageEsc(name);
	}
}
