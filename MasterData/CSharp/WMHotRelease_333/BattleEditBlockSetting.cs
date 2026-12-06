using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditBlockSetting : HotBehaviour
{
	public Text textGridPos;

	public Text textId;

	public InputField inputYRotateOffset;

	public QtumToggle isMirror;

	public InputField inputHeightLevel;

	public Text entryIndex;

	public Text focusIndex;

	public Text corpsIndexText;

	public Text corpsDescText;

	public GameObject corpsInfoAnchor;

	public InputField winPointInput;

	public InputField markIdInput;

	private BattleEditMapPointBlock _item;

	private List<GridVector> _lastGridPos = new List<GridVector>();

	private void RefreshUI()
	{
		winPointInput.transform.parent.gameObject.SetActive(_item.data.canBeDestroy);
		textGridPos.text = "(" + _item.data.pos.ToString() + ")";
		textId.text = _item.data.cardId.ToString();
		object data = _item.data;
		Type typeFromHandle = typeof(MapPointBlockData);
		if (!_item.data.isRandomRotation)
		{
			BattleEditUtils.RefreshInput(typeFromHandle, data, inputYRotateOffset, "yRotateOffset", _item.data.yRotateOffset.ToString(), isInt: false, RefreshView);
		}
		BattleEditUtils.RefreshQtumToggle(typeFromHandle, data, isMirror, "isMirror", _item.data.isMirror, RefreshView);
		BattleEditUtils.RefreshInput(typeFromHandle, data, inputHeightLevel, "heightLevel", _item.data.heightLevel.ToString(), isInt: true, RefreshView);
		BattleEditUtils.RefreshInput(typeFromHandle, data, winPointInput, "winPoint", _item.data.winPoint.ToString(), isInt: true, RefreshView);
		BattleEditUtils.RefreshInput(typeFromHandle, data, markIdInput, "markId", _item.data.markId.ToString(), isInt: true);
		entryIndex.text = ((_item.data.entryIndex != 0) ? _item.data.entryIndex.ToString() : "无");
		focusIndex.text = ((_item.data.focusIndex != 0) ? _item.data.focusIndex.ToString() : "无");
		RefreshCorpsInfo();
	}

	public void AddBlock(GridVector curPos, string elementId)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		MapPointBlockData mapPointBlockData = new MapPointBlockData();
		mapPointBlockData.pos = curPos;
		mapPointBlockData.cardId = int.Parse(elementId);
		mapPointBlockData.baseHeight = BattleEditUtils.GetBaseHeight(MapGridLayout.inst.GetByPos(curPos));
		mapPointBlockData.canBeDestroy = MapGridElementsData.inst.GetById(elementId).canBeDestroy;
		BattleEditMapPointBlock item = BattleEditMapGridLayoutExt.inst.AddBlock(mapPointBlockData);
		SelectBlock(item);
		BattleEditScene.inst.ShowRightSetting(BattleEditScene.RightSettingType.BlockSetting);
		MapGridItemData data = MapGridLayout.inst.GetByPos(curPos).data;
		data.AddElementEffect(elementId);
	}

	public void SelectBlock(BattleEditMapPointBlock item)
	{
		BattleEditScene.inst.gridSetting.ClearSelect();
		DeSelectLastBlock();
		_item = item;
		_lastGridPos.Clear();
		_lastGridPos.Add(item.data.pos);
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(item.data.pos);
		BattleEditUtils.SetGridEnableColor(byPos);
		RefreshUI();
	}

	public void DeSelectLastBlock()
	{
		if (_lastGridPos.Count > 0)
		{
			for (int i = 0; i < _lastGridPos.Count; i++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_lastGridPos.get_Item(i));
				BattleEditUtils.ClearGridColor(byPos);
			}
			_lastGridPos.Clear();
		}
	}

	public void OnClickDelete()
	{
		DeleteSelectBlock(_item);
	}

	public void DeleteSelectBlock(BattleEditMapPointBlock item)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		MapGridItemData data = MapGridLayout.inst.GetByPos(item.data.pos).data;
		data.RemoveBlock();
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(item.data.pos);
		BattleEditMapGridLayoutExt.inst.DeleteBlock(item);
		DeSelectLastBlock();
		BattleEditScene.inst.ShowRightSetting(BattleEditScene.RightSettingType.GridSetting);
		BattleEditScene.inst.gridSetting.RefreshSelectOne(byPos, withCtrl: false);
	}

	public void OnClickGrid()
	{
		BattleEditScene.inst.ShowRightSetting(BattleEditScene.RightSettingType.GridSetting);
		BattleEditScene.inst.gridSetting.RefreshSelectOne(MapGridLayout.inst.GetByPos(_item.data.pos), withCtrl: false);
	}

	public void OnClickRotation()
	{
		if (_item.data.isRandomRotation)
		{
			AlertManager.ShowMini("该元件不支持手动旋转!");
			return;
		}
		BattleEditScene.inst.MarkBeforeEdit();
		_item.data.yRotate++;
		_item.data.yRotate %= 4;
		SelectBlock(_item);
		RefreshView();
	}

	private void OnHeightLevelChanged(string input)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		int heightLevel = int.Parse(input);
		_item.data.heightLevel = heightLevel;
		RefreshView();
	}

	public void AddHeightLevel()
	{
		BattleEditScene.inst.MarkBeforeEdit();
		int num = ++_item.data.heightLevel;
		inputHeightLevel.text = num.ToString();
		OnHeightLevelChanged(inputHeightLevel.text);
	}

	public void SubHeightLevel()
	{
		BattleEditScene.inst.MarkBeforeEdit();
		int num = --_item.data.heightLevel;
		inputHeightLevel.text = num.ToString();
		OnHeightLevelChanged(inputHeightLevel.text);
	}

	private void RefreshView()
	{
		MapPointBlockData data = _item.data;
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(data.pos);
		Vector3 vector = MapGridLayout.inst.ToWorldPos(data.pos);
		vector.y = data.baseHeight + data.heightOffset;
		Transform transform = _item.gameObject.transform;
		transform.position = data.position + vector;
		if (data.isRandomRotation)
		{
			transform.localEulerAngles = new Vector3(0f, UnityEngine.Random.Range(0f, 360f), 0f);
		}
		else
		{
			transform.localEulerAngles = new Vector3(0f, (float)(data.yRotate * 90) + float.Parse(data.yRotateOffset), 0f);
		}
		Vector3 one = Vector3.one;
		if (data.isMirror)
		{
			one.x *= -1f;
		}
		transform.localScale = one;
	}

	public void AddEntryIndex()
	{
		entryIndex.text = (++_item.data.entryIndex).ToString();
	}

	public void SubEntryIndex()
	{
		if (--_item.data.entryIndex <= 0)
		{
			_item.data.entryIndex = 0;
			entryIndex.text = "无";
		}
		else
		{
			entryIndex.text = _item.data.entryIndex.ToString();
		}
	}

	public void AddFocusIndex()
	{
		focusIndex.text = (++_item.data.focusIndex).ToString();
	}

	public void SubFocusIndex()
	{
		if (--_item.data.focusIndex <= 0)
		{
			_item.data.focusIndex = 0;
			focusIndex.text = "无";
		}
		else
		{
			focusIndex.text = _item.data.focusIndex.ToString();
		}
	}

	public void OnClickAddCorpsIndex()
	{
		_item.data.corpsIndex++;
		if (_item.data.corpsIndex >= MapGridLayout.inst.gridData.unitForcesDatas.Count)
		{
			_item.data.corpsIndex = MapGridLayout.inst.gridData.unitForcesDatas.Count - 1;
			AlertManager.ShowMini("已经超过上限!");
		}
		RefreshCorpsInfo();
	}

	public void OnClickSubCorpsIndex()
	{
		_item.data.corpsIndex--;
		if (_item.data.corpsIndex < 0)
		{
			_item.data.corpsIndex = 0;
			AlertManager.ShowMini("已经超过下限!");
		}
		RefreshCorpsInfo();
	}

	private void RefreshCorpsInfo()
	{
		corpsInfoAnchor.SetActive(_item.data.canBeDestroy);
		int corpsIndex = _item.data.corpsIndex;
		corpsIndexText.text = corpsIndex.ToString();
		UnitForcesData unitForcesData = MapGridLayout.inst.gridData.corpsId2ForcesData.get_Item(corpsIndex);
		if (unitForcesData.unitCtrlType == UnitCtrlType.None)
		{
			corpsDescText.text = string.Concat(unitForcesData.unitCtrlType, "控制,阵营", (int)unitForcesData.forces);
			return;
		}
		corpsDescText.text = string.Concat(unitForcesData.unitCtrlType, "控制,阵营", (int)unitForcesData.forces, ",行动", unitForcesData.turnIndex);
	}

	public void Clear()
	{
		_item = null;
		_lastGridPos.Clear();
	}
}
