namespace Animancer
{
	[AddComponentMenu("Animancer/Animancer Component")]
	[DefaultExecutionOrder(-5000)]
	public class AnimancerComponent : MonoBehaviour, IAnimancerComponent, IEnumerator, IAnimationClipSource, IAnimationClipCollection
	{
		public enum DisableAction
		{
			Stop,
			Pause,
			Continue,
			Reset,
			Destroy
		}

		public const int DefaultExecutionOrder = -5000;

		[SerializeField]
		[Tooltip("Animancer works by using Unity's Playables API to control an Animator component.\n\nThe Animator's Controller field should be empty unless you intend to use it.")]
		private Animator _Animator;

		[Tooltip("An optional Transition Library which can modify the way Animancer transitions between animations.")]
		[SerializeField]
		private TransitionLibraryAsset _Transitions;

		private AnimancerGraph _Graph;

		[SerializeField]
		[Tooltip("Determines what happens when this component is disabled or its GameObject becomes inactive (i.e. in OnDisable):\n• [Stop] and reset all animations\n• [Pause] to later resume from the current state\n• [Continue] playing while inactive\n• [Reset] to the original values\n• [Destroy] all layers and states\n• If you're only destroying objects and not disabling them, using Continue is the most efficient because it avoids wasting performance stopping things that will be destroyed anyway.")]
		private DisableAction _ActionOnDisable;

		private IAnimationContext _animationContext;

		public Animator Animator
		{
			get
			{
				return _Animator;
			}
			set
			{
				_Animator = value;
				if (IsGraphInitialized)
				{
					_Graph.DestroyOutput();
					_Graph.CreateOutput(value, this);
				}
			}
		}

		public TransitionLibraryAsset Transitions
		{
			get
			{
				return _Transitions;
			}
			set
			{
				_Transitions = value;
				if (IsGraphInitialized)
				{
					_Graph.Transitions = value?.Library;
				}
			}
		}

		public AnimancerGraph Graph
		{
			get
			{
				InitializeGraph();
				return _Graph;
			}
		}

		public bool IsGraphInitialized
		{
			get
			{
				if (_Graph != null)
				{
					return _Graph.IsValidOrDispose();
				}
				return false;
			}
		}

		public AnimancerLayerList Layers => Graph.Layers;

		public AnimancerStateDictionary States => Graph.States;

		public ParameterDictionary Parameters => Graph.Parameters;

		public NamedEventDictionary Events => Graph.Events;

		public ref DisableAction ActionOnDisable => ref _ActionOnDisable;

		bool IAnimancerComponent.ResetOnDisable => _ActionOnDisable == DisableAction.Reset;

		public AnimatorUpdateMode UpdateMode
		{
			get
			{
				return _Animator.updateMode;
			}
			set
			{
				_Animator.updateMode = value;
				if (IsGraphInitialized)
				{
					_Graph.UpdateMode = ((value != AnimatorUpdateMode.UnscaledTime) ? DirectorUpdateMode.GameTime : DirectorUpdateMode.UnscaledGameTime);
				}
			}
		}

		object IEnumerator.Current => null;

		public IAnimationContext AnimationContext
		{
			get
			{
				if (_animationContext == null)
				{
					_animationContext = new AnimationContextWrapper();
				}
				return _animationContext;
			}
		}

		public static implicit operator AnimancerGraph(AnimancerComponent animancer)
		{
			return animancer.Graph;
		}

		public static implicit operator AnimancerLayer(AnimancerComponent animancer)
		{
			return animancer.Graph.Layers[0];
		}

		protected virtual void OnEnable()
		{
			if (IsGraphInitialized)
			{
				_Graph.UnpauseGraph();
			}
		}

		protected virtual void OnDisable()
		{
			if (IsGraphInitialized)
			{
				switch (_ActionOnDisable)
				{
				case DisableAction.Stop:
					_Graph.Stop();
					_Graph.PauseGraph();
					break;
				case DisableAction.Pause:
					_Graph.PauseGraph();
					break;
				case DisableAction.Reset:
					_Graph.Stop();
					_Animator.Rebind();
					_Graph.PauseGraph();
					break;
				case DisableAction.Destroy:
					_Graph.Destroy();
					_Graph = null;
					break;
				default:
					throw new ArgumentOutOfRangeException("ActionOnDisable");
				case DisableAction.Continue:
					break;
				}
			}
		}

		public void InitializeGraph()
		{
			if (!IsGraphInitialized)
			{
				TryGetAnimator();
				_Graph = new AnimancerGraph(_Transitions?.Library);
				_Graph.CreateOutput(_Animator, this);
				OnInitializeGraph();
			}
		}

