using System;
using UnityEngine;

namespace CSnap.Client;

public class GroupItemButton : UIComponentBase
{
	private int index;

	[SerializeField]
	private UIButton m_button;

	public GameObject normalRoot;

	public GameObject isOnRoot;

	public GameObject m_line;

	public UILanguageText normalLanguageText;

	public UILanguageText isOnLanguageText;

	private bool isOn;

	private Action<int, string> ControllerCallBack;

	private Func<bool> buttonLogic;

	public override void OnOpen()
	{
		m_button.onClick.AddListener(BroadCastClickEvent);
		if (!isOn)
		{
			CloseBtn();
		}
	}

	public override void OnClose()
	{
		m_button.onClick.RemoveListener(BroadCastClickEvent);
		buttonLogic = null;
		ControllerCallBack = null;
		index = 0;
		CloseBtn();
	}

	public void OnReset()
	{
		buttonLogic = null;
	}

	public void ControllerCallBackBind(Action<int, string> callback)
	{
		ControllerCallBack = (Action<int, string>)Delegate.Remove(ControllerCallBack, callback);
		ControllerCallBack = (Action<int, string>)Delegate.Combine(ControllerCallBack, callback);
	}

	public void ControllerCallBackUnBind(Action<int, string> callback)
	{
		if (ControllerCallBack != null)
		{
			ControllerCallBack = (Action<int, string>)Delegate.Remove(ControllerCallBack, callback);
		}
	}

	public void AddButtonRealLogic(Func<bool> realLogic)
	{
		buttonLogic = (Func<bool>)Delegate.Remove(buttonLogic, realLogic);
		buttonLogic = (Func<bool>)Delegate.Combine(buttonLogic, realLogic);
	}

	public void RemoveButtonRealLogic(Func<bool> realLogic)
	{
		buttonLogic = (Func<bool>)Delegate.Remove(buttonLogic, realLogic);
	}

	public void GetValueChangeByController(bool _isOn)
	{
		if (_isOn != isOn)
		{
			if (!_isOn)
			{
				CloseBtn();
			}
			else
			{
				OpenBtn();
			}
		}
	}

	public void SetIndex(int _index)
	{
		index = _index;
	}

	public bool IsEqualButton(int _index)
	{
		return index == _index;
	}

	public void SetLineActive(bool state)
	{
		m_line.SetActive(state);
	}

	private void OpenBtn()
	{
		SetIsOnStateShow(state: true);
	}

	private void CloseBtn()
	{
		SetIsOnStateShow(state: false);
	}

	private void SetIsOnStateShow(bool state)
	{
		isOn = state;
		ControlShowState(state);
		if (normalRoot != null)
		{
			UIUtils.SetActive(normalRoot, !isOn);
		}
		if (isOnRoot != null)
		{
			UIUtils.SetActive(isOnRoot, isOn);
		}
	}

	private void ControlShowState(bool state)
	{
		m_button.interactable = !state;
	}

	private void BroadCastClickEvent()
	{
		if (!isOn && buttonLogic != null && buttonLogic())
		{
			OpenBtn();
			ControllerCallBack(index, null);
		}
	}
}
