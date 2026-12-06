using UnityEngine;
using UnityEngine.UI;

public class BattleEditEleInpuParamItem : HotBehaviour
{
	public delegate void OnCallbackEndEdit(int index, string inputStr);

	public Text textTitle;

	public InputField inputParam;

	private string _lastParamStr;

	public static BattleEditEleInpuParamItem Show(Transform parent, string gridEffectId, string curParam, int index, OnCallbackEndEdit callback)
	{
		BattleEditEleInpuParamItem battleEditEleInpuParamItem = LogicUtils.AddChild<BattleEditEleInpuParamItem>(parent, "UIPrefabsScenes/BattleEditScene/BattleEditEleInpuParamItem", -1, string.Empty);
		battleEditEleInpuParamItem.Init(gridEffectId, curParam, index, callback);
		return battleEditEleInpuParamItem;
	}

	private void Init(string gridEffectId, string curParam, int index, OnCallbackEndEdit callback)
	{
		textTitle.text = gridEffectId + "参数";
		textTitle.color = Color.yellow;
		string text = curParam.Trim();
		inputParam.text = text;
		_lastParamStr = text;
		if (inputParam.text == string.Empty)
		{
			inputParam.text = "不需要参数";
			inputParam.interactable = false;
		}
		inputParam.onEndEdit.AddListener((string inputStr) =>
		{
			string text2 = LogicCache.DicGridEffects.get_Item(gridEffectId).get_Item("params_default");
			if (text2.Split(';').Length != inputStr.Split(';').Length)
			{
				AlertManager.ShowModalWithOnlyOk("参数格式不正确！点击确定恢复到修改前的参数", () =>
				{
					inputParam.text = _lastParamStr;
				}, string.Empty);
			}
			else
			{
				callback?.Invoke(index, inputStr);
			}
		});
	}

	public void DestroySelf()
	{
		Object.DestroyImmediate(gameObject);
	}
}
