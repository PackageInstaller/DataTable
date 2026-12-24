namespace VGame.YIUI.SkillDisplayHud
{
	[PanelEvent]
	public sealed class SkillDisplayHudPanel : SkillDisplayHudPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SkillDisplayHudPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SkillDisplayHudPanel skillDisplayHudPanel = <>4__this;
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
							eTTask = ((ETTask)(((SkillDisplayHudPanel)(skillDisplayHudPanel)).RefreshSkillsAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00ab;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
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
							IL_00ab:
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
		private struct <RefreshSkillsAsync>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SkillDisplayHudPanel <>4__this;

			private int <version>5__2;

			private BattleWorldSnapshot <snapshot>5__3;

			private int <opponentTeamId>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SkillDisplayHudPanel skillDisplayHudPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 14);
					int teamId = default;
					ETTask eTTask = default;
					int num4 = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							<opponentTeamId>5__4 = teamId;
							goto IL_00fa;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 == skillDisplayHudPanel.m_RefreshVersion)
							{
								num2 = 4;
								continue;
							}
							break;
						case 9:
							if (num4 >= ((BattleWorldSnapshot)(<snapshot>5__3)).TeamCount)
							{
								goto IL_00fa;
							}
							num2 = 10;
							continue;
						case 10:
							teamId = ((BattleWorldSnapshot)(<snapshot>5__3)).TeamAt((num4)).TeamId;
							if (teamId != 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_012a;
						case 4:
							if (((SkillDisplayHudPanelBase)(skillDisplayHudPanel)).u_UIPanel_SkillGroupR != null)
							{
								num2 = 12;
								continue;
							}
							break;
						default:
							num2 = ((num != (1)) ? 2 : 13);
							continue;
						case 12:
							eTTask = ((ETTask)(((Panel_SkillGroup)(((SkillDisplayHudPanelBase)(skillDisplayHudPanel)).u_UIPanel_SkillGroupR)).ShowAsync((BattleWorldSnapshot)(<snapshot>5__3), (<opponentTeamId>5__4), (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0214;
						case 8:
							num3 = ((BattleWorldSnapshot)(<snapshot>5__3)).MyTeamId;
							<opponentTeamId>5__4 = 0;
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0136;
						case 0:
							if (teamId != num3)
							{
								num2 = 11;
								continue;
							}
							goto IL_012a;
						case 15:
							num4 += 1;
							goto IL_0136;
						case 16:
							eTTask = ((ETTask)(((Panel_SkillGroup)(((SkillDisplayHudPanelBase)(skillDisplayHudPanel)).u_UIPanel_SkillGroup)).ShowAsync((BattleWorldSnapshot)(<snapshot>5__3), (num3), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_03f6;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03f6;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0214;
						case 2:
						{
							<version>5__2 = (skillDisplayHudPanel.m_RefreshVersion += 1);
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((ExprUtility.Xor((-127638408), (-508323289))));
							BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							<snapshot>5__3 = battleWorldSnapshot;
							if (<snapshot>5__3 == null)
							{
								break;
							}
							num2 = 8;
							continue;
						}
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_03f6:
							num2 = 5;
							continue;
							IL_00fa:
							num2 = 16;
							continue;
							IL_0136:
							num2 = 9;
							continue;
							IL_012a:
							num2 = 15;
							continue;
							IL_0214:
							num2 = 7;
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
					<snapshot>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<snapshot>5__3 = null;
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

		private bool isEnable = (byte)(1) != 0;

		private bool roundStart;

		private int m_RefreshVersion;

		protected override void Initialize()
		{
			((GameObject)(((GameObject)(((SkillDisplayHudPanelBase)(this)).u_UIPanel_SkillGroup.OwnerGameObject)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((GameObject)(((SkillDisplayHudPanelBase)(this)).u_UIPanel_SkillGroupR.OwnerGameObject)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnRoundStart>)(new Action<Evt_OnRoundStart>(OnRoundStart)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(OnEvt_OnRoundEnd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(OnBattleEnd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TeamResetPSkill>)(new Action<Evt_TeamResetPSkill>(OnTeamResetPSkill)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(OnTeamSortChange)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BattleSkillUIItemTriggerSwitch>)(new Action<Evt_BattleSkillUIItemTriggerSwitch>(OnEvt_BattleSkillUIItemTriggerSwitch)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BattleSkillUIItemSetActive>)(new Action<Evt_BattleSkillUIItemSetActive>(OnEvt_BattleSkillUIItemSetActive)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			isEnable = (byte)(1) != 0;
			((SkillDisplayHudPanel)(this)).TriggerShowAnim();
		}

		private void TriggerShowAnim()
		{
						goto __obf_state_224_default;
			__obf_state_224_0:
				((ETTask)(((Animator)(((SkillDisplayHudPanelBase)(this)).u_ComSkillDisplayHudPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).Coroutine();
				return;
			__obf_state_224_default:
				if (isEnable)
				{
					goto __obf_state_224_1;
				}
				return;
			__obf_state_224_1:
				if (roundStart)
				{
					goto __obf_state_224_0;
				}
				return;


		}

		protected override void OnDisable()
		{
			isEnable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected override void OnDestroy()
		{
			int num = 4;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			EventDispatcherComponent eventDispatcherComponent9 = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					((EventDispatcherComponent)(eventDispatcherComponent7)).UnRegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(OnTeamSortChange)));
					goto case 14;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent8 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent8 == null)
					{
						eventDispatcherComponent9 = eventDispatcherComponent8;
						num = 5;
					}
					else
					{
						eventDispatcherComponent9 = eventDispatcherComponent8;
						num = 10;
					}
					break;
				}
				case 8:
					((EventDispatcherComponent)(eventDispatcherComponent5)).UnRegisterEvent((Action<Evt_TeamResetPSkill>)(new Action<Evt_TeamResetPSkill>(OnTeamResetPSkill)));
					goto case 9;
				case 5:
					num = 15;
					break;
				case 13:
					num = 1;
					break;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(OnBattleEnd)));
					goto case 2;
				case 11:
				{
					EventDispatcherComponent eventDispatcherComponent10 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent10 == null)
					{
						eventDispatcherComponent5 = eventDispatcherComponent10;
						num = 9;
					}
					else
					{
						eventDispatcherComponent5 = eventDispatcherComponent10;
						num = 8;
					}
					break;
				}
				case 10:
					((EventDispatcherComponent)(eventDispatcherComponent9)).UnRegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(OnEvt_OnRoundEnd)));
					goto case 5;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent6 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent6 == null)
					{
						eventDispatcherComponent7 = eventDispatcherComponent6;
						num = 14;
					}
					else
					{
						eventDispatcherComponent7 = eventDispatcherComponent6;
						num = 12;
					}
					break;
				}
				case 9:
					num = 3;
					break;
				case 7:
					((EventDispatcherComponent)(eventDispatcherComponent4)).UnRegisterEvent((Action<Evt_OnRoundStart>)(new Action<Evt_OnRoundStart>(OnRoundStart)));
					goto case 13;
				case 14:
					num = 6;
					break;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 13;
					}
					else
					{
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 7;
					}
					break;
				}
				case 15:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 2;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 0;
					}
					break;
				}
				case 2:
					num = 11;
					break;
				case 6:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_BattleSkillUIItemTriggerSwitch>)(new Action<Evt_BattleSkillUIItemTriggerSwitch>(OnEvt_BattleSkillUIItemTriggerSwitch)));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_BattleSkillUIItemSetActive>)(new Action<Evt_BattleSkillUIItemSetActive>(OnEvt_BattleSkillUIItemSetActive)));
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnTeamSortChange(Evt_TeamSortChange argv)
		{
			((ETTask)(((SkillDisplayHudPanel)(this)).RefreshSkillsAsync())).Coroutine();
		}

		private void OnTeamResetPSkill(Evt_TeamResetPSkill evt_TeamResetPSkill)
		{
			((ETTask)(((SkillDisplayHudPanel)(this)).RefreshSkillsAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshSkillsAsync>d__12))]
		private unsafe ETTask RefreshSkillsAsync()
		{
			<RefreshSkillsAsync>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnRoundStart(Evt_OnRoundStart argv)
		{
			roundStart = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((SkillDisplayHudPanel)(this)).TriggerShowAnim();
		}

		public void OnEvt_OnRoundEnd(Evt_OnRoundEnd argv)
		{
			roundStart = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((ETTask)(((Animator)(((SkillDisplayHudPanelBase)(this)).u_ComSkillDisplayHudPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).Coroutine();
		}

		private void OnBattleEnd(Evt_OnBattleEnd argv)
		{
		}

		private void OnEvt_BattleSkillUIItemTriggerSwitch(Evt_BattleSkillUIItemTriggerSwitch evt)
		{
			int num = 1;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 0:
					num4 = 1;
					goto IL_0048;
				default:
					if (!evt.TriggerSwitch)
					{
						num = 0;
						break;
					}
					num4 = 2;
					goto IL_0048;
				case 2:
					{
						int num2 = num3;
						((SkillDisplayHudPanel)(this)).CheckSkillStateByUnit((evt.LogicId), (evt.SkillId), (num2));
						return;
					}
					IL_0048:
					num3 = num4;
					num = 2;
					break;
				}
			}
		}

		private void OnEvt_BattleSkillUIItemSetActive(Evt_BattleSkillUIItemSetActive evt)
		{
			int num = 0;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 3:
					num4 = 0;
					goto IL_005a;
				default:
					num = (evt.IsActive ? 2 : 3);
					break;
				case 2:
					num4 = 1;
					goto IL_005a;
				case 1:
					{
						int num2 = num3;
						((SkillDisplayHudPanel)(this)).CheckSkillStateByUnit((evt.LogicId), (evt.SkillId), (num2));
						return;
					}
					IL_005a:
					num3 = num4;
					num = 1;
					break;
				}
			}
		}

		private void CheckSkillStateByUnit(int logicId, int skillId, int state)
		{
			if (logicId == 0)
			{
				return;
			}
			int num = 7;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num4 = default;
			BattleWorldUnit battleWorldUnit = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 4:
					((Panel_SkillGroup)(((SkillDisplayHudPanelBase)(this)).u_UIPanel_SkillGroup)).CheckSkillState((skillId), (state));
					return;
				case 6:
					if (num2 == ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId)
					{
						num = 4;
						continue;
					}
					goto IL_00ae;
				case 0:
					num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((logicId));
					if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					num5 = battleWorldUnit.Group;
					goto IL_0164;
				case 3:
					battleWorldUnit = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num4));
					if (battleWorldUnit.TeamId != 0)
					{
						num5 = battleWorldUnit.TeamId;
						goto IL_0164;
					}
					num = 5;
					continue;
				case 1:
					num2 = num3;
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00ae;
				case 2:
					{
						((Panel_SkillGroup)(((SkillDisplayHudPanelBase)(this)).u_UIPanel_SkillGroupR)).CheckSkillState((skillId), (state));
						return;
					}
					IL_00ae:
					num = 2;
					continue;
					IL_0164:
					num3 = num5;
					num = 1;
					continue;
				}
				Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				TraceRt.ViewEnter((66720983));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void OnEventCloseSkillTipsAction()
		{
			((Panel_SkillGroup)(((SkillDisplayHudPanelBase)(this)).u_UIPanel_SkillGroup)).CloseSkillTips();
			((Panel_SkillGroup)(((SkillDisplayHudPanelBase)(this)).u_UIPanel_SkillGroupR)).CloseSkillTips();
		}
	}
}
