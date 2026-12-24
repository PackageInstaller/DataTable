namespace VGame.YIUI.VtuberBlessMain
{
	public sealed class Item_Festival_ClickLikeBtn : Item_Festival_ClickLikeBtnBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestLikeAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Festival_ClickLikeBtn <>4__this;

			private int <comboIndex>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Festival_ClickLikeBtn item_Festival_ClickLikeBtn = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 9);
					ZoneAct3BlessLikeResp zoneAct3BlessLikeResp = default;
					Item_Festival_ClickLikeBtn item_Festival_ClickLikeBtn4 = default;
					ETTask<ZoneAct3BlessLikeResp> eTTask = default;
					float num3 = default;
					ActivityCenterComponent activityCenterComponent = default;
					Item_Festival_ClickLikeBtn item_Festival_ClickLikeBtn2 = default;
					int comboCount = default;
					while (true)
					{
						Item_Festival_ClickLikeBtn item_Festival_ClickLikeBtn3;
						int num4;
						switch (num2)
						{
						case 10:
							if (((ZoneAct3BlessLikeResp)(zoneAct3BlessLikeResp)).RetInfo == null)
							{
								break;
							}
							num2 = 5;
							continue;
						case 11:
							item_Festival_ClickLikeBtn3 = item_Festival_ClickLikeBtn4;
							num4 = item_Festival_ClickLikeBtn.comboCount + (1);
							goto IL_02ed;
						case 0:
						{
							string text = Lang.GetText((1500098), (((byte)(0))) != 0);
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((358488610));
							UIHelper.ShowTips((string)(text), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							break;
						}
						case 5:
							if (((RetInfo)(((ZoneAct3BlessLikeResp)(zoneAct3BlessLikeResp)).RetInfo)).RetCode != 0)
							{
								break;
							}
							num2 = 8;
							continue;
						case 3:
							zoneAct3BlessLikeResp = ((ETTask<ZoneAct3BlessLikeResp>)(eTTask)).GetResult();
							if (zoneAct3BlessLikeResp != null)
							{
								num2 = 10;
								continue;
							}
							break;
						case 4:
							num2 = (((Item_Festival_ClickLikeBtn)(item_Festival_ClickLikeBtn)).HasEnoughLikeItem() ? 1 : 0);
							continue;
						case 6:
							item_Festival_ClickLikeBtn3 = item_Festival_ClickLikeBtn4;
							num4 = 1;
							goto IL_02ed;
						case 9:
							eTTask = (ETTask<ZoneAct3BlessLikeResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0156;
						case 1:
							num3 = Time.unscaledTime;
							if (!(num3 - item_Festival_ClickLikeBtn.lastLikeTime <= 1671585825))
							{
								item_Festival_ClickLikeBtn4 = item_Festival_ClickLikeBtn;
								num2 = 6;
							}
							else
							{
								item_Festival_ClickLikeBtn4 = item_Festival_ClickLikeBtn;
								num2 = 11;
							}
							continue;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
							if (activityCenterComponent != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 2:
							item_Festival_ClickLikeBtn2.comboCount = comboCount;
							item_Festival_ClickLikeBtn.lastLikeTime = num3;
							<comboIndex>5__2 = item_Festival_ClickLikeBtn.comboCount;
							eTTask = ((ETTask<ZoneAct3BlessLikeResp>)(((ActivityCenterComponent)(activityCenterComponent)).RequestBlessLike((activityCenterComponent.SelectedActId), (item_Festival_ClickLikeBtn.uniqueId), (ExprUtility.Xor((-2097817526), (-2097817525)))))).GetAwaiter();
							if (!((ETTask<ZoneAct3BlessLikeResp>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0156;
						case 8:
							{
								((Item_Festival_ClickLikeBtn)(item_Festival_ClickLikeBtn)).PlayLikeFeedback((<comboIndex>5__2));
								((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((default));
								break;
							}
							IL_02ed:
							comboCount = num4;
							item_Festival_ClickLikeBtn2 = item_Festival_ClickLikeBtn3;
							num2 = 2;
							continue;
							IL_0156:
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

		private const float ComboWindow = 0.5f;

		private long uniqueId;

		private Action<int> onComboLike;

		private int comboCount;

		private float lastLikeTime;

		public void SetLikeData(long blessUniqueId, Action<int> onCombo = null)
		{
						goto __obf_state_151_default;
			__obf_state_151_2:
				comboCount = 0;
				lastLikeTime = 1913848805;
				goto IL_0053;
			__obf_state_151_default:
				if (uniqueId != blessUniqueId)
				{
					goto __obf_state_151_2;
				}
				goto IL_0053;
			__obf_state_151_1:
				{
					uniqueId = blessUniqueId;
					onComboLike = onCombo;
					return;
				}
			IL_0053:
				goto __obf_state_151_1;


		}

		protected override void OnEventClickLikeBtnAction()
		{
			((ETTask)(((Item_Festival_ClickLikeBtn)(this)).RequestLikeAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<RequestLikeAsync>d__7))]
		private unsafe ETTask RequestLikeAsync()
		{
			<RequestLikeAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayLikeFeedback(int comboIndex)
		{
			int num = 4;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 3:
				{
					((ETTask)(((UIBase)(this)).PlayAnimation((string)("UI_Item_Festival_ClickLikeBtn_Combo"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (1913848805)))).Coroutine();
					Action<int> action2 = onComboLike;
					if (action2 == null)
					{
						action = action2;
						num = 0;
					}
					else
					{
						action = action2;
						num = 1;
					}
					break;
				}
				default:
					num = ((comboIndex > (1)) ? 3 : 2);
					break;
				case 2:
					((ETTask)(((UIBase)(this)).PlayAnimation((string)("UI_Item_Festival_ClickLikeBtn_Click"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (1913848805)))).Coroutine();
					return;
				case 1:
					action(comboIndex);
					return;
				}
			}
		}

		private bool HasEnoughLikeItem()
		{
			long num2 = default;
			BackpackComponent backpackComponent = default;
			int num3 = default;
						goto __obf_state_152_default;
			__obf_state_152_2:
				num2 = ((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((FestivalBlessContentHelper.GetBlessItemId()));
				goto IL_006f;
			__obf_state_152_default:
				num3 = FestivalBlessContentHelper.GetLikeBlessCost();
				num2 = 0;
				backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
				if (backpackComponent != null)
				{
					goto __obf_state_152_2;
				}
				goto IL_006f;
			__obf_state_152_1:
				{
					return ((num2 < num3) ? 1 : 0) == 0;
				}
			IL_006f:
				goto __obf_state_152_1;


		}
	}
}
