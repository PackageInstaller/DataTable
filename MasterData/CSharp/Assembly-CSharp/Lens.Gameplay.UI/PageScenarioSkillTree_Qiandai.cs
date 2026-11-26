using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Azur.Gameplay;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Scenario;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageScenarioSkillTree_Qiandai")]
public class PageScenarioSkillTree_Qiandai : PageScenarioSkillTreeBase
{
	private enum EFoldState
	{
		PCFold,
		Unfold,
		MobileFold
	}

	protected const string COLOR_LAB_TXT = "color_labTxt";

	protected const string TXT_LAB = "txt_lab";

	protected const string COLOR_LINE_L = "color_line_l";

	protected const string COLOR_LINE_R = "color_line_r";

	protected const string ATTRIBUTE_1 = "attribute_1";

	protected const string ATTRIBUTE_2 = "attribute_2";

	protected const string ATTRIBUTE_3 = "attribute_3";

	protected const string ATTRIBUTE_4 = "attribute_4";

	protected const string ATTRIBUTE_1_ALT = "attribute_1_alt";

	protected const string ATTRIBUTE_2_ALT = "attribute_2_alt";

	protected const string ATTRIBUTE_3_ALT = "attribute_3_alt";

	protected const string ATTRIBUTE_4_ALT = "attribute_4_alt";

	protected const string TXT_RANK_VALUE_1 = "txt_rank_value_1";

	protected const string TXT_RANK_VALUE_2 = "txt_rank_value_2";

	protected const string TXT_RANK_VALUE_3 = "txt_rank_value_3";

	protected const string TXT_RANK_VALUE_4 = "txt_rank_value_4";

	protected const string TXT_RANK_VALUE_5 = "txt_rank_value_5";

	protected const string TXT_RANK_VALUE_6 = "txt_rank_value_6";

	protected const string TXT_RANK_VALUE_7 = "txt_rank_value_7";

	protected const string BTN_BG = "btn_bg";

	protected const string GO_INFO = "go_info";

	protected const string BTN_MAP_BG = "btn_mapBg";

	protected const string BTN_MAP_BG_ALT = "btn_mapBg2";

	protected const string TOGGLE_EXPAND = "toggle_expand";

	protected const string GO_TOGGLE = "go_toggle";

	protected const string TOGGLE_IS_ON = "toggle_isOn";

	protected LTextMeshProUGUIBinderWrapColor m_colorLabTxt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLab;

	protected LImageBinderWrapColor m_colorLineL;

	protected LImageBinderWrapColor m_colorLineR;

	protected UIBindingBinderWrap<CellSkillAttributeHead> m_attribute1;

	protected UIBindingBinderWrap<CellSkillAttributeHead> m_attribute2;

	protected UIBindingBinderWrap<CellSkillAttributeHead> m_attribute3;

	protected UIBindingBinderWrap<CellSkillAttributeHead> m_attribute4;

	protected UIBindingBinderWrap<CellSkillAttributeHead> m_attribute1_alt;

	protected UIBindingBinderWrap<CellSkillAttributeHead> m_attribute2_alt;

	protected UIBindingBinderWrap<CellSkillAttributeHead> m_attribute3_alt;

	protected UIBindingBinderWrap<CellSkillAttributeHead> m_attribute4_alt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankValue1;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankValue2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankValue3;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankValue4;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankValue5;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankValue6;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankValue7;

	protected LButtonBinderWrap<UnityAction> m_btnBg;

	protected GameObjectBinderWrapBool m_goInfo;

	protected LButtonBinderWrap<UnityAction> m_btnMapBg;

	protected LButtonBinderWrap<UnityAction> m_btnMapBgAlt;

	protected LToggleBinderWrap<UnityAction<bool>> m_toggleExpandValChange;

	protected GameObjectBinderWrapBool m_toggleActive;

	protected LToggleBinderWrapBool m_toggleIsOn;

	protected const string INFO_PANEL = "infoPanel";

