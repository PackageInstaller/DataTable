using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

public class PlayablePipelineMain : UIModule
{
	private enum PipeBlockListGroup
	{
		A,
		B,
		C
	}

	private sealed class PipeBlockView
	{
		public GameObject root;

		public RectTransform rect;

		public LButton button;

		public LImage image;
	}

	private const string BLOCK_LIST_ROOT = "BlockListRoot";

	private const string GRID_RECT_A = "gridRectA";

	private const string GRID_RECT_B = "gridRectB";

	private const string GRID_RECT_C = "gridRectC";

	private const string BTN_RESET = "btn_reset";

	private const string PIPE_BLOCK_LIST_A = "PipeBlockListA";

	private const string PIPE_BLOCK_LIST_B = "PipeBlockListB";

	private const string PIPE_BLOCK_LIST_C = "PipeBlockListC";

	private const string PIPE_PUZZLE_MEDIUM = "pipePuzzleMedium";

	private const string GRID_CONTENT_MEDIUM = "gridContentMedium";

	private const string PIPE_PUZZLE_SMALL = "pipePuzzleSmall";

	private const string GRID_CONTENT_SMALL = "gridContentSmall";

	private const string PIPE_PUZZLE_BIG = "pipePuzzleBig";

	private const string GRID_CONTENT_BIG = "gridContentBig";

	private const string PIPE_PUZZLE_PLAY_BG = "pipePuzzlePlayBg";

	private const string PIPE_PUZZLE_PLAY_BG_TOP = "pipePuzzlePlayBgTop";

	private const string ENDFX = "endfx";

	private const string ENDFX_ANIM = "endfxAnim";

	private const string TWIST_ANIMATOR = "twistAnimator";

	private const string RESET_ANIM = "resetAnim";

	private RectTransform m_blockListRoot;

	private RectTransform m_gridRectA;

	private RectTransform m_gridRectB;

	private RectTransform m_gridRectC;

	private LButton m_btnReset;

	private LList m_pipeBlockListA;

	private LList m_pipeBlockListB;

	private LList m_pipeBlockListC;

	private RectTransform m_pipePuzzleMedium;

	private RectTransform m_gridContentMedium;

	private RectTransform m_pipePuzzleSmall;

	private RectTransform m_gridContentSmall;

	private RectTransform m_pipePuzzleBig;

	private RectTransform m_gridContentBig;

	private RectTransform m_pipePuzzlePlayBg;

	private RectTransform m_pipePuzzlePlayBgTop;

	private RectTransform m_endfx;

	private Animation m_endfxAnim;

	private Animator m_twistAnimator;

	private Animation m_resetAnim;

	private const string BlockListObjectName = "blockList";

	private const string BlueprintKey_BlockPrefabPath = "blockPrefabPath";

	private const string BlueprintKey_Size = "size";

	private TableComponent<CellPipeBlock> m_TablePipeBlock;

	private Dictionary<(int x, int y), (int x, int y)> connectedNodeParent = new Dictionary<(int, int), (int, int)>();

	private int size;

	private HashSet<(int x, int y)> connectedNodes = new HashSet<(int, int)>();

	private PipeBlock[][] pipeBlockList;

	private bool isEnd;

	private List<(int x, int y)> startPositions = new List<(int, int)>();

	private List<(int x, int y)> endPositions = new List<(int, int)>();

	private string m_BlockPrefabPath;

	private int m_PlayableIdOverride;

	private PipeBlockView[][] m_BlockViews;

	private static readonly int[] dx = new int[4] { -1, 0, 1, 0 };

	private static readonly int[] dy = new int[4] { 0, 1, 0, -1 };

	public int playableID;

	private int m_Timer;

	private int m_FlowStateChangeTimer;

	private int m_EndBlockAnimTimer;

	private int m_ResetDelayTimer;

	private bool m_IsResetting;

	private int m_LastSelectedIndex = -1;

	private const float FlowStateChangeEffectDelay = 0.495f;

	private readonly HashSet<(int fromX, int fromY, int toX, int toY)> m_ActiveFlowEdges = new HashSet<(int, int, int, int)>();

	private readonly HashSet<(int fromX, int fromY, int toX, int toY)> m_PendingOldFlowEdges = new HashSet<(int, int, int, int)>();

	private readonly List<(int x, int y)> m_PendingClickedBlocks = new List<(int, int)>();

	private readonly List<int> m_BoardIndicesInListA = new List<int>();

	private readonly List<int> m_BoardIndicesInListB = new List<int>();

	private readonly List<int> m_BoardIndicesInListC = new List<int>();

	private readonly Dictionary<int, CellPipeBlock> m_CellByBoardIndex = new Dictionary<int, CellPipeBlock>();

	private Vector2 m_CurrentGridCellSize;

	private Vector2 m_CurrentGridSpacing;

	private RectOffset m_CurrentGridPadding = new RectOffset();

	public event Action<bool> FocusRotateStateChanged;

