namespace VGame.YIUI.PVECoachAssessment
{
	public sealed class Item_ActivateDemand : Item_ActivateDemandBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass33_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ShowTipsPopup>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public MessageBoxStyle style;

				public <>c__DisplayClass33_0 <>4__this;

				public Func<ETTask> closeAction;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass33_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 2 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((ETTask<bool>)(((CoachNetworkComponent)(((CoachComponent)(((Entity)(YIUIComponent.ClientScene)).CoachComp())).NetworkComp())).RequestCoachTowerPrivilegeSwitch((obj.<>4__this._coachPrivilege.ID), ((obj.isEnable ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
								goto IL_016c;
							case 5:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								if (style == (MessageBoxStyle)(1))
								{
									num2 = 0;
									continue;
								}
								goto IL_016c;
							case 4:
								eTTask = ((ETTask)(closeAction())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_0108;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0108;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0108:
								num2 = 1;
								continue;
								IL_016c:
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

			public Item_ActivateDemand <>4__this;

			public bool isEnable;

			[AsyncStateMachine(typeof(<<ShowTipsPopup>b__0>d))]
			internal unsafe ETTask <ShowTipsPopup>b__0(MessageBoxStyle style, Func<ETTask> closeAction)
			{
				<<ShowTipsPopup>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.closeAction = closeAction;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		private CoachPrivilegeData _coachPrivilege;

		private cfg.Coach.CCoachPrivilege _curCoachPrivilege;

		private CoachComponent _coachComponent;

		private CoachRunningComponent _coachRunningComponent;

		private bool _isLock;

		private int _supplyCountdownGuid;

		private bool _supplyCountdownVisible;

		private const int FreePrivilegeDemandTextId = 300923;

		private const string NormalDemandText = "激活需求：";

		protected override void Initialize()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CoachUpdatePrivilegeActiveState>)(new Action<Evt_CoachUpdatePrivilegeActiveState>(PrivilegeActiveStateChanged)), (((byte)(0))) != 0);
					return;
				}
				_coachComponent = ((Entity)(YIUIComponent.ClientScene)).CoachComp();
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
						goto __obf_state_363_default;
			__obf_state_363_2:
				((Item_ActivateDemand)(this)).RefreshSupplyCountdown();
				return;
			__obf_state_363_0:
				if (_supplyCountdownGuid == 0)
				{
					goto __obf_state_363_3;
				}
				return;
			__obf_state_363_default:
				if (_supplyCountdownVisible)
				{
					goto __obf_state_363_0;
				}
				return;
			__obf_state_363_3:
				((Item_ActivateDemand)(this)).UpdateSupplyDisplay();
				if (_supplyCountdownVisible)
				{
					goto __obf_state_363_2;
				}
				return;


		}

		protected override void OnDisable()
		{
			((Item_ActivateDemand)(this)).RemoveSupplyCountdownTimer();
		}

		protected override void OnDestroy()
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CoachUpdatePrivilegeActiveState>)(new Action<Evt_CoachUpdatePrivilegeActiveState>(PrivilegeActiveStateChanged)));
					return;
				}
				((Item_ActivateDemand)(this)).StopSupplyCountdown();
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		protected override void OnEventClickItemAction()
		{
			int num = 14;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			Cfg.Coach.CoachEvaluationPrivilegeBase.ValueOneofCase valueOneofCase = default;
			while (true)
			{
				switch (num)
				{
				case 21:
				{
					((Tog_CommonSwitch)(((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_2)).PlayNoAct();
					string text5 = Lang.GetText((300164), (((byte)(0))) != 0);
					int num15 = 0;
					int num16 = 0;
					TraceRt.ViewEnter((273613799));
					UIHelper.ShowTips((string)(text5), (TipsMode)(num15), (num16));
					TraceRt.ViewExit();
					return;
				}
				case 16:
					if (((CoachRunningComponent)(_coachRunningComponent)).CanGetMorePrivilegePoints())
					{
						num = 3;
						break;
					}
					goto IL_0123;
				case 13:
					if (num3 > num4)
					{
						num = 7;
						break;
					}
					goto IL_00f4;
				case 24:
					num = ((!_coachPrivilege.IsEnabled) ? 8 : 10);
					break;
				case 4:
				{
					string text2 = Lang.GetText((300878), (((byte)(0))) != 0);
					int num7 = 0;
					int num8 = 0;
					TraceRt.ViewEnter((108054800));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num7), (num8));
					TraceRt.ViewExit();
					return;
				}
				case 12:
					((Item_ActivateDemand)(this)).ShowTipsPopup((300846), (((byte)(1))) != 0);
					return;
				case 2:
					if (_coachPrivilege.RequiredPoint > num2)
					{
						num = 1;
						break;
					}
					goto IL_05c8;
				case 6:
					num4 = ExprUtility.Subtract((_coachRunningComponent.MaxPrivilegeCount), (((CoachRunningComponent)(_coachRunningComponent)).GetActivePrivilegeCount()));
					num3 = ((Item_ActivateDemand)(this)).GetPrivilegeNeedCount();
					if (num3 > num4)
					{
						num = 5;
						break;
					}
					goto IL_04a7;
				case 8:
					num2 = _coachRunningComponent.MaxPrivilegePoints - ((CoachRunningComponent)(_coachRunningComponent)).GetActivePrivilegePoints();
					if (_coachPrivilege.RequiredPoint > num2)
					{
						num = 16;
						break;
					}
					goto IL_0123;
				case 17:
					((Item_ActivateDemand)(this)).ShowTipsPopup((300843), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 23:
					((Item_ActivateDemand)(this)).ShowTipsPopup((300844), (((byte)(0))) != 0);
					return;
				default:
					num = ((!_isLock) ? 24 : 15);
					break;
				case 20:
					if (!((Item_ActivateDemand)(this)).CheckSupplyPrivilegeCanDisable())
					{
						num = 4;
						break;
					}
					goto IL_02f4;
				case 18:
				{
					((Tog_CommonSwitch)(((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_2)).PlayNoAct();
					string text4 = Lang.GetText((300166), (((byte)(0))) != 0);
					int num13 = 0;
					int num14 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((528222124));
					UIHelper.ShowTips((string)(text4), (TipsMode)(num13), (num14));
					TraceRt.ViewExit();
					return;
				}
				case 11:
				{
					((Tog_CommonSwitch)(((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_2)).PlayNoAct();
					string text3 = Lang.GetText((300165), (((byte)(0))) != 0);
					int num11 = ExprUtility.Multiply((-1691519837), (0));
					int num12 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((37425039));
					UIHelper.ShowTips((string)(text3), (TipsMode)(num11), (num12));
					TraceRt.ViewExit();
					return;
				}
				case 15:
				{
					int num9 = 0;
					int num10 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Multiply((-212099677), (2111002259))));
					UIHelper.ShowTips((string)("考核等级未达标"), (TipsMode)(num9), (num10));
					TraceRt.ViewExit();
					return;
				}
				case 10:
					if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(_coachPrivilege.Effect)).ValueCase == (Cfg.Coach.CoachEvaluationPrivilegeBase.ValueOneofCase)3)
					{
						num = 20;
						break;
					}
					goto IL_02f4;
				case 7:
					if (!((CoachRunningComponent)(_coachRunningComponent)).CanGetMorePrivilegeCount())
					{
						num = 18;
						break;
					}
					goto IL_00f4;
				case 3:
				{
					((Tog_CommonSwitch)(((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_2)).PlayNoAct();
					string text = Lang.GetText((300163), (((byte)(0))) != 0);
					int num5 = 0;
					int num6 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((301542776));
					UIHelper.ShowTips((string)(text), (TipsMode)(num5), (num6));
					TraceRt.ViewExit();
					return;
				}
				case 5:
					if (((CoachRunningComponent)(_coachRunningComponent)).CanGetMorePrivilegeCount())
					{
						num = 11;
						break;
					}
					goto IL_04a7;
				case 19:
					if (_coachPrivilege.NextEnableTimestamp >= 0)
					{
						num = 9;
						break;
					}
					return;
				case 9:
					num = ((!((Item_ActivateDemand)(this)).IsInActivateCooldown()) ? 22 : 12);
					break;
				case 25:
					valueOneofCase = ((Cfg.Coach.CoachEvaluationPrivilegeBase)(_coachPrivilege.Effect)).ValueCase;
					num = ((valueOneofCase != (Cfg.Coach.CoachEvaluationPrivilegeBase.ValueOneofCase)6) ? 0 : 17);
					break;
				case 0:
					num = ((valueOneofCase == (Cfg.Coach.CoachEvaluationPrivilegeBase.ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321))) ? 23 : 26);
					break;
				case 22:
					((ETTask<bool>)(((CoachNetworkComponent)(((CoachComponent)(((Entity)(YIUIComponent.ClientScene)).CoachComp())).NetworkComp())).RequestCoachTowerPrivilegeSwitch((_coachPrivilege.ID), (((byte)(1))) != 0))).Coroutine();
					return;
				case 1:
					if (!((CoachRunningComponent)(_coachRunningComponent)).CanGetMorePrivilegePoints())
					{
						num = 21;
						break;
					}
					goto IL_05c8;
				case 26:
					{
						((Item_ActivateDemand)(this)).ShowTipsPopup((300845), (((byte)(0))) != 0);
						return;
					}
					IL_0123:
					num = 2;
					break;
					IL_04a7:
					num = 13;
					break;
					IL_00f4:
					num = 19;
					break;
					IL_05c8:
					num = 6;
					break;
					IL_02f4:
					num = 25;
					break;
				}
			}
		}

		private bool CheckSupplyPrivilegeCanDisable()
		{
			int num = 0;
			int num3 = default;
			Cfg.Coach.SupplyDeliveryLimitIncrease supplyDeliveryLimitIncrease = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_coachRunningComponent == null)
					{
						goto IL_003e;
					}
					num = 4;
					break;
				case 2:
				{
					bool flag = ((Item_ActivateDemand)(this)).IsSupplyPrivilegePending();
					num3 = ((Cfg.Coach.SupplyDeliveryLimitIncrease)(supplyDeliveryLimitIncrease)).AddPoint;
					num4 = ((CoachRunningComponent)(_coachRunningComponent)).GetActiveSupplyDeliveryLimitIncreaseCount();
					num2 = ((CoachRunningComponent)(_coachRunningComponent)).GetTodaySupplyCount();
					num = (flag ? 6 : 3);
					break;
				}
				default:
					if (_coachPrivilege != null)
					{
						num = 8;
						break;
					}
					goto IL_003e;
				case 8:
					if (_coachPrivilege.Effect != null)
					{
						num = 5;
						break;
					}
					goto IL_003e;
				case 4:
					supplyDeliveryLimitIncrease = ((Cfg.Coach.CoachEvaluationPrivilegeBase)(_coachPrivilege.Effect)).SupplyDeliveryLimitIncrease;
					num = ((supplyDeliveryLimitIncrease != null) ? 2 : 7);
					break;
				case 3:
					return ((ExprUtility.Add((num2), (num3)) > num4) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 7:
					return (byte)(1) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_003e:
					num = 1;
					break;
				}
			}
		}

