namespace Spine.Unity
{
	[DefaultExecutionOrder(0)]
	public class SkeletonUpdateSystem : MonoBehaviour
	{
		public struct SkeletonUpdateRange
		{
			public int rangeStart;

			public int rangeEndExclusive;

			public int taskIndex;

			public int frameCount;

			public UpdateTiming updateTiming;
		}

		public struct SkeletonPartitionRange
		{
			public int rangeStart;

			public int rangeEndExclusive;

			public int threadIndex;
		}

		public struct SkeletonAnimationListModification
		{
			public bool isAdd;

			public UpdateTiming timing;

			public SkeletonAnimationBase animation;
		}

		public struct SkeletonRendererListModification
		{
			public bool isAdd;

			public ISkeletonRenderer renderer;
		}

		private static SkeletonUpdateSystem singletonInstance;

		private const int TimeoutIterationCount = 10000;

		public int UpdateChunksPerThread = 8;

		public int LateUpdateChunksPerThread = 8;

		public static readonly Comparison<ISkeletonRenderer> SkeletonRendererComparer = SkeletonSortComparer;

		public static readonly Comparison<SkeletonAnimationBase> SkeletonAnimationComparer = SkeletonSortComparer;

		public List<SkeletonAnimationBase> skeletonAnimationsUpdate = new List<SkeletonAnimationBase>();

		public List<SkeletonAnimationBase> skeletonAnimationsFixedUpdate = new List<SkeletonAnimationBase>();

		public List<SkeletonAnimationBase> skeletonAnimationsLateUpdate = new List<SkeletonAnimationBase>();

		public List<ISkeletonRenderer> skeletonRenderers = new List<ISkeletonRenderer>();

		private List<SkeletonAnimationListModification> skeletonAnimationModifications = new List<SkeletonAnimationListModification>();

		private List<SkeletonRendererListModification> skeletonRendererModifications = new List<SkeletonRendererListModification>();

		private bool isProcessingAnimations;

		private bool isProcessingRenderers;

		private LockFreeWorkStealingWorkerPool<SkeletonUpdateRange>.Task[] genericSkeletonTasks;

		public LockFreeWorkStealingWorkerPool<SkeletonUpdateRange> workerPool;

		private ExposedList<SkeletonPartitionRange> taskPartitionsUpdate;

		private ExposedList<SkeletonPartitionRange> taskPartitionsLateUpdate;

		public List<ManualResetEventSlim> updateDone = new List<ManualResetEventSlim>(4);

		public List<ManualResetEventSlim> lateUpdateDone = new List<ManualResetEventSlim>(4);

		protected volatile int[] skeletonsLateUpdatedAtTask;

		protected int[] mainThreadProcessedAtTask;

		public AutoResetEvent lateUpdateWorkAvailable;

		protected Exception[] exceptions;

		protected UnityEngine.Object[] exceptionObjects;

		protected volatile int numExceptionsSet;

		protected int usedThreadCount = -1;

		protected bool mainThreadUpdateCallbacks = true;

		protected CoroutineIterator[] splitUpdateMethod;

		protected bool sortSkeletonRenderers;

		protected bool sortSkeletonAnimations;

		private static Action<SkeletonUpdateRange, int> cachedUpdateSkeletonsAsyncImpl = UpdateSkeletonsAsyncImpl;

		private static Action<SkeletonUpdateRange, int> cachedUpdateSkeletonsAsyncSplitImpl = UpdateSkeletonsAsyncSplitImpl;

		private static Action<SkeletonUpdateRange, int> cachedLateUpdateSkeletonsAsyncImpl = LateUpdateSkeletonsAsyncImpl;

		public static SkeletonUpdateSystem Instance
		{
			get
			{
				if (singletonInstance == null)
				{
					singletonInstance = UnityEngine.Object.FindFirstObjectByType<SkeletonUpdateSystem>();
					if (singletonInstance == null)
					{
						GameObject gameObject = new GameObject("SkeletonUpdateSystem");
						singletonInstance = gameObject.AddComponent<SkeletonUpdateSystem>();
						UnityEngine.Object.DontDestroyOnLoad(gameObject);
						gameObject.hideFlags = HideFlags.DontSave;
					}
				}
				return singletonInstance;
			}
		}

