namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_ScheduleSubLiveOption : Item_ScheduleSubLiveOptionBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchAvatarsAsync>d__90 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ScheduleSubLiveOption <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleSubLiveOption item_ScheduleSubLiveOption = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<version>5__2 = (item_ScheduleSubLiveOption._avatarMatchVersion = ExprUtility.Add((item_ScheduleSubLiveOption._avatarMatchVersion), (1)));
						item_ScheduleSubLiveOption._avatarsMatching = (byte)(1) != 0;
						item_ScheduleSubLiveOption._avatarsReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					try
					{
						int num2 = ((num == 0) ? 1 : 4);
						YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
						ETTask<YIUIAsyncMatchResult> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								item_ScheduleSubLiveOption._avatarsReady = yIUIAsyncMatchResult == (YIUIAsyncMatchResult)(0);
								break;
							default:
								eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<(cfg.ip_character.IPCharacterEnum, bool, bool)>)(item_ScheduleSubLiveOption._characterIPs), (PooledUIElementCollection<Item_ScheduleList_Head_Small>)(item_ScheduleSubLiveOption._heads), (Action<(cfg.ip_character.IPCharacterEnum, bool, bool), Item_ScheduleList_Head_Small, int>)(new Action<(cfg.ip_character.IPCharacterEnum, bool, bool), Item_ScheduleList_Head_Small, int>(item_ScheduleSubLiveOption.SetAvatarInfo)), (RectTransform)(((Item_ScheduleSubLiveOptionBase)(item_ScheduleSubLiveOption)).u_ComSlot_Head_SmallYIUIMatchUIElementSlot.rectTransform), (item_ScheduleSubLiveOption._contentCancellation)))).GetAwaiter();
								if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0180;
							case 1:
								eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0180;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								{
									yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
									if (<version>5__2 == item_ScheduleSubLiveOption._avatarMatchVersion)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								IL_0180:
								num2 = 2;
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
							case 2:
								if (<version>5__2 == item_ScheduleSubLiveOption._avatarMatchVersion)
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								item_ScheduleSubLiveOption._avatarsMatching = (byte)(0) != 0;
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 2;
									continue;
								}
								break;
							}
							break;
						}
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
		private struct <MatchRewardsAsync>d__80 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ScheduleSubLiveOption <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleSubLiveOption item_ScheduleSubLiveOption = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<version>5__2 = (item_ScheduleSubLiveOption._rewardMatchVersion += 1);
						item_ScheduleSubLiveOption._rewardsMatching = (byte)(1) != 0;
						item_ScheduleSubLiveOption._rewardsReady = (byte)(0) != 0;
					}
					try
					{
						int num2 = ((num == 0) ? 2 : 3);
						YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
						ETTask<YIUIAsyncMatchResult> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								if (<version>5__2 == item_ScheduleSubLiveOption._rewardMatchVersion)
								{
									num2 = 1;
									break;
								}
								goto end_IL_00a1;
							case 2:
								eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00ca;
							case 1:
								item_ScheduleSubLiveOption._rewardsReady = yIUIAsyncMatchResult == (YIUIAsyncMatchResult)(0);
								goto end_IL_00a1;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								{
									eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Item_SubLiveOptionRewardData>)(item_ScheduleSubLiveOption._rewards), (PooledUIElementCollection<Item_SubLiveOptionReward>)(item_ScheduleSubLiveOption._rewardsComps), (Action<Item_SubLiveOptionRewardData, Item_SubLiveOptionReward, int>)(new Action<Item_SubLiveOptionRewardData, Item_SubLiveOptionReward, int>(item_ScheduleSubLiveOption.SetLiveRewardDataAction)), (RectTransform)(((Item_ScheduleSubLiveOptionBase)(item_ScheduleSubLiveOption)).u_ComSlot_List2_Content_2YIUIMatchUIElementSlot.rectTransform), (item_ScheduleSubLiveOption._contentCancellation)))).GetAwaiter();
									if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
									{
										num2 = 0;
										break;
									}
									goto IL_00ca;
								}
								IL_00ca:
								num2 = 4;
								break;
							}
							continue;
							end_IL_00a1:
							break;
						}
					}
					finally
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								if (<version>5__2 == item_ScheduleSubLiveOption._rewardMatchVersion)
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								item_ScheduleSubLiveOption._rewardsMatching = (byte)(0) != 0;
								break;
							}
							break;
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
		private struct <MatchSpecialitiesAsync>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ScheduleSubLiveOption <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleSubLiveOption item_ScheduleSubLiveOption = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<version>5__2 = (item_ScheduleSubLiveOption._specialityMatchVersion += ExprUtility.Xor((-2097817526), (-2097817525)));
						item_ScheduleSubLiveOption._specialitiesMatching = (byte)(1) != 0;
						item_ScheduleSubLiveOption._specialitiesReady = (byte)(0) != 0;
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 3);
						ETTask<YIUIAsyncMatchResult> eTTask = default;
						YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Item_SpecialityValue_2Data>)(item_ScheduleSubLiveOption._displaySpecialityValues), (PooledUIElementCollection<Item_SpecialityValue_2>)(item_ScheduleSubLiveOption._specialityValues_2), (Action<Item_SpecialityValue_2Data, Item_SpecialityValue_2, int>)(new Action<Item_SpecialityValue_2Data, Item_SpecialityValue_2, int>(item_ScheduleSubLiveOption.SetSpecialitiesDataAction)), (RectTransform)(((Item_ScheduleSubLiveOptionBase)(item_ScheduleSubLiveOption)).u_ComSlot_SpecialityGroupYIUIMatchUIElementSlot.rectTransform), (item_ScheduleSubLiveOption._contentCancellation)))).GetAwaiter();
								if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0189;
							case 0:
								yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								if (<version>5__2 == item_ScheduleSubLiveOption._specialityMatchVersion)
								{
									num2 = 4;
									continue;
								}
								break;
							case 4:
								item_ScheduleSubLiveOption._specialitiesReady = yIUIAsyncMatchResult == (YIUIAsyncMatchResult)ExprUtility.Multiply((-1691519837), (0));
								break;
							case 3:
								{
									eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0189;
								}
								IL_0189:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 1:
								if (<version>5__2 == item_ScheduleSubLiveOption._specialityMatchVersion)
								{
									num2 = 0;
									continue;
								}
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							case 0:
								item_ScheduleSubLiveOption._specialitiesMatching = (byte)(0) != 0;
								break;
							}
							break;
						}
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
		private struct <OnClickLive>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ScheduleSubLiveOption <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleSubLiveOption item_ScheduleSubLiveOption = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((!CultivationHudUnlockUtil.IsSubLiveLocked()) ? 5 : 6);
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0134;
						case 7:
							if (item_ScheduleSubLiveOption._clickCallback != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 5:
							if (!((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption))._character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationLiveData)(item_ScheduleSubLiveOption._liveData)).ScheduleType), (((CultivationLiveData)(item_ScheduleSubLiveOption._liveData)).ScheduleID)))
							{
								num2 = 0;
								continue;
							}
							goto IL_01ad;
						case 9:
							((ETTask)(eTTask)).GetResult();
							break;
						case 1:
							eTTask = ((ETTask)(item_ScheduleSubLiveOption._clickCallback(item_ScheduleSubLiveOption._liveData))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0134;
						case 6:
						{
							string text = Lang.GetText((1420097), (((byte)(0))) != 0);
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = 0;
							TraceRt.ViewEnter((60157678));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption)).FireNewbieGuideWaitEventNotify();
							break;
						}
						case 4:
							if (CultivationHudUnlockUtil.CanScheduleLive((((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption))._character.Position)))
							{
								num2 = 1;
								continue;
							}
							break;
						case 0:
							{
								((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption)).FireNewbieGuideWaitEventNotify();
								goto IL_01ad;
							}
							IL_0134:
							num2 = 9;
							continue;
							IL_01ad:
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
		private struct <OnEventClickAction>d__108 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ScheduleSubLiveOption <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleSubLiveOption item_ScheduleSubLiveOption = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption)).OnClickLive())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0089;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0089;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0089:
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
		private struct <PlayHideAnimation>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ScheduleSubLiveOption <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleSubLiveOption item_ScheduleSubLiveOption = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_ScheduleSubLiveOptionBase)(item_ScheduleSubLiveOption)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_ScheduleSubLiveOption_Hide"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00e1;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e1;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e1:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetPreviewExpCardListShow>d__97 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ScheduleSubLiveOption <>4__this;

			public bool show;

			private int <version>5__2;

			private ETCancellationToken <cancellation>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleSubLiveOption item_ScheduleSubLiveOption = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 9 : 20);
					ETTask eTTask = default;
					ETCancellationToken eTCancellationToken = default;
					while (true)
					{
						switch (num2)
						{
						case 15:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_ScheduleSubLiveOptionBase)(item_ScheduleSubLiveOption)).u_ComUIAnimationAdapter_ExpCardList)).Play((string)("UI_Panel_ExpCardList_Fold_Up"), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0294;
						case 16:
							if (!(UnityEngine.Object)(item_ScheduleSubLiveOption.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							break;
						case 17:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 == item_ScheduleSubLiveOption._previewVersion)
							{
								num2 = 3;
								continue;
							}
							break;
						case 11:
							item_ScheduleSubLiveOption._previewWidth = ((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption)).RefreshExpCardLayout();
							break;
						case 12:
							item_ScheduleSubLiveOption._previewWidth = 1913848805;
							num2 = ((!item_ScheduleSubLiveOption._isPreparingContent) ? 21 : 18);
							continue;
						case 18:
							((UnityEngine.Animation)(item_ScheduleSubLiveOption._cardListAnimation)).Stop();
							((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(item_ScheduleSubLiveOption)).u_ComPanel_ExpCardListRectTransform)).gameObject)).SetActive(((show ? ((byte)1) : ((byte)0))) != 0);
							if (show)
							{
								num2 = 11;
								continue;
							}
							break;
						case 7:
							((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(item_ScheduleSubLiveOption)).u_ComPanel_ExpCardListRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationScheduleShowSubLivePreviewList
							{
								Width = 1913848805
							}));
							break;
						case 14:
							num2 = ((!((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(item_ScheduleSubLiveOption)).u_ComPanel_ExpCardListRectTransform)).gameObject)).activeInHierarchy) ? 0 : 15);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(item_ScheduleSubLiveOption)).u_ComPanel_ExpCardListRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							break;
						default:
							num2 = ((num == (1)) ? 13 : 19);
							continue;
						case 19:
						{
							<version>5__2 = (item_ScheduleSubLiveOption._previewVersion = ExprUtility.Add((item_ScheduleSubLiveOption._previewVersion), (ExprUtility.Xor((-2097817526), (-2097817525)))));
							ETCancellationToken previewCardCancellationToken = item_ScheduleSubLiveOption._previewCardCancellationToken;
							item_ScheduleSubLiveOption._previewCardCancellationToken = null;
							if (previewCardCancellationToken == null)
							{
								eTCancellationToken = previewCardCancellationToken;
								num2 = 1;
							}
							else
							{
								eTCancellationToken = previewCardCancellationToken;
								num2 = 10;
							}
							continue;
						}
						case 8:
							<cancellation>5__3 = new ETCancellationToken();
							item_ScheduleSubLiveOption._previewCardCancellationToken = <cancellation>5__3;
							item_ScheduleSubLiveOption._previewWidth = ((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption)).RefreshExpCardLayout();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((1), (ETCancellationToken)(<cancellation>5__3), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_058a;
						case 1:
							num2 = 12;
							continue;
						case 5:
							item_ScheduleSubLiveOption._previewCardCancellationToken = null;
							((YIUILoopScroll<Item_ExpCard_OriginData, Item_ExpCard_Origin>)(item_ScheduleSubLiveOption._previewCardsLoop)).RefreshCells();
							((ETTask)(((UIAnimationAdapter)(((Item_ScheduleSubLiveOptionBase)(item_ScheduleSubLiveOption)).u_ComUIAnimationAdapter_ExpCardList)).Play((string)("UI_Panel_ExpCardList_Expand"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationScheduleShowSubLivePreviewList
							{
								Width = item_ScheduleSubLiveOption._previewWidth
							}));
							break;
						case 22:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 != item_ScheduleSubLiveOption._previewVersion)
							{
								break;
							}
							num2 = 23;
							continue;
						case 3:
							if ((UnityEngine.Object)(((Item_ScheduleSubLiveOptionBase)(item_ScheduleSubLiveOption)).u_ComPanel_ExpCardListRectTransform) != (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							break;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0294;
						case 6:
							if (((GameObject)(item_ScheduleSubLiveOption.OwnerGameObject)).activeInHierarchy)
							{
								num2 = 5;
								continue;
							}
							break;
						case 21:
							num2 = ((!show) ? 14 : 8);
							continue;
						case 20:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_058a;
						case 23:
							if (item_ScheduleSubLiveOption._previewCardCancellationToken == <cancellation>5__3)
							{
								num2 = 16;
								continue;
							}
							break;
						case 10:
							{
								((ETCancellationToken)(eTCancellationToken)).Cancel();
								goto case 1;
							}
							IL_058a:
							num2 = 22;
							continue;
							IL_0294:
							num2 = 17;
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

		private const string showAnimation = "UI_Item_ScheduleSubLiveOption_Show";

		private const string hideAnimation = "UI_Item_ScheduleSubLiveOption_Hide";

		private CultivationLiveData _liveData;

		private List<Item_SpecialityValue_2Data> _specialityValues = new List<Item_SpecialityValue_2Data>();

		private List<(cfg.ip_character.IPCharacterEnum, bool, bool)> _characterIPs = new List<(cfg.ip_character.IPCharacterEnum, bool, bool)>();

		private List<Item_SubLiveOptionRewardData> _rewards = new List<Item_SubLiveOptionRewardData>();

		private Stack<Item_SubLiveOptionRewardData> _rewardsPool = new Stack<Item_SubLiveOptionRewardData>();

		private YIUILoopScroll<Item_ExpCard_OriginData, Item_ExpCard_Origin> _previewCardsLoop;

		private const string SelectShow = "UI_Item_ScheduleSubLiveOption_Pressed";

		private const string CardListShow = "UI_Panel_ExpCardList_Expand";

		private const string CardListHide = "UI_Panel_ExpCardList_Fold_Up";

		private string remainDays;

		private Func<CultivationLiveData, ETTask> _clickCallback;

		private bool _hasLiveRequire;

		private const string LiveRequireArea = "required";

		private const string LivePreviewCardListArea = "card";

		private PooledUIElementCollection<Item_SpecialityValue_2> _specialityValues_2;

		private readonly List<Item_SpecialityValue_2Data> _displaySpecialityValues = new List<Item_SpecialityValue_2Data>();

		private PooledUIElementCollection<Item_SubLiveOptionReward> _rewardsComps;

		private GridLayoutGroup _rewardGrid;

		private LayoutElement _rewardSlotLayoutElement;

		private PooledUIElementCollection<Item_ScheduleList_Head_Small> _heads;

		private List<Item_ExpCard_OriginData> _previewCards = new List<Item_ExpCard_OriginData>();

		private Transform _previewCardsParent;

		private ETCancellationToken _previewCardCancellationToken;

		private UnityEngine.Animation _animation;

		private UnityEngine.Animation _cardListAnimation;

		private bool _isPreparingContent;

		private CancellationToken _contentCancellation;

		private int _specialityMatchVersion;

		private int _rewardMatchVersion;

		private int _avatarMatchVersion;

		private bool _specialitiesMatching;

		private bool _rewardsMatching;

		private bool _avatarsMatching;

		private bool _specialitiesReady;

		private bool _rewardsReady;

		private bool _avatarsReady;

		private int _previewVersion;

		private float _previewWidth;

		private ScheduleFreePanelTween _freeTween;

		private CultivationCharacterData _character => ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter();

		public bool IsContentMatching
		{
			get
			{
								goto __obf_state_748_default;
				__obf_state_748_0:
					if (!_rewardsMatching)
					{
						goto __obf_state_748_2;
					}
					goto IL_0039;
				__obf_state_748_2:
					return _avatarsMatching;
				__obf_state_748_default:
					if (!_specialitiesMatching)
					{
						goto __obf_state_748_0;
					}
					goto IL_0039;
				__obf_state_748_3:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				IL_0039:
					goto __obf_state_748_3;


			}
		}

		public bool IsContentReady
		{
			get
			{
								goto __obf_state_749_default;
				__obf_state_749_2:
					if (_avatarsReady)
					{
						goto __obf_state_749_0;
					}
					goto IL_0036;
				__obf_state_749_default:
					if (_specialitiesReady)
					{
						goto __obf_state_749_3;
					}
					goto IL_0036;
				__obf_state_749_3:
					if (_rewardsReady)
					{
						goto __obf_state_749_2;
					}
					goto IL_0036;
				__obf_state_749_0:
					return (((Item_ScheduleSubLiveOption)(this)).IsContentMatching ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				__obf_state_749_1:
					{
						return (byte)(0) != 0;
					}
				IL_0036:
					goto __obf_state_749_1;


			}
		}

		public float PreviewWidth => _previewWidth;

		protected override void Initialize()
		{
			_previewCardsLoop = new YIUILoopScroll<Item_ExpCard_OriginData, Item_ExpCard_Origin>(((Item_ScheduleSubLiveOptionBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, CardItemRender);
			_previewCardsParent = ((Transform)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComPanel_ExpCardListRectTransform)).parent;
			_animation = ((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComUIAnimationAdapter)).GetOrAddComponent<UnityEngine.Animation>();
			UnityEngine.Animation animation = ((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComUIAnimationAdapter_Free)).GetOrAddComponent<UnityEngine.Animation>();
			_freeTween = new ScheduleFreePanelTween(OwnerRectTransform, ((Item_ScheduleSubLiveOptionBase)(this)).u_ComPanel_FreeRectTransform, ((Item_ScheduleSubLiveOptionBase)(this)).u_ComUIAnimationAdapter_Free, animation, ((Item_ScheduleSubLiveOptionBase)(this)).u_ComItem_ScheduleSubLiveOptionVerticalLayoutGroup, FireSubOptionHeightChange);
			_cardListAnimation = ((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComUIAnimationAdapter_ExpCardList)).GetOrAddComponent<UnityEngine.Animation>();
			_heads = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_ScheduleList_Head_Small>((UIBase)(this), (ExprUtility.Add((2018297415), (-2018297411))));
			_specialityValues_2 = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_SpecialityValue_2>((UIBase)(this), (4));
			_rewardsComps = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_SubLiveOptionReward>((UIBase)(this), (4));
			((Item_ScheduleSubLiveOption)(this)).InitRewardSlotLayout();
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComClickUIButton.btnAudioId = 1669952157 ^ 0x638907D7;
		}

		private void InitRewardSlotLayout()
		{
			int num = 2;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					rectTransform = ((Item_ScheduleSubLiveOptionBase)(this)).u_ComSlot_List2_Content_2YIUIMatchUIElementSlot.rectTransform;
					_rewardGrid = ((UnityEngine.Component)(rectTransform)).GetComponent<GridLayoutGroup>();
					num = ((!(UnityEngine.Object)(_rewardGrid) == (UnityEngine.Object)(null)) ? 0 : 1);
					break;
				case 0:
					_rewardSlotLayoutElement = ((UnityEngine.Component)(rectTransform)).GetComponent<LayoutElement>();
					if ((UnityEngine.Object)(_rewardSlotLayoutElement) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 3:
					_rewardSlotLayoutElement = ((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).AddComponent<LayoutElement>();
					return;
				case 1:
					Log.Error((string)("[CultivationSchedule][SubLiveOption] Slot_List2_Content_2 缺少 GridLayoutGroup，无法提前计算奖励列表高度"));
					return;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 2;
			ScheduleFreePanelTween scheduleFreePanelTween = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((ScheduleFreePanelTween)(scheduleFreePanelTween)).Complete();
					return;
				}
				((Item_ScheduleSubLiveOption)(this)).CancelPreviewExpCardList();
				ScheduleFreePanelTween freeTween = _freeTween;
				if (freeTween == null)
				{
					scheduleFreePanelTween = freeTween;
					num = 0;
				}
				else
				{
					scheduleFreePanelTween = freeTween;
					num = 1;
				}
			}
		}

		protected override void OnEnable()
		{
			((Item_ScheduleSubLiveOption)(this)).RegisterEvents();
			((Item_ScheduleSubLiveOption)(this)).PlayShowAnimation();
		}

		protected override void OnDisable()
		{
			int num = 1;
			ScheduleFreePanelTween scheduleFreePanelTween = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((ScheduleFreePanelTween)(scheduleFreePanelTween)).Complete();
					return;
				}
				((Item_ScheduleSubLiveOption)(this)).UnregisterEvents();
				((Item_ScheduleSubLiveOption)(this)).CancelPreviewExpCardList();
				_specialityMatchVersion = ExprUtility.Add((_specialityMatchVersion), (1));
				_rewardMatchVersion += ExprUtility.Xor((-2097817526), (-2097817525));
				_avatarMatchVersion += 1;
				_specialitiesMatching = (byte)(0) != 0;
				_rewardsMatching = (byte)(0) != 0;
				_avatarsMatching = (byte)(0) != 0;
				_specialitiesReady = (byte)(0) != 0;
				_rewardsReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				_avatarsReady = (byte)(0) != 0;
				_isPreparingContent = (byte)(0) != 0;
				_contentCancellation = default;
				ScheduleFreePanelTween freeTween = _freeTween;
				if (freeTween == null)
				{
					scheduleFreePanelTween = freeTween;
					num = 2;
				}
				else
				{
					scheduleFreePanelTween = freeTween;
					num = 0;
				}
			}
		}

		private void RegisterEvents()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnScheduleChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterScheduleLockChanged>)(new Action<Evt_CultivationCharacterScheduleLockChanged>(OnCharacterScheduleLockChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterSpecialitiesChanged>)(new Action<Evt_CultivationCharacterSpecialitiesChanged>(OnCharacterSpecialitiesChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateSchedulePressureBonus>)(new Action<Evt_UI_CultivationUpdateSchedulePressureBonus>(OnRefreshSchedulePressuresBonus)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateScheduleRewardBonus>)(new Action<Evt_UI_CultivationUpdateScheduleRewardBonus>(OnRefreshScheduleRewardBonus)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationLiveGuestCharacterChanged>)(new Action<Evt_CultivationLiveGuestCharacterChanged>(OnLiveGuestCharacterChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
		}

		private void UnregisterEvents()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnScheduleChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterScheduleLockChanged>)(new Action<Evt_CultivationCharacterScheduleLockChanged>(OnCharacterScheduleLockChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterSpecialitiesChanged>)(new Action<Evt_CultivationCharacterSpecialitiesChanged>(OnCharacterSpecialitiesChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateSchedulePressureBonus>)(new Action<Evt_UI_CultivationUpdateSchedulePressureBonus>(OnRefreshSchedulePressuresBonus)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateScheduleRewardBonus>)(new Action<Evt_UI_CultivationUpdateScheduleRewardBonus>(OnRefreshScheduleRewardBonus)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationLiveGuestCharacterChanged>)(new Action<Evt_CultivationLiveGuestCharacterChanged>(OnLiveGuestCharacterChanged)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int num = 2;
			string[] array = default;
			int result = default;
			int result2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					evt.Result = ((Item_ScheduleSubLiveOptionBase)(this)).u_ComPanel_RequireRectTransform;
					return;
				case 15:
					if (_liveData == null)
					{
						return;
					}
					num = 14;
					break;
				case 5:
					num = ((!(evt.Param == "card")) ? 16 : 17);
					break;
				default:
					if (_isPreparingContent)
					{
						return;
					}
					num = 9;
					break;
				case 13:
					array = evt.Param.Trim().Split((char)ExprUtility.Xor((-1719841873), (-1719841917)), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					if (array.Length == 2)
					{
						num = 8;
						break;
					}
					return;
				case 14:
					if (((CultivationLiveData)(_liveData)).ScheduleType != (cfg.Cultivation.ECharacterScheduleType)result)
					{
						return;
					}
					num = 4;
					break;
				case 12:
					if (evt.Type != (EGuideSpecialTargetType)2002)
					{
						return;
					}
					num = 13;
					break;
				case 16:
					num = (((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationLiveData)(_liveData)).ScheduleType), (((CultivationLiveData)(_liveData)).ScheduleID)) ? 10 : 19);
					break;
				case 8:
					if (!int.TryParse(array[0].Trim(), out result))
					{
						return;
					}
					num = 6;
					break;
				case 11:
					if (_liveData != null)
					{
						num = 7;
						break;
					}
					return;
				case 10:
					evt.Result = null;
					return;
				case 3:
					num = ((evt.Type == (EGuideSpecialTargetType)2003) ? 11 : 12);
					break;
				case 17:
					evt.Result = ((Item_ScheduleSubLiveOptionBase)(this)).u_ComPanel_ExpCardListRectTransform;
					return;
				case 7:
					if (_hasLiveRequire)
					{
						num = 1;
						break;
					}
					return;
				case 9:
					if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 4:
					if (((CultivationLiveData)(_liveData)).ScheduleSubType != result2)
					{
						return;
					}
					num = 18;
					break;
				case 6:
					if (!int.TryParse(array[1].Trim(), out result2))
					{
						return;
					}
					num = 15;
					break;
				case 19:
					evt.Result = OwnerRectTransform;
					return;
				case 1:
					num = ((!(evt.Param == "required")) ? 5 : 0);
					break;
				case 18:
					evt.Result = OwnerRectTransform;
					return;
				}
			}
		}

		public void SetContentPreparing(bool preparing, CancellationToken cancellationToken = default(CancellationToken))
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnityEngine.Animation)(_animation)).Stop();
					((Item_ScheduleSubLiveOption)(this)).CancelPreviewExpCardList();
					return;
				}
				_isPreparingContent = preparing;
				_contentCancellation = cancellationToken;
				if (preparing)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void ShowPreparedContent()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_isPreparingContent = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_contentCancellation = default;
					((Item_ScheduleSubLiveOption)(this)).PlayShowAnimation();
					if (_previewWidth > 1913848805)
					{
						break;
					}
					return;
				case 0:
					((ETTask)(((UIAnimationAdapter)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComUIAnimationAdapter_ExpCardList)).Play((string)("UI_Panel_ExpCardList_Expand"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private void PlayShowAnimation()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_isPreparingContent)
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((UIAnimationAdapter)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_ScheduleSubLiveOption_Show"), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__60))]
		public unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnClickLive>d__61))]
		private unsafe ETTask OnClickLive()
		{
			<OnClickLive>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void FireNewbieGuideWaitEventNotify()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
			{
				Key = ZString.Concat((string)("CultivationSubOption"), ((int)((CultivationLiveData)(_liveData)).ScheduleType), (string)(","), (((CultivationLiveData)(_liveData)).ScheduleSubType))
			}));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
			{
				Key = "CultivationSubLiveOptionByRequire"
			}));
		}

		public void Update(CultivationLiveData liveData, Func<CultivationLiveData, ETTask> clickCallback)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				default:
					num = ((((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter() == null || liveData == null) ? 0 : 2);
					break;
				case 2:
					_liveData = liveData;
					_clickCallback = clickCallback;
					((Item_ScheduleSubLiveOption)(this)).UpdateEntryState();
					return;
				}
			}
		}

		private void UpdateEntryState()
		{
			((Item_ScheduleSubLiveOption)(this)).UpdateSpecialitiesAndRewards();
			((Item_ScheduleSubLiveOption)(this)).UpdateAvatars();
			((Item_ScheduleSubLiveOption)(this)).UpdateLabel();
			((Item_ScheduleSubLiveOption)(this)).UpdatePressure();
			((Item_ScheduleSubLiveOption)(this)).UpdateName();
			((Item_ScheduleSubLiveOption)(this)).UpdateIcon();
			((Item_ScheduleSubLiveOption)(this)).UpdateEnable(((((Item_ScheduleSubLiveOption)(this)).IsEnable() ? ((byte)1) : ((byte)0))) != 0);
			((Item_ScheduleSubLiveOption)(this)).UpdatePreviewCards();
			((Item_ScheduleSubLiveOption)(this)).UpdateSelected(((((Item_ScheduleSubLiveOption)(this)).IsSelected() ? ((byte)1) : ((byte)0))) != 0);
			((Item_ScheduleSubLiveOption)(this)).UpdateFree();
		}

		private void UpdatePressureText(int pressure)
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = pressure.ToString();
					goto IL_0070;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("+{0}"), (pressure));
					goto IL_0070;
				case 3:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_0070:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 3;
					continue;
				}
				TextMeshProUGUI textMeshProUGUI4 = ((Item_ScheduleSubLiveOptionBase)(this)).u_ComTxt_Pressure;
				if (pressure <= 0)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 0;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 1;
				}
			}
		}

		private void UpdateName()
		{
			((TMP_Text)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(_liveData.Name);
		}

		private void UpdateIcon()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (string.IsNullOrEmpty(_liveData.LiveIcon) ? 2 : 0);
					break;
				case 2:
					((ETTask)(((Image)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(CultivationConstants.ScheduleLiveIcon[((CultivationLiveData)(_liveData)).ScheduleSubType]), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				case 0:
					((ETTask)(((Image)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(_liveData.LiveIcon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
			}
		}

		private void AdjustSie(UIBase po)
		{
			int num = 1;
			List<Transform> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					list = new List<Transform>();
					num2 = 0;
					goto IL_0041;
				default:
					if (((UnityEngine.Object)(((UnityEngine.Component)(((Transform)(po.OwnerRectTransform)).GetChild((0)))).gameObject)).name != "cell")
					{
						num = 0;
						break;
					}
					return;
				case 3:
					num = ((num2 < ((Transform)(po.OwnerRectTransform)).childCount) ? 2 : 4);
					break;
				case 2:
					list.Add(((Transform)(po.OwnerRectTransform)).GetChild((num2)));
					num2 += 1;
					goto IL_0041;
				case 4:
					{
						System.Type[] array = new System.Type[ExprUtility.Xor((-2097817526), (-2097817525))];
						array[0] = typeof(RectTransform);
						GameObject gameObject = new GameObject("cell", array);
						((RectTransform)(((UnityEngine.Component)(((GameObject)(gameObject)).transform)).GetComponent<RectTransform>())).sizeDelta = (new Vector2(753870054, 753870054));
						((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(po.OwnerRectTransform));
						((Transform)(((GameObject)(gameObject)).transform)).localPosition = (Vector3.zero);
						((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
						List<Transform>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0204:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_01bf;
									}
									((Transform)(enumerator.Current)).SetParent((Transform)(((GameObject)(gameObject)).transform));
									goto IL_0204;
									continue;
									end_IL_01bf:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						((Transform)(((GameObject)(gameObject)).transform)).localScale = (new Vector3(-1889653745, -1889653745, -1889653745));
						((RectTransform)(po.OwnerRectTransform)).sizeDelta = (new Vector2(753870054, 753870054));
						return;
					}
					IL_0041:
					num = 3;
					break;
				}
			}
		}

		private void CardItemRender(int index, Item_ExpCard_OriginData data, Item_ExpCard_Origin reflectionCardItem, bool select)
		{
			((Item_ScheduleSubLiveOption)(this)).AdjustSie((UIBase)(reflectionCardItem));
			((Item_ExpCard_Origin)(reflectionCardItem)).UpdateData((Item_ExpCard_OriginData)(data));
			((Item_ExpCard_Origin)(reflectionCardItem)).SetClickCallback((Action<Item_ExpCard_Origin, Item_ExpCard_OriginData>)(new Action<Item_ExpCard_Origin, Item_ExpCard_OriginData>(ShopItemDetail)));
		}

		private void ShopItemDetail(Item_ExpCard_Origin cardItem, Item_ExpCard_OriginData rt)
		{
			((Item_ScheduleSubLiveOption)(this)).ShopItemDetailAsync((Item_ExpCard_Origin)(cardItem), (Item_ExpCard_OriginData)(rt));
		}

		private void UpdatePreviewCards()
		{
			switch (0)
			{
			}
			_previewCards.Clear();
			List<Item_SubLiveOptionRewardData>.Enumerator enumerator = _rewards.GetEnumerator();
			try
			{
				Item_SubLiveOptionRewardData current = default;
				while (true)
				{
					IL_00a4:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							_previewCards.Add(new Item_ExpCard_OriginData
							{
								confID = current.CardID,
								lv = current.CardLevel,
								rarity = current.CardRarity
							});
							break;
						default:
							current = enumerator.Current;
							if (current.RewardType == (cfg.Cultivation.ERewardType)7)
							{
								num = 2;
								continue;
							}
							break;
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0039;
							}
							num = 1;
							continue;
						}
						goto IL_00a4;
						continue;
						end_IL_0039:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			((YIUILoopScroll<Item_ExpCard_OriginData, Item_ExpCard_Origin>)(_previewCardsLoop)).SetDataRefresh((IList<Item_ExpCard_OriginData>)(_previewCards));
		}

		private float RefreshExpCardLayout()
		{
			int num3 = default;
			RectTransform rectTransform = default;
						goto __obf_state_750_default;
			__obf_state_750_default:
				num3 = ExprUtility.Multiply((_previewCards.Count), (ExprUtility.Add((1108619749), (-1108619635)))) + ExprUtility.Multiply((Math.Max(ExprUtility.Multiply((-1691519837), (0)), _previewCards.Count - ExprUtility.Xor((-2097817526), (-2097817525)))), (6));
				rectTransform = ((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect)).transform as RectTransform;
				if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_750_2;
				}
				goto IL_00cf;
			__obf_state_750_2:
				{
					float x = Math.Min(num3, -1251495631);
					((RectTransform)(rectTransform)).sizeDelta = (new Vector2(x, ((RectTransform)(rectTransform)).sizeDelta.y));
					goto IL_00cf;
				}
			__obf_state_750_0:
				{
					int num2 = Math.Min(num3 + (40), ExprUtility.Add((1993880199), (-1993879875)));
					((RectTransform)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComPanel_ExpCardListRectTransform)).sizeDelta = (new Vector2(num2, ((RectTransform)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComPanel_ExpCardListRectTransform)).sizeDelta.y));
					((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComPanel_ExpCardListRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((YIUILoopScroll<Item_ExpCard_OriginData, Item_ExpCard_Origin>)(_previewCardsLoop)).SetDataRefresh((IList<Item_ExpCard_OriginData>)(_previewCards));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((YIUILoopScroll<Item_ExpCard_OriginData, Item_ExpCard_Origin>)(_previewCardsLoop)).Content));
					return num2;
				}
			IL_00cf:
				goto __obf_state_750_0;


		}

		private void CancelPreviewExpCardList()
		{
			int num = 1;
			ETCancellationToken eTCancellationToken = default;
			UnityEngine.Animation animation = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 5;
				case 5:
					num = 2;
					continue;
				case 7:
					_previewWidth = 1913848805;
					if ((UnityEngine.Object)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComPanel_ExpCardListRectTransform) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					return;
				case 6:
					((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComPanel_ExpCardListRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 3:
					((UnityEngine.Animation)(animation)).Stop();
					goto case 0;
				case 0:
					num = 7;
					continue;
				case 2:
				{
					UnityEngine.Animation cardListAnimation = _cardListAnimation;
					if ((object)cardListAnimation == null)
					{
						animation = cardListAnimation;
						num = 0;
					}
					else
					{
						animation = cardListAnimation;
						num = 3;
					}
					continue;
				}
				}
				_previewVersion += 1;
				ETCancellationToken previewCardCancellationToken = _previewCardCancellationToken;
				_previewCardCancellationToken = null;
				if (previewCardCancellationToken == null)
				{
					eTCancellationToken = previewCardCancellationToken;
					num = 5;
				}
				else
				{
					eTCancellationToken = previewCardCancellationToken;
					num = 4;
				}
			}
		}

		private void ShopItemDetailAsync(Item_ExpCard_Origin cardItem, Item_ExpCard_OriginData rt)
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_ExpCardPanel, Popup_ExpCardPanelData>((Popup_ExpCardPanelData)(new Popup_ExpCardPanelData
			{
				confID = rt.confID,
				lv = rt.lv,
				rarity = rt.rarity,
				rt = cardItem.OwnerRectTransform,
				ShowStars = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
			}), (EWindowOpenOption)(0)))).Coroutine();
		}

		private void UpdateSpecialitiesAndRewards()
		{
			switch (0)
			{
			}
			((Item_ScheduleSubLiveOption)(this)).UpdateSpecialitiesAndExtraRewardState();
			_displaySpecialityValues.Clear();
			List<Item_SpecialityValue_2Data>.Enumerator enumerator = _specialityValues.GetEnumerator();
			try
			{
				Item_SpecialityValue_2Data current = default;
				while (true)
				{
					IL_006b:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0044;
							}
							num = 2;
							continue;
						case 1:
							_displaySpecialityValues.Add(current);
							break;
						default:
							current = enumerator.Current;
							if (current.requiredLevel > 0)
							{
								num = 1;
								continue;
							}
							break;
						}
						goto IL_006b;
						continue;
						end_IL_0044:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			((ETTask)(((Item_ScheduleSubLiveOption)(this)).MatchSpecialitiesAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<MatchSpecialitiesAsync>d__76))]
		private unsafe ETTask MatchSpecialitiesAsync()
		{
			<MatchSpecialitiesAsync>d__76 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetSpecialitiesDataAction(Item_SpecialityValue_2Data data, Item_SpecialityValue_2 item, int index)
		{
			((Item_SpecialityValue_2)(item)).Update((Item_SpecialityValue_2Data)(data));
		}

		private void UpdateSpecialitiesAndExtraRewardState()
		{
			int num = 1;
			Dictionary<int, int> item = default;
			int num4 = default;
			Dictionary<int, int> item2 = default;
			bool item3 = default;
			int num6 = default;
			int num5 = default;
			int key = default;
			int value2 = default;
			int value = default;
			bool flag = default;
			bool flag2 = default;
			int num3 = default;
			int num7 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((_specialityValues.Count > item.Count) ? 2 : 3);
					break;
				default:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					CultivationSnapshotComponent cultivationSnapshotComponent = ((CultivationComponent)(cultivationComponent)).SnapshotComp();
					CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					num4 = ((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).GetScheduledLiveID();
					CultivationCharacterData cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetEditingCharacter();
					(Dictionary<int, int>, Dictionary<int, int>, bool) tuple = ((CultivationSnapshotComponent)(cultivationSnapshotComponent)).GetSpecialityBonus((CultivationLiveData)(_liveData), (CultivationCharacterData)(cultivationCharacterData));
					item = tuple.Item1;
					item2 = tuple.Item2;
					item3 = tuple.Item3;
					num6 = 0;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0039;
				}
				case 2:
					_specialityValues.RemoveAt(_specialityValues.Count - (1));
					goto IL_0039;
				case 3:
					{
						Dictionary<int, int>.Enumerator enumerator = item.GetEnumerator();
						try
						{
							while (true)
							{
								IL_015b:
								num = 4;
								while (true)
								{
									int num2;
									switch (num)
									{
									default:
									{
										KeyValuePair<int, int> current = enumerator.Current;
										key = current.Key;
										value2 = current.Value;
										num6 += value2;
										num = ((!item2.TryGetValue(key, out value)) ? 6 : 2);
										continue;
									}
									case 0:
										((Item_SpecialityValue_2Data)(_specialityValues[num5])).Update((cfg.Cultivation.ESpecialityType)(key), (value), (value2), ((flag ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0);
										goto IL_019a;
									case 2:
										num2 = ((((value < value2) ? 1 : 0) == 0) ? 1 : 0);
										break;
									case 4:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0132;
										}
										num = 7;
										continue;
									case 5:
										_specialityValues.Add(new Item_SpecialityValue_2Data((cfg.Cultivation.ESpecialityType)key, value, value2, flag, flag2));
										goto IL_019a;
									case 3:
										flag = (byte)num3 != 0;
										flag2 = num4 == ((CultivationLiveData)(_liveData)).ScheduleID;
										num = ((_specialityValues.Count > num5) ? 0 : 5);
										continue;
									case 6:
										num2 = 0;
										break;
									case 1:
										goto IL_0275;
										IL_019a:
										num = 1;
										continue;
									}
									num3 = num2;
									num = 3;
									continue;
									IL_0275:
									num5 = ExprUtility.Add((num5), (1));
									goto IL_015b;
									continue;
									end_IL_0132:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 3;
						while (true)
						{
							int num8;
							switch (num)
							{
							case 0:
								num8 = 0;
								goto IL_03d8;
							case 2:
								num8 = ((num4 == ((CultivationLiveData)(_liveData)).ScheduleID) ? 1 : 0);
								goto IL_03d8;
							default:
								((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComU_LiveRequireNone)).gameObject)).Active((((((num6 > 0) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
								((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComLiveRequire)).gameObject)).Active((((num6 > ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
								_hasLiveRequire = num6 > ExprUtility.Multiply((-1691519837), (0));
								num = ((num4 == 0) ? 0 : 2);
								break;
							case 1:
								{
									bool flag3 = (byte)((uint)num7 & (item3 ? 1u : 0u)) != 0;
									((Item_ScheduleSubLiveOption)(this)).UpdateRewards(((flag3 ? ((byte)1) : ((byte)0))) != 0);
									return;
								}
								IL_03d8:
								num7 = num8;
								num = 1;
								break;
							}
						}
					}
					IL_0039:
					num = 0;
					break;
				}
			}
		}

		private void UpdateRewards(bool required = false)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((CultivationLiveData)(_liveData)).RewardList != null)
					{
						num = 4;
						break;
					}
					goto IL_00ae;
				case 5:
				{
					Item_SubLiveOptionRewardData item_SubLiveOptionRewardData = _rewards[num2];
					((Item_ScheduleSubLiveOption)(this)).PutRewardBack((Item_SubLiveOptionRewardData)(item_SubLiveOptionRewardData));
					_rewards.RemoveAt(num2);
					num2 -= 1;
					goto IL_0098;
				}
				case 4:
					((Item_ScheduleSubLiveOption)(this)).FillRewards((List<CultivationScheduleRewardData>)(((CultivationLiveData)(_liveData)).RewardList), ((required ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00ae;
				default:
					num2 = _rewards.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0098;
				case 0:
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 3 : 5);
					break;
				case 1:
					{
						((Item_ScheduleSubLiveOption)(this)).ItemFillRewards((List<ItemData>)(((CultivationLiveData)(_liveData)).PreviewCards), ((required ? ((byte)1) : ((byte)0))) != 0);
						((Item_ScheduleSubLiveOption)(this)).ApplyRewardSlotHeight((_rewards.Count));
						((ETTask)(((Item_ScheduleSubLiveOption)(this)).MatchRewardsAsync())).Coroutine();
						return;
					}
					IL_00ae:
					num = 1;
					break;
					IL_0098:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<MatchRewardsAsync>d__80))]
		private unsafe ETTask MatchRewardsAsync()
		{
			<MatchRewardsAsync>d__80 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyRewardSlotHeight(int rewardCount)
		{
						goto __obf_state_751_default;
			__obf_state_751_2:
				if (!(UnityEngine.Object)(_rewardSlotLayoutElement) == (UnityEngine.Object)(null))
				{
					goto __obf_state_751_1;
				}
				return;
			__obf_state_751_default:
				if ((UnityEngine.Object)(_rewardGrid) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_751_2;
			__obf_state_751_1:
				{
					float num2 = ((Item_ScheduleSubLiveOption)(this)).CalcRewardSlotHeight((rewardCount));
					((LayoutElement)(_rewardSlotLayoutElement)).minHeight = (num2);
					((LayoutElement)(_rewardSlotLayoutElement)).preferredHeight = (num2);
					return;
				}


		}

		private unsafe float CalcRewardSlotHeight(int rewardCount)
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ((GridLayoutGroup)(_rewardGrid)).constraintCount;
					goto IL_01c4;
				case 3:
					num2 = Mathf.CeilToInt((ExprUtility.Divide((rewardCount), (((GridLayoutGroup)(_rewardGrid)).constraintCount))));
					goto IL_01c4;
				case 4:
					num = ((((GridLayoutGroup)(_rewardGrid)).constraint == (GridLayoutGroup.Constraint)(1)) ? 3 : 2);
					break;
				case 7:
				{
					Rect rect = ((RectTransform)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComSlot_List2_Content_2YIUIMatchUIElementSlot.rectTransform)).rect;
					float num3 = ((Rect*)((nint)(&rect)))->width;
					int num4 = Mathf.Max((ExprUtility.Xor((-2097817526), (-2097817525))), (Mathf.FloorToInt(((num3 - (float)((RectOffset)(((LayoutGroup)(_rewardGrid)).padding)).horizontal + ((GridLayoutGroup)(_rewardGrid)).spacing.x + 269102542) / (((GridLayoutGroup)(_rewardGrid)).cellSize.x + ((GridLayoutGroup)(_rewardGrid)).spacing.x)))));
					num2 = Mathf.CeilToInt(((float)rewardCount / (float)num4));
					goto IL_01c4;
				}
				case 2:
					num = ((((GridLayoutGroup)(_rewardGrid)).constraint == (GridLayoutGroup.Constraint)2) ? 1 : 7);
					break;
				case 0:
					return ((RectOffset)(((LayoutGroup)(_rewardGrid)).padding)).vertical;
				default:
					num = ((rewardCount <= 0) ? 0 : 4);
					break;
				case 5:
					{
						return ExprUtility.Add(((float)((RectOffset)(((LayoutGroup)(_rewardGrid)).padding)).vertical + (float)num2 * ((GridLayoutGroup)(_rewardGrid)).cellSize.y), (ExprUtility.Multiply((Mathf.Max((0), (ExprUtility.Subtract((num2), (1))))), (((GridLayoutGroup)(_rewardGrid)).spacing.y))));
					}
					IL_01c4:
					num = 5;
					break;
				}
			}
		}

		private void UpdateRewardsBonus()
		{
			int num = 3;
			int num3 = default;
			List<int> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 = Mathf.Min((((PooledUIElementCollection<Item_SubLiveOptionReward>)(_rewardsComps)).Count), (list.Count));
					num2 = 0;
					goto IL_001e;
				case 2:
					((Item_SubLiveOptionReward)(((PooledUIElementCollection<Item_SubLiveOptionReward>)(_rewardsComps))[(num2)])).UpdateRewardBonus((list[num2]));
					num2 += 1;
					goto IL_001e;
				case 1:
					{
						if (num2 < num3)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_001e:
					num = 1;
					continue;
				}
				list = ((CultivationSnapshotComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SnapshotComp())).GetPreviewRewardBonus((IScheduleDetailData)(_liveData), (Func<CultivationScheduleRewardData, bool>)(null));
				if (list != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void ItemFillRewards(List<ItemData> rewards, bool required)
		{
			if (rewards == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<ItemData>.Enumerator enumerator = rewards.GetEnumerator();
				try
				{
					int num6 = default;
					Item_SubLiveOptionRewardData item_SubLiveOptionRewardData = default;
					cfg.Board.CChess cChess = default;
					int num2 = default;
					int num4 = default;
					int num5 = default;
					string text = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							int num3;
							switch (num)
							{
							case 1:
								num3 = num6 - (1);
								goto IL_0196;
							case 5:
								num3 = 0;
								goto IL_0196;
							default:
							{
								ItemData current = enumerator.Current;
								item_SubLiveOptionRewardData = ((Item_ScheduleSubLiveOption)(this)).GetRewardData();
								cChess = ItemHelper.GetChessCfgByItemID((((ItemData)(current)).ItemID));
								if (cChess != null)
								{
									num = 0;
									continue;
								}
								break;
							}
							case 4:
								num6 = num2;
								((Item_SubLiveOptionRewardData)(item_SubLiveOptionRewardData)).Update((1), (cfg.Cultivation.ERewardType)(7), (cfg.Cultivation.ERewardRarityType)(num6), (cfg.Cultivation.ERewardGainType)(0), (0), (((byte)(0))) != 0, ((required ? ((byte)1) : ((byte)0))) != 0, (num4), (num5), (string)(text), (num6), (((byte)(0))) != 0);
								_rewards.Add(item_SubLiveOptionRewardData);
								break;
							case 0:
								num4 = ((cfg.Board.CChess)(cChess)).Id;
								num5 = 1;
								text = ((cfg.Board.CChess)(cChess)).Name;
								num6 = (int)((cfg.Board.CChess)(cChess)).Rarity;
								num = ((num6 == 0) ? 5 : 1);
								continue;
							case 2:
								{
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								}
								IL_0196:
								num2 = num3;
								num = 4;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private void FillRewards(List<CultivationScheduleRewardData> rewards, bool required)
		{
			int num = 0;
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = ((CultivationSnapshotComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SnapshotComp())).GetPreviewRewardBonus((IScheduleDetailData)(_liveData), (Func<CultivationScheduleRewardData, bool>)(null));
					if (rewards != null)
					{
						break;
					}
					return;
				case 1:
				{
					int num2 = 0;
					List<CultivationScheduleRewardData>.Enumerator enumerator = rewards.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								break;
							}
							CultivationScheduleRewardData current = enumerator.Current;
							Item_SubLiveOptionRewardData item_SubLiveOptionRewardData = ((Item_ScheduleSubLiveOption)(this)).GetRewardData();
							((Item_SubLiveOptionRewardData)(item_SubLiveOptionRewardData)).Update((list[num2]), (cfg.Cultivation.ERewardType)((int)current.RewardType), (cfg.Cultivation.ERewardRarityType)((int)current.RarityType), (cfg.Cultivation.ERewardGainType)((int)current.GainType), (current.SpecialTextID), ((current.IsExtra ? ((byte)1) : ((byte)0))) != 0, ((required ? ((byte)1) : ((byte)0))) != 0, (0), (0), (string)(null), (ExprUtility.Multiply((-1691519837), (0))), ((current.IsGlobal ? ((byte)1) : ((byte)0))) != 0);
							_rewards.Add(item_SubLiveOptionRewardData);
							num2 += 1;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private Item_SubLiveOptionRewardData GetRewardData()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return _rewardsPool.Pop();
				}
				if (_rewardsPool.Count > 0)
				{
					num = 0;
					continue;
				}
				return new Item_SubLiveOptionRewardData();
			}
		}

		private void PutRewardBack(Item_SubLiveOptionRewardData reward)
		{
			if (reward != null)
			{
				switch (0)
				{
				}
				((Item_SubLiveOptionRewardData)(reward)).Reset();
				_rewardsPool.Push(reward);
			}
		}

		private void SetLiveRewardDataAction(Item_SubLiveOptionRewardData data, Item_SubLiveOptionReward item, int index)
		{
			((Item_SubLiveOptionReward)(item)).UpdateReward((Item_SubLiveOptionRewardData)(data));
		}

		private void UpdateAvatars()
		{
			switch (0)
			{
			default:
			{
				CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
				_characterIPs.Clear();
				int num;
				using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)((Func<CultivationCharacterData, bool>)((CultivationCharacterData x) => ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2), (((CultivationLiveData)(_liveData)).ScheduleID))))).GetEnumerator())
				{
					while (true)
					{
						IL_0079:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0068;
								}
								num = 0;
								continue;
							}
							CultivationCharacterData current = enumerator.Current;
							_characterIPs.Add((current.IP, ((CultivationCharacterData)(current)).GetLiveHostFlag(), (byte)(0) != 0));
							goto IL_0079;
							continue;
							end_IL_0068:
							break;
						}
						break;
					}
				}
				num = 6;
				cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						_characterIPs.Insert(0, (iPCharacterEnum, (byte)(0) != 0, (byte)(1) != 0));
						goto IL_0219;
					case 1:
						if (num2 >= _characterIPs.Count)
						{
							goto IL_0197;
						}
						num = 2;
						break;
					case 2:
						num = ((!_characterIPs[num2].Item2) ? 5 : 0);
						break;
					case 5:
						num2 += 1;
						goto IL_011b;
					case 0:
					{
						(cfg.ip_character.IPCharacterEnum, bool, bool) item = _characterIPs[num2];
						_characterIPs.RemoveAt(num2);
						_characterIPs.Add(item);
						goto IL_0197;
					}
					default:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_011b;
					case 7:
						iPCharacterEnum = ((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).GetLiveGuestCharacterIP();
						if (iPCharacterEnum != cfg.ip_character.IPCharacterEnum.None)
						{
							num = 3;
							break;
						}
						goto IL_0219;
					case 4:
						{
							((ETTask)(((Item_ScheduleSubLiveOption)(this)).MatchAvatarsAsync())).Coroutine();
							return;
						}
						IL_0197:
						num = 7;
						break;
						IL_011b:
						num = 1;
						break;
						IL_0219:
						num = 4;
						break;
					}
				}
			}
			}
		}

		[AsyncStateMachine(typeof(<MatchAvatarsAsync>d__90))]
		private unsafe ETTask MatchAvatarsAsync()
		{
			<MatchAvatarsAsync>d__90 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetAvatarInfo((cfg.ip_character.IPCharacterEnum, bool, bool) data, Item_ScheduleList_Head_Small cmp, int arg3)
		{
			((Item_ScheduleList_Head_Small)(cmp)).Update((cfg.ip_character.IPCharacterEnum)((int)data.Item1), ((data.Item2 ? ((byte)1) : ((byte)0))) != 0, ((data.Item3 ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateLabel()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIBase)(((Item_ScheduleSubLiveOptionBase)(this)).u_UIItem_Schedule_Option_Label)).SetActive((((byte)(0))) != 0);
					return;
				default:
					num = ((_liveData.RemainingDays <= 0) ? 1 : 0);
					break;
				case 0:
					remainDays = ZString.Format((string)("{0}天"), (_liveData.RemainingDays));
					((Item_Schedule_Option_Label)(((Item_ScheduleSubLiveOptionBase)(this)).u_UIItem_Schedule_Option_Label)).Update((1), (string)(remainDays));
					return;
				}
			}
		}

		private unsafe bool IsEnable()
		{
			int num = 20;
			CultivationRestData cultivationRestData = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData = default;
			int num4 = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			CultivationLiveData cultivationLiveData = default;
			int num3 = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					return (byte)(0) != 0;
				case 4:
				{
					int num5 = ((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(8));
					cultivationRestData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetSchedule<CultivationRestData>((num5));
					if (cultivationRestData != null)
					{
						num = 11;
						continue;
					}
					goto IL_0166;
				}
				case 0:
					if (!((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationRestData)(cultivationRestData)).ScheduleType), (((CultivationRestData)(cultivationRestData)).ScheduleSubType), out cultivationCharacterScheduleLockData))
					{
						goto IL_0166;
					}
					goto IL_0349;
				case 18:
					return (byte)(0) != 0;
				case 16:
					num4 = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduledLiveID();
					if (num4 != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0305;
				case 2:
					if (((CultivationScriptComponent)(cultivationScriptComponent)).IsPressureReachMaxWhenSchedule((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character), (cfg.Cultivation.ECharacterScheduleType)(2)))
					{
						goto IL_0077;
					}
					goto IL_0311;
				case 13:
					if (((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(8)))
					{
						num = 4;
						continue;
					}
					goto IL_0349;
				case 10:
					cultivationLiveData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetSchedule<CultivationLiveData>((num3));
					num = ((cultivationLiveData == null) ? 12 : 8);
					continue;
				case 1:
					num = ((!((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character)).TryGetRequiredLiveLock(out cultivationCharacterScheduleLockData)) ? 21 : 15);
					continue;
				case 8:
					return ((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationLiveData)(cultivationLiveData)).ScheduleType), (((CultivationLiveData)(cultivationLiveData)).ScheduleSubType), out cultivationCharacterScheduleLockData);
				default:
					num = ((((Item_ScheduleSubLiveOption)(this))._character != null) ? 5 : 9);
					continue;
				case 7:
					if (num4 == ((CultivationLiveData)(_liveData)).ScheduleID)
					{
						goto IL_0305;
					}
					num = 0;
					break;
				case 12:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					return ((CultivationScriptComponent)(cultivationScriptComponent)).IsCharacterInteractable((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character));
				case 19:
					if (!((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationLiveData)(_liveData)).ScheduleType), (((CultivationLiveData)(_liveData)).ScheduleSubType), out cultivationCharacterScheduleLockData))
					{
						goto IL_0077;
					}
					if (!flag)
					{
						num = 2;
						continue;
					}
					goto IL_0311;
				case 14:
					if (((CultivationScriptComponent)(cultivationScriptComponent)).IsCharacterInteractable((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character)))
					{
						num = 13;
						continue;
					}
					goto IL_0077;
				case 9:
					return (byte)(0) != 0;
				case 5:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					num3 = ((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2));
					num = ((num3 == ((CultivationLiveData)(_liveData)).ScheduleID) ? 1 : 17);
					continue;
				}
				case 11:
					if (((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)(8), (-1), out cultivationCharacterScheduleLockData))
					{
						num = 0;
						continue;
					}
					goto IL_0166;
				case 17:
					flag = ((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character)).IsSwitchingLive((((CultivationLiveData)(_liveData)).ScheduleID));
					if (((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)(2), out cultivationCharacterScheduleLockData))
					{
						num = 19;
						continue;
					}
					goto IL_0077;
				case 3:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
						{
							while (true)
							{
								IL_0501:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										num2 += 1;
										break;
									default:
										if (((CultivationCharacterData)(enumerator.Current)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)))
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_04aa;
										}
										num = 2;
										continue;
									}
									goto IL_0501;
									continue;
									end_IL_04aa:
									break;
								}
								break;
							}
						}
						num = 1;
						break;
					}
					IL_0349:
					num = ((!flag) ? 16 : 10);
					continue;
					IL_0166:
					num = 18;
					continue;
					IL_0311:
					num = 14;
					continue;
					IL_0077:
					num = 6;
					continue;
					IL_0305:
					num = 3;
					continue;
				}
				break;
			}
			return num switch
			{
				0 => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 
				_ => (((CultivationScheduleComponent)(cultivationScheduleComponent)).ReachLiveCountLimit((num2)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)), 
			};
		}

		private void UpdateEnable(bool enable)
		{
			((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComImg_DisableMaskRectTransform)).gameObject)).Active(((((enable ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
		}

		public bool IsSelected()
		{
			return ((CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2)) == ((CultivationLiveData)(_liveData)).ScheduleID;
		}

		private void UpdateSelected(bool selected)
		{
			int num = 6;
			Item_ScheduleSubLiveOption item_ScheduleSubLiveOption3 = default;
			Item_ScheduleSubLiveOption item_ScheduleSubLiveOption = default;
			int num2 = default;
			while (true)
			{
				Item_ScheduleSubLiveOption item_ScheduleSubLiveOption2;
				Item_ScheduleSubLiveOption item_ScheduleSubLiveOption4;
				int num3;
				switch (num)
				{
				case 5:
					item_ScheduleSubLiveOption2 = item_ScheduleSubLiveOption3;
					if (_previewCards.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						item_ScheduleSubLiveOption3 = item_ScheduleSubLiveOption2;
						num = 2;
						break;
					}
					goto IL_01b3;
				case 2:
					item_ScheduleSubLiveOption4 = item_ScheduleSubLiveOption3;
					num3 = (((GameObject)(OwnerGameObject)).activeInHierarchy ? 1 : 0);
					goto IL_01bf;
				case 7:
					item_ScheduleSubLiveOption4 = item_ScheduleSubLiveOption3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01bf;
				default:
				{
					bool flag = ((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComImg_SelectFrameRectTransform)).gameObject)).activeInHierarchy;
					bool flag2 = ((UnityEngine.Animation)(_animation)).IsPlaying((string)("UI_Item_ScheduleSubLiveOption_Show"));
					((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComImg_SelectFrameRectTransform)).gameObject)).Active(((selected ? ((byte)1) : ((byte)0))) != 0);
					if (selected && !flag && !flag2)
					{
						num = 4;
						break;
					}
					goto IL_005b;
				}
				case 4:
					if (!_isPreparingContent)
					{
						num = 3;
						break;
					}
					goto IL_005b;
				case 1:
					item_ScheduleSubLiveOption2 = this;
					if (selected)
					{
						item_ScheduleSubLiveOption3 = item_ScheduleSubLiveOption2;
						num = 5;
						break;
					}
					goto IL_01b3;
				case 3:
					((ETTask)(((UIAnimationAdapter)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_ScheduleSubLiveOption_Pressed"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
					goto IL_005b;
				case 0:
					{
						((ETTask)(((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption)).SetPreviewExpCardListShow((((byte)num2)) != 0))).Coroutine();
						return;
					}
					IL_01bf:
					num2 = num3;
					item_ScheduleSubLiveOption = item_ScheduleSubLiveOption4;
					num = 0;
					break;
					IL_01b3:
					item_ScheduleSubLiveOption3 = item_ScheduleSubLiveOption2;
					num = 7;
					break;
					IL_005b:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<SetPreviewExpCardListShow>d__97))]
		private unsafe ETTask SetPreviewExpCardListShow(bool show)
		{
			<SetPreviewExpCardListShow>d__97 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.show = show;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateFree()
		{
			int num = 0;
			ScheduleFreePanelTween scheduleFreePanelTween6 = default;
			int num14 = default;
			int num13 = default;
			bool flag2 = default;
			int num8 = default;
			int num6 = default;
			ScheduleFreePanelTween scheduleFreePanelTween3 = default;
			ScheduleFreePanelTween scheduleFreePanelTween4 = default;
			int num10 = default;
			ScheduleFreePanelTween scheduleFreePanelTween = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				ScheduleFreePanelTween scheduleFreePanelTween5;
				int num11;
				int num12;
				ScheduleFreePanelTween scheduleFreePanelTween2;
				int num5;
				int num7;
				int num9;
				switch (num)
				{
				case 4:
				{
					ScheduleFreePanelTween scheduleFreePanelTween7 = scheduleFreePanelTween6;
					int num15 = num14;
					int num16 = num13;
					if (flag2)
					{
						num8 = num16;
						num6 = num15;
						scheduleFreePanelTween3 = scheduleFreePanelTween7;
						num = 2;
					}
					else
					{
						num8 = num16;
						num6 = num15;
						scheduleFreePanelTween3 = scheduleFreePanelTween7;
						num = 6;
					}
					break;
				}
				case 7:
					scheduleFreePanelTween5 = scheduleFreePanelTween4;
					num11 = num10;
					num12 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0117;
				case 5:
					scheduleFreePanelTween5 = scheduleFreePanelTween4;
					num11 = num10;
					num12 = (((_isPreparingContent ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0117;
				default:
					if (((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter() != null)
					{
						num = 1;
						break;
					}
					return;
				case 6:
					scheduleFreePanelTween2 = scheduleFreePanelTween3;
					num5 = num6;
					num7 = num8;
					num9 = 0;
					goto IL_014a;
				case 1:
				{
					bool flag = ((Item_ScheduleSubLiveOption)(this)).SetFreeInfo();
					flag2 = ((GameObject)(OwnerGameObject)).activeInHierarchy;
					ScheduleFreePanelTween freeTween = _freeTween;
					bool flag3 = flag;
					if (flag2)
					{
						num10 = (flag3 ? 1 : 0);
						scheduleFreePanelTween4 = freeTween;
						num = 5;
					}
					else
					{
						num10 = (flag3 ? 1 : 0);
						scheduleFreePanelTween4 = freeTween;
						num = 7;
					}
					break;
				}
				case 2:
					scheduleFreePanelTween2 = scheduleFreePanelTween3;
					num5 = num6;
					num7 = num8;
					num9 = (_isPreparingContent ? 1 : 0);
					goto IL_014a;
				case 3:
					{
						((ScheduleFreePanelTween)(scheduleFreePanelTween)).Apply((((byte)num2)) != 0, (((byte)num3)) != 0, (((byte)num4)) != 0);
						return;
					}
					IL_0117:
					num13 = num12;
					num14 = num11;
					scheduleFreePanelTween6 = scheduleFreePanelTween5;
					num = 4;
					break;
					IL_014a:
					num4 = num9;
					num3 = num7;
					num2 = num5;
					scheduleFreePanelTween = scheduleFreePanelTween2;
					num = 3;
					break;
				}
			}
		}

		private void FireSubOptionHeightChange()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}

		private bool SetFreeInfo()
		{
			int num = 4;
			int num2 = default;
			CultivationCharacterData cultivationCharacterData = default;
			CTbCharacterFavourSchedule cTbCharacterFavourSchedule = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 2:
				{
					int num5 = num2;
					((ETTask)(((Image)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComU_Free_HeadImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					cTbCharacterFavourSchedule = ((TbCharacterFavourSchedule)(((Tables)(CfgManager.tables)).TbCharacterFavourSchedule)).Get((cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP), (cfg.Cultivation.ECharacterScheduleType)(2));
					if (cTbCharacterFavourSchedule != null)
					{
						num3 = num5;
						num = 3;
					}
					else
					{
						num3 = num5;
						num = 0;
					}
					break;
				}
				default:
					cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter();
					num4 = (CultivationViewUtil.IsScheduleFreeTry((CultivationCharacterData)(cultivationCharacterData), (IScheduleDetailData)(_liveData)) ? 1 : 0);
					if (num4 != 0)
					{
						num2 = num4;
						num = 2;
						break;
					}
					goto IL_018a;
				case 0:
					num4 = num3;
					Log.Error((string)(ZString.Format((string)("[CultivationSchedule][SubLiveOption] TbCharacterFavourSchedule 未配置，IP：{0}，日程类型：{1}"), (cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP), (cfg.Cultivation.ECharacterScheduleType)(2))));
					goto IL_018a;
				case 3:
				{
					int result = num3;
					((TMP_Text)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComTxt_FreeTextMeshProUGUI)).text = (string)(Lang.GetText((((CTbCharacterFavourSchedule)(cTbCharacterFavourSchedule)).TextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					return (byte)result != 0;
				}
				case 1:
					{
						return (byte)num2 != 0;
					}
					IL_018a:
					num2 = num4;
					num = 1;
					break;
				}
			}
		}

		private void UpdatePressure()
		{
			int num = ((CultivationSnapshotComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SnapshotComp())).GetPressureBonus((IScheduleDetailData)(_liveData), (CultivationCharacterData)(((Item_ScheduleSubLiveOption)(this))._character));
			((Item_ScheduleSubLiveOption)(this)).UpdatePressureText((num));
		}

		private void OnScheduleChanged(Evt_CultivationCharacterScheduleChanged evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(evt).IsScheduleChanged((cfg.Cultivation.ECharacterScheduleType)(2)))
					{
						return;
					}
					break;
				case 0:
					((Item_ScheduleSubLiveOption)(this)).UpdateEntryState();
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				}
				num = 0;
			}
		}

		private void OnCharacterScheduleLockChanged(Evt_CultivationCharacterScheduleLockChanged evt)
		{
			((Item_ScheduleSubLiveOption)(this)).UpdateEnable(((((Item_ScheduleSubLiveOption)(this)).IsEnable() ? ((byte)1) : ((byte)0))) != 0);
			((Item_ScheduleSubLiveOption)(this)).UpdateFree();
		}

		private void OnCharacterSpecialitiesChanged(Evt_CultivationCharacterSpecialitiesChanged evt)
		{
			((Item_ScheduleSubLiveOption)(this)).UpdateSpecialitiesAndRewards();
		}

		private void OnRefreshSchedulePressuresBonus(Evt_UI_CultivationUpdateSchedulePressureBonus evt)
		{
			((Item_ScheduleSubLiveOption)(this)).UpdatePressure();
		}

		private void OnRefreshScheduleRewardBonus(Evt_UI_CultivationUpdateScheduleRewardBonus evt)
		{
			((Item_ScheduleSubLiveOption)(this)).UpdateRewardsBonus();
		}

		private void OnLiveGuestCharacterChanged(Evt_CultivationLiveGuestCharacterChanged evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_liveData == null)
					{
						return;
					}
					break;
				case 1:
					((Item_ScheduleSubLiveOption)(this)).UpdateEntryState();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OnEventClickAction>d__108))]
		protected unsafe override ETTask OnEventClickAction()
		{
			<OnEventClickAction>d__108 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
