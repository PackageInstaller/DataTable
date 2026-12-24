namespace VGame.YIUI.AssistCardStarUpgrade
{
	[PanelEvent]
	public sealed class AssistCardStarUpgradePanel : AssistCardStarUpgradePanelBase, IYIUIOpen<AssistCardStarUpgradeOpenArgs>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssistCardStarUpgradePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardStarUpgradePanel assistCardStarUpgradePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 4);
					ETTask eTTask = default;
					BaseView baseView = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e6;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
						{
							ETTask[] array = new ETTask[2];
							array[0] = ((AssistCardStarUpgradePanel)(assistCardStarUpgradePanel)).<>n__0();
							array[1] = ((UIBase)(baseView)).PlayByAnimEventHide();
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01e6;
						}
						case 0:
							eTTask = ((ETTask)(((AssistCardStarUpgradePanel)(assistCardStarUpgradePanel)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0090;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0090;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							baseView = ((AssistCardStarUpgradePanel)(assistCardStarUpgradePanel)).GetActiveView();
							num2 = ((baseView == null) ? 0 : 9);
							continue;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 1);
							continue;
						case 2:
							((ETTask)(eTTask)).GetResult();
							break;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0090:
							num2 = 2;
							continue;
							IL_01e6:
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
		private struct <OnOpen>d__12 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0076;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0076;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0076:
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

			public AssistCardStarUpgradeOpenArgs args;

			public AssistCardStarUpgradePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardStarUpgradePanel assistCardStarUpgradePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 14 : 12);
					ETTask<AssistCardLvUpgradeView> eTTask2 = default;
					bool flag2 = default;
					AssistCardStarUpgradePanel assistCardStarUpgradePanel4 = default;
					ETTask<AssistCardStarUpgradeView> eTTask = default;
					AssistCardStarUpgradePanel assistCardStarUpgradePanel2 = default;
					int num3 = default;
					AssistCardStarUpgradeOpenArgs assistCardStarUpgradeOpenArgs = default;
					object obj = default;
					while (true)
					{
						object obj2;
						AssistCardStarUpgradePanel assistCardStarUpgradePanel3;
						int num4;
						switch (num2)
						{
						case 15:
							flag = (byte)(0) != 0;
							break;
						case 4:
							eTTask2 = ((ETTask<AssistCardLvUpgradeView>)(((BasePanel)(assistCardStarUpgradePanel)).OpenViewAsync<AssistCardLvUpgradeView, Item_AssistCardData>((Item_AssistCardData)(args.Card)))).GetAwaiter();
							if (!((ETTask<AssistCardLvUpgradeView>)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_009c;
						case 0:
							((AssistCardStarUpgradePanel)(assistCardStarUpgradePanel)).EnergyTotalSlots = (args.EnergyTotalSlots);
							flag2 = args.Mode == (EAssistCardUpgradeMode)(0);
							if (!flag2)
							{
								assistCardStarUpgradePanel4 = assistCardStarUpgradePanel;
								num2 = 8;
							}
							else
							{
								assistCardStarUpgradePanel4 = assistCardStarUpgradePanel;
								num2 = 1;
							}
							continue;
						case 9:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((AssistCardStarUpgradePanelBase)(assistCardStarUpgradePanel2)).ApplyStateUp((AssistCardStarUpgradePanelBase.EUp)(num3));
							num2 = ((!flag2) ? 11 : 4);
							continue;
						case 14:
							eTTask2 = (ETTask<AssistCardLvUpgradeView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 7:
						{
							AssistCardStarUpgradeOpenArgs assistCardStarUpgradeOpenArgs2 = args;
							if (assistCardStarUpgradeOpenArgs2 == null)
							{
								assistCardStarUpgradeOpenArgs = assistCardStarUpgradeOpenArgs2;
								num2 = 17;
							}
							else
							{
								assistCardStarUpgradeOpenArgs = assistCardStarUpgradeOpenArgs2;
								num2 = 10;
							}
							continue;
						}
						case 13:
							eTTask = (ETTask<AssistCardStarUpgradeView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0151;
						case 10:
							obj2 = assistCardStarUpgradeOpenArgs.Card;
							goto IL_0371;
						case 17:
							obj2 = null;
							goto IL_0371;
						default:
							num2 = ((num == (1)) ? 13 : 7);
							continue;
						case 1:
							assistCardStarUpgradePanel3 = assistCardStarUpgradePanel4;
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_039b;
						case 6:
						{
							AssistCardLvUpgradeView lvView = ((ETTask<AssistCardLvUpgradeView>)(eTTask2)).GetResult();
							assistCardStarUpgradePanel._lvView = lvView;
							((AssistCardStarUpgradePanel)(assistCardStarUpgradePanel)).RefreshLvButtonsState();
							flag = assistCardStarUpgradePanel._lvView != null;
							break;
						}
						case 8:
							assistCardStarUpgradePanel3 = assistCardStarUpgradePanel4;
							num4 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_039b;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 11:
							eTTask = ((ETTask<AssistCardStarUpgradeView>)(((BasePanel)(assistCardStarUpgradePanel)).OpenViewAsync<AssistCardStarUpgradeView, Item_AssistCardData>((Item_AssistCardData)(args.Card)))).GetAwaiter();
							if (!((ETTask<AssistCardStarUpgradeView>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0151;
						case 16:
							num2 = ((obj != null) ? 0 : 15);
							continue;
						case 3:
							{
								AssistCardStarUpgradeView starView = ((ETTask<AssistCardStarUpgradeView>)(eTTask)).GetResult();
								assistCardStarUpgradePanel._starView = starView;
								((AssistCardStarUpgradePanel)(assistCardStarUpgradePanel)).RefreshStarButtonsState();
								flag = assistCardStarUpgradePanel._starView != null;
								break;
							}
							IL_009c:
							num2 = 6;
							continue;
							IL_039b:
							num3 = num4;
							assistCardStarUpgradePanel2 = assistCardStarUpgradePanel3;
							num2 = 2;
							continue;
							IL_0371:
							obj = obj2;
							num2 = 16;
							continue;
							IL_0151:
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

		private AssistCardLvUpgradeView _lvView;

		private AssistCardStarUpgradeView _starView;

		public int EnergyTotalSlots { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((AssistCardStarUpgradePanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/AssistCardStarUpgrade/Prefabs/AssistCardLvUpgradeView.prefab");
			lstRes.Add("VGameUI/AssistCardStarUpgrade/Prefabs/AssistCardStarUpgradeView.prefab");
		}

		protected override void Initialize()
		{
			((Btn_Common_Big)(((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Big_1)).SetBtnAction((UnityAction)(new UnityAction(OnClickAutoSelect)));
			((Btn_Common_Big)(((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Big_2)).SetBtnAction((UnityAction)(new UnityAction(OnClickConfirm)));
			((Btn_Common_Mid)(((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Mid)).SetBtnAction((UnityAction)(new UnityAction(OnClickReset)));
			((Btn_Common_Big)(((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Big_1)).SetBtnAudio((ExprUtility.Multiply((-1069760157), (-1056315117))));
			((Btn_Common_Big)(((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Big_2)).SetBtnAudio((ExprUtility.Multiply((-1048512837), (-636274648))));
			((Btn_Common_Mid)(((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Mid)).SetBtnAudio((ExprUtility.Xor((-380937662), (-380948613))));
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
			_lvView = null;
			_starView = null;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		public unsafe ETTask<bool> OnOpen(AssistCardStarUpgradeOpenArgs args)
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__14))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private BaseView GetActiveView()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((UIBase)(_starView)).ActiveSelf)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					return _lvView;
				case 1:
					if (((UIBase)(_lvView)).ActiveSelf)
					{
						num = 5;
						continue;
					}
					goto IL_0086;
				case 4:
					return _starView;
				case 3:
					if (_starView != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						if (_lvView != null)
						{
							num = 1;
							continue;
						}
						goto IL_0086;
					}
					IL_0086:
					num = 3;
					continue;
				}
				break;
			}
			return null;
		}

		protected override void OnEventBtnCloseAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
		}

		public void RefreshLvButtonsState()
		{
			int num = 3;
			Btn_Common_Mid btn_Common_Mid3 = default;
			Btn_Common_Big btn_Common_Big8 = default;
			int num11 = default;
			bool flag = default;
			Btn_Common_Big btn_Common_Big3 = default;
			int num9 = default;
			Btn_Common_Big btn_Common_Big5 = default;
			int num5 = default;
			Btn_Common_Big btn_Common_Big = default;
			int num3 = default;
			Btn_Common_Mid btn_Common_Mid = default;
			int num2 = default;
			while (true)
			{
				int num4;
				Btn_Common_Mid btn_Common_Mid2;
				int num10;
				int num7;
				Btn_Common_Big btn_Common_Big6;
				int num8;
				Btn_Common_Big btn_Common_Big4;
				int num6;
				switch (num)
				{
				case 10:
					num4 = (((AssistCardLvUpgradeView)(_lvView)).HasAnyExpItem() ? 1 : 0);
					goto IL_01b9;
				case 7:
					num = (((AssistCardLvUpgradeView)(_lvView)).IsMaxLevel ? 4 : 10);
					break;
				case 15:
					btn_Common_Mid2 = btn_Common_Mid3;
					num10 = 1;
					goto IL_023e;
				default:
					if (_lvView != null)
					{
						num = 7;
						break;
					}
					return;
				case 1:
				{
					((Btn_Common_Big)(btn_Common_Big8)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(num11));
					Btn_Common_Mid btn_Common_Mid4 = ((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Mid;
					if (!flag)
					{
						btn_Common_Mid3 = btn_Common_Mid4;
						num = 16;
					}
					else
					{
						btn_Common_Mid3 = btn_Common_Mid4;
						num = 15;
					}
					break;
				}
				case 6:
					num7 = (((AssistCardLvUpgradeView)(_lvView)).HasSelectedExpItem() ? 1 : 0);
					goto IL_01c5;
				case 9:
					btn_Common_Big6 = btn_Common_Big3;
					num8 = 2;
					goto IL_0215;
				case 16:
					btn_Common_Mid2 = btn_Common_Mid3;
					num10 = 2;
					goto IL_023e;
				case 13:
				{
					bool flag2 = (byte)num9 != 0;
					Btn_Common_Big btn_Common_Big7 = ((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Big_2;
					if (!flag2)
					{
						btn_Common_Big5 = btn_Common_Big7;
						num = 2;
					}
					else
					{
						btn_Common_Big5 = btn_Common_Big7;
						num = 8;
					}
					break;
				}
				case 5:
					btn_Common_Big6 = btn_Common_Big3;
					num8 = 1;
					goto IL_0215;
				case 4:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b9;
				case 8:
					btn_Common_Big4 = btn_Common_Big5;
					num6 = 0;
					goto IL_01ec;
				case 14:
					num7 = 0;
					goto IL_01c5;
				case 2:
					btn_Common_Big4 = btn_Common_Big5;
					num6 = 2;
					goto IL_01ec;
				case 12:
					flag = (byte)num5 != 0;
					num = ((!flag) ? 14 : 6);
					break;
				case 0:
				{
					((Btn_Common_Big)(btn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(num3));
					Btn_Common_Big btn_Common_Big2 = ((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Big_1;
					if (!flag)
					{
						btn_Common_Big3 = btn_Common_Big2;
						num = 9;
					}
					else
					{
						btn_Common_Big3 = btn_Common_Big2;
						num = 5;
					}
					break;
				}
				case 11:
					{
						((Btn_Common_Mid)(btn_Common_Mid)).SetBtnState((Btn_Common_MidBase.Etype)(num2));
						return;
					}
					IL_01b9:
					num5 = num4;
					num = 12;
					break;
					IL_01ec:
					num3 = num6;
					btn_Common_Big = btn_Common_Big4;
					num = 0;
					break;
					IL_023e:
					num2 = num10;
					btn_Common_Mid = btn_Common_Mid2;
					num = 11;
					break;
					IL_0215:
					num11 = num8;
					btn_Common_Big8 = btn_Common_Big6;
					num = 1;
					break;
					IL_01c5:
					num9 = num7;
					num = 13;
					break;
				}
			}
		}

		public void RefreshStarButtonsState()
		{
			int num = 5;
			Btn_Common_Big btn_Common_Big3 = default;
			int num3 = default;
			Btn_Common_Big btn_Common_Big = default;
			int num2 = default;
			while (true)
			{
				int num5;
				Btn_Common_Big btn_Common_Big4;
				int num4;
				switch (num)
				{
				default:
					if (_starView == null)
					{
						return;
					}
					num = 4;
					break;
				case 7:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00db;
				case 0:
					btn_Common_Big4 = btn_Common_Big3;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ff;
				case 1:
					num5 = (((AssistCardStarUpgradeView)(_starView)).IsMaterialEnough() ? 1 : 0);
					goto IL_00db;
				case 4:
					num = ((!((AssistCardStarUpgradeView)(_starView)).IsMaxStar) ? 1 : 7);
					break;
				case 3:
					btn_Common_Big4 = btn_Common_Big3;
					num4 = 2;
					goto IL_00ff;
				case 2:
				{
					bool flag = (byte)num3 != 0;
					Btn_Common_Big btn_Common_Big2 = ((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Big_2;
					if (!flag)
					{
						btn_Common_Big3 = btn_Common_Big2;
						num = 3;
					}
					else
					{
						btn_Common_Big3 = btn_Common_Big2;
						num = 0;
					}
					break;
				}
				case 6:
					{
						((Btn_Common_Big)(btn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(num2));
						return;
					}
					IL_00ff:
					num2 = num4;
					btn_Common_Big = btn_Common_Big4;
					num = 6;
					break;
					IL_00db:
					num3 = num5;
					num = 2;
					break;
				}
			}
		}

		private void OnClickAutoSelect()
		{
						goto __obf_state_1069_default;
			__obf_state_1069_default:
				if (_lvView != null)
				{
					goto __obf_state_1069_2;
				}
				return;
			__obf_state_1069_1:
				((AssistCardLvUpgradeView)(_lvView)).AutoSelect();
				return;
			__obf_state_1069_2:
				if (((UIBase)(_lvView)).ActiveSelf)
				{
					goto __obf_state_1069_1;
				}
				return;


		}

		private void OnClickReset()
		{
						goto __obf_state_1070_default;
			__obf_state_1070_0:
				{
					((AssistCardLvUpgradeView)(_lvView)).ResetSelect();
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Xor((-1711799977), (-1658003933))));
					UIHelper.ShowTips((string)("升级材料已重置"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_1070_1:
				if (((UIBase)(_lvView)).ActiveSelf)
				{
					goto __obf_state_1070_0;
				}
				return;
			__obf_state_1070_default:
				if (_lvView != null)
				{
					goto __obf_state_1070_1;
				}
				return;


		}

		private void OnClickConfirm()
		{
						goto __obf_state_1071_default;
			__obf_state_1071_3:
				((AssistCardLvUpgradeView)(_lvView)).ConfirmUpgrade();
				return;
			__obf_state_1071_default:
				if (_lvView != null)
				{
					goto __obf_state_1071_0;
				}
				goto IL_008a;
			__obf_state_1071_4:
				if (((UIBase)(_starView)).ActiveSelf)
				{
					goto __obf_state_1071_5;
				}
				return;
			__obf_state_1071_5:
				((AssistCardStarUpgradeView)(_starView)).ConfirmStarUpgrade();
				return;
			__obf_state_1071_0:
				if (((UIBase)(_lvView)).ActiveSelf)
				{
					goto __obf_state_1071_3;
				}
				goto IL_008a;
			__obf_state_1071_1:
				{
					if (_starView != null)
					{
						goto __obf_state_1071_4;
					}
					return;
				}
			IL_008a:
				goto __obf_state_1071_1;


		}
	}
}
