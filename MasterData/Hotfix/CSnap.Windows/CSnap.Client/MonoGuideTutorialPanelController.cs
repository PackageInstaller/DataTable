using UnityEngine;

namespace CSnap.Client;

public class MonoGuideTutorialPanelController : UIMonoBase
{
	public UIButton btnTemp;

	public Transform contentMask;

	public Transform contentFinger;

	public Transform contentTips;

	public UIButton btnSkip;

	public UIButton btnSkipAll;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnTemp = GetUIObjectByIndex<UIButton>(0);
		contentMask = GetUIObjectByIndex<Transform>(1);
		contentFinger = GetUIObjectByIndex<Transform>(2);
		contentTips = GetUIObjectByIndex<Transform>(3);
		btnSkip = GetUIObjectByIndex<UIButton>(4);
		btnSkipAll = GetUIObjectByIndex<UIButton>(5);
	}
}
