using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleAvatarHeadItem : UIMonoBase
{
	public Image imgSelffrm;

	public Image imgSelffrm2;

	public Image imgAvatar;

	public Image imgDeath;

	public UITextMeshPro txtCountdown;

	public Image imgComputer;

	public Image imgTransform;

	public Image imgExpProgress;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgSelffrm = GetUIObjectByIndex<Image>(0);
		imgSelffrm2 = GetUIObjectByIndex<Image>(1);
		imgAvatar = GetUIObjectByIndex<Image>(2);
		imgDeath = GetUIObjectByIndex<Image>(3);
		txtCountdown = GetUIObjectByIndex<UITextMeshPro>(4);
		imgComputer = GetUIObjectByIndex<Image>(5);
		imgTransform = GetUIObjectByIndex<Image>(6);
		imgExpProgress = GetUIObjectByIndex<Image>(7);
	}
}