	public override void BindComponent()
	{
		base.BindComponent();
		m_blockListRoot = bind.GetComponent<RectTransform>("BlockListRoot");
		m_gridRectA = bind.GetComponent<RectTransform>("gridRectA");
		m_gridRectB = bind.GetComponent<RectTransform>("gridRectB");
		m_gridRectC = bind.GetComponent<RectTransform>("gridRectC");
		m_btnReset = bind.GetComponent<LButton>("btn_reset");
		m_pipeBlockListA = bind.GetComponent<LList>("PipeBlockListA");
		m_pipeBlockListB = bind.GetComponent<LList>("PipeBlockListB");
		m_pipeBlockListC = bind.GetComponent<LList>("PipeBlockListC");
		m_pipePuzzleMedium = bind.GetComponent<RectTransform>("pipePuzzleMedium");
		m_gridContentMedium = bind.GetComponent<RectTransform>("gridContentMedium");
		m_pipePuzzleSmall = bind.GetComponent<RectTransform>("pipePuzzleSmall");
		m_gridContentSmall = bind.GetComponent<RectTransform>("gridContentSmall");
		m_pipePuzzleBig = bind.GetComponent<RectTransform>("pipePuzzleBig");
		m_gridContentBig = bind.GetComponent<RectTransform>("gridContentBig");
		m_pipePuzzlePlayBg = bind.GetComponent<RectTransform>("pipePuzzlePlayBg");
		m_pipePuzzlePlayBgTop = bind.GetComponent<RectTransform>("pipePuzzlePlayBgTop");
		m_endfx = bind.GetComponent<RectTransform>("endfx");
		m_endfxAnim = bind.GetComponent<Animation>("endfxAnim");
		m_twistAnimator = bind.GetComponent<Animator>("twistAnimator");
		m_resetAnim = bind.GetComponent<Animation>("resetAnim");
	}

	public override void Created()
	{
		m_endfx.SetActive(_active: false);
		m_btnReset.onClick.AddListener(OnClickReset);
		LList pipeBlockListA = m_pipeBlockListA;
		pipeBlockListA.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(pipeBlockListA.onAddHandler, (Action<GameObject, int, bool>)((GameObject go, int index, bool isReload) =>
		{
			OnList_AddPipeBlock(go, index, isReload, PipeBlockListGroup.A);
		}));
		LList pipeBlockListB = m_pipeBlockListB;
		pipeBlockListB.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(pipeBlockListB.onAddHandler, (Action<GameObject, int, bool>)((GameObject go, int index, bool isReload) =>
		{
			OnList_AddPipeBlock(go, index, isReload, PipeBlockListGroup.B);
		}));
		LList pipeBlockListC = m_pipeBlockListC;
		pipeBlockListC.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(pipeBlockListC.onAddHandler, (Action<GameObject, int, bool>)((GameObject go, int index, bool isReload) =>
		{
			OnList_AddPipeBlock(go, index, isReload, PipeBlockListGroup.C);
		}));
		m_TablePipeBlock = AddComponent<TableComponent<CellPipeBlock>>();
	}

	private void OnList_AddPipeBlock(GameObject go, int index, bool isReload, PipeBlockListGroup listGroup)
	{
		int boardIndexByListIndex = GetBoardIndexByListIndex(listGroup, index);
		if (boardIndexByListIndex >= 0)
		{
			LList pipeBlockListByGroup = GetPipeBlockListByGroup(listGroup);
			CellPipeBlock cellPipeBlock = m_TablePipeBlock.Spawn(go, boardIndexByListIndex);
			int num = boardIndexByListIndex / size;
			int num2 = boardIndexByListIndex % size;
			pipeBlockListByGroup.SetTableComponent(bAdd: true, index, cellPipeBlock);
			m_CellByBoardIndex.set_Item(boardIndexByListIndex, cellPipeBlock);
			cellPipeBlock.InitData(pipeBlockList[num][num2], num, num2);
			cellPipeBlock.RotateCallBack = (Action<int, int>)Delegate.Remove(cellPipeBlock.RotateCallBack, new Action<int, int>(OnPipeBlockRotated));
			cellPipeBlock.RotateCallBack = (Action<int, int>)Delegate.Combine(cellPipeBlock.RotateCallBack, new Action<int, int>(OnPipeBlockRotated));
			cellPipeBlock.OnClickedCallBack = (Action<int, int>)Delegate.Remove(cellPipeBlock.OnClickedCallBack, new Action<int, int>(OnBlockClicked));
			cellPipeBlock.OnClickedCallBack = (Action<int, int>)Delegate.Combine(cellPipeBlock.OnClickedCallBack, new Action<int, int>(OnBlockClicked));
			RectTransform component = go.GetComponent<RectTransform>();
			ApplyCellManualLayout(component, num, num2);
			TrySetPipeBlockSiblingIndex(pipeBlockListByGroup, component, boardIndexByListIndex, listGroup);
		}
	}

	private void RefreshCells()
	{
		BuildBoardListMapping();
		m_CellByBoardIndex.Clear();
		ClearListTableComponent(m_pipeBlockListA);
		ClearListTableComponent(m_pipeBlockListB);
		ClearListTableComponent(m_pipeBlockListC);
		m_pipeBlockListA.totalCount = m_BoardIndicesInListA.Count;
		m_pipeBlockListB.totalCount = m_BoardIndicesInListB.Count;
		m_pipeBlockListC.totalCount = m_BoardIndicesInListC.Count;
		m_pipeBlockListA.ReloadData();
		m_pipeBlockListB.ReloadData();
		m_pipeBlockListC.ReloadData();
		SetFocusCell(0, 0);
	}

