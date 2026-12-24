namespace Slate.ActionClips
{
	[Category("Transform")]
	public class RotateTo : ActorActionClip, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RotateTo <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RotateTo rotateTo = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((RotateTo)(rotateTo)).DoEnter();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00e5;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e5;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e5:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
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

		private const int HandoffFrameWindow = 1;

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public Vector3 targetRotation;

		public EaseType interpolation = (EaseType)3;

		private Vector3 originalRot;

		private GameObject _cachedActor;

		private Quaternion _lastAppliedRot;

		private bool _hasApplied;

		private static readonly Dictionary<int, (Quaternion rotation, int frame)> s_handoffs = new Dictionary<int, (Quaternion, int)>();

		public override string info => $"Rotate To\n{targetRotation}";

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override float blendIn => ((Slate.ActionClip)(this)).length;

		[AsyncStateMachine(typeof(<Prepare>d__16))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(RotateTo.<Prepare>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			int num = 0;
			Action<ActionClip> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action(this);
					return;
				}
				((RotateTo)(this)).DoEnter();
				Action<ActionClip> onEnterCallback = OnEnterCallback;
				if (onEnterCallback == null)
				{
					action = onEnterCallback;
					num = 1;
				}
				else
				{
					action = onEnterCallback;
					num = 2;
				}
			}
		}

		private void DoEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					_cachedActor = ((Slate.ActionClip)(this)).actor;
					((RotateTo)(this)).TryConsumeHandoff();
					originalRot = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).eulerAngles;
					return;
				}
				num = 1;
			}
		}

		private void TryConsumeHandoff()
		{
			int key = default;
			(Quaternion, int) value = default;
						goto __obf_state_504_default;
			__obf_state_504_2:
				s_handoffs.Remove(key);
				if (Time.frameCount - value.Item2 > (1))
				{
					return;
				}
				goto __obf_state_504_0;
			__obf_state_504_1:
				key = ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).GetInstanceID();
				if (s_handoffs.TryGetValue(key, out value))
				{
					goto __obf_state_504_2;
				}
				return;
			__obf_state_504_default:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_504_1;
			__obf_state_504_0:
				((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (value.Item1);
				return;


		}

		protected override void OnExit()
		{
			int num = 0;
			Action<ActionClip> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action(this);
					return;
				}
				Action<ActionClip> onExitCallback = OnExitCallback;
				if (onExitCallback == null)
				{
					action = onExitCallback;
					num = 2;
				}
				else
				{
					action = onExitCallback;
					num = 1;
				}
			}
		}

		protected override void OnUpdate(float deltaTime)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).eulerAngles = (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (originalRot), (targetRotation), (deltaTime / ((Slate.ActionClip)(this)).length)));
					goto IL_0021;
				case 1:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).eulerAngles = (targetRotation);
					goto IL_0021;
				default:
					num = ((((Slate.ActionClip)(this)).length != 1913848805) ? 2 : 1);
					break;
				case 0:
					{
						_lastAppliedRot = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation;
						_hasApplied = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_0021:
					num = 0;
					break;
				}
			}
		}

		protected override void OnReverse()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).eulerAngles = (originalRot);
					return;
				}
				num = 1;
			}
		}

		protected override void OnRootDestroyed()
		{
						goto __obf_state_505_default;
			__obf_state_505_default:
				((Slate.ActionClip)(this)).OnRootDestroyed();
				if (Application.isPlaying)
				{
					goto __obf_state_505_0;
				}
				goto IL_0022;
			__obf_state_505_0:
				if ((UnityEngine.Object)(_cachedActor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_505_1;
				}
				goto IL_0022;
			__obf_state_505_3:
				s_handoffs[((UnityEngine.Object)(_cachedActor)).GetInstanceID()] = (_lastAppliedRot, Time.frameCount);
				goto IL_0022;
			__obf_state_505_1:
				if (_hasApplied)
				{
					goto __obf_state_505_3;
				}
				goto IL_0022;
			__obf_state_505_4:
				{
					_cachedActor = null;
					_hasApplied = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			IL_0022:
				goto __obf_state_505_4;


		}
	}
}
