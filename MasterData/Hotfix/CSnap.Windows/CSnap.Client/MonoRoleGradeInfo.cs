using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleGradeInfo : UIMonoBase
{
	public UIButton btnProgress;

	public GameObject goProgress;

	public Image imgProgressBg;

	public Image imgAddExp;

	public Image imgCurExp;

	public Image imgAddGradeExp;

	public Image imgMaxGradeExp;

	public GameObject goProgressLv;

	public UITextMeshPro txtAddExp;

	public UITextMeshPro txtCurExp;

	public UITextMeshPro txtTarExp;

	public Image imgIcon;

	public UITextMeshPro txtLv;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnProgress = GetUIObjectByIndex<UIButton>(0);
		goProgress = GetUIObjectByIndex<Transform>(1).gameObject;
		imgProgressBg = GetUIObjectByIndex<Image>(2);
		imgAddExp = GetUIObjectByIndex<Image>(3);
		imgCurExp = GetUIObjectByIndex<Image>(4);
		imgAddGradeExp = GetUIObjectByIndex<Image>(5);
		imgMaxGradeExp = GetUIObjectByIndex<Image>(6);
		goProgressLv = GetUIObjectByIndex<Transform>(7).gameObject;
		txtAddExp = GetUIObjectByIndex<UITextMeshPro>(8);
		txtCurExp = GetUIObjectByIndex<UITextMeshPro>(9);
		txtTarExp = GetUIObjectByIndex<UITextMeshPro>(10);
		imgIcon = GetUIObjectByIndex<Image>(11);
		txtLv = GetUIObjectByIndex<UITextMeshPro>(12);
	}
}
