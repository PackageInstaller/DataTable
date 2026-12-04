using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoMatchRoleLabelViewItem : UIMonoBase
{
	public Transform remainRole;

	public Image imgSelf;

	public Transform ComUserEntryItem;

	public GameObject goComRankItem;

	public GameObject goTeammate;

	public UIButton btnRemovePlayer;

	public UIButton btnPlayerInfo;

	public Transform transMyRole;

	public Image imgTeamLeader;

	public UITextMeshPro txtTitle;

	public Transform transState;

	public Transform transNotready;

	public UITextMeshPro txtRoleName;

	public UIButton btnExit;

	public UIButton btnArrowDown;

	public UIButton btnArrowUp;

	public GameObject goVoice;

	public override void RegisterUI()
	{
		base.RegisterUI();
		remainRole = GetUIObjectByIndex<Transform>(0);
		imgSelf = GetUIObjectByIndex<Image>(1);
		ComUserEntryItem = GetUIObjectByIndex<Transform>(2);
		goComRankItem = GetUIObjectByIndex<Transform>(4).gameObject;
		goTeammate = GetUIObjectByIndex<Transform>(6).gameObject;
		btnRemovePlayer = GetUIObjectByIndex<UIButton>(7);
		btnPlayerInfo = GetUIObjectByIndex<UIButton>(8);
		transMyRole = GetUIObjectByIndex<Transform>(9);
		imgTeamLeader = GetUIObjectByIndex<Image>(10);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(11);
		transState = GetUIObjectByIndex<Transform>(12);
		transNotready = GetUIObjectByIndex<Transform>(13);
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(14);
		btnExit = GetUIObjectByIndex<UIButton>(15);
		btnArrowDown = GetUIObjectByIndex<UIButton>(16);
		btnArrowUp = GetUIObjectByIndex<UIButton>(17);
		goVoice = GetUIObjectByIndex<Transform>(18).gameObject;
	}
}
