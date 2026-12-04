using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using Com.CSnapHotfix.Http;
using UnityEngine;
using UnityEngine.Networking;

namespace Net;

public class HttpClient
{
	private int guid;

	private Dictionary<int, CancellationTokenSource> _processDict = new Dictionary<int, CancellationTokenSource>();

	private static System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient();

	public int Get(string url, int timeout, Action<bool, string> callback)
	{
		int num = guid++;
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		_processDict.Add(num, cancellationTokenSource);
		RequestHttp(num, url, timeout, cancellationTokenSource.Token, callback);
		return num;
	}

	public int Get(string url, int timeout, Action<UnityWebRequest> callback)
	{
		int result = guid++;
		HttpManager.Instance().Get(url, timeout, callback);
		return result;
	}

	private async void RequestHttp(int id, string url, int timeOut, CancellationToken cancellationToken, Action<bool, string> callback)
	{
		_ = 1;
		try
		{
			using CancellationTokenSource timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(timeOut));
			using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);
			HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(url, linkedCts.Token);
			httpResponseMessage.EnsureSuccessStatusCode();
			string arg = await httpResponseMessage.Content.ReadAsStringAsync();
			callback?.Invoke(arg1: true, arg);
		}
		catch (OperationCanceledException)
		{
			Debug.LogError("<color=#FFDB00>[Request Http Cancel] 超时或者取消  " + url + "</color>");
		}
		catch (HttpRequestException ex2)
		{
			Debug.LogError("<color=#FF5100>[Request Http Error] 网络问题 " + url + " : " + ex2.Message + "</color>");
			callback?.Invoke(arg1: false, string.Empty);
		}
		catch (Exception ex3)
		{
			Debug.Log("<color=#FF5100>[Request Http Error] 业务报错 " + url + " : " + ex3.Message + "</color>");
		}
		finally
		{
			_processDict.Remove(id);
		}
	}

	private IEnumerator Request(int id, string url, int timeOut, Action<UnityWebRequest> callback)
	{
		float startTime = Time.time;
		bool isTimeout = false;
		using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
		{
			webRequest.timeout = timeOut;
			UnityWebRequestAsyncOperation operation = webRequest.SendWebRequest();
			while (!operation.isDone)
			{
				if (Time.time - startTime > (float)webRequest.timeout)
				{
					isTimeout = true;
					break;
				}
				yield return null;
			}
			if (isTimeout)
			{
				webRequest.Abort();
				Debug.LogError("Request Http timed out: " + webRequest.url);
			}
			if (webRequest.result != UnityWebRequest.Result.Success)
			{
				Debug.LogError("Error: " + webRequest.error);
			}
			callback?.Invoke(webRequest);
			webRequest.Dispose();
		}
		_processDict.Remove(id);
	}

	public void StopProcess(int id)
	{
		if (_processDict.TryGetValue(id, out var value))
		{
			value.Cancel();
			_processDict.Remove(id);
		}
	}

	public void Dispose()
	{
		foreach (CancellationTokenSource value in _processDict.Values)
		{
			value.Cancel();
		}
		_processDict.Clear();
		httpClient.Dispose();
	}
}
