using LogEngine;

namespace Utage;

internal class AdvCommandLayerSortingOrder : AdvCommand
{
	protected string _layerName;

	protected int _sortingOrder;

	public AdvCommandLayerSortingOrder(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		_layerName = ParseCellOptional(AdvColumnName.Arg1, "");
		if (!string.IsNullOrEmpty(_layerName) && !dataManager.LayerSetting.Contains(_layerName))
		{
			LoggerHelper.Error(ToErrorString(_layerName + " is not contained in layer setting"));
		}
		_sortingOrder = ParseCell<int>(AdvColumnName.Arg2);
	}

	public override void DoCommand(AdvEngine engine)
	{
		string layerName = _layerName;
		if (!string.IsNullOrEmpty(layerName))
		{
			AdvGraphicLayer advGraphicLayer = engine.GraphicManager.FindLayer(layerName);
			if (advGraphicLayer != null && advGraphicLayer.Canvas != null)
			{
				advGraphicLayer.Canvas.sortingOrder = _sortingOrder;
			}
		}
	}
}
