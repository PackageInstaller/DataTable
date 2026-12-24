namespace Slate
{
	[Attachable(new System.Type[] { typeof(ActionTrack) })]
	public abstract class ActionClip : MonoBehaviour, IDirectable, IKeyable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__91 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
				{
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		[HideInInspector]
		private float _startTime;

		[SerializeField]
		[HideInInspector]
		private AnimationDataCollection _animationData;

		public Action<ActionClip> OnEnterCallback;

		public Action<ActionClip> OnExitCallback;

		[SerializeField]
		[HideInInspector]
		private bool _loop;

		[NonSerialized]
		private string[] _cachedAnimParamPaths;

		public IDirector root
		{
			get
			{
				if (((Slate.ActionClip)(this)).parent == null)
				{
					return null;
				}
				return ((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).root;
			}
		}

		public IDirectable parent { get; private set; }

		public GameObject actor
		{
			get
			{
				if (((Slate.ActionClip)(this)).parent == null)
				{
					return null;
				}
				return ((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).actor;
			}
		}

		public IDirector parentCutscene
		{
			get
			{
				if (((Slate.ActionClip)(this)).parent == null)
				{
					return null;
				}
				return ((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).parentCutscene;
			}
		}

		IEnumerable<IDirectable> IDirectable.children => null;

		public AnimationDataCollection animationData
		{
			get
			{
				return _animationData;
			}
			private set
			{
				_animationData = value;
			}
		}

		public float startTime
		{
			get
			{
				return _startTime;
			}
			set
			{
				if (_startTime != value)
				{
					_startTime = Mathf.Max((value), (0f));
					((Slate.ActionClip)(this)).blendIn = (Mathf.Clamp((((Slate.ActionClip)(this)).blendIn), (0f), (((Slate.ActionClip)(this)).length - ((Slate.ActionClip)(this)).blendOut)));
					((Slate.ActionClip)(this)).blendOut = (Mathf.Clamp((((Slate.ActionClip)(this)).blendOut), (0f), (((Slate.ActionClip)(this)).length - ((Slate.ActionClip)(this)).blendIn)));
				}
			}
		}

		public float endTime
		{
			get
			{
				return ((Slate.ActionClip)(this)).startTime + ((Slate.ActionClip)(this)).length;
			}
			set
			{
				if (((Slate.ActionClip)(this)).startTime + ((Slate.ActionClip)(this)).length != value)
				{
					((Slate.ActionClip)(this)).length = (Mathf.Max((value - ((Slate.ActionClip)(this)).startTime), (0f)));
					((Slate.ActionClip)(this)).blendOut = (Mathf.Clamp((((Slate.ActionClip)(this)).blendOut), (0f), (((Slate.ActionClip)(this)).length - ((Slate.ActionClip)(this)).blendIn)));
					((Slate.ActionClip)(this)).blendIn = (Mathf.Clamp((((Slate.ActionClip)(this)).blendIn), (0f), (((Slate.ActionClip)(this)).length - ((Slate.ActionClip)(this)).blendOut)));
				}
			}
		}

		public bool isActive
		{
			get
			{
				if (((Slate.ActionClip)(this)).parent == null)
				{
					return false;
				}
				if (((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).isActive)
				{
					return ((Slate.ActionClip)(this)).isValid;
				}
				return false;
			}
		}

		public bool isCollapsed
		{
			get
			{
				if (((Slate.ActionClip)(this)).parent == null)
				{
					return false;
				}
				return ((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).isCollapsed;
			}
		}

		public bool isLocked
		{
			get
			{
				if (((Slate.ActionClip)(this)).parent == null)
				{
					return false;
				}
				return ((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).isLocked;
			}
		}

		public virtual float length
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public virtual float blendIn
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public virtual float blendOut
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public virtual bool canCrossBlend => false;

		public virtual bool loop
		{
			get
			{
				return _loop;
			}
			set
			{
				_loop = value;
			}
		}

		public virtual string info
		{
			get
			{
				NameAttribute nameAttribute = Slate.ReflectionTools.RTGetAttribute<Slate.NameAttribute>((System.Type)(GetType()), ((1)) != 0);
				if (nameAttribute != null)
				{
					return nameAttribute.name;
				}
				return StringUtility.SplitCamelCase((string)(GetType().Name));
			}
		}

		public virtual bool isValid => (UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null);

		public virtual TransformSpace defaultTransformSpace => TransformSpace.CutsceneSpace;

		private string[] animatedParameterPaths
		{
			get
			{
				if (_cachedAnimParamPaths == null)
				{
					return _cachedAnimParamPaths = AnimationDataUtility.GetAnimatableMemberPaths((this));
				}
				return _cachedAnimParamPaths;
			}
		}

		protected virtual bool handleParametersRegistrationManually => ((Slate.ActionClip)(this)).animatedParametersTarget != this;

		public virtual object animatedParametersTarget => this;

		public virtual EaseType animatedParametersInterpolation => EaseType.Linear;

		public virtual bool useWeightInParameters => false;

		public bool hasParameters
		{
			get
			{
				if (((Slate.ActionClip)(this)).animationData != null)
				{
					return ((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).isValid;
				}
				return false;
			}
		}

		public bool hasActiveParameters
		{
			get
			{
				if (!((Slate.ActionClip)(this)).hasParameters || !((Slate.ActionClip)(this)).isValid)
				{
					return false;
				}
				for (int i = 0; i < ((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).animatedParameters.Count; i++)
				{
					if (((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).animatedParameters[i])).enabled)
					{
						return true;
					}
				}
				return false;
			}
		}

		protected bool HasEnter { get; private set; }

		protected bool HasPredisabled { get; private set; }

		bool IDirectable.Initialize()
		{
			return ((Slate.ActionClip)(this)).OnInitialize();
		}

		void IDirectable.Enter()
		{
			if (((Behaviour)(this)).enabled)
			{
				((Slate.ActionClip)(this)).SetAnimParamsSnapshot();
				((Slate.ActionClip)(this)).HasEnter = ((1)) != 0;
				((Slate.ActionClip)(this)).OnEnter();
			}
		}

		void IDirectable.Update(float time, float previousTime)
		{
			if (((Behaviour)(this)).enabled)
			{
				((Slate.ActionClip)(this)).UpdateAnimParams((time), (previousTime));
				((Slate.ActionClip)(this)).OnUpdate((time), (previousTime));
			}
		}

		void IDirectable.Exit()
		{
			((Slate.ActionClip)(this)).HasEnter = ((0)) != 0;
			((Slate.ActionClip)(this)).OnExit();
		}

		void IDirectable.ReverseEnter()
		{
			((Slate.ActionClip)(this)).OnReverseEnter();
		}

		void IDirectable.Reverse()
		{
			((Slate.ActionClip)(this)).RestoreAnimParamsSnapshot();
			((Slate.ActionClip)(this)).OnReverse();
		}

		void IDirectable.RootEnabled()
		{
			((Slate.ActionClip)(this)).HasPredisabled = ((0)) != 0;
			((Slate.ActionClip)(this)).OnRootEnabled();
		}

		void IDirectable.RootDisabled()
		{
			((Slate.ActionClip)(this)).OnRootDisabled();
		}

		void IDirectable.RootUpdated(float time, float previousTime)
		{
			((Slate.ActionClip)(this)).OnRootUpdated((time), (previousTime));
		}

		void IDirectable.RootDestroyed()
		{
			((Slate.ActionClip)(this)).HasEnter = ((0)) != 0;
			((Slate.ActionClip)(this)).OnRootDestroyed();
		}

		void IDirectable.RootPreDisabled()
		{
			if (!((Slate.ActionClip)(this)).HasPredisabled)
			{
				((Slate.ActionClip)(this)).HasPredisabled = ((1)) != 0;
				((Slate.ActionClip)(this)).OnRootPreDisabled();
			}
		}

		public void PostCreate(IDirectable parent)
		{
			((Slate.ActionClip)(this)).parent = (Slate.IDirectable)(parent);
			((Slate.ActionClip)(this)).CreateAnimationDataCollection();
			((Slate.ActionClip)(this)).OnCreate();
		}

		public void Validate()
		{
			((Slate.ActionClip)(this)).OnAfterValidate();
		}

		public void Validate(IDirector root, IDirectable parent, IDirector parentCutscene)
		{
			((Slate.ActionClip)(this)).parent = (Slate.IDirectable)(parent);
			((UnityEngine.Object)(this)).hideFlags = (HideFlags)(1);
			((Slate.ActionClip)(this)).ValidateAnimParams();
			((Slate.ActionClip)(this)).OnAfterValidate();
		}

		protected virtual bool OnInitialize()
		{
			return true;
		}

		protected virtual void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnterAsync();
			OnEnterCallback?.Invoke(this);
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__91))]
		protected unsafe virtual ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__91 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(Slate.ActionClip.<OnEnterAsync>d__91*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnUpdate(float time, float previousTime)
		{
			time = Mathf.Round((time / (1f / 60f)));
			time *= 1f / 60f;
			((Slate.ActionClip)(this)).OnUpdate((time));
		}

		protected virtual void OnUpdate(float time)
		{
		}

		protected virtual void OnExit()
		{
			OnExitCallback?.Invoke(this);
		}

		protected virtual void OnReverse()
		{
		}

		protected virtual void OnReverseEnter()
		{
		}

		protected virtual void OnDrawGizmosSelected()
		{
		}

		protected virtual void OnSceneGUI()
		{
		}

		protected virtual void OnCreate()
		{
		}

		protected virtual void OnAfterValidate()
		{
		}

		protected virtual void OnRootEnabled()
		{
		}

		protected virtual void OnRootDisabled()
		{
		}

		protected virtual void OnRootUpdated(float time, float previousTime)
		{
		}

		protected virtual void OnRootDestroyed()
		{
		}

		protected virtual void OnRootPreDisabled()
		{
		}

		public virtual void OnPause()
		{
		}

		public virtual void OnResume()
		{
		}

		public virtual void OnCutsceneStopped()
		{
		}

		public bool RootTimeWithinRange()
		{
			return ((Slate.IDirectable)(this)).IsRootTimeWithinClip();
		}

		public Vector3 TransformPosition(Vector3 point, TransformSpace space)
		{
			return ((Slate.IDirectable)(this)).TransformPosition((point), (Slate.TransformSpace)((int)space));
		}

		public Vector3 InverseTransformPosition(Vector3 point, TransformSpace space)
		{
			return ((Slate.IDirectable)(this)).InverseTransformPosition((point), (Slate.TransformSpace)((int)space));
		}

		public Quaternion TransformRotation(Vector3 euler, TransformSpace space)
		{
			return ((Slate.IDirectable)(this)).TransformRotation((euler), (Slate.TransformSpace)((int)space));
		}

		public Vector3 InverseTransformRotation(Quaternion rot, TransformSpace space)
		{
			return ((Slate.IDirectable)(this)).InverseTransformRotation((rot), (Slate.TransformSpace)((int)space));
		}

		public Vector3 ActorPositionInSpace(TransformSpace space)
		{
			return ((Slate.IDirectable)(this)).ActorPositionInSpace((Slate.TransformSpace)((int)space));
		}

		public Transform GetSpaceTransform(TransformSpace space, GameObject actorOverride = null)
		{
			return ((Slate.IDirectable)(this)).GetSpaceTransform((Slate.TransformSpace)((int)space), (GameObject)(actorOverride));
		}

		public ActionClip GetPreviousClip()
		{
			return ((Slate.IDirectable)(this)).GetPreviousSibling<Slate.ActionClip>();
		}

		public ActionClip GetNextClip()
		{
			return ((Slate.IDirectable)(this)).GetNextSibling<Slate.ActionClip>();
		}

		public float GetClipWeight()
		{
			return ((Slate.ActionClip)(this)).GetClipWeight((((Slate.IDirector)(((Slate.ActionClip)(this)).root)).currentTime - ((Slate.ActionClip)(this)).startTime));
		}

		public float GetClipWeight(float time)
		{
			return ((Slate.ActionClip)(this)).GetClipWeight((time), (((Slate.ActionClip)(this)).blendIn), (((Slate.ActionClip)(this)).blendOut));
		}

		public float GetClipWeight(float time, float blendInOut)
		{
			return ((Slate.ActionClip)(this)).GetClipWeight((time), (blendInOut), (blendInOut));
		}

		public float GetClipWeight(float time, float blendIn, float blendOut)
		{
			return ((Slate.IDirectable)(this)).GetWeight((time), (blendIn), (blendOut));
		}

		public void TryMatchSubClipLength()
		{
			if (this is ISubClipContainable)
			{
				((Slate.ActionClip)(this)).length = (((ISubClipContainable)(this as ISubClipContainable)).subClipLength / ((ISubClipContainable)(this as ISubClipContainable)).subClipSpeed);
			}
		}

		public void TryMatchPreviousSubClipLoop()
		{
			if (this is ISubClipContainable)
			{
				((Slate.ActionClip)(this)).length = (((ISubClipContainable)(this as ISubClipContainable)).GetPreviousLoopLocalTime());
			}
		}

		public void TryMatchNexSubClipLoop()
		{
			if (this is ISubClipContainable)
			{
				float num = ((ISubClipContainable)(this as ISubClipContainable)).GetNextLoopLocalTime();
				ActionClip actionClip = ((Slate.ActionClip)(this)).GetNextClip();
				if ((UnityEngine.Object)(actionClip) == (UnityEngine.Object)(null) || ((Slate.ActionClip)(this)).startTime + num <= ((Slate.ActionClip)(actionClip)).startTime)
				{
					((Slate.ActionClip)(this)).length = (num);
				}
			}
		}

		private string GetParameterName<T, TResult>(Expression<Func<T, TResult>> func)
		{
			return ReflectionTools.GetMemberPath(func);
		}

		public AnimatedParameter GetParameter<T, TResult>(Expression<Func<T, TResult>> func)
		{
			return ((Slate.ActionClip)(this)).GetParameter((string)(GetParameterName(func)));
		}

		public AnimatedParameter GetParameter(string paramName)
		{
			if (((Slate.ActionClip)(this)).animationData == null)
			{
				return null;
			}
			return ((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).GetParameterOfName((string)(paramName));
		}

		public void SetParameterEnabled<T, TResult>(Expression<Func<T, TResult>> func, bool enabled)
		{
			((Slate.ActionClip)(this)).SetParameterEnabled((string)(GetParameterName(func)), ((enabled ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetParameterEnabled(string paramName, bool enabled)
		{
			AnimatedParameter animatedParameter = ((Slate.ActionClip)(this)).GetParameter((string)(paramName));
			if (animatedParameter != null)
			{
				((Slate.AnimatedParameter)(animatedParameter)).SetEnabled(((enabled ? ((byte)1) : ((byte)0))) != 0, (((Slate.IDirector)(((Slate.ActionClip)(this)).root)).currentTime - ((Slate.ActionClip)(this)).startTime));
			}
		}

		public void ResetAnimatedParameters()
		{
			if (((Slate.ActionClip)(this)).animationData != null)
			{
				((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).Reset();
			}
		}

		private void CreateAnimationDataCollection()
		{
			if (!((Slate.ActionClip)(this)).handleParametersRegistrationManually && ((Slate.ActionClip)(this)).animatedParameterPaths != null && ((Slate.ActionClip)(this)).animatedParameterPaths.Length != 0)
			{
				((Slate.ActionClip)(this)).animationData = (Slate.AnimationDataCollection)(new AnimationDataCollection(this, GetType(), ((Slate.ActionClip)(this)).animatedParameterPaths, null));
			}
		}

		private void ValidateAnimParams()
		{
			if (((Slate.ActionClip)(this)).animationData != null)
			{
				((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).Validate((Slate.IKeyable)(this));
			}
			if (Application.isPlaying || ((Slate.ActionClip)(this)).handleParametersRegistrationManually)
			{
				return;
			}
			if (((Slate.ActionClip)(this)).animatedParameterPaths == null || ((Slate.ActionClip)(this)).animatedParameterPaths.Length == 0)
			{
				((Slate.ActionClip)(this)).animationData = (Slate.AnimationDataCollection)(null);
				return;
			}
			for (int i = 0; i < ((Slate.ActionClip)(this)).animatedParameterPaths.Length; i++)
			{
				string text = ((Slate.ActionClip)(this)).animatedParameterPaths[i];
				if (!string.IsNullOrEmpty(text))
				{
					((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).TryAddParameter((Slate.IKeyable)(this), (System.Type)(GetType()), (string)(text), (string)(null));
				}
			}
			AnimatedParameter[] array = ((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).animatedParameters.ToArray();
			foreach (AnimatedParameter animatedParameter in array)
			{
				if (!((Slate.AnimatedParameter)(animatedParameter)).isValid)
				{
					((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).RemoveParameter((Slate.AnimatedParameter)(animatedParameter));
				}
				else if (!((IEnumerable<string>)(((Slate.ActionClip)(this)).animatedParameterPaths)).Contains((string)(((Slate.AnimatedParameter)(animatedParameter)).parameterName)))
				{
					((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).RemoveParameter((Slate.AnimatedParameter)(animatedParameter));
				}
			}
		}

		private void SetAnimParamsSnapshot()
		{
			if (((Slate.ActionClip)(this)).hasParameters)
			{
				((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).SetVirtualTransformParent((Transform)(((Slate.ActionClip)(this)).GetSpaceTransform((Slate.TransformSpace)((int)((Slate.ActionClip)(this)).defaultTransformSpace), (GameObject)(null))));
				((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).SetSnapshot();
			}
		}

		private void UpdateAnimParams(float time, float previousTime)
		{
			if (((Slate.ActionClip)(this)).hasParameters)
			{
				float num = 1f;
				if (((Slate.ActionClip)(this)).useWeightInParameters)
				{
					float num2 = ((Slate.ActionClip)(this)).GetClipWeight((time));
					num = ((((Slate.ActionClip)(this)).animatedParametersInterpolation == EaseType.Linear) ? num2 : Slate.Easing.Ease((Slate.EaseType)((int)((Slate.ActionClip)(this)).animatedParametersInterpolation), (0f), (1f), (num2)));
				}
				((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).Evaluate((time), (previousTime), (num));
			}
		}

		private void RestoreAnimParamsSnapshot()
		{
			if (((Slate.ActionClip)(this)).hasParameters)
			{
				((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).RestoreSnapshot();
			}
		}

		public virtual GameObject GetSelectObject()
		{
			return null;
		}

		public virtual float GetStartTime()
		{
			return ((Slate.ActionClip)(this)).startTime;
		}

		public virtual AnimationClip GetAnimationClip()
		{
			return null;
		}

		public virtual float GetAnimationTime()
		{
			return -1f;
		}

		public virtual GameObject GetActor()
		{
			return ((Slate.ActionClip)(this)).actor;
		}

		string IDirectable.get_name()
		{
			return ((UnityEngine.Object)(this)).name;
		}
	}
}
