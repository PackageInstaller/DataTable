namespace VGame.FunctionView
{
	public static class ShowcaseFormationHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AlignOpponentFormationAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene clientScene;

			private Scene <currentScene>5__2;

			private int <requestId>5__3;

			private bool <waitingReply>5__4;

			private float <startedAt>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 17);
					ETTask eTTask = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					ref <AlignOpponentFormationAsync>d__2 reference2 = default;
					Scene scene2 = default;
					ref <AlignOpponentFormationAsync>d__2 reference = default;
					object obj = default;
					while (true)
					{
						ref <AlignOpponentFormationAsync>d__2 reference3;
						object obj2;
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_0276;
						case 9:
							<requestId>5__3 = (alignRequestSeq += ExprUtility.Xor((-2097817526), (-2097817525)));
							<waitingReply>5__4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							<startedAt>5__5 = Time.realtimeSinceStartup;
							goto IL_01c1;
						case 11:
						{
							Scene scene3 = <currentScene>5__2;
							int num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
							int num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).OpponentTeamId;
							int num5 = <requestId>5__3;
							TraceRt.ViewEnter((433377800));
							BattleAPI.AlignShowcase((Scene)(scene3), (num3), (num4), (num5));
							TraceRt.ViewExit();
							<waitingReply>5__4 = (byte)(1) != 0;
							if (alignReply.RequestId == <requestId>5__3)
							{
								num2 = 10;
								continue;
							}
							goto IL_01b5;
						}
						case 16:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							if (alignReply.RequestId == <requestId>5__3)
							{
								num2 = 18;
								continue;
							}
							goto IL_0389;
						case 8:
							Log.Warning((string)("[Showcase] 展示排阵输入未完成，跳过敌方槽位对齐"));
							goto end_IL_0030;
						case 18:
							if (alignReply.Done)
							{
								goto end_IL_0030;
							}
							num2 = 12;
							continue;
						case 10:
							if (alignReply.Done)
							{
								goto end_IL_0030;
							}
							goto IL_01b5;
						case 19:
							reference3 = ref reference2;
							obj2 = ((Scene)(scene2)).CurrentScene();
							break;
						case 4:
							if (((Scene)(clientScene)).CurrentScene() != <currentScene>5__2)
							{
								goto end_IL_0030;
							}
							num2 = 14;
							continue;
						case 5:
							if (!<waitingReply>5__4)
							{
								num2 = 7;
								continue;
							}
							goto IL_01b5;
						case 7:
						{
							Scene scene4 = <currentScene>5__2;
							TraceRt.ViewEnter((289149281));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene4));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (battleWorldSnapshot != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_01b5;
						}
						case 15:
							reference3 = ref reference2;
							obj2 = null;
							break;
						case 1:
							num2 = ((Time.realtimeSinceStartup - <startedAt>5__5 >= -2146324607) ? 8 : 5);
							continue;
						case 6:
							if (!((Entity)(<currentScene>5__2)).IsDisposed)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0030;
						default:
						{
							Scene scene = clientScene;
							if (scene == null)
							{
								scene2 = scene;
								reference2 = ref this;
								num2 = 15;
							}
							else
							{
								scene2 = scene;
								reference2 = ref this;
								num2 = 19;
							}
							continue;
						}
						case 2:
							reference.<currentScene>5__2 = (Scene)obj;
							if (<currentScene>5__2 == null)
							{
								goto end_IL_0030;
							}
							num2 = 9;
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0276;
						case 12:
							alignReply = default;
							<waitingReply>5__4 = (byte)(0) != 0;
							goto IL_0389;
						case 13:
							{
								((ETTask)(eTTask)).GetResult();
								goto IL_01c1;
							}
							IL_0389:
							num2 = 1;
							continue;
							IL_0276:
							num2 = 13;
							continue;
							IL_01b5:
							num2 = 0;
							continue;
							IL_01c1:
							num2 = 6;
							continue;
						}
						obj = obj2;
						reference = ref reference3;
						num2 = 2;
						continue;
						end_IL_0030:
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
					<currentScene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<currentScene>5__2 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ApplyPositionsAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ShowcaseUnitPosition[] positions;

			public Scene currentScene;

			public int moveFrames;

			private int <requestId>5__2;

			private float <startedAt>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 4 : 15);
					ETTask eTTask = default;
					int num4 = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					bool flag = default;
					int num5 = default;
					int num3 = default;
					while (true)
					{
						int num6;
						switch (num2)
						{
						case 6:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								break;
							}
							goto IL_03de;
						case 17:
							num2 = ((!((Entity)(currentScene)).IsDisposed) ? 2 : 11);
							break;
						case 8:
							if (num4 >= positions.Length)
							{
								goto IL_016e;
							}
							num2 = 12;
							break;
						case 2:
							if (alignReply.RequestId == <requestId>5__2)
							{
								num2 = 3;
								break;
							}
							goto IL_019e;
						default:
							if (positions == null)
							{
								goto end_IL_0030;
							}
							num2 = 10;
							break;
						case 13:
						{
							<requestId>5__2 = (alignRequestSeq += 1);
							Scene scene2 = currentScene;
							ShowcaseUnitPosition[] array = positions;
							int num7 = <requestId>5__2;
							int num8 = moveFrames;
							TraceRt.ViewEnter((282485746));
							BattleAPI.SetShowcasePositions((Scene)(scene2), (array), (num7), (num8));
							TraceRt.ViewExit();
							<startedAt>5__3 = Time.realtimeSinceStartup;
							goto IL_0132;
						}
						case 7:
							num2 = ((Time.realtimeSinceStartup - <startedAt>5__3 > -2146324607) ? 1 : 6);
							break;
						case 14:
							num6 = 0;
							goto IL_042c;
						case 10:
							if (positions.Length == 0)
							{
								goto end_IL_0030;
							}
							num2 = 13;
							break;
						case 1:
							throw new TimeoutException("Showcase position request timed out");
						case 3:
							num2 = ((!alignReply.Done) ? 19 : 18);
							break;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_0132;
						case 16:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 18:
						{
							Scene scene = currentScene;
							TraceRt.ViewEnter((500626481));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							flag = battleWorldSnapshot != null;
							num4 = 0;
							goto IL_024a;
						}
						case 0:
						{
							TSVector tSVector = (result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num5)).Position) - (positions[num4].Position);
							num6 = ((((TSVector*)((nint)(&tSVector)))->sqrMagnitude) <= (FP.EN4) ? 1 : 0);
							goto IL_042c;
						}
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03de;
						case 19:
							throw new InvalidOperationException("Showcase position request was rejected");
						case 12:
							num2 = ((!((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((positions[num4].LogicId), out *(int*)((UIntPtr)(&num5)))) ? 14 : 0);
							break;
						case 9:
							flag = (byte)num3 != 0;
							num4 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_024a;
						case 11:
							{
								throw new OperationCanceledException("Showcase scene was disposed");
							}
							IL_024a:
							if (flag)
							{
								num2 = 8;
								break;
							}
							goto IL_016e;
							IL_016e:
							if (flag)
							{
								goto end_IL_0030;
							}
							goto IL_019e;
							IL_042c:
							num3 = num6;
							num2 = 9;
							break;
							IL_019e:
							num2 = 7;
							break;
							IL_03de:
							num2 = 5;
							break;
							IL_0132:
							num2 = 17;
							break;
						}
						continue;
						end_IL_0030:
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

		private static int alignRequestSeq;

		private static (int RequestId, bool Done) alignReply;

		[AsyncStateMachine(typeof(<AlignOpponentFormationAsync>d__2))]
		public unsafe static ETTask AlignOpponentFormationAsync(Scene clientScene)
		{
			<AlignOpponentFormationAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowcaseFormationHelper.<AlignOpponentFormationAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		internal static void NoteAlignReply(int requestId, bool done)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (requestId < alignReply.RequestId)
					{
						return;
					}
					break;
				case 1:
					alignReply = (RequestId: requestId, Done: done);
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<ApplyPositionsAsync>d__4))]
		public unsafe static ETTask ApplyPositionsAsync(Scene currentScene, ShowcaseUnitPosition[] positions, int moveFrames = 0)
		{
			<ApplyPositionsAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.currentScene = currentScene;
			obj.positions = positions;
			obj.moveFrames = moveFrames;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowcaseFormationHelper.<ApplyPositionsAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void ApplyShowcaseFormation(Scene clientScene)
		{
			int num;
			if (clientScene != null)
			{
				num = 0;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0049;
			IL_0008:
			Scene scene2 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					scene2 = (Scene)obj2;
					if (scene2 != null)
					{
						goto IL_0024;
					}
					return;
				case 2:
				{
					Scene scene = scene2;
					TraceRt.ViewEnter((154470041));
					BattleAPI.ApplyShowcaseFormation((Scene)(scene));
					TraceRt.ViewExit();
					return;
				}
				}
				break;
				IL_0024:
				num = 2;
			}
			obj = ((Scene)(clientScene)).CurrentScene();
			goto IL_0049;
			IL_0049:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}
	}
}
