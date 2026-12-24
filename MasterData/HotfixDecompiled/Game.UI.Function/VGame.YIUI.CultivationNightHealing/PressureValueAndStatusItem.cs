namespace VGame.YIUI.CultivationNightHealing
{
	public sealed class PressureValueAndStatusItem : PressureValueAndStatusItemBase, IUIBasePoolable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseDetails>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PressureValueAndStatusItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PressureValueAndStatusItem pressureValueAndStatusItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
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
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008e;
						default:
							eTTask = ((ETTask)(((CommonStatusTips)(((PressureValueAndStatusItemBase)(pressureValueAndStatusItem)).u_UICommonStatusTips)).CloseTips())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_008e;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_008e:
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
		private struct <OnCloseTween>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PressureValueAndStatusItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PressureValueAndStatusItem pressureValueAndStatusItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((PressureValueAndStatusItemBase)(pressureValueAndStatusItem)).u_ComPressureValueAndStatusItemAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_010a;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010a;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_010a:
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
		private struct <OnOpenTween>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PressureValueAndStatusItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PressureValueAndStatusItem pressureValueAndStatusItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							eTTask = ((ETTask)(((Animator)(((PressureValueAndStatusItemBase)(pressureValueAndStatusItem)).u_ComPressureValueAndStatusItemAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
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
		private struct <StatusClickCallback>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PressureValueAndStatusItem <>4__this;

			public CultivationStatusBrief healingBrief;

			public CultivationCharacterStatusData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PressureValueAndStatusItem pressureValueAndStatusItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
						{
							bool flag = pressureValueAndStatusItem._healingBrief == healingBrief;
							pressureValueAndStatusItem._healingBrief = healingBrief;
							num2 = (flag ? 7 : 4);
							break;
						}
						case 4:
							((PressureValueAndStatusItem)(pressureValueAndStatusItem)).Open((CultivationCharacterStatusData)(data), (CultivationStatusBrief)(healingBrief));
							((NightHealingView)(pressureValueAndStatusItem._developer)).SetClickableBtn((((byte)(1))) != 0);
							goto end_IL_0037;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_0139;
						case 9:
							((ETTask)(((CommonStatusTips)(((PressureValueAndStatusItemBase)(pressureValueAndStatusItem)).u_UICommonStatusTips)).CloseTips())).Coroutine();
							((NightHealingView)(pressureValueAndStatusItem._developer)).SetClickableBtn((((byte)(0))) != 0);
							goto end_IL_0037;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0199;
						case 7:
							num2 = (((UIBase)(((PressureValueAndStatusItemBase)(pressureValueAndStatusItem)).u_UICommonStatusTips)).ActiveSelf ? 9 : 0);
							break;
						case 6:
							eTTask = ((ETTask)(pressureValueAndStatusItem.ClickCallback(pressureValueAndStatusItem, healingBrief))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_0199;
						case 0:
							((PressureValueAndStatusItem)(pressureValueAndStatusItem)).Open((CultivationCharacterStatusData)(data), (CultivationStatusBrief)(healingBrief));
							((NightHealingView)(pressureValueAndStatusItem._developer)).SetClickableBtn((((byte)(1))) != 0);
							goto end_IL_0037;
						default:
							{
								if (((NightHealingView)(pressureValueAndStatusItem._developer))._currentPressureValueAndStatusItem != pressureValueAndStatusItem)
								{
									num2 = 6;
									break;
								}
								goto IL_0139;
							}
							IL_0139:
							num2 = 8;
							break;
							IL_0199:
							num2 = 1;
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

		private Func<PressureValueAndStatusItem, CultivationStatusBrief, ETTask> ClickCallback;

		private List<CultivationCharacterStatusData> _dataList = new List<CultivationCharacterStatusData>();

		private YIUILoopScroll<CultivationCharacterStatusData, CultivationStatusBrief> _loop;

		private CultivationStatusBrief _lastBrief;

		private Vector2 originAcherPos;

		private bool isOpen;

		private readonly float ItemHeight = -51735283;

		private readonly float MaxHeight = 1025690109;

		private readonly float ArrowHeight = -1059642007;

		private readonly int collapseMaxShowNum = 2;

		private NightHealingView _developer;

		private CultivationStatusBrief _healingBrief;

		private bool _layoutForced;

		public int Position { get; private set; }

		protected override void Initialize()
		{
			_loop = new YIUILoopScroll<CultivationCharacterStatusData, CultivationStatusBrief>(((PressureValueAndStatusItemBase)(this)).u_ComStatesLoopVerticalScrollRect, StatusItemRender);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((ETTask)(((PressureValueAndStatusItem)(this)).OnCloseTween())).Coroutine();
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEventOpenListAction()
		{
						goto __obf_state_778_default;
			__obf_state_778_0:
				isOpen = (isOpen ? 1 : 0) == 0;
				((PressureValueAndStatusItem)(this)).UpdateStatusScrollHeight();
				((GameObject)(((UnityEngine.Component)(((Transform)(((PressureValueAndStatusItemBase)(this)).u_ComArrowBtnsRectTransform)).GetChild((0)))).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((GameObject)(((UnityEngine.Component)(((Transform)(((PressureValueAndStatusItemBase)(this)).u_ComArrowBtnsRectTransform)).GetChild((1)))).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_014b;
			__obf_state_778_1:
				((ETTask)(((CommonStatusTips)(((PressureValueAndStatusItemBase)(this)).u_UICommonStatusTips)).CloseTips())).Coroutine();
				goto IL_0112;
			__obf_state_778_default:
				if (((UIBase)(((PressureValueAndStatusItemBase)(this)).u_UICommonStatusTips)).ActiveSelf)
				{
					goto __obf_state_778_1;
				}
				goto IL_0112;
			__obf_state_778_4:
				if (!isOpen)
				{
					goto __obf_state_778_0;
				}
				goto IL_014b;
			__obf_state_778_3:
				{
					((ETTask)(((PressureValueAndStatusItem)(this)).OnOpenTween())).Coroutine();
					return;
				}
			IL_014b:
				goto __obf_state_778_3;
			IL_0112:
				goto __obf_state_778_4;


		}

		protected override void OnEventCloseListAction()
		{
						goto __obf_state_779_default;
			__obf_state_779_default:
				if (((UIBase)(((PressureValueAndStatusItemBase)(this)).u_UICommonStatusTips)).ActiveSelf)
				{
					goto __obf_state_779_1;
				}
				goto IL_0053;
			__obf_state_779_1:
				((ETTask)(((CommonStatusTips)(((PressureValueAndStatusItemBase)(this)).u_UICommonStatusTips)).CloseTips())).Coroutine();
				goto IL_0053;
			__obf_state_779_6:
				if (isOpen)
				{
					goto __obf_state_779_2;
				}
				goto IL_0063;
			__obf_state_779_5:
				((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((PressureValueAndStatusItemBase)(this)).u_ComStatesLoopVerticalScrollRect)).vertical = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				goto IL_004b;
			__obf_state_779_0:
				((PressureValueAndStatusItem)(this)).UpdateStatusScrollHeight();
				((GameObject)(((UnityEngine.Component)(((Transform)(((PressureValueAndStatusItemBase)(this)).u_ComArrowBtnsRectTransform)).GetChild((0)))).gameObject)).SetActive((((byte)(1))) != 0);
				((GameObject)(((UnityEngine.Component)(((Transform)(((PressureValueAndStatusItemBase)(this)).u_ComArrowBtnsRectTransform)).GetChild((1)))).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_0063;
			__obf_state_779_2:
				isOpen = (isOpen ? 1 : 0) == 0;
				((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((PressureValueAndStatusItemBase)(this)).u_ComStatesLoopVerticalScrollRect)).ScrollToCellImmediately((ExprUtility.Multiply((-1691519837), (0))));
				if (ItemHeight * (float)_dataList.Count > MaxHeight)
				{
					goto __obf_state_779_5;
				}
				goto IL_004b;
			__obf_state_779_4:
				{
					((ETTask)(((PressureValueAndStatusItem)(this)).OnOpenTween())).Coroutine();
					return;
				}
			IL_004b:
				goto __obf_state_779_0;
			IL_0053:
				goto __obf_state_779_6;
			IL_0063:
				goto __obf_state_779_4;


		}

		public void InitData(NightHealingView developer, Func<PressureValueAndStatusItem, CultivationStatusBrief, ETTask> callback, int position)
		{
			_developer = developer;
			ClickCallback = callback;
			((PressureValueAndStatusItem)(this)).Position = (position);
		}

		public void RefreshData(int pressure, int pressureMax, List<CultivationCharacterStatusData> dataList)
		{
						goto __obf_state_780_default;
			__obf_state_780_1:
				if (_dataList.Count == 0)
				{
					goto IL_003d;
				}
				goto __obf_state_780_5;
			__obf_state_780_default:
				((PressureValueItem)(((PressureValueAndStatusItemBase)(this)).u_UIPressureValueItem)).UpdatePressure((pressure), (pressureMax));
				_dataList = dataList;
				if (_dataList != null)
				{
					goto __obf_state_780_1;
				}
				goto IL_003d;
			__obf_state_780_0:
				((UIBase)(((PressureValueAndStatusItemBase)(this)).u_UICommonStatusTips)).SetActive((((byte)(0))) != 0);
				return;
			__obf_state_780_5:
				if (!_layoutForced)
				{
					goto __obf_state_780_2;
				}
				goto IL_006d;
			__obf_state_780_2:
				_layoutForced = (byte)(1) != 0;
				Canvas.ForceUpdateCanvases();
				goto IL_006d;
			__obf_state_780_3:
				{
					((YIUILoopScroll<CultivationCharacterStatusData, CultivationStatusBrief>)(_loop)).SetDataRefresh((IList<CultivationCharacterStatusData>)(_dataList));
					((PressureValueAndStatusItem)(this)).InitComponents();
					return;
				}
			IL_006d:
				goto __obf_state_780_3;
			IL_003d:
				goto __obf_state_780_0;


		}

		private void StatusItemRender(int index, CultivationCharacterStatusData data, CultivationStatusBrief item, bool select)
		{
			((CultivationStatusBrief)(item)).UpdateCharacterStatus((CultivationCharacterStatusData)(data));
			((CultivationStatusBrief)(item)).SetCharacterStatusClick((Func<CultivationCharacterStatusData, CultivationStatusBrief, ETTask>)(new Func<CultivationCharacterStatusData, CultivationStatusBrief, ETTask>(StatusClickCallback)));
		}

		[AsyncStateMachine(typeof(<StatusClickCallback>d__27))]
		private unsafe ETTask StatusClickCallback(CultivationCharacterStatusData data, CultivationStatusBrief healingBrief)
		{
			<StatusClickCallback>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.healingBrief = healingBrief;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void Open(CultivationCharacterStatusData data, CultivationStatusBrief healingBrief)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((Transform)(OwnerRectTransform)).SetAsLastSibling();
					((Transform)(((PressureValueAndStatusItemBase)(this)).u_UICommonStatusTips.OwnerRectTransform)).position = (((Transform)(healingBrief.OwnerRectTransform)).position);
					num = ((((PressureValueAndStatusItem)(this)).Position > (1)) ? 0 : 2);
					break;
				case 0:
				{
					RectTransform ownerRectTransform2 = ((PressureValueAndStatusItemBase)(this)).u_UICommonStatusTips.OwnerRectTransform;
					((RectTransform)(ownerRectTransform2)).anchoredPosition = ((((RectTransform)(ownerRectTransform2)).anchoredPosition) + (CultivationConstants.NightHealingStatusDetailShiftRight));
					((CommonStatusTips)(((PressureValueAndStatusItemBase)(this)).u_UICommonStatusTips)).OpenTips((CultivationCharacterStatusData)(data), (ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				}
				case 2:
				{
					RectTransform ownerRectTransform = ((PressureValueAndStatusItemBase)(this)).u_UICommonStatusTips.OwnerRectTransform;
					((RectTransform)(ownerRectTransform)).anchoredPosition = ((((RectTransform)(ownerRectTransform)).anchoredPosition) + (CultivationConstants.NightHealingStatusDetailShiftLeft));
					((CommonStatusTips)(((PressureValueAndStatusItemBase)(this)).u_UICommonStatusTips)).OpenTips((CultivationCharacterStatusData)(data), (0));
					return;
				}
				}
			}
		}

		private void InitComponents()
		{
			bool flag = _dataList.Count > collapseMaxShowNum;
			((GameObject)(((UnityEngine.Component)(((PressureValueAndStatusItemBase)(this)).u_ComArrowBtnsRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
			((PressureValueAndStatusItem)(this)).UpdateStatusScrollHeight();
			originAcherPos = ((RectTransform)(((PressureValueAndStatusItemBase)(this)).u_ComLayoutParentRectTransform)).anchoredPosition;
			((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((PressureValueAndStatusItemBase)(this)).u_ComStatesLoopVerticalScrollRect)).content)).offsetMin = (Vector2.zero);
			((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((PressureValueAndStatusItemBase)(this)).u_ComStatesLoopVerticalScrollRect)).content)).offsetMax = (Vector2.zero);
		}

		private void UpdateStatusScrollHeight()
		{
			int num = 6;
			float num2 = default;
			float num5 = default;
			float num3 = default;
			while (true)
			{
				float num4;
				float num7;
				switch (num)
				{
				case 11:
					if (ItemHeight * (float)_dataList.Count > MaxHeight)
					{
						num4 = MaxHeight;
						goto IL_01e5;
					}
					num = 10;
					break;
				case 3:
					num7 = ExprUtility.Multiply((ItemHeight), (_dataList.Count));
					goto IL_01f1;
				default:
					num2 = 1913848805;
					num = (isOpen ? 11 : 4);
					break;
				case 4:
				{
					float num6 = ItemHeight * (float)collapseMaxShowNum;
					if (!(ItemHeight * (float)_dataList.Count > num6))
					{
						num = 3;
						break;
					}
					num7 = num6;
					goto IL_01f1;
				}
				case 5:
					num2 = num5;
					goto IL_0194;
				case 8:
					if (_dataList.Count > collapseMaxShowNum)
					{
						num = 0;
						break;
					}
					goto IL_0181;
				case 0:
					num2 += ArrowHeight;
					goto IL_0181;
				case 7:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((PressureValueAndStatusItemBase)(this)).u_ComStatesLoopVerticalScrollRect)).vertical = (((byte)(1))) != 0;
					goto IL_0046;
				case 2:
					((RectTransform)(((PressureValueAndStatusItemBase)(this)).u_ComStatusScrollRectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(1), (num2));
					if (ItemHeight * (float)_dataList.Count > MaxHeight)
					{
						num = 7;
						break;
					}
					goto IL_0046;
				case 10:
					num4 = ExprUtility.Multiply((ItemHeight), (_dataList.Count));
					goto IL_01e5;
				case 9:
					num2 = num3;
					goto IL_0194;
				case 1:
					{
						((RectTransform)(((PressureValueAndStatusItemBase)(this)).u_ComLayoutParentRectTransform)).anchoredPosition = (new Vector2(1913848805, (0f - num2) / -1492999995));
						return;
					}
					IL_0046:
					num = 8;
					break;
					IL_01e5:
					num3 = num4;
					num = 9;
					break;
					IL_0181:
					num = 1;
					break;
					IL_0194:
					num = 2;
					break;
					IL_01f1:
					num5 = num7;
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<CloseDetails>d__31))]
		public unsafe ETTask CloseDetails()
		{
			<CloseDetails>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__32))]
		public unsafe ETTask OnOpenTween()
		{
			<OnOpenTween>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__33))]
		public unsafe ETTask OnCloseTween()
		{
			<OnCloseTween>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnRelease()
		{
			int num = 2;
			YIUILoopScroll<CultivationCharacterStatusData, CultivationStatusBrief> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((YIUILoopScroll<CultivationCharacterStatusData, CultivationStatusBrief>)(yIUILoopScroll)).ClearCells();
					return;
				}
				YIUILoopScroll<CultivationCharacterStatusData, CultivationStatusBrief> loop = _loop;
				if (loop == null)
				{
					yIUILoopScroll = loop;
					num = 0;
				}
				else
				{
					yIUILoopScroll = loop;
					num = 1;
				}
			}
		}
	}
}
