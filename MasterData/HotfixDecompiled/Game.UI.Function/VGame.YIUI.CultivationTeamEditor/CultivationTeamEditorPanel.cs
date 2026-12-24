namespace VGame.YIUI.CultivationTeamEditor
{
	[PanelEvent]
	public sealed class CultivationTeamEditorPanel : CultivationTeamEditorPanelBase, IYIUIOpen<BattleTeamEditorPageData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitStrategyDetailsTips>d__64 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationTeamEditorPanel cultivationTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).MyStrategyDetailsTips != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 5:
							((ETTask)(eTTask)).GetResult();
							((Tips_StrategyDetails)(((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).MyStrategyDetailsTips)).FreshDate();
							((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).MyStrategyDetailsTips.OnTacticOrderChanged = cultivationTeamEditorPanel.OnOutOfBattleTacticOrderChanged;
							break;
						case 4:
							CultivationTeamEditorPanel.ApplyMyStrategyDetailsBlue((Tips_StrategyDetails)(((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).MyStrategyDetailsTips));
							eTTask = ((ETTask)(((Tips_StrategyDetails)(((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).MyStrategyDetailsTips)).Init((BoardData)(yIUI_BattleTeamEditorComponent.MyBoardData), (BattleBuildConf)(yIUI_BattleTeamEditorComponent.MyBattleConf), (TeamSaveData)(null), (0), (Action<Item_Tactic>)(new Action<Item_Tactic>(cultivationTeamEditorPanel.ApplyOutOfBattleMyTactic))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01a5;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a5;
						default:
							yIUI_BattleTeamEditorComponent = ((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).ViewComponent;
							if (yIUI_BattleTeamEditorComponent == null)
							{
								break;
							}
							num2 = 3;
							continue;
						case 3:
							if (yIUI_BattleTeamEditorComponent.MyBattleConf != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 6:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_01a5:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationTeamEditorPanel cultivationTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CommonTeamEditorBase)(((CultivationTeamEditorPanelBase)(cultivationTeamEditorPanel)).u_UICommonTeamEditor)).u_ComUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c9;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c9;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c9:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationTeamEditorPanel cultivationTeamEditorPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c3;
						default:
							eTTask = ((ETTask<bool>)(((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).OpenWithData((BattleTeamEditorPageData)(YIUI_CultivationTeamEditorComponentSystem.BuildPageData((YIUI_BattleTeamEditorComponent)(((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).ViewComponent)))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00c3;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00c3:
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
		private struct <OnOpen>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationTeamEditorPanel <>4__this;

			public BattleTeamEditorPageData pageData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationTeamEditorPanel cultivationTeamEditorPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).OpenWithData((BattleTeamEditorPageData)(pageData)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008d;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008d;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_008d:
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
		private struct <OnOpenTween>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationTeamEditorPanel cultivationTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 5);
					ETTask[] array6 = default;
					ETTask[] array5 = default;
					int num6 = default;
					ETTask eTTask3 = default;
					CommonTeamEditor commonTeamEditor = default;
					int num7 = default;
					ETTask eTTask = default;
					UIAnimationAdapter uIAnimationAdapter = default;
					int num8 = default;
					int num4 = default;
					ETTask[] array4 = default;
					ETTask[] array2 = default;
					while (true)
					{
						int num5;
						ETTask[] array;
						ETTask[] array3;
						int num3;
						ETTask eTTask2;
						switch (num2)
						{
						case 3:
						{
							ETTask[] array8 = array6;
							array5[num6] = eTTask3;
							array8[1] = CultivationTeamEditorPanel.PlayChildOpenShow((UIBase)(((CommonTeamEditor)(commonTeamEditor)).MySmallRole2), (num7));
							array8[2] = CultivationTeamEditorPanel.PlayChildOpenShow((UIBase)(((CommonTeamEditor)(commonTeamEditor)).MySmallRole3), (num7));
							array8[3] = CultivationTeamEditorPanel.PlayChildOpenShow((UIBase)(((CommonTeamEditor)(commonTeamEditor)).EnemySmallRole2), (num7));
							array8[4] = CultivationTeamEditorPanel.PlayChildOpenShow((UIBase)(((CommonTeamEditor)(commonTeamEditor)).EnemySmallRole3), (num7));
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array8)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01e3;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							num5 = 0;
							goto IL_02a8;
						default:
							commonTeamEditor = ((CultivationTeamEditorPanelBase)(cultivationTeamEditorPanel)).u_UICommonTeamEditor;
							uIAnimationAdapter = ((CommonTeamEditorBase)(commonTeamEditor)).u_ComUIAnimationAdapter;
							num2 = ((!(UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null)) ? 1 : 6);
							continue;
						case 0:
						{
							num7 = num8;
							ETTask[] array7 = new ETTask[5];
							int num9 = 0;
							if (!(UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num4 = num9;
								array4 = array7;
								array2 = array7;
								num2 = 9;
							}
							else
							{
								num4 = num9;
								array4 = array7;
								array2 = array7;
								num2 = 7;
							}
							continue;
						}
						case 9:
							array = array2;
							array3 = array4;
							num3 = num4;
							eTTask2 = ETTask.CompletedTask;
							goto IL_02da;
						case 6:
							num5 = ((UIAnimationAdapter)(uIAnimationAdapter)).GetPlayDelayFrame((UIAnimationAdapter.UIAnimEvent)(0), (ExprUtility.Multiply((-1691519837), (0))));
							goto IL_02a8;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e3;
						case 7:
							array = array2;
							array3 = array4;
							num3 = num4;
							eTTask2 = ((UIAnimationAdapter)(uIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (ExprUtility.Multiply((-1691519837), (0))));
							goto IL_02da;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_02da:
							eTTask3 = eTTask2;
							num6 = num3;
							array5 = array3;
							array6 = array;
							num2 = 3;
							continue;
							IL_02a8:
							num8 = num5;
							num2 = 0;
							continue;
							IL_01e3:
							num2 = 2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenWithData>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationTeamEditorPanel <>4__this;

			public BattleTeamEditorPageData pageData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationTeamEditorPanel cultivationTeamEditorPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 4 : 1);
					ETTask eTTask = default;
					CultivationTeamEditorPanel cultivationTeamEditorPanel2 = default;
					BattleTeamEditorPageData battleTeamEditorPageData = default;
					while (true)
					{
						CultivationTeamEditorPanel cultivationTeamEditorPanel3;
						BattleTeamEditorPageData battleTeamEditorPageData2;
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01eb;
						case 7:
							cultivationTeamEditorPanel2._pageData = battleTeamEditorPageData;
							cultivationTeamEditorPanel._strategyDetailsVisible = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(cultivationTeamEditorPanel)).u_UICommonTeamEditor)).Open((BattleTeamEditorPageData)(cultivationTeamEditorPanel._pageData));
							((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).ApplyCultivationVisual();
							eTTask = ((ETTask)(((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).InitStrategyDetailsTips())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01eb;
						case 3:
							cultivationTeamEditorPanel3 = cultivationTeamEditorPanel2;
							battleTeamEditorPageData2 = YIUI_CultivationTeamEditorComponentSystem.BuildPageData((YIUI_BattleTeamEditorComponent)(((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).ViewComponent));
							goto IL_0295;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f7;
						case 8:
							cultivationTeamEditorPanel3 = cultivationTeamEditorPanel;
							battleTeamEditorPageData2 = pageData;
							if (battleTeamEditorPageData2 == null)
							{
								battleTeamEditorPageData = battleTeamEditorPageData2;
								cultivationTeamEditorPanel2 = cultivationTeamEditorPanel3;
								num2 = 3;
								continue;
							}
							goto IL_0295;
						default:
							num2 = ((num != (1)) ? 8 : 9);
							continue;
						case 0:
							((ETTask)(eTTask)).GetResult();
							((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).InitExplosivePoint();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01f7;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0295:
							battleTeamEditorPageData = battleTeamEditorPageData2;
							cultivationTeamEditorPanel2 = cultivationTeamEditorPanel3;
							num2 = 7;
							continue;
							IL_01eb:
							num2 = 0;
							continue;
							IL_01f7:
							num2 = 6;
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
		private struct <ShowStrategyDetailsTips>d__65 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationTeamEditorPanel <>4__this;

			public bool isMine;

			private Tips_StrategyDetails <tips>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationTeamEditorPanel cultivationTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 4);
					bool flag = default;
					ETTask eTTask = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (isMine)
							{
								num2 = 12;
								continue;
							}
							goto IL_00b2;
						case 5:
							if (!isMine)
							{
								num2 = 14;
								continue;
							}
							goto IL_03a2;
						case 9:
							if (<tips>5__2 == null)
							{
								break;
							}
							num2 = 8;
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0253;
						case 6:
							((ETTask)(eTTask)).GetResult();
							<tips>5__2.OnTacticOrderChanged = cultivationTeamEditorPanel.OnOutOfBattleTacticOrderChanged;
							((Tips_StrategyDetails)(<tips>5__2)).EnableDragTips((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((Tips_StrategyDetails)(<tips>5__2)).EnableSplitLine((((byte)(1))) != 0);
							flag = (byte)(1) != 0;
							goto IL_03a2;
						case 10:
							((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).SetStrategyDetailsTipsDragInteractable((Tips_StrategyDetails)(<tips>5__2), ((isMine ? ((byte)1) : ((byte)0))) != 0);
							if (!flag)
							{
								break;
							}
							num2 = 1;
							continue;
						case 13:
						{
							EBattleIntelType unlock = yIUI_BattleTeamEditorComponent.EnemyUnlockStatus;
							BattleBuildConf enemyConf = yIUI_BattleTeamEditorComponent.EnemyBattleConf;
							eTTask = ((ETTask)(((Tips_StrategyDetails)(<tips>5__2)).Init((BoardData)(null), (BattleBuildConf)(enemyConf), (TeamSaveData)(null), (ExprUtility.Multiply((-1691519837), (0))), (Action<Item_Tactic>)((Action<Item_Tactic>)((Item_Tactic item) =>
							{
								int num3 = 2;
								int num6 = default;
								Item_Tactic item_Tactic3 = default;
								Item_Tactic item_Tactic = default;
								int num4 = default;
								while (true)
								{
									Item_Tactic item_Tactic2;
									int num5;
									switch (num3)
									{
									default:
										((Item_RefCardIcon_3)(((Item_TacticBase)(item)).u_UIIcon)).EnableLabel((((byte)(0))) != 0);
										num6 = CultivationTeamEditorPanel.GetEnemyTacticSlotIndex((BattleBuildConf)(enemyConf), (item.tacticData));
										if (num6 >= ExprUtility.Multiply((-1691519837), (0)))
										{
											item_Tactic3 = item;
											num3 = 0;
										}
										else
										{
											item_Tactic3 = item;
											num3 = 1;
										}
										break;
									case 0:
										item_Tactic2 = item_Tactic3;
										num5 = (((DungeonComponentSystem.IsEnemyStrategySlotVisibleByIntel((EBattleIntelType)((int)unlock), (num6)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
										goto IL_00d0;
									case 1:
										item_Tactic2 = item_Tactic3;
										num5 = ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_00d0;
									case 3:
										{
											((Item_Tactic)(item_Tactic)).EnableMask((((byte)num4)) != 0);
											((GameObject)(item.OwnerGameObject)).SetActive((((byte)(1))) != 0);
											return;
										}
										IL_00d0:
										num4 = num5;
										item_Tactic = item_Tactic2;
										num3 = 3;
										break;
									}
								}
							}))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0247;
						}
						case 11:
							((ETTask)(eTTask)).GetResult();
							<tips>5__2.OnTacticOrderChanged = null;
							((Tips_StrategyDetails)(<tips>5__2)).EnableDragTips((((byte)(0))) != 0);
							flag = (byte)(1) != 0;
							goto IL_03a2;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							yIUI_BattleTeamEditorComponent = ((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).ViewComponent;
							<tips>5__2 = ((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).GetStrategyDetailsTips(((isMine ? ((byte)1) : ((byte)0))) != 0);
							if (yIUI_BattleTeamEditorComponent == null)
							{
								break;
							}
							num2 = 9;
							continue;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0247;
						case 12:
							if (yIUI_BattleTeamEditorComponent.MyBattleConf != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_00b2;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 16);
							continue;
						case 15:
							CultivationTeamEditorPanel.ApplyMyStrategyDetailsBlue((Tips_StrategyDetails)(<tips>5__2));
							eTTask = ((ETTask)(((Tips_StrategyDetails)(<tips>5__2)).Init((BoardData)(yIUI_BattleTeamEditorComponent.MyBoardData), (BattleBuildConf)(yIUI_BattleTeamEditorComponent.MyBattleConf), (TeamSaveData)(null), (0), (Action<Item_Tactic>)(new Action<Item_Tactic>(cultivationTeamEditorPanel.ApplyOutOfBattleMyTactic))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0253;
						case 14:
							if (yIUI_BattleTeamEditorComponent.EnemyBattleConf != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_03a2;
						case 1:
							{
								((Tips_StrategyDetails)(<tips>5__2)).FreshDate();
								((CultivationTeamEditorPanel)(cultivationTeamEditorPanel)).SetStrategyDetailsTipsDragInteractable((Tips_StrategyDetails)(<tips>5__2), ((isMine ? ((byte)1) : ((byte)0))) != 0);
								cultivationTeamEditorPanel._strategyDetailsVisible = (byte)(1) != 0;
								cultivationTeamEditorPanel._strategyDetailsIsMine = isMine;
								((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(cultivationTeamEditorPanel)).u_UICommonTeamEditor)).ShowStrategyDetails(((isMine ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							IL_0253:
							num2 = 6;
							continue;
							IL_00b2:
							num2 = 5;
							continue;
							IL_0247:
							num2 = 11;
							continue;
							IL_03a2:
							num2 = 10;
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
					<tips>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<tips>5__2 = null;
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

		private string helpText = "";

		private BattleTeamEditorPageData _pageData;

		private bool _strategyDetailsVisible;

		private bool _strategyDetailsIsMine;

		private BattleTeamEditorPanelController _controller
		{
			get
			{
				int num = 0;
				CommonTeamEditor commonTeamEditor = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return null;
					case 1:
						return ((CommonTeamEditor)(commonTeamEditor)).Controller;
					}
					CommonTeamEditor commonTeamEditor2 = ((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor;
					if (commonTeamEditor2 == null)
					{
						commonTeamEditor = commonTeamEditor2;
						num = 2;
					}
					else
					{
						commonTeamEditor = commonTeamEditor2;
						num = 1;
					}
				}
			}
		}

		private Item_Role_Big u_UILeft_Node_1 => ((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MyBigRole;

		private Item_Role_Small u_UILeft_Node_2 => ((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MySmallRole2;

		private Item_Role_Small u_UILeft_Node_3 => ((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MySmallRole3;

		private Item_Role_Big u_UIRight_Node_1 => ((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemyBigRole;

		private Item_Role_Small u_UIRight_Node_2 => ((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemySmallRole2;

		private Item_Role_Small u_UIRight_Node_3 => ((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemySmallRole3;

		private TextMeshProUGUI u_ComTxt_Round_NumTextMeshProUGUI => ((CommonTeamEditorBase)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_Round_NumTextMeshProUGUI;

		private TextMeshProUGUI u_ComTxt_ExplosivePoint_1TextMeshProUGUI => ((CommonTeamEditorBase)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI;

		private Image u_ComImg_Explosive_IconImage => ((CommonTeamEditorBase)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComImg_Explosive_IconImage;

		private TextMeshProUGUI u_ComTxt_Explosive_DetailTextMeshProUGUI => ((CommonTeamEditorBase)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_Explosive_DetailTextMeshProUGUI;

		private UIStateBinder u_ComTitleUIStateBinder => ((CommonTeamEditorBase)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTitleUIStateBinder;

		private RectTransform u_ComNode_TipRectTransform => ((CommonTeamEditorBase)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComNode_TipRectTransform;

		private Tips_StrategyDetails MyStrategyDetailsTips => ((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MyStrategyDetailsTips;

		private Tips_StrategyDetails EnemyStrategyDetailsTips => ((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemyStrategyDetailsTips;

		private YIUI_BattleTeamEditorComponent ViewComponent => ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleTeamEditorComponent>();

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((CultivationTeamEditorPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("Character");
			lstRes.Add("Skill");
			lstRes.Add("VGameUI/BoardEditorPanel/Prefabs/Item_Tactic.prefab");
			lstRes.Add("VGameUI/BoardEditorPanel/Prefabs/Item_FeatureDesc.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ExplosivePoint.prefab");
		}

		protected override void Initialize()
		{
			int num = 0;
			CultivationTeamEditorPanel cultivationTeamEditorPanel5 = default;
			cfg.common.Text text = default;
			CultivationTeamEditorPanel cultivationTeamEditorPanel3 = default;
			object obj3 = default;
			object obj = default;
			CultivationTeamEditorPanel cultivationTeamEditorPanel = default;
			while (true)
			{
				CultivationTeamEditorPanel cultivationTeamEditorPanel4;
				object obj4;
				CultivationTeamEditorPanel cultivationTeamEditorPanel2;
				object obj2;
				switch (num)
				{
				case 4:
					cultivationTeamEditorPanel4 = cultivationTeamEditorPanel5;
					obj4 = ((cfg.common.Text)(text)).Zh;
					goto IL_01b0;
				case 3:
					cultivationTeamEditorPanel4 = cultivationTeamEditorPanel5;
					obj4 = null;
					goto IL_01b0;
				case 2:
					cultivationTeamEditorPanel2 = cultivationTeamEditorPanel3;
					obj2 = obj3;
					if (obj2 == null)
					{
						obj = obj2;
						cultivationTeamEditorPanel = cultivationTeamEditorPanel2;
						num = 1;
						continue;
					}
					goto IL_01cd;
				case 1:
					cultivationTeamEditorPanel2 = cultivationTeamEditorPanel;
					obj2 = string.Empty;
					goto IL_01cd;
				case 5:
					{
						cultivationTeamEditorPanel.helpText = (string)obj;
						return;
					}
					IL_01cd:
					obj = obj2;
					cultivationTeamEditorPanel = cultivationTeamEditorPanel2;
					num = 5;
					continue;
					IL_01b0:
					obj3 = obj4;
					cultivationTeamEditorPanel3 = cultivationTeamEditorPanel4;
					num = 2;
					continue;
				}
				((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).Bind((IBattleTeamEditorDataSource)(new BattleTeamEditorDataSource(((CultivationTeamEditorPanel)(this)).ViewComponent)));
				((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnCloseRequested = () =>
				{
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
				};
				((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnDataChanged = () =>
				{
					YIUI_CultivationTeamEditorComponentSystem.SaveOutOfBattleTeamData((YIUI_BattleTeamEditorComponent)(((CultivationTeamEditorPanel)(this)).ViewComponent));
					((CultivationTeamEditorPanel)(this)).RefreshFromComponent();
				};
				((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnStrategyDetailsRequested = (bool isMine) =>
				{
					((ETTask)(((CultivationTeamEditorPanel)(this)).ShowStrategyDetailsTips(((isMine ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
				};
				((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnStrategyDetailsClosed = () =>
				{
					_strategyDetailsVisible = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				};
				((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnHelpClicked = OnEventBtn_HelpAction;
				((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnMyTeamDetailClicked = OnEventBtn_MyTeamDetailAction;
				((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnEnemyTeamDetailClicked = OnEventBtn_EnemyTeamDetailAction;
				((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnTacticalAdjustmentClicked = () =>
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30063), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							if (((CultivationTeamEditorPanel)(this))._controller == null)
							{
								return;
							}
							break;
						case 1:
							((BattleTeamEditorFlow)(((BattleTeamEditorPanelController)(((CultivationTeamEditorPanel)(this))._controller)).Flow)).DoClose((((byte)(1))) != 0);
							return;
						}
						num2 = 1;
					}
				};
				cfg.common.Text text2 = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((300063));
				if (text2 == null)
				{
					text = text2;
					cultivationTeamEditorPanel5 = this;
					num = 3;
				}
				else
				{
					text = text2;
					cultivationTeamEditorPanel5 = this;
					num = 4;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent3)).RegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(OnTeamSortChange)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 4;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent4 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent4;
						num = 4;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent4;
						num = 3;
					}
					break;
				}
				case 4:
					num = 5;
					break;
				case 5:
				{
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
					break;
				}
				case 2:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_FreashTactic>)(new Action<Evt_FreashTactic>(OnFreashTactic)), (((byte)(0))) != 0);
					return;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((EventDispatcherComponent)(eventDispatcherComponent3)).UnRegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(OnTeamSortChange)));
					goto case 0;
				case 0:
					num = 3;
					break;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent4 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent4;
						num = 0;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent4;
						num = 5;
					}
					break;
				}
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					break;
				}
				case 1:
					return;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_FreashTactic>)(new Action<Evt_FreashTactic>(OnFreashTactic)));
					return;
				}
			}
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__42))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__43))]
		public unsafe ETTask<bool> OnOpen(BattleTeamEditorPageData pageData)
		{
			<OnOpen>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.pageData = pageData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenWithData>d__44))]
		private unsafe ETTask<bool> OpenWithData(BattleTeamEditorPageData pageData)
		{
			<OpenWithData>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.pageData = pageData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__45))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static ETTask PlayChildOpenShow(UIBase child, int parentDelay)
		{
			object obj = child?.OwnerGameObject;
						goto __obf_state_707_default;
			__obf_state_707_0:
				return ETTask.CompletedTask;
			__obf_state_707_default:
				if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
				{
					goto __obf_state_707_1;
				}
				goto IL_0062;
			__obf_state_707_1:
				if (((GameObject)(child.OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_707_2;
				}
				goto IL_0062;
			__obf_state_707_2:
				{
					return ((UIBase)(child)).PlayAllAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (parentDelay));
				}
			IL_0062:
				goto __obf_state_707_0;


		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			_strategyDetailsVisible = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).HideStrategyDetails();
			((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComW_NotObtainedRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((CultivationTeamEditorPanel)(this)).RecaptureBlur();
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__48))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RecaptureBlur()
		{
			UIBlur uIBlur = default;
						goto __obf_state_708_default;
			__obf_state_708_1:
				uIBlur = ((GameObject)(OwnerGameObject)).GetComponentInChildren<UIBlur>((((byte)(1))) != 0);
				if ((UnityEngine.Object)(uIBlur) != (UnityEngine.Object)(null))
				{
					goto __obf_state_708_0;
				}
				return;
			__obf_state_708_0:
				((UIBlur)(uIBlur)).RecaptureScene();
				return;
			__obf_state_708_default:
				if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_708_1;


		}

		protected override void OnEventBtn_HelpAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(((CultivationTeamEditorPanel)(this)).u_ComNode_TipRectTransform), (string)(helpText), (string)(""), (EWindowOpenOption)(0)))).Coroutine();
		}

		protected override void OnEventBtn_MyTeamDetailAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TeamInfoDetailPanel, int, int>((0), (0), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected override void OnEventBtn_EnemyTeamDetailAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TeamInfoDetailPanel, int, int>((1), (ExprUtility.Multiply((-1691519837), (0))), (EWindowOpenOption)(0)))).Coroutine();
		}

		protected override void OnEventBtn_StrategyDetailsAction()
		{
			((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).HideStrategyDetails();
		}

		private void OnFreashTactic(Evt_FreashTactic evt)
		{
			((CultivationTeamEditorPanel)(this)).RefreshFromComponent();
		}

		private void OnTeamSortChange(Evt_TeamSortChange evt)
		{
			((CultivationTeamEditorPanel)(this)).RefreshFromComponent();
		}

		private void RefreshFromComponent()
		{
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
						goto __obf_state_709_default;
			__obf_state_709_2:
				((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).RefreshContextData();
				((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).RefreshExplosivePoint();
				_pageData = YIUI_CultivationTeamEditorComponentSystem.ApplyOutOfBattleView((BattleTeamEditorPageData)(((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).ToPageData()), (YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent));
				((CommonTeamEditor)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).Refresh((BattleTeamEditorPageData)(_pageData));
				((CultivationTeamEditorPanel)(this)).ApplyCultivationVisual();
				((CultivationTeamEditorPanel)(this)).UpdateExplosivePoint((_pageData.ExplosiveSfID), (_pageData.NextRound));
				if (_strategyDetailsVisible)
				{
					goto __obf_state_709_1;
				}
				return;
			__obf_state_709_default:
				yIUI_BattleTeamEditorComponent = ((CultivationTeamEditorPanel)(this)).ViewComponent;
				if (yIUI_BattleTeamEditorComponent != null)
				{
					goto __obf_state_709_2;
				}
				return;
			__obf_state_709_1:
				((ETTask)(((CultivationTeamEditorPanel)(this)).ShowStrategyDetailsTips(((_strategyDetailsIsMine ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
				return;


		}

		private void ApplyCultivationVisual()
		{
			int num = 9;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					num2 = (_pageData.EnemyTeam.ShowNotObtainedBar ? 1 : 0);
					goto IL_0305;
				default:
					if (_pageData != null)
					{
						num = 1;
						break;
					}
					return;
				case 4:
					CultivationTeamEditorPanel.ApplyRoleVisual((Item_Role_Big)(((CultivationTeamEditorPanel)(this)).u_UIRight_Node_1), (BattleTeamEditorRoleData)(CultivationTeamEditorPanel.GetRole((BattleTeamEditorTeamData)(_pageData.EnemyTeam), (0))));
					CultivationTeamEditorPanel.ApplyRoleVisual((Item_Role_Small)(((CultivationTeamEditorPanel)(this)).u_UIRight_Node_2), (BattleTeamEditorRoleData)(CultivationTeamEditorPanel.GetRole((BattleTeamEditorTeamData)(_pageData.EnemyTeam), (1))));
					CultivationTeamEditorPanel.ApplyRoleVisual((Item_Role_Small)(((CultivationTeamEditorPanel)(this)).u_UIRight_Node_3), (BattleTeamEditorRoleData)(CultivationTeamEditorPanel.GetRole((BattleTeamEditorTeamData)(_pageData.EnemyTeam), (2))));
					return;
				case 2:
					if ((UnityEngine.Object)(((CommonTeamEditorBase)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComW_TeamRightRectTransform) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_02ef;
				case 7:
					CultivationTeamEditorPanel.ApplyRoleVisual((Item_Role_Big)(((CultivationTeamEditorPanel)(this)).u_UILeft_Node_1), (BattleTeamEditorRoleData)(CultivationTeamEditorPanel.GetRole((BattleTeamEditorTeamData)(_pageData.MyTeam), (0))));
					CultivationTeamEditorPanel.ApplyRoleVisual((Item_Role_Small)(((CultivationTeamEditorPanel)(this)).u_UILeft_Node_2), (BattleTeamEditorRoleData)(CultivationTeamEditorPanel.GetRole((BattleTeamEditorTeamData)(_pageData.MyTeam), (ExprUtility.Xor((-2097817526), (-2097817525))))));
					CultivationTeamEditorPanel.ApplyRoleVisual((Item_Role_Small)(((CultivationTeamEditorPanel)(this)).u_UILeft_Node_3), (BattleTeamEditorRoleData)(CultivationTeamEditorPanel.GetRole((BattleTeamEditorTeamData)(_pageData.MyTeam), (2))));
					if (!flag)
					{
						num = 4;
						break;
					}
					return;
				case 10:
					((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComW_TeamRightRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_02ef;
				case 0:
					num = ((_pageData.EnemyTeam == null) ? 5 : 8);
					break;
				case 3:
					((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComW_NotObtainedRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0067;
				case 1:
					if (((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor != null)
					{
						num = 0;
						break;
					}
					return;
				case 6:
					flag = (byte)num3 != 0;
					if ((UnityEngine.Object)(((CommonTeamEditorBase)(((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComW_NotObtainedRectTransform) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0067;
				case 5:
					{
						num2 = 0;
						goto IL_0305;
					}
					IL_02ef:
					num = 7;
					break;
					IL_0067:
					num = 2;
					break;
					IL_0305:
					num3 = num2;
					num = 6;
					break;
				}
			}
		}

		private static BattleTeamEditorRoleData GetRole(BattleTeamEditorTeamData team, int index)
		{
			if (team != null)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (index >= 0)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						if (index < team.Roles.Count)
						{
							num = 0;
							continue;
						}
						break;
					case 0:
						return team.Roles[index];
					}
					break;
				}
			}
			return null;
		}

		private static void ApplyRoleVisual(Item_Role_Big item, BattleTeamEditorRoleData role)
		{
			if (item == null || role == null)
			{
				return;
			}
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					((GameObject)(((UnityEngine.Component)(((Item_Role_BigBase)(item)).u_ComBtn_InfoDetailRectTransform)).gameObject)).SetActive(((role.IsUnlocked ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 1:
					if (!role.IsMine)
					{
						num = 2;
						break;
					}
					return;
				case 5:
					((Item_Role_Big)(item)).SetHideState((string)(role.Index.ToString()));
					((GameObject)(((UnityEngine.Component)(((Item_Role_BigBase)(item)).u_ComBtn_InfoDetailRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					if ((UnityEngine.Object)(((Item_Role_BigBase)(item)).u_ComFloatDragItem) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					((Item_Role_BigBase)(item)).u_ComFloatDragItem.bCanDrag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if ((UnityEngine.Object)(((Item_Role_BigBase)(item)).u_ComFloatDragItem.curSlot) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					((Item_Role_BigBase)(item)).u_ComFloatDragItem.curSlot.bCanReleaseItem = (byte)(0) != 0;
					return;
				default:
					((GameObject)(item.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					num = ((!role.IsEmpty) ? 1 : 5);
					break;
				}
			}
		}

		private static void ApplyRoleVisual(Item_Role_Small item, BattleTeamEditorRoleData role)
		{
			if (item == null || role == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!role.IsMine)
					{
						num = 2;
						break;
					}
					return;
				case 0:
					((Item_Role_Small)(item)).SetHideState((string)(role.Index.ToString()));
					((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(item)).u_ComBtn_InfoDetailRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(item)).u_ComBtn_InfoDetailRectTransform)).gameObject)).SetActive(((role.IsUnlocked ? ((byte)1) : ((byte)0))) != 0);
					return;
				default:
					((GameObject)(item.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = (role.IsEmpty ? 0 : 3);
					break;
				}
			}
		}

		private void InitExplosivePoint()
		{
			int explosiveSfID = _pageData.ExplosiveSfID;
			int nextRound = _pageData.NextRound;
			((CultivationTeamEditorPanel)(this)).UpdateExplosivePoint((explosiveSfID), (nextRound));
		}

		private void UpdateExplosivePoint(int sfID, int nextRound)
		{
			int num = 1;
			PassiveSkill passiveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((ETTask)(((Image)(((CultivationTeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(passiveSkill)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_01e9;
				case 4:
					((UIStateBinder)(((CultivationTeamEditorPanel)(this)).u_ComTitleUIStateBinder)).ApplyState((0));
					return;
				default:
					((TMP_Text)(((CultivationTeamEditorPanel)(this)).u_ComTxt_Round_NumTextMeshProUGUI)).SetText((string)(nextRound.ToString()), (((byte)(1))) != 0);
					num = ((sfID == 0) ? 2 : 5);
					break;
				case 3:
					((TMP_Text)(((CultivationTeamEditorPanel)(this)).u_ComTxt_Explosive_DetailTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(((PassiveSkill)(passiveSkill)).Desc), (((byte)(1))) != 0);
					((UIStateBinder)(((CultivationTeamEditorPanel)(this)).u_ComTitleUIStateBinder)).ApplyState((1));
					return;
				case 0:
				{
					((TMP_Text)(((CultivationTeamEditorPanel)(this)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI)).SetText((string)(((PassiveSkill)(passiveSkill)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					bool flag = (string.IsNullOrEmpty(((PassiveSkill)(passiveSkill)).Icon) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(((CultivationTeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 6;
						break;
					}
					goto IL_01e9;
				}
				case 5:
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((sfID), (1));
					num = ((passiveSkill == null) ? 4 : 0);
					break;
				case 2:
					{
						((UIStateBinder)(((CultivationTeamEditorPanel)(this)).u_ComTitleUIStateBinder)).ApplyState((0));
						return;
					}
					IL_01e9:
					num = 3;
					break;
				}
			}
		}

		private Tips_StrategyDetails GetStrategyDetailsTips(bool isMine)
		{
			return (isMine ? 0 : 1) switch
			{
				0 => ((CultivationTeamEditorPanel)(this)).MyStrategyDetailsTips, 
				_ => ((CultivationTeamEditorPanel)(this)).EnemyStrategyDetailsTips, 
			};
		}

		[AsyncStateMachine(typeof(<InitStrategyDetailsTips>d__64))]
		private unsafe ETTask InitStrategyDetailsTips()
		{
			<InitStrategyDetailsTips>d__64 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowStrategyDetailsTips>d__65))]
		private unsafe ETTask ShowStrategyDetailsTips(bool isMine)
		{
			<ShowStrategyDetailsTips>d__65 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.isMine = isMine;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static int GetEnemyTacticSlotIndex(BattleBuildConf battleConf, TacticInfo tacticData)
		{
			if (battleConf != null)
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (battleConf.BackUpTactic != null)
						{
							num = 4;
							continue;
						}
						goto IL_0195;
					case 8:
						if (battleConf.Tactic[num2].idx == tacticData.idx)
						{
							return num2;
						}
						num = 3;
						continue;
					case 9:
						if (num2 >= 3)
						{
							goto IL_0121;
						}
						num = 8;
						continue;
					case 4:
						if (battleConf.BackUpTactic.Count > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 6;
							continue;
						}
						goto IL_0195;
					case 0:
						if (num2 < battleConf.Tactic.Count)
						{
							num = 9;
							continue;
						}
						goto IL_0121;
					case 7:
						num2 = 0;
						goto IL_0116;
					case 3:
						num2 += 1;
						goto IL_0116;
					case 6:
						if (battleConf.BackUpTactic[0].idx == tacticData.idx)
						{
							return 3;
						}
						goto IL_0195;
					case 5:
						{
							if (battleConf.Tactic != null)
							{
								num = 7;
								continue;
							}
							goto IL_0121;
						}
						IL_0121:
						num = 2;
						continue;
						IL_0195:
						return -1;
						IL_0116:
						num = 0;
						continue;
					}
					if (tacticData.idx >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						continue;
					}
					break;
				}
			}
			return -1;
		}

		private static void ApplyMyStrategyDetailsBlue(Tips_StrategyDetails tips)
		{
			if (tips != null)
			{
				switch (0)
				{
				}
				((Tips_StrategyDetailsBase)(tips)).ApplyStateFlip((Tips_StrategyDetailsBase.EFlip)(0));
			}
		}

		private static void ApplyMyTacticBlue(Item_Tactic item)
		{
			if (item != null)
			{
				switch (0)
				{
				}
				((Item_TacticBase)(item)).ApplyStateFlip((Item_TacticBase.EFlip)(0));
			}
		}

		private unsafe void ApplyOutOfBattleMyTactic(Item_Tactic item)
		{
			int num = 6;
			TacticInfo tacticInfo = default;
			bool flag = default;
			int num3 = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					num2 = ((item.tacticData.idx == tacticInfo.idx) ? 1 : 0);
					goto IL_00de;
				default:
					CultivationTeamEditorPanel.ApplyMyTacticBlue((Item_Tactic)(item));
					if (item == null)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					flag = (byte)num3 != 0;
					goto IL_008a;
				case 3:
					num = (((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).TryGetOutOfBattleRecommendedTactic((BattleTeamEditorPageData)(_pageData), out tacticInfo) ? 2 : 5);
					break;
				case 4:
					yIUI_BattleTeamEditorComponent = ((CultivationTeamEditorPanel)(this)).ViewComponent;
					flag = (byte)(0) != 0;
					if (yIUI_BattleTeamEditorComponent != null)
					{
						num = 3;
						break;
					}
					goto IL_008a;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00de;
				case 0:
					{
						((Item_RefCardIcon_3)(((Item_TacticBase)(item)).u_UIIcon)).EnableLabel(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00de:
					num3 = num2;
					num = 1;
					break;
					IL_008a:
					num = 0;
					break;
				}
			}
		}

		private void OnOutOfBattleTacticOrderChanged()
		{
			int num = 2;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).CommitMyTeamData())
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					YIUI_CultivationTeamEditorComponentSystem.SaveOutOfBattleTeamData((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent));
					((CultivationTeamEditorPanel)(this)).RefreshFromComponent();
					return;
				}
				yIUI_BattleTeamEditorComponent = ((CultivationTeamEditorPanel)(this)).ViewComponent;
				if (yIUI_BattleTeamEditorComponent != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void SetStrategyDetailsTipsDragInteractable(Tips_StrategyDetails tips, bool interactable)
		{
			if (tips == null)
			{
				return;
			}
			DragItemSlot dragItemSlot = default;
			int num2 = default;
			DragItemSlot[] array = default;
						goto __obf_state_710_default;
			__obf_state_710_4:
				dragItemSlot.bCanReleaseItem = interactable;
				if ((UnityEngine.Object)(dragItemSlot.curItem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_710_5;
				}
				goto IL_00da;
			__obf_state_710_3:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_710_0;
			__obf_state_710_5:
				{
					bool flag = ((UIStateBinder)(((Item_TacticBase)(YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(dragItemSlot.curItem)).gameObject)))).u_ComIIntelligence)).CurrentState == ExprUtility.Multiply((-1691519837), (0));
					dragItemSlot.curItem.bCanDrag = interactable;
					dragItemSlot.curItem.bCanPress = flag;
					((Behaviour)(dragItemSlot.curItem)).enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					goto IL_00da;
				}
			__obf_state_710_2:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_011f;
			__obf_state_710_0:
				dragItemSlot = array[num2];
				if (!(UnityEngine.Object)(dragItemSlot) == (UnityEngine.Object)(null))
				{
					goto __obf_state_710_4;
				}
				goto IL_00da;
			__obf_state_710_default:
				{
					array = ((Tips_StrategyDetails)(tips)).GetTacticSlots();
					num2 = 0;
					goto IL_011f;
				}
			IL_011f:
				goto __obf_state_710_3;
			IL_00da:
				goto __obf_state_710_2;


		}
	}
}
