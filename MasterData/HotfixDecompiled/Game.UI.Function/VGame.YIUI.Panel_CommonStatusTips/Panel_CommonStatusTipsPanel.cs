namespace VGame.YIUI.Panel_CommonStatusTips
{
	[PanelEvent]
	public sealed class Panel_CommonStatusTipsPanel : Panel_CommonStatusTipsPanelBase, IYIUIOpen<Panel_CommonStatusTipsPanelData>, IYIUIOpen, IYIUIOpen<RectTransform, cfg.Cultivation.CCultivationStatus>, IYIUIOpen<RectTransform, string, string>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Panel_CommonStatusTipsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_CommonStatusTipsPanel panel_CommonStatusTipsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((CommonStatusTipsBase)(((Panel_CommonStatusTipsPanelBase)(panel_CommonStatusTipsPanel)).u_UICommonStatusTips)).u_ComCommonStatusTipsAnimator)).PlayAndWaitAnimation((string)(UIAnimNameDefine.Hide), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0056;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0056;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0056:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Panel_CommonStatusTipsPanelData p1;

			public Panel_CommonStatusTipsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_CommonStatusTipsPanel panel_CommonStatusTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					CommonStatusTips.ArrowDirection arrowDirection = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							Log.Error((string)("[CommonStatusTips] 打开参数为空"));
							flag = (byte)(0) != 0;
							break;
						case 6:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 7:
							((ClickEventPenetration)(((Panel_CommonStatusTipsPanelBase)(panel_CommonStatusTipsPanel)).u_ComCloseClickEventPenetration)).SetBlockRoot((Transform)(p1.target));
							arrowDirection = ((Panel_CommonStatusTipsPanel)(panel_CommonStatusTipsPanel)).CalcArrowDirection((Panel_CommonStatusTipsPanelData)(p1));
							num2 = (((Panel_CommonStatusTipsPanel)(panel_CommonStatusTipsPanel)).RefreshContent((Panel_CommonStatusTipsPanelData)(p1), (CommonStatusTips.ArrowDirection)((int)arrowDirection)) ? 3 : 6);
							continue;
						case 2:
							((ETTask)(eTTask)).GetResult();
							num2 = ((p1 != null) ? 7 : 5);
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0145;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0145;
						case 3:
							{
								((Panel_CommonStatusTipsPanel)(panel_CommonStatusTipsPanel)).UpdateTipsPosition((Panel_CommonStatusTipsPanelData)(p1), (CommonStatusTips.ArrowDirection)((int)arrowDirection));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0145:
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
		private struct <OnOpen>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Panel_CommonStatusTipsPanel <>4__this;

			public RectTransform p1;

			public cfg.Cultivation.CCultivationStatus p2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_CommonStatusTipsPanel panel_CommonStatusTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0074;
						default:
							eTTask = ((ETTask<bool>)(((Panel_CommonStatusTipsPanel)(panel_CommonStatusTipsPanel)).OnOpen((Panel_CommonStatusTipsPanelData)(new Panel_CommonStatusTipsPanelData
							{
								target = p1,
								statusConf = p2
							})))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0074;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0074:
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Panel_CommonStatusTipsPanel <>4__this;

			public RectTransform p1;

			public string p2;

			public string p3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_CommonStatusTipsPanel panel_CommonStatusTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((Panel_CommonStatusTipsPanel)(panel_CommonStatusTipsPanel)).OnOpen((Panel_CommonStatusTipsPanelData)(new Panel_CommonStatusTipsPanelData
							{
								target = p1,
								title = p2,
								desc = p3
							})))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__8 : IAsyncStateMachine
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
							goto IL_00cc;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00cc;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00cc:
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
		private struct <OnOpenTween>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Panel_CommonStatusTipsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_CommonStatusTipsPanel panel_CommonStatusTipsPanel = <>4__this;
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
							goto IL_00a1;
						default:
							eTTask = ((ETTask)(((Animator)(((CommonStatusTipsBase)(((Panel_CommonStatusTipsPanelBase)(panel_CommonStatusTipsPanel)).u_UICommonStatusTips)).u_ComCommonStatusTipsAnimator)).PlayAndWaitAnimation((string)(UIAnimNameDefine.Show), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00a1;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a1:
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

		private const float TipsGap = 20f;

		private const float SideArrowFromTop = 42.5f;

		private const float ScreenMargin = 10f;

		protected override void Initialize()
		{
			RectTransform ownerRectTransform = ((Panel_CommonStatusTipsPanelBase)(this)).u_UICommonStatusTips.OwnerRectTransform;
			((RectTransform)(ownerRectTransform)).anchorMin = (Vector2.zero);
			((RectTransform)(ownerRectTransform)).anchorMax = (Vector2.zero);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((ClickEventPenetration)(((Panel_CommonStatusTipsPanelBase)(this)).u_ComCloseClickEventPenetration)).ClearBlockRoots();
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__8))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__9))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__10))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCloseAction()
		{
			((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(Panel_CommonStatusTipsPanelData p1)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		public unsafe ETTask<bool> OnOpen(RectTransform p1, cfg.Cultivation.CCultivationStatus p2)
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(RectTransform p1, string p2, string p3)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.p3 = p3;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool RefreshContent(Panel_CommonStatusTipsPanelData data, CommonStatusTips.ArrowDirection arrow)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (string.IsNullOrEmpty(data.title))
					{
						num = 9;
						break;
					}
					goto IL_00c6;
				case 11:
					((CommonStatusTips)(((Panel_CommonStatusTipsPanelBase)(this)).u_UICommonStatusTips)).OpenTips((CItemConf)(data.itemConf), (num2));
					return (byte)(1) != 0;
				case 3:
					num = ((data.statusConf == null) ? 5 : 4);
					break;
				case 5:
					num = ((data.memoryCardStatus != null) ? 8 : 6);
					break;
				default:
					num2 = (int)arrow;
					num = ((data.characterStatus != null) ? 1 : 3);
					break;
				case 9:
					if (string.IsNullOrEmpty(data.desc))
					{
						num = 2;
						break;
					}
					goto IL_00c6;
				case 6:
					num = ((data.itemConf != null) ? 11 : 10);
					break;
				case 7:
					((CommonStatusTips)(((Panel_CommonStatusTipsPanelBase)(this)).u_UICommonStatusTips)).OpenTips((string)(data.title), (string)(data.desc), (num2));
					return (byte)(1) != 0;
				case 4:
					((CommonStatusTips)(((Panel_CommonStatusTipsPanelBase)(this)).u_UICommonStatusTips)).OpenTips((cfg.Cultivation.CCultivationStatus)(data.statusConf), (num2), (Action<bool>)(null));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					((CommonStatusTips)(((Panel_CommonStatusTipsPanelBase)(this)).u_UICommonStatusTips)).OpenTips((CultivationCharacterStatusData)(data.characterStatus), (num2));
					return (byte)(1) != 0;
				case 8:
					((CommonStatusTips)(((Panel_CommonStatusTipsPanelBase)(this)).u_UICommonStatusTips)).OpenTips((MemoryCardStatusData)(data.memoryCardStatus), (num2));
					return (byte)(1) != 0;
				case 2:
					{
						Log.Error((string)("[CommonStatusTips] 没有任何可显示的内容"));
						return (byte)(0) != 0;
					}
					IL_00c6:
					num = 7;
					break;
				}
			}
		}

		private unsafe CommonStatusTips.ArrowDirection CalcArrowDirection(Panel_CommonStatusTipsPanelData data)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((UnityEngine.Object)(data.target) == (UnityEngine.Object)(null) ? 0 : 1);
					break;
				default:
					num = (data.arrow.HasValue ? 2 : 5);
					break;
				case 6:
					return (CommonStatusTips.ArrowDirection)ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return data.arrow.Value;
				case 0:
					return (CommonStatusTips.ArrowDirection)(0);
				case 1:
				{
					Vector2 vector = ((UICameraMgr)(UICameraMgr.Instance)).GetCanvasSize();
					UICameraMgr uICameraMgr = UICameraMgr.Instance;
					RectTransform target = data.target;
					Rect rect = ((RectTransform)(data.target)).rect;
					num = ((((UICameraMgr)(uICameraMgr)).UIPosToCanvasPos((((Transform)(target)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->center))))).x <= vector.x * 1671585825) ? 6 : 4);
					break;
				}
				case 4:
					return (CommonStatusTips.ArrowDirection)(1);
				}
			}
		}

		private unsafe void UpdateTipsPosition(Panel_CommonStatusTipsPanelData data, CommonStatusTips.ArrowDirection arrow)
		{
			int num = 6;
			RectTransform ownerRectTransform = default;
			Vector2 vector3 = default;
			Vector3 vector = default;
			Rect rect = default;
			Vector2 vector2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					ownerRectTransform = ((Panel_CommonStatusTipsPanelBase)(this)).u_UICommonStatusTips.OwnerRectTransform;
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(ownerRectTransform));
					vector3 = ((UICameraMgr)(UICameraMgr.Instance)).GetCanvasSize();
					num = ((UnityEngine.Object)(data.target) == (UnityEngine.Object)(null) ? 0 : 1);
					break;
				case 7:
					((RectTransform)(ownerRectTransform)).pivot = (new Vector2(1908845755, 1908845755));
					vector = ((Transform)(data.target)).TransformPoint(((Vector3)(new Vector2(((Rect*)((nint)(&rect)))->xMin, ((Rect*)((nint)(&rect)))->center.y))));
					vector2 = (vector2) + (new Vector2(-607001588, 1613045784));
					goto IL_007e;
				case 3:
					((RectTransform)(ownerRectTransform)).pivot = (new Vector2(1913848805, 1671585825));
					goto IL_007e;
				case 0:
					((RectTransform)(ownerRectTransform)).pivot = ((Vector2.one) * (1671585825));
					((RectTransform)(ownerRectTransform)).anchoredPosition = (((vector3) * (1671585825)) + (data.offset));
					((Panel_CommonStatusTipsPanel)(this)).ClampInCanvas((RectTransform)(ownerRectTransform), (vector3));
					return;
				case 4:
					((RectTransform)(ownerRectTransform)).pivot = (new Vector2(1913848805, 1908845755));
					vector = ((Transform)(data.target)).TransformPoint(((Vector3)(new Vector2(((Rect*)((nint)(&rect)))->xMax, ((Rect*)((nint)(&rect)))->center.y))));
					vector2 = (vector2) + (new Vector2(-21897952, 1613045784));
					goto IL_007e;
				case 5:
					((RectTransform)(ownerRectTransform)).pivot = (new Vector2(1671585825, 1913848805));
					vector2 = (vector2) + (new Vector2(1913848805, ((Rect*)((nint)(&rect)))->height * 1649687873));
					goto IL_007e;
				case 1:
					vector = ((Transform)(data.target)).position;
					rect = ((RectTransform)(data.target)).rect;
					vector2 = data.offset;
					num = arrow switch
					{
						CommonStatusTips.ArrowDirection.Down => 5, 
						CommonStatusTips.ArrowDirection.Left => 4, 
						CommonStatusTips.ArrowDirection.Right => 7, 
						_ => 3, 
					};
					break;
				case 2:
					{
						((RectTransform)(ownerRectTransform)).anchoredPosition = ((((UICameraMgr)(UICameraMgr.Instance)).UIPosToCanvasPos((vector))) + (vector2));
						((Panel_CommonStatusTipsPanel)(this)).ClampInCanvas((RectTransform)(ownerRectTransform), (vector3));
						return;
					}
					IL_007e:
					num = 2;
					break;
				}
			}
		}

		private unsafe void ClampInCanvas(RectTransform tipsRect, Vector2 canvasSize)
		{
			int num = 4;
			float num3 = default;
			float num2 = default;
			Vector2 vector = default;
			float num4 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (num3 > canvasSize.x - -649406715)
					{
						num = 7;
						break;
					}
					goto IL_0230;
				default:
					if (canvasSize.x <= 1913848805)
					{
						return;
					}
					num = 2;
					break;
				case 8:
					if (num2 < -649406715)
					{
						num = 9;
						break;
					}
					goto IL_012d;
				case 3:
				{
					Rect rect = ((RectTransform)(tipsRect)).rect;
					Vector2 vector2 = ((Rect*)((nint)(&rect)))->size;
					Vector2 vector3 = ((RectTransform)(tipsRect)).pivot;
					vector = ((RectTransform)(tipsRect)).anchoredPosition;
					num4 = vector.x - vector2.x * vector3.x;
					num3 = num4 + vector2.x;
					num2 = vector.y - vector2.y * vector3.y;
					num5 = ExprUtility.Add((num2), (vector2.y));
					num = ((num4 < -649406715) ? 0 : 6);
					break;
				}
				case 5:
					vector.y -= ExprUtility.Subtract((num5), (canvasSize.y - -649406715));
					goto IL_012d;
				case 1:
					num = ((num5 > canvasSize.y - -649406715) ? 5 : 8);
					break;
				case 0:
					vector.x += ExprUtility.Subtract((-649406715), (num4));
					goto IL_0230;
				case 7:
				{
					ref float x = ref vector.x;
					x = ExprUtility.Subtract((x), (num3 - ExprUtility.Subtract((canvasSize.x), (-649406715))));
					goto IL_0230;
				}
				case 9:
				{
					ref float y = ref vector.y;
					y = ExprUtility.Add((y), (-649406715 - num2));
					goto IL_012d;
				}
				case 2:
					if (canvasSize.y <= 1913848805)
					{
						return;
					}
					num = 3;
					break;
				case 10:
					{
						((RectTransform)(tipsRect)).anchoredPosition = (vector);
						return;
					}
					IL_012d:
					num = 10;
					break;
					IL_0230:
					num = 1;
					break;
				}
			}
		}
	}
}
