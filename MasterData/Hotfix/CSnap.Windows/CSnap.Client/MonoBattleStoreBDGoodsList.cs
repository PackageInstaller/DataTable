namespace CSnap.Client;

public class MonoBattleStoreBDGoodsList : UIMonoBase
{
	public UITextMeshPro txtTypeName;

	public UIList_New listGoods;

	public UIList_New listGoodsBD;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTypeName = GetUIObjectByIndex<UITextMeshPro>(0);
		listGoods = GetUIObjectByIndex<UIList_New>(1);
		listGoodsBD = GetUIObjectByIndex<UIList_New>(23);
	}
}
