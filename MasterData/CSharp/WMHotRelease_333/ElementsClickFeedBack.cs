using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class ElementsClickFeedBack
{
	private List<BaseUnitCtrl> _canClickElements = new List<BaseUnitCtrl>();

	private List<MapGridItemCtrl> _mapGridItemDatas = new List<MapGridItemCtrl>();

	public static ElementsClickFeedBack inst
	{
		[CompilerGenerated]
		get
		{
			return BattleUI.inst.elementsClickFeedBack;
		}
	}

	public void Init()
	{
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in UnitManager.Inst.DicUnits)
		{
			if (dicUnit.Value.model.isBlock)
			{
				AddBlock((BlockUnitCtrl)dicUnit.Value);
			}
		}
	}

	public void AddBlock(BlockUnitCtrl block)
	{
		if (block.model.isCannotBeDestroyBlock && block.blockModel.canClick)
		{
			_canClickElements.Add(block);
			_mapGridItemDatas.Add(MapGridLayout.inst.GetByPos(block.model.pos));
		}
	}

	public void RemvoeBlock(BaseUnitCtrl block)
	{
		int num = _canClickElements.IndexOf(block);
		if (num != -1)
		{
			_canClickElements.RemoveAt(num);
			_mapGridItemDatas.RemoveAt(num);
		}
	}

	public void EnableClick(bool enable)
	{
		for (int i = 0; i < _canClickElements.Count; i++)
		{
			BaseUnitView view = _canClickElements.get_Item(i).view;
			if (enable)
			{
				if (!_mapGridItemDatas.get_Item(i).hasUnit || _mapGridItemDatas.get_Item(i).curUnit.dynamicId == _canClickElements.get_Item(i).model.dynamicId)
				{
					view.SetLayer(LayerDefine.LayerUnit);
				}
				else
				{
					view.SetLayer(LayerDefine.LayerMap);
				}
			}
			else
			{
				view.SetLayer(LayerDefine.LayerMap);
			}
		}
	}
}
