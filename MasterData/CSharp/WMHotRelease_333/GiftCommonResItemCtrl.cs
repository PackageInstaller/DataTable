using UnityEngine;
using UnityEngine.UI;

public class GiftCommonResItemCtrl : HotBehaviour
{
	public Text Name;

	public Text Number;

	public CommonResItemCtrl CommonResItem;

	public static GiftCommonResItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Shop/GiftBag/GiftCommonResItem", -1, string.Empty).GetHotComponent<GiftCommonResItemCtrl>();
	}

	public void Init(string resStr, string resName, string resNumber)
	{
		Name.text = resName;
		Number.text = string.Format(HotBehaviour.LANG("1710"), resNumber);
		CommonResItem.ShowResUIOfGoodsInfo(resStr);
	}
}
