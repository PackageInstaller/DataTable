using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBanPickMapDisplayPanelController : UIMonoBase
{
	public UITextMeshPro txtMapName;

	public UITextMeshPro txtModeName;

	public RawImage rawimgMapImage;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtMapName = GetUIObjectByIndex<UITextMeshPro>(0);
		txtModeName = GetUIObjectByIndex<UITextMeshPro>(1);
		rawimgMapImage = GetUIObjectByIndex<RawImage>(2);
	}
}
