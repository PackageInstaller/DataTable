using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Utility;
using UnityEngine.Networking;

namespace BlackJack.ProjectU.Common;

public class HttpManager : MonoSingleton<HttpManager>
{
	private List<HttpRequest> _0024iyA = new List<HttpRequest>();

	public HttpRequest _0024wOb(string p1, int p2 = 5, bool p3 = false)
	{
		if (string.IsNullOrEmpty(p1))
		{
			Debug.LogError("Url can't be null!!");
			return null;
		}
		HttpRequest httpRequest = new HttpRequest();
		httpRequest._0024XOb(HttpRequest.RequestType.TEXT_GET, p3 ? CommonUtility.Url(p1) : p1, p2);
		_0024iyA.Add(httpRequest);
		return httpRequest;
	}

	public void _0024WOb(HttpRequest p1)
	{
		_0024iyA.Remove(p1);
	}

	public void _0024xOb(HttpRequest p1, Action<UnityWebRequest> p2, Action<UnityWebRequest> p3 = null)
	{
		if (p1 != null)
		{
			Debug.Log("[HttpManager]SendRequest:" + p1.mWebRequest.url);
			StartCoroutine(p1._0024yOb(p2, p3));
		}
	}
}
