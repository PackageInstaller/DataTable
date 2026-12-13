using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using ZenFulcrum.EmbeddedBrowser;

public class PDWebViewManager : MonoBehaviour
{
	public RawImage MaskGraphic;

	public static PDWebViewManager Manager;

	private PDWebCallBackHandler m_callbackHandler;

	private string m_CurrentUrl = "";

	public string m_PageType = "";

	private Vector2 m_CurrentSize = new Vector2(1f, 1f);

	private Browser m_WebBrowser;

	private GameObject m_WebviewCloseBtn;

	private GameObject m_WebviewCloseBg;

	private GameObject m_WebviewCloseBtn2;

	private Browser WebBrowser
	{
		get
		{
			if ((UnityEngine.Object)(object)m_WebBrowser == null)
			{
				GameObject gameObject = transform.Find("BrowserGUI").gameObject;
				if ((bool)gameObject && (bool)(UnityEngine.Object)(object)gameObject.GetComponent<Browser>())
				{
					m_WebBrowser = gameObject.GetComponent<Browser>();
				}
			}
			return m_WebBrowser;
		}
	}

	private GameObject WebviewCloseBtn
	{
		get
		{
			if (m_WebviewCloseBtn == null)
			{
				m_WebviewCloseBtn = transform.Find("BrowserGUI").Find("WebviewCloseBtn").gameObject;
				if ((bool)m_WebviewCloseBtn && (bool)m_WebviewCloseBtn.GetComponent<Button>())
				{
					m_WebviewCloseBtn.GetComponent<Button>().onClick.AddListener(() =>
					{
						if (m_PageType == "login")
						{
							m_PageType = "";
							PDSDK_PC.Login();
						}
						else if (Manager != null)
						{
							Manager.CloseWebBrowser();
						}
					});
				}
			}
			return m_WebviewCloseBtn;
		}
	}

	private GameObject WebviewCloseBg
	{
		get
		{
			if (m_WebviewCloseBg == null)
			{
				m_WebviewCloseBg = transform.Find("BrowserGUI").Find("WebviewCloseBg").gameObject;
			}
			return m_WebviewCloseBg;
		}
	}

	private GameObject WebviewCloseBtn2
	{
		get
		{
			if (m_WebviewCloseBtn2 == null)
			{
				m_WebviewCloseBtn2 = transform.Find("BrowserGUI").Find("WebviewCloseBtn2").gameObject;
				if ((bool)m_WebviewCloseBtn2 && (bool)m_WebviewCloseBtn2.GetComponent<Button>())
				{
					m_WebviewCloseBtn2.GetComponent<Button>().onClick.AddListener(() =>
					{
						if (m_PageType == "login")
						{
							m_PageType = "";
							PDSDK_PC.Login();
						}
						else if (m_PageType == "webview")
						{
							if (Manager != null)
							{
								Manager.CloseWebBrowser();
							}
							PDSDK_PC.onCallWebviewCancel();
						}
						else if (Manager != null)
						{
							Manager.CloseWebBrowser();
						}
					});
				}
			}
			return m_WebviewCloseBtn2;
		}
	}

	public void ShowWebviewCloseBtn(bool _1, string _1 = "")
	{
		WebviewCloseBtn.SetActive(_1);
		if (_1 != "")
		{
			m_PageType = _1;
		}
	}

	public void ShowWebviewCloseBg(bool _1)
	{
		WebviewCloseBg.SetActive(_1);
	}

	public void ShowWebviewCloseBtn2(bool _1, string _1 = "")
	{
		WebviewCloseBtn2.SetActive(_1);
		if (_1 != "")
		{
			m_PageType = _1;
		}
	}

	private void Awake()
	{
		if (null == Manager)
		{
			BrowserNative.ProfilePath = Application.dataPath + "/BrowserProfile/";
			Manager = this;
			m_callbackHandler = new PDWebCallBackHandler();
		}
	}

	private void Start()
	{
		WebBrowser.onNavStateChange += () =>
		{
			if (!WebBrowser.Url.Equals(m_CurrentUrl))
			{
				RegisterJSFuncAll();
				m_CurrentUrl = WebBrowser.Url;
			}
		};
	}

	private void Update()
	{
		if (m_CurrentSize.x == 0f && m_CurrentSize.y == 0f)
		{
			Vector2 vector = new Vector2(Screen.width, Screen.height);
			if (!WebBrowser.Size.Equals(vector))
			{
				((Component)(object)WebBrowser).gameObject.GetComponent<RectTransform>().sizeDelta = vector;
				WebBrowser.Resize(Screen.width, Screen.height);
			}
		}
	}

