using UnityEngine;

namespace ZenFulcrum.EmbeddedBrowser;

public class PDWebCallBackHandler
{
	public void onLoginSuccess(JSONNode p1)
	{
		Debug.Log("webview onLoginSuccess ");
		if (p1.Count > 0)
		{
			PDSDK_PC.onLoginSuccess(p1.AsJSON);
		}
	}

	public void onLoginFailed(JSONNode p1)
	{
		Debug.Log("webview onLoginFailed ");
		if (p1.Count > 0)
		{
			PDSDK_PC.onLoginFailed(p1.AsJSON);
		}
	}

	public void onLoginCancel(JSONNode p1)
	{
		Debug.Log("webview onLoginCancel ");
		if (p1.Count > 0)
		{
			PDSDK_PC.onLoginCancel(p1.AsJSON);
		}
	}

	public void gotoUrl(JSONNode p1)
	{
		Debug.Log("webview gotoUrl " + p1.get_Item(0));
		if (p1.Count > 0)
		{
			Application.OpenURL(p1.get_Item(0));
		}
	}

	public void onClose(JSONNode p1)
	{
		Debug.Log("webview onClose ");
	}

	public void onActvCommit(JSONNode p1)
	{
		Debug.Log("webview onCommit ");
		if (p1.Count > 0)
		{
			PDSDK_PC.onCallWebviewSuccess(p1.AsJSON);
		}
		else
		{
			PDSDK_PC.onCallWebviewSuccess("");
		}
	}

	public void onActvCancel(JSONNode p1)
	{
		Debug.Log("webview onCancel ");
		PDSDK_PC.onCallWebviewCancel();
	}

	public void onPcPaySuccess(JSONNode p1)
	{
		Debug.Log("webview onPcPaySuccess ");
		PDSDK_PC.onPcPaySuccess(p1.AsJSON);
	}

	public void onPcPayFailed(JSONNode p1)
	{
		Debug.Log("webview onPcPayFailed ");
		PDSDK_PC.onPcPayFailed(p1.AsJSON);
	}

	public void onPcPayCancel(JSONNode p1)
	{
		Debug.Log("webview onPcPayCancel ");
		PDSDK_PC.onPcPayCancel(p1.AsJSON);
	}

	public void showCloseBtn(JSONNode p1)
	{
		Debug.Log("webview showCloseBtn " + p1.get_Item(0));
		if (p1.Count > 0 && p1.get_Item(0) == "login")
		{
			PDWebViewManager.Manager.ShowWebviewCloseBtn2(p1: true, p1.get_Item(0));
		}
		else
		{
			PDWebViewManager.Manager.ShowWebviewCloseBtn2(p1: true);
		}
	}

	public void hideCloseBtn(JSONNode p1)
	{
		Debug.Log("webview hideCloseBtn ");
		PDWebViewManager.Manager.ShowWebviewCloseBtn2(p1: false);
	}

	public void onQuit(JSONNode p1)
	{
		Debug.Log("webview onQuit ");
		Application.Quit();
	}

	public void onOpenUserCenter(JSONNode p1)
	{
		Debug.Log("webview onOpenUserCenter ");
		PDSDK_PC.UserCenter();
	}

	public void onRnaSuccess(JSONNode p1)
	{
		Debug.Log("webview onRnaSuccess ");
		PDSDK_PC.onRnaSuccess(p1.AsJSON);
	}

	public void onRnaCancel(JSONNode p1)
	{
		Debug.Log("webview onRnaCancel ");
		PDSDK_PC.onRnaCancel(p1.AsJSON);
	}
}