	protected const string ANIM_INFO = "anim_info";

	protected const string SCROLL_SKILL_ROOT = "scroll_skillRoot";

	protected const string SCROLL_SKILL_ROOT_2 = "scroll_skillRoot2";

	protected const string STATE_FOLD = "state_fold";

	protected const string STATE_STARTING = "state_starting";

	protected const string MAP_ANIM = "map_anim";

	protected RectTransform m_infoPanel;

	protected Animation m_animInfo;

	protected LScrollView m_scrollSkillRoot;

	protected LScrollView m_scrollSkillRoot2;

	protected LUIStateController m_stateFold;

	protected LUIStateController m_stateStarting;

	protected Animation m_mapAnim;

	protected ModuleScenarioSkillPanel_Qiandai skillInfoPanel;

	protected CellScenarioSkillNodeBase m_lastSelectedNode;

	private ListComponent<CellScenarioSkillNode_Qiandai> cellSkills;

	private Dictionary<string, List<CellScenarioSkillNodeBase>> cellDict = new Dictionary<string, List<CellScenarioSkillNodeBase>>();

	private Tween m_scrollTween_1;

	private Tween m_scrollTween_2;

	private Tween m_scroll2Tween_1;

	private Tween m_scroll2Tween_2;

	private const float HEIGH_INFO = 240f;

	private const float HEIGHT_INFO_INITIAL_START = 120f;

	private const float INTERVAL_TWEEN = 0.5f;

	private bool m_isUnfolded;

	private int m_targetState = -1;

	private int m_cellLoadCounter;

	private bool m_isCellLoadFinished;

	private bool m_isOpened;

	private const double SkillInitializationBudgetMs = 20.0;

	private CancellationTokenSource m_skillInitializationCancellation;

	private WaitComponent m_skillInitializationWait;

	private bool m_skillsPrepared;

	private readonly List<(CellScenarioSkillNodeBase cell, int index)> m_pendingUnlockAnimations = new List<(CellScenarioSkillNodeBase, int)>();

	private readonly Dictionary<int, int> m_startingToState = new Dictionary<int, int>
	{
		{ 205, 1 },
		{ 202, 2 },
		{ 203, 0 },
		{ 204, 3 },
		{ 201, 4 }
	};

	private Dictionary<LScrollView, string> m_scrollView2RootName;

	protected override bool SkillsPrepared => m_skillsPrepared;

	protected override Animation InfoAnimation => m_animInfo;

