using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditForcesSettingItemCtrl : HotBehaviour
{
	public Text title;

	public Dropdown unitCtrlTypeDropDown;

	public Dropdown unitForcesDropDown;

	public Text turnIndexText;

	public GameObject turnAnchor;

	public Toggle toggleRetreat;

	public Toggle toggleAllDeadWin;

	public Toggle toggleAllDeadFail;

	private UnitForcesData _data;

	public UnitForcesData data
	{
		[CompilerGenerated]
		get
		{
			return _data;
		}
	}

	public static BattleEditForcesSettingItemCtrl Show(Transform parent, UnitForcesData data)
	{
		BattleEditForcesSettingItemCtrl battleEditForcesSettingItemCtrl = LogicUtils.AddChild<BattleEditForcesSettingItemCtrl>(parent, "UIPrefabsScenes/BattleEditScene/BattleEditForcesSettingItem", -1, string.Empty);
		battleEditForcesSettingItemCtrl.Init(data);
		return battleEditForcesSettingItemCtrl;
	}

	private void Init(UnitForcesData data)
	{
		_data = data;
		title.text = "军团" + _data.corpsIndex;
		Array values = Enum.GetValues(typeof(UnitCtrlType));
		List<string> list = new List<string>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < values.Length; i++)
		{
			UnitCtrlType item = (UnitCtrlType)values.GetValue(i);
			list2.Add((int)item);
			list.Add(item.ToString());
		}
		int curIndex = list2.IndexOf((int)_data.unitCtrlType);
		BattleEditUtils.RefreshDropdown(typeof(UnitForcesData), _data, unitCtrlTypeDropDown, "unitCtrlType", list, list2, curIndex, () =>
		{
			turnAnchor.SetActive(_data.unitCtrlType != UnitCtrlType.None);
		});
		List<int> selectForceValues = BattleEditUtils.GetForcesIntLst(exceptDecoration: true);
		List<string> forcesStrLst = BattleEditUtils.GetForcesStrLst(exceptDecoration: true);
		int curIndex2 = selectForceValues.IndexOf((int)_data.forces);
		BattleEditUtils.RefreshDropdown(typeof(UnitForcesData), _data, unitForcesDropDown, "forces", forcesStrLst, selectForceValues, curIndex2);
		unitForcesDropDown.onValueChanged.AddListener((int index) =>
		{
			UpdateAllDeadCheck(selectForceValues.get_Item(index));
		});
		RefreshTurnIndex();
		turnAnchor.SetActive(_data.unitCtrlType != UnitCtrlType.None);
		toggleRetreat.isOn = _data.needFallback;
		toggleRetreat.onValueChanged.RemoveAllListeners();
		toggleRetreat.onValueChanged.AddListener((bool check) =>
		{
			_data.needFallback = check;
		});
		toggleAllDeadWin.isOn = _data.allDeadWin;
		toggleAllDeadWin.onValueChanged.RemoveAllListeners();
		toggleAllDeadWin.onValueChanged.AddListener((bool check) =>
		{
			_data.allDeadWin = check;
		});
		toggleAllDeadFail.isOn = _data.allDeadFail;
		toggleAllDeadFail.onValueChanged.RemoveAllListeners();
		toggleAllDeadFail.onValueChanged.AddListener((bool check) =>
		{
			_data.allDeadFail = check;
		});
	}

	private void UpdateAllDeadCheck(int curSelect)
	{
		List<UnitForcesData> unitForcesDatas = MapGridLayout.inst.gridData.unitForcesDatas;
		UnitForces unitForces = UnitForces.Forces1;
		for (int i = 0; i < unitForcesDatas.Count; i++)
		{
			if (unitForcesDatas.get_Item(i).unitCtrlType == UnitCtrlType.Player)
			{
				unitForces = unitForcesDatas.get_Item(i).forces;
				break;
			}
		}
		if (curSelect == (int)unitForces)
		{
			toggleAllDeadWin.interactable = false;
			toggleAllDeadWin.isOn = false;
			toggleAllDeadFail.isOn = false;
		}
		else
		{
			toggleAllDeadWin.interactable = true;
			toggleAllDeadWin.isOn = true;
			toggleAllDeadFail.isOn = false;
		}
	}

	private void RefreshTurnIndex()
	{
		turnIndexText.text = _data.turnIndex.ToString();
	}

	public void OnClickAddIndex()
	{
		_data.turnIndex++;
		RefreshTurnIndex();
	}

	public void OnClickSubIndex()
	{
		_data.turnIndex--;
		RefreshTurnIndex();
	}
}