		private int UsedThreadCount
		{
			get
			{
				if (usedThreadCount < 0)
				{
					usedThreadCount = Environment.ProcessorCount;
				}
				return usedThreadCount;
			}
			set
			{
				usedThreadCount = value;
			}
		}

		public bool MainThreadUpdateCallbacks
		{
			get
			{
				return mainThreadUpdateCallbacks;
			}
			set
			{
				mainThreadUpdateCallbacks = value;
			}
		}

		public bool GroupRenderersBySkeletonType
		{
			get
			{
				return sortSkeletonRenderers;
			}
			set
			{
				sortSkeletonRenderers = value;
			}
		}

		public bool GroupAnimationBySkeletonType
		{
			get
			{
				return sortSkeletonAnimations;
			}
			set
			{
				sortSkeletonAnimations = value;
			}
		}

		private void Awake()
		{
			if (singletonInstance == null)
			{
				singletonInstance = this;
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			if (singletonInstance != null && singletonInstance != this)
			{
				UnityEngine.Debug.LogWarning("Multiple SkeletonUpdateSystem singleton GameObjects found! Don't manually add SkeletonUpdateSystem to each scene, it is created automatically when needed.");
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		private void OnDestroy()
		{
			if (singletonInstance == this)
			{
				singletonInstance = null;
			}
		}

		public static int SkeletonSortComparer(ISkeletonRenderer first, ISkeletonRenderer second)
		{
			SkeletonDataAsset skeletonDataAsset = first.SkeletonDataAsset;
			SkeletonDataAsset skeletonDataAsset2 = second.SkeletonDataAsset;
			if (skeletonDataAsset == null)
			{
				if (!(skeletonDataAsset2 == null))
				{
					return -1;
				}
				return 0;
			}
			if (skeletonDataAsset2 == null)
			{
				return 1;
			}
			return skeletonDataAsset.GetHashCode() - skeletonDataAsset2.GetHashCode();
		}

		public static int SkeletonSortComparer(SkeletonAnimationBase first, SkeletonAnimationBase second)
		{
			SkeletonDataAsset skeletonDataAsset = first.SkeletonDataAsset;
			SkeletonDataAsset skeletonDataAsset2 = second.SkeletonDataAsset;
			if (skeletonDataAsset == null)
			{
				if (!(skeletonDataAsset2 == null))
				{
					return -1;
				}
				return 0;
			}
			if (skeletonDataAsset2 == null)
			{
				return 1;
			}
			return skeletonDataAsset.GetHashCode() - skeletonDataAsset2.GetHashCode();
		}

		public void DeferredLogException(Exception exc, UnityEngine.Object context, int threadIndex)
		{
			exceptions[threadIndex] = exc;
			exceptionObjects[threadIndex] = context;
			numExceptionsSet++;
		}

		private static int VolatileRead(ref int location)
		{
			return Volatile.Read(ref location);
		}

		public void RegisterForUpdate(UpdateTiming updateTiming, SkeletonAnimationBase skeletonAnimation)
		{
			skeletonAnimation.IsUpdatedExternally = true;
			if (isProcessingAnimations)
			{
				skeletonAnimationModifications.Add(new SkeletonAnimationListModification
				{
					isAdd = true,
					timing = updateTiming,
					animation = skeletonAnimation
				});
				return;
			}
			List<SkeletonAnimationBase> list = skeletonAnimationsUpdate;
			switch (updateTiming)
			{
			case UpdateTiming.InFixedUpdate:
				list = skeletonAnimationsFixedUpdate;
				break;
			case UpdateTiming.InLateUpdate:
				list = skeletonAnimationsLateUpdate;
				break;
			}
			if (!list.Contains(skeletonAnimation))
			{
				list.Add(skeletonAnimation);
			}
		}

		public void UnregisterFromUpdate(UpdateTiming updateTiming, SkeletonAnimationBase skeletonAnimation)
		{
			if (isProcessingAnimations)
			{
				skeletonAnimationModifications.Add(new SkeletonAnimationListModification
				{
					isAdd = false,
					timing = updateTiming,
					animation = skeletonAnimation
				});
			}
			else
			{
				List<SkeletonAnimationBase> list = skeletonAnimationsUpdate;
				switch (updateTiming)
				{
				case UpdateTiming.InFixedUpdate:
					list = skeletonAnimationsFixedUpdate;
					break;
				case UpdateTiming.InLateUpdate:
					list = skeletonAnimationsLateUpdate;
					break;
				}
				list.Remove(skeletonAnimation);
			}
			skeletonAnimation.IsUpdatedExternally = false;
		}

		public void RegisterForUpdate(ISkeletonRenderer renderer)
		{
			renderer.IsUpdatedExternally = true;
			if (isProcessingRenderers)
			{
				skeletonRendererModifications.Add(new SkeletonRendererListModification
				{
					isAdd = true,
					renderer = renderer
				});
			}
			else if (!skeletonRenderers.Contains(renderer))
			{
				skeletonRenderers.Add(renderer);
			}
		}

		public void UnregisterFromUpdate(ISkeletonRenderer renderer)
		{
			if (isProcessingRenderers)
			{
				skeletonRendererModifications.Add(new SkeletonRendererListModification
				{
					isAdd = false,
					renderer = renderer
				});
			}
			else
			{
				skeletonRenderers.Remove(renderer);
			}
			renderer.IsUpdatedExternally = false;
		}

		public void Update()
		{
			if (skeletonAnimationsUpdate.Count > 0)
			{
				UpdateAsync(skeletonAnimationsUpdate, UpdateTiming.InUpdate);
			}
		}

		public void FixedUpdate()
		{
			if (skeletonAnimationsFixedUpdate.Count > 0)
			{
				UpdateAsync(skeletonAnimationsFixedUpdate, UpdateTiming.InFixedUpdate);
			}
		}

		public void LateUpdate()
		{
			if (skeletonAnimationsLateUpdate.Count > 0)
			{
				UpdateAsync(skeletonAnimationsLateUpdate, UpdateTiming.InLateUpdate);
			}
			LateUpdateAsync();
		}

		public void UpdateAsync(List<SkeletonAnimationBase> skeletons, UpdateTiming updateTiming)
		{
			if (skeletons.Count == 0)
			{
				return;
			}
			if (sortSkeletonAnimations)
			{
				skeletons.Sort(SkeletonAnimationComparer);
			}
			int num = UsedThreadCount;
			int num2 = (mainThreadUpdateCallbacks ? (num - 1) : num);
			int updateChunksPerThread = UpdateChunksPerThread;
			int num3 = num * updateChunksPerThread;
			if (workerPool == null)
			{
				workerPool = new LockFreeWorkStealingWorkerPool<SkeletonUpdateRange>(num, updateChunksPerThread + 1);
			}
			if (genericSkeletonTasks == null || genericSkeletonTasks.Length < num3)
			{
				genericSkeletonTasks = new LockFreeWorkStealingWorkerPool<SkeletonUpdateRange>.Task[num3];
				for (int i = 0; i < genericSkeletonTasks.Length; i++)
				{
					genericSkeletonTasks[i] = new LockFreeWorkStealingWorkerPool<SkeletonUpdateRange>.Task();
				}
			}
			int numAvailableThreads = (mainThreadUpdateCallbacks ? num2 : UsedThreadCount);
			PartitionTasks(ref taskPartitionsUpdate, out var _, updateChunksPerThread, skeletons.Count, num2, numAvailableThreads);
			for (int j = 0; j < updateDone.Count; j++)
			{
				updateDone[j].Reset();
			}
			for (int k = updateDone.Count; k < num3; k++)
			{
				updateDone.Add(new ManualResetEventSlim(initialState: false));
			}
			if (exceptions == null)
			{
				exceptions = new Exception[num];
				exceptionObjects = new UnityEngine.Object[num];
			}
			numExceptionsSet = 0;
			int count = skeletons.Count;
			SkeletonAnimationBase.ExternalDeltaTime = Time.deltaTime;
			SkeletonAnimationBase.ExternalUnscaledDeltaTime = Time.unscaledDeltaTime;
			isProcessingAnimations = true;
			MainThreadBeforeUpdate(skeletons, count);
			if (!mainThreadUpdateCallbacks)
			{
				UpdateAsyncThreadedCallbacks(skeletons, updateTiming, taskPartitionsUpdate, num2, count);
			}
			else
			{
				UpdateAsyncSplitMainThreadCallbacks(skeletons, updateTiming, taskPartitionsUpdate, num2, count);
			}
			MainThreadAfterUpdate(skeletons, count);
			isProcessingAnimations = false;
			FlushSkeletonAnimationListModifications();
		}

		protected void PartitionTasks(ref ExposedList<SkeletonPartitionRange> taskPartitions, out int outAsyncEndExclusive, int tasksPerThread, int skeletonCount, int numAsyncThreads, int numAvailableThreads)
		{
			int num = numAsyncThreads * tasksPerThread;
			if (taskPartitions == null)
			{
				taskPartitions = new ExposedList<SkeletonPartitionRange>(num);
			}
			if (taskPartitions.Count != num)
			{
				taskPartitions.Resize(num);
			}
			int num2 = Mathf.CeilToInt((float)skeletonCount / (float)numAvailableThreads);
			int num3 = Math.Max(1, Mathf.CeilToInt((float)num2 / (float)tasksPerThread));
			int num4 = 0;
			int num5 = 0;
			int num6 = Mathf.Min(num2, skeletonCount);
			SkeletonPartitionRange[] items = taskPartitions.Items;
			for (int i = 0; i < numAsyncThreads; i++)
			{
				int num7 = num5;
				int num8 = Mathf.Min(num7 + num3, num6);
				for (int j = 0; j < tasksPerThread; j++)
				{
					items[num4++] = new SkeletonPartitionRange
					{
						rangeStart = num7,
						rangeEndExclusive = num8,
						threadIndex = i
					};
					num7 = num8;
					num8 = Mathf.Min(num8 + num3, num6);
				}
				num5 = num6;
				num6 = Mathf.Min(num6 + num2, skeletonCount);
			}
			outAsyncEndExclusive = num5;
		}

		protected void UpdateAsyncThreadedCallbacks(List<SkeletonAnimationBase> skeletons, UpdateTiming timing, ExposedList<SkeletonPartitionRange> asyncTaskPartitions, int numAsyncThreads, int skeletonEnd)
		{
			SkeletonPartitionRange[] items = asyncTaskPartitions.Items;
			int i = 0;
			for (int count = asyncTaskPartitions.Count; i < count; i++)
			{
				SkeletonPartitionRange skeletonPartitionRange = items[i];
				if (skeletonPartitionRange.rangeStart == skeletonPartitionRange.rangeEndExclusive)
				{
					updateDone[i].Set();
					continue;
				}
				SkeletonUpdateRange range = new SkeletonUpdateRange
				{
					rangeStart = skeletonPartitionRange.rangeStart,
					rangeEndExclusive = skeletonPartitionRange.rangeEndExclusive,
					taskIndex = i,
					frameCount = Time.frameCount,
					updateTiming = timing
				};
				UpdateSkeletonsAsync(range, skeletonPartitionRange.threadIndex);
			}
			workerPool.AllowTaskProcessing(numAsyncThreads);
			SkeletonPartitionRange skeletonPartitionRange2 = items[asyncTaskPartitions.Count - 1];
			if (skeletonPartitionRange2.rangeEndExclusive < skeletonEnd)
			{
				SkeletonUpdateRange range2 = new SkeletonUpdateRange
				{
					rangeStart = skeletonPartitionRange2.rangeEndExclusive,
					rangeEndExclusive = skeletonEnd,
					taskIndex = -1,
					frameCount = Time.frameCount,
					updateTiming = timing
				};
				UpdateSkeletonsSynchronous(skeletons, range2);
			}
			WaitForThreadUpdateTasks(asyncTaskPartitions.Count);
		}

		protected void UpdateAsyncSplitMainThreadCallbacks(List<SkeletonAnimationBase> skeletons, UpdateTiming timing, ExposedList<SkeletonPartitionRange> asyncTaskPartitions, int numAsyncThreads, int skeletonEnd)
		{
			SkeletonPartitionRange[] items = asyncTaskPartitions.Items;
			SkeletonPartitionRange skeletonPartitionRange = items[asyncTaskPartitions.Count - 1];
			int rangeEndExclusive = skeletonPartitionRange.rangeEndExclusive;
			if (splitUpdateMethod == null)
			{
				splitUpdateMethod = new CoroutineIterator[skeletons.Count];
			}
			int num = rangeEndExclusive;
			if (splitUpdateMethod.Length < num)
			{
				Array.Resize(ref splitUpdateMethod, num);
			}
			bool flag = true;
			int num2 = 0;
			bool flag2;
			do
			{
				int i = 0;
				for (int count = asyncTaskPartitions.Count; i < count; i++)
				{
					SkeletonPartitionRange skeletonPartitionRange2 = items[i];
					if (skeletonPartitionRange2.rangeStart == skeletonPartitionRange2.rangeEndExclusive)
					{
						updateDone[i].Set();
						continue;
					}
					SkeletonUpdateRange range = new SkeletonUpdateRange
					{
						rangeStart = skeletonPartitionRange2.rangeStart,
						rangeEndExclusive = skeletonPartitionRange2.rangeEndExclusive,
						taskIndex = i,
						frameCount = Time.frameCount,
						updateTiming = timing
					};
					UpdateSkeletonsAsyncSplit(range, skeletonPartitionRange2.threadIndex);
				}
				workerPool.AllowTaskProcessing(numAsyncThreads);
				if (flag && skeletonPartitionRange.rangeEndExclusive < skeletonEnd)
				{
					SkeletonUpdateRange range2 = new SkeletonUpdateRange
					{
						rangeStart = skeletonPartitionRange.rangeEndExclusive,
						rangeEndExclusive = skeletonEnd,
						taskIndex = -1,
						frameCount = Time.frameCount,
						updateTiming = timing
					};
					UpdateSkeletonsSynchronous(skeletons, range2);
				}
				WaitForThreadUpdateTasks(asyncTaskPartitions.Count);
				for (int j = 0; j < asyncTaskPartitions.Count; j++)
				{
					updateDone[j].Reset();
				}
				Thread.MemoryBarrier();
				flag2 = UpdateSkeletonsMainThreadSplit(skeletons, rangeEndExclusive, Time.frameCount);
				flag = false;
			}
			while (flag2 && ++num2 < 10000);
			if (num2 >= 10000)
			{
				UnityEngine.Debug.LogError("Internal threading logic error: exited Update loop after timeout!");
			}
			for (int k = 0; k < rangeEndExclusive; k++)
			{
				splitUpdateMethod[k] = default;
			}
		}

		protected void MainThreadBeforeUpdate(List<SkeletonAnimationBase> skeletons, int skeletonEnd)
		{
			for (int i = 0; i < skeletonEnd; i++)
			{
				skeletons[i].MainThreadBeforeUpdateInternal();
			}
		}

		protected void MainThreadAfterUpdate(List<SkeletonAnimationBase> skeletons, int skeletonEnd)
		{
			for (int i = 0; i < skeletonEnd; i++)
			{
				skeletons[i].MainThreadAfterUpdateInternal();
			}
		}

		public void LateUpdateAsync()
		{
			if (skeletonRenderers.Count == 0)
			{
				return;
			}
			if (sortSkeletonRenderers)
			{
				skeletonRenderers.Sort(SkeletonRendererComparer);
			}
			int num = UsedThreadCount;
			int num2 = num - 1;
			int lateUpdateChunksPerThread = LateUpdateChunksPerThread;
			int num3 = num * lateUpdateChunksPerThread;
			if (workerPool == null)
			{
				workerPool = new LockFreeWorkStealingWorkerPool<SkeletonUpdateRange>(num, lateUpdateChunksPerThread * 2);
			}
			if (genericSkeletonTasks == null || genericSkeletonTasks.Length < num3)
			{
				genericSkeletonTasks = new LockFreeWorkStealingWorkerPool<SkeletonUpdateRange>.Task[num3];
				for (int i = 0; i < genericSkeletonTasks.Length; i++)
				{
					genericSkeletonTasks[i] = new LockFreeWorkStealingWorkerPool<SkeletonUpdateRange>.Task();
				}
			}
			int numAvailableThreads = num2;
			PartitionTasks(ref taskPartitionsLateUpdate, out var outAsyncEndExclusive, lateUpdateChunksPerThread, skeletonRenderers.Count, num2, numAvailableThreads);
			ExposedList<SkeletonPartitionRange> exposedList = taskPartitionsLateUpdate;
			int count = exposedList.Count;
			int count2 = skeletonRenderers.Count;
			if (skeletonsLateUpdatedAtTask == null)
			{
				skeletonsLateUpdatedAtTask = new int[count];
				mainThreadProcessedAtTask = new int[count];
				lateUpdateWorkAvailable = new AutoResetEvent(initialState: false);
			}
			for (int j = 0; j < count; j++)
			{
				skeletonsLateUpdatedAtTask[j] = 0;
			}
			if (exceptions == null)
			{
				exceptions = new Exception[num];
				exceptionObjects = new UnityEngine.Object[num];
			}
			numExceptionsSet = 0;
			isProcessingRenderers = true;
			MainThreadPrepareLateUpdate(outAsyncEndExclusive);
			SkeletonPartitionRange[] items = exposedList.Items;
			int k = 0;
			for (int count3 = exposedList.Count; k < count3; k++)
			{
				SkeletonPartitionRange skeletonPartitionRange = items[k];
				if (skeletonPartitionRange.rangeStart != skeletonPartitionRange.rangeEndExclusive)
				{
					SkeletonUpdateRange range = new SkeletonUpdateRange
					{
						rangeStart = skeletonPartitionRange.rangeStart,
						rangeEndExclusive = skeletonPartitionRange.rangeEndExclusive,
						taskIndex = k,
						frameCount = Time.frameCount,
						updateTiming = UpdateTiming.InLateUpdate
					};
					LateUpdateSkeletonsAsync(range, skeletonPartitionRange.threadIndex);
				}
			}
			workerPool.AllowTaskProcessing(num2);
			SkeletonPartitionRange skeletonPartitionRange2 = items[exposedList.Count - 1];
			if (skeletonPartitionRange2.rangeEndExclusive < count2)
			{
				SkeletonUpdateRange range2 = new SkeletonUpdateRange
				{
					rangeStart = skeletonPartitionRange2.rangeEndExclusive,
					rangeEndExclusive = count2,
					taskIndex = -1,
					frameCount = Time.frameCount,
					updateTiming = UpdateTiming.InLateUpdate
				};
				LateUpdateSkeletonsSynchronous(range2);
			}
			for (int l = 0; l < count; l++)
			{
				mainThreadProcessedAtTask[l] = 0;
			}
			bool flag = false;
			bool flag2 = false;
			do
			{
				bool flag3 = false;
				flag = false;
				for (int m = 0; m < count; m++)
				{
					SkeletonPartitionRange skeletonPartitionRange3 = items[m];
					int rangeStart = skeletonPartitionRange3.rangeStart;
					int num4 = skeletonPartitionRange3.rangeEndExclusive - rangeStart;
					int num5 = VolatileRead(ref skeletonsLateUpdatedAtTask[m]);
					while (mainThreadProcessedAtTask[m] < num5)
					{
						flag3 = true;
						int index = mainThreadProcessedAtTask[m] + rangeStart;
						ISkeletonRenderer skeletonRenderer = skeletonRenderers[index];
						if (skeletonRenderer.RequiresMeshBufferAssignmentMainThread)
						{
							skeletonRenderer.UpdateMeshAndMaterialsToBuffers();
						}
						mainThreadProcessedAtTask[m]++;
					}
					if (num5 < num4)
					{
						flag = true;
					}
				}
				LogWorkerThreadExceptions();
				if (!flag3)
				{
					int millisecondsTimeout = 1000;
					flag2 = !lateUpdateWorkAvailable.WaitOne(millisecondsTimeout);
				}
			}
			while (flag && !flag2);
			if (flag2)
			{
				UnityEngine.Debug.LogError("Internal threading logic error: exited LateUpdate loop after timeout!");
			}
			isProcessingRenderers = false;
			FlushSkeletonRendererListModifications();
		}

		protected void MainThreadPrepareLateUpdate(int endIndexThreaded)
		{
			for (int i = 0; i < endIndexThreaded; i++)
			{
				skeletonRenderers[i].MainThreadPrepareLateUpdateInternal();
			}
		}

		private void WaitForThreadUpdateTasks(int numAsyncTasks)
		{
			for (int i = 0; i < numAsyncTasks; i++)
			{
				int millisecondsTimeout = 1000;
				if (!updateDone[i].Wait(millisecondsTimeout))
				{
					UnityEngine.Debug.LogError($"Waiting for updateDone on main thread ran into a timeout (task index: {i})!");
				}
			}
			LogWorkerThreadExceptions();
		}

		private void LogWorkerThreadExceptions()
		{
			if (numExceptionsSet <= 0)
			{
				return;
			}
			for (int i = 0; i < exceptions.Length; i++)
			{
				if (exceptions[i] != null)
				{
					UnityEngine.Debug.LogError($"Exception in worker thread {i}: {exceptions[i].Message}.\nStackTrace: {exceptions[i].StackTrace}", exceptionObjects[i]);
					exceptions[i] = null;
					exceptionObjects[i] = null;
				}
			}
			numExceptionsSet = 0;
		}

		private void FlushSkeletonRendererListModifications()
		{
			foreach (SkeletonRendererListModification skeletonRendererModification in skeletonRendererModifications)
			{
				if (skeletonRendererModification.isAdd)
				{
					if (!skeletonRenderers.Contains(skeletonRendererModification.renderer))
					{
						skeletonRenderers.Add(skeletonRendererModification.renderer);
					}
				}
				else
				{
					skeletonRenderers.Remove(skeletonRendererModification.renderer);
				}
			}
			skeletonRendererModifications.Clear();
		}

		private void FlushSkeletonAnimationListModifications()
		{
			foreach (SkeletonAnimationListModification skeletonAnimationModification in skeletonAnimationModifications)
			{
				List<SkeletonAnimationBase> list = skeletonAnimationsUpdate;
				if (skeletonAnimationModification.timing == UpdateTiming.InFixedUpdate)
				{
					list = skeletonAnimationsFixedUpdate;
				}
				else if (skeletonAnimationModification.timing == UpdateTiming.InLateUpdate)
				{
					list = skeletonAnimationsLateUpdate;
				}
				if (skeletonAnimationModification.isAdd)
				{
					if (!list.Contains(skeletonAnimationModification.animation))
					{
						list.Add(skeletonAnimationModification.animation);
					}
				}
				else
				{
					list.Remove(skeletonAnimationModification.animation);
				}
			}
			skeletonAnimationModifications.Clear();
		}

		private void UpdateSkeletonsAsync(SkeletonUpdateRange range, int threadIndex)
		{
			LockFreeWorkStealingWorkerPool<SkeletonUpdateRange>.Task task = genericSkeletonTasks[range.taskIndex];
			task.parameters = range;
			task.function = cachedUpdateSkeletonsAsyncImpl;
			while (!workerPool.EnqueueTask(threadIndex, task))
			{
			}
		}

		private static void UpdateSkeletonsAsyncImpl(SkeletonUpdateRange range, int threadIndex)
		{
			SkeletonUpdateSystem instance = Instance;
			int frameCount = range.frameCount;
			int rangeStart = range.rangeStart;
			int rangeEndExclusive = range.rangeEndExclusive;
			int taskIndex = range.taskIndex;
			List<SkeletonAnimationBase> list = instance.skeletonAnimationsUpdate;
			if (range.updateTiming == UpdateTiming.InFixedUpdate)
			{
				list = instance.skeletonAnimationsFixedUpdate;
			}
			else if (range.updateTiming == UpdateTiming.InLateUpdate)
			{
				list = instance.skeletonAnimationsLateUpdate;
			}
			for (int i = rangeStart; i < rangeEndExclusive; i++)
			{
				try
				{
					list[i].UpdateExternal(frameCount, calledFromOnlyMainThread: false);
				}
				catch (Exception exc)
				{
					instance.DeferredLogException(exc, list[i], threadIndex);
				}
			}
			instance.updateDone[taskIndex].Set();
		}

		private void UpdateSkeletonsAsyncSplit(SkeletonUpdateRange range, int threadIndex)
		{
			LockFreeWorkStealingWorkerPool<SkeletonUpdateRange>.Task task;
			do
			{
				task = genericSkeletonTasks[range.taskIndex];
				task.parameters = range;
				task.function = cachedUpdateSkeletonsAsyncSplitImpl;
			}
			while (!workerPool.EnqueueTask(threadIndex, task));
		}

		private static void UpdateSkeletonsAsyncSplitImpl(SkeletonUpdateRange range, int threadIndex)
		{
			int frameCount = range.frameCount;
			int rangeStart = range.rangeStart;
			int rangeEndExclusive = range.rangeEndExclusive;
			int taskIndex = range.taskIndex;
			SkeletonUpdateSystem instance = Instance;
			List<SkeletonAnimationBase> list = instance.skeletonAnimationsUpdate;
			if (range.updateTiming == UpdateTiming.InFixedUpdate)
			{
				list = instance.skeletonAnimationsFixedUpdate;
			}
			else if (range.updateTiming == UpdateTiming.InLateUpdate)
			{
				list = instance.skeletonAnimationsLateUpdate;
			}
			CoroutineIterator[] array = instance.splitUpdateMethod;
			for (int i = rangeStart; i < rangeEndExclusive; i++)
			{
				try
				{
					SkeletonAnimationBase skeletonAnimationBase = list[i];
					if (!array[i].IsDone)
					{
						array[i] = skeletonAnimationBase.UpdateInternalSplit(array[i], frameCount);
					}
				}
				catch (Exception exc)
				{
					instance.DeferredLogException(exc, list[i], threadIndex);
				}
			}
			instance.updateDone[taskIndex].Set();
		}

		private bool UpdateSkeletonsMainThreadSplit(List<SkeletonAnimationBase> skeletons, int endIndexThreaded, int frameCount)
		{
			bool result = false;
			for (int i = 0; i < endIndexThreaded; i++)
			{
				try
				{
					SkeletonAnimationBase skeletonAnimationBase = skeletons[i];
					if (splitUpdateMethod[i].IsInitialState)
					{
						UnityEngine.Debug.LogError("Internal threading logic error: skeletonAnimations never called UpdateInternal before!", skeletons[i]);
					}
					else if (!splitUpdateMethod[i].IsDone)
					{
						result = true;
						splitUpdateMethod[i] = skeletonAnimationBase.UpdateInternalSplit(splitUpdateMethod[i], frameCount);
					}
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError($"Exception in main thread: {ex.Message}.\nStackTrace: {ex.StackTrace}");
				}
			}
			return result;
		}

		private void UpdateSkeletonsSynchronous(List<SkeletonAnimationBase> skeletons, SkeletonUpdateRange range)
		{
			int rangeStart = range.rangeStart;
			int rangeEndExclusive = range.rangeEndExclusive;
			int frameCount = range.frameCount;
			for (int i = rangeStart; i < rangeEndExclusive; i++)
			{
				skeletons[i].UpdateExternal(frameCount);
			}
		}

		private void LateUpdateSkeletonsAsync(SkeletonUpdateRange range, int threadIndex)
		{
			LockFreeWorkStealingWorkerPool<SkeletonUpdateRange>.Task task = genericSkeletonTasks[range.taskIndex];
			task.parameters = range;
			task.function = cachedLateUpdateSkeletonsAsyncImpl;
			while (!workerPool.EnqueueTask(threadIndex, task))
			{
			}
		}

		private static void LateUpdateSkeletonsAsyncImpl(SkeletonUpdateRange range, int threadIndex)
		{
			int rangeStart = range.rangeStart;
			int rangeEndExclusive = range.rangeEndExclusive;
			int taskIndex = range.taskIndex;
			SkeletonUpdateSystem instance = Instance;
			instance.skeletonsLateUpdatedAtTask[taskIndex] = 0;
			for (int i = rangeStart; i < rangeEndExclusive; i++)
			{
				try
				{
					instance.skeletonRenderers[i].LateUpdateImplementation(calledFromMainThread: false);
				}
				catch (Exception exc)
				{
					instance.DeferredLogException(exc, instance.skeletonRenderers[i].Component, threadIndex);
				}
				Interlocked.Increment(ref instance.skeletonsLateUpdatedAtTask[taskIndex]);
				instance.lateUpdateWorkAvailable.Set();
			}
		}

		private void LateUpdateSkeletonsSynchronous(SkeletonUpdateRange range)
		{
			int rangeStart = range.rangeStart;
			int rangeEndExclusive = range.rangeEndExclusive;
			for (int i = rangeStart; i < rangeEndExclusive; i++)
			{
				skeletonRenderers[i].LateUpdateImplementation(calledFromMainThread: true);
			}
		}
	}
}
