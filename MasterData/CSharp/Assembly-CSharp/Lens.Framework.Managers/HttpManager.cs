using System;
using System.Collections;
using System.Text;
using BestHTTP;
using BestHTTP.Caching;
using Lens.Framework.Core;
using LitJson;
using UnityEngine;

namespace Lens.Framework.Managers;

public class HttpManager : Singleton<HttpManager>
{
	static HttpManager()
	{
		HTTPManager.IsTextureColorLinear = true;
	}

	public static void ClearCache()
	{
		HTTPCacheService.BeginClear();
	}

	public static void SetTimeout(float timeout)
	{
		HTTPManager.RequestTimeout = (HTTPManager.ConnectTimeout = TimeSpan.FromSeconds(timeout));
	}

	public static HTTPRequest Get(string url, object tag = null, Action<HTTPResponse> onSuccess = null, Action<string> onFailure = null)
	{
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(url), HTTPMethods.Get);
		hTTPRequest.Tag = tag;
		hTTPRequest.Callback = CreateRequestFinishedCallback(onSuccess, onFailure);
		hTTPRequest.Send();
		return hTTPRequest;
	}

	public static HTTPRequest GetData(string url, Action<object> onSuccess = null, Action<string> onFailure = null)
	{
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(url), HTTPMethods.Get);
		hTTPRequest.Callback = CreateRequestFinishedCallback((HTTPResponse resp) =>
		{
			onSuccess?.Invoke(resp.Data);
		}, onFailure);
		hTTPRequest.Send();
		return hTTPRequest;
	}

	public static HTTPRequest GetText(string url, Action<string> onSuccess = null, Action<string> onFailure = null)
	{
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(url), HTTPMethods.Get);
		hTTPRequest.Callback = CreateRequestFinishedCallback((HTTPResponse resp) =>
		{
			onSuccess?.Invoke(resp.DataAsText);
		}, onFailure);
		hTTPRequest.Send();
		return hTTPRequest;
	}

	public static HTTPRequest GetJson(string url, Action<JsonData> onSuccess = null, Action<string> onFailure = null)
	{
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(url), HTTPMethods.Get);
		hTTPRequest.Callback = CreateRequestFinishedCallback((HTTPResponse resp) =>
		{
			string dataAsText = resp.DataAsText;
			JsonData obj = null;
			if (!string.IsNullOrEmpty(dataAsText))
			{
				obj = JsonMapper.ToObject(dataAsText);
			}
			onSuccess?.Invoke(obj);
		}, onFailure);
		hTTPRequest.Send();
		return hTTPRequest;
	}

	public static HTTPRequest GetTexture(string url, Action<Texture2D> onSuccess = null, Action<string> onFailure = null)
	{
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(url), HTTPMethods.Get);
		hTTPRequest.Callback = CreateRequestFinishedCallback((HTTPResponse resp) =>
		{
			onSuccess?.Invoke(resp.DataAsTexture2D);
		}, onFailure);
		hTTPRequest.Send();
		return hTTPRequest;
	}

	public static HTTPRequest Post(string url, IDictionary param = null, byte[] rawData = null, object tag = null, Action<HTTPResponse> onSuccess = null, Action<string> onFailure = null)
	{
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(url), HTTPMethods.Post);
		if (param != null)
		{
			foreach (string key in param.Keys)
			{
				hTTPRequest.AddField(key, param.get_Item((object)key).ToString());
			}
		}
		hTTPRequest.RawData = rawData;
		hTTPRequest.Tag = tag;
		hTTPRequest.Callback = CreateRequestFinishedCallback(onSuccess, onFailure);
		hTTPRequest.Send();
		return hTTPRequest;
	}

	public static HTTPRequest PostForData(string url, IDictionary param = null, Action<object> onSuccess = null, Action<string> onFailure = null)
	{
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(url), HTTPMethods.Post);
		if (param != null)
		{
			foreach (string key in param.Keys)
			{
				hTTPRequest.AddField(key, param.get_Item((object)key).ToString());
			}
		}
		hTTPRequest.Callback = CreateRequestFinishedCallback((HTTPResponse resp) =>
		{
			onSuccess?.Invoke(resp.Data);
		}, onFailure);
		hTTPRequest.Send();
		return hTTPRequest;
	}

	public static HTTPRequest PostForText(string url, IDictionary param = null, Action<string> onSuccess = null, Action<string> onFailure = null)
	{
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(url), HTTPMethods.Post);
		if (param != null)
		{
			foreach (string key in param.Keys)
			{
				hTTPRequest.AddField(key, param.get_Item((object)key).ToString());
			}
		}
		hTTPRequest.Callback = CreateRequestFinishedCallback((HTTPResponse resp) =>
		{
			onSuccess?.Invoke(resp.DataAsText);
		}, onFailure);
		hTTPRequest.Send();
		return hTTPRequest;
	}

	public static HTTPRequest PostJsonForText(string url, string json, Action<string> onSuccess, Action<string> onFailure)
	{
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(url), HTTPMethods.Post);
		hTTPRequest.SetHeader("Content-Type", "application/json;charset=utf-8");
		hTTPRequest.RawData = Encoding.UTF8.GetBytes(json);
		hTTPRequest.Timeout = TimeSpan.FromSeconds(5.0);
		hTTPRequest.Callback = CreateRequestFinishedCallback((HTTPResponse resp) =>
		{
			onSuccess?.Invoke(resp.DataAsText);
		}, onFailure);
		hTTPRequest.Send();
		return hTTPRequest;
	}

	private static OnRequestFinishedDelegate CreateRequestFinishedCallback(Action<HTTPResponse> onSuccess = null, Action<string> onFailure = null)
	{
		return Callback;
		void Callback(HTTPRequest req, HTTPResponse resp)
		{
			switch (req.State)
			{
			case HTTPRequestStates.Finished:
				if (resp.IsSuccess)
				{
					onSuccess?.Invoke(resp);
				}
				else
				{
					onFailure?.Invoke($"{resp.StatusCode}-{resp.Message}");
				}
				break;
			case HTTPRequestStates.Error:
				onFailure?.Invoke("Request Finished with Error! " + ((req.Exception != null) ? req.Exception.Message : "No Exception"));
				break;
			case HTTPRequestStates.Aborted:
				onFailure?.Invoke("Request Aborted!");
				break;
			case HTTPRequestStates.ConnectionTimedOut:
				onFailure?.Invoke("Connection Timed Out!");
				break;
			case HTTPRequestStates.TimedOut:
				onFailure?.Invoke("Processing the request Timed Out!");
				break;
			}
		}
	}

	public static long ConvertDataTime()
	{
		return (long)(DateTime.Now.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
	}
}