		private bool IsSupplyPrivilegePending()
		{
			int num2 = default;
			KeyedList<CoachPrivilegeData, int> keyedList = default;
			long nextEnableTimestamp = default;
						goto __obf_state_364_default;
			__obf_state_364_2:
				if (_coachRunningComponent == null)
				{
					goto IL_0031;
				}
				goto __obf_state_364_7;
			__obf_state_364_4:
				num2 = ((KeyedList<CoachPrivilegeData, int>)(keyedList)).IndexOfKey((_coachPrivilege.ID));
				if (num2 >= 0)
				{
					goto __obf_state_364_6;
				}
				goto IL_0111;
			__obf_state_364_7:
				nextEnableTimestamp = _coachPrivilege.NextEnableTimestamp;
				keyedList = ((CoachRunningComponent)(_coachRunningComponent)).GetPrivileges();
				if (keyedList != null)
				{
					goto __obf_state_364_4;
				}
				goto IL_0111;
			__obf_state_364_3:
				return (byte)(0) != 0;
			__obf_state_364_1:
				nextEnableTimestamp = ((KeyedList<CoachPrivilegeData, int>)(keyedList))[(num2)].NextEnableTimestamp;
				goto IL_0111;
			__obf_state_364_default:
				if (_coachPrivilege != null)
				{
					goto __obf_state_364_2;
				}
				goto IL_0031;
			__obf_state_364_6:
				if (((KeyedList<CoachPrivilegeData, int>)(keyedList))[(num2)].NextEnableTimestamp > 0)
				{
					goto __obf_state_364_1;
				}
				goto IL_0111;
			__obf_state_364_5:
				{
					return ((CoachRunningComponent)(_coachRunningComponent)).IsPrivilegePendingEnable((nextEnableTimestamp));
				}
			IL_0031:
				goto __obf_state_364_3;
			IL_0111:
				goto __obf_state_364_5;


		}

