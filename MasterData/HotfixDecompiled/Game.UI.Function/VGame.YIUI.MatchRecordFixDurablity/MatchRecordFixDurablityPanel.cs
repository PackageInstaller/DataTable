namespace VGame.YIUI.MatchRecordFixDurablity
{
	[PanelEvent]
	public sealed class MatchRecordFixDurablityPanel : MatchRecordFixDurablityPanelBase, IYIUIOpen<MemoryCardBriefData>, IYIUIOpen
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ShowCoinNotEnough>b__12_0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public MessageBoxStyle style;

				public Func<ETTask> close;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num != 0) ? 4 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0029;
							default:
								if (style == (MessageBoxStyle)(1))
								{
									num2 = 3;
									break;
								}
								goto end_IL_0029;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0088;
							case 3:
								{
									eTTask = ((ETTask)(close())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 1;
										break;
									}
									goto IL_0088;
								}
								IL_0088:
								num2 = 2;
								break;
							}
							continue;
							end_IL_0029:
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

			public static readonly <>c <>9 = new <>c();

			public static Func<MessageBoxStyle, Func<ETTask>, ETTask> <>9__12_0;

			[AsyncStateMachine(typeof(<<ShowCoinNotEnough>b__12_0>d))]
			internal unsafe ETTask <ShowCoinNotEnough>b__12_0(MessageBoxStyle style, Func<ETTask> close)
			{
				<<ShowCoinNotEnough>b__12_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.style = style;
				obj.close = close;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordFixDurablityPanel <>4__this;

			public MemoryCardBriefData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordFixDurablityPanel matchRecordFixDurablityPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01cb;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							matchRecordFixDurablityPanel._briefData = data;
							matchRecordFixDurablityPanel._isSending = (byte)(0) != 0;
							((ConsumeTipsItem)(((MatchRecordFixDurablityPanelBase)(matchRecordFixDurablityPanel)).u_UIConsumeTipsItem)).SetData((MemoryCardBriefData)(matchRecordFixDurablityPanel._briefData));
							((TMP_Text)(((CommonPopup_SmallContentBase)(((MatchRecordFixDurablityPanelBase)(matchRecordFixDurablityPanel)).u_UICommonPopup_SmallContent)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (string)("修复印象")));
							((TMP_Text)(((CommonPopup_SmallContentBase)(((MatchRecordFixDurablityPanelBase)(matchRecordFixDurablityPanel)).u_UICommonPopup_SmallContent)).u_ComTxt_SubTitleTextMeshProUGUI)).text = (string)(ZString.Format((string)("当前印象：{0}/{1}"), (((MemoryCardBriefData)(matchRecordFixDurablityPanel._briefData)).Durability), (((MemoryCardBriefData)(matchRecordFixDurablityPanel._briefData)).MaxDurability)));
							matchRecordFixDurablityPanel._haveItemCount = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemCountByItemID((1002000003));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01cb;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_01cb:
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
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a3;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a3;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a3:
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
		private struct <SendFixDurablity>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordFixDurablityPanel <>4__this;

			public int repairCount;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordFixDurablityPanel matchRecordFixDurablityPanel = <>4__this;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 1 : 2);
							ETTask<(bool, int)> eTTask = default;
							int num3 = default;
							while (true)
							{
								switch (num2)
								{
								case 2:
									eTTask = (ETTask<(bool, int)>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00f0;
								default:
									eTTask = ((ETTask<(bool, int)>)(((MemoryCardComponent)(((Entity)(YIUIComponent.ClientScene)).MemoryCardComp())).RequestMemoryCardRepair((((MemoryCardBriefData)(matchRecordFixDurablityPanel._briefData)).CardID), (repairCount)))).GetAwaiter();
									if (!((ETTask<(bool, int)>)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_00f0;
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(bool, int)>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 3:
								{
									bool flag;
									(flag, num3) = ((ETTask<(bool, int)>)(eTTask)).GetResult();
									if (!flag)
									{
										break;
									}
									num2 = 4;
									continue;
								}
								case 4:
									{
										((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_MatchRecordFixDurablity
										{
											CardId = ((MemoryCardBriefData)(matchRecordFixDurablityPanel._briefData)).CardID,
											Durablity = num3
										}));
										string text = ZString.Format((string)(Lang.GetText((ExprUtility.Add((2023641004), (-2023340825))), (((byte)(0))) != 0)), (num3), (((MemoryCardBriefData)(matchRecordFixDurablityPanel._briefData)).MaxDurability));
										int num4 = ExprUtility.Multiply((-1691519837), (0));
										int num5 = ExprUtility.Add((1943620627), (-1943618627));
										TraceRt.ViewEnter((78628930));
										UIHelper.ShowTips((string)(text), (TipsMode)(num4), (num5));
										TraceRt.ViewExit();
										((BasePanel)(matchRecordFixDurablityPanel)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
										break;
									}
									IL_00f0:
									num2 = 3;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										goto IL_02ce;
									}
									break;
								case 1:
									matchRecordFixDurablityPanel._isSending = (byte)(0) != 0;
									break;
								}
								break;
								IL_02ce:
								num2 = 1;
							}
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

		private MemoryCardBriefData _briefData;

		private long _haveItemCount;

		private bool _isSending;

		protected override void Initialize()
		{
			((Btn_Common_Mid)(((CommonPopup_SmallContentBase)(((MatchRecordFixDurablityPanelBase)(this)).u_UICommonPopup_SmallContent)).u_UIBtn_Common_Mid_1)).SetBtnState((BtnPopupStyle)(3));
			((Btn_Common_Mid)(((CommonPopup_SmallContentBase)(((MatchRecordFixDurablityPanelBase)(this)).u_UICommonPopup_SmallContent)).u_UIBtn_Common_Mid_2)).SetBtnState((BtnPopupStyle)(0));
			((Btn_Common_Mid)(((CommonPopup_SmallContentBase)(((MatchRecordFixDurablityPanelBase)(this)).u_UICommonPopup_SmallContent)).u_UIBtn_Common_Mid_1)).SetBtnName((string)("取消"));
			((Btn_Common_Mid)(((CommonPopup_SmallContentBase)(((MatchRecordFixDurablityPanelBase)(this)).u_UICommonPopup_SmallContent)).u_UIBtn_Common_Mid_2)).SetBtnName((string)("确认"));
			((Btn_Common_Mid)(((CommonPopup_SmallContentBase)(((MatchRecordFixDurablityPanelBase)(this)).u_UICommonPopup_SmallContent)).u_UIBtn_Common_Mid_1)).SetBtnAction((UnityAction)(new UnityAction(ClosePanel)));
			((Btn_Common_Mid)(((CommonPopup_SmallContentBase)(((MatchRecordFixDurablityPanelBase)(this)).u_UICommonPopup_SmallContent)).u_UIBtn_Common_Mid_2)).SetBtnAction((UnityAction)(new UnityAction(ClickConfirmFix)));
			((UnityEngine.Events.UnityEvent)(((Button)(((MatchRecordFixDurablityPanelBase)(this)).u_ComBtn_CloseUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(ClosePanel)));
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
		}

		[AsyncStateMachine(typeof(<OnOpen>d__8))]
		public unsafe ETTask<bool> OnOpen(MemoryCardBriefData data)
		{
			<OnOpen>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ClosePanel()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		private void ClickConfirmFix()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((MemoryCardBriefData)(_briefData)).Durability < ((MemoryCardBriefData)(_briefData)).MaxDurability) ? 4 : 5);
					break;
				case 5:
				{
					string text = Lang.GetText((300178), (((byte)(0))) != 0);
					int num3 = 0;
					int num4 = 0;
					TraceRt.ViewEnter((533297808));
					UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				}
				case 1:
					((MatchRecordFixDurablityPanel)(this)).ShowCoinNotEnough();
					return;
				case 4:
					num2 = ((ConsumeTipsItem)(((MatchRecordFixDurablityPanelBase)(this)).u_UIConsumeTipsItem)).GetRepairDurablityCount();
					if (num2 > 0)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					num = ((_haveItemCount >= ((ConsumeTipsItem)(((MatchRecordFixDurablityPanelBase)(this)).u_UIConsumeTipsItem)).GetRepairCostCoin()) ? 6 : 1);
					break;
				default:
					if (!_isSending)
					{
						num = 3;
						break;
					}
					return;
				case 6:
					_isSending = (byte)(1) != 0;
					((ETTask)(((MatchRecordFixDurablityPanel)(this)).SendFixDurablity((num2)))).Coroutine();
					return;
				}
			}
		}

		private unsafe void ShowCoinNotEnough()
		{
			int num = 0;
			PanelMgr panelMgr2 = default;
			PopupData popupData2 = default;
			PopupData popupData3 = default;
			Func<MessageBoxStyle, Func<ETTask>, ETTask> callback = default;
			while (true)
			{
				PanelMgr panelMgr3;
				PopupData popupData4;
				PopupData popupData5;
				Func<MessageBoxStyle, Func<ETTask>, ETTask> func;
				switch (num)
				{
				case 2:
					panelMgr3 = panelMgr2;
					popupData4 = popupData2;
					popupData5 = popupData3;
					func = (<>c.<>9__12_0 = [AsyncStateMachine(typeof(<>c.<<ShowCoinNotEnough>b__12_0>d))] (MessageBoxStyle style, Func<ETTask> close) =>
					{
						<>c.<<ShowCoinNotEnough>b__12_0>d obj = default;
						obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
						obj.style = style;
						obj.close = close;
						obj.<>1__state = -1;
						((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
						return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
					});
					goto IL_00d1;
				default:
					panelMgr3 = YIUIFramework.Singleton<PanelMgr>.Inst;
					popupData4 = new PopupData
					{
						PopupState = (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525)),
						Title = "提示",
						Style = (MessageBoxStyle)(1),
						ContentText = Lang.GetText((300177), (((byte)(0))) != 0),
						OkLabel = "确定"
					};
					popupData5 = popupData4;
					func = <>c.<>9__12_0;
					if (func == null)
					{
						callback = func;
						popupData3 = popupData5;
						popupData2 = popupData4;
						panelMgr2 = panelMgr3;
						num = 2;
						break;
					}
					goto IL_00d1;
				case 1:
					{
						PanelMgr panelMgr = panelMgr2;
						PopupData popupData = popupData2;
						popupData3.Callback = callback;
						((ETTask)(((PanelMgr)(panelMgr)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(popupData), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
						return;
					}
					IL_00d1:
					callback = func;
					popupData3 = popupData5;
					popupData2 = popupData4;
					panelMgr2 = panelMgr3;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<SendFixDurablity>d__13))]
		private unsafe ETTask SendFixDurablity(int repairCount)
		{
			<SendFixDurablity>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.repairCount = repairCount;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
