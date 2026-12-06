using System;
using GameLogic.Helper;
using UnityEngine;

public class UINode_GetWayItem : MonoBehaviour
{
	public BoxCollider boxCollider;

	[Header("锁定")]
	public GameObject uiObj_lock;

	public UILabel label_lockWay;

	[Header("未锁定")]
	public GameObject uiObj_unlock;

	public GameObject uiObj_unlockArrow;

	public GameObject uiObj_unlockBg;

	public UILabel label_unlockWay;

	private Action _clickAction;

	public void RefreshNoJump(string gotoDesc)
	{
		_clickAction = null;
		GLMisc.SetActive(uiObj_lock, in_enable: false);
		GLMisc.SetActive(uiObj_unlock, in_enable: true);
		GLMisc.SetActive(uiObj_unlockArrow, in_enable: false);
		GLMisc.SetActive(uiObj_unlockBg, in_enable: false);
		GLMisc.SetText(label_unlockWay, gotoDesc);
		boxCollider.enabled = false;
	}

	public void RefreshLock(string gotoDesc, Action action)
	{
		_clickAction = action;
		GLMisc.SetActive(uiObj_lock, in_enable: true);
		GLMisc.SetActive(uiObj_unlock, in_enable: false);
		GLMisc.SetText(label_lockWay, gotoDesc);
	}

	public void RefreshUnlock(string gotoDesc, Action action)
	{
		_clickAction = action;
		GLMisc.SetActive(uiObj_lock, in_enable: false);
		GLMisc.SetActive(uiObj_unlock, in_enable: true);
		GLMisc.SetActive(uiObj_unlockArrow, in_enable: true);
		GLMisc.SetActive(uiObj_unlockBg, in_enable: true);
		GLMisc.SetText(label_unlockWay, gotoDesc);
	}

	public void CB_ClickJump()
	{
		_clickAction?.Invoke();
	}
}
