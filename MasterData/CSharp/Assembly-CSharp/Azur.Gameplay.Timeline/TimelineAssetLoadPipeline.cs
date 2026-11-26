using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Tools.TimelineExtensions;
using UnityEngine;
using UnityEngine.Timeline;
using YooAsset;

namespace Azur.Gameplay.Timeline;

public sealed class TimelineAssetLoadPipeline : ILoadPipeline
{
	private enum NodePhase
	{
		NotLoaded,
		Loading,
		Loaded,
		Failed
	}

	private enum TimelineResourceType
	{
		Playable,
		AddonPrefab,
		PlatformAddonPrefab
	}

	private enum TimelineAssetResultIndex
	{
		AddonPrefab = 1,
		PlatformAddonPrefab
	}

	public struct TimelineAssetResources
	{
		public TimelineAsset TimelineAsset;

		public GameObject AddonPrefab;

		public GameObject PlatformAddonPrefab;
	}

	private sealed class TimelineStateLoadNodeRuntime
	{
		public string Key;

		public string PlayablePath;

		public string PrefabPath;

		public string PlatformPrefabPath;

		public NodePhase Phase;

		public int LoadVersion;

		public UniTaskCompletionSource<LoadPipelineResult> TaskSource;

		public UniTask<LoadPipelineResult> LoadingTask;

		public AssetOperation PlayableAsyncOp;

		public AssetOperation PrefabAsyncOp;

		public AssetOperation PlatformPrefabAsyncOp;

		public TimelineAsset CopiedTimelineAsset;

		public List<UnityEngine.Object> ClonedSubAssets;

		public ChunkLoadPerfMarkers ActivePerf;
	}

	private sealed class ChunkLoadPerfMarkers
	{
		public readonly Stopwatch SwTotal = Stopwatch.StartNew();

		public long PlayableLoadElapsedMs = -1L;

		public long InstantiateSubAssetsMs;

		public long PrefabLoadElapsedMs = -1L;

		public bool IsPreload;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAndInstantiateAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LoadPipelineResult> _003C_003Et__builder;

		public AssetLoadDataOption option;

		public TimelineAssetLoadPipeline _003C_003E4__this;

		private UniTask<LoadPipelineResult>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TimelineAssetLoadPipeline timelineAssetLoadPipeline = _003C_003E4__this;
			LoadPipelineResult result;
			try
			{
				UniTask<LoadPipelineResult>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0131;
				}
				if (option == null || string.IsNullOrEmpty(option.AssetPath))
				{
					result = LoadPipelineResult.Loaded();
				}
				else
				{
					if (!string.Equals(timelineAssetLoadPipeline.m_loaderTimelineName, option.AssetPath, StringComparison.Ordinal))
					{
						MJLog.LogImportant("[SwitchTrace] Timeline asset source switch: Previous={0}, Target={1}", timelineAssetLoadPipeline.m_loaderTimelineName, option.AssetPath, ELogModule.TimeLine);
						timelineAssetLoadPipeline.ClearAll();
						timelineAssetLoadPipeline.m_loaderTimelineName = option.AssetPath;
					}
					string timelineLoadChunkKey = option.TimelineLoadChunkKey;
					if (!string.IsNullOrEmpty(timelineLoadChunkKey))
					{
						MJLog.LogImportant("[SwitchTrace] Timeline asset request: Timeline={0}, Chunk={1}", option.AssetPath, timelineLoadChunkKey, ELogModule.TimeLine);
						awaiter = timelineAssetLoadPipeline.Request(timelineLoadChunkKey, option.isAsync).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0131;
					}
					result = LoadPipelineResult.Loaded();
				}
				goto end_IL_000e;
				IL_0131:
				result = awaiter.GetResult();
				end_IL_000e:;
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
	private struct _003CLoadNode_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LoadPipelineResult> _003C_003Et__builder;

		public TimelineStateLoadNodeRuntime node;

		public TimelineAssetLoadPipeline _003C_003E4__this;

		public bool isPreload;

		public bool isAsync;

		private int _003Cversion_003E5__2;

		private UniTaskCompletionSource<LoadPipelineResult> _003Csource_003E5__3;

		private UniTask<TimelineAsset>.Awaiter _003C_003Eu__1;

