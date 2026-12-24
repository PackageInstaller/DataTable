namespace VGame.YIUI.ActivityCenter
{
	public sealed class DailyActivity : DailyActivityBase, IActivity
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public List<(string title, string content)> contentList;

			internal void <OnEventHelpAction>b__0(object o)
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
		private struct <OnClaimClick>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public DailyActivity <>4__this;

			public int taskId;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DailyActivity dailyActivity = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00ea;
					}
					int num2 = 2;
					ActivityCenterComponent activityCenterComponent = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (!dailyActivity.m_Claiming)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0034;
						case 3:
							if (!((DailyActivity)(dailyActivity)).CanClaim((taskId)))
							{
								goto end_IL_0034;
							}
							num2 = 1;
							continue;
						case 0:
							if (dailyActivity.m_Data == null)
							{
								goto end_IL_0034;
							}
							num2 = 3;
							continue;
						case 1:
							activityCenterComponent = ((DailyActivity)(dailyActivity)).GetActivityCenter();
							if (activityCenterComponent == null)
							{
								goto end_IL_0034;
							}
							num2 = 4;
							continue;
						case 4:
							dailyActivity.m_Claiming = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						}
						goto IL_00ea;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_00ea:
					try
					{
						num2 = ((num == 0) ? 3 : 2);
						ETTask<bool> awaiter = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								if (((ETTask<bool>)(awaiter)).GetResult())
								{
									num2 = 1;
									break;
								}
								goto end_IL_00f3;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							case 1:
								((DailyActivity)(dailyActivity)).RefreshAll();
								((DailyActivity)(dailyActivity)).CloseRedDotIfNothingClaimable();
								goto end_IL_00f3;
							default:
								awaiter = ((ETTask<bool>)(((ActivityCenterComponent)(activityCenterComponent)).ClaimActTaskReward((dailyActivity.m_Data.ActId), (taskId)))).GetAwaiter();
								if (!((ETTask<bool>)(awaiter)).IsCompleted)
								{
									num2 = 0;
									break;
								}
								goto IL_0133;
							case 3:
								{
									awaiter = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0133;
								}
								IL_0133:
								num2 = 4;
								break;
							}
							continue;
							end_IL_00f3:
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
							case 0:
								dailyActivity.m_Claiming = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayByAnimEventHide>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DailyActivity <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DailyActivity dailyActivity = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						dailyActivity.m_ShowPoseVersion += 1;
						dailyActivity.m_ListShowPoseHeld = (byte)(0) != 0;
						<>7__wrap1 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 3 : 4);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00b7;
							default:
								list.Add(((DailyActivity)(dailyActivity)).<>n__1());
								if (dailyActivity.m_Scroll != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_011a;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								list.Add(((YIUILoopScroll<DailyActivityTaskData, Item_DailyActivity_Task>)(dailyActivity.m_Scroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								goto IL_011a;
							case 5:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00b7;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00b7:
								num2 = 2;
								continue;
								IL_011a:
								num2 = 5;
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
									goto IL_01f4;
								}
								break;
							case 0:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01f4:
							num2 = 0;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = default;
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
		private struct <PlayByAnimEventShow>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DailyActivity <>4__this;

			private int <version>5__2;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <>7__wrap2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DailyActivity dailyActivity = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30154), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
						<version>5__2 = (dailyActivity.m_ShowPoseVersion = ExprUtility.Add((dailyActivity.m_ShowPoseVersion), (1)));
						dailyActivity.m_ListShowPoseHeld = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						<>7__wrap2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					int num2;
					try
					{
						num2 = ((num == 0) ? 1 : 4);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_015c;
							case 3:
								list.Add(((YIUILoopScroll<DailyActivityTaskData, Item_DailyActivity_Task>)(dailyActivity.m_Scroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0));
								goto IL_0153;
							default:
								list.Add(((DailyActivity)(dailyActivity)).<>n__0());
								if (dailyActivity.m_Scroll != null)
								{
									num2 = 3;
									continue;
								}
								goto IL_0153;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_015c;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_015c:
								num2 = 2;
								continue;
								IL_0153:
								num2 = 0;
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
							default:
								if (num < 0)
								{
									goto IL_025d;
								}
								break;
							case 1:
								((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_025d:
							num2 = 1;
						}
					}
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (!(UnityEngine.Object)(dailyActivity.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
							if (((GameObject)(dailyActivity.OwnerGameObject)).activeInHierarchy)
							{
								num2 = 3;
								continue;
							}
							break;
						default:
							<>7__wrap2 = default;
							if (<version>5__2 == dailyActivity.m_ShowPoseVersion)
							{
								num2 = 2;
								continue;
							}
							break;
						case 3:
							dailyActivity.m_ListShowPoseHeld = (byte)(1) != 0;
							((DailyActivity)(dailyActivity)).HoldVisibleShowPose();
							break;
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

		private YIUILoopScroll<DailyActivityTaskData, Item_DailyActivity_Task> m_Scroll;

		private readonly List<DailyActivityTaskData> m_Tasks = new List<DailyActivityTaskData>();

		private Action<int> m_OnClaim;

		private Action<int> m_OnJump;

		private bool m_Claiming;

		private bool m_ListShowPoseHeld;

		private int m_ShowPoseVersion;

		protected override void Initialize()
		{
			m_OnClaim = OnClaimClick;
			m_OnJump = OnJumpClick;
			m_Scroll = new YIUILoopScroll<DailyActivityTaskData, Item_DailyActivity_Task>(((DailyActivityBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, OnTaskRender);
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventShow>d__9))]
		public unsafe override ETTask PlayByAnimEventShow()
		{
			<PlayByAnimEventShow>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventHide>d__10))]
		public unsafe override ETTask PlayByAnimEventHide()
		{
			<PlayByAnimEventHide>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public ETTask OnOpen()
		{
			return ETTask.CompletedTask;
		}

		public void SetActivity(ActivityData data)
		{
			int num = 0;
			DailyActivity dailyActivity3 = default;
			DailyActivity dailyActivity = default;
			object obj = default;
			while (true)
			{
				DailyActivity dailyActivity2;
				object obj2;
				switch (num)
				{
				case 1:
					dailyActivity2 = dailyActivity3;
					obj2 = null;
					goto IL_0052;
				case 3:
					dailyActivity2 = dailyActivity3;
					obj2 = data.Skin;
					goto IL_0052;
				case 2:
					{
						ActivitySkinApplier.ApplyViewSkin((BaseComponent)(dailyActivity), (ActivitySkin)(obj));
						((DailyActivity)(this)).RefreshAll();
						((DailyActivity)(this)).CloseRedDotIfNothingClaimable();
						return;
					}
					IL_0052:
					obj = obj2;
					dailyActivity = dailyActivity2;
					num = 2;
					continue;
				}
				m_Data = data;
				if (data == null)
				{
					dailyActivity3 = this;
					num = 1;
				}
				else
				{
					dailyActivity3 = this;
					num = 3;
				}
			}
		}

		public void RefreshAll()
		{
			int num = 4;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num4 = default;
			int num3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			RectTransform rectTransform = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				int num2;
				switch (num)
				{
				case 3:
					DailyActivityDataHelper.Build((m_Data.ActId), (ZoneActClientDetailInfo)(m_Data.Detail), (List<DailyActivityTaskData>)(m_Tasks));
					if (m_Tasks.Count == 0)
					{
						num = 0;
						break;
					}
					goto IL_0107;
				case 5:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_0212;
				case 7:
					num2 = 0;
					goto IL_01ec;
				default:
					if (m_Data != null)
					{
						num = 3;
						break;
					}
					return;
				case 6:
				{
					num4 = num3;
					TextMeshProUGUI textMeshProUGUI4 = ((DailyActivityBase)(this)).u_ComTxt_CopywritingTextMeshProUGUI;
					if (num4 <= 0)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 5;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 1;
					}
					break;
				}
				case 10:
					num2 = m_Data.Skin.SubDescId;
					goto IL_01ec;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = Lang.GetText((num4), (((byte)(0))) != 0);
					goto IL_0212;
				case 11:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					((TMP_Text)(((DailyActivityBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(ActivityTimeText.Get((ActivityData)(m_Data)));
					rectTransform = ((UnityEngine.Component)(((DailyActivityBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect)).transform as RectTransform;
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_009d;
				case 8:
					num = ((m_Data.Skin == null) ? 7 : 10);
					break;
				case 2:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
					goto IL_009d;
				case 0:
					Log.LogWarning((string)("[Act][Daily] 详情无任务数据 actId={0}"), (m_Data.ActId));
					goto IL_0107;
				case 9:
					{
						((YIUILoopScroll<DailyActivityTaskData, Item_DailyActivity_Task>)(m_Scroll)).SetDataRefresh((IList<DailyActivityTaskData>)(m_Tasks));
						return;
					}
					IL_01ec:
					num3 = num2;
					num = 6;
					break;
					IL_009d:
					num = 9;
					break;
					IL_0212:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 11;
					break;
					IL_0107:
					num = 8;
					break;
				}
			}
		}

		protected override void OnEventHelpAction()
		{
			int num = 0;
			<>c__DisplayClass14_0 obj = default;
			ActivityData activityData = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				default:
				{
					obj = new <>c__DisplayClass14_0();
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 2;
					}
					else
					{
						activityData = data;
						num = 1;
					}
					break;
				}
				case 1:
					obj3 = activityData.Cfg;
					goto IL_0073;
				case 3:
					if (obj2 != null)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					obj3 = null;
					goto IL_0073;
				case 4:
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
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00d4;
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
							CloseOnClickBackground = ((byte)(1) != 0),
							Style = (MessageBoxStyle)(4),
							PopupState = (CommonPopupState)2,
							ContentPrefabPath = "VGameUI/Common/Prefabs/Item/ScrollRulesGroup.prefab",
							UIType = typeof(ScrollRulesGroup),
							SetupUIAction = obj.<OnEventHelpAction>b__0
						};
						TraceRt.ViewEnter((502555542));
						UIHelper.ShowPopup((PopupData)(popupData));
						TraceRt.ViewExit();
						return;
					}
					IL_0073:
					obj2 = obj3;
					num = 3;
					break;
				}
			}
		}

		private void OnTaskRender(int index, DailyActivityTaskData data, Item_DailyActivity_Task item, bool select)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Item_DailyActivity_Task)(item)).SetData((DailyActivityTaskData)(data), (Action<int>)(m_OnClaim), (Action<int>)(m_OnJump));
					if (m_ListShowPoseHeld)
					{
						break;
					}
					return;
				case 1:
					((Item_DailyActivity_Task)(item)).HoldShowPose();
					return;
				}
				num = 1;
			}
		}

		private void HoldVisibleShowPose()
		{
			int num = 6;
			Item_DailyActivity_Task item_DailyActivity_Task2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Item_DailyActivity_Task)(item_DailyActivity_Task2)).HoldShowPose();
					goto case 0;
				default:
					if (m_Scroll == null)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					if (num2 < ((YIUILoopScroll<DailyActivityTaskData, Item_DailyActivity_Task>)(m_Scroll)).ItemEnd)
					{
						num = 5;
						break;
					}
					return;
				case 5:
				{
					Item_DailyActivity_Task item_DailyActivity_Task = ((YIUILoopScroll<DailyActivityTaskData, Item_DailyActivity_Task>)(m_Scroll)).GetItemByIndex((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (item_DailyActivity_Task == null)
					{
						item_DailyActivity_Task2 = item_DailyActivity_Task;
						num = 0;
					}
					else
					{
						item_DailyActivity_Task2 = item_DailyActivity_Task;
						num = 2;
					}
					break;
				}
				case 4:
					num2 = ((YIUILoopScroll<DailyActivityTaskData, Item_DailyActivity_Task>)(m_Scroll)).ItemStart;
					goto IL_003f;
				case 0:
					num = 1;
					break;
				case 1:
					{
						num2 += 1;
						goto IL_003f;
					}
					IL_003f:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnClaimClick>d__17))]
		private void OnClaimClick(int taskId)
		{
			<OnClaimClick>d__17 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.taskId = taskId;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private void OnJumpClick(int jumpId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (jumpId <= 0)
					{
						return;
					}
					break;
				case 0:
					PanelOpenHelper.OpenPanel((jumpId));
					return;
				}
				num = 0;
			}
		}

		private bool CanClaim(int taskId)
		{
			int num = 9;
			ActivityData activityData = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			object obj3 = default;
			ActivityData activityData2 = default;
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			object obj = default;
			object obj4 = default;
			int? num2 = default;
			EnumComRewardStatus enumComRewardStatus = default;
			ZoneActTaskDataItemMsg current = default;
			while (true)
			{
				object obj5;
				int? num3;
				object obj2;
				switch (num)
				{
				case 3:
				{
					ZoneActClientDetailInfo detail = activityData.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 0;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 2;
					}
					break;
				}
				case 8:
					obj5 = obj3;
					num3 = null;
					goto IL_016e;
				case 10:
				{
					ActivityData data2 = m_Data;
					if (data2 == null)
					{
						activityData2 = data2;
						obj3 = "[Act][Daily] 无活动详情，忽略领奖点击 actId={0} taskId={1}";
						num = 8;
					}
					else
					{
						activityData2 = data2;
						obj3 = "[Act][Daily] 无活动详情，忽略领奖点击 actId={0} taskId={1}";
						num = 5;
					}
					break;
				}
				case 2:
					obj2 = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).TaskList;
					goto IL_0140;
				case 6:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj;
					num = ((repeatedField != null) ? 7 : 10);
					break;
				case 4:
					obj2 = null;
					goto IL_0140;
				case 0:
					obj2 = null;
					goto IL_0140;
				case 5:
					obj5 = obj3;
					num3 = activityData2.ActId;
					goto IL_016e;
				case 1:
					Log.LogWarning((string)(obj4), (num2), (taskId));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 4;
					}
					else
					{
						activityData = data;
						num = 3;
					}
					break;
				}
				case 7:
					{
						using (IEnumerator<ZoneActTaskDataItemMsg> enumerator = repeatedField.GetEnumerator())
						{
							while (true)
							{
								IL_01b4:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 4:
										return (byte)(1) != 0;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_018e;
										}
										num = 3;
										continue;
									case 0:
										enumComRewardStatus = (EnumComRewardStatus)((ZoneActTaskDataItemMsg)(current)).Status;
										num = ((enumComRewardStatus == (EnumComRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 1);
										continue;
									case 1:
										Log.LogWarning((string)("[Act][Daily] 任务{0}不可领取 state={1}"), (taskId), (EnumComRewardStatus)((int)enumComRewardStatus));
										return (byte)(0) != 0;
									}
									current = enumerator.Current;
									if (((ZoneActTaskDataItemMsg)(current)).TaskId == taskId)
									{
										num = 0;
										continue;
									}
									goto IL_01b4;
									continue;
									end_IL_018e:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
							Log.LogWarning((string)("[Act][Daily] 详情无该任务 taskId={0}"), (taskId));
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
					}
					IL_0140:
					obj = obj2;
					num = 6;
					break;
					IL_016e:
					num2 = num3;
					obj4 = obj5;
					num = 1;
					break;
				}
			}
		}

		private ActivityCenterComponent GetActivityCenter()
		{
			return ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
		}

		private void CloseRedDotIfNothingClaimable()
		{
			ActivityData activityData = default;
			ActivityCenterComponent activityCenterComponent = default;
						goto __obf_state_1107_default;
			__obf_state_1107_4:
				activityData = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((m_Data.ActId));
				if (activityData != null)
				{
					goto __obf_state_1107_0;
				}
				return;
			__obf_state_1107_1:
				if (m_Data == null)
				{
					return;
				}
				goto __obf_state_1107_4;
			__obf_state_1107_0:
				if (!((ActivityCenterComponent)(activityCenterComponent)).HasClaimableTask((ActivityData)(activityData)))
				{
					goto __obf_state_1107_3;
				}
				return;
			__obf_state_1107_default:
				activityCenterComponent = ((DailyActivity)(this)).GetActivityCenter();
				if (activityCenterComponent != null)
				{
					goto __obf_state_1107_1;
				}
				return;
			__obf_state_1107_3:
				((ActivityCenterComponent)(activityCenterComponent)).CloseActRedDot((activityData.ActId));
				return;


		}
	}
}