	public override void BindComponent()
	{
		base.BindComponent();
		m_infoPanel = bind.GetComponent<RectTransform>("infoPanel");
		m_animInfo = bind.GetComponent<Animation>("anim_info");
		m_scrollSkillRoot = bind.GetComponent<LScrollView>("scroll_skillRoot");
		m_scrollSkillRoot2 = bind.GetComponent<LScrollView>("scroll_skillRoot2");
		m_stateFold = bind.GetComponent<LUIStateController>("state_fold");
		m_stateStarting = bind.GetComponent<LUIStateController>("state_starting");
		m_mapAnim = bind.GetComponent<Animation>("map_anim");
		m_colorLabTxt = new LTextMeshProUGUIBinderWrapColor("color_labTxt", bind);
		m_txtLab = new LTextMeshProUGUIBinderWrap<string>("txt_lab", bind);
		m_colorLineL = new LImageBinderWrapColor("color_line_l", bind);
		m_colorLineR = new LImageBinderWrapColor("color_line_r", bind);
		m_attribute1 = new UIBindingBinderWrap<CellSkillAttributeHead>("attribute_1", bind, this);
		m_attribute2 = new UIBindingBinderWrap<CellSkillAttributeHead>("attribute_2", bind, this);
		m_attribute3 = new UIBindingBinderWrap<CellSkillAttributeHead>("attribute_3", bind, this);
		m_attribute4 = new UIBindingBinderWrap<CellSkillAttributeHead>("attribute_4", bind, this);
		m_attribute1_alt = new UIBindingBinderWrap<CellSkillAttributeHead>("attribute_1_alt", bind, this);
		m_attribute2_alt = new UIBindingBinderWrap<CellSkillAttributeHead>("attribute_2_alt", bind, this);
		m_attribute3_alt = new UIBindingBinderWrap<CellSkillAttributeHead>("attribute_3_alt", bind, this);
		m_attribute4_alt = new UIBindingBinderWrap<CellSkillAttributeHead>("attribute_4_alt", bind, this);
		m_txtRankValue1 = new LTextMeshProUGUIBinderWrap<string>("txt_rank_value_1", bind);
		m_txtRankValue2 = new LTextMeshProUGUIBinderWrap<string>("txt_rank_value_2", bind);
		m_txtRankValue3 = new LTextMeshProUGUIBinderWrap<string>("txt_rank_value_3", bind);
		m_txtRankValue4 = new LTextMeshProUGUIBinderWrap<string>("txt_rank_value_4", bind);
		m_txtRankValue5 = new LTextMeshProUGUIBinderWrap<string>("txt_rank_value_5", bind);
		m_txtRankValue6 = new LTextMeshProUGUIBinderWrap<string>("txt_rank_value_6", bind);
		m_txtRankValue7 = new LTextMeshProUGUIBinderWrap<string>("txt_rank_value_7", bind);
		m_btnBg = new LButtonBinderWrap<UnityAction>("btn_bg", bind);
		m_goInfo = new GameObjectBinderWrapBool("go_info", bind);
		m_btnMapBg = new LButtonBinderWrap<UnityAction>("btn_mapBg", bind);
		m_btnMapBgAlt = new LButtonBinderWrap<UnityAction>("btn_mapBg2", bind);
		m_toggleExpandValChange = new LToggleBinderWrap<UnityAction<bool>>("toggle_expand", bind);
		m_toggleActive = new GameObjectBinderWrapBool("go_toggle", bind);
		m_toggleIsOn = new LToggleBinderWrapBool("toggle_isOn", bind);
		m_scrollView2RootName = new Dictionary<LScrollView, string>
		{
			{ m_scrollSkillRoot, "skillRoot" },
			{ m_scrollSkillRoot2, "skillRoot2" }
		};
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_attribute1.Dispose();
		m_attribute2.Dispose();
		m_attribute3.Dispose();
		m_attribute4.Dispose();
	}

	public override void Created()
	{
		m_btnBg.Add = OnBgClick;
		m_btnMapBg.Add = OnBgClick;
		m_btnMapBgAlt.Add = OnBgClick;
		skillInfoPanel = AddModule<ModuleScenarioSkillPanel_Qiandai, GameObject>(this, m_infoPanel.gameObject);
		cellSkills = AddComponent<ListComponent<CellScenarioSkillNode_Qiandai>>();
		base.Created();
		m_SkillLocationTree = new List<List<int>>
		{
			new List<int> { 601, 701, 801, 901 },
			new List<int> { 602, 702, 802, 902, 607, 707, 807, 907 },
			new List<int> { 603, 703, 803, 903 },
			new List<int> { 1001, 1002, 1003 },
			new List<int> { 604, 704, 804, 904, 608, 708, 808, 908 },
			new List<int> { 605, 705, 805, 905 },
			new List<int> { 606, 706, 806, 906 },
			new List<int> { 609, 709, 809, 909 }
		};
		m_toggleExpandValChange.Add = OnFoldChange;
		StartSkillInitialization();
	}

	public override void ReCreated()
	{
		base.ReCreated();
		_saveId = 0;
		base.Created();
		StartSkillInitialization();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (navigationBinding != null)
		{
			navigationBinding.OnNavAreaChangeDelegate -= OnSkillNavAreaChanged;
			navigationBinding.OnNavAreaChangeDelegate += OnSkillNavAreaChanged;
		}
		RefreshSkillRootNavigation();
		m_isOpened = true;
		if (m_isCellLoadFinished)
		{
			PlaySkillUnlockAnims();
		}
	}

