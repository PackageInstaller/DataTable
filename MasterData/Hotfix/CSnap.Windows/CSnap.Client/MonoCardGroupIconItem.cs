using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCardGroupIconItem : UIMonoBase
{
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
		imgbg = GetUIObjectByIndex<Image>(0);
		imgcardicon = GetUIObjectByIndex<Image>(1);
		imgqualitylight = GetUIObjectByIndex<Image>(2);
		maskquality = GetUIObjectByIndex<Transform>(3);
		imgquality = GetUIObjectByIndex<Image>(4);
		imglockbg = GetUIObjectByIndex<Image>(5);
		txtlock = GetUIObjectByIndex<UITextMeshPro>(6);
		imglight = GetUIObjectByIndex<Image>(7);
	}
}
