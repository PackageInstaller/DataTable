using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SelectGridManager : HotBehaviour
{
	private const float diffuseSpeed = 0.05f;

	public const int INIT_GRID_COUNT = 13;

	public const int ADD_GRID_COUNT = 13;

	private SelectGridPool _pool;

	private bool _maskRevert = true;

	private List<Vector2> _boundarys = new List<Vector2>();

	private List<BaseSelectGrid> _gridRecord = new List<BaseSelectGrid>();

	private List<BaseSelectGrid.Dir> _gridDirRecord = new List<BaseSelectGrid.Dir>();

	public bool isShowDengerous;

	private DengerousGridsPool _dengerousGridsPool;

	public static SelectGridManager inst
	{
		[CompilerGenerated]
		get
		{
			return MapCtrl.inst.selectGrids;
		}
	}

	public static SelectGridManager Show(Transform parent)
	{
		GameObject gameObject = new GameObject("SelectGrid");
		gameObject.transform.SetParent(parent);
		gameObject.transform.rotation = Quaternion.Euler(Vector3.zero);
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		SelectGridManager selectGridManager = gameObject.AddHotComponent<SelectGridManager>();
		selectGridManager.Init();
		return selectGridManager;
	}

	public void HideGrids(MapGridType type)
	{
		_pool.Recycle(type);
	}

	public void ShowFormationGrids(List<GridVector> pos)
	{
		ShowGrids(pos, GridVector.zero, MapGridType.Formation);
	}

	public void HideAllFormation()
	{
		HideGrids(MapGridType.Formation);
	}

	public void HighlightFormationGrid(GameObject selectGrid)
	{
	}

	public void ResetFormationGrid(GameObject selectGrid)
	{
	}

	public void ShowGrids(List<GridVector> pos, GridVector curPos, MapGridType gridType, bool yieldShow = true)
	{
		SelectGridShowParam selectGridShowParam = new SelectGridShowParam();
		selectGridShowParam.pos = pos;
		selectGridShowParam.mapGridType = gridType;
		BattleEventSystem.Inst.DispatchEvent(83, selectGridShowParam);
		List<BaseSelectGrid> grids = _pool.GetGrids(gridType, pos.Count);
		int num = int.MaxValue;
		bool flag = NeedYieldShow(gridType);
		if (flag)
		{
			num = GetMinDistance(pos, curPos);
		}
		int count = grids.Count;
		for (int i = 0; i < count; i++)
		{
			GridVector gridVector = pos.get_Item(i);
			float yield = 0f;
			if (flag)
			{
				yield = CalcYieldShowTime(gridVector, curPos, num);
			}
			grids.get_Item(i).Show(gridVector, MapCtrl.ToWorldPosWithHeight(gridVector, offsetForZFight: true), gridType, yield);
		}
		if (GameCtrl.inst.isInFighting)
		{
			ElementsClickFeedBack.inst.EnableClick(enable: false);
		}
	}

	private bool NeedYieldShow(MapGridType gridType)
	{
		if (gridType == MapGridType.Skill || gridType == MapGridType.Bomb || gridType == MapGridType.Attackable || gridType == MapGridType.TargetCombo || gridType == MapGridType.DoubleCover)
		{
			return true;
		}
		return false;
	}

	private float CalcYieldShowTime(GridVector pos, GridVector center, float minDistance)
	{
		return ((float)pos.ManhattanDistanceTo(center) - minDistance + 1f) * 0.05f;
	}

	private int GetMinDistance(List<GridVector> pos, GridVector center)
	{
		int num = int.MaxValue;
		for (int i = 0; i < pos.Count; i++)
		{
			num = Mathf.Min(num, pos.get_Item(i).ManhattanDistanceTo(center));
		}
		return num;
	}

	public List<IDarkAndLit> GetCurSelectGrids()
	{
		List<IDarkAndLit> list = new List<IDarkAndLit>();
		Dictionary<int, GridVector> usingPos = _pool.GetUsingPos();
		foreach (KeyValuePair<int, GridVector> item in usingPos)
		{
			list.Add(MapGridLayout.inst.GetByPos(item.Value));
		}
		return list;
	}

	public void SetMaskRevertState(bool maskRevert)
	{
		_maskRevert = maskRevert;
	}

	public void RecycleAll()
	{
		if (_maskRevert)
		{
			BattleMask.inst.Revert();
		}
		UnitSignCtrl.inst.ResetCanBeAttakedState();
		UnitSignCtrl.inst.ResetCanBeAttakedRightNowState();
		UnitSignCtrl.inst.ResetCanBeSkillSelectedUnit();
		UnitSignCtrl.inst.ResetCannotBeAttackedState();
		_pool.RecycleAll();
		if (GameCtrl.inst.isInFighting)
		{
			ElementsClickFeedBack.inst.EnableClick(enable: true);
		}
	}

	public BaseSelectGrid GetByPos(GridVector relativePos)
	{
		List<BaseSelectGrid> allUsingGrids = _pool.GetAllUsingGrids();
		for (int i = 0; i < allUsingGrids.Count; i++)
		{
			if (allUsingGrids.get_Item(i).pos == relativePos)
			{
				return allUsingGrids.get_Item(i);
			}
		}
		return null;
	}

	public BaseSelectGrid GetGridCtrlByGO(GameObject go)
	{
		List<BaseSelectGrid> allUsingGrids = _pool.GetAllUsingGrids();
		for (int i = 0; i < allUsingGrids.Count; i++)
		{
			if (allUsingGrids.get_Item(i).gameObject == go)
			{
				return allUsingGrids.get_Item(i);
			}
		}
		return null;
	}

	public void ShowBoundary(MapGridType mapGridType)
	{
		if (mapGridType == MapGridType.Walkable || mapGridType == MapGridType.Skill || mapGridType == MapGridType.SkillGreen)
		{
			List<BaseSelectGrid> usingGrids = _pool.GetUsingGrids(mapGridType);
			Boundary(usingGrids);
		}
	}

	private void Boundary(List<BaseSelectGrid> usingGrids)
	{
		_boundarys.Clear();
		_gridRecord.Clear();
		_gridDirRecord.Clear();
		int count = usingGrids.Count;
		for (int i = 0; i < count; i++)
		{
			BaseSelectGrid grid = usingGrids.get_Item(i);
			CheckOneBoundary(BaseSelectGrid.Dir.top, grid, _boundarys, _gridRecord, _gridDirRecord);
			CheckOneBoundary(BaseSelectGrid.Dir.bottom, grid, _boundarys, _gridRecord, _gridDirRecord);
			CheckOneBoundary(BaseSelectGrid.Dir.left, grid, _boundarys, _gridRecord, _gridDirRecord);
			CheckOneBoundary(BaseSelectGrid.Dir.right, grid, _boundarys, _gridRecord, _gridDirRecord);
		}
		int count2 = _gridRecord.Count;
		for (int j = 0; j < count2; j++)
		{
			_gridRecord.get_Item(j).ShowBoundaryV2(_gridDirRecord.get_Item(j));
		}
	}

	private void CheckOneBoundary(BaseSelectGrid.Dir dir, BaseSelectGrid grid, List<Vector2> boundarys, List<BaseSelectGrid> gridRecords, List<BaseSelectGrid.Dir> gridDirRecord)
	{
		Vector2 boundaryPos = grid.GetBoundaryPos(dir);
		int num = boundarys.IndexOf(boundaryPos);
		if (num != -1)
		{
			boundarys.RemoveAt(num);
			gridRecords.RemoveAt(num);
			gridDirRecord.RemoveAt(num);
		}
		else
		{
			boundarys.Add(boundaryPos);
			gridRecords.Add(grid);
			gridDirRecord.Add(dir);
		}
	}

	public void ShowDengerousArea()
	{
		isShowDengerous = true;
		_dengerousGridsPool.ShowDengerousArea();
	}

	public void HideDengerousArea()
	{
		isShowDengerous = false;
		_dengerousGridsPool.HideDengerousArea();
	}

	public void DarkDengerousForTest(float color)
	{
		BattleMask.MASK_DENGEROUS_COLOR = new Color(color, color, color, 1f);
		_dengerousGridsPool.DarkGridForDengerous();
	}

	private void Init()
	{
		_dengerousGridsPool = new DengerousGridsPool(gameObject);
		_dengerousGridsPool.CreateNewGrid(13);
		_dengerousGridsPool.AddEvent();
		_pool = new SelectGridPool();
		_pool.Init(transform);
		_pool.GetGrids(MapGridType.Walkable, 13);
		_pool.GetGrids(MapGridType.Attackable, 13);
		_pool.GetGrids(MapGridType.Skill, 13);
	}

	private void OnDestroy()
	{
		_dengerousGridsPool.RemoveEvent();
	}
}
