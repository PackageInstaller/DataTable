namespace Spine.Unity
{
	public interface ISkeletonAnimation : IHasSkeletonRenderer, ISpineComponent
	{
		MonoBehaviour Component { get; }

		Skeleton Skeleton { get; }

		bool IsValid { get; }

		UpdateMode UpdateMode { get; set; }

		UpdateTiming UpdateTiming { get; set; }

		event SkeletonAnimationDelegate OnAnimationRebuild;

		event SkeletonAnimationDelegate BeforeUpdate;

		event SkeletonAnimationDelegate BeforeApply;

		event SkeletonRendererDelegate UpdateLocal;

		event SkeletonRendererDelegate UpdateWorld;

		event SkeletonRendererDelegate UpdateComplete;

		void EnsureRendererEventsSubscribed();

		void Initialize(bool overwrite, bool quiet = false, bool calledFromRendererCallback = false);

		void InitializeAnimationComponent();

		void ClearAnimationState();

		void ApplyAnimation(bool calledFromMainThread = true);

		CoroutineIterator ApplyAnimationSplit(CoroutineIterator coroutineIterator);

		void UpdateOncePerFrame(float deltaTime);

		void Update(float deltaTime);

		void OnBecameVisibleFromMode(UpdateMode previousUpdateMode);
	}
}
