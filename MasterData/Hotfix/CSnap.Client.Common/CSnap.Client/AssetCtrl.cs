#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSnap.Core;
using Com.CSnapHotfix.Subpackage;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class AssetCtrl
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public IUserAsset asset;

		internal bool _003C_LoadAssetRefByPathAsync_003Eb__0()
		{
			return asset.IsDone();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAssetAsync_003Ed__11<T> : IAsyncStateMachine where T : UnityEngine.Object
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IUserAsset> _003C_003Et__builder;

		public AssetCtrl _003C_003E4__this;

		public string assetPath;

		public object param;

		private UniTask<IUserAsset>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			AssetCtrl assetCtrl = _003C_003E4__this;
			IUserAsset result;
			try
			{
				UniTask<IUserAsset>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = assetCtrl._LoadAssetRefByPathAsync(assetPath, typeof(T), param).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_LoadAssetRefByPathAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IUserAsset> _003C_003Et__builder;

		public string assetPath;

		public Type type;

		public object param;

		public AssetCtrl _003C_003E4__this;

		private _003C_003Ec__DisplayClass22_0 _003C_003E8__1;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			AssetCtrl assetCtrl = _003C_003E4__this;
			IUserAsset result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013b;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass22_0();
				_003C_003E8__1.asset = AssetBundleManager.LoadAssetAsync(assetPath, type, null, param);
				if (_003C_003E8__1.asset != null)
				{
					if (assetCtrl._assetDic.ContainsKey(_003C_003E8__1.asset))
					{
						assetCtrl._assetDic.get_Item(_003C_003E8__1.asset)++;
					}
					else
					{
						assetCtrl._assetDic.TryAdd(_003C_003E8__1.asset, 1);
					}
					awaiter = UniTask.WaitUntil(() => _003C_003E8__1.asset.IsDone()).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_013b;
				}
				CSnapLogInstance.Error("LoadAssetAsync asset is null , assetPath= " + assetPath);
				result = null;
				goto end_IL_000e;
				IL_013b:
				awaiter.GetResult();
				result = _003C_003E8__1.asset;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private Dictionary<IUserAsset, int> _assetDic = new Dictionary<IUserAsset, int>();

	public static AssetManagerSetting _assetManagerSetting;

	private string assetBundleName;

	private string assetName;

	public static bool CanLoadTemp(string path)
	{
		string subpackageTag = AssetBundleManager.GetSubpackageTag(path);
		if (string.IsNullOrEmpty(subpackageTag))
		{
			return true;
		}
		if (!SubpackageService.Instance.CheckSubpackageDownloaded(subpackageTag))
		{
			return false;
		}
		HashSet<string> tags = new HashSet<string>();
		GetDependents(subpackageTag, ref tags);
		if (tags != null && tags.Count > 0)
		{
			foreach (string item in tags)
			{
				if (!SubpackageService.Instance.CheckSubpackageDownloaded(item))
				{
					return false;
				}
			}
		}
		return true;
	}

	private static bool IsUseSubpackage()
	{
		if (_assetManagerSetting == null)
		{
			_assetManagerSetting = AssetManagerSetting.LoadSetting();
		}
		if (_assetManagerSetting != null && _assetManagerSetting.IsUseSubpackage())
		{
			return true;
		}
		return false;
	}

	public static void GetDependents(string tag, ref HashSet<string> tags)
	{
		if (!IsUseSubpackage() || tags.Contains(tag))
		{
			return;
		}
		tags.Add(tag);
		List<string> tagDependents = SubpackageService.Instance.GetTagDependents(tag);
		if (tagDependents == null || tagDependents.Count <= 0)
		{
			return;
		}
		foreach (string item in tagDependents)
		{
			GetDependents(item, ref tags);
		}
	}

	public void Print()
	{
		UnityEngine.Debug.Log($"[AssetCtrl] count={_assetDic.Count}");
		foreach (KeyValuePair<IUserAsset, int> item in _assetDic)
		{
			if (item.Key != null && item.Key.GetAssetObject() != null)
			{
				UnityEngine.Debug.Log($"[AssetCtrl] asset.Key={item.Key.GetAssetObject().name}  , count={item.Value}");
			}
			else
			{
				CSnapLogInstance.Error("[AssetCtrl]  error ");
			}
		}
	}

	public void ReduceRef(IUserAsset asset)
	{
		if (asset == null)
		{
			CSnapLogInstance.Error("Release failed ,asset is null");
		}
		else if (_assetDic.ContainsKey(asset))
		{
			asset.Release();
			_assetDic.get_Item(asset)--;
			if (_assetDic.get_Item(asset) <= 0)
			{
				_assetDic.Remove(asset);
			}
		}
		else
		{
			CSnapLogInstance.Error("something wrong");
			asset.Release();
		}
	}

	private void Release(IUserAsset asset, bool remove)
	{
		if (asset == null)
		{
			CSnapLogInstance.Error("Release failed ,asset is null");
		}
		else if (_assetDic.ContainsKey(asset))
		{
			for (int num = _assetDic.get_Item(asset); num > 0; num--)
			{
				asset.Release();
			}
			if (remove)
			{
				_assetDic.Remove(asset);
			}
		}
		else
		{
			CSnapLogInstance.Error("something wrong");
			asset.Release();
		}
	}

	public IUserAsset LoadAsset(string assetPath)
	{
		IUserAsset userAsset = null;
		try
		{
			userAsset = _LoadAssetRefByPath(assetPath);
		}
		catch (Exception ex)
		{
			CSnapLogInstance.Error(ex?.ToString() + assetPath);
		}
		if (userAsset == null)
		{
			CSnapLogInstance.Error("[Asset] LoadAsset failed:" + assetPath);
			return null;
		}
		if (userAsset.Error != BundleAssetError.None || userAsset.GetAssetObject() == null)
		{
			Release(userAsset, remove: true);
			CSnapLogInstance.Error($"[Asset] LoadAsset failed:{userAsset.Error}  {assetPath} ");
		}
		return userAsset;
	}

	public T LoadAsset<T>(string assetPath) where T : UnityEngine.Object
	{
		IUserAsset userAsset = null;
		userAsset = LoadAsset(assetPath);
		if (userAsset == null)
		{
			return null;
		}
		T val = userAsset.GetAssetObject() as T;
		if (val == null)
		{
			CSnapLogInstance.Error($"[Asset] LoadAsset failed, cannot cast to type {typeof(T)}: {assetPath}");
		}
		return val;
	}

	public IUserAsset LoadAssetAsync<T>(string assetPath, Action<IUserAsset, object> callback, object param) where T : UnityEngine.Object
	{
		return _LoadAssetRefByPathAsync(assetPath, typeof(T), callback, param);
	}

	[AsyncStateMachine(typeof(_003CLoadAssetAsync_003Ed__11<>))]
	public UniTask<IUserAsset> LoadAssetAsync<T>(string assetPath, object param) where T : UnityEngine.Object
	{
		_003CLoadAssetAsync_003Ed__11<T> stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<IUserAsset>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.assetPath = assetPath;
		stateMachine.param = param;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public Sprite LoadSprite(string assetPath)
	{
		IUserAsset userAsset = _LoadSpriteAssetRefByPath(assetPath);
		if (userAsset != null)
		{
			return userAsset.GetAssetObject() as Sprite;
		}
		return null;
	}

	public IUserAsset LoadSpriteAsync(string assetPath, Action<IUserAsset, object> callback, object param = null)
	{
		return _LoadSpriteAssetRefByPathAsync(assetPath, callback, param);
	}

	public GameObject InstantiateGameObject(string assetPath, Transform parent = null)
	{
		return _InstantiateGameObject(assetPath, parent);
	}

	public void DestroyGameObject(GameObject unityGameObject)
	{
		UnityEngine.Object.Destroy(unityGameObject);
	}

	public void Clear()
	{
		foreach (IUserAsset key in _assetDic.Keys)
		{
			if (key != null)
			{
				Release(key, remove: false);
			}
		}
		_assetDic.Clear();
	}

	private GameObject _InstantiateGameObject(string assetPath, Transform parent)
	{
		IUserAsset userAsset = LoadAsset(assetPath);
		if (userAsset == null)
		{
			return null;
		}
		GameObjectEncasing gameObjectEncasing = AssetBundleManager.Instantiate(userAsset, parent);
		if (gameObjectEncasing == null)
		{
			CSnapLogInstance.Error("Instantiate failed , assetPath is " + assetPath);
			return null;
		}
		GameObject obj = gameObjectEncasing.obj;
		if (obj == null)
		{
			CSnapLogInstance.Error($"Cound not find {userAsset} in assetReffDic! instantiate directly");
		}
		ReduceRef(userAsset);
		return obj;
	}

	private IUserAsset _LoadAssetRefByPath(string assetPath)
	{
		IUserAsset userAsset = AssetBundleManager.LoadAssetSync(assetPath);
		if (userAsset == null)
		{
			CSnapLogInstance.Error("asset is null, assetPath=" + assetPath);
			return null;
		}
		if (!userAsset.IsDone())
		{
			CSnapLogInstance.Error("LoadAssetSync is not done");
		}
		if (_assetDic == null)
		{
			_assetDic = new Dictionary<IUserAsset, int>();
			CSnapLogInstance.Error("_assetDic is null " + assetPath);
		}
		if (_assetDic.ContainsKey(userAsset))
		{
			_assetDic.get_Item(userAsset)++;
		}
		else
		{
			_assetDic.TryAdd(userAsset, 1);
		}
		return userAsset;
	}

	private IUserAsset _LoadAssetRefByPathAsync(string assetPath, Type type, Action<IUserAsset, object> callback, object param)
	{
		IUserAsset userAsset = AssetBundleManager.LoadAssetAsync(assetPath, type, callback, param);
		if (userAsset == null)
		{
			CSnapLogInstance.Error("LoadAssetAsync asset is null , assetPath= " + assetPath);
			return null;
		}
		if (_assetDic.ContainsKey(userAsset))
		{
			_assetDic.get_Item(userAsset)++;
		}
		else
		{
			_assetDic.TryAdd(userAsset, 1);
		}
		return userAsset;
	}

	[AsyncStateMachine(typeof(_003C_LoadAssetRefByPathAsync_003Ed__22))]
	private UniTask<IUserAsset> _LoadAssetRefByPathAsync(string assetPath, Type type, object param)
	{
		_003C_LoadAssetRefByPathAsync_003Ed__22 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<IUserAsset>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.assetPath = assetPath;
		stateMachine.type = type;
		stateMachine.param = param;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private IUserAsset _LoadSpriteAssetRefByPathAsync(string assetPath, Action<IUserAsset, object> callback, object param = null)
	{
		if (string.IsNullOrEmpty(assetPath))
		{
			CSnapLogInstance.Error("_LoadSpriteAssetRefByPathAsync failed , assetPath is empty");
			return null;
		}
		IUserAsset userAsset = AssetBundleManager.LoadSpriteAsync(assetPath, callback, param);
		if (userAsset == null)
		{
			CSnapLogInstance.Error("_LoadSpriteAssetRefByPathAsync asset is null , assetPath= " + assetPath);
			return null;
		}
		if (_assetDic.ContainsKey(userAsset))
		{
			_assetDic.get_Item(userAsset)++;
		}
		else
		{
			_assetDic.TryAdd(userAsset, 1);
		}
		return userAsset;
	}

	private IUserAsset _LoadSpriteAssetRefByPath(string assetPath)
	{
		if (string.IsNullOrEmpty(assetPath))
		{
			CSnapLogInstance.Error("_LoadSpriteAssetRefByPath failed , assetPath is empty");
			return null;
		}
		IUserAsset userAsset = AssetBundleManager.LoadSpriteSync(assetPath);
		if (userAsset == null)
		{
			return null;
		}
		if (userAsset.GetAssetObject<Sprite>() == null)
		{
			CSnapLogInstance.Error("load sprite failed" + assetPath);
			return null;
		}
		if (_assetDic.ContainsKey(userAsset))
		{
			_assetDic.get_Item(userAsset)++;
		}
		else
		{
			_assetDic.TryAdd(userAsset, 1);
		}
		return userAsset;
	}
}
