using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoIngameChatMsgItem : UIMonoBase
{
	public GameObject goIndex;

	public UITextMeshPro txtIndex;

	public UITextMeshPro txtName;

	public UITextMeshPro txtContent;

	public Image imgEmoji;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goIndex = GetUIObjectByIndex<Transform>(0).gameObject;
		txtIndex = GetUIObjectByIndex<UITextMeshPro>(1);
		txtName = GetUIObjectByIndex<UITextMeshPro>(2);
		txtContent = GetUIObjectByIndex<UITextMeshPro>(3);
		imgEmoji = GetUIObjectByIndex<Image>(4);
	}
}
