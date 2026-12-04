#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine.Events;

namespace CSnap.Client;

public class ComReturnBtnItem : AUIItemView
{
	private MonoComReturnBtnItem _monoData;

	private UIButton _button;

	private UnityAction _customAction;

	private ulong _customTxtTitle;

	private bool _isInit;

	protected override void OnOpen()
	{
		ItemInit();
		_button.onClick.AddListener(OnButtonReturnClick);
		RefreshText();
	}

	protected override void OnClose()
	{
		if (_isInit)
		{
			_button.onClick.RemoveListener(OnButtonReturnClick);
			ItemClear();
		}
	}

	private void ItemInit()
	{
		if (!_isInit)
		{
			_isInit = true;
			if (_monoData == null)
			{
				_monoData = GetComponent<MonoComReturnBtnItem>();
			}
			if (_button == null)
			{
				_button = GetComponent<UIButton>();
			}
		}
	}

	private void RefreshText()
	{
		if (_customTxtTitle != 0)
		{
			_monoData.txtTitle.SetText(_customTxtTitle);
			if (_monoData.txtTitle.TryGetComponent<UILanguageText>(out var component))
			{
				component.textId = _customTxtTitle;
			}
		}
	}

	public void ItemClear()
	{
		_customAction = null;
		_customTxtTitle = 0uL;
	}

	public void Refresh(UnityAction onButtonClick, ulong langId = 0uL)
	{
		ItemInit();
		if (onButtonClick != null)
		{
			_customAction = onButtonClick;
		}
		if (langId != 0L)
		{
			_customTxtTitle = langId;
		}
		RefreshText();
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
