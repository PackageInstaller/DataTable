namespace VGame.Battle.Function.Skill
{
	[FriendOf(typeof(FSMComponent))]
	public static class FSMComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_FSMComponent_DestroySystem : DestroySystem<FSMComponent>
		{
			protected override void Destroy(FSMComponent self)
			{
				FSMComponentSystem.Destroy((FSMComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_FSMComponent_ResetSystem : ResetSystem<FSMComponent>
		{
			protected override void Reset(FSMComponent self)
			{
				FSMComponentSystem.Reset((FSMComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ChangeToSpecialAnimationState>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string animation;

			public FSMComponent self;

			public string animationLoop;

			public int cutsceneId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 8);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0081;
						case 1:
							eTTask = ((ETTask)(((FSMComponent)(self)).WaitState((string)("SpecialAnimation"), (ETTask)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0081;
						case 9:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((FSMComponent)(self)).WaitStateEnd((string)("SpecialAnimation"), (ETTask)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_019b;
						default:
							num2 = ((num == (1)) ? 7 : 6);
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019b;
						case 4:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(FSMComponentSystem.<ChangeToSpecialAnimationState>d__19*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 0:
							((FSMComponent)(((FSMComponent)(((FSMComponent)(((FSMComponent)(self)).AddVariable((string)("Animation"), (string)(animation)))).AddVariable((string)("AnimationLoop"), (string)(animationLoop)))).AddVariable((string)("SpecialAnimationDuration"), (-1)))).AddVariable((string)("SpecialAnimationCutsceneId"), (cutsceneId));
							if (((FSMComponent)(self)).TryManualCondition((EInputKey)(40)))
							{
								num2 = 1;
								continue;
							}
							break;
						case 6:
							if (string.IsNullOrEmpty(animation))
							{
								break;
							}
							num2 = 0;
							continue;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(FSMComponentSystem.<ChangeToSpecialAnimationState>d__19*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_019b:
							num2 = 5;
							continue;
							IL_0081:
							num2 = 9;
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitState>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ETTask cancelTask;

			public FSMComponent self;

			public string stateName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2;
					if (num == 0)
					{
						num2 = 5;
						goto IL_002c;
					}
					goto IL_01ba;
					IL_002c:
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								break;
							}
							goto end_IL_002c;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018f;
						case 0:
							if (((FSM)(((FSMComponent)(self)).Fsm)).currentStateName == stateName)
							{
								goto end_IL_002c;
							}
							num2 = 2;
							continue;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(FSMComponentSystem.<WaitState>d__11*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 4:
							if (((ETTask)(cancelTask)).IsCompleted)
							{
								goto end_IL_002c;
							}
							goto IL_0168;
						case 2:
							eTTask = ((ETTask<bool>)(FSMComponentSystem.WaitStateUpdate((UniFSM)(((FSMComponent)(self)).Fsm)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_018f;
						case 3:
							if (((FSMComponent)(self)).Fsm == null)
							{
								goto end_IL_002c;
							}
							num2 = 0;
							continue;
						default:
							{
								if (cancelTask != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_0168;
							}
							IL_018f:
							num2 = 7;
							continue;
							IL_0168:
							num2 = 3;
							continue;
						}
						goto IL_01ba;
						continue;
						end_IL_002c:
						break;
					}
					goto end_IL_0021;
					IL_01ba:
					num2 = 1;
					goto IL_002c;
					end_IL_0021:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitStateEnd>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ETTask cancelTask;

			public FSMComponent self;

			public string stateName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num != 0)
					{
						goto IL_00c5;
					}
					int num2 = 3;
					goto IL_0029;
					IL_0029:
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00af;
						case 0:
							if (((ETTask)(cancelTask)).IsCompleted)
							{
								goto end_IL_0029;
							}
							goto IL_00a4;
						case 7:
							if (!(((FSM)(((FSMComponent)(self)).Fsm)).currentStateName != stateName))
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0029;
						case 6:
							if (((FSMComponent)(self)).Fsm == null)
							{
								goto end_IL_0029;
							}
							num2 = 7;
							continue;
						default:
							if (cancelTask != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_00a4;
						case 2:
							eTTask = ((ETTask<bool>)(FSMComponentSystem.WaitStateUpdate((UniFSM)(((FSMComponent)(self)).Fsm)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00af;
						case 5:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								break;
							}
							goto end_IL_0029;
						case 4:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(FSMComponentSystem.<WaitStateEnd>d__12*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							}
							IL_00a4:
							num2 = 6;
							continue;
							IL_00af:
							num2 = 5;
							continue;
						}
						goto IL_00c5;
						continue;
						end_IL_0029:
						break;
					}
					goto end_IL_0021;
					IL_00c5:
					num2 = 1;
					goto IL_0029;
					end_IL_0021:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitStateUpdate>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public UniFSM self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 4 : 5);
					ETTask eTTask = default;
					List<ETTask> list2 = default;
					ETTask eTTask3 = default;
					ETTask eTTask4 = default;
					while (true)
					{
						List<ETTask> list;
						ETTask eTTask2;
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cb;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(FSMComponentSystem.<WaitStateUpdate>d__26*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						default:
							num2 = ((self != null) ? 1 : 3);
							continue;
						case 3:
							flag = (byte)(0) != 0;
							break;
						case 7:
							list2.Add(eTTask3);
							eTTask = ((ETTask)(eTTask4)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00cb;
						case 1:
							eTTask4 = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							list = self.StateUpdateTask;
							eTTask2 = eTTask4;
							if (TraceRt.On)
							{
								eTTask3 = eTTask2;
								list2 = list;
								num2 = 0;
								continue;
							}
							goto IL_01a4;
						case 0:
							list = list2;
							eTTask2 = eTTask3;
							TraceRt.WS((ExprUtility.Add((179803338), (12272311))));
							goto IL_01a4;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00cb:
							num2 = 6;
							continue;
							IL_01a4:
							eTTask3 = eTTask2;
							list2 = list;
							num2 = 7;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[EntitySystem]
		private static void Destroy(this FSMComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00c7;
			IL_00c7:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((FSMComponent)(self)).Fsm != null)
					{
						num = 0;
						continue;
					}
					goto IL_00d2;
				case 0:
					((FSM)(((FSMComponent)(self)).Fsm)).onStateEnter -= (Action<IState>)(new Action<IState>(self.OnStateEnter));
					((FSM)(((FSMComponent)(self)).Fsm)).onStateExit -= (Action<IState>)(new Action<IState>(self.OnStateExit));
					((Graph)(((FSMComponent)(self)).Fsm)).Stop((((byte)(0))) != 0);
					goto IL_00d2;
				case 1:
					{
						((FSMComponent)(self)).Fsm = (UniFSM)(null);
						return;
					}
					IL_00d2:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((304208470));
			goto IL_00c7;
		}

		[EntitySystem]
		private static void Reset(this FSMComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00d2;
			IL_00d2:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					((FSM)(((FSMComponent)(self)).Fsm)).onStateEnter -= (Action<IState>)(new Action<IState>(self.OnStateEnter));
					((FSM)(((FSMComponent)(self)).Fsm)).onStateExit -= (Action<IState>)(new Action<IState>(self.OnStateExit));
					((Graph)(((FSMComponent)(self)).Fsm)).Stop((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_003f;
				case 3:
					if (((FSMComponent)(self)).Fsm != null)
					{
						num = 0;
						continue;
					}
					goto IL_003f;
				case 1:
					{
						((FSMComponent)(self)).Fsm = (UniFSM)(null);
						return;
					}
					IL_003f:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((57818625));
			goto IL_00d2;
		}

		public static void OnStateEnter(this FSMComponent self, IState state)
		{
		}

		public static void OnStateExit(this FSMComponent self, IState state)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0043;
			IL_0043:
			num = 1;
			goto IL_0008;
			IL_0008:
			HurtComponent hurtComponent = default;
			int num2 = default;
			AttackInfo attackInfo = default;
			while (true)
			{
				AttackInfo attackInfo2;
				int num3;
				switch (num)
				{
				case 1:
					hurtComponent = ((Entity)(((Entity)(self)).Parent)).GetComponent<HurtComponent>();
					if (hurtComponent != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					attackInfo2 = ((HurtComponent)(hurtComponent)).AttackInfo;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						attackInfo = attackInfo2;
						num = 2;
						continue;
					}
					goto IL_00c9;
				case 2:
					attackInfo2 = attackInfo;
					num3 = TraceRt.WI((num2), (434976951));
					goto IL_00c9;
				case 4:
					{
						attackInfo.ParryHitTimes = num2;
						return;
					}
					IL_00c9:
					num2 = num3;
					attackInfo = attackInfo2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((63612204));
			goto IL_0043;
		}

		public static void EnterFrame(this FSMComponent self, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00db;
			IL_00db:
			num = 6;
			goto IL_000b;
			IL_000b:
			HashSet<int> hashSet2 = default;
			while (true)
			{
				HashSet<int> hashSet;
				switch (num)
				{
				case 4:
				{
					bool flag = ((FSM)(((FSMComponent)(self)).Fsm)).currentState.tag == 22;
					((Graph)(((FSMComponent)(self)).Fsm)).UpdateGraph((deltaTime));
					if (flag)
					{
						num = 7;
						continue;
					}
					goto IL_0036;
				}
				case 7:
					if (((FSM)(((FSMComponent)(self)).Fsm)).currentState.tag != 22)
					{
						num = 3;
						continue;
					}
					goto IL_0036;
				case 1:
					hashSet = hashSet2;
					TraceRt.WS((ExprUtility.Add((1585821215), (-1148782883))));
					goto IL_018d;
				case 2:
					((HashSet<int>)(hashSet2)).Clear();
					return;
				case 5:
					hashSet = ((FSMComponent)(self)).FsmStateEvents;
					if (TraceRt.On)
					{
						hashSet2 = hashSet;
						num = 1;
						continue;
					}
					goto IL_018d;
				case 3:
					((Graph)(((FSMComponent)(self)).Fsm)).UpdateGraph((deltaTime));
					goto IL_0036;
				case 6:
					{
						if (((FSMComponent)(self)).Fsm != null)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_0036:
					num = 5;
					continue;
					IL_018d:
					hashSet2 = hashSet;
					num = 2;
					continue;
				}
				break;
			}
			int num2 = 501541668;
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_00db;
		}

		public static void PauseFSM(this FSMComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0065;
			IL_0065:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((FSMComponent)(self)).Fsm != null)
					{
						goto IL_001c;
					}
					return;
				case 1:
					((Graph)(((FSMComponent)(self)).Fsm)).Pause();
					return;
				}
				break;
				IL_001c:
				num = 1;
			}
			TraceRt.E0((177145546));
			goto IL_0065;
		}

		public static void ResumeFSM(this FSMComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((FSMComponent)(self)).Fsm != null)
					{
						goto IL_001c;
					}
					return;
				case 2:
					((Graph)(((FSMComponent)(self)).Fsm)).Resume();
					return;
				}
				break;
				IL_001c:
				num = 2;
			}
			TraceRt.E0((0x266DD91A ^ 802414123));
			goto IL_0024;
		}

		public static void StopFSM(this FSMComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00e7;
			IL_00e7:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((FSM)(((FSMComponent)(self)).Fsm)).onStateEnter -= (Action<IState>)(new Action<IState>(self.OnStateEnter));
					((FSM)(((FSMComponent)(self)).Fsm)).onStateExit -= (Action<IState>)(new Action<IState>(self.OnStateExit));
					((Graph)(((FSMComponent)(self)).Fsm)).Stop((((byte)(0))) != 0);
					((FSMComponent)(self)).Fsm = (UniFSM)(null);
					goto IL_0023;
				case 2:
					if (((FSMComponent)(self)).Fsm != null)
					{
						num = 0;
						continue;
					}
					goto IL_0023;
				case 1:
					{
						((SkillComponent)(((Entity)(((Entity)(self)).Parent)).GetComponent<SkillComponent>())).StopAll();
						return;
					}
					IL_0023:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((375374490));
			goto IL_00e7;
		}

		internal static void ReleaseOpeningPreview(this FSMComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FSMComponent)(self)).StopFSM();
				((SkillComponent)(((Entity)(((Entity)(self)).Parent)).GetComponent<SkillComponent>())).ResetOpeningSkills();
				return;
			}
			TraceRt.E0((456970371));
			goto IL_0018;
		}

		public static void RestartFSM(this FSMComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			HashSet<int> hashSet = default;
			while (true)
			{
				HashSet<int> hashSet2;
				switch (num)
				{
				case 0:
					hashSet2 = hashSet;
					TraceRt.WS((464584942));
					goto IL_0080;
				case 1:
					hashSet2 = ((FSMComponent)(self)).FsmStateEvents;
					if (TraceRt.On)
					{
						hashSet = hashSet2;
						num = 0;
						continue;
					}
					goto IL_0080;
				case 3:
					{
						((HashSet<int>)(hashSet)).Clear();
						((FSMComponent)(self)).StartFSMSync((self.curID));
						return;
					}
					IL_0080:
					hashSet = hashSet2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((352953387));
			goto IL_0020;
		}

		public static void StartFSMSync(this FSMComponent self, int id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_01ce;
			IL_01ce:
			num = 4;
			goto IL_000b;
			IL_000b:
			FSMComponent fSMComponent2 = default;
			int num3 = default;
			while (true)
			{
				FSMComponent fSMComponent;
				int num2;
				switch (num)
				{
				case 5:
					if (((FSMComponent)(self)).Fsm != null)
					{
						num = 6;
						continue;
					}
					goto IL_0175;
				case 9:
					((Graph)(((FSMComponent)(self)).Fsm)).StartGraph((IUniAgent)(((Entity)(self)).Parent as IUniAgent), (IBlackboard)(((Graph)(((FSMComponent)(self)).Fsm)).localBlackboard), (Graph.UpdateMode)(3), (Action<bool>)(null), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00c6;
				case 2:
					((FSMComponent)(self)).StopFSM();
					goto IL_01b8;
				case 6:
					((FSM)(((FSMComponent)(self)).Fsm)).onStateEnter -= (Action<IState>)(new Action<IState>(self.OnStateEnter));
					((FSM)(((FSMComponent)(self)).Fsm)).onStateExit -= (Action<IState>)(new Action<IState>(self.OnStateExit));
					((Graph)(((FSMComponent)(self)).Fsm)).Restart();
					goto IL_00c6;
				case 10:
					fSMComponent = fSMComponent2;
					num2 = TraceRt.WI((num3), (194808798));
					goto IL_0234;
				case 8:
					fSMComponent2.curID = num3;
					((FSMComponent)(self)).Fsm = (UniFSM)(FSMComponentSystem.LoadFSMInfoSync((FSMComponent)(self), (id)));
					if (((FSMComponent)(self)).Fsm != null)
					{
						num = 9;
						continue;
					}
					return;
				case 1:
					fSMComponent = self;
					num2 = id;
					if (TraceRt.On)
					{
						num3 = num2;
						fSMComponent2 = fSMComponent;
						num = 10;
						continue;
					}
					goto IL_0234;
				case 4:
					((FSMComponent)(self)).DeadCnt = (0);
					if (self.curID == id)
					{
						num = 5;
						continue;
					}
					goto IL_0175;
				case 7:
					if (((FSMComponent)(self)).Fsm != null)
					{
						num = 2;
						continue;
					}
					goto IL_01b8;
				case 3:
					{
						((Graph)(((FSMComponent)(self)).Fsm)).UpdateGraph(((0)));
						((FSM)(((FSMComponent)(self)).Fsm)).onStateEnter += (Action<IState>)(new Action<IState>(self.OnStateEnter));
						((FSM)(((FSMComponent)(self)).Fsm)).onStateExit += (Action<IState>)(new Action<IState>(self.OnStateExit));
						return;
					}
					IL_00c6:
					num = 3;
					continue;
					IL_0175:
					num = 7;
					continue;
					IL_0234:
					num3 = num2;
					fSMComponent2 = fSMComponent;
					num = 8;
					continue;
					IL_01b8:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((507467056), (id));
			goto IL_01ce;
		}

		[AsyncStateMachine(typeof(<WaitState>d__11))]
		public unsafe static ETTask WaitState(this FSMComponent self, string stateName, ETTask cancelTask = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				<WaitState>d__11 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.self = self;
				obj.stateName = stateName;
				obj.cancelTask = cancelTask;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FSMComponentSystem.<WaitState>d__11*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((53301479));
			goto IL_0029;
		}

		[AsyncStateMachine(typeof(<WaitStateEnd>d__12))]
		public unsafe static ETTask WaitStateEnd(this FSMComponent self, string stateName, ETTask cancelTask = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				<WaitStateEnd>d__12 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.self = self;
				obj.stateName = stateName;
				obj.cancelTask = cancelTask;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FSMComponentSystem.<WaitStateEnd>d__12*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((409729082));
			goto IL_0020;
		}

		public static FSMComponent AddVariable<T>(this FSMComponent self, string key, T value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((521742562));
			}
			UniFSM uniFSM = ((FSMComponent)(self)).Fsm;
			if (uniFSM == null)
			{
				return self;
			}
			Variable variable = ((IBlackboard)(((Graph)(uniFSM)).localBlackboard)).GetVariable((string)(key), (Type)(null));
			if (variable != null)
			{
				if (((Variable)(variable)).varType == typeof(T))
				{
					((Variable<T>)variable).value = value;
					return self;
				}
				((Variable)(variable)).value = (value);
				return self;
			}
			((Graph)(uniFSM)).localBlackboard.AddVariable(key, value);
			return self;
		}

		public static FSMComponent AddVariable(this FSMComponent self, string key, Type t, object value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 2;
			goto IL_0008;
			IL_0008:
			Variable variable = default;
			UniFSM uniFSM = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					variable = ((IBlackboard)(((Graph)(uniFSM)).localBlackboard)).GetVariable((string)(key), (Type)(null));
					num = ((variable != null) ? 1 : 0);
					continue;
				case 1:
					_ = ((Variable)(variable)).varType == t;
					((Variable)(variable)).value = (value);
					return self;
				case 2:
					uniFSM = ((FSMComponent)(self)).Fsm;
					if (uniFSM == null)
					{
						return self;
					}
					num = 3;
					continue;
				case 0:
					((IBlackboard)(((Graph)(uniFSM)).localBlackboard)).AddVariable((string)(key), (value));
					return self;
				}
				break;
			}
			TraceRt.E0((439537071));
			goto IL_0037;
		}

		public static T GetVariable<T>(this FSMComponent self, string key)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((427540477));
			}
			UniFSM uniFSM = ((FSMComponent)(self)).Fsm;
			if (uniFSM == null)
			{
				return default;
			}
			Variable<T> variable = ((Graph)(uniFSM)).localBlackboard.GetVariable<T>(key);
			if (variable != null)
			{
				return variable.value;
			}
			return default;
		}

		public static bool HasManualCondition(this FSMComponent self)
		{
			return ((HashSet<int>)(((FSMComponent)(self)).FsmStateEvents)).Count > 0;
		}

		private static UniFSM LoadFSMInfoSync(this FSMComponent self, int stateId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_00af;
			IL_00af:
			num = 2;
			goto IL_000c;
			IL_000c:
			Variable<Unit> variable = default;
			int num2 = default;
			Stack<UniFSM> value = default;
			Stack<UniFSM> stack2 = default;
			UniFSM uniFSM = default;
			Variable<Unit> variable2 = default;
			string text = default;
			while (true)
			{
				Variable<Unit> variable3;
				int num3;
				Stack<UniFSM> stack;
				switch (num)
				{
				case 6:
					variable3 = variable;
					num3 = TraceRt.WI((num2), (323821844));
					goto IL_0236;
				case 3:
					stack = value;
					if (TraceRt.On)
					{
						stack2 = stack;
						num = 7;
						continue;
					}
					goto IL_0218;
				case 0:
					uniFSM = stack2.Pop();
					goto IL_0196;
				case 8:
					variable2 = ((IBlackboard)(((Graph)(uniFSM)).localBlackboard)).GetVariable<Unit>((string)("self"));
					if (variable2 == null)
					{
						num = 10;
						continue;
					}
					goto IL_01fe;
				case 2:
				{
					UnitComponent unitComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<UnitComponent>();
					text = PathUtil.GetFSMPath((stateId));
					uniFSM = null;
					if (((UnitComponent)(unitComponent)).FSMCache.TryGetValue(stateId, out value))
					{
						num = 4;
						continue;
					}
					goto IL_0196;
				}
				case 4:
					if (value.Count > 0)
					{
						num = 3;
						continue;
					}
					goto IL_0196;
				case 7:
					stack = stack2;
					TraceRt.WS((109340599));
					goto IL_0218;
				case 1:
					uniFSM = SerializeHelper.Deserialize<UniFSM>((string)(text), (((byte)(1))) != 0);
					goto IL_01f2;
				case 5:
					((Variable<Unit>)(variable2)).value = (Unit)(((Entity)(self)).GetParent<Unit>());
					variable3 = variable2;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						variable = variable3;
						num = 6;
						continue;
					}
					goto IL_0236;
				case 10:
					variable2 = ((IBlackboard)(((Graph)(uniFSM)).localBlackboard)).AddVariable<Unit>((string)("self"));
					goto IL_01fe;
				case 11:
					{
						variable.isReadonly = (byte)num2 != 0;
						return uniFSM;
					}
					IL_01f2:
					num = 8;
					continue;
					IL_0236:
					num2 = num3;
					variable = variable3;
					num = 11;
					continue;
					IL_0218:
					stack2 = stack;
					num = 0;
					continue;
					IL_01fe:
					num = 5;
					continue;
					IL_0196:
					if (uniFSM == null)
					{
						num = 1;
						continue;
					}
					goto IL_01f2;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((-569719959), (-805892545))), (stateId));
			goto IL_00af;
		}

		public static void ClearAnimation(this FSMComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FSMComponent)(((FSMComponent)(((FSMComponent)(((FSMComponent)(self)).AddVariable((string)("Animation"), (string)(string.Empty)))).AddVariable((string)("AnimationLoop"), (string)(string.Empty)))).AddVariable((string)("SpecialAnimationDuration"), (943836882)))).AddVariable((string)("SpecialAnimationCutsceneId"), (ExprUtility.Multiply((-1691519837), (0))));
				return;
			}
			TraceRt.E0((453866457));
			goto IL_0029;
		}

		[AsyncStateMachine(typeof(<ChangeToSpecialAnimationState>d__19))]
		[Obsolete]
		public unsafe static ETTask ChangeToSpecialAnimationState(this FSMComponent self, string animation, string animationLoop = "", int cutsceneId = 0)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				<ChangeToSpecialAnimationState>d__19 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.self = self;
				obj.animation = animation;
				obj.animationLoop = animationLoop;
				obj.cutsceneId = cutsceneId;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FSMComponentSystem.<ChangeToSpecialAnimationState>d__19*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E1((67886098), (cutsceneId));
			goto IL_003b;
		}

		public static string CurrentStateName(this FSMComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((FSMComponent)(self)).Fsm != null)
					{
						goto IL_005c;
					}
					return string.Empty;
				case 1:
					return ((FSM)(((FSMComponent)(self)).Fsm)).currentStateName;
				}
				break;
				IL_005c:
				num = 1;
			}
			TraceRt.E0((474591642));
			goto IL_001c;
		}

		public static cfg.action.EActionType CurrentRootStateTag(this FSMComponent self)
		{
						goto __obf_state_36_default;
			__obf_state_36_2:
				if (((FSM)(((FSMComponent)(self)).Fsm)).currentState == null)
				{
					goto IL_0037;
				}
				goto __obf_state_36_0;
			__obf_state_36_default:
				if (((FSMComponent)(self)).Fsm != null)
				{
					goto __obf_state_36_2;
				}
				goto IL_0037;
			__obf_state_36_1:
				return (cfg.action.EActionType)(0);
			__obf_state_36_0:
				{
					return (cfg.action.EActionType)((FSM)(((FSMComponent)(self)).Fsm)).currentState.tag;
				}
			IL_0037:
				goto __obf_state_36_1;


		}

		private static FSMState GetLeafState(FSM fsm)
		{
			if (fsm != null)
			{
				int num = 3;
				NestedFSMState nestedFSMState = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((FSM)(fsm)).currentState;
					case 2:
						nestedFSMState = ((FSM)(fsm)).currentState as NestedFSMState;
						num = ((nestedFSMState == null) ? 1 : 0);
						continue;
					case 0:
						return FSMComponentSystem.GetLeafState((FSM)(((FSMStateNested<UniFSM>)(nestedFSMState)).subGraph));
					}
					if (((FSM)(fsm)).currentState != null)
					{
						num = 2;
						continue;
					}
					break;
				}
			}
			return null;
		}

		public static FSMState CurrentLeafState(this FSMComponent self)
		{
			return FSMComponentSystem.GetLeafState((FSM)(((FSMComponent)(self)).Fsm));
		}

		public static cfg.action.EActionType CurrentLeafStateTag(this FSMComponent self)
		{
			int num = 1;
			FSMState fSMState = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (cfg.action.EActionType)fSMState.tag;
				case 0:
					return (cfg.action.EActionType)(0);
				}
				fSMState = ((FSMComponent)(self)).CurrentLeafState();
				num = ((fSMState != null) ? 2 : 0);
			}
		}

		public static cfg.action.EActionType PreviousLeafStateTag(this FSMComponent self)
		{
			return GetLeafPreviousStateTag((FSM)(((FSMComponent)(self)).Fsm));
		}

		[AsyncStateMachine(typeof(<WaitStateUpdate>d__26))]
		private unsafe static ETTask<bool> WaitStateUpdate(this UniFSM self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				<WaitStateUpdate>d__26 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.self = self;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(FSMComponentSystem.<WaitStateUpdate>d__26*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((3051056));
			goto IL_0037;
		}

		public static EBreakDefenseStatus GetBreakDefenseStatus(this FSMComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00c6;
			IL_00c6:
			num = 4;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					return (EBreakDefenseStatus)ExprUtility.Xor((-2097817526), (-2097817525));
				case 0:
					num = ((((NumericComponent)(((Entity)(((Entity)(self)).Parent)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(2))) <= ((0)) ? 2 : 1);
					continue;
				case 4:
					if (((FSMComponent)(self)).CurrentRootStateTag() != (cfg.action.EActionType)ExprUtility.Add((-603827156), (603827175)))
					{
						num = 0;
						continue;
					}
					return (EBreakDefenseStatus)2;
				case 1:
					return (EBreakDefenseStatus)(0);
				}
				break;
			}
			TraceRt.E0((350864505));
			goto IL_00c6;
		}

		public static void ReInit(this FSMComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FSMComponent)(self)).DoBreakDefense = (((byte)(0))) != 0;
				return;
			}
			TraceRt.E0((444334303));
			goto IL_0037;
		}

		public static void EnterState(this FSMComponent self, cfg.action.EActionType stateTag)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				Log.Info((string)(ZString.Format((string)("FSM: EnterState: {0}"), (cfg.action.EActionType)((int)stateTag))));
				((FSM)(((FSMNode)(((FSMComponent)(self)).CurrentLeafState())).FSM)).TriggerState(((int)stateTag), (FSM.TransitionCallMode)(ExprUtility.Multiply((-1691519837), (0))));
				return;
			}
			TraceRt.E0((ExprUtility.Xor((-1743864705), (-2075643869))));
			goto IL_0041;
		}

		public static void ChangeToNormalFSM(this FSMComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0123;
			IL_0123:
			num = 3;
			goto IL_000b;
			IL_000b:
			EEntityType eEntityType = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (eEntityType == (EEntityType)3)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					num = ((eEntityType == (EEntityType)2) ? 5 : 1);
					continue;
				case 4:
				{
					CPuppet cPuppet = ((Unit)(unit)).GetConfig<CPuppet>();
					((FSMComponent)(self)).StartFSMSync((((CUnit)(cPuppet)).Fsm));
					return;
				}
				case 5:
					((FSMComponent)(self)).StartFSMSync((((TbSkillConst)(((Tables)(CfgManager.tables)).TbSkillConst)).BattleItemFsm));
					return;
				case 0:
					((FSMComponent)(self)).StartFSMSync((((TbSkillConst)(((Tables)(CfgManager.tables)).TbSkillConst)).PlayerFsm));
					return;
				case 3:
					unit = ((Entity)(self)).GetParent<Unit>();
					eEntityType = ((Unit)(unit)).Type;
					num = ((eEntityType == (EEntityType)(1)) ? 0 : 2);
					continue;
				}
				break;
			}
			TraceRt.E0((267617084));
			goto IL_0123;
		}

		public static bool CheckAnyState(this FSMComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0064;
			IL_0064:
			num = 3;
			goto IL_0008;
			IL_0008:
			AnyState anyState = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((((FSMComponent)(self)).Fsm == null) ? 1 : 2);
					continue;
				case 2:
				{
					FSMState fSMState = ((FSMComponent)(self)).CurrentLeafState();
					List<Node>.Enumerator enumerator = ((Graph)(((FSMComponent)(self)).Fsm)).allNodes.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00c9:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									((AnyState)(anyState)).Update();
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_00ab;
								default:
									anyState = enumerator.Current as AnyState;
									if (anyState != null)
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_00c9;
								continue;
								end_IL_00ab:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					return 0 switch
					{
						_ => ((fSMState == ((FSMComponent)(self)).CurrentLeafState()) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)), 
					};
				}
				}
				break;
			}
			TraceRt.E0((501256523));
			goto IL_0064;
		}
	}
}
