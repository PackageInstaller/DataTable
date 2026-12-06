using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class RoguelikeRoomCtrl
{
	private FogOfWarCtrl _FOW;

	private Dictionary<int, List<GridVector>> _id2RoomGrids = new Dictionary<int, List<GridVector>>();

	private Dictionary<int, GridVector> _id2RoomCenter = new Dictionary<int, GridVector>();

	private Dictionary<int, RoomDoor> _id2RoomDoor = new Dictionary<int, RoomDoor>();

	private List<GridVector> _litGrids = new List<GridVector>();

	public static RoguelikeRoomCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return MapCtrl.inst.roguelikeRoomCtrl;
		}
	}

	public RoguelikeRoomCtrl()
	{
		MapGridData gridData = MapGridLayout.inst.gridData;
		List<MapGridItemData> lstDatas = gridData.lstDatas;
		for (int i = 0; i < lstDatas.Count; i++)
		{
			int roomId = lstDatas.get_Item(i).roomId;
			GridVector pos = lstDatas.get_Item(i).pos;
			if (_id2RoomGrids.ContainsKey(roomId))
			{
				_id2RoomGrids.get_Item(roomId).Add(pos);
				continue;
			}
			List<GridVector> value = new List<GridVector> { pos };
			_id2RoomGrids.Add(roomId, value);
		}
		foreach (KeyValuePair<int, List<GridVector>> id2RoomGrid in _id2RoomGrids)
		{
			RectInt rectBoundary = GridVectorHelper.GetRectBoundary(id2RoomGrid.Value);
			GridVector gridVector = new GridVector((rectBoundary.xMin + rectBoundary.xMax) / 2, (rectBoundary.yMin + rectBoundary.yMax) / 2);
			int num = rectBoundary.width / 2;
			_id2RoomCenter.Add(id2RoomGrid.Key, gridVector);
			RoomDoor value2 = new RoomDoor
			{
				top = new GridVector(gridVector.x, gridVector.y + num),
				bottom = new GridVector(gridVector.x, gridVector.y - num),
				left = new GridVector(gridVector.x - num, gridVector.y),
				right = new GridVector(gridVector.x + num, gridVector.y)
			};
			_id2RoomDoor.Add(id2RoomGrid.Key, value2);
		}
		CreateFOW();
		OpenRoom(null, 0);
		Debug.LogError("开启第一个房间");
		BattleEventSystem.Inst.AddEventListener(83, OnSelectGridShow, this);
		BattleEventSystem.Inst.AddEventListener(102, OnUnitsPreEntry, this);
	}

	public void OpenRoom(PerformData performData, int roomId)
	{
		_litGrids.AddRange(_id2RoomGrids.get_Item(roomId));
		_FOW.SetFog(_litGrids);
		if (roomId != 0)
		{
			RandomNextDoor(performData, roomId);
		}
		MonsterEntry(roomId);
	}

	private void RandomNextDoor(PerformData performData, int id)
	{
		RoomDoor roomDoor = _id2RoomDoor.get_Item(id);
		List<GridVector> list = new List<GridVector>();
		if (IsDoorEnable(performData, roomDoor.top, Direction.Top))
		{
			list.Add(roomDoor.top);
		}
		if (IsDoorEnable(performData, roomDoor.bottom, Direction.Bottom))
		{
			list.Add(roomDoor.bottom);
		}
		if (IsDoorEnable(performData, roomDoor.left, Direction.Left))
		{
			list.Add(roomDoor.left);
		}
		if (IsDoorEnable(performData, roomDoor.right, Direction.Right))
		{
			list.Add(roomDoor.right);
		}
		if (list.Count == 1)
		{
			Debug.Log("只有一个有效门, 房间ID：" + id);
			ActiveDoor(list.get_Item(0));
		}
		else if (list.Count == 2)
		{
			Debug.Log("有2个有效门, 房间ID：" + id);
			ActiveDoor(list.get_Item(0));
			ActiveDoor(list.get_Item(1));
		}
		else
		{
			if (list.Count != 3)
			{
				return;
			}
			Debug.Log("有3个有效门, 房间ID：" + id);
			int num = Random.Range(0, 3);
			for (int i = 0; i < 3; i++)
			{
				if (i == num)
				{
					ActiveDoor(list.get_Item(num));
				}
				else
				{
					DisableDoor(performData, list.get_Item(i));
				}
			}
		}
	}

	private bool IsDoorEnable(PerformData performData, GridVector grid, Direction dir)
	{
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(grid);
		if (byPos == null)
		{
			return false;
		}
		MapGridItemData data = byPos.data;
		if (!data.isRoomDoor)
		{
			return false;
		}
		GridVector zero = GridVector.zero;
		zero = dir switch
		{
			Direction.Top => grid + GridVector.TOP, 
			Direction.Bottom => grid + GridVector.BOTTOM, 
			Direction.Right => grid + GridVector.RIGHT, 
			_ => grid + GridVector.LEFT, 
		};
		MapGridItemCtrl byPos2 = MapGridLayout.inst.GetByPos(zero);
		if (byPos2 == null)
		{
			DisableDoor(performData, grid);
			return false;
		}
		if (byPos2.data.roomId == -1)
		{
			DisableDoor(performData, grid);
			return false;
		}
		if (!IsInFOW(zero))
		{
			DisableDoor(performData, grid);
			return false;
		}
		return true;
	}

	private void ActiveDoor(GridVector grid)
	{
		BaseUnitCtrl unitByPos = UnitManager.Inst.GetUnitByPos(grid);
		if (unitByPos != null && unitByPos.model.isBlock)
		{
			unitByPos.OnEnterBattle(null);
		}
	}

	private void DisableDoor(PerformData performData, GridVector grid)
	{
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(grid);
		if (byPos.BuffContainer.CheckHadBuff(10061))
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, null, byPos, 10061);
		}
	}

	private void MonsterEntry(int roomId)
	{
		List<GridVector> list = _id2RoomGrids.get_Item(roomId);
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl unitByPos = UnitManager.Inst.GetUnitByPos(list.get_Item(i));
			if (!(unitByPos == null) && !unitByPos.model.isBlock && unitByPos != null)
			{
				unitByPos.OnEnterBattle(null);
				BattleUI.inst.UpdateShowEnemyCount(!UnitForcesManager.Inst.IsPlayerFriend(unitByPos.model.unitForce));
			}
		}
	}

	private void CreateFOW()
	{
		_FOW = LogicUtils.AddChild<FogOfWarCtrl>(MapCtrl.inst.transform, "ScenePrefabs/Battle/Others/FogOfWar.prefab", -1, string.Empty);
		List<GridVector> list = new List<GridVector>();
		MapGridData gridData = MapGridLayout.inst.gridData;
		for (int i = 0; i < gridData.lstDatas.Count; i++)
		{
			list.Add(gridData.lstDatas.get_Item(i).pos);
		}
		RectInt rectBoundary = GridVectorHelper.GetRectBoundary(list);
		GridVector gridVector = new GridVector(rectBoundary.x + rectBoundary.width / 2, rectBoundary.y + rectBoundary.height / 2);
		Vector3 vector = MapGridLayout.inst.ToWorldPos(GridVector.zero);
		_FOW.SetOrigin(new Vector2(gridVector.x, gridVector.y), new Vector2(vector.x, vector.z));
	}

	public bool IsInFOW(GridVector pos)
	{
		return !_litGrids.ContainsGridVector(pos);
	}

	private void OnSelectGridShow(int eventId, IParam param)
	{
		SelectGridShowParam selectGridShowParam = param as SelectGridShowParam;
		if (selectGridShowParam.mapGridType == MapGridType.Formation)
		{
			return;
		}
		List<GridVector> pos = selectGridShowParam.pos;
		for (int num = pos.Count - 1; num >= 0; num--)
		{
			if (IsInFOW(pos.get_Item(num)))
			{
				pos.RemoveAt(num);
			}
		}
	}

	private void OnUnitsPreEntry(int eventId, IParam param)
	{
		UnitsPreEnterParam unitsPreEnterParam = param as UnitsPreEnterParam;
		List<BaseUnitCtrl> units = unitsPreEnterParam.units;
		for (int num = units.Count - 1; num >= 0; num--)
		{
			if (!UnitForcesManager.Inst.IsPlayerFriend(units.get_Item(num).model.unitForce))
			{
				GridVector pos = units.get_Item(num).model.pos;
				if (IsInFOW(pos))
				{
					units.RemoveAt(num);
				}
			}
		}
	}

	public void Clear()
	{
		BattleEventSystem.Inst.RemoveEventListener(83, OnSelectGridShow, this);
		BattleEventSystem.Inst.RemoveEventListener(102, OnUnitsPreEntry, this);
	}
}