		public void InitializePlayable(AnimancerGraph graph)
		{
			if (IsGraphInitialized)
			{
				throw new InvalidOperationException("The AnimancerGraph is already initialized. Either call this method before anything else uses it or call animancerComponent.Graph.Destroy before re-initializing it.");
			}
			TryGetAnimator();
			_Graph = graph;
			_Graph.Transitions = _Transitions?.Library;
			_Graph.CreateOutput(_Animator, this);
			OnInitializeGraph();
		}

		protected virtual void OnInitializeGraph()
		{
		}

		public bool TryGetAnimator()
		{
			if (!(_Animator != null))
			{
				return TryGetComponent<Animator>(out _Animator);
			}
			return true;
		}

		protected virtual void OnDestroy()
		{
			if (IsGraphInitialized)
			{
				_Graph.Destroy();
				_Graph = null;
			}
		}

		public virtual object GetKey(AnimationClip clip)
		{
			return clip;
		}

		public AnimancerState Play(AnimationClip clip)
		{
			return Graph.Layers[0].Play(States.GetOrCreate(clip));
		}

		public AnimancerState Play(AnimancerState state)
		{
			return Graph.Layers[0].Play(state);
		}

		public AnimancerState Play(AnimationClip clip, float fadeDuration, FadeMode mode = FadeMode.FixedSpeed)
		{
			return Graph.Layers[0].Play(States.GetOrCreate(clip), fadeDuration, mode);
		}

		public AnimancerState Play(AnimancerState state, float fadeDuration, FadeMode mode = FadeMode.FixedSpeed)
		{
			return Graph.Layers[0].Play(state, fadeDuration, mode);
		}

		public AnimancerState Play(ITransition transition)
		{
			return Graph.Layers[0].Play(transition);
		}

		public AnimancerState Play(ITransition transition, float fadeDuration, FadeMode mode = FadeMode.FixedSpeed)
		{
			return Graph.Layers[0].Play(transition, fadeDuration, mode);
		}

		public AnimancerState TryPlay(object key)
		{
			return Graph.Layers[0].TryPlay(key);
		}

		public AnimancerState TryPlay(IHasKey hasKey)
		{
			return TryPlay(hasKey.Key);
		}

		public AnimancerState TryPlay(object key, float fadeDuration, FadeMode mode = FadeMode.FixedSpeed)
		{
			return Graph.Layers[0].TryPlay(key, fadeDuration, mode);
		}

		public AnimancerState TryPlay(IHasKey hasKey, float fadeDuration, FadeMode mode = FadeMode.FixedSpeed)
		{
			return TryPlay(hasKey.Key, fadeDuration, mode);
		}

		public AnimancerState Stop(AnimationClip clip)
		{
			return Stop(GetKey(clip));
		}

		public AnimancerState Stop(IHasKey hasKey)
		{
			return _Graph?.Stop(hasKey);
		}

		public AnimancerState Stop(object key)
		{
			return _Graph?.Stop(key);
		}

		public void Stop()
		{
			if (IsGraphInitialized)
			{
				_Graph.Stop();
			}
		}

		public bool IsPlaying(AnimationClip clip)
		{
			return IsPlaying(GetKey(clip));
		}

		public bool IsPlaying(IHasKey hasKey)
		{
			if (IsGraphInitialized)
			{
				return _Graph.IsPlaying(hasKey);
			}
			return false;
		}

		public bool IsPlaying(object key)
		{
			if (IsGraphInitialized)
			{
				return _Graph.IsPlaying(key);
			}
			return false;
		}

		public bool IsPlaying()
		{
			if (IsGraphInitialized)
			{
				return _Graph.IsPlaying();
			}
			return false;
		}

		public bool IsPlayingClip(AnimationClip clip)
		{
			if (IsGraphInitialized)
			{
				return _Graph.IsPlayingClip(clip);
			}
			return false;
		}

		public void Evaluate()
		{
			Graph.Evaluate();
		}

		public void Evaluate(float deltaTime)
		{
			Graph.Evaluate(deltaTime);
		}

		bool IEnumerator.MoveNext()
		{
			if (IsGraphInitialized)
			{
				return ((IEnumerator)_Graph).MoveNext();
			}
			return false;
		}

		void IEnumerator.Reset()
		{
		}

		public void GetAnimationClips(List<AnimationClip> clips)
		{
			HashSet<AnimationClip> hashSet = SetPool.Acquire<AnimationClip>();
			hashSet.UnionWith(clips);
			GatherAnimationClips(hashSet);
			clips.Clear();
			clips.AddRange(hashSet);
			SetPool.Release(hashSet);
		}

		public virtual void GatherAnimationClips(ICollection<AnimationClip> clips)
		{
			if (IsGraphInitialized)
			{
				_Graph.GatherAnimationClips(clips);
			}
		}

		public void ClearContext()
		{
			if (_animationContext != null)
			{
				_animationContext.Dispose();
				_animationContext = null;
			}
		}
	}
}
