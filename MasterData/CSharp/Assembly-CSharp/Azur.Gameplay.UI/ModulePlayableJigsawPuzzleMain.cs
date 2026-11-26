using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class ModulePlayableJigsawPuzzleMain : UIModule
{
	private const string ON_DROP = "onDrop";

	private LDropZoneBinderWrap<UnityAction<int>> m_onDrop;

	private const string BLOCK_LIST_ROOT = "BlockListRoot";

	private const string BTN_RESET = "btn_reset";

	private const string PIPE_BLOCK_LIST = "PipeBlockList";

	private const string JIGSAW_PUZZLE_LIST = "jigsawPuzzleList";

	private const string PIPE_PUZZLE_MEDIUM = "pipePuzzleMedium";

	private const string GRID_CONTENT_MEDIUM = "gridContentMedium";

	private const string PIPE_PUZZLE_SMALL = "pipePuzzleSmall";

	private const string GRID_CONTENT_SMALL = "gridContentSmall";

	private const string PIPE_PUZZLE_BIG = "pipePuzzleBig";

	private const string GRID_CONTENT_BIG = "gridContentBig";

	private const string PIPE_PUZZLE_PLAY_BG = "pipePuzzlePlayBg";

	private RectTransform m_blockListRoot;

	private LButton m_btnReset;

	private LList m_pipeBlockList;

	private LList m_jigsawPuzzleList;

	private RectTransform m_pipePuzzleMedium;

	private RectTransform m_gridContentMedium;

	private RectTransform m_pipePuzzleSmall;

	private RectTransform m_gridContentSmall;

	private RectTransform m_pipePuzzleBig;

	private RectTransform m_gridContentBig;

	private RectTransform m_pipePuzzlePlayBg;

	private TableComponent<CellJigsawBlock> m_TableJigsawBlock;

	private TableComponent<CellJigsawPuzzle> m_TableJigsawPuzzle;

	private Dictionary<(int x, int y), (int x, int y)> connectedNodeParent = new Dictionary<(int, int), (int, int)>();

	private int widthCount;

	private int heightCount;

	private int blockSize = 135;

	private int padding = 3;

	private JigsawBlock[][] jigsawBlockList;

	private List<JigsawPuzzle> jigsawPuzzleList = new List<JigsawPuzzle>();

	private bool isEnd;

	private List<Vector2> jigsawPuzzleOriginPositions = new List<Vector2>();

	private string m_BlockPrefabPath;

	private int m_PlayableIdOverride;

	private Dictionary<JigsawPuzzleType, int> puzzleTypeDict = new Dictionary<JigsawPuzzleType, int>();

	private int m_JigsawPuzzleAmount;

	public int playableID;

	private int m_Timer;

	private int m_LastSelectedIndex = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_blockListRoot = bind.GetComponent<RectTransform>("BlockListRoot");
		m_btnReset = bind.GetComponent<LButton>("btn_reset");
		m_pipeBlockList = bind.GetComponent<LList>("PipeBlockList");
		m_jigsawPuzzleList = bind.GetComponent<LList>("jigsawPuzzleList");
		m_pipePuzzleMedium = bind.GetComponent<RectTransform>("pipePuzzleMedium");
		m_gridContentMedium = bind.GetComponent<RectTransform>("gridContentMedium");
		m_pipePuzzleSmall = bind.GetComponent<RectTransform>("pipePuzzleSmall");
		m_gridContentSmall = bind.GetComponent<RectTransform>("gridContentSmall");
		m_pipePuzzleBig = bind.GetComponent<RectTransform>("pipePuzzleBig");
		m_gridContentBig = bind.GetComponent<RectTransform>("gridContentBig");
		m_pipePuzzlePlayBg = bind.GetComponent<RectTransform>("pipePuzzlePlayBg");
		m_onDrop = new LDropZoneBinderWrap<UnityAction<int>>("onDrop", bind);
	}

	public override void Created()
	{
		m_btnReset.onClick.AddListener(OnClickReset);
		LList pipeBlockList = m_pipeBlockList;
		pipeBlockList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(pipeBlockList.onAddHandler, new Action<GameObject, int, bool>(OnList_AddJigsawBlock));
		LList lList = m_jigsawPuzzleList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnList_AddJigsawPuzzle));
		m_TableJigsawBlock = AddComponent<TableComponent<CellJigsawBlock>>();
		m_TableJigsawPuzzle = AddComponent<TableComponent<CellJigsawPuzzle>>();
		AddInputListeners();
	}

	private void OnList_AddJigsawBlock(GameObject go, int index, bool isReload)
	{
		CellJigsawBlock cellJigsawBlock = m_TableJigsawBlock.Spawn(go, index);
		int num = index % widthCount;
		int num2 = index / widthCount;
		m_pipeBlockList.SetTableComponent(bAdd: true, index, cellJigsawBlock);
		cellJigsawBlock.InitData(jigsawBlockList[num2][num], num, num2);
	}

	private void OnList_AddJigsawPuzzle(GameObject go, int index, bool isReload)
	{
		CellJigsawPuzzle cellJigsawPuzzle = m_TableJigsawPuzzle.Spawn(go, index);
		m_jigsawPuzzleList.SetTableComponent(bAdd: true, index, cellJigsawPuzzle);
		cellJigsawPuzzle.InitData(jigsawPuzzleList.get_Item(index), CheckSnap, OnDragBegin, OnDragEnd, RotatePuzzle);
	}

	private void RefreshCells(int count)
	{
		m_pipeBlockList.totalCount = count;
		m_pipeBlockList.ReloadData();
	}

	private void RefreshJigsawPuzzleCells(int count)
	{
		m_jigsawPuzzleList.totalCount = count;
		m_jigsawPuzzleList.ReloadData();
	}

	private void SetBoardSize()
	{
		int num = widthCount * blockSize + (widthCount + 1) * padding;
		int num2 = heightCount * blockSize + (heightCount + 1) * padding;
		m_blockListRoot.sizeDelta = new Vector2(num, num2);
	}

	public override void OnClose()
	{
		base.OnClose();
		RemoveInputListeners();
		AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnPlayableMiniGameUIClosed);
		if (m_Timer != 0)
		{
			TimerMgr.instance.Stop(m_Timer);
		}
	}

	private void OnClickReset()
	{
		if (isEnd)
		{
			return;
		}
		ResetAllBlocks();
		foreach (KeyValuePair<int, UIModule> item in m_jigsawPuzzleList.tableComponent)
		{
			if (item.Value is CellJigsawPuzzle cellJigsawPuzzle)
			{
				cellJigsawPuzzle.Reset();
			}
		}
	}

	private void RotateSelectedPuzzle(bool isPress)
	{
		if (!isPress)
		{
			return;
		}
		foreach (KeyValuePair<int, UIModule> item in m_jigsawPuzzleList.tableComponent)
		{
			if (item.Value is CellJigsawPuzzle { IsSelected: not false } cellJigsawPuzzle)
			{
				if (cellJigsawPuzzle.isValid)
				{
					ClearPlacedBoardBlocks(cellJigsawPuzzle);
					cellJigsawPuzzle.isValid = false;
				}
				cellJigsawPuzzle.RotateClockwise();
			}
		}
	}

	private void RotatePuzzle(CellJigsawPuzzle puzzle)
	{
		if (puzzle.isValid)
		{
			ClearPlacedBoardBlocks(puzzle);
			puzzle.isValid = false;
		}
		puzzle.RotateClockwise();
		OnDragEnd(puzzle);
	}

	private void AddInputListeners()
	{
		InputManager.AddKeyListener(EInputKeyType.ERotateJigsawPuzzle, RotateSelectedPuzzle);
	}

	private void RemoveInputListeners()
	{
		InputManager.RemoveKeyListener(EInputKeyType.ERotateJigsawPuzzle, RotateSelectedPuzzle);
	}

	public void Init(string data)
	{
		TryParseJigsawData(data);
		SetBoardSize();
		InstantiateBlocks();
		InstantiateJigsawPuzzles();
		m_onDrop.Add = DropTest;
	}

	private void DropTest(int idx)
	{
	}

	private void TryParseJigsawData(string blueprintIntParam)
	{
		string[] array = blueprintIntParam.Split('#');
		string[] array2 = array[0].Split('|');
		long num = long.Parse(array2[0]);
		widthCount = int.Parse(array2[1]);
		heightCount = int.Parse(array2[2]);
		jigsawBlockList = new JigsawBlock[heightCount][];
		for (int i = 0; i < heightCount; i++)
		{
			jigsawBlockList[i] = new JigsawBlock[widthCount];
			for (int j = 0; j < widthCount; j++)
			{
				jigsawBlockList[i][j] = new JigsawBlock(i, j, ((num >> i * widthCount + j) & 1) == 1);
			}
		}
		puzzleTypeDict.Clear();
		m_JigsawPuzzleAmount = 0;
		jigsawPuzzleList.Clear();
		if (array.Length > 1 && !string.IsNullOrEmpty(array[1]))
		{
			string[] array3 = array[1].Split('|');
			for (int k = 0; k + 1 < array3.Length; k += 2)
			{
				if (Enum.TryParse<JigsawPuzzleType>(array3[k], out var result) && int.TryParse(array3[k + 1], out var result2))
				{
					puzzleTypeDict.set_Item(result, result2);
					for (int l = 0; l < result2; l++)
					{
						jigsawPuzzleList.Add(new JigsawPuzzle(result, Vector2.zero));
					}
					m_JigsawPuzzleAmount += result2;
				}
			}
		}
		jigsawPuzzleOriginPositions.Clear();
		if (array.Length <= 2 || string.IsNullOrEmpty(array[2]))
		{
			return;
		}
		string[] array4 = array[2].Split('|');
		int num2 = array4.Length / 2;
		for (int m = 0; m < num2; m++)
		{
			if (float.TryParse(array4[m * 2], out var result3) && float.TryParse(array4[m * 2 + 1], out var result4))
			{
				jigsawPuzzleOriginPositions.Add(new Vector2(result3, result4));
			}
		}
		for (int n = 0; n < jigsawPuzzleList.Count; n++)
		{
			jigsawPuzzleList.get_Item(n).OriginPosition = jigsawPuzzleOriginPositions.get_Item(n % num2);
		}
	}

	private static int GetRequiredInt(Dictionary<string, int> dict, string key, int min)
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

	private void InstantiateBlocks()
	{
		RefreshCells(widthCount * heightCount);
	}

	private void InstantiateJigsawPuzzles()
	{
		RefreshJigsawPuzzleCells(m_JigsawPuzzleAmount);
	}

	private void CheckSnap()
	{
		ResetSnapPreviewBlocks();
		foreach (KeyValuePair<int, UIModule> item in m_jigsawPuzzleList.tableComponent)
		{
			if (!(item.Value is CellJigsawPuzzle { IsSelected: not false } cellJigsawPuzzle))
			{
				continue;
			}
			List<CellJigsawBlock> list = new List<CellJigsawBlock>();
			int num = 0;
			foreach (CellJigsawPuzzleBlock puzzleBlock in cellJigsawPuzzle.GetPuzzleBlocks())
			{
				num++;
				RectTransform component = puzzleBlock.gameObject.GetComponent<RectTransform>();
				if (component == null)
				{
					continue;
				}
				foreach (KeyValuePair<int, UIModule> item2 in m_pipeBlockList.tableComponent)
				{
					if (!(item2.Value is CellJigsawBlock cellJigsawBlock))
					{
						continue;
					}
					RectTransform component2 = cellJigsawBlock.gameObject.GetComponent<RectTransform>();
					if (!(component2 == null))
					{
						Vector3 position = component2.position;
						Vector2 point = component.InverseTransformPoint(position);
						if (component.rect.Contains(point))
						{
							list.Add(cellJigsawBlock);
						}
					}
				}
			}
			cellJigsawPuzzle.isPlaced = list.Count > 0;
			bool flag = list.Count > 0 && list.Count == num;
			foreach (CellJigsawBlock item3 in list)
			{
				if (item3.Status != JigsawBlockStatus.Empty || item3.cellBlockData.isObstacle)
				{
					flag = false;
					break;
				}
			}
			cellJigsawPuzzle.isValid = flag;
			JigsawBlockStatus jigsawBlockStatus = (flag ? JigsawBlockStatus.Valid : JigsawBlockStatus.Invalid);
			foreach (CellJigsawBlock item4 in list)
			{
				if (item4.Status != JigsawBlockStatus.Placed)
				{
					item4.Status = jigsawBlockStatus;
				}
			}
		}
	}

	private void ResetSnapPreviewBlocks()
	{
		foreach (KeyValuePair<int, UIModule> item in m_pipeBlockList.tableComponent)
		{
			if (item.Value is CellJigsawBlock cellJigsawBlock && (cellJigsawBlock.Status == JigsawBlockStatus.Valid || cellJigsawBlock.Status == JigsawBlockStatus.Invalid))
			{
				cellJigsawBlock.Status = JigsawBlockStatus.Empty;
			}
		}
	}

	private void ResetAllBlocks()
	{
		foreach (KeyValuePair<int, UIModule> item in m_pipeBlockList.tableComponent)
		{
			if (item.Value is CellJigsawBlock cellJigsawBlock)
			{
				cellJigsawBlock.Status = JigsawBlockStatus.Empty;
			}
		}
	}

	public void OnDragBegin(CellJigsawPuzzle puzzle)
	{
		if (puzzle.isValid)
		{
			ClearPlacedBoardBlocks(puzzle);
			puzzle.isValid = false;
		}
		foreach (KeyValuePair<int, UIModule> item in m_jigsawPuzzleList.tableComponent)
		{
			if (item.Value is CellJigsawPuzzle cellJigsawPuzzle && cellJigsawPuzzle != puzzle && !cellJigsawPuzzle.isValid && DoesPuzzleOverlapBoard(cellJigsawPuzzle))
			{
				cellJigsawPuzzle.ResetToOriginPosition();
				cellJigsawPuzzle.isValid = false;
				cellJigsawPuzzle.isPlaced = false;
			}
		}
	}

	private void ClearPlacedBoardBlocks(CellJigsawPuzzle puzzle)
	{
		foreach (CellJigsawPuzzleBlock puzzleBlock in puzzle.GetPuzzleBlocks())
		{
			RectTransform component = puzzleBlock.gameObject.GetComponent<RectTransform>();
			if (component == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, UIModule> item in m_pipeBlockList.tableComponent)
			{
				if (!(item.Value is CellJigsawBlock { Status: JigsawBlockStatus.Placed } cellJigsawBlock))
				{
					continue;
				}
				RectTransform component2 = cellJigsawBlock.gameObject.GetComponent<RectTransform>();
				if (!(component2 == null))
				{
					Vector2 point = component.InverseTransformPoint(component2.position);
					if (component.rect.Contains(point))
					{
						cellJigsawBlock.Status = JigsawBlockStatus.Empty;
					}
				}
			}
		}
	}

	private bool DoesPuzzleOverlapBoard(CellJigsawPuzzle puzzle)
	{
		foreach (CellJigsawPuzzleBlock puzzleBlock in puzzle.GetPuzzleBlocks())
		{
			RectTransform component = puzzleBlock.gameObject.GetComponent<RectTransform>();
			if (component == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, UIModule> item in m_pipeBlockList.tableComponent)
			{
				if (!(item.Value is CellJigsawBlock cellJigsawBlock))
				{
					continue;
				}
				RectTransform component2 = cellJigsawBlock.gameObject.GetComponent<RectTransform>();
				if (!(component2 == null))
				{
					Vector2 point = component.InverseTransformPoint(component2.position);
					if (component.rect.Contains(point))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void OnDragEnd(CellJigsawPuzzle puzzle)
	{
		ResetSnapPreviewBlocks();
		CellJigsawPuzzleBlock rotationCenterBlock = puzzle.GetRotationCenterBlock();
		if (rotationCenterBlock == null)
		{
			return;
		}
		RectTransform component = rotationCenterBlock.gameObject.GetComponent<RectTransform>();
		if (component == null)
		{
			return;
		}
		CellJigsawBlock cellJigsawBlock = null;
		foreach (KeyValuePair<int, UIModule> item in m_pipeBlockList.tableComponent)
		{
			if (!(item.Value is CellJigsawBlock cellJigsawBlock2))
			{
				continue;
			}
			RectTransform component2 = cellJigsawBlock2.gameObject.GetComponent<RectTransform>();
			if (!(component2 == null))
			{
				Vector2 point = component.InverseTransformPoint(component2.position);
				if (component.rect.Contains(point))
				{
					cellJigsawBlock = cellJigsawBlock2;
					break;
				}
			}
		}
		if (cellJigsawBlock == null)
		{
			if (!IsPuzzleInCollectionArea(puzzle))
			{
				puzzle.ResetToOriginPosition();
			}
			return;
		}
		puzzle.SnapRotationCenterToWorldPos(cellJigsawBlock.gameObject.GetComponent<RectTransform>().position);
		List<CellJigsawBlock> list = new List<CellJigsawBlock>();
		bool flag = true;
		foreach (CellJigsawPuzzleBlock puzzleBlock in puzzle.GetPuzzleBlocks())
		{
			RectTransform component3 = puzzleBlock.gameObject.GetComponent<RectTransform>();
			if (component3 == null)
			{
				flag = false;
				list.Add(null);
				continue;
			}
			CellJigsawBlock cellJigsawBlock3 = null;
			foreach (KeyValuePair<int, UIModule> item2 in m_pipeBlockList.tableComponent)
			{
				if (!(item2.Value is CellJigsawBlock cellJigsawBlock4))
				{
					continue;
				}
				RectTransform component4 = cellJigsawBlock4.gameObject.GetComponent<RectTransform>();
				if (!(component4 == null))
				{
					Vector2 point2 = component3.InverseTransformPoint(component4.position);
					if (component3.rect.Contains(point2))
					{
						cellJigsawBlock3 = cellJigsawBlock4;
						break;
					}
				}
			}
			if (cellJigsawBlock3 == null)
			{
				flag = false;
				list.Add(null);
				continue;
			}
			if (cellJigsawBlock3.Status != JigsawBlockStatus.Empty || cellJigsawBlock3.cellBlockData.isObstacle)
			{
				flag = false;
			}
			list.Add(cellJigsawBlock3);
		}
		puzzle.isValid = flag;
		JigsawBlockStatus jigsawBlockStatus = (flag ? JigsawBlockStatus.Placed : JigsawBlockStatus.Invalid);
		foreach (CellJigsawBlock item3 in list)
		{
			if (item3 != null && (flag || item3.Status != JigsawBlockStatus.Placed))
			{
				item3.Status = jigsawBlockStatus;
			}
		}
		if (flag && CheckJigsawComplete())
		{
			OnJigsawCompleted();
		}
	}

	private bool CheckJigsawComplete()
	{
		foreach (KeyValuePair<int, UIModule> item in m_pipeBlockList.tableComponent)
		{
			if (!(item.Value is CellJigsawBlock cellJigsawBlock))
			{
				continue;
			}
			if (cellJigsawBlock.cellBlockData.isObstacle)
			{
				if (cellJigsawBlock.Status != JigsawBlockStatus.Empty)
				{
					return false;
				}
			}
			else if (cellJigsawBlock.Status != JigsawBlockStatus.Placed)
			{
				return false;
			}
		}
		return true;
	}

	private void OnJigsawCompleted()
	{
		if (isEnd)
		{
			return;
		}
		isEnd = true;
		AzurWorld.PlayableUnitMgr.GetUnit(playableID)?.node.DoCustomEvent(0, 4396, null);
		TimerMgr.instance.Stop(m_Timer);
		m_Timer = TimerMgr.instance.Once((float d) =>
		{
			TimerMgr.instance.Stop(m_Timer);
			if (UIManager.GetPage("pagePlayableJigsawPuzzle") != null)
			{
				UIManager.Close("pagePlayableJigsawPuzzle");
			}
			m_Timer = 0;
		}, 2f);
	}

	private void ResetBlockStatus(CellJigsawBlock jigsawBlock)
	{
		jigsawBlock.Status = JigsawBlockStatus.Empty;
	}

	private bool IsPuzzleInCollectionArea(CellJigsawPuzzle puzzle)
	{
		RectTransform component = m_jigsawPuzzleList.gameObject.GetComponent<RectTransform>();
		if (component == null)
		{
			return false;
		}
		RectTransform component2 = puzzle.gameObject.GetComponent<RectTransform>();
		if (component2 == null)
		{
			return false;
		}
		Vector2 point = component.InverseTransformPoint(component2.position);
		return component.rect.Contains(point);
	}

	private void ShowConnectedEffect(int x, int y)
	{
		ApplyBlockConnectedVisual(x, y, connected: true);
	}

	private void HideConnectedEffect(int x, int y)
	{
		ApplyBlockConnectedVisual(x, y, connected: false);
	}

	private void RefreshAllConnectedVisual()
	{
	}

	private void ApplyBlockConnectedVisual(int x, int y, bool connected)
	{
	}
}
