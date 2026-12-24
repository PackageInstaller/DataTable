namespace VGame.YIUI.CultivationSettlement
{
	public sealed class CultivationSettlement_AssistCardView : CultivationSettlement_AssistCardViewBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_AssistCardView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_AssistCardView cultivationSettlement_AssistCardView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 2 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0143;
							default:
								list.Add(((CultivationSettlement_AssistCardView)(cultivationSettlement_AssistCardView)).<>n__1());
								list.Add(((YIUI_CultivationSettlementComponent)(cultivationSettlement_AssistCardView.yiuiCmp)).PlayPendingCloseTween());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0143;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0143:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_0193;
								}
								break;
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0193:
							num2 = 0;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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
		private struct <OnOpen>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationSettlement_AssistCardView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_AssistCardView cultivationSettlement_AssistCardView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						default:
							((CultivationSettlement_AssistCardView)(cultivationSettlement_AssistCardView)).UpdateAssistCard();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_004d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_004d:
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
		private struct <OnOpenTween>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_AssistCardView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_AssistCardView cultivationSettlement_AssistCardView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((CultivationSettlement_AssistCardView)(cultivationSettlement_AssistCardView)).<>n__0())).GetAwaiter();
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
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30188), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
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

		private YIUI_CultivationSettlementComponent yiuiCmp;

		private const int Play_ui_system_script_common_end_card_exp = 30188;

		protected override void Initialize()
		{
			yiuiCmp = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationSettlementComponent>();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__3))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__4))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__5))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateAssistCard()
		{
			int num = 3;
			CultivationCycleSettleData cultivationCycleSettleData5 = default;
			int num2 = default;
			List<Item_AssistCardData> list = default;
			List<Item_AssistCardData> list2 = default;
			object obj4 = default;
			CultivationCycleSettleData cultivationCycleSettleData4 = default;
			CultivationCycleSettleData cultivationCycleSettleData6 = default;
			CultivationCycleSettleData cultivationCycleSettleData = default;
			object obj2 = default;
			while (true)
			{
				CultivationCycleSettleData cultivationCycleSettleData2;
				object obj3;
				object obj;
				switch (num)
				{
				case 10:
					cultivationCycleSettleData2 = cultivationCycleSettleData5;
					obj3 = null;
					goto IL_0280;
				case 12:
					((Item_Reward_AssistCard)(((CultivationSettlement_AssistCardViewBase)(this)).Item_Reward_AssistCardList[num2])).UpdateData((Item_AssistCardData)(list[num2]), (Item_AssistCardData)(list2[num2]), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((UIBase)(((CultivationSettlement_AssistCardViewBase)(this)).Item_Reward_AssistCardList[num2])).SetActive((((byte)(1))) != 0);
					goto IL_0246;
				case 11:
					num = ((num2 < ((CultivationSettlement_AssistCardViewBase)(this)).Item_Reward_AssistCardList.Count) ? 9 : 1);
					continue;
				case 5:
					list2 = (List<Item_AssistCardData>)obj4;
					if (list != null && list2 != null)
					{
						num = 13;
						continue;
					}
					return;
				case 14:
					obj = cultivationCycleSettleData4.UpgradeAssistCards;
					goto IL_02a9;
				case 8:
					num2 += 1;
					goto IL_0058;
				case 13:
					num2 = 0;
					goto IL_0058;
				case 6:
					cultivationCycleSettleData2 = cultivationCycleSettleData5;
					obj3 = cultivationCycleSettleData6.OriginAssistCards;
					goto IL_0280;
				case 4:
				{
					CultivationCycleSettleData cultivationCycleSettleData3 = cultivationCycleSettleData;
					list = (List<Item_AssistCardData>)obj2;
					if (cultivationCycleSettleData3 == null)
					{
						cultivationCycleSettleData4 = cultivationCycleSettleData3;
						num = 0;
					}
					else
					{
						cultivationCycleSettleData4 = cultivationCycleSettleData3;
						num = 14;
					}
					continue;
				}
				case 1:
					if (list.Count == (1))
					{
						num = 7;
						continue;
					}
					return;
				case 9:
					num = ((num2 < list.Count) ? 12 : 2);
					continue;
				case 2:
					((UIBase)(((CultivationSettlement_AssistCardViewBase)(this)).Item_Reward_AssistCardList[num2])).SetActive((((byte)(0))) != 0);
					goto IL_0246;
				case 7:
					((Transform)(((CultivationSettlement_AssistCardViewBase)(this)).Item_Reward_AssistCardList[0].OwnerRectTransform)).localPosition = (new Vector3(1913848805, 1913848805, 1913848805));
					return;
				case 0:
					{
						obj = null;
						goto IL_02a9;
					}
					IL_0280:
					obj2 = obj3;
					cultivationCycleSettleData = cultivationCycleSettleData2;
					num = 4;
					continue;
					IL_0246:
					num = 8;
					continue;
					IL_0058:
					num = 11;
					continue;
					IL_02a9:
					obj4 = obj;
					num = 5;
					continue;
				}
				CultivationCycleSettleData cultivationCycleSettleData7 = ((CultivationSettlementComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SettlementComp())).GetCycleData();
				if (cultivationCycleSettleData7 == null)
				{
					cultivationCycleSettleData6 = cultivationCycleSettleData7;
					cultivationCycleSettleData5 = cultivationCycleSettleData7;
					num = 10;
				}
				else
				{
					cultivationCycleSettleData6 = cultivationCycleSettleData7;
					cultivationCycleSettleData5 = cultivationCycleSettleData7;
					num = 6;
				}
			}
		}
	}
}
