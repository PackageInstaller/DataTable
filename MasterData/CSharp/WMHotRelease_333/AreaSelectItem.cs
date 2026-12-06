using UnityEngine;
using UnityEngine.UI;

public class AreaSelectItem : HotBehaviour
{
	public Text text;

	private string areaId = string.Empty;

	private CallBackString _cbSelect;

	public static void Show(Transform parent, string areaId, CallBackString cbSelect)
	{
		AreaSelectItem areaSelectItem = LogicUtils.AddChild<AreaSelectItem>(parent, "UIPrefabsScenes/AreaSelectDialog/AreaSelectItem", -1, string.Empty);
		areaSelectItem.Init(areaId, cbSelect);
	}

	private void Init(string areaId, CallBackString cbSelect)
	{
		this.areaId = areaId;
		_cbSelect = cbSelect;
		text.text = WMClientLanguage.GetString("Key145") + areaId;
	}

	public void OnClickSelect()
	{
		_cbSelect(areaId);
	}
}
