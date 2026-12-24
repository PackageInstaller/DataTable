namespace VGame.YIUI.CultivationSettlement
{
	public sealed class CultivationSettlement_FinalSettlementItem : CultivationSettlement_FinalSettlementItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AwaitRefresh>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_FinalSettlementItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_FinalSettlementItem cultivationSettlement_FinalSettlementItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 0);
					FinalSettlementItemData_ComplexCoreBox finalSettlementItemData_ComplexCoreBox = default;
					ETTask eTTask = default;
					FinalSettlementItemData_ComplexCards finalSettlementItemData_ComplexCards = default;
					FinalSettlementItemData_ComplexGoods finalSettlementItemData_ComplexGoods = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((YIUILoopScroll<int, Item_SettlementCoreBox>)(cultivationSettlement_FinalSettlementItem.coreBoxsLoop)).SetDataRefresh((IList<int>)(finalSettlementItemData_ComplexCoreBox.CoreBoxIDs));
							break;
						case 3:
							((ETTask)(eTTask)).GetResult();
							finalSettlementItemData_ComplexCards = cultivationSettlement_FinalSettlementItem.curdata as FinalSettlementItemData_ComplexCards;
							num2 = ((finalSettlementItemData_ComplexCards != null) ? 5 : 6);
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f1;
						case 5:
							((YIUILoopScroll<ReflectionBriefCardData, Item_SettlementExpCard>)(cultivationSettlement_FinalSettlementItem.cardsLoop)).SetDataRefresh((IList<ReflectionBriefCardData>)(finalSettlementItemData_ComplexCards.Cards));
							break;
						case 7:
							((YIUILoopScroll<ItemData, Item_SettlementDrop>)(cultivationSettlement_FinalSettlementItem.goodsLoop)).SetDataRefresh((IList<ItemData>)(finalSettlementItemData_ComplexGoods.Goods));
							break;
						case 6:
							finalSettlementItemData_ComplexGoods = cultivationSettlement_FinalSettlementItem.curdata as FinalSettlementItemData_ComplexGoods;
							num2 = ((finalSettlementItemData_ComplexGoods != null) ? 7 : 1);
							continue;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00f1;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								finalSettlementItemData_ComplexCoreBox = cultivationSettlement_FinalSettlementItem.curdata as FinalSettlementItemData_ComplexCoreBox;
								if (finalSettlementItemData_ComplexCoreBox != null)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							IL_00f1:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnim>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_FinalSettlementItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_FinalSettlementItem cultivationSettlement_FinalSettlementItem = <>4__this;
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
							goto IL_0109;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CultivationSettlement_FinalSettlementItemBase)(cultivationSettlement_FinalSettlementItem)).u_ComCultivationSettlement_FinalSettlementItemUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0109;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0109:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnim>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_FinalSettlementItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_FinalSettlementItem cultivationSettlement_FinalSettlementItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006f;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CultivationSettlement_FinalSettlementItemBase)(cultivationSettlement_FinalSettlementItem)).u_ComCultivationSettlement_FinalSettlementItemUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006f;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_006f:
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

		private FinalSettlementItemData curdata;

		private CanvasGroup canvasGroup;

		private YIUILoopScroll<ReflectionBriefCardData, Item_SettlementExpCard> cardsLoop;

		private YIUILoopScroll<ItemData, Item_SettlementDrop> goodsLoop;

		private YIUILoopScroll<int, Item_SettlementCoreBox> coreBoxsLoop;

		public bool isInit;

		protected override void Initialize()
		{
			cardsLoop = new YIUILoopScroll<ReflectionBriefCardData, Item_SettlementExpCard>(((CultivationSettlement_FinalSettlementItemBase)(this)).u_ComCardLoopScrollHorizontalLoopHorizontalScrollRect, ReflectionCardItemRender);
			goodsLoop = new YIUILoopScroll<ItemData, Item_SettlementDrop>(((CultivationSettlement_FinalSettlementItemBase)(this)).u_ComGoodsLoopScrollHorizontalLoopHorizontalScrollRect, GoodsItemRender);
			coreBoxsLoop = new YIUILoopScroll<int, Item_SettlementCoreBox>(((CultivationSettlement_FinalSettlementItemBase)(this)).u_ComCoreBoxLoopScrollHorizontalLoopHorizontalScrollRect, CoreBoxItemRender);
		}

		public void SetData(FinalSettlementItemData data)
		{
			switch ((data != null) ? 1 : 0)
			{
			default:
				((UIBase)(this)).SetActive((((byte)(0))) != 0);
				break;
			case 1:
				curdata = data;
				((UIDataValueBase<int>)(((CultivationSettlement_FinalSettlementItemBase)(this)).u_DataItemType)).SetValue((((FinalSettlementItemData)(data)).TypeInt), (((byte)(0))) != 0, (((byte)(1))) != 0);
				((UIDataValueBase<string>)(((CultivationSettlement_FinalSettlementItemBase)(this)).u_DataNormalname)).SetValue((string)(data.Title), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((CultivationSettlement_FinalSettlementItem)(this)).AwaitRefresh();
				break;
			}
		}

		[AsyncStateMachine(typeof(<AwaitRefresh>d__8))]
		private unsafe ETTask AwaitRefresh()
		{
			<AwaitRefresh>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ReflectionCardItemRender(int index, ReflectionBriefCardData data, Item_SettlementExpCard item, bool select)
		{
			((Item_SettlementExpCard)(item)).SetData((ReflectionBriefCardData)(data));
		}

		private void GoodsItemRender(int index, ItemData data, Item_SettlementDrop item, bool select)
		{
			((Item_SettlementDrop)(item)).SetData((ItemData)(data));
		}

		private void CoreBoxItemRender(int index, int data, Item_SettlementCoreBox item, bool select)
		{
			((Item_SettlementCoreBox)(item)).SetData((data));
		}

		[AsyncStateMachine(typeof(<PlayShowAnim>d__12))]
		public unsafe ETTask PlayShowAnim()
		{
			<PlayShowAnim>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnim>d__13))]
		public unsafe ETTask PlayHideAnim()
		{
			<PlayHideAnim>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
