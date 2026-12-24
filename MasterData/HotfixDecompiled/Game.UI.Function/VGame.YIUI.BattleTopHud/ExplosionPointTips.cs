namespace VGame.YIUI.BattleTopHud
{
	public sealed class ExplosionPointTips : ExplosionPointTipsBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AutoClose>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ExplosionPointTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ExplosionPointTips CS$<>8__locals18 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 7);
					ETTask eTTask = default;
					float num3 = default;
					int winnerId = default;
					while (true)
					{
						float num4;
						switch (num2)
						{
						case 5:
							num2 = ((CS$<>8__locals18._winnerId != (1)) ? 11 : 4);
							continue;
						case 1:
							((ETTask)(eTTask)).GetResult();
							((GameObject)(CS$<>8__locals18.OwnerGameObject)).SetActive((((byte)(0))) != 0);
							goto end_IL_0037;
						case 11:
							num4 = 136 - CS$<>8__locals18.index * ExprUtility.Xor((597055633), (597055631));
							break;
						case 9:
							((ExplosionPointTips)(CS$<>8__locals18)).OnClose();
							goto end_IL_0037;
						case 13:
						{
							float x = num3;
							((RectTransform)(CS$<>8__locals18.OwnerRectTransform)).DoScale((new Vector3(1150539142, -300083321, 1908845755)), (-1889653745), (Ease)(ExprUtility.Xor((-2097817526), (-2097817525))));
							((TweenerCore<Vector2, Vector2, VectorOptions>)(((RectTransform)(CS$<>8__locals18.OwnerRectTransform)).DOAnchorPos((new Vector2(x, 1648742388)), (2016692562), (((byte)(1))) != 0))).OnComplete((TweenCallback)((TweenCallback)(() =>
							{
								int num5 = 2;
								CountDownMgr countDownMgr = default;
								while (true)
								{
									switch (num5)
									{
									case 0:
										return;
									default:
									{
										((GameObject)(CS$<>8__locals18.OwnerGameObject)).SetActive((((byte)(0))) != 0);
										((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_UpdateExplosionPointIcon
										{
											isBlueWin = (CS$<>8__locals18._winnerId == (1)),
											icon = CS$<>8__locals18.icon
										}));
										((Animator)(((ExplosionPointTipsBase)(CS$<>8__locals18)).u_ComExplosionPointTipsAnimator)).runtimeAnimatorController = (RuntimeAnimatorController)(CS$<>8__locals18.originalController);
										CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
										if (countDownMgr2 == null)
										{
											countDownMgr = countDownMgr2;
											num5 = 0;
										}
										else
										{
											countDownMgr = countDownMgr2;
											num5 = 1;
										}
										break;
									}
									case 1:
										((CountDownMgr)(countDownMgr)).Remove(ref CS$<>8__locals18.m_LastCountDownGuid);
										return;
									}
								}
							})));
							goto end_IL_0037;
						}
						default:
							if (((GameObject)(CS$<>8__locals18.OwnerGameObject)).activeSelf)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							num4 = 2076361778 + (float)(CS$<>8__locals18.index * (0x23965891 ^ 597055631));
							break;
						case 0:
							num2 = ((CS$<>8__locals18._winnerId != 0) ? 10 : 9);
							continue;
						case 10:
							winnerId = CS$<>8__locals18._winnerId;
							if (winnerId != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 2;
								continue;
							}
							goto IL_0105;
						case 6:
							num2 = ((CS$<>8__locals18.roundScoreEvent.roundScoreChangeType != (EScenePassiveUIType)(1)) ? 5 : 12);
							continue;
						case 2:
							if (winnerId == 2)
							{
								goto IL_0105;
							}
							goto end_IL_0037;
						case 12:
							eTTask = ((ETTask)(((Animator)(((ExplosionPointTipsBase)(CS$<>8__locals18)).u_ComExplosionPointTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_021b;
						case 7:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_021b;
							}
							IL_021b:
							num2 = 1;
							continue;
							IL_0105:
							num2 = 6;
							continue;
						}
						num3 = num4;
						num2 = 13;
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
		private struct <OnClose>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public ExplosionPointTips <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ExplosionPointTips explosionPointTips = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014a;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						default:
							awaiter = ((ETTask)(((Animator)(((ExplosionPointTipsBase)(explosionPointTips)).u_ComExplosionPointTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_014a;
						case 1:
							{
								((ETTask)(awaiter)).GetResult();
								((GameObject)(explosionPointTips.OwnerGameObject)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_014a:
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private int index;

		private int m_LastCountDownGuid;

		private string icon;

		private Evt_RoundScoreEvent roundScoreEvent;

		private RuntimeAnimatorController originalController;

		public bool AnimPlaying;

		private int _winnerId;

		protected override void Start()
		{
			originalController = ((Animator)(((ExplosionPointTipsBase)(this)).u_ComExplosionPointTipsAnimator)).runtimeAnimatorController;
		}

		protected unsafe override void OnDestroy()
		{
			int num = 2;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((CountDownMgr)(countDownMgr)).Remove(ref m_LastCountDownGuid);
					return;
				}
				CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
				if (countDownMgr2 == null)
				{
					countDownMgr = countDownMgr2;
					num = 0;
				}
				else
				{
					countDownMgr = countDownMgr2;
					num = 1;
				}
			}
		}

		public unsafe void OnShow(string icon, string title, string desc, int winnerId, int index, Evt_RoundScoreEvent argv, bool isAuto = true)
		{
			int num = 7;
			CountDownMgr countDownMgr4 = default;
			CountDownMgr countDownMgr2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					CountDownMgr countDownMgr3 = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr3 == null)
					{
						countDownMgr4 = countDownMgr3;
						num = 2;
					}
					else
					{
						countDownMgr4 = countDownMgr3;
						num = 6;
					}
					break;
				}
				case 0:
					if (_winnerId != 0)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					if (_winnerId == 0)
					{
						num = 4;
						break;
					}
					goto IL_00d4;
				case 8:
					((CountDownMgr)(countDownMgr2)).Add(ref m_LastCountDownGuid, (-733227358), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(TimeToAutoClose)), (((byte)(0))) != 0);
					return;
				case 6:
					((CountDownMgr)(countDownMgr4)).Add(ref m_LastCountDownGuid, (-117324750), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(TimeToAutoClose)), (((byte)(0))) != 0);
					return;
				case 3:
					return;
				case 2:
					return;
				case 1:
				{
					CountDownMgr countDownMgr = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr == null)
					{
						countDownMgr2 = countDownMgr;
						num = 3;
					}
					else
					{
						countDownMgr2 = countDownMgr;
						num = 8;
					}
					break;
				}
				default:
					{
						AnimPlaying = (byte)(1) != 0;
						roundScoreEvent = argv;
						((GameObject)(OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((Transform)(OwnerRectTransform)).localScale = (new Vector3(1908845755, 1908845755, 1908845755));
						((TMP_Text)(((ExplosionPointTipsBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(title);
						((TMP_Text)(((ExplosionPointTipsBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(ExprUtility.Add((2018297415), (-2018297411))), (string)(desc), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((TMP_Text)(((ExplosionPointTipsBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).alpha = (1913848805);
						_winnerId = winnerId;
						this.index = index;
						this.icon = icon;
						((TextAnimation)(((ExplosionPointTipsBase)(this)).u_ComTextAnimation)).PlayAnimation((string)(null));
						((ETTask)(((Animator)(((ExplosionPointTipsBase)(this)).u_ComExplosionPointTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).Coroutine();
						if (isAuto)
						{
							num = 5;
							break;
						}
						goto IL_00d4;
					}
					IL_00d4:
					if (isAuto)
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}

		private void TimeToAutoClose(double residueTime, double elapseTime, double totalTime)
		{
			((ETTask)(((ExplosionPointTips)(this)).AutoClose())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnClose>d__11))]
		public void OnClose()
		{
			<OnClose>d__11 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<AutoClose>d__12))]
		private unsafe ETTask AutoClose()
		{
			<AutoClose>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