		private UniTask<GameObject>.Awaiter _003C_003Eu__2;

		private UniTask.Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TimelineAssetLoadPipeline timelineAssetLoadPipeline = _003C_003E4__this;
			LoadPipelineResult result;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_0070;
				}
				if (!string.IsNullOrEmpty(node.PlayablePath))
				{
					timelineAssetLoadPipeline.BeginNodeLoad(node, isPreload);
					_003Cversion_003E5__2 = node.LoadVersion;
					_003Csource_003E5__3 = node.TaskSource;
					goto IL_0070;
				}
				node.Phase = NodePhase.Failed;
				result = LoadPipelineResult.Fail();
				goto end_IL_000e;
				IL_0070:
				try
				{
					UniTask<TimelineAsset>.Awaiter awaiter3;
					UniTask<GameObject>.Awaiter awaiter2;
					UniTask.Awaiter awaiter;
					TimelineAsset result2;
					switch (num)
					{
					default:
						awaiter3 = timelineAssetLoadPipeline.LoadResource<TimelineAsset>(node, node.PlayablePath, EAssetOperationModule.Lua, isAsync, TimelineResourceType.Playable).GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						goto IL_00f7;
					case 0:
						awaiter3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f7;
					case 1:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_024e;
					case 2:
						{
							awaiter = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_02b8:
						awaiter = timelineAssetLoadPipeline.LoadPlatformAddonPrefabIfNeeded(node, isAsync, _003Cversion_003E5__2).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						break;
						IL_00f7:
						result2 = awaiter3.GetResult();
						if (timelineAssetLoadPipeline.m_disposed || _003Cversion_003E5__2 != node.LoadVersion)
						{
							result = LoadPipelineResult.Fail();
						}
						else
						{
							if (!(result2 == null))
							{
								DestroyClonedAssets(node);
								TimelineAsset timelineAsset = UnityEngine.Object.Instantiate(result2);
								node.CopiedTimelineAsset = timelineAsset;
								timelineAsset.name = result2.name;
								ApplyPlatformTrackFilter(timelineAsset);
								node.ClonedSubAssets = new List<UnityEngine.Object>();
								Stopwatch stopwatch = Stopwatch.StartNew();
								InstantiateTimelineSubAssets(timelineAsset, node.ClonedSubAssets);
								stopwatch.Stop();
								node.ActivePerf.InstantiateSubAssetsMs = stopwatch.ElapsedMilliseconds;
								if (!string.IsNullOrEmpty(node.PrefabPath))
								{
									awaiter2 = timelineAssetLoadPipeline.LoadResource<GameObject>(node, node.PrefabPath, EAssetOperationModule.UI, isAsync, TimelineResourceType.AddonPrefab).GetAwaiter();
									if (!awaiter2.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									goto IL_024e;
								}
								goto IL_02b8;
							}
							result = timelineAssetLoadPipeline.FinalizeNodeLoad(node, hasError: true) ?? LoadPipelineResult.Fail();
						}
						goto end_IL_0070;
						IL_024e:
						awaiter2.GetResult();
						if (!timelineAssetLoadPipeline.m_disposed && _003Cversion_003E5__2 == node.LoadVersion)
						{
							if (!IsOperationLoaded(node.PrefabAsyncOp))
							{
								DisposeOperation(ref node.PrefabAsyncOp);
								MJLog.LogImportant("[TimelineAssetLoadPipeline] addon prefab 未加载成功，仅使用 playable。path={0}", node.PrefabPath, ELogModule.TimeLine);
							}
							goto IL_02b8;
						}
						result = LoadPipelineResult.Fail();
						goto end_IL_0070;
					}
					awaiter.GetResult();
					result = ((!timelineAssetLoadPipeline.m_disposed && _003Cversion_003E5__2 == node.LoadVersion) ? (timelineAssetLoadPipeline.FinalizeNodeLoad(node, hasError: false) ?? LoadPipelineResult.Fail()) : LoadPipelineResult.Fail());
					end_IL_0070:;
				}
				catch (Exception arg)
				{
					MJLog.LogError("[TimelineAssetLoadPipeline] chunk加载异常: Key={0}, Version={1}, Exception={2}", node.Key, _003Cversion_003E5__2, arg, ELogModule.TimeLine);
					result = LoadPipelineResult.Fail();
				}
				finally
				{
					if (num < 0)
					{
						try
						{
							if (_003Cversion_003E5__2 == node.LoadVersion && node.Phase == NodePhase.Loading)
							{
								timelineAssetLoadPipeline.FinalizeNodeLoad(node, hasError: true);
							}
						}
						finally
						{
							if (num < 0)
							{
								if (_003Cversion_003E5__2 == node.LoadVersion && node.TaskSource == _003Csource_003E5__3)
								{
									node.TaskSource = null;
								}
								_003Csource_003E5__3?.TrySetResult(LoadPipelineResult.Fail());
							}
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csource_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csource_003E5__3 = null;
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
	private struct _003CLoadResource_003Ed__26<T> : IAsyncStateMachine where T : UnityEngine.Object
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public string path;

		public TimelineStateLoadNodeRuntime node;

		public TimelineResourceType resourceType;

		public bool isAsync;

		public EAssetOperationModule module;

		private T _003CloadedAsset_003E5__2;

		private T _003Casset_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<T>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			T result;
			try
			{
				UniTask<T>.Awaiter awaiter2;
				UniTask.Awaiter awaiter;
				T result2;
				switch (num)
				{
				default:
				{
					string path = this.path;
					TimelineStateLoadNodeRuntime node = this.node;
					TimelineResourceType resourceType = this.resourceType;
					int version = node.LoadVersion;
					MJLog.LogImportant("[SwitchTrace] Timeline resource begin: Path={0}, Chunk={1}, Type={2}, Version={3}, Async={4}", path, node.Key, resourceType, version, isAsync, ELogModule.TimeLine);
					if (isAsync)
					{
						UniTaskCompletionSource<T> tcs = new UniTaskCompletionSource<T>();
						Stopwatch swAsync = Stopwatch.StartNew();
						TimelineLoadMgr.ProfilerResName(path);
						LoadPriority priority = AssetLoadPriority.GetPriority("UI_Page_NonConfig");
						AssetManager.Instance.LoadAssetAsync<T>(path, module, (AssetOperation handle) =>
						{
							swAsync.Stop();
							try
							{
								MJLog.LogImportant("[SwitchTrace] Timeline resource callback: Path={0}, Chunk={1}, Type={2}, Version={3}, CurrentVersion={4}, Success={5}", path, node.Key, resourceType, version, node.LoadVersion, handle.IsValid && handle.Success, ELogModule.TimeLine);
								if (version != node.LoadVersion)
								{
									if (handle.IsValid)
									{
										handle.Dispose(0f);
									}
									tcs.TrySetResult(null);
								}
								else
								{
									StoreResourceOperation(node, resourceType, handle, swAsync.ElapsedMilliseconds);
									if (!handle.IsValid || !handle.Success)
									{
										if (handle.IsValid)
										{
											handle.Dispose(0f);
										}
										tcs.TrySetResult(null);
									}
									else
									{
										tcs.TrySetResult(handle.GetAsset<T>());
									}
								}
							}
							catch (Exception exception2)
							{
								tcs.TrySetException(exception2);
							}
							finally
							{
							}
						}, priority);
						awaiter2 = tcs.Task.GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_025a;
					}
					Stopwatch stopwatch = Stopwatch.StartNew();
					AssetOperation operation = AssetManager.Instance.LoadAssetSync<T>(path, module);
					stopwatch.Stop();
					StoreResourceOperation(node, resourceType, operation, stopwatch.ElapsedMilliseconds);
					MJLog.LogImportant("[SwitchTrace] Timeline resource completed: Path={0}, Chunk={1}, Type={2}, Version={3}, Success={4}", path, node.Key, resourceType, version, operation.IsValid && operation.Success, ELogModule.TimeLine);
					if (operation.IsValid && operation.Success)
					{
						_003Casset_003E5__3 = operation.GetAsset<T>();
						awaiter = TimelineLoadMgr.WaitGMLoadDelayAsync().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0196;
					}
					result = null;
					goto end_IL_0007;
				}
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0196;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_025a;
				case 2:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_025a:
					result2 = awaiter2.GetResult();
					_003CloadedAsset_003E5__2 = result2;
					if (!(_003CloadedAsset_003E5__2 == null))
					{
						awaiter = TimelineLoadMgr.WaitGMLoadDelayAsync().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						break;
					}
					result = null;
					goto end_IL_0007;
					IL_0196:
					awaiter.GetResult();
					result = _003Casset_003E5__3;
					goto end_IL_0007;
				}
				awaiter.GetResult();
				result = _003CloadedAsset_003E5__2;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CloadedAsset_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CloadedAsset_003E5__2 = null;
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
	private struct _003CRequest_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LoadPipelineResult> _003C_003Et__builder;

		public TimelineAssetLoadPipeline _003C_003E4__this;

		public string timelineAssetKey;

		public bool isAsync;

		private UniTask<LoadPipelineResult>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TimelineAssetLoadPipeline timelineAssetLoadPipeline = _003C_003E4__this;
			LoadPipelineResult result;
			try
			{
				UniTask<LoadPipelineResult>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				}
				if (!timelineAssetLoadPipeline.m_disposed && !string.IsNullOrEmpty(timelineAssetKey) && !string.IsNullOrEmpty(timelineAssetLoadPipeline.m_loaderTimelineName))
				{
					TimelineStateLoadNodeRuntime orCreateNode = timelineAssetLoadPipeline.GetOrCreateNode(timelineAssetKey);
					awaiter = timelineAssetLoadPipeline.LoadNodeOnDemand(orCreateNode, isAsync).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00aa;
				}
				result = LoadPipelineResult.Fail();
				goto end_IL_000e;
				IL_00aa:
				result = awaiter.GetResult();
				end_IL_000e:;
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

	private const string MobilePlatformFolder = "mobile";

	private const string PcPlatformFolder = "pc";

	private readonly Dictionary<string, TimelineStateLoadNodeRuntime> m_nodes = new Dictionary<string, TimelineStateLoadNodeRuntime>();

	private string m_loaderTimelineName;

	private bool m_disposed;

	[AsyncStateMachine(typeof(_003CLoadAndInstantiateAsync_003Ed__11))]
	public UniTask<LoadPipelineResult> LoadAndInstantiateAsync(AssetLoadDataOption option)
	{
		_003CLoadAndInstantiateAsync_003Ed__11 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<LoadPipelineResult>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.option = option;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			m_disposed = true;
			ClearAll();
			m_loaderTimelineName = null;
		}
	}

	public bool CheckTimelineLoadedByLoader(string key)
	{
		if (m_nodes.TryGetValue(key, out var value))
		{
			return value.Phase == NodePhase.Loaded;
		}
		return false;
	}

	public bool TryGetLoadedResult(string key, out LoadPipelineResult result)
	{
		if (m_nodes.TryGetValue(key, out var value) && value.Phase == NodePhase.Loaded)
		{
			result = BuildSuccessResult(value);
			return true;
		}
		result = null;
		return false;
	}

	public void PreloadKeysByLoader(IEnumerable<string> keys)
	{
		if (keys == null)
		{
			return;
		}
		foreach (string key in keys)
		{
			Request(key, isAsync: true).Forget();
		}
	}

	public void PreloadKeyByLoader(string key)
	{
		if (!string.IsNullOrEmpty(key))
		{
			Request(key, isAsync: true).Forget();
		}
	}

	public static TimelineAssetResources GetTimelineAssetResources(LoadPipelineResult result)
	{
		if (result == null)
		{
			return default;
		}
		return new TimelineAssetResources
		{
			TimelineAsset = (result.GetAsset() as TimelineAsset),
			AddonPrefab = (result.GetAsset(1) as GameObject),
			PlatformAddonPrefab = (result.GetAsset(2) as GameObject)
		};
	}

	[AsyncStateMachine(typeof(_003CRequest_003Ed__18))]
	private UniTask<LoadPipelineResult> Request(string timelineAssetKey, bool isAsync)
	{
		_003CRequest_003Ed__18 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<LoadPipelineResult>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.timelineAssetKey = timelineAssetKey;
		stateMachine.isAsync = isAsync;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private TimelineStateLoadNodeRuntime GetOrCreateNode(string key)
	{
		if (m_nodes.TryGetValue(key, out var value))
		{
			return value;
		}
		string text = TimelineStateMachine.BuildClipFilePath(m_loaderTimelineName, key);
		string addonPrefabPath = null;
		if (!string.IsNullOrEmpty(text) && TimelineRootFactory.TryResolveAddonPrefabPathFromPlayable(text, out addonPrefabPath) && !AzurAssets.CheckLocationValid(addonPrefabPath))
		{
			addonPrefabPath = null;
		}
		string platformPrefabPath = ResolvePlatformAddonPrefabPath(addonPrefabPath);
		value = new TimelineStateLoadNodeRuntime
		{
			Key = key,
			PlayablePath = text,
			PrefabPath = addonPrefabPath,
			PlatformPrefabPath = platformPrefabPath
		};
		m_nodes.set_Item(key, value);
		return value;
	}

	private UniTask<LoadPipelineResult> LoadNodeOnDemand(TimelineStateLoadNodeRuntime node, bool isAsync)
	{
		if (node.Phase == NodePhase.Loaded)
		{
			TimelineLoadMgr.ProfilerResName(node.Key);
			try
			{
				return UniTask.FromResult(BuildSuccessResult(node));
			}
			finally
			{
			}
		}
		if ((node.Phase == NodePhase.Loading) & isAsync)
		{
			return node.LoadingTask;
		}
		return LoadNode(node, isAsync, isPreload: false);
	}

	[AsyncStateMachine(typeof(_003CLoadNode_003Ed__21))]
	private UniTask<LoadPipelineResult> LoadNode(TimelineStateLoadNodeRuntime node, bool isAsync, bool isPreload)
	{
		_003CLoadNode_003Ed__21 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<LoadPipelineResult>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.node = node;
		stateMachine.isAsync = isAsync;
		stateMachine.isPreload = isPreload;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static void ApplyPlatformTrackFilter(TimelineAsset timelineAsset)
	{
		if (timelineAsset == null)
		{
			return;
		}
		foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
		{
			if (!(rootTrack is GroupTrack groupTrack) || !IsPlatformEffectContainer(groupTrack.name))
			{
				continue;
			}
			foreach (TrackAsset childTrack in groupTrack.GetChildTracks())
			{
				if (childTrack is GroupTrack groupTrack2)
				{
					string a = NormalizePlatformName(groupTrack2.name);
					if (string.Equals(a, "pc", StringComparison.OrdinalIgnoreCase))
					{
						groupTrack2.muted = AppConfigManager.IsMobilePlatformForUI;
					}
					else if (string.Equals(a, "mobile", StringComparison.OrdinalIgnoreCase))
					{
						groupTrack2.muted = !AppConfigManager.IsMobilePlatformForUI;
					}
				}
			}
		}
	}

	private static bool IsPlatformEffectContainer(string name)
	{
		string a = NormalizePlatformName(name);
		if (!string.Equals(a, "effect", StringComparison.OrdinalIgnoreCase) && !string.Equals(a, "vfx", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(a, "effcet", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static string NormalizePlatformName(string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			return name.Trim().Trim('[', ']').Trim();
		}
		return string.Empty;
	}

	private void BeginNodeLoad(TimelineStateLoadNodeRuntime node, bool isPreload)
	{
		node.LoadVersion++;
		node.Phase = NodePhase.Loading;
		node.ActivePerf = new ChunkLoadPerfMarkers
		{
			IsPreload = isPreload
		};
		if (!isPreload)
		{
			node.LoadingTask = (node.TaskSource = new UniTaskCompletionSource<LoadPipelineResult>()).Task;
		}
	}

	[AsyncStateMachine(typeof(_003CLoadResource_003Ed__26<>))]
	private UniTask<T> LoadResource<T>(TimelineStateLoadNodeRuntime node, string path, EAssetOperationModule module, bool isAsync, TimelineResourceType resourceType) where T : UnityEngine.Object
	{
		_003CLoadResource_003Ed__26<T> stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		stateMachine.node = node;
		stateMachine.path = path;
		stateMachine.module = module;
		stateMachine.isAsync = isAsync;
		stateMachine.resourceType = resourceType;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private LoadPipelineResult FinalizeNodeLoad(TimelineStateLoadNodeRuntime node, bool hasError)
	{
		TimelineLoadMgr.ProfilerResName(node.Key);
		try
		{
			if (hasError || !node.PlayableAsyncOp.IsValid || !node.PlayableAsyncOp.Success)
			{
				node.Phase = NodePhase.Failed;
				DisposeNodeOperations(node);
				DestroyClonedAssets(node);
				LogChunkLoadPerfFinished(node, success: false);
				UniTaskCompletionSource<LoadPipelineResult> taskSource = node.TaskSource;
				node.TaskSource = null;
				taskSource?.TrySetResult(LoadPipelineResult.Fail());
				return null;
			}
			LogChunkLoadPerfFinished(node, success: true);
			LoadPipelineResult result = BuildSuccessResult(node);
			node.Phase = NodePhase.Loaded;
			UniTaskCompletionSource<LoadPipelineResult> taskSource2 = node.TaskSource;
			node.TaskSource = null;
			taskSource2?.TrySetResult(result);
			return result;
		}
		finally
		{
		}
	}

	public void StopAsyncLoad(string key)
	{
		if (m_nodes.TryGetValue(key, out var value))
		{
			StopAsyncLoad(value);
		}
	}

	private void StopAsyncLoad(TimelineStateLoadNodeRuntime node)
	{
		if (node.Phase == NodePhase.Loading || node.PlayableAsyncOp.IsValid || node.PrefabAsyncOp.IsValid || node.PlatformPrefabAsyncOp.IsValid)
		{
			node.LoadVersion++;
			node.ActivePerf = null;
			DisposeNodeOperations(node);
			DestroyClonedAssets(node);
			node.Phase = NodePhase.NotLoaded;
			UniTaskCompletionSource<LoadPipelineResult> taskSource = node.TaskSource;
			node.TaskSource = null;
			node.LoadingTask = default;
			taskSource?.TrySetResult(LoadPipelineResult.Fail());
		}
	}

	private void ReleaseNode(TimelineStateLoadNodeRuntime node)
	{
		if (node != null)
		{
			StopAsyncLoad(node);
			DestroyClonedAssets(node);
			DisposeNodeOperations(node);
			node.Phase = NodePhase.NotLoaded;
		}
	}

	public void ReleaseNode(string key)
	{
		if (m_nodes.TryGetValue(key, out var value))
		{
			ReleaseNode(value);
		}
	}

	private void ClearAll()
	{
		foreach (TimelineStateLoadNodeRuntime value in m_nodes.Values)
		{
			ReleaseNode(value);
		}
		m_nodes.Clear();
	}

	private static void DestroyClonedAssets(TimelineStateLoadNodeRuntime node)
	{
		if (node.CopiedTimelineAsset != null)
		{
			UnityEngine.Object.Destroy(node.CopiedTimelineAsset);
			node.CopiedTimelineAsset = null;
		}
		if (node.ClonedSubAssets == null)
		{
			return;
		}
		foreach (UnityEngine.Object clonedSubAsset in node.ClonedSubAssets)
		{
			if (clonedSubAsset != null)
			{
				AssetManager.Instance.DestroyNewAsset(clonedSubAsset);
			}
		}
		node.ClonedSubAssets.Clear();
		node.ClonedSubAssets = null;
	}

	private static LoadPipelineResult BuildSuccessResult(TimelineStateLoadNodeRuntime node)
	{
		GameObject loadedPrefab = GetLoadedPrefab(node.PrefabAsyncOp);
		GameObject loadedPrefab2 = GetLoadedPrefab(node.PlatformPrefabAsyncOp);
		return LoadPipelineResult.Loaded(node.CopiedTimelineAsset, loadedPrefab, loadedPrefab2);
	}

	private string ResolvePlatformAddonPrefabPath(string addonPrefabPath)
	{
		if (string.IsNullOrEmpty(addonPrefabPath))
		{
			return null;
		}
		int num = addonPrefabPath.LastIndexOf('/');
		string text = ((num >= 0) ? addonPrefabPath.Substring(num + 1) : addonPrefabPath);
		string text2 = (AppConfigManager.IsMobilePlatformForUI ? "mobile" : "pc");
		string text3 = m_loaderTimelineName + "/" + text2 + "/" + text;
		if (!AzurAssets.CheckLocationValid(text3))
		{
			return null;
		}
		return text3;
	}

	private async UniTask LoadPlatformAddonPrefabIfNeeded(TimelineStateLoadNodeRuntime node, bool isAsync, int version)
	{
		if (IsOperationLoaded(node.PrefabAsyncOp) && !string.IsNullOrEmpty(node.PlatformPrefabPath))
		{
			await LoadResource<GameObject>(node, node.PlatformPrefabPath, EAssetOperationModule.UI, isAsync, TimelineResourceType.PlatformAddonPrefab);
			if (!m_disposed && version == node.LoadVersion && !IsOperationLoaded(node.PlatformPrefabAsyncOp))
			{
				DisposeOperation(ref node.PlatformPrefabAsyncOp);
			}
		}
	}

	private static void StoreResourceOperation(TimelineStateLoadNodeRuntime node, TimelineResourceType resourceType, AssetOperation operation, long elapsedMilliseconds)
	{
		switch (resourceType)
		{
		case TimelineResourceType.Playable:
			node.PlayableAsyncOp = operation;
			node.ActivePerf.PlayableLoadElapsedMs = elapsedMilliseconds;
			break;
		case TimelineResourceType.AddonPrefab:
			node.PrefabAsyncOp = operation;
			node.ActivePerf.PrefabLoadElapsedMs = elapsedMilliseconds;
			break;
		case TimelineResourceType.PlatformAddonPrefab:
			node.PlatformPrefabAsyncOp = operation;
			break;
		}
	}

	private static void DisposeNodeOperations(TimelineStateLoadNodeRuntime node)
	{
		DisposeOperation(ref node.PlayableAsyncOp);
		DisposeOperation(ref node.PrefabAsyncOp);
		DisposeOperation(ref node.PlatformPrefabAsyncOp);
	}

	private static void DisposeOperation(ref AssetOperation operation)
	{
		if (operation.IsValid)
		{
			operation.Dispose(0f);
		}
		operation = default;
	}

	private static bool IsOperationLoaded(AssetOperation operation)
	{
		if (operation.IsValid)
		{
			return operation.Success;
		}
		return false;
	}

	private static GameObject GetLoadedPrefab(AssetOperation operation)
	{
		if (!operation.IsValid)
		{
			return null;
		}
		return operation.GetAsset<GameObject>();
	}

	private static void InstantiateTimelineSubAssets(TimelineAsset timelineAsset, List<UnityEngine.Object> newObjs)
	{
		if (!(timelineAsset == null))
		{
			TimelineUtility.InstantiateSubAssets(timelineAsset, new Type[1] { typeof(AvatarAnimationTrack) }, null, newObjs);
		}
	}

	private static void LogChunkLoadPerfFinished(TimelineStateLoadNodeRuntime node, bool success)
	{
		ChunkLoadPerfMarkers activePerf = node.ActivePerf;
		if (activePerf != null)
		{
			activePerf.SwTotal.Stop();
			long elapsedMilliseconds = activePerf.SwTotal.ElapsedMilliseconds;
			string arg = (activePerf.IsPreload ? "[预载]" : string.Empty);
			long arg2 = ((activePerf.PlayableLoadElapsedMs >= 0) ? activePerf.PlayableLoadElapsedMs : 0);
			long instantiateSubAssetsMs = activePerf.InstantiateSubAssetsMs;
			bool flag = !string.IsNullOrEmpty(node.PrefabPath);
			string arg3;
			if (flag)
			{
				arg3 = ((activePerf.PrefabLoadElapsedMs >= 0) ? activePerf.PrefabLoadElapsedMs.ToString() : "-");
			}
			else
			{
				arg3 = "-";
			}
			if (success)
			{
				MJLog.LogImportant("[角色性能] timeline chunk 加载/实例化{0} playable加载: {1} ms, 子资源实例化: {2} ms, addonPrefab加载: {3} ms, 总耗时: {4} ms | chunkKey={5} playablePath={6} addonPrefabPath={7}", arg, arg2, instantiateSubAssetsMs, arg3, elapsedMilliseconds, node.Key, node.PlayablePath, flag ? node.PrefabPath : "(无)", ELogModule.TimeLine);
			}
			node.ActivePerf = null;
		}
	}
}
