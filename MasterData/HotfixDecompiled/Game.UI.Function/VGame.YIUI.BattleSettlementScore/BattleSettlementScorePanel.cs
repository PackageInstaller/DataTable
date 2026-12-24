namespace VGame.YIUI.BattleSettlementScore
{
	[PanelEvent]
	public sealed class BattleSettlementScorePanel : BattleSettlementScorePanelBase, IYIUIOpen<BattleSettlementData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementScorePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementScorePanel battleSettlementScorePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					Animator animator2 = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if ((UnityEngine.Object)(battleSettlementScorePanel.sceneCharacterManager))
							{
								num2 = 4;
								continue;
							}
							goto case 3;
						case 2:
							((ETTask)(((Animator)(animator2)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).Coroutine();
							goto case 3;
						case 3:
							num2 = 6;
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a0;
						case 6:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((BattleSettlementScorePanelBase)(battleSettlementScorePanel)).u_ComBattleSettlementScorePanelUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00a0;
						case 4:
						{
							((ETTask)(((SceneCharacterManager)(battleSettlementScorePanel.sceneCharacterManager)).PlayExitAnimation())).Coroutine();
							Animator animator = ((SceneCharacterManager)(battleSettlementScorePanel.sceneCharacterManager)).GetAnimator(((battleSettlementScorePanel._data.isWin ? ((byte)1) : ((byte)0))) != 0);
							if ((object)animator == null)
							{
								animator2 = animator;
								num2 = 3;
							}
							else
							{
								animator2 = animator;
								num2 = 2;
							}
							continue;
						}
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a0:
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
		private struct <OnEventCloseAction>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementScorePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementScorePanel battleSettlementScorePanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 0, 
						2 => 4, 
						1 => 3, 
						_ => 11, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
						{
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30166), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_BattleSettlementScorePanelClose evt_BattleSettlementScorePanelClose = new Evt_BattleSettlementScorePanelClose
							{
								ViewData = battleSettlementScorePanel._viewData
							};
							TraceRt.ViewEnter((431664164));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_BattleSettlementScorePanelClose));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0311;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b4;
						case 12:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							((ETTask)(eTTask)).GetResult();
							break;
						case 2:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011c;
						case 5:
							eTTask = ((ETTask)(((BasePanel)(battleSettlementScorePanel)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_02b4;
						default:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30052), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							if (!(Time.unscaledTime < battleSettlementScorePanel._clickReadyTime))
							{
								num2 = 6;
								continue;
							}
							break;
						case 6:
							num2 = (battleSettlementScorePanel._viewData.IsPreview ? 5 : 9);
							continue;
						case 1:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((BasePanel)(battleSettlementScorePanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_011c;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0311;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_02b4:
							num2 = 10;
							continue;
							IL_0311:
							num2 = 1;
							continue;
							IL_011c:
							num2 = 8;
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
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleSettlementData viewData;

			public BattleSettlementScorePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementScorePanel battleSettlementScorePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (!BattleSettleSceneHelper.IsCurrentScoreScene((viewData)))
							{
								num2 = 4;
								continue;
							}
							goto IL_0145;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							battleSettlementScorePanel._viewData = viewData;
							battleSettlementScorePanel._clickReadyTime = Time.unscaledTime + 1671585825;
							battleSettlementScorePanel._data = BattleSettlementScoreHelper.GetBattleSettlementScoreData((BattleSettleData)(viewData.SettleData));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0190;
						default:
							if (!viewData.IsPreview)
							{
								num2 = 6;
								continue;
							}
							goto IL_0145;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0190;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((BattleSettlementScorePanel)(battleSettlementScorePanel)).UpdateCharacter();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0145:
							num2 = 2;
							continue;
							IL_0190:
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
		private struct <OnOpenTween>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementScorePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementScorePanel battleSettlementScorePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 7);
					Animator animator2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
						{
							((ETTask)(((SceneCharacterManager)(battleSettlementScorePanel.sceneCharacterManager)).PlayEnterAnimation())).Coroutine();
							Animator animator = ((SceneCharacterManager)(battleSettlementScorePanel.sceneCharacterManager)).GetAnimator(((battleSettlementScorePanel._data.isWin ? ((byte)1) : ((byte)0))) != 0);
							if ((object)animator == null)
							{
								animator2 = animator;
								num2 = 2;
							}
							else
							{
								animator2 = animator;
								num2 = 4;
							}
							continue;
						}
						case 2:
							num2 = 5;
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((ETTask)(((Animator)(animator2)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
							goto case 2;
						default:
							battleSettlementScorePanel.sceneCharacterManager = BattleSettleSceneHelper.GetPreparedScoreScene((battleSettlementScorePanel._viewData));
							if ((UnityEngine.Object)(battleSettlementScorePanel.sceneCharacterManager))
							{
								num2 = 3;
								continue;
							}
							goto case 2;
						case 5:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((BattleSettlementScorePanelBase)(battleSettlementScorePanel)).u_ComBattleSettlementScorePanelUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006c;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006c;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_006c:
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

		private BattleSettlementData _viewData;

		private BattleSettlementScoreData _data;

		private const float ClickResponseDelay = 0.5f;

		private float _clickReadyTime;

		private const int Play_ui_battle_common_click = 30052;

		private const int Play_ui_battlepost_skilldetail_enter = 30166;

		private SceneCharacterManager sceneCharacterManager;

		private bool _detailsExpanded = (byte)(1) != 0;

		protected override void Initialize()
		{
			((BattleSettlementScorePanel)(this)).InitConditionComponents();
			((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Battle_CommonSmallBase)(((BattleSettlementScorePanelBase)(this)).u_UIBtn_Battle_CommonSmall)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(ToggleDetails)));
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30132), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__10))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__11))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(BattleSettlementData viewData)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.viewData = viewData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnDisable()
		{
						goto __obf_state_1000_default;
			__obf_state_1000_0:
				((SceneCharacterManager)(sceneCharacterManager)).StopEnterAnimation();
				goto IL_0034;
			__obf_state_1000_default:
				if ((UnityEngine.Object)(sceneCharacterManager))
				{
					goto __obf_state_1000_0;
				}
				goto IL_0034;
			__obf_state_1000_2:
				{
					sceneCharacterManager = null;
					return;
				}
			IL_0034:
				goto __obf_state_1000_2;


		}

		protected override void OnDestroy()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Battle_CommonSmallBase)(((BattleSettlementScorePanelBase)(this)).u_UIBtn_Battle_CommonSmall)).u_ComClickUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(ToggleDetails)));
		}

		[AsyncStateMachine(typeof(<OnEventCloseAction>d__15))]
		protected unsafe override ETTask OnEventCloseAction()
		{
			<OnEventCloseAction>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ToggleDetails()
		{
			switch (0)
			{
			default:
			{
				_detailsExpanded = (_detailsExpanded ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				List<BattleSettlementScoreCharacter>.Enumerator enumerator = ((BattleSettlementScorePanelBase)(this)).BattleSettlementScoreCharacterList.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_0093:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0055;
							}
							((BattleSettlementScoreCharacter)(enumerator.Current)).SetDetailsExpanded(((_detailsExpanded ? ((byte)1) : ((byte)0))) != 0);
							goto IL_0093;
							continue;
							end_IL_0055:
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
				num = 3;
				Btn_Battle_CommonSmall btn_Battle_CommonSmall3 = default;
				Btn_Battle_CommonSmall btn_Battle_CommonSmall = default;
				object obj = default;
				while (true)
				{
					Btn_Battle_CommonSmall btn_Battle_CommonSmall2;
					string text;
					switch (num)
					{
					case 2:
						btn_Battle_CommonSmall2 = btn_Battle_CommonSmall3;
						text = "打开详情";
						goto IL_0122;
					case 1:
						btn_Battle_CommonSmall2 = btn_Battle_CommonSmall3;
						text = "关闭详情";
						goto IL_0122;
					case 0:
						{
							((Btn_Battle_CommonSmall)(btn_Battle_CommonSmall)).SetText((string)(obj));
							return;
						}
						IL_0122:
						obj = text;
						btn_Battle_CommonSmall = btn_Battle_CommonSmall2;
						num = 0;
						continue;
					}
					Btn_Battle_CommonSmall btn_Battle_CommonSmall4 = ((BattleSettlementScorePanelBase)(this)).u_UIBtn_Battle_CommonSmall;
					if (!_detailsExpanded)
					{
						btn_Battle_CommonSmall3 = btn_Battle_CommonSmall4;
						num = 2;
					}
					else
					{
						btn_Battle_CommonSmall3 = btn_Battle_CommonSmall4;
						num = 1;
					}
				}
			}
			}
		}

		private void InitConditionComponents()
		{
			BattleSettlementScoreCharacter value = ((BattleSettlementScorePanelBase)(this)).BattleSettlementScoreCharacterList[0];
			BattleSettlementScoreCharacter value2 = ((BattleSettlementScorePanelBase)(this)).BattleSettlementScoreCharacterList[1];
			((BattleSettlementScorePanelBase)(this)).BattleSettlementScoreCharacterList[0] = value2;
			((BattleSettlementScorePanelBase)(this)).BattleSettlementScoreCharacterList[1] = value;
		}

		private void UpdateCharacter()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_data != null)
					{
						num = 1;
						break;
					}
					goto IL_0024;
				case 1:
					if (_data.dataList == null)
					{
						goto IL_0024;
					}
					num = 3;
					while (true)
					{
						switch (num)
						{
						default:
							((GameObject)(((UnityEngine.Component)(((BattleSettlementScorePanelBase)(this)).u_ComImg_mvpImage)).gameObject)).SetActive(((_data.isWin ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(((BattleSettlementScorePanelBase)(this)).u_ComImg_svpImage)).gameObject)).SetActive(((((_data.isWin ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
							num2 = 0;
							goto IL_025f;
						case 4:
							if (num2 >= ((BattleSettlementScorePanelBase)(this)).BattleSettlementScoreCharacterList.Count)
							{
								return;
							}
							num = 1;
							break;
						case 5:
							((BattleSettlementScoreCharacter)(((BattleSettlementScorePanelBase)(this)).BattleSettlementScoreCharacterList[num2])).HideCharacter();
							goto IL_0254;
						case 0:
							((BattleSettlementScoreCharacter)(((BattleSettlementScorePanelBase)(this)).BattleSettlementScoreCharacterList[num2])).Update((BattleSettlementScore)(_data.dataList[num2]), ((_data.isWin ? ((byte)1) : ((byte)0))) != 0, (num2));
							((BattleSettlementScoreCharacter)(((BattleSettlementScorePanelBase)(this)).BattleSettlementScoreCharacterList[num2])).ShowCharacter();
							goto IL_0254;
						case 2:
							num2 += 1;
							goto IL_025f;
						case 1:
							{
								num = ((num2 < _data.dataList.Count) ? 0 : 5);
								break;
							}
							IL_025f:
							num = 4;
							break;
							IL_0254:
							num = 2;
							break;
						}
					}
				case 0:
					{
						List<BattleSettlementScoreCharacter>.Enumerator enumerator = ((BattleSettlementScorePanelBase)(this)).BattleSettlementScoreCharacterList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									}
									break;
								}
								((UIBase)(enumerator.Current)).SetActive((((byte)(0))) != 0);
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
					}
					IL_0024:
					num = 0;
					break;
				}
			}
		}
	}
}
