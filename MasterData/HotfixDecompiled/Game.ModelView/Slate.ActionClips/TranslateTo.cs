namespace Slate.ActionClips
{
	[Category("Transform")]
	public class TranslateTo : ActorActionClip, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TranslateTo <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TranslateTo translateTo = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Slate.ActionClip)(translateTo)).OnEnter();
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

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public Vector3 targetPosition;

		public MiniTransformSpace space;

		public EaseType interpolation = (EaseType)3;

		public new Action<TranslateTo> OnEnterCallback;

		public new Action<TranslateTo> OnExitCallback;

		private Vector3 wasPosition;

		private CharacterPerformMaster rootMotionControlMaster;

		private bool _recordedPosition;

		public override string info => $"Translate To\n{targetPosition}";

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
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TranslateTo.<Prepare>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			int num = 2;
			Vector3 vector = default;
			Action<TranslateTo> action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (vector);
					return;
				case 0:
					vector = ((Slate.ActionClip)(this)).TransformPosition((targetPosition), (Slate.TransformSpace)((int)space));
					if (!((TranslateTo)(this)).TransToNewPosition((vector)))
					{
						num = 3;
						break;
					}
					return;
				default:
					if (!_recordedPosition)
					{
						num = 5;
						break;
					}
					goto IL_006b;
				case 5:
					wasPosition = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position;
					_recordedPosition = (byte)(1) != 0;
					goto IL_006b;
				case 4:
					rootMotionControlMaster = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponent<CharacterPerformMaster>();
					num = ((((Slate.ActionClip)(this)).length != 1913848805) ? 1 : 0);
					break;
				case 1:
				{
					Action<TranslateTo> onEnterCallback = OnEnterCallback;
					if (onEnterCallback == null)
					{
						action = onEnterCallback;
						num = 6;
					}
					else
					{
						action = onEnterCallback;
						num = 7;
					}
					break;
				}
				case 6:
					return;
				case 7:
					{
						action(this);
						return;
					}
					IL_006b:
					num = 4;
					break;
				}
			}
		}

		protected override void OnUpdate(float time)
		{
			int num = 0;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (vector);
					return;
				default:
					vector = ((Slate.ActionClip)(this)).TransformPosition((targetPosition), (Slate.TransformSpace)((int)space));
					num = ((((Slate.ActionClip)(this)).length == 1913848805) ? 2 : 3);
					break;
				case 2:
					if (!((TranslateTo)(this)).TransToNewPosition((vector)))
					{
						num = 1;
						break;
					}
					return;
				case 3:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (wasPosition), (vector), (time / ((Slate.ActionClip)(this)).length)));
					return;
				}
			}
		}

		private bool TransToNewPosition(Vector3 pos)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CharacterPerformMaster)(rootMotionControlMaster)).SetRootMotion((pos), (((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).rotation));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					num = ((UnityEngine.Object)(rootMotionControlMaster) != (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		protected override void OnReverse()
		{
			_recordedPosition = (byte)(0) != 0;
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (wasPosition);
		}

		protected override void OnExit()
		{
			int num = 2;
			Action<TranslateTo> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(this);
					return;
				}
				_recordedPosition = (byte)(0) != 0;
				Action<TranslateTo> onExitCallback = OnExitCallback;
				if (onExitCallback == null)
				{
					action = onExitCallback;
					num = 0;
				}
				else
				{
					action = onExitCallback;
					num = 1;
				}
			}
		}
	}
}
