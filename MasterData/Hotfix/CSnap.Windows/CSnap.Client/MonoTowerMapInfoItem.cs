using UnityEngine.UI;

namespace CSnap.Client;

public class MonoTowerMapInfoItem : UIMonoBase
{
	public Image imgMap;

	public UITextMeshPro txtMapName;

	public UITextMeshPro txtMapDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgMap = GetUIObjectByIndex<Image>(0);
		txtMapName = GetUIObjectByIndex<UITextMeshPro>(1);
		txtMapDesc = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
