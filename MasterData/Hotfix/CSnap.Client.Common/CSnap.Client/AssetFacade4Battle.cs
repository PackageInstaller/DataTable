#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSnap.Core;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using com.csnap.framework.asset;

namespace CSnap.Client;

public static class AssetFacade4Battle
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAssetAsync_003Ed__5<T> : IAsyncStateMachine where T : UnityEngine.Object
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IUserAsset> _003C_003Et__builder;

		public string assetPath;

		public object param;

		private UniTask<IUserAsset>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			IUserAsset result;
			try
			{
				UniTask<IUserAsset>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = _assetCtrl.LoadAssetAsync<T>(assetPath, param).GetAwaiter();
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

	private static AssetCtrl _assetCtrl = new AssetCtrl();

	public static void Print()
	{
		_assetCtrl.Print();
	}

	public static IUserAsset LoadAsset(string assetPath)
	{
		return _assetCtrl.LoadAsset(assetPath);
	}

	public static T LoadAsset<T>(string assetPath) where T : UnityEngine.Object
	{
		return _assetCtrl.LoadAsset<T>(assetPath);
	}

	public static IUserAsset LoadAssetAsync<T>(string assetPath, Action<IUserAsset, object> callback, object param) where T : UnityEngine.Object
	{
		return _assetCtrl.LoadAssetAsync<T>(assetPath, callback, param);
	}

	[AsyncStateMachine(typeof(_003CLoadAssetAsync_003Ed__5<>))]
	public static UniTask<IUserAsset> LoadAssetAsync<T>(string assetPath, object param) where T : UnityEngine.Object
	{
		_003CLoadAssetAsync_003Ed__5<T> stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<IUserAsset>.Create();
		stateMachine.assetPath = assetPath;
		stateMachine.param = param;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static Sprite LoadSprite(string assetPath)
	{
		if (!string.IsNullOrEmpty(assetPath))
		{
			return _assetCtrl.LoadSprite(assetPath);
		}
		return null;
	}

	public static void LoadSpriteAsync(string assetPath, Action<IUserAsset, object> callback, object param = null)
	{
		_assetCtrl.LoadSpriteAsync(assetPath, callback, param);
	}

	public static GameObject InstantiateGameObject(string assetPath)
	{
		return _assetCtrl.InstantiateGameObject(assetPath);
	}

	public static GameObject InstantiateGameObject(string assetPath, Transform parent = null)
	{
		return _assetCtrl.InstantiateGameObject(assetPath, parent);
	}

	public static void AsyncInstantiateGameObject(string assetPath, Action<GameObject, object> callback, object param = null, Transform parent = null)
	{
		LoadAssetAsync<GameObject>(assetPath, (IUserAsset asset, object data) =>
		{
			if (asset != null && asset.Error == BundleAssetError.None)
			{
				GameObject arg = InstantiateGameObject(assetPath, parent);
				callback(arg, data);
			}
			else
			{
				callback(null, data);
			}
		}, param);
	}

	public static void AssertAsset(string assetPath)
	{
		if (assetPath.Contains("Lobby/"))
		{
			UnityEngine.Debug.LogError(assetPath);
			CSnapLogInstance.Error("Do not load asset from lobby " + assetPath);
		}
		if (assetPath.Contains("Common/Atlas/Com") || assetPath.Contains("Common/Atlas/Frame"))
		{
			UnityEngine.Debug.LogError(assetPath);
			CSnapLogInstance.Error("移动图片到BattleCommon " + assetPath);
		}
		if (!GameStateAdapter.IsLoadingBattleOrInBattleGame)
		{
			CSnapLogInstance.WarningAdditional("[Asset][AssetFacade4Battle]: Already InLobbyGame, load by AssetFacade4Battle, Why?! load:{0}", assetPath);
		}
	}

	public static void DestroyGameObject(GameObject unityGameObject)
	{
		_assetCtrl.DestroyGameObject(unityGameObject);
	}

	public static void Clear()
	{
		_assetCtrl.Clear();
	}
}
