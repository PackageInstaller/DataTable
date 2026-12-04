using System;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class OverseaShareSDKManager : MonoSingleton<OverseaShareSDKManager>
{
	private MTOverseaShareListener _listener;

	private event Action<string> OnOverseaShareDoneEvent;

	protected override void Init()
	{
		GameObject gameObject = new GameObject("MTOverseaShareListener");
		_listener = gameObject.AddComponent<MTOverseaShareListener>();
		MTOverseaShareListener listener = _listener;
		listener.onOverseaShareDone = (Action<string>)Delegate.Combine(listener.onOverseaShareDone, new Action<string>(OnOverseaShareDone));
		_listener.transform.SetParent(transform);
	}

	public void ShareImgToFB(string imgJpegFilePath)
	{
		MTOverseaShareAgent.ShareImgToFB(imgJpegFilePath);
	}

	public void ShareImgToIG(string imgJpegFilePath)
	{
		MTOverseaShareAgent.ShareImgToIG(imgJpegFilePath);
	}

	public void ShareImgToLine(string imgJpegFilePath)
	{
		MTOverseaShareAgent.ShareImgToLine(imgJpegFilePath);
	}

	public void AddListener(Action<string> callback)
	{
		OnOverseaShareDoneEvent += callback;
	}

	public void RemoveListener(Action<string> callback)
	{
		OnOverseaShareDoneEvent -= callback;
	}

	private void OnOverseaShareDone(string obj)
	{
		OnOverseaShareDoneEvent?.Invoke(obj);
	}

	protected override void Dispose()
	{
	}
}
