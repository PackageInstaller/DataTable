namespace VGame.YIUI.Common
{
	public sealed class Item_IncreaselFraction : Item_IncreaselFractionBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAction>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_IncreaselFraction <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_IncreaselFraction item_IncreaselFraction = <>4__this;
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
							goto IL_00c6;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							string text = CultivationViewUtil.GetCharacterMedalName((cfg.Cultivation.ESpecialityType)((int)item_IncreaselFraction._type));
							string text2 = CultivationViewUtil.GetCharacterMedalDesc((cfg.Cultivation.ESpecialityType)((int)item_IncreaselFraction._type));
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_EXPTipsPanel, RectTransform, string, string>((RectTransform)(item_IncreaselFraction.OwnerRectTransform), (string)(text), (string)(text2), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c6;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c6:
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

		private cfg.Cultivation.ESpecialityType _type;

		private int _currentLevel;

		private int _requiredLevel;

		protected override void Initialize()
		{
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
		}

		[AsyncStateMachine(typeof(<OnEventClickAction>d__5))]
		protected unsafe override ETTask OnEventClickAction()
		{
			<OnEventClickAction>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Update(cfg.Cultivation.ESpecialityType type, int currentLevel, int requiredLevel, bool isActive, bool isScheduled)
		{
			int num = 2;
			UIStateBinder uIStateBinder3 = default;
			int num2 = default;
			UIStateBinder uIStateBinder = default;
			int num3 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num4;
				switch (num)
				{
				case 4:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 8:
					uIStateBinder2 = uIStateBinder3;
					num4 = 0;
					goto IL_0166;
				default:
					num = ((requiredLevel > 0) ? 6 : 4);
					break;
				case 6:
				{
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					_type = type;
					_currentLevel = currentLevel;
					_requiredLevel = requiredLevel;
					((UIStateBinder)(((Item_IncreaselFractionBase)(this)).u_ComItem_IncreaselFractionTypeState)).ApplyState(((int)type));
					UIStateBinder uIStateBinder4 = ((Item_IncreaselFractionBase)(this)).u_ComItem_IncreaselFractionActiveState;
					if (!isActive)
					{
						uIStateBinder3 = uIStateBinder4;
						num = 8;
					}
					else
					{
						uIStateBinder3 = uIStateBinder4;
						num = 1;
					}
					break;
				}
				case 3:
					if (num2 > requiredLevel)
					{
						num2 = requiredLevel;
					}
					goto IL_0032;
				case 1:
					uIStateBinder2 = uIStateBinder3;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0166;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0032;
				case 0:
					((UIStateBinder)(uIStateBinder)).ApplyState((num3));
					num2 = currentLevel;
					num = (isScheduled ? 3 : 5);
					break;
				case 7:
					{
						((TMP_Text)(((Item_IncreaselFractionBase)(this)).u_ComText_LevelTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (num2), (requiredLevel)));
						return;
					}
					IL_0166:
					num3 = num4;
					uIStateBinder = uIStateBinder2;
					num = 0;
					break;
					IL_0032:
					num = 7;
					break;
				}
			}
		}
	}
}
