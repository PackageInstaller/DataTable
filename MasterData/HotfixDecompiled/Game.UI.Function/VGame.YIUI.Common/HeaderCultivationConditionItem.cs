namespace VGame.YIUI.Common
{
	public sealed class HeaderCultivationConditionItem : HeaderCultivationConditionItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnimation>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public HeaderCultivationConditionItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				HeaderCultivationConditionItem headerCultivationConditionItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007d;
						default:
							eTTask = ((ETTask)(((Animator)(((HeaderCultivationConditionItemBase)(headerCultivationConditionItem)).u_ComHeaderCultivationConditionItemAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_007d;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_007d:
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

		public void Update(string detail, bool isAchieved)
		{
			((HeaderCultivationConditionItem)(this)).UpdateDetail((string)(detail));
			((HeaderCultivationConditionItem)(this)).UpdateAchieveState(((isAchieved ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateDetail(string detail)
		{
			((TMP_Text)(((HeaderCultivationConditionItemBase)(this)).u_ComText_ConditionTextMeshProUGUI)).text = (string)(detail);
		}

		public void UpdateAchieveState(bool isAchieved)
		{
			int num = 2;
			HeaderCultivationConditionItem headerCultivationConditionItem3 = default;
			HeaderCultivationConditionItem headerCultivationConditionItem = default;
			int num2 = default;
			while (true)
			{
				HeaderCultivationConditionItem headerCultivationConditionItem2;
				int num3;
				switch (num)
				{
				case 0:
					headerCultivationConditionItem2 = headerCultivationConditionItem3;
					num3 = 1;
					goto IL_00d3;
				default:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					bool flag = CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleType()));
					bool flag2 = ((CultivationArchiveComponent)(((CultivationComponent)(cultivationComponent)).ArchiveComp())).IsAnyMatchConditionAchieved();
					num = ((!flag || flag2) ? 3 : 4);
					break;
				}
				case 3:
					if (!isAchieved)
					{
						headerCultivationConditionItem3 = this;
						num = 1;
					}
					else
					{
						headerCultivationConditionItem3 = this;
						num = 0;
					}
					break;
				case 1:
					headerCultivationConditionItem2 = headerCultivationConditionItem3;
					num3 = 0;
					goto IL_00d3;
				case 4:
					((HeaderCultivationConditionItemBase)(this)).ApplyStateConditionStates((HeaderCultivationConditionItemBase.EConditionStates)(2));
					return;
				case 5:
					{
						((HeaderCultivationConditionItemBase)(headerCultivationConditionItem)).ApplyStateConditionStates((HeaderCultivationConditionItemBase.EConditionStates)(num2));
						return;
					}
					IL_00d3:
					num2 = num3;
					headerCultivationConditionItem = headerCultivationConditionItem2;
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__3))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