	private void RegisterJSFuncAll()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected Obj, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected Obj, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected Obj, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected Obj, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected Obj, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected Obj, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected Obj, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected Obj, but got Unknown
		WebBrowser.RegisterFunction("onLoginSuccess", (JSCallback)((JSONNode val) =>
		{
			CloseWebBrowser();
			m_callbackHandler.onLoginSuccess(val);
		}));
		WebBrowser.RegisterFunction("onLoginFailed", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.onLoginFailed(val);
			CloseWebBrowser();
		}));
		WebBrowser.RegisterFunction("onLoginCancel", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.onLoginCancel(val);
			CloseWebBrowser();
		}));
		WebBrowser.RegisterFunction("gotoUrl", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.gotoUrl(val);
		}));
		WebBrowser.RegisterFunction("onClose", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.onClose(val);
			CloseWebBrowser();
		}));
		WebBrowser.RegisterFunction("onPcPaySuccess", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.onPcPaySuccess(val);
			CloseWebBrowser();
		}));
		WebBrowser.RegisterFunction("onPcPayFailed", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.onPcPayFailed(val);
			CloseWebBrowser();
		}));
		WebBrowser.RegisterFunction("onPcPayCancel", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.onPcPayCancel(val);
			CloseWebBrowser();
		}));
		WebBrowser.RegisterFunction("onQRClose", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.onClose(val);
			CloseWebBrowser();
		}));
		WebBrowser.RegisterFunction("pdActv_commit", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.onActvCommit(val);
			CloseWebBrowser();
		}));
		WebBrowser.RegisterFunction("pdActv_cancel", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.onActvCancel(val);
			CloseWebBrowser();
		}));
		WebBrowser.RegisterFunction("onCancel", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.onActvCancel(val);
			CloseWebBrowser();
		}));
		WebBrowser.RegisterFunction("showCloseBtn", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.showCloseBtn(val);
		}));
		WebBrowser.RegisterFunction("hideCloseBtn", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.hideCloseBtn(val);
		}));
		WebBrowser.RegisterFunction("onQuit", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.onQuit(val);
			CloseWebBrowser();
		}));
		WebBrowser.RegisterFunction("onOpenUserCenter", (JSCallback)((JSONNode val) =>
		{
			m_callbackHandler.onOpenUserCenter(val);
		}));
		WebBrowser.RegisterFunction("onRnaSuccess", (JSCallback)((JSONNode val) =>
		{
			CloseWebBrowser();
			m_callbackHandler.onRnaSuccess(val);
		}));
		WebBrowser.RegisterFunction("onRnaCancel", (JSCallback)((JSONNode val) =>
		{
			CloseWebBrowser();
			m_callbackHandler.onRnaCancel(val);
		}));
	}

	public void OpenWebBrowser(string _1, bool _1, float _1 = 0f, float _1 = 0f)
	{
		m_CurrentUrl = "";
		if ((bool)MaskGraphic)
		{
			MaskGraphic.color = new Color32(0, 0, 0, 128);
			MaskGraphic.raycastTarget = true;
			MaskGraphic.gameObject.SetActive(value: true);
		}
		ShowWebviewCloseBtn(false);
		ShowWebviewCloseBg(_1: false);
		ShowWebviewCloseBtn2(false);
		m_CurrentSize = new Vector2(_1, _1);
		if (_1 == 0f && _1 == 0f)
		{
			_1 = Screen.width;
			_1 = Screen.height;
		}
		Vector2 vector = new Vector2(_1, _1);
		if (!WebBrowser.Size.Equals(vector))
		{
			((Component)(object)WebBrowser).gameObject.GetComponent<RawImage>().color = new Color32(0, 0, 0, 0);
			((Component)(object)WebBrowser).gameObject.GetComponent<RectTransform>().sizeDelta = vector;
			WebBrowser.Resize((int)_1, (int)_1);
			WebBrowser.WhenLoaded((Action)(() =>
			{
				StartCoroutine(DelayShow(_1));
			}));
		}
		else if (_1)
		{
			WebviewCloseBtn2.SetActive(value: true);
		}
		((Component)(object)WebBrowser).gameObject.SetActive(value: true);
		WebBrowser.LoadURL(_1, true);
		PDSDK.Instance.onWebViewOpen();
	}

	public void CloseWebBrowser()
	{
		if ((bool)MaskGraphic)
		{
			MaskGraphic.color = new Color32(0, 0, 0, 0);
			MaskGraphic.raycastTarget = false;
			MaskGraphic.gameObject.SetActive(value: false);
		}
		m_PageType = "";
		ShowWebviewCloseBtn(false);
		ShowWebviewCloseBg(_1: false);
		WebviewCloseBtn2.SetActive(value: false);
		((Component)(object)WebBrowser).gameObject.SetActive(value: false);
		m_CurrentUrl = "";
		PDSDK.Instance.onWebViewClose();
	}

	public void ClearCookie()
	{
		if ((UnityEngine.Object)(object)WebBrowser != null && WebBrowser.CookieManager != null)
		{
			WebBrowser.CookieManager.ClearAll();
		}
	}

	public void ShowDevTools()
	{
		if ((UnityEngine.Object)(object)WebBrowser != null)
		{
			WebBrowser.ShowDevTools(true);
		}
	}

	private IEnumerator DelayShow(bool _1)
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForSeconds(0.1f);
		((Component)(object)WebBrowser).gameObject.GetComponent<RawImage>().color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		if (_1)
		{
			WebviewCloseBtn2.SetActive(value: true);
		}
	}
}
