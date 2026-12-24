namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class BattleDataView : BattleDataViewBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleDataView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleDataView battleDataView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIBase)(battleDataView)).PlayAnimation((string)("UI_BattleDataView_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (1913848805)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_004d;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004d:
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
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleDataView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleDataView battleDataView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 6 : 1);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					UIStateBinder uIStateBinder3 = default;
					YIUI_PVPBattleRecordDetailsComponent yIUI_PVPBattleRecordDetailsComponent = default;
					UIStateBinder uIStateBinder = default;
					int num3 = default;
					while (true)
					{
						UIStateBinder uIStateBinder4;
						int num4;
						switch (num2)
						{
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							uIStateBinder4 = uIStateBinder3;
							num4 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_03c9;
						case 9:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() == YIUIAsyncMatchResult.Committed)
							{
								num2 = 4;
								continue;
							}
							goto IL_0125;
						case 1:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cb;
						case 0:
							uIStateBinder4 = uIStateBinder3;
							num4 = 0;
							goto IL_03c9;
						case 7:
						{
							((TMP_Text)(((BattleDataViewBase)(battleDataView)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(yIUI_PVPBattleRecordDetailsComponent.TimeDes);
							UIStateBinder uIStateBinder2 = ((BattleDataViewBase)(battleDataView)).u_ComBattelResult;
							if (!yIUI_PVPBattleRecordDetailsComponent.IsWin)
							{
								uIStateBinder3 = uIStateBinder2;
								num2 = 3;
							}
							else
							{
								uIStateBinder3 = uIStateBinder2;
								num2 = 0;
							}
							continue;
						}
						case 8:
							flag = (byte)(0) != 0;
							break;
						case 4:
							YIUIMatchUIElementHelper.PlayElementsAnim((IReadOnlyList<Item_Strategy_Details_Cell>)(battleDataView._strategyCells), (RectTransform)(((BattleDataViewBase)(battleDataView)).u_ComSlot_Strategy_Details_CellYIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)(0));
							goto IL_0125;
						case 5:
							((UIStateBinder)(uIStateBinder)).ApplyState((num3));
							BattleDataView.SetCard((Item_DataCard)(((BattleDataViewBase)(battleDataView)).u_UIItem_DataCard_1), (List<BattleDataCardData>)(yIUI_PVPBattleRecordDetailsComponent.MyBattleCards), (0), (yIUI_PVPBattleRecordDetailsComponent.MyTeamDamage), (yIUI_PVPBattleRecordDetailsComponent.MyTeamTaken), (yIUI_PVPBattleRecordDetailsComponent.MyTeamHeal));
							BattleDataView.SetCard((Item_DataCard)(((BattleDataViewBase)(battleDataView)).u_UIItem_DataCard_2), (List<BattleDataCardData>)(yIUI_PVPBattleRecordDetailsComponent.MyBattleCards), (ExprUtility.Xor((-2097817526), (-2097817525))), (yIUI_PVPBattleRecordDetailsComponent.MyTeamDamage), (yIUI_PVPBattleRecordDetailsComponent.MyTeamTaken), (yIUI_PVPBattleRecordDetailsComponent.MyTeamHeal));
							BattleDataView.SetCard((Item_DataCard)(((BattleDataViewBase)(battleDataView)).u_UIItem_DataCard_3), (List<BattleDataCardData>)(yIUI_PVPBattleRecordDetailsComponent.MyBattleCards), (2), (yIUI_PVPBattleRecordDetailsComponent.MyTeamDamage), (yIUI_PVPBattleRecordDetailsComponent.MyTeamTaken), (yIUI_PVPBattleRecordDetailsComponent.MyTeamHeal));
							BattleDataView.SetCard((Item_DataCard)(((BattleDataViewBase)(battleDataView)).u_UIItem_DataCard_4), (List<BattleDataCardData>)(yIUI_PVPBattleRecordDetailsComponent.EnemyBattleCards), (0), (yIUI_PVPBattleRecordDetailsComponent.EnemyTeamDamage), (yIUI_PVPBattleRecordDetailsComponent.EnemyTeamTaken), (yIUI_PVPBattleRecordDetailsComponent.EnemyTeamHeal));
							BattleDataView.SetCard((Item_DataCard)(((BattleDataViewBase)(battleDataView)).u_UIItem_DataCard_5), (List<BattleDataCardData>)(yIUI_PVPBattleRecordDetailsComponent.EnemyBattleCards), (1), (yIUI_PVPBattleRecordDetailsComponent.EnemyTeamDamage), (yIUI_PVPBattleRecordDetailsComponent.EnemyTeamTaken), (yIUI_PVPBattleRecordDetailsComponent.EnemyTeamHeal));
							BattleDataView.SetCard((Item_DataCard)(((BattleDataViewBase)(battleDataView)).u_UIItem_DataCard_6), (List<BattleDataCardData>)(yIUI_PVPBattleRecordDetailsComponent.EnemyBattleCards), (2), (yIUI_PVPBattleRecordDetailsComponent.EnemyTeamDamage), (yIUI_PVPBattleRecordDetailsComponent.EnemyTeamTaken), (yIUI_PVPBattleRecordDetailsComponent.EnemyTeamHeal));
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<StrategyDetailsCellData>)(yIUI_PVPBattleRecordDetailsComponent.StrategyRounds), (PooledUIElementCollection<Item_Strategy_Details_Cell>)(battleDataView._strategyCells), (Action<StrategyDetailsCellData, Item_Strategy_Details_Cell, int>)(new Action<StrategyDetailsCellData, Item_Strategy_Details_Cell, int>(battleDataView.SetStrategyCell)), (RectTransform)(((BattleDataViewBase)(battleDataView)).u_ComSlot_Strategy_Details_CellYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_00cb;
						default:
							yIUI_PVPBattleRecordDetailsComponent = PVPBattleRecordDetailsPanel.GetDetailComp();
							num2 = ((yIUI_PVPBattleRecordDetailsComponent != null) ? 7 : 8);
							continue;
						case 2:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_0125:
							num2 = 2;
							continue;
							IL_03c9:
							num3 = num4;
							uIStateBinder = uIStateBinder4;
							num2 = 5;
							continue;
							IL_00cb:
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
		private struct <OnOpenTween>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleDataView <>4__this;

			private int <gen>5__2;

			private int <openGen>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleDataView battleDataView = <>4__this;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_0043;
							}
							break;
						case 1:
							<gen>5__2 = (battleDataView._tweenGen += ExprUtility.Xor((-2097817526), (-2097817525)));
							<openGen>5__3 = battleDataView._openGen;
							break;
						}
						break;
						IL_0043:
						num2 = 1;
					}
					try
					{
						num2 = ((num == 0) ? 2 : 8);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								break;
							case 3:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_00b3;
							case 7:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_00b3;
							case 6:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 9:
								num2 = ((!battleDataView._playAppear) ? 1 : 5);
								continue;
							case 1:
							{
								ETTask[] array = new ETTask[2];
								array[0] = ((UIBase)(battleDataView)).PlayAnimation((string)("UI_BattleDataView_Switch_Show"), (((byte)(1))) != 0, (0), (((byte)(1))) != 0, (0), (1913848805));
								array[1] = ((BattleDataView)(battleDataView)).PlayCardShows();
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								break;
							}
							case 5:
								eTTask = ((ETTask)(((UIBase)(battleDataView)).PlayByAnimEventShow())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_0255;
							default:
								num2 = ((num != (1)) ? 9 : 0);
								continue;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0255;
							case 4:
								{
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								}
								IL_0255:
								num2 = 3;
								continue;
							}
							num2 = 7;
							continue;
							end_IL_00b3:
							break;
						}
					}
					finally
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								if (!battleDataView.tweenClosing)
								{
									num2 = 4;
									continue;
								}
								break;
							case 4:
								battleDataView._tweenReady = (byte)(1) != 0;
								((BattleDataView)(battleDataView)).TryPlayRuntimeShows((<openGen>5__3));
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								if (<gen>5__2 == battleDataView._tweenGen)
								{
									num2 = 3;
									continue;
								}
								break;
							case 3:
								if (<openGen>5__3 == battleDataView._openGen)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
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
		private struct <PlayCardShows>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleDataView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleDataView battleDataView = <>4__this;
				try
				{
					int num2;
					if (num == 0)
					{
						num2 = 3;
						goto IL_017a;
					}
					num2 = 0;
					List<ETTask> list = default;
					Item_DataCard current = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (((BattleDataViewBase)(battleDataView)).Item_DataCardList.Count == 0)
							{
								goto end_IL_0034;
							}
							num2 = 1;
							continue;
						default:
							if (((BattleDataViewBase)(battleDataView)).Item_DataCardList == null)
							{
								goto end_IL_0034;
							}
							num2 = 2;
							continue;
						case 1:
						{
							list = new List<ETTask>(((BattleDataViewBase)(battleDataView)).Item_DataCardList.Count);
							List<Item_DataCard>.Enumerator enumerator = ((BattleDataViewBase)(battleDataView)).Item_DataCardList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_011b:
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
											current = enumerator.Current;
											if (current != null)
											{
												num2 = 2;
												continue;
											}
											break;
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00c4;
											}
											num2 = 0;
											continue;
										case 2:
											list.Add(((UIBase)(current)).PlayByAnimEventShow());
											break;
										}
										goto IL_011b;
										continue;
										end_IL_00c4:
										break;
									}
									break;
								}
							}
							finally
							{
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									default:
										if (num < 0)
										{
											goto IL_0141;
										}
										break;
									case 1:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0141:
									num2 = 1;
								}
							}
							num2 = 2;
							break;
						}
						}
						goto IL_017a;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_017a:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01f8;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f8;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01f8:
							num2 = 0;
							continue;
						}
						break;
					}
					end_IL_002b:;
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

		private const string SwitchShowClip = "UI_BattleDataView_Switch_Show";

		private const string HideClip = "UI_BattleDataView_Hide";

		private PooledUIElementCollection<Item_Strategy_Details_Cell> _strategyCells;

		private int _tweenGen;

		private int _openGen;

		private bool _contentReady;

		private bool _tweenReady;

		private bool _playAppear;

		private bool _playBarShow;

		private bool _runtimeShowPlayed;

		protected override void Initialize()
		{
			_strategyCells = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Strategy_Details_Cell>((UIBase)(this));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			int num = 2;
			PooledUIElementCollection<Item_Strategy_Details_Cell> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((PooledUIElementCollection<Item_Strategy_Details_Cell>)(pooledUIElementCollection)).Clear();
					return;
				}
				PooledUIElementCollection<Item_Strategy_Details_Cell> strategyCells = _strategyCells;
				if (strategyCells == null)
				{
					pooledUIElementCollection = strategyCells;
					num = 1;
				}
				else
				{
					pooledUIElementCollection = strategyCells;
					num = 0;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 1;
			PooledUIElementCollection<Item_Strategy_Details_Cell> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((PooledUIElementCollection<Item_Strategy_Details_Cell>)(pooledUIElementCollection)).Dispose();
					goto case 2;
				case 2:
					num = 0;
					continue;
				case 0:
					_strategyCells = null;
					return;
				}
				PooledUIElementCollection<Item_Strategy_Details_Cell> strategyCells = _strategyCells;
				if (strategyCells == null)
				{
					pooledUIElementCollection = strategyCells;
					num = 2;
				}
				else
				{
					pooledUIElementCollection = strategyCells;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__16))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__17))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void PlayFirstOpen()
		{
			_playAppear = (byte)(1) != 0;
		}

		public void PlaySwitch()
		{
			_playAppear = (byte)(0) != 0;
		}

		[AsyncStateMachine(typeof(<PlayCardShows>d__20))]
		private unsafe ETTask PlayCardShows()
		{
			<PlayCardShows>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void TryPlayRuntimeShows(int gen)
		{
						goto __obf_state_342_default;
			__obf_state_342_1:
				if (tweenClosing)
				{
					return;
				}
				goto __obf_state_342_8;
			__obf_state_342_0:
				if (!_runtimeShowPlayed)
				{
					goto __obf_state_342_2;
				}
				return;
			__obf_state_342_9:
				YIUIMatchUIElementHelper.PlayElementsAnim((IReadOnlyList<Item_Strategy_Details_Cell>)(_strategyCells), (RectTransform)(((BattleDataViewBase)(this)).u_ComSlot_Strategy_Details_CellYIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))));
				goto IL_005f;
			__obf_state_342_7:
				if (((PooledUIElementCollection<Item_Strategy_Details_Cell>)(_strategyCells)).Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_342_10;
				}
				goto IL_005f;
			__obf_state_342_5:
				if (!_tweenReady)
				{
					return;
				}
				goto __obf_state_342_1;
			__obf_state_342_2:
				if (!_contentReady)
				{
					return;
				}
				goto __obf_state_342_5;
			__obf_state_342_3:
				if (_playBarShow)
				{
					goto __obf_state_342_6;
				}
				return;
			__obf_state_342_8:
				_runtimeShowPlayed = (byte)(1) != 0;
				if (_strategyCells != null)
				{
					goto __obf_state_342_7;
				}
				goto IL_005f;
			__obf_state_342_10:
				if ((UnityEngine.Object)(((BattleDataViewBase)(this)).u_ComSlot_Strategy_Details_CellYIUIMatchUIElementSlot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_342_9;
				}
				goto IL_005f;
			__obf_state_342_default:
				if (gen != _openGen)
				{
					return;
				}
				goto __obf_state_342_0;
			__obf_state_342_6:
				{
					((Item_DataCard)(((BattleDataViewBase)(this)).u_UIItem_DataCard_1)).PlayCellShow();
					((Item_DataCard)(((BattleDataViewBase)(this)).u_UIItem_DataCard_2)).PlayCellShow();
					((Item_DataCard)(((BattleDataViewBase)(this)).u_UIItem_DataCard_3)).PlayCellShow();
					((Item_DataCard)(((BattleDataViewBase)(this)).u_UIItem_DataCard_4)).PlayCellShow();
					((Item_DataCard)(((BattleDataViewBase)(this)).u_UIItem_DataCard_5)).PlayCellShow();
					((Item_DataCard)(((BattleDataViewBase)(this)).u_UIItem_DataCard_6)).PlayCellShow();
					return;
				}
			IL_005f:
				goto __obf_state_342_3;


		}

		private static void SetCard(Item_DataCard card, List<BattleDataCardData> list, int index, int teamDamage, int teamTaken, int teamHeal)
		{
			BattleDataCardData battleDataCardData = default;
						goto __obf_state_343_default;
			__obf_state_343_default:
				battleDataCardData = null;
				if (list != null)
				{
					goto __obf_state_343_2;
				}
				goto IL_0035;
			__obf_state_343_2:
				if (index < list.Count)
				{
					goto __obf_state_343_3;
				}
				goto IL_0035;
			__obf_state_343_3:
				battleDataCardData = list[index];
				goto IL_0035;
			__obf_state_343_1:
				{
					((Item_DataCard)(card)).SetData((BattleDataCardData)(battleDataCardData), (teamDamage), (teamTaken), (teamHeal));
					return;
				}
			IL_0035:
				goto __obf_state_343_1;


		}

		private void SetStrategyCell(StrategyDetailsCellData data, Item_Strategy_Details_Cell item, int index)
		{
			((ETTask)(((Item_Strategy_Details_Cell)(item)).SetData((StrategyDetailsCellData)(data)))).Coroutine();
		}
	}
}
