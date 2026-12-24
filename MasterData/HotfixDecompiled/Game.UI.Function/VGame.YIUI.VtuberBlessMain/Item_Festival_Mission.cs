namespace VGame.YIUI.VtuberBlessMain
{
	public sealed class Item_Festival_Mission : Item_Festival_MissionBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <JumpToTask>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Festival_Mission <>4__this;

			private int <jumpId>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Festival_Mission item_Festival_Mission = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (item_Festival_Mission.taskData != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 0:
							if (int.TryParse(((CActTaskConfig)(((ZoneActTaskDataItemMsg)(item_Festival_Mission.taskData)).TaskCfg)).ClientJump, out <jumpId>5__2))
							{
								num2 = 2;
								continue;
							}
							break;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006f;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							if (<jumpId>5__2 > 0)
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							if (((ZoneActTaskDataItemMsg)(item_Festival_Mission.taskData)).TaskCfg != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 3:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<VtuberBlessMissionPanel>((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_006f;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								PanelOpenHelper.OpenPanel((<jumpId>5__2));
								break;
							}
							IL_006f:
							num2 = 6;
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
		private struct <RequestClaimAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Festival_Mission <>4__this;

			private int <actId>5__2;

			private ActivityCenterComponent <center>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Festival_Mission item_Festival_Mission = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0122;
					}
					int num2 = 0;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							<center>5__3 = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
							if (<center>5__3 == null)
							{
								goto end_IL_0037;
							}
							num2 = 2;
							continue;
						case 1:
							if (<actId>5__2 <= 0)
							{
								goto end_IL_0037;
							}
							num2 = 4;
							continue;
						default:
							<actId>5__2 = FestivalBlessContentHelper.GetBlessActId();
							if (item_Festival_Mission.claiming)
							{
								goto end_IL_0037;
							}
							num2 = 1;
							continue;
						case 2:
							num3 = ((ZoneActTaskDataItemMsg)(item_Festival_Mission.taskData)).TaskId;
							item_Festival_Mission.claiming = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 4:
							if (item_Festival_Mission.taskData != null)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0037;
						}
						goto IL_0122;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0122:
					try
					{
						num2 = ((num == 0) ? 0 : 4);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								if (((ETTask<bool>)(eTTask)).GetResult())
								{
									num2 = 2;
									continue;
								}
								break;
							default:
								eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(<center>5__3)).ClaimActTaskReward((<actId>5__2), (num3)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_01e8;
							case 2:
								((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((default));
								((Item_Festival_Mission)(item_Festival_Mission)).TryCloseActRedDot((ActivityCenterComponent)(<center>5__3), (<actId>5__2));
								break;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								{
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_01e8;
								}
								IL_01e8:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								item_Festival_Mission.claiming = (byte)(0) != 0;
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<center>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<center>5__3 = null;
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

		private PooledUIElementCollection<Item_CommonItem_1> rewardItems;

		private readonly List<Cfg.Act.Reward> rewardShowList = new List<Cfg.Act.Reward>();

		private ZoneActTaskDataItemMsg taskData;

		private bool claiming;

		protected override void Initialize()
		{
			rewardItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_CommonItem_1>((UIBase)(this));
			((Btn_Common_Small)(((Item_Festival_MissionBase)(this)).u_UIBtn_Common_Small)).SetBtnAction((UnityAction)(new UnityAction(OnClickTaskBtn)));
		}

		public void SetData(ZoneActTaskDataItemMsg data, int index)
		{
			if (data != null)
			{
				switch (0)
				{
				}
				taskData = data;
				((TMP_Text)(((Item_Festival_MissionBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(((CActTaskConfig)(((ZoneActTaskDataItemMsg)(data)).TaskCfg)).Title);
				int num = ((Item_Festival_Mission)(this)).GetTargetCnt((ZoneActTaskDataItemMsg)(data));
				((TMP_Text)(((Item_Festival_MissionBase)(this)).u_ComTxt_PrgTextMeshProUGUI)).text = (string)(((ZoneActTaskDataItemMsg)(data)).Progress + "/" + num);
				((Item_Festival_Mission)(this)).ApplyProgress((((ZoneActTaskDataItemMsg)(data)).Progress), (num));
				((Item_Festival_Mission)(this)).RefreshRewards((CActTaskConfig)(((ZoneActTaskDataItemMsg)(data)).TaskCfg));
				((Item_Festival_Mission)(this)).ApplyTaskButton((ZoneActTaskDataItemMsg)(data));
			}
		}

		private void ApplyTaskButton(ZoneActTaskDataItemMsg data)
		{
			int num = 0;
			EnumComRewardStatus enumComRewardStatus = default;
			string text = default;
			Btn_Common_Small.EBtn_Cultivation_BigState eBtn_Cultivation_BigState = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((enumComRewardStatus == (EnumComRewardStatus)3) ? 1 : 2);
					break;
				case 2:
					text = Lang.GetText((1500105), (((byte)(0))) != 0);
					eBtn_Cultivation_BigState = (Btn_Common_Small.EBtn_Cultivation_BigState)3;
					goto IL_0047;
				default:
					enumComRewardStatus = (EnumComRewardStatus)((ZoneActTaskDataItemMsg)(data)).Status;
					num = ((enumComRewardStatus != (EnumComRewardStatus)(1)) ? 3 : 5);
					break;
				case 1:
					text = Lang.GetText((1500104), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					eBtn_Cultivation_BigState = (Btn_Common_Small.EBtn_Cultivation_BigState)3;
					goto IL_0047;
				case 5:
					text = Lang.GetText((1500103), (((byte)(0))) != 0);
					eBtn_Cultivation_BigState = (Btn_Common_Small.EBtn_Cultivation_BigState)(0);
					goto IL_0047;
				case 4:
					{
						bool flag = ((ZoneActTaskDataItemMsg)(data)).Status == 2;
						((GameObject)(((UnityEngine.Component)(((Item_Festival_MissionBase)(this)).u_ComCompletedRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((Item_Festival_MissionBase)(this)).u_UIBtn_Common_Small.OwnerGameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						((Btn_Common_Small)(((Item_Festival_MissionBase)(this)).u_UIBtn_Common_Small)).SetBtnName((string)(text));
						((Btn_Common_Small)(((Item_Festival_MissionBase)(this)).u_UIBtn_Common_Small)).SetBtnState((Btn_Common_Small.EBtn_Cultivation_BigState)((int)eBtn_Cultivation_BigState));
						return;
					}
					IL_0047:
					num = 4;
					break;
				}
			}
		}

		private void OnClickTaskBtn()
		{
			int num = 1;
			EnumComRewardStatus enumComRewardStatus = default;
			while (true)
			{
				switch (num)
				{
				default:
					enumComRewardStatus = (EnumComRewardStatus)((ZoneActTaskDataItemMsg)(taskData)).Status;
					num = ((enumComRewardStatus == (EnumComRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 0);
					break;
				case 2:
				{
					string text = Lang.GetText((1500102), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((463305755));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					num = ((enumComRewardStatus == (EnumComRewardStatus)3) ? 2 : 4);
					break;
				case 3:
					((ETTask)(((Item_Festival_Mission)(this)).RequestClaimAsync())).Coroutine();
					return;
				case 4:
					((ETTask)(((Item_Festival_Mission)(this)).JumpToTask())).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<JumpToTask>d__8))]
		private unsafe ETTask JumpToTask()
		{
			<JumpToTask>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestClaimAsync>d__9))]
		private unsafe ETTask RequestClaimAsync()
		{
			<RequestClaimAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void TryCloseActRedDot(ActivityCenterComponent center, int actId)
		{
			int num = 0;
			ActivityData activityData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((ActivityCenterComponent)(center)).HasClaimableTask((ActivityData)(activityData)))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((ActivityCenterComponent)(center)).CloseActRedDot((actId));
					return;
				}
				activityData = ((ActivityCenterComponent)(center)).GetActivity((actId));
				if (activityData != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void RefreshRewards(CActTaskConfig cfg)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					rewardShowList.Add(((RepeatedField<Cfg.Act.Reward>)(((CActTaskConfig)(cfg)).RewardList))[(num2)]);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_008e;
				case 0:
					num = ((num2 >= ((RepeatedField<Cfg.Act.Reward>)(((CActTaskConfig)(cfg)).RewardList)).Count) ? 3 : 2);
					break;
				default:
					rewardShowList.Clear();
					num2 = 0;
					goto IL_008e;
				case 3:
					{
						((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Cfg.Act.Reward>)(rewardShowList), (PooledUIElementCollection<Item_CommonItem_1>)(rewardItems), (Action<Cfg.Act.Reward, Item_CommonItem_1, int>)(new Action<Cfg.Act.Reward, Item_CommonItem_1, int>(SetRewardItem)), (RectTransform)(((Item_Festival_MissionBase)(this)).u_ComRewardListYIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
						return;
					}
					IL_008e:
					num = 0;
					break;
				}
			}
		}

		private void SetRewardItem(Cfg.Act.Reward reward, Item_CommonItem_1 item, int index)
		{
			((Item_CommonItem_1)(item)).UpdateDormFavorData((((Cfg.Act.Reward)(reward)).ItemId), (((Cfg.Act.Reward)(reward)).Count), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
			((Item_CommonItem_1)(item)).HideRedPoint();
		}

		private unsafe void ApplyProgress(int progress, int target)
		{
			float num3 = default;
						goto __obf_state_153_default;
			__obf_state_153_1:
				num3 = Mathf.Clamp01(((float)progress / (float)target));
				goto IL_001c;
			__obf_state_153_default:
				num3 = 1913848805;
				if (target > 0)
				{
					goto __obf_state_153_1;
				}
				goto IL_001c;
			__obf_state_153_0:
				{
					Rect rect = ((RectTransform)(((Item_Festival_MissionBase)(this)).u_ComMaskRectTransform)).rect;
					float num2 = ((Rect*)((nint)(&rect)))->width;
					Vector2 vector = ((RectTransform)(((Item_Festival_MissionBase)(this)).u_ComImg_PrgRectTransform)).sizeDelta;
					vector.x = num2 * num3;
					((RectTransform)(((Item_Festival_MissionBase)(this)).u_ComImg_PrgRectTransform)).sizeDelta = (vector);
					return;
				}
			IL_001c:
				goto __obf_state_153_0;


		}

		private int GetTargetCnt(ZoneActTaskDataItemMsg data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ZoneActTaskDataItemMsg)(data)).Progress;
				case 1:
					return ((ZoneActTaskDataItemMsg)(data)).MaxProgress;
				case 3:
					num = ((((ZoneActTaskDataItemMsg)(data)).Progress > ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 4);
					break;
				default:
					num = ((((ZoneActTaskDataItemMsg)(data)).MaxProgress <= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 1);
					break;
				case 4:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				}
			}
		}
	}
}
