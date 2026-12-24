namespace VGame.YIUI.CultivationSchedule
{
	public abstract class NightScheduleStrategyBase : ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UpdateSelected>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightScheduleStrategyBase <>4__this;

			public bool selected;

			private ETCancellationToken <token>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightScheduleStrategyBase nightScheduleStrategyBase = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 2);
					ETTask eTTask = default;
					ETCancellationToken eTCancellationToken = default;
					while (true)
					{
						switch (num2)
						{
						case 13:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(nightScheduleStrategyBase)).Owner)).u_ComUIAnimationAdapter_Select)).Play((string)("UI_Item_ScheduleTopOption_ImgSelect_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(nightScheduleStrategyBase._selectCancellationToken), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_01c8;
						case 11:
							<token>5__2 = (nightScheduleStrategyBase._selectCancellationToken = new ETCancellationToken());
							num2 = (selected ? 1 : 13);
							break;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03ae;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 12 : 5);
							break;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((GameObject)(((UnityEngine.Component)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(nightScheduleStrategyBase)).Owner)).u_ComImg_SelectRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							goto end_IL_0037;
						case 5:
						{
							ETCancellationToken selectCancellationToken = nightScheduleStrategyBase._selectCancellationToken;
							if (selectCancellationToken == null)
							{
								eTCancellationToken = selectCancellationToken;
								num2 = 6;
							}
							else
							{
								eTCancellationToken = selectCancellationToken;
								num2 = 4;
							}
							break;
						}
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 9:
							((ETTask)(eTTask)).GetResult();
							if (!((ETCancellationToken)(<token>5__2)).IsCancel())
							{
								num2 = 3;
								break;
							}
							goto end_IL_0037;
						case 1:
							((GameObject)(((UnityEngine.Component)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(nightScheduleStrategyBase)).Owner)).u_ComImg_SelectRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(nightScheduleStrategyBase)).Owner)).u_ComUIAnimationAdapter_Select)).Play((string)("UI_Item_ScheduleTopOption_ImgSelect_Show"), (((byte)(1))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(nightScheduleStrategyBase._selectCancellationToken), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_03ae;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((ETCancellationToken)(eTCancellationToken)).Cancel();
							goto case 6;
						case 6:
							num2 = 11;
							break;
						case 12:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01c8;
							}
							IL_01c8:
							num2 = 9;
							break;
							IL_03ae:
							num2 = 10;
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
					<>1__state = -2;
					<token>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<token>5__2 = null;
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

		protected readonly Dictionary<ENightScheduleType, int> NightStateBinderDict = new Dictionary<ENightScheduleType, int>
		{
			{
				(ENightScheduleType)(1),
				ExprUtility.Multiply((-1691519837), (0))
			},
			{
				(ENightScheduleType)2,
				1
			},
			{
				(ENightScheduleType)3,
				2
			}
		};

		protected override ENightScheduleType ScheduleType
		{
			get
			{
				int num = 1;
				INightScheduleDetailData nightScheduleDetailData = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (ENightScheduleType)ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return ((INightScheduleDetailData)(nightScheduleDetailData)).ScheduleType;
					}
					INightScheduleDetailData nightScheduleDetailData2 = ((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Data;
					if (nightScheduleDetailData2 == null)
					{
						nightScheduleDetailData = nightScheduleDetailData2;
						num = 2;
					}
					else
					{
						nightScheduleDetailData = nightScheduleDetailData2;
						num = 0;
					}
				}
			}
		}

		protected CultivationScheduleComponent ScheduleComponent => ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();

		protected NightScheduleStrategyBase(Item_NightScheduleTopOption owner, INightScheduleDetailData data, Action<INightScheduleDetailData, RectTransform> clickNightTopOptionCallback)
			: base(owner, data, clickNightTopOptionCallback)
		{
		}

		public override void Update()
		{
			((NightScheduleStrategyBase)(this)).ApplyState();
			(string, string) tuple = CultivationViewUtil.GetNightScheduleInfo((ENightScheduleType)((int)((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).ScheduleType));
			((TMP_Text)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(tuple.Item1);
			((TMP_Text)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_ComTxt_Desc)).text = (string)(tuple.Item2);
		}

		public override void UpdateEntryState()
		{
			((NightScheduleStrategyBase)(this)).UpdateDisableMask();
		}

		public virtual void ResetForReuse()
		{
			int num = 0;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 3;
					continue;
				case 2:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 1;
				case 3:
					_selectCancellationToken = null;
					((GameObject)(((UnityEngine.Component)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_ComImg_SelectRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Rebind((INightScheduleDetailData)(null), (Action<INightScheduleDetailData, RectTransform>)(null));
					return;
				}
				ETCancellationToken selectCancellationToken = _selectCancellationToken;
				if (selectCancellationToken == null)
				{
					eTCancellationToken = selectCancellationToken;
					num = 1;
				}
				else
				{
					eTCancellationToken = selectCancellationToken;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<UpdateSelected>d__9))]
		public unsafe ETTask UpdateSelected(bool selected)
		{
			<UpdateSelected>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.selected = selected;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void OnClickAction()
		{
			((NightScheduleStrategyBase)(this)).InvokeClickNightTopOption();
		}

		private void ApplyState()
		{
			((UIStateBinder)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_ComOptionStyle)).ApplyState((NightStateBinderDict[((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).ScheduleType]));
		}

		protected void InvokeClickNightTopOption()
		{
			int num = 2;
			Action<INightScheduleDetailData, RectTransform> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Data, ((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner.OwnerRectTransform);
					return;
				}
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
				{
					Key = ZString.Concat((string)("CultivationNightOptionByType"), ((int)((INightScheduleDetailData)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Data)).ScheduleType))
				}));
				Action<INightScheduleDetailData, RectTransform> clickCallback = ClickCallback;
				if (clickCallback == null)
				{
					action = clickCallback;
					num = 0;
				}
				else
				{
					action = clickCallback;
					num = 1;
				}
			}
		}

		private void UpdateDisableMask()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					bool flag = ((NightScheduleStrategyBase)(this)).ScheduleComponent.CurrentNightArrangeType == (int)((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).ScheduleType;
					((GameObject)(((UnityEngine.Component)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_ComImg_DisableMaskRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				default:
					num = ((!((CultivationScheduleComponent)(((NightScheduleStrategyBase)(this)).ScheduleComponent)).HasSelectedNightArrange()) ? 1 : 0);
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_ComImg_DisableMaskRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
			}
		}
	}
}