		public void SetData(CoachPrivilegeData coachPrivilege)
		{
			if (coachPrivilege == null)
			{
				return;
			}
						goto __obf_state_365_default;
			__obf_state_365_default:
				if (_coachComponent != null)
				{
					goto __obf_state_365_2;
				}
				goto IL_0022;
			__obf_state_365_2:
				_coachRunningComponent = ((CoachComponent)(_coachComponent)).RunningComp();
				goto IL_0022;
			__obf_state_365_1:
				{
					_coachPrivilege = coachPrivilege;
					((Item_ActivateDemand)(this)).GetCoachPrivilegeCfg();
					((Item_ActivateDemand)(this)).CanActivatePrivilege();
					((Item_ActivateDemand)(this)).SetActivateDemandState((((byte)(0))) != 0);
					return;
				}
			IL_0022:
				goto __obf_state_365_1;


		}

		private unsafe void SetActivateDemandState(bool playTransition = false)
		{
			int num = 3;
			Color color4 = default;
			Color color3 = default;
			Color color = default;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			Color color2 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				default:
					((Item_ActivateDemand)(this)).ApplyDemandDisplay();
					num = ((_coachPrivilege.RequiredLevel > _coachComponent.CoachLevel) ? 12 : 7);
					break;
				case 9:
					UnityEngine.ColorUtility.TryParseHtmlString((string)("#FDFF6E"), out color4);
					((Graphic)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateCostNum)).color = (color4);
					num = ((((Cfg.Coach.CoachEvaluationPrivilegeBase)(_coachPrivilege.Effect)).ValueCase != (Cfg.Coach.CoachEvaluationPrivilegeBase.ValueOneofCase)3) ? 16 : 13);
					break;
				case 5:
					((UIStateBinder)(((Item_ActivateDemandBase)(this)).u_ComDemand)).ApplyState((0));
					((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateContentText)).text = (string)(Lang.GetText((((cfg.Coach.CCoachPrivilege)(_curCoachPrivilege)).NameTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					((Tog_CommonSwitch)(((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_1)).SetSwitchState((CoachPrivilegeData)(_coachPrivilege));
					if (playTransition)
					{
						num = 1;
						break;
					}
					goto IL_04cf;
				case 7:
					_isLock = (byte)(0) != 0;
					num = ((!_coachPrivilege.IsEnabled) ? 0 : 5);
					break;
				case 6:
					((Item_ActivateDemand)(this)).StopSupplyCountdown();
					((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateTimeText)).text = (string)("");
					UnityEngine.ColorUtility.TryParseHtmlString((string)("#FDFF6E"), out color3);
					((Graphic)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateClaimedText)).color = (color3);
					((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateClaimedText)).text = (string)("次日4:00生效");
					return;
				case 15:
					UnityEngine.ColorUtility.TryParseHtmlString((string)("#FDFF6E"), out color);
					((Graphic)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateTimeText)).color = (color);
					((Item_ActivateDemand)(this)).RefreshSupplyCountdown();
					return;
				case 8:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05da;
				case 11:
					num5 = ((((((cfg.Coach.CCoachPrivilege)(_curCoachPrivilege)).PrivilegeCountCost > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_05da;
				case 0:
					((UIStateBinder)(((Item_ActivateDemandBase)(this)).u_ComDemand)).ApplyState((1));
					((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_NormalContentText)).text = (string)(Lang.GetText((((cfg.Coach.CCoachPrivilege)(_curCoachPrivilege)).NameTextID), (((byte)(0))) != 0));
					((Tog_CommonSwitch)(((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_2)).SetSwitchState((CoachPrivilegeData)(_coachPrivilege));
					if (playTransition)
					{
						num = 4;
						break;
					}
					return;
				case 14:
					if (num4 != 0)
					{
						num = 17;
						break;
					}
					goto IL_008c;
				case 4:
					((Tog_CommonSwitch)(((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_2)).PlayTransition((((byte)(0))) != 0);
					return;
				case 10:
					((Item_ActivateDemand)(this)).StopSupplyCountdown();
					((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateTimeText)).text = (string)("");
					return;
				case 1:
					((Tog_CommonSwitch)(((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_1)).PlayTransition((((byte)(1))) != 0);
					goto IL_04cf;
				case 13:
					num = ((!((Item_ActivateDemand)(this)).IsSupplyPrivilegePending()) ? 2 : 6);
					break;
				case 2:
					num2 = ((CoachRunningComponent)(((CoachComponent)(_coachComponent)).RunningComp())).GetTodaySupplyCount();
					num3 = ((CoachRunningComponent)(((CoachComponent)(_coachComponent)).RunningComp())).GetActiveSupplyDeliveryLimitIncreaseCount();
					UnityEngine.ColorUtility.TryParseHtmlString((string)("#FDFF6E"), out color2);
					((Graphic)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateClaimedText)).color = (color2);
					((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateClaimedText)).text = (string)(ZString.Format((string)("今日已领取({0}/{1})"), (num2), (num3)));
					num = ((_curCoachPrivilege == null) ? 8 : 11);
					break;
				case 12:
					((UIStateBinder)(((Item_ActivateDemandBase)(this)).u_ComDemand)).ApplyState((2));
					((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_LockedContentText)).text = (string)(Lang.GetText((((cfg.Coach.CCoachPrivilege)(_curCoachPrivilege)).NameTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_LockedTipsText)).text = (string)(ZString.Format((string)("提升至<color=#e3ff65>{0}级</color>可解锁"), (_coachPrivilege.RequiredLevel - ExprUtility.Xor((-2097817526), (-2097817525)))));
					_isLock = (byte)(1) != 0;
					return;
				case 17:
					if (num2 < num3)
					{
						num = 15;
						break;
					}
					goto IL_008c;
				case 16:
					{
						((Item_ActivateDemand)(this)).StopSupplyCountdown();
						((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateTimeText)).text = (string)("");
						((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateClaimedText)).text = (string)("");
						return;
					}
					IL_04cf:
					num = 9;
					break;
					IL_008c:
					num = 10;
					break;
					IL_05da:
					num4 = num5;
					num = 14;
					break;
				}
			}
		}

		private bool IsFreeSupplyPrivilege()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_curCoachPrivilege != null)
					{
						num = 0;
						break;
					}
					goto IL_00ca;
				case 0:
					if (((cfg.Coach.CCoachPrivilege)(_curCoachPrivilege)).PrivilegeCountCost <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_00ca;
				case 5:
					return ((cfg.Coach.CCoachPrivilege)(_curCoachPrivilege)).PrivilegeEffect is SupplyDeliveryItemReplacement;
				case 2:
					num = ((((cfg.Coach.CCoachPrivilege)(_curCoachPrivilege)).PrivilegeEffect is cfg.Coach.SupplyDeliveryLimitIncrease) ? 3 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_00ca:
					num = 4;
					break;
				}
			}
		}

		private void ApplyDemandDisplay()
		{
			int num = 1;
			int num3 = default;
			int num5 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				string text4;
				int num2;
				string text2;
				switch (num)
				{
				case 2:
					text4 = _coachPrivilege.RequiredPoint.ToString();
					goto IL_010e;
				case 0:
					num2 = num3;
					text2 = Lang.GetText((300923), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00ff;
				default:
				{
					bool flag = ((Item_ActivateDemand)(this)).IsFreeSupplyPrivilege();
					if (!flag)
					{
						num3 = (flag ? 1 : 0);
						num = 5;
					}
					else
					{
						num3 = (flag ? 1 : 0);
						num = 0;
					}
					break;
				}
				case 4:
				{
					int num4 = num5;
					string text3 = (string)obj2;
					((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_DemandTextMeshProUGUI)).text = (string)(text3);
					((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_DemandTextMeshProUGUI_1)).text = (string)(text3);
					((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_DemandTextMeshProUGUI_2)).text = (string)(text3);
					if (num4 != 0)
					{
						text4 = string.Empty;
						goto IL_010e;
					}
					num = 2;
					break;
				}
				case 5:
					num2 = num3;
					text2 = "激活需求：";
					goto IL_00ff;
				case 3:
					{
						string text = (string)obj;
						((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateCostNum)).text = (string)(text);
						((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_NormalCostNum)).text = (string)(text);
						((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_LockedCostNum)).text = (string)(text);
						return;
					}
					IL_00ff:
					obj2 = text2;
					num5 = num2;
					num = 4;
					break;
					IL_010e:
					obj = text4;
					num = 3;
					break;
				}
			}
		}

		private void GetCoachPrivilegeCfg()
		{
			switch (0)
			{
			default:
			{
				List<cfg.Coach.CCoachPrivilege>.Enumerator enumerator = ((cfg.Coach.TbCoachPrivilege)(((Tables)(CfgManager.tables)).TbCoachPrivilege)).DataList.GetEnumerator();
				try
				{
					cfg.Coach.CCoachPrivilege current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 1:
								_curCoachPrivilege = current;
								return;
							}
							current = enumerator.Current;
							if (((cfg.Coach.CCoachPrivilege)(current)).ID != _coachPrivilege.ID)
							{
								break;
							}
							num = 1;
						}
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
			}
		}

		private int GetPrivilegeNeedCount()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
					if (_coachPrivilege.NeedCount > 0)
					{
						num = 5;
						break;
					}
					goto IL_0065;
				case 4:
					num = ((_curCoachPrivilege == null) ? 1 : 2);
					break;
				default:
					if (_coachPrivilege != null)
					{
						num = 0;
						break;
					}
					goto IL_0065;
				case 5:
					return _coachPrivilege.NeedCount;
				case 2:
					{
						return ((cfg.Coach.CCoachPrivilege)(_curCoachPrivilege)).PrivilegeCountCost;
					}
					IL_0065:
					num = 4;
					break;
				}
			}
		}

		private unsafe void CanActivatePrivilege()
		{
			int num = 5;
			GameObject gameObject3 = default;
			int num9 = default;
			int num5 = default;
			int num6 = default;
			int num3 = default;
			GameObject gameObject = default;
			int num2 = default;
			Color color2 = default;
			Color color3 = default;
			object obj = default;
			Color color = default;
			while (true)
			{
				GameObject gameObject2;
				int num4;
				GameObject gameObject4;
				switch (num)
				{
				case 0:
					gameObject2 = gameObject3;
					num4 = 0;
					goto IL_01fd;
				case 6:
					gameObject2 = gameObject3;
					num4 = ((num9 > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_01fd;
				case 4:
					gameObject4 = gameObject3;
					if (num5 <= num6)
					{
						gameObject3 = gameObject4;
						num = 2;
						break;
					}
					goto IL_01ef;
				case 2:
					gameObject4 = gameObject3;
					if (_coachComponent.CoachLevel >= _coachPrivilege.RequiredLevel)
					{
						gameObject3 = gameObject4;
						num = 6;
						break;
					}
					goto IL_01ef;
				default:
				{
					int num7 = ((CoachRunningComponent)(_coachRunningComponent)).GetMaxPrivilegePoints();
					num6 = ((CoachRunningComponent)(_coachRunningComponent)).GetMaxPrivilegeCount();
					int num8 = ((CoachRunningComponent)(_coachRunningComponent)).GetActivePrivilegePoints();
					num5 = ((CoachRunningComponent)(_coachRunningComponent)).GetActivePrivilegeCount() + ((Item_ActivateDemand)(this)).GetPrivilegeNeedCount();
					num3 = num7 - num8;
					num9 = RedDotHelper.GetCount((29), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					gameObject4 = ((UnityEngine.Component)(((Item_ActivateDemandBase)(this)).u_ComItem_RedPointRectTransform)).gameObject;
					if (num3 >= _coachPrivilege.RequiredPoint)
					{
						gameObject3 = gameObject4;
						num = 4;
						break;
					}
					goto IL_01ef;
				}
				case 1:
					((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
					UnityEngine.ColorUtility.TryParseHtmlString((string)("#AFB1B3"), out color2);
					((Graphic)(((Item_ActivateDemandBase)(this)).u_ComTxt_LockedCostNum)).color = (color2);
					UnityEngine.ColorUtility.TryParseHtmlString((string)("#FDFF6E"), out color3);
					((Graphic)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateCostNum)).color = (color3);
					obj = ((_coachPrivilege.RequiredPoint > num3) ? "#e65f81" : "#4D4D4D");
					num = 3;
					break;
				case 3:
					{
						UnityEngine.ColorUtility.TryParseHtmlString((string)(obj), out color);
						((Graphic)(((Item_ActivateDemandBase)(this)).u_ComTxt_NormalCostNum)).color = (color);
						return;
					}
					IL_01fd:
					num2 = num4;
					gameObject = gameObject2;
					num = 1;
					break;
					IL_01ef:
					gameObject3 = gameObject4;
					num = 0;
					break;
				}
			}
		}

		private unsafe void RefreshSupplyCountdown()
		{
			int num = 0;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				default:
					_supplyCountdownVisible = (byte)(1) != 0;
					if (_supplyCountdownGuid == 0)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					return;
				case 3:
				{
					CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr2 == null)
					{
						countDownMgr = countDownMgr2;
						num = 1;
					}
					else
					{
						countDownMgr = countDownMgr2;
						num = 2;
					}
					break;
				}
				case 2:
					((CountDownMgr)(countDownMgr)).Add(ref _supplyCountdownGuid, (1124146265), (-690150853), (CountDownMgr.TimerCallback)((CountDownMgr.TimerCallback)((double residueTime, double elapseTime, double totalTime) =>
					{
						((Item_ActivateDemand)(this)).UpdateSupplyDisplay();
					})), (((byte)(1))) != 0);
					return;
				}
			}
		}

		private void StopSupplyCountdown()
		{
			_supplyCountdownVisible = (byte)(0) != 0;
			((Item_ActivateDemand)(this)).RemoveSupplyCountdownTimer();
		}

		private unsafe void RemoveSupplyCountdownTimer()
		{
			int num = 1;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((CountDownMgr)(countDownMgr)).Remove(ref _supplyCountdownGuid);
					return;
				}
				CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
				if (countDownMgr2 == null)
				{
					countDownMgr = countDownMgr2;
					num = 0;
				}
				else
				{
					countDownMgr = countDownMgr2;
					num = 2;
				}
			}
		}

		private void UpdateSupplyDisplay()
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					text = ((Item_ActivateDemand)(this)).NextAcceptSupplyDeliveryTime();
					num = (string.IsNullOrEmpty(text) ? 4 : 1);
					break;
				case 3:
					if (((CoachComponent)(_coachComponent)).RunningComp() == null)
					{
						goto IL_0043;
					}
					num = 5;
					break;
				case 2:
					((Item_ActivateDemand)(this)).StopSupplyCountdown();
					return;
				case 1:
					((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateTimeText)).text = (string)(text);
					return;
				case 6:
					if (_coachPrivilege != null)
					{
						num = 3;
						break;
					}
					goto IL_0043;
				default:
					if (_coachComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_0043;
				case 4:
					{
						((TMP_Text)(((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateTimeText)).text = (string)("");
						((Item_ActivateDemand)(this)).StopSupplyCountdown();
						return;
					}
					IL_0043:
					num = 2;
					break;
				}
			}
		}

		private string NextAcceptSupplyDeliveryTime()
		{
			int num = 3;
			CoachRunningComponent coachRunningComponent = default;
			object obj = default;
			long lastSupplyTimestamp = default;
			long num5 = default;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = ((CoachComponent)(_coachComponent)).RunningComp();
					goto IL_0185;
				case 5:
					coachRunningComponent = (CoachRunningComponent)obj;
					if (coachRunningComponent == null)
					{
						return "";
					}
					num = 4;
					break;
				case 0:
				{
					long num6 = ExprUtility.Add((lastSupplyTimestamp), (_coachComponent.SupplyDeliverTime));
					long num7 = ((Item_ActivateDemand)(this)).GetCurrentServerUnixTimeSeconds();
					num5 = num6 - num7;
					if (num5 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return "";
					}
					num = 6;
					break;
				}
				default:
					if (_coachComponent != null)
					{
						num = 1;
						break;
					}
					obj2 = null;
					goto IL_0185;
				case 4:
					lastSupplyTimestamp = coachRunningComponent.LastSupplyTimestamp;
					if (lastSupplyTimestamp < 0)
					{
						return "";
					}
					num = 0;
					break;
				case 2:
					return ZString.Format((string)("{0:D2}:{1:D2}:{2:D2}"), (num4), (num2), (num3));
				case 6:
					num4 = (int)(num5 / (3600));
					num2 = (int)ExprUtility.Divide((num5 % (3600)), (60));
					num3 = (int)(num5 % 60);
					num = ((num4 <= 0) ? 7 : 2);
					break;
				case 7:
					{
						return ZString.Format((string)("{0:D2}:{1:D2}"), (num2), (num3));
					}
					IL_0185:
					obj = obj2;
					num = 5;
					break;
				}
			}
		}

		private long GetCurrentServerUnixTimeSeconds()
		{
			return (long)((ServerTimeClock)(((ZoneSession)(((Entity)(YIUIComponent.ClientScene)).GetComponent<ZoneSession>())).ServerTimeClock)).GetServerTime();
		}

		public RectTransform GetRectTransform(int privilegeId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return OwnerRectTransform;
				}
				if (privilegeId == _coachPrivilege.ID)
				{
					num = 0;
					continue;
				}
				return null;
			}
		}

