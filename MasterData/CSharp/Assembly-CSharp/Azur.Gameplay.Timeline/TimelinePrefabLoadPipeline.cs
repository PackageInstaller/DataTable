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
using UnityEngine;

namespace Azur.Gameplay.Timeline;

public sealed class TimelinePrefabLoadPipeline : ILoadPipeline
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAndInstantiateAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LoadPipelineResult> _003C_003Et__builder;

		public AssetLoadDataOption option;

		public TimelinePrefabLoadPipeline _003C_003E4__this;

		private int _003Cseq_003E5__2;

		private Stopwatch _003Csw_003E5__3;

		private AssetOperation _003CbaseOperation_003E5__4;

		private UniTask<AssetOperation>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TimelinePrefabLoadPipeline timelinePrefabLoadPipeline = _003C_003E4__this;
			LoadPipelineResult result;
			try
			{
				UniTask<AssetOperation>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0166;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0234;
				}
				if (option == null || string.IsNullOrEmpty(option.AssetPath))
				{
					result = LoadPipelineResult.Fail();
				}
				else
				{
					timelinePrefabLoadPipeline.ApplyTimelineWeaponSkinFromRequest(option);
					TimelineLoadMgr.ProfilerResName(option.AssetPath);
					GameObject timelinePrefab = timelinePrefabLoadPipeline.m_timelineRootFactory.GetTimelinePrefab(option.AssetPath);
					if (timelinePrefab != null)
					{
						timelinePrefabLoadPipeline.m_timelinePrefabLoadSeq++;
						try
						{
							result = LoadPipelineResult.Loaded(timelinePrefab);
						}
						finally
						{
							_ = 0;
						}
					}
					else
					{
						_003Cseq_003E5__2 = ++timelinePrefabLoadPipeline.m_timelinePrefabLoadSeq;
						_003Csw_003E5__3 = Stopwatch.StartNew();
						string text = ResolveBasePrefabPath(option.AssetPath);
						if (!string.IsNullOrEmpty(text))
						{
							awaiter = LoadPrefabOperationAsync(text).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0166;
						}
						MJLog.LogError("[TimelinePrefabLoadPipeline] timeline prefab missing: {0}", option.AssetPath, ELogModule.TimeLine);
						result = LoadPipelineResult.Fail();
					}
				}
				goto end_IL_000e;
				IL_0166:
				AssetOperation result2 = awaiter.GetResult();
				_003CbaseOperation_003E5__4 = result2;
				AssetOperation assetOperation;
				if (_003Cseq_003E5__2 == timelinePrefabLoadPipeline.m_timelinePrefabLoadSeq && _003CbaseOperation_003E5__4.Success)
				{
					assetOperation = default;
					string platformBasePrefabPath = GetPlatformBasePrefabPath(option.AssetPath);
					if (AzurAssets.CheckLocationValid(platformBasePrefabPath))
					{
						awaiter = LoadPrefabOperationAsync(platformBasePrefabPath).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0234;
					}
					goto IL_025a;
				}
				DisposePrefabOperations(_003CbaseOperation_003E5__4, default);
				result = LoadPipelineResult.Fail();
				goto end_IL_000e;
				IL_0234:
				assetOperation = awaiter.GetResult();
				if (!assetOperation.Success)
				{
					assetOperation.Dispose(0f);
					assetOperation = default;
				}
				goto IL_025a;
				IL_025a:
				if (_003Cseq_003E5__2 != timelinePrefabLoadPipeline.m_timelinePrefabLoadSeq)
				{
					DisposePrefabOperations(_003CbaseOperation_003E5__4, assetOperation);
					result = LoadPipelineResult.Fail();
				}
				else
				{
					GameObject gameObject;
					try
					{
						gameObject = timelinePrefabLoadPipeline.m_timelineRootFactory.InstantiateTimelinePrefab(option.AssetPath, _003CbaseOperation_003E5__4.GetAsset<GameObject>(), assetOperation.GetAsset<GameObject>(), option.Root);
					}
					finally
					{
						_ = 0;
					}
					if (gameObject == null)
					{
						DisposePrefabOperations(_003CbaseOperation_003E5__4, assetOperation);
						result = LoadPipelineResult.Fail();
					}
					else
					{
						timelinePrefabLoadPipeline.m_basePrefabOperations.set_Item(option.AssetPath, _003CbaseOperation_003E5__4);
						if (assetOperation.IsValid)
						{
							timelinePrefabLoadPipeline.m_platformBasePrefabOperations.set_Item(option.AssetPath, assetOperation);
						}
						_003Csw_003E5__3.Stop();
						MJLog.LogImportant("[角色性能] timeline base prefab 加载/实例化 加载耗时: {0} ms", _003Csw_003E5__3.ElapsedMilliseconds, ELogModule.TimeLine);
						timelinePrefabLoadPipeline.m_timelineRootFactory.SetAssetsActive(isActive: false);
						result = LoadPipelineResult.Loaded(gameObject);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csw_003E5__3 = null;
				_003CbaseOperation_003E5__4 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csw_003E5__3 = null;
			_003CbaseOperation_003E5__4 = default;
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

	private const string BasePrefabFileName = "pre_ui_timelineAsset_Base.prefab";

	private const string NonSplitPrefabFileName = "pre_ui_timelineAsset.prefab";

	private const string MobilePlatformFolder = "mobile";

	private const string PcPlatformFolder = "pc";

	private readonly TimelineRootFactory m_timelineRootFactory = new TimelineRootFactory();

	private readonly Dictionary<string, AssetOperation> m_basePrefabOperations = new Dictionary<string, AssetOperation>();

	private readonly Dictionary<string, AssetOperation> m_platformBasePrefabOperations = new Dictionary<string, AssetOperation>();

	private int m_timelinePrefabLoadSeq;

	public TimelineRootFactory RootFactory => m_timelineRootFactory;

	private void ApplyTimelineWeaponSkinFromRequest(AssetLoadDataOption option)
	{
		if (option != null)
		{
			m_timelineRootFactory.SetWeaponSkinId(option.TimelineWeaponSkinId);
		}
	}

	public void SetWeaponSkinAndRefreshInstances(int skinId)
	{
		m_timelineRootFactory.SetWeaponSkinId(skinId);
		m_timelineRootFactory.RefreshWeaponSlotsForSkinChange();
	}

	[AsyncStateMachine(typeof(_003CLoadAndInstantiateAsync_003Ed__12))]
	public UniTask<LoadPipelineResult> LoadAndInstantiateAsync(AssetLoadDataOption option)
	{
		_003CLoadAndInstantiateAsync_003Ed__12 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<LoadPipelineResult>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.option = option;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Dispose()
	{
		m_timelinePrefabLoadSeq++;
		m_timelineRootFactory.m_timelineStopHandle = null;
		ClearTimelinePrefabCacheExcept(null);
		m_timelineRootFactory.Dispose();
	}

	public void ClearTimelinePrefabCacheExcept(string keepTimelineName)
	{
		m_timelineRootFactory.ClearTimelinePrefabCacheExcept(keepTimelineName);
		DisposePrefabOperationsExcept(m_basePrefabOperations, keepTimelineName);
		DisposePrefabOperationsExcept(m_platformBasePrefabOperations, keepTimelineName);
	}

	private static string ResolveBasePrefabPath(string timelineName)
	{
		string text = timelineName + "/pre_ui_timelineAsset_Base.prefab";
		if (AzurAssets.CheckLocationValid(text))
		{
			return text;
		}
		string text2 = timelineName + "/pre_ui_timelineAsset.prefab";
		if (!AzurAssets.CheckLocationValid(text2))
		{
			return null;
		}
		return text2;
	}

	private static string GetPlatformBasePrefabPath(string timelineName)
	{
		return timelineName + "/" + GetPlatformFolder() + "/pre_ui_timelineAsset_Base.prefab";
	}

	private static string GetPlatformFolder()
	{
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			return "pc";
		}
		return "mobile";
	}

	private static UniTask<AssetOperation> LoadPrefabOperationAsync(string prefabPath)
	{
		UniTaskCompletionSource<AssetOperation> source = new UniTaskCompletionSource<AssetOperation>();
		MJLog.LogImportant("[SwitchTrace] Timeline prefab resource begin: Path={0}", prefabPath, ELogModule.TimeLine);
		AssetManager.Instance.LoadAssetAsync<GameObject>(prefabPath, EAssetOperationModule.UI, (AssetOperation handle) =>
		{
			MJLog.LogImportant("[SwitchTrace] Timeline prefab resource completed: Path={0}, Success={1}", prefabPath, handle.IsValid && handle.Success, ELogModule.TimeLine);
			source.TrySetResult(handle);
		}, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
		return source.Task;
	}

	private static void DisposePrefabOperationsExcept(Dictionary<string, AssetOperation> operations, string keepTimelineName)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, AssetOperation> operation in operations)
		{
			if (string.IsNullOrEmpty(keepTimelineName) || !(operation.Key == keepTimelineName))
			{
				operation.Value.Dispose(0f);
				list.Add(operation.Key);
			}
		}
		foreach (string item in list)
		{
			operations.Remove(item);
		}
	}

	private static void DisposePrefabOperations(AssetOperation baseOperation, AssetOperation platformBaseOperation)
	{
		baseOperation.Dispose(0f);
		platformBaseOperation.Dispose(0f);
	}
}
