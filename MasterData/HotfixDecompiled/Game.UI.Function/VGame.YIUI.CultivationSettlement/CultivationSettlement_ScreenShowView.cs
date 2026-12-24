namespace VGame.YIUI.CultivationSettlement
{
	public sealed class CultivationSettlement_ScreenShowView : CultivationSettlement_ScreenShowViewBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public List<(string title, string content)> contentList;

			public CultivationSettlement_ScreenShowView <>4__this;

			internal void <OpenUpgradeTip>b__1(object o)
			{
				int num = 0;
				ScrollRulesGroup scrollRulesGroup = default;
				while (true)
				{
					switch (num)
					{
					default:
						scrollRulesGroup = o as ScrollRulesGroup;
						if (scrollRulesGroup != null)
						{
							break;
						}
						return;
					case 1:
						((ScrollRulesGroup)(scrollRulesGroup)).SetData((List<(string title, string content)>)(contentList));
						return;
					}
					num = 1;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_ScreenShowView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_ScreenShowView cultivationSettlement_ScreenShowView = <>4__this;
				try
				{
					YIUI_CultivationSettlementComponent yIUI_CultivationSettlementComponent = default;
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						yIUI_CultivationSettlementComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationSettlementComponent>();
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 2 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((MemoryCoverComp)(((CultivationSettlement_ScreenShowViewBase)(cultivationSettlement_ScreenShowView)).u_UIMemoryCoverComp)).PlayHideOneAnimation());
								list.Add(((YIUI_CultivationSettlementComponent)(yIUI_CultivationSettlementComponent)).PlayPendingCloseTween());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0096;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0096;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0096:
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
								if (num < 0)
								{
									goto IL_01b6;
								}
								break;
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01b6:
							num2 = 1;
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
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__taskList>5__2 = default;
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
		private struct <OnOpen>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationSettlement_ScreenShowView <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				CultivationSettlement_ScreenShowView cultivationSettlement_ScreenShowView = <>4__this;
				bool flag3;
				try
				{
					int num = 3;
					YIUI_CultivationSettlementComponent yIUI_CultivationSettlementComponent = default;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (((YIUI_CultivationSettlementComponent)(yIUI_CultivationSettlementComponent)).GetDetailsData() == null)
							{
								goto IL_0053;
							}
							num = 2;
							continue;
						default:
							yIUI_CultivationSettlementComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationSettlementComponent>();
							if (yIUI_CultivationSettlementComponent != null)
							{
								num = 1;
								continue;
							}
							goto IL_0053;
						case 0:
							flag3 = (byte)(0) != 0;
							break;
						case 2:
							{
								CultivationSettlementComponent cultivationSettlementComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SettlementComp();
								(bool, int) tuple = ((CultivationSettlementComponent)(cultivationSettlementComponent)).IsLastMatchScheduleOfDay();
								bool flag = ((CultivationSettlementComponent)(cultivationSettlementComponent)).IsPassScript();
								Log.Info((string)(ZString.Format((string)("[CultivationSettlement][ScreenShow] IsLastMatchScheduleOfDay: isLastMatch={0}, matchCount={1}"), ((tuple.Item1 ? ((byte)1) : ((byte)0))) != 0, (tuple.Item2))));
								Log.Info((string)(ZString.Format((string)("[CultivationSettlement][ScreenShow] IsPassScript: passScript={0}, ScriptResultID={1}"), ((flag ? ((byte)1) : ((byte)0))) != 0, (cultivationSettlementComponent.ScriptResultID))));
								bool flag2 = tuple.Item1 & flag;
								((GameObject)(((UnityEngine.Component)(((CultivationSettlement_ScreenShowViewBase)(cultivationSettlement_ScreenShowView)).u_ComTipsRectTransform)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
								string text = ZString.Format((string)(Lang.GetText((300740), (((byte)(0))) != 0)), (tuple.Item2));
								((TMP_Text)(((CultivationSettlement_ScreenShowViewBase)(cultivationSettlement_ScreenShowView)).u_ComTxt_titleTextMeshProUGUI)).text = (string)(text);
								Log.Info((string)(ZString.Format((string)("[CultivationSettlement][ScreenShow] 提前通关提示: showTip={0}, tip={1}"), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (string)(text))));
								MemoryCardDetailData memoryCardDetailData = ((YIUI_CultivationSettlementComponent)(yIUI_CultivationSettlementComponent)).GetDetailsData();
								((MemoryCoverComp)(((CultivationSettlement_ScreenShowViewBase)(cultivationSettlement_ScreenShowView)).u_UIMemoryCoverComp)).Open((MemoryCardDetailData)(memoryCardDetailData));
								((CultivationSettlement_ScreenShowView)(cultivationSettlement_ScreenShowView)).RefreshUpgradeTipShow();
								flag3 = (byte)(1) != 0;
								break;
							}
							IL_0053:
							num = 0;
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
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag3 ? ((byte)1) : ((byte)0))) != 0);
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
		private struct <OnOpenTween>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_ScreenShowView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_ScreenShowView cultivationSettlement_ScreenShowView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 2);
					ETTask eTTask = default;
					int num4 = default;
					CultivationSettlementComponent cultivationSettlementComponent = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0063;
						case 7:
							num3 = 0;
							break;
						case 4:
							if (num4 != 0)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
						{
							((ETTask)(eTTask)).GetResult();
							CultivationSettlementComponent cultivationSettlementComponent2 = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SettlementComp();
							if (cultivationSettlementComponent2 == null)
							{
								cultivationSettlementComponent = cultivationSettlementComponent2;
								num2 = 7;
							}
							else
							{
								cultivationSettlementComponent = cultivationSettlementComponent2;
								num2 = 1;
							}
							continue;
						}
						case 1:
							num3 = (((cultivationSettlementComponent.FinalSuccess ? 1 : 0) == 0) ? 1 : 0);
							break;
						case 0:
							((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryStartCultivationFailurePopGuide();
							goto end_IL_0037;
						default:
							{
								eTTask = ((ETTask)(((MemoryCoverComp)(((CultivationSettlement_ScreenShowViewBase)(cultivationSettlement_ScreenShowView)).u_UIMemoryCoverComp)).PlayShowOneAnimation())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0063;
							}
							IL_0063:
							num2 = 6;
							continue;
						}
						num4 = num3;
						num2 = 4;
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

		private bool _clickPopConfirm;

		protected override void Initialize()
		{
			((TMP_Text)(((CultivationSettlement_ScreenShowViewBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(Lang.GetText((1440011), (((byte)(0))) != 0));
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFlowStart>)(new Action<Evt_NewbieGuideFlowStart>(OnGuideFlowStart)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFlowStart>)(new Action<Evt_NewbieGuideFlowStart>(OnGuideFlowStart)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__4))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__5))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__6))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickUpgradeTipAction()
		{
			((CultivationSettlement_ScreenShowView)(this)).OpenUpgradeTip();
		}

		private void OpenUpgradeTip()
		{
			int num = 2;
			<>c__DisplayClass8_0 CS$<>8__locals5 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					num3 = 1440008;
					goto IL_008d;
				case 0:
					num3 = 1440009;
					goto IL_008d;
				default:
					CS$<>8__locals5 = new <>c__DisplayClass8_0();
					CS$<>8__locals5.<>4__this = this;
					num = ((((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScriptType() != (cfg.Cultivation.EScriptType)(1)) ? 1 : 0);
					break;
				case 3:
					{
						List<TextParagraph> list = Lang.GetTextParagraphs((string)(Lang.GetText((num2), (((byte)(0))) != 0)));
						CS$<>8__locals5.contentList = new List<(string, string)>(list.Count);
						List<TextParagraph>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0120:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00de;
										}
										num = 0;
										continue;
									}
									TextParagraph current = enumerator.Current;
									CS$<>8__locals5.contentList.Add((current.Title, current.Content));
									goto IL_0120;
									continue;
									end_IL_00de:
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
						switch (0)
						{
						}
						PopupData popupData = new PopupData
						{
							Title = Lang.GetText((1440007), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
							ContentPrefabPath = "VGameUI/Common/Prefabs/Item/ScrollRulesGroup.prefab",
							UIType = typeof(ScrollRulesGroup),
							SetupUIAction = CS$<>8__locals5.<OpenUpgradeTip>b__1,
							OkLabel = Lang.GetText((1440010), (((byte)(0))) != 0),
							Style = (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)),
							PopupState = (CommonPopupState)2,
							ConfirmBtnStyle = (BtnPopupStyle)(0),
							Callback = callback
						};
						TraceRt.ViewEnter((ExprUtility.Xor((-2077190169), (-1959876029))));
						UIHelper.ShowPopup((PopupData)(popupData));
						TraceRt.ViewExit();
						return;
					}
					IL_008d:
					num2 = num3;
					num = 3;
					break;
				}
			}
		}

		private void OnGuideFlowStart(Evt_NewbieGuideFlowStart evt)
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					action();
					return;
				case 2:
					return;
				case 1:
				{
					((CultivationSettlement_ScreenShowView)(this)).OpenUpgradeTip();
					System.Action completeCallback = evt.CompleteCallback;
					if (completeCallback == null)
					{
						action = completeCallback;
						num = 2;
					}
					else
					{
						action = completeCallback;
						num = 3;
					}
					break;
				}
				default:
					if (evt.GuideId == ExprUtility.Multiply((1971437075), (-984452589)))
					{
						num = 1;
						break;
					}
					return;
				}
			}
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			if (evt == null)
			{
				return;
			}
						goto __obf_state_727_default;
			__obf_state_727_0:
				if (evt.Type == (EGuideSpecialTargetType)2011)
				{
					goto __obf_state_727_1;
				}
				return;
			__obf_state_727_1:
				evt.Result = ((CultivationSettlement_ScreenShowViewBase)(this)).u_ComTips_UpgradeRectTransform;
				return;
			__obf_state_727_default:
				if (!(UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					goto __obf_state_727_0;
				}
				return;


		}

		private void RefreshUpgradeTipShow()
		{
			int num = 2;
			GameObject gameObject3 = default;
			bool flag2 = default;
			CultivationSettlementComponent cultivationSettlementComponent = default;
			bool flag = default;
			int num5 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				int num4;
				switch (num)
				{
				case 0:
					gameObject2 = gameObject3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0128;
				default:
				{
					flag2 = ((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).IsGuideCompleted((6001001));
					CultivationSettlementComponent cultivationSettlementComponent2 = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SettlementComp();
					if (cultivationSettlementComponent2 == null)
					{
						cultivationSettlementComponent = cultivationSettlementComponent2;
						num = 5;
					}
					else
					{
						cultivationSettlementComponent = cultivationSettlementComponent2;
						num = 4;
					}
					break;
				}
				case 6:
				{
					flag = (byte)num5 != 0;
					GameObject gameObject4 = ((UnityEngine.Component)(((CultivationSettlement_ScreenShowViewBase)(this)).u_ComTips_UpgradeRectTransform)).gameObject;
					if (_clickPopConfirm | flag2)
					{
						gameObject3 = gameObject4;
						num = 1;
					}
					else
					{
						gameObject3 = gameObject4;
						num = 0;
					}
					break;
				}
				case 5:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0101;
				case 4:
					num4 = (cultivationSettlementComponent.FinalSuccess ? 1 : 0);
					goto IL_0101;
				case 1:
					gameObject2 = gameObject3;
					num3 = (((flag ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0128;
				case 3:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_0101:
					num5 = num4;
					num = 6;
					break;
					IL_0128:
					num2 = num3;
					gameObject = gameObject2;
					num = 3;
					break;
				}
			}
		}
	}
}