	public override void Destroy()
	{
		if (navigationBinding != null)
		{
			navigationBinding.OnNavAreaChangeDelegate -= OnSkillNavAreaChanged;
		}
		CancelSkillInitialization();
		cellDict.Clear();
		m_lastSelectedNode = null;
		_saveId = 0;
		m_toggleExpandValChange.Remove = OnFoldChange;
		m_btnMapBgAlt.Remove = OnBgClick;
		m_btnMapBg.Remove = OnBgClick;
		base.Destroy();
	}

	protected override void OnSkillSelection(CellScenarioSkillNodeBase cell)
	{
		m_goInfo.Value = true;
		ScrollToSkillCell(cell);
		m_lastSelectedNode = cell;
		skillInfoPanel.SetSkill(cell, _activityId, _saveId);
		PlayInfoChangeAnimation();
	}

	protected void OnSkillCellLoaded(CellScenarioSkillNode_Qiandai cell)
	{
		m_cellLoadCounter++;
		if (m_cellLoadCounter >= cellSkills.Count)
		{
			m_isCellLoadFinished = true;
			if (m_isOpened)
			{
				PlaySkillUnlockAnims();
			}
		}
	}

	protected void PlaySkillUnlockAnims()
	{
		foreach (var pendingUnlockAnimation in m_pendingUnlockAnimations)
		{
			pendingUnlockAnimation.cell.PlayUnlockAnimation(pendingUnlockAnimation.index);
		}
		m_pendingUnlockAnimations.Clear();
	}

	public override void OnClose()
	{
		if (navigationBinding != null)
		{
			navigationBinding.OnNavAreaChangeDelegate -= OnSkillNavAreaChanged;
		}
		CancelSkillInitialization();
		m_scrollTween_1?.Kill();
		m_scrollTween_1 = null;
		m_scrollTween_2?.Kill();
		m_scrollTween_2 = null;
		m_scroll2Tween_1?.Kill();
		m_scroll2Tween_1 = null;
		m_scroll2Tween_2?.Kill();
		m_scroll2Tween_2 = null;
		m_isOpened = false;
		m_isCellLoadFinished = false;
		m_cellLoadCounter = 0;
		base.OnClose();
	}

	private void ScrollToSkillCell(CellScenarioSkillNodeBase cell)
	{
		if (cell == null)
		{
			return;
		}
		CellScenarioSkillNodeBase cellScenarioSkillNodeBase = null;
		CellScenarioSkillNodeBase cellScenarioSkillNodeBase2 = null;
		cellDict.TryGetValue(m_scrollView2RootName.get_Item(m_scrollSkillRoot), out var value);
		cellDict.TryGetValue(m_scrollView2RootName.get_Item(m_scrollSkillRoot2), out var value2);
		if (value == null || value2 == null)
		{
			return;
		}
		if (value.Contains(cell))
		{
			cellScenarioSkillNodeBase = cell;
			foreach (CellScenarioSkillNodeBase item in value2)
			{
				if (item.SkillID == cell.SkillID)
				{
					cellScenarioSkillNodeBase2 = item;
					break;
				}
			}
		}
		else if (value2.Contains(cell))
		{
			cellScenarioSkillNodeBase2 = cell;
			foreach (CellScenarioSkillNodeBase item2 in value)
			{
				if (item2.SkillID == cell.SkillID)
				{
					cellScenarioSkillNodeBase = item2;
					break;
				}
			}
		}
		if (cellScenarioSkillNodeBase != null && cellScenarioSkillNodeBase2 != null)
		{
			m_scrollTween_1?.Kill();
			m_scrollTween_2?.Kill();
			m_scroll2Tween_1?.Kill();
			m_scroll2Tween_2?.Kill();
			ScrollToSkillCellByScrollView(m_scrollSkillRoot, isFolded: false, cellScenarioSkillNodeBase.gameObject.transform as RectTransform, ref m_scrollTween_1, ref m_scrollTween_2);
			ScrollToSkillCellByScrollView(m_scrollSkillRoot2, isFolded: true, cellScenarioSkillNodeBase2.gameObject.transform as RectTransform, ref m_scroll2Tween_1, ref m_scroll2Tween_2);
		}
	}

