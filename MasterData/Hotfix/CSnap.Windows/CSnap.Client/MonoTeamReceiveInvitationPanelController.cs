using UnityEngine.UI;

namespace CSnap.Client;

public class MonoTeamReceiveInvitationPanelController : UIMonoBase
{
	public Slider sliderTimeLine;

	public Image imgHead;

	public Image imgHeadFrame;

	public UITextMeshPro txtUserName;

	public UITextMeshPro txtDec;

	public UITextMeshPro txtGameMode;

	public UIButton btnCancel;

	public UITextMeshPro txtCancel;

	public UIButton btnAgree;

	public override void RegisterUI()
	{
		base.RegisterUI();
		sliderTimeLine = GetUIObjectByIndex<Slider>(0);
		imgHead = GetUIObjectByIndex<Image>(1);
		imgHeadFrame = GetUIObjectByIndex<Image>(2);
		txtUserName = GetUIObjectByIndex<UITextMeshPro>(3);
		txtDec = GetUIObjectByIndex<UITextMeshPro>(4);
		txtGameMode = GetUIObjectByIndex<UITextMeshPro>(5);
		btnCancel = GetUIObjectByIndex<UIButton>(6);
		txtCancel = GetUIObjectByIndex<UITextMeshPro>(7);
		btnAgree = GetUIObjectByIndex<UIButton>(8);
	}
}
