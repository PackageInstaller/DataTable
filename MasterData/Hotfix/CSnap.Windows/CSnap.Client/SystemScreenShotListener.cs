using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class SystemScreenShotListener : MonoSingleton<SystemScreenShotListener>
{
	private const string PanelId = "SystemScreenShotPanelController";

	private ISystemScreenShotListenerProxy _proxy;

	private const float PanelLifeTime = 5f;

	private float _panelCloseTime;

	private void Initialize()
	{
		_proxy = new SystemScreenShotListenerProxyAndroid();
		if (_proxy != null)
		{
			_proxy.Init();
			_proxy.SetListenCallback(OnNewScreenShotDetected);
			_proxy.StartListen();
		}
	}

	protected override void Dispose()
	{
		if (_proxy != null)
		{
			_proxy.StopListen();
			_proxy.Dispose();
			_proxy = null;
		}
	}

	public void OnEnterLobby()
	{
		Initialize();
	}

	public void OnExitLobby()
	{
		Dispose();
	}

	private void OnNewScreenShotDetected(string url)
	{
		if (!MonoSingleton<GuideManager>.Instance.Guiding && !string.IsNullOrEmpty(url))
		{
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SystemScreenShotPanelController") && CheckEnableOpenSystemScreenShotPanel())
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("SystemScreenShotPanelController");
				_panelCloseTime = Time.time + 5f;
			}
			Signals.Get<OnSystemScreenShot>().Dispatch(url);
		}
	}

	public void Debug(string url)
	{
		OnNewScreenShotDetected(url);
	}

	private void Update()
	{
		_proxy?.MonoUpdate();
		DealCloseWindow();
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (_proxy != null)
		{
			_proxy.OnApplicationPause(pauseStatus);
		}
	}

	private void DealCloseWindow()
	{
		if (_panelCloseTime > 0f && _panelCloseTime < Time.time)
		{
			_panelCloseTime = 0f;
			MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("SystemScreenShotPanelController");
		}
	}

	public void KeepDisplay()
	{
		_panelCloseTime = Time.time + 5f;
	}

	private bool CheckEnableOpenSystemScreenShotPanel()
	{
		return true;
	}
}
