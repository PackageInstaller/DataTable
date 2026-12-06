using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RecGoodsItemCtrl : HotBehaviour
{
	public Text Time;

	private CallBackDicStringString _callBack;

	private Dictionary<string, string> _dic = new Dictionary<string, string>();

	public bool isInit;

	public static RecGoodsItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Shop/RecGoodsItem", -1, string.Empty).GetHotComponent<RecGoodsItemCtrl>();
	}

	public void Init(IReadOnlyDictionary<string, string> dic, CallBackDicStringString callBack)
	{
		_callBack = callBack;
		if (Time != null)
		{
			Time.text = dic.get_Item("desc");
		}
		string[] array = dic.get_Item("skip_page").Split('-');
		_dic.set_Item("list", array[0]);
		_dic.set_Item("tab", array[1]);
		isInit = true;
	}

	public void OnClickShowGoods()
	{
		if (_callBack != null)
		{
			_callBack(_dic);
		}
	}
}
