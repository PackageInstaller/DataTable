namespace VGame.FunctionView
{
	internal sealed class ShowcasePositionTransition
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MoveToBattleAsync>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public ShowcasePositionTransition <>4__this;

			private float <waitStarted>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ShowcasePositionTransition showcasePositionTransition = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 17 : 3);
					ETTask eTTask = default;
					int num3 = default;
					UnitView unitView2 = default;
					GameObjectComponent gameObjectComponent = default;
					GameObject gameObject = default;
					object obj2 = default;
					bool flag = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 13:
							throw new TimeoutException("Showcase position interpolation timed out");
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 18:
							num2 = ((Time.realtimeSinceStartup - <waitStarted>5__2 > -2146324607) ? 13 : 11);
							break;
						case 19:
							obj = null;
							goto IL_04b3;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_01d6;
						case 2:
							num3 += 1;
							goto IL_0332;
						case 22:
						{
							UnitView unitView = UnitViewRegistry.ViewOf((showcasePositionTransition.battle[num3].LogicId));
							if (unitView == null)
							{
								unitView2 = unitView;
								num2 = 19;
							}
							else
							{
								unitView2 = unitView;
								num2 = 21;
							}
							break;
						}
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0139;
						case 16:
							num2 = (((Entity)(scene)).IsDisposed ? 4 : 9);
							break;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 21:
						{
							GameObjectComponent gameObjectComponent2 = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
							if (gameObjectComponent2 == null)
							{
								gameObjectComponent = gameObjectComponent2;
								num2 = 7;
							}
							else
							{
								gameObjectComponent = gameObjectComponent2;
								num2 = 15;
							}
							break;
						}
						case 7:
							obj = null;
							goto IL_04b3;
						case 20:
							gameObject = (GameObject)obj2;
							if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
							{
								num2 = 12;
								break;
							}
							goto IL_00a3;
						case 14:
							if (num3 >= showcasePositionTransition.battle.Length)
							{
								goto IL_046f;
							}
							num2 = 22;
							break;
						case 15:
							obj = ((GameObjectComponent)(gameObjectComponent)).GameObject;
							goto IL_04b3;
						case 11:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_0139;
						case 10:
							flag = (byte)(0) != 0;
							goto IL_046f;
						case 0:
							((ETTask)(eTTask)).GetResult();
							<waitStarted>5__2 = Time.realtimeSinceStartup;
							goto IL_01d6;
						case 23:
						{
							int num4 = Mathf.RoundToInt((-1059642007));
							eTTask = ((ETTask)(ShowcaseFormationHelper.ApplyPositionsAsync((Scene)(scene), (showcasePositionTransition.battle), (num4)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_01fc;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01fc;
						default:
							num2 = ((num != (1)) ? 23 : 6);
							break;
						case 9:
							flag = (byte)(1) != 0;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0332;
						case 12:
						{
							Vector3 vector = (((Transform)(((GameObject)(gameObject)).transform)).position) - ((showcasePositionTransition.battle[num3].Position).ToVector3());
							if (!(((Vector3*)((nint)(&vector)))->sqrMagnitude > 240918158))
							{
								num2 = 2;
								break;
							}
							goto IL_00a3;
						}
						case 4:
							{
								throw new OperationCanceledException("Showcase scene was disposed");
							}
							IL_0139:
							num2 = 1;
							break;
							IL_01fc:
							num2 = 0;
							break;
							IL_046f:
							if (!flag)
							{
								num2 = 18;
								break;
							}
							goto end_IL_0037;
							IL_0332:
							num2 = 14;
							break;
							IL_00a3:
							num2 = 10;
							break;
							IL_01d6:
							num2 = 16;
							break;
							IL_04b3:
							obj2 = obj;
							num2 = 20;
							break;
						}
						continue;
						end_IL_0037:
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

		public const float DisplayTeamDistance = 2f;

		public const float DurationSeconds = 0.8f;

		private readonly ShowcaseUnitPosition[] display;

		private readonly ShowcaseUnitPosition[] battle;

		private readonly int enemyAnchorIndex;

		public TSVector BattleStagePosition { get; }

		private ShowcasePositionTransition(ShowcaseUnitPosition[] display, ShowcaseUnitPosition[] battle, TSVector battleStagePosition, int enemyAnchorIndex)
		{
			this.display = display;
			this.battle = battle;
			this.enemyAnchorIndex = enemyAnchorIndex;
			BattleStagePosition = battleStagePosition;
		}

		public unsafe static ShowcasePositionTransition Capture(Scene scene)
		{
			int num = 7;
			int[] array2 = default;
			int num8 = default;
			BattleWorldTeam battleWorldTeam = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			TSVector tSVector2 = default;
			int num2 = default;
			TSVector tSVector7 = default;
			TSVector tSVector6 = default;
			TSVector position = default;
			int num3 = default;
			TSVector position3 = default;
			int num9 = default;
			TSVector tSVector5 = default;
			int num5 = default;
			int num6 = default;
			int num4 = default;
			List<ShowcaseUnitPosition> list2 = default;
			List<ShowcaseUnitPosition> list = default;
			TSVector tSVector = default;
			int num7 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					int num10 = array2[num8];
					battleWorldTeam = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num10));
					tSVector2 = ((num10 != num2) ? tSVector7 : tSVector6);
					num = 15;
					break;
				}
				case 12:
					position = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num3)).Position;
					position3 = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num9)).Position;
					tSVector5 = (position3) - (position);
					tSVector5.y = (FP)(0);
					num = ((((TSVector*)((nint)(&tSVector5)))->sqrMagnitude) <= (FP.EN4) ? 9 : 13);
					break;
				case 8:
					throw new InvalidOperationException("Showcase team member is not ready");
				case 22:
					throw new InvalidOperationException("Showcase team anchors are not ready");
				case 6:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2)).MemberCount != 0)
					{
						num = 4;
						break;
					}
					goto IL_0359;
				case 23:
					throw new InvalidOperationException("Showcase teams are not ready");
				case 10:
					num = ((num8 >= array2.Length) ? 14 : 5);
					break;
				case 19:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (num6));
					num = (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((num5), out *(int*)((UIntPtr)(&num4))) ? 0 : 8);
					break;
				case 0:
				{
					TSVector position2 = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num4)).Position;
					list2.Add(new ShowcaseUnitPosition
					{
						LogicId = num5,
						Position = position2
					});
					list.Add(new ShowcaseUnitPosition
					{
						LogicId = num5,
						Position = (position2) + (tSVector)
					});
					num6 += 1;
					goto IL_007a;
				}
				case 21:
					num8 = ExprUtility.Add((num8), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_02e9;
				default:
				{
					TraceRt.ViewEnter((ExprUtility.Xor((790167596), (1061303359))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot != null) ? 11 : 16);
					break;
				}
				case 1:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
					num7 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).OpponentTeamId));
					if (num2 >= 0)
					{
						num = 18;
						break;
					}
					goto IL_0359;
				case 17:
					num = ((num6 >= battleWorldTeam.MemberCount) ? 21 : 19);
					break;
				case 9:
					throw new InvalidOperationException("Showcase team anchors overlap");
				case 2:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num7)))), (0))), out *(int*)((UIntPtr)(&num9))))
					{
						num = 12;
						break;
					}
					goto IL_0137;
				case 18:
					if (num7 >= 0)
					{
						num = 6;
						break;
					}
					goto IL_0359;
				case 13:
				{
					TSVector tSVector3 = ((position) + (position3)) / ((FP)(2));
					TSVector tSVector4 = (((TSVector*)((nint)(&tSVector5)))->normalized) * ((FP.FromFloat((-1492999995))) / ((FP)(2)));
					tSVector6 = ((tSVector3) - (tSVector4)) - (position);
					tSVector7 = ((tSVector3) + (tSVector4)) - (position3);
					tSVector6.y = (FP)(0);
					tSVector7.y = (FP)(0);
					list = new List<ShowcaseUnitPosition>();
					list2 = new List<ShowcaseUnitPosition>();
					int[] array = new int[2];
					array[0] = num2;
					array[1] = num7;
					array2 = array;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02e9;
				}
				case 15:
					tSVector = tSVector2;
					num6 = 0;
					goto IL_007a;
				case 3:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).RealStartBattle)
					{
						goto IL_053c;
					}
					num = 1;
					break;
				case 11:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).PreBattleType == (EPreBattleType)3)
					{
						num = 3;
						break;
					}
					goto IL_053c;
				case 4:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num7)).MemberCount != 0)
					{
						num = 20;
						break;
					}
					goto IL_0359;
				case 20:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2)))), (ExprUtility.Multiply((-1691519837), (0))))), out *(int*)((UIntPtr)(&num3))))
					{
						num = 2;
						break;
					}
					goto IL_0137;
				case 16:
					throw new InvalidOperationException("Showcase position snapshot is not ready");
				case 14:
					{
						return new ShowcasePositionTransition(list.ToArray(), list2.ToArray(), position, ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2)).MemberCount);
					}
					IL_007a:
					num = 17;
					break;
					IL_053c:
					return null;
					IL_0359:
					num = 23;
					break;
					IL_0137:
					num = 22;
					break;
					IL_02e9:
					num = 10;
					break;
				}
			}
		}

		public bool HasBattleMoveStarted()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((ShowcasePositionTransition)(this)).HasAnchorStarted((enemyAnchorIndex));
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!((ShowcasePositionTransition)(this)).HasAnchorStarted((0))) ? 2 : 1);
			}
		}

		private unsafe bool HasAnchorStarted(int index)
		{
			int num = 4;
			GameObjectComponent gameObjectComponent = default;
			GameObject gameObject = default;
			object obj2 = default;
			UnitView unitView2 = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = ((GameObjectComponent)(gameObjectComponent)).GameObject_View;
					goto IL_01d7;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					gameObject = (GameObject)obj2;
					num = ((!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null)) ? 6 : 9);
					break;
				case 8:
					obj = null;
					goto IL_01d7;
				case 7:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 5;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 1;
					}
					break;
				}
				case 9:
					return ((!(Vector3.Dot(((((Transform)(((GameObject)(gameObject)).transform)).position) - (vector)), (vector2)) >= 755033775 * ((Vector3*)((nint)(&vector2)))->magnitude)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 5:
					obj = null;
					goto IL_01d7;
				default:
					vector = (display[index].Position).ToVector3();
					vector2 = ((battle[index].Position).ToVector3()) - (vector);
					num = ((!(((Vector3*)((nint)(&vector2)))->sqrMagnitude <= 240918158)) ? 0 : 2);
					break;
				case 0:
				{
					UnitView unitView = UnitViewRegistry.ViewOf((battle[index].LogicId));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 8;
					}
					else
					{
						unitView2 = unitView;
						num = 7;
					}
					break;
				}
				case 6:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_01d7:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		public ETTask PlaceForDisplayAsync(Scene scene)
		{
			return ShowcaseFormationHelper.ApplyPositionsAsync((Scene)(scene), (display), (0));
		}

		public void PreserveDisplayPositions(Scene scene)
		{
			ShowcaseUnitPosition[] array = display;
			int num = ExprUtility.Multiply((-1691519837), (0));
			int num2 = ExprUtility.Multiply((-1691519837), (0));
			TraceRt.ViewEnter((46755427));
			BattleAPI.SetShowcasePositions((Scene)(scene), (array), (num), (num2));
			TraceRt.ViewExit();
		}

		[AsyncStateMachine(typeof(<MoveToBattleAsync>d__14))]
		public unsafe ETTask MoveToBattleAsync(Scene scene)
		{
			<MoveToBattleAsync>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowcasePositionTransition.<MoveToBattleAsync>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
