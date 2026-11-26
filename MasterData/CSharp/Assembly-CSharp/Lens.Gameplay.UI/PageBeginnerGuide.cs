using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.Integrate;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PageBeginnerGuide")]
public class PageBeginnerGuide : Page, ICheckable, ITopBarRefreshable
{
	private sealed class EnterAnimReplay
	{
		public readonly List<EnterAnimCell> cells;

		public readonly string clipName;

		public bool cancelled;

		public EnterAnimReplay(int capacity, string clipName)
		{
			cells = new List<EnterAnimCell>(capacity);
			this.clipName = clipName;
		}
	}

	private struct EnterAnimCell
	{
		public GameObject gameObject;

		public Animation animation;

		public LTableViewCell tableCell;

		public int index;

		public bool IsCurrent
		{
			get
			{
				if (gameObject != null && tableCell != null)
				{
					return tableCell.id == index;
				}
				return false;
			}
		}
	}

	protected const string LIST_GUIDE_TAB = "listGuideTab";

	protected const string LIST_GUIDE_DETAIL = "listGuideDetail";

	protected const string BTN_CLOSE = "btn_close";

	protected LTableViewBinderWrapTable m_listGuideTab;

	protected LTableViewBinderWrapTable m_listGuideDetail;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	private UnityAction<GameObject, int, bool, CellGuideTab> m_listGuideTab_CellGuideTab_action;

	private UnityAction<GameObject, int, bool, CellGuideDetail> m_listGuideDetail_CellGuideDetail_action;

	private TableComponent<CellGuideTab> m_listGuideTabCellGuideTabTable;

	private TableComponent<CellGuideDetail> m_listGuideDetailCellGuideDetailTable;

	private Dictionary<int, List<CellGuideDetailParam>> m_guideInfoDic;

	private Dictionary<int, CellGuideTabParam> m_guideTabDic;

	private List<CellGuideTabParam> m_guideTabList;

	private CellGuideTabParam m_currentSelectedTabParam;

	private int m_currentSelectGroupId;

	private int m_currentSelectSubId;

	private readonly List<EnterAnimReplay> m_enterAnimReplays = new List<EnterAnimReplay>(2);

	private readonly List<Animation> m_enterAnimations = new List<Animation>(4);

	private bool m_restoreEnterPoseOnShow;

	private string m_jumpTargetPageName;

	private int m_jumpCloseDelayId = -1;

	private const float JumpCloseDelay = 0.15f;

	private bool m_isInit;

	private bool m_showTopBarBackButton;

