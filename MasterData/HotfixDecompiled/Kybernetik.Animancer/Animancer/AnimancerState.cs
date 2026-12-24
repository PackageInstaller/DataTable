namespace Animancer
{
	public abstract class AnimancerState : AnimancerNode, IAnimationClipCollection, ICloneable<AnimancerState>, ICopyable<AnimancerState>
	{
		internal readonly struct Indexer(AnimancerGraph graph, Playable parentPlayable) : IIndexer<AnimancerState>
		{
			public readonly AnimancerGraph Graph = graph;

			public readonly Playable ParentPlayable = parentPlayable;

			public int GetIndex(AnimancerState state)
			{
				return state._ActiveIndex;
			}

			public void SetIndex(AnimancerState state, int index)
			{
				if (!Graph.KeepChildrenConnected && state._ActiveIndex < 0)
				{
					Graph._PlayableGraph.Connect(ParentPlayable, state._Playable, state.Index, state.Weight);
				}
				state._ActiveIndex = index;
			}

			public void ClearIndex(AnimancerState state)
			{
				if (!Graph.KeepChildrenConnected)
				{
					Graph._PlayableGraph.Disconnect(ParentPlayable, state.Index);
				}
				state._ActiveIndex = -1;
			}
		}

		internal class ActiveList : IndexedList<AnimancerState, Indexer>
		{
			public new static int DefaultCapacity { get; set; } = 4;

			public ActiveList(Indexer accessor)
				: base(DefaultCapacity, accessor)
			{
			}
		}

		private AnimancerEvent.Dispatcher _EventDispatcher;

		internal object _Key;

		private bool _IsPlaying;

		internal int _ActiveIndex = -1;

		private double _Time;

		private ulong _TimeFrameID;

		public AnimancerEvent.Sequence OwnedEvents
		{
			get
			{
				if (_EventDispatcher == null)
				{
					_EventDispatcher = new AnimancerEvent.Dispatcher(this);
				}
				_EventDispatcher.InitializeEvents(out var events);
				return events;
			}
			set
			{
				if (value != null)
				{
					(_EventDispatcher ?? (_EventDispatcher = new AnimancerEvent.Dispatcher(this))).SetEvents(value, isOwned: true);
				}
				else
				{
					_EventDispatcher = null;
				}
			}
		}

		public AnimancerEvent.Sequence SharedEvents
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return _EventDispatcher?.Events;
			}
			set
			{
				if (value != null)
				{
					(_EventDispatcher ?? (_EventDispatcher = new AnimancerEvent.Dispatcher(this))).SetEvents(value, isOwned: false);
				}
				else
				{
					_EventDispatcher = null;
				}
			}
		}

		public bool HasEvents => _EventDispatcher != null;

		public bool HasOwnedEvents
		{
			get
			{
				if (_EventDispatcher != null)
				{
					return _EventDispatcher.HasOwnEvents;
				}
				return false;
			}
		}

		public static bool RaiseEventsDuringFadeOut { get; set; }

		internal bool ShouldRaiseEvents
		{
			get
			{
				if (!(TargetWeight > 0f))
				{
					return RaiseEventsDuringFadeOut;
				}
				return true;
			}
		}

		public int LayerIndex
		{
			get
			{
				if (Parent == null)
				{
					return -1;
				}
				return Parent.Layer?.Index ?? (-1);
			}
			set
			{
				SetParent((value >= 0) ? Graph.Layers[value] : null);
			}
		}

		public object Key
		{
			get
			{
				return _Key;
			}
			set
			{
				if (Graph == null)
				{
					_Key = value;
					return;
				}
				Graph.States.Unregister(this);
				_Key = value;
				Graph.States.Register(this);
			}
		}

		public virtual AnimationClip Clip
		{
			get
			{
				return null;
			}
			set
			{
				throw new NotSupportedException(string.Format("{0} doesn't support setting the {1}.", GetType(), "Clip"));
			}
		}

		public virtual UnityEngine.Object MainObject
		{
			get
			{
				return null;
			}
			set
			{
				throw new NotSupportedException(string.Format("{0} doesn't support setting the {1}.", GetType(), "MainObject"));
			}
		}

		public virtual Vector3 AverageVelocity => default;

		public bool IsPlaying
		{
			get
			{
				return _IsPlaying;
			}
			set
			{
				SetIsPlaying(value);
				UpdateIsActive();
			}
		}

		public bool IsCurrent
		{
			get
			{
				if (_IsPlaying)
				{
					return TargetWeight > 0f;
				}
				return false;
			}
		}

		public bool IsStopped
		{
			get
			{
				if (!_IsPlaying)
				{
					return Weight == 0f;
				}
				return false;
			}
		}

		public bool IsActive => _ActiveIndex >= 0;

		internal bool ShouldBeActive
		{
			get
			{
				if (!IsPlaying && !(Weight > 0f))
				{
					return FadeGroup != null;
				}
				return true;
			}
			set
			{
				_ActiveIndex = ((!value) ? (-1) : 0);
			}
		}

		public float Time
		{
			get
			{
				return (float)TimeD;
			}
			set
			{
				TimeD = value;
			}
		}

		public double TimeD
		{
			get
			{
				AnimancerGraph graph = Graph;
				if (graph == null)
				{
					return _Time;
				}
				ulong frameID = graph.FrameID;
				if (_TimeFrameID != frameID)
				{
					_TimeFrameID = frameID;
					_Time = RawTime;
				}
				return _Time;
			}
			set
			{
				_Time = value;
				AnimancerGraph graph = Graph;
				if (graph != null)
				{
					_TimeFrameID = graph.FrameID;
					RawTime = value;
				}
				_EventDispatcher?.OnSetTime();
			}
		}

		public virtual double RawTime
		{
			get
			{
				return _Playable.GetTime();
			}
			set
			{
				_Playable.SetTime(value);
				_Playable.SetTime(value);
			}
		}

		public float NormalizedTime
		{
			get
			{
				return (float)NormalizedTimeD;
			}
			set
			{
				NormalizedTimeD = value;
			}
		}

		public double NormalizedTimeD
		{
			get
			{
				float length = Length;
				if (length != 0f)
				{
					return TimeD / (double)length;
				}
				return 0.0;
			}
			set
			{
				TimeD = value * (double)Length;
			}
		}

		public float NormalizedEndTime
		{
			get
			{
				AnimancerEvent.Sequence sharedEvents = SharedEvents;
				if (sharedEvents != null)
				{
					float normalizedEndTime = sharedEvents.NormalizedEndTime;
					if (!float.IsNaN(normalizedEndTime))
					{
						return normalizedEndTime;
					}
				}
				return AnimancerEvent.Sequence.GetDefaultNormalizedEndTime(EffectiveSpeed);
			}
		}

		public float Duration
		{
			get
			{
				float effectiveSpeed = EffectiveSpeed;
				if (effectiveSpeed == 0f)
				{
					return float.PositiveInfinity;
				}
				AnimancerEvent.Sequence sharedEvents = SharedEvents;
				if (sharedEvents != null)
				{
					float normalizedEndTime = sharedEvents.NormalizedEndTime;
					if (!float.IsNaN(normalizedEndTime))
					{
						if (effectiveSpeed > 0f)
						{
							return Length * normalizedEndTime / effectiveSpeed;
						}
						return Length * (1f - normalizedEndTime) / (0f - effectiveSpeed);
					}
				}
				return Length / Math.Abs(effectiveSpeed);
			}
			set
			{
				float num = Length;
				AnimancerEvent.Sequence sharedEvents = SharedEvents;
				if (sharedEvents != null)
				{
					float normalizedEndTime = sharedEvents.NormalizedEndTime;
					if (!float.IsNaN(normalizedEndTime))
					{
						num = ((!(EffectiveSpeed > 0f)) ? (num * (1f - normalizedEndTime)) : (num * normalizedEndTime));
					}
				}
				EffectiveSpeed = num / value;
			}
		}

		public float RemainingDuration
		{
			get
			{
				return (Length * NormalizedEndTime - Time) / EffectiveSpeed;
			}
			set
			{
				EffectiveSpeed = (Length * NormalizedEndTime - Time) / value;
			}
		}

		public abstract float Length { get; }

		public virtual bool IsLooping => false;

		public bool Events(object owner, out AnimancerEvent.Sequence events)
		{
			if (_EventDispatcher == null)
			{
				_EventDispatcher = new AnimancerEvent.Dispatcher(this);
			}
			return _EventDispatcher.InitializeEvents(out events);
		}

		[MethodImpl((MethodImplOptions)256)]
		public AnimancerEvent.Sequence Events(object owner)
		{
			Events(owner, out var events);
			return events;
		}

		private void CopyEvents(AnimancerState copyFrom, CloneContext context)
		{
			if (copyFrom._EventDispatcher != null)
			{
				AnimancerEvent.Sequence events = copyFrom._EventDispatcher.Events;
				AnimancerEvent.Sequence cloneOrOriginal = context.GetCloneOrOriginal(events);
				if (cloneOrOriginal != null)
				{
					if (_EventDispatcher == null)
					{
						_EventDispatcher = new AnimancerEvent.Dispatcher(this);
					}
					_EventDispatcher.SetEvents(cloneOrOriginal, isOwned: false);
					if (cloneOrOriginal == events)
					{
						copyFrom._EventDispatcher.DismissEventOwnership();
					}
					return;
				}
			}
			_EventDispatcher = null;
		}

		protected internal virtual void UpdateEvents()
		{
			_EventDispatcher?.UpdateEvents(ShouldRaiseEvents);
		}

		public static void UpdateEventsRecursive(AnimancerState parent)
		{
			UpdateEventsRecursive(parent, parent.ShouldRaiseEvents);
		}

		public static void UpdateEventsRecursive(AnimancerState parent, bool raiseEvents)
		{
			parent._EventDispatcher?.UpdateEvents(raiseEvents);
			for (int num = parent.ChildCount - 1; num >= 0; num--)
			{
				UpdateEventsRecursive(parent.GetChild(num), raiseEvents);
			}
		}

		[Conditional("UNITY_ASSERTIONS")]
		public void AssertOwnership(object owner)
		{
		}

		public virtual void SetGraph(AnimancerGraph graph)
		{
			if (Graph != graph)
			{
				RemoveFromOldGraph(graph);
				Graph = graph;
				AddToNewGraph();
				FadeGroup?.ChangeGraph(graph);
			}
		}

		private void RemoveFromOldGraph(AnimancerGraph newGraph)
		{
			if (Graph != null)
			{
				Graph.States.Unregister(this);
				if (Parent != null && Parent.Graph != newGraph)
				{
					Parent.OnRemoveChild(this);
					Parent = null;
					Index = -1;
				}
				_Time = TimeD;
				DestroyPlayable();
			}
		}

		private void AddToNewGraph()
		{
			if (Graph != null)
			{
				Graph.States.Register(this);
				CreatePlayable();
			}
			for (int num = ChildCount - 1; num >= 0; num--)
			{
				GetChild(num)?.SetGraph(Graph);
			}
			if (Parent != null)
			{
				CopyIKFlags(Parent);
			}
		}

		public void SetParent(AnimancerNode parent)
		{
			if (Parent != null)
			{
				Parent.OnRemoveChild(this);
				Parent = null;
			}
			if (parent == null)
			{
				FadeGroup?.ChangeParent(this);
				Index = -1;
				return;
			}
			SetGraph(parent.Graph);
			Parent = parent;
			parent.OnAddChild(this);
			CopyIKFlags(parent);
			FadeGroup?.ChangeParent(this);
		}

		internal void SetParentInternal(AnimancerNode parent, int index = -1)
		{
			Parent = parent;
			Index = index;
		}

		protected bool ChangeMainObject<T>(ref T currentObject, T newObject) where T : UnityEngine.Object
		{
			if (newObject == null)
			{
				throw new ArgumentNullException("newObject");
			}
			if ((object)currentObject == newObject)
			{
				return false;
			}
			if (_Key == currentObject)
			{
				Key = newObject;
			}
			currentObject = newObject;
			if (Graph != null)
			{
				RecreatePlayable();
			}
			return true;
		}

		protected internal void SetIsPlaying(bool isPlaying)
		{
			if (_IsPlaying == isPlaying)
			{
				return;
			}
			_IsPlaying = isPlaying;
			if (_Playable.IsValid())
			{
				if (_IsPlaying)
				{
					_Playable.Play();
				}
				else
				{
					_Playable.Pause();
				}
			}
			OnSetIsPlaying();
		}

		protected virtual void OnSetIsPlaying()
		{
		}

		protected sealed override void CreatePlayable()
		{
			base.CreatePlayable();
			if (Parent != null && (IsActive || Parent.KeepChildrenConnected))
			{
				Graph._PlayableGraph.Connect(Parent.Playable, Playable, Index, Weight);
			}
			if (!_IsPlaying)
			{
				_Playable.Pause();
			}
			RawTime = _Time;
		}

		public void Play()
		{
			SetIsPlaying(isPlaying: true);
			Weight = 1f;
		}

		protected internal override void StopWithoutWeight()
		{
			SetIsPlaying(isPlaying: false);
			TimeD = 0.0;
			UpdateIsActive();
			(Graph?.Component as IAnimancerStateWatcher)?.OnStateStopped(this);
		}

		protected internal override void OnStartFade()
		{
			UpdateIsActive();
		}

		protected internal override void InternalClearFade()
		{
			base.InternalClearFade();
			UpdateIsActive();
		}

		internal bool TryDeactivate()
		{
			if (_ActiveIndex < 0)
			{
				return false;
			}
			_ActiveIndex = -1;
			return true;
		}

		internal void UpdateIsActive()
		{
			bool shouldBeActive = ShouldBeActive;
			if (IsActive != shouldBeActive)
			{
				AnimancerNodeBase parent = Parent;
				if (parent != null)
				{
					parent.ApplyChildActive(this, shouldBeActive);
				}
				else
				{
					ShouldBeActive = ShouldBeActive;
				}
			}
		}

		public sealed override void SetWeight(float value)
		{
			base.SetWeight(value);
			UpdateIsActive();
		}

		public void MoveTime(float time, bool normalized)
		{
			MoveTime((double)time, normalized);
		}

		public virtual void MoveTime(double time, bool normalized)
		{
			AnimancerGraph graph = Graph;
			if (graph != null)
			{
				_TimeFrameID = graph.FrameID;
			}
			if (normalized)
			{
				time *= (double)Length;
			}
			_Time = time;
			_Playable.SetTime(time);
		}

		public virtual void GetEventDispatchInfo(out float length, out float normalizedTime, out bool isLooping)
		{
			length = Length;
			normalizedTime = ((length != 0f) ? (Time / length) : 0f);
			isLooping = IsLooping;
		}

		public virtual void Destroy()
		{
			if (Parent != null)
			{
				Parent.OnRemoveChild(this);
				Parent = null;
			}
			FadeGroup = null;
			Index = -1;
			_EventDispatcher = null;
			AnimancerGraph graph = Graph;
			if (graph != null)
			{
				graph.States.Unregister(this);
				if (_Playable.IsValid() && graph._PlayableGraph.IsValid())
				{
					graph._PlayableGraph.DestroyPlayable(_Playable);
				}
			}
		}

		public abstract AnimancerState Clone(CloneContext context);

		public sealed override void CopyFrom(AnimancerNode copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(AnimancerState copyFrom, CloneContext context)
		{
			CopyFirstGraphAndKeyFrom(copyFrom, context);
			TimeD = copyFrom.TimeD;
			IsPlaying = copyFrom.IsPlaying;
			base.CopyFrom(copyFrom, context);
			CopyEvents(copyFrom, context);
			UpdateIsActive();
		}

		private void CopyFirstGraphAndKeyFrom(AnimancerState copyFrom, CloneContext context)
		{
			if (Graph == null)
			{
				Graph = context.GetCloneOrOriginal(copyFrom.Graph);
				_Key = ((copyFrom.Key is AnimancerState animancerState && animancerState.Graph != Graph) ? context.GetOrCreateCloneOrOriginal(animancerState) : context.GetCloneOrOriginal(copyFrom.Key));
				if (_Key == copyFrom.Key && Graph == copyFrom.Graph)
				{
					_Key = null;
				}
				AddToNewGraph();
			}
		}

		public virtual void GatherAnimationClips(ICollection<AnimationClip> clips)
		{
			clips.Gather(Clip);
			for (int num = ChildCount - 1; num >= 0; num--)
			{
				GetChild(num).GatherAnimationClips(clips);
			}
		}

		public override bool IsPlayingAndNotEnding()
		{
			if (!IsPlaying || !_Playable.IsValid())
			{
				return false;
			}
			float effectiveSpeed = EffectiveSpeed;
			if (effectiveSpeed > 0f)
			{
				AnimancerEvent.Sequence sharedEvents = SharedEvents;
				float normalizedEndTime;
				if (sharedEvents != null)
				{
					normalizedEndTime = sharedEvents.NormalizedEndTime;
					normalizedEndTime = ((!float.IsNaN(normalizedEndTime)) ? (normalizedEndTime * Length) : Length);
				}
				else
				{
					normalizedEndTime = Length;
				}
				return Time <= normalizedEndTime;
			}
			if (effectiveSpeed < 0f)
			{
				AnimancerEvent.Sequence sharedEvents2 = SharedEvents;
				float normalizedEndTime2;
				if (sharedEvents2 != null)
				{
					normalizedEndTime2 = sharedEvents2.NormalizedEndTime;
					normalizedEndTime2 = ((!float.IsNaN(normalizedEndTime2)) ? (normalizedEndTime2 * Length) : 0f);
				}
				else
				{
					normalizedEndTime2 = 0f;
				}
				return Time >= normalizedEndTime2;
			}
			return true;
		}

		public override string ToString()
		{
			string name = GetType().Name;
			UnityEngine.Object mainObject = MainObject;
			if (mainObject != null)
			{
				string name2 = mainObject.name;
				return name2 + " (" + name + ")";
			}
			return name;
		}

		protected override void AppendDetails(StringBuilder text, string separator)
		{
			text.AppendField(separator, "Key", _Key);
			text.AppendField(separator, "ActiveIndex", _ActiveIndex);
			UnityEngine.Object mainObject = MainObject;
			if (mainObject != _Key as UnityEngine.Object)
			{
				text.AppendField(separator, "MainObject", mainObject);
			}
			base.AppendDetails(text, separator);
			text.AppendField(separator, "IsPlaying", IsPlaying);
			try
			{
				text.AppendField(separator, "Time", TimeD).Append("s / ").Append(Length)
					.Append("s = ")
					.Append((NormalizedTime * 100f).ToString("0.00"))
					.Append('%');
				text.AppendField(separator, "IsLooping", IsLooping);
			}
			catch (Exception value)
			{
				text.Append(separator).Append(value);
			}
			text.AppendField(separator, "Events", SharedEvents?.DeepToString(multiLine: false));
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void SetExpectFade(AnimancerState state, float fadeDuration)
		{
		}

		[Conditional("UNITY_ASSERTIONS")]
		internal static void SkipNextExpectFade()
		{
		}

		[Conditional("UNITY_ASSERTIONS")]
		internal static void AssertNotExpectingFade(AnimancerState state)
		{
		}
	}
}
