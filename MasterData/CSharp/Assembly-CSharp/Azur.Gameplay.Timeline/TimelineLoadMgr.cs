using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Asset.GO;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Azur.Gameplay.Timeline;

public class TimelineLoadMgr
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunSingleLoadAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LoadPipelineResult> _003C_003Et__builder;

		public AssetLoadDataOption option;

		public TimelineLoadMgr _003C_003E4__this;

		private ILoadPipeline _003CbasePipeline_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<LoadPipelineResult>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TimelineLoadMgr timelineLoadMgr = _003C_003E4__this;
			LoadPipelineResult result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				}
				UniTask<LoadPipelineResult>.Awaiter awaiter2;
				if (num == 1)
				{
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012a;
				}
				if (option == null)
				{
					result = LoadPipelineResult.Fail();
				}
				else
				{
					_003CbasePipeline_003E5__2 = timelineLoadMgr.GetLoadPipeline(option.AssetType);
					if (_003CbasePipeline_003E5__2 != null)
					{
						option.Root = timelineLoadMgr.m_root;
						awaiter = WaitGMLoadDelayAsync().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00c0;
					}
					result = LoadPipelineResult.Fail();
				}
				goto end_IL_000e;
				IL_012a:
				result = awaiter2.GetResult();
				goto end_IL_000e;
				IL_00c0:
				awaiter.GetResult();
				awaiter2 = _003CbasePipeline_003E5__2.LoadAndInstantiateAsync(option).GetAwaiter();
				if (!awaiter2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = awaiter2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
				goto IL_012a;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbasePipeline_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbasePipeline_003E5__2 = null;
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

	private const int MaxProfilerNameLength = 40;

	private const string TimelineLoaderName = "TimelineLoader";

	private static GOLoader s_timelineLoader;

	private static readonly Dictionary<object, TimelineLoadMgr> s_runtimeMap = new Dictionary<object, TimelineLoadMgr>();

	private GameObject m_root;

	private readonly Dictionary<EAssetType, ILoadPipeline> assetType2Pipeline = new Dictionary<EAssetType, ILoadPipeline>();

	private readonly Dictionary<EAssetType, int> m_loadingPipelineRefCount = new Dictionary<EAssetType, int>();

	private readonly HashSet<EAssetType> m_scratchFlowAssetTypes = new HashSet<EAssetType>();

	private bool m_timelineAssetsActive;

	public static GOLoader TimelineLoader => GetTimelineLoader(ref s_timelineLoader, "TimelineLoader");

	public ActorLoadPipeline ActorPipe => GetLoadPipeline(EAssetType.Actor) as ActorLoadPipeline;

	public TimelinePrefabLoadPipeline TimelinePrefabPipe => GetLoadPipeline(EAssetType.TimelinePrefab) as TimelinePrefabLoadPipeline;

	public TimelineAssetLoadPipeline TimelineAssetPipe => GetLoadPipeline(EAssetType.TimelineAsset) as TimelineAssetLoadPipeline;

	public SceneLoadPipeline ScenePipe => GetLoadPipeline(EAssetType.Scene) as SceneLoadPipeline;

	private static GOLoader GetTimelineLoader(ref GOLoader loader, string loaderName)
	{
		if (loader == null || loader.isDispose)
		{
			bool flag = DeviceGradeHelper.IsLowMemoryDevice();
			loader = PrefabManager.Instance.GetLoader(loaderName);
			loader.UpdateSetting(GOLoaderSetting.Get((!flag) ? 6 : 0, (!flag) ? 6 : 0, (!flag) ? 1 : 0, 0, flag ? 0f : 20f, flag ? 0f : 5f));
		}
		return loader;
	}

	public static string ProfilerResName(string pathOrId)
	{
		if (string.IsNullOrEmpty(pathOrId))
		{
			return "-";
		}
		string text = pathOrId.Trim().Replace('\\', '/');
		int num = text.LastIndexOf('/');
		string text2 = ((num >= 0 && num < text.Length - 1) ? text.Substring(num + 1) : text);
		int num2 = text2.LastIndexOf('.');
		if (num2 > 0 && num2 < text2.Length - 1)
		{
			text2 = text2.Substring(0, num2);
		}
		if (text2.Length > 40)
		{
			text2 = text2.Substring(0, 40);
		}
		if (!string.IsNullOrEmpty(text2))
		{
			return text2;
		}
		return "-";
	}

	public static TimelineLoadMgr Get(object owner)
	{
		if (owner == null)
		{
			return null;
		}
		s_runtimeMap.TryGetValue(owner, out var value);
		return value;
	}

	public static TimelineLoadMgr GetOrCreate(object owner)
	{
		if (owner == null)
		{
			return null;
		}
		if (!s_runtimeMap.TryGetValue(owner, out var value) || value == null)
		{
			value = new TimelineLoadMgr();
			s_runtimeMap.set_Item(owner, value);
		}
		return value;
	}

	public static void Dispose(object owner)
	{
		TimelineLoadMgr timelineLoadMgr = Get(owner);
		if (timelineLoadMgr != null)
		{
			int count = timelineLoadMgr.assetType2Pipeline.Count;
			timelineLoadMgr.Dispose();
			s_runtimeMap.Remove(owner);
			MJLog.LogImportant("Timeline runtime dispose: Owner={0}, PipelineCount={1}", owner.GetType().Name, count, ELogModule.TimeLine);
		}
	}

	public static void GetAllRuntimeOwners(List<object> output)
	{
		output.Clear();
		foreach (KeyValuePair<object, TimelineLoadMgr> item in s_runtimeMap)
		{
			if (item.Value != null)
			{
				output.Add(item.Key);
			}
		}
	}

	public static AssetLoadFlowResultItem GetFlowResultByType(EAssetType assetType, List<AssetLoadFlowResultItem> results)
	{
		if (results != null)
		{
			for (int i = 0; i < results.Count; i++)
			{
				AssetLoadFlowResultItem assetLoadFlowResultItem = results.get_Item(i);
				if (assetLoadFlowResultItem != null && assetLoadFlowResultItem.AssetType == assetType)
				{
					return assetLoadFlowResultItem;
				}
			}
		}
		return null;
	}

	public static AssetLoadDataOption GetLoadDataByType(EAssetType assetType, List<AssetLoadDataOption> dataOptions)
	{
		if (dataOptions != null)
		{
			for (int i = 0; i < dataOptions.Count; i++)
			{
				AssetLoadDataOption assetLoadDataOption = dataOptions.get_Item(i);
				if (assetLoadDataOption != null && assetLoadDataOption.AssetType == assetType)
				{
					return assetLoadDataOption;
				}
			}
		}
		return null;
	}

	public static bool IsResourceLoadSuccessful(AssetLoadFlowResultItem loadFlowResult)
	{
		if (loadFlowResult == null || !loadFlowResult.Success)
		{
			return false;
		}
		LoadPipelineResult pipelineResult = loadFlowResult.PipelineResult;
		if (pipelineResult == null || !pipelineResult.Success)
		{
			return false;
		}
		if (pipelineResult.Assets != null)
		{
			return pipelineResult.Assets.Count > 0;
		}
		return false;
	}

	private TimelineLoadMgr(GameObject root = null)
	{
		if (root != null)
		{
			m_root = root;
		}
		else
		{
			m_root = new GameObject("[UI_Timeline]");
		}
		m_root.transform.position = UIManager.SceneLoadDefaultPosition;
	}

	public ILoadPipeline GetLoadPipeline(EAssetType assetType)
	{
		if (assetType2Pipeline.TryGetValue(assetType, out var value))
		{
			return value;
		}
		ILoadPipeline loadPipeline = CreatePipeline(assetType);
		assetType2Pipeline.set_Item(assetType, loadPipeline);
		return loadPipeline;
	}

	private static ILoadPipeline CreatePipeline(EAssetType assetType)
	{
		return assetType switch
		{
			EAssetType.Scene => (ILoadPipeline)new SceneLoadPipeline(), 
			EAssetType.Actor => new ActorLoadPipeline(), 
			EAssetType.TimelinePrefab => new TimelinePrefabLoadPipeline(), 
			EAssetType.TimelineAsset => new TimelineAssetLoadPipeline(), 
			_ => null, 
		};
	}

	public void SetTimelineAssetsActive(bool isActive, bool exceptCamera = false)
	{
		m_timelineAssetsActive = isActive;
		TimelinePrefabPipe.RootFactory.SetAssetsActive(isActive, exceptCamera);
	}

	public bool GetTimelineAssetsActive()
	{
		return m_timelineAssetsActive;
	}

	public void MergeTimelineAddon(string timelineAssetName, GameObject addonPrefab, GameObject platformAddonPrefab)
	{
		if (addonPrefab != null)
		{
			TimelinePrefabPipe.RootFactory.MergeAddonFromInstance(timelineAssetName, addonPrefab, platformAddonPrefab);
		}
	}

	public void ClearTimelinePrefabCacheExcept(string keepTimelineName)
	{
		TimelinePrefabPipe.ClearTimelinePrefabCacheExcept(keepTimelineName);
	}

	public void PlayTimelineAssetWithAddon(string timelineAssetKey, TimelineAsset timelineAsset, GameObject addonPrefab, GameObject platformAddonPrefab, Action<string, PlayableDirector> onDirectorStopped = null)
	{
		if (!(timelineAsset == null))
		{
			if (onDirectorStopped != null)
			{
				TimelinePrefabPipe.RootFactory.m_timelineStopHandle = onDirectorStopped;
			}
			List<ActorBindInfo> list = ActorPipe.GetAllHeroes();
			if (list == null)
			{
				list = new List<ActorBindInfo>();
			}
			TimelineRootFactory rootFactory = TimelinePrefabPipe.RootFactory;
			if (!string.IsNullOrEmpty(timelineAssetKey) && addonPrefab != null)
			{
				rootFactory.MergeAddonFromInstance(timelineAssetKey, addonPrefab, platformAddonPrefab);
			}
			rootFactory.SetAssetsActive(m_timelineAssetsActive);
			rootFactory.PlayTimelineAsset(timelineAsset, list);
		}
	}

	public string GetTimelineName()
	{
		return TimelinePrefabPipe.RootFactory.GetTimelineName();
	}

	private static void CollectDistinctAssetTypes(List<AssetLoadDataOption> data, HashSet<EAssetType> into)
	{
		into.Clear();
		if (data == null)
		{
			return;
		}
		for (int i = 0; i < data.Count; i++)
		{
			AssetLoadDataOption assetLoadDataOption = data.get_Item(i);
			if (assetLoadDataOption != null)
			{
				into.Add(assetLoadDataOption.AssetType);
			}
		}
	}

	private void BeginFlowLoadTracking(List<AssetLoadDataOption> data)
	{
		CollectDistinctAssetTypes(data, m_scratchFlowAssetTypes);
		foreach (EAssetType scratchFlowAssetType in m_scratchFlowAssetTypes)
		{
			int valueOrDefault = m_loadingPipelineRefCount.GetValueOrDefault(scratchFlowAssetType, 0);
			m_loadingPipelineRefCount.set_Item(scratchFlowAssetType, valueOrDefault + 1);
		}
	}

	private void EndFlowLoadTracking(List<AssetLoadDataOption> data)
	{
		CollectDistinctAssetTypes(data, m_scratchFlowAssetTypes);
		foreach (EAssetType scratchFlowAssetType in m_scratchFlowAssetTypes)
		{
			if (m_loadingPipelineRefCount.TryGetValue(scratchFlowAssetType, out var value))
			{
				value--;
				if (value <= 0)
				{
					m_loadingPipelineRefCount.Remove(scratchFlowAssetType);
				}
				else
				{
					m_loadingPipelineRefCount.set_Item(scratchFlowAssetType, value);
				}
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRunSingleLoadAsync_003Ed__40))]
	public UniTask<LoadPipelineResult> RunSingleLoadAsync(AssetLoadDataOption option)
	{
		_003CRunSingleLoadAsync_003Ed__40 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<LoadPipelineResult>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.option = option;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void AddFlow(List<AssetLoadDataOption> data, Action<int, List<AssetLoadFlowResultItem>> onCompleted = null)
	{
		if (data == null || data.Count == 0)
		{
			if (onCompleted != null)
			{
				onCompleted(-1, null);
			}
			return;
		}
		BeginFlowLoadTracking(data);
		AssetLoadFlowResultItem[] results = new AssetLoadFlowResultItem[data.Count];
		List<UniTask> list = new List<UniTask>();
		for (int i = 0; i < data.Count; i++)
		{
			AssetLoadDataOption assetLoadDataOption = data.get_Item(i);
			if (assetLoadDataOption == null)
			{
				results[i] = new AssetLoadFlowResultItem
				{
					DataIndex = i,
					Success = true
				};
			}
			else
			{
				int index = i;
				list.Add(RunLoadItemAsync(index, assetLoadDataOption, results));
			}
		}
		UniTask.WhenAll(list).ContinueWith(() =>
		{
			List<AssetLoadFlowResultItem> list2 = BuildFlowResultList(results);
			for (int j = 0; j < list2.Count; j++)
			{
				AssetLoadFlowResultItem assetLoadFlowResultItem = list2.get_Item(j);
				if (!assetLoadFlowResultItem.Success || assetLoadFlowResultItem.PipelineResult == null || !assetLoadFlowResultItem.PipelineResult.Success)
				{
					MJLog.LogError("[SwitchTrace] Flow resource failed: Index={0}, Type={1}", assetLoadFlowResultItem.DataIndex, assetLoadFlowResultItem.AssetType, ELogModule.TimeLine);
				}
			}
			MJLog.LogImportant("[SwitchTrace] Flow resources ready: Count={0}, IsLoading={1}", data.Count, IsLoading(), ELogModule.TimeLine);
			try
			{
				onCompleted?.Invoke(0, list2);
			}
			finally
			{
				EndFlowLoadTracking(data);
			}
		}).Forget();
	}

	private async UniTask RunLoadItemAsync(int index, AssetLoadDataOption option, AssetLoadFlowResultItem[] results)
	{
		AssetLoadFlowResultItem item = new AssetLoadFlowResultItem
		{
			DataIndex = index,
			AssetType = option.AssetType,
			Success = true
		};
		try
		{
			MJLog.LogImportant("[SwitchTrace] Flow resource begin: Root={0}, Index={1}, Type={2}, Path={3}, Hero={4}, Chunk={5}", (m_root != null) ? m_root.GetInstanceID() : 0, index, option.AssetType, option.AssetPath, option.heroConfigId, option.TimelineLoadChunkKey, ELogModule.TimeLine);
			ILoadPipeline basePipeline = GetLoadPipeline(option.AssetType);
			if (basePipeline == null)
			{
				item.PipelineResult = LoadPipelineResult.Fail();
				item.Success = false;
				results[index] = item;
				return;
			}
			option.Root = m_root;
			await WaitGMLoadDelayAsync();
			item.Success = (item.PipelineResult = await basePipeline.LoadAndInstantiateAsync(option)).Success;
		}
		catch (Exception arg)
		{
			MJLog.LogError("[TimelineLoadMgr] RunLoadItemAsync index={0} type={1} ex={2}", index, option.AssetType, arg, ELogModule.TimeLine);
			item.Success = false;
		}
		MJLog.LogImportant("[SwitchTrace] Flow resource completed: Root={0}, Index={1}, Type={2}, Path={3}, Success={4}", (m_root != null) ? m_root.GetInstanceID() : 0, index, option.AssetType, option.AssetPath, item.Success, ELogModule.TimeLine);
		results[index] = item;
	}

	public static UniTask WaitGMLoadDelayAsync()
	{
		return UniTask.CompletedTask;
	}

	private static List<AssetLoadFlowResultItem> BuildFlowResultList(AssetLoadFlowResultItem[] results)
	{
		List<AssetLoadFlowResultItem> list = new List<AssetLoadFlowResultItem>(results.Length);
		for (int i = 0; i < results.Length; i++)
		{
			AssetLoadFlowResultItem assetLoadFlowResultItem = results[i];
			if (assetLoadFlowResultItem == null)
			{
				assetLoadFlowResultItem = new AssetLoadFlowResultItem
				{
					DataIndex = i,
					Success = true
				};
			}
			list.Add(assetLoadFlowResultItem);
		}
		return list;
	}

	public bool CheckTimelineLoadedByLoader(string key)
	{
		return TimelineAssetPipe.CheckTimelineLoadedByLoader(key);
	}

	public void SetRootPosition(Vector3 position)
	{
		if (m_root != null)
		{
			m_root.transform.position = position;
		}
	}

	public void SetRootRotation(Quaternion rotation)
	{
		if (m_root != null)
		{
			m_root.transform.rotation = rotation;
		}
	}

	public bool IsLoading()
	{
		return m_loadingPipelineRefCount.Count > 0;
	}

	private void Dispose()
	{
		m_loadingPipelineRefCount.Clear();
		m_scratchFlowAssetTypes.Clear();
		m_timelineAssetsActive = false;
		foreach (KeyValuePair<EAssetType, ILoadPipeline> item in assetType2Pipeline)
		{
			item.Value.Dispose();
		}
		assetType2Pipeline.Clear();
		if (m_root != null)
		{
			UnityEngine.Object.DestroyImmediate(m_root);
		}
		m_root = null;
	}
}
