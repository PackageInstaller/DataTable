using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Utility;
using UnityEngine.Networking;

namespace BlackJack.ProjectU.Common;

public class HttpManager : MonoSingleton<HttpManager>
{
	private List<HttpRequest> _0024MXA = new List<HttpRequest>();

	public HttpRequest _0024qob(string _1, int _1 = 5, bool _1 = false)
	{
		if (string.IsNullOrEmpty(_1))
		{
			Debug.LogError("Url can't be null!!");
			return null;
		}
		HttpRequest httpRequest = new HttpRequest();
		httpRequest._0024Rob(HttpRequest.RequestType.TEXT_GET, _1 ? CommonUtility.Url(_1) : _1, _1);
		_0024MXA.Add(httpRequest);
		return httpRequest;
	}

	public void _0024Qob(HttpRequest _1)
	{
		_0024MXA.Remove(_1);
	}

	public void _0024rob(HttpRequest _1, Action<UnityWebRequest> _1, Action<UnityWebRequest> _1 = null)
	{
		if (_1 != null)
		{
			Debug.Log("[HttpManager]SendRequest:" + _1.mWebRequest.url);
			StartCoroutine(_1._0024sob(_1, _1));
		}
	}
}
