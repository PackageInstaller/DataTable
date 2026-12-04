using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLobbyBattlePassItem : UIMonoBase
{
	public Image imgIconSeason;

	public UITextMeshPro txtTitle;

	public Image imgMainBPBar;

	public UITextMeshPro txtBPLv;

	public GameObject goMagnification;

	public UITextMeshPro txtDeacNum;

	public GameObject goRedDot;

	public GameObject goComFrmRedDotItem;

	public GameObject goComFrmRedDotBoxItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgIconSeason = GetUIObjectByIndex<Image>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		imgMainBPBar = GetUIObjectByIndex<Image>(2);
		txtBPLv = GetUIObjectByIndex<UITextMeshPro>(3);
		goMagnification = GetUIObjectByIndex<Transform>(4).gameObject;
		txtDeacNum = GetUIObjectByIndex<UITextMeshPro>(5);
		goRedDot = GetUIObjectByIndex<Transform>(6).gameObject;
		goComFrmRedDotItem = GetUIObjectByIndex<Transform>(7).gameObject;
		goComFrmRedDotBoxItem = GetUIObjectByIndex<Transform>(8).gameObject;
	}
}
