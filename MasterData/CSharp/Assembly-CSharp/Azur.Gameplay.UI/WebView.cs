using System;
using Lens.Framework.Managers;
using Lens.Gameplay.UI.WebView;
using UnityEngine;
using Vuplex.WebView;

namespace Azur.Gameplay.UI;

public class WebView : UIModule
{
	private const string URL = "url";

	private const string RESOLUTION = "resolution";

	private const string DRAG_MODE = "dragMode";

	private const string SCROLLING_SENSITIVITY = "scrollingSensitivity";

	private const string DRAG_THRESHOLD = "dragThreshold";

	private CanvasWebViewPrefabBinderWrap<string> m_url;

	private CanvasWebViewPrefabBinderWrapFloat m_resolution;

	private CanvasWebViewPrefabBinderWrapInt m_dragMode;

	private CanvasWebViewPrefabBinderWrapFloat m_scrollingSensitivity;

	private CanvasWebViewPrefabBinderWrapFloat m_dragThreshold;

	private const string LOADING_VIEW = "loadingView";

	private const string WEBVIEWPREFAB = "WebViewPrefab";

	private RectTransform m_loadingViewRect;

	private CanvasWebViewPrefab _webViewPrefab;

	private LoadingView m_loadingView;

	private EventHandler _hdl_onWebViewInitialized;

	private EventHandler<EventArgs<string>> _hdl_onWebViewMessageEmitted;

	private EventHandler<ProgressChangedEventArgs> _hdl_onLoadProgressChanged;

	private EventHandler<LoadFailedEventArgs> _hdl_onPageLoadFailed;

	private bool isShowLoading;

	private Action<string> _messageHandler;

	private string tag;

	private RectTransform m_dragThresholdRect;

	public override void BindComponent()
	{
		base.BindComponent();
		m_url = new CanvasWebViewPrefabBinderWrap<string>("url", bind);
		m_resolution = new CanvasWebViewPrefabBinderWrapFloat("resolution", bind);
		m_dragMode = new CanvasWebViewPrefabBinderWrapInt("dragMode", bind);
		m_scrollingSensitivity = new CanvasWebViewPrefabBinderWrapFloat("scrollingSensitivity", bind);
		m_dragThreshold = new CanvasWebViewPrefabBinderWrapFloat("dragThreshold", bind);
		_webViewPrefab = bind.GetComponent<CanvasWebViewPrefab>("WebViewPrefab");
		m_loadingViewRect = bind.GetComponent<RectTransform>("loadingView");
		tag = GetType().Name;
	}

	public override void Created()
	{
		_hdl_onWebViewInitialized = onWebViewInitialized;
		_hdl_onWebViewMessageEmitted = onWebViewMessageEmitted;
		_hdl_onLoadProgressChanged = onLoadProgressChanged;
		_hdl_onPageLoadFailed = onPageLoadFailed;
		if (m_loadingViewRect != null)
		{
			m_loadingView = AddModule<LoadingView, GameObject>(this, m_loadingViewRect.gameObject);
		}
		m_scrollingSensitivity.Value = 200f;
		m_dragThreshold.Value = 20f;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_loadingView?.DoHide();
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			m_resolution.Value = 1f;
			m_dragMode.Value = 0;
		}
		else
		{
			m_resolution.Value = 0.5f;
			m_dragMode.Value = 1;
		}
		isShowLoading = true;
		WebViewManager.AttachCloudGameInput(_webViewPrefab);
		if (_webViewPrefab.WebView != null)
		{
			registerWebViewEvents();
		}
		else
		{
			_webViewPrefab.Initialized += _hdl_onWebViewInitialized;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_loadingView?.DoHide();
		WebViewManager.DetachCloudGameInput(_webViewPrefab);
		unregisterWebViewEvents();
	}

	public void setResolution(float resolution)
	{
		m_resolution.Value = resolution;
	}

	public void Scroll(Vector2 delta)
	{
		if (!_webViewPrefab || !_webViewPrefab.isActiveAndEnabled || !_webViewPrefab.ScrollingEnabled)
		{
			return;
		}
		IWebView webView = _webViewPrefab.WebView;
		if (webView != null && webView.IsInitialized && !webView.IsDisposed)
		{
			Vector2 size = ((RectTransform)_webViewPrefab.transform).rect.size;
			if (size.x > 0f && size.y > 0f)
			{
				webView.Scroll(new Vector2(delta.x / size.x, delta.y / size.y), new Vector2(0.5f, 0.5f));
			}
		}
	}

	public void showLoading(bool isShowLoading)
	{
		this.isShowLoading = isShowLoading;
	}

	private void registerWebViewEvents()
	{
		if (_webViewPrefab.WebView != null)
		{
			_webViewPrefab.WebView.MessageEmitted += _hdl_onWebViewMessageEmitted;
			_webViewPrefab.WebView.LoadProgressChanged += _hdl_onLoadProgressChanged;
			_webViewPrefab.WebView.LoadFailed += _hdl_onPageLoadFailed;
		}
	}

	private void unregisterWebViewEvents()
	{
		if (_webViewPrefab.WebView != null)
		{
			_webViewPrefab.WebView.MessageEmitted -= _hdl_onWebViewMessageEmitted;
			_webViewPrefab.WebView.LoadProgressChanged -= _hdl_onLoadProgressChanged;
			_webViewPrefab.WebView.LoadFailed -= _hdl_onPageLoadFailed;
		}
	}

	public void loadBlank()
	{
		m_url.Value = "about:blank";
	}

	public void setUrl(string url)
	{
		m_url.Value = url;
	}

	private void onWebViewInitialized(object sender, EventArgs args)
	{
		_webViewPrefab.Initialized -= _hdl_onWebViewInitialized;
		registerWebViewEvents();
	}

	private void onLoadProgressChanged(object sender, ProgressChangedEventArgs args)
	{
		if (m_loadingView == null)
		{
			return;
		}
		switch (Convert.ToInt32(args.Type))
		{
		case 0:
			if (isShowLoading)
			{
				m_loadingView.DoShow();
			}
			break;
		case 1:
			m_loadingView.DoHide();
			break;
		}
	}

	private void onPageLoadFailed(object sender, LoadFailedEventArgs args)
	{
	}

	private void onWebViewMessageEmitted(object sender, EventArgs<string> args)
	{
		if (!WebViewManager.IsCloudGameInputMessage(args.Value) && _messageHandler != null)
		{
			_messageHandler(args.Value);
		}
	}

	public void setMessageHandler(Action<string> handler)
	{
		_messageHandler = handler;
	}
}
