using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsSort : UIMonoBase
{
	public UISelectScrollView scrollSort;

	public UITextMeshPro txtSortType;

	public Image imgArrowType;

	public Image imgUpType;

	public UIButton btnSort;

	public UIToggleEx toggleOrder;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollSort = GetUIObjectByIndex<UISelectScrollView>(0);
		txtSortType = GetUIObjectByIndex<UITextMeshPro>(1);
		imgArrowType = GetUIObjectByIndex<Image>(2);
		imgUpType = GetUIObjectByIndex<Image>(3);
		btnSort = GetUIObjectByIndex<UIButton>(4);
		toggleOrder = GetUIObjectByIndex<UIToggleEx>(5);
	}
}
