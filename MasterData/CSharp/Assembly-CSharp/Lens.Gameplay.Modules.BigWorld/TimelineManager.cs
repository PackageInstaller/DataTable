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
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using UnityEngine;
using UnityEngine.Playables;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class TimelineManager : Singleton<TimelineManager>
{
	public class TimelinePool
	{
		public delegate AssetOperation DGLoadAssetAsync(string path, Action<UnityEngine.Object, AssetOperation> obj, ExternalManager.ELoadMode mode, LoadPriority priority = LoadPriority.Low);

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCreateObj_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ITimeline> _003C_003Et__builder;

			public TimelinePool _003C_003E4__this;

			public CancellationToken? token;

			public bool isHighPriority;

			private UniTask<UnityEngine.Object>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				TimelinePool timelinePool = _003C_003E4__this;
				ITimeline result;
				try
				{
					GameObject gameObject;
					UniTask<UnityEngine.Object>.Awaiter awaiter;
					if (num != 0)
					{
						if (!Macro.ASYNC_INST_TIMELINE)
						{
							gameObject = AzurAssets.Instantiate(timelinePool.obj, isAsync: false, parent).Result;
							goto IL_00b6;
						}
						awaiter = ExternalManager.InstantiateAsync(timelinePool.obj, token, isHighPriority, parent).GetAwaiter();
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
					gameObject = awaiter.GetResult() as GameObject;
					goto IL_00b6;
					IL_00b6:
					GameObject o = gameObject;
					result = timelinePool.CreateObj(o);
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
		private struct _003CGet_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ITimeline> _003C_003Et__builder;

			public TimelinePool _003C_003E4__this;

			public CancellationToken? token;

			public bool isHighPriority;

			private UniTask<ITimeline>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				TimelinePool timelinePool = _003C_003E4__this;
				ITimeline result;
				try
				{
					UniTask<ITimeline>.Awaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00b2;
					}
					if (timelinePool.m_freeList.Count <= 0)
					{
						awaiter = timelinePool.CreateObj(token, isHighPriority).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00b2;
					}
					ITimeline timeline = timelinePool.m_freeList.get_Item(0);
					timelinePool.m_freeList.RemoveAt(0);
					timelinePool.usingList.Add(timeline);
					result = timeline;
					goto end_IL_000e;
					IL_00b2:
					ITimeline result2 = awaiter.GetResult();
					timelinePool.usingList.Add(result2);
					result = result2;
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

		public List<int> marks = new List<int>();

		public long index;

		public string path;

		public int storeCount;

		public EStreamLoadPriority prioprity;

		public GameObject obj;

		public float ResFreeTime;

		public List<ITimeline> m_freeList;

		public List<ITimeline> usingList;

		private AssetOperation m_handle;

		private bool isLoading;

		public DGLoadAssetAsync loadHandler;

		public Action OnStoreOverAction;

		public void Initialize(CancellationToken? token = null, bool isSync = false, LoadPriority priority = LoadPriority.Low)
		{
			m_freeList = new List<ITimeline>(storeCount);
			usingList = new List<ITimeline>(storeCount);
			if (loadHandler == null)
			{
				return;
			}
			isLoading = true;
			m_handle = loadHandler(path, null, (Macro.isForceSyncLoadAsset | isSync) ? ExternalManager.ELoadMode.Sync : ExternalManager.ELoadMode.Async, priority);
			m_handle.Completed += (AssetHandle handle) =>
			{
				UniTask.Void(async () =>
				{
					UnityEngine.Object obj = ((!m_handle.ReloadOperation) ? handle.AssetObject : m_handle.GetAsset<UnityEngine.Object>());
					if (obj == null)
					{
						this.obj = new GameObject(path);
						this.obj.AddComponent<PlayableDirector>();
					}
					else
					{
						this.obj = obj as GameObject;
					}
					isLoading = false;
					try
					{
						for (int i = 0; i < storeCount; i++)
						{
							ITimeline timeline = await CreateObj(token);
							m_freeList.Add(timeline);
							timeline.freeTime = Time.time + 20f;
						}
					}
					catch (OperationCanceledException)
					{
						storeCount = 0;
						OnStoreOverAction?.Invoke();
						OnStoreOverAction = null;
						throw;
					}
					catch (Exception ex2)
					{
						MJLog.LogError(ex2.ToString());
						throw;
					}
					OnStoreOverAction?.Invoke();
					OnStoreOverAction = null;
				});
			};
		}

		public ITimeline GetDebugExist()
		{
			if (usingList.Count > 0)
			{
				return usingList.get_Item(0);
			}
			if (m_freeList.Count > 0)
			{
				return m_freeList.get_Item(0);
			}
			return null;
		}

		[AsyncStateMachine(typeof(_003CGet_003Ed__16))]
		public UniTask<ITimeline> Get(CancellationToken? token = null, bool isHighPriority = false)
		{
			_003CGet_003Ed__16 stateMachine = default;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<ITimeline>.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.token = token;
			stateMachine.isHighPriority = isHighPriority;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		public void Free(ITimeline timeline)
		{
			if (!m_freeList.Contains(timeline))
			{
				timeline.freeTime = Time.time;
				usingList.Remove(timeline);
				m_freeList.Add(timeline);
				timeline.gameObject.transform.SetParent(parent);
			}
		}

		public void Break()
		{
			for (int i = 0; i < usingList.Count; i++)
			{
				if (usingList.get_Item(i).canBreak)
				{
					Free(usingList.get_Item(i));
					i--;
				}
			}
		}

		public void ManuelGc()
		{
			if (ResStrategyMgr.timeline.DontDelInstance)
			{
				return;
			}
			foreach (ITimeline free in m_freeList)
			{
				ExternalManager.Destroy(free.gameObject);
			}
			m_freeList.Clear();
		}

		public bool CanFree()
		{
			if (marks.Count > 0)
			{
				return false;
			}
			if (usingList.Count > 0)
			{
				return false;
			}
			if (isLoading)
			{
				return false;
			}
			return true;
		}

		public void Clear()
		{
			try
			{
				for (int i = 0; i < usingList.Count; i++)
				{
					ExternalManager.Destroy(usingList.get_Item(i).gameObject);
				}
				for (int j = 0; j < m_freeList.Count; j++)
				{
					ExternalManager.Destroy(m_freeList.get_Item(j).gameObject);
				}
				if (m_handle.IsValid)
				{
					m_handle.Dispose();
					m_handle = default;
				}
				this.obj = null;
				usingList.Clear();
				m_freeList.Clear();
				marks.Clear();
				ResFreeTime = 0f;
				index = 0L;
				path = string.Empty;
				storeCount = 0;
				OnStoreOverAction = null;
			}
			catch
			{
			}
		}

		public void Pause()
		{
			for (int i = 0; i < usingList.Count; i++)
			{
				usingList.get_Item(i).Pause();
			}
		}

		public void Resume()
		{
			for (int i = 0; i < usingList.Count; i++)
			{
				usingList.get_Item(i).Resume();
			}
		}

		[AsyncStateMachine(typeof(_003CCreateObj_003Ed__24))]
		private UniTask<ITimeline> CreateObj(CancellationToken? token = null, bool isHighPriority = false)
		{
			_003CCreateObj_003Ed__24 stateMachine = default;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<ITimeline>.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.token = token;
			stateMachine.isHighPriority = isHighPriority;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		private ITimeline CreateObj(GameObject o)
		{
			ITimeline timeline = o.GetComponent<TimelineControl>();
			if (timeline == null)
			{
				timeline = o.GetComponent<ITimeline>();
				if (timeline == null)
				{
					timeline = o.AddComponent<TimelineControl>();
				}
			}
			ITimeline timeline2 = timeline;
			timeline2.index = index;
			timeline2.Create();
			return timeline2;
		}

		public void Update(float deltaTime)
		{
			if (m_freeList.Count > 0 && !ResStrategyMgr.timeline.DontDelInstance)
			{
				ITimeline timeline = m_freeList.get_Item(0);
				if (Time.time - timeline.freeTime > ResStrategyMgr.timeline.modelCacheTime)
				{
					ExternalManager.Destroy(timeline.gameObject);
					m_freeList.RemoveAt(0);
				}
			}
			if (usingList.Count > 0)
			{
				ResFreeTime = 0f;
			}
			else if (marks.Count == 0 || prioprity < ResStrategyMgr.timeline.preloadPriority)
			{
				if (!(obj == null))
				{
					ResFreeTime += deltaTime;
				}
			}
			else
			{
				ResFreeTime = 0f;
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGet_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ITimeline> _003C_003Et__builder;

		public long index;

		public CancellationToken? token;

		public bool isHighPriority;

		private UniTask<ITimeline>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ITimeline result;
			try
			{
				UniTask<ITimeline>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ce;
				}
				Dictionary<long, TimelinePool>.Enumerator enumerator = Singleton<TimelineManager>.p_instance.m_dic.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.Value.Break();
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (Singleton<TimelineManager>.p_instance.m_dic.TryGetValue(index, out var value))
				{
					awaiter = value.Get(token, isHighPriority).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00ce;
				}
				result = null;
				goto end_IL_0007;
				IL_00ce:
				result = awaiter.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStoreNGet_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ITimeline> _003C_003Et__builder;

		public string path;

		public CancellationToken? token;

		private TimelineStoreData _003CtimelineData_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<ITimeline>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ITimeline result;
			try
			{
				UniTask<ITimeline>.Awaiter awaiter;
				UniTask.Awaiter awaiter2;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0188;
					}
					_003CtimelineData_003E5__2 = new TimelineStoreData
					{
						path = path,
						index = path.GetHashCode(),
						count = 1,
						priority = EStreamLoadPriority.PriorityLow
					};
					bool isFinished = false;
					_StoreOne(_003CtimelineData_003E5__2, () =>
					{
						isFinished = true;
					}, token, !Macro.ASYNC_LOAD_TIMELINE);
					if (isFinished)
					{
						goto IL_011f;
					}
					awaiter2 = UniTask.WaitUntil(() => isFinished, PlayerLoopTiming.Update, token ?? CancellationToken.None).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
				}
				else
				{
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter2.GetResult();
				goto IL_011f;
				IL_011f:
				awaiter = Get(_003CtimelineData_003E5__2.index, token).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_0188;
				IL_0188:
				result = awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtimelineData_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtimelineData_003E5__2 = default;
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

	private Dictionary<long, TimelinePool> m_dic = new Dictionary<long, TimelinePool>();

	private List<long> m_waitDelete = new List<long>();

	public TimelinePool.DGLoadAssetAsync loadHandler;

	private LiteTimer timer = new LiteTimer();

	public static Transform parent { get; private set; }

	public override void Initialize(Options options = null)
	{
		parent = new GameObject("[TimelineManager]").transform;
		parent.gameObject.SetActive(value: false);
		base.Initialize(options);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		foreach (KeyValuePair<long, TimelinePool> item in m_dic)
		{
			item.Value.Clear();
		}
		m_dic.Clear();
		m_waitDelete.Clear();
	}

	public override void Update()
	{
		timer.Update(TimeManager.globalTimeAsDouble);
		foreach (KeyValuePair<long, TimelinePool> item in Singleton<TimelineManager>.p_instance.m_dic)
		{
			item.Value.Update(timer.deltaTime);
		}
		m_waitDelete.Clear();
		foreach (KeyValuePair<long, TimelinePool> item2 in m_dic)
		{
			if (item2.Value.ResFreeTime > ResStrategyMgr.timeline.resCacheTIme)
			{
				m_waitDelete.Add(item2.Key);
			}
		}
		foreach (long item3 in m_waitDelete)
		{
			m_dic.get_Item(item3).Clear();
			m_dic.Remove(item3);
		}
		base.Update();
	}

	public override void LateUpdate()
	{
		base.LateUpdate();
	}

	public static void ManualUpdate()
	{
		Singleton<TimelineManager>.p_instance?.Update();
		Singleton<TimelineManager>.p_instance?.LateUpdate();
	}

	public void ManualGC()
	{
		m_waitDelete.Clear();
		foreach (KeyValuePair<long, TimelinePool> item in m_dic)
		{
			item.Value.ManuelGc();
			if (item.Value.CanFree())
			{
				m_waitDelete.Add(item.Key);
			}
		}
		foreach (long item2 in m_waitDelete)
		{
			m_dic.get_Item(item2).Clear();
			m_dic.Remove(item2);
		}
	}

	public override void Reset()
	{
		foreach (KeyValuePair<long, TimelinePool> item in m_dic)
		{
			item.Value.Clear();
		}
		m_dic.Clear();
		m_waitDelete.Clear();
	}

	public new void Dispose()
	{
		if (parent != null)
		{
			ExternalManager.Destroy(parent.gameObject);
		}
		parent = null;
		Singleton<TimelineManager>.p_instance = null;
	}

	public void SetParent(bool show)
	{
		parent.gameObject.SetActive(show);
	}

	public void Pause()
	{
		foreach (KeyValuePair<long, TimelinePool> item in m_dic)
		{
			item.Value.Pause();
		}
	}

	public void Resume()
	{
		foreach (KeyValuePair<long, TimelinePool> item in m_dic)
		{
			item.Value.Resume();
		}
	}

	public static void Store(Dictionary<long, TimelineStoreData> arr, Action onStoreOver, CancellationToken? token = null, LoadPriority priority = LoadPriority.Low)
	{
		int count = arr.Count;
		if (count <= 0)
		{
			onStoreOver?.Invoke();
			return;
		}
		Action action = () =>
		{
			count--;
			if (count <= 0)
			{
				onStoreOver?.Invoke();
			}
		};
		foreach (KeyValuePair<long, TimelineStoreData> item in arr)
		{
			if (item.Value.priority < ResStrategyMgr.timeline.preloadPriority)
			{
				action();
			}
			else
			{
				_StoreOne(item.Value, action, token, isSync: false, priority);
			}
		}
	}

	public static void MarkReference(long index, int markIndex)
	{
		if (Singleton<TimelineManager>.p_instance.m_dic.TryGetValue(index, out var value) && !value.marks.Contains(markIndex))
		{
			value.marks.Add(markIndex);
		}
	}

	public static void UnmarkReference(long index, int markIndex)
	{
		if (Singleton<TimelineManager>.p_instance.m_dic.TryGetValue(index, out var value) && value.marks.Contains(markIndex))
		{
			value.marks.Remove(markIndex);
		}
	}

	private static void _StoreOne(TimelineStoreData data, Action onStoreOver, CancellationToken? token = null, bool isSync = false, LoadPriority priority = LoadPriority.Low)
	{
		if (Singleton<TimelineManager>.p_instance.m_dic.ContainsKey(data.index))
		{
			if (Singleton<TimelineManager>.p_instance.m_dic.get_Item(data.index).obj != null)
			{
				onStoreOver?.Invoke();
				return;
			}
			TimelinePool timelinePool = Singleton<TimelineManager>.p_instance.m_dic.get_Item(data.index);
			timelinePool.OnStoreOverAction = (Action)System.Delegate.Combine(timelinePool.OnStoreOverAction, onStoreOver);
			return;
		}
		TimelinePool timelinePool2 = new TimelinePool();
		timelinePool2.index = data.index;
		timelinePool2.path = data.path;
		timelinePool2.prioprity = data.priority;
		timelinePool2.storeCount = Mathf.Min(data.count, 2);
		timelinePool2.loadHandler = Singleton<TimelineManager>.p_instance.loadHandler;
		timelinePool2.OnStoreOverAction = (Action)System.Delegate.Combine(timelinePool2.OnStoreOverAction, onStoreOver);
		Singleton<TimelineManager>.p_instance.m_dic.Add(data.index, timelinePool2);
		timelinePool2.Initialize(token, isSync, priority);
	}

	public static void StoreOne(EntityHandle entityHandle, TimelineStoreData data, Action onStoreHandler, bool isSync = false, CancellationToken? _token = null)
	{
		if (data.priority < ResStrategyMgr.timeline.preloadPriority)
		{
			onStoreHandler?.Invoke();
			return;
		}
		if (entityHandle == null || !entityHandle.IsValid())
		{
			MJLog.LogError("ModelManager.StoreOne[{0}] EntityHandle is null", data.path, ELogModule.Asset);
			return;
		}
		int entityId = entityHandle.entity.data.entityId;
		MarkReference(data.index, entityId);
		_StoreOne(data, onStoreHandler, _token, isSync);
	}

	[AsyncStateMachine(typeof(_003CGet_003Ed__26))]
	private static UniTask<ITimeline> Get(long index, CancellationToken? token = null, bool isHighPriority = false)
	{
		_003CGet_003Ed__26 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<ITimeline>.Create();
		stateMachine.index = index;
		stateMachine.token = token;
		stateMachine.isHighPriority = isHighPriority;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStoreNGet_003Ed__27))]
	public static UniTask<ITimeline> StoreNGet(string path, int markId = 0, CancellationToken? token = null)
	{
		_003CStoreNGet_003Ed__27 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<ITimeline>.Create();
		stateMachine.path = path;
		stateMachine.token = token;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void StoreAnimatorTimelineTimeline(List<int> indexList, AnimatorStateTimeLineConfigPreloadData config, int markIndex)
	{
		EntityHandle entity = EntityManager.GetEntity(markIndex);
		for (int i = 0; i < indexList.Count; i++)
		{
			int index = indexList.get_Item(i);
			int hashCode = config.resourceMap.timelines.get_Item(index).GetHashCode();
			TimelineStoreData data = new TimelineStoreData
			{
				index = hashCode,
				count = 1,
				path = config.resourceMap.timelines.get_Item(index),
				priority = EStreamLoadPriority.PriorityLow
			};
			UnpreloadComponent.AddTimelineMark(hashCode, markIndex);
			StoreOne(entity, data, null);
		}
	}

	public static ITimeline GetDebugExist(long index)
	{
		if (Singleton<TimelineManager>.p_instance.m_dic.TryGetValue(index, out var value))
		{
			return value.GetDebugExist();
		}
		return null;
	}

	public static bool Contains(long index)
	{
		return Singleton<TimelineManager>.p_instance.m_dic.ContainsKey(index);
	}

	public static void Free(ITimeline timeline)
	{
		if (Singleton<TimelineManager>.p_instance != null && Singleton<TimelineManager>.p_instance.m_dic.ContainsKey(timeline.index))
		{
			Singleton<TimelineManager>.p_instance.m_dic.get_Item(timeline.index).Free(timeline);
		}
	}
}
