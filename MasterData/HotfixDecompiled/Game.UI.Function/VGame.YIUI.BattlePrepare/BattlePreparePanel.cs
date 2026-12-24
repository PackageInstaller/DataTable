namespace VGame.YIUI.BattlePrepare
{
	[PanelEvent]
	public sealed class BattlePreparePanel : BattlePreparePanelBase, IYIUIOpen, IYIUIOpen<bool>, IYIUIOpen<System.Action>, IYIUIOpen<System.Action, bool>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseTips>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public BattlePreparePanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattlePreparePanel battlePreparePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 3:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0109;
						default:
							((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(battlePreparePanel)).u_ComTipParentRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							awaiter = ((ETTask)(((Pnl_EXPTips)(((BattlePreparePanelBase)(battlePreparePanel)).u_UIPnl_EXPTips)).PlayHideAnim())).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0109;
						case 2:
							{
								((ETTask)(awaiter)).GetResult();
								break;
							}
							IL_0109:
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattlePreparePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattlePreparePanel battlePreparePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((BattlePreparePanelBase)(battlePreparePanel)).u_ComBattlePreparePanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0059;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0059;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0059:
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
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattlePreparePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattlePreparePanel battlePreparePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bb;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00bb;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((BattlePreparePanel)(battlePreparePanel)).LogOpenTime();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00bb:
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
		private struct <OnOpen>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattlePreparePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattlePreparePanel battlePreparePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00eb;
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
							goto IL_00eb;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((BattlePreparePanel)(battlePreparePanel)).LogOpenTime();
								((Item_InBattle_SideTabGroup)(((BattlePreparePanelBase)(battlePreparePanel)).u_UIItem_InBattle_SideTabGroup)).OnGroupSelectionChanged((battlePreparePanel.tabCnt - (1)));
								flag = (byte)(1) != 0;
								break;
							}
							IL_00eb:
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
		private struct <OnOpen>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattlePreparePanel <>4__this;

			public System.Action p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattlePreparePanel battlePreparePanel = <>4__this;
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
							goto IL_0086;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0086;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								battlePreparePanel.closeCallback = p1;
								((BattlePreparePanel)(battlePreparePanel)).LogOpenTime();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0086:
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
		private struct <OnOpen>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattlePreparePanel <>4__this;

			public System.Action p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattlePreparePanel battlePreparePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_007a;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007a;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								battlePreparePanel.closeCallback = p1;
								((BattlePreparePanel)(battlePreparePanel)).LogOpenTime();
								flag = (byte)(1) != 0;
								break;
							}
							IL_007a:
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
		private struct <OnOpenTween>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattlePreparePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattlePreparePanel battlePreparePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008a;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((BattlePreparePanelBase)(battlePreparePanel)).u_ComBattlePreparePanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_008a;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_008a:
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
		private struct <OpenTips>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public BattlePreparePanel <>4__this;

			public RectTransform rect;

			public string name;

			public string desc;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattlePreparePanel battlePreparePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(battlePreparePanel)).u_ComTipParentRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							((Pnl_EXPTips)(((BattlePreparePanelBase)(battlePreparePanel)).u_UIPnl_EXPTips)).Show((RectTransform)(rect), (string)(name), (string)(desc), (TipsAlignCorner)(3), (TipsAlignDir)(3), (1913848805), (-1148162845));
							awaiter = ((ETTask)(((Pnl_EXPTips)(((BattlePreparePanelBase)(battlePreparePanel)).u_UIPnl_EXPTips)).PlayShowAnim())).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00ed;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 0:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ed;
						case 3:
							{
								((ETTask)(awaiter)).GetResult();
								break;
							}
							IL_00ed:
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

		protected System.Action closeCallback;

		private int teamId;

		private TeamSaveData curSaveData;

		private bool bMercenary;

		private bool bBattleScene;

		private const int Play_ui_batttle_common_tab_switch_midle = 30054;

		private static readonly Item_InBattle_SideTabData[] SideTabDatas;

		private static readonly Item_InBattle_SideTabData[] SideTabDatas2;

		public int tabCnt;

		private const int SwitchBtnTipsID = 300125;

		private readonly List<Item_Battle_ResistData> _resistanceDatas = new List<Item_Battle_ResistData>(4);

		private readonly List<Item_Battle_Resist> _resistanceItems = new List<Item_Battle_Resist>(4);

		private readonly List<(RectTransform root, Image background, TextMeshProUGUI text, Item_Realtion_Head head)> _relationItems = new List<(RectTransform, Image, TextMeshProUGUI, Item_Realtion_Head)>(3);

		private YIUILoopScroll<Item_HobbyData, item_Hobby> _loopScroll;

		private List<Item_HobbyData> item_HobbyDatas = new List<Item_HobbyData>();

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((BasePanel)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Item/item_Hobby.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Tips_BuffDetail.prefab");
		}

		protected unsafe override void Initialize()
		{
			int num = 21;
			BattlePreparePanel battlePreparePanel4 = default;
			int num4 = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			EDungeonType eDungeonType = default;
			int num3 = default;
			BattlePreparePanel battlePreparePanel = default;
			cfg.Board.CChess cChess = default;
			BattlePreparePanel battlePreparePanel3 = default;
			BattleTeamBuild battleTeamBuild = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			BattlePreparePanel battlePreparePanel5 = default;
			object obj = default;
			BattleWorldTeam battleWorldTeam = default;
			BattleWorldUnit battleWorldUnit = default;
			while (true)
			{
				BattlePreparePanel battlePreparePanel2;
				int num2;
				BattlePreparePanel battlePreparePanel6;
				object obj2;
				EventDispatcherComponent eventDispatcherComponent;
				switch (num)
				{
				case 14:
					battlePreparePanel4.bMercenary = (byte)num4 != 0;
					goto IL_02f1;
				case 20:
				{
					EventDispatcherComponent eventDispatcherComponent4 = eventDispatcherComponent5;
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent6 = eventDispatcherComponent4;
						num = 10;
					}
					else
					{
						eventDispatcherComponent6 = eventDispatcherComponent4;
						num = 6;
					}
					break;
				}
				case 1:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId != 0)
					{
						num = 7;
						break;
					}
					goto IL_02f1;
				case 16:
				{
					GameScene gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())).Id));
					bBattleScene = ((GameScene)(gameScene)).SceneType == (ESceneType)(4);
					((BattlePreparePanel)(this)).SetInfo();
					eDungeonType = ((DungeonComponent)(((Entity)(YIUIComponent.ClientScene)).DungeonComp())).GetDungeonType();
					if (!bMercenary)
					{
						num = 3;
						break;
					}
					goto IL_047a;
				}
				case 7:
					teamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((teamId));
					if (num3 >= 0)
					{
						num = 15;
						break;
					}
					goto IL_02f1;
				case 13:
					battlePreparePanel2 = battlePreparePanel;
					num2 = 0;
					goto IL_05a0;
				case 2:
					battlePreparePanel2 = battlePreparePanel;
					num2 = ((((cfg.Board.CChess)(cChess)).Type == (cfg.Board.ECellType)6) ? 1 : 0);
					goto IL_05a0;
				case 11:
					tabCnt = 3;
					((Item_InBattle_SideTabGroup)(((BattlePreparePanelBase)(this)).u_UIItem_InBattle_SideTabGroup)).Init((((byte)(1))) != 0, (IList<Item_InBattle_SideTabData>)(SideTabDatas), (ExprUtility.Multiply((-1691519837), (0))), (Action<int>)(new Action<int>(OnSideTabChanged)));
					((BattlePreparePanel)(this)).InitHobbiesPnl();
					goto IL_0490;
				case 5:
				{
					battlePreparePanel6 = battlePreparePanel3;
					BattleTeamBuild battleTeamBuild2 = battleTeamBuild;
					TraceRt.ViewEnter((ExprUtility.Xor((165098001), (109515919))));
					obj2 = ((BattleTeamBuild)(battleTeamBuild2)).CopyDataSource();
					TraceRt.ViewExit();
					goto IL_0574;
				}
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent6)).RegisterEvent((Action<Evt_TeamRebuildFinish>)(new Action<Evt_TeamRebuildFinish>(OnTeamRebuildFinish)), (((byte)(0))) != 0);
					goto case 10;
				case 9:
					tabCnt = 2;
					((Item_InBattle_SideTabGroup)(((BattlePreparePanelBase)(this)).u_UIItem_InBattle_SideTabGroup)).Init((((byte)(1))) != 0, (IList<Item_InBattle_SideTabData>)(SideTabDatas2), (ExprUtility.Multiply((-1691519837), (0))), (Action<int>)(new Action<int>(OnSideTabChanged2)));
					goto IL_0490;
				case 17:
					battlePreparePanel6 = battlePreparePanel3;
					obj2 = null;
					goto IL_0574;
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent7 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent7 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent7;
						eventDispatcherComponent2 = eventDispatcherComponent7;
						num = 19;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent7;
						eventDispatcherComponent2 = eventDispatcherComponent7;
						num = 4;
					}
					break;
				}
				case 18:
					battlePreparePanel5.curSaveData = (TeamSaveData)obj;
					if (BattlePreparePanel.TryViewUnit((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam), out battleWorldUnit))
					{
						num = 12;
						break;
					}
					goto IL_02f1;
				default:
				{
					((Btn_Battle_Back)(((BattlePreparePanelBase)(this)).u_UIBtn_Battle_Back)).SetClickBack((System.Action)(new System.Action(OnClickBackBtn)));
					((BattlePreparePanel)(this)).PropertyToggleValueChange((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComItem_AttriValueRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((UnityEngine.Events.UnityEvent)(((Button)(((BattlePreparePanelBase)(this)).u_ComBtn_BounsAttriHlepUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventBonusAttrHelpAction)));
					((UnityEngine.Events.UnityEvent)(((Button)(((BattlePreparePanelBase)(this)).u_ComBtn_CharaAttriHlepUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventBaseAttrHelpAction)));
					((UnityEngine.Events.UnityEvent)(((Button)(((BattlePreparePanelBase)(this)).u_ComBtn_ResisAttriHlepUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventResisAttrHelpAction)));
					((BattlePreparePanel)(this)).InitHobbyList();
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((251337452));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 1;
						break;
					}
					goto IL_02f1;
				}
				case 3:
					if (!((BattlePreparePanel)(this)).IsFakeBattle())
					{
						num = 8;
						break;
					}
					goto IL_047a;
				case 19:
					eventDispatcherComponent = eventDispatcherComponent2;
					goto IL_05d0;
				case 10:
					num = 16;
					break;
				case 8:
					if (eDungeonType != (EDungeonType)3)
					{
						num = 11;
						break;
					}
					goto IL_047a;
				case 15:
				{
					battleWorldTeam = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num3));
					BattleTeamBuild build = battleWorldTeam.Build;
					if (build == null)
					{
						battleTeamBuild = build;
						battlePreparePanel3 = this;
						num = 17;
					}
					else
					{
						battleTeamBuild = build;
						battlePreparePanel3 = this;
						num = 5;
					}
					break;
				}
				case 4:
					eventDispatcherComponent = eventDispatcherComponent2;
					((EventDispatcherComponent)(eventDispatcherComponent3)).RegisterEvent((Action<Evt_UIEvent>)(new Action<Evt_UIEvent>(OnUIEvent)), (((byte)(0))) != 0);
					goto IL_05d0;
				case 12:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((battleWorldUnit.ChessId));
					if (cChess != null)
					{
						battlePreparePanel = this;
						num = 2;
					}
					else
					{
						battlePreparePanel = this;
						num = 13;
					}
					break;
				case 22:
					{
						((StyleViewComponent)(((BattlePreparePanelBase)(this)).u_UIStyleViewComponent)).InitSetting((((byte)(0))) != 0, (StyleViewType)(0), (Button)(((BattlePreparePanelBase)(this)).u_ComClose_StyleViewButton), (Action<int, int>)(new Action<int, int>(OnStyleViewStyleChanged)));
						return;
					}
					IL_05a0:
					num4 = num2;
					battlePreparePanel4 = battlePreparePanel2;
					num = 14;
					break;
					IL_05d0:
					eventDispatcherComponent5 = eventDispatcherComponent;
					num = 20;
					break;
					IL_047a:
					num = 9;
					break;
					IL_02f1:
					num = 0;
					break;
					IL_0574:
					obj = obj2;
					battlePreparePanel5 = battlePreparePanel6;
					num = 18;
					break;
					IL_0490:
					num = 22;
					break;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattlePreparePanelBase)(this)).u_ComClickableYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(CloseTips)));
			((BattlePreparePanel)(this)).SetTipDisable();
		}

		protected override void OnDisable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattlePreparePanelBase)(this)).u_ComClickableYIUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(CloseTips)));
		}

		protected override void OnDestroy()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent3;
				switch (num)
				{
				case 3:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					((EventDispatcherComponent)(eventDispatcherComponent6)).UnRegisterEvent((Action<Evt_UIEvent>)(new Action<Evt_UIEvent>(OnUIEvent)));
					goto IL_0080;
				case 4:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					goto IL_0080;
				case 5:
					return;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent5 = eventDispatcherComponent2;
					if (eventDispatcherComponent5 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent5;
						num = 5;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent5;
						num = 0;
					}
					continue;
				}
				case 0:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamRebuildFinish>)(new Action<Evt_TeamRebuildFinish>(OnTeamRebuildFinish)));
						return;
					}
					IL_0080:
					eventDispatcherComponent2 = eventDispatcherComponent3;
					num = 1;
					continue;
				}
				EventDispatcherComponent eventDispatcherComponent7 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent7 == null)
				{
					eventDispatcherComponent6 = eventDispatcherComponent7;
					eventDispatcherComponent4 = eventDispatcherComponent7;
					num = 4;
				}
				else
				{
					eventDispatcherComponent6 = eventDispatcherComponent7;
					eventDispatcherComponent4 = eventDispatcherComponent7;
					num = 3;
				}
			}
		}

		protected override void OnClose()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((DataAnalysisComponent)(((Entity)(YIUIComponent.ClientScene)).DataAnalysisComp())).ClosePanelTimeLog((string)("BattlePreparePanel"));
					return;
				}
				((BaseWindow)(this)).OnClose();
				if (((PlayerComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<PlayerComponent>())).bFromLogin)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__17))]
		public unsafe ETTask<bool> OnOpen(bool bShowStyle)
		{
			<OnOpen>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__18))]
		public unsafe ETTask<bool> OnOpen(System.Action p1)
		{
			<OnOpen>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__19))]
		public unsafe ETTask<bool> OnOpen(System.Action p1, bool isHideHobbies = false)
		{
			<OnOpen>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__20))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__21))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void LogOpenTime()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PlayerComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<PlayerComponent>())).bFromLogin)
					{
						break;
					}
					return;
				case 1:
					((DataAnalysisComponent)(((Entity)(YIUIComponent.ClientScene)).DataAnalysisComp())).OpenPanelTimeLog();
					return;
				}
				num = 1;
			}
		}

		public void CloseSelf()
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
			Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
			{
				state = (EPreBattleState)3
			};
			TraceRt.ViewEnter((107931776));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_PreBattleUIStateChange));
			TraceRt.ViewExit();
			((BattlePreparePanel)(this)).SaveCurrentTeam();
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		public void OnClickBackBtn()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattlePreparePanel)(this)).SaveCurrentTeam();
					closeCallback();
					return;
				default:
					num = ((closeCallback != null) ? 1 : 2);
					break;
				case 2:
					((BattlePreparePanel)(this)).CloseSelf();
					return;
				}
			}
		}

		private void OnClickSwitchBtn()
		{
			string text = YIUIL10N.GetText((1652742918 ^ 0x62864F5B));
			int num = 0;
			int num2 = 0;
			TraceRt.ViewEnter((55602102));
			UIHelper.ShowTips((string)(text), (TipsMode)(num), (num2));
			TraceRt.ViewExit();
		}

		public void FreshToggleState(Toggle tog, bool isOn)
		{
			int num = 1;
			Transform transform = default;
			Transform transform2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(transform2)).gameObject)).SetActive((((byte)(0))) != 0);
					((Graphic)(textMeshProUGUI)).color = (new Color(1320379129, -896814500, 22681971, 1908845755));
					((Graphic)(textMeshProUGUI2)).color = (((Graphic)(textMeshProUGUI)).color);
					return;
				default:
					transform = ((Transform)(((UnityEngine.Component)(tog)).transform)).Find((string)("OnBG"));
					transform2 = ((Transform)(((UnityEngine.Component)(tog)).transform)).Find((string)("OffBG"));
					textMeshProUGUI = ((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(tog)).transform)).Find((string)("btn_Chinese")))).GetComponent<TextMeshProUGUI>();
					textMeshProUGUI2 = ((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(tog)).transform)).Find((string)("btn_English")))).GetComponent<TextMeshProUGUI>();
					num = (isOn ? 0 : 2);
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(transform2)).gameObject)).SetActive((((byte)(1))) != 0);
					((Graphic)(textMeshProUGUI)).color = (Color.white);
					((Graphic)(textMeshProUGUI2)).color = (((Graphic)(textMeshProUGUI)).color);
					return;
				}
			}
		}

		private void OnSideTabChanged(int idx)
		{
			int num;
			switch (idx)
			{
			default:
				return;
			case 1:
				num = 1;
				break;
			case 2:
				num = 0;
				break;
			case 0:
				num = 2;
				break;
			}
			switch (num)
			{
			case 1:
				((BattlePreparePanel)(this)).HobbiesToggleValueChange();
				break;
			default:
				((BattlePreparePanel)(this)).PropertyToggleValueChange((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				break;
			case 0:
				((BattlePreparePanel)(this)).StyleToggleValueChange();
				break;
			}
		}

		private void OnSideTabChanged2(int idx)
		{
			int num = ((idx == 0) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattlePreparePanel)(this)).PropertyToggleValueChange((((byte)(1))) != 0);
					return;
				default:
					if (idx != (1))
					{
						return;
					}
					break;
				case 0:
					((BattlePreparePanel)(this)).StyleToggleValueChange();
					return;
				}
				num = 0;
			}
		}

		public void PropertyToggleValueChange(bool bShowAnime = true)
		{
			int num;
			if (bShowAnime)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0072;
			IL_0072:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30054), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComPnl_HobbiesRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComPnl_PropertyRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComPnl_StyleRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					if (bShowAnime)
					{
						goto IL_007f;
					}
					return;
				}
				break;
				IL_007f:
				num = 1;
			}
			((ETTask)(((Animator)(((BattlePreparePanelBase)(this)).u_ComPnl_PropertyAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("pnl_Property"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
			goto IL_0072;
		}

		public unsafe void StyleToggleValueChange()
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldTeam battleWorldTeam = default;
			TeamAttrBuildReult teamAttrBuildReult = default;
			TeamAttrBuildReult teamAttrBuildReult2 = default;
			Dictionary<cfg.numeric.ENumericId, FP> value = default;
			object obj = default;
			BattleTeamBuild battleTeamBuild = default;
			TeamPresetComponent teamPresetComponent = default;
			FP value2 = default;
			BattleWorldUnit battleWorldUnit = default;
			while (true)
			{
				object obj2;
				TeamAttrBuildReult teamAttrBuildReult3;
				switch (num)
				{
				default:
					((ETTask)(((Animator)(((BattlePreparePanelBase)(this)).u_ComPnl_StyleAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("pnl_Style"))), (1913848805), (1908845755), (0)))).Coroutine();
					((BattlePreparePanel)(this)).HideSmallTips();
					((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComPnl_HobbiesRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComPnl_PropertyRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComPnl_StyleRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num3 = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					teamExtraBuildData = null;
					if (((BattlePreparePanel)(this)).TryMyTeam(out battleWorldSnapshot, out battleWorldTeam))
					{
						num = 6;
						break;
					}
					goto IL_020d;
				case 4:
					teamAttrBuildReult = teamAttrBuildReult2;
					if (teamAttrBuildReult.result != null)
					{
						num = 8;
						break;
					}
					goto IL_026b;
				case 8:
					if (teamAttrBuildReult.result.TryGetValue(num2, out value) && value != null)
					{
						num = 12;
						break;
					}
					goto IL_026b;
				case 3:
					teamExtraBuildData = (VGame.Battle.Model.TeamExtraBuildData)obj;
					goto IL_020d;
				case 9:
					obj2 = ((BattleTeamBuild)(battleTeamBuild)).Extra;
					goto IL_030b;
				case 1:
				{
					BattleTeamBuild build2 = battleWorldTeam.Build;
					TeamPresetComponent teamPresetComponent2 = teamPresetComponent;
					TraceRt.ViewEnter((213812650));
					teamAttrBuildReult3 = ((BattleTeamBuild)(build2)).GetAttr((TeamPresetComponent)(teamPresetComponent2));
					TraceRt.ViewExit();
					goto IL_02e1;
				}
				case 7:
					teamAttrBuildReult3 = default;
					goto IL_02e1;
				case 12:
					if (value.TryGetValue((cfg.numeric.ENumericId)(125), out value2))
					{
						num = 13;
						break;
					}
					goto IL_026b;
				case 13:
					num3 = (int)(long)(value2);
					goto IL_026b;
				case 11:
					obj2 = null;
					goto IL_030b;
				case 5:
					num2 = battleWorldUnit.ConfigId;
					teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					num = ((battleWorldTeam.Build == null) ? 7 : 1);
					break;
				case 10:
				{
					BattleTeamBuild build = battleWorldTeam.Build;
					if (build == null)
					{
						battleTeamBuild = build;
						num = 11;
					}
					else
					{
						battleTeamBuild = build;
						num = 9;
					}
					break;
				}
				case 6:
					if (BattlePreparePanel.TryViewUnit((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam), out battleWorldUnit))
					{
						num = 5;
						break;
					}
					goto IL_020d;
				case 2:
					{
						((StyleViewComponent)(((BattlePreparePanelBase)(this)).u_UIStyleViewComponent)).SetData((num2), (TeamSaveData)(curSaveData), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (num3), (0), (((byte)(0))) != 0, (IList<int>)(null));
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30054), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
						return;
					}
					IL_026b:
					num = 10;
					break;
					IL_020d:
					num = 2;
					break;
					IL_02e1:
					teamAttrBuildReult2 = teamAttrBuildReult3;
					num = 4;
					break;
					IL_030b:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		private void OnStyleViewStyleChanged(int configID, int styleID)
		{
						goto __obf_state_1002_default;
			__obf_state_1002_2:
				if (curSaveData != null)
				{
					goto __obf_state_1002_1;
				}
				return;
			__obf_state_1002_default:
				if (teamId == 0)
				{
					return;
				}
				goto __obf_state_1002_2;
			__obf_state_1002_1:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					int num2 = teamId;
					TeamSaveData teamSaveData = curSaveData;
					int num3 = 12;
					TraceRt.ViewEnter((465701682));
					BattleAPI.ApplyTeamData((Scene)(scene), (num2), (TeamSaveData)(teamSaveData), (EBattleTeamApply)(((byte)num3)));
					TraceRt.ViewExit();
					return;
				}


		}

		private void OnTeamRebuildFinish(Evt_TeamRebuildFinish evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (evt.TeamId != teamId)
					{
						return;
					}
					break;
				case 0:
					((BattlePreparePanel)(this)).SetInfo();
					return;
				}
				num = 0;
			}
		}

		private void SaveCurrentTeam()
		{
						goto __obf_state_1003_default;
			__obf_state_1003_0:
				{
					TeamSaveData teamSaveData2 = curSaveData;
					TraceRt.ViewEnter((65196919));
					((TeamSaveData)(teamSaveData2)).SaveData();
					TraceRt.ViewExit();
					if (teamId != 0)
					{
						goto __obf_state_1003_2;
					}
					return;
				}
			__obf_state_1003_default:
				if (curSaveData != null)
				{
					goto __obf_state_1003_0;
				}
				return;
			__obf_state_1003_2:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					int num2 = teamId;
					TeamSaveData teamSaveData = curSaveData;
					int num3 = 1;
					TraceRt.ViewEnter((189777637));
					BattleAPI.ApplyTeamData((Scene)(scene), (num2), (TeamSaveData)(teamSaveData), (EBattleTeamApply)(((byte)num3)));
					TraceRt.ViewExit();
					return;
				}


		}

		private bool TryMyTeam(out BattleWorldSnapshot snapshot, out BattleWorldTeam team)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((362807139));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					snapshot = battleWorldSnapshot;
					team = default;
					if (snapshot != null)
					{
						num = 4;
						break;
					}
					goto IL_00de;
				}
				case 2:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					num = ((num2 >= 0) ? 5 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					if (teamId == 0)
					{
						goto IL_00de;
					}
					num = 2;
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					{
						team = ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00de:
					num = 1;
					break;
				}
			}
		}

		private unsafe static bool TryViewUnit(BattleWorldSnapshot snapshot, BattleWorldTeam team, out BattleWorldUnit unit)
		{
			int num = 4;
			int viewForceIdx = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int num3 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&team)), (viewForceIdx));
					num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num3));
					num = ((num2 >= 0) ? 3 : 0);
					break;
				}
				case 1:
					return (byte)(0) != 0;
				default:
					unit = default;
					viewForceIdx = team.ViewForceIdx;
					num = (((uint)viewForceIdx >= (uint)team.MemberCount) ? 1 : 2);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					unit = ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public unsafe void SetInfo()
		{
			int num = 3;
			int num6 = default;
			int num5 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldTeam battleWorldTeam = default;
			BattleWorldUnit battleWorldUnit = default;
			int num3 = default;
			int num4 = default;
			CCharacterAttrShowConf current = default;
			string text = default;
			FP fP2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((GameObject)(((UnityEngine.Component)(((Transform)(((BattlePreparePanelBase)(this)).u_ComBonusRootRectTransform)).GetChild((num6)))).gameObject)).SetActive((((byte)(0))) != 0);
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0130;
				case 1:
					num = ((num6 >= ((Transform)(((BattlePreparePanelBase)(this)).u_ComBonusRootRectTransform)).childCount) ? 5 : 2);
					break;
				case 4:
					((GameObject)(((UnityEngine.Component)(((Transform)(((BattlePreparePanelBase)(this)).u_ComAttrRootRectTransform)).GetChild((num5)))).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0236;
				case 8:
					if (!BattlePreparePanel.TryViewUnit((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam), out battleWorldUnit))
					{
						return;
					}
					num = 7;
					break;
				case 7:
				{
					CCharacter cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((battleWorldUnit.ConfigId));
					((TMP_Text)(((BattlePreparePanelBase)(this)).u_ComTxt_CharacterNameTextMeshProUGUI)).SetText((string)(((cfg.ip_character.CIPCharacter)(((CCharacter)(cCharacter)).IpId_Ref)).Name), (((byte)(1))) != 0);
					((TMP_Text)(((BattlePreparePanelBase)(this)).u_ComTxt_RobotNameTextMeshProUGUI)).SetText((string)(((CUnit)(cCharacter)).Name), (((byte)(1))) != 0);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num4 = 0;
					num5 = 0;
					goto IL_0236;
				}
				default:
					if (!((BattlePreparePanel)(this)).TryMyTeam(out battleWorldSnapshot, out battleWorldTeam))
					{
						return;
					}
					num = 8;
					break;
				case 0:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0130;
				case 6:
					num = ((num5 < ((Transform)(((BattlePreparePanelBase)(this)).u_ComAttrRootRectTransform)).childCount) ? 4 : 0);
					break;
				case 5:
					{
						((TMP_Text)(((BattlePreparePanelBase)(this)).u_ComTxt_TotalSourceTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0:N0}"), (((FP*)((nint)(&battleWorldUnit.AttrTotalScore)))->AsFloat()))), (((byte)(1))) != 0);
						FP fP = FP.MinValue;
						int num2 = -1;
						_resistanceDatas.Clear();
						List<CCharacterAttrShowConf>.Enumerator enumerator = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_04b6:
								num = 5;
								while (true)
								{
									switch (num)
									{
									case 0:
										((Transform)(((GameObject)(UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComItem_AttriValueRectTransform)).gameObject), (Transform)(((BattlePreparePanelBase)(this)).u_ComBonusRootRectTransform)))).transform)).SetAsLastSibling();
										goto IL_0396;
									case 7:
									{
										Transform transform2 = ((Transform)(((BattlePreparePanelBase)(this)).u_ComBonusRootRectTransform)).GetChild((num4));
										((GameObject)(((UnityEngine.Component)(transform2)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
										TextMeshProUGUI textMeshProUGUI3 = ((UnityEngine.Component)(((Transform)(transform2)).Find((string)("txt_Title")))).GetComponent<TextMeshProUGUI>();
										TextMeshProUGUI textMeshProUGUI4 = ((UnityEngine.Component)(((Transform)(transform2)).Find((string)("txt_Value")))).GetComponent<TextMeshProUGUI>();
										((TMP_Text)(textMeshProUGUI3)).SetText((string)(((CCharacterAttrShowConf)(current)).Name), (((byte)(1))) != 0);
										((TMP_Text)(textMeshProUGUI4)).SetText((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
										num4 = ExprUtility.Add((num4), (1));
										break;
									}
									case 5:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0315;
										}
										num = 3;
										continue;
									case 10:
										if (num3 >= ((Transform)(((BattlePreparePanelBase)(this)).u_ComAttrRootRectTransform)).childCount)
										{
											num = 1;
											continue;
										}
										goto IL_0560;
									case 6:
										if (num4 >= ((Transform)(((BattlePreparePanelBase)(this)).u_ComBonusRootRectTransform)).childCount)
										{
											num = 0;
											continue;
										}
										goto IL_0396;
									case 4:
										_resistanceDatas.Add(new Item_Battle_ResistData
										{
											Conf = current,
											Value = fP2,
											IsMax = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
										});
										if (num2 >= 0)
										{
											num = 9;
											continue;
										}
										goto IL_05b1;
									default:
										current = enumerator.Current;
										if (((CCharacterAttrShowConf)(current)).Numeric != cfg.numeric.ENumericId.None)
										{
											num = 11;
											continue;
										}
										break;
									case 9:
										if (!(fP) < (fP2))
										{
											break;
										}
										goto IL_05b1;
									case 1:
										((Transform)(((GameObject)(UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComItem_AttriValueRectTransform)).gameObject), (Transform)(((BattlePreparePanelBase)(this)).u_ComAttrRootRectTransform)))).transform)).SetAsLastSibling();
										goto IL_0560;
									case 2:
									{
										Transform transform = ((Transform)(((BattlePreparePanelBase)(this)).u_ComAttrRootRectTransform)).GetChild((num3));
										((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)(1))) != 0);
										TextMeshProUGUI textMeshProUGUI = ((UnityEngine.Component)(((Transform)(transform)).Find((string)("txt_Title")))).GetComponent<TextMeshProUGUI>();
										TextMeshProUGUI textMeshProUGUI2 = ((UnityEngine.Component)(((Transform)(transform)).Find((string)("txt_Value")))).GetComponent<TextMeshProUGUI>();
										((TMP_Text)(textMeshProUGUI)).SetText((string)(((CCharacterAttrShowConf)(current)).Name), (((byte)(1))) != 0);
										((TMP_Text)(textMeshProUGUI2)).SetText((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
										num3 = ExprUtility.Add((num3), (1));
										break;
									}
									case 11:
										fP2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).Numeric((battleWorldUnit.NumericStart), (cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(current)).Numeric));
										text = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(current)).Numeric), (fP2));
										switch (((CCharacterAttrShowConf)(current)).ShowType)
										{
										case cfg.Board.EAttrShowType.Noraml:
											num = 10;
											continue;
										case cfg.Board.EAttrShowType.Bonus:
											num = 6;
											continue;
										case cfg.Board.EAttrShowType.Against:
											num = 4;
											continue;
										}
										break;
									case 8:
										{
											fP = fP2;
											num2 = ExprUtility.Subtract((_resistanceDatas.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
											break;
										}
										IL_0396:
										num = 7;
										continue;
										IL_05b1:
										num = 8;
										continue;
										IL_0560:
										num = 2;
										continue;
									}
									goto IL_04b6;
									continue;
									end_IL_0315:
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
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (num2 >= 0)
								{
									num = 1;
									break;
								}
								goto IL_0810;
							case 1:
							{
								Item_Battle_ResistData value = _resistanceDatas[num2];
								value.IsMax = (byte)(1) != 0;
								_resistanceDatas[num2] = value;
								goto IL_0810;
							}
							case 2:
								{
									YIUIMatchUIElementHelper.MatchUIElement((List<Item_Battle_ResistData>)(_resistanceDatas), (List<Item_Battle_Resist>)(_resistanceItems), (Func<int, Item_Battle_Resist>)(new Func<int, Item_Battle_Resist>(CreateResistanceItem)), (Action<Item_Battle_ResistData, Item_Battle_Resist, int>)(new Action<Item_Battle_ResistData, Item_Battle_Resist, int>(SetResistanceItem)), (RectTransform)(((BattlePreparePanelBase)(this)).u_ComList_ResistanceStatsYIUIMatchUIElementSlot.rectTransform));
									return;
								}
								IL_0810:
								num = 2;
								break;
							}
						}
					}
					IL_0130:
					num = 1;
					break;
					IL_0236:
					num = 6;
					break;
				}
			}
		}

		private Item_Battle_Resist CreateResistanceItem(int idx)
		{
			return YIUIFactory.Instantiate<Item_Battle_Resist>((RectTransform)(((BattlePreparePanelBase)(this)).u_ComList_ResistanceStatsYIUIMatchUIElementSlot.rectTransform));
		}

		private void SetResistanceItem(Item_Battle_ResistData data, Item_Battle_Resist item, int idx)
		{
			((Item_Battle_Resist)(item)).SetData((data));
		}

		private void SetTipDisable()
		{
			((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComTipParentRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void HideSmallTips()
		{
			((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComPanel_SmallTipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<OpenTips>d__44))]
		private void OpenTips(RectTransform rect, string name, string desc)
		{
			<OpenTips>d__44 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.rect = rect;
			stateMachine.name = name;
			stateMachine.desc = desc;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<CloseTips>d__45))]
		private void CloseTips()
		{
			<CloseTips>d__45 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private bool IsFakeBattle()
		{
			int num = 2;
			BattleStateComponent battleStateComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (uint)((BattleStateComponent)(battleStateComponent)).BattleMode > (uint)(0);
				case 1:
					return (byte)(0) != 0;
				}
				battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(YIUIComponent.ClientScene));
				num = ((bBattleScene && battleStateComponent != null) ? 0 : 1);
			}
		}

		private void OnUIEvent(Evt_UIEvent argv)
		{
		}

		protected void OnEventBaseAttrHelpAction()
		{
			((BattlePreparePanel)(this)).OpenAttributeHelp((UIButton)(((BattlePreparePanelBase)(this)).u_ComBtn_CharaAttriHlepUIButton), (300017), (string)("角色属性说明"));
		}

		protected void OnEventBonusAttrHelpAction()
		{
			((BattlePreparePanel)(this)).OpenAttributeHelp((UIButton)(((BattlePreparePanelBase)(this)).u_ComBtn_BounsAttriHlepUIButton), (300018), (string)("加成属性说明"));
		}

		protected void OnEventResisAttrHelpAction()
		{
			((BattlePreparePanel)(this)).OpenAttributeHelp((UIButton)(((BattlePreparePanelBase)(this)).u_ComBtn_ResisAttriHlepUIButton), (600009), (string)("对抗属性说明"));
		}

		private unsafe void OpenAttributeHelp(UIButton button, int textId, string title)
		{
			RectTransform rectTransform = ((BattlePreparePanelBase)(this)).u_ComPnl_PropertyRectTransform;
			Rect rect = ((RectTransform)(rectTransform)).rect;
			Vector3 vector = ((Transform)(rectTransform)).TransformPoint((new Vector3(((Rect*)((nint)(&rect)))->xMin, 1913848805)));
			RectTransform rectTransform2 = (RectTransform)((UnityEngine.Component)(button)).transform;
			rect = ((RectTransform)(rectTransform2)).rect;
			float x = ((Rect*)((nint)(&rect)))->center.x;
			rect = ((RectTransform)(rectTransform2)).rect;
			Vector3 vector2 = ((Transform)(rectTransform2)).TransformPoint((new Vector3(x, ((Rect*)((nint)(&rect)))->yMax)));
			Vector3 vector3 = new Vector3(vector.x, vector2.y, vector2.z);
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Vector3, int, string, Transform>((vector3), (textId), (string)(title), (Transform)(rectTransform2), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected void OnEventClickStyleBtnAction()
		{
		}

		private void InitHobbyList()
		{
			_loopScroll = new YIUILoopScroll<Item_HobbyData, item_Hobby>(((BattlePreparePanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, ItemRenderer);
		}

		private void ItemRenderer(int index, Item_HobbyData data, item_Hobby item, bool select)
		{
			int num = 3;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((data.StatusId));
					if (cCultivationStatus == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					text2 = Lang.GetText((((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).DescriptionTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_017f;
				case 0:
				{
					((ETTask)(((Image)(((item_HobbyBase)(item)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					cfg.Cultivation.EStatusBuffType eStatusBuffType = ((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).BuffType;
					((GameObject)(((UnityEngine.Component)(((item_HobbyBase)(item)).u_ComImg_UpRectTransform)).gameObject)).SetActive((((eStatusBuffType == (cfg.Cultivation.EStatusBuffType)(1)) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((item_HobbyBase)(item)).u_ComImg_DownRectTransform)).gameObject)).SetActive((((eStatusBuffType == (cfg.Cultivation.EStatusBuffType)2) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((item_HobbyBase)(item)).u_ComImg_BalanceRectTransform)).gameObject)).SetActive((((eStatusBuffType == (cfg.Cultivation.EStatusBuffType)3) ? ((byte)1) : ((byte)0))) != 0);
					if (string.IsNullOrEmpty(data.SkillDesc))
					{
						num = 2;
						break;
					}
					text2 = data.SkillDesc;
					goto IL_017f;
				}
				case 1:
					{
						string text = (string)obj;
						((TMP_Text)(((item_HobbyBase)(item)).u_ComTxt_HobbyTextTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(text), (((byte)(1))) != 0);
						return;
					}
					IL_017f:
					obj = text2;
					num = 1;
					break;
				}
			}
		}

		public void HobbiesToggleValueChange()
		{
			((BattlePreparePanel)(this)).SetTipDisable();
			((BattlePreparePanel)(this)).HideSmallTips();
			((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComPnl_HobbiesRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComPnl_PropertyRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComPnl_StyleRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((BattlePreparePanel)(this)).SetHobbiesInfo();
			((ETTask)(((Animator)(((BattlePreparePanelBase)(this)).u_ComPnl_HobbiesAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("pnl_Hobbies"))), (1913848805), (1908845755), (0)))).Coroutine();
			((ETTask)(((UIAnimationAdapter)(((BattlePreparePanelBase)(this)).u_ComTitle_RelationUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
			((ETTask)(((UIAnimationAdapter)(((BattlePreparePanelBase)(this)).u_ComTitle_HobbiesUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30054), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		private void InitHobbiesPnl()
		{
			_relationItems.Add((((BattlePreparePanelBase)(this)).u_ComCharacter1RectTransform, ((BattlePreparePanelBase)(this)).u_ComBg_Relation_1Image, ((BattlePreparePanelBase)(this)).u_ComTxt_Relation_1TextMeshProUGUI, ((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_1));
			_relationItems.Add((((BattlePreparePanelBase)(this)).u_ComCharacter2RectTransform, ((BattlePreparePanelBase)(this)).u_ComBg_Relation_2Image, ((BattlePreparePanelBase)(this)).u_ComTxt_Relation_2TextMeshProUGUI, ((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_2));
			_relationItems.Add((((BattlePreparePanelBase)(this)).u_ComCharacter3RectTransform, ((BattlePreparePanelBase)(this)).u_ComBg_Relation_3Image, ((BattlePreparePanelBase)(this)).u_ComTxt_Relation_3TextMeshProUGUI, ((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_3));
		}

		private unsafe void SetHobbiesInfo()
		{
			int num = 2;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldTeam battleWorldTeam = default;
			BattleWorldUnit battleWorldUnit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!BattlePreparePanel.TryViewUnit((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam), out battleWorldUnit))
					{
						goto IL_001c;
					}
					num = 1;
					break;
				default:
					if (((BattlePreparePanel)(this)).TryMyTeam(out battleWorldSnapshot, out battleWorldTeam))
					{
						num = 1;
						continue;
					}
					goto IL_001c;
				case 0:
					{
						((UIBase)(((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_Main)).SetActive((((byte)(0))) != 0);
						List<(RectTransform, Image, TextMeshProUGUI, Item_Realtion_Head)>.Enumerator enumerator = _relationItems.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00de:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0095;
										}
										num = 0;
										continue;
									}
									((GameObject)(((UnityEngine.Component)(enumerator.Current.Item1)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									goto IL_00de;
									continue;
									end_IL_0095:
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
						num = 0;
						break;
					}
					IL_001c:
					num = 0;
					continue;
				}
				break;
			}
			switch (num)
			{
			default:
				item_HobbyDatas.Clear();
				((YIUILoopScroll<Item_HobbyData, item_Hobby>)(_loopScroll)).SetDataRefresh((IList<Item_HobbyData>)(item_HobbyDatas));
				((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComEmptyBackUpRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				break;
			case 1:
			{
				CCharacter cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((battleWorldUnit.ConfigId));
				int num2 = ((CUnit)(cCharacter)).Id;
				((Item_Realtion_Head)(((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_Main)).SetCharacterConfigId((num2));
				((UIBase)(((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_Main)).SetActive((((byte)(1))) != 0);
				((BattlePreparePanel)(this)).SetRelationInfo((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam), (num2), (cfg.ip_character.IPCharacterEnum)((int)((CCharacter)(cCharacter)).IpId));
				((BattlePreparePanel)(this)).SetStatusInfo((cfg.ip_character.IPCharacterEnum)((int)((CCharacter)(cCharacter)).IpId));
				break;
			}
			}
		}

		private void SetStatusInfo(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 0;
			List<CultivationStatusDungeonData> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					item_HobbyDatas.Clear();
					list = ((DungeonComponent)(((Entity)(YIUIComponent.ClientScene)).DungeonComp())).GetCharacterStatusSkills((cfg.ip_character.IPCharacterEnum)((int)characterIP));
					if (list != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
				{
					List<CultivationStatusDungeonData>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00a5:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0063;
								}
								CultivationStatusDungeonData current = enumerator.Current;
								item_HobbyDatas.Add(new Item_HobbyData
								{
									StatusId = current.StatusID,
									SkillDesc = current.Description
								});
								goto IL_00a5;
								continue;
								end_IL_0063:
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
					break;
				}
				}
				break;
				IL_0016:
				num = 1;
			}
			switch (0)
			{
			}
			((GameObject)(((UnityEngine.Component)(((BattlePreparePanelBase)(this)).u_ComEmptyBackUpRectTransform)).gameObject)).SetActive((((item_HobbyDatas.Count == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
			((YIUILoopScroll<Item_HobbyData, item_Hobby>)(_loopScroll)).SetDataRefresh((IList<Item_HobbyData>)(item_HobbyDatas));
		}

		private unsafe void SetRelationInfo(BattleWorldSnapshot snapshot, BattleWorldTeam team, int mainConfigID, cfg.ip_character.IPCharacterEnum mainIPID)
		{
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = default;
			DungeonComponent dungeonComponent = default;
			object obj = default;
			List<(cfg.ip_character.IPCharacterEnum, int)> list = default;
			KeyValuePair<int, VGame.Battle.Model.CharacterExtraBuildData> current = default;
			cfg.ip_character.IPCharacterEnum key = default;
			int num2 = default;
			int num4 = default;
			string text = default;
			Color color2 = default;
			int num3 = default;
			int item = default;
			cfg.Cultivation.CCultivationRelationGrade cCultivationRelationGrade = default;
			Color color = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = null;
					goto IL_0082;
				case 1:
					obj2 = teamExtraBuildData2.data;
					goto IL_0082;
				default:
				{
					dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (teamExtraBuildData == null)
					{
						teamExtraBuildData2 = teamExtraBuildData;
						num = 3;
					}
					else
					{
						teamExtraBuildData2 = teamExtraBuildData;
						num = 1;
					}
					break;
				}
				case 0:
					{
						Dictionary<int, VGame.Battle.Model.CharacterExtraBuildData> dictionary = (Dictionary<int, VGame.Battle.Model.CharacterExtraBuildData>)obj;
						VGame.Core.Pool.PooledObject<List<(cfg.ip_character.IPCharacterEnum, int)>> pooledObject = VGame.Core.Pool.ListPool<(cfg.ip_character.IPCharacterEnum, int)>.Get(out *(List<(cfg.ip_character.IPCharacterEnum, int)>*)((UIntPtr)(&list)));
						try
						{
							if (dictionary != null)
							{
								switch (0)
								{
								}
								Dictionary<int, VGame.Battle.Model.CharacterExtraBuildData>.Enumerator enumerator = dictionary.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00f9:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (current.Value != null)
												{
													num = 3;
													continue;
												}
												break;
											default:
												current = enumerator.Current;
												key = (cfg.ip_character.IPCharacterEnum)current.Key;
												if (key != mainIPID)
												{
													num = 1;
													continue;
												}
												break;
											case 2:
												num2 = ((DungeonComponent)(dungeonComponent)).GetVtypeByIPCharacterEnum((cfg.ip_character.IPCharacterEnum)((int)key));
												if (num2 > 0)
												{
													num = 4;
													continue;
												}
												break;
											case 0:
												if (enumerator.MoveNext())
												{
													num = 5;
													continue;
												}
												goto end_IL_00d8;
											case 3:
												if (current.Value.OnStageState != (VGame.Battle.Model.EOnStageState)2)
												{
													num = 2;
													continue;
												}
												break;
											case 4:
												list.Add((key, num2));
												break;
											}
											goto IL_00f9;
											continue;
											end_IL_00d8:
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
							}
							num = 1;
														goto __obf_state_1004_2;
							__obf_state_1004_5:
								num4 = ExprUtility.Multiply((-1691519837), (0));
								text = null;
								color2 = Color.white;
								if (num3 < list.Count)
								{
									goto __obf_state_1004_4;
								}
								goto IL_0245;
							__obf_state_1004_default:
								num3 = 0;
								goto IL_024e;
							__obf_state_1004_4:
								{
									(cfg.ip_character.IPCharacterEnum, int) tuple = list[num3];
									cfg.ip_character.IPCharacterEnum item2 = tuple.Item1;
									item = tuple.Item2;
									cfg.Cultivation.ERelationGradeType eRelationGradeType = ((DungeonComponent)(dungeonComponent)).GetRelationToTargetCharacter((cfg.ip_character.IPCharacterEnum)((int)mainIPID), (cfg.ip_character.IPCharacterEnum)((int)item2));
									cCultivationRelationGrade = ((cfg.Cultivation.TbCultivationRelationGrade)(((Tables)(CfgManager.tables)).TbCultivationRelationGrade)).GetOrDefault((cfg.Cultivation.ERelationGradeType)((int)eRelationGradeType));
									if (cCultivationRelationGrade != null)
									{
										goto __obf_state_1004_2;
									}
									goto IL_0245;
								}
							__obf_state_1004_0:
								BattlePreparePanel.ApplyRelationSlot((_relationItems[num3]), (num4), (string)(text), (color2));
								num3 += 1;
								goto IL_024e;
							__obf_state_1004_2:
								num4 = item;
								text = Lang.GetText((((cfg.Cultivation.CCultivationRelationGrade)(cCultivationRelationGrade)).TextID), (((byte)(0))) != 0);
								if (UnityEngine.ColorUtility.TryParseHtmlString((string)(((cfg.Cultivation.CCultivationRelationGrade)(cCultivationRelationGrade)).TextBgColor), out color))
								{
									color2 = color;
								}
								goto IL_0245;
							__obf_state_1004_3:
								{
									if (num3 < _relationItems.Count)
									{
										goto __obf_state_1004_5;
									}
									return;
								}
							IL_024e:
								goto __obf_state_1004_3;
							IL_0245:
								goto __obf_state_1004_0;


						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0082:
					obj = obj2;
					num = 0;
					break;
				}
			}
		}

		private static void ApplyRelationSlot((RectTransform root, Image background, TextMeshProUGUI text, Item_Realtion_Head head) item, int configId, string relationText, Color backgroundColor)
		{
			int num = 2;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					((Item_Realtion_HeadBase)(item.head)).ApplyStateHeadStates((Item_Realtion_HeadBase.EHeadStates)(ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				case 1:
					num2 = (((string.IsNullOrEmpty(relationText) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_012b;
				case 3:
					num2 = 0;
					goto IL_012b;
				case 0:
				{
					bool flag = (byte)num3 != 0;
					((GameObject)(((UnityEngine.Component)(item.root)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(item.background)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(item.text)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = ((!flag) ? 4 : 5);
					break;
				}
				default:
					num = ((configId > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 3);
					break;
				case 5:
					{
						((Graphic)(item.background)).color = (backgroundColor);
						((TMP_Text)(item.text)).text = (string)(relationText);
						((Item_Realtion_HeadBase)(item.head)).ApplyStateHeadStates((Item_Realtion_HeadBase.EHeadStates)(0));
						((Item_Realtion_Head)(item.head)).SetCharacterConfigId((configId));
						return;
					}
					IL_012b:
					num3 = num2;
					num = 0;
					break;
				}
			}
		}

		static BattlePreparePanel()
		{
			Item_InBattle_SideTabData[] array = new Item_InBattle_SideTabData[3];
			array[0] = new Item_InBattle_SideTabData
			{
				Name = "属性",
				Icon = "属性页签"
			};
			array[1] = new Item_InBattle_SideTabData
			{
				Name = "状态",
				Icon = "状态页签"
			};
			array[2] = new Item_InBattle_SideTabData
			{
				Name = "风格",
				Icon = "风格页签"
			};
			SideTabDatas = array;
			Item_InBattle_SideTabData[] array2 = new Item_InBattle_SideTabData[2];
			array2[0] = new Item_InBattle_SideTabData
			{
				Name = "属性",
				Icon = "属性页签"
			};
			array2[1] = new Item_InBattle_SideTabData
			{
				Name = "风格",
				Icon = "风格页签"
			};
			SideTabDatas2 = array2;
		}
	}
}