	public void SetBoardSize()
	{
		RectTransform rectTransform = null;
		RectTransform rectTransform2 = null;
		float num = 0f;
		switch (size)
		{
		case 3:
			rectTransform = m_pipePuzzleSmall;
			rectTransform2 = m_gridContentSmall;
			num = 0.6f;
			break;
		case 4:
			rectTransform = m_pipePuzzleMedium;
			rectTransform2 = m_gridContentMedium;
			num = 0.8f;
			break;
		case 5:
			rectTransform = m_pipePuzzleBig;
			rectTransform2 = m_gridContentBig;
			num = 1f;
			break;
		}
		if (!(rectTransform == null) && !(rectTransform2 == null))
		{
			m_pipePuzzlePlayBg.sizeDelta = rectTransform.sizeDelta;
			m_pipePuzzlePlayBg.localPosition = rectTransform.localPosition;
			m_pipePuzzlePlayBgTop.SetScale(num, num, 1f);
			m_endfx.SetScale(num, num, 1f);
			ApplyBoardRootSizeAndPosition(m_blockListRoot, rectTransform);
			ApplyBoardRootSizeAndPosition(m_gridRectA, rectTransform2);
			ApplyBoardRootSizeAndPosition(m_gridRectB, rectTransform2);
			ApplyBoardRootSizeAndPosition(m_gridRectC, rectTransform2);
			CacheGridLayoutParams(rectTransform2);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnPlayableMiniGameUIClosed);
		if (m_Timer != 0)
		{
			TimerMgr.instance.Stop(m_Timer);
		}
		if (m_FlowStateChangeTimer != 0)
		{
			TimerMgr.instance.Stop(m_FlowStateChangeTimer);
		}
		if (m_EndBlockAnimTimer != 0)
		{
			TimerMgr.instance.Stop(m_EndBlockAnimTimer);
		}
		if (m_ResetDelayTimer != 0)
		{
			TimerMgr.instance.Stop(m_ResetDelayTimer);
		}
	}

	private void OnClickReset()
	{
		if (!isEnd && !m_IsResetting)
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("residual_code_pagepetreleasequickselect_01");
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_worldgame_general_reset_desc");
			pageCommonTipParams.hideCancel = false;
			pageCommonTipParams.txtCancel = TDWordsTable.GetValue("ui_worldgame_general_reset_cancel");
			pageCommonTipParams.txtConfirm = TDWordsTable.GetValue("ui_worldgame_general_reset_confirm");
			pageCommonTipParams.confirmCallback = Reset;
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
	}

