namespace Slate.ActionClips
{
	[Category("GameObject")]
	[Description("Set the actor active state (visibility) for a period of time or permantentely if length is zero.")]
	public class SetActorActiveState : ActorActionClip, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SetActorActiveState <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SetActorActiveState setActorActiveState = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							((Slate.ActionClip)(setActorActiveState)).OnEnter();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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
					<>1__state = -2;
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
		private float _length;

		public ActiveState activeState = (ActiveState)(1);

		private bool lastState;

		private bool currentState;

		private bool temporary;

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

		public override string info => $"{activeState} Actor";

		protected virtual bool ActiveCondition()
		{
			return activeState == (ActiveState)ExprUtility.Xor((-2097817526), (-2097817525));
		}

		[AsyncStateMachine(typeof(<Prepare>d__11))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(Slate.ActionClips.SetActorActiveState.<Prepare>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetActorActive(bool active)
		{
			int num = 0;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				default:
					gameObject = ((Slate.ActionClips.SetActorActiveState)(this)).GetSafeActor();
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((GameObject)(gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private GameObject GetSafeActor()
		{
			int num = 0;
			GameObject gameObject = default;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				default:
					gameObject = ((Slate.ActionClip)(this)).actor;
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return null;
				case 1:
					if (((Transform)(((GameObject)(gameObject)).transform)).IsChildOf((Transform)(((UnityEngine.Component)(cutscene)).transform)))
					{
						return null;
					}
					break;
				case 3:
					if (cutscene.IsDestroying)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((object)cutscene != null)
					{
						num = 3;
						continue;
					}
					break;
				}
				break;
			}
			return gameObject;
		}

		protected override void OnEnter()
		{
			int num = 4;
			SetActorActiveState setActorActiveState2 = default;
			GameObject gameObject = default;
			SetActorActiveState setActorActiveState = default;
			int num2 = default;
			while (true)
			{
				SetActorActiveState setActorActiveState3;
				bool flag;
				switch (num)
				{
				case 2:
					setActorActiveState3 = setActorActiveState2;
					flag = (((GameObject)(gameObject)).activeSelf ? 1 : 0) == 0;
					goto IL_00b1;
				case 3:
					setActorActiveState3 = setActorActiveState2;
					flag = ((Slate.ActionClips.SetActorActiveState)(this)).ActiveCondition();
					goto IL_00b1;
				default:
					gameObject = ((Slate.ActionClips.SetActorActiveState)(this)).GetSafeActor();
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					lastState = ((GameObject)(gameObject)).activeSelf;
					if (activeState != (ActiveState)2)
					{
						setActorActiveState2 = this;
						num = 3;
					}
					else
					{
						setActorActiveState2 = this;
						num = 2;
					}
					break;
				case 1:
					{
						((Slate.ActionClips.SetActorActiveState)(setActorActiveState)).SetActorActive((((byte)num2)) != 0);
						currentState = ((GameObject)(gameObject)).activeSelf;
						temporary = ((Slate.ActionClip)(this)).length > 1913848805;
						return;
					}
					IL_00b1:
					num2 = (flag ? 1 : 0);
					setActorActiveState = setActorActiveState3;
					num = 1;
					break;
				}
			}
		}

		protected override void OnExit()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Slate.ActionClips.SetActorActiveState)(this)).SetActorActive(((((currentState ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if (temporary)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnReverseEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Slate.ActionClips.SetActorActiveState)(this)).SetActorActive(((currentState ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if (temporary)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnReverse()
		{
			((Slate.ActionClips.SetActorActiveState)(this)).SetActorActive(((lastState ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnRootDestroyed()
		{
			int num = 2;
			GameObject gameObject2 = default;
			object obj = default;
			GameObject gameObject = default;
			IDirector director = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					gameObject2 = (GameObject)obj;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					return;
				case 4:
					obj2 = ((Slate.IDirector)(director)).context;
					goto IL_00fb;
				case 3:
					obj2 = null;
					goto IL_00fb;
				case 0:
					if (((Transform)(((GameObject)(gameObject)).transform)).IsChildOf((Transform)(((GameObject)(gameObject2)).transform)))
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					{
						temporary = (byte)(0) != 0;
						return;
					}
					IL_00fb:
					obj = obj2;
					num = 1;
					continue;
				}
				gameObject = ((Slate.ActionClip)(this)).actor;
				IDirector director2 = ((Slate.ActionClip)(this)).root;
				if (director2 == null)
				{
					director = director2;
					num = 3;
				}
				else
				{
					director = director2;
					num = 4;
				}
			}
		}
	}
}
