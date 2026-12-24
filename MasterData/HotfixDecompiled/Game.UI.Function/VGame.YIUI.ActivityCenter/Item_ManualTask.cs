namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_ManualTask : Item_ManualTaskBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayDayRefreshAsync>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ManualTask <>4__this;

			public int delayFrame;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ManualTask item_ManualTask = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 != item_ManualTask.m_AnimVersion)
							{
								break;
							}
							num2 = 6;
							continue;
						case 0:
							if (!((GameObject)(item_ManualTask.OwnerGameObject)).activeInHierarchy)
							{
								break;
							}
							goto IL_014c;
						case 3:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Divide((delayFrame * (1000)), (0x23965891 ^ 597055631))), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0170;
						case 6:
							if (!(UnityEngine.Object)(item_ManualTask.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							break;
						default:
							<version>5__2 = (item_ManualTask.m_AnimVersion = ExprUtility.Add((item_ManualTask.m_AnimVersion), (1)));
							((Item_ManualTask)(item_ManualTask)).FreezeToFirstFrame((string)("UI_Item_ManualTask_DayRefresh"));
							if (delayFrame > 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_014c;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0170;
						case 4:
							{
								((ETTask)(((UIBase)(item_ManualTask)).PlayAnimation((string)("UI_Item_ManualTask_DayRefresh"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0, (0), (1913848805)))).Coroutine();
								break;
							}
							IL_014c:
							num2 = 4;
							continue;
							IL_0170:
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

		private const string AnimDayRefresh = "UI_Item_ManualTask_DayRefresh";

		private NewSevenGuideActivityTaskData m_Data;

		private Action<int> m_OnJump;

		private int m_AnimVersion;

		private bool IsCompleted
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (uint)m_Data.State > (uint)ExprUtility.Multiply((-1691519837), (0));
					case 2:
						return (byte)(0) != 0;
					}
					num = ((m_Data == null) ? 2 : 0);
				}
			}
		}

		protected override void Initialize()
		{
			((Btn_Common_Small)(((Item_ManualTaskBase)(this)).u_UIBtn_Common_Small)).SetBtnAction((UnityAction)(new UnityAction(OnBtnClick)));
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

		public void HoldShowPose()
		{
			int num = 2;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((UIAnimationAdapter)(uIAnimationAdapter)).SampleAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (1908845755));
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = base.uIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 0;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 1;
				}
			}
		}

		public void PlayShowStagger(int delayFrame)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((UIAnimationAdapter)(uIAnimationAdapter)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(0), (delayFrame));
					((ETTask)(((UIBase)(this)).PlayAllAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		public void PlayDayRefresh(int delayFrame)
		{
			((ETTask)(((Item_ManualTask)(this)).PlayDayRefreshAsync((delayFrame)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayDayRefreshAsync>d__14))]
		private unsafe ETTask PlayDayRefreshAsync(int delayFrame)
		{
			<PlayDayRefreshAsync>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delayFrame = delayFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void FreezeToFirstFrame(string clipName)
		{
			int num = 2;
			UnityEngine.Animation animation = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					animation = (UnityEngine.Animation)obj2;
					if (!(UnityEngine.Object)(animation) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 1:
					obj = ((GameObject)(OwnerGameObject)).GetComponent<UnityEngine.Animation>();
					goto IL_009a;
				default:
					if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					obj = null;
					goto IL_009a;
				case 3:
					if (!(UnityEngine.Object)(((UnityEngine.Animation)(animation)).GetClip((string)(clipName))) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					{
						((UnityEngine.Animation)(animation)).Stop();
						UnityEngine.AnimationState animationState = ((UnityEngine.Animation)(animation))[(string)(clipName)];
						((UnityEngine.AnimationState)(animationState)).weight = (1908845755);
						((UnityEngine.AnimationState)(animationState)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						((UnityEngine.AnimationState)(animationState)).speed = (1913848805);
						((UnityEngine.AnimationState)(animationState)).normalizedTime = (1913848805);
						((UnityEngine.Animation)(animation)).Sample();
						return;
					}
					IL_009a:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		public void SetData(NewSevenGuideActivityTaskData data, int index, Action<int> onJump)
		{
			int num = 2;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				default:
					m_Data = data;
					m_OnJump = onJump;
					if (data != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					((TMP_Text)(((Item_ManualTaskBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)($"{index + (1)}");
					textMeshProUGUI2 = ((Item_ManualTaskBase)(this)).u_ComTxt_ContentTextMeshProUGUI;
					text = data.Title;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI = textMeshProUGUI2;
						num = 0;
						break;
					}
					goto IL_00a2;
				case 0:
					textMeshProUGUI2 = textMeshProUGUI;
					text = string.Empty;
					goto IL_00a2;
				case 3:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						int num2 = Math.Max(data.Target, 1);
						int num3 = Mathf.Clamp((data.Progress), (0), (num2));
						((TMP_Text)(((Item_ManualTaskBase)(this)).u_ComTxt_ProgressTextMeshProUGUI)).text = (string)($"{num3}/{num2}");
						((Item_ManualTask)(this)).ApplyTaskState();
						return;
					}
					IL_00a2:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 3;
					break;
				}
			}
		}

		private void ApplyTaskState()
		{
			int num = 7;
			Btn_Common_Small btn_Common_Small8 = default;
			Btn_Common_Small btn_Common_Small4 = default;
			Item_ManualTask item_ManualTask2 = default;
			Item_ManualTask item_ManualTask3 = default;
			int num5 = default;
			bool flag = default;
			Btn_Common_Small btn_Common_Small2 = default;
			object obj = default;
			Btn_Common_Small btn_Common_Small = default;
			int num2 = default;
			while (true)
			{
				Btn_Common_Small btn_Common_Small6;
				string text;
				Btn_Common_Small btn_Common_Small3;
				Item_ManualTask item_ManualTask;
				int num4;
				Btn_Common_Small btn_Common_Small5;
				int num3;
				switch (num)
				{
				case 2:
					btn_Common_Small6 = btn_Common_Small8;
					text = "前往";
					goto IL_0152;
				case 0:
					btn_Common_Small6 = btn_Common_Small8;
					text = "已完成";
					goto IL_0152;
				case 8:
					btn_Common_Small3 = btn_Common_Small4;
					if (m_Data.JumpId > ExprUtility.Multiply((-1691519837), (0)))
					{
						btn_Common_Small4 = btn_Common_Small3;
						num = 1;
						break;
					}
					goto IL_017b;
				case 9:
					item_ManualTask = item_ManualTask2;
					num4 = 0;
					goto IL_012a;
				case 1:
					btn_Common_Small5 = btn_Common_Small4;
					num3 = 3;
					goto IL_0188;
				case 4:
				{
					((Item_ManualTaskBase)(item_ManualTask3)).ApplyStateComplete((Item_ManualTaskBase.EComplete)(num5));
					Btn_Common_Small btn_Common_Small7 = ((Item_ManualTaskBase)(this)).u_UIBtn_Common_Small;
					if (!flag)
					{
						btn_Common_Small8 = btn_Common_Small7;
						num = 2;
					}
					else
					{
						btn_Common_Small8 = btn_Common_Small7;
						num = 0;
					}
					break;
				}
				default:
					flag = ((Item_ManualTask)(this)).IsCompleted;
					if (!flag)
					{
						item_ManualTask2 = this;
						num = 9;
					}
					else
					{
						item_ManualTask2 = this;
						num = 10;
					}
					break;
				case 10:
					item_ManualTask = item_ManualTask2;
					num4 = 1;
					goto IL_012a;
				case 3:
					btn_Common_Small5 = btn_Common_Small4;
					num3 = 2;
					goto IL_0188;
				case 6:
					((Btn_Common_Small)(btn_Common_Small2)).SetBtnName((string)(obj));
					btn_Common_Small3 = ((Item_ManualTaskBase)(this)).u_UIBtn_Common_Small;
					if (!flag)
					{
						btn_Common_Small4 = btn_Common_Small3;
						num = 8;
						break;
					}
					goto IL_017b;
				case 5:
					{
						((Btn_Common_Small)(btn_Common_Small)).SetBtnState((Btn_Common_Small.EBtn_Cultivation_BigState)(num2));
						return;
					}
					IL_0152:
					obj = text;
					btn_Common_Small2 = btn_Common_Small6;
					num = 6;
					break;
					IL_017b:
					btn_Common_Small4 = btn_Common_Small3;
					num = 3;
					break;
					IL_0188:
					num2 = num3;
					btn_Common_Small = btn_Common_Small5;
					num = 5;
					break;
					IL_012a:
					num5 = num4;
					item_ManualTask3 = item_ManualTask;
					num = 4;
					break;
				}
			}
		}

		private void OnBtnClick()
		{
			int num = 2;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (m_Data.JumpId <= 0)
					{
						return;
					}
					num = 3;
					break;
				case 3:
				{
					Action<int> onJump = m_OnJump;
					if (onJump == null)
					{
						action = onJump;
						num = 0;
					}
					else
					{
						action = onJump;
						num = 4;
					}
					break;
				}
				case 0:
					return;
				default:
					if (!((Item_ManualTask)(this)).IsCompleted)
					{
						num = 1;
						break;
					}
					return;
				case 4:
					action(m_Data.JumpId);
					return;
				}
			}
		}
	}
}
