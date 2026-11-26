using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class PageLibraryBook : Page, IEscSystem, IUISystem
{
	private const string BTN_CLOSE = "onClickClose";

	private Action _closeFunc;

	private Action _onClose;

	private Action _onPreClose;

	private bool _isClose;

	public override void Created()
	{
		bind.Get<LButton>("onClickClose").onClick.AddListener(Close);
		_isClose = false;
	}

	public void RefreshData()
	{
		_isClose = false;
	}

	public void SetCloseFunc(Action closeFunc)
	{
		_closeFunc = closeFunc;
	}

	public void SetOnCloseHandler(Action onClose)
	{
		_onClose = onClose;
	}

	public override void OnClose()
	{
		base.OnClose();
		OnCloseCallback();
	}

	private void Close()
	{
		if (!_isClose)
		{
			_isClose = true;
			if (_closeFunc != null)
			{
				_closeFunc();
				Dispose();
				return;
			}
			_onPreClose?.Invoke();
			UIManager.Close(name);
			_onClose?.Invoke();
			Dispose();
		}
	}

	private void Dispose()
	{
		_onClose = null;
		_closeFunc = null;
	}

	public void SetOnPreCloseHandler(Action onPreClose)
	{
		_onPreClose = onPreClose;
	}

	public void OnEsc()
	{
		Close();
	}
}
