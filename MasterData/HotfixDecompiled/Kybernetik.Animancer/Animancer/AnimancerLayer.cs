namespace Animancer
{
	public class AnimancerLayer : AnimancerNode, IAnimationClipCollection, ICopyable<AnimancerLayer>
	{
		private readonly List<AnimancerState> States = new List<AnimancerState>();

		private readonly AnimancerState.ActiveList ActiveStatesInternal;

		public static int DefaultCapacity = 8;

		private int _Capacity = DefaultCapacity;

		private AnimancerState _CurrentState;

		internal AvatarMask _Mask;

		private bool _ApplyAnimatorIK;

		private bool _ApplyFootIK;

		public override AnimancerLayer Layer => this;

		public override bool KeepChildrenConnected => Graph.KeepChildrenConnected;

		public IReadOnlyIndexedList<AnimancerState> ActiveStates => ActiveStatesInternal;

		public int Capacity
		{
			get
			{
				return _Capacity;
			}
			set
			{
				if (value < ChildCount)
				{
					throw new ArgumentException(string.Format("{0} ({1}) cannot be smaller than {2} ({3}).", "Capacity", value, "ChildCount", ChildCount));
				}
				_Capacity = value;
				_Playable.SetInputCount(value);
			}
		}

		public AnimancerState CurrentState
		{
			get
			{
				return _CurrentState;
			}
			private set
			{
				_CurrentState = value;
				CommandCount++;
			}
		}

		public int CommandCount { get; private set; }

		public bool IsAdditive
		{
			get
			{
				return Graph.Layers.IsAdditive(Index);
			}
			set
			{
				Graph.Layers.SetAdditive(Index, value);
			}
		}

		public AvatarMask Mask
		{
			get
			{
				return _Mask;
			}
			set
			{
				Graph.Layers.SetMask(Index, value);
			}
		}

		public Vector3 AverageVelocity
		{
			get
			{
				Vector3 result = default;
				for (int num = ActiveStatesInternal.Count - 1; num >= 0; num--)
				{
					AnimancerState animancerState = ActiveStatesInternal[num];
					result += animancerState.AverageVelocity * animancerState.Weight;
				}
				return result;
			}
		}

		public override int ChildCount => States.Count;

		public AnimancerState this[int index] => States[index];

		public static float WeightlessThreshold { get; set; } = 0.1f;

		public static int MaxCloneCount { get; set; } = 3;

		public override bool ApplyAnimatorIK
		{
			get
			{
				return _ApplyAnimatorIK;
			}
			set
			{
				base.ApplyAnimatorIK = (_ApplyAnimatorIK = value);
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
				base.ApplyFootIK = (_ApplyFootIK = value);
			}
		}

		protected internal AnimancerLayer(AnimancerGraph graph, int index)
		{
			Graph = graph;
			Parent = graph;
			Index = index;
			if (AnimancerNode.ApplyParentAnimatorIK)
			{
				_ApplyAnimatorIK = graph.ApplyAnimatorIK;
			}
			if (AnimancerNode.ApplyParentFootIK)
			{
				_ApplyFootIK = graph.ApplyFootIK;
			}
			CreatePlayable();
			ActiveStatesInternal = new AnimancerState.ActiveList(new AnimancerState.Indexer(Graph, Playable));
		}

		protected override void CreatePlayable(out Playable playable)
		{
			playable = AnimationMixerPlayable.Create(Graph._PlayableGraph, _Capacity);
		}

		public override AnimancerState GetChild(int index)
		{
			return States[index];
		}

		protected internal override void OnAddChild(AnimancerState state)
		{
			int num = (state.Index = States.Count);
			States.Add(state);
			if (_Capacity <= num)
			{
				_Capacity *= 2;
				_Playable.SetInputCount(_Capacity);
			}
			if (state.TryDeactivate())
			{
				ActiveStatesInternal.Add(state);
			}
			if (Graph.KeepChildrenConnected)
			{
				ConnectChildUnsafe(state.Index, state);
			}
		}

		protected internal override void OnRemoveChild(AnimancerState state)
		{
			int index = state.Index;
			if (ActiveStatesInternal.Remove(state))
			{
				state._ActiveIndex = 0;
			}
			if (Graph._PlayableGraph.IsValid() && _Playable.GetInput(index).IsValid())
			{
				Graph._PlayableGraph.Disconnect(_Playable, index);
			}
			int num = States.Count - 1;
			if (index < num)
			{
				state = States[num];
				DisconnectChildSafe(num);
				States[index] = state;
				state.Index = index;
				if (state.IsActive || Graph.KeepChildrenConnected)
				{
					ConnectChildUnsafe(index, state);
				}
			}
			States.RemoveAt(num);
		}

		protected internal override void ApplyChildActive(AnimancerState state, bool setActive)
		{
			if (setActive)
			{
				ActiveStatesInternal.Add(state);
			}
			else
			{
				ActiveStatesInternal.Remove(state);
			}
		}

		internal void ConnectAllStates()
		{
			for (int num = ChildCount - 1; num >= 0; num--)
			{
				if (!_Playable.GetInput(num).IsValid())
				{
					ConnectChildUnsafe(num, States[num]);
				}
			}
		}

		internal void DisconnectInactiveStates()
		{
			for (int num = ChildCount - 1; num >= 0; num--)
			{
				if (!States[num].IsActive)
				{
					DisconnectChildSafe(num);
				}
			}
		}

		internal void UpdateEvents()
		{
			if (!(Weight <= 0f) && (FadeGroup == null || FadeGroup.GetTargetWeight(this) != 0f || AnimancerState.RaiseEventsDuringFadeOut))
			{
				for (int num = ActiveStatesInternal.Count - 1; num >= 0; num--)
				{
					ActiveStatesInternal[num].UpdateEvents();
				}
			}
		}

		internal void OnGraphDestroyed()
		{
			CurrentState?.FadeGroup?.Cancel();
		}

		public override FastEnumerator<AnimancerState> GetEnumerator()
		{
			return new FastEnumerator<AnimancerState>(States);
		}

		public sealed override void CopyFrom(AnimancerNode copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(AnimancerLayer copyFrom, CloneContext context)
		{
			base.CopyFrom(copyFrom, context);
			IsAdditive = copyFrom.IsAdditive;
			Mask = copyFrom.Mask;
		}

		public void CopyStatesFrom(AnimancerLayer copyFrom, CloneContext context, bool includeInactive = false)
		{
			if (copyFrom == this)
			{
				return;
			}
			for (int num = ActiveStatesInternal.Count - 1; num >= 0; num--)
			{
				ActiveStatesInternal[num].Stop();
			}
			CommandCount++;
			if (!includeInactive && Weight == 0f)
			{
				return;
			}
			IReadOnlyList<AnimancerState> readOnlyList;
			if (!includeInactive)
			{
				IReadOnlyList<AnimancerState> activeStatesInternal = copyFrom.ActiveStatesInternal;
				readOnlyList = activeStatesInternal;
			}
			else
			{
				IReadOnlyList<AnimancerState> activeStatesInternal = copyFrom.States;
				readOnlyList = activeStatesInternal;
			}
			IReadOnlyList<AnimancerState> readOnlyList2 = readOnlyList;
			int count = readOnlyList2.Count;
			for (int i = 0; i < count; i++)
			{
				AnimancerState animancerState = readOnlyList2[i];
				if (context.TryGetClone(animancerState, out var clone))
				{
					clone.CopyFrom(animancerState, context);
				}
				else
				{
					clone = context.Clone(animancerState);
				}
				if (clone.Parent != this)
				{
					clone.SetParent(this);
				}
				if (copyFrom.CurrentState == animancerState)
				{
					CurrentState = clone;
				}
			}
		}

		public ClipState CreateState(AnimationClip clip)
		{
			return CreateState(Graph.GetKey(clip), clip);
		}

		public ClipState CreateState(object key, AnimationClip clip, byte[] animBytes = null, byte[] curveBytes = null)
		{
			ClipState clipState = new ClipState(clip, animBytes, curveBytes);
			clipState._Key = key;
			clipState.SetParent(this);
			return clipState;
		}

		public AnimancerState GetState(ref object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			for (object obj = key; obj is AnimancerState animancerState; obj = animancerState.Key)
			{
				if (animancerState.Parent == this)
				{
					key = animancerState.Key;
					return animancerState;
				}
				if (animancerState.Parent == null)
				{
					key = animancerState.Key;
					animancerState.SetParent(this);
					return animancerState;
				}
			}
			AnimancerState state;
			while (true)
			{
				if (!Graph.States.TryGet(key, out state))
				{
					return null;
				}
				if (state.Parent == this)
				{
					return state;
				}
				if (state.Parent == null)
				{
					break;
				}
				key = state;
			}
			state.SetParent(this);
			return state;
		}

		public void CreateIfNew(AnimationClip clip0, AnimationClip clip1)
		{
			GetOrCreateState(clip0);
			GetOrCreateState(clip1);
		}

		public void CreateIfNew(AnimationClip clip0, AnimationClip clip1, AnimationClip clip2)
		{
			GetOrCreateState(clip0);
			GetOrCreateState(clip1);
			GetOrCreateState(clip2);
		}

		public void CreateIfNew(AnimationClip clip0, AnimationClip clip1, AnimationClip clip2, AnimationClip clip3)
		{
			GetOrCreateState(clip0);
			GetOrCreateState(clip1);
			GetOrCreateState(clip2);
			GetOrCreateState(clip3);
		}

		public void CreateIfNew(params AnimationClip[] clips)
		{
			if (clips == null)
			{
				return;
			}
			int num = clips.Length;
			for (int i = 0; i < num; i++)
			{
				AnimationClip animationClip = clips[i];
				if (animationClip != null)
				{
					GetOrCreateState(animationClip);
				}
			}
		}

		public AnimancerState GetOrCreateState(AnimationClip clip, bool allowSetClip = false)
		{
			return GetOrCreateState(Graph.GetKey(clip), clip, allowSetClip);
		}

		public AnimancerState GetOrCreateState(ITransition transition)
		{
			object key = transition.Key;
			AnimancerState animancerState = GetState(ref key);
			if (animancerState == null)
			{
				animancerState = transition.CreateState();
				animancerState._Key = key;
				animancerState.SetParent(this);
			}
			return animancerState;
		}

		public AnimancerState GetOrCreateState(object key, AnimationClip clip, bool allowSetClip = false, byte[] animBytes = null, byte[] curveBytes = null)
		{
			AnimancerState state = GetState(ref key);
			if (state == null)
			{
				return CreateState(key, clip, animBytes, curveBytes);
			}
			if ((object)state.Clip != clip)
			{
				if (!allowSetClip)
				{
					throw new ArgumentException(AnimancerStateDictionary.GetClipMismatchError(key, state.Clip, clip));
				}
				state.Clip = clip;
			}
			return state;
		}

		public AnimancerState GetOrCreateState(AnimancerState state)
		{
			AnimancerNodeBase parent = state.Parent;
			if (parent == this)
			{
				return state;
			}
			if (parent == null)
			{
				state.SetParent(this);
				return state;
			}
			object key = state.Key;
			if (key == null)
			{
				key = state;
			}
			AnimancerState animancerState = GetState(ref key);
			if (animancerState == null)
			{
				animancerState = state.Clone();
				animancerState._Weight = 0f;
				animancerState.SetParent(this);
				animancerState.Key = key;
			}
			return animancerState;
		}

		public AnimancerState GetOrCreateWeightlessState(AnimancerState state)
		{
			if (state.Parent == null)
			{
				state.Weight = 0f;
			}
			else if (state.Parent != this || !(state.Weight <= WeightlessThreshold))
			{
				float num = float.PositiveInfinity;
				AnimancerState animancerState = null;
				int num2 = 0;
				AnimancerState animancerState2 = state;
				while (true)
				{
					animancerState2 = animancerState2.Key as AnimancerState;
					if (animancerState2 != null)
					{
						if (animancerState2.Parent == this)
						{
							if (animancerState2.Weight <= WeightlessThreshold)
							{
								state = animancerState2;
								break;
							}
							if (num > animancerState2.Weight)
							{
								num = animancerState2.Weight;
								animancerState = animancerState2;
							}
						}
						else if (animancerState2.Parent == null)
						{
							animancerState2.SetParent(this);
							break;
						}
						num2++;
						continue;
					}
					if (state.Parent == this)
					{
						num = state.Weight;
						animancerState = state;
					}
					animancerState2 = state;
					while (true)
					{
						object key = state;
						if (!Graph.States.TryGet(key, out state))
						{
							if (num2 >= MaxCloneCount && animancerState != null)
							{
								state = animancerState;
								break;
							}
							state = animancerState2.Clone();
							state.Weight = 0f;
							state.Key = key;
							if (state.Parent != this)
							{
								state.SetParent(this);
							}
							break;
						}
						if (state.Parent == this)
						{
							if (state.Weight <= WeightlessThreshold)
							{
								break;
							}
							if (num > state.Weight)
							{
								num = state.Weight;
								animancerState = state;
							}
						}
						else if (state.Parent == null)
						{
							state.SetParent(this);
							break;
						}
						num2++;
					}
					break;
				}
			}
			state.TimeD = 0.0;
			return state;
		}

		public void DestroyStates()
		{
			CurrentState?.FadeGroup?.Cancel();
			for (int num = States.Count - 1; num >= 0; num--)
			{
				States[num].Destroy();
			}
			States.Clear();
			CurrentState = null;
		}

		protected internal override void OnStartFade()
		{
			CommandCount++;
		}

		public AnimancerState Play(AnimationClip clip)
		{
			return Play(GetOrCreateState(clip));
		}

		public AnimancerState Play(AnimancerState state)
		{
			if (Weight == 0f && FadeGroup == null)
			{
				Weight = 1f;
			}
			CurrentState?.FadeGroup?.Cancel();
			state = GetOrCreateState(state);
			CurrentState = state;
			for (int num = ActiveStatesInternal.Count - 1; num >= 0; num--)
			{
				AnimancerState animancerState = ActiveStatesInternal[num];
				if (animancerState != state)
				{
					animancerState.Stop();
				}
			}
			state.SetIsPlaying(isPlaying: true);
			state._Weight = 1f;
			if (!state.IsActive)
			{
				ActiveStatesInternal.Add(state);
			}
			_Playable.ApplyChildWeight(state);
			return state;
		}

		public AnimancerState Play(AnimationClip clip, float fadeDuration, FadeMode mode = FadeMode.FixedSpeed, BlendConfig blendConfig = null, byte[] animBytes = null, byte[] curveBytes = null)
		{
			object key = Graph.GetKey(clip);
			AnimancerState orCreateState = GetOrCreateState(key, clip, allowSetClip: false, animBytes, curveBytes);
			if (Graph.Transitions != null)
			{
				fadeDuration = Graph.Transitions.GetFadeDuration(this, key, fadeDuration);
			}
			else if (blendConfig != null)
			{
				fadeDuration = blendConfig.blendTime;
				AnimancerState result = Play(orCreateState, fadeDuration, mode);
				orCreateState.FadeGroup.SetEasing(blendConfig.blendCurve.Evaluate);
				return result;
			}
			return Play(orCreateState, fadeDuration, mode);
		}

		public AnimancerState Play(AnimancerState state, float fadeDuration, FadeMode mode = FadeMode.FixedSpeed)
		{
			if (fadeDuration <= 0f || (Graph.SkipFirstFade && Index == 0 && Weight == 0f))
			{
				Weight = 1f;
				state = Play(state);
				if (mode == FadeMode.FromStart || mode == FadeMode.NormalizedFromStart)
				{
					state.TimeD = 0.0;
				}
				return state;
			}
			EvaluateFadeMode(mode, ref state, fadeDuration, out var stateFadeSpeed, out var layerFadeDuration);
			StartFade(1f, layerFadeDuration);
			if (Weight == 0f)
			{
				return Play(state);
			}
			state = GetOrCreateState(state);
			CurrentState = state;
			if (IsAlreadyFadingIn(state, fadeDuration))
			{
				CommandCount++;
			}
			else
			{
				state.IsPlaying = true;
				FadeGroup fade = GetFade();
				fade.SetNodes(this, state, ActiveStatesInternal, Graph.KeepChildrenConnected);
				fade.StartFade(1f, stateFadeSpeed);
			}
			return state;
		}

		private static bool IsAlreadyFadingIn(AnimancerState state, float fadeDuration)
		{
			if (!state.IsPlaying)
			{
				return false;
			}
			FadeGroup fadeGroup = state.FadeGroup;
			if (fadeGroup == null)
			{
				return state.Weight == 1f;
			}
			if (fadeGroup.FadeIn.Node == state && fadeGroup.TargetWeight == 1f)
			{
				return fadeGroup.RemainingFadeDuration <= fadeDuration;
			}
			return false;
		}

		private FadeGroup GetFade()
		{
			if (CurrentState != null)
			{
				FadeGroup fadeGroup = CurrentState.FadeGroup;
				if (fadeGroup != null)
				{
					fadeGroup.FadeOutInternal.Clear();
					fadeGroup.Easing = null;
					return fadeGroup;
				}
			}
			return FadeGroup.Pool.Instance.Acquire();
		}

		public AnimancerState Play(ITransition transition)
		{
			if (Graph.Transitions == null)
			{
				return Play(transition, transition.FadeDuration, transition.FadeMode);
			}
			return Graph.Transitions.Play(this, transition);
		}

		public AnimancerState Play(ITransition transition, float fadeDuration, FadeMode mode = FadeMode.FixedSpeed)
		{
			AnimancerState orCreateState = GetOrCreateState(transition);
			orCreateState = Play(orCreateState, fadeDuration, mode);
			transition.Apply(orCreateState);
			return orCreateState;
		}

		public AnimancerState TryPlay(object key)
		{
			if (Graph.Transitions != null)
			{
				AnimancerState animancerState = Graph.Transitions.TryPlay(this, key);
				if (animancerState != null)
				{
					return animancerState;
				}
			}
			if (!Graph.States.TryGet(key, out var state))
			{
				return null;
			}
			return Play(state);
		}

		public AnimancerState TryPlay(IHasKey hasKey)
		{
			return TryPlay(hasKey.Key);
		}

		public AnimancerState TryPlay(object key, float fadeDuration, FadeMode mode = FadeMode.FixedSpeed)
		{
			if (!Graph.States.TryGet(key, out var state))
			{
				return null;
			}
			return Play(state, fadeDuration, mode);
		}

		public AnimancerState TryPlay(IHasKey hasKey, float fadeDuration, FadeMode mode = FadeMode.FixedSpeed)
		{
			return TryPlay(hasKey.Key, fadeDuration, mode);
		}

		private void EvaluateFadeMode(FadeMode mode, ref AnimancerState state, float fadeDuration, out float stateFadeSpeed, out float layerFadeDuration)
		{
			layerFadeDuration = fadeDuration;
			float num;
			switch (mode)
			{
			case FadeMode.FixedSpeed:
				num = 1f;
				layerFadeDuration *= Math.Abs(1f - Weight);
				break;
			case FadeMode.FixedDuration:
				num = Math.Abs(1f - state.Weight);
				break;
			case FadeMode.FromStart:
				state = GetOrCreateWeightlessState(state);
				num = 1f;
				break;
			case FadeMode.NormalizedSpeed:
			{
				float length3 = state.Length;
				num = 1f;
				fadeDuration *= length3;
				layerFadeDuration *= Math.Abs(1f - Weight) * length3;
				break;
			}
			case FadeMode.NormalizedDuration:
			{
				float length2 = state.Length;
				num = Math.Abs(1f - state.Weight);
				fadeDuration *= length2;
				layerFadeDuration *= length2;
				break;
			}
			case FadeMode.NormalizedFromStart:
			{
				state = GetOrCreateWeightlessState(state);
				float length = state.Length;
				num = 1f;
				fadeDuration *= length;
				layerFadeDuration *= length;
				break;
			}
			default:
				throw AnimancerUtilities.CreateUnsupportedArgumentException(mode);
			}
			stateFadeSpeed = num / fadeDuration;
		}

		protected internal override void StopWithoutWeight()
		{
			CurrentState = null;
			for (int num = ActiveStatesInternal.Count - 1; num >= 0; num--)
			{
				ActiveStatesInternal[num].Stop();
			}
		}

		public bool IsPlayingClip(AnimationClip clip)
		{
			for (int num = ActiveStatesInternal.Count - 1; num >= 0; num--)
			{
				AnimancerState animancerState = ActiveStatesInternal[num];
				if (animancerState.Clip == clip && animancerState.IsPlaying)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsAnyStatePlaying()
		{
			for (int num = ActiveStatesInternal.Count - 1; num >= 0; num--)
			{
				if (ActiveStatesInternal[num].IsPlaying)
				{
					return true;
				}
			}
			return false;
		}

		public override bool IsPlayingAndNotEnding()
		{
			if (_CurrentState != null)
			{
				return _CurrentState.IsPlayingAndNotEnding();
			}
			return false;
		}

		public float GetTotalChildWeight()
		{
			float num = 0f;
			for (int num2 = ActiveStatesInternal.Count - 1; num2 >= 0; num2--)
			{
				num += ActiveStatesInternal[num2].Weight;
			}
			return num;
		}

		public void GatherAnimationClips(ICollection<AnimationClip> clips)
		{
			clips.GatherFromSource(States);
		}

		public override string ToString()
		{
			return "Layer " + Index;
		}

		protected override void AppendDetails(StringBuilder text, string separator)
		{
			base.AppendDetails(text, separator);
			text.AppendField(separator, "CurrentState", CurrentState?.GetPath());
			text.AppendField(separator, "CommandCount", CommandCount);
			text.AppendField(separator, "IsAdditive", IsAdditive);
			text.AppendField(separator, "Mask", Mask);
		}
	}
}
