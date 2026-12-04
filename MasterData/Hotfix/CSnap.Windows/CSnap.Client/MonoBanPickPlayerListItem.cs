using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBanPickPlayerListItem : UIMonoBase
{
	public GameObject goBg;

	public GameObject goSelectingEffect;

	public Image imgRole;

	public Image imgQualityFrm;

	public GameObject goLock;

	public UITextMeshPro txtName;

	public UITextMeshPro txtDes;

	public GameObject goBanPickMainChatItem;

	public UITextMeshPro txtChatContent;

	public GameObject goVoice;

	public Image imgRoleBg;

	public GameObject goFXSelectLight;

	public Image imgEmoji;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBg = GetUIObjectByIndex<Transform>(0).gameObject;
		goSelectingEffect = GetUIObjectByIndex<Transform>(1).gameObject;
		imgRole = GetUIObjectByIndex<Image>(2);
		imgQualityFrm = GetUIObjectByIndex<Image>(3);
		goLock = GetUIObjectByIndex<Transform>(4).gameObject;
		txtName = GetUIObjectByIndex<UITextMeshPro>(5);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(6);
		goBanPickMainChatItem = GetUIObjectByIndex<Transform>(7).gameObject;
		txtChatContent = GetUIObjectByIndex<UITextMeshPro>(8);
		goVoice = GetUIObjectByIndex<Transform>(9).gameObject;
		imgRoleBg = GetUIObjectByIndex<Image>(10);
		goFXSelectLight = GetUIObjectByIndex<Transform>(11).gameObject;
		imgEmoji = GetUIObjectByIndex<Image>(12);
	}
}
