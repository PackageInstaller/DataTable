namespace Spine.Unity
{
	[ExecuteAlways]
	[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonAnimation-Component")]
	[AddComponentMenu("Spine/SkeletonAnimation")]
	public class SkeletonAnimation : SkeletonAnimationBase, IAnimationStateComponent, ISpineComponent, IUpgradable
	{
		[FormerlySerializedAs("_animationName")]
		[SpineAnimation("", "", true, false, false)]
		[SerializeField]
		protected string animationName = "";

		public bool loop;

		public float timeScale = 1f;

		public bool unscaledTime;

		protected AnimationState state;

		public AnimationState AnimationState
		{
			get
			{
				Initialize(overwrite: false);
				return state;
			}
			set
			{
				state = value;
			}
		}

		public override bool IsValid
		{
			get
			{
				if (skeletonRenderer != null && skeletonRenderer.IsValid)
				{
					return state != null;
				}
				return false;
			}
		}

		public bool UnscaledTime
		{
			get
			{
				return unscaledTime;
			}
			set
			{
				unscaledTime = value;
			}
		}

		public string AnimationName
		{
			get
			{
				if (!IsValid)
				{
					return animationName;
				}
				return state.GetTrack(0)?.Animation.Name;
			}
			set
			{
				Initialize(overwrite: false);
				if (!IsValid)
				{
					animationName = value;
					return;
				}
				if (animationName == value)
				{
					TrackEntry track = state.GetTrack(0);
					if (track != null && track.Loop == loop)
					{
						return;
					}
				}
				animationName = value;
				if (string.IsNullOrEmpty(value))
				{
					state.ClearTrack(0);
					return;
				}
				SkeletonData skeletonData = skeletonRenderer.SkeletonDataAsset.GetSkeletonData(quiet: false);
				if (skeletonData != null)
				{
					Animation animation = skeletonData.FindAnimation(value);
					if (animation != null)
					{
						state.SetAnimation(0, animation, loop);
					}
				}
			}
		}

		public override float UsedExternalDeltaTime
		{
			get
			{
				if (!unscaledTime)
				{
					return SkeletonAnimationBase.ExternalDeltaTime;
				}
				return SkeletonAnimationBase.ExternalUnscaledDeltaTime;
			}
		}

		protected override float DeltaTime
		{
			get
			{
				if (!unscaledTime)
				{
					return Time.deltaTime;
				}
				return Time.unscaledDeltaTime;
			}
		}

		public override void MainThreadBeforeUpdateInternal()
		{
			base.MainThreadBeforeUpdateInternal();
			if (isUpdatedExternally && state != null)
			{
				state.DelayListenerNotifications();
			}
		}

		public override void MainThreadAfterUpdateInternal()
		{
			base.MainThreadAfterUpdateInternal();
			if (isUpdatedExternally && state != null)
			{
				state.IssueDelayedListenerNotifications();
			}
		}

		public override void ClearAnimationState()
		{
			if (state != null)
			{
				state.ClearTracks();
			}
		}

		public override void InitializeAnimationComponent()
		{
			base.InitializeAnimationComponent();
			if (skeletonRenderer.IsValid)
			{
				AnimationStateData animationStateData = skeletonRenderer.SkeletonDataAsset.GetAnimationStateData();
				state = new AnimationState(animationStateData);
				state.Dispose += OnAnimationDisposed;
				if (state != null)
				{
					UpdateInitialAnimation();
				}
			}
		}

		protected virtual void OnAnimationDisposed(TrackEntry entry)
		{
			UpdateMode updateMode = skeletonRenderer.UpdateMode;
			if (updateMode != UpdateMode.FullUpdate && updateMode != UpdateMode.EverythingExceptMesh)
			{
				entry.Animation.Apply(skeleton, 0f, 0f, loop: false, null, 0f, MixFrom.Setup, add: false, mixOut: true, appliedPose: false);
			}
		}

		public virtual void UpdateInitialAnimation()
		{
			state.ClearTrack(0);
			if (string.IsNullOrEmpty(animationName))
			{
				return;
			}
			SkeletonData skeletonData = skeletonRenderer.SkeletonDataAsset.GetSkeletonData(quiet: false);
			if (skeletonData != null)
			{
				Animation animation = skeletonData.FindAnimation(animationName);
				if (animation != null)
				{
					state.SetAnimation(0, animation, loop);
				}
			}
		}

		protected override void UpdateAnimationStatus(float deltaTime)
		{
			deltaTime *= timeScale;
			if (state != null)
			{
				state.Update(deltaTime);
				skeleton.Update(deltaTime);
				if (skeletonRenderer.UpdateMode == UpdateMode.OnlyAnimationStatus)
				{
					state.ApplyEventTimelinesOnly(skeleton, issueEvents: false);
				}
			}
		}

		protected override void ApplyStateToSkeleton(bool calledFromMainThread)
		{
			if (skeletonRenderer.UpdateMode != UpdateMode.OnlyEventTimelines)
			{
				state.Apply(skeletonRenderer.Skeleton);
			}
			else
			{
				state.ApplyEventTimelinesOnly(skeletonRenderer.Skeleton);
			}
		}

		public static SkeletonComponents<SkeletonRenderer, SkeletonAnimation> AddToGameObject(GameObject gameObject, SkeletonDataAsset skeletonDataAsset, bool quiet = false)
		{
			return SkeletonRenderer.AddSpineComponents<SkeletonRenderer, SkeletonAnimation>(gameObject, skeletonDataAsset, quiet);
		}

		public static SkeletonComponents<SkeletonRenderer, SkeletonAnimation> NewSkeletonAnimationGameObject(SkeletonDataAsset skeletonDataAsset, bool quiet = false)
		{
			return SkeletonRenderer.NewSpineGameObject<SkeletonRenderer, SkeletonAnimation>(skeletonDataAsset, quiet);
		}
	}
}
