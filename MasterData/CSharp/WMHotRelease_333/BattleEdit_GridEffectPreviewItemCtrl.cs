using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleEdit_GridEffectPreviewItemCtrl : HotBehaviour
{
	private Text countText;

	private Text titleText;

	private GridEffectPreviewData _data;

	private List<MapGridItemData> _gridItems;

	private int _index;

	public static BattleEdit_GridEffectPreviewItemCtrl Show(Transform parent, GridEffectPreviewData data)
	{
		BattleEdit_GridEffectPreviewItemCtrl battleEdit_GridEffectPreviewItemCtrl = LogicUtils.AddChild<BattleEdit_GridEffectPreviewItemCtrl>(parent, "UIPrefabsScenes/BattleEditScene/GridEffectPreviewItem", -1, string.Empty);
		battleEdit_GridEffectPreviewItemCtrl.Init(data);
		return battleEdit_GridEffectPreviewItemCtrl;
	}

	private void Init(GridEffectPreviewData data)
	{
		countText = transform.Find("count").GetComponent<Text>();
		titleText = transform.Find("title").GetComponent<Text>();
		transform.Find("btnShowAll").GetComponent<Button>().onClick.AddListener(OnClickShowAll);
		transform.Find("btnNext").GetComponent<Button>().onClick.AddListener(OnClickNext);
		transform.Find("btnPrev").GetComponent<Button>().onClick.AddListener(OnClickPrev);
		GameObject gameObject = transform.Find("btnDeleteAll").gameObject;
		gameObject.GetComponent<Button>().onClick.AddListener(OnClickDelete);
		_gridItems = MapGridLayout.inst.gridData.lstDatas;
		_data = data;
		countText.text = data.count.ToString();
		titleText.text = data.name + "  [" + data.id + "] ";
		if (BattleEditScene.inst.editType == BattleEditScene.EditType.Art)
		{
			gameObject.SetActive(value: false);
		}
	}

	private void OnClickShowAll()
	{
		BattleEditUtils.ClearAllColor();
		for (int i = 0; i < _gridItems.Count; i++)
		{
			if (_gridItems.get_Item(i).effects.Contains(_data.id))
			{
				BattleEditUtils.SetGridEnableColor(MapGridLayout.inst.GetByPos(_gridItems.get_Item(i).pos));
			}
		}
	}

	private void OnClickNext()
	{
		_index = ++_index % _data.count;
		FocusAt();
	}

	private void OnClickPrev()
	{
		_index--;
		if (_index < 0)
		{
			_index = _data.count - 1;
		}
		FocusAt();
	}

	private void FocusAt()
	{
		MapGridItemData mapGridItemData = _data.gridItemDatas.get_Item(_index);
		Vector3 pos = MapGridLayout.inst.ToWorldPos(mapGridItemData.pos);
		GameCamera.inst.LookAtSmooth(pos);
		BattleEditUtils.ClearAllColor();
		BattleEditScene.inst.gridSetting.RefreshSelectOne(MapGridLayout.inst.GetByPos(mapGridItemData.pos), withCtrl: false);
	}

	private void OnClickDelete()
	{
		BattleEditScene.inst.MarkBeforeEdit();
		for (int i = 0; i < _gridItems.Count; i++)
		{
			if (_gridItems.get_Item(i).effects.Contains(_data.id))
			{
				_gridItems.get_Item(i).effects.Remove(_data.id);
			}
		}
		BattleEditScene.inst.gridSetting.RefreshUI();
		BattleEditUtils.ClearAllColor();
		HotBehaviour.Destroy(gameObject);
	}
}
