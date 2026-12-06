using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditForcesSetting : HotBehaviour
{
	public Transform itemsAnchor;

	public Text corpsNumber;

	private List<BattleEditForcesSettingItemCtrl> _items = new List<BattleEditForcesSettingItemCtrl>();

	private MapGridData _mapGridData;

	public static BattleEditForcesSetting Show(Transform parent)
	{
		BattleEditForcesSetting battleEditForcesSetting = LogicUtils.AddChild<BattleEditForcesSetting>(parent, "UIPrefabsScenes/BattleEditScene/BattleEditForcesSetting", -1, string.Empty);
		battleEditForcesSetting.Init();
		return battleEditForcesSetting;
	}

	public void Init()
	{
		_mapGridData = MapGridLayout.inst.gridData;
		for (int i = 0; i < _mapGridData.unitForcesDatas.Count; i++)
		{
			_items.Add(BattleEditForcesSettingItemCtrl.Show(itemsAnchor, _mapGridData.unitForcesDatas.get_Item(i)));
		}
		ShowCorpsCount();
	}

	private void ShowCorpsCount()
	{
		corpsNumber.text = _items.Count.ToString();
	}

	public void OnClickAdd()
	{
		UnitForcesData unitForcesData = new UnitForcesData();
		unitForcesData.corpsIndex = _items.Count;
		unitForcesData.forces = UnitForces.Forces1;
		_items.Add(BattleEditForcesSettingItemCtrl.Show(itemsAnchor, unitForcesData));
		ShowCorpsCount();
	}

	public void OnClickSub()
	{
		if (_items.Count > 1)
		{
			int index = _items.Count - 1;
			BattleEditForcesSettingItemCtrl battleEditForcesSettingItemCtrl = _items.get_Item(index);
			_items.RemoveAt(index);
			Object.Destroy(battleEditForcesSettingItemCtrl.gameObject);
			ShowCorpsCount();
		}
	}

	public void OnClickClose()
	{
		gameObject.SetActive(value: false);
		_mapGridData.unitForcesDatas.Clear();
		_mapGridData.corpsId2ForcesData.Clear();
		for (int i = 0; i < _items.Count; i++)
		{
			UnitForcesData data = _items.get_Item(i).data;
			_mapGridData.unitForcesDatas.Add(data);
			_mapGridData.corpsId2ForcesData.Add(data.corpsIndex, data);
		}
	}
}
