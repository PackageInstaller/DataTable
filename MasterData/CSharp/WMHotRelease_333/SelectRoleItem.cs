using UnityEngine;
using UnityEngine.UI;

public class SelectRoleItem : HotBehaviour
{
	public Text text;

	private int _cardId = -1;

	private CallBackInt _cbSelect;

	public static void Show(Transform parent, int cardId, CallBackInt cbSelect)
	{
		SelectRoleItem selectRoleItem = LogicUtils.AddChild<SelectRoleItem>(parent, "UIPrefabsScenes/MainScene/SelectRoleItem", -1, string.Empty);
		selectRoleItem.Init(cardId, cbSelect);
	}

	private void Init(int cardId, CallBackInt cbSelect)
	{
		_cardId = cardId;
		_cbSelect = cbSelect;
		text.text = HotBehaviour.LANG("452") + cardId;
		gameObject.GetComponentInChildren<Button>().onClick.AddListener(OnClickSelect);
	}

	public void OnClickSelect()
	{
		_cbSelect(_cardId);
	}
}
