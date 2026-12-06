using UnityEngine;
using UnityEngine.UI;

public class SelectButton : HotBehaviour
{
	public Text MainSever;

	private string _areaId;

	private CallBackString _callBackString;

	public static SelectButton GetItem(Transform parent)
	{
		return LogicUtils.AddChild<SelectButton>(parent, "UIPrefabsScenes/LoginScene/SelectButton.prefab", -1, string.Empty, isSetSizeZero: false);
	}

	public void Init(string mainSever, string areaId, CallBackString callBackString)
	{
		MainSever.text = mainSever;
		_areaId = areaId;
		_callBackString = callBackString;
	}

	public void OnClick()
	{
		if (_callBackString != null)
		{
			_callBackString(_areaId);
		}
	}
}
