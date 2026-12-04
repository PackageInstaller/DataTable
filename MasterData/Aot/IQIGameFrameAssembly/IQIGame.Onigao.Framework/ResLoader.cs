using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class ResLoader : IResLoader, IReusableClass, IDisposable
{
	private HashSet<IRes> _resSet = new HashSet<IRes>();

	private Dictionary<AsyncTaskSequence, object> _asyncLoadMap = new Dictionary<AsyncTaskSequence, object>();

	private bool _isResetting;

	private static object _uniTaskObject = new object();

	public uint MaxStore => 160u;

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("GameDev")]
	public void SetDiagnosticOwner(string owner, bool expectedResident = false)
	{
	}

	private void AddResRefCount(IRes res)
	{
		if (res != null && !_resSet.Contains(res))
		{
			_resSet.Add(res);
			res.Retain();
		}
	}

	public void ReleaseAllRes()
	{
		if (_isResetting)
		{
			return;
		}
		_isResetting = true;
		try
		{
			if (_asyncLoadMap.Count > 0)
			{
				foreach (KeyValuePair<AsyncTaskSequence, object> item in _asyncLoadMap)
				{
					item.Key.Put2Pool();
				}
				_asyncLoadMap.Clear();
			}
			if (_resSet.Count <= 0)
			{
				return;
			}
			foreach (IRes item2 in _resSet)
			{
				item2.Release();
			}
			_resSet.Clear();
			ResManager.NotifyResManagerClear();
		}
		finally
		{
			_isResetting = false;
		}
	}

	public T LoadABAsset<T>(string assetName) where T : UnityEngine.Object
	{
		return Load<T>(assetName, ResType.ABAsset);
	}

	public UnityEngine.Object LoadABAsset(string assetName, Type assetType = null)
	{
		return DoLoad(assetName, ResType.ABAsset, assetType);
	}

	public AssetBundle LoadAssetBundle(string bundleName)
	{
		return Load<AssetBundle>(bundleName.ToLower(), ResType.AssetBundle);
	}

	public T LoadResourceAsset<T>(string assetName) where T : UnityEngine.Object
	{
		return Load<T>(assetName, ResType.Resource);
	}

	public UnityEngine.Object LoadResourceAsset(string assetName)
	{
		return Load(assetName, ResType.Resource);
	}

	public T Load<T>(string assetName, ResType resType) where T : UnityEngine.Object
	{
		return DoLoad(assetName, resType, typeof(T)) as T;
	}

	public UnityEngine.Object Load(string assetName, ResType resType)
	{
		return DoLoad(assetName, resType);
	}

	private UnityEngine.Object DoLoad(string assetName, ResType resType, Type assetType = null)
	{
		if (_isResetting)
		{
			return null;
		}
		IRes res = FrameworkEntry.Res.GetRes(assetName, resType, CreateNew: true);
		if (res == null)
		{
			UnityEngine.Debug.LogError("Failed to create Res:" + assetName + " type:" + resType);
			return null;
		}
		if (assetType != null)
		{
			res.InitAssetType(assetType);
		}
		AddResRefCount(res);
		StartLoad(res);
		if (res.Asset == null)
		{
			UnityEngine.Debug.LogError("Failed to Load Res:" + assetName + " type:" + resType);
			return null;
		}
		return res.Asset;
	}

	public void StartLoad(IRes res)
	{
		if (_isResetting)
		{
			return;
		}
		List<IRes> andRetainDependResList = res.GetAndRetainDependResList();
		if (andRetainDependResList != null)
		{
			foreach (IRes item in andRetainDependResList)
			{
				if (item != null)
				{
					StartLoad(item);
				}
			}
		}
		res.Load();
	}

	public void LoadABAssetAsync(string assetName, Action<UnityEngine.Object> loadCompleteCallback, Type assetType = null)
	{
		DoLoadAsync(assetName, ResType.ABAsset, loadCompleteCallback, assetType);
	}

	public void LoadAssetBundleAsync(string bundleName, Action<UnityEngine.Object> loadCompleteCallback)
	{
		DoLoadAsync(bundleName.ToLower(), ResType.AssetBundle, loadCompleteCallback);
	}

	public void LoadResourceAsset(string assetName, Action<UnityEngine.Object> loadCompleteCallback)
	{
		DoLoadAsync(assetName, ResType.Resource, loadCompleteCallback);
	}

	private void DoLoadAsync(string assetName, ResType resType, Action<UnityEngine.Object> loadCompleteCallback, Type assetType = null)
	{
		if (_isResetting)
		{
			loadCompleteCallback?.Invoke(null);
			return;
		}
		IRes res = FrameworkEntry.Res.GetRes(assetName, resType, CreateNew: true);
		if (res == null)
		{
			loadCompleteCallback?.Invoke(null);
			return;
		}
		if (assetType != null)
		{
			res.InitAssetType(assetType);
		}
		AsyncTaskSequence asyncTaskSequence = AsyncTaskSequence.Create();
		AddResRefCount(res);
		Add2AsyncLoad(res, asyncTaskSequence);
		asyncTaskSequence.OnAllTaskFinish += OnResLoadAsyncFinish;
		asyncTaskSequence.Append(res);
		_asyncLoadMap.Add(asyncTaskSequence, loadCompleteCallback);
		asyncTaskSequence.Start();
	}

	private void Add2AsyncLoad(IRes res, AsyncTaskSequence asyncTask)
	{
		List<IRes> andRetainDependResList = res.GetAndRetainDependResList();
		if (andRetainDependResList == null)
		{
			return;
		}
		bool flag = true;
		foreach (IRes item in andRetainDependResList)
		{
			if (item != null)
			{
				Add2AsyncLoad(item, asyncTask);
				if (flag)
				{
					flag = false;
					asyncTask.Append(item);
				}
				else
				{
					asyncTask.Join(item);
				}
			}
		}
	}

	private void OnResLoadAsyncFinish(AsyncTaskSequence asyncTask)
	{
		if (_asyncLoadMap.TryGetValue(asyncTask, out var value))
		{
			UnityEngine.Object obj = null;
			Action<UnityEngine.Object> action = value as Action<UnityEngine.Object>;
			List<IAsyncTask> lastSequence = asyncTask.GetLastSequence();
			if (lastSequence != null && lastSequence.Count > 0)
			{
				obj = (lastSequence[0] as IRes).Asset;
			}
			_asyncLoadMap.Remove(asyncTask);
			asyncTask.Put2Pool();
			action?.Invoke(obj);
		}
	}

	public UniTask<T> LoadABAssetAwait<T>(string assetName) where T : UnityEngine.Object
	{
		return DoLoadAsyncAwait<T>(assetName, ResType.ABAsset);
	}

	public UniTask<AssetBundle> LoadAssetBundleAwait(string assetName)
	{
		return DoLoadAsyncAwait<AssetBundle>(assetName.ToLower(), ResType.AssetBundle);
	}

	public UniTask<T> LoadResourceAssetAwait<T>(string assetName) where T : UnityEngine.Object
	{
		return DoLoadAsyncAwait<T>(assetName, ResType.Resource);
	}

	private async UniTask<T> DoLoadAsyncAwait<T>(string assetName, ResType resType) where T : UnityEngine.Object
	{
		if (_isResetting)
		{
			return null;
		}
		IRes res = FrameworkEntry.Res.GetRes(assetName, resType, CreateNew: true);
		if (res == null)
		{
			return null;
		}
		res.InitAssetType(typeof(T));
		AsyncTaskSequence asyncTask = AsyncTaskSequence.Create();
		AddResRefCount(res);
		Add2AsyncLoad(res, asyncTask);
		asyncTask.Append(res);
		_asyncLoadMap.Add(asyncTask, _uniTaskObject);
		UniTask uniTask = asyncTask.StartAwait();
		asyncTask.Start();
		try
		{
			await uniTask;
		}
		catch (OperationCanceledException)
		{
			return null;
		}
		List<IAsyncTask> lastSequence = asyncTask.GetLastSequence();
		T result = ((lastSequence == null || lastSequence.Count <= 0) ? null : ((lastSequence[0] as IRes).Asset as T));
		_asyncLoadMap.Remove(asyncTask);
		asyncTask.Put2Pool();
		return result;
	}

	[Obsolete]
	public AsyncWait DoLoadAsyncLagacy(string assetName, ResType resType, Action<UnityEngine.Object> loadCompleteCallback, Type assetType = null)
	{
		AsyncWait wait = new AsyncWait();
		if (_isResetting)
		{
			wait.IsDone = true;
			loadCompleteCallback?.Invoke(null);
			return wait;
		}
		IRes res = FrameworkEntry.Res.GetRes(assetName, resType, CreateNew: true);
		if (res == null)
		{
			loadCompleteCallback?.Invoke(null);
			wait.IsDone = true;
			return wait;
		}
		if (assetType != null)
		{
			res.InitAssetType(assetType);
		}
		AsyncTaskSequence asyncTaskSequence = AsyncTaskSequence.Create();
		AddResRefCount(res);
		Add2AsyncLoad(res, asyncTaskSequence);
		asyncTaskSequence.OnAllTaskFinish += (AsyncTaskSequence ats) =>
		{
			if (_asyncLoadMap.TryGetValue(ats, out var value))
			{
				UnityEngine.Object obj = null;
				Action<UnityEngine.Object> action = value as Action<UnityEngine.Object>;
				List<IAsyncTask> lastSequence = ats.GetLastSequence();
				if (lastSequence != null && lastSequence.Count > 0)
				{
					obj = (lastSequence[0] as IRes).Asset;
				}
				_asyncLoadMap.Remove(ats);
				ats.Put2Pool();
				if (obj == null)
				{
					UnityEngine.Debug.LogWarning("Resloader DoLoadAsyncAwait Asset is null,assetName:" + assetName);
				}
				action?.Invoke(obj);
				wait.IsDone = true;
				wait.Result = obj;
			}
		};
		asyncTaskSequence.Append(res);
		_asyncLoadMap.Add(asyncTaskSequence, loadCompleteCallback);
		asyncTaskSequence.Start();
		return wait;
	}

	public static ResLoader Create()
	{
		return ClassPool.Get<ResLoader>();
	}

	public void Put2Pool()
	{
		if (!_isResetting)
		{
			ClassPool.Put(this);
		}
	}

	public void OnReset()
	{
		if (!_isResetting)
		{
			ReleaseAllRes();
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			ReleaseAllRes();
		}
		else if (_resSet.Count > 0)
		{
			LogGame.LogError("[ResLoader|Dispose] No manual release resource, asset names:" + string.Join(", ", _resSet.Select((IRes x) => x.AssetName)));
			ResManager.mainThreadActionQue.Enqueue(() =>
			{
				ReleaseAllRes();
			});
		}
	}

	~ResLoader()
	{
		Dispose(disposing: false);
	}
}
