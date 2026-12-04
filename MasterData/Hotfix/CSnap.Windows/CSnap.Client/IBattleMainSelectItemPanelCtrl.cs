namespace CSnap.Client;

public interface IBattleMainSelectItemPanelCtrl
{
	void OnOpen(InteractBtnHudOpenParam _openParam, OnInteractBtnHudPanelItemListChange _itemListChangeCallBack);

	void OnClose();

	void OnUpdate();

	void SelectItem(int _itemId, int _num);

	IBattleMainSelectItem GetItemInfoProxy();
}
