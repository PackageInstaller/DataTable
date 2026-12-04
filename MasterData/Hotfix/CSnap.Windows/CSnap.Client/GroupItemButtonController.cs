#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;

namespace CSnap.Client;

public class GroupItemButtonController : UIComponentBase
{
	public List<GroupItemButton> GroupItemButtons;

	public int currentIndex;

	public override void OnOpen()
	{
		InitButton();
	}

	public override void OnClose()
	{
		foreach (GroupItemButton groupItemButton in GroupItemButtons)
		{
			if (groupItemButton != null)
			{
				groupItemButton.ControllerCallBackUnBind(SetValueWithNotify);
				groupItemButton.RemoveButtonRealLogic(DefaultReturn);
			}
		}
	}

	public void InitButtonController()
	{
		foreach (GroupItemButton groupItemButton in GroupItemButtons)
		{
			if (groupItemButton != null)
			{
				groupItemButton.ControllerCallBackUnBind(SetValueWithNotify);
			}
		}
		GroupItemButtons.Clear();
		GetChildButton();
		InitButton();
	}

	private void GetChildButton()
	{
		GroupItemButton[] componentsInChildren = GetComponentsInChildren<GroupItemButton>();
		GroupItemButtons.AddRange(componentsInChildren);
		foreach (GroupItemButton groupItemButton in GroupItemButtons)
		{
			groupItemButton.AddButtonRealLogic(DefaultReturn);
		}
	}

	private bool DefaultReturn()
	{
		return true;
	}

	public void InitButton()
	{
		SetButtonIndex();
		foreach (GroupItemButton groupItemButton in GroupItemButtons)
		{
			groupItemButton.ControllerCallBackBind(SetValueWithNotify);
		}
	}

	private void SetButtonIndex()
	{
		int count = GroupItemButtons.Count;
		for (int i = 0; i < count; i++)
		{
			GroupItemButtons.get_Item(i).SetIndex(i);
		}
	}

	public void SetValueWithNotify(int _index, string _playerPrefsName)
	{
		int count = GroupItemButtons.Count;
		bool flag = count == 0;
		for (int i = 0; i < count; i++)
		{
			bool flag2 = GroupItemButtons.get_Item(i).IsEqualButton(_index);
			GroupItemButtons.get_Item(i).GetValueChangeByController(flag2);
			if (!flag)
			{
				flag = flag2;
			}
		}
		currentIndex = _index;
		if (!flag && !string.IsNullOrEmpty(_playerPrefsName))
		{
			Log.Error($"[GroupItemButtonController] 设置默认值错误，按钮没初始值 _index：{_index} _playerPrefsName:{_playerPrefsName} length：{count}");
		}
	}
}
