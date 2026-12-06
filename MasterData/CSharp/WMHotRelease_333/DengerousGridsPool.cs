using System.Collections.Generic;
using UnityEngine;

public class DengerousGridsPool : BaseSelectGridsPool
{
	private bool _isShow;

	private Dictionary<int, bool> _posAddRecordDic = new Dictionary<int, bool>();

	private List<GridVector> _curAllAttackPosTemp = new List<GridVector>();

	public DengerousGridsPool(GameObject selectGridManagerGO)
	{
		_go = selectGridManagerGO;
	}

	public override void ShowGrids(List<GridVector> pos, GridVector curPos, MapGridType gridType, bool yieldShow = true)
	{
		BeforeReuseGrids(pos);
		int count = pos.Count;
		for (int i = 0; i < count; i++)
		{
			int index = i + _currentUseCount - count;
			_gridPool.get_Item(index).Show(pos.get_Item(i), MapCtrl.ToWorldPosWithHeight(pos.get_Item(i), offsetForZFight: true), gridType, 0f, lit: false);
		}
	}

	public override void CreateNewGrid(int count)
	{
		for (int i = 0; i < count; i++)
		{
			BaseSelectGrid item = DengerousGrid.Create(_go.transform);
			_gridPool.Add(item);
		}
	}

	private void ShowGrid()
	{
		RecycleAll();
		_posAddRecordDic.Clear();
		List<GridVector> list = new List<GridVector>();
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.enemyUnitForces, exceptBlock: true);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
			BaseUnitModel model = baseUnitCtrl.model;
			if (baseUnitCtrl.UnitAI is ISPGMode iSPGMode)
			{
				if (iSPGMode.GetSPGMode() == SelfPropelledArtilleryMode.Move)
				{
					continue;
				}
				model.RefreshAllWalkAndAttackPos();
				_curAllAttackPosTemp.Clear();
				_curAllAttackPosTemp.AddRange(model.mainWeaponAttackPosOffset);
			}
			else
			{
				model.RefreshAllWalkAndAttackPos();
				_curAllAttackPosTemp.Clear();
				_curAllAttackPosTemp.AddRange(model.curAllAttackablePosOffset);
			}
			GridVector pos = model.pos;
			int count = _curAllAttackPosTemp.Count;
			for (int j = 0; j < count; j++)
			{
				GridVector gridVector = _curAllAttackPosTemp.get_Item(j) + pos;
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector);
				if (byPos != null && byPos.data.isAttackRange && !_posAddRecordDic.ContainsKey(gridVector.ToInt()))
				{
					list.Add(gridVector);
					_posAddRecordDic.Add(gridVector.ToInt(), value: true);
				}
			}
		}
		SelectGridShowParam selectGridShowParam = new SelectGridShowParam();
		selectGridShowParam.pos = list;
		selectGridShowParam.mapGridType = MapGridType.Dengerous;
		BattleEventSystem.Inst.DispatchEvent(83, selectGridShowParam);
		ShowGrids(list, GridVector.ZERO, MapGridType.Dengerous, yieldShow: false);
	}

	public void DarkGridForDengerous()
	{
	}

	private void RevertWhenHideDengerous()
	{
	}

	public void ShowDengerousArea()
	{
		_isShow = true;
		ShowGrid();
	}

	public void HideDengerousArea()
	{
		_isShow = false;
		RecycleAll();
	}

	private void Refresh()
	{
		WMTimer.Delay(0.1f, () =>
		{
			if (_isShow)
			{
				ShowGrid();
			}
		});
	}

	public void AddEvent()
	{
		BattleEventSystem.Inst.AddEventListener(47, OnProcessEnd, this);
	}

	public void RemoveEvent()
	{
		if (BattleEventSystem.Inst != null)
		{
			BattleEventSystem.Inst.RemoveEventListener(47, OnProcessEnd, this);
		}
	}

	private void OnProcessEnd(int id, IParam param)
	{
		Refresh();
	}
}
