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
			if (m_WebBrowser == null)
			{
				GameObject gameObject = transform.Find("BrowserGUI").gameObject;
				if ((bool)gameObject && (bool)gameObject.GetComponent<Browser>())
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

	public void ShowWebviewCloseBtn(bool p1, string p2 = "")
	{
		WebviewCloseBtn.SetActive(p1);
		if (p2 != "")
		{
			m_PageType = p2;
		}
	}

	public void ShowWebviewCloseBg(bool p1)
	{
		WebviewCloseBg.SetActive(p1);
	}

	public void ShowWebviewCloseBtn2(bool p1, string p2 = "")
	{
		WebviewCloseBtn2.SetActive(p1);
		if (p2 != "")
		{
			m_PageType = p2;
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
				WebBrowser.gameObject.GetComponent<RectTransform>().sizeDelta = vector;
				WebBrowser.Resize(Screen.width, Screen.height);
			}
		}
	}

	private void RegisterJSFuncAll()
	{
		WebBrowser.RegisterFunction("onLoginSuccess", (JSONNode p1) =>
		{
			CloseWebBrowser();
			m_callbackHandler.onLoginSuccess(p1);
		});
		WebBrowser.RegisterFunction("onLoginFailed", (JSONNode p1) =>
		{
			m_callbackHandler.onLoginFailed(p1);
			CloseWebBrowser();
		});
		WebBrowser.RegisterFunction("onLoginCancel", (JSONNode p1) =>
		{
			m_callbackHandler.onLoginCancel(p1);
			CloseWebBrowser();
		});
		WebBrowser.RegisterFunction("gotoUrl", (JSONNode p1) =>
		{
			m_callbackHandler.gotoUrl(p1);
		});
		WebBrowser.RegisterFunction("onClose", (JSONNode p1) =>
		{
			m_callbackHandler.onClose(p1);
			CloseWebBrowser();
		});
		WebBrowser.RegisterFunction("onPcPaySuccess", (JSONNode p1) =>
		{
			m_callbackHandler.onPcPaySuccess(p1);
			CloseWebBrowser();
		});
		WebBrowser.RegisterFunction("onPcPayFailed", (JSONNode p1) =>
		{
			m_callbackHandler.onPcPayFailed(p1);
			CloseWebBrowser();
		});
		WebBrowser.RegisterFunction("onPcPayCancel", (JSONNode p1) =>
		{
			m_callbackHandler.onPcPayCancel(p1);
			CloseWebBrowser();
		});
		WebBrowser.RegisterFunction("onQRClose", (JSONNode p1) =>
		{
			m_callbackHandler.onClose(p1);
			CloseWebBrowser();
		});
		WebBrowser.RegisterFunction("pdActv_commit", (JSONNode p1) =>
		{
			m_callbackHandler.onActvCommit(p1);
			CloseWebBrowser();
		});
		WebBrowser.RegisterFunction("pdActv_cancel", (JSONNode p1) =>
		{
			m_callbackHandler.onActvCancel(p1);
			CloseWebBrowser();
		});
		WebBrowser.RegisterFunction("onCancel", (JSONNode p1) =>
		{
			m_callbackHandler.onActvCancel(p1);
			CloseWebBrowser();
		});
		WebBrowser.RegisterFunction("showCloseBtn", (JSONNode p1) =>
		{
			m_callbackHandler.showCloseBtn(p1);
		});
		WebBrowser.RegisterFunction("hideCloseBtn", (JSONNode p1) =>
		{
			m_callbackHandler.hideCloseBtn(p1);
		});
		WebBrowser.RegisterFunction("onQuit", (JSONNode p1) =>
		{
			m_callbackHandler.onQuit(p1);
			CloseWebBrowser();
		});
		WebBrowser.RegisterFunction("onOpenUserCenter", (JSONNode p1) =>
		{
			m_callbackHandler.onOpenUserCenter(p1);
		});
		WebBrowser.RegisterFunction("onRnaSuccess", (JSONNode p1) =>
		{
			CloseWebBrowser();
			m_callbackHandler.onRnaSuccess(p1);
		});
		WebBrowser.RegisterFunction("onRnaCancel", (JSONNode p1) =>
		{
			CloseWebBrowser();
			m_callbackHandler.onRnaCancel(p1);
		});
	}

	public void OpenWebBrowser(string p1, bool p2, float p3 = 0f, float p4 = 0f)
	{
		m_CurrentUrl = "";
		if ((bool)MaskGraphic)
		{
			MaskGraphic.color = new Color32(0, 0, 0, 128);
			MaskGraphic.raycastTarget = true;
			MaskGraphic.gameObject.SetActive(value: true);
		}
		ShowWebviewCloseBtn(p1: false);
		ShowWebviewCloseBg(p1: false);
		ShowWebviewCloseBtn2(p1: false);
		m_CurrentSize = new Vector2(p3, p4);
		if (p3 == 0f && p4 == 0f)
		{
			p3 = Screen.width;
			p4 = Screen.height;
		}
		Vector2 vector = new Vector2(p3, p4);
		if (!WebBrowser.Size.Equals(vector))
		{
			WebBrowser.gameObject.GetComponent<RawImage>().color = new Color32(0, 0, 0, 0);
			WebBrowser.gameObject.GetComponent<RectTransform>().sizeDelta = vector;
			WebBrowser.Resize((int)p3, (int)p4);
			WebBrowser.WhenLoaded(() =>
			{
				StartCoroutine(DelayShow(p2));
			});
		}
		else if (p2)
		{
			WebviewCloseBtn2.SetActive(value: true);
		}
		WebBrowser.gameObject.SetActive(value: true);
		WebBrowser.LoadURL(p1, force: true);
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
		ShowWebviewCloseBtn(p1: false);
		ShowWebviewCloseBg(p1: false);
		WebviewCloseBtn2.SetActive(value: false);
		WebBrowser.gameObject.SetActive(value: false);
		m_CurrentUrl = "";
		PDSDK.Instance.onWebViewClose();
	}

	public void ClearCookie()
	{
		if (WebBrowser != null && WebBrowser.CookieManager != null)
		{
			WebBrowser.CookieManager.ClearAll();
		}
	}

	public void ShowDevTools()
	{
		if (WebBrowser != null)
		{
			WebBrowser.ShowDevTools();
		}
	}

	private IEnumerator DelayShow(bool p1)
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForSeconds(0.1f);
		WebBrowser.gameObject.GetComponent<RawImage>().color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		if (p1)
		{
			WebviewCloseBtn2.SetActive(value: true);
		}
	}
}
