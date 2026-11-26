using System;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;

namespace Azur.Gameplay.GamePermission;

public abstract class BasePermissionSlot
{
	private Action<EPermissionType, bool> m_GrantedCallback;

	private Action<EPermissionType, bool> m_OnceCallback;

	private const int IOS_POLL_MAX_RETRY = 3;

	private const float IOS_POLL_INTERVAL_SECONDS = 2f;

	public abstract EPermissionType PermissionType { get; }

	public bool IsInitialized { get; private set; }

	public void Initialize()
	{
		if (!IsInitialized)
		{
			OnInitialize();
			IsInitialized = true;
		}
	}

	protected virtual void OnInitialize()
	{
	}

	public virtual void Dispose()
	{
		m_GrantedCallback = null;
		m_OnceCallback = null;
		IsInitialized = false;
	}

	public void RequestPermission(Action<EPermissionType, bool> onceCallback = null)
	{
		m_OnceCallback = onceCallback;
		try
		{
			NotifyResult(granted: true);
		}
		catch (Exception arg)
		{
			MJLog.LogError("BaseSlot[{0}]: RequestPermission exception: {1}", PermissionType, arg);
			NotifyResult(granted: false);
		}
	}

	public bool HasPermission()
	{
		return true;
	}

	public void RegisterGrantedCallback(Action<EPermissionType, bool> callback)
	{
		if (callback != null)
		{
			m_GrantedCallback = (Action<EPermissionType, bool>)Delegate.Remove(m_GrantedCallback, callback);
			m_GrantedCallback = (Action<EPermissionType, bool>)Delegate.Combine(m_GrantedCallback, callback);
		}
	}

	public void UnregisterGrantedCallback(Action<EPermissionType, bool> callback)
	{
		if (callback != null)
		{
			m_GrantedCallback = (Action<EPermissionType, bool>)Delegate.Remove(m_GrantedCallback, callback);
		}
	}

	protected void NotifyResult(bool granted)
	{
		Action<EPermissionType, bool> onceCallback = m_OnceCallback;
		m_OnceCallback = null;
		try
		{
			onceCallback?.Invoke(PermissionType, granted);
			m_GrantedCallback?.Invoke(PermissionType, granted);
		}
		catch (Exception arg)
		{
			MJLog.LogError("BaseSlot[{0}]: callback exception: {1}", PermissionType, arg);
		}
	}

	protected void StartIOSPollingCheck()
	{
		PollIOSPermissionAsync().Forget();
	}

	private async UniTaskVoid PollIOSPermissionAsync()
	{
		for (int i = 0; i < 3; i++)
		{
			try
			{
				await UniTask.Delay(TimeSpan.FromSeconds(2.0), ignoreTimeScale: true);
			}
			catch (Exception arg)
			{
				MJLog.LogError("BaseSlot[{0}]: iOS poll delay exception: {1}", PermissionType, arg);
				NotifyResult(granted: false);
				return;
			}
			if (HasIOSPermission())
			{
				NotifyResult(granted: true);
				return;
			}
		}
		NotifyResult(granted: false);
	}

	protected abstract void RegisterAndroid();

	protected abstract void RegisterIOS();

	protected abstract void RegisterHarmony();

	protected virtual bool HasAndroidPermission()
	{
		return false;
	}

	protected virtual bool HasIOSPermission()
	{
		return false;
	}

	protected virtual bool HasHarmonyPermission()
	{
		return false;
	}
}
