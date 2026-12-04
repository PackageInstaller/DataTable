using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoAnnounceContentItem : UIMonoBase
{
	public UITextMeshPro txtAnnounceDes;

	public Transform waitContentImg;

	public RawImage rawimgContent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtAnnounceDes = GetUIObjectByIndex<UITextMeshPro>(0);
		waitContentImg = GetUIObjectByIndex<Transform>(1);
		rawimgContent = GetUIObjectByIndex<RawImage>(2);
	}
}
