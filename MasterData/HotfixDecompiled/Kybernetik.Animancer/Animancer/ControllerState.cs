namespace Animancer
{
	public class ControllerState : AnimancerState, ICopyable<ControllerState>, IParametizedState, IUpdatable
	{
		public enum ActionOnStop
		{
			DefaultState,
			RewindTime,
			Continue
		}

		public class ParameterBinding<T> : IDisposable
		{
			public readonly Parameter<T> Parameter;

			public readonly Action<T> OnParameterChanged;

			public ParameterBinding(Parameter<T> parameter, Action<T> onParameterChanged)
			{
				Parameter = parameter;
				OnParameterChanged = onParameterChanged;
				OnParameterChanged(Parameter.Value);
				Parameter.OnValueChanged += OnParameterChanged;
			}

			public void Dispose()
			{
				Parameter.OnValueChanged -= OnParameterChanged;
			}
		}

		[Serializable]
		public class SerializableParameterBindings : ICloneable<SerializableParameterBindings>
		{
			[SerializeField]
			private bool _Mode;

			[SerializeField]
			private StringAsset[] _Bindings = Array.Empty<StringAsset>();

			public ref bool Mode => ref _Mode;

			public bool BindAllParameters
			{
				get
				{
					if (_Mode)
					{
						return _Bindings.Length == 0;
					}
					return false;
				}
				set
				{
					_Mode = value;
					if (value)
					{
						_Bindings = Array.Empty<StringAsset>();
					}
				}
			}

			public bool RebindNames
			{
				get
				{
					if (_Mode)
					{
						return _Bindings.Length != 0;
					}
					return false;
				}
				set
				{
					_Mode = value;
					if (value && _Bindings.Length % 2 != 0)
					{
						Array.Resize(ref _Bindings, _Bindings.Length + 1);
					}
				}
			}

			public StringAsset[] Bindings
			{
				get
				{
					return _Bindings;
				}
				set
				{
					_Bindings = value;
				}
			}

			public void Deserialize(ControllerState state)
			{
				if (_Bindings.Length == 0)
				{
					if (_Mode)
					{
						state.BindAllParameters();
					}
					return;
				}
				if (_Mode)
				{
					for (int i = 0; i < _Bindings.Length - 1; i += 2)
					{
						StringAsset stringAsset = _Bindings[i];
						StringAsset stringAsset2 = _Bindings[i + 1];
						if (!(stringAsset == null) && !(stringAsset2 == null))
						{
							state.BindParameter(stringAsset2, stringAsset);
						}
					}
					return;
				}
				for (int j = 0; j < _Bindings.Length; j++)
				{
					StringAsset stringAsset3 = _Bindings[j];
					if (!(stringAsset3 == null))
					{
						state.BindParameter(stringAsset3);
					}
				}
			}

			public SerializableParameterBindings Clone(CloneContext context)
			{
				int num = ((Bindings != null) ? Bindings.Length : 0);
				SerializableParameterBindings serializableParameterBindings = new SerializableParameterBindings
				{
					BindAllParameters = BindAllParameters,
					Bindings = new StringAsset[num]
				};
				for (int i = 0; i < num; i++)
				{
					serializableParameterBindings.Bindings[i] = context.GetCloneOrOriginal(Bindings[i]);
				}
				return serializableParameterBindings;
			}
		}

		private RuntimeAnimatorController _Controller;

		private new AnimatorControllerPlayable _Playable;

		public const float DefaultFadeDuration = -1f;

		private AnimatorControllerParameter[] _Parameters;

		private Dictionary<int, float> _SmoothingVelocities;

		private SerializableParameterBindings _SerializedParameterBindings;

		private List<IDisposable> _ParameterBindings;

		public RuntimeAnimatorController Controller
		{
			get
			{
				return _Controller;
			}
			set
			{
				ChangeMainObject(ref _Controller, value);
			}
		}

		public override UnityEngine.Object MainObject
		{
			get
			{
				return Controller;
			}
			set
			{
				Controller = (RuntimeAnimatorController)value;
			}
		}

		public new AnimatorControllerPlayable Playable => _Playable;

		public ActionOnStop[] ActionsOnStop { get; set; }

		public int[] DefaultStateHashes { get; set; }

		public override bool ApplyAnimatorIK
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public override bool ApplyFootIK
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public override double RawTime
		{
			get
			{
				AnimatorStateInfo stateInfo = GetStateInfo(0);
				return stateInfo.normalizedTime * stateInfo.length;
			}
			set
			{
				_Playable.PlayInFixedTime(0, 0, (float)value);
				if (!IsPlaying)
				{
					_Playable.Play();
					Graph.RequirePostUpdate(this);
				}
			}
		}

		int IUpdatable.UpdatableIndex { get; set; } = -1;

		public override float Length => GetStateInfo(0).length;

		public override bool IsLooping => GetStateInfo(0).loop;

		public int parameterCount => Playable.GetParameterCount();

		public AnimatorControllerParameter[] parameters
		{
			get
			{
				if (_Parameters == null)
				{
					int num = GetParameterCount();
					_Parameters = new AnimatorControllerParameter[num];
					for (int i = 0; i < num; i++)
					{
						_Parameters[i] = GetParameter(i);
					}
				}
				return _Parameters;
			}
		}

		public int layerCount => Playable.GetLayerCount();

		public SerializableParameterBindings SerializedParameterBindings
		{
			get
			{
				return _SerializedParameterBindings;
			}
			set
			{
				_SerializedParameterBindings = value;
				DeserializeParameterBindings();
			}
		}

		[Conditional("UNITY_ASSERTIONS")]
		public void AssertParameterValue(float value, [CallerMemberName] string parameterName = null)
		{
			if (!value.IsFinite())
			{
				throw new ArgumentOutOfRangeException(parameterName, "must not be NaN or Infinity");
			}
		}

		public override void CopyIKFlags(AnimancerNodeBase copyFrom)
		{
		}

		public virtual int GetParameterHash(int index)
		{
			throw new NotSupportedException();
		}

		public virtual void GetParameters(List<StateParameterDetails> parameters)
		{
		}

		public virtual void SetParameters(List<StateParameterDetails> parameters)
		{
		}

		public ControllerState(RuntimeAnimatorController controller)
		{
			if (!(controller != null))
			{
				throw new ArgumentNullException("controller");
			}
			_Controller = controller;
		}

		public ControllerState(RuntimeAnimatorController controller, params ActionOnStop[] actionsOnStop)
			: this(controller)
		{
			ActionsOnStop = actionsOnStop;
		}

		protected override void CreatePlayable(out Playable playable)
		{
			playable = (_Playable = AnimatorControllerPlayable.Create(Graph._PlayableGraph, _Controller));
			GatherDefaultStates();
			DeserializeParameterBindings();
		}

		public override void RecreatePlayable()
		{
			if (!_Playable.IsValid())
			{
				CreatePlayable();
				return;
			}
			int num = _Playable.GetParameterCount();
			object[] array = new object[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = AnimancerUtilities.GetParameterValue(_Playable, _Playable.GetParameter(i));
			}
			base.RecreatePlayable();
			for (int j = 0; j < num; j++)
			{
				AnimancerUtilities.SetParameterValue(_Playable, _Playable.GetParameter(j), array[j]);
			}
		}

		public AnimatorStateInfo GetStateInfo(int layerIndex)
		{
			if (!_Playable.IsValid())
			{
				return default;
			}
			if (!_Playable.IsInTransition(layerIndex))
			{
				return _Playable.GetCurrentAnimatorStateInfo(layerIndex);
			}
			return _Playable.GetNextAnimatorStateInfo(layerIndex);
		}

		void IUpdatable.Update()
		{
			if (!IsPlaying)
			{
				_Playable.Pause();
			}
			AnimancerGraph.Current.CancelPostUpdate(this);
		}

		public override void SetGraph(AnimancerGraph graph)
		{
			if (Graph != graph)
			{
				Graph?.CancelPostUpdate(this);
				base.SetGraph(graph);
			}
		}

		public override void GetEventDispatchInfo(out float length, out float normalizedTime, out bool isLooping)
		{
			AnimatorStateInfo stateInfo = GetStateInfo(0);
			length = stateInfo.length;
			normalizedTime = stateInfo.normalizedTime;
			isLooping = stateInfo.loop;
		}

		public void GatherDefaultStates()
		{
			int num = _Playable.GetLayerCount();
			if (DefaultStateHashes == null || DefaultStateHashes.Length != num)
			{
				DefaultStateHashes = new int[num];
			}
			while (--num >= 0)
			{
				DefaultStateHashes[num] = _Playable.GetCurrentAnimatorStateInfo(num).shortNameHash;
			}
		}

		protected internal override void StopWithoutWeight()
		{
			SetIsPlaying(isPlaying: false);
			UpdateIsActive();
			ApplyActionsOnStop();
			_SmoothingVelocities?.Clear();
		}

		public void ApplyActionsOnStop()
		{
			int num = Math.Min(DefaultStateHashes.Length, _Playable.GetLayerCount());
			if (ActionsOnStop == null || ActionsOnStop.Length == 0)
			{
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					_Playable.Play(DefaultStateHashes[num2], num2, 0f);
				}
				return;
			}
			for (int num3 = num - 1; num3 >= 0; num3--)
			{
				int num4 = ((num3 < ActionsOnStop.Length) ? num3 : (ActionsOnStop.Length - 1));
				switch (ActionsOnStop[num4])
				{
				case ActionOnStop.DefaultState:
					_Playable.Play(DefaultStateHashes[num3], num3, 0f);
					break;
				case ActionOnStop.RewindTime:
					_Playable.Play(0, num3, 0f);
					break;
				}
			}
		}

		public override void GatherAnimationClips(ICollection<AnimationClip> clips)
		{
			if (_Controller != null)
			{
				clips.Gather(_Controller.animationClips);
			}
		}

		public override void Destroy()
		{
			_Controller = null;
			DisposeParameterBindings();
			base.Destroy();
		}

		public override AnimancerState Clone(CloneContext context)
		{
			ControllerState controllerState = new ControllerState(_Controller);
			controllerState.CopyFrom(this, context);
			return controllerState;
		}

		public sealed override void CopyFrom(AnimancerState copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(ControllerState copyFrom, CloneContext context)
		{
			ActionsOnStop = copyFrom.ActionsOnStop;
			if (copyFrom.Graph != null && Graph != null)
			{
				int num = copyFrom._Playable.GetLayerCount();
				for (int i = 0; i < num; i++)
				{
					AnimatorStateInfo currentAnimatorStateInfo = copyFrom._Playable.GetCurrentAnimatorStateInfo(i);
					_Playable.Play(currentAnimatorStateInfo.shortNameHash, i, currentAnimatorStateInfo.normalizedTime);
				}
				int num2 = copyFrom._Playable.GetParameterCount();
				for (int j = 0; j < num2; j++)
				{
					AnimancerUtilities.CopyParameterValue(copyFrom._Playable, _Playable, copyFrom._Playable.GetParameter(j));
				}
			}
			CopySmoothingVelocitiesFrom(copyFrom);
			base.CopyFrom(copyFrom, context);
		}

		public static float GetFadeDuration(float fadeDuration)
		{
			if (!(fadeDuration >= 0f))
			{
				return AnimancerGraph.DefaultFadeDuration;
			}
			return fadeDuration;
		}

		public void CrossFade(int stateNameHash, float fadeDuration = -1f, int layer = -1, float normalizedTime = float.NegativeInfinity)
		{
			Playable.CrossFade(stateNameHash, GetFadeDuration(fadeDuration), layer, normalizedTime);
		}

		public void CrossFade(string stateName, float fadeDuration = -1f, int layer = -1, float normalizedTime = float.NegativeInfinity)
		{
			Playable.CrossFade(stateName, GetFadeDuration(fadeDuration), layer, normalizedTime);
		}

		public void CrossFadeInFixedTime(int stateNameHash, float fadeDuration = -1f, int layer = -1, float fixedTime = 0f)
		{
			Playable.CrossFadeInFixedTime(stateNameHash, GetFadeDuration(fadeDuration), layer, fixedTime);
		}

		public void CrossFadeInFixedTime(string stateName, float fadeDuration = -1f, int layer = -1, float fixedTime = 0f)
		{
			Playable.CrossFadeInFixedTime(stateName, GetFadeDuration(fadeDuration), layer, fixedTime);
		}

		public void Play(int stateNameHash, int layer = -1, float normalizedTime = float.NegativeInfinity)
		{
			Playable.Play(stateNameHash, layer, normalizedTime);
		}

		public void Play(string stateName, int layer = -1, float normalizedTime = float.NegativeInfinity)
		{
			Playable.Play(stateName, layer, normalizedTime);
		}

		public void PlayInFixedTime(int stateNameHash, int layer = -1, float fixedTime = 0f)
		{
			Playable.PlayInFixedTime(stateNameHash, layer, fixedTime);
		}

		public void PlayInFixedTime(string stateName, int layer = -1, float fixedTime = 0f)
		{
			Playable.PlayInFixedTime(stateName, layer, fixedTime);
		}

		public bool GetBool(int id)
		{
			return Playable.GetBool(id);
		}

		public bool GetBool(string name)
		{
			return Playable.GetBool(name);
		}

		public void SetBool(int id, bool value)
		{
			Playable.SetBool(id, value);
		}

		public void SetBool(string name, bool value)
		{
			Playable.SetBool(name, value);
		}

		public float GetFloat(int id)
		{
			return Playable.GetFloat(id);
		}

		public float GetFloat(string name)
		{
			return Playable.GetFloat(name);
		}

		public void SetFloat(int id, float value)
		{
			Playable.SetFloat(id, value);
		}

		public void SetFloat(string name, float value)
		{
			Playable.SetFloat(name, value);
		}

		public int GetInteger(int id)
		{
			return Playable.GetInteger(id);
		}

		public int GetInteger(string name)
		{
			return Playable.GetInteger(name);
		}

		public void SetInteger(int id, int value)
		{
			Playable.SetInteger(id, value);
		}

		public void SetInteger(string name, int value)
		{
			Playable.SetInteger(name, value);
		}

		public void SetTrigger(int id)
		{
			Playable.SetTrigger(id);
		}

		public void SetTrigger(string name)
		{
			Playable.SetTrigger(name);
		}

		public void ResetTrigger(int id)
		{
			Playable.ResetTrigger(id);
		}

		public void ResetTrigger(string name)
		{
			Playable.ResetTrigger(name);
		}

		public bool IsParameterControlledByCurve(int id)
		{
			return Playable.IsParameterControlledByCurve(id);
		}

		public bool IsParameterControlledByCurve(string name)
		{
			return Playable.IsParameterControlledByCurve(name);
		}

		public AnimatorControllerParameter GetParameter(int index)
		{
			return Playable.GetParameter(index);
		}

		public int GetParameterCount()
		{
			return Playable.GetParameterCount();
		}

		public float SetFloat(string name, float value, float dampTime, float deltaTime, float maxSpeed = float.PositiveInfinity)
		{
			return SetFloat(Animator.StringToHash(name), value, dampTime, deltaTime, maxSpeed);
		}

		public float SetFloat(int id, float value, float dampTime, float deltaTime, float maxSpeed = float.PositiveInfinity)
		{
			if (_SmoothingVelocities == null)
			{
				_SmoothingVelocities = new Dictionary<int, float>();
			}
			_SmoothingVelocities.TryGetValue(id, out var value2);
			value = Mathf.SmoothDamp(GetFloat(id), value, ref value2, dampTime, maxSpeed, deltaTime);
			SetFloat(id, value);
			_SmoothingVelocities[id] = value2;
			return value;
		}

		private void CopySmoothingVelocitiesFrom(ControllerState copyFrom)
		{
			if (copyFrom._SmoothingVelocities != null)
			{
				if (_SmoothingVelocities == null)
				{
					_SmoothingVelocities = new Dictionary<int, float>();
				}
				else
				{
					_SmoothingVelocities.Clear();
				}
				{
					foreach (KeyValuePair<int, float> smoothingVelocity in copyFrom._SmoothingVelocities)
					{
						_SmoothingVelocities[smoothingVelocity.Key] = smoothingVelocity.Value;
					}
					return;
				}
			}
			_SmoothingVelocities?.Clear();
		}

		public float GetLayerWeight(int layerIndex)
		{
			return Playable.GetLayerWeight(layerIndex);
		}

		public void SetLayerWeight(int layerIndex, float weight)
		{
			Playable.SetLayerWeight(layerIndex, weight);
		}

		public int GetLayerCount()
		{
			return Playable.GetLayerCount();
		}

		public int GetLayerIndex(string layerName)
		{
			return Playable.GetLayerIndex(layerName);
		}

		public string GetLayerName(int layerIndex)
		{
			return Playable.GetLayerName(layerIndex);
		}

		public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex = 0)
		{
			return Playable.GetCurrentAnimatorStateInfo(layerIndex);
		}

		public AnimatorStateInfo GetNextAnimatorStateInfo(int layerIndex = 0)
		{
			return Playable.GetNextAnimatorStateInfo(layerIndex);
		}

		public bool HasState(int layerIndex, int stateID)
		{
			return Playable.HasState(layerIndex, stateID);
		}

		public bool IsInTransition(int layerIndex = 0)
		{
			return Playable.IsInTransition(layerIndex);
		}

		public AnimatorTransitionInfo GetAnimatorTransitionInfo(int layerIndex = 0)
		{
			return Playable.GetAnimatorTransitionInfo(layerIndex);
		}

		public AnimatorClipInfo[] GetCurrentAnimatorClipInfo(int layerIndex = 0)
		{
			return Playable.GetCurrentAnimatorClipInfo(layerIndex);
		}

		public void GetCurrentAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips)
		{
			Playable.GetCurrentAnimatorClipInfo(layerIndex, clips);
		}

		public int GetCurrentAnimatorClipInfoCount(int layerIndex = 0)
		{
			return Playable.GetCurrentAnimatorClipInfoCount(layerIndex);
		}

		public AnimatorClipInfo[] GetNextAnimatorClipInfo(int layerIndex = 0)
		{
			return Playable.GetNextAnimatorClipInfo(layerIndex);
		}

		public void GetNextAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips)
		{
			Playable.GetNextAnimatorClipInfo(layerIndex, clips);
		}

		public int GetNextAnimatorClipInfoCount(int layerIndex = 0)
		{
			return Playable.GetNextAnimatorClipInfoCount(layerIndex);
		}

		private void DeserializeParameterBindings()
		{
			if (Graph != null)
			{
				DisposeParameterBindings();
				_SerializedParameterBindings?.Deserialize(this);
			}
		}

		private void AddParameterBinding(IDisposable disposable)
		{
			if (_ParameterBindings == null)
			{
				_ParameterBindings = new List<IDisposable>();
			}
			_ParameterBindings.Add(disposable);
		}

		private void DisposeParameterBindings()
		{
			if (_ParameterBindings != null)
			{
				for (int num = _ParameterBindings.Count - 1; num >= 0; num--)
				{
					_ParameterBindings[num].Dispose();
				}
				_ParameterBindings.Clear();
			}
		}

		public void BindAllParameters()
		{
			int num = Playable.GetParameterCount();
			for (int i = 0; i < num; i++)
			{
				AnimatorControllerParameter parameter = Playable.GetParameter(i);
				BindParameter(parameter.name, parameter);
			}
		}

		public void BindParameter(StringReference name)
		{
			BindParameter(name, name);
		}

		public void BindParameter(StringReference animancerParameter, string controllerParameterName)
		{
			BindParameter(animancerParameter, Animator.StringToHash(controllerParameterName));
		}

		public void BindParameter(StringReference animancerParameter, int controllerParameterHash)
		{
			int num = Playable.GetParameterCount();
			for (int i = 0; i < num; i++)
			{
				AnimatorControllerParameter parameter = Playable.GetParameter(i);
				if (parameter.nameHash == controllerParameterHash)
				{
					BindParameter(animancerParameter, parameter);
					break;
				}
			}
		}

		public void BindParameter(StringReference animancerParameter, AnimatorControllerParameter controllerParameter)
		{
			switch (controllerParameter.type)
			{
			case AnimatorControllerParameterType.Float:
				BindFloat(animancerParameter, controllerParameter.nameHash);
				break;
			case AnimatorControllerParameterType.Int:
				BindInt(animancerParameter, controllerParameter.nameHash);
				break;
			case AnimatorControllerParameterType.Bool:
			case AnimatorControllerParameterType.Trigger:
				BindBool(animancerParameter, controllerParameter.nameHash);
				break;
			}
		}

		public ParameterBinding<bool> BindBool(StringReference name)
		{
			return BindBool(name, name);
		}

		public ParameterBinding<bool> BindBool(StringReference animancerParameter, string controllerParameterName)
		{
			return BindBool(animancerParameter, Animator.StringToHash(controllerParameterName));
		}

		public ParameterBinding<bool> BindBool(StringReference animancerParameter, int controllerParameterHash)
		{
			ParameterBinding<bool> parameterBinding = new ParameterBinding<bool>(Graph.Parameters.GetOrCreate<bool>(animancerParameter), (bool value) =>
			{
				Playable.SetBool(controllerParameterHash, value);
			});
			AddParameterBinding(parameterBinding);
			return parameterBinding;
		}

		public ParameterBinding<float> BindFloat(StringReference name)
		{
			return BindFloat(name, name);
		}

		public ParameterBinding<float> BindFloat(StringReference animancerParameter, string controllerParameterName)
		{
			return BindFloat(animancerParameter, Animator.StringToHash(controllerParameterName));
		}

		public ParameterBinding<float> BindFloat(StringReference animancerParameter, int controllerParameterHash)
		{
			ParameterBinding<float> parameterBinding = new ParameterBinding<float>(Graph.Parameters.GetOrCreate<float>(animancerParameter), (float value) =>
			{
				Playable.SetFloat(controllerParameterHash, value);
			});
			AddParameterBinding(parameterBinding);
			return parameterBinding;
		}

		public ParameterBinding<int> BindInt(StringReference name)
		{
			return BindInt(name, name);
		}

		public ParameterBinding<int> BindInt(StringReference animancerParameter, string controllerParameterName)
		{
			return BindInt(animancerParameter, Animator.StringToHash(controllerParameterName));
		}

		public ParameterBinding<int> BindInt(StringReference animancerParameter, int controllerParameterHash)
		{
			ParameterBinding<int> parameterBinding = new ParameterBinding<int>(Graph.Parameters.GetOrCreate<int>(animancerParameter), (int value) =>
			{
				Playable.SetInteger(controllerParameterHash, value);
			});
			AddParameterBinding(parameterBinding);
			return parameterBinding;
		}
	}
}