		private void PrivilegeActiveStateChanged(Evt_CoachUpdatePrivilegeActiveState evt)
		{
			int num = 4;
			KeyedList<CoachPrivilegeData, int> keyedList = default;
			CoachPrivilegeData current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_coachRunningComponent == null)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					if (_coachComponent != null)
					{
						num = 3;
						break;
					}
					goto IL_0055;
				case 3:
					_coachRunningComponent = ((CoachComponent)(_coachComponent)).RunningComp();
					goto IL_0055;
				case 5:
					keyedList = ((CoachRunningComponent)(_coachRunningComponent)).GetPrivileges();
					if (keyedList != null)
					{
						num = 0;
						break;
					}
					return;
				default:
					if (_coachPrivilege != null)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					{
						using (IEnumerator<CoachPrivilegeData> enumerator = ((IEnumerable<CoachPrivilegeData>)keyedList).GetEnumerator())
						{
							while (true)
							{
								IL_00d3:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00b7;
										}
										num = 0;
										continue;
									case 1:
										_coachPrivilege = current;
										goto end_IL_00b7;
									}
									current = enumerator.Current;
									if (current.ID == _coachPrivilege.ID)
									{
										num = 1;
										continue;
									}
									goto IL_00d3;
									continue;
									end_IL_00b7:
									break;
								}
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								((Item_ActivateDemand)(this)).SetActivateDemandState((((byte)(1))) != 0);
								return;
							}
							((Item_ActivateDemand)(this)).CanActivatePrivilege();
							if (evt.PrivilegeID == _coachPrivilege.ID)
							{
								num = 0;
								continue;
							}
							return;
						}
					}
					IL_0055:
					num = 2;
					break;
				}
			}
		}

		private bool IsInActivateCooldown()
		{
			int num = 0;
			long nextEnableTimestamp = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					nextEnableTimestamp = _coachPrivilege.NextEnableTimestamp;
					num = ((nextEnableTimestamp <= 0) ? 2 : 1);
					break;
				case 1:
				{
					long num2 = ((Item_ActivateDemand)(this)).GetCurrentServerUnixTimeSeconds();
					return nextEnableTimestamp > num2;
				}
				}
			}
		}

		private void ShowTipsPopup(int contentTexID, bool isEnable)
		{
			int num = 1;
			PopupData popupData6 = default;
			PopupData popupData8 = default;
			PopupData popupData2 = default;
			PopupData popupData3 = default;
			object title = default;
			string contentText = default;
			<>c__DisplayClass33_0 obj = default;
			while (true)
			{
				PopupData popupData5;
				PopupData popupData7;
				string text;
				switch (num)
				{
				case 2:
					popupData5 = popupData6;
					popupData7 = popupData8;
					text = "特权关闭提示";
					goto IL_00bf;
				case 0:
					popupData5 = popupData6;
					popupData7 = popupData8;
					text = "特权激活提示";
					goto IL_00bf;
				case 3:
					{
						PopupData popupData = popupData2;
						popupData3.Title = (string)title;
						popupData.PopupState = (CommonPopupState)(1);
						popupData.ContentText = contentText;
						popupData.OkLabel = Lang.GetText((301001), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						popupData.CancelLabel = "取消";
						popupData.Style = (MessageBoxStyle)3;
						popupData.Callback = obj.<ShowTipsPopup>b__0;
						PopupData popupData4 = popupData;
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(popupData4), (EWindowOpenOption)(0)))).Coroutine();
						return;
					}
					IL_00bf:
					title = text;
					popupData3 = popupData7;
					popupData2 = popupData5;
					num = 3;
					continue;
				}
				obj = new <>c__DisplayClass33_0();
				obj.<>4__this = this;
				obj.isEnable = isEnable;
				contentText = ZString.Format((string)(Lang.GetText((300904), (((byte)(0))) != 0)), (string)(Lang.GetText((contentTexID), (((byte)(0))) != 0)));
				PopupData popupData9 = new PopupData();
				if (!obj.isEnable)
				{
					popupData8 = popupData9;
					popupData6 = popupData9;
					num = 2;
				}
				else
				{
					popupData8 = popupData9;
					popupData6 = popupData9;
					num = 0;
				}
			}
		}
	}
}
