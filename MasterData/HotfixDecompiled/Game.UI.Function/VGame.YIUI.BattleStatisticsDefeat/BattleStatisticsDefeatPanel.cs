namespace VGame.YIUI.BattleStatisticsDefeat
{
	[PanelEvent]
	public sealed class BattleStatisticsDefeatPanel : BattleStatisticsDefeatPanelBase, IYIUIOpen<BattleSettlementData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleStatisticsDefeatPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleStatisticsDefeatPanel battleStatisticsDefeatPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((BattleStatisticsDefeatPanelBase)(battleStatisticsDefeatPanel)).u_ComCommonPopup_1Animator)).PlayAndWaitAnimation((HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00db;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00db;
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
							IL_00db:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleStatisticsDefeatPanel <>4__this;

			public BattleSettlementData p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleStatisticsDefeatPanel battleStatisticsDefeatPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e5;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00e5;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								battleStatisticsDefeatPanel._viewData = p1;
								((BattleStatisticsDefeatPanel)(battleStatisticsDefeatPanel)).Update();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00e5:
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
		private struct <OnOpenTween>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleStatisticsDefeatPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleStatisticsDefeatPanel battleStatisticsDefeatPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((BattleStatisticsDefeatPanelBase)(battleStatisticsDefeatPanel)).u_ComCommonPopup_1Animator)).PlayAndWaitAnimation((ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0134;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0134;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0134:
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

		private const int TitleTextID = 300594;

		private const int SubTitleTextID = 300595;

		private const int GiveUpTextID = 300596;

		private const int ConfirmTextID = 300597;

		private const int RetryCountTextID = 300598;

		private const int RetryDetailTextID = 300599;

		private static readonly int ShowHash = Animator.StringToHash((string)("UI_commonPopup_1_Show"));

		private static readonly int HideHash = Animator.StringToHash((string)("UI_commonPopup_1_Hide"));

		private static readonly int DetailShowHash = Animator.StringToHash((string)("UI_NeBattleStatisticsDefeatItem_Show"));

		private static readonly int DetailHideHash = Animator.StringToHash((string)("UI_BattleStatisticsDefeatItem_Hide"));

		private BattleSettlementData _viewData;

		private bool _isDetailActive;

		private bool _isClosing;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			RewindPanelState.IsShown = (byte)(0) != 0;
			_isDetailActive = (byte)(0) != 0;
			((GameObject)(((UnityEngine.Component)(((BattleStatisticsDefeatPanelBase)(this)).u_ComBattleStatisticsDefeatItemRectTransform)).gameObject)).Active((((byte)(0))) != 0);
			_isClosing = (byte)(0) != 0;
		}

		protected override void OnDestroy()
		{
			RewindPanelState.IsShown = (byte)(0) != 0;
			_isDetailActive = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((GameObject)(((UnityEngine.Component)(((BattleStatisticsDefeatPanelBase)(this)).u_ComBattleStatisticsDefeatItemRectTransform)).gameObject)).Active((((byte)(0))) != 0);
			_isClosing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__18))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__19))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Update()
		{
			int num = 4;
			int num2 = default;
			DungeonComponent dungeonComponent = default;
			int num3 = default;
			int num8 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				int num7;
				int num6;
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012e;
				case 2:
					num7 = ((DungeonComponent)(dungeonComponent)).GetCultivationMaxRetryCount();
					goto IL_013a;
				case 7:
					num6 = ((DungeonComponent)(dungeonComponent)).GetCultivationUsedRetryCount();
					goto IL_0148;
				case 5:
					num3 = num8;
					num = ((!_viewData.IsPreview) ? 7 : 1);
					break;
				case 1:
					num6 = _viewData.PreviewRetryUsed;
					goto IL_0148;
				case 0:
					num4 = num5;
					num2 = num3 - num4;
					if (num2 < 0)
					{
						num = 3;
						break;
					}
					goto IL_012e;
				case 8:
					num7 = _viewData.PreviewRetryLimit;
					goto IL_013a;
				default:
					RewindPanelState.IsShown = (byte)(1) != 0;
					dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
					num = (_viewData.IsPreview ? 8 : 2);
					break;
				case 6:
					{
						bool flag = num2 > 0;
						((Selectable)(((BattleStatisticsDefeatPanelBase)(this)).u_ComBtn_ConfirmButton)).interactable = ((flag ? ((byte)1) : ((byte)0))) != 0;
						((GameObject)(((UnityEngine.Component)(((BattleStatisticsDefeatPanelBase)(this)).u_ComImg_YellowRectTransform)).gameObject)).Active(((flag ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((BattleStatisticsDefeatPanelBase)(this)).u_ComImg_GrayRectTransform)).gameObject)).Active(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						((TMP_Text)(((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_MainTitleTextMeshProUGUI)).text = (string)(Lang.GetText((300594), (((byte)(0))) != 0));
						((TMP_Text)(((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI_1)).text = (string)(Lang.GetText((300595), (((byte)(0))) != 0));
						((TMP_Text)(((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_CancelBtnTextMeshProUGUI)).text = (string)(Lang.GetText((300596), (((byte)(0))) != 0));
						((TMP_Text)(((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_ConfirmBtnTextMeshProUGUI)).text = (string)(Lang.GetText((ExprUtility.Xor((1385628606), (1385403787))), (((byte)(0))) != 0));
						TextMeshProUGUI textMeshProUGUI = ((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_LeftTextMeshProUGUI;
						string text;
						((TMP_Text)(((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_LeftTitleTextMeshProUGUI)).text = (string)(text = ZString.Format((string)(Lang.GetText((300598), (((byte)(0))) != 0)), (num2)));
						((TMP_Text)(textMeshProUGUI)).text = (string)(text);
						((TMP_Text)(((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_BaseTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(4), (string)(ZString.Format((string)(Lang.GetText((300599), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (num3), (num4))), (((byte)(1))) != 0);
						_isDetailActive = (byte)(0) != 0;
						((GameObject)(((UnityEngine.Component)(((BattleStatisticsDefeatPanelBase)(this)).u_ComBattleStatisticsDefeatItemRectTransform)).gameObject)).Active((((byte)(0))) != 0);
						return;
					}
					IL_0148:
					num5 = num6;
					num = 0;
					break;
					IL_013a:
					num8 = num7;
					num = 5;
					break;
					IL_012e:
					num = 6;
					break;
				}
			}
		}

		protected override void OnEventBtn_ConfirmClickAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_isClosing = (byte)(1) != 0;
					num = (_viewData.IsPreview ? 2 : 3);
					continue;
				case 2:
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				case 3:
					((ETTask)(BattleSettleUtils.RestartBattle((_viewData)))).Coroutine();
					return;
				}
				if (!_isClosing)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnEventBtn_CancelClickAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					return;
				case 3:
					_isClosing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num = ((!_viewData.IsPreview) ? 2 : 1);
					continue;
				case 2:
					((ETTask)(BattleSettleUtils.EndBattleSettle((_viewData)))).Coroutine();
					return;
				}
				if (_isClosing)
				{
					return;
				}
				num = 3;
			}
		}

		protected override void OnEventIcon_MarkClickAction()
		{
			int num = 3;
			Animator animator3 = default;
			Animator animator = default;
			int num2 = default;
			while (true)
			{
				Animator animator2;
				int num3;
				switch (num)
				{
				case 2:
					animator2 = animator3;
					num3 = DetailShowHash;
					goto IL_00a6;
				case 1:
					animator2 = animator3;
					num3 = DetailHideHash;
					goto IL_00a6;
				case 0:
					{
						((Animator)(animator)).Play((num2));
						return;
					}
					IL_00a6:
					num2 = num3;
					animator = animator2;
					num = 0;
					continue;
				}
				((GameObject)(((UnityEngine.Component)(((BattleStatisticsDefeatPanelBase)(this)).u_ComBattleStatisticsDefeatItemRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				_isDetailActive = (_isDetailActive ? 1 : 0) == 0;
				Animator animator4 = ((BattleStatisticsDefeatPanelBase)(this)).u_ComBattleStatisticsDefeatItemAnimator;
				if (!_isDetailActive)
				{
					animator3 = animator4;
					num = 1;
				}
				else
				{
					animator3 = animator4;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__24))]
		public unsafe ETTask<bool> OnOpen(BattleSettlementData p1)
		{
			<OnOpen>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
