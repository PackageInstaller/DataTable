using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoNDRoomWindowController : UIMonoBase
{
	public UITextMeshPro txtRoomName;

	public Transform transRoomId;

	public UITextMeshPro txtRoomId;

	public Button btnCopy;

	public Button btnSet;

	public Button btnReturn;

	public Button btnPrepare;

	public Image imgBg;

	public UITextMeshPro txtPrepare;

	public Image imgIconBg;

	public Image imgIcon;

	public Button btnEnter;

	public UITextMeshPro txtEnter;

	public UITextMeshPro txtPlayerNumber;

	public Transform TroopCommonView;

	public Transform contentTeam1;

	public RawImage rawimgMap;

	public UITextMeshPro txtMapName;

	public UITextMeshPro txtPlayingMethod;

	public Button btnSet2;

	public Transform contentTeam2;

	public Transform contentTeam3;

	public Transform contentTeam4;

	public Transform contentTeam5;

	public Transform transExchange;

	public UITextMeshPro txtExchange;

	public Button btnRefuse;

	public Button btnAgree;

	public Slider sliderTimeline;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtRoomName = GetUIObjectByIndex<UITextMeshPro>(0);
		transRoomId = GetUIObjectByIndex<Transform>(1);
		txtRoomId = GetUIObjectByIndex<UITextMeshPro>(2);
		btnCopy = GetUIObjectByIndex<Button>(3);
		btnSet = GetUIObjectByIndex<Button>(4);
		btnReturn = GetUIObjectByIndex<Button>(5);
		btnPrepare = GetUIObjectByIndex<Button>(7);
		imgBg = GetUIObjectByIndex<Image>(8);
		txtPrepare = GetUIObjectByIndex<UITextMeshPro>(9);
		imgIconBg = GetUIObjectByIndex<Image>(10);
		imgIcon = GetUIObjectByIndex<Image>(11);
		btnEnter = GetUIObjectByIndex<Button>(12);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(13);
		txtPlayerNumber = GetUIObjectByIndex<UITextMeshPro>(14);
		TroopCommonView = GetUIObjectByIndex<Transform>(15);
		contentTeam1 = GetUIObjectByIndex<Transform>(16);
		rawimgMap = GetUIObjectByIndex<RawImage>(17);
		txtMapName = GetUIObjectByIndex<UITextMeshPro>(18);
		txtPlayingMethod = GetUIObjectByIndex<UITextMeshPro>(19);
		btnSet2 = GetUIObjectByIndex<Button>(20);
		contentTeam2 = GetUIObjectByIndex<Transform>(21);
		contentTeam3 = GetUIObjectByIndex<Transform>(22);
		contentTeam4 = GetUIObjectByIndex<Transform>(23);
		contentTeam5 = GetUIObjectByIndex<Transform>(24);
		transExchange = GetUIObjectByIndex<Transform>(25);
		txtExchange = GetUIObjectByIndex<UITextMeshPro>(26);
		btnRefuse = GetUIObjectByIndex<Button>(27);
		btnAgree = GetUIObjectByIndex<Button>(28);
		sliderTimeline = GetUIObjectByIndex<Slider>(29);
	}
}
