public class EffectParamEditItemData
{
	public enum FunType
	{
		None,
		HighlightGrid,
		HighlightDecoration,
		HighlightCard,
		UnitParam
	}

	public MapGridItemCtrl itemCtrl;

	public string desc;

	public string param;

	public string funName;

	public FunType funType;

	public EffectParamEditItemData(string str, string param, MapGridItemCtrl itemCtrl)
	{
		this.itemCtrl = itemCtrl;
		this.param = param;
		string[] array = str.Split('$');
		desc = array[0];
		if (array.Length > 1)
		{
			switch (array[1])
			{
			case "grid":
				funType = FunType.HighlightGrid;
				break;
			case "decoration":
				funType = FunType.HighlightDecoration;
				break;
			case "card":
				funType = FunType.HighlightCard;
				break;
			case "unitParam":
				funType = FunType.UnitParam;
				break;
			default:
				funType = FunType.None;
				break;
			}
		}
		else
		{
			funType = FunType.None;
		}
	}
}