	private void Reset()
	{
		m_IsResetting = true;
		SetAllBlockInteractable(interactable: false);
		PlayResetAnimation();
		if (m_ResetDelayTimer != 0)
		{
			TimerMgr.instance.Stop(m_ResetDelayTimer);
			m_ResetDelayTimer = 0;
		}
		m_ResetDelayTimer = TimerMgr.instance.Once((float d) =>
		{
			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					PipeBlock obj = pipeBlockList[i][j];
					GetCellPipeBlock(i, j)?.ResetRotation();
					obj.currentRotate = 0;
					OnPipeBlockRotated(i, j);
				}
			}
			ResetBlockClickedStatus();
			SetAllBlockInteractable(interactable: true);
			SetFocusCell(0, 0);
			m_IsResetting = false;
			m_ResetDelayTimer = 0;
		}, 0.1f);
	}

	public override void Destroy()
	{
		base.Destroy();
		startPositions?.Clear();
		endPositions?.Clear();
		if (m_FlowStateChangeTimer != 0)
		{
			TimerMgr.instance.Stop(m_FlowStateChangeTimer);
			m_FlowStateChangeTimer = 0;
		}
		if (m_EndBlockAnimTimer != 0)
		{
			TimerMgr.instance.Stop(m_EndBlockAnimTimer);
			m_EndBlockAnimTimer = 0;
		}
		if (m_ResetDelayTimer != 0)
		{
			TimerMgr.instance.Stop(m_ResetDelayTimer);
			m_ResetDelayTimer = 0;
		}
		m_BoardIndicesInListA.Clear();
		m_BoardIndicesInListB.Clear();
		m_BoardIndicesInListC.Clear();
		m_CellByBoardIndex.Clear();
		m_BlockViews = null;
		pipeBlockList = null;
		connectedNodes?.Clear();
		m_ActiveFlowEdges.Clear();
		m_PendingOldFlowEdges.Clear();
		m_PendingClickedBlocks.Clear();
	}

	public void Init(IReadOnlyDictionary<string, int> data)
	{
		TryParsePipeData(data);
		SetBoardSize();
		InstantiateBlocks();
		UpdateConnectedNodes();
		RefreshAllConnectedVisual();
		RefreshAllFlowDirections();
	}

	private bool TryParsePipeData(IReadOnlyDictionary<string, int> blueprintIntParam)
	{
		size = GetRequiredInt(blueprintIntParam, "size", 1);
		pipeBlockList = new PipeBlock[size][];
		for (int i = 0; i < size; i++)
		{
			pipeBlockList[i] = new PipeBlock[size];
			for (int j = 0; j < size; j++)
			{
				int value = 0;
				blueprintIntParam.TryGetValue(GetCellKey(i, j), out value);
				bool canRotate = ((!blueprintIntParam.TryGetValue(GetRotKey(i, j), out var value2)) ? (((value >> 2) & 0xF) != 0) : (value2 != 0));
				_ = (value >> 2) & 0xF;
				pipeBlockList[i][j] = new PipeBlock(value, canRotate);
			}
		}
		startPositions.Clear();
		endPositions.Clear();
		for (int k = 0; k < size; k++)
		{
			for (int l = 0; l < size; l++)
			{
				switch (pipeBlockList[k][l].type)
				{
				case PipeBlockType.Start:
					startPositions.Add((k, l));
					break;
				case PipeBlockType.End:
					endPositions.Add((k, l));
					break;
				}
			}
		}
		connectedNodes.Clear();
		return true;
	}

	private static int GetRequiredInt(IReadOnlyDictionary<string, int> dict, string key, int min)
	{
		if (!dict.TryGetValue(key, out var value))
		{
			throw new Exception("[PipeConnection] blueprintIntParam 缺少必需key: " + key);
		}
		if (value < min)
		{
			throw new Exception($"[PipeConnection] blueprintIntParam key={key} 值非法: {value}");
		}
		return value;
	}

	private static string GetCellKey(int x, int y)
	{
		return $"cell_{x}_{y}";
	}

	private static string GetRotKey(int x, int y)
	{
		return $"rot_{x}_{y}";
	}

	private void InstantiateBlocks()
	{
		RefreshCells();
	}

	private void SetFocusCell(int x, int y)
	{
		OnBlockClicked(x, y);
	}

	public void MoveFocus(int dx, int dy)
	{
		if (size > 0)
		{
			int num = ((m_LastSelectedIndex >= 0) ? (m_LastSelectedIndex / size) : 0);
			int num2 = ((m_LastSelectedIndex >= 0) ? (m_LastSelectedIndex % size) : 0);
			SetFocusCell(num + dx, num2 + dy);
		}
	}

	public void SubmitFocusedCell()
	{
		if (m_LastSelectedIndex >= 0 && size > 0)
		{
			int x = m_LastSelectedIndex / size;
			int y = m_LastSelectedIndex % size;
			GetCellPipeBlock(x, y)?.Submit();
		}
	}

	private void OnBlockClicked(int x, int y)
	{
		if (pipeBlockList == null || x < 0 || x >= size || y < 0 || y >= size)
		{
			return;
		}
		BringClickedBlockToFront(x, y);
		if (m_LastSelectedIndex >= 0)
		{
			int num = m_LastSelectedIndex / size;
			int num2 = m_LastSelectedIndex % size;
			if (x == num && y == num2)
			{
				return;
			}
			GetCellPipeBlock(num, num2)?.SetSelected(selected: false);
		}
		CellPipeBlock cellPipeBlock = GetCellPipeBlock(x, y);
		cellPipeBlock?.SetSelected(selected: true);
		m_LastSelectedIndex = x * size + y;
		FocusRotateStateChanged?.Invoke(cellPipeBlock?.CanRotate ?? false);
	}

	private void BringClickedBlockToFront(int x, int y)
	{
		int boardIndex = x * size + y;
		if (!TryGetListGroupAndIndexByBoardIndex(boardIndex, out var listGroup, out var listIndex))
		{
			return;
		}
		LList pipeBlockListByGroup = GetPipeBlockListByGroup(listGroup);
		if (pipeBlockListByGroup == null)
		{
			return;
		}
		pipeBlockListByGroup.transform.SetAsLastSibling();
		CellPipeBlock cellPipeBlock = GetCellPipeBlock(x, y);
		if (cellPipeBlock == null)
		{
			return;
		}
		Transform transform = cellPipeBlock?.gameObject.transform;
		if (!(transform == null) && !(transform.parent != pipeBlockListByGroup.transform))
		{
			int num = pipeBlockListByGroup.transform.childCount - 1;
			if (num >= 0 && transform.GetSiblingIndex() != num)
			{
				transform.SetAsLastSibling();
				SyncListMappingAfterCellMoved(pipeBlockListByGroup, listGroup, boardIndex, listIndex);
			}
		}
	}

	private bool TryGetListGroupAndIndexByBoardIndex(int boardIndex, out PipeBlockListGroup listGroup, out int listIndex)
	{
		listIndex = m_BoardIndicesInListA.IndexOf(boardIndex);
		if (listIndex >= 0)
		{
			listGroup = PipeBlockListGroup.A;
			return true;
		}
		listIndex = m_BoardIndicesInListB.IndexOf(boardIndex);
		if (listIndex >= 0)
		{
			listGroup = PipeBlockListGroup.B;
			return true;
		}
		listIndex = m_BoardIndicesInListC.IndexOf(boardIndex);
		if (listIndex >= 0)
		{
			listGroup = PipeBlockListGroup.C;
			return true;
		}
		listGroup = PipeBlockListGroup.A;
		listIndex = -1;
		return false;
	}

	private void SyncListMappingAfterCellMoved(LList targetList, PipeBlockListGroup listGroup, int boardIndex, int oldListIndex)
	{
		List<int> boardIndexMapByGroup = GetBoardIndexMapByGroup(listGroup);
		if (boardIndexMapByGroup == null || oldListIndex < 0 || oldListIndex >= boardIndexMapByGroup.Count || oldListIndex == boardIndexMapByGroup.Count - 1)
		{
			return;
		}
		boardIndexMapByGroup.RemoveAt(oldListIndex);
		boardIndexMapByGroup.Add(boardIndex);
		if (targetList.tableComponent != null)
		{
			targetList.tableComponent.Clear();
		}
		for (int i = 0; i < boardIndexMapByGroup.Count; i++)
		{
			if (m_CellByBoardIndex.TryGetValue(boardIndexMapByGroup.get_Item(i), out var value))
			{
				targetList.SetTableComponent(bAdd: true, i, value);
			}
		}
	}

	private void ResetBlockClickedStatus()
	{
		if (pipeBlockList != null && m_LastSelectedIndex >= 0)
		{
			int x = m_LastSelectedIndex / size;
			int y = m_LastSelectedIndex % size;
			GetCellPipeBlock(x, y)?.SetSelected(selected: false);
			m_LastSelectedIndex = -1;
		}
	}

	private void UpdateBlockRotationData(int x, int y, int deltaQuarterTurns)
	{
		PipeBlock pipeBlock = pipeBlockList[x][y];
		if (pipeBlock != null)
		{
			int num = (pipeBlock.currentRotate + deltaQuarterTurns) % 4;
			if (num < 0)
			{
				num += 4;
			}
			pipeBlock.currentRotate = (short)num;
		}
	}

	private void RotateBlockView(int x, int y, int deltaQuarterTurns)
	{
		GetCellPipeBlock(x, y)?.Rotate();
	}

	protected virtual string GetSpritePath(PipeBlockType type)
	{
		return string.Empty;
	}

	public void OnPipeBlockRotated(int x, int y)
	{
		if (!m_IsResetting)
		{
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_JSG_Rotate");
			TimerMgr.instance.Once((float d) =>
			{
				PlayTwistAnimation();
			}, 0.46f);
		}
		HashSet<(int, int, int, int)> oldFlowEdges = new HashSet<(int, int, int, int)>(m_ActiveFlowEdges);
		PlayClickedBlockDisconnectEffect(x, y);
		HashSet<(int, int)> hashSet = new HashSet<(int, int)>(connectedNodes);
		UpdateConnectedNodes();
		IEnumerable<(int, int)> enumerable = connectedNodes.Except(hashSet);
		IEnumerable<(int, int)> enumerable2 = hashSet.Except(connectedNodes);
		foreach (var (x2, y2) in enumerable)
		{
			ShowConnectedEffect(x2, y2);
		}
		foreach (var (x3, y3) in enumerable2)
		{
			HideConnectedEffect(x3, y3);
		}
		RefreshAllConnectedVisual();
		HashSet<(int, int, int, int)> hashSet2 = BuildConnectedFlowEdges();
		m_ActiveFlowEdges.Clear();
		m_ActiveFlowEdges.UnionWith(hashSet2);
		ScheduleChangedFlowEdgesEffect(x, y, oldFlowEdges, hashSet2);
		if (!IsConnectedToEnd() || isEnd)
		{
			return;
		}
		isEnd = true;
		TriggerEndCompletionEffects(x, y);
		foreach (CellPipeBlock value in m_CellByBoardIndex.Values)
		{
			value.cellBlockData.lightened = true;
		}
		PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(playableID);
		if (unit != null)
		{
			unit.node.DoCustomEvent(0, 4396, null);
			PlayableUnitHelper.SetPlayableUnitFinish(unit);
		}
		TimerMgr.instance.Stop(m_Timer);
		m_Timer = TimerMgr.instance.Once((float d) =>
		{
			TimerMgr.instance.Stop(m_Timer);
			if (UIManager.GetPage("pagePlayablePipePuzzle") != null)
			{
				UIManager.Close("pagePlayablePipePuzzle");
			}
			m_Timer = 0;
		}, 2f);
	}

	private void TriggerEndCompletionEffects(int clickedX, int clickedY)
	{
		CellPipeBlock clickedModule = GetCellPipeBlock(clickedX, clickedY);
		if (clickedModule == null || clickedModule.cellBlockData == null)
		{
			return;
		}
		if (m_EndBlockAnimTimer != 0)
		{
			TimerMgr.instance.Stop(m_EndBlockAnimTimer);
			m_EndBlockAnimTimer = 0;
		}
		bool isEndType = clickedModule.cellBlockData.type == PipeBlockType.End;
		bool flag = endPositions.Count == 1;
		List<CellPipeBlock> endModulesToPlay = new List<CellPipeBlock>();
		foreach (var (num, num2) in endPositions)
		{
			if (connectedNodes.Contains((num, num2)))
			{
				CellPipeBlock cellPipeBlock = GetCellPipeBlock(num, num2);
				if (cellPipeBlock != null && cellPipeBlock.cellBlockData != null && cellPipeBlock.cellBlockData.type == PipeBlockType.End && !cellPipeBlock.cellBlockData.lightened)
				{
					endModulesToPlay.Add(cellPipeBlock);
				}
			}
		}
		if (flag)
		{
			if (isEndType)
			{
				clickedModule.PlayEndBlockAnimation();
				if (m_endfx != null)
				{
					m_endfx.transform.position = clickedModule.gameObject.transform.position;
				}
				PlayEndAnimation();
			}
			else if (endModulesToPlay.Count > 0 && m_endfx != null)
			{
				m_endfx.transform.position = endModulesToPlay.get_Item(0).gameObject.transform.position;
			}
			m_EndBlockAnimTimer = TimerMgr.instance.Once((float d) =>
			{
				if (clickedModule == null || clickedModule.cellBlockData == null)
				{
					TimerMgr.instance.Stop(m_EndBlockAnimTimer);
					m_EndBlockAnimTimer = 0;
				}
				else
				{
					if (isEndType)
					{
						clickedModule.PlayEndBlockConnectAnimation();
					}
					else
					{
						foreach (CellPipeBlock item in endModulesToPlay)
						{
							if (item != null && item.cellBlockData != null)
							{
								item.PlayEndBlockConnectAnimation();
								item.PlayEndBlockCellAnimation();
							}
						}
						PlayEndAnimation();
					}
					TimerMgr.instance.Stop(m_EndBlockAnimTimer);
					m_EndBlockAnimTimer = 0;
				}
			}, 0.495f);
			return;
		}
		if (isEndType)
		{
			clickedModule.PlayEndBlockAnimation();
			if (m_endfx != null)
			{
				m_endfx.transform.position = clickedModule.gameObject.transform.position;
			}
			PlayEndAnimation();
		}
		else if (m_endfx != null && m_pipePuzzlePlayBg != null)
		{
			m_endfx.transform.position = m_pipePuzzlePlayBg.position;
		}
		m_EndBlockAnimTimer = TimerMgr.instance.Once((float d) =>
		{
			if (clickedModule == null || clickedModule.cellBlockData == null)
			{
				TimerMgr.instance.Stop(m_EndBlockAnimTimer);
				m_EndBlockAnimTimer = 0;
			}
			else
			{
				if (isEndType)
				{
					clickedModule.PlayEndBlockConnectAnimation();
					foreach (CellPipeBlock item2 in endModulesToPlay)
					{
						if (item2 != null && item2.cellBlockData != null && item2 != clickedModule)
						{
							item2.PlayEndBlockCellAnimation();
						}
					}
				}
				else
				{
					foreach (CellPipeBlock item3 in endModulesToPlay)
					{
						if (item3 != null && item3.cellBlockData != null)
						{
							item3.PlayEndBlockCellAnimation();
						}
					}
					PlayEndAnimation();
				}
				TimerMgr.instance.Stop(m_EndBlockAnimTimer);
				m_EndBlockAnimTimer = 0;
			}
		}, 0.495f);
	}

	protected virtual void PlayFlowEffect(int fromX, int fromY, int toX, int toY, bool connected = true)
	{
		CellPipeBlock cellPipeBlock = GetCellPipeBlock(fromX, fromY);
		CellPipeBlock cellPipeBlock2 = GetCellPipeBlock(toX, toY);
		bool connectedToStart = IsConnectedToStart(fromX, fromY);
		bool connectedToStart2 = IsConnectedToStart(toX, toY);
		cellPipeBlock?.ShowConnectedEffect(toX - fromX, toY - fromY, connected, connectedToStart);
		cellPipeBlock2?.ShowConnectedEffect(fromX - toX, fromY - toY, connected, connectedToStart2);
	}

	protected virtual void PlayNoFlowEffect(int fromX, int fromY, int toX, int toY)
	{
		PlayFlowEffect(fromX, fromY, toX, toY, connected: false);
	}

	protected virtual void PlayFlowEffectFromStart(int startX, int startY)
	{
	}

	private void UpdateConnectedNodes()
	{
		if (pipeBlockList == null || size <= 0)
		{
			return;
		}
		connectedNodes.Clear();
		connectedNodeParent.Clear();
		Queue<(int, int)> val = new Queue<(int, int)>();
		foreach (var startPosition in startPositions)
		{
			val.Enqueue(startPosition);
			connectedNodes.Add(startPosition);
		}
		while (val.Count > 0)
		{
			(int, int) tuple = val.Dequeue();
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			PipeBlock pipeBlock = pipeBlockList[item][item2];
			if (pipeBlock == null)
			{
				continue;
			}
			for (int i = 0; i < 4; i++)
			{
				int num = item + dx[i];
				int num2 = item2 + dy[i];
				if (num >= 0 && num < size && num2 >= 0 && num2 < size && !connectedNodes.Contains((num, num2)))
				{
					PipeBlock pipeBlock2 = pipeBlockList[num][num2];
					if (pipeBlock2 != null && pipeBlock.IsConnected(pipeBlock2, i))
					{
						connectedNodes.Add((num, num2));
						connectedNodeParent.set_Item((num, num2), (item, item2));
						val.Enqueue((num, num2));
					}
				}
			}
		}
	}

	public bool IsConnectedToStart(int x, int y)
	{
		return connectedNodes.Contains((x, y));
	}

	public bool IsConnectedToEnd()
	{
		if (endPositions.Count == 0)
		{
			return false;
		}
		foreach (var endPosition in endPositions)
		{
			if (!connectedNodes.Contains(endPosition))
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<(int x, int y)> GetConnectedNodes()
	{
		return connectedNodes;
	}

	private void ShowConnectedEffect(int x, int y)
	{
		ApplyBlockConnectedVisual(x, y, connected: true);
	}

	private void PlayClickedBlockDisconnectEffect(int clickedX, int clickedY)
	{
		GetCellPipeBlock(clickedX, clickedY)?.HideAllActiveConnectedEffects();
	}

	private void ScheduleChangedFlowEdgesEffect(int clickedX, int clickedY, HashSet<(int fromX, int fromY, int toX, int toY)> oldFlowEdges, HashSet<(int fromX, int fromY, int toX, int toY)> newFlowEdges)
	{
		if (m_FlowStateChangeTimer == 0)
		{
			m_PendingOldFlowEdges.Clear();
			m_PendingOldFlowEdges.UnionWith(oldFlowEdges);
			m_PendingClickedBlocks.Clear();
		}
		else
		{
			TimerMgr.instance.Stop(m_FlowStateChangeTimer);
			m_FlowStateChangeTimer = 0;
		}
		if (!m_PendingClickedBlocks.Contains((clickedX, clickedY)))
		{
			m_PendingClickedBlocks.Add((clickedX, clickedY));
		}
		m_FlowStateChangeTimer = TimerMgr.instance.Once((float d) =>
		{
			foreach (var (x, y) in m_PendingClickedBlocks)
			{
				GetCellPipeBlock(x, y)?.ResetConnectedEffect();
			}
			foreach (var (fromX, fromY, toX, toY) in m_PendingOldFlowEdges.Except(newFlowEdges))
			{
				PlayNoFlowEffect(fromX, fromY, toX, toY);
			}
			HashSet<(int, int, int, int)> hashSet = new HashSet<(int, int, int, int)>(newFlowEdges.Except(m_PendingOldFlowEdges));
			foreach (var newFlowEdge in newFlowEdges)
			{
				int item = newFlowEdge.fromX;
				int item2 = newFlowEdge.fromY;
				int item3 = newFlowEdge.toX;
				int item4 = newFlowEdge.toY;
				for (int i = 0; i < m_PendingClickedBlocks.Count; i++)
				{
					var (num, num2) = m_PendingClickedBlocks.get_Item(i);
					if ((item == num && item2 == num2) || (item3 == num && item4 == num2))
					{
						hashSet.Add((item, item2, item3, item4));
						break;
					}
				}
			}
			if (hashSet.Count > 0)
			{
				AudioManager.Play("Play_SFX_World_GPO_Puzzle_JSG_Flow");
			}
			foreach (var (fromX2, fromY2, toX2, toY2) in hashSet)
			{
				PlayFlowEffect(fromX2, fromY2, toX2, toY2);
			}
			foreach (var (num3, num4) in connectedNodes)
			{
				if (!connectedNodeParent.ContainsKey((num3, num4)))
				{
					PlayFlowEffectFromStart(num3, num4);
				}
			}
			m_PendingOldFlowEdges.Clear();
			m_PendingClickedBlocks.Clear();
			TimerMgr.instance.Stop(m_FlowStateChangeTimer);
			m_FlowStateChangeTimer = 0;
		}, 0.495f);
	}

	private void HideConnectedEffect(int x, int y)
	{
		ApplyBlockConnectedVisual(x, y, connected: false);
	}

	private void RefreshAllFlowDirections()
	{
		HashSet<(int, int, int, int)> hashSet = BuildConnectedFlowEdges();
		foreach (var (fromX, fromY, toX, toY) in m_ActiveFlowEdges.Except(hashSet))
		{
			PlayNoFlowEffect(fromX, fromY, toX, toY);
		}
		foreach (CellPipeBlock value in m_CellByBoardIndex.Values)
		{
			value?.ResetConnectedEffect();
		}
		foreach (var (fromX2, fromY2, toX2, toY2) in hashSet)
		{
			PlayFlowEffect(fromX2, fromY2, toX2, toY2);
		}
		m_ActiveFlowEdges.Clear();
		m_ActiveFlowEdges.UnionWith(hashSet);
		foreach (var (num, num2) in connectedNodes)
		{
			if (!connectedNodeParent.ContainsKey((num, num2)))
			{
				PlayFlowEffectFromStart(num, num2);
			}
		}
	}

	private HashSet<(int fromX, int fromY, int toX, int toY)> BuildConnectedFlowEdges()
	{
		HashSet<(int, int, int, int)> hashSet = new HashSet<(int, int, int, int)>();
		foreach (var connectedNode in connectedNodes)
		{
			int item = connectedNode.x;
			int item2 = connectedNode.y;
			PipeBlock pipeBlock = pipeBlockList[item][item2];
			if (pipeBlock == null)
			{
				continue;
			}
			for (int i = 1; i <= 2; i++)
			{
				int num = item + dx[i];
				int num2 = item2 + dy[i];
				if (num >= 0 && num < size && num2 >= 0 && num2 < size && connectedNodes.Contains((num, num2)))
				{
					PipeBlock pipeBlock2 = pipeBlockList[num][num2];
					if (pipeBlock2 != null && pipeBlock.IsConnected(pipeBlock2, i))
					{
						hashSet.Add((item, item2, num, num2));
					}
				}
			}
		}
		return hashSet;
	}

	private void RefreshAllConnectedVisual()
	{
		for (int i = 0; i < size; i++)
		{
			for (int j = 0; j < size; j++)
			{
				ApplyBlockConnectedVisual(i, j, connectedNodes.Contains((i, j)));
			}
		}
	}

	private void ApplyBlockConnectedVisual(int x, int y, bool connected)
	{
		GetCellPipeBlock(x, y)?.SetConnectionStatus(connected);
	}

	private void BuildBoardListMapping()
	{
		m_BoardIndicesInListA.Clear();
		m_BoardIndicesInListB.Clear();
		m_BoardIndicesInListC.Clear();
		if (pipeBlockList == null)
		{
			return;
		}
		for (int i = 0; i < size; i++)
		{
			for (int j = 0; j < size; j++)
			{
				int item = i * size + j;
				switch (GetListGroupByBlockType(pipeBlockList[i][j].type))
				{
				case PipeBlockListGroup.A:
					m_BoardIndicesInListA.Add(item);
					break;
				case PipeBlockListGroup.B:
					m_BoardIndicesInListB.Add(item);
					break;
				case PipeBlockListGroup.C:
					m_BoardIndicesInListC.Add(item);
					break;
				}
			}
		}
	}

	private void ClearListTableComponent(LList list)
	{
		if (list?.tableComponent != null)
		{
			list.tableComponent.Clear();
		}
	}

	private LList GetPipeBlockListByGroup(PipeBlockListGroup group)
	{
		return group switch
		{
			PipeBlockListGroup.A => m_pipeBlockListA, 
			PipeBlockListGroup.B => m_pipeBlockListB, 
			_ => m_pipeBlockListC, 
		};
	}

	private int GetBoardIndexByListIndex(PipeBlockListGroup group, int listIndex)
	{
		List<int> boardIndexMapByGroup = GetBoardIndexMapByGroup(group);
		if (boardIndexMapByGroup == null || listIndex < 0 || listIndex >= boardIndexMapByGroup.Count)
		{
			return -1;
		}
		return boardIndexMapByGroup.get_Item(listIndex);
	}

	private List<int> GetBoardIndexMapByGroup(PipeBlockListGroup group)
	{
		return group switch
		{
			PipeBlockListGroup.A => m_BoardIndicesInListA, 
			PipeBlockListGroup.B => m_BoardIndicesInListB, 
			_ => m_BoardIndicesInListC, 
		};
	}

	private PipeBlockListGroup GetListGroupByBlockType(PipeBlockType type)
	{
		switch (type)
		{
		case PipeBlockType.Blank:
			return PipeBlockListGroup.A;
		case PipeBlockType.End:
		case PipeBlockType.Start:
			return PipeBlockListGroup.C;
		default:
			return PipeBlockListGroup.B;
		}
	}

	private void ApplyBoardRootSizeAndPosition(RectTransform root, RectTransform template)
	{
		if (!(root == null) && !(template == null))
		{
			root.sizeDelta = template.sizeDelta;
			root.localPosition = template.localPosition;
		}
	}

	private void DisableBoardRootGridLayout(RectTransform root)
	{
	}

	private void CacheGridLayoutParams(RectTransform gridContent)
	{
		GridLayoutGroup component = gridContent.GetComponent<GridLayoutGroup>();
		if (component != null)
		{
			m_CurrentGridCellSize = component.cellSize;
			m_CurrentGridSpacing = component.spacing;
			m_CurrentGridPadding = new RectOffset(component.padding.left, component.padding.right, component.padding.top, component.padding.bottom);
		}
		else
		{
			Vector2 currentGridCellSize = ((size > 0) ? new Vector2(gridContent.rect.width / (float)size, gridContent.rect.height / (float)size) : Vector2.zero);
			m_CurrentGridCellSize = currentGridCellSize;
			m_CurrentGridSpacing = Vector2.zero;
			m_CurrentGridPadding = new RectOffset();
		}
	}

	private void ApplyCellManualLayout(RectTransform cellRect, int x, int y)
	{
		if (!(cellRect == null))
		{
			cellRect.anchorMin = new Vector2(0f, 1f);
			cellRect.anchorMax = new Vector2(0f, 1f);
			cellRect.pivot = new Vector2(0.5f, 0.5f);
			cellRect.sizeDelta = m_CurrentGridCellSize;
			float x2 = (float)m_CurrentGridPadding.left + m_CurrentGridCellSize.x * 0.5f + (float)y * (m_CurrentGridCellSize.x + m_CurrentGridSpacing.x);
			float y2 = 0f - ((float)m_CurrentGridPadding.top + m_CurrentGridCellSize.y * 0.5f + (float)x * (m_CurrentGridCellSize.y + m_CurrentGridSpacing.y));
			cellRect.anchoredPosition = new Vector2(x2, y2);
		}
	}

	private int GetPipeBlockSiblingIndex(int boardIndex, PipeBlockListGroup listGroup)
	{
		return -1;
	}

	private void TrySetPipeBlockSiblingIndex(LList list, RectTransform cellRect, int boardIndex, PipeBlockListGroup listGroup)
	{
		if (!(list == null) && !(cellRect == null))
		{
			int pipeBlockSiblingIndex = GetPipeBlockSiblingIndex(boardIndex, listGroup);
			if (pipeBlockSiblingIndex >= 0)
			{
				int b = Mathf.Max(0, list.transform.childCount - 1);
				cellRect.SetSiblingIndex(Mathf.Min(pipeBlockSiblingIndex, b));
			}
		}
	}

	private CellPipeBlock GetCellPipeBlock(int x, int y)
	{
		if (x < 0 || y < 0 || x >= size || y >= size)
		{
			return null;
		}
		int key = x * size + y;
		if (m_CellByBoardIndex.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	private void SetAllBlockInteractable(bool interactable)
	{
		foreach (CellPipeBlock value in m_CellByBoardIndex.Values)
		{
			value?.SetInteractable(interactable);
		}
	}

	public void PlayEndAnimation()
	{
		m_endfx.SetActive(_active: true);
		m_endfxAnim?.Play("anim_pipepuzzle_cell_endfx");
		AudioManager.Play("Play_SFX_World_GPO_Puzzle_JSG_Solved");
	}

	public void PlayTwistAnimation()
	{
		m_twistAnimator?.SetTrigger("twist");
	}

	public void PlayResetAnimation()
	{
		m_resetAnim.Play("anim_pipepuzzle_reset");
	}
}