	private void AddlistGuideTabAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "CellGuideTab")
		{
			CellGuideTab arg = m_listGuideTabCellGuideTabTable.Spawn(go, index);
			m_listGuideTab_CellGuideTab_action?.Invoke(go, index, isAn, arg);
		}
	}

	private void AddlistGuideDetailAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "CellGuideDetail")
		{
			CellGuideDetail arg = m_listGuideDetailCellGuideDetailTable.Spawn(go, index);
			m_listGuideDetail_CellGuideDetail_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_listGuideTab = new LTableViewBinderWrapTable("listGuideTab", bind);
		m_listGuideDetail = new LTableViewBinderWrapTable("listGuideDetail", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_listGuideTabCellGuideTabTable = AddComponent<TableComponent<CellGuideTab>>();
		m_listGuideTab.SetOnAddAction(AddlistGuideTabAction);
		m_listGuideDetailCellGuideDetailTable = AddComponent<TableComponent<CellGuideDetail>>();
		m_listGuideDetail.SetOnAddAction(AddlistGuideDetailAction);
	}

	public override void Created()
	{
		CheckAndInitData();
		m_listGuideTab_CellGuideTab_action = OnAddCellGuideTab;
		m_listGuideDetail_CellGuideDetail_action = OnAddCellGuideDetail;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		CancelJumpHandoff();
		CancelEnterAnimReplay();
		m_restoreEnterPoseOnShow = false;
		CheckAndInitData();
		m_currentSelectSubId = 0;
		m_currentSelectGroupId = 0;
		m_showTopBarBackButton = false;
		if (options is BeginnerGuideParam beginnerGuideParam)
		{
			m_currentSelectSubId = beginnerGuideParam.subGuideId;
			m_showTopBarBackButton = beginnerGuideParam.showTopBarBackButton;
		}
		else if (options is LuaUIOptions luaUIOptions)
		{
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable != null && luaTable.ContainsKey(1))
			{
				m_currentSelectSubId = luaTable.Get<int>(1);
				if (luaTable.ContainsKey(2) && bool.TryParse(luaTable.Get<string>(2), out var result))
				{
					m_showTopBarBackButton = result;
				}
			}
		}
		TDJourneyGuidesSubCategory data = TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetData(m_currentSelectSubId);
		if (data != null)
		{
			m_currentSelectGroupId = data.groupId;
		}
		if (!m_guideInfoDic.ContainsKey(m_currentSelectGroupId) && m_guideTabList.Count > 0)
		{
			m_currentSelectGroupId = m_guideTabList.get_Item(0).id;
		}
		int num = FindTabIndexByGroupId(m_currentSelectGroupId);
		int index = FindDetailIndexBySubId(m_currentSelectGroupId, m_currentSelectSubId);
		m_listGuideTab.Count = m_guideTabList.Count;
		if (num >= 0 && num < m_guideTabList.Count)
		{
			OnSelectTab(m_guideTabList.get_Item(num));
		}
		if (ReloadToIndexImmediate(m_listGuideTab.Value, num))
		{
			ReplayEnterAnimStaggered(m_listGuideTab.Value, m_listGuideTabCellGuideTabTable).Forget();
		}
		if (ReloadToIndexImmediate(m_listGuideDetail.Value, index))
		{
			ReplayEnterAnimStaggered(m_listGuideDetail.Value, m_listGuideDetailCellGuideDetailTable).Forget();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		CancelJumpHandoff();
		if (m_restoreEnterPoseOnShow)
		{
			RestoreLoadedEnterPoses();
			m_restoreEnterPoseOnShow = false;
		}
		AudioManager.Play("Play_SFX_System_UI_General_Parchment_Open_L2");
	}

	public override void OnHide()
	{
		CancelEnterAnimReplay();
		RestoreLoadedEnterPoses();
		m_restoreEnterPoseOnShow = true;
		base.OnHide();
	}

	public override void Destroy()
	{
		CancelJumpHandoff();
		CancelEnterAnimReplay();
		base.Destroy();
	}

	public bool JumpWithHandoff(int jumpId, string targetPageName)
	{
		if (string.IsNullOrEmpty(targetPageName) || !string.IsNullOrEmpty(m_jumpTargetPageName))
		{
			return false;
		}
		m_jumpTargetPageName = targetPageName;
		UIManager.RegisterEvent(EUIStatus.Showed, OnJumpTargetShowed);
		UIManager.RegisterEvent(EUIStatus.Closed, OnJumpTargetClosed);
		try
		{
			bool flag = AzurWorld.JumpMgr.JumpToCs(jumpId);
			if (!flag)
			{
				CancelJumpHandoff();
			}
			return flag;
		}
		catch
		{
			CancelJumpHandoff();
			throw;
		}
	}

	private void OnJumpTargetShowed(EUIStatus state, VarList args)
	{
		string text = args.GetString(0);
		if (text != m_jumpTargetPageName && (!(m_jumpTargetPageName == PageHomeScienceEnter.Name) || !(text == PageHomeScienceMain.Name)))
		{
			return;
		}
		if (m_jumpTargetPageName == "pagePet" || m_jumpTargetPageName == PageHomeScienceEnter.Name)
		{
			if (m_jumpCloseDelayId != -1)
			{
				return;
			}
			m_jumpCloseDelayId = TimerMgr.instance.Once((float _) =>
			{
				m_jumpCloseDelayId = -1;
				CancelJumpHandoff();
				if (UIManager.GetPage(name) == this)
				{
					UIManager.Close<PageBeginnerGuide>(null, null, 0);
				}
			}, 0.15f);
		}
		else
		{
			CancelJumpHandoff();
			if (UIManager.GetPage(name) == this)
			{
				UIManager.Close<PageBeginnerGuide>(null, null, 0);
			}
		}
	}

	private void OnJumpTargetClosed(EUIStatus state, VarList args)
	{
		string text = args.GetString(0);
		if (text == m_jumpTargetPageName || (m_jumpTargetPageName == PageHomeScienceEnter.Name && text == PageHomeScienceMain.Name))
		{
			CancelJumpHandoff();
		}
	}

	private void CancelJumpHandoff()
	{
		if (m_jumpCloseDelayId != -1)
		{
			TimerMgr.instance.Stop(m_jumpCloseDelayId);
			m_jumpCloseDelayId = -1;
		}
		if (!string.IsNullOrEmpty(m_jumpTargetPageName))
		{
			UIManager.UnregisterEvent(EUIStatus.Showed, OnJumpTargetShowed);
			UIManager.UnregisterEvent(EUIStatus.Closed, OnJumpTargetClosed);
			m_jumpTargetPageName = null;
		}
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule?.SetTopBarCloseBtnVisible(!m_showTopBarBackButton);
		AzurWorld.IntegrateMgr.TopBarModule?.SetTopBarMainBtnVisible(m_showTopBarBackButton);
	}

	private void OnAddCellGuideTab(GameObject go, int index, bool ani, CellGuideTab cellTab)
	{
		if (index >= 0 && index < m_guideTabList.Count)
		{
			go.transform.localScale = Vector3.one;
			cellTab.OnRefresh(m_guideTabList.get_Item(index), index, m_currentSelectGroupId, OnSelectTab);
		}
	}

	private void OnAddCellGuideDetail(GameObject go, int index, bool ani, CellGuideDetail cellDetail)
	{
		if (index >= 0 && index < m_guideInfoDic.get_Item(m_currentSelectGroupId).Count)
		{
			go.transform.localScale = Vector3.one;
			cellDetail.OnRefresh(m_guideInfoDic.get_Item(m_currentSelectGroupId).get_Item(index), index);
		}
	}

	private static bool ReloadToIndexImmediate(LTableView list, int index)
	{
		if (list == null || index <= 0 || index >= list.totalCount)
		{
			return false;
		}
		FrameLoadComponent firstFrameLoader = list.FirstFrameLoader;
		bool enabled = firstFrameLoader.enabled;
		firstFrameLoader.enabled = false;
		try
		{
			list.ReloadData(index, fillViewRect: true, refreshImmediately: true);
		}
		finally
		{
			firstFrameLoader.enabled = enabled;
		}
		return true;
	}

	private async UniTaskVoid ReplayEnterAnimStaggered<T>(LTableView list, TableComponent<T> table) where T : UIModule
	{
		FrameLoadComponent loader = list.FirstFrameLoader;
		EnterAnimReplay replay = new EnterAnimReplay(list.usingCells.Count, loader.showAnim);
		m_enterAnimReplays.Add(replay);
		bool completed = false;
		try
		{
			for (int i = 0; i < list.usingCells.Count; i++)
			{
				LTableViewCell lTableViewCell = list.usingCells.get_Item(i);
				if (table.TryGetCell(lTableViewCell.id, out var cell) && cell != null)
				{
					GameObject gameObject = cell.gameObject;
					Animation animation = FindEnterAnimation(gameObject, replay.clipName);
					RestoreEnterPose(gameObject, animation, replay.clipName);
					replay.cells.Add(new EnterAnimCell
					{
						gameObject = gameObject,
						animation = animation,
						tableCell = lTableViewCell,
						index = lTableViewCell.id
					});
					gameObject.transform.localScale = Vector3.zero;
				}
			}
			float interval = Mathf.Max(0f, loader.perInterval);
			for (int j = 0; j < replay.cells.Count; j++)
			{
				if (replay.cancelled)
				{
					return;
				}
				EnterAnimCell enterAnimCell = replay.cells.get_Item(j);
				if (enterAnimCell.IsCurrent)
				{
					enterAnimCell.gameObject.transform.localScale = Vector3.one;
					navigationBinding?.InitCurrentAreaContainerCell(enterAnimCell.gameObject);
					if (enterAnimCell.animation != null && enterAnimCell.gameObject.activeInHierarchy)
					{
						loader.PlayItemAnim(enterAnimCell.animation.gameObject);
					}
				}
				if (interval > 0f && j < replay.cells.Count - 1)
				{
					await UniTask.Delay(Mathf.RoundToInt(interval * 1000f));
					if (replay.cancelled)
					{
						return;
					}
				}
			}
			completed = true;
		}
		finally
		{
			if (!replay.cancelled)
			{
				for (int k = 0; k < replay.cells.Count; k++)
				{
					EnterAnimCell enterAnimCell2 = replay.cells.get_Item(k);
					if (enterAnimCell2.IsCurrent)
					{
						if (completed)
						{
							enterAnimCell2.gameObject.transform.localScale = Vector3.one;
						}
						else
						{
							RestoreEnterPose(enterAnimCell2.gameObject, enterAnimCell2.animation, replay.clipName);
						}
					}
				}
			}
		}
	}

	private void CancelEnterAnimReplay()
	{
		for (int i = 0; i < m_enterAnimReplays.Count; i++)
		{
			EnterAnimReplay enterAnimReplay = m_enterAnimReplays.get_Item(i);
			enterAnimReplay.cancelled = true;
			for (int j = 0; j < enterAnimReplay.cells.Count; j++)
			{
				EnterAnimCell enterAnimCell = enterAnimReplay.cells.get_Item(j);
				if (enterAnimCell.IsCurrent)
				{
					RestoreEnterPose(enterAnimCell.gameObject, enterAnimCell.animation, enterAnimReplay.clipName);
				}
			}
			enterAnimReplay.cells.Clear();
		}
		m_enterAnimReplays.Clear();
	}

	private Animation FindEnterAnimation(GameObject go, string clipName)
	{
		if (string.IsNullOrEmpty(clipName))
		{
			return null;
		}
		go.GetComponentsInChildren(includeInactive: true, m_enterAnimations);
		Animation result = null;
		for (int i = 0; i < m_enterAnimations.Count; i++)
		{
			if (m_enterAnimations.get_Item(i).GetClip(clipName) != null)
			{
				result = m_enterAnimations.get_Item(i);
				break;
			}
		}
		m_enterAnimations.Clear();
		return result;
	}

	private void RestoreEnterPose(GameObject go, Animation animation, string clipName)
	{
		if (go == null)
		{
			return;
		}
		if (animation != null)
		{
			AnimationState animationState = animation.get_Item(clipName);
			if ((object)animationState != null)
			{
				animation.Stop();
				animationState.enabled = true;
				animationState.weight = 1f;
				animationState.time = animationState.length;
				animation.Sample();
				animation.Stop();
			}
		}
		go.transform.localScale = Vector3.one;
		navigationBinding?.InitCurrentAreaContainerCell(go);
	}

	private void RestoreLoadedEnterPoses()
	{
		RestoreLoadedEnterPoses(m_listGuideTab.Value);
		RestoreLoadedEnterPoses(m_listGuideDetail.Value);
	}

	private void RestoreLoadedEnterPoses(LTableView list)
	{
		string showAnim = list.FirstFrameLoader.showAnim;
		for (int i = 0; i < list.usingCells.Count; i++)
		{
			GameObject go = list.usingCells.get_Item(i).gameObject;
			RestoreEnterPose(go, FindEnterAnimation(go, showAnim), showAnim);
		}
	}

	public override void OnClose()
	{
		CancelJumpHandoff();
		AudioManager.Play("Play_SFX_System_UI_General_Parchment_Close_L2");
		CancelEnterAnimReplay();
		m_currentSelectedTabParam = default;
		m_currentSelectGroupId = 0;
		m_currentSelectSubId = 0;
		m_isInit = false;
		m_listGuideTab_CellGuideTab_action = null;
		m_listGuideDetail_CellGuideDetail_action = null;
		base.OnClose();
	}

	private void CheckAndInitData()
	{
		if (!m_isInit)
		{
			m_guideInfoDic = new Dictionary<int, List<CellGuideDetailParam>>();
			m_guideTabDic = new Dictionary<int, CellGuideTabParam>();
			m_guideTabList = new List<CellGuideTabParam>();
			m_currentSelectedTabParam = default;
			m_btnClose.Add = OnClick_Close;
			OnInitData();
			m_isInit = true;
		}
	}

	private int FindTabIndexByGroupId(int groupId)
	{
		for (int i = 0; i < m_guideTabList.Count; i++)
		{
			if (m_guideTabList.get_Item(i).id == groupId)
			{
				return i;
			}
		}
		return -1;
	}

	private int FindDetailIndexBySubId(int groupId, int subId)
	{
		if (!m_guideInfoDic.TryGetValue(groupId, out var value))
		{
			return -1;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).subCategory.id == subId)
			{
				return i;
			}
		}
		return -1;
	}

	private void OnInitData()
	{
		m_guideInfoDic.Clear();
		m_guideTabDic.Clear();
		m_guideTabList.Clear();
		foreach (KeyValuePair<int, TDJourneyGuidesCategory> item2 in TDBaseTable<TDJourneyGuidesCategoryTable, TDJourneyGuidesCategory, int>.GetInstance())
		{
			int key = item2.Key;
			TDJourneyGuidesCategory value = item2.Value;
			if (OnCheckUnlockCondition(value.condition))
			{
				CellGuideTabParam cellGuideTabParam = new CellGuideTabParam
				{
					id = key,
					category = value
				};
				m_guideTabDic.set_Item(key, cellGuideTabParam);
				m_guideTabList.Add(cellGuideTabParam);
			}
		}
		m_guideTabList.Sort((CellGuideTabParam a, CellGuideTabParam b) => a.category.order.CompareTo(b.category.order));
		foreach (KeyValuePair<int, TDJourneyGuidesSubCategory> item3 in TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetInstance())
		{
			_ = item3.Key;
			TDJourneyGuidesSubCategory value2 = item3.Value;
			if (OnCheckUnlockCondition(value2.condition))
			{
				CellGuideDetailParam item = new CellGuideDetailParam
				{
					subCategory = value2
				};
				if (!m_guideInfoDic.ContainsKey(value2.groupId))
				{
					m_guideInfoDic.set_Item(value2.groupId, new List<CellGuideDetailParam>());
				}
				m_guideInfoDic.get_Item(value2.groupId).Add(item);
			}
		}
		foreach (List<CellGuideDetailParam> value3 in m_guideInfoDic.Values)
		{
			value3.Sort((CellGuideDetailParam a, CellGuideDetailParam b) => a.subCategory.order.CompareTo(b.subCategory.order));
		}
	}

	private bool OnCheckUnlockCondition(string condition)
	{
		return WorldAdapter.CheckConditionIsComplete(condition, isGroup: true);
	}

	private void OnSelectTab(CellGuideTabParam tabParam)
	{
		CancelEnterAnimReplay();
		if (!m_currentSelectedTabParam.Equals(default(CellGuideTabParam)))
		{
			if (m_currentSelectedTabParam.id == tabParam.id)
			{
				return;
			}
			int num = FindTabIndexByGroupId(m_currentSelectedTabParam.id);
			if (num >= 0 && m_listGuideTabCellGuideTabTable.TryGetCell(num, out var cell))
			{
				cell?.SetSelectVisual(isSelect: false);
			}
		}
		m_currentSelectedTabParam = tabParam;
		m_currentSelectGroupId = tabParam.id;
		AudioManager.Play("Play_SFX_System_UI_General_Parchment_Switch_L3");
		RestoreLoadedEnterPoses(m_listGuideDetail.Value);
		if (m_guideInfoDic.TryGetValue(m_currentSelectGroupId, out var value))
		{
			m_listGuideDetail.Count = value.Count;
		}
		else
		{
			m_listGuideDetail.Count = 0;
		}
		navigationBinding?.ClearSelectableObj("DetailArea");
		UIPageAreaStateMachine.instance.ClearPrevSelectable(name, "DetailArea");
	}

	private void OnClick_Close()
	{
		UIManager.Close(name);
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		if (BattleManager.IsInBossBattle())
		{
			return false;
		}
		return true;
	}
}
