namespace VGame.YIUI.PVPTreasureChest
{
	public sealed class RewardPopupIView : RewardPopupIViewBase, IYIUIOpen<List<BoxTierData>>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public RewardPopupIView <>4__this;

			public List<BoxTierData> tiers;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RewardPopupIView rewardPopupIView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 6 : 5);
					int num3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							if (num3 >= tiers.Count)
							{
								goto IL_0189;
							}
							num2 = 4;
							continue;
						case 1:
							num3 = 0;
							goto IL_0165;
						case 0:
							((RewardPopupIView)(rewardPopupIView)).RefreshTicketState();
							((ETTask)(((RewardPopupIView)(rewardPopupIView)).PlayListShowAfterLayout())).Coroutine();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01a1;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a1;
						case 4:
							rewardPopupIView._tiers.Add(tiers[num3]);
							num3 += 1;
							goto IL_0165;
						default:
							rewardPopupIView._tiers.Clear();
							if (tiers != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0189;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0189:
							num2 = 0;
							continue;
							IL_01a1:
							num2 = 3;
							continue;
							IL_0165:
							num2 = 7;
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
		private struct <PlayListShowAfterLayout>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RewardPopupIView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RewardPopupIView rewardPopupIView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(rewardPopupIView.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 0;
							continue;
						case 7:
							((YIUILoopScroll<BoxTierData, Item_BoxSettlement>)(rewardPopupIView._loop)).SetDataRefresh((IList<BoxTierData>)(rewardPopupIView._tiers));
							eTTask = ((ETTask)(((YIUILoopScroll<BoxTierData, Item_BoxSettlement>)(rewardPopupIView._loop)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_006f;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006f;
						case 8:
							if (rewardPopupIView._loop != null)
							{
								num2 = 7;
								continue;
							}
							break;
						case 10:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0278;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != (1)) ? 10 : 6);
							continue;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0278;
						case 0:
							if (!((GameObject)(rewardPopupIView.OwnerGameObject)).activeInHierarchy)
							{
								break;
							}
							num2 = 8;
							continue;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_006f:
							num2 = 4;
							continue;
							IL_0278:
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

		private const int SoundPopup = 30058;

		private YIUILoopScroll<BoxTierData, Item_BoxSettlement> _loop;

		private readonly List<BoxTierData> _tiers = new List<BoxTierData>();

		protected override void OnOpenTweenStart()
		{
			((BaseView)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30058), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
		}

		protected override void Initialize()
		{
			_loop = new YIUILoopScroll<BoxTierData, Item_BoxSettlement>(((RewardPopupIViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, ItemRenderer);
			((UnityEngine.Events.UnityEvent)(((Button)(((RewardPopupIViewBase)(this)).u_ComBtn_BackgroundCloseUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventBtnCloseAction)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		public unsafe ETTask<bool> OnOpen(List<BoxTierData> tiers)
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.tiers = tiers;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayListShowAfterLayout>d__6))]
		private unsafe ETTask PlayListShowAfterLayout()
		{
			<PlayListShowAfterLayout>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ItemRenderer(int index, BoxTierData data, Item_BoxSettlement item, bool select)
		{
			((Item_BoxSettlement)(item)).SetData((data.BoxLevel), (data.NeedWinCount), (IReadOnlyList<BoxRewardItem>)(data.Rewards), ((data.IsCurrent ? ((byte)1) : ((byte)0))) != 0);
		}

		private void RefreshTicketState()
		{
			int num = 5;
			Scene scene = default;
			PVPArenaComponent pVPArenaComponent = default;
			int num5 = default;
			RewardPopupIView rewardPopupIView3 = default;
			object obj2 = default;
			RewardPopupIView rewardPopupIView = default;
			int num2 = default;
			while (true)
			{
				object obj;
				int num4;
				RewardPopupIView rewardPopupIView2;
				int num3;
				switch (num)
				{
				case 7:
					obj = ((Entity)(scene)).PVPArenaComp();
					goto IL_00ec;
				case 1:
					num4 = (((PVPArenaComponent)(pVPArenaComponent)).IsNoRewardMode() ? 1 : 0);
					goto IL_00f9;
				case 6:
					if (num5 == 0)
					{
						rewardPopupIView3 = this;
						num = 8;
					}
					else
					{
						rewardPopupIView3 = this;
						num = 2;
					}
					continue;
				case 3:
					pVPArenaComponent = (PVPArenaComponent)obj2;
					num = ((pVPArenaComponent != null) ? 1 : 4);
					continue;
				case 4:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f9;
				case 9:
					obj = null;
					goto IL_00ec;
				case 8:
					rewardPopupIView2 = rewardPopupIView3;
					num3 = 0;
					goto IL_0120;
				case 2:
					rewardPopupIView2 = rewardPopupIView3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0120;
				case 0:
					{
						((RewardPopupIViewBase)(rewardPopupIView)).ApplyStateTicketState((RewardPopupIViewBase.ETicketState)(num2));
						return;
					}
					IL_0120:
					num2 = num3;
					rewardPopupIView = rewardPopupIView2;
					num = 0;
					continue;
					IL_00ec:
					obj2 = obj;
					num = 3;
					continue;
					IL_00f9:
					num5 = num4;
					num = 6;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 9;
				}
				else
				{
					scene = clientScene;
					num = 7;
				}
			}
		}

		protected override void OnEventBtnCloseAction()
		{
			int num = 0;
			YIUILoopScroll<BoxTierData, Item_BoxSettlement> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 3;
					continue;
				case 2:
					((YIUILoopScroll<BoxTierData, Item_BoxSettlement>)(yIUILoopScroll)).ClearCells();
					goto case 1;
				case 3:
					((BaseView)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				}
				YIUILoopScroll<BoxTierData, Item_BoxSettlement> loop = _loop;
				if (loop == null)
				{
					yIUILoopScroll = loop;
					num = 1;
				}
				else
				{
					yIUILoopScroll = loop;
					num = 2;
				}
			}
		}
	}
}
