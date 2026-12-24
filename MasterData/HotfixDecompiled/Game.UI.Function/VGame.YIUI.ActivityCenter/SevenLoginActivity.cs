namespace VGame.YIUI.ActivityCenter
{
	public sealed class SevenLoginActivity : SevenLoginActivityBase, IActivity
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public List<(string title, string content)> contentList;

			internal void <OnEventClickAction>b__0(object o)
			{
				int num = 1;
				ScrollRulesGroup scrollRulesGroup = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						((ScrollRulesGroup)(scrollRulesGroup)).SetData((List<(string title, string content)>)(contentList));
						return;
					}
					scrollRulesGroup = o as ScrollRulesGroup;
					if (scrollRulesGroup != null)
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnItemClick>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public SevenLoginActivity <>4__this;

			public int taskId;

			private ActivityCenterComponent <comp>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SevenLoginActivity sevenLoginActivity = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00f1;
					}
					int num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (!((SevenLoginActivity)(sevenLoginActivity)).CanClaim((taskId)))
							{
								goto end_IL_0034;
							}
							num2 = 1;
							continue;
						case 0:
							sevenLoginActivity.m_Claiming = (byte)(1) != 0;
							break;
						case 4:
							if (sevenLoginActivity.m_Data == null)
							{
								goto end_IL_0034;
							}
							num2 = 3;
							continue;
						default:
							if (sevenLoginActivity.m_Claiming)
							{
								goto end_IL_0034;
							}
							num2 = 4;
							continue;
						case 1:
							<comp>5__2 = ((SevenLoginActivity)(sevenLoginActivity)).GetActivityCenter();
							if (<comp>5__2 == null)
							{
								goto end_IL_0034;
							}
							num2 = 0;
							continue;
						}
						goto IL_00f1;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_00f1:
					try
					{
						num2 = ((num == 0) ? 3 : 2);
						ETTask<bool> awaiter = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							case 3:
								awaiter = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0186;
							case 1:
								if (((ETTask<bool>)(awaiter)).GetResult())
								{
									num2 = 4;
									break;
								}
								goto end_IL_00fd;
							case 4:
								((SevenLoginActivity)(sevenLoginActivity)).RefreshAll();
								((SevenLoginActivity)(sevenLoginActivity)).CloseRedDotIfAllClaimed((ActivityCenterComponent)(<comp>5__2));
								goto end_IL_00fd;
							default:
								{
									awaiter = ((ETTask<bool>)(((ActivityCenterComponent)(<comp>5__2)).ClaimActTaskReward((sevenLoginActivity.m_Data.ActId), (taskId)))).GetAwaiter();
									if (!((ETTask<bool>)(awaiter)).IsCompleted)
									{
										num2 = 0;
										break;
									}
									goto IL_0186;
								}
								IL_0186:
								num2 = 1;
								break;
							}
							continue;
							end_IL_00fd:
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
									goto IL_0267;
								}
								break;
							case 0:
								sevenLoginActivity.m_Claiming = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							break;
							IL_0267:
							num2 = 0;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<comp>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<comp>5__2 = null;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private ActivityData m_Data;

		private Action<int> m_ItemClick;

		private bool m_Claiming;

		private const int SignInEnterSound = 30150;

		protected override void Initialize()
		{
			m_ItemClick = OnItemClick;
		}

		public ETTask OnOpen()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30150), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
			return ETTask.CompletedTask;
		}

		public void SetActivity(ActivityData data)
		{
			int num = 1;
			SevenLoginActivity sevenLoginActivity3 = default;
			SevenLoginActivity sevenLoginActivity = default;
			object obj = default;
			while (true)
			{
				SevenLoginActivity sevenLoginActivity2;
				object obj2;
				switch (num)
				{
				case 0:
					sevenLoginActivity2 = sevenLoginActivity3;
					obj2 = null;
					goto IL_0052;
				case 2:
					sevenLoginActivity2 = sevenLoginActivity3;
					obj2 = data.Skin;
					goto IL_0052;
				case 3:
					{
						ActivitySkinApplier.ApplyViewSkin((BaseComponent)(sevenLoginActivity), (ActivitySkin)(obj));
						((SevenLoginActivity)(this)).RefreshAll();
						return;
					}
					IL_0052:
					obj = obj2;
					sevenLoginActivity = sevenLoginActivity2;
					num = 3;
					continue;
				}
				m_Data = data;
				if (data == null)
				{
					sevenLoginActivity3 = this;
					num = 0;
				}
				else
				{
					sevenLoginActivity3 = this;
					num = 2;
				}
			}
		}

		public void RefreshAll()
		{
			int num = 11;
			Item_SevenLogin_1 item_SevenLogin_3 = default;
			int num2 = default;
			List<SevenLoginDayData> list = default;
			Item_SevenLogin_1 item_SevenLogin_4 = default;
			object obj3 = default;
			Item_SevenLogin_2 item_SevenLogin_6 = default;
			int count = default;
			Item_SevenLogin_2 item_SevenLogin_ = default;
			object obj = default;
			while (true)
			{
				Item_SevenLogin_1 item_SevenLogin_2;
				object obj2;
				Item_SevenLogin_2 item_SevenLogin_8;
				object obj4;
				switch (num)
				{
				case 8:
					item_SevenLogin_2 = item_SevenLogin_3;
					obj2 = null;
					goto IL_01b2;
				case 2:
				{
					Item_SevenLogin_1 item_SevenLogin_7 = ((SevenLoginActivityBase)(this)).Item_SevenLogin_1List[num2];
					if (num2 >= list.Count)
					{
						item_SevenLogin_3 = item_SevenLogin_7;
						num = 8;
					}
					else
					{
						item_SevenLogin_3 = item_SevenLogin_7;
						num = 1;
					}
					break;
				}
				case 7:
					((Item_SevenLogin_1)(item_SevenLogin_4)).SetData((SevenLoginDayData)(obj3), (Action<int>)(m_ItemClick));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00d2;
				case 1:
					item_SevenLogin_2 = item_SevenLogin_3;
					obj2 = list[num2];
					goto IL_01b2;
				case 0:
					list = SevenLoginDataHelper.Build((ZoneActClientDetailInfo)(m_Data.Detail));
					if (list.Count == 0)
					{
						num = 6;
						break;
					}
					goto IL_011d;
				case 3:
					item_SevenLogin_8 = item_SevenLogin_6;
					obj4 = list[count];
					goto IL_01db;
				case 6:
					Log.LogWarning((string)("[Act][SevenLogin] 详情无任务数据 actId={0}"), (m_Data.ActId));
					goto IL_011d;
				default:
					if (m_Data != null)
					{
						num = 0;
						break;
					}
					return;
				case 10:
					count = ((SevenLoginActivityBase)(this)).Item_SevenLogin_1List.Count;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d2;
				case 9:
					item_SevenLogin_8 = item_SevenLogin_6;
					obj4 = null;
					goto IL_01db;
				case 12:
				{
					Item_SevenLogin_2 item_SevenLogin_5 = ((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_7;
					if (count >= list.Count)
					{
						item_SevenLogin_6 = item_SevenLogin_5;
						num = 9;
					}
					else
					{
						item_SevenLogin_6 = item_SevenLogin_5;
						num = 3;
					}
					break;
				}
				case 4:
					num = ((num2 < count) ? 2 : 12);
					break;
				case 5:
					{
						((Item_SevenLogin_2)(item_SevenLogin_)).SetData((SevenLoginDayData)(obj), (Action<int>)(m_ItemClick));
						((SevenLoginActivity)(this)).RefreshSubTitle((CActConfig)(m_Data.Cfg));
						((TMP_Text)(((SevenLoginActivityBase)(this)).u_ComTxt_CountdownTextMeshProUGUI)).text = (string)(ActivityTimeText.Get((ActivityData)(m_Data)));
						return;
					}
					IL_00d2:
					num = 4;
					break;
					IL_01db:
					obj = obj4;
					item_SevenLogin_ = item_SevenLogin_8;
					num = 5;
					break;
					IL_01b2:
					obj3 = obj2;
					item_SevenLogin_4 = item_SevenLogin_2;
					num = 7;
					break;
					IL_011d:
					num = 10;
					break;
				}
			}
		}

		public void RefreshSubTitle(CActConfig cfg)
		{
			int num;
			if (cfg != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0066;
			IL_0066:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((TMP_Text)(((SevenLoginActivityBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(string.Empty);
					return;
				case 1:
					((TMP_Text)(((SevenLoginActivityBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(Lang.GetText((((CActConfig)(cfg)).SubDesc), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					return;
				}
				if (((CActConfig)(cfg)).SubDesc <= 0)
				{
					break;
				}
				num = 1;
			}
			goto IL_0066;
		}

		[AsyncStateMachine(typeof(<OnItemClick>d__9))]
		private void OnItemClick(int taskId)
		{
			<OnItemClick>d__9 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.taskId = taskId;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private void CloseRedDotIfAllClaimed(ActivityCenterComponent comp)
		{
			if (comp == null)
			{
				return;
			}
			ActivityData activityData = default;
						goto __obf_state_1130_default;
			__obf_state_1130_2:
				((ActivityCenterComponent)(comp)).CloseActRedDot((activityData.ActId));
				return;
			__obf_state_1130_default:
				if (m_Data == null)
				{
					return;
				}
				goto __obf_state_1130_1;
			__obf_state_1130_3:
				if (!((ActivityCenterComponent)(comp)).HasClaimableTask((ActivityData)(activityData)))
				{
					goto __obf_state_1130_2;
				}
				return;
			__obf_state_1130_1:
				activityData = ((ActivityCenterComponent)(comp)).GetActivity((m_Data.ActId));
				if (activityData != null)
				{
					goto __obf_state_1130_3;
				}
				return;


		}

		private bool CanClaim(int taskId)
		{
			int num = 6;
			object obj4 = default;
			int? num2 = default;
			object obj = default;
			ActivityData activityData2 = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			ActivityData activityData = default;
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			object obj2 = default;
			EnumComRewardStatus enumComRewardStatus = default;
			ZoneActTaskDataItemMsg current = default;
			while (true)
			{
				object obj3;
				object obj5;
				int? num3;
				switch (num)
				{
				case 8:
					Log.LogWarning((string)(obj4), (num2), (taskId));
					return (byte)(0) != 0;
				case 7:
					obj3 = null;
					goto IL_012b;
				case 4:
					obj5 = obj;
					num3 = activityData2.ActId;
					goto IL_0159;
				case 3:
					obj3 = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).TaskList;
					goto IL_012b;
				case 5:
				{
					ZoneActClientDetailInfo detail = activityData.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 1;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 3;
					}
					break;
				}
				case 9:
					obj5 = obj;
					num3 = null;
					goto IL_0159;
				case 1:
					obj3 = null;
					goto IL_012b;
				default:
				{
					ActivityData data2 = m_Data;
					if (data2 == null)
					{
						activityData = data2;
						num = 7;
					}
					else
					{
						activityData = data2;
						num = 5;
					}
					break;
				}
				case 2:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj2;
					num = ((repeatedField == null) ? 0 : 10);
					break;
				case 0:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData2 = data;
						obj = "[Act][SevenLogin] 无活动详情，忽略领奖点击 actId={0} taskId={1}";
						num = 9;
					}
					else
					{
						activityData2 = data;
						obj = "[Act][SevenLogin] 无活动详情，忽略领奖点击 actId={0} taskId={1}";
						num = 4;
					}
					break;
				}
				case 10:
					{
						using (IEnumerator<ZoneActTaskDataItemMsg> enumerator = repeatedField.GetEnumerator())
						{
							while (true)
							{
								IL_01a2:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 4:
										return (byte)(1) != 0;
									case 2:
										enumComRewardStatus = (EnumComRewardStatus)((ZoneActTaskDataItemMsg)(current)).Status;
										num = ((enumComRewardStatus == (EnumComRewardStatus)(1)) ? 4 : 3);
										continue;
									case 3:
										Log.LogWarning((string)("[Act][SevenLogin] 任务{0}不可领取 state={1}"), (taskId), (EnumComRewardStatus)((int)enumComRewardStatus));
										return (byte)(0) != 0;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_017c;
									}
									current = enumerator.Current;
									if (((ZoneActTaskDataItemMsg)(current)).TaskId == taskId)
									{
										num = 2;
										continue;
									}
									goto IL_01a2;
									continue;
									end_IL_017c:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
							Log.LogWarning((string)("[Act][SevenLogin] 详情无该任务 taskId={0}"), (taskId));
							return (byte)(0) != 0;
						}
					}
					IL_012b:
					obj2 = obj3;
					num = 2;
					break;
					IL_0159:
					num2 = num3;
					obj4 = obj5;
					num = 8;
					break;
				}
			}
		}

		private ActivityCenterComponent GetActivityCenter()
		{
			return ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
		}

		protected override void OnEventClickAction()
		{
			int num = 4;
			ActivityData activityData = default;
			<>c__DisplayClass13_0 obj = default;
			object obj3 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = activityData.Cfg;
					goto IL_0073;
				default:
				{
					obj = new <>c__DisplayClass13_0();
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 1;
					}
					else
					{
						activityData = data;
						num = 0;
					}
					break;
				}
				case 3:
					if (obj3 == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					obj2 = null;
					goto IL_0073;
				case 2:
					{
						List<TextParagraph> list = Lang.GetTextParagraphs((string)(Lang.GetText((((CActConfig)(m_Data.Cfg)).Desc), (((byte)(0))) != 0)));
						obj.contentList = new List<(string, string)>(list.Count);
						List<TextParagraph>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e5:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00d4;
										}
										num = 0;
										continue;
									}
									TextParagraph current = enumerator.Current;
									obj.contentList.Add((current.Title, current.Content));
									goto IL_00e5;
									continue;
									end_IL_00d4:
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
						PopupData popupData = new PopupData
						{
							Title = ActivityName.GetRuleTitle((ActivityData)(m_Data)),
							CloseOnClickBackground = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
							Style = (MessageBoxStyle)ExprUtility.Add((2018297415), (-2018297411)),
							PopupState = (CommonPopupState)2,
							ContentPrefabPath = "VGameUI/Common/Prefabs/Item/ScrollRulesGroup.prefab",
							UIType = typeof(ScrollRulesGroup),
							SetupUIAction = obj.<OnEventClickAction>b__0
						};
						TraceRt.ViewEnter((409510808));
						UIHelper.ShowPopup((PopupData)(popupData));
						TraceRt.ViewExit();
						return;
					}
					IL_0073:
					obj3 = obj2;
					num = 3;
					break;
				}
			}
		}
	}
}
