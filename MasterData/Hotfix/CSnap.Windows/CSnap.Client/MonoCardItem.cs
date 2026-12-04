using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCardItem : UIMonoBase
{
	public Transform content;

	public Image imgbg;

	public Image imgcardicon;

	public Image imgqualitylight;

	public Transform maskquality;

	public Image imgquality;

	public Image imglockbg;

	public UITextMeshPro txtlock;

	public Image imglight;

	public override void RegisterUI()
	{
		base.RegisterUI();
		content = GetUIObjectByIndex<Transform>(0);
		imgbg = GetUIObjectByIndex<Image>(1);
		imgcardicon = GetUIObjectByIndex<Image>(2);
		imgqualitylight = GetUIObjectByIndex<Image>(3);
		maskquality = GetUIObjectByIndex<Transform>(4);
		imgquality = GetUIObjectByIndex<Image>(5);
		imglockbg = GetUIObjectByIndex<Image>(6);
		txtlock = GetUIObjectByIndex<UITextMeshPro>(7);
		imglight = GetUIObjectByIndex<Image>(8);
	}
}
