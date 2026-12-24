namespace VGame.YIUI.CultivationNightHealing
{
	public sealed class Item_SubNightBattleOption : Item_SubNightBattleOptionBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimation>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SubNightBattleOption <>4__this;

			public ETCancellationToken cancellationToken;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SubNightBattleOption item_SubNightBattleOption = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_SubNightBattleOptionBase)(item_SubNightBattleOption)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_SubNightBattleOption_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(cancellationToken), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0115;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0115;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((UIBase)(item_SubNightBattleOption)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_0115:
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

		private Action<NightScheduleBattleData> _clickCallback;

		private NightScheduleBattleData _data;

		private CultivationScheduleComponent _component => ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationNightScheduleChanged>)(new Action<Evt_CultivationNightScheduleChanged>(OnNightScheduleChanged)), (((byte)(0))) != 0);
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_SubNightBattleOptionBase)(this)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
			((Item_SubNightBattleOption)(this)).PlayShowAnimation();
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationNightScheduleChanged>)(new Action<Evt_CultivationNightScheduleChanged>(OnNightScheduleChanged)));
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_SubNightBattleOptionBase)(this)).u_ComClickUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClick)));
		}

		public void Update(NightScheduleBattleData data, Action<NightScheduleBattleData> clickCallback)
		{
			switch ((data != null) ? 1 : 0)
			{
			default:
				((UIBase)(this)).SetActive((((byte)(0))) != 0);
				break;
			case 1:
				_data = data;
				((UIBase)(this)).SetActive((((byte)(1))) != 0);
				_clickCallback = clickCallback;
				((Item_SubNightBattleOption)(this)).UpdateEntryState();
				break;
			}
		}

		private void UpdateEntryState()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					((Item_SubNightBattleOptionBase)(this)).ApplyStatestate((Item_SubNightBattleOptionBase.Estate)(ExprUtility.Xor((-2097817526), (-2097817525))));
					((Item_SubNightBattleOptionBase)(this)).ApplyStatebattleResult((Item_SubNightBattleOptionBase.EbattleResult)(0));
					goto IL_00ff;
				case 2:
					((Item_SubNightBattleOptionBase)(this)).ApplyStatestate((Item_SubNightBattleOptionBase.Estate)(1));
					((Item_SubNightBattleOptionBase)(this)).ApplyStatebattleResult((Item_SubNightBattleOptionBase.EbattleResult)(ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00ff;
				case 0:
					((Item_SubNightBattleOptionBase)(this)).ApplyStatestate((Item_SubNightBattleOptionBase.Estate)(0));
					goto IL_00ff;
				default:
					switch (_data.State)
					{
					case EnumZoneCultivateNightBattleState.ECultivateNightBattleStateFailed:
						num = 2;
						goto end_IL_0007;
					case EnumZoneCultivateNightBattleState.ECultivateNightBattleStateFinished:
						num = 4;
						goto end_IL_0007;
					case EnumZoneCultivateNightBattleState.ECultivateNightBattleStateDefault:
						num = 0;
						goto end_IL_0007;
					}
					goto IL_00ff;
				case 1:
					{
						((TMP_Text)(((Item_SubNightBattleOptionBase)(this)).u_ComTxt_Diffcult)).text = (string)(Lang.GetText((_data.ShowTitleID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
						((TMP_Text)(((Item_SubNightBattleOptionBase)(this)).u_ComTxt_StarNum)).text = (string)(_data.Star.ToString());
						((TMP_Text)(((Item_SubNightBattleOptionBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(Lang.GetText((_data.ShowTextID), (((byte)(0))) != 0));
						((Item_SubNightBattleOption)(this)).UpdateEnable(((((Item_SubNightBattleOption)(this)).IsEnable() ? ((byte)1) : ((byte)0))) != 0);
						((Item_SubNightBattleOption)(this)).UpdateSelected(((((Item_SubNightBattleOption)(this)).IsSelected() ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00ff:
					num = 1;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private void OnClick()
		{
			int num = 0;
			Action<NightScheduleBattleData> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((0xEEE0B7F ^ 531132963));
					UIHelper.ShowTips((string)("已挑战"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 4:
				{
					Action<NightScheduleBattleData> clickCallback = _clickCallback;
					if (clickCallback == null)
					{
						action = clickCallback;
						num = 3;
					}
					else
					{
						action = clickCallback;
						num = 1;
					}
					break;
				}
				case 3:
					return;
				default:
					num = ((_data.State == EnumZoneCultivateNightBattleState.ECultivateNightBattleStateDefault) ? 4 : 2);
					break;
				case 1:
					action(_data);
					return;
				}
			}
		}

		private void OnNightScheduleChanged(Evt_CultivationNightScheduleChanged evt)
		{
			((Item_SubNightBattleOption)(this)).UpdateEnable(((((Item_SubNightBattleOption)(this)).IsEnable() ? ((byte)1) : ((byte)0))) != 0);
			((Item_SubNightBattleOption)(this)).UpdateSelected(((((Item_SubNightBattleOption)(this)).IsSelected() ? ((byte)1) : ((byte)0))) != 0);
		}

		private bool IsEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Item_SubNightBattleOption)(this))._component.CurrentNightArrangeID == ((NightScheduleBattleData)(_data)).ID;
				case 1:
					return _data.State == (EnumZoneCultivateNightBattleState)ExprUtility.Multiply((-1691519837), (0));
				}
				num = ((!((CultivationScheduleComponent)(((Item_SubNightBattleOption)(this))._component)).HasSelectedNightArrange()) ? 1 : 2);
			}
		}

		private bool IsSelected()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((Item_SubNightBattleOption)(this))._component.CurrentNightArrangeType == (int)((NightScheduleBattleData)(_data)).ScheduleType;
				case 2:
					return (byte)(0) != 0;
				}
				num = ((((Item_SubNightBattleOption)(this))._component.CurrentNightArrangeID != ((NightScheduleBattleData)(_data)).ID) ? 2 : 1);
			}
		}

		private void UpdateEnable(bool enable)
		{
			((GameObject)(((UnityEngine.Component)(((Item_SubNightBattleOptionBase)(this)).u_ComImg_DisableMaskRectTransform)).gameObject)).SetActive(((((enable ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateSelected(bool selected)
		{
			((GameObject)(((UnityEngine.Component)(((Item_SubNightBattleOptionBase)(this)).u_ComImg_SelectFrameRectTransform)).gameObject)).SetActive(((selected ? ((byte)1) : ((byte)0))) != 0);
		}

		public void PlayShowAnimation()
		{
			((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((UIAnimationAdapter)(((Item_SubNightBattleOptionBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_SubNightBattleOption_Show"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__15))]
		public unsafe ETTask PlayHideAnimation(ETCancellationToken cancellationToken)
		{
			<PlayHideAnimation>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cancellationToken = cancellationToken;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
