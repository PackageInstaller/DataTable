using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoomItem : UIMonoBase
{
	public GameObject goNormalBg;

	public GameObject goFightBg;

	public RawImage rawimgMap;

	public UITextMeshPro txtRoomName;

	public UITextMeshPro txtRoomID;

	public UITextMeshPro txtPlayName;

	public UITextMeshPro txtMapName;

	public Transform grpPlayerNum;

	public UITextMeshPro txtPlayer;

	public UITextMeshPro txtPlayerNum;

	public Transform grpWatcherNum;

	public UITextMeshPro txtWatcher;

	public UITextMeshPro txtWatcherNum;

	public Transform btnItem;

	public Transform transSelFrame;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNormalBg = GetUIObjectByIndex<Transform>(0).gameObject;
		goFightBg = GetUIObjectByIndex<Transform>(1).gameObject;
		rawimgMap = GetUIObjectByIndex<RawImage>(2);
		txtRoomName = GetUIObjectByIndex<UITextMeshPro>(3);
		txtRoomID = GetUIObjectByIndex<UITextMeshPro>(4);
		txtPlayName = GetUIObjectByIndex<UITextMeshPro>(5);
		txtMapName = GetUIObjectByIndex<UITextMeshPro>(6);
		grpPlayerNum = GetUIObjectByIndex<Transform>(7);
		txtPlayer = GetUIObjectByIndex<UITextMeshPro>(8);
		txtPlayerNum = GetUIObjectByIndex<UITextMeshPro>(9);
		grpWatcherNum = GetUIObjectByIndex<Transform>(10);
		txtWatcher = GetUIObjectByIndex<UITextMeshPro>(11);
		txtWatcherNum = GetUIObjectByIndex<UITextMeshPro>(12);
		btnItem = GetUIObjectByIndex<Transform>(13);
		transSelFrame = GetUIObjectByIndex<Transform>(14);
	}
}
