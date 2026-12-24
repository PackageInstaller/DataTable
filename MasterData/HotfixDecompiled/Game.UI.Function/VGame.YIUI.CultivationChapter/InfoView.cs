namespace VGame.YIUI.CultivationChapter
{
	public sealed class InfoView : InfoViewBase, IYIUIOpen<int>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public InfoView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				InfoView infoView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0065;
						default:
							eTTask = ((ETTask)(((InfoView)(infoView)).PlayAni((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0065;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0065:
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
		private struct <OnOpen>d__5 : IAsyncStateMachine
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
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a1;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a1;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a1:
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
		private struct <OnOpen>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public InfoView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				InfoView infoView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 7);
					List<CultivationMatchConditionData> list2 = default;
					int item2 = default;
					TextMeshProUGUI textMeshProUGUI3 = default;
					ETTask eTTask = default;
					TextMeshProUGUI textMeshProUGUI = default;
					object obj = default;
					while (true)
					{
						List<CultivationMatchConditionData> list;
						TextMeshProUGUI textMeshProUGUI2;
						string text;
						switch (num2)
						{
						case 0:
						{
							List<CultivationMatchConditionData> list3 = list2;
							((InfoView)(infoView)).ShowConditions((List<CultivationMatchConditionData>)(list3));
							TextMeshProUGUI textMeshProUGUI4 = ((InfoViewBase)(infoView)).u_ComText_DayPrevTextMeshProUGUI;
							if (item2 < 0)
							{
								textMeshProUGUI3 = textMeshProUGUI4;
								num2 = 8;
							}
							else
							{
								textMeshProUGUI3 = textMeshProUGUI4;
								num2 = 1;
							}
							continue;
						}
						case 5:
							list = new List<CultivationMatchConditionData>();
							goto IL_01e8;
						case 1:
							textMeshProUGUI2 = textMeshProUGUI3;
							text = ZString.Format((string)("{0}"), (item2));
							goto IL_0212;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ce;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01ce;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							textMeshProUGUI2 = textMeshProUGUI3;
							text = string.Empty;
							goto IL_0212;
						case 6:
						{
							((ETTask)(eTTask)).GetResult();
							CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							CultivationArchiveComponent cultivationArchiveComponent = ((CultivationComponent)(cultivationComponent)).ArchiveComp();
							((CultivationComponent)(cultivationComponent)).ScriptComp();
							(CultivationCalendarDateData, int) tuple = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetNextMatchCalendarDate();
							CultivationCalendarDateData item = tuple.Item1;
							item2 = tuple.Item2;
							list = item.MatchConditions;
							if (list == null)
							{
								list2 = list;
								num2 = 5;
								continue;
							}
							goto IL_01e8;
						}
						case 3:
							{
								((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
								flag = (byte)(1) != 0;
								break;
							}
							IL_01e8:
							list2 = list;
							num2 = 0;
							continue;
							IL_01ce:
							num2 = 6;
							continue;
							IL_0212:
							obj = text;
							textMeshProUGUI = textMeshProUGUI2;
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
		private struct <OnOpenTween>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public InfoView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				InfoView infoView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((YIUIEventInterface)(YIUIEventInterface.Instance)).PlaySound((30038));
							eTTask = ((ETTask)(((InfoView)(infoView)).PlayAni((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0050;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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
		private struct <PlayAni>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool isShow;

			public InfoView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				InfoView infoView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 9);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = ((ETTask)(((Animator)(((InfoViewBase)(infoView)).u_ComContainer_InfoTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0265;
						case 4:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							num2 = ((num != (1)) ? 5 : 2);
							continue;
						case 5:
							num2 = ((!isShow) ? 6 : 8);
							continue;
						case 8:
							eTTask = ((ETTask)(((Animator)(((InfoViewBase)(infoView)).u_ComContainer_InfoTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0279;
						case 3:
							((ETTask)(eTTask)).GetResult();
							break;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0279;
						case 2:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0265;
							}
							IL_0279:
							num2 = 3;
							continue;
							IL_0265:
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

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__6))]
		public unsafe ETTask<bool> OnOpen(int noteID)
		{
			<OnOpen>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__7))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__8))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void ShowConditions(List<CultivationMatchConditionData> conditions)
		{
			int num = 3;
			UIStateBinder uIStateBinder10 = default;
			UIStateBinder uIStateBinder2 = default;
			UIStateBinder uIStateBinder7 = default;
			UIStateBinder uIStateBinder12 = default;
			int num7 = default;
			UIStateBinder uIStateBinder3 = default;
			int num3 = default;
			UIStateBinder uIStateBinder5 = default;
			int num5 = default;
			while (true)
			{
				UIStateBinder uIStateBinder;
				int num2;
				UIStateBinder uIStateBinder4;
				int num4;
				UIStateBinder uIStateBinder11;
				int num6;
				switch (num)
				{
				case 0:
				{
					((GameObject)(((UnityEngine.Component)(((InfoViewBase)(this)).u_ComConditionItem2UIStateBinder)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((InfoViewBase)(this)).u_ComText_Condition2TextMeshProUGUI)).text = (string)(conditions[2].Detail);
					UIStateBinder uIStateBinder9 = ((InfoViewBase)(this)).u_ComConditionItem2UIStateBinder;
					if (!conditions[2].IsAchieved)
					{
						uIStateBinder10 = uIStateBinder9;
						num = 8;
					}
					else
					{
						uIStateBinder10 = uIStateBinder9;
						num = 12;
					}
					break;
				}
				case 10:
					uIStateBinder = uIStateBinder2;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03a0;
				case 1:
				{
					((GameObject)(((UnityEngine.Component)(((InfoViewBase)(this)).u_ComConditionItem0UIStateBinder)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((InfoViewBase)(this)).u_ComText_Condition0TextMeshProUGUI)).text = (string)(conditions[0].Detail);
					UIStateBinder uIStateBinder8 = ((InfoViewBase)(this)).u_ComConditionItem0UIStateBinder;
					if (!conditions[0].IsAchieved)
					{
						uIStateBinder2 = uIStateBinder8;
						num = 11;
					}
					else
					{
						uIStateBinder2 = uIStateBinder8;
						num = 10;
					}
					break;
				}
				case 9:
					uIStateBinder4 = uIStateBinder7;
					num4 = 1;
					goto IL_03c7;
				default:
					((GameObject)(((UnityEngine.Component)(((InfoViewBase)(this)).u_ComConditionItem0UIStateBinder)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((InfoViewBase)(this)).u_ComConditionItem1UIStateBinder)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((InfoViewBase)(this)).u_ComConditionItem2UIStateBinder)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (conditions.Count > 0)
					{
						num = 1;
						break;
					}
					goto IL_026d;
				case 5:
					((UIStateBinder)(uIStateBinder12)).ApplyState((num7));
					return;
				case 13:
					uIStateBinder4 = uIStateBinder7;
					num4 = 0;
					goto IL_03c7;
				case 8:
					uIStateBinder11 = uIStateBinder10;
					num6 = 0;
					goto IL_03f0;
				case 12:
					uIStateBinder11 = uIStateBinder10;
					num6 = 1;
					goto IL_03f0;
				case 7:
					if (conditions.Count > 2)
					{
						num = 0;
						break;
					}
					return;
				case 4:
				{
					((GameObject)(((UnityEngine.Component)(((InfoViewBase)(this)).u_ComConditionItem1UIStateBinder)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((InfoViewBase)(this)).u_ComText_Condition1TextMeshProUGUI)).text = (string)(conditions[ExprUtility.Xor((-2097817526), (-2097817525))].Detail);
					UIStateBinder uIStateBinder6 = ((InfoViewBase)(this)).u_ComConditionItem1UIStateBinder;
					if (!conditions[1].IsAchieved)
					{
						uIStateBinder7 = uIStateBinder6;
						num = 13;
					}
					else
					{
						uIStateBinder7 = uIStateBinder6;
						num = 9;
					}
					break;
				}
				case 14:
					((UIStateBinder)(uIStateBinder3)).ApplyState((num3));
					goto IL_0245;
				case 6:
					((UIStateBinder)(uIStateBinder5)).ApplyState((num5));
					goto IL_026d;
				case 2:
					if (conditions.Count > (1))
					{
						num = 4;
						break;
					}
					goto IL_0245;
				case 11:
					{
						uIStateBinder = uIStateBinder2;
						num2 = 0;
						goto IL_03a0;
					}
					IL_03c7:
					num3 = num4;
					uIStateBinder3 = uIStateBinder4;
					num = 14;
					break;
					IL_0245:
					num = 7;
					break;
					IL_03a0:
					num5 = num2;
					uIStateBinder5 = uIStateBinder;
					num = 6;
					break;
					IL_03f0:
					num7 = num6;
					uIStateBinder12 = uIStateBinder11;
					num = 5;
					break;
					IL_026d:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayAni>d__10))]
		public unsafe ETTask PlayAni(bool isShow)
		{
			<PlayAni>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.isShow = isShow;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
