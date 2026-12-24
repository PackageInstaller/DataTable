namespace VGame.YIUI.BattleAgainst
{
	[PanelEvent]
	public sealed class BattleAgainstPanel : BattleAgainstPanelBase, IYIUIOpen<AT_ShowAgainstProgress>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <IEUpdateProgress>d__15 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public BattleAgainstPanel <>4__this;

			public int index;

			public float speed;

			public System.Action completedCallback;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <IEUpdateProgress>d__15(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 5;
				System.Action action2 = default;
				BattleAgainstPanel battleAgainstPanel = default;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					case 10:
						return (byte)(0) != 0;
					case 2:
						action2();
						goto case 1;
					case 8:
					{
						System.Action action = completedCallback;
						if (action == null)
						{
							action2 = action;
							num = 1;
						}
						else
						{
							action2 = action;
							num = 2;
						}
						break;
					}
					case 3:
						<>1__state = -1;
						goto IL_00ac;
					case 1:
						num = 4;
						break;
					case 6:
						num = ((!(((Image)(battleAgainstPanel.progressImages[index])).fillAmount < 1908845755)) ? 8 : 0);
						break;
					case 7:
						num = ((num3 != (1)) ? 10 : 3);
						break;
					default:
						num3 = <>1__state;
						battleAgainstPanel = <>4__this;
						num = ((num3 == 0) ? 9 : 7);
						break;
					case 9:
						<>1__state = -1;
						((BattleAgainstPanel)(battleAgainstPanel)).UpdateProgress((index), (1913848805));
						goto IL_00ac;
					case 0:
					{
						float num2 = speed * Time.deltaTime;
						((BattleAgainstPanel)(battleAgainstPanel)).UpdateProgress((index), (((Image)(battleAgainstPanel.progressImages[index])).fillAmount + num2));
						<>2__current = 338362722;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					}
					case 4:
						{
							battleAgainstPanel.showProgressCoroutineHandles[index] = default;
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_00ac:
						num = 6;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public AT_ShowAgainstProgress p1;

			public BattleAgainstPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstPanel battleAgainstPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 26 : 16);
					FP fP2 = default;
					int num23 = default;
					bool flag2 = default;
					int num18 = default;
					int num16 = default;
					ETTask eTTask = default;
					float num3 = default;
					float num4 = default;
					float num5 = default;
					float num6 = default;
					FP fP = default;
					BattleWorldSnapshot battleWorldSnapshot2 = default;
					int num19 = default;
					string text = default;
					string text2 = default;
					BattleWorldUnit battleWorldUnit = default;
					BattleWorldTeam battleWorldTeam2 = default;
					int num22 = default;
					int num21 = default;
					int num11 = default;
					int num8 = default;
					int num14 = default;
					int num9 = default;
					BattleWorldTeam battleWorldTeam5 = default;
					FP againstNum = default;
					FP againstNum2 = default;
					BattleWorldTeam battleWorldTeam4 = default;
					int num12 = default;
					int num10 = default;
					while (true)
					{
						int num13;
						BattleWorldTeam battleWorldTeam;
						int num7;
						int num17;
						switch (num2)
						{
						case 29:
							Log.Info((string)("BattleAgainstPanel OnOpenTween selfRank == null || otherRank == null"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 14:
							if ((fP2) == (FP.Zero))
							{
								num2 = 25;
								continue;
							}
							num23 = (flag2 ? num18 : num16);
							num2 = 5;
							continue;
						default:
							num18 = BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(p1)).agent));
							num2 = ((num18 != 0) ? 8 : 15);
							continue;
						case 26:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013f;
						case 9:
							flag = (byte)(0) != 0;
							break;
						case 4:
							num3 = num4;
							num5 = num6;
							goto IL_021c;
						case 22:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_013f;
						case 12:
							fP2 = fP;
							num2 = ((battleAgainstPanel.rankPropertyId != -1) ? 14 : 2);
							continue;
						case 0:
							if (!((BattleWorldSnapshot)(battleWorldSnapshot2)).TryGetUnitIndex((num18), out num19))
							{
								goto IL_0762;
							}
							num2 = 19;
							continue;
						case 6:
							num3 = num6;
							num5 = num4;
							goto IL_021c;
						case 27:
						{
							((TMP_Text)(((BattleAgainstPanelBase)(battleAgainstPanel)).u_ComSelfRankTxtTextMeshProUGUI)).text = (string)(text);
							((TMP_Text)(((BattleAgainstPanelBase)(battleAgainstPanel)).u_ComEnemyRankTxtTextMeshProUGUI)).text = (string)(text2);
							string text3 = BattleAgainstPanel.HighestAttackName(in *(BattleWorldUnit*)((UIntPtr)(&battleWorldUnit)));
							((TMP_Text)(((BattleAgainstPanelBase)(battleAgainstPanel)).u_ComEnemyTxtTextMeshProUGUI)).text = (string)(text3);
							((TMP_Text)(((BattleAgainstPanelBase)(battleAgainstPanel)).u_ComTxt_EnemyShadowTextMeshProUGUI)).text = (string)(text3);
							((TMP_Text)(((BattleAgainstPanelBase)(battleAgainstPanel)).u_ComSelfTxtTextMeshProUGUI)).text = (string)(text3);
							((TMP_Text)(((BattleAgainstPanelBase)(battleAgainstPanel)).u_ComTxt_SelfShadowTextMeshProUGUI)).text = (string)(text3);
							float num15 = ExprUtility.Divide((p1.durationTime), (474423589));
							num6 = ExprUtility.Divide((1908845755), (num15));
							num4 = UnityEngine.Random.Range((1671585825), (1674237483));
							num3 = 1913848805;
							num5 = 1913848805;
							num2 = ((!battleAgainstPanel.attackerIsWin) ? 4 : 6);
							continue;
						}
						case 17:
							num13 = battleWorldUnit.Group;
							goto IL_07ed;
						case 24:
							battleWorldTeam = battleWorldTeam2;
							num7 = 0;
							goto IL_0825;
						case 19:
							battleWorldUnit = ((BattleWorldSnapshot)(battleWorldSnapshot2)).UnitAt((num19));
							if (battleWorldUnit.TeamId != 0)
							{
								num13 = battleWorldUnit.TeamId;
								goto IL_07ed;
							}
							num2 = 17;
							continue;
						case 23:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 20:
							flag = (byte)(0) != 0;
							break;
						case 5:
							num22 = num23;
							num21 = ((!flag2) ? num18 : num16);
							num2 = 10;
							continue;
						case 25:
							Log.Info((string)("BattleAgainstPanel OnOpenTween winnerPropertyValue == FP.Zero"));
							flag = (byte)(0) != 0;
							break;
						case 13:
							if (num11 < ExprUtility.Multiply((-1691519837), (0)))
							{
								goto IL_0463;
							}
							num2 = 11;
							continue;
						case 10:
						{
							int num20 = num21;
							text = ((BattleAgainstPanel)(battleAgainstPanel)).GetRankName((BattleWorldSnapshot)(battleWorldSnapshot2), (num22));
							text2 = ((BattleAgainstPanel)(battleAgainstPanel)).GetRankName((BattleWorldSnapshot)(battleWorldSnapshot2), (num20));
							num2 = ((text == null || text2 == null) ? 29 : 27);
							continue;
						}
						case 18:
							num8 = num14;
							if (num8 == 0)
							{
								num17 = -1;
								goto IL_07fb;
							}
							num2 = 7;
							continue;
						case 30:
							((BattleAgainstPanel)(battleAgainstPanel)).StartShowProgress((0), (num5), (System.Action)(new System.Action(battleAgainstPanel.OnCompletedCallback)));
							((BattleAgainstPanel)(battleAgainstPanel)).StartShowProgress((ExprUtility.Xor((-2097817526), (-2097817525))), (num3), (System.Action)(new System.Action(battleAgainstPanel.OnCompletedCallback)));
							goto IL_05f0;
						case 7:
							num17 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).TeamIndexOf((num8));
							goto IL_07fb;
						case 11:
						{
							((BattleAgainstPanel)(battleAgainstPanel)).ResetState();
							BattleWorldTeam battleWorldTeam6 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).TeamAt((num9));
							battleWorldTeam5 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).TeamAt((num11));
							num16 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).MainMemberOf((battleWorldTeam5.TeamId));
							battleAgainstPanel.attackerIsWin = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							if (((BattleWorldSnapshot)(battleWorldSnapshot2)).MyTeamId != 0)
							{
								battleWorldTeam2 = battleWorldTeam6;
								num2 = 32;
							}
							else
							{
								battleWorldTeam2 = battleWorldTeam6;
								num2 = 24;
							}
							continue;
						}
						case 15:
							flag = (byte)(0) != 0;
							break;
						case 28:
							Log.Info((string)(ZString.Format((string)("BattleAgainstPanel attackerPropertyValue:{0}    defenderPropertyValue:{1}    winnerPropertyValue:{2}"), (againstNum), (againstNum2), (fP2))));
							Log.Info((string)(ZString.Format((string)("BattleAgainstPanel attackerSpeed:{0}    defenderSpeed:{1} "), (num3), (num5))));
							num2 = (flag2 ? 21 : 30);
							continue;
						case 21:
							((BattleAgainstPanel)(battleAgainstPanel)).StartShowProgress((0), (num3), (System.Action)(new System.Action(battleAgainstPanel.OnCompletedCallback)));
							((BattleAgainstPanel)(battleAgainstPanel)).StartShowProgress((1), (num5), (System.Action)(new System.Action(battleAgainstPanel.OnCompletedCallback)));
							goto IL_05f0;
						case 3:
						{
							BattleWorldTeam battleWorldTeam3 = battleWorldTeam4;
							flag2 = (byte)num12 != 0;
							battleAgainstPanel.selfIsWin = (byte)ExprUtility.And((battleAgainstPanel.attackerIsWin ? 1 : 0), (flag2 ? 1 : 0)) != 0;
							battleAgainstPanel.rankPropertyId = ((BattleWorldSnapshot)(battleWorldSnapshot2)).LastAgainstNid;
							againstNum = battleWorldTeam3.AgainstNum;
							againstNum2 = battleWorldTeam5.AgainstNum;
							fP = ((!battleAgainstPanel.attackerIsWin) ? againstNum2 : againstNum);
							num2 = 12;
							continue;
						}
						case 31:
							num9 = num10;
							num11 = BattleAgainstPanel.OtherTeamIndex((BattleWorldSnapshot)(battleWorldSnapshot2), (num9));
							if (num9 >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 13;
								continue;
							}
							goto IL_0463;
						case 32:
							battleWorldTeam = battleWorldTeam2;
							num7 = ((((BattleWorldSnapshot)(battleWorldSnapshot2)).MyTeamId == num8) ? 1 : 0);
							goto IL_0825;
						case 8:
						{
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((256856330));
							BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot2 = battleWorldSnapshot;
							if (battleWorldSnapshot2 != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0762;
						}
						case 2:
							Log.Info((string)("BattleAgainstPanel OnOpenTween rankPropertyId == -1"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_021c:
							num2 = 28;
							continue;
							IL_0825:
							num12 = num7;
							battleWorldTeam4 = battleWorldTeam;
							num2 = 3;
							continue;
							IL_07ed:
							num14 = num13;
							num2 = 18;
							continue;
							IL_05f0:
							num2 = 22;
							continue;
							IL_07fb:
							num10 = num17;
							num2 = 31;
							continue;
							IL_013f:
							num2 = 1;
							continue;
							IL_0762:
							num2 = 9;
							continue;
							IL_0463:
							num2 = 20;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleAgainstPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstPanel battleAgainstPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							eTTask = ((ETTask)(((Animator)(((BattleAgainstPanelBase)(battleAgainstPanel)).u_ComBattleAgainstPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[CompilerGenerated]
		private sealed class <WaitOver>d__21 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public BattleAgainstPanel <>4__this;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <WaitOver>d__21(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 4;
				BattleAgainstPanel battleAgainstPanel = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						int num2 = <>1__state;
						battleAgainstPanel = <>4__this;
						num = num2 switch
						{
							1 => 3, 
							0 => 2, 
							2 => 1, 
							_ => 0, 
						};
						break;
					}
					case 0:
						return (byte)(0) != 0;
					case 3:
						<>1__state = -1;
						((ETTask)(((Animator)(((BattleAgainstPanelBase)(battleAgainstPanel)).u_ComBattleAgainstPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).Coroutine();
						<>2__current = Timing.WaitForSeconds((1908845755));
						<>1__state = 2;
						return (byte)(1) != 0;
					case 2:
						<>1__state = -1;
						<>2__current = Timing.WaitForSeconds((1671585825));
						<>1__state = 1;
						return (byte)(1) != 0;
					case 1:
						<>1__state = -1;
						((BasePanel)(battleAgainstPanel)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private bool selfIsWin;

		private bool attackerIsWin;

		private int rankPropertyId = -1;

		public static int UI_Pnl_Left_Success_ShowAnimHash = Animator.StringToHash((string)("UI_Pnl_Left_Success_Show"));

		public static int UI_Pnl_Right_Success_ShowAnimHash = Animator.StringToHash((string)("UI_Pnl_Right_Success_Show"));

		private Image[] progressImages;

		private CoroutineHandle[] showProgressCoroutineHandles = new CoroutineHandle[2];

		protected override void Initialize()
		{
			Image[] array = new Image[2];
			array[0] = ((BattleAgainstPanelBase)(this)).u_ComImg_BlueImage;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((BattleAgainstPanelBase)(this)).u_ComImg_RedImage;
			progressImages = array;
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			((BattleAgainstPanel)(this)).StopAll();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(AT_ShowAgainstProgress p1)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__13))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void StartShowProgress(int index, float speed, System.Action completedCallback)
		{
			showProgressCoroutineHandles[index] = Timing.RunCoroutine((IEnumerator<float>)(((BattleAgainstPanel)(this)).IEUpdateProgress((index), (speed), (System.Action)(completedCallback))));
		}

		[IteratorStateMachine(typeof(<IEUpdateProgress>d__15))]
		private IEnumerator<float> IEUpdateProgress(int index, float speed, System.Action completedCallback)
		{
			return new <IEUpdateProgress>d__15(0)
			{
				<>4__this = this,
				index = index,
				speed = speed,
				completedCallback = completedCallback
			};
		}

		private void UpdateProgress(int index, float value)
		{
			((Image)(progressImages[index])).fillAmount = (value);
		}

		private void StopShowProgress(int index)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					Timing.KillCoroutines((showProgressCoroutineHandles[index]));
					showProgressCoroutineHandles[index] = default;
					return;
				}
				if ((showProgressCoroutineHandles[index]) != (default))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void ResetState()
		{
			rankPropertyId = -1;
			((BattleAgainstPanel)(this)).UpdateProgress((ExprUtility.Multiply((-1691519837), (0))), (1913848805));
			((BattleAgainstPanel)(this)).UpdateProgress((ExprUtility.Xor((-2097817526), (-2097817525))), (1913848805));
			((BattleAgainstPanel)(this)).StopAll();
		}

		private void StopAll()
		{
			((BattleAgainstPanel)(this)).StopShowProgress((0));
			((BattleAgainstPanel)(this)).StopShowProgress((1));
		}

		private void OnCompletedCallback()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Animator)(((BattleAgainstPanelBase)(this)).u_ComBattleAgainstPanelAnimator)).Play((UI_Pnl_Right_Success_ShowAnimHash), (ExprUtility.Xor((-2097817526), (-2097817525))), (1913848805));
					goto IL_006c;
				case 0:
					num = ((!selfIsWin) ? 2 : 1);
					continue;
				case 4:
					((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				case 1:
					((Animator)(((BattleAgainstPanelBase)(this)).u_ComBattleAgainstPanelAnimator)).Play((UI_Pnl_Left_Success_ShowAnimHash), (1), (1913848805));
					goto IL_006c;
				case 3:
					{
						Timing.RunCoroutine((IEnumerator<float>)(((BattleAgainstPanel)(this)).WaitOver(((selfIsWin ? ((byte)1) : ((byte)0))) != 0)), (GameObject)(OwnerGameObject));
						return;
					}
					IL_006c:
					num = 3;
					continue;
				}
				((BattleAgainstPanel)(this)).StopShowProgress((0));
				((BattleAgainstPanel)(this)).StopShowProgress((1));
				num = (attackerIsWin ? 0 : 4);
			}
		}

		[IteratorStateMachine(typeof(<WaitOver>d__21))]
		private IEnumerator<float> WaitOver(bool selfIsWin)
		{
			return new <WaitOver>d__21(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this
			};
		}

		private unsafe FP RankValue(BattleWorldSnapshot snapshot, int logicId)
		{
			if (snapshot != null)
			{
				int num = 4;
				ref BattleWorldUnit reference = default;
				cfg.numeric.ENumericId eNumericId = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						return reference.FocusVal;
					case 0:
						return reference.DodgeVal;
					case 6:
						num = ((eNumericId != (cfg.numeric.ENumericId)(112)) ? 8 : 0);
						continue;
					case 9:
						reference = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
						eNumericId = (cfg.numeric.ENumericId)rankPropertyId;
						num = ((eNumericId != (cfg.numeric.ENumericId)110) ? 1 : 3);
						continue;
					case 8:
						num = ((eNumericId == (cfg.numeric.ENumericId)(114)) ? 5 : 2);
						continue;
					case 5:
						return reference.BlockVal;
					case 7:
						return reference.CrushVal;
					case 1:
						num = ((eNumericId != (cfg.numeric.ENumericId)(116)) ? 6 : 7);
						continue;
					case 2:
						return ((BattleWorldSnapshot)(snapshot)).Numeric((reference.NumericStart), (cfg.numeric.ENumericId)((int)eNumericId));
					}
					if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((logicId), out num2))
					{
						num = 9;
						continue;
					}
					break;
				}
			}
			return FP.Zero;
		}

		private unsafe string GetRankName(BattleWorldSnapshot snapshot, int logicId)
		{
			if (snapshot != null && logicId != 0)
			{
				int num = 2;
				cfg.numeric.ENumericId eNumericId = default;
				int num2 = default;
				CCharacterAttrShowConf cCharacterAttrShowConf = default;
				List<CCharacterAttrShowConf> list = default;
				FP fP = default;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						eNumericId = (cfg.numeric.ENumericId)rankPropertyId;
						num2 = 0;
						goto IL_0043;
					case 6:
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0043;
					case 0:
						cCharacterAttrShowConf = list[num2];
						num = ((((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Numeric == eNumericId) ? 1 : 6);
						continue;
					case 1:
						return ((CCharacterAttrShowConf)(cCharacterAttrShowConf)).GetRankName((fP));
					case 4:
						fP = ((BattleAgainstPanel)(this)).RankValue((BattleWorldSnapshot)(snapshot), (logicId));
						list = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList;
						if (list != null)
						{
							num = 3;
							continue;
						}
						return null;
					case 5:
						{
							if (num2 < list.Count)
							{
								num = 0;
								continue;
							}
							return null;
						}
						IL_0043:
						num = 5;
						continue;
					}
					if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((logicId), out num3))
					{
						num = 4;
						continue;
					}
					break;
				}
			}
			return null;
		}

		private static int OtherTeamIndex(BattleWorldSnapshot snapshot, int myIndex)
		{
			if (snapshot != null)
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (num2 < ((BattleWorldSnapshot)(snapshot)).TeamCount)
						{
							num = 0;
							continue;
						}
						return -1;
					case 5:
						if (((BattleWorldSnapshot)(snapshot)).TeamAt((num2)).TeamId != 0)
						{
							return num2;
						}
						goto IL_00ce;
					case 3:
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_008c;
					case 0:
						if (num2 != myIndex)
						{
							num = 5;
							continue;
						}
						goto IL_00ce;
					case 2:
						{
							num2 = 0;
							goto IL_008c;
						}
						IL_00ce:
						num = 3;
						continue;
						IL_008c:
						num = 4;
						continue;
					}
					if (myIndex >= 0)
					{
						num = 2;
						continue;
					}
					break;
				}
			}
			return -1;
		}

		private static string HighestAttackName(in BattleWorldUnit unit)
		{
			int num = 1;
			FP fP = default;
			FP crushVal = default;
			FP dodgeVal = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!(fP) == (crushVal))
					{
						num = 2;
						continue;
					}
					return "Crush";
				case 2:
					if ((fP) == (dodgeVal))
					{
						return "Dodge";
					}
					return "Block";
				}
				FP focusVal = unit.FocusVal;
				crushVal = unit.CrushVal;
				dodgeVal = unit.DodgeVal;
				FP blockVal = unit.BlockVal;
				fP = TSMath.Max((TSMath.Max((focusVal), (crushVal))), (TSMath.Max((dodgeVal), (blockVal))));
				if (!(fP) == (focusVal))
				{
					num = 0;
					continue;
				}
				return "Focus";
			}
		}
	}
}
