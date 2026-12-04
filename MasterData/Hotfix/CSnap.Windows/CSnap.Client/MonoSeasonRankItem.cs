using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSeasonRankItem : UIMonoBase
{
	public GameObject goStateSel;

	public Image imgRankIcon;

	public UITextMeshPro txtRankDesc;

	public GameObject goRankPoints;

	public UITextMeshPro txtRankPoints;

	public GameObject goProgressNml;

	public Image imgProgressNml;

	public GameObject goProgressSel;

	public Image imgProgressSel;

	public Image imgDotSel;

	public UIList_New listItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goStateSel = GetUIObjectByIndex<Transform>(0).gameObject;
		imgRankIcon = GetUIObjectByIndex<Image>(1);
		txtRankDesc = GetUIObjectByIndex<UITextMeshPro>(2);
		goRankPoints = GetUIObjectByIndex<Transform>(3).gameObject;
		txtRankPoints = GetUIObjectByIndex<UITextMeshPro>(4);
		goProgressNml = GetUIObjectByIndex<Transform>(5).gameObject;
		imgProgressNml = GetUIObjectByIndex<Image>(6);
		goProgressSel = GetUIObjectByIndex<Transform>(7).gameObject;
		imgProgressSel = GetUIObjectByIndex<Image>(8);
		imgDotSel = GetUIObjectByIndex<Image>(9);
		listItem = GetUIObjectByIndex<UIList_New>(10);
	}
}
