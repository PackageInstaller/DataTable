namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_ManualDays : Item_ManualDaysBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayOptionAsync>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ManualDays <>4__this;

			public string animEvent;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ManualDays item_ManualDays = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIBase)(item_ManualDays)).PlayByCustomAnimEvent((string)(animEvent)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0058;
						case 4:
							if ((int?)item_ManualDays.m_Selected != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 3;
								continue;
							}
							break;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (item_ManualDays.m_PlayingAnim == animEvent)
							{
								num2 = 4;
								continue;
							}
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0058;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((Item_ManualDaysBase)(item_ManualDays)).ApplyStateOption((Item_ManualDaysBase.EOption)(1));
								break;
							}
							IL_0058:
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

		private Action<int> m_TabClick;

		private int m_Day;

		private int m_UnlockDay;

		private bool m_Completed;

		private bool? m_Selected;

		private string m_PlayingAnim;

		private const string AnimSelected = "Selected";

		private const string AnimUnselected = "Unselected";

		private const string ClipSelected = "UI_Item_ManualDays_Selected";

		private const string ClipUnselected = "UI_Item_ManualDays_Unselected";

		private static readonly string[] ChineseDayNames;

		public int Day => m_Day;

		public bool IsLocked => m_Day > m_UnlockDay;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_ManualDaysBase)(this)).u_ComNodeUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnTabClick)));
			((Item_ManualDays)(this)).ApplyNewRedDot((((byte)(0))) != 0);
			((Item_ManualDays)(this)).ApplyTaskRedDot((((byte)(0))) != 0);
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

		public void SetData(int day, int unlockDay, bool selected, bool completed, bool isNew, bool canClaim, Action<int> tabClick)
		{
						goto __obf_state_1112_default;
			__obf_state_1112_default:
				if (m_Day != day)
				{
					goto __obf_state_1112_2;
				}
				goto IL_0049;
			__obf_state_1112_2:
				m_Day = day;
				m_Selected = null;
				m_PlayingAnim = null;
				goto IL_0049;
			__obf_state_1112_1:
				{
					m_UnlockDay = unlockDay;
					m_Completed = completed;
					m_TabClick = tabClick;
					((TMP_Text)(((Item_ManualDaysBase)(this)).u_ComActTextMeshProUGUI)).text = (string)(Item_ManualDays.FormatDay((day)));
					((Item_ManualDays)(this)).ApplyCompleteState();
					((Item_ManualDays)(this)).ApplySelected(((selected ? ((byte)1) : ((byte)0))) != 0);
					((Item_ManualDays)(this)).ApplyNewRedDot(((isNew ? ((byte)1) : ((byte)0))) != 0);
					((Item_ManualDays)(this)).ApplyTaskRedDot(((canClaim ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0049:
				goto __obf_state_1112_1;


		}

		private void ApplyNewRedDot(bool isNew)
		{
			int num = 1;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 2:
				{
					GameObject gameObject4 = ((UnityEngine.Component)(((Item_ManualDaysBase)(this)).u_ComDayRedDotRectTransform)).gameObject;
					if (isNew)
					{
						gameObject3 = gameObject4;
						num = 3;
					}
					else
					{
						gameObject3 = gameObject4;
						num = 4;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(((Item_ManualDaysBase)(this)).u_ComDayRedDotRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 3:
					gameObject2 = gameObject3;
					num3 = (((((Item_ManualDays)(this)).IsLocked ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00b4;
				case 4:
					gameObject2 = gameObject3;
					num3 = 0;
					goto IL_00b4;
				case 0:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_00b4:
					num2 = num3;
					gameObject = gameObject2;
					num = 0;
					break;
				}
			}
		}

		private void ApplyTaskRedDot(bool canClaim)
		{
			int num = 2;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 1:
					gameObject2 = gameObject3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b4;
				case 3:
				{
					GameObject gameObject4 = ((UnityEngine.Component)(((Item_ManualDaysBase)(this)).u_ComTaskRedDotRectTransform)).gameObject;
					if (canClaim)
					{
						gameObject3 = gameObject4;
						num = 0;
					}
					else
					{
						gameObject3 = gameObject4;
						num = 1;
					}
					break;
				}
				case 0:
					gameObject2 = gameObject3;
					num3 = (((((Item_ManualDays)(this)).IsLocked ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00b4;
				default:
					if ((UnityEngine.Object)(((Item_ManualDaysBase)(this)).u_ComTaskRedDotRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 4:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_00b4:
					num2 = num3;
					gameObject = gameObject2;
					num = 4;
					break;
				}
			}
		}

		private void ApplyCompleteState()
		{
			int num = 5;
			Item_ManualDays item_ManualDays2 = default;
			Item_ManualDays item_ManualDays = default;
			int num2 = default;
			while (true)
			{
				Item_ManualDays item_ManualDays3;
				int num3;
				switch (num)
				{
				case 1:
					item_ManualDays3 = item_ManualDays2;
					num3 = 0;
					goto IL_009d;
				case 4:
					((Item_ManualDaysBase)(this)).ApplyStateComplete((Item_ManualDaysBase.EComplete)(1));
					return;
				case 0:
					item_ManualDays3 = item_ManualDays2;
					num3 = 2;
					goto IL_009d;
				default:
					num = (((Item_ManualDays)(this)).IsLocked ? 4 : 2);
					break;
				case 2:
					if (!m_Completed)
					{
						item_ManualDays2 = this;
						num = 0;
					}
					else
					{
						item_ManualDays2 = this;
						num = 1;
					}
					break;
				case 3:
					{
						((Item_ManualDaysBase)(item_ManualDays)).ApplyStateComplete((Item_ManualDaysBase.EComplete)(num2));
						return;
					}
					IL_009d:
					num2 = num3;
					item_ManualDays = item_ManualDays3;
					num = 3;
					break;
				}
			}
		}

		private void ApplySelected(bool selected)
		{
			int num = 8;
			Item_ManualDays item_ManualDays4 = default;
			int num3 = default;
			Item_ManualDays item_ManualDays8 = default;
			Item_ManualDays item_ManualDays6 = default;
			Item_ManualDays item_ManualDays3 = default;
			Item_ManualDays item_ManualDays5 = default;
			object obj = default;
			Item_ManualDays item_ManualDays = default;
			object playingAnim = default;
			while (true)
			{
				Item_ManualDays item_ManualDays7;
				string text;
				Item_ManualDays item_ManualDays9;
				string text2;
				Item_ManualDays item_ManualDays2;
				int num2;
				switch (num)
				{
				case 11:
					((Item_ManualDays)(this)).PoseOption((string)("UI_Item_ManualDays_Selected"));
					return;
				case 4:
					((Item_ManualDaysBase)(item_ManualDays4)).ApplyStateOption((Item_ManualDaysBase.EOption)(num3));
					if (selected)
					{
						num = 11;
						break;
					}
					return;
				case 1:
					m_Selected = selected;
					((Item_ManualDaysBase)(this)).ApplyStateOption((Item_ManualDaysBase.EOption)(0));
					if (!selected)
					{
						item_ManualDays8 = this;
						num = 9;
					}
					else
					{
						item_ManualDays8 = this;
						num = 12;
					}
					break;
				case 7:
					item_ManualDays7 = item_ManualDays6;
					text = "Selected";
					goto IL_01f4;
				case 13:
					m_Selected = selected;
					if (!selected)
					{
						item_ManualDays3 = this;
						num = 10;
					}
					else
					{
						item_ManualDays3 = this;
						num = 6;
					}
					break;
				case 5:
					item_ManualDays7 = item_ManualDays6;
					text = "Unselected";
					goto IL_01f4;
				case 12:
					item_ManualDays9 = item_ManualDays8;
					text2 = "UI_Item_ManualDays_Unselected";
					goto IL_01cb;
				case 9:
					item_ManualDays9 = item_ManualDays8;
					text2 = "UI_Item_ManualDays_Selected";
					goto IL_01cb;
				case 6:
					item_ManualDays2 = item_ManualDays3;
					num2 = 0;
					goto IL_01a2;
				default:
					num = (m_Selected.HasValue ? 2 : 13);
					break;
				case 0:
					((Item_ManualDays)(item_ManualDays5)).PoseOption((string)(obj));
					if (!selected)
					{
						item_ManualDays6 = this;
						num = 5;
					}
					else
					{
						item_ManualDays6 = this;
						num = 7;
					}
					break;
				case 2:
					if (m_Selected == selected)
					{
						return;
					}
					num = 1;
					break;
				case 10:
					item_ManualDays2 = item_ManualDays3;
					num2 = 1;
					goto IL_01a2;
				case 3:
					{
						item_ManualDays.m_PlayingAnim = (string)playingAnim;
						((ETTask)(((Item_ManualDays)(this)).PlayOptionAsync((string)(m_PlayingAnim)))).Coroutine();
						return;
					}
					IL_01f4:
					playingAnim = text;
					item_ManualDays = item_ManualDays7;
					num = 3;
					break;
					IL_01a2:
					num3 = num2;
					item_ManualDays4 = item_ManualDays2;
					num = 4;
					break;
					IL_01cb:
					obj = text2;
					item_ManualDays5 = item_ManualDays9;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayOptionAsync>d__25))]
		private unsafe ETTask PlayOptionAsync(string animEvent)
		{
			<PlayOptionAsync>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.animEvent = animEvent;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PoseOption(string endClip)
		{
			int num = 5;
			object obj = default;
			UnityEngine.Animation animation = default;
			object obj3 = default;
			string text = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(((Item_ManualDaysBase)(this)).u_ComItem_ManualDaysUIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_016c;
					}
					num = 6;
					break;
				case 7:
					obj = ((endClip == "UI_Item_ManualDays_Selected") ? "UI_Item_ManualDays_Unselected" : "UI_Item_ManualDays_Selected");
					num = 4;
					break;
				case 0:
					animation = (UnityEngine.Animation)obj3;
					if ((UnityEngine.Object)(animation) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 6:
					obj2 = ((UnityEngine.Component)(((Item_ManualDaysBase)(this)).u_ComItem_ManualDaysUIAnimationAdapter)).GetComponent<UnityEngine.Animation>();
					goto IL_016c;
				case 3:
				{
					((UnityEngine.Animation)(animation)).Stop((string)(text));
					UnityEngine.AnimationState animationState2 = ((UnityEngine.Animation)(animation))[(string)(text)];
					((UnityEngine.AnimationState)(animationState2)).time = (1913848805);
					((UnityEngine.AnimationState)(animationState2)).normalizedTime = (1913848805);
					((UnityEngine.AnimationState)(animationState2)).speed = (1908845755);
					goto IL_0156;
				}
				case 1:
					if (!(UnityEngine.Object)(((UnityEngine.Animation)(animation)).GetClip((string)(endClip))) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 4:
					text = (string)obj;
					if ((UnityEngine.Object)(((UnityEngine.Animation)(animation)).GetClip((string)(text))) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0156;
				case 2:
					{
						UnityEngine.AnimationState animationState = ((UnityEngine.Animation)(animation))[(string)(endClip)];
						((UnityEngine.AnimationState)(animationState)).wrapMode = (WrapMode)(1);
						((UnityEngine.AnimationState)(animationState)).weight = (1908845755);
						((UnityEngine.AnimationState)(animationState)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						((UnityEngine.AnimationState)(animationState)).speed = (1913848805);
						((UnityEngine.AnimationState)(animationState)).normalizedTime = (1908845755);
						((UnityEngine.Animation)(animation)).Sample();
						return;
					}
					IL_0156:
					num = 1;
					break;
					IL_016c:
					obj3 = obj2;
					num = 0;
					break;
				}
			}
		}

		private static string FormatDay(int day)
		{
						goto __obf_state_1113_default;
			__obf_state_1113_2:
				if (day > ChineseDayNames.Length)
				{
					goto IL_004e;
				}
				goto __obf_state_1113_1;
			__obf_state_1113_default:
				if (day >= (1))
				{
					goto __obf_state_1113_2;
				}
				goto IL_004e;
			__obf_state_1113_1:
				{
					return "第" + ChineseDayNames[day - ExprUtility.Xor((-2097817526), (-2097817525))] + "天";
				}
			IL_004e:
				return string.Empty;


		}

		private void OnTabClick()
		{
			int num = 2;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(m_Day);
					return;
				}
				Action<int> tabClick = m_TabClick;
				if (tabClick == null)
				{
					action = tabClick;
					num = 1;
				}
				else
				{
					action = tabClick;
					num = 0;
				}
			}
		}

		static Item_ManualDays()
		{
			string[] array = new string[7];
			array[0] = "一";
			array[1] = "二";
			array[2] = "三";
			array[3] = "四";
			array[4] = "五";
			array[5] = "六";
			array[6] = "七";
			ChineseDayNames = array;
		}
	}
}
