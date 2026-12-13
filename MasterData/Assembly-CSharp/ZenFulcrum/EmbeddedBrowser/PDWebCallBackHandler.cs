using UnityEngine;

namespace ZenFulcrum.EmbeddedBrowser;

public class PDWebCallBackHandler
{
	public void onLoginSuccess(JSONNode _1)
	{
		Debug.Log("webview onLoginSuccess ");
		if (_1.Count > 0)
		{
			PDSDK_PC.onLoginSuccess(_1.AsJSON);
		}
	}

	public void onLoginFailed(JSONNode _1)
	{
		Debug.Log("webview onLoginFailed ");
		if (_1.Count > 0)
		{
			PDSDK_PC.onLoginFailed(_1.AsJSON);
		}
	}

	public void onLoginCancel(JSONNode _1)
	{
		Debug.Log("webview onLoginCancel ");
		if (_1.Count > 0)
		{
			PDSDK_PC.onLoginCancel(_1.AsJSON);
		}
	}

	public void gotoUrl(JSONNode _1)
	{
		Debug.Log("webview gotoUrl " + JSONNode.op_Implicit(_1[0]));
		if (_1.Count > 0)
		{
			Application.OpenURL(JSONNode.op_Implicit(_1[0]));
		}
	}

	public void onClose(JSONNode _1)
	{
		Debug.Log("webview onClose ");
	}

	public void onActvCommit(JSONNode _1)
	{
		Debug.Log("webview onCommit ");
		if (_1.Count > 0)
		{
			PDSDK_PC.onCallWebviewSuccess(_1.AsJSON);
		}
		else
		{
			PDSDK_PC.onCallWebviewSuccess("");
		}
	}

	public void onActvCancel(JSONNode _1)
	{
		Debug.Log("webview onCancel ");
		PDSDK_PC.onCallWebviewCancel();
	}

	public void onPcPaySuccess(JSONNode _1)
	{
		Debug.Log("webview onPcPaySuccess ");
		PDSDK_PC.onPcPaySuccess(_1.AsJSON);
	}

	public void onPcPayFailed(JSONNode _1)
	{
		Debug.Log("webview onPcPayFailed ");
		PDSDK_PC.onPcPayFailed(_1.AsJSON);
	}

	public void onPcPayCancel(JSONNode _1)
	{
		Debug.Log("webview onPcPayCancel ");
		PDSDK_PC.onPcPayCancel(_1.AsJSON);
	}

	public void showCloseBtn(JSONNode _1)
	{
		Debug.Log("webview showCloseBtn " + JSONNode.op_Implicit(_1[0]));
		if (_1.Count > 0 && JSONNode.op_Implicit(_1[0]) == "login")
		{
			PDWebViewManager.Manager.ShowWebviewCloseBtn2(_1: true, JSONNode.op_Implicit(_1[0]));
		}
		else
		{
			PDWebViewManager.Manager.ShowWebviewCloseBtn2(true);
		}
	}

	public void hideCloseBtn(JSONNode _1)
	{
		Debug.Log("webview hideCloseBtn ");
		PDWebViewManager.Manager.ShowWebviewCloseBtn2(false);
	}

	public void onQuit(JSONNode _1)
	{
		Debug.Log("webview onQuit ");
		Application.Quit();
	}

	public void onOpenUserCenter(JSONNode _1)
	{
		Debug.Log("webview onOpenUserCenter ");
		PDSDK_PC.UserCenter();
	}

	public void onRnaSuccess(JSONNode _1)
	{
		Debug.Log("webview onRnaSuccess ");
		PDSDK_PC.onRnaSuccess(_1.AsJSON);
	}

	public void onRnaCancel(JSONNode _1)
	{
		Debug.Log("webview onRnaCancel ");
		PDSDK_PC.onRnaCancel(_1.AsJSON);
	}
}
