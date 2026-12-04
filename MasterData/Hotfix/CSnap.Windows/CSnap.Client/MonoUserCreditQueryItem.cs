namespace CSnap.Client;

public class MonoUserCreditQueryItem : UIMonoBase
{
	public UITextMeshPro txtTime;

	public UITextMeshPro txtScore1;

	public UITextMeshPro txtScore2;

	public UITextMeshPro txtDetail;

	public UITextMeshPro txtAppealed;

	public UIButton btnAppeal;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTime = GetUIObjectByIndex<UITextMeshPro>(0);
		txtScore1 = GetUIObjectByIndex<UITextMeshPro>(1);
		txtScore2 = GetUIObjectByIndex<UITextMeshPro>(2);
		txtDetail = GetUIObjectByIndex<UITextMeshPro>(3);
		txtAppealed = GetUIObjectByIndex<UITextMeshPro>(4);
		btnAppeal = GetUIObjectByIndex<UIButton>(5);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}
