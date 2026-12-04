namespace CSnap.Client;

public class MonoBanPickPlayerListItemViewController : UIMonoBase
{
	public UIScrollView scrollAllyRoles;

	public UIScrollView scrollOpponentRoles;

	public UIList_New listChatBubbles;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollAllyRoles = GetUIObjectByIndex<UIScrollView>(0);
		scrollOpponentRoles = GetUIObjectByIndex<UIScrollView>(1);
		listChatBubbles = GetUIObjectByIndex<UIList_New>(2);
	}
}
