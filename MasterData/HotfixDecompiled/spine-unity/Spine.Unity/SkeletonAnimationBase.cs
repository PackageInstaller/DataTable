namespace Spine.Unity
{
	[Serializable]
	[ExecuteAlways]
	public abstract class SkeletonAnimationBase : MonoBehaviour, ISkeletonAnimation, IHasSkeletonRenderer, ISpineComponent, ISkeletonComponent, IHasModifyableSkeletonDataAsset, IHasSkeletonDataAsset, ISkeletonRendererEvents, IUpgradable
	{
		[SerializeField]
		protected UpdateTiming updateTiming = UpdateTiming.InUpdate;

		protected int frameOfLastUpdate = -1;

		protected ISkeletonRenderer skeletonRenderer;

		protected bool skipUpdate;

		protected static int mainThreadID = -1;

		protected static float externalDeltaTime = 0f;

		protected static float unscaledDeltaTime = 0f;

		[SerializeField]
		protected SettingsTriState threadedAnimation = SettingsTriState.UseGlobalSetting;

		protected bool isUpdatedExternally;

		public UpdateTiming UpdateTiming
		{
			get
			{
				return updateTiming;
			}
			set
			{
				if (updateTiming == value)
				{
					return;
				}
				if (Application.isPlaying && UsesThreadedAnimation && isUpdatedExternally)
				{
					SkeletonUpdateSystem instance = SkeletonUpdateSystem.Instance;
					if ((bool)instance)
					{
						instance.UnregisterFromUpdate(updateTiming, this);
						instance.RegisterForUpdate(value, this);
					}
				}
				updateTiming = value;
			}
		}

		public static float ExternalDeltaTime
		{
			get
			{
				return externalDeltaTime;
			}
			set
			{
				externalDeltaTime = value;
			}
		}

		public static float ExternalUnscaledDeltaTime
		{
			get
			{
				return unscaledDeltaTime;
			}
			set
			{
				unscaledDeltaTime = value;
			}
		}

		public virtual float UsedExternalDeltaTime => ExternalDeltaTime;

		public bool IsUpdatedExternally
		{
			get
			{
				return isUpdatedExternally;
			}
			set
			{
				isUpdatedExternally = value;
			}
		}

		protected bool UsesThreadedAnimation
		{
			get
			{
				if (threadedAnimation != SettingsTriState.Enable)
				{
					return RuntimeSettings.UseThreadedAnimation;
				}
				return true;
			}
		}

		public SettingsTriState ThreadedAnimation
		{
			get
			{
				return threadedAnimation;
			}
			set
			{
				if (threadedAnimation == value)
				{
					return;
				}
				threadedAnimation = value;
				SkeletonUpdateSystem instance = SkeletonUpdateSystem.Instance;
				if ((bool)instance)
				{
					if (threadedAnimation == SettingsTriState.Enable || RuntimeSettings.UseThreadedAnimation)
					{
						instance.RegisterForUpdate(updateTiming, this);
					}
					else
					{
						instance.UnregisterFromUpdate(updateTiming, this);
					}
				}
			}
		}

		public MonoBehaviour Component => this;

		public ISkeletonRenderer Renderer
		{
			get
			{
				if (skeletonRenderer == null)
				{
					skeletonRenderer = GetComponent<ISkeletonRenderer>();
				}
				return skeletonRenderer;
			}
		}

		public Skeleton Skeleton
		{
			get
			{
				return Renderer.Skeleton;
			}
			set
			{
				Renderer.Skeleton = value;
			}
		}

		public Skeleton skeleton
		{
			get
			{
				return Renderer.Skeleton;
			}
			set
			{
				Renderer.Skeleton = value;
			}
		}

		public SkeletonDataAsset SkeletonDataAsset
		{
			get
			{
				return Renderer.SkeletonDataAsset;
			}
			set
			{
				Renderer.SkeletonDataAsset = value;
			}
		}

		public SkeletonDataAsset skeletonDataAsset
		{
			get
			{
				return Renderer.SkeletonDataAsset;
			}
			set
			{
				Renderer.SkeletonDataAsset = value;
			}
		}

		public UpdateMode UpdateMode
		{
			get
			{
				return Renderer.UpdateMode;
			}
			set
			{
				Renderer.UpdateMode = value;
			}
		}

		public abstract bool IsValid { get; }

		protected virtual float DeltaTime => Time.deltaTime;

		protected event SkeletonAnimationDelegate _BeforeUpdate;

		protected event SkeletonAnimationDelegate _BeforeApply;

		protected event SkeletonAnimationDelegate _OnAnimationRebuild;

		public event SkeletonAnimationDelegate OnAnimationRebuild
		{
			add
			{
				_OnAnimationRebuild += value;
			}
			remove
			{
				_OnAnimationRebuild -= value;
			}
		}

		public event SkeletonAnimationDelegate BeforeUpdate
		{
			add
			{
				_BeforeUpdate += value;
			}
			remove
			{
				_BeforeUpdate -= value;
			}
		}

		public event SkeletonAnimationDelegate BeforeApply
		{
			add
			{
				_BeforeApply += value;
			}
			remove
			{
				_BeforeApply -= value;
			}
		}

		public event SkeletonRendererDelegate UpdateLocal
		{
			add
			{
				Renderer.UpdateLocal += value;
			}
			remove
			{
				Renderer.UpdateLocal -= value;
			}
		}

		public event SkeletonRendererDelegate UpdateWorld
		{
			add
			{
				Renderer.UpdateWorld += value;
			}
			remove
			{
				Renderer.UpdateWorld -= value;
			}
		}

		public event SkeletonRendererDelegate UpdateComplete
		{
			add
			{
				Renderer.UpdateComplete += value;
			}
			remove
			{
				Renderer.UpdateComplete -= value;
			}
		}

		public event SkeletonRendererDelegate OnRebuild
		{
			add
			{
				Renderer.OnRebuild += value;
			}
			remove
			{
				Renderer.OnRebuild -= value;
			}
		}

		public event SkeletonRendererDelegate OnMeshAndMaterialsUpdated
		{
			add
			{
				Renderer.OnMeshAndMaterialsUpdated += value;
			}
			remove
			{
				Renderer.OnMeshAndMaterialsUpdated -= value;
			}
		}

		[Conditional("UNITY_EDITOR")]
		protected void InitializeMainThreadID()
		{
			if (mainThreadID == -1)
			{
				mainThreadID = Thread.CurrentThread.ManagedThreadId;
			}
		}

		[Conditional("UNITY_EDITOR")]
		private void AssertIsMainThread()
		{
			if (Thread.CurrentThread.ManagedThreadId != mainThreadID)
			{
				UnityEngine.Debug.LogError("AssertIsMainThread failed: worker thread calling main thread code. Thread ID:" + Thread.CurrentThread.ManagedThreadId);
			}
		}

		[Conditional("UNITY_EDITOR")]
		private void AssertIsWorkerThread()
		{
			if (Thread.CurrentThread.ManagedThreadId == mainThreadID)
			{
				UnityEngine.Debug.LogError("AssertIsWorkerThread failed: main thread calling worker thread code! Thread ID:" + Thread.CurrentThread.ManagedThreadId);
			}
		}

		public virtual void Awake()
		{
			EnsureRendererEventsSubscribed();
		}

		public void EnsureRendererEventsSubscribed()
		{
			Renderer.OnRebuild -= OnRendererRebuild;
			Renderer.OnRebuild += OnRendererRebuild;
		}

		public virtual void Initialize(bool overwrite, bool quiet = false, bool calledFromRendererCallback = false)
		{
			if (!calledFromRendererCallback)
			{
				if (skeletonRenderer == null)
				{
					skeletonRenderer = GetComponent<ISkeletonRenderer>();
				}
				if ((!skeletonRenderer.IsValid || !IsValid) | overwrite)
				{
					skeletonRenderer.Initialize(overwrite, quiet);
				}
			}
			if (!IsValid || overwrite)
			{
				InitializeAnimationComponent();
				if (_OnAnimationRebuild != null)
				{
					_OnAnimationRebuild(this);
				}
			}
		}

		public virtual void InitializeAnimationComponent()
		{
			if (skeletonRenderer == null)
			{
				skeletonRenderer = GetComponent<ISkeletonRenderer>();
			}
		}

		public void ClearState()
		{
			skeletonRenderer.ClearSkeletonState();
			ClearAnimationState();
		}

		public virtual void ClearAnimationState()
		{
		}

		public void OnEnable()
		{
			if (skeletonRenderer == null)
			{
				skeletonRenderer = GetComponent<SkeletonRenderer>();
			}
			if (Application.isPlaying && UsesThreadedAnimation && !isUpdatedExternally)
			{
				SkeletonUpdateSystem instance = SkeletonUpdateSystem.Instance;
				if ((bool)instance)
				{
					instance.RegisterForUpdate(updateTiming, this);
				}
			}
		}

		public void OnDisable()
		{
			if (Application.isPlaying && UsesThreadedAnimation)
			{
				SkeletonUpdateSystem instance = SkeletonUpdateSystem.Instance;
				if ((bool)instance)
				{
					instance.UnregisterFromUpdate(updateTiming, this);
				}
			}
		}

		protected void OnRendererRebuild(ISkeletonRenderer skeletonRenderer)
		{
			Initialize(overwrite: true, quiet: false, calledFromRendererCallback: true);
		}

		protected virtual void Update()
		{
			if (!isUpdatedExternally && updateTiming == UpdateTiming.InUpdate)
			{
				UpdateOncePerFrame(DeltaTime);
			}
		}

		protected virtual void FixedUpdate()
		{
			if (!isUpdatedExternally && updateTiming == UpdateTiming.InFixedUpdate)
			{
				UpdateOncePerFrame(DeltaTime);
			}
		}

		protected virtual void LateUpdate()
		{
			if (!isUpdatedExternally && updateTiming == UpdateTiming.InLateUpdate)
			{
				UpdateOncePerFrame(DeltaTime);
			}
		}

		public virtual void UpdateOncePerFrame(float deltaTime)
		{
			if (frameOfLastUpdate != Time.frameCount)
			{
				MainThreadBeforeUpdateInternal();
				UpdateInternal(deltaTime, Time.frameCount);
			}
		}

		public virtual void MainThreadBeforeUpdateInternal()
		{
			if (skeletonRenderer == null || !skeletonRenderer.IsValid || skeletonRenderer.Freeze || !IsValid || skeletonRenderer.UpdateMode < UpdateMode.OnlyAnimationStatus)
			{
				skipUpdate = true;
				return;
			}
			skipUpdate = false;
			skeletonRenderer.GatherTransformMovementForPhysics();
			if (_BeforeUpdate != null)
			{
				_BeforeUpdate(this);
			}
		}

		public virtual void MainThreadAfterUpdateInternal()
		{
		}

		public virtual void UpdateExternal(int currentFrameCount, bool calledFromOnlyMainThread = true)
		{
			UpdateInternal(UsedExternalDeltaTime, currentFrameCount, calledFromOnlyMainThread);
		}

		public virtual void UpdateInternal(float deltaTime, int currentFrameCount, bool calledFromOnlyMainThread = true)
		{
			if (!skipUpdate)
			{
				frameOfLastUpdate = currentFrameCount;
				UpdateAnimationStatus(deltaTime);
				skeletonRenderer.ApplyTransformMovementToPhysics();
				if (skeletonRenderer.UpdateMode != UpdateMode.OnlyAnimationStatus)
				{
					ApplyAnimation(calledFromOnlyMainThread);
				}
			}
		}

		public virtual CoroutineIterator UpdateInternalSplit(CoroutineIterator coroutineIterator, int currentFrameCount)
		{
			if (coroutineIterator.IsDone)
			{
				return CoroutineIterator.Done;
			}
			uint num = coroutineIterator.State(1u);
			if (num != 0)
			{
				if (num != 1)
				{
					UnityEngine.Debug.LogError($"Internal coroutine logic error: SkeletonAnimationBase.UpdateInternalSplit state was {coroutineIterator.State(1u)}.", this);
					return CoroutineIterator.Done;
				}
			}
			else
			{
				if (skipUpdate)
				{
					return CoroutineIterator.Done;
				}
				frameOfLastUpdate = currentFrameCount;
				UpdateAnimationStatus(UsedExternalDeltaTime);
				skeletonRenderer.ApplyTransformMovementToPhysics();
				if (skeletonRenderer.UpdateMode == UpdateMode.OnlyAnimationStatus)
				{
					return CoroutineIterator.Done;
				}
			}
			return ApplyAnimationSplit(coroutineIterator.ToNestedCall(1)).FromNestedCall(1u, 1);
		}

		public virtual void Update(float deltaTime)
		{
			MainThreadBeforeUpdateInternal();
			UpdateInternal(deltaTime, Time.frameCount);
		}

		public virtual void ApplyAnimation(bool calledFromMainThread = true)
		{
			if (_BeforeApply != null)
			{
				_BeforeApply(this);
			}
			ApplyStateToSkeleton(calledFromMainThread);
			skeletonRenderer.AfterAnimationApplied(calledFromMainThread);
		}

		public virtual CoroutineIterator ApplyAnimationSplit(CoroutineIterator coroutineIterator)
		{
			if (coroutineIterator.IsDone)
			{
				return CoroutineIterator.Done;
			}
			switch (coroutineIterator.State(3u))
			{
			case 0u:
				if (_BeforeApply != null)
				{
					return coroutineIterator.YieldReturnAtState(1u, 3u);
				}
				goto case 2u;
			case 1u:
				_BeforeApply(this);
				return coroutineIterator.YieldReturnAtState(2u, 3u);
			case 2u:
				ApplyStateToSkeleton(calledFromMainThread: false);
				goto case 3u;
			case 3u:
				return skeletonRenderer.AfterAnimationAppliedSplit(coroutineIterator.ToNestedCall(2)).FromNestedCall(3u, 2);
			default:
				UnityEngine.Debug.LogError($"Internal coroutine logic error: SkeletonAnimationBase.ApplyAnimationSplit state was {coroutineIterator.State(3u)}.", this);
				return CoroutineIterator.Done;
			}
		}

		public void OnBecameVisibleFromMode(UpdateMode previousUpdateMode)
		{
			if (previousUpdateMode != UpdateMode.FullUpdate && previousUpdateMode != UpdateMode.EverythingExceptMesh)
			{
				Update(0f);
			}
		}

		protected abstract void UpdateAnimationStatus(float deltaTime);

		protected abstract void ApplyStateToSkeleton(bool calledFromMainThread = true);
	}
}
