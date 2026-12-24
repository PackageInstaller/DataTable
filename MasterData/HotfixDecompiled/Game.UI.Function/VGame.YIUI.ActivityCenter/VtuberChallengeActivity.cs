namespace VGame.YIUI.ActivityCenter
{
	public sealed class VtuberChallengeActivity : VtuberChallengeActivityBase, IActivity
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VtuberChallengeActivity <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VtuberChallengeActivity vtuberChallengeActivity = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask<bool> eTTask = default;
					ActivityCenterComponent activityCenterComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((VtuberChallengeActivity)(vtuberChallengeActivity)).RefreshAll();
							goto end_IL_0037;
						case 2:
							if (vtuberChallengeActivity.m_Data == null)
							{
								goto end_IL_0037;
							}
							num2 = 6;
							break;
						case 5:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 1;
								break;
							}
							goto end_IL_0037;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006c;
						default:
							activityCenterComponent = ((VtuberChallengeActivity)(vtuberChallengeActivity)).GetActivityCenter();
							if (activityCenterComponent != null)
							{
								num2 = 2;
								break;
							}
							goto end_IL_0037;
						case 6:
							eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(activityCenterComponent)).RequestActDetail((vtuberChallengeActivity.m_Data.ActId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_006c;
						case 4:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_006c:
							num2 = 5;
							break;
						}
						continue;
						end_IL_0037:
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
		private struct <PlayByAnimEventShow>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VtuberChallengeActivity <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VtuberChallengeActivity vtuberChallengeActivity = <>4__this;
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
							goto IL_011d;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30152), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((VtuberChallengeActivity)(vtuberChallengeActivity)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011d;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_011d:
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

		private ActivityData m_Data;

		protected override void Initialize()
		{
			((TMP_Text)(((VtuberChallengeActivityBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(Lang.GetText((1500065), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			((Item_VtuberChallenge_Title)(((VtuberChallengeActivityBase)(this)).u_UITitle)).SetTitle((string)(Lang.GetText((1500053), (((byte)(0))) != 0)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((VtuberChallengeActivity)(this)).RefreshRedDots();
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventShow>d__6))]
		public unsafe override ETTask PlayByAnimEventShow()
		{
			<PlayByAnimEventShow>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		public unsafe ETTask OnOpen()
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetActivity(ActivityData data)
		{
			m_Data = data;
			((VtuberChallengeActivity)(this)).RefreshAll();
		}

		public void RefreshRedDots()
		{
			int num = 1;
			ActivityData activityData = default;
			List<Item_VtuberChallenge_Btn_1> list = default;
			int num2 = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 3;
					}
					else
					{
						activityData = data;
						num = 6;
					}
					break;
				}
				case 7:
					obj2 = null;
					goto IL_011e;
				case 8:
					((Item_VtuberChallenge_Btn_1)(list[num2])).RefreshRedDot();
					num2 += 1;
					goto IL_0036;
				case 4:
					num = ((num2 < list.Count) ? 8 : 9);
					break;
				case 5:
					list = ((VtuberChallengeActivityBase)(this)).Item_VtuberChallenge_Btn_1List;
					num2 = 0;
					goto IL_0036;
				case 6:
				{
					ZoneActClientDetailInfo detail = activityData.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 7;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 0;
					}
					break;
				}
				case 0:
					obj2 = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act2Detail;
					goto IL_011e;
				case 3:
					obj2 = null;
					goto IL_011e;
				case 2:
					if (obj == null)
					{
						return;
					}
					num = 5;
					break;
				case 9:
					{
						((Item_VtuberChallenge_Btn_2)(((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_2_1)).RefreshRedDot();
						((Item_VtuberChallenge_Btn_2)(((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_2_2)).RefreshRedDot();
						return;
					}
					IL_0036:
					num = 4;
					break;
					IL_011e:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		private void RefreshAll()
		{
			int num = 3;
			int num3 = default;
			RepeatedField<ZoneAct2BatchInfo> repeatedField = default;
			List<Item_VtuberChallenge_Btn_1> list = default;
			int num4 = default;
			ZoneAct2BatchInfo zoneAct2BatchInfo = default;
			object obj = default;
			ZoneAct2Detail zoneAct2Detail = default;
			long num7 = default;
			long num6 = default;
			ActivityMemberInfoItem activityMemberInfoItem = default;
			object obj4 = default;
			ActivityData activityData = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			object value = default;
			PlayerComponent playerComponent = default;
			while (true)
			{
				object obj2;
				string text;
				object obj3;
				long num5;
				switch (num)
				{
				case 1:
					if (num3 < ((RepeatedField<ZoneAct2BatchInfo>)(repeatedField)).Count)
					{
						num = 22;
						break;
					}
					goto IL_0303;
				case 20:
					((Item_VtuberChallenge_Btn_1)(list[num4])).SetData((ZoneAct2BatchInfo)(zoneAct2BatchInfo));
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_019a;
				case 21:
				{
					string text2 = (string)obj;
					((Item_VtuberChallenge_Privilege)(((VtuberChallengeActivityBase)(this)).u_UIBtn_Privilege)).SetData(((((ZoneAct2Detail)(zoneAct2Detail)).AlreadySetQuestion ? ((byte)1) : ((byte)0))) != 0, (string)(text2), (num7));
					return;
				}
				case 15:
					num7 = num6;
					if (activityMemberInfoItem != null)
					{
						num = 5;
						break;
					}
					obj2 = null;
					goto IL_0545;
				case 22:
					zoneAct2BatchInfo = ((RepeatedField<ZoneAct2BatchInfo>)(repeatedField))[(num3)];
					num3 += 1;
					goto IL_0303;
				case 24:
					zoneAct2BatchInfo = null;
					if (repeatedField != null)
					{
						goto IL_01fd;
					}
					goto IL_0303;
				case 0:
					zoneAct2Detail = (ZoneAct2Detail)obj4;
					if (zoneAct2Detail != null)
					{
						num = 14;
						break;
					}
					return;
				case 12:
					text = ((ZoneAct2Detail)(zoneAct2Detail)).QuestUrl;
					goto IL_0553;
				case 13:
					if (num3 < ((RepeatedField<ZoneAct2BatchInfo>)(repeatedField)).Count)
					{
						num = 9;
						break;
					}
					goto IL_0126;
				case 2:
					obj3 = null;
					goto IL_0529;
				case 19:
				{
					ZoneActClientDetailInfo detail = activityData.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 10;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 6;
					}
					break;
				}
				case 4:
					num3 += 1;
					goto IL_01fd;
				case 11:
					num = ((!string.IsNullOrEmpty((string)value)) ? 18 : 12);
					break;
				case 8:
					num = ((num4 < list.Count) ? 24 : 17);
					break;
				case 23:
					activityMemberInfoItem = VtuberChallengeActivity.FindStreamerMember((IReadOnlyList<ZoneAct2BatchInfo>)(repeatedField), ((int)playerComponent.AccountOwner));
					num = ((activityMemberInfoItem == null) ? 16 : 7);
					break;
				case 16:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0537;
				default:
				{
					((VtuberChallengeActivity)(this)).RefreshTitleCountdown();
					((Item_VtuberChallenge_Reward)(((VtuberChallengeActivityBase)(this)).u_UIBtn_Reward)).SetData((ActivityData)(m_Data));
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 2;
					}
					else
					{
						activityData = data;
						num = 19;
					}
					break;
				}
				case 7:
					num5 = ((ActivityMemberInfoItem)(activityMemberInfoItem)).BeginTime;
					goto IL_0537;
				case 18:
					text = ((ActivityMemberInfoItem)(activityMemberInfoItem)).QuestUrl;
					goto IL_0553;
				case 10:
					obj3 = null;
					goto IL_0529;
				case 6:
					obj3 = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act2Detail;
					goto IL_0529;
				case 5:
					obj2 = ((ActivityMemberInfoItem)(activityMemberInfoItem)).QuestUrl;
					goto IL_0545;
				case 14:
					repeatedField = ((ZoneAct2Detail)(zoneAct2Detail)).BatchList;
					list = ((VtuberChallengeActivityBase)(this)).Item_VtuberChallenge_Btn_1List;
					num3 = 0;
					num4 = 0;
					goto IL_019a;
				case 9:
					if (!VtuberChallengeActivity.IsNormalBatch((ZoneAct2BatchInfo)(((RepeatedField<ZoneAct2BatchInfo>)(repeatedField))[(num3)])))
					{
						num = 4;
						break;
					}
					goto IL_0126;
				case 17:
					{
						((Item_VtuberChallenge_Btn_2Base)(((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_2_1)).ApplyStateStyle((Item_VtuberChallenge_Btn_2Base.EStyle)(0));
						((Item_VtuberChallenge_Btn_2)(((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_2_1)).SetTitle((string)(Lang.GetText((ExprUtility.Multiply((903346869), (-1791115174))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
						int num2 = ActivityCenterComponentSystem.GetFinalBossPassMax((ZoneActClientDetailInfo)(m_Data.Detail));
						((Item_VtuberChallenge_Btn_2)(((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_2_1)).SetData((ZoneAct2BatchInfo)(VtuberChallengeActivity.GetFinalBattleBatch((IReadOnlyList<ZoneAct2BatchInfo>)(repeatedField))), (((ZoneAct2Detail)(zoneAct2Detail)).FinalBossPassCount), (num2));
						((Item_VtuberChallenge_Btn_2Base)(((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_2_2)).ApplyStateStyle((Item_VtuberChallenge_Btn_2Base.EStyle)(1));
						((Item_VtuberChallenge_Btn_2)(((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_2_2)).SetTitle((string)(Lang.GetText((1500067), (((byte)(0))) != 0)));
						((Item_VtuberChallenge_Btn_2)(((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_2_2)).SetEntertainmentData((ZoneAct2BatchInfo)(VtuberChallengeActivity.GetEntertainmentBatch((IReadOnlyList<ZoneAct2BatchInfo>)(repeatedField))));
						playerComponent = ((Entity)(YIUIComponent.ClientScene)).PlayerComp();
						bool flag = ((PlayerComponent)(playerComponent)).IsStreamerAccount();
						((GameObject)(((VtuberChallengeActivityBase)(this)).u_UIBtn_Privilege.OwnerGameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						if (flag)
						{
							num = 23;
							break;
						}
						return;
					}
					IL_0553:
					obj = text;
					num = 21;
					break;
					IL_019a:
					num = 8;
					break;
					IL_0537:
					num6 = num5;
					num = 15;
					break;
					IL_01fd:
					num = 13;
					break;
					IL_0545:
					value = obj2;
					num = 11;
					break;
					IL_0303:
					num = 20;
					break;
					IL_0529:
					obj4 = obj3;
					num = 0;
					break;
					IL_0126:
					num = 1;
					break;
				}
			}
		}

		private static ActivityMemberInfoItem FindStreamerMember(IReadOnlyList<ZoneAct2BatchInfo> batchList, int ipId)
		{
			if (batchList == null)
			{
				return null;
			}
			int num = 5;
			object obj2 = default;
			ZoneAct2BatchInfo zoneAct2BatchInfo2 = default;
			int num2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = null;
					goto IL_00d3;
				case 1:
				{
					ActivityMemberInfoItem activityMemberInfoItem = VtuberChallengeRedDot.FindMemberInfo((CActivityInfo)(obj2), (ipId));
					if (activityMemberInfoItem == null)
					{
						num = 2;
						break;
					}
					return activityMemberInfoItem;
				}
				case 6:
					obj = ((ZoneAct2BatchInfo)(zoneAct2BatchInfo2)).ActivityInfo;
					goto IL_00d3;
				case 0:
					if (num2 < batchList.Count)
					{
						num = 4;
						break;
					}
					return null;
				default:
					num2 = 0;
					goto IL_0047;
				case 4:
				{
					ZoneAct2BatchInfo zoneAct2BatchInfo = batchList[num2];
					if (zoneAct2BatchInfo == null)
					{
						zoneAct2BatchInfo2 = zoneAct2BatchInfo;
						num = 3;
					}
					else
					{
						zoneAct2BatchInfo2 = zoneAct2BatchInfo;
						num = 6;
					}
					break;
				}
				case 2:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0047;
					}
					IL_0047:
					num = 0;
					break;
					IL_00d3:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private void RefreshTitleCountdown()
		{
			int num = 2;
			Item_VtuberChallenge_Title item_VtuberChallenge_Title4 = default;
			ActivityData activityData = default;
			CActConfig cActConfig = default;
			Item_VtuberChallenge_Title item_VtuberChallenge_Title7 = default;
			Item_VtuberChallenge_Title item_VtuberChallenge_Title2 = default;
			long? num3 = default;
			while (true)
			{
				Item_VtuberChallenge_Title item_VtuberChallenge_Title3;
				long? num4;
				switch (num)
				{
				case 0:
				{
					Item_VtuberChallenge_Title item_VtuberChallenge_Title6 = item_VtuberChallenge_Title4;
					CActConfig cfg = activityData.Cfg;
					if (cfg == null)
					{
						cActConfig = cfg;
						item_VtuberChallenge_Title7 = item_VtuberChallenge_Title6;
						num = 5;
					}
					else
					{
						cActConfig = cfg;
						item_VtuberChallenge_Title7 = item_VtuberChallenge_Title6;
						num = 1;
					}
					break;
				}
				case 5:
					item_VtuberChallenge_Title3 = item_VtuberChallenge_Title7;
					num4 = null;
					goto IL_00bb;
				case 1:
					item_VtuberChallenge_Title3 = item_VtuberChallenge_Title7;
					num4 = ((CActConfig)(cActConfig)).EndTime;
					goto IL_00bb;
				default:
				{
					Item_VtuberChallenge_Title item_VtuberChallenge_Title5 = ((VtuberChallengeActivityBase)(this)).u_UITitle;
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						item_VtuberChallenge_Title4 = item_VtuberChallenge_Title5;
						num = 3;
					}
					else
					{
						activityData = data;
						item_VtuberChallenge_Title4 = item_VtuberChallenge_Title5;
						num = 0;
					}
					break;
				}
				case 3:
					item_VtuberChallenge_Title3 = item_VtuberChallenge_Title4;
					num4 = null;
					goto IL_00bb;
				case 4:
					{
						Item_VtuberChallenge_Title item_VtuberChallenge_Title = item_VtuberChallenge_Title2;
						long? num2 = num3;
						((Item_VtuberChallenge_Title)(item_VtuberChallenge_Title)).SetData((num2.GetValueOrDefault()), (System.Action)(new System.Action(OnActivityEnded)));
						return;
					}
					IL_00bb:
					num3 = num4;
					item_VtuberChallenge_Title2 = item_VtuberChallenge_Title3;
					num = 4;
					break;
				}
			}
		}

		private void OnActivityEnded()
		{
			int num = 2;
			ActivityCenterComponent activityCenterComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((ActivityCenterComponent)(activityCenterComponent)).RefreshAllStatus();
					return;
				}
				ActivityCenterComponent activityCenterComponent2 = ((VtuberChallengeActivity)(this)).GetActivityCenter();
				if (activityCenterComponent2 == null)
				{
					activityCenterComponent = activityCenterComponent2;
					num = 0;
				}
				else
				{
					activityCenterComponent = activityCenterComponent2;
					num = 1;
				}
			}
		}

		private static ZoneAct2BatchInfo GetFinalBattleBatch(IReadOnlyList<ZoneAct2BatchInfo> batchList)
		{
			if (batchList == null)
			{
				return null;
			}
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += 1;
					goto IL_0087;
				case 4:
					if (num2 < batchList.Count)
					{
						num = 1;
						break;
					}
					return null;
				default:
					num2 = 0;
					goto IL_0087;
				case 1:
					num = ((!VtuberChallengeActivity.IsFinalBattleBatch((ZoneAct2BatchInfo)(batchList[num2]))) ? 3 : 2);
					break;
				case 2:
					{
						return batchList[num2];
					}
					IL_0087:
					num = 4;
					break;
				}
			}
		}

		private static bool IsFinalBattleBatch(ZoneAct2BatchInfo batch)
		{
			return VtuberChallengeRedDot.IsFinalBattleBatch((ZoneAct2BatchInfo)(batch));
		}

		private static bool IsEntertainmentBatch(ZoneAct2BatchInfo batch)
		{
			return VtuberChallengeRedDot.IsEntertainmentBatch((CActivityInfo)(((ZoneAct2BatchInfo)(batch)).ActivityInfo), (ZoneAct2BatchInfo)(batch));
		}

		private static bool IsNormalBatch(ZoneAct2BatchInfo batch)
		{
			return VtuberChallengeRedDot.IsNormalBatch((ZoneAct2BatchInfo)(batch));
		}

		private static ZoneAct2BatchInfo GetEntertainmentBatch(IReadOnlyList<ZoneAct2BatchInfo> batchList)
		{
			if (batchList == null)
			{
				return null;
			}
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 -= 1;
					goto IL_0029;
				case 0:
					return batchList[num2];
				case 1:
					num = ((!VtuberChallengeActivity.IsEntertainmentBatch((ZoneAct2BatchInfo)(batchList[num2]))) ? 3 : 0);
					break;
				default:
					num2 = batchList.Count - (1);
					goto IL_0029;
				case 4:
					{
						if (num2 >= 0)
						{
							num = 1;
							break;
						}
						return null;
					}
					IL_0029:
					num = 4;
					break;
				}
			}
		}

		private ActivityCenterComponent GetActivityCenter()
		{
			return ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
		}
	}
}
