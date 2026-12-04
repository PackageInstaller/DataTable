using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleSkillDetailsFloatingPanelController : UIMonoBase
{
	public UIButton btnBg;

	public UITextMeshPro txtSkillName;

	public UITextMeshPro txtSkillLv;

	public UITextMeshPro txtSkillType;

	public Transform transSkillItemBase;

	public UIScrollView scrollTxt;

	public Transform transVideo;

	public RawImage rawimgVideo;

	public Image imgSkill;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBg = GetUIObjectByIndex<UIButton>(0);
		txtSkillName = GetUIObjectByIndex<UITextMeshPro>(1);
		txtSkillLv = GetUIObjectByIndex<UITextMeshPro>(2);
		txtSkillType = GetUIObjectByIndex<UITextMeshPro>(3);
		transSkillItemBase = GetUIObjectByIndex<Transform>(4);
		scrollTxt = GetUIObjectByIndex<UIScrollView>(12);
		transVideo = GetUIObjectByIndex<Transform>(13);
		rawimgVideo = GetUIObjectByIndex<RawImage>(14);
		imgSkill = GetUIObjectByIndex<Image>(15);
	}
}
