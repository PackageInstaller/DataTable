using System;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.Core.Asset;

public struct AssetOperation
{
	private AssetManager.AssetHandleWrapper m_HandleWrapper;

	private UnityEngine.Object _assetObject;

	private Action<AssetHandle> m_OnCompleted;

	public string addressKey { get; private set; }

	public ulong Version { get; private set; }

	public EAssetOperationModule operationModule { get; private set; }

	public bool IsDone
	{
		get
		{
			if (IsValid)
			{
				return m_HandleWrapper.IsDone;
			}
			return false;
		}
	}

	public bool IsValid
	{
		get
		{
			if (m_HandleWrapper != null && m_HandleWrapper.IsValid)
			{
				return Version == m_HandleWrapper.Version;
			}
			return false;
		}
	}

	public bool Success
	{
		get
		{
			if (IsValid)
			{
				return m_HandleWrapper.Success;
			}
			return false;
		}
	}

	public UniTask Task => (!IsValid) ? UniTask.FromResult(this) : m_HandleWrapper.Task;

	public bool ReloadOperation { get; private set; }

	public event Action<AssetHandle> Completed
	{
		add
		{
			if (ReloadOperation)
			{
				value?.Invoke(null);
			}
			else if (IsValid)
			{
				m_OnCompleted = (Action<AssetHandle>)Delegate.Combine(m_OnCompleted, value);
				m_HandleWrapper.Handle.Completed -= OnHandleCompleted;
				m_HandleWrapper.Handle.Completed += OnHandleCompleted;
			}
			else
			{
				MJLog.LogError("Handle 无效 {0}", addressKey, ELogModule.Asset);
			}
		}
		remove
		{
			if (!ReloadOperation && IsValid)
			{
				m_OnCompleted = (Action<AssetHandle>)Delegate.Remove(m_OnCompleted, value);
			}
		}
	}

	internal void InitOperation(ulong version, string address, AssetManager.AssetHandleWrapper wrapper, EAssetOperationModule operationModule)
	{
		Version = version;
		addressKey = address;
		if (m_HandleWrapper != null)
		{
			AssetManager.Instance.FreeAssetHandleWrapper(m_HandleWrapper);
			m_HandleWrapper = null;
		}
		m_HandleWrapper = wrapper;
		this.operationModule = operationModule;
	}

	internal void SetReloadOperation(bool value, UnityEngine.Object assetObject)
	{
	}

	internal AssetManager.AssetHandleWrapper GetAssetHandleWrapper()
	{
		if (!IsValid)
		{
			return null;
		}
		return m_HandleWrapper;
	}

	public T GetAsset<T>() where T : UnityEngine.Object
	{
		if (ReloadOperation)
		{
			return _assetObject as T;
		}
		if (!IsValid)
		{
			return null;
		}
		return m_HandleWrapper.Handle.GetAssetObject<T>();
	}

	private void OnHandleCompleted(AssetHandle handle)
	{
		if (IsValid)
		{
			m_OnCompleted?.Invoke(handle);
		}
	}

	public void Dispose(float cacheDuration = 10f)
	{
		if (ReloadOperation)
		{
			_assetObject = null;
		}
		else if (IsValid)
		{
			m_HandleWrapper.SetCacheDuration(cacheDuration);
			AssetManager.Instance.FreeAssetHandleWrapper(m_HandleWrapper);
			m_HandleWrapper = null;
			m_OnCompleted = null;
			addressKey = string.Empty;
			operationModule = EAssetOperationModule.None;
		}
	}
}
