using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPVEProgressPanelController : UIMonoBase
{
	public Slider sliderprogress;

	public UITextMeshPro txtprogressplayer;

	public Transform contentBossLogo;

	public Transform contentEliteMonsterLogo;

	public Transform contentBDLogo;

	public override void RegisterUI()
	{
		base.RegisterUI();
		sliderprogress = GetUIObjectByIndex<Slider>(0);
		txtprogressplayer = GetUIObjectByIndex<UITextMeshPro>(1);
		contentBossLogo = GetUIObjectByIndex<Transform>(2);
		contentEliteMonsterLogo = GetUIObjectByIndex<Transform>(3);
		contentBDLogo = GetUIObjectByIndex<Transform>(4);
	}
}
