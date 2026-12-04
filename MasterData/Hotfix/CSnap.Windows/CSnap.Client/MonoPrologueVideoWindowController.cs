using UnityEngine;

namespace CSnap.Client;

public class MonoPrologueVideoWindowController : UIMonoBase
{
	public UIVideoItem uiVideoItem;

	public UIButton btnBgCast;

	public UIButton btnSkipAll;

	public GameObject goSkipDisabled;

	public UITextMeshPro txtSkipDisabledHint;

	public UITextMeshPro txtContent;

	public GameObject goScreenDialogue;

	public UITextMeshPro txtMain;

	public override void RegisterUI()
	{
		base.RegisterUI();
		uiVideoItem = GetUIObjectByIndex<UIVideoItem>(0);
		btnBgCast = GetUIObjectByIndex<UIButton>(1);
		btnSkipAll = GetUIObjectByIndex<UIButton>(2);
		goSkipDisabled = GetUIObjectByIndex<Transform>(0).gameObject;
		txtSkipDisabledHint = GetUIObjectByIndex<UITextMeshPro>(0);
		txtContent = GetUIObjectByIndex<UITextMeshPro>(3);
		goScreenDialogue = GetUIObjectByIndex<Transform>(4).gameObject;
		txtMain = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}
