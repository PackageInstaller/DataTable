using System.Collections.Generic;
using UnityEngine;

public class BattleEdit_GridEffectPreviewCtrl : HotBehaviour
{
	public Transform itemsAnchor;

	private Dictionary<string, GridEffectPreviewData> _dicAllGridEffect = new Dictionary<string, GridEffectPreviewData>();

	private bool _init;

	public void Init()
	{
		if (!_init)
		{
			_init = true;
			Refresh();
		}
	}

	public void SetDirty()
	{
		_init = false;
	}

	public void Refresh()
	{
		if (!BattleEditScene.inst.battleEditViewCtrl.previewGridEffectToggle.isOn)
		{
			return;
		}
		gameObject.SetActive(value: true);
		Clear();
		List<MapGridItemData> lstDatas = MapGridLayout.inst.gridData.lstDatas;
		for (int i = 0; i < lstDatas.Count; i++)
		{
			if (MapGridLayout.inst.gridData.HadBlockInBattleEditScene(lstDatas.get_Item(i).pos))
			{
				continue;
			}
			for (int j = 0; j < lstDatas.get_Item(i).effects.Count; j++)
			{
				string text = lstDatas.get_Item(i).effects.get_Item(j);
				if (_dicAllGridEffect.ContainsKey(text))
				{
					_dicAllGridEffect.get_Item(text).count++;
					_dicAllGridEffect.get_Item(text).gridItemDatas.Add(lstDatas.get_Item(i));
					continue;
				}
				GridEffectPreviewData gridEffectPreviewData = new GridEffectPreviewData();
				gridEffectPreviewData.id = text;
				IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(text, LogicCache.DicMapGridEffectConfig);
				gridEffectPreviewData.name = dicByKey.get_Item("name");
				gridEffectPreviewData.count = 1;
				List<MapGridItemData> list = new List<MapGridItemData>();
				list.Add(lstDatas.get_Item(i));
				gridEffectPreviewData.gridItemDatas = list;
				_dicAllGridEffect.Add(text, gridEffectPreviewData);
			}
		}
		foreach (KeyValuePair<string, GridEffectPreviewData> item in _dicAllGridEffect)
		{
			BattleEdit_GridEffectPreviewItemCtrl.Show(itemsAnchor, item.Value);
		}
	}

	private void Clear()
	{
		_dicAllGridEffect.Clear();
		Common.ClearChilds(itemsAnchor);
	}
}
