namespace VGame.YIUI.GloryMemory
{
	public sealed class TeamBadgeView : TeamBadgeViewBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass59_0
		{
			public int idx;

			public TeamBadgeView <>4__this;

			internal void <RegisterBadgeSlotDrag>b__0(PointerEventData e)
			{
				((TeamBadgeView)(<>4__this)).OnBadgeSlotBeginDrag((idx), (PointerEventData)(e));
			}

			internal void <RegisterBadgeSlotDrag>b__1(PointerEventData e)
			{
				((TeamBadgeView)(<>4__this)).OnBadgeSlotDrag((idx), (PointerEventData)(e));
			}

			internal void <RegisterBadgeSlotDrag>b__2(PointerEventData e)
			{
				((TeamBadgeView)(<>4__this)).OnBadgeSlotEndDrag((idx), (PointerEventData)(e));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamBadgeView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBadgeView teamBadgeView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00df;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((TeamBadgeView)(teamBadgeView)).RefreshBadgeByCurrentTeam((((byte)(0))) != 0);
								flag = (byte)(1) != 0;
								break;
							}
							IL_00df:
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
		private struct <RefreshBadgeOnNewObtainedAsync>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamBadgeView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBadgeView teamBadgeView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
						{
							bool flag = ((ETTask<bool>)(eTTask)).GetResult();
							if ((UnityEngine.Object)(teamBadgeView.OwnerGameObject) == (UnityEngine.Object)(null) || !flag)
							{
								break;
							}
							num2 = 1;
							continue;
						}
						default:
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp())).NetworkComp())).RequestAndSyncGloryMemoryBriefInfo((-1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (IList<int>)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_014b;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014b;
						case 1:
							{
								((TeamBadgeView)(teamBadgeView)).RefreshBadgeByCurrentTeam((((byte)(1))) != 0);
								break;
							}
							IL_014b:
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
		private struct <RefreshUnlockConditionsAsync>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int badgeId;

			public TeamBadgeView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBadgeView teamBadgeView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 15 : 21);
					CGloryMemoryBadge cGloryMemoryBadge = default;
					ZoneGloryMemoryBadgeConditionResp zoneGloryMemoryBadgeConditionResp = default;
					string text = default;
					List<BadgeUnlockConditionData> list = default;
					BadgeUnlockConditionData badgeUnlockConditionData3 = default;
					BadgeUnlockConditionData badgeUnlockConditionData = default;
					int isSatisfied = default;
					ZoneTaskDataItemMsg zoneTaskDataItemMsg = default;
					int num4 = default;
					List<BadgeUnlockConditionData> list4 = default;
					BadgeUnlockConditionData badgeUnlockConditionData6 = default;
					BadgeUnlockConditionData badgeUnlockConditionData7 = default;
					EnumTaskStatusType enumTaskStatusType = default;
					ETTask<ZoneGloryMemoryBadgeConditionResp> eTTask2 = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						List<BadgeUnlockConditionData> list2;
						BadgeUnlockConditionData badgeUnlockConditionData4;
						BadgeUnlockConditionData badgeUnlockConditionData2;
						int num3;
						switch (num2)
						{
						case 16:
							Log.LogError((string)("[GloryMemory][UI] 勋章道具解锁文本缺失: badgeId={0}, itemTextId={1}"), (badgeId), (((CGloryMemoryBadge)(cGloryMemoryBadge)).ItemTextID));
							goto IL_0482;
						default:
							num2 = ((num == (1)) ? 18 : 5);
							continue;
						case 13:
							teamBadgeView._unlockConditionDataList.Clear();
							if (zoneGloryMemoryBadgeConditionResp != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_042a;
						case 4:
							text = Lang.GetText((((CGloryMemoryBadge)(cGloryMemoryBadge)).ItemTextID), (((byte)(0))) != 0);
							num2 = ((!string.IsNullOrEmpty(text)) ? 9 : 16);
							continue;
						case 7:
						{
							List<BadgeUnlockConditionData> list3 = list;
							BadgeUnlockConditionData badgeUnlockConditionData5 = badgeUnlockConditionData3;
							badgeUnlockConditionData.IsSatisfied = (byte)isSatisfied != 0;
							badgeUnlockConditionData5.Desc = TeamBadgeView.GetConditionDesc((ZoneTaskDataItemMsg)(zoneTaskDataItemMsg));
							badgeUnlockConditionData5.ShowCheckBox = (byte)(1) != 0;
							list3.Add(badgeUnlockConditionData5);
							num4 += 1;
							goto IL_026e;
						}
						case 10:
							list2 = list4;
							badgeUnlockConditionData4 = badgeUnlockConditionData6;
							badgeUnlockConditionData2 = badgeUnlockConditionData7;
							num3 = ((enumTaskStatusType == (EnumTaskStatusType)2) ? 1 : 0);
							goto IL_05a1;
						case 0:
							cGloryMemoryBadge = ((TbGloryMemoryBadge)(((Tables)(CfgManager.tables)).TbGloryMemoryBadge)).GetOrDefault((badgeId));
							if (cGloryMemoryBadge != null)
							{
								num2 = 20;
								continue;
							}
							goto IL_0482;
						case 8:
						{
							zoneTaskDataItemMsg = ((RepeatedField<ZoneTaskDataItemMsg>)(((ZoneGloryMemoryBadgeConditionResp)(zoneGloryMemoryBadgeConditionResp)).ConditionList))[(num4)];
							enumTaskStatusType = (EnumTaskStatusType)((ZoneTaskDataItemMsg)(zoneTaskDataItemMsg)).Status;
							List<BadgeUnlockConditionData> unlockConditionDataList = teamBadgeView._unlockConditionDataList;
							BadgeUnlockConditionData badgeUnlockConditionData8 = new BadgeUnlockConditionData();
							if (enumTaskStatusType != (EnumTaskStatusType)(1))
							{
								badgeUnlockConditionData7 = badgeUnlockConditionData8;
								badgeUnlockConditionData6 = badgeUnlockConditionData8;
								list4 = unlockConditionDataList;
								num2 = 10;
							}
							else
							{
								badgeUnlockConditionData7 = badgeUnlockConditionData8;
								badgeUnlockConditionData6 = badgeUnlockConditionData8;
								list4 = unlockConditionDataList;
								num2 = 11;
							}
							continue;
						}
						case 5:
							eTTask2 = ((ETTask<ZoneGloryMemoryBadgeConditionResp>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp())).NetworkComp())).RequestGloryMemoryBadgeCondition((badgeId)))).GetAwaiter();
							if (!((ETTask<ZoneGloryMemoryBadgeConditionResp>)(eTTask2)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_041e;
						case 14:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_026e;
						case 20:
							if (((CGloryMemoryBadge)(cGloryMemoryBadge)).ItemTextID > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 4;
								continue;
							}
							goto IL_0482;
						case 12:
							if (num4 < ((RepeatedField<ZoneTaskDataItemMsg>)(((ZoneGloryMemoryBadgeConditionResp)(zoneGloryMemoryBadgeConditionResp)).ConditionList)).Count)
							{
								num2 = 8;
								continue;
							}
							goto IL_042a;
						case 6:
							((GameObject)(((UnityEngine.Component)(((TeamBadgeViewBase)(teamBadgeView)).u_ComTxt_EmptyTextMeshProUGUI)).gameObject)).SetActive((((teamBadgeView._unlockConditionDataList.Count == 0) ? ((byte)1) : ((byte)0))) != 0);
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<BadgeUnlockConditionData>)(teamBadgeView._unlockConditionDataList), (PooledUIElementCollection<Item_Badge_UnlockCondition>)(teamBadgeView._unlockConditionItems), (Action<BadgeUnlockConditionData, Item_Badge_UnlockCondition, int>)(new Action<BadgeUnlockConditionData, Item_Badge_UnlockCondition, int>(SetUnlockConditionData)), (RectTransform)(((TeamBadgeViewBase)(teamBadgeView)).u_ComSlot_ConditionsYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0436;
						case 9:
							teamBadgeView._unlockConditionDataList.Add(new BadgeUnlockConditionData
							{
								IsSatisfied = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0),
								Desc = text,
								ShowCheckBox = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
							});
							goto IL_0482;
						case 15:
							eTTask2 = (ETTask<ZoneGloryMemoryBadgeConditionResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_041e;
						case 11:
							list2 = list4;
							badgeUnlockConditionData4 = badgeUnlockConditionData6;
							badgeUnlockConditionData2 = badgeUnlockConditionData7;
							num3 = 1;
							goto IL_05a1;
						case 19:
							if (teamBadgeView._selectedBadgeId != badgeId)
							{
								break;
							}
							num2 = 13;
							continue;
						case 17:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							zoneGloryMemoryBadgeConditionResp = ((ETTask<ZoneGloryMemoryBadgeConditionResp>)(eTTask2)).GetResult();
							if (!(UnityEngine.Object)(teamBadgeView.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 19;
								continue;
							}
							break;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 18:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0436;
						case 2:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_05a1:
							isSatisfied = num3;
							badgeUnlockConditionData = badgeUnlockConditionData2;
							badgeUnlockConditionData3 = badgeUnlockConditionData4;
							list = list2;
							num2 = 7;
							continue;
							IL_026e:
							num2 = 12;
							continue;
							IL_0436:
							num2 = 2;
							continue;
							IL_041e:
							num2 = 1;
							continue;
							IL_0482:
							num2 = 6;
							continue;
							IL_042a:
							num2 = 0;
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
		private struct <RequestBadgeEditAsync>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamBadgeView <>4__this;

			public bool equipped;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBadgeView teamBadgeView = <>4__this;
				try
				{
					int num2;
					if (num != 0)
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								goto end_IL_0034;
							}
							teamBadgeView._newDisplayBadgeIdList.Clear();
							if (equipped)
							{
								num2 = 1;
								continue;
							}
							goto IL_0247;
							continue;
							end_IL_0034:
							break;
						}
						List<int>.Enumerator enumerator = teamBadgeView._displayBadgeIdList.GetEnumerator();
						try
						{
							int current = default;
							while (true)
							{
								IL_00ac:
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_008c;
										}
										num2 = 2;
										continue;
									case 1:
										teamBadgeView._newDisplayBadgeIdList.Add(current);
										break;
									default:
										current = enumerator.Current;
										if (current != teamBadgeView._selectedBadgeId)
										{
											num2 = 1;
											continue;
										}
										break;
									}
									goto IL_00ac;
									continue;
									end_IL_008c:
									break;
								}
								break;
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_0126;
									}
									break;
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_0126:
								num2 = 0;
							}
						}
						goto IL_0175;
					}
					num2 = 3;
					goto IL_0140;
					IL_0175:
					num2 = 6;
					goto IL_0140;
					IL_0140:
					List<int> list2 = default;
					TeamBadgeView teamBadgeView3 = default;
					ETTask<bool> eTTask = default;
					TeamBadgeView teamBadgeView4 = default;
					List<int> list3 = default;
					object obj = default;
					while (true)
					{
						TeamBadgeView teamBadgeView2;
						List<int> list;
						string text;
						switch (num2)
						{
						case 6:
						{
							List<int> newDisplayBadgeIdList = teamBadgeView._newDisplayBadgeIdList;
							if (!equipped)
							{
								list2 = newDisplayBadgeIdList;
								teamBadgeView3 = teamBadgeView;
								num2 = 7;
							}
							else
							{
								list2 = newDisplayBadgeIdList;
								teamBadgeView3 = teamBadgeView;
								num2 = 0;
							}
							continue;
						}
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0195;
						case 7:
							teamBadgeView2 = teamBadgeView3;
							list = list2;
							text = "装备勋章失败";
							goto IL_02a6;
						case 5:
							eTTask = ((ETTask<bool>)(((TeamBadgeView)(teamBadgeView4)).RequestBadgeEditAsync((List<int>)(list3), (string)(obj), (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0195;
						default:
							teamBadgeView._newDisplayBadgeIdList.AddRange(teamBadgeView._displayBadgeIdList);
							teamBadgeView._newDisplayBadgeIdList.Add(teamBadgeView._selectedBadgeId);
							break;
						case 0:
							teamBadgeView2 = teamBadgeView3;
							list = list2;
							text = "取消装备失败";
							goto IL_02a6;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								goto end_IL_0140;
							}
							IL_02a6:
							obj = text;
							list3 = list;
							teamBadgeView4 = teamBadgeView2;
							num2 = 5;
							continue;
							IL_0195:
							num2 = 4;
							continue;
						}
						goto IL_0175;
						continue;
						end_IL_0140:
						break;
					}
					goto end_IL_002b;
					IL_0247:
					num2 = 1;
					goto IL_0140;
					end_IL_002b:;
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
		private struct <RequestBadgeEditAsync>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamBadgeView <>4__this;

			public List<int> newDisplayList;

			public string failTip;

			public bool refreshOnSuccess;

			private GloryMemoryComponent <gloryMemory>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBadgeView teamBadgeView = <>4__this;
				bool flag;
				try
				{
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)(1))
							{
								goto IL_006f;
							}
							break;
						case 0:
							teamBadgeView._badgeEditRequesting = (byte)(1) != 0;
							break;
						}
						break;
						IL_006f:
						num2 = 0;
					}
					try
					{
						num2 = ((num == 0) ? 4 : 1);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = ((num == (1)) ? 6 : 7);
								continue;
							case 12:
								num2 = ((!(UnityEngine.Object)(teamBadgeView.OwnerGameObject) == (UnityEngine.Object)(null)) ? 2 : 8);
								continue;
							case 6:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01f2;
							case 3:
								num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 12 : 14);
								continue;
							case 0:
							{
								string text = failTip;
								int num5 = ExprUtility.Multiply((-1691519837), (0));
								int num6 = ExprUtility.Multiply((-1691519837), (0));
								TraceRt.ViewEnter((301667003));
								UIHelper.ShowTips((string)(text), (TipsMode)(num5), (num6));
								TraceRt.ViewExit();
								flag = (byte)(0) != 0;
								break;
							}
							case 10:
								num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 11 : 0);
								continue;
							case 13:
								((TeamBadgeView)(teamBadgeView)).RefreshBadgeByCurrentTeam((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								goto IL_012a;
							case 2:
								if (refreshOnSuccess)
								{
									num2 = 13;
									continue;
								}
								goto IL_012a;
							case 7:
								<gloryMemory>5__2 = ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();
								eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(<gloryMemory>5__2)).NetworkComp())).RequestGloryMemoryBadgeEdit((teamBadgeView._teamId), (IList<int>)(newDisplayList)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_032c;
							case 15:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 5:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 8:
								flag = (byte)(0) != 0;
								break;
							case 4:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_032c;
							case 11:
								eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(<gloryMemory>5__2)).NetworkComp())).RequestAndSyncGloryMemoryBriefInfo((-1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (IList<int>)(null)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 15;
									continue;
								}
								goto IL_01f2;
							case 14:
							{
								int num3 = ExprUtility.Multiply((-1691519837), (0));
								int num4 = 0;
								TraceRt.ViewEnter((ExprUtility.Xor((1436608650), (1100158411))));
								UIHelper.ShowTips((string)("请求荣耀回忆数据失败"), (TipsMode)(num3), (num4));
								TraceRt.ViewExit();
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							case 9:
								{
									flag = (byte)(1) != 0;
									break;
								}
								IL_032c:
								num2 = 10;
								continue;
								IL_012a:
								num2 = 9;
								continue;
								IL_01f2:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_049e;
								}
								break;
							case 0:
								teamBadgeView._badgeEditRequesting = (byte)(0) != 0;
								break;
							}
							break;
							IL_049e:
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
		private struct <RequestBadgeSortEditAsync>d__75 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamBadgeView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBadgeView teamBadgeView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014a;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							teamBadgeView._newDisplayBadgeIdList.Clear();
							teamBadgeView._newDisplayBadgeIdList.AddRange(teamBadgeView._displayBadgeIdList);
							eTTask = ((ETTask<bool>)(((TeamBadgeView)(teamBadgeView)).RequestBadgeEditAsync((List<int>)(teamBadgeView._newDisplayBadgeIdList), (string)("调整勋章次序失败"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_014a;
						case 0:
							if ((UnityEngine.Object)(teamBadgeView.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 3;
							continue;
						case 5:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 0;
								continue;
							}
							break;
						case 3:
							{
								((TeamBadgeView)(teamBadgeView)).RefreshBadgeByCurrentTeam((((byte)(0))) != 0);
								break;
							}
							IL_014a:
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

		private const int BadgeFullTextID = 300895;

		private readonly List<TeamBadgeCellData> _badgeCellDataList = new List<TeamBadgeCellData>();

		private readonly List<TeamBadgeCellData> _equippedBadgeCellList = new List<TeamBadgeCellData>();

		private readonly List<TeamBadgeCellData> _notEquippedBadgeCellList = new List<TeamBadgeCellData>();

		private readonly HashSet<int> _ownedBadgeIds = new HashSet<int>();

		private readonly HashSet<int> _displayBadgeIds = new HashSet<int>();

		private readonly List<int> _displayBadgeIdList = new List<int>();

		private readonly List<int> _newDisplayBadgeIdList = new List<int>();

		private YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell> _badgeLoopScroll;

		private int _selectedBadgeId = -1;

		private int _teamId = -1;

		private bool _badgeEditRequesting;

		private PooledUIElementCollection<Item_Badge_UnlockCondition> _unlockConditionItems;

		private readonly List<BadgeUnlockConditionData> _unlockConditionDataList = new List<BadgeUnlockConditionData>();

		private int _pendingRedPointBadgeId = -1;

		private const int InvalidSlotIndex = -1;

		private const int BadgeSlotCount = 6;

		private const float SqueezeFlipDuration = 0.25f;

		private const float GhostFlyDuration = 0.25f;

		private const float GhostScale = 1.1f;

		private int _badgeDragSourceIndex = -1;

		private int _badgeDragBadgeId = -1;

		private int _badgeDragInsertIndex = -1;

		private readonly RectTransform[] _badgeSlotRects = new RectTransform[6];

		private readonly Vector3[] _badgeSlotOriginalLocalPositions = new Vector3[6];

		private readonly int[] _currentLayout = new int[6];

		private readonly int[] _previewLayout = new int[6];

		private readonly int[] _oldLayoutSnapshot = new int[6];

		private List<Item_TeamBadge> _teamBadgeList => ((TeamBadgeViewBase)(this)).Item_TeamBadgeList;

		protected override void Initialize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 >= ((TeamBadgeView)(this))._teamBadgeList.Count) ? 2 : 1);
					break;
				case 1:
					((TeamBadgeView)(this))._teamBadgeList[num2].OnBadgeRevoke = OnBadgeRevokeClicked;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007e;
				default:
					_badgeLoopScroll = new YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell>(((TeamBadgeViewBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect, BadgeCellRenderer);
					((YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell>)(_badgeLoopScroll)).SetOnClickInfo((string)("u_EventSelect"), (YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell>.OnClickItemEvent)(new YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell>.OnClickItemEvent(OnBadgeCellClicked)));
					((YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell>)(_badgeLoopScroll)).ChangeMaxClickCount((1), (((byte)(1))) != 0);
					((YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell>)(_badgeLoopScroll)).ChangeRepetitionCancel((((byte)(0))) != 0);
					_unlockConditionItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Badge_UnlockCondition>((UIBase)(this));
					((Btn_Common_Big)(((TeamBadgeViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnEquipBtnClicked)));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_007e;
				case 2:
					{
						((TeamBadgeView)(this)).RegisterBadgeSlotDrag();
						((TeamBadgeView)(this)).BuildBadgeSlotRects();
						RectTransform ownerRectTransform = ((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_Dragging.OwnerRectTransform;
						((Transform)(ownerRectTransform)).SetParent((Transform)(OwnerRectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((Transform)(ownerRectTransform)).SetAsLastSibling();
						((UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_Dragging)).SetActive((((byte)(0))) != 0);
						RedPointComponent redPointComponent = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
						System.Action action = OnBadgeRedPointChanged;
						int[] array = new int[1];
						array[ExprUtility.Multiply((-1691519837), (0))] = ExprUtility.Xor((1470916642), (1470916667));
						((RedPointComponent)(redPointComponent)).SubscribeRedPointChange((System.Action)(action), (array));
						return;
					}
					IL_007e:
					num = 3;
					break;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_GloryMemoryTeamChanged>)(new Action<Evt_GloryMemoryTeamChanged>(OnTeamChanged)), (((byte)(0))) != 0);
					goto case 0;
				case 2:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 3;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_GloryMemoryTeamChanged>)(new Action<Evt_GloryMemoryTeamChanged>(OnTeamChanged)));
					goto case 3;
				case 3:
					num = 1;
					continue;
				case 1:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 3;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		protected override void OnDestroy()
		{
			((Btn_Common_Big)(((TeamBadgeViewBase)(this)).u_UIBtn_Common_Big)).RemoveAllBtnActions();
			((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).UnSubscribeRedPointChange((System.Action)(new System.Action(OnBadgeRedPointChanged)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__22))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnBadgeCellClicked(int index, TeamBadgeCellData data, Item_BadgeCell item, bool select)
		{
			if (item == null || data == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Item_BadgeCell)(item)).SetSelected(((select ? ((byte)1) : ((byte)0))) != 0);
					if (!select)
					{
						return;
					}
					break;
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-440005752), (-439997305))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = ZString.Concat((string)("GloryMemoryFirstBadgeCell"), (data.BadgeId))
					}));
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "GloryMemoryFirstBadgeCell"
					}));
					((TeamBadgeView)(this)).ConsumePendingBadgeRedPoint((data.BadgeId));
					_selectedBadgeId = data.BadgeId;
					((TeamBadgeView)(this)).RefreshSelectedBadgeDetail((data.BadgeId));
					((TeamBadgeView)(this)).RefreshEquipBtnState();
					return;
				}
				num = 1;
			}
		}

		private void OnTeamChanged(Evt_GloryMemoryTeamChanged evt)
		{
			((TeamBadgeView)(this)).RefreshBadgeByCurrentTeam((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private unsafe void OnBadgeRedPointChanged()
		{
			int num = 1;
			HashSet<int> hashSet = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				default:
					if (!_badgeEditRequesting)
					{
						num = 0;
						break;
					}
					return;
				case 2:
					if (!((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					hashSet = ((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).GetSysList((25));
					if (hashSet != null)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					if (((HashSet<int>)(hashSet)).Count != 0)
					{
						num = 5;
						break;
					}
					return;
				case 5:
				{
					bool flag = (byte)(0) != 0;
					HashSet<int>.Enumerator enumerator = hashSet.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0114:
							num = 5;
							while (true)
							{
								switch (num)
								{
								case 5:
									if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										goto end_IL_00ef;
									}
									num = 1;
									continue;
								case 6:
									if (num2 < _badgeCellDataList.Count)
									{
										num = 3;
										continue;
									}
									goto IL_0163;
								case 4:
									num2 = 0;
									goto IL_01d9;
								default:
									num3 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
									if (!((HashSet<int>)(_ownedBadgeIds)).Contains((num3)))
									{
										num = 4;
										continue;
									}
									break;
								case 3:
									num = ((_badgeCellDataList[num2].BadgeId == num3) ? 2 : 0);
									continue;
								case 2:
									flag = (byte)(1) != 0;
									goto IL_0163;
								case 0:
									{
										num2 += ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_01d9;
									}
									IL_0163:
									if (!flag)
									{
										break;
									}
									goto end_IL_00ef;
									IL_01d9:
									num = 6;
									continue;
								}
								goto IL_0114;
								continue;
								end_IL_00ef:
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
					if (flag)
					{
						switch (0)
						{
						}
						((ETTask)(((TeamBadgeView)(this)).RefreshBadgeOnNewObtainedAsync())).Coroutine();
					}
					return;
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshBadgeOnNewObtainedAsync>d__26))]
		private unsafe ETTask RefreshBadgeOnNewObtainedAsync()
		{
			<RefreshBadgeOnNewObtainedAsync>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int num = 1;
			Item_BadgeCell item_BadgeCell = default;
			object obj2 = default;
			YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell> yIUILoopScroll = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					evt.Result = item_BadgeCell.OwnerRectTransform;
					return;
				case 3:
					obj = null;
					goto IL_00ee;
				case 5:
					if (evt.Type != (EGuideSpecialTargetType)(5805))
					{
						return;
					}
					num = 4;
					break;
				case 6:
					item_BadgeCell = (Item_BadgeCell)obj2;
					if (item_BadgeCell != null)
					{
						num = 2;
						break;
					}
					return;
				case 4:
				{
					YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell> badgeLoopScroll = _badgeLoopScroll;
					if (badgeLoopScroll == null)
					{
						yIUILoopScroll = badgeLoopScroll;
						num = 3;
					}
					else
					{
						yIUILoopScroll = badgeLoopScroll;
						num = 0;
					}
					break;
				}
				default:
					if (!(UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 0:
					{
						obj = ((YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell>)(yIUILoopScroll)).GetItemByIndex((0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto IL_00ee;
					}
					IL_00ee:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		private void OnBadgeRevokeClicked(int badgeId)
		{
			int num = 1;
			int current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_badgeEditRequesting)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					if (badgeId < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					break;
				case 4:
					if (_badgeDragSourceIndex == -1)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					if (!((HashSet<int>)(_displayBadgeIds)).Contains((badgeId)))
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					_newDisplayBadgeIdList.Clear();
					List<int>.Enumerator enumerator = _displayBadgeIdList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00d1:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_00b3;
								case 1:
									_newDisplayBadgeIdList.Add(current);
									break;
								default:
									current = enumerator.Current;
									if (current != badgeId)
									{
										num = 1;
										continue;
									}
									break;
								}
								goto IL_00d1;
								continue;
								end_IL_00b3:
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
					((ETTask<bool>)(((TeamBadgeView)(this)).RequestBadgeEditAsync((List<int>)(_newDisplayBadgeIdList), (string)("取消装备失败"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				}
				}
			}
		}

		public void SetData(GloryMemoryTeamBriefData data, bool keepSelection = false)
		{
			if (data == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_teamId = data.TeamId;
					((HashSet<int>)(_ownedBadgeIds)).Clear();
					if (data.BadgeOwnedList != null)
					{
						goto IL_0019;
					}
					break;
				case 1:
				{
					List<int>.Enumerator enumerator = data.BadgeOwnedList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ac:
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
									goto end_IL_006b;
								}
								int current = enumerator.Current;
								((HashSet<int>)(_ownedBadgeIds)).Add((current));
								goto IL_00ac;
								continue;
								end_IL_006b:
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
					break;
				}
				}
				break;
				IL_0019:
				num = 1;
			}
			num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((HashSet<int>)(_displayBadgeIds)).Clear();
					_displayBadgeIdList.Clear();
					if (data.BadgeDisplayList != null)
					{
						goto IL_011c;
					}
					break;
				case 1:
				{
					List<int>.Enumerator enumerator = data.BadgeDisplayList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_015b:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0140;
									}
									num = 1;
									continue;
								}
								int current2 = enumerator.Current;
								((HashSet<int>)(_displayBadgeIds)).Add((current2));
								_displayBadgeIdList.Add(current2);
								goto IL_015b;
								continue;
								end_IL_0140:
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
					break;
				}
				}
				break;
				IL_011c:
				num = 1;
			}
			switch (0)
			{
			}
			((TeamBadgeView)(this)).RefreshEquippedBadgeSlots((List<int>)(data.BadgeDisplayList));
			((TeamBadgeView)(this)).BuildBadgeCellDataList((data.TeamId), (List<int>)(data.BadgeDisplayList));
			((TeamBadgeView)(this)).RefreshBadgeListAndSelectFirst(((keepSelection ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OnEquipBtnClicked()
		{
			bool flag = default;
						goto __obf_state_600_default;
			__obf_state_600_default:
				if (!_badgeEditRequesting)
				{
					goto __obf_state_600_4;
				}
				return;
			__obf_state_600_4:
				if (_selectedBadgeId >= 0)
				{
					goto __obf_state_600_2;
				}
				return;
			__obf_state_600_5:
				flag = ((HashSet<int>)(_displayBadgeIds)).Contains((_selectedBadgeId));
				if (!flag)
				{
					goto __obf_state_600_3;
				}
				goto IL_0047;
			__obf_state_600_1:
				{
					string text2 = Lang.GetText((300889), (((byte)(0))) != 0);
					int num4 = 0;
					int num5 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((119453489));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_600_8:
				{
					string text = Lang.GetText((300895), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((336966337));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_600_3:
				if (!((HashSet<int>)(_ownedBadgeIds)).Contains((_selectedBadgeId)))
				{
					goto __obf_state_600_1;
				}
				goto IL_0047;
			__obf_state_600_2:
				if (_teamId >= 0)
				{
					goto __obf_state_600_5;
				}
				return;
			__obf_state_600_7:
				if (((HashSet<int>)(_displayBadgeIds)).Count >= ((TeamBadgeView)(this))._teamBadgeList.Count)
				{
					goto __obf_state_600_8;
				}
				goto IL_017f;
			__obf_state_600_6:
				{
					((TeamBadgeView)(this)).ConsumePendingBadgeRedPoint((-1));
					((ETTask)(((TeamBadgeView)(this)).RequestBadgeEditAsync(((flag ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					return;
				}
			IL_0047:
				if (!flag)
				{
					goto __obf_state_600_7;
				}
				goto IL_017f;
			IL_017f:
				goto __obf_state_600_6;


		}

		private void ConsumePendingBadgeRedPoint(int handledBadgeId)
		{
			int pendingRedPointBadgeId = default;
			RedPointComponent redPointComponent = default;
						goto __obf_state_601_default;
			__obf_state_601_default:
				pendingRedPointBadgeId = _pendingRedPointBadgeId;
				_pendingRedPointBadgeId = -1;
				if (pendingRedPointBadgeId >= 0)
				{
					goto __obf_state_601_3;
				}
				return;
			__obf_state_601_0:
				redPointComponent = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
				if (((RedPointComponent)(redPointComponent)).HasSys((25), (pendingRedPointBadgeId)))
				{
					goto __obf_state_601_2;
				}
				return;
			__obf_state_601_3:
				if (pendingRedPointBadgeId == handledBadgeId)
				{
					return;
				}
				goto __obf_state_601_0;
			__obf_state_601_2:
				{
					((RedPointComponent)(redPointComponent)).RemoveSysList((25), (IList<int>)(new List<int> { pendingRedPointBadgeId }));
					Scene clientScene = YIUIComponent.ClientScene;
					List<ZoneCultivateRedPointClearItem> list = new List<ZoneCultivateRedPointClearItem>();
					ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = new ZoneCultivateRedPointClearItem();
					((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedPointId = (25);
					((RepeatedField<int>)(((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedSysList)).Add((pendingRedPointBadgeId));
					list.Add(zoneCultivateRedPointClearItem);
					((ETTask<ZoneCultivateRedPointClearResp>)(RedPointNetworkUtil.RequestCultivateRedPointClear((Scene)(clientScene), (IList<ZoneCultivateRedPointClearItem>)(list)))).Coroutine();
					return;
				}


		}

		[AsyncStateMachine(typeof(<RequestBadgeEditAsync>d__32))]
		private unsafe ETTask RequestBadgeEditAsync(bool equipped)
		{
			<RequestBadgeEditAsync>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.equipped = equipped;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestBadgeEditAsync>d__33))]
		private unsafe ETTask<bool> RequestBadgeEditAsync(List<int> newDisplayList, string failTip, bool refreshOnSuccess = true)
		{
			<RequestBadgeEditAsync>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.newDisplayList = newDisplayList;
			obj.failTip = failTip;
			obj.refreshOnSuccess = refreshOnSuccess;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshBadgeByCurrentTeam(bool keepSelection = false)
		{
			int num = 3;
			TeamBadgeView teamBadgeView3 = default;
			GloryMemoryComponent gloryMemoryComponent = default;
			YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent = default;
			TeamBadgeView teamBadgeView = default;
			object obj = default;
			while (true)
			{
				TeamBadgeView teamBadgeView2;
				object obj2;
				switch (num)
				{
				case 2:
					teamBadgeView2 = teamBadgeView3;
					obj2 = ((GloryMemoryComponent)(gloryMemoryComponent)).GetTeamBriefDataById((yIUI_GloryMemoryComponent.CurrentTeamId));
					goto IL_0076;
				case 1:
					teamBadgeView2 = teamBadgeView3;
					obj2 = null;
					goto IL_0076;
				case 0:
					{
						((TeamBadgeView)(teamBadgeView)).SetData((GloryMemoryTeamBriefData)(obj), ((keepSelection ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0076:
					obj = obj2;
					teamBadgeView = teamBadgeView2;
					num = 0;
					continue;
				}
				yIUI_GloryMemoryComponent = ((Entity)(YIUIComponent.Instance)).GetComponent<YIUI_GloryMemoryComponent>();
				gloryMemoryComponent = ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();
				if (gloryMemoryComponent == null)
				{
					teamBadgeView3 = this;
					num = 1;
				}
				else
				{
					teamBadgeView3 = this;
					num = 2;
				}
			}
		}

		private void RefreshBadgeListAndSelectFirst(bool keepSelection = false)
		{
			int num = 15;
			int num4 = default;
			int num2 = default;
			TeamBadgeView teamBadgeView6 = default;
			int selectedBadgeId = default;
			TeamBadgeView teamBadgeView3 = default;
			TeamBadgeView teamBadgeView5 = default;
			TeamBadgeView teamBadgeView = default;
			int pendingRedPointBadgeId = default;
			while (true)
			{
				TeamBadgeView teamBadgeView2;
				int num3;
				TeamBadgeView teamBadgeView7;
				int num5;
				TeamBadgeView teamBadgeView4;
				switch (num)
				{
				case 10:
					num4 = num2;
					goto IL_0065;
				case 13:
					teamBadgeView6._selectedBadgeId = selectedBadgeId;
					if (_selectedBadgeId >= 0)
					{
						num = 14;
						break;
					}
					goto IL_0256;
				case 8:
					((YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell>)(_badgeLoopScroll)).SetDataRefresh((IList<TeamBadgeCellData>)(_badgeCellDataList), (num4));
					((ETTask)(((YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell>)(_badgeLoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).Coroutine();
					if (_badgeCellDataList.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						teamBadgeView3 = this;
						num = 17;
					}
					else
					{
						teamBadgeView3 = this;
						num = 16;
					}
					break;
				case 3:
					_selectedBadgeId = -1;
					_pendingRedPointBadgeId = -1;
					((YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell>)(_badgeLoopScroll)).SetDataRefresh((IList<TeamBadgeCellData>)(_badgeCellDataList));
					((TeamBadgeView)(this)).RefreshSelectedBadgeDetail((_selectedBadgeId));
					((TeamBadgeView)(this)).RefreshEquipBtnState();
					return;
				case 7:
					num2 += 1;
					goto IL_0276;
				case 17:
					teamBadgeView2 = teamBadgeView3;
					num3 = -1;
					goto IL_0349;
				case 16:
					teamBadgeView2 = teamBadgeView3;
					num3 = _badgeCellDataList[num4].BadgeId;
					goto IL_0349;
				case 0:
					num = ((_badgeCellDataList[num2].BadgeId == _selectedBadgeId) ? 10 : 7);
					break;
				case 14:
					((TeamBadgeView)(this)).RefreshSelectedBadgeDetail((_selectedBadgeId));
					goto IL_0256;
				case 6:
					((YIUILoopScroll<TeamBadgeCellData, Item_BadgeCell>)(_badgeLoopScroll)).ClearSelect((((byte)(1))) != 0);
					num4 = 0;
					if (keepSelection)
					{
						num = 18;
						break;
					}
					goto IL_0065;
				case 9:
					teamBadgeView7 = teamBadgeView5;
					num5 = _selectedBadgeId;
					goto IL_038c;
				case 12:
					teamBadgeView4 = this;
					if (!keepSelection)
					{
						teamBadgeView5 = teamBadgeView4;
						num = 2;
						break;
					}
					goto IL_0372;
				case 5:
					num2 = 0;
					goto IL_0276;
				case 11:
					teamBadgeView7 = teamBadgeView5;
					num5 = -1;
					goto IL_038c;
				default:
					num = ((_badgeCellDataList.Count == 0) ? 3 : 6);
					break;
				case 18:
					if (_selectedBadgeId >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					goto IL_0065;
				case 2:
					teamBadgeView4 = teamBadgeView5;
					if (_selectedBadgeId >= 0)
					{
						teamBadgeView5 = teamBadgeView4;
						num = 1;
						break;
					}
					goto IL_0372;
				case 1:
					teamBadgeView4 = teamBadgeView5;
					if (!((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).HasSys((25), (_selectedBadgeId)))
					{
						goto IL_0372;
					}
					teamBadgeView5 = teamBadgeView4;
					num = 9;
					break;
				case 4:
					if (num2 < _badgeCellDataList.Count)
					{
						num = 0;
						break;
					}
					goto IL_0065;
				case 19:
					{
						teamBadgeView._pendingRedPointBadgeId = pendingRedPointBadgeId;
						((TeamBadgeView)(this)).RefreshEquipBtnState();
						return;
					}
					IL_0349:
					selectedBadgeId = num3;
					teamBadgeView6 = teamBadgeView2;
					num = 13;
					break;
					IL_0276:
					num = 4;
					break;
					IL_0256:
					num = 12;
					break;
					IL_0372:
					teamBadgeView5 = teamBadgeView4;
					num = 11;
					break;
					IL_038c:
					pendingRedPointBadgeId = num5;
					teamBadgeView = teamBadgeView7;
					num = 19;
					break;
					IL_0065:
					num = 8;
					break;
				}
			}
		}

		private void RefreshSelectedBadgeDetail(int badgeId)
		{
			int num = 0;
			CGloryMemoryBadge cGloryMemoryBadge = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 7:
					num3 = (((((HashSet<int>)(_ownedBadgeIds)).Contains((_selectedBadgeId)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_01bb;
				case 2:
					((GameObject)(((UnityEngine.Component)(((TeamBadgeViewBase)(this)).u_ComPanel_ContentRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 6:
					num3 = 1;
					goto IL_01bb;
				case 3:
					Log.LogError((string)("[GloryMemory][UI] 勋章配置不存在: badgeId={0}"), (badgeId));
					return;
				case 4:
					((GameObject)(((UnityEngine.Component)(((TeamBadgeViewBase)(this)).u_ComPanel_ContentRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					cGloryMemoryBadge = ((TbGloryMemoryBadge)(((Tables)(CfgManager.tables)).TbGloryMemoryBadge)).GetOrDefault((badgeId));
					num = ((_selectedBadgeId >= ExprUtility.Multiply((-1691519837), (0))) ? 7 : 6);
					break;
				case 5:
				{
					bool flag = (byte)num2 != 0;
					((GameObject)(((UnityEngine.Component)(((TeamBadgeViewBase)(this)).u_ComImg_LockRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = ((cGloryMemoryBadge == null) ? 3 : 1);
					break;
				}
				default:
					num = ((badgeId < ExprUtility.Multiply((-1691519837), (0))) ? 2 : 4);
					break;
				case 1:
					{
						((TMP_Text)(((TeamBadgeViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(((CGloryMemoryBadge)(cGloryMemoryBadge)).Name);
						((TMP_Text)(((TeamBadgeViewBase)(this)).u_ComTxt_DescTextMeshProUGUI)).text = (string)(((CGloryMemoryBadge)(cGloryMemoryBadge)).Desc);
						((ETTask)(((TeamBadgeView)(this)).RefreshUnlockConditionsAsync((badgeId)))).Coroutine();
						return;
					}
					IL_01bb:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshUnlockConditionsAsync>d__37))]
		private unsafe ETTask RefreshUnlockConditionsAsync(int badgeId)
		{
			<RefreshUnlockConditionsAsync>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.badgeId = badgeId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SetUnlockConditionData(BadgeUnlockConditionData data, Item_Badge_UnlockCondition item, int index)
		{
			((Item_Badge_UnlockCondition)(item)).SetData(((data.IsSatisfied ? ((byte)1) : ((byte)0))) != 0, (string)(data.Desc), ((data.ShowCheckBox ? ((byte)1) : ((byte)0))) != 0);
		}

		private static string GetConditionDesc(ZoneTaskDataItemMsg condition)
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = TeamBadgeView.GetTaskDescription((Cfg.Taskconf.CTaskData)(((ZoneTaskDataItemMsg)(condition)).TaskCfgData));
					if (((ZoneTaskDataItemMsg)(condition)).MaxProgress <= 0)
					{
						return text;
					}
					break;
				case 1:
					return ZString.Concat((string)(text), (string)(" "), (((ZoneTaskDataItemMsg)(condition)).Progress), (string)("/"), (((ZoneTaskDataItemMsg)(condition)).MaxProgress));
				}
				num = 1;
			}
		}

		private static string GetTaskDescription(Cfg.Taskconf.CTaskData taskCfg)
		{
			if (taskCfg != null)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						string text = Lang.GetText((((Cfg.Taskconf.CTaskData)(taskCfg)).TextDescriptionID), (((byte)(0))) != 0);
						if (!string.IsNullOrEmpty(text))
						{
							return text;
						}
						return "TextDescription尚未配置";
					}
					}
					if (((Cfg.Taskconf.CTaskData)(taskCfg)).TextDescriptionID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					break;
				}
			}
			return "TextDescription尚未配置";
		}

		private void RefreshEquipBtnState()
		{
			int num = 0;
			Btn_Common_Big btn_Common_Big3 = default;
			int num4 = default;
			Btn_Common_Big btn_Common_Big = default;
			int num2 = default;
			while (true)
			{
				int num3;
				Btn_Common_Big btn_Common_Big4;
				int num5;
				switch (num)
				{
				case 8:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_019d;
				case 5:
					btn_Common_Big4 = btn_Common_Big3;
					num5 = 2;
					goto IL_01c1;
				case 10:
					if (((HashSet<int>)(_ownedBadgeIds)).Contains((_selectedBadgeId)))
					{
						num = 4;
						break;
					}
					goto IL_0192;
				case 6:
					btn_Common_Big4 = btn_Common_Big3;
					num5 = 0;
					goto IL_01c1;
				case 3:
					if (((HashSet<int>)(_displayBadgeIds)).Contains((_selectedBadgeId)))
					{
						num = 1;
						break;
					}
					goto IL_00fe;
				case 2:
					if (_selectedBadgeId >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 10;
						break;
					}
					goto IL_0192;
				default:
					if (_selectedBadgeId >= 0)
					{
						num = 3;
						break;
					}
					goto IL_00fe;
				case 1:
					((Btn_Common_Big)(((TeamBadgeViewBase)(this)).u_UIBtn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(0));
					((Btn_Common_Big)(((TeamBadgeViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)("取消装备"));
					return;
				case 9:
				{
					bool flag = (byte)num4 != 0;
					Btn_Common_Big btn_Common_Big2 = ((TeamBadgeViewBase)(this)).u_UIBtn_Common_Big;
					if (!flag)
					{
						btn_Common_Big3 = btn_Common_Big2;
						num = 5;
					}
					else
					{
						btn_Common_Big3 = btn_Common_Big2;
						num = 6;
					}
					break;
				}
				case 4:
					num3 = ((((HashSet<int>)(_displayBadgeIds)).Count < ((TeamBadgeView)(this))._teamBadgeList.Count) ? 1 : 0);
					goto IL_019d;
				case 7:
					{
						((Btn_Common_Big)(btn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(num2));
						((Btn_Common_Big)(((TeamBadgeViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)("装备"));
						return;
					}
					IL_019d:
					num4 = num3;
					num = 9;
					break;
					IL_0192:
					num = 8;
					break;
					IL_01c1:
					num2 = num5;
					btn_Common_Big = btn_Common_Big4;
					num = 7;
					break;
					IL_00fe:
					num = 2;
					break;
				}
			}
		}

		private void RefreshEquippedBadgeSlots(List<int> displayList)
		{
			int num = 6;
			int num3 = default;
			int num6 = default;
			int num7 = default;
			int num5 = default;
			while (true)
			{
				int num8;
				int num2;
				switch (num)
				{
				case 4:
					if (num3 >= ((TeamBadgeView)(this))._teamBadgeList.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0125;
				default:
					((TeamBadgeView)(this)).ResetBadgeDragState();
					if (displayList != null)
					{
						num8 = displayList.Count;
						goto IL_0125;
					}
					num = 3;
					continue;
				case 0:
					if (num3 < num6)
					{
						num = 1;
						continue;
					}
					num2 = -1;
					break;
				case 2:
					num6 = num7;
					num3 = 0;
					goto IL_008c;
				case 5:
				{
					int num4 = num5;
					_currentLayout[num3] = num4;
					((Item_TeamBadge)(((TeamBadgeView)(this))._teamBadgeList[num3])).SetData((num4), (((byte)(0))) != 0, (((byte)(1))) != 0);
					num3 += 1;
					goto IL_008c;
				}
				case 1:
					{
						num2 = displayList[num3];
						break;
					}
					IL_008c:
					num = 4;
					continue;
					IL_0125:
					num7 = num8;
					num = 2;
					continue;
				}
				num5 = num2;
				num = 5;
			}
		}

		private void BuildBadgeCellDataList(int teamId, List<int> displayList)
		{
			int num = 0;
			int current = default;
			CGloryMemoryBadge cGloryMemoryBadge = default;
			while (true)
			{
				switch (num)
				{
				default:
					_badgeCellDataList.Clear();
					_equippedBadgeCellList.Clear();
					_notEquippedBadgeCellList.Clear();
					if (displayList != null)
					{
						goto IL_0021;
					}
					break;
				case 1:
				{
					List<int>.Enumerator enumerator = displayList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00d2:
							num = 3;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									cGloryMemoryBadge = ((TbGloryMemoryBadge)(((Tables)(CfgManager.tables)).TbGloryMemoryBadge)).GetOrDefault((current));
									if (cGloryMemoryBadge != null)
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0066;
								case 0:
									_equippedBadgeCellList.Add(new TeamBadgeCellData
									{
										TeamId = (int)((CGloryMemoryBadge)(cGloryMemoryBadge)).TeamID,
										BadgeId = current
									});
									break;
								case 2:
									if (((CGloryMemoryBadge)(cGloryMemoryBadge)).TeamID == (cfg.TeamName.TeamID)teamId)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_00d2;
								continue;
								end_IL_0066:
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
					break;
				}
				}
				break;
				IL_0021:
				num = 1;
			}
			switch (0)
			{
			}
			List<CGloryMemoryBadge>.Enumerator enumerator2 = ((TbGloryMemoryBadge)(((Tables)(CfgManager.tables)).TbGloryMemoryBadge)).DataList.GetEnumerator();
			try
			{
				CGloryMemoryBadge current2 = default;
				while (true)
				{
					IL_01d9:
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator2.MoveNext())
							{
								goto end_IL_018e;
							}
							num = 1;
							continue;
						case 2:
							if (((CGloryMemoryBadge)(current2)).TeamID != (cfg.TeamName.TeamID)(1275490744 ^ 0x4C07F727))
							{
								break;
							}
							goto IL_01c2;
						case 3:
							_notEquippedBadgeCellList.Add(new TeamBadgeCellData
							{
								TeamId = (int)((CGloryMemoryBadge)(current2)).TeamID,
								BadgeId = ((CGloryMemoryBadge)(current2)).BadgeID
							});
							break;
						default:
							current2 = enumerator2.Current;
							if (((CGloryMemoryBadge)(current2)).TeamID != (cfg.TeamName.TeamID)teamId)
							{
								num = 2;
								continue;
							}
							goto IL_01c2;
						case 4:
							{
								if (!((HashSet<int>)(_displayBadgeIds)).Contains((((CGloryMemoryBadge)(current2)).BadgeID)))
								{
									num = 3;
									continue;
								}
								break;
							}
							IL_01c2:
							num = 4;
							continue;
						}
						goto IL_01d9;
						continue;
						end_IL_018e:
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
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			_equippedBadgeCellList.Sort(CompareBadgeCellByOrder);
			_notEquippedBadgeCellList.Sort(CompareBadgeCellByOrder);
			_badgeCellDataList.AddRange(_equippedBadgeCellList);
			_badgeCellDataList.AddRange(_notEquippedBadgeCellList);
		}

		private static int CompareBadgeCellByOrder(TeamBadgeCellData a, TeamBadgeCellData b)
		{
			int num = 6;
			int num3 = default;
			int num5 = default;
			CGloryMemoryBadge cGloryMemoryBadge2 = default;
			int num2 = default;
			int num7 = default;
			CGloryMemoryBadge cGloryMemoryBadge = default;
			while (true)
			{
				int num6;
				int num4;
				switch (num)
				{
				case 5:
				{
					num3 = num5;
					CGloryMemoryBadge cGloryMemoryBadge4 = ((TbGloryMemoryBadge)(((Tables)(CfgManager.tables)).TbGloryMemoryBadge)).GetOrDefault((b.BadgeId));
					if (cGloryMemoryBadge4 == null)
					{
						cGloryMemoryBadge2 = cGloryMemoryBadge4;
						num = 7;
					}
					else
					{
						cGloryMemoryBadge2 = cGloryMemoryBadge4;
						num = 4;
					}
					break;
				}
				case 8:
					num2 = num7;
					num = ((num3 == num2) ? 3 : 1);
					break;
				case 3:
					return b.BadgeId.CompareTo(a.BadgeId);
				default:
				{
					CGloryMemoryBadge cGloryMemoryBadge3 = ((TbGloryMemoryBadge)(((Tables)(CfgManager.tables)).TbGloryMemoryBadge)).GetOrDefault((a.BadgeId));
					if (cGloryMemoryBadge3 == null)
					{
						cGloryMemoryBadge = cGloryMemoryBadge3;
						num = 0;
					}
					else
					{
						cGloryMemoryBadge = cGloryMemoryBadge3;
						num = 2;
					}
					break;
				}
				case 7:
					num6 = 0;
					goto IL_0145;
				case 4:
					num6 = ((CGloryMemoryBadge)(cGloryMemoryBadge2)).Order;
					goto IL_0145;
				case 0:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_011e;
				case 2:
					num4 = ((CGloryMemoryBadge)(cGloryMemoryBadge)).Order;
					goto IL_011e;
				case 1:
					{
						return num2.CompareTo(num3);
					}
					IL_011e:
					num5 = num4;
					num = 5;
					break;
					IL_0145:
					num7 = num6;
					num = 8;
					break;
				}
			}
		}

		private void BadgeCellRenderer(int index, TeamBadgeCellData data, Item_BadgeCell item, bool selected)
		{
			bool flag = ((HashSet<int>)(_ownedBadgeIds)).Contains((data.BadgeId));
			((Item_BadgeCell)(item)).SetData((data.TeamId), (data.BadgeId), ((flag ? ((byte)1) : ((byte)0))) != 0, ((((HashSet<int>)(_displayBadgeIds)).Contains((data.BadgeId)) ? ((byte)1) : ((byte)0))) != 0, ((selected ? ((byte)1) : ((byte)0))) != 0);
		}

		private void RegisterBadgeSlotDrag()
		{
			<>c__DisplayClass59_0 obj = default;
			GameObject ownerGameObject = default;
			int num2 = default;
			DragCallback dragCallback = default;
						goto __obf_state_602_default;
			__obf_state_602_0:
				obj = new <>c__DisplayClass59_0();
				obj.<>4__this = this;
				ownerGameObject = ((TeamBadgeView)(this))._teamBadgeList[num2].OwnerGameObject;
				dragCallback = ((GameObject)(ownerGameObject)).GetComponent<DragCallback>();
				if ((UnityEngine.Object)(dragCallback) == (UnityEngine.Object)(null))
				{
					goto __obf_state_602_3;
				}
				goto IL_00aa;
			__obf_state_602_1:
				if (num2 < ((TeamBadgeView)(this))._teamBadgeList.Count)
				{
					goto __obf_state_602_4;
				}
				return;
			__obf_state_602_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0086;
			__obf_state_602_4:
				if (num2 < 6)
				{
					goto __obf_state_602_0;
				}
				return;
			__obf_state_602_3:
				dragCallback = ((GameObject)(ownerGameObject)).AddComponent<DragCallback>();
				goto IL_00aa;
			__obf_state_602_5:
				{
					obj.idx = num2;
					((DragCallback)(dragCallback)).SetOnBeginDrag((Action<PointerEventData>)(new Action<PointerEventData>(obj.<RegisterBadgeSlotDrag>b__0)));
					((DragCallback)(dragCallback)).SetOnDrag((Action<PointerEventData>)(new Action<PointerEventData>(obj.<RegisterBadgeSlotDrag>b__1)));
					((DragCallback)(dragCallback)).SetOnEndDrag((Action<PointerEventData>)(new Action<PointerEventData>(obj.<RegisterBadgeSlotDrag>b__2)));
					num2 += 1;
					goto IL_0086;
				}
			IL_0086:
				goto __obf_state_602_1;
			IL_00aa:
				goto __obf_state_602_5;


		}

		private void BuildBadgeSlotRects()
		{
			int num2 = default;
						goto __obf_state_603_default;
			__obf_state_603_0:
				_badgeSlotRects[num2] = ((TeamBadgeView)(this))._teamBadgeList[num2].OwnerRectTransform;
				_badgeSlotOriginalLocalPositions[num2] = ((Transform)(_badgeSlotRects[num2])).localPosition;
				num2 += 1;
				goto IL_00a5;
			__obf_state_603_2:
				if (num2 < ((TeamBadgeView)(this))._teamBadgeList.Count)
				{
					goto __obf_state_603_1;
				}
				return;
			__obf_state_603_default:
				num2 = 0;
				goto IL_00a5;
			__obf_state_603_1:
				{
					if (num2 < 6)
					{
						goto __obf_state_603_0;
					}
					return;
				}
			IL_00a5:
				goto __obf_state_603_2;


		}

		private void OnBadgeSlotBeginDrag(int slotIndex, PointerEventData eventData)
		{
						goto __obf_state_604_default;
			__obf_state_604_1:
				if (slotIndex < _displayBadgeIdList.Count)
				{
					goto __obf_state_604_0;
				}
				return;
			__obf_state_604_0:
				if (_badgeDragSourceIndex != -1)
				{
					return;
				}
				goto __obf_state_604_2;
			__obf_state_604_default:
				if (_badgeEditRequesting)
				{
					return;
				}
				goto __obf_state_604_1;
			__obf_state_604_2:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((1124522754), (-1124492553))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
				_badgeDragSourceIndex = slotIndex;
				_badgeDragBadgeId = _displayBadgeIdList[slotIndex];
				_badgeDragInsertIndex = slotIndex;
				((TeamBadgeView)(this)).ShowDraggingItem((PointerEventData)(eventData));
				((TeamBadgeView)(this)).BuildPreviewLayout();
				((TeamBadgeView)(this)).ApplyPreviewLayout((((byte)(1))) != 0);
				return;


		}

		private void OnBadgeSlotDrag(int slotIndex, PointerEventData eventData)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_605_default;
			__obf_state_605_default:
				if (_badgeDragSourceIndex != slotIndex)
				{
					return;
				}
				goto __obf_state_605_3;
			__obf_state_605_2:
				num2 = ((TeamBadgeView)(this)).ClampInsertIndex((num3));
				if (num2 != _badgeDragInsertIndex)
				{
					goto __obf_state_605_0;
				}
				return;
			__obf_state_605_3:
				((TeamBadgeView)(this)).UpdateDraggingItemPosition((PointerEventData)(eventData));
				num3 = ((TeamBadgeView)(this)).HitBadgeSlotIndex((((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera));
				if (num3 == -1)
				{
					return;
				}
				goto __obf_state_605_2;
			__obf_state_605_0:
				_badgeDragInsertIndex = num2;
				((TeamBadgeView)(this)).BuildPreviewLayout();
				((TeamBadgeView)(this)).ApplyPreviewLayout((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;


		}

		private void OnBadgeSlotEndDrag(int slotIndex, PointerEventData eventData)
		{
			int num = 1;
			int badgeDragBadgeId = default;
			int badgeDragInsertIndex = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					_currentLayout[slotIndex] = badgeDragBadgeId;
					((Item_TeamBadge)(((TeamBadgeView)(this))._teamBadgeList[slotIndex])).SetData((badgeDragBadgeId), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((TeamBadgeView)(this)).FlyDraggingItemTo((slotIndex));
					return;
				default:
					if (_badgeDragSourceIndex != slotIndex)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30202), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					badgeDragInsertIndex = _badgeDragInsertIndex;
					badgeDragBadgeId = _badgeDragBadgeId;
					_badgeDragSourceIndex = -1;
					_badgeDragInsertIndex = -1;
					_badgeDragBadgeId = -1;
					num = ((badgeDragInsertIndex == slotIndex) ? 3 : 0);
					break;
				case 0:
					((TeamBadgeView)(this)).BuildNewDisplayList((badgeDragBadgeId), (badgeDragInsertIndex));
					_displayBadgeIdList.Clear();
					_displayBadgeIdList.AddRange(_newDisplayBadgeIdList);
					_currentLayout[badgeDragInsertIndex] = badgeDragBadgeId;
					((Item_TeamBadge)(((TeamBadgeView)(this))._teamBadgeList[badgeDragInsertIndex])).SetData((badgeDragBadgeId), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((TeamBadgeView)(this)).FlyDraggingItemTo((badgeDragInsertIndex));
					((ETTask)(((TeamBadgeView)(this)).RequestBadgeSortEditAsync())).Coroutine();
					return;
				}
			}
		}

		private void BuildPreviewLayout()
		{
			int num = 1;
			int num4 = default;
			int num3 = default;
			int[] array3 = default;
			int num7 = default;
			int num2 = default;
			int num5 = default;
			int[] array = default;
			while (true)
			{
				int[] array2;
				int num6;
				switch (num)
				{
				case 9:
					num = ((num4 >= 6) ? 6 : 5);
					continue;
				case 0:
					if (num3 < _displayBadgeIdList.Count)
					{
						num = 7;
						continue;
					}
					return;
				case 10:
					array3[num7] = num2;
					num5 += 1;
					goto IL_003f;
				case 6:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0155;
				case 5:
					_previewLayout[num4] = -1;
					num4 += 1;
					goto IL_0077;
				case 8:
					array2 = array;
					num6 = num5;
					break;
				case 4:
					array2 = array;
					num6 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 2:
					num3 += 1;
					goto IL_0155;
				case 3:
				{
					int[] previewLayout = _previewLayout;
					if (num5 >= _badgeDragInsertIndex)
					{
						array = previewLayout;
						num = 4;
					}
					else
					{
						array = previewLayout;
						num = 8;
					}
					continue;
				}
				default:
					num4 = 0;
					goto IL_0077;
				case 7:
					{
						num2 = _displayBadgeIdList[num3];
						if (num2 != _badgeDragBadgeId)
						{
							num = 3;
							continue;
						}
						goto IL_003f;
					}
					IL_003f:
					num = 2;
					continue;
					IL_0077:
					num = 9;
					continue;
					IL_0155:
					num = 0;
					continue;
				}
				num7 = num6;
				array3 = array2;
				num = 10;
			}
		}

		private void ApplyPreviewLayout(bool animate)
		{
			int num = 10;
			int num4 = default;
			int num2 = default;
			RectTransform rectTransform = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num4 = _previewLayout[num2];
					if (num4 != _currentLayout[num2])
					{
						num = 7;
						continue;
					}
					goto IL_01b0;
				case 4:
					((UnityEngine.Component)(rectTransform)).DOKill((((byte)(0))) != 0);
					((Transform)(rectTransform)).localPosition = (_badgeSlotOriginalLocalPositions[num2]);
					break;
				case 7:
					_currentLayout[num2] = num4;
					((Item_TeamBadge)(((TeamBadgeView)(this))._teamBadgeList[num2])).SetData((num4), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					rectTransform = _badgeSlotRects[num2];
					if (num4 != -1)
					{
						if (animate)
						{
							num = 8;
							continue;
						}
						goto IL_01b0;
					}
					num = 1;
					continue;
				case 9:
					((UnityEngine.Component)(rectTransform)).DOKill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Transform)(rectTransform)).localPosition = (((Transform)(((Transform)(rectTransform)).parent)).InverseTransformPoint((((TeamBadgeView)(this)).GetBadgeSlotOriginalWorldPosition((num3)))));
					((TweenerCore<Vector3, Vector3, VectorOptions>)(((Transform)(rectTransform)).DOLocalMove((_badgeSlotOriginalLocalPositions[num2]), (645235676), (((byte)(0))) != 0))).SetEase((Ease)(9));
					goto IL_01b0;
				case 1:
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01a4;
				case 2:
					if (num3 != num2)
					{
						num = 9;
						continue;
					}
					goto IL_01b0;
				case 8:
					num3 = ((TeamBadgeView)(this)).FindInLayout((_oldLayoutSnapshot), (num4));
					if (num3 != -1)
					{
						num = 2;
						continue;
					}
					goto IL_01b0;
				default:
					_currentLayout.CopyTo(_oldLayoutSnapshot, 0);
					num2 = 0;
					goto IL_01a4;
				case 6:
					if (num2 < 6)
					{
						num = 11;
						continue;
					}
					return;
				case 3:
					((Item_TeamBadgeBase)(((TeamBadgeView)(this))._teamBadgeList[num2])).ApplyStateCanDrop((Item_TeamBadgeBase.ECanDrop)(0));
					goto IL_01b0;
				case 0:
					{
						if (num2 == _badgeDragInsertIndex)
						{
							num = 3;
							continue;
						}
						goto IL_01b0;
					}
					IL_01a4:
					num = 6;
					continue;
					IL_01b0:
					num = 5;
					continue;
				}
				num = 0;
			}
		}

		private int ClampInsertIndex(int hitIndex)
		{
			int num = ExprUtility.Subtract((_displayBadgeIdList.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
			return Mathf.Clamp((hitIndex), (ExprUtility.Multiply((-1691519837), (0))), (num));
		}

		private void BuildNewDisplayList(int sourceBadgeId, int insertIndex)
		{
			int num = 8;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 == insertIndex)
					{
						num = 3;
						break;
					}
					goto IL_0103;
				case 1:
					if (num3 == insertIndex)
					{
						num = 6;
						break;
					}
					return;
				case 5:
					_newDisplayBadgeIdList.Add(num4);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00ae;
				case 6:
					_newDisplayBadgeIdList.Add(sourceBadgeId);
					return;
				case 3:
					_newDisplayBadgeIdList.Add(sourceBadgeId);
					goto IL_0103;
				default:
					_newDisplayBadgeIdList.Clear();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					goto IL_005a;
				case 4:
					num4 = _displayBadgeIdList[num2];
					if (num4 != sourceBadgeId)
					{
						num = 0;
						break;
					}
					goto IL_00ae;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_005a;
				case 2:
					{
						num = ((num2 < _displayBadgeIdList.Count) ? 4 : 1);
						break;
					}
					IL_0103:
					num = 5;
					break;
					IL_005a:
					num = 2;
					break;
					IL_00ae:
					num = 7;
					break;
				}
			}
		}

		private unsafe int HitBadgeSlotIndex(Vector2 screenPos, Camera cam)
		{
			int num2 = default;
			RectTransform rectTransform2 = default;
			Vector2 vector = default;
			RectTransform rectTransform = default;
						goto __obf_state_606_default;
			__obf_state_606_4:
				if (num2 < 6)
				{
					goto __obf_state_606_2;
				}
				return -1;
			__obf_state_606_default:
				num2 = 0;
				goto IL_016c;
			__obf_state_606_2:
				rectTransform2 = _badgeSlotRects[num2];
				if (!(UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null))
				{
					goto __obf_state_606_1;
				}
				goto IL_0080;
			__obf_state_606_5:
				num2 += 1;
				goto IL_016c;
			__obf_state_606_0:
				{
					Rect rect = ((RectTransform)(rectTransform2)).rect;
					Vector2 vector2 = ((Rect*)((nint)(&rect)))->size;
					rect = new Rect((((Vector2)(_badgeSlotOriginalLocalPositions[num2])) + (((new Vector2(1671585825, 1671585825)) - (((RectTransform)(rectTransform2)).pivot)) * (vector2))) - ((vector2) * (1671585825)), vector2);
					if (((Rect*)((nint)(&rect)))->Contains((vector)))
					{
						return num2;
					}
					goto IL_0080;
				}
			__obf_state_606_1:
				rectTransform = ((Transform)(rectTransform2)).parent as RectTransform;
				if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_606_6;
				}
				goto IL_0080;
			__obf_state_606_6:
				{
					if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(rectTransform), (screenPos), (Camera)(cam), out vector))
					{
						goto __obf_state_606_0;
					}
					goto IL_0080;
				}
			IL_0080:
				goto __obf_state_606_5;
			IL_016c:
				goto __obf_state_606_4;


		}

		private int FindInLayout(int[] layout, int badgeId)
		{
			int num2 = default;
						goto __obf_state_607_default;
			__obf_state_607_default:
				num2 = 0;
				goto IL_001e;
			__obf_state_607_0:
				if (num2 < 6)
				{
					goto __obf_state_607_2;
				}
				return -1;
			__obf_state_607_1:
				num2 += 1;
				goto IL_001e;
			__obf_state_607_2:
				{
					if (layout[num2] == badgeId)
					{
						return num2;
					}
					goto __obf_state_607_1;
				}
			IL_001e:
				goto __obf_state_607_0;


		}

		private Vector3 GetBadgeSlotOriginalWorldPosition(int slotIndex)
		{
			return ((Transform)(((Transform)(_badgeSlotRects[slotIndex])).parent)).TransformPoint((_badgeSlotOriginalLocalPositions[slotIndex]));
		}

		private void ShowDraggingItem(PointerEventData eventData)
		{
			((Item_TeamBadge)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_Dragging)).SetData((_badgeDragBadgeId), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_Dragging)).SetActive((((byte)(1))) != 0);
			RectTransform ownerRectTransform = ((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_Dragging.OwnerRectTransform;
			((Transform)(ownerRectTransform)).SetAsLastSibling();
			((Transform)(ownerRectTransform)).localScale = ((Vector3.one) * (1783088847));
			((TeamBadgeView)(this)).UpdateDraggingItemPosition((PointerEventData)(eventData));
		}

		private unsafe void UpdateDraggingItemPosition(PointerEventData eventData)
		{
			int num = 1;
			RectTransform ownerRectTransform = default;
			Vector2 vector = default;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Transform)(ownerRectTransform)).localPosition = ((Vector3)(vector));
					return;
				case 0:
					if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(rectTransform), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out vector))
					{
						num = 2;
						continue;
					}
					return;
				}
				ownerRectTransform = ((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_Dragging.OwnerRectTransform;
				rectTransform = ((Transform)(ownerRectTransform)).parent as RectTransform;
				if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void FlyDraggingItemTo(int slotIndex)
		{
			RectTransform ownerRectTransform = ((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_Dragging.OwnerRectTransform;
			((UnityEngine.Component)(ownerRectTransform)).DOKill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Transform)(ownerRectTransform)).DOScale((Vector3.one), (645235676));
			((TweenerCore<Vector3, Vector3, VectorOptions>)(((TweenerCore<Vector3, Vector3, VectorOptions>)(((Transform)(ownerRectTransform)).DOLocalMove((((Transform)(((Transform)(ownerRectTransform)).parent)).InverseTransformPoint((((TeamBadgeView)(this)).GetBadgeSlotOriginalWorldPosition((slotIndex))))), (645235676), (((byte)(0))) != 0))).SetEase((Ease)(9)))).OnComplete((TweenCallback)(new TweenCallback(HideDraggingItem)));
		}

		private void HideDraggingItem()
		{
			RectTransform ownerRectTransform = ((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_Dragging.OwnerRectTransform;
			((UnityEngine.Component)(ownerRectTransform)).DOKill((((byte)(0))) != 0);
			((Transform)(ownerRectTransform)).localScale = (Vector3.one);
			((UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_Dragging)).SetActive((((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<RequestBadgeSortEditAsync>d__75))]
		private unsafe ETTask RequestBadgeSortEditAsync()
		{
			<RequestBadgeSortEditAsync>d__75 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void StopAllSlotFlips()
		{
			int num = 0;
			RectTransform rectTransform = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					rectTransform = _badgeSlotRects[num2];
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_0060;
				case 2:
					num2 += 1;
					break;
				case 3:
					if (num2 < 6)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					((UnityEngine.Component)(rectTransform)).DOKill((((byte)(0))) != 0);
					((Transform)(rectTransform)).localPosition = (_badgeSlotOriginalLocalPositions[num2]);
					goto IL_0060;
				default:
					{
						num2 = 0;
						break;
					}
					IL_0060:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		private void ResetBadgeDragState()
		{
			_badgeDragSourceIndex = -1;
			_badgeDragInsertIndex = -1;
			_badgeDragBadgeId = -1;
			((TeamBadgeView)(this)).StopAllSlotFlips();
			((TeamBadgeView)(this)).HideDraggingItem();
		}
	}
}