	private float GetScrollHeightForFoldState(bool isFolded)
	{
		if (!isFolded || m_targetState != 4)
		{
			return 240f;
		}
		return 120f;
	}

	private void ScrollToSkillCellByScrollView(LScrollView view, bool isFolded, RectTransform target, ref Tween tween1, ref Tween tween2)
	{
		if (!(view == null) && !(target == null))
		{
			float y = view.viewport.offsetMin.y;
			SetScrollBottom(view, GetScrollHeightForFoldState(isFolded));
			Vector3 localPosition = view.content.localPosition;
			view.Scroll2TargetCell(target);
			Vector3 localPosition2 = view.content.localPosition;
			view.content.localPosition = localPosition;
			SetScrollBottom(view, y);
			tween1 = view.content.DOLocalMove(localPosition2, 0.5f).SetEase(Ease.OutExpo).SetUpdate(isIndependentUpdate: true);
			tween2 = DOTween.To(() => view.viewport.offsetMin.y, (float value) =>
			{
				SetScrollBottom(view, value);
			}, GetScrollHeightForFoldState(isFolded), 0.5f).SetEase(Ease.OutExpo);
		}
	}

	private void SetScrollBottom(LScrollView view, float value)
	{
		if (!(view == null))
		{
			Vector2 offsetMin = view.viewport.offsetMin;
			offsetMin.y = value;
			view.viewport.offsetMin = offsetMin;
		}
	}

	private void StartSkillInitialization()
	{
		CancelSkillInitialization();
		cellDict.Clear();
		RemoveComponent<WaitComponent>();
		m_skillInitializationWait = AddComponent<WaitComponent>();
		m_skillInitializationCancellation = new CancellationTokenSource();
		InitializeSkillsAsync(m_skillInitializationCancellation).Forget();
	}

