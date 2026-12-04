using UnityEngine.UI;

namespace CSnap.Client;

public class MonoVIPCardRuleRewardItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public Image imgOnceIcon;

	public UITextMeshPro txtOneDesc;

	public Image imgEveryIcon;

	public UITextMeshPro txtEveryDesc;

	public Image imgEveryTicket;

	public UITextMeshPro txtEveryTicket;

	public Image imgTotalIcon;

	public UITextMeshPro txtTotalDesc;

	public Image imgTotalTicket;

	public UITextMeshPro txtTotalTicket;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		imgOnceIcon = GetUIObjectByIndex<Image>(1);
		txtOneDesc = GetUIObjectByIndex<UITextMeshPro>(2);
		imgEveryIcon = GetUIObjectByIndex<Image>(3);
		txtEveryDesc = GetUIObjectByIndex<UITextMeshPro>(4);
		imgEveryTicket = GetUIObjectByIndex<Image>(5);
		txtEveryTicket = GetUIObjectByIndex<UITextMeshPro>(6);
		imgTotalIcon = GetUIObjectByIndex<Image>(7);
		txtTotalDesc = GetUIObjectByIndex<UITextMeshPro>(8);
		imgTotalTicket = GetUIObjectByIndex<Image>(9);
		txtTotalTicket = GetUIObjectByIndex<UITextMeshPro>(10);
	}
}
