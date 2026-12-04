using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultPanelController : UIMonoBase
{
	public RawImage rawimgBg;

	public UIButton btnMask;

	public GameObject goVictory;

	public UITextMeshPro txtDeco;

	public GameObject goStop;

	public RawImage rawImgStop;

	public RawImage rawImgScreen;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgBg = GetUIObjectByIndex<RawImage>(0);
		btnMask = GetUIObjectByIndex<UIButton>(1);
		goVictory = GetUIObjectByIndex<Transform>(2).gameObject;
		txtDeco = GetUIObjectByIndex<UITextMeshPro>(3);
		goStop = GetUIObjectByIndex<Transform>(4).gameObject;
		rawImgStop = GetUIObjectByIndex<RawImage>(5);
		rawImgScreen = GetUIObjectByIndex<RawImage>(6);
	}
}
