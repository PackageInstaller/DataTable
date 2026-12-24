namespace VGame.YIUI.PlotRecapPopup
{
	[PanelEvent]
	public sealed class PlotRecapPopupPanel : PlotRecapPopupPanelBase, IYIUIOpen<PlotRecapPopupData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClosePanel>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPopupPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPopupPanel plotRecapPopupPanel = <>4__this;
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
							goto IL_00b8;
						default:
							eTTask = ((ETTask)(((BasePanel)(plotRecapPopupPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b8;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b8:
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
		private struct <OnButtonClick>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPopupPanel <>4__this;

			public MessageBoxStyle style;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPopupPanel plotRecapPopupPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 12 : 2);
					ETTask eTTask = default;
					object obj2 = default;
					PlotRecapPopupData plotRecapPopupData = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							num2 = ((obj2 != null) ? 4 : 3);
							continue;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 9);
							continue;
						case 1:
						{
							PlotRecapPopupData popupData = plotRecapPopupPanel.m_PopupData;
							if (popupData == null)
							{
								plotRecapPopupData = popupData;
								num2 = 6;
							}
							else
							{
								plotRecapPopupData = popupData;
								num2 = 11;
							}
							continue;
						}
						case 11:
							obj = plotRecapPopupData.Callback;
							break;
						case 6:
							obj = null;
							break;
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 3:
							eTTask = ((ETTask)(((PlotRecapPopupPanel)(plotRecapPopupPanel)).ClosePanel())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0193;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0193;
						case 4:
							eTTask = ((ETTask)(plotRecapPopupPanel.m_PopupData.Callback(style, plotRecapPopupPanel.ClosePanel))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0100;
						case 2:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0100;
							}
							IL_0100:
							num2 = 8;
							continue;
							IL_0193:
							num2 = 10;
							continue;
						}
						obj2 = obj;
						num2 = 0;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PlotRecapPopupPanel <>4__this;

			public PlotRecapPopupData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPopupPanel plotRecapPopupPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 13 : 10);
					ETTask<PlotInfoPopUpView> eTTask2 = default;
					ETTask<PopUpInfoMixView> eTTask = default;
					PlotRecapPopupData.EContentMode mode = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask2 = ((ETTask<PlotInfoPopUpView>)(((BasePanel)(plotRecapPopupPanel)).OpenViewAsync<PlotInfoPopUpView, PersonalStoryDisplayData, PlotInfoPopUpViewBase.ETwomodes>((PersonalStoryDisplayData)(data.DisplayData), (PlotInfoPopUpViewBase.ETwomodes)((int)data.TwoMode)))).GetAwaiter();
							if (!((ETTask<PlotInfoPopUpView>)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0111;
						case 1:
						{
							PopUpInfoMixView mixInfoView = ((ETTask<PopUpInfoMixView>)(eTTask)).GetResult();
							plotRecapPopupPanel.m_MixInfoView = mixInfoView;
							goto IL_0105;
						}
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							eTTask2 = (ETTask<PlotInfoPopUpView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0111;
						case 9:
							flag = (byte)(1) != 0;
							break;
						default:
							num2 = ((num != (1)) ? 2 : 11);
							continue;
						case 6:
						{
							PlotInfoPopUpView plotInfoView = ((ETTask<PlotInfoPopUpView>)(eTTask2)).GetResult();
							plotRecapPopupPanel.m_PlotInfoView = plotInfoView;
							data.GetSelectedBranchId = plotRecapPopupPanel.GetSelectedBranchId;
							data.GetSelectedNodeIds = plotRecapPopupPanel.GetSelectedNodeIds;
							goto IL_0105;
						}
						case 3:
							eTTask = ((ETTask<PopUpInfoMixView>)(((BasePanel)(plotRecapPopupPanel)).OpenViewAsync<PopUpInfoMixView, string, string>((string)(data.Icon), (string)(data.Description)))).GetAwaiter();
							if (!((ETTask<PopUpInfoMixView>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011d;
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 2:
							plotRecapPopupPanel.m_PopupData = data;
							plotRecapPopupPanel.m_PlotInfoView = null;
							plotRecapPopupPanel.m_MixInfoView = null;
							plotRecapPopupPanel.m_ReviewForbidden = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((PlotRecapPopupPanel)(plotRecapPopupPanel)).ApplyShell((PlotRecapPopupData)(data));
							num2 = ((data == null) ? 9 : 8);
							continue;
						case 8:
							mode = data.Mode;
							num2 = ((mode != PlotRecapPopupData.EContentMode.MixInfo) ? 5 : 3);
							continue;
						case 13:
							eTTask = (ETTask<PopUpInfoMixView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011d;
						case 5:
							if (mode == (PlotRecapPopupData.EContentMode)(1))
							{
								num2 = 4;
								continue;
							}
							goto IL_0105;
						case 12:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0111:
							num2 = 6;
							continue;
							IL_0105:
							num2 = 12;
							continue;
							IL_011d:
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
		private struct <OnOpen>d__18 : IAsyncStateMachine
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
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007f;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_007f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_007f:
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
		private struct <PlayByAnimEventShow>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPopupPanel <>4__this;

			private ETTask <mixTask>5__2;

			private ETTask <selfTask>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPopupPanel plotRecapPopupPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 15, 
						2 => 12, 
						1 => 5, 
						_ => 14, 
					};
					ETTask eTTask6 = default;
					ref <PlayByAnimEventShow>d__17 reference3 = default;
					ETTask eTTask5 = default;
					ETTask eTTask = default;
					ETTask eTTask9 = default;
					ref <PlayByAnimEventShow>d__17 reference2 = default;
					ETTask eTTask3 = default;
					while (true)
					{
						ETTask eTTask7;
						ETTask eTTask2;
						ref <PlayByAnimEventShow>d__17 reference;
						ETTask eTTask4;
						switch (num2)
						{
						case 9:
						{
							ETTask eTTask10 = eTTask6;
							reference3.<mixTask>5__2 = eTTask5;
							<selfTask>5__3 = ((PlotRecapPopupPanel)(plotRecapPopupPanel)).<>n__0();
							eTTask = ((ETTask)(eTTask10)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0083;
						}
						case 8:
							eTTask7 = ETTask.CompletedTask;
							goto IL_033d;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025c;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02c0;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(<selfTask>5__3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_02c0;
						case 10:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((plotRecapPopupPanel.m_PlotInfoView != null) ? 13 : 8);
							continue;
						case 11:
						{
							ETTask eTTask8 = eTTask9;
							if (plotRecapPopupPanel.m_MixInfoView == null)
							{
								reference2 = ref this;
								eTTask3 = eTTask8;
								num2 = 2;
							}
							else
							{
								reference2 = ref this;
								eTTask3 = eTTask8;
								num2 = 3;
							}
							continue;
						}
						case 7:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							eTTask7 = ((PlotInfoPopUpView)(plotRecapPopupPanel.m_PlotInfoView)).PlayShowTween();
							goto IL_033d;
						case 0:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(<mixTask>5__2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_025c;
						case 2:
							eTTask2 = eTTask3;
							reference = ref reference2;
							eTTask4 = ETTask.CompletedTask;
							goto IL_036b;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0083;
						case 3:
							eTTask2 = eTTask3;
							reference = ref reference2;
							eTTask4 = ((PopUpInfoMixView)(plotRecapPopupPanel.m_MixInfoView)).PlayShowTween();
							goto IL_036b;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_036b:
							eTTask5 = eTTask4;
							reference3 = ref reference;
							eTTask6 = eTTask2;
							num2 = 9;
							continue;
							IL_025c:
							num2 = 1;
							continue;
							IL_033d:
							eTTask9 = eTTask7;
							num2 = 11;
							continue;
							IL_0083:
							num2 = 0;
							continue;
							IL_02c0:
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
					<mixTask>5__2 = null;
					<selfTask>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<mixTask>5__2 = null;
				<selfTask>5__3 = null;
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

		private PlotRecapPopupData m_PopupData;

		private UnityAction m_OnOkClick;

		private UnityAction m_OnCancelClick;

		private PlotInfoPopUpView m_PlotInfoView;

		private PopUpInfoMixView m_MixInfoView;

		private const int TextReviewForbiddenInCultivation = 300838;

		private bool m_ReviewForbidden;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Xor((-1372218489), (-1372218429));

		public override EUICategory Category => (EUICategory)(1);

		protected override void Initialize()
		{
			m_OnOkClick = OnOkButtonClick;
			m_OnCancelClick = OnCancelButtonClick;
			((Btn_Common_Mid)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnAction((UnityAction)(m_OnOkClick));
			((Btn_Common_Mid)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnAudio((ExprUtility.Multiply((1966246577), (1069259934))));
			((Btn_Common_Mid)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_2)).SetBtnAction((UnityAction)(m_OnCancelClick));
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
			((Btn_Common_Mid)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_1)).RemoveBtnAction((UnityAction)(m_OnOkClick));
			((Btn_Common_Mid)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_2)).RemoveBtnAction((UnityAction)(m_OnCancelClick));
			m_PlotInfoView = null;
			m_MixInfoView = null;
			m_PopupData = null;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		public unsafe ETTask<bool> OnOpen(PlotRecapPopupData data)
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventShow>d__17))]
		public unsafe override ETTask PlayByAnimEventShow()
		{
			<PlayByAnimEventShow>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__18))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventOnclickCloseAction()
		{
			((ETTask)(((PlotRecapPopupPanel)(this)).OnButtonClick((MessageBoxStyle)(ExprUtility.Add((2018297415), (-2018297411)))))).Coroutine();
		}

		private void OnOkButtonClick()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (m_ReviewForbidden ? 0 : 1);
					break;
				case 0:
				{
					string text = Lang.GetText((300838), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((74300077));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					((ETTask)(((PlotRecapPopupPanel)(this)).OnButtonClick((MessageBoxStyle)(1)))).Coroutine();
					return;
				}
			}
		}

		private void OnCancelButtonClick()
		{
			((ETTask)(((PlotRecapPopupPanel)(this)).OnButtonClick((MessageBoxStyle)(2)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnButtonClick>d__22))]
		private unsafe ETTask OnButtonClick(MessageBoxStyle style)
		{
			<OnButtonClick>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.style = style;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyShell(PlotRecapPopupData data)
		{
			if (data == null)
			{
				return;
			}
			int num = 0;
			TextMeshProUGUI textMeshProUGUI2 = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				case 2:
					((TMP_Text)(textMeshProUGUI2)).text = (string)(obj);
					((GameObject)(((UnityEngine.Component)(((PlotRecapPopupPanelBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive(((data.ShowTitleIcon ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_1.OwnerGameObject)).SetActive((((((uint)data.Style & (uint)(1)) == (uint)(1)) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_2.OwnerGameObject)).SetActive((((((uint)data.Style & (uint)2) == (uint)2) ? ((byte)1) : ((byte)0))) != 0);
					((Btn_Common_Mid)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnState((BtnPopupStyle)((int)data.ConfirmBtnStyle));
					((Btn_Common_Mid)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_2)).SetBtnState((BtnPopupStyle)((int)data.CancelBtnStyle));
					((Btn_Common_Mid)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnName((string)(data.OkLabel));
					((Btn_Common_Mid)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_2)).SetBtnName((string)(data.CancelLabel));
					m_ReviewForbidden = PlotRecapPopupPanel.IsInCultivation();
					if (m_ReviewForbidden)
					{
						num = 3;
						continue;
					}
					return;
				default:
					textMeshProUGUI = ((PlotRecapPopupPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI;
					text = data.Title;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 1;
						continue;
					}
					break;
				case 1:
					textMeshProUGUI = textMeshProUGUI2;
					text = string.Empty;
					break;
				case 3:
					((Btn_Common_Mid)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnState((BtnPopupStyle)(2));
					return;
				}
				obj = text;
				textMeshProUGUI2 = textMeshProUGUI;
				num = 2;
			}
		}

		private static bool IsInCultivation()
		{
			int num = 3;
			SystemDomainComponent systemDomainComponent = default;
			Scene clientScene = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 4:
					return ((SystemDomainComponent)(systemDomainComponent)).IsDomainActive((ESystemDomainType)(2));
				case 0:
				{
					SystemDomainComponent systemDomainComponent2 = ((Entity)(clientScene)).SystemDomainComp();
					if (systemDomainComponent2 == null)
					{
						systemDomainComponent = systemDomainComponent2;
						num = 1;
					}
					else
					{
						systemDomainComponent = systemDomainComponent2;
						num = 4;
					}
					break;
				}
				default:
					clientScene = YIUIComponent.ClientScene;
					num = ((clientScene != null) ? 0 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private int GetSelectedBranchId()
		{
			int num = 1;
			PlotInfoPopUpView plotInfoPopUpView = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return -1;
				case 2:
					return ((PlotInfoPopUpView)(plotInfoPopUpView)).SelectedBranchId;
				}
				PlotInfoPopUpView plotInfoView = m_PlotInfoView;
				if (plotInfoView == null)
				{
					plotInfoPopUpView = plotInfoView;
					num = 0;
				}
				else
				{
					plotInfoPopUpView = plotInfoView;
					num = 2;
				}
			}
		}

		private List<int> GetSelectedNodeIds()
		{
			int num = 4;
			PlotInfoPopUpView plotInfoPopUpView = default;
			object obj2 = default;
			object result = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 2:
					obj = new List<int>();
					goto IL_007e;
				default:
				{
					PlotInfoPopUpView plotInfoView = m_PlotInfoView;
					if (plotInfoView == null)
					{
						plotInfoPopUpView = plotInfoView;
						num = 3;
					}
					else
					{
						plotInfoPopUpView = plotInfoView;
						num = 0;
					}
					break;
				}
				case 3:
					obj3 = null;
					goto IL_006c;
				case 0:
					obj3 = ((PlotInfoPopUpView)(plotInfoPopUpView)).SelectedNodeIds;
					goto IL_006c;
				case 5:
					obj = obj2;
					if (obj == null)
					{
						result = obj;
						num = 2;
						break;
					}
					goto IL_007e;
				case 1:
					{
						return (List<int>)result;
					}
					IL_007e:
					result = obj;
					num = 1;
					break;
					IL_006c:
					obj2 = obj3;
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ClosePanel>d__27))]
		private unsafe ETTask ClosePanel()
		{
			<ClosePanel>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
