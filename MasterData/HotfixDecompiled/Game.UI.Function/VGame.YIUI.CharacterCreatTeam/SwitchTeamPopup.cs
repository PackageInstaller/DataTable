namespace VGame.YIUI.CharacterCreatTeam
{
	public sealed class SwitchTeamPopup : SwitchTeamPopupBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Hide>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SwitchTeamPopup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SwitchTeamPopup switchTeamPopup = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (switchTeamPopup._hiding)
							{
								num2 = 8;
								continue;
							}
							break;
						case 3:
							switchTeamPopup._hiding = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30039), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							if ((UnityEngine.Object)(((SwitchTeamPopupBase)(switchTeamPopup)).u_ComSwitchTeamPopupUIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							goto IL_025b;
						default:
							if (switchTeamPopup._hiding)
							{
								break;
							}
							num2 = 2;
							continue;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_025b;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0070;
						case 0:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((SwitchTeamPopupBase)(switchTeamPopup)).u_ComSwitchTeamPopupUIAnimationAdapter)).Play((string)("UI_SwitchTeamPopup_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0070;
						case 2:
							if (!((UIBase)(switchTeamPopup)).ActiveSelf)
							{
								break;
							}
							num2 = 3;
							continue;
						case 8:
							{
								switchTeamPopup._hiding = (byte)(0) != 0;
								((UIBase)(((SwitchTeamPopupBase)(switchTeamPopup)).u_UISwitchTeamView)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								((UIBase)(switchTeamPopup)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_0070:
							num2 = 1;
							continue;
							IL_025b:
							num2 = 4;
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
		private struct <PlayByAnimEvent>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SwitchTeamPopup <>4__this;

			public UIAnimationAdapter.UIAnimEvent animEvent;

			public int addParentFrame;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SwitchTeamPopup switchTeamPopup = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007f;
						default:
							if (((UIBase)(switchTeamPopup)).ActiveSelf)
							{
								num2 = 4;
								continue;
							}
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = ((ETTask)(((SwitchTeamPopup)(switchTeamPopup)).<>n__0((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_007f;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_007f:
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
		private struct <Show>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SwitchTeamPopup <>4__this;

			public List<IPCharacterData> selectedIPs;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SwitchTeamPopup switchTeamPopup = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((UIBase)(switchTeamPopup)).SetActive((((byte)(1))) != 0);
							switchTeamPopup._hiding = (byte)(0) != 0;
							num2 = ((!switchTeamPopup._viewOpened) ? 1 : 2);
							continue;
						case 2:
							((UIBase)(((SwitchTeamPopupBase)(switchTeamPopup)).u_UISwitchTeamView)).SetActive((((byte)(1))) != 0);
							goto IL_01ad;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ETTask<bool>)(eTTask)).GetResult();
							goto IL_01ad;
						case 1:
							switchTeamPopup._viewOpened = (byte)(1) != 0;
							eTTask = ((ETTask<bool>)(((BaseView)(((SwitchTeamPopupBase)(switchTeamPopup)).u_UISwitchTeamView)).Open())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_017f;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_017f;
						case 4:
							{
								((SwitchTeamView)(((SwitchTeamPopupBase)(switchTeamPopup)).u_UISwitchTeamView)).Update((SwitchTeamPopup.CalcTeamNameID((List<IPCharacterData>)(selectedIPs))));
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30038), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
								((ETTask)(((UIAnimationAdapter)(((SwitchTeamPopupBase)(switchTeamPopup)).u_ComSwitchTeamPopupUIAnimationAdapter)).Play((string)("UI_SwitchTeamPopup_Show"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
								break;
							}
							IL_017f:
							num2 = 5;
							continue;
							IL_01ad:
							num2 = 4;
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
		private struct <Toggle>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SwitchTeamPopup <>4__this;

			public List<IPCharacterData> selectedIPs;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SwitchTeamPopup switchTeamPopup = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num2 = (((UIBase)(switchTeamPopup)).ActiveSelf ? 8 : 9);
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c0;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = ((ETTask)(((SwitchTeamPopup)(switchTeamPopup)).Hide())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_015e;
						case 4:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							num2 = ((num != (1)) ? 5 : 1);
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015e;
						case 9:
							eTTask = ((ETTask)(((SwitchTeamPopup)(switchTeamPopup)).Show((List<IPCharacterData>)(selectedIPs)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01c0;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01c0:
							num2 = 0;
							continue;
							IL_015e:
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

		private bool _viewOpened;

		private bool _hiding;

		private const string ShowAnim = "UI_SwitchTeamPopup_Show";

		private const string HideAnim = "UI_SwitchTeamPopup_Hide";

		private Action<List<IPCharacterData>> _onConfirm;

		private const int HelpTitleTextID = 300778;

		private const int HelpTipsTextID = 300779;

		protected override void Initialize()
		{
			((UIBase)(this)).SetActive((((byte)(0))) != 0);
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
			_onConfirm = null;
		}

		protected override void OnEventBtnCancelAction()
		{
			((SwitchTeamView)(((SwitchTeamPopupBase)(this)).u_UISwitchTeamView)).TakePendingMembers();
			((ETTask)(((SwitchTeamPopup)(this)).Hide())).Coroutine();
		}

		protected override void OnEventBtnConfirmAction()
		{
			int num = 1;
			Action<List<IPCharacterData>> action = default;
			List<IPCharacterData> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					action(list);
					goto case 4;
				default:
					list = ((SwitchTeamView)(((SwitchTeamPopupBase)(this)).u_UISwitchTeamView)).TakePendingMembers();
					if (list != null)
					{
						num = 0;
						break;
					}
					goto case 4;
				case 4:
					num = 3;
					break;
				case 0:
				{
					Action<List<IPCharacterData>> onConfirm = _onConfirm;
					if (onConfirm == null)
					{
						action = onConfirm;
						num = 4;
					}
					else
					{
						action = onConfirm;
						num = 2;
					}
					break;
				}
				case 3:
					((ETTask)(((SwitchTeamPopup)(this)).Hide())).Coroutine();
					return;
				}
			}
		}

		protected override void OnEventBtnHelpAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = (((UnityEngine.Component)(((SwitchTeamPopupBase)(this)).u_ComBtn_HelpUIButton)).transform as RectTransform),
				title = Lang.GetText((300778), (((byte)(0))) != 0),
				desc = Lang.GetText((ExprUtility.Multiply((-863935547), (359910127))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
				corner = (TipsAlignCorner)(1),
				dir = (TipsAlignDir)ExprUtility.Add((2018297415), (-2018297411))
			}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		public void SetOnConfirm(Action<List<IPCharacterData>> onConfirm)
		{
			_onConfirm = onConfirm;
		}

		public void SetMaxTeamCount(int maxTeamCount)
		{
			((SwitchTeamView)(((SwitchTeamPopupBase)(this)).u_UISwitchTeamView)).SetMaxTeamCount((maxTeamCount));
		}

		public void RefreshSelection(List<IPCharacterData> selectedIPs)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((UIBase)(this)).ActiveSelf)
					{
						return;
					}
					break;
				case 1:
					((SwitchTeamView)(((SwitchTeamPopupBase)(this)).u_UISwitchTeamView)).RefreshSelection((SwitchTeamPopup.CalcTeamNameID((List<IPCharacterData>)(selectedIPs))));
					return;
				}
				num = 1;
			}
		}

		public void RefreshAvailability()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((UIBase)(this)).ActiveSelf)
					{
						return;
					}
					break;
				case 0:
					((SwitchTeamView)(((SwitchTeamPopupBase)(this)).u_UISwitchTeamView)).RefreshAvailability();
					return;
				}
				num = 0;
			}
		}

		private static int CalcTeamNameID(List<IPCharacterData> selectedIPs)
		{
			if (selectedIPs != null)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return CultivationUtil.GetTeamNameID((List<IPCharacterData>)(selectedIPs), (((byte)(1))) != 0);
					}
					if (selectedIPs.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						break;
					}
					num = 1;
				}
			}
			return -1;
		}

		[AsyncStateMachine(typeof(<Show>d__20))]
		public unsafe ETTask Show(List<IPCharacterData> selectedIPs)
		{
			<Show>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.selectedIPs = selectedIPs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayByAnimEvent>d__21))]
		public unsafe override ETTask PlayByAnimEvent(UIAnimationAdapter.UIAnimEvent animEvent, int addParentFrame = 0)
		{
			<PlayByAnimEvent>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.animEvent = animEvent;
			obj.addParentFrame = addParentFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Hide>d__22))]
		public unsafe ETTask Hide()
		{
			<Hide>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Toggle>d__23))]
		public unsafe ETTask Toggle(List<IPCharacterData> selectedIPs)
		{
			<Toggle>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.selectedIPs = selectedIPs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
