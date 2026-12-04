using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoItemDetailsSourceCellItem : UIMonoBase
{
	public UITextMeshPro txtSourceDesc;

	public UITextMeshPro txtNum;

	public GameObject goGoto;

	public Image imgIcon;

	public GameObject goLock;

	public GameObject goComplete;

	public GameObject goSynthesis;

	public Image imgSynthesisIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtSourceDesc = GetUIObjectByIndex<UITextMeshPro>(0);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(1);
		goGoto = GetUIObjectByIndex<Transform>(2).gameObject;
		imgIcon = GetUIObjectByIndex<Image>(3);
		goLock = GetUIObjectByIndex<Transform>(4).gameObject;
		goComplete = GetUIObjectByIndex<Transform>(5).gameObject;
		goSynthesis = GetUIObjectByIndex<Transform>(6).gameObject;
		imgSynthesisIcon = GetUIObjectByIndex<Image>(7);
	}
}
