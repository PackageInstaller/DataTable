using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework;
using Lens.Framework.Core;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class ExternalManager : Singleton<ExternalManager>
{
	public delegate AssetOperation LoadAssetByteAsyncHandler(string path, Action<byte[]> obj);

	public delegate byte[] LoadAssetByteSyncHandler(string path);

	public delegate AssetOperation LoadAssetAsyncHandler(string path, Action<UnityEngine.Object, AssetOperation> obj);

	public delegate AssetOperation LoadAssetAsyncHandlerNew(string path, Action<UnityEngine.Object, AssetOperation> obj, LoadPriority priority = LoadPriority.Low);

	public enum ELoadMode
	{
		Async,
		Sync
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInstantiateAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UnityEngine.Object> _003C_003Et__builder;

		public UnityEngine.Object obj;

		public Transform parent;

		public bool isHighPriority;

		public CancellationToken? _token;

		private InstantiateHandle _003Crequest_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UnityEngine.Object result;
			try
			{
				if (num == 0)
				{
					goto IL_0070;
				}
				UnityEngine.Object obj = null;
				if (!Macro.OPEN_INSTANTIATEASYNC || Macro.isForceSyncLoadAsset)
				{
					obj = AzurAssets.Instantiate(this.obj, isAsync: false, parent).Result;
					goto IL_013c;
				}
				LoadPriority loadPriority = (isHighPriority ? LoadPriority.High : LoadPriority.Low);
				UnityEngine.Object obj2 = this.obj;
				LoadPriority priority = loadPriority;
				_003Crequest_003E5__2 = AzurAssets.Instantiate(obj2, isAsync: true, parent, priority);
				goto IL_0119;
				IL_013c:
				result = obj;
				goto end_IL_0007;
				IL_0070:
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = UniTask.Yield(PlayerLoopTiming.Update, _token ?? CancellationToken.None).GetAwaiter();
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
					awaiter.GetResult();
				}
				catch (OperationCanceledException)
				{
					_003Crequest_003E5__2?.Release();
					throw;
				}
				catch (Exception ex2)
				{
					MJLog.LogError(ex2.ToString());
					throw;
				}
				goto IL_0119;
				IL_0119:
				if (!_003Crequest_003E5__2.IsDone)
				{
					goto IL_0070;
				}
				obj = _003Crequest_003E5__2.Result;
				_003Crequest_003E5__2 = null;
				goto IL_013c;
				end_IL_0007:;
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

	public static LoadAssetByteAsyncHandler loadAssetByteAsyncHandler;

	public static LoadAssetByteSyncHandler LoadAssetByteByteSyncHandler;

	public static Func<string, byte[]> loadAssetByteTaskHandler;

	public static LoadAssetAsyncHandler loadAssetAsyncHandler;

	public static LoadAssetAsyncHandler loadAssetSyncHandler;

	public static LoadAssetAsyncHandlerNew loadAssetAsyncHandlerNew;

	public static LoadAssetAsyncHandlerNew loadAssetSyncHandlerNew;

	private Dictionary<int, EventListHandler<BaseEventArgs>> m_eventDics = new Dictionary<int, EventListHandler<BaseEventArgs>>(6);

	private static int lastFrameCount;

	private static int instantiateAsyncCount;

	public override void ExitGame()
	{
		base.ExitGame();
		m_eventDics.Clear();
	}

	public override void Dispose()
	{
		m_eventDics.Clear();
		loadAssetAsyncHandler = null;
		loadAssetSyncHandler = null;
		loadAssetByteAsyncHandler = null;
		LoadAssetByteByteSyncHandler = null;
		loadAssetByteTaskHandler = null;
		loadAssetAsyncHandlerNew = null;
		loadAssetSyncHandlerNew = null;
		base.Dispose();
	}

	public static AssetOperation LoadAssetByteAsync(string path, Action<byte[]> objHandler)
	{
		return loadAssetByteAsyncHandler(path, objHandler);
	}

	public static void LoadAssetByteSync(string path, Action<byte[]> objHandler)
	{
		byte[] obj = LoadAssetByteByteSyncHandler?.Invoke(path);
		objHandler?.Invoke(obj);
	}

	public static byte[] LoadAssetByteSync(string path)
	{
		return LoadAssetByteByteSyncHandler?.Invoke(path);
	}

	public static byte[] LoadByteAsset(string path)
	{
		return loadAssetByteTaskHandler?.Invoke(path);
	}

	public static AssetOperation GLoadAssetNew(string path, Action<UnityEngine.Object, AssetOperation> objHandler, ELoadMode _mode = ELoadMode.Async, LoadPriority priority = LoadPriority.Low)
	{
		AssetOperation assetOperation = default;
		return _mode switch
		{
			ELoadMode.Async => LoadAssetAsyncNew(path, objHandler, priority), 
			ELoadMode.Sync => LoadAssetSyncNew(path, objHandler), 
			_ => assetOperation, 
		};
	}

	public static AssetOperation LoadAssetAsyncNew(string path, Action<UnityEngine.Object, AssetOperation> objHandler, LoadPriority priority = LoadPriority.Low)
	{
		return loadAssetAsyncHandlerNew(path, objHandler, priority);
	}

	public static AssetOperation LoadAssetSyncNew(string path, Action<UnityEngine.Object, AssetOperation> objHandler)
	{
		return loadAssetSyncHandlerNew(path, objHandler);
	}

	public static void LoadAssetSyncNew<T>(string path, Action<UnityEngine.Object, AssetOperation> callback) where T : UnityEngine.Object
	{
		loadAssetSyncHandlerNew?.Invoke(path, callback);
	}

	public static AssetOperation GLoadAsset(string path, Action<UnityEngine.Object, AssetOperation> objHandler, ELoadMode _mode = ELoadMode.Async)
	{
		AssetOperation assetOperation = default;
		return _mode switch
		{
			ELoadMode.Async => LoadAssetAsync(path, objHandler), 
			ELoadMode.Sync => LoadAssetSync(path, objHandler), 
			_ => assetOperation, 
		};
	}

	public static AssetOperation LoadAssetAsync(string path, Action<UnityEngine.Object, AssetOperation> objHandler)
	{
		return loadAssetAsyncHandler(path, objHandler);
	}

	public static AssetOperation LoadAssetSync(string path, Action<UnityEngine.Object, AssetOperation> objHandler)
	{
		return loadAssetSyncHandler(path, objHandler);
	}

	public static void LoadAssetSync<T>(string path, Action<UnityEngine.Object, AssetOperation> callback) where T : UnityEngine.Object
	{
		loadAssetSyncHandler?.Invoke(path, callback);
	}

	[AsyncStateMachine(typeof(_003CInstantiateAsync_003Ed__29))]
	public static UniTask<UnityEngine.Object> InstantiateAsync(UnityEngine.Object obj, CancellationToken? _token = null, bool isHighPriority = false, Transform parent = null)
	{
		_003CInstantiateAsync_003Ed__29 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<UnityEngine.Object>.Create();
		stateMachine.obj = obj;
		stateMachine._token = _token;
		stateMachine.isHighPriority = isHighPriority;
		stateMachine.parent = parent;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void Destroy(UnityEngine.Object obj)
	{
		UnityEngine.Object.Destroy(obj);
	}

	public static void AddEvent(EExternalEventType type, Action<BaseEventArgs> action)
	{
		Dictionary<int, EventListHandler<BaseEventArgs>> eventDics = Singleton<ExternalManager>.p_instance.m_eventDics;
		if (eventDics.ContainsKey((int)type))
		{
			eventDics.get_Item((int)type).Add(action);
			return;
		}
		eventDics.set_Item((int)type, new EventListHandler<BaseEventArgs>());
		eventDics.get_Item((int)type).Add(action);
	}

	public static void RemoveEvent(EExternalEventType type, Action<BaseEventArgs> action)
	{
		if (Singleton<ExternalManager>.p_instance != null && Singleton<ExternalManager>.p_instance.m_eventDics.ContainsKey((int)type))
		{
			Singleton<ExternalManager>.p_instance.m_eventDics.get_Item((int)type).Remove(action);
		}
	}

	public static void DispatchEvent(EExternalEventType type, BaseEventArgs arg = null)
	{
		if (Singleton<ExternalManager>.p_instance != null && Singleton<ExternalManager>.p_instance.m_eventDics.ContainsKey((int)type))
		{
			Singleton<ExternalManager>.p_instance.m_eventDics.get_Item((int)type)?.Invoke(arg);
		}
	}
}
