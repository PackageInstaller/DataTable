namespace Animancer
{
	public class AnimancerGraph : AnimancerNodeBase, IAnimationClipCollection, ICopyable<AnimancerGraph>, IEnumerator, IHasDescription
	{
		private static float _DefaultFadeDuration = 0.25f;

		internal PlayableGraph _PlayableGraph;

		internal Playable _PreUpdatePlayable;

		private AnimancerLayerList _Layers;

		public readonly AnimancerStateDictionary States;

		private ParameterDictionary _Parameters;

		internal NamedEventDictionary _Events;

		private readonly IUpdatable.List _PreUpdatables = new IUpdatable.List();

		private readonly IUpdatable.List _PostUpdatables = new IUpdatable.List();

		private bool _KeepChildrenConnected;

		private bool _SkipFirstFade;

		private PlayableOutput _Output;

		[NonSerialized]
		private bool _isFinalized;

		private List<IDisposable> _Disposables;

		private bool _ApplyAnimatorIK;

		private bool _ApplyFootIK;

		private bool _IsGraphPlaying = true;

		private const string NoPlayable = "No Playable";

		public static float DefaultFadeDuration
		{
			get
			{
				return _DefaultFadeDuration;
			}
			set
			{
				_DefaultFadeDuration = value;
			}
		}

		public PlayableGraph PlayableGraph => _PlayableGraph;

		public override AnimancerLayer Layer => null;

		public override int ChildCount => _Layers.Count;

		public AnimancerLayerList Layers
		{
			get
			{
				return _Layers;
			}
			set
			{
				_Playable = value.Playable;
				if (_Layers != null && _Playable.IsValid())
				{
					int count = _Layers.Count;
					for (int i = 0; i < count; i++)
					{
						Playable input = _Playable.GetInput(i);
						if (input.IsValid())
						{
							_Playable.DisconnectInput(i);
							_PlayableGraph.Connect(_Playable, input, i, _Layers[i].Weight);
						}
					}
					_PreUpdatePlayable.DisconnectInput(0);
				}
				_Layers = value;
				_PlayableGraph.Connect(_PreUpdatePlayable, _Playable, 0, 1f);
			}
		}

		public ParameterDictionary Parameters => _Parameters ?? (_Parameters = new ParameterDictionary());

		public bool HasParameters => _Parameters != null;

		public NamedEventDictionary Events => _Events ?? (_Events = new NamedEventDictionary());

		public bool HasEvents => _Events != null;

		public TransitionLibrary Transitions { get; set; }

		public BlendConfigMap BlendConfigMap { get; set; }

		public IReadOnlyIndexedList<IUpdatable> PreUpdatables => _PreUpdatables;

		public IReadOnlyIndexedList<IUpdatable> PostUpdatables => _PostUpdatables;

		public IAnimancerComponent Component { get; private set; }

		public DirectorUpdateMode UpdateMode
		{
			get
			{
				return _PlayableGraph.GetTimeUpdateMode();
			}
			set
			{
				_PlayableGraph.SetTimeUpdateMode(value);
			}
		}

		public override bool KeepChildrenConnected => _KeepChildrenConnected;

		public bool SkipFirstFade
		{
			get
			{
				return _SkipFirstFade;
			}
			set
			{
				_SkipFirstFade = value;
				if (!value && _Layers.Count < 2)
				{
					_Layers.Count = 1;
					Playable.SetInputCount(2);
				}
			}
		}

		public PlayableOutput Output
		{
			get
			{
				if (!_Output.IsOutputValid())
				{
					_Output = _PlayableGraph.FindOutput(_PreUpdatePlayable);
				}
				return _Output;
			}
		}

		public List<IDisposable> Disposables => _Disposables ?? (_Disposables = new List<IDisposable>());

		public override bool ApplyAnimatorIK
		{
			get
			{
				return _ApplyAnimatorIK;
			}
			set
			{
				_ApplyAnimatorIK = value;
				for (int num = _Layers.Count - 1; num >= 0; num--)
				{
					_Layers.GetLayer(num).ApplyAnimatorIK = value;
				}
			}
		}

		public override bool ApplyFootIK
		{
			get
			{
				return _ApplyFootIK;
			}
			set
			{
				_ApplyFootIK = value;
				for (int num = _Layers.Count - 1; num >= 0; num--)
				{
					_Layers.GetLayer(num).ApplyFootIK = value;
				}
			}
		}

		object IEnumerator.Current => null;

		public bool IsGraphPlaying
		{
			get
			{
				return _IsGraphPlaying;
			}
			set
			{
				if (value)
				{
					UnpauseGraph();
				}
				else
				{
					PauseGraph();
				}
			}
		}

		public static AnimancerGraph Current { get; private set; }

		public static float DeltaTime { get; private set; }

		public ulong FrameID { get; private set; }

		public static implicit operator PlayableGraph(AnimancerGraph animancer)
		{
			return animancer.PlayableGraph;
		}

		protected internal override AnimancerNode GetChildNode(int index)
		{
			return _Layers[index];
		}

		public void SetKeepChildrenConnected(bool value)
		{
			if (_KeepChildrenConnected == value)
			{
				return;
			}
			_KeepChildrenConnected = value;
			if (value)
			{
				for (int num = _Layers.Count - 1; num >= 0; num--)
				{
					_Layers.GetLayer(num).ConnectAllStates();
				}
			}
			else
			{
				for (int num2 = _Layers.Count - 1; num2 >= 0; num2--)
				{
					_Layers.GetLayer(num2).DisconnectInactiveStates();
				}
			}
		}

		public AnimancerGraph(PlayableGraph graph, TransitionLibrary transitions = null)
		{
			_PlayableGraph = graph;
			Transitions = transitions;
			Graph = this;
			_PreUpdatePlayable = UpdatableListPlayable.Create(this, 2, _PreUpdatables);
			ScriptPlayable<UpdatableListPlayable> source = UpdatableListPlayable.Create(this, 0, _PostUpdatables);
			_PlayableGraph.Connect(source, 0, _PreUpdatePlayable, 1);
			States = new AnimancerStateDictionary(this);
		}

		public AnimancerGraph(TransitionLibrary transitions = null)
			: this(CreateGraph(), transitions)
		{
		}

		public static PlayableGraph CreateGraph()
		{
			return PlayableGraph.Create();
		}

		[Conditional("UNITY_EDITOR")]
		public static void SetNextGraphName(string name)
		{
		}

		public void CreateOutput(IAnimancerComponent animancer)
		{
			CreateOutput(animancer.Animator, animancer);
		}

		public void CreateOutput(Animator animator, IAnimancerComponent animancer)
		{
			if (Layers == null)
			{
				AnimancerLayerList animancerLayerList = (Layers = new AnimancerLayerMixerList(this));
			}
			Component = animancer;
			SkipFirstFade = animator.isHuman || animator.runtimeAnimatorController == null;
			AnimancerEvent.Invoker.Initialize(animator.updateMode);
			AnimationPlayableUtilities.Play(animator, _PreUpdatePlayable, _PlayableGraph);
			_IsGraphPlaying = true;
		}

		public void InsertOutputPlayable(Playable playable)
		{
			PlayableOutput output = Output;
			_PlayableGraph.Connect(playable, output.GetSourcePlayable(), 0, 1f);
			output.SetSourcePlayable(playable);
		}

		public AnimationScriptPlayable InsertOutputJob<T>(T data) where T : struct, IAnimationJob
		{
			AnimationScriptPlayable animationScriptPlayable = AnimationScriptPlayable.Create(_PlayableGraph, data, 1);
			InsertOutputPlayable(animationScriptPlayable);
			return animationScriptPlayable;
		}

		void ICopyable<AnimancerGraph>.CopyFrom(AnimancerGraph copyFrom, CloneContext context)
		{
			CopyFrom(copyFrom, context);
		}

		public void CopyFrom(AnimancerGraph copyFrom, bool includeInactiveStates = false)
		{
			CloneContext cloneContext = CloneContext.Pool.Instance.Acquire();
			CopyFrom(copyFrom, cloneContext, includeInactiveStates);
			CloneContext.Pool.Instance.Release(cloneContext);
		}

		public void CopyFrom(AnimancerGraph copyFrom, CloneContext context, bool includeInactiveStates = false)
		{
			if (copyFrom == this)
			{
				return;
			}
			bool willCloneUpdatables = context.WillCloneUpdatables;
			context.WillCloneUpdatables = true;
			Speed = copyFrom.Speed;
			SetKeepChildrenConnected(copyFrom.KeepChildrenConnected);
			SkipFirstFade = copyFrom.SkipFirstFade;
			IsGraphPlaying = copyFrom.IsGraphPlaying;
			FrameID = copyFrom.FrameID;
			context[copyFrom] = this;
			foreach (AnimancerState state2 in copyFrom.States)
			{
				if (States.TryGet(state2.Key, out var state))
				{
					context[state2] = state;
				}
			}
			int count = copyFrom._Layers.Count;
			for (int i = 0; i < count; i++)
			{
				AnimancerLayer key = copyFrom._Layers[i];
				AnimancerLayer value = _Layers[i];
				context[key] = value;
			}
			for (int j = 0; j < count; j++)
			{
				AnimancerLayer copyFrom2 = copyFrom._Layers[j];
				AnimancerLayer animancerLayer = _Layers[j];
				animancerLayer.CopyFrom(copyFrom2, context);
				animancerLayer.CopyStatesFrom(copyFrom2, context, includeInactiveStates);
			}
			for (int k = count; k < _Layers.Count; k++)
			{
				_Layers[k].Stop();
			}
			_PreUpdatables.CloneFrom(copyFrom._PreUpdatables, context);
			_PostUpdatables.CloneFrom(copyFrom._PostUpdatables, context);
			context.WillCloneUpdatables = willCloneUpdatables;
		}

		public bool IsValidOrDispose()
		{
			if (_PlayableGraph.IsValid())
			{
				return true;
			}
			DisposeAll();
			return false;
		}

		public void Destroy()
		{
			OnGraphDestroyed();
			if (_PlayableGraph.IsValid())
			{
				_PlayableGraph.Destroy();
			}
		}

		public void DestroyPlayables()
		{
			OnGraphDestroyed();
			if (_PlayableGraph.IsValid())
			{
				_PlayableGraph.DestroySubgraph(_PreUpdatePlayable);
			}
		}

		public bool DestroyOutput()
		{
			PlayableOutput output = Output;
			if (!output.IsOutputValid())
			{
				return false;
			}
			_PlayableGraph.DestroyOutput(output);
			return true;
		}

		~AnimancerGraph()
		{
			_isFinalized = true;
			OnGraphDestroyed();
		}

		private void OnGraphDestroyed()
		{
			if (_Layers != null)
			{
				int count = _Layers.Count;
				for (int i = 0; i < count; i++)
				{
					_Layers[i].OnGraphDestroyed();
				}
			}
			DisposeAll();
		}

		private void DisposeAll()
		{
			if (_Disposables == null || _Disposables.Count == 0)
			{
				return;
			}
			GC.SuppressFinalize(this);
			AnimancerGraph current = Current;
			Current = this;
			int num = _Disposables.Count;
			while (true)
			{
				try
				{
					while (--num >= 0)
					{
						_Disposables[num].Dispose();
					}
					_Disposables.Clear();
				}
				catch (Exception exception)
				{
					if (!_isFinalized)
					{
						UnityEngine.Debug.LogException(exception, Component as UnityEngine.Object);
					}
					continue;
				}
				break;
			}
			Current = current;
		}

		public object GetKey(AnimationClip clip)
		{
			if (Component == null)
			{
				return clip;
			}
			return Component.GetKey(clip);
		}

		public AnimancerState Stop(IHasKey hasKey)
		{
			return Stop(hasKey.Key);
		}

		public AnimancerState Stop(object key)
		{
			if (States.TryGet(key, out var state))
			{
				state.Stop();
			}
			return state;
		}

		public void Stop()
		{
			for (int num = _Layers.Count - 1; num >= 0; num--)
			{
				_Layers.GetLayer(num).Stop();
			}
		}

		public bool IsPlaying(IHasKey hasKey)
		{
			return IsPlaying(hasKey.Key);
		}

		public bool IsPlaying(object key)
		{
			if (States.TryGet(key, out var state))
			{
				return state.IsPlaying;
			}
			return false;
		}

		public bool IsPlaying()
		{
			if (!_IsGraphPlaying)
			{
				return false;
			}
			for (int num = _Layers.Count - 1; num >= 0; num--)
			{
				if (_Layers.GetLayer(num).IsAnyStatePlaying())
				{
					return true;
				}
			}
			return false;
		}

		public bool IsPlayingClip(AnimationClip clip)
		{
			if (!_IsGraphPlaying)
			{
				return false;
			}
			for (int num = _Layers.Count - 1; num >= 0; num--)
			{
				if (_Layers.GetLayer(num).IsPlayingClip(clip))
				{
					return true;
				}
			}
			return false;
		}

		public float GetTotalWeight()
		{
			float num = 0f;
			for (int num2 = _Layers.Count - 1; num2 >= 0; num2--)
			{
				num += _Layers.GetLayer(num2).GetTotalChildWeight();
			}
			return num;
		}

		public void GatherAnimationClips(ICollection<AnimationClip> clips)
		{
			_Layers.GatherAnimationClips(clips);
		}

		bool IEnumerator.MoveNext()
		{
			for (int num = _Layers.Count - 1; num >= 0; num--)
			{
				if (_Layers.GetLayer(num).IsPlayingAndNotEnding())
				{
					return true;
				}
			}
			return false;
		}

		void IEnumerator.Reset()
		{
		}

		public void UnpauseGraph()
		{
			if (!_IsGraphPlaying)
			{
				_PlayableGraph.Play();
				_IsGraphPlaying = true;
			}
		}

		public void PauseGraph()
		{
			if (_IsGraphPlaying)
			{
				_PlayableGraph.Stop();
				_IsGraphPlaying = false;
			}
		}

		public void Evaluate()
		{
			_PlayableGraph.Evaluate();
			AnimancerEvent.Invoker.InvokeAllAndClear();
		}

		public void Evaluate(float deltaTime)
		{
			_PlayableGraph.Evaluate(deltaTime);
			AnimancerEvent.Invoker.InvokeAllAndClear();
		}

		public void AppendDescription(StringBuilder text, string separator = "\n")
		{
			text.AppendField(null, "AnimancerGraph", Component);
			separator += "    ";
			string separator2 = separator + "    ";
			text.AppendField(separator, "Layer Count", _Layers.Count);
			AnimancerNode.AppendIKDetails(text, separator, this);
			int count = _Layers.Count;
			for (int i = 0; i < count; i++)
			{
				text.Append(separator);
				_Layers[i].AppendDescription(text, separator2);
			}
			States.AppendDescriptionOrOrphans(text, separator);
			text.AppendLine();
			AppendInternalDetails(text, "    ", separator + "    ");
			AppendGraphDetails(text, separator);
		}

		public void AppendInternalDetails(StringBuilder text, string sectionPrefix, string itemPrefix)
		{
			AppendAll(text, sectionPrefix, itemPrefix, _PreUpdatables, "Pre Updatables");
			text.AppendLine();
			AppendAll(text, sectionPrefix, itemPrefix, _PostUpdatables, "Post Updatables");
			text.AppendLine();
			AppendAll(text, sectionPrefix, itemPrefix, _Disposables, "Disposables");
		}

		private static void AppendAll(StringBuilder text, string sectionPrefix, string itemPrefix, ICollection collection, string name)
		{
			int value = collection?.Count ?? 0;
			text.AppendField(sectionPrefix, name, value);
			if (collection == null)
			{
				return;
			}
			string separator = itemPrefix + "    ";
			foreach (object item in collection)
			{
				text.Append(itemPrefix);
				if (item is AnimancerNode animancerNode)
				{
					text.Append(animancerNode.GetPath());
				}
				else
				{
					text.AppendDescription(item, separator);
				}
			}
		}

		public void AppendGraphDetails(StringBuilder text, string itemPrefix = "\n", string indent = "    ")
		{
			string itemPrefix2 = itemPrefix + indent;
			int outputCount = _PlayableGraph.GetOutputCount();
			for (int i = 0; i < outputCount; i++)
			{
				PlayableOutput output = _PlayableGraph.GetOutput(i);
				text.Append(itemPrefix).Append(output.GetPlayableOutputType().Name);
				text.Append(": ");
				Playable sourcePlayable = output.GetSourcePlayable();
				AppendGraphDetails(text, sourcePlayable, itemPrefix2, indent);
			}
		}

		private void AppendGraphDetails(StringBuilder text, Playable playable, string itemPrefix = "\n", string indent = "    ")
		{
			text.Append(itemPrefix);
			if (!playable.IsValid())
			{
				text.Append("No Playable");
				return;
			}
			text.Append(playable.GetPlayableType().Name);
			int inputCount = playable.GetInputCount();
			if (inputCount != 0)
			{
				itemPrefix += indent;
				for (int i = 0; i < inputCount; i++)
				{
					Playable input = playable.GetInput(i);
					AppendGraphDetails(text, input, itemPrefix, indent);
				}
			}
		}

		public void RequirePreUpdate(IUpdatable updatable)
		{
			_PreUpdatables.Add(updatable);
		}

		public void RequirePostUpdate(IUpdatable updatable)
		{
			_PostUpdatables.Add(updatable);
		}

		public void CancelPreUpdate(IUpdatable updatable)
		{
			_PreUpdatables.Remove(updatable);
		}

		public void CancelPostUpdate(IUpdatable updatable)
		{
			_PostUpdatables.Remove(updatable);
		}

		internal void UpdateAll(IUpdatable.List updatables, float deltaTime, ulong frameID)
		{
			AnimancerGraph current = Current;
			Current = this;
			DeltaTime = deltaTime;
			updatables.UpdateAll();
			if (FrameID != frameID)
			{
				FrameID = frameID;
			}
			else
			{
				for (int num = _Layers.Count - 1; num >= 0; num--)
				{
					_Layers[num].UpdateEvents();
				}
			}
			Current = current;
		}

		[Conditional("UNITY_ASSERTIONS")]
		private void AssertPreUpdate()
		{
		}
	}
}
