using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleBDCardIconItem : UIMonoBase
{
	public Transform rootEmpty;

	public Transform rootNormal;

	public Image imgSkillIcon;

	public Image imgDisable;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rootEmpty = GetUIObjectByIndex<Transform>(0);
		rootNormal = GetUIObjectByIndex<Transform>(1);
		imgSkillIcon = GetUIObjectByIndex<Image>(2);
		imgDisable = GetUIObjectByIndex<Image>(3);
	}
}