	private async UniTask InitializeSkillsAsync(CancellationTokenSource cancellation)
	{
		CancellationToken token = cancellation.Token;
		bool succeeded = false;
		try
		{
			await UniTask.NextFrame(token);
			Stopwatch frameBudget = Stopwatch.StartNew();
			InitUnlockState();
			await YieldSkillInitializationIfNeeded(frameBudget, token);
			await InitSkillsUnderSkillRootAsync("skillRoot", frameBudget, token);
			await InitSkillsUnderSkillRootAsync("skillRoot2", frameBudget, token);
			m_isUnfolded = false;
			m_toggleIsOn.Value = false;
			await YieldSkillInitializationIfNeeded(frameBudget, token);
			if (TryGetStartingState(out var state))
			{
				m_targetState = state;
				m_stateStarting.ChangeStatus(state);
				await YieldSkillInitializationIfNeeded(frameBudget, token);
				EFoldState index = (AppConfigManager.IsMobilePlatformForUI ? EFoldState.MobileFold : EFoldState.PCFold);
				m_stateFold.ChangeStatus((int)index);
				await YieldSkillInitializationIfNeeded(frameBudget, token);
			}
			await UniTask.NextFrame(token);
			RefreshSkillRootNavigation();
			m_skillsPrepared = true;
			succeeded = true;
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
		catch (Exception ex2)
		{
			MJLog.LogError(ex2.ToString(), ELogModule.UIMgr);
		}
		finally
		{
			if (m_skillInitializationCancellation == cancellation)
			{
				WaitComponent skillInitializationWait = m_skillInitializationWait;
				m_skillInitializationWait = null;
				m_skillInitializationCancellation = null;
				if (!succeeded)
				{
					m_pendingUnlockAnimations.Clear();
				}
				cancellation.Dispose();
				skillInitializationWait?.WaitOver(succeeded);
			}
		}
	}

	private async UniTask InitSkillsUnderSkillRootAsync(string rootName, Stopwatch frameBudget, CancellationToken token)
	{
		RectTransform skillRoot = bind.GetComponent<RectTransform>(rootName);
		if (skillRoot == null)
		{
			return;
		}
		m_playedCurrent.Clear();
		m_playedCurrent.UnionWith(m_playedUnlockBefore);
		foreach (KeyValuePair<int, TDGameEventsCulSkillTree> item in TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance())
		{
			if (item.Value.systemId != _activityId)
			{
				continue;
			}
			int num = item.Value.pos - 1;
			if (num < 0 || num >= skillRoot.childCount)
			{
				continue;
			}
			token.ThrowIfCancellationRequested();
			int skillId = item.Value.skillnode;
			if (!(SpawnSkillNode(rootName, skillRoot.GetChild(num).gameObject) is CellScenarioSkillNode_Qiandai cell))
			{
				MJLog.LogError("无法将生成的CellScenarioSkillNodeBase转为CellScenarioSkillNode_Qiandai!");
				continue;
			}
			await YieldSkillInitializationIfNeeded(frameBudget, token);
			cell.SetSkill(skillId, _activityId, _saveId);
			cell.onSelection = OnSkillSelection;
			cell.SetOnLoadedCallback(OnSkillCellLoaded);
			await YieldSkillInitializationIfNeeded(frameBudget, token);
			int skillLocation = GetSkillLocation(_activityId, _saveId, skillId);
			if (cell.PrepareUnlockVisual(m_playedCurrent.Contains(skillId)))
			{
				m_playedCurrent.Add(skillId);
				m_pendingUnlockAnimations.Add((cell, skillLocation));
			}
			await YieldSkillInitializationIfNeeded(frameBudget, token);
		}
	}

	private static async UniTask YieldSkillInitializationIfNeeded(Stopwatch frameBudget, CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		if (!(frameBudget.Elapsed.TotalMilliseconds < 20.0))
		{
			await UniTask.NextFrame(token);
			frameBudget.Restart();
		}
	}

	private void CancelSkillInitialization()
	{
		CancellationTokenSource skillInitializationCancellation = m_skillInitializationCancellation;
		WaitComponent skillInitializationWait = m_skillInitializationWait;
		m_skillInitializationCancellation = null;
		m_skillInitializationWait = null;
		m_skillsPrepared = false;
		m_pendingUnlockAnimations.Clear();
		skillInitializationCancellation?.Cancel();
		skillInitializationCancellation?.Dispose();
		skillInitializationWait?.WaitOver(result: false);
	}

	protected override void InitSkills()
	{
		base.InitSkills();
		InitSkillsUnderSkillRoot("skillRoot2");
		m_toggleIsOn.Value = false;
		SetFoldState();
	}

	protected override CellScenarioSkillNodeBase SpawnSkillNode(string rootName, GameObject go)
	{
		CellScenarioSkillNode_Qiandai cellScenarioSkillNode_Qiandai = cellSkills.GetCellByObject(go) ?? cellSkills.Spawn(go);
		if (!cellDict.TryGetValue(rootName, out var value))
		{
			value = new List<CellScenarioSkillNodeBase>();
			cellDict.Add(rootName, value);
		}
		value.Add(cellScenarioSkillNode_Qiandai);
		return cellScenarioSkillNode_Qiandai;
	}

	protected override void InitialRowHead()
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, TDGameEventsCulAttr> item in TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance())
		{
			if (item.Value.systemId == _activityId)
			{
				list.Add(item.Key);
			}
		}
		if (list.Count >= 4)
		{
			m_attribute1.Value.SetAttribute(list.get_Item(0));
			m_attribute2.Value.SetAttribute(list.get_Item(1));
			m_attribute3.Value.SetAttribute(list.get_Item(2));
			m_attribute4.Value.SetAttribute(list.get_Item(3));
			m_attribute1_alt.Value.SetAttribute(list.get_Item(0));
			m_attribute2_alt.Value.SetAttribute(list.get_Item(1));
			m_attribute3_alt.Value.SetAttribute(list.get_Item(2));
			m_attribute4_alt.Value.SetAttribute(list.get_Item(3));
			if (_saveId != 0 && AzurWorld.scenarioManager.EndlessTrial.Data.ScenarioSaves.TryGetValue(_activityId, out var value) && value.ArchiveDic.TryGetValue(_saveId, out var value2))
			{
				if (value2.AttributeDic.TryGetValue(m_attribute1.Value.AttributeID, out var value3))
				{
					m_attribute1.Value.SetValue(value3.Value);
					m_attribute1_alt.Value.SetValue(value3.Value);
				}
				if (value2.AttributeDic.TryGetValue(m_attribute2.Value.AttributeID, out var value4))
				{
					m_attribute2.Value.SetValue(value4.Value);
					m_attribute2_alt.Value.SetValue(value4.Value);
				}
				if (value2.AttributeDic.TryGetValue(m_attribute3.Value.AttributeID, out var value5))
				{
					m_attribute3.Value.SetValue(value5.Value);
					m_attribute3_alt.Value.SetValue(value5.Value);
				}
				if (value2.AttributeDic.TryGetValue(m_attribute4.Value.AttributeID, out var value6))
				{
					m_attribute4.Value.SetValue(value6.Value);
					m_attribute4_alt.Value.SetValue(value6.Value);
				}
			}
		}
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	protected override void InitialColHead()
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, TDGameEventsCulAttrRate> item in TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance())
		{
			if (item.Value.eventid == _activityId)
			{
				list.Add(item.Key);
			}
		}
		if (list.Count >= 7)
		{
			m_txtRankValue1.Value = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetData(list.get_Item(0)).needAttr.ToString();
			m_txtRankValue2.Value = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetData(list.get_Item(1)).needAttr.ToString();
			m_txtRankValue3.Value = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetData(list.get_Item(2)).needAttr.ToString();
			m_txtRankValue4.Value = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetData(list.get_Item(3)).needAttr.ToString();
			m_txtRankValue5.Value = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetData(list.get_Item(4)).needAttr.ToString();
			m_txtRankValue6.Value = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetData(list.get_Item(5)).needAttr.ToString();
			m_txtRankValue7.Value = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetData(list.get_Item(6)).needAttr.ToString();
		}
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	private void OnBgClick()
	{
		m_goInfo.Value = false;
		m_scrollTween_1?.Kill();
		m_scrollTween_2?.Kill();
		m_scroll2Tween_1?.Kill();
		m_scroll2Tween_2?.Kill();
		if (m_lastSelectedNode != null)
		{
			m_lastSelectedNode.Select = false;
		}
		m_scrollTween_2 = DOTween.To(() => m_scrollSkillRoot.viewport.offsetMin.y, (float value) =>
		{
			SetScrollBottom(m_scrollSkillRoot, value);
		}, 0f, 0.5f).SetEase(Ease.OutExpo).OnComplete(() =>
		{
			m_scrollTween_2 = null;
		});
		m_scroll2Tween_2 = DOTween.To(() => m_scrollSkillRoot2.viewport.offsetMin.y, (float value) =>
		{
			SetScrollBottom(m_scrollSkillRoot2, value);
		}, 0f, 0.5f).SetEase(Ease.OutExpo).OnComplete(() =>
		{
			m_scroll2Tween_2 = null;
		});
	}

	private void StopAllCellAnimation()
	{
		foreach (var (_, list2) in cellDict)
		{
			if (list2 == null)
			{
				continue;
			}
			foreach (CellScenarioSkillNodeBase item in list2)
			{
				if (item is CellScenarioSkillNode_Qiandai cellScenarioSkillNode_Qiandai)
				{
					cellScenarioSkillNode_Qiandai.EndAndStopAnimation();
				}
			}
		}
	}

	private void SetFoldState()
	{
		if (TryGetStartingState(out var state))
		{
			int index = (AppConfigManager.IsMobilePlatformForUI ? 2 : 0);
			m_targetState = state;
			m_stateStarting.ChangeStatus(state);
			m_stateFold.ChangeStatus(index);
		}
	}

	private bool TryGetStartingState(out int state)
	{
		state = -1;
		int num = 0;
		if (_saveId > 0)
		{
			if (!AzurWorld.scenarioManager.EndlessTrial.Data.TryGetEndlessSaveData(_saveId, out var data))
			{
				return false;
			}
			num = data.StartingId;
		}
		else
		{
			num = AzurWorld.scenarioManager.RuntimeData.StartId;
		}
		return m_startingToState.TryGetValue(num, out state);
	}

	private void OnFoldChange(bool curVal)
	{
		if (curVal ^ m_isUnfolded)
		{
			if (m_lastSelectedNode != null)
			{
				OnBgClick();
			}
			StopAllCellAnimation();
			m_mapAnim?.Stop();
			string text = ZString.Concat("anim_scenario_skilltree_map_", curVal ? "on" : "off", AppConfigManager.IsMobilePlatformForUI ? "_mobile" : "");
			if (!string.IsNullOrEmpty(text))
			{
				m_mapAnim?.Play(text);
			}
			if (!curVal)
			{
				m_isUnfolded = false;
				SetFoldState();
			}
			else
			{
				m_isUnfolded = true;
				m_stateFold.ChangeStatus(1);
			}
			RefreshSkillRootNavigation();
		}
	}

	private void RefreshSkillRootNavigation()
	{
		if (navigationBinding?.m_NavigationAreas == null || m_scrollSkillRoot == null || m_scrollSkillRoot2 == null)
		{
			return;
		}
		GameObject gameObject;
		if (m_scrollSkillRoot.gameObject.activeInHierarchy)
		{
			gameObject = m_scrollSkillRoot.gameObject;
		}
		else
		{
			gameObject = (m_scrollSkillRoot2.gameObject.activeInHierarchy ? m_scrollSkillRoot2.gameObject : null);
		}
		if (gameObject != null)
		{
			UINavigationBinding.NavigationArea[] navigationAreas = navigationBinding.m_NavigationAreas;
			for (int i = 0; i < navigationAreas.Length; i++)
			{
				UINavigationBinding.NavigationBindingConfig[] array = navigationAreas[i]?.bindingConfigs;
				if (array == null)
				{
					continue;
				}
				for (int j = 0; j < array.Length - 1; j++)
				{
					if (!(array[j].bindObject != gameObject))
					{
						int num = j;
						UINavigationBinding.NavigationBindingConfig[] array2;
						int num2 = (array2 = array).Length - 1;
						UINavigationBinding.NavigationBindingConfig navigationBindingConfig = array[^1];
						UINavigationBinding.NavigationBindingConfig navigationBindingConfig2 = array[j];
						array[num] = navigationBindingConfig;
						array2[num2] = navigationBindingConfig2;
						break;
					}
				}
			}
		}
		navigationBinding.ResetCurrentArea();
	}

	private void OnSkillNavAreaChanged(string areaName)
	{
		if (!(areaName != "InfoArea") && InputManager.IsEnableGamePad)
		{
			GameObject gameObject = navigationBinding.FindAreaByName("Default")?.CurrentSelectableObj;
			if (!(gameObject == null) && !(EventSystem.current?.currentSelectedGameObject == gameObject) && gameObject.TryGetComponent<LSelectable>(out var component) && component.isActiveAndEnabled)
			{
				bool autoSubmitAfterNavigate = component.AutoSubmitAfterNavigate;
				component.SetAutoSubmitAfterNavigate(isEnabled: false);
				m_scrollSkillRoot?.content?.DOKill();
				m_scrollSkillRoot2?.content?.DOKill();
				navigationBinding.TrySetCurrentSelectableObj(gameObject);
				component.SetAutoSubmitAfterNavigate(autoSubmitAfterNavigate);
			}
		}
	}
}
