#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class SimpleReturnBtnItem : AUIItemView
{
	private UIButton _button;

	private Action _customAction;

	private bool _isInit;

	public void Refresh(Action onButtonClick)
	{
		ItemInit();
		if (onButtonClick != null)
		{
			_customAction = onButtonClick;
		}
	}

	protected override void OnOpen()
	{
		ItemInit();
		_button.onClick.AddListener(OnButtonReturnClick);
	}

	protected override void OnClose()
	{
		if (_isInit)
		{
			_button.onClick.RemoveListener(OnButtonReturnClick);
		}
		ItemClear();
	}

	private void ItemInit()
	{
		if (!_isInit)
		{
			_isInit = true;
			if (_button == null)
			{
				_button = GetComponent<UIButton>();
			}
		}
	}

	public void ItemClear()
	{
		_customAction = null;
	}

	private void OnButtonReturnClick()
	{
		if (_customAction != null)
		{
			_customAction();
		}
		else if (_window != null && _window.CloseRequest != null)
		{
			_window.CloseRequest(_window);
		}
		else
		{
			CSnapLogInstance.Error("!!异常 玩家点击了返回按钮，没有可执行的事件");
		}
	}
}
