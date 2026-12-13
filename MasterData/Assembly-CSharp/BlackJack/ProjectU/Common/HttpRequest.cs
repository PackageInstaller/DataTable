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

	private int _0024wVA;

	public void _0024oob(RequestType _1, string _1, int _1, List<IMultipartFormSection> _1 = null)
	{
		switch (_1)
		{
		case RequestType.TEXT_GET:
			mWebRequest = UnityWebRequest.Get(_1);
			break;
		case RequestType.TEXTURE_GET:
			mWebRequest = UnityWebRequestTexture.GetTexture(_1);
			break;
		case RequestType.POST:
			mWebRequest = UnityWebRequest.Post(_1, _1);
			break;
		}
		_0024wVA = _1;
	}

	public IEnumerator _0024Oob(Action<UnityWebRequest> _1, Action<UnityWebRequest> _1 = null)
	{
		if (mWebRequest == null)
		{
			Debug.Log("WebRequest initialise error, should CreateRequest first!");
			yield break;
		}
		mWebRequest.timeout = _0024wVA;
		yield return mWebRequest.SendWebRequest();
		if (mWebRequest.isNetworkError || mWebRequest.isHttpError || !string.IsNullOrEmpty(mWebRequest.error))
		{
			Debug.LogErrorFormat("[Http]: {0} Error {1}", mWebRequest.url, mWebRequest.error);
			_1?.Invoke(mWebRequest);
		}
		else
		{
			_1?.Invoke(mWebRequest);
		}
		mWebRequest.Dispose();
		mWebRequest = null;
		MonoSingleton<HttpManager>.Instance._0024nob(this);
	}
}
