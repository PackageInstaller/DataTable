using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditViewCtrl : HotBehaviour
{
	public Toggle overlookCameraToggle;

	public Toggle attackRangeToggle;

	public Toggle previewGridEffectToggle;

	public Toggle lockUnitToggle;

	private Vector3 _lastCameraPos;

	private Vector3 _originPos;

	private Vector3 _originRotation;

	private void OnEnable()
	{
		overlookCameraToggle.onValueChanged.AddListener(OnCameraCheck);
		attackRangeToggle.onValueChanged.AddListener(OnAttackRange);
		previewGridEffectToggle.onValueChanged.AddListener(OnPreviewGridEffects);
		lockUnitToggle.onValueChanged.AddListener(OnLockUnit);
	}

	private void OnDisable()
	{
		overlookCameraToggle.onValueChanged.RemoveListener(OnCameraCheck);
		attackRangeToggle.onValueChanged.RemoveListener(OnAttackRange);
		previewGridEffectToggle.onValueChanged.RemoveListener(OnPreviewGridEffects);
		lockUnitToggle.onValueChanged.RemoveListener(OnLockUnit);
	}

	public void Init(BattleEditScene.EditType type)
	{
		if (type == BattleEditScene.EditType.Art)
		{
			BattleEditScene.inst.gridEffectPreviewCtrl.Refresh();
			previewGridEffectToggle.isOn = false;
			previewGridEffectToggle.gameObject.SetActive(value: false);
			lockUnitToggle.gameObject.SetActive(value: false);
		}
		else
		{
			previewGridEffectToggle.isOn = true;
			BattleEditScene.inst.gridEffectPreviewCtrl.Refresh();
			transform.Find("grid/OriginCamera").gameObject.SetActive(value: false);
			lockUnitToggle.isOn = false;
		}
		_originPos = GameCamera.inst.transform.position;
		_originRotation = GameCamera.inst.transform.localEulerAngles;
	}

	private void OnCameraCheck(bool check)
	{
		if (check)
		{
			_lastCameraPos = GameCamera.inst.transform.position;
			GameCamera.inst.transform.position = new Vector3(_lastCameraPos.x, _lastCameraPos.y, 0f);
			GameCamera.inst.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
		}
		else
		{
			GameCamera.inst.transform.position = _lastCameraPos;
			GameCamera.inst.transform.localEulerAngles = new Vector3(MapGridData.DEFALUT_ROTATE, 0f, 0f);
		}
	}

	private void OnAttackRange(bool check)
	{
		List<MapGridItemData> lstDatas = MapGridLayout.inst.gridData.lstDatas;
		List<GridVector> list = new List<GridVector>();
		for (int i = 0; i < lstDatas.Count; i++)
		{
			if (lstDatas.get_Item(i).effects.Contains(GridEffect.DX00))
			{
				list.Add(lstDatas.get_Item(i).pos);
			}
		}
		BattleEditUtils.ClearAllColor();
		if (check)
		{
			for (int j = 0; j < list.Count; j++)
			{
				BattleEditUtils.SetGridEnableColor(MapGridLayout.inst.GetByPos(list.get_Item(j)));
			}
		}
	}

	private void OnPreviewGridEffects(bool check)
	{
		BattleEditScene.inst.gridEffectPreviewCtrl.gameObject.SetActive(check);
	}

	private void OnLockUnit(bool lockUnit)
	{
		BattleEditScene.inst.lockClickUnit = lockUnit;
	}

	private void OnBackToOriginCameraPos()
	{
		GameCamera.inst.transform.position = _originPos;
		GameCamera.inst.transform.localEulerAngles = _originRotation;
	}

	private void OnClickSelectAll()
	{
		BattleEditScene.inst.ShowRightSetting(BattleEditScene.RightSettingType.GridSetting);
		Dictionary<int, MapGridItemCtrl> lstItems = MapGridLayout.inst.lstItems;
		List<MapGridItemCtrl> list = new List<MapGridItemCtrl>();
		foreach (KeyValuePair<int, MapGridItemCtrl> item in lstItems)
		{
			list.Add(item.Value);
		}
		BattleEditScene.inst.gridSetting.RefreshSelect(list, withCtrl: true);
	}
}
