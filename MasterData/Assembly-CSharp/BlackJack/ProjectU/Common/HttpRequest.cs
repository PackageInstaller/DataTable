using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Networking;

namespace BlackJack.ProjectU.Common;

public class HttpRequest
{
	public enum RequestType
	{
		TEXT_GET,
		TEXTURE_GET,
		POST
	}

	public UnityWebRequest mWebRequest;

	private int _0024IyA;

	public void _0024XOb(RequestType p1, string p2, int p3, List<IMultipartFormSection> p4 = null)
	{
		switch (p1)
		{
		case RequestType.TEXT_GET:
			mWebRequest = UnityWebRequest.Get(p2);
			break;
		case RequestType.TEXTURE_GET:
			mWebRequest = UnityWebRequestTexture.GetTexture(p2);
			break;
		case RequestType.POST:
			mWebRequest = UnityWebRequest.Post(p2, p4);
			break;
		}
		_0024IyA = p3;
	}

	public IEnumerator _0024yOb(Action<UnityWebRequest> p1, Action<UnityWebRequest> p2 = null)
	{
		if (mWebRequest == null)
		{
			Debug.Log("WebRequest initialise error, should CreateRequest first!");
			yield break;
		}
		mWebRequest.timeout = _0024IyA;
		yield return mWebRequest.SendWebRequest();
		if (mWebRequest.isNetworkError || mWebRequest.isHttpError || !string.IsNullOrEmpty(mWebRequest.error))
		{
			Debug.LogErrorFormat("[Http]: {0} Error {1}", mWebRequest.url, mWebRequest.error);
			p2?.Invoke(mWebRequest);
		}
		else
		{
			p1?.Invoke(mWebRequest);
		}
		mWebRequest.Dispose();
		mWebRequest = null;
		MonoSingleton<HttpManager>.Instance._0024WOb(this);
	}
}
