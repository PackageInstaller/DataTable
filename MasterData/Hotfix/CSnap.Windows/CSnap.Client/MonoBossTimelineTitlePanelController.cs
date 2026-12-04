using UnityEngine;

namespace CSnap.Client;

public class MonoBossTimelineTitlePanelController : UIMonoBase
{
	public GameObject goBackGround;

	public UITextMeshPro txtBossName;

	public UITextMeshPro txtBossDesc;

	public GameObject goSkip;

	public UITextMeshPro txtClickToContinue;

	public UIButton btnSkip;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBackGround = GetUIObjectByIndex<Transform>(0).gameObject;
		txtBossName = GetUIObjectByIndex<UITextMeshPro>(1);
		txtBossDesc = GetUIObjectByIndex<UITextMeshPro>(2);
		goSkip = GetUIObjectByIndex<Transform>(3).gameObject;
		txtClickToContinue = GetUIObjectByIndex<UITextMeshPro>(4);
		btnSkip = GetUIObjectByIndex<UIButton>(5);
	}
}
