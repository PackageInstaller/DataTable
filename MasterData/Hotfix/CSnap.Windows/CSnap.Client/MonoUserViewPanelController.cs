using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoUserViewPanelController : UIMonoBase
{
	public UISelectScrollView scrollSort;

	public UITextMeshPro txtSelectName;

	public UITextMeshPro txtSession;

	public UITextMeshPro txtWinRate;

	public UITextMeshPro txtMvp;

	public UITextMeshPro txtScore;

	public UIList_New listRectData;

	public UIDropDown dropdownSeason;

	public Transform transRadar;

	public Image imgRader;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollSort = GetUIObjectByIndex<UISelectScrollView>(0);
		txtSelectName = GetUIObjectByIndex<UITextMeshPro>(1);
		txtSession = GetUIObjectByIndex<UITextMeshPro>(2);
		txtWinRate = GetUIObjectByIndex<UITextMeshPro>(3);
		txtMvp = GetUIObjectByIndex<UITextMeshPro>(4);
		txtScore = GetUIObjectByIndex<UITextMeshPro>(5);
		listRectData = GetUIObjectByIndex<UIList_New>(6);
		dropdownSeason = GetUIObjectByIndex<UIDropDown>(9);
		transRadar = GetUIObjectByIndex<Transform>(10);
		imgRader = GetUIObjectByIndex<Image>(11);
	}
}
