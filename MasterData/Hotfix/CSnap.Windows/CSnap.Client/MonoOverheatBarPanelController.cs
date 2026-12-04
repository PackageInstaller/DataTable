using UnityEngine.UI;

namespace CSnap.Client;

public class MonoOverheatBarPanelController : UIMonoBase
{
	public Image imgOccupyFrm;

	public Image imgOccupy;

	public Image imgOccupyBarBack;

	public Image imgOccupyBarForward;

	public UITextMeshPro txtOccupyProgress;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgOccupyFrm = GetUIObjectByIndex<Image>(0);
		imgOccupy = GetUIObjectByIndex<Image>(1);
		imgOccupyBarBack = GetUIObjectByIndex<Image>(2);
		imgOccupyBarForward = GetUIObjectByIndex<Image>(3);
		txtOccupyProgress = GetUIObjectByIndex<UITextMeshPro>(4);
	}
}
