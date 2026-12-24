namespace VGame.YIUI.BattleAgainstEnding
{
	[PanelEvent]
	public sealed class BattleAgainstEndingPanel : BattleAgainstEndingPanelBase, IYIUIOpen, IYIUIOpen<float>
	{
		private enum ERoundOutcome
		{
			Draw,
			MineWin,
			EnemyWin
		}

		private enum EPhase
		{
			None,
			Stage1,
			Stage2,
			Stage3
		}

		[CompilerGenerated]
		private sealed class <IEPlayStage3>d__54 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public float duration;

			public BattleAgainstEndingPanel <>4__this;

			private float <elapsed>5__2;

			private float <validDuration>5__3;

			private float <startMineValue>5__4;

			private float <targetMineValue>5__5;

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
			public <IEPlayStage3>d__54(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				int num8 = default;
				BattleAgainstEndingPanel battleAgainstEndingPanel = default;
				<IEPlayStage3>d__54 obj6 = default;
				<IEPlayStage3>d__54 obj2 = default;
				float num5 = default;
				<IEPlayStage3>d__54 obj3 = default;
				<IEPlayStage3>d__54 obj = default;
				float num4 = default;
				while (true)
				{
					<IEPlayStage3>d__54 obj4;
					float num6;
					<IEPlayStage3>d__54 obj5;
					float num7;
					switch (num)
					{
					default:
						num8 = <>1__state;
						battleAgainstEndingPanel = <>4__this;
						num = ((num8 != 0) ? 4 : 12);
						break;
					case 2:
						obj4 = obj6;
						num6 = Mathf.Clamp01((battleAgainstEndingPanel.stage3PausedBarValue));
						goto IL_027e;
					case 10:
						obj4 = obj6;
						num6 = Mathf.Clamp01((battleAgainstEndingPanel.stalemateBarValue));
						goto IL_027e;
					case 0:
						return (byte)(0) != 0;
					case 7:
						obj2.<startMineValue>5__4 = num5;
						battleAgainstEndingPanel.stage3HasPausedBarValue = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						if (!battleAgainstEndingPanel.selfIsWin)
						{
							obj3 = this;
							num = 8;
						}
						else
						{
							obj3 = this;
							num = 11;
						}
						break;
					case 9:
						<>1__state = -1;
						goto IL_00ea;
					case 12:
						<>1__state = -1;
						<elapsed>5__2 = 1913848805;
						<validDuration>5__3 = Mathf.Max((755033775), (duration));
						if (!battleAgainstEndingPanel.stage3HasPausedBarValue)
						{
							obj6 = this;
							num = 10;
						}
						else
						{
							obj6 = this;
							num = 2;
						}
						break;
					case 4:
						num = ((num8 == (1)) ? 9 : 0);
						break;
					case 11:
						obj5 = obj3;
						num7 = 1908845755;
						goto IL_02aa;
					case 8:
						obj5 = obj3;
						num7 = 1913848805;
						goto IL_02aa;
					case 6:
						num = ((!(<elapsed>5__2 < <validDuration>5__3)) ? 13 : 3);
						break;
					case 5:
						obj.<targetMineValue>5__5 = num4;
						((BattleAgainstEndingPanel)(battleAgainstEndingPanel)).SetBarByMineValue((<startMineValue>5__4));
						goto IL_00ea;
					case 3:
					{
						<elapsed>5__2 += Time.deltaTime;
						float num2 = Mathf.Clamp01((ExprUtility.Divide((<elapsed>5__2), (<validDuration>5__3))));
						float num3 = Mathf.Lerp((<startMineValue>5__4), (<targetMineValue>5__5), (num2));
						((BattleAgainstEndingPanel)(battleAgainstEndingPanel)).SetBarByMineValue((num3));
						<>2__current = 338362722;
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					case 13:
						{
							((BattleAgainstEndingPanel)(battleAgainstEndingPanel)).SetBarByMineValue((<targetMineValue>5__5));
							battleAgainstEndingPanel.phaseCoroutineHandle = default;
							((BattleAgainstEndingPanel)(battleAgainstEndingPanel)).OnCompletedCallback();
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_027e:
						num5 = num6;
						obj2 = obj4;
						num = 7;
						break;
						IL_02aa:
						num4 = num7;
						obj = obj5;
						num = 5;
						break;
						IL_00ea:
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

		[CompilerGenerated]
		private sealed class <IEStalemateLoop>d__50 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public BattleAgainstEndingPanel <>4__this;

			private float <speed>5__2;

			private float <target>5__3;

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
			public <IEStalemateLoop>d__50(int <>1__state)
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
				BattleAgainstEndingPanel battleAgainstEndingPanel = default;
				<IEStalemateLoop>d__50 obj2 = default;
				float num6 = default;
				<IEStalemateLoop>d__50 obj = default;
				float num4 = default;
				int num2 = default;
				float num5 = default;
				float num3 = default;
				while (true)
				{
					<IEStalemateLoop>d__50 obj3;
					float num7;
					switch (num)
					{
					case 2:
						if (battleAgainstEndingPanel.stalemateBarValue < <target>5__3)
						{
							goto IL_020f;
						}
						goto IL_022e;
					case 9:
						obj3 = obj2;
						num7 = num6;
						break;
					case 12:
						obj.<target>5__3 = num4;
						goto IL_00c1;
					default:
						num2 = <>1__state;
						battleAgainstEndingPanel = <>4__this;
						num = ((num2 == 0) ? 8 : 11);
						continue;
					case 15:
						return (byte)(0) != 0;
					case 13:
						obj3 = obj2;
						num7 = num5;
						break;
					case 6:
						num5 = 1671585825 + battleAgainstEndingPanel.stalemateOffset;
						num6 = ExprUtility.Subtract((1671585825), (battleAgainstEndingPanel.stalemateOffset));
						if (battleAgainstEndingPanel.stalemateDir <= 0)
						{
							obj2 = this;
							num = 9;
						}
						else
						{
							obj2 = this;
							num = 13;
						}
						continue;
					case 3:
						if (!(battleAgainstEndingPanel.stalemateBarValue > <target>5__3))
						{
							goto IL_00b5;
						}
						goto IL_020f;
					case 16:
						num3 = <speed>5__2 * Time.deltaTime;
						num = ((battleAgainstEndingPanel.stalemateDir > 0) ? 14 : 0);
						continue;
					case 14:
						battleAgainstEndingPanel.stalemateBarValue = Mathf.Min((<target>5__3), (battleAgainstEndingPanel.stalemateBarValue + num3));
						goto IL_019d;
					case 0:
						battleAgainstEndingPanel.stalemateBarValue = Mathf.Max((<target>5__3), (battleAgainstEndingPanel.stalemateBarValue - num3));
						goto IL_019d;
					case 1:
						if (battleAgainstEndingPanel.stalemateDir < 0)
						{
							num = 3;
							continue;
						}
						goto IL_00b5;
					case 7:
						if (battleAgainstEndingPanel.stalemateDir > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 2;
							continue;
						}
						goto IL_022e;
					case 11:
						num = ((num2 != (1)) ? 15 : 10);
						continue;
					case 17:
						((BattleAgainstEndingPanel)(battleAgainstEndingPanel)).SetBarByMineValue((battleAgainstEndingPanel.stalemateBarValue));
						<>2__current = 338362722;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 8:
						<>1__state = -1;
						<speed>5__2 = ExprUtility.Divide((battleAgainstEndingPanel.stalemateOffset), (Mathf.Max((755033775), (battleAgainstEndingPanel.stalemateHalfDuration))));
						goto IL_00e5;
					case 10:
						<>1__state = -1;
						goto IL_00c1;
					case 4:
						{
							battleAgainstEndingPanel.stalemateDir = -battleAgainstEndingPanel.stalemateDir;
							goto IL_00e5;
						}
						IL_00e5:
						num = 6;
						continue;
						IL_022e:
						num = 1;
						continue;
						IL_020f:
						num = 16;
						continue;
						IL_019d:
						num = 17;
						continue;
						IL_00c1:
						num = 7;
						continue;
						IL_00b5:
						num = 4;
						continue;
					}
					num4 = num7;
					obj = obj3;
					num = 12;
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

		[CompilerGenerated]
		private sealed class <IEWaitPhase>d__53 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public float duration;

			public BattleAgainstEndingPanel <>4__this;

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
			public <IEWaitPhase>d__53(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				int num3 = default;
				BattleAgainstEndingPanel battleAgainstEndingPanel = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						num = ((num3 != (1)) ? 0 : 2);
						break;
					default:
						num3 = <>1__state;
						battleAgainstEndingPanel = <>4__this;
						num = ((num3 == 0) ? 3 : 4);
						break;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 3:
					{
						<>1__state = -1;
						float num2 = Mathf.Max((755033775), (duration));
						<>2__current = Timing.WaitForSeconds((num2));
						<>1__state = 1;
						return (byte)(1) != 0;
					}
					case 2:
						<>1__state = -1;
						battleAgainstEndingPanel.phaseCoroutineHandle = default;
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
		private struct <OnCloseTween>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleAgainstEndingPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstEndingPanel battleAgainstEndingPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((BattleAgainstEndingPanel)(battleAgainstEndingPanel)).StopAll();
							((Animator)(((BattleAgainstEndingPanelBase)(battleAgainstEndingPanel)).u_ComBattleAgainstEndingPanelAnimator)).speed = (1908845755);
							if (battleAgainstEndingPanel.settlementAnimationTask != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_0285;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0306;
						case 2:
						{
							ETTask[] array = new ETTask[ExprUtility.Add((2018297415), (-2018297411))];
							array[0] = ((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(battleAgainstEndingPanel)).u_UISlot_Item_Settle_Card_1)).Hide();
							array[1] = ((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(battleAgainstEndingPanel)).u_UISlot_Item_Settle_Card_2)).Hide();
							array[2] = ((Item_Settle_Bar)(((BattleAgainstEndingPanelBase)(battleAgainstEndingPanel)).u_UISlot_Item_Settle_Bar)).Hide();
							array[3] = ((Animator)(((BattleAgainstEndingPanelBase)(battleAgainstEndingPanel)).u_ComBattleAgainstEndingPanelAnimator)).PlayAndWaitAnimation((string)(UIAnimNameDefine.Hide), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0);
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_032a;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_032a;
						case 5:
							((ETTask)(eTTask)).GetResult();
							battleAgainstEndingPanel.settlementAnimationTask = null;
							goto IL_0285;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 1);
							continue;
						case 8:
							eTTask = ((ETTask)(battleAgainstEndingPanel.settlementAnimationTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0306;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0285:
							num2 = 2;
							continue;
							IL_032a:
							num2 = 7;
							continue;
							IL_0306:
							num2 = 5;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleAgainstEndingPanel <>4__this;

			public float p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstEndingPanel battleAgainstEndingPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((BattleAgainstEndingPanel)(battleAgainstEndingPanel)).OpenWithStage1Duration((p1)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_004d;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 0:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_004d:
							num2 = 0;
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
		private struct <OnOpen>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleAgainstEndingPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstEndingPanel battleAgainstEndingPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0075;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((BattleAgainstEndingPanel)(battleAgainstEndingPanel)).OpenWithStage1Duration((1908845755)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0075;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0075:
							num2 = 3;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpenTween>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleAgainstEndingPanel <>4__this;

			private BattleViewWorldComponent <world>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstEndingPanel battleAgainstEndingPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							<world>5__2 = UnitViewRegistry.Current;
							((Animator)(((BattleAgainstEndingPanelBase)(battleAgainstEndingPanel)).u_ComBattleAgainstEndingPanelAnimator)).speed = (1908845755);
							ETTask[] array = new ETTask[4];
							array[0] = ((Animator)(((BattleAgainstEndingPanelBase)(battleAgainstEndingPanel)).u_ComBattleAgainstEndingPanelAnimator)).PlayAndWaitAnimation((string)(UIAnimNameDefine.Show), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0);
							array[1] = ((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(battleAgainstEndingPanel)).u_UISlot_Item_Settle_Card_1)).Show();
							array[2] = ((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(battleAgainstEndingPanel)).u_UISlot_Item_Settle_Card_2)).Show();
							array[3] = ((Item_Settle_Bar)(((BattleAgainstEndingPanelBase)(battleAgainstEndingPanel)).u_UISlot_Item_Settle_Bar)).Show();
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0058;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0058;
						case 1:
							if (((BattleViewWorldComponent)(<world>5__2)).EndingAgainstStage.Stage > ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 5;
								continue;
							}
							break;
						case 5:
							((BattleAgainstEndingPanel)(battleAgainstEndingPanel)).OnBattleSettlementBrutal((((BattleViewWorldComponent)(<world>5__2)).EndingAgainstStage));
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((BattleAgainstEndingPanel)(battleAgainstEndingPanel)).PlayResultAnimationByRoundOutcome();
								if (battleAgainstEndingPanel.currentPhase == (EPhase)(1))
								{
									num2 = 1;
									continue;
								}
								break;
							}
							IL_0058:
							num2 = 3;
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
					<world>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<world>5__2 = null;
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
		private struct <OpenWithStage1Duration>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleAgainstEndingPanel <>4__this;

			public float stage1DurationSec;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstEndingPanel battleAgainstEndingPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 10 : 19);
					int num6 = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					int num4 = default;
					int num5 = default;
					ETTask eTTask = default;
					BattleAgainstEndingPanel battleAgainstEndingPanel5 = default;
					BattleAgainstEndingPanel battleAgainstEndingPanel4 = default;
					int num7 = default;
					BattleAgainstEndingPanel battleAgainstEndingPanel2 = default;
					int roundOutcome = default;
					while (true)
					{
						BattleAgainstEndingPanel battleAgainstEndingPanel3;
						int num9;
						int num3;
						switch (num2)
						{
						case 7:
							((BattleAgainstEndingPanel)(battleAgainstEndingPanel)).ResetState();
							num2 = ((num6 != 0) ? 2 : 12);
							continue;
						case 12:
							battleAgainstEndingPanel.newMineScore = ((BattleWorldSnapshot)(battleWorldSnapshot)).TotalRoundScore0;
							battleAgainstEndingPanel.newEnemyScore = ((BattleWorldSnapshot)(battleWorldSnapshot)).TotalRoundScore1;
							num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRoundScore0;
							num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRoundScore1;
							goto IL_01fc;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							flag = (byte)(0) != 0;
							break;
						case 21:
							battleAgainstEndingPanel3 = battleAgainstEndingPanel5;
							num9 = 2;
							goto IL_05af;
						case 17:
							battleAgainstEndingPanel3 = battleAgainstEndingPanel5;
							num9 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_05af;
						case 6:
							battleAgainstEndingPanel3 = battleAgainstEndingPanel4;
							num9 = 0;
							goto IL_05af;
						case 11:
							num6 = num7;
							if (battleWorldSnapshot != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0208;
						default:
						{
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((28268324));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (battleWorldSnapshot != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_015b;
						}
						case 9:
							if (battleAgainstEndingPanel.oldMineScore != battleAgainstEndingPanel.oldEnemyScore)
							{
								battleAgainstEndingPanel4 = battleAgainstEndingPanel;
								num2 = 14;
							}
							else
							{
								battleAgainstEndingPanel4 = battleAgainstEndingPanel;
								num2 = 6;
							}
							continue;
						case 1:
							if (num6 < 0)
							{
								goto IL_0208;
							}
							num2 = 7;
							continue;
						case 14:
						{
							BattleAgainstEndingPanel battleAgainstEndingPanel6 = battleAgainstEndingPanel4;
							if (battleAgainstEndingPanel.oldMineScore <= battleAgainstEndingPanel.oldEnemyScore)
							{
								battleAgainstEndingPanel5 = battleAgainstEndingPanel6;
								num2 = 21;
							}
							else
							{
								battleAgainstEndingPanel5 = battleAgainstEndingPanel6;
								num2 = 17;
							}
							continue;
						}
						case 8:
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == 0)
							{
								goto IL_015b;
							}
							num2 = 5;
							continue;
						case 20:
						{
							battleAgainstEndingPanel2.roundOutcome = (ERoundOutcome)roundOutcome;
							battleAgainstEndingPanel.selfIsWin = battleAgainstEndingPanel.newMineScore > battleAgainstEndingPanel.newEnemyScore;
							((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(battleAgainstEndingPanel)).u_UISlot_Item_Settle_Card_1)).SetScore((battleAgainstEndingPanel.oldMineScore));
							((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(battleAgainstEndingPanel)).u_UISlot_Item_Settle_Card_2)).SetScore((battleAgainstEndingPanel.oldEnemyScore));
							battleAgainstEndingPanel.stalemateOffset = Mathf.Clamp(((float)((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).QTERoleTimeline / -1148162845), (1913848805), (1671585825));
							battleAgainstEndingPanel.stalemateHalfDuration = Mathf.Max((755033775), (((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).QTERoleSpeed));
							battleAgainstEndingPanel.stalemateBarValue = 1671585825;
							battleAgainstEndingPanel.stalemateDir = 1;
							((BattleAgainstEndingPanel)(battleAgainstEndingPanel)).SetBarByMineValue((1671585825));
							float num8 = Mathf.Max((755033775), (stage1DurationSec));
							Log.Info((string)(ZString.Format((string)("BattleAgainstEndingPanel oldScore:{0}-{1} newScore:{2}-{3} roundOutcome:{4} selfIsWin:{5} stage1DurationSec:{6} stalemateOffset:{7} stalemateHalfDuration:{8}"), (battleAgainstEndingPanel.oldMineScore), (battleAgainstEndingPanel.oldEnemyScore), (battleAgainstEndingPanel.newMineScore), (battleAgainstEndingPanel.newEnemyScore), (BattleAgainstEndingPanel.ERoundOutcome)((int)battleAgainstEndingPanel.roundOutcome), ((battleAgainstEndingPanel.selfIsWin ? ((byte)1) : ((byte)0))) != 0, (num8), (battleAgainstEndingPanel.stalemateOffset), (battleAgainstEndingPanel.stalemateHalfDuration))));
							((BattleAgainstEndingPanel)(battleAgainstEndingPanel)).StartStage1((num8));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0291;
						}
						case 16:
							if (num4 < num5)
							{
								num2 = 4;
								continue;
							}
							goto IL_026d;
						case 13:
							battleAgainstEndingPanel.oldMineScore -= ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_026d;
						case 18:
							battleAgainstEndingPanel.oldMineScore = battleAgainstEndingPanel.newMineScore;
							battleAgainstEndingPanel.oldEnemyScore = battleAgainstEndingPanel.newEnemyScore;
							num2 = ((num4 > num5) ? 13 : 16);
							continue;
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0291;
						case 2:
							battleAgainstEndingPanel.newMineScore = ((BattleWorldSnapshot)(battleWorldSnapshot)).TotalRoundScore1;
							battleAgainstEndingPanel.newEnemyScore = ((BattleWorldSnapshot)(battleWorldSnapshot)).TotalRoundScore0;
							num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRoundScore1;
							num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRoundScore0;
							goto IL_01fc;
						case 5:
							num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
							goto IL_0569;
						case 4:
							battleAgainstEndingPanel.oldEnemyScore = ExprUtility.Subtract((battleAgainstEndingPanel.oldEnemyScore), (1));
							goto IL_026d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0208:
							num2 = 15;
							continue;
							IL_026d:
							num2 = 9;
							continue;
							IL_0291:
							num2 = 3;
							continue;
							IL_05af:
							roundOutcome = num9;
							battleAgainstEndingPanel2 = battleAgainstEndingPanel3;
							num2 = 20;
							continue;
							IL_01fc:
							num2 = 18;
							continue;
							IL_015b:
							num3 = -1;
							goto IL_0569;
							IL_0569:
							num7 = num3;
							num2 = 11;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const float defaultBarValue = 0.5f;

		private const float minStageDuration = 0.01f;

		private const string animHit = "UI_BattleAgainstEndingPanel_Hit";

		private const string animHitBlue = "UI_BattleAgainstEndingPanel_Hit_Blue";

		private const string animHitRed = "UI_BattleAgainstEndingPanel_Hit_Red";

		private const string animHitBlueHide = "UI_BattleAgainstEndingPanel_Hit_Blue_Hide";

		private const string animHitRedHide = "UI_BattleAgainstEndingPanel_Hit_Red_Hide";

		private bool selfIsWin;

		private int oldMineScore;

		private int oldEnemyScore;

		private int newMineScore;

		private int newEnemyScore;

		private bool isNewScoreApplied;

		private ERoundOutcome roundOutcome;

		private EPhase currentPhase;

		private CoroutineHandle phaseCoroutineHandle;

		private CoroutineHandle stalemateCoroutineHandle;

		private ETTask settlementAnimationTask;

		private float stalemateOffset;

		private float stalemateHalfDuration;

		private float stalemateBarValue;

		private int stalemateDir;

		private bool isPaused;

		private float remainingDuration;

		private EPhase pausedPhase;

		private float currentPhaseStartTime;

		private float currentPhaseDuration;

		private float stage3PausedBarValue;

		private bool stage3HasPausedBarValue;

		protected override void Initialize()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnBattleSettlementBrutal>)(new Action<Evt_OnBattleSettlementBrutal>(OnBattleSettlementBrutal)), (((byte)(0))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
		}

		protected override void OnDisable()
		{
			YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
		}

		protected override void OnDestroy()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnBattleSettlementBrutal>)(new Action<Evt_OnBattleSettlementBrutal>(OnBattleSettlementBrutal)));
					return;
				}
				((BattleAgainstEndingPanel)(this)).StopAll();
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		private void Update()
		{
			bool pause = default;
						goto __obf_state_1048_default;
			__obf_state_1048_5:
				if (isPaused)
				{
					goto __obf_state_1048_2;
				}
				goto IL_0029;
			__obf_state_1048_1:
				((BattleAgainstEndingPanel)(this)).SetPaused((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_0029;
			__obf_state_1048_2:
				((BattleAgainstEndingPanel)(this)).SetPaused((((byte)(0))) != 0);
				goto IL_0029;
			__obf_state_1048_0:
				if (!isPaused)
				{
					goto __obf_state_1048_1;
				}
				goto IL_0039;
			__obf_state_1048_default:
				pause = EngineRuntime.Pause;
				if (pause)
				{
					goto __obf_state_1048_0;
				}
				goto IL_0039;
			__obf_state_1048_4:
				{
					_ = isPaused;
					return;
				}
			IL_0039:
				if (!pause)
				{
					goto __obf_state_1048_5;
				}
				goto IL_0029;
			IL_0029:
				goto __obf_state_1048_4;


		}

		[AsyncStateMachine(typeof(<OnOpen>d__37))]
		public unsafe ETTask<bool> OnOpen(float p1)
		{
			<OnOpen>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__38))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenWithStage1Duration>d__39))]
		private unsafe ETTask<bool> OpenWithStage1Duration(float stage1DurationSec)
		{
			<OpenWithStage1Duration>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.stage1DurationSec = stage1DurationSec;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__40))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__41))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetPaused(bool paused)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					pausedPhase = currentPhase;
					((BattleAgainstEndingPanel)(this)).PauseAllTimeRelatedOperations();
					return;
				case 3:
					isPaused = paused;
					num = (paused ? 0 : 1);
					continue;
				case 1:
					((BattleAgainstEndingPanel)(this)).ResumeAllTimeRelatedOperations();
					return;
				}
				if (isPaused != paused)
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		private void PauseAllTimeRelatedOperations()
		{
						goto __obf_state_1049_default;
			__obf_state_1049_default:
				if ((phaseCoroutineHandle) != (default))
				{
					goto __obf_state_1049_0;
				}
				goto IL_010e;
			__obf_state_1049_1:
				{
					((BattleAgainstEndingPanel)(this)).StopStalemateLoop();
					((Animator)(((BattleAgainstEndingPanelBase)(this)).u_ComBattleAgainstEndingPanelAnimator)).speed = (1913848805);
					((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_1)).FreezeLoopKeepCurrentFrame();
					((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_2)).FreezeLoopKeepCurrentFrame();
					((Item_Settle_Bar)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Bar)).FreezeLoopKeepCurrentFrame();
					float num2 = Mathf.Max((1913848805), (ExprUtility.Subtract((Time.time), (currentPhaseStartTime))));
					remainingDuration = Mathf.Max((1913848805), (currentPhaseDuration - num2));
					if (currentPhase == (EPhase)3)
					{
						goto __obf_state_1049_2;
					}
					return;
				}
			__obf_state_1049_2:
				stage3PausedBarValue = ((BattleAgainstEndingPanel)(this)).GetCurrentBarMineValue();
				stage3HasPausedBarValue = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;
			__obf_state_1049_0:
				{
					Timing.KillCoroutines((phaseCoroutineHandle));
					phaseCoroutineHandle = default;
					goto IL_010e;
				}
			IL_010e:
				goto __obf_state_1049_1;


		}

		private void ResumeAllTimeRelatedOperations()
		{
			int num = 7;
			Item_Settle_Card item_Settle_Card = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Item_Settle_Card)(item_Settle_Card)).ResumeAnimation();
					goto case 8;
				case 9:
					((BattleAgainstEndingPanel)(this)).StartStage3((remainingDuration));
					return;
				case 5:
				{
					Item_Settle_Card item_Settle_Card2 = ((BattleAgainstEndingPanel)(this)).GetScoringCard();
					if (item_Settle_Card2 == null)
					{
						item_Settle_Card = item_Settle_Card2;
						num = 8;
					}
					else
					{
						item_Settle_Card = item_Settle_Card2;
						num = 0;
					}
					break;
				}
				case 1:
					if (remainingDuration > 1913848805)
					{
						num = 2;
						break;
					}
					return;
				case 6:
					((BattleAgainstEndingPanel)(this)).StartStage1((remainingDuration));
					return;
				case 2:
				{
					EPhase ePhase = pausedPhase;
					switch (ePhase - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					case EPhase.Stage1:
						num = 4;
						break;
					case EPhase.Stage2:
						num = 9;
						break;
					default:
						return;
					case EPhase.None:
						num = 6;
						break;
					}
					break;
				}
				default:
					((Animator)(((BattleAgainstEndingPanelBase)(this)).u_ComBattleAgainstEndingPanelAnimator)).speed = (1908845755);
					if (pausedPhase != (EPhase)3)
					{
						num = 3;
						break;
					}
					goto IL_0055;
				case 10:
					((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_1)).StartLoop();
					((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_2)).StartLoop();
					((Item_Settle_Bar)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Bar)).StartLoop();
					goto case 8;
				case 4:
					((BattleAgainstEndingPanel)(this)).StartStage2((remainingDuration));
					return;
				case 3:
					if (settlementAnimationTask == null)
					{
						num = 10;
						break;
					}
					goto IL_0055;
				case 8:
					{
						num = 1;
						break;
					}
					IL_0055:
					num = 5;
					break;
				}
			}
		}

		private void StartStage1(float duration)
		{
			currentPhase = (EPhase)(1);
			currentPhaseStartTime = Time.time;
			currentPhaseDuration = Mathf.Max((755033775), (duration));
			((BattleAgainstEndingPanel)(this)).StartPhaseDelay((currentPhaseDuration));
		}

		private void StartStage2(float duration)
		{
			currentPhase = (EPhase)2;
			currentPhaseStartTime = Time.time;
			currentPhaseDuration = Mathf.Max((755033775), (duration));
			((BattleAgainstEndingPanel)(this)).StartAllLoop();
			((BattleAgainstEndingPanel)(this)).StartStalemateLoop();
			((BattleAgainstEndingPanel)(this)).StartPhaseDelay((currentPhaseDuration));
		}

		private void StartStage3(float duration)
		{
			int num = 4;
			BattleAgainstEndingPanel battleAgainstEndingPanel = default;
			Item_Settle_Card item_Settle_Card2 = default;
			BattleAgainstEndingPanel battleAgainstEndingPanel2 = default;
			object obj = default;
			while (true)
			{
				BattleAgainstEndingPanel battleAgainstEndingPanel3;
				object obj2;
				switch (num)
				{
				default:
					if (currentPhase == EPhase.None)
					{
						num = 2;
						break;
					}
					goto IL_00cf;
				case 0:
				{
					bool flag = (isNewScoreApplied ? 1 : 0) == 0;
					currentPhase = (EPhase)3;
					currentPhaseStartTime = Time.time;
					currentPhaseDuration = Mathf.Max((755033775), (duration));
					((BattleAgainstEndingPanel)(this)).StopPhaseCoroutine();
					((BattleAgainstEndingPanel)(this)).StopStalemateLoop();
					if (flag)
					{
						num = 6;
						break;
					}
					goto IL_00e0;
				}
				case 5:
					battleAgainstEndingPanel3 = battleAgainstEndingPanel;
					obj2 = ((Item_Settle_Card)(item_Settle_Card2)).PlayWinAnimation();
					goto IL_0153;
				case 2:
					if (isNewScoreApplied)
					{
						return;
					}
					goto IL_00cf;
				case 1:
					battleAgainstEndingPanel3 = battleAgainstEndingPanel;
					obj2 = null;
					goto IL_0153;
				case 3:
					battleAgainstEndingPanel2.settlementAnimationTask = (ETTask)obj;
					goto IL_00e0;
				case 6:
				{
					isNewScoreApplied = (byte)(1) != 0;
					((BattleAgainstEndingPanel)(this)).PlayStage3LoserHideAnimation();
					((BattleAgainstEndingPanel)(this)).FreezeAllLoopKeepCurrentFrame();
					((BattleAgainstEndingPanel)(this)).ApplyNewScoreForSettlement();
					Item_Settle_Card item_Settle_Card = ((BattleAgainstEndingPanel)(this)).GetScoringCard();
					if (item_Settle_Card == null)
					{
						item_Settle_Card2 = item_Settle_Card;
						battleAgainstEndingPanel = this;
						num = 1;
					}
					else
					{
						item_Settle_Card2 = item_Settle_Card;
						battleAgainstEndingPanel = this;
						num = 5;
					}
					break;
				}
				case 7:
					{
						phaseCoroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((BattleAgainstEndingPanel)(this)).IEPlayStage3((currentPhaseDuration))));
						return;
					}
					IL_00e0:
					num = 7;
					break;
					IL_0153:
					obj = obj2;
					battleAgainstEndingPanel2 = battleAgainstEndingPanel3;
					num = 3;
					break;
					IL_00cf:
					num = 0;
					break;
				}
			}
		}

		private void StartStalemateLoop()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((BattleAgainstEndingPanel)(this)).StopStalemateLoop();
					if (stalemateOffset <= 1913848805)
					{
						return;
					}
					break;
				case 0:
					stalemateCoroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((BattleAgainstEndingPanel)(this)).IEStalemateLoop()));
					return;
				}
				num = 0;
			}
		}

		private void StopStalemateLoop()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((stalemateCoroutineHandle) != (default))
					{
						break;
					}
					return;
				case 0:
					Timing.KillCoroutines((stalemateCoroutineHandle));
					stalemateCoroutineHandle = default;
					return;
				}
				num = 0;
			}
		}

		[IteratorStateMachine(typeof(<IEStalemateLoop>d__50))]
		private IEnumerator<float> IEStalemateLoop()
		{
			return new <IEStalemateLoop>d__50(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this
			};
		}

		private void PlayStage3LoserHideAnimation()
		{
			int num = 2;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					obj = (selfIsWin ? "UI_BattleAgainstEndingPanel_Hit_Red_Hide" : "UI_BattleAgainstEndingPanel_Hit_Blue_Hide");
					num = 0;
					continue;
				case 0:
				{
					string text = (string)obj;
					((Animator)(((BattleAgainstEndingPanelBase)(this)).u_ComBattleAgainstEndingPanelAnimator)).PlayAndWaitAnimation((string)(text), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				}
				if (roundOutcome == ERoundOutcome.Draw)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void StartPhaseDelay(float duration)
		{
			((BattleAgainstEndingPanel)(this)).StopPhaseCoroutine();
			phaseCoroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((BattleAgainstEndingPanel)(this)).IEWaitPhase((duration))));
		}

		[IteratorStateMachine(typeof(<IEWaitPhase>d__53))]
		private IEnumerator<float> IEWaitPhase(float duration)
		{
			return new <IEWaitPhase>d__53(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this,
				duration = duration
			};
		}

		[IteratorStateMachine(typeof(<IEPlayStage3>d__54))]
		private IEnumerator<float> IEPlayStage3(float duration)
		{
			return new <IEPlayStage3>d__54(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this,
				duration = duration
			};
		}

		private void SetBarByMineValue(float mineValue)
		{
			float num = Mathf.Clamp01((mineValue));
			((Item_Settle_Bar)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Bar)).SetBarValue((num), (1908845755 - num));
		}

		private void ApplyNewScoreForSettlement()
		{
			((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_1)).SetScore((newMineScore));
			((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_2)).SetScore((newEnemyScore));
		}

		private Item_Settle_Card GetScoringCard()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (newEnemyScore > oldEnemyScore)
					{
						num = 3;
						break;
					}
					return null;
				default:
					num = ((newMineScore <= oldMineScore) ? 1 : 2);
					break;
				case 3:
					return ((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_2;
				case 2:
					return ((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_1;
				}
			}
		}

		private void PlayResultAnimationByRoundOutcome()
		{
			int num = 4;
			ERoundOutcome eRoundOutcome = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((eRoundOutcome != (ERoundOutcome)2) ? 0 : 1);
					continue;
				case 2:
					((Animator)(((BattleAgainstEndingPanelBase)(this)).u_ComBattleAgainstEndingPanelAnimator)).Play((string)("UI_BattleAgainstEndingPanel_Hit_Blue"));
					return;
				case 1:
					((Animator)(((BattleAgainstEndingPanelBase)(this)).u_ComBattleAgainstEndingPanelAnimator)).Play((string)("UI_BattleAgainstEndingPanel_Hit_Red"));
					return;
				case 0:
					((Animator)(((BattleAgainstEndingPanelBase)(this)).u_ComBattleAgainstEndingPanelAnimator)).Play((string)("UI_BattleAgainstEndingPanel_Hit"));
					return;
				}
				((Animator)(((BattleAgainstEndingPanelBase)(this)).u_ComBattleAgainstEndingPanelAnimator)).speed = (1908845755);
				eRoundOutcome = roundOutcome;
				num = ((eRoundOutcome != (ERoundOutcome)(1)) ? 3 : 2);
			}
		}

		private void StartAllLoop()
		{
			((Animator)(((BattleAgainstEndingPanelBase)(this)).u_ComBattleAgainstEndingPanelAnimator)).speed = (1908845755);
			((Animator)(((BattleAgainstEndingPanelBase)(this)).u_ComBattleAgainstEndingPanelAnimator)).Play((string)(UIAnimNameDefine.Loop));
			((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_1)).StartLoop();
			((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_2)).StartLoop();
			((Item_Settle_Bar)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Bar)).StartLoop();
		}

		private void FreezeAllLoopKeepCurrentFrame()
		{
			((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_1)).FreezeLoopKeepCurrentFrame();
			((Item_Settle_Card)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_2)).FreezeLoopKeepCurrentFrame();
			((Item_Settle_Bar)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Bar)).FreezeLoopKeepCurrentFrame();
		}

		private float GetCurrentBarMineValue()
		{
			return ((Item_Settle_Bar)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Bar)).GetCurrentMineValue();
		}

		private void StopPhaseCoroutine()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					Timing.KillCoroutines((phaseCoroutineHandle));
					phaseCoroutineHandle = default;
					return;
				}
				if ((phaseCoroutineHandle) != (default))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void ResetState()
		{
			((BattleAgainstEndingPanel)(this)).StopAll();
			isNewScoreApplied = (byte)(0) != 0;
			settlementAnimationTask = null;
			isPaused = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			remainingDuration = 1913848805;
			pausedPhase = (EPhase)ExprUtility.Multiply((-1691519837), (0));
			stalemateBarValue = 1671585825;
			stalemateDir = 1;
			stage3PausedBarValue = 1671585825;
			stage3HasPausedBarValue = (byte)(0) != 0;
			((BattleAgainstEndingPanel)(this)).SetBarByMineValue((1671585825));
		}

		private void StopAll()
		{
			((BattleAgainstEndingPanel)(this)).StopPhaseCoroutine();
			((BattleAgainstEndingPanel)(this)).StopStalemateLoop();
			currentPhase = (EPhase)ExprUtility.Multiply((-1691519837), (0));
			currentPhaseStartTime = 1913848805;
			currentPhaseDuration = 1913848805;
		}

		private void OnCompletedCallback()
		{
			((BattleAgainstEndingPanel)(this)).StopAll();
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		private void OnBattleSettlementBrutal(Evt_OnBattleSettlementBrutal argv)
		{
			int num = 2;
			float num2 = default;
			int stage = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = Mathf.Max((755033775), (argv.Duration));
					Log.Info((string)(ZString.Format((string)("BattleAgainstEndingPanel OnBattleSettlementBrutal stage:{0} duration:{1}"), (argv.Stage), (num2))));
					stage = argv.Stage;
					num = ((stage != 2) ? 1 : 4);
					break;
				case 3:
					if (currentPhase != EPhase.None)
					{
						num = 0;
						break;
					}
					return;
				case 4:
					((BattleAgainstEndingPanel)(this)).StartStage2((num2));
					return;
				case 1:
					if (stage != 3)
					{
						return;
					}
					num = 5;
					break;
				default:
					if (argv.IsOpening)
					{
						return;
					}
					num = 3;
					break;
				case 5:
					((BattleAgainstEndingPanel)(this)).StartStage3((num2));
					return;
				}
			}
		}
	}
}
