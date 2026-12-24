namespace VGame.YIUI.SideHud
{
	[PanelEvent]
	public sealed class SideHudPanel : SideHudPanelBase, IYIUIUpdate
	{
		private struct AttrScale
		{
			public FP MaxValue;

			public int MaxIdx;
		}

		[CompilerGenerated]
		private sealed class <DelaySetUIPos>d__19 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public SideHudPanel <>4__this;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <DelaySetUIPos>d__19(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 3;
				SideHudPanel sideHudPanel = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					default:
					{
						int num2 = <>1__state;
						sideHudPanel = <>4__this;
						num = num2 switch
						{
							0 => 1, 
							1 => 4, 
							2 => 0, 
							_ => 2, 
						};
						break;
					}
					case 1:
						<>1__state = -1;
						<>2__current = 338362722;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 4:
						<>1__state = -1;
						<>2__current = 338362722;
						<>1__state = 2;
						return (byte)(1) != 0;
					case 0:
						<>1__state = -1;
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_SetBuffJumpTextPos
						{
							buffSource = (BuffSource)3,
							Pos = ((UICameraMgr)(UICameraMgr.Instance)).UIPosToCanvasPos((((Transform)(((SideHudPanelBase)(sideHudPanel)).u_UIRT_Team1VP.OwnerRectTransform)).position))
						}));
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_SetBuffJumpTextPos
						{
							buffSource = (BuffSource)(4),
							Pos = ((UICameraMgr)(UICameraMgr.Instance)).UIPosToCanvasPos((((Transform)(((SideHudPanelBase)(sideHudPanel)).u_UIRT_Team2VP.OwnerRectTransform)).position))
						}));
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SideHudPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SideHudPanel sideHudPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((SideHudPanel)(sideHudPanel)).PlayHideAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e6;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e6;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e6:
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
		private struct <OnOpen>d__69 : IAsyncStateMachine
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
							goto IL_00dc;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dc;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00dc:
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
		private struct <OnOpenTween>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SideHudPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SideHudPanel sideHudPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 6);
					ETTask eTTask = default;
					EHudShowState eHudShowState = default;
					SideHudPanel sideHudPanel2 = default;
					SideHudPanel sideHudPanel4 = default;
					int isVisible = default;
					while (true)
					{
						SideHudPanel sideHudPanel3;
						int num3;
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = ((ETTask)(((SideHudPanel)(sideHudPanel)).RefreshAndPlayShowAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00be;
						default:
							eHudShowState = BattleScriptComponentViewSystem.GetBattleHudShowState((Scene)(YIUIComponent.ClientScene));
							num2 = ((eHudShowState == (EHudShowState)2) ? 8 : 3);
							continue;
						case 1:
							sideHudPanel3 = sideHudPanel2;
							num3 = 0;
							goto IL_01be;
						case 5:
							sideHudPanel4.m_IsVisible = (byte)isVisible != 0;
							((BasePanel)(sideHudPanel)).SetVisiblie(((sideHudPanel.m_IsVisible ? ((byte)1) : ((byte)0))) != 0);
							break;
						case 4:
							sideHudPanel3 = sideHudPanel2;
							num3 = (sideHudPanel.m_IsVisible ? 1 : 0);
							goto IL_01be;
						case 3:
							if (eHudShowState == (EHudShowState)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								sideHudPanel2 = sideHudPanel;
								num2 = 4;
							}
							else
							{
								sideHudPanel2 = sideHudPanel;
								num2 = 1;
							}
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00be;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00be:
							num2 = 7;
							continue;
							IL_01be:
							isVisible = num3;
							sideHudPanel4 = sideHudPanel3;
							num2 = 5;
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
		private struct <PlayHideAnim>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SideHudPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SideHudPanel sideHudPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_00ca;
						case 5:
							if (!sideHudPanel.m_IsVisible)
							{
								num2 = 8;
								break;
							}
							goto end_IL_0037;
						default:
							sideHudPanel.m_IsVisible = (byte)(0) != 0;
							if (((GameObject)(sideHudPanel.OwnerGameObject)).activeInHierarchy)
							{
								num2 = 7;
								break;
							}
							goto IL_00ca;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = ((ETTask)(((Animator)(((SideHudPanelBase)(sideHudPanel)).u_ComUI_SideHudAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_0172;
						case 1:
							if (((Behaviour)(sideHudPanel.OwnerCanvas)).enabled)
							{
								num2 = 6;
								break;
							}
							goto IL_00ca;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0172;
						case 8:
							((BasePanel)(sideHudPanel)).SetVisiblie((((byte)(0))) != 0);
							goto end_IL_0037;
						case 7:
							{
								if ((UnityEngine.Object)(sideHudPanel.OwnerCanvas) != (UnityEngine.Object)(null))
								{
									num2 = 1;
									break;
								}
								goto IL_00ca;
							}
							IL_00ca:
							num2 = 5;
							break;
							IL_0172:
							num2 = 2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshAndPlayShowAnim>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SideHudPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SideHudPanel sideHudPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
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
						default:
						{
							((SideHudPanel)(sideHudPanel)).FreshPauseState();
							sideHudPanel.m_IsVisible = (byte)(1) != 0;
							((BasePanel)(sideHudPanel)).SetVisiblie((((byte)(1))) != 0);
							ETTask eTTask2 = ((Animator)(((SideHudPanelBase)(sideHudPanel)).u_ComUI_SideHudAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((SideHudPanel)(sideHudPanel)).FreshShow((BattleWorldSnapshot)(SideHudPanel.ReadSnap()));
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_018d;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018d;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_018d:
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

		private YIUI_SideHudComponent self;

		public int team1Id;

		public int team2Id;

		private string selfPauseStr = "<size=28>等待暂停中</size>";

		private string enemyPauseStr = "<size=28>对方暂停中</size>";

		private string pauseStr = "PAUSE";

		private List<Item_SkillAttriValueData> mine_AttrDatas = new List<Item_SkillAttriValueData>();

		private List<Item_SkillAttriValue> mine_Attrs = new List<Item_SkillAttriValue>();

		private List<Item_SkillAttriValueData> enemy_AttrDatas = new List<Item_SkillAttriValueData>();

		private List<Item_SkillAttriValueRight> enemy_Attrs = new List<Item_SkillAttriValueRight>();

		private readonly Dictionary<int, AttrScale> attrScales = new Dictionary<int, AttrScale>();

		private int mineDisplayUnitId;

		private int enemyDisplayUnitId;

		private const int AttrRefreshFrameInterval = 7;

		private int attrRefreshFrameCounter;

		private const int SkillTipsAutoCloseSeconds = 5;

		private int _skillTipsCountDownGuid;

		public int totalPT;

		public int Pnum;

		private bool m_IsVisible;

		protected unsafe override void Initialize()
		{
			int num = 2;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num4 = default;
			int num6 = default;
			int num2 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 0:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount;
					goto IL_0510;
				case 4:
					team1Id = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
					team2Id = ((BattleWorldSnapshot)(battleWorldSnapshot)).OtherTeamOf((team1Id));
					((Item_SkillBar)(((SideHudPanelBase)(this)).u_UISlot_Item_SkillBar)).SetTipsCallback((Action<RectTransform, string, string>)(new Action<RectTransform, string, string>(OnSkillLongPressShowTips)), (System.Action)(new System.Action(HideSkillTips)));
					((RT_Team1VP)(((SideHudPanelBase)(this)).u_UIRT_Team1VP)).SetTeam((team1Id));
					((Item_SkillBarRight)(((SideHudPanelBase)(this)).u_UISlot_Item_SkillBarRight)).SetTipsCallback((Action<RectTransform, string, string>)(new Action<RectTransform, string, string>(OnSkillLongPressShowTips)), (System.Action)(new System.Action(HideSkillTips)));
					((RT_Team1VP)(((SideHudPanelBase)(this)).u_UIRT_Team2VP)).SetTeam((team2Id));
					((UnityEngine.Events.UnityEvent)(((Button)(((SideHudPanelBase)(this)).u_ComBtn_PauseButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickPauseBtn)));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnRoundPauseChange>)(new Action<Evt_OnRoundPauseChange>(OnRoundPauseChange)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_FreashTactic>)(new Action<Evt_FreashTactic>(OnFreashTactic)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(OnBattleEnd)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TacticUIView>)(new Action<Evt_TacticUIView>(OnUIView)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(OnPointEvent)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ChangeTeamMainMember>)(new Action<Evt_ChangeTeamMainMember>(OnChangeTeamMainMember)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_RoundScoreChange>)(new Action<Evt_RoundScoreChange>(OnRoundScoreChange)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BattleSkillUIItemSwitch>)(new Action<Evt_BattleSkillUIItemSwitch>(OnBattleSkillUIItemSwitch)), (((byte)(0))) != 0);
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount >= 2)
					{
						num5 = 2;
						goto IL_0510;
					}
					num = 0;
					break;
				default:
					self = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_SideHudComponent>();
					((SideHudPanel)(this)).HideSkillTips();
					((SideHudPanel)(this)).HideExplosionPointTips();
					((Item_BrustPoint_Score)(((SideHudPanelBase)(this)).u_UISlot_Item_BrustPoint_Score)).SetTipsCallback((System.Action)(new System.Action(OnBrustPointPressShowTips)), (System.Action)(new System.Action(HideExplosionPointTips)));
					((GameObject)(((UnityEngine.Component)(((SideHudPanelBase)(this)).u_ComClickAreaUIButton)).gameObject)).SetActive((((byte)(0))) != 0);
					((UnityEngine.Events.UnityEvent)(((Button)(((SideHudPanelBase)(this)).u_ComClickAreaUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickSkillTipsMask)));
					((UnityEngine.Events.UnityEvent)(((Button)(((SideHudPanelBase)(this)).u_ComClickAreaUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickSkillTipsMask)));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_SwitchUI>)(new Action<Evt_SwitchUI>(OnSwitchUI)), (((byte)(0))) != 0);
					battleWorldSnapshot = SideHudPanel.ReadSnap();
					if (battleWorldSnapshot != null)
					{
						num = 5;
						break;
					}
					goto IL_02e4;
				case 5:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount >= 2)
					{
						num = 4;
						break;
					}
					goto IL_02e4;
				case 6:
					num4 = num6;
					num2 = 0;
					goto IL_02f0;
				case 3:
					if (num2 >= num4)
					{
						goto IL_02e4;
					}
					num = 1;
					break;
				case 1:
				{
					ref BattleWorldTeam reference = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2));
					FP fP = reference.ApMax;
					int ap_Max = ((FP*)((nint)(&fP)))->AsInt();
					fP = reference.Ap;
					int num3 = ((FP*)((nint)(&fP)))->AsInt();
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TeamApChange
					{
						TeamId = reference.TeamId,
						OldValue = num3,
						Ap = num3,
						Ap_Max = ap_Max
					}));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02f0;
				}
				case 7:
					{
						Timing.RunCoroutine((IEnumerator<float>)(((SideHudPanel)(this)).DelaySetUIPos()), (GameObject)(OwnerGameObject));
						return;
					}
					IL_02f0:
					num = 3;
					break;
					IL_0510:
					num6 = num5;
					num = 6;
					break;
					IL_02e4:
					num = 7;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<DelaySetUIPos>d__19))]
		private IEnumerator<float> DelaySetUIPos()
		{
			return new <DelaySetUIPos>d__19(0)
			{
				<>4__this = this
			};
		}

		protected unsafe override void OnDestroy()
		{
			int num = 6;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			EventDispatcherComponent eventDispatcherComponent12 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent11 = default;
			EventDispatcherComponent eventDispatcherComponent9 = default;
			CountDownMgr countDownMgr = default;
			EventDispatcherComponent eventDispatcherComponent16 = default;
			EventDispatcherComponent eventDispatcherComponent14 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			YIUI_SideHudComponent yIUI_SideHudComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = 26;
					break;
				case 9:
					((EventDispatcherComponent)(eventDispatcherComponent7)).UnRegisterEvent((Action<Evt_OnRoundPauseChange>)(new Action<Evt_OnRoundPauseChange>(OnRoundPauseChange)));
					goto case 18;
				case 15:
					((EventDispatcherComponent)(eventDispatcherComponent12)).UnRegisterEvent((Action<Evt_TacticUIView>)(new Action<Evt_TacticUIView>(OnUIView)));
					goto case 1;
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 8;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 10;
					}
					break;
				}
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent15 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent15 == null)
					{
						eventDispatcherComponent5 = eventDispatcherComponent15;
						num = 32;
					}
					else
					{
						eventDispatcherComponent5 = eventDispatcherComponent15;
						num = 4;
					}
					break;
				}
				case 28:
					((EventDispatcherComponent)(eventDispatcherComponent11)).UnRegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(OnBattleEnd)));
					goto case 17;
				case 12:
				{
					EventDispatcherComponent eventDispatcherComponent8 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent8 == null)
					{
						eventDispatcherComponent9 = eventDispatcherComponent8;
						num = 19;
					}
					else
					{
						eventDispatcherComponent9 = eventDispatcherComponent8;
						num = 29;
					}
					break;
				}
				case 27:
					((CountDownMgr)(countDownMgr)).Remove(ref _skillTipsCountDownGuid);
					goto case 0;
				case 1:
					num = 30;
					break;
				case 10:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(OnPointEvent)));
					goto case 8;
				case 22:
				{
					EventDispatcherComponent eventDispatcherComponent18 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent18 == null)
					{
						eventDispatcherComponent12 = eventDispatcherComponent18;
						num = 1;
					}
					else
					{
						eventDispatcherComponent12 = eventDispatcherComponent18;
						num = 15;
					}
					break;
				}
				case 18:
					num = 2;
					break;
				case 19:
					num = 5;
					break;
				case 26:
				{
					EventDispatcherComponent eventDispatcherComponent17 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent17 == null)
					{
						eventDispatcherComponent16 = eventDispatcherComponent17;
						num = 20;
					}
					else
					{
						eventDispatcherComponent16 = eventDispatcherComponent17;
						num = 23;
					}
					break;
				}
				case 23:
					((EventDispatcherComponent)(eventDispatcherComponent16)).UnRegisterEvent((Action<Evt_FreashTactic>)(new Action<Evt_FreashTactic>(OnFreashTactic)));
					goto case 20;
				case 24:
					((EventDispatcherComponent)(eventDispatcherComponent14)).UnRegisterEvent((Action<Evt_SwitchUI>)(new Action<Evt_SwitchUI>(OnSwitchUI)));
					goto case 7;
				case 11:
					return;
				case 8:
					num = 12;
					break;
				case 21:
				{
					EventDispatcherComponent eventDispatcherComponent13 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent13 == null)
					{
						eventDispatcherComponent14 = eventDispatcherComponent13;
						num = 7;
					}
					else
					{
						eventDispatcherComponent14 = eventDispatcherComponent13;
						num = 24;
					}
					break;
				}
				case 16:
					num = 3;
					break;
				case 29:
					((EventDispatcherComponent)(eventDispatcherComponent9)).UnRegisterEvent((Action<Evt_ChangeTeamMainMember>)(new Action<Evt_ChangeTeamMainMember>(OnChangeTeamMainMember)));
					goto case 19;
				case 17:
					num = 22;
					break;
				case 20:
					num = 14;
					break;
				case 31:
					((EventDispatcherComponent)(eventDispatcherComponent4)).UnRegisterEvent((Action<Evt_RoundScoreChange>)(new Action<Evt_RoundScoreChange>(OnRoundScoreChange)));
					goto case 16;
				case 14:
				{
					EventDispatcherComponent eventDispatcherComponent10 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent10 == null)
					{
						eventDispatcherComponent11 = eventDispatcherComponent10;
						num = 17;
					}
					else
					{
						eventDispatcherComponent11 = eventDispatcherComponent10;
						num = 28;
					}
					break;
				}
				default:
				{
					CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr2 == null)
					{
						countDownMgr = countDownMgr2;
						num = 0;
					}
					else
					{
						countDownMgr = countDownMgr2;
						num = 27;
					}
					break;
				}
				case 0:
					num = 21;
					break;
				case 30:
				{
					EventDispatcherComponent eventDispatcherComponent6 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent6 == null)
					{
						eventDispatcherComponent7 = eventDispatcherComponent6;
						num = 18;
					}
					else
					{
						eventDispatcherComponent7 = eventDispatcherComponent6;
						num = 9;
					}
					break;
				}
				case 32:
					num = 25;
					break;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent5)).UnRegisterEvent((Action<Evt_BattleSkillUIItemSwitch>)(new Action<Evt_BattleSkillUIItemSwitch>(OnBattleSkillUIItemSwitch)));
					goto case 32;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 16;
					}
					else
					{
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 31;
					}
					break;
				}
				case 25:
				{
					YIUI_SideHudComponent yIUI_SideHudComponent3 = self;
					if (yIUI_SideHudComponent3 == null)
					{
						yIUI_SideHudComponent2 = yIUI_SideHudComponent3;
						num = 11;
					}
					else
					{
						yIUI_SideHudComponent2 = yIUI_SideHudComponent3;
						num = 13;
					}
					break;
				}
				case 13:
				{
					YIUI_SideHudComponent yIUI_SideHudComponent = yIUI_SideHudComponent2;
					TraceRt.ViewEnter((1940625874 ^ 0x6913BDFB));
					((DisposeObject)(yIUI_SideHudComponent)).Dispose();
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		private void OnClickPauseBtn()
		{
			int num = 1;
			Scene scene = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			Scene scene3 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene4 = scene;
					Evt_CallRoundPause evt_CallRoundPause = new Evt_CallRoundPause
					{
						teamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId
					};
					TraceRt.ViewEnter((151966849));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene4), (evt_CallRoundPause));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					obj2 = ((Scene)(scene3)).CurrentScene();
					goto IL_0122;
				case 4:
				{
					scene = (Scene)obj;
					Scene scene2 = scene;
					TraceRt.ViewEnter((114153947));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null && scene != null)
					{
						num = 6;
						break;
					}
					return;
				}
				case 2:
					obj2 = null;
					goto IL_0122;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene3 = clientScene;
						num = 2;
					}
					else
					{
						scene3 = clientScene;
						num = 3;
					}
					break;
				}
				case 6:
					num = ((((BattleWorldSnapshot)(battleWorldSnapshot)).WaitPauseTeamId != -1) ? 5 : 0);
					break;
				case 5:
					{
						UnityEngine.Debug.LogError(("暂停按钮已经处于等待状态"));
						return;
					}
					IL_0122:
					obj = obj2;
					num = 4;
					break;
				}
			}
		}

		public void OnBattleEnd(Evt_OnBattleEnd argv)
		{
			attrScales.Clear();
			((SideHudPanel)(this)).ResetAttrAnimBaseline((((byte)(1))) != 0);
			((SideHudPanel)(this)).ResetAttrAnimBaseline((((byte)(0))) != 0);
			((SideHudPanel)(this)).FreshShow((BattleWorldSnapshot)(SideHudPanel.ReadSnap()));
		}

		private void OnPointEvent(Evt_PointEvent argv)
		{
			int num = 1;
			BattleWorldSnapshot battleWorldSnapshot3 = default;
			BattleWorldSnapshot battleWorldSnapshot6 = default;
			int num4 = default;
			BattleWorldSnapshot battleWorldSnapshot7 = default;
			SideHudPanel sideHudPanel2 = default;
			SideHudPanel sideHudPanel = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			int num3 = default;
			while (true)
			{
				SideHudPanel sideHudPanel3;
				BattleWorldSnapshot battleWorldSnapshot8;
				int num5;
				BattleWorldSnapshot battleWorldSnapshot9;
				int num6;
				switch (num)
				{
				case 4:
				{
					int unitId = argv.UnitId;
					int teamId = argv.TeamId;
					bool flag = ((BattleWorldSnapshot)(battleWorldSnapshot3)).MainMemberOf((teamId)) == unitId;
					bool flag2 = teamId == team1Id;
					((SideHudPanel)(this)).ApplyDisplayCharacter((BattleWorldSnapshot)(battleWorldSnapshot3), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (unitId), ((flag ? ((byte)1) : ((byte)0))) != 0);
					BattleWorldSnapshot battleWorldSnapshot4 = battleWorldSnapshot3;
					bool flag3 = (flag2 ? 1 : 0) == 0;
					BattleWorldSnapshot battleWorldSnapshot5 = battleWorldSnapshot3;
					if (!flag2)
					{
						battleWorldSnapshot6 = battleWorldSnapshot5;
						num4 = (flag3 ? 1 : 0);
						battleWorldSnapshot7 = battleWorldSnapshot4;
						sideHudPanel2 = this;
						num = 3;
					}
					else
					{
						battleWorldSnapshot6 = battleWorldSnapshot5;
						num4 = (flag3 ? 1 : 0);
						battleWorldSnapshot7 = battleWorldSnapshot4;
						sideHudPanel2 = this;
						num = 5;
					}
					break;
				}
				case 2:
					battleWorldSnapshot3 = SideHudPanel.ReadSnap();
					if (battleWorldSnapshot3 != null)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					sideHudPanel3 = sideHudPanel2;
					battleWorldSnapshot8 = battleWorldSnapshot7;
					num5 = num4;
					battleWorldSnapshot9 = battleWorldSnapshot6;
					num6 = team1Id;
					goto IL_0106;
				case 5:
					sideHudPanel3 = sideHudPanel2;
					battleWorldSnapshot8 = battleWorldSnapshot7;
					num5 = num4;
					battleWorldSnapshot9 = battleWorldSnapshot6;
					num6 = team2Id;
					goto IL_0106;
				default:
					if (argv.EventID == BPDef.AttackStartEvtID)
					{
						num = 2;
						break;
					}
					return;
				case 0:
					{
						((SideHudPanel)(sideHudPanel)).ApplyDisplayCharacter((BattleWorldSnapshot)(battleWorldSnapshot), (((byte)num2)) != 0, (((BattleWorldSnapshot)(battleWorldSnapshot2)).MainMemberOf((num3))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_0106:
					num3 = num6;
					battleWorldSnapshot2 = battleWorldSnapshot9;
					num2 = num5;
					battleWorldSnapshot = battleWorldSnapshot8;
					sideHudPanel = sideHudPanel3;
					num = 0;
					break;
				}
			}
		}

		private void OnChangeTeamMainMember(Evt_ChangeTeamMainMember argv)
		{
			int num = 7;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 3:
					num = ((argv.TeamId != team1Id) ? 5 : 8);
					break;
				case 6:
					if (num2 == argv.OldUnitId)
					{
						num = 2;
						break;
					}
					return;
				case 5:
					if (argv.TeamId != team2Id)
					{
						return;
					}
					num = 4;
					break;
				default:
					battleWorldSnapshot = SideHudPanel.ReadSnap();
					if (battleWorldSnapshot != null)
					{
						num = 3;
						break;
					}
					return;
				case 4:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0092;
				case 8:
					flag = (byte)(1) != 0;
					goto IL_0092;
				case 0:
					num4 = enemyDisplayUnitId;
					goto IL_0129;
				case 2:
					((SideHudPanel)(this)).ApplyDisplayCharacter((BattleWorldSnapshot)(battleWorldSnapshot), ((flag ? ((byte)1) : ((byte)0))) != 0, (argv.NewUnitId), (((byte)(1))) != 0);
					return;
				case 1:
					{
						num2 = num3;
						if (num2 != 0)
						{
							num = 6;
							break;
						}
						return;
					}
					IL_0092:
					if (!flag)
					{
						num = 0;
						break;
					}
					num4 = mineDisplayUnitId;
					goto IL_0129;
					IL_0129:
					num3 = num4;
					num = 1;
					break;
				}
			}
		}

		private void OnBattleSkillUIItemSwitch(Evt_BattleSkillUIItemSwitch evt)
		{
			int num = 5;
			int teamId = default;
			int num8 = default;
			int num9 = default;
			int num7 = default;
			int num10 = default;
			bool flag = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num11 = default;
			int num5 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				int num4;
				int num6;
				switch (num)
				{
				case 8:
					num3 = evt.skillLv;
					goto IL_028a;
				case 6:
					if (teamId == team2Id)
					{
						num = 13;
						break;
					}
					return;
				case 14:
				{
					int num12 = num8;
					num9 = num7;
					if (num12 != 0)
					{
						num3 = evt.highlightSkillLv;
						goto IL_028a;
					}
					num = 8;
					break;
				}
				case 13:
					((Item_SkillBarRight)(((SideHudPanelBase)(this)).u_UISlot_Item_SkillBarRight)).OnSkillTrigger((evt.LogicId), (num9), (num10), ((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 4:
				{
					teamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num11)).TeamId;
					flag = evt.state == (1);
					bool flag2 = (uint)evt.highlightSkillId > (uint)ExprUtility.Multiply((-1691519837), (0));
					if (!flag2)
					{
						num5 = (flag2 ? 1 : 0);
						num = 2;
					}
					else
					{
						num5 = (flag2 ? 1 : 0);
						num = 12;
					}
					break;
				}
				default:
					if (evt.state != 0)
					{
						num = 3;
						break;
					}
					goto IL_013f;
				case 9:
					num10 = num2;
					num = ((teamId != team1Id) ? 6 : 15);
					break;
				case 11:
					battleWorldSnapshot = SideHudPanel.ReadSnap();
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 7;
					break;
				case 0:
					if (team1Id != 0)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (team2Id == 0)
					{
						return;
					}
					num = 11;
					break;
				case 7:
					num11 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((evt.LogicId));
					if (num11 >= 0)
					{
						num = 4;
						break;
					}
					return;
				case 15:
					((Item_SkillBar)(((SideHudPanelBase)(this)).u_UISlot_Item_SkillBar)).OnSkillTrigger((evt.LogicId), (num9), (num10), ((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 12:
					num4 = num5;
					num6 = evt.highlightSkillId;
					goto IL_027a;
				case 2:
					num4 = num5;
					num6 = evt.skillId;
					goto IL_027a;
				case 3:
					if (evt.state != (1))
					{
						return;
					}
					goto IL_013f;
				case 10:
					{
						if (evt.LogicId == 0)
						{
							return;
						}
						num = 0;
						break;
					}
					IL_028a:
					num2 = num3;
					num = 9;
					break;
					IL_027a:
					num7 = num6;
					num8 = num4;
					num = 14;
					break;
					IL_013f:
					num = 10;
					break;
				}
			}
		}

		private void SetAttribute(BattleWorldSnapshot snap, int logicId, bool isLeft)
		{
			if (snap == null || logicId == 0)
			{
				return;
			}
			int num = 2;
			int num2 = default;
			List<Item_SkillAttriValueData> list2 = default;
			Item_SkillAttriValueData item = default;
			CCharacterAttrShowConf current = default;
			FP fP3 = default;
			FP fP2 = default;
			FP maxValue = default;
			AttrScale value = default;
			int maxIdx2 = default;
			int num4 = default;
			Item_SkillAttriValueData value2 = default;
			while (true)
			{
				List<Item_SkillAttriValueData> list3;
				switch (num)
				{
				case 0:
					list3 = enemy_AttrDatas;
					goto IL_0077;
				default:
					num2 = ((BattleWorldSnapshot)(snap)).UnitIndexOf((logicId));
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					if (!isLeft)
					{
						num = 0;
						break;
					}
					list3 = mine_AttrDatas;
					goto IL_0077;
				case 1:
					{
						List<Item_SkillAttriValueData> list = list2;
						int numericStart = ((BattleWorldSnapshot)(snap)).UnitAt((num2)).NumericStart;
						int maxIdx = 0;
						FP fP = (FP)(-2147483648);
						list.Clear();
						int num3 = 0;
						List<CCharacterAttrShowConf>.Enumerator enumerator = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01f4:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 4:
										list.Add(item);
										num3 += 1;
										break;
									default:
										current = enumerator.Current;
										if (((CCharacterAttrShowConf)(current)).ShowType == (cfg.Board.EAttrShowType)2)
										{
											num = 2;
											continue;
										}
										break;
									case 6:
										fP = fP3;
										maxIdx = num3;
										goto IL_021c;
									case 3:
										fP2 = ((BattleWorldSnapshot)(snap)).Numeric((numericStart), (cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(current)).Numeric));
										fP3 = ((BattleWorldSnapshot)(snap)).Numeric((numericStart), (cfg.numeric.ENumericId)((int)(((CCharacterAttrShowConf)(current)).Numeric - (1))));
										item = new Item_SkillAttriValueData
										{
											Conf = current,
											value = fP2,
											lastValue = fP3
										};
										if ((fP) < (fP3))
										{
											num = 6;
											continue;
										}
										goto IL_021c;
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00f8;
										}
										num = 0;
										continue;
									case 2:
										if (((CCharacterAttrShowConf)(current)).Numeric != cfg.numeric.ENumericId.None)
										{
											num = 3;
											continue;
										}
										break;
									case 5:
										{
											if ((fP) < (fP2))
											{
												fP = fP2;
											}
											num = 4;
											continue;
										}
										IL_021c:
										num = 5;
										continue;
									}
									goto IL_01f4;
									continue;
									end_IL_00f8:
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
						num = 10;
						while (true)
						{
							switch (num)
							{
							case 1:
								maxValue = value.MaxValue;
								maxIdx2 = value.MaxIdx;
								num4 = 0;
								goto IL_0308;
							case 4:
								value = new AttrScale
								{
									MaxValue = ((SideHudPanel)(this)).BuildAttrMaxValue((fP)),
									MaxIdx = maxIdx
								};
								if (list.Count > 0)
								{
									num = 8;
									break;
								}
								goto IL_03e3;
							case 0:
								list[num4] = value2;
								num4 = ExprUtility.Add((num4), (1));
								goto IL_0308;
							case 7:
								YIUIMatchUIElementHelper.MatchUIElement((List<Item_SkillAttriValueData>)(list), (List<Item_SkillAttriValue>)(mine_Attrs), (Func<int, Item_SkillAttriValue>)(new Func<int, Item_SkillAttriValue>(CreateLeft)), (Action<Item_SkillAttriValueData, Item_SkillAttriValue, int>)(new Action<Item_SkillAttriValueData, Item_SkillAttriValue, int>(SetItem_SkillDataLeft)), (RectTransform)(((SideHudPanelBase)(this)).u_ComSlot_Item_SkillAttriValue_BlueYIUIPrefabSlot.rectTransform));
								return;
							default:
								if (!attrScales.TryGetValue(logicId, out value))
								{
									num = 4;
									break;
								}
								goto IL_03e3;
							case 8:
								if ((fP) > ((FP)(0)))
								{
									num = 3;
									break;
								}
								goto IL_03e3;
							case 2:
								value2.isMax = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								goto IL_0351;
							case 3:
								attrScales[logicId] = value;
								goto IL_03e3;
							case 5:
								value2 = list[num4];
								value2.maxValue = maxValue;
								if (num4 == maxIdx2)
								{
									num = 2;
									break;
								}
								goto IL_0351;
							case 6:
								if (num4 < list.Count)
								{
									num = 5;
								}
								else
								{
									num = (isLeft ? 7 : 9);
								}
								break;
							case 9:
								{
									YIUIMatchUIElementHelper.MatchUIElement((List<Item_SkillAttriValueData>)(list), (List<Item_SkillAttriValueRight>)(enemy_Attrs), (Func<int, Item_SkillAttriValueRight>)(new Func<int, Item_SkillAttriValueRight>(CreateRight)), (Action<Item_SkillAttriValueData, Item_SkillAttriValueRight, int>)(new Action<Item_SkillAttriValueData, Item_SkillAttriValueRight, int>(SetItem_SkillDataRight)), (RectTransform)(((SideHudPanelBase)(this)).u_ComSlot_Item_SkillAttriValue_RedYIUIPrefabSlot.rectTransform));
									return;
								}
								IL_0308:
								num = 6;
								break;
								IL_0351:
								num = 0;
								break;
								IL_03e3:
								num = 1;
								break;
							}
						}
					}
					IL_0077:
					list2 = list3;
					num = 1;
					break;
				}
			}
		}

		private unsafe FP BuildAttrMaxValue(FP currentMaxValue)
		{
			return (FP)(Mathf.Max((Mathf.CeilToInt((((FP*)((nint)(&currentMaxValue)))->AsFloat())) * ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).AttrOverride), (1)));
		}

		private void ResetAttrAnimBaseline(bool isLeft)
		{
			int num = ((!isLeft) ? 9 : 7);
			int num3 = default;
			Item_SkillAttriValue item_SkillAttriValue = default;
			int num2 = default;
			Item_SkillAttriValueRight item_SkillAttriValueRight = default;
			while (true)
			{
				switch (num)
				{
				case 11:
				{
					Item_SkillAttriValue item_SkillAttriValue2 = mine_Attrs[num3];
					if (item_SkillAttriValue2 == null)
					{
						item_SkillAttriValue = item_SkillAttriValue2;
						num = 0;
					}
					else
					{
						item_SkillAttriValue = item_SkillAttriValue2;
						num = 5;
					}
					break;
				}
				case 8:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00ad;
				case 3:
					num3 += 1;
					goto IL_0124;
				default:
					num3 = 0;
					goto IL_0124;
				case 2:
					if (num3 < mine_Attrs.Count)
					{
						num = 11;
						break;
					}
					return;
				case 9:
					num2 = 0;
					goto IL_00ad;
				case 0:
					num = 3;
					break;
				case 10:
				{
					Item_SkillAttriValueRight item_SkillAttriValueRight2 = enemy_Attrs[num2];
					if (item_SkillAttriValueRight2 == null)
					{
						item_SkillAttriValueRight = item_SkillAttriValueRight2;
						num = 6;
					}
					else
					{
						item_SkillAttriValueRight = item_SkillAttriValueRight2;
						num = 1;
					}
					break;
				}
				case 1:
					((Item_SkillAttriValueRight)(item_SkillAttriValueRight)).ResetAnimBaseline();
					goto case 6;
				case 4:
					if (num2 >= enemy_Attrs.Count)
					{
						return;
					}
					num = 10;
					break;
				case 5:
					((Item_SkillAttriValue)(item_SkillAttriValue)).ResetAnimBaseline();
					goto case 0;
				case 6:
					{
						num = 8;
						break;
					}
					IL_0124:
					num = 2;
					break;
					IL_00ad:
					num = 4;
					break;
				}
			}
		}

		private Item_SkillAttriValue CreateLeft(int idx)
		{
			return YIUIFactory.Instantiate<Item_SkillAttriValue>((RectTransform)(((SideHudPanelBase)(this)).u_ComSlot_Item_SkillAttriValue_BlueYIUIPrefabSlot.rectTransform));
		}

		private void SetItem_SkillDataLeft(Item_SkillAttriValueData item_SkillCardData, Item_SkillAttriValue item_SkillBar, int idx)
		{
			((Item_SkillAttriValue)(item_SkillBar)).SetConf((item_SkillCardData));
		}

		private Item_SkillAttriValueRight CreateRight(int idx)
		{
			return YIUIFactory.Instantiate<Item_SkillAttriValueRight>((RectTransform)(((SideHudPanelBase)(this)).u_ComSlot_Item_SkillAttriValue_RedYIUIPrefabSlot.rectTransform));
		}

		private void SetItem_SkillDataRight(Item_SkillAttriValueData item_SkillCardData, Item_SkillAttriValueRight item_SkillBar, int idx)
		{
			((Item_SkillAttriValueRight)(item_SkillBar)).SetConf((item_SkillCardData));
		}

		private void OnRoundScoreChange(Evt_RoundScoreChange argv)
		{
			((SideHudPanel)(this)).RefreshScore();
		}

		private void RefreshScore()
		{
			((SideHudPanel)(this)).RefreshScore((BattleWorldSnapshot)(SideHudPanel.ReadSnap()));
		}

		private void RefreshScore(BattleWorldSnapshot snap)
		{
			if (snap == null)
			{
				return;
			}
			int num = 3;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ((BattleWorldSnapshot)(snap)).CurRoundScore0;
					num3 = ((BattleWorldSnapshot)(snap)).CurRoundScore1;
					goto IL_0086;
				case 0:
					num2 = ((BattleWorldSnapshot)(snap)).CurRoundScore1;
					num3 = ((BattleWorldSnapshot)(snap)).CurRoundScore0;
					goto IL_0086;
				case 2:
					num = ((((BattleWorldSnapshot)(snap)).TeamIndexOf((team1Id)) != 0) ? 0 : 1);
					continue;
				case 4:
					{
						((Item_BrustPoint_Score)(((SideHudPanelBase)(this)).u_UISlot_Item_BrustPoint_Score)).SetScore((num2), (num3));
						return;
					}
					IL_0086:
					num = 4;
					continue;
				}
				if (team1Id == 0)
				{
					return;
				}
				num = 2;
			}
		}

		private void RefreshAgainstTag()
		{
			((SideHudPanel)(this)).RefreshAgainstTag((BattleWorldSnapshot)(SideHudPanel.ReadSnap()));
		}

		private void RefreshAgainstTag(BattleWorldSnapshot snap)
		{
			if (snap != null)
			{
				switch (0)
				{
				}
				((Item_BrustPoint_Score)(((SideHudPanelBase)(this)).u_UISlot_Item_BrustPoint_Score)).SetTag((string)(((BattleWorldSnapshot)(snap)).CurFeatureIcon));
			}
		}

		public void OnRoundPauseChange(Evt_OnRoundPauseChange argv)
		{
			((SideHudPanel)(this)).FreshPauseState();
		}

		public string GetPauseAnime(bool bWaiting, int num, int idx)
		{
						goto __obf_state_233_default;
			__obf_state_233_1:
				if (idx == num)
				{
					if (!bWaiting)
					{
						return "Idle";
					}
					return "Waiting";
				}
				return "Idle";
			__obf_state_233_default:
				if (idx <= num)
				{
					goto __obf_state_233_1;
				}
				return "Hide";


		}

		public void FreshPauseState()
		{
		}

		private void SetTotalPauseTime(int total)
		{
			((GameObject)(((UnityEngine.Component)(((SideHudPanelBase)(this)).u_ComPic_Times_BG_1Image)).gameObject)).Active((((((total < ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((SideHudPanelBase)(this)).u_ComPic_Times_BG_2Image)).gameObject)).Active((((((total < 2) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((SideHudPanelBase)(this)).u_ComPic_Times_BG_3Image)).gameObject)).Active((((((total < 3) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((SideHudPanelBase)(this)).u_UIPauseItem_1.OwnerGameObject)).Active((((((total < (1)) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((SideHudPanelBase)(this)).u_UIPauseItem_2.OwnerGameObject)).Active((((((total < 2) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((SideHudPanelBase)(this)).u_UIPauseItem_3.OwnerGameObject)).Active((((((total < 3) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void SetRestPauseTime(int num, bool bWaiting, bool bSelf)
		{
			((Animator)(((PauseItemBase)(((SideHudPanelBase)(this)).u_UIPauseItem_1)).u_ComPauseItemAnimator)).Play((string)(((SideHudPanel)(this)).GetPauseAnime(((bWaiting ? ((byte)1) : ((byte)0))) != 0, (num), (1))));
			((Animator)(((PauseItemBase)(((SideHudPanelBase)(this)).u_UIPauseItem_2)).u_ComPauseItemAnimator)).Play((string)(((SideHudPanel)(this)).GetPauseAnime(((bWaiting ? ((byte)1) : ((byte)0))) != 0, (num), (2))));
			((Animator)(((PauseItemBase)(((SideHudPanelBase)(this)).u_UIPauseItem_3)).u_ComPauseItemAnimator)).Play((string)(((SideHudPanel)(this)).GetPauseAnime(((bWaiting ? ((byte)1) : ((byte)0))) != 0, (num), (3))));
		}

		private void OnSwitchUI(Evt_SwitchUI argv)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 2;
						break;
					}
					return;
				default:
					num = ((!argv.bOpen) ? 3 : 4);
					break;
				case 3:
					((SideHudPanel)(this)).Hide();
					return;
				case 2:
					((ETTask)(((SideHudPanel)(this)).RefreshAndPlayShowAnim())).Coroutine();
					return;
				case 4:
					if (!argv.noPlaySpecial)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (!m_IsVisible)
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__46))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__47))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshAndPlayShowAnim>d__49))]
		private unsafe ETTask RefreshAndPlayShowAnim()
		{
			<RefreshAndPlayShowAnim>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnim>d__50))]
		private unsafe ETTask PlayHideAnim()
		{
			<PlayHideAnim>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void Hide()
		{
						goto __obf_state_234_default;
			__obf_state_234_default:
				if (((GameObject)(((SideHudPanelBase)(this)).u_UITips_SkillDetail.OwnerGameObject)).activeSelf)
				{
					goto __obf_state_234_3;
				}
				goto IL_007b;
			__obf_state_234_1:
				if (((GameObject)(((SideHudPanelBase)(this)).u_UISlot_ExplosionPointTips.OwnerGameObject)).activeSelf)
				{
					goto __obf_state_234_0;
				}
				goto IL_0090;
			__obf_state_234_3:
				((SideHudPanel)(this)).HideSkillTips();
				goto IL_007b;
			__obf_state_234_0:
				((SideHudPanel)(this)).HideExplosionPointTips();
				goto IL_0090;
			__obf_state_234_4:
				{
					((ETTask)(((SideHudPanel)(this)).PlayHideAnim())).Coroutine();
					return;
				}
			IL_007b:
				goto __obf_state_234_1;
			IL_0090:
				goto __obf_state_234_4;


		}

		public void FreshShow()
		{
			((SideHudPanel)(this)).FreshShow((BattleWorldSnapshot)(SideHudPanel.ReadSnap()));
		}

		private void FreshShow(BattleWorldSnapshot snap)
		{
			if (snap != null)
			{
				switch (0)
				{
				}
				((RT_Team1VP)(((SideHudPanelBase)(this)).u_UIRT_Team1VP)).FreshTeamTactic((BattleWorldSnapshot)(snap));
				((RT_Team1VP)(((SideHudPanelBase)(this)).u_UIRT_Team2VP)).FreshTeamTactic((BattleWorldSnapshot)(snap));
				((SideHudPanel)(this)).ApplyDisplayCharacter((BattleWorldSnapshot)(snap), (((byte)(1))) != 0, (((BattleWorldSnapshot)(snap)).MainMemberOf((team1Id))), (((byte)(1))) != 0);
				((SideHudPanel)(this)).ApplyDisplayCharacter((BattleWorldSnapshot)(snap), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((BattleWorldSnapshot)(snap)).MainMemberOf((team2Id))), (((byte)(1))) != 0);
				((SideHudPanel)(this)).RefreshAgainstTag((BattleWorldSnapshot)(snap));
				((SideHudPanel)(this)).RefreshScore((BattleWorldSnapshot)(snap));
			}
		}

		private void ApplyDisplayCharacter(BattleWorldSnapshot snap, bool isLeft, int logicId, bool isMain)
		{
			if (snap == null || logicId == 0)
			{
				return;
			}
			int num;
			if (!isLeft)
			{
				num = 3;
				goto IL_000b;
			}
			int num2 = mineDisplayUnitId;
			goto IL_010c;
			IL_010c:
			int num3 = num2;
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 != logicId)
					{
						num = ((!isLeft) ? 7 : 4);
						continue;
					}
					goto IL_0033;
				case 7:
					enemyDisplayUnitId = logicId;
					goto IL_00c3;
				case 5:
					((Item_SkillBarRight)(((SideHudPanelBase)(this)).u_UISlot_Item_SkillBarRight)).ApplyCharacter((BattleWorldSnapshot)(snap), (logicId), ((isMain ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00eb;
				case 4:
					mineDisplayUnitId = logicId;
					goto IL_00c3;
				case 1:
					((Item_SkillBar)(((SideHudPanelBase)(this)).u_UISlot_Item_SkillBar)).ApplyCharacter((BattleWorldSnapshot)(snap), (logicId), ((isMain ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00eb;
				case 6:
					((SideHudPanel)(this)).ResetAttrAnimBaseline(((isLeft ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0033;
				case 2:
					{
						((SideHudPanel)(this)).SetAttribute((BattleWorldSnapshot)(snap), (logicId), ((isLeft ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00eb:
					num = 2;
					continue;
					IL_00c3:
					num = 6;
					continue;
					IL_0033:
					num = (isLeft ? 1 : 5);
					continue;
				}
				break;
			}
			num2 = enemyDisplayUnitId;
			goto IL_010c;
		}

		private int DisplayUnitOf(BattleWorldSnapshot snap, bool isLeft)
		{
			int num;
			if (!isLeft)
			{
				num = 5;
				goto IL_0008;
			}
			int num2 = mineDisplayUnitId;
			goto IL_0095;
			IL_0095:
			int num3 = num2;
			num = 0;
			goto IL_0008;
			IL_0008:
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			int num6 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num4 = default;
			while (true)
			{
				BattleWorldSnapshot battleWorldSnapshot3;
				int num5;
				switch (num)
				{
				case 6:
					battleWorldSnapshot3 = battleWorldSnapshot2;
					num5 = team2Id;
					goto IL_00b9;
				case 0:
					num6 = num3;
					if (num6 != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0069;
				case 3:
					if (((BattleWorldSnapshot)(snap)).UnitIndexOf((num6)) >= 0)
					{
						return num6;
					}
					goto IL_0069;
				case 4:
					battleWorldSnapshot3 = battleWorldSnapshot2;
					num5 = team1Id;
					goto IL_00b9;
				case 1:
					if (!isLeft)
					{
						battleWorldSnapshot2 = snap;
						num = 6;
					}
					else
					{
						battleWorldSnapshot2 = snap;
						num = 4;
					}
					continue;
				case 2:
					{
						return ((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((num4));
					}
					IL_00b9:
					num4 = num5;
					battleWorldSnapshot = battleWorldSnapshot3;
					num = 2;
					continue;
					IL_0069:
					num = 1;
					continue;
				}
				break;
			}
			num2 = enemyDisplayUnitId;
			goto IL_0095;
		}

		public void OnUIView(Evt_TacticUIView argv)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((argv.teamNum != 0) ? 2 : 0);
					break;
				case 0:
					((RT_Team1VP)(((SideHudPanelBase)(this)).u_UIRT_Team1VP)).RefreshTacticUIView((argv));
					return;
				case 2:
					((RT_Team1VP)(((SideHudPanelBase)(this)).u_UIRT_Team2VP)).RefreshTacticUIView((argv));
					return;
				}
			}
		}

		public void OnFreashTactic(Evt_FreashTactic argv)
		{
						goto __obf_state_235_default;
			__obf_state_235_0:
				if (argv.TeamId == team2Id)
				{
					goto __obf_state_235_3;
				}
				return;
			__obf_state_235_3:
				((RT_Team1VP)(((SideHudPanelBase)(this)).u_UIRT_Team2VP)).FreshTeamTactic();
				return;
			__obf_state_235_default:
				if (argv.TeamId == team1Id)
				{
					goto __obf_state_235_1;
				}
				goto IL_0055;
			__obf_state_235_1:
				{
					((RT_Team1VP)(((SideHudPanelBase)(this)).u_UIRT_Team1VP)).FreshTeamTactic();
					goto IL_0055;
				}
			IL_0055:
				goto __obf_state_235_0;


		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			EHudShowState eHudShowState = default;
						goto __obf_state_236_default;
			__obf_state_236_6:
				if (!m_IsVisible)
				{
					goto __obf_state_236_1;
				}
				return;
			__obf_state_236_1:
				if (!tweenClosing)
				{
					goto __obf_state_236_7;
				}
				return;
			__obf_state_236_2:
				if (eHudShowState == (EHudShowState)(1))
				{
					goto __obf_state_236_5;
				}
				goto IL_00ae;
			__obf_state_236_4:
				if (eHudShowState == (EHudShowState)2)
				{
					goto __obf_state_236_6;
				}
				return;
			__obf_state_236_3:
				m_IsVisible = (byte)(0) != 0;
				((BasePanel)(this)).SetVisiblie((((byte)(0))) != 0);
				return;
			__obf_state_236_5:
				if (m_IsVisible)
				{
					goto IL_00ae;
				}
				goto IL_012f;
			__obf_state_236_default:
				((RT_Team1VP)(((SideHudPanelBase)(this)).u_UIRT_Team1VP)).Close();
				((RT_Team1VP)(((SideHudPanelBase)(this)).u_UIRT_Team2VP)).Close();
				eHudShowState = BattleScriptComponentViewSystem.GetBattleHudShowState((Scene)(YIUIComponent.ClientScene));
				if (eHudShowState != EHudShowState.Hidden)
				{
					goto __obf_state_236_2;
				}
				goto IL_012f;
			__obf_state_236_7:
				{
					((ETTask)(((SideHudPanel)(this)).RefreshAndPlayShowAnim())).Coroutine();
					return;
				}
			IL_00ae:
				goto __obf_state_236_4;
			IL_012f:
				goto __obf_state_236_3;


		}

		private unsafe void Update()
		{
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
						goto __obf_state_237_default;
			__obf_state_237_5:
				{
					int pnum = Pnum;
					FP pauseTime = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2)).PauseTime;
					if (pnum != ((FP*)((nint)(&pauseTime)))->AsInt())
					{
						goto __obf_state_237_2;
					}
					goto IL_007b;
				}
			__obf_state_237_2:
				((SideHudPanel)(this)).FreshPauseState();
				goto IL_007b;
			__obf_state_237_1:
				((SideHudPanel)(this)).TickRefreshAttribute((BattleWorldSnapshot)(battleWorldSnapshot));
				return;
			__obf_state_237_3:
				num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
				if (num2 >= 0)
				{
					goto __obf_state_237_5;
				}
				return;
			__obf_state_237_0:
				battleWorldSnapshot = SideHudPanel.ReadSnap();
				if (battleWorldSnapshot == null)
				{
					return;
				}
				goto __obf_state_237_6;
			__obf_state_237_6:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == 0)
				{
					return;
				}
				goto __obf_state_237_3;
			__obf_state_237_default:
				{
					if ((UnityEngine.Object)(OwnerRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_237_0;
					}
					return;
				}
			IL_007b:
				goto __obf_state_237_1;


		}

		private void TickRefreshAttribute(BattleWorldSnapshot snap)
		{
						goto __obf_state_238_default;
			__obf_state_238_4:
				attrRefreshFrameCounter = 0;
				if (team1Id != 0)
				{
					goto __obf_state_238_1;
				}
				return;
			__obf_state_238_1:
				if (team2Id != 0)
				{
					goto __obf_state_238_0;
				}
				return;
			__obf_state_238_2:
				attrRefreshFrameCounter = ExprUtility.Add((attrRefreshFrameCounter), (1));
				if (attrRefreshFrameCounter >= 7)
				{
					goto __obf_state_238_4;
				}
				return;
			__obf_state_238_default:
				if (!((GameObject)(OwnerGameObject)).activeInHierarchy || snap == null)
				{
					return;
				}
				goto __obf_state_238_2;
			__obf_state_238_0:
				((SideHudPanel)(this)).SetAttribute((BattleWorldSnapshot)(snap), (((SideHudPanel)(this)).DisplayUnitOf((BattleWorldSnapshot)(snap), (((byte)(1))) != 0)), (((byte)(1))) != 0);
				((SideHudPanel)(this)).SetAttribute((BattleWorldSnapshot)(snap), (((SideHudPanel)(this)).DisplayUnitOf((BattleWorldSnapshot)(snap), (((byte)(0))) != 0)), (((byte)(0))) != 0);
				return;


		}

		protected override void OnDisable()
		{
			((SideHudPanel)(this)).HideSkillTips();
			((SideHudPanel)(this)).HideExplosionPointTips();
		}

		private unsafe void OnSkillLongPressShowTips(RectTransform rect, string name, string desc)
		{
			int num = 3;
			CountDownMgr countDownMgr3 = default;
			Tips_SkillDetail tips_SkillDetail = default;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if ((UnityEngine.Object)(((SideHudPanelBase)(this)).u_ComClickAreaUIButton) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00fb;
				case 6:
					((CountDownMgr)(countDownMgr3)).Remove(ref _skillTipsCountDownGuid);
					goto case 0;
				default:
				{
					Tips_SkillDetail tips_SkillDetail2 = ((SideHudPanelBase)(this)).u_UITips_SkillDetail;
					if (tips_SkillDetail2 == null)
					{
						tips_SkillDetail = tips_SkillDetail2;
						num = 10;
					}
					else
					{
						tips_SkillDetail = tips_SkillDetail2;
						num = 5;
					}
					break;
				}
				case 5:
					((Tips_SkillDetail)(tips_SkillDetail)).Show((RectTransform)(rect), (string)(((ETextStyle)(4)).ReplaceColor((string)(name))), (string)(desc), (TipsAlignCorner)(ExprUtility.Xor((-2097817526), (-2097817525))), (TipsAlignDir)(5), (1270270880), (1270270880));
					goto case 10;
				case 8:
					return;
				case 10:
					num = 7;
					break;
				case 0:
					num = 9;
					break;
				case 9:
				{
					CountDownMgr countDownMgr4 = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr4 == null)
					{
						countDownMgr = countDownMgr4;
						num = 8;
					}
					else
					{
						countDownMgr = countDownMgr4;
						num = 4;
					}
					break;
				}
				case 1:
				{
					CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr2 == null)
					{
						countDownMgr3 = countDownMgr2;
						num = 0;
					}
					else
					{
						countDownMgr3 = countDownMgr2;
						num = 6;
					}
					break;
				}
				case 2:
					((GameObject)(((UnityEngine.Component)(((SideHudPanelBase)(this)).u_ComClickAreaUIButton)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_00fb;
				case 4:
					{
						((CountDownMgr)(countDownMgr)).Add(ref _skillTipsCountDownGuid, (-117324750), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(OnSkillTipsAutoClose)), (((byte)(0))) != 0);
						return;
					}
					IL_00fb:
					num = 1;
					break;
				}
			}
		}

		private void OnSkillTipsAutoClose(double residueTime, double elapseTime, double totalTime)
		{
			((SideHudPanel)(this)).HideSkillTips();
		}

		private void OnClickSkillTipsMask()
		{
			((SideHudPanel)(this)).HideSkillTips();
		}

		private unsafe void HideSkillTips()
		{
			int num = 6;
			Tips_SkillDetail tips_SkillDetail2 = default;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((GameObject)(((UnityEngine.Component)(((SideHudPanelBase)(this)).u_ComClickAreaUIButton)).gameObject)).activeSelf)
					{
						num = 2;
						break;
					}
					goto IL_009b;
				case 7:
					((Tips_SkillDetail)(tips_SkillDetail2)).Hide();
					goto case 8;
				case 1:
				{
					CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr2 == null)
					{
						countDownMgr = countDownMgr2;
						num = 4;
					}
					else
					{
						countDownMgr = countDownMgr2;
						num = 0;
					}
					break;
				}
				case 8:
					num = 3;
					break;
				case 4:
					return;
				case 3:
					if ((UnityEngine.Object)(((SideHudPanelBase)(this)).u_ComClickAreaUIButton) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_009b;
				default:
				{
					Tips_SkillDetail tips_SkillDetail = ((SideHudPanelBase)(this)).u_UITips_SkillDetail;
					if (tips_SkillDetail == null)
					{
						tips_SkillDetail2 = tips_SkillDetail;
						num = 8;
					}
					else
					{
						tips_SkillDetail2 = tips_SkillDetail;
						num = 7;
					}
					break;
				}
				case 2:
					((GameObject)(((UnityEngine.Component)(((SideHudPanelBase)(this)).u_ComClickAreaUIButton)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_009b;
				case 0:
					{
						((CountDownMgr)(countDownMgr)).Remove(ref _skillTipsCountDownGuid);
						return;
					}
					IL_009b:
					num = 1;
					break;
				}
			}
		}

		private void OnBrustPointPressShowTips()
		{
			BattleWorldSnapshot battleWorldSnapshot = default;
						goto __obf_state_239_default;
			__obf_state_239_0:
				battleWorldSnapshot = SideHudPanel.ReadSnap();
				if (battleWorldSnapshot == null)
				{
					return;
				}
				goto __obf_state_239_2;
			__obf_state_239_default:
				if (((SideHudPanelBase)(this)).u_UISlot_ExplosionPointTips != null)
				{
					goto __obf_state_239_0;
				}
				return;
			__obf_state_239_2:
				((ExplosionPointTips)(((SideHudPanelBase)(this)).u_UISlot_ExplosionPointTips)).OnShow((string)(((BattleWorldSnapshot)(battleWorldSnapshot)).CurFeatureIcon), (string)(((BattleWorldSnapshot)(battleWorldSnapshot)).CurFeatureName), (string)(((BattleWorldSnapshot)(battleWorldSnapshot)).CurFeatureDesc), (0), (ExprUtility.Multiply((-1691519837), (0))), (default), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;


		}

		private void HideExplosionPointTips()
		{
			int num = 3;
			object obj2 = default;
			ExplosionPointTips explosionPointTips = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_009e;
				case 4:
					if ((UnityEngine.Object)(obj2) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((GameObject)(((SideHudPanelBase)(this)).u_UISlot_ExplosionPointTips.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 1:
					{
						obj = explosionPointTips.OwnerGameObject;
						goto IL_009e;
					}
					IL_009e:
					obj2 = obj;
					num = 4;
					continue;
				}
				ExplosionPointTips explosionPointTips2 = ((SideHudPanelBase)(this)).u_UISlot_ExplosionPointTips;
				if (explosionPointTips2 == null)
				{
					explosionPointTips = explosionPointTips2;
					num = 0;
				}
				else
				{
					explosionPointTips = explosionPointTips2;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__69))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnUpdate()
		{
			((SideHudPanel)(this)).Update();
		}

		private static BattleWorldSnapshot ReadSnap()
		{
			int num = 3;
			Scene scene = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 1:
					obj3 = ((Scene)(scene)).CurrentScene();
					goto IL_0054;
				case 2:
					obj3 = null;
					goto IL_0054;
				case 0:
					{
						object obj = obj2;
						TraceRt.ViewEnter((639242459 ^ 0x398B2A83));
						BattleWorldSnapshot result = BattleWorldView.Read((Scene)(obj));
						TraceRt.ViewExit();
						return result;
					}
					IL_0054:
					obj2 = obj3;
					num = 0;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 2;
				}
				else
				{
					scene = clientScene;
					num = 1;
				}
			}
		}

		protected override void OnEventClickAttrBlueAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TeamInfoDetailPanel, int, int>((ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Xor((-2097817526), (-2097817525))), (EWindowOpenOption)(0)))).Coroutine();
		}

		protected override void OnEventClickAttrRedAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TeamInfoDetailPanel, int, int>((1), (ExprUtility.Xor((-2097817526), (-2097817525))), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}
	}
}
