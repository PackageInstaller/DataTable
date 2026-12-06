using System.Collections.Generic;
using UnityEngine;

public class BattleEditMapGridLayoutExt
{
	private static BattleEditMapGridLayoutExt _inst;

	private Transform _grid;

	private MapGridData _gridData;

	public static BattleEditMapGridLayoutExt inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = new BattleEditMapGridLayoutExt();
			}
			return _inst;
		}
	}

	public List<BattleEditMapPointUnit> lstMonsterPoints { get; private set; } = new List<BattleEditMapPointUnit>();

	public List<BattleEditMapPointBlock> lstBlockPoints { get; private set; } = new List<BattleEditMapPointBlock>();

	public List<BattleEditMapPointDecoration> lstDecorationPoints { get; private set; } = new List<BattleEditMapPointDecoration>();

	public Dictionary<MapExtraGridOrDecorationData, BattleEditMapPointExtraGD> dicExtraGDPoints { get; private set; } = new Dictionary<MapExtraGridOrDecorationData, BattleEditMapPointExtraGD>();

	public Dictionary<Collider, MapExtraGridOrDecorationData> collider2DecorationMap { get; private set; } = new Dictionary<Collider, MapExtraGridOrDecorationData>();

	public void Init()
	{
		_grid = MapGridLayout.inst.transform;
		_gridData = MapGridLayout.inst.gridData;
		Clear();
		for (int i = 0; i < _gridData.dicMonsterPoints.Count; i++)
		{
			MapPointUnitData data = _gridData.dicMonsterPoints.get_Item(i);
			BattleEditMapPointUnit item = new BattleEditMapPointUnit(_grid, data);
			lstMonsterPoints.Add(item);
		}
		for (int j = 0; j < _gridData.lstDecorationPoints.Count; j++)
		{
			MapPointDecorationData data2 = _gridData.lstDecorationPoints.get_Item(j);
			BattleEditMapPointDecoration item2 = new BattleEditMapPointDecoration(data2);
			lstDecorationPoints.Add(item2);
		}
		for (int k = 0; k < _gridData.lstExtraGridOrDecorations.Count; k++)
		{
			MapExtraGridOrDecorationData mapExtraGridOrDecorationData = _gridData.lstExtraGridOrDecorations.get_Item(k);
			BattleEditMapPointExtraGD value = new BattleEditMapPointExtraGD(mapExtraGridOrDecorationData);
			dicExtraGDPoints.Add(mapExtraGridOrDecorationData, value);
		}
		for (int l = 0; l < _gridData.dicBlocksPoints.Count; l++)
		{
			MapPointBlockData data3 = _gridData.dicBlocksPoints.get_Item(l);
			BattleEditMapPointBlock item3 = new BattleEditMapPointBlock(data3);
			lstBlockPoints.Add(item3);
		}
	}

	public BattleEditMapPointUnit AddMonsterPoint(MapPointUnitData data)
	{
		_gridData.dicMonsterPoints.Add(data);
		BattleEditMapPointUnit battleEditMapPointUnit = new BattleEditMapPointUnit(_grid, data);
		lstMonsterPoints.Add(battleEditMapPointUnit);
		return battleEditMapPointUnit;
	}

	public void DeleteMonsterPoint(BattleEditMapPointUnit item)
	{
		int num = lstMonsterPoints.IndexOf(item);
		if (num < 0)
		{
			return;
		}
		lstMonsterPoints.get_Item(num).DestroySelf();
		lstMonsterPoints.RemoveAt(num);
		for (int i = 0; i < _gridData.dicMonsterPoints.Count; i++)
		{
			if (_gridData.dicMonsterPoints.get_Item(i).pos == item.data.pos)
			{
				_gridData.dicMonsterPoints.RemoveAt(i);
				break;
			}
		}
	}

	public IBattleEditDragElement GetDragElementByPos(GridVector pos)
	{
		IBattleEditDragElement battleEditDragElement = GetMonsterPointByPos(pos);
		if (battleEditDragElement == null)
		{
			battleEditDragElement = GetBlockPointByPos(pos);
		}
		return battleEditDragElement;
	}

	public BattleEditMapPointUnit GetMonsterPointByPos(GridVector pos)
	{
		for (int i = 0; i < lstMonsterPoints.Count; i++)
		{
			List<GridVector> gridsPos = lstMonsterPoints.get_Item(i).data.gridsPos;
			for (int j = 0; j < gridsPos.Count; j++)
			{
				if (gridsPos.get_Item(j) == pos)
				{
					return lstMonsterPoints.get_Item(i);
				}
			}
		}
		return null;
	}

	public List<BattleEditMapPointUnit> GetMonsterPointByCardId(int cardId)
	{
		List<BattleEditMapPointUnit> list = new List<BattleEditMapPointUnit>();
		for (int i = 0; i < lstMonsterPoints.Count; i++)
		{
			if (lstMonsterPoints.get_Item(i).data.cardId == cardId)
			{
				list.Add(lstMonsterPoints.get_Item(i));
			}
		}
		return list;
	}

	public void MoveMonsterPoint(GridVector oldPos, GridVector newPos)
	{
		string text = oldPos.ToString();
		for (int i = 0; i < lstMonsterPoints.Count; i++)
		{
			GridVector pos = lstMonsterPoints.get_Item(i).data.pos;
			if (pos.ToString() == text)
			{
				lstMonsterPoints.get_Item(i).data.pos = newPos;
				lstMonsterPoints.get_Item(i).data.gridsPos.OffsetPositive(newPos - oldPos);
				break;
			}
		}
	}

	public void MoveBlockPoint(GridVector oldPos, GridVector newPos)
	{
		string text = oldPos.ToString();
		for (int i = 0; i < lstBlockPoints.Count; i++)
		{
			GridVector pos = lstBlockPoints.get_Item(i).data.pos;
			if (pos.ToString() == text)
			{
				MapGridItemData data = MapGridLayout.inst.GetByPos(oldPos).data;
				MapGridItemData data2 = MapGridLayout.inst.GetByPos(newPos).data;
				data2.CopyEffect(data);
				data.RemoveBlock();
				lstBlockPoints.get_Item(i).data.pos = newPos;
				break;
			}
		}
	}

	public BattleEditMapPointBlock GetBlockPointByPos(GridVector pos)
	{
		for (int i = 0; i < lstBlockPoints.Count; i++)
		{
			if (lstBlockPoints.get_Item(i).data.pos == pos)
			{
				return lstBlockPoints.get_Item(i);
			}
		}
		return null;
	}

	public BattleEditMapPointBlock AddBlock(MapPointBlockData data)
	{
		_gridData.dicBlocksPoints.Add(data);
		BattleEditMapPointBlock battleEditMapPointBlock = new BattleEditMapPointBlock(data);
		lstBlockPoints.Add(battleEditMapPointBlock);
		return battleEditMapPointBlock;
	}

	public void DeleteBlock(BattleEditMapPointBlock item)
	{
		int num = lstBlockPoints.IndexOf(item);
		if (num < 0)
		{
			return;
		}
		lstBlockPoints.get_Item(num).DestroySelf();
		lstBlockPoints.RemoveAt(num);
		for (int i = 0; i < _gridData.dicBlocksPoints.Count; i++)
		{
			if (item.data.pos == _gridData.dicBlocksPoints.get_Item(i).pos)
			{
				_gridData.dicBlocksPoints.RemoveAt(i);
				break;
			}
		}
	}

	public BattleEditMapPointDecoration AddDecoration(MapPointDecorationData data)
	{
		_gridData.lstDecorationPoints.Add(data);
		BattleEditMapPointDecoration battleEditMapPointDecoration = new BattleEditMapPointDecoration(data);
		lstDecorationPoints.Add(battleEditMapPointDecoration);
		return battleEditMapPointDecoration;
	}

	public void DeleteDecoration(BattleEditMapPointDecoration item)
	{
		int num = lstDecorationPoints.IndexOf(item);
		if (num >= 0)
		{
			lstDecorationPoints.get_Item(num).DestroySelf();
			lstDecorationPoints.RemoveAt(num);
			_gridData.lstDecorationPoints.RemoveAt(num);
		}
	}

	public BattleEditMapPointDecoration GetDecorationByPos(GridVector pos)
	{
		for (int i = 0; i < lstDecorationPoints.Count; i++)
		{
			List<GridVector> gridsPos = lstDecorationPoints.get_Item(i).data.gridsPos;
			for (int j = 0; j < gridsPos.Count; j++)
			{
				if (gridsPos.get_Item(j) == pos)
				{
					return lstDecorationPoints.get_Item(i);
				}
			}
		}
		return null;
	}

	public MapGridItemCtrl GetMapGridItemCtrlByDecoration(Collider decoration)
	{
		foreach (KeyValuePair<Collider, MapExtraGridOrDecorationData> item in collider2DecorationMap)
		{
			if (item.Key == decoration)
			{
				return MapGridLayout.inst.GetByPos(item.Value.gridPos);
			}
		}
		return null;
	}

	public BattleEditMapPointExtraGD AddExtraGridOrDecoration(MapExtraGridOrDecorationData data)
	{
		_gridData.lstExtraGridOrDecorations.Add(data);
		BattleEditMapPointExtraGD battleEditMapPointExtraGD = new BattleEditMapPointExtraGD(data);
		dicExtraGDPoints.Add(data, battleEditMapPointExtraGD);
		return battleEditMapPointExtraGD;
	}

	public void DeleteExtraGridOrDecoration(BattleEditMapPointExtraGD item)
	{
		MapExtraGridOrDecorationData mapExtraGridOrDecorationData = null;
		foreach (KeyValuePair<MapExtraGridOrDecorationData, BattleEditMapPointExtraGD> dicExtraGDPoint in dicExtraGDPoints)
		{
			if (dicExtraGDPoint.Value == item)
			{
				mapExtraGridOrDecorationData = dicExtraGDPoint.Key;
				break;
			}
		}
		item.DestroySelf();
		dicExtraGDPoints.Remove(mapExtraGridOrDecorationData);
		MapGridLayout.inst.gridData.lstExtraGridOrDecorations.Remove(mapExtraGridOrDecorationData);
	}

	public void SetAllDecorationsColliderState(bool enable)
	{
		foreach (KeyValuePair<MapExtraGridOrDecorationData, BattleEditMapPointExtraGD> dicExtraGDPoint in dicExtraGDPoints)
		{
			if (dicExtraGDPoint.Value.gameObject == null)
			{
				Debug.LogWarning("item.Value.gameObject == null");
				continue;
			}
			BoxCollider[] componentsInChildren = dicExtraGDPoint.Value.gameObject.GetComponentsInChildren<BoxCollider>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = enable;
			}
		}
	}

	public void SetAllGridsColliderState(bool enable)
	{
		foreach (KeyValuePair<int, MapGridItemCtrl> lstItem in MapGridLayout.inst.lstItems)
		{
			BoxCollider[] componentsInChildren = lstItem.Value.gameObject.GetComponentsInChildren<BoxCollider>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = enable;
			}
		}
	}

	public List<BattleEditMapPointExtraGD> GetExtraGDByPos(GridVector pos)
	{
		List<BattleEditMapPointExtraGD> list = new List<BattleEditMapPointExtraGD>();
		foreach (KeyValuePair<MapExtraGridOrDecorationData, BattleEditMapPointExtraGD> dicExtraGDPoint in dicExtraGDPoints)
		{
			if (dicExtraGDPoint.Key.gridPos == pos)
			{
				list.Add(dicExtraGDPoint.Value);
			}
		}
		list.Sort((BattleEditMapPointExtraGD a, BattleEditMapPointExtraGD b) => (a.data.index < b.data.index) ? (-1) : ((a.data.index > b.data.index) ? 1 : 0));
		return list;
	}

	public void Clear()
	{
		lstMonsterPoints.Clear();
		lstBlockPoints.Clear();
		lstDecorationPoints.Clear();
		dicExtraGDPoints.Clear();
		collider2DecorationMap.Clear();
	}
}
