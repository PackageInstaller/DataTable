namespace VGame.YIUI.ActivityCenter
{
	public sealed class QuestionnaireCollectActivity : QuestionnaireCollectActivityBase, IActivity
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass32_0
		{
			public List<(string title, string content)> contentList;

			internal void <OnClickRule>b__0(object o)
			{
				int num = 0;
				ScrollRulesGroup scrollRulesGroup = default;
				while (true)
				{
					switch (num)
					{
					default:
						scrollRulesGroup = o as ScrollRulesGroup;
						if (scrollRulesGroup != null)
						{
							break;
						}
						return;
					case 1:
						((ScrollRulesGroup)(scrollRulesGroup)).SetData((List<(string title, string content)>)(contentList));
						return;
					}
					num = 1;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClaimRewardAsync>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public QuestionnaireCollectActivity <>4__this;

			private ActivityCenterComponent <comp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				QuestionnaireCollectActivity questionnaireCollectActivity = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00dd;
					}
					int num2 = 4;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (questionnaireCollectActivity.m_Data == null)
							{
								goto end_IL_0034;
							}
							num2 = 1;
							continue;
						default:
							if (questionnaireCollectActivity.m_Claiming)
							{
								goto end_IL_0034;
							}
							num2 = 3;
							continue;
						case 1:
							<comp>5__2 = ((QuestionnaireCollectActivity)(questionnaireCollectActivity)).GetActivityCenter();
							if (<comp>5__2 != null)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0034;
						case 3:
							if (questionnaireCollectActivity.m_Current == null)
							{
								goto end_IL_0034;
							}
							num2 = 2;
							continue;
						case 0:
							questionnaireCollectActivity.m_Claiming = (byte)(1) != 0;
							break;
						}
						goto IL_00dd;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_00dd:
					try
					{
						num2 = ((num != 0) ? 4 : 1);
						ETTask<bool> eTTask = default;
						ActivityData activityData = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(<comp>5__2)).ClaimActTaskReward((questionnaireCollectActivity.m_Data.ActId), (questionnaireCollectActivity.m_Current.TaskId)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_010e;
							case 3:
								if (((ETTask<bool>)(eTTask)).GetResult())
								{
									num2 = 5;
									continue;
								}
								break;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 6:
								questionnaireCollectActivity.m_Data = activityData;
								goto IL_0160;
							case 5:
								activityData = ((ActivityCenterComponent)(<comp>5__2)).GetActivity((questionnaireCollectActivity.m_Data.ActId));
								if (activityData != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_0160;
							case 0:
								((QuestionnaireCollectActivity)(questionnaireCollectActivity)).RefreshAll();
								break;
							case 1:
								{
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_010e;
								}
								IL_0160:
								num2 = 0;
								continue;
								IL_010e:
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
									goto IL_028a;
								}
								break;
							case 0:
								questionnaireCollectActivity.m_Claiming = (byte)(0) != 0;
								break;
							}
							break;
							IL_028a:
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
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<comp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<comp>5__2 = null;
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
		private struct <OnMainButtonClick>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public QuestionnaireCollectActivity <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				QuestionnaireCollectActivity questionnaireCollectActivity = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 9);
					ETTask awaiter = default;
					int num3 = default;
					int num4 = default;
					SurveyPopupSDKModule surveyPopupSDKModule = default;
					while (true)
					{
						int num5;
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 1:
							Log.LogInfo((string)("[Act][Questionnaire] SurveyPopupSDKModule 未找到，无法打开问卷"));
							break;
						case 13:
							if (questionnaireCollectActivity.m_Data == null)
							{
								goto IL_013d;
							}
							num2 = 3;
							continue;
						case 10:
							((ETTask)(awaiter)).GetResult();
							break;
						case 12:
							num3 = num4;
							surveyPopupSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<SurveyPopupSDKModule>();
							num2 = ((surveyPopupSDKModule == null) ? 1 : 11);
							continue;
						case 9:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0259;
						case 7:
							num5 = questionnaireCollectActivity.m_Current.QuestionnaireKey;
							goto IL_029d;
						case 2:
							num2 = ((questionnaireCollectActivity.m_Current.QuestionnaireKey > ExprUtility.Multiply((-1691519837), (0))) ? 7 : 5);
							continue;
						case 8:
							awaiter = ((ETTask)(((QuestionnaireCollectActivity)(questionnaireCollectActivity)).ClaimRewardAsync())).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0259;
						case 3:
							num2 = ((questionnaireCollectActivity.m_Current.State == (QuestionnaireState)(1)) ? 8 : 14);
							continue;
						case 5:
							num5 = questionnaireCollectActivity.m_Current.TaskId;
							goto IL_029d;
						case 6:
							Log.LogWarning((string)("[Act][Questionnaire] 点击填写/领奖时数据为空"));
							break;
						case 14:
							if (questionnaireCollectActivity.m_Current.State == QuestionnaireState.Fill)
							{
								num2 = 2;
								continue;
							}
							break;
						default:
							if (questionnaireCollectActivity.m_Current != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_013d;
						case 11:
							{
								((SurveyPopupSDKModule)(surveyPopupSDKModule)).OpenQuestionnairePopup((num3), (string)(questionnaireCollectActivity.m_Current.Url));
								break;
							}
							IL_0259:
							num2 = 10;
							continue;
							IL_013d:
							num2 = 6;
							continue;
							IL_029d:
							num4 = num5;
							num2 = 12;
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
		private struct <RefreshDetailIfNeeded>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public QuestionnaireCollectActivity <>4__this;

			private ActivityCenterComponent <comp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				QuestionnaireCollectActivity questionnaireCollectActivity = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00c6;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							if (questionnaireCollectActivity.m_RequestingDetail)
							{
								goto end_IL_0034;
							}
							num2 = 3;
							continue;
						case 2:
							questionnaireCollectActivity.m_RequestingDetail = (byte)(1) != 0;
							break;
						case 1:
							<comp>5__2 = ((QuestionnaireCollectActivity)(questionnaireCollectActivity)).GetActivityCenter();
							if (<comp>5__2 == null)
							{
								goto end_IL_0034;
							}
							num2 = 2;
							continue;
						case 3:
							if (questionnaireCollectActivity.m_Data == null)
							{
								goto end_IL_0034;
							}
							num2 = 1;
							continue;
						}
						goto IL_00c6;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_00c6:
					try
					{
						num2 = ((num != 0) ? 6 : 2);
						ETTask<bool> eTTask = default;
						ActivityData activityData = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01e5;
							default:
								eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(<comp>5__2)).RequestActDetail((questionnaireCollectActivity.m_Data.ActId)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_01e5;
							case 0:
								questionnaireCollectActivity.m_Data = activityData;
								goto IL_0162;
							case 5:
								if (((ETTask<bool>)(eTTask)).GetResult())
								{
									num2 = 3;
									continue;
								}
								break;
							case 4:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								activityData = ((ActivityCenterComponent)(<comp>5__2)).GetActivity((questionnaireCollectActivity.m_Data.ActId));
								if (activityData != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0162;
							case 1:
								{
									((QuestionnaireCollectActivity)(questionnaireCollectActivity)).RefreshAll();
									break;
								}
								IL_01e5:
								num2 = 5;
								continue;
								IL_0162:
								num2 = 1;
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
							case 0:
								questionnaireCollectActivity.m_RequestingDetail = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<comp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<comp>5__2 = null;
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

		private const int ActivityNameTextId = 1500026;

		private const int ActivitySubDescTextId = 1500027;

		private const int ActivityRuleDescTextId = 1500028;

		private const int ClaimBtnTextId = 1500084;

		private const int FillBtnTextId = 1500029;

		private const int DoneBtnTextId = 1500030;

		private const int TodayDeadlineTextId = 1500216;

		private const int RoleCreateRedCountdownDay = 0;

		private const long RedCountdownThresholdMs = 3600000L;

		private ActivityData m_Data;

		private QuestionnaireDisplayData m_Current;

		private int m_CountdownGuid;

		private CountDownMgr.TimerCallback m_CountdownTick;

		private bool m_Claiming;

		private bool m_RequestingDetail;

		private bool m_ClosedByExpire;

		private static QuestionnaireCollectActivity s_Active;

		protected override void Initialize()
		{
			m_CountdownTick = OnCountdown;
		}

		protected override void OnEnable()
		{
			s_Active = this;
			((QuestionnaireCollectActivity)(this)).BindButton();
			((QuestionnaireCollectActivity)(this)).BindHelpButton();
			((QuestionnaireCollectActivity)(this)).RestartCountdown();
			((ETTask)(((QuestionnaireCollectActivity)(this)).RefreshDetailIfNeeded())).Coroutine();
		}

		protected override void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (s_Active == this)
					{
						s_Active = null;
					}
					break;
				case 1:
					((QuestionnaireCollectActivity)(this)).UnbindButton();
					((QuestionnaireCollectActivity)(this)).UnbindHelpButton();
					((QuestionnaireCollectActivity)(this)).StopCountdown();
					return;
				}
				num = 1;
			}
		}

		protected override void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (s_Active == this)
					{
						s_Active = null;
					}
					break;
				case 1:
					((QuestionnaireCollectActivity)(this)).StopCountdown();
					return;
				}
				num = 1;
			}
		}

		public ETTask OnOpen()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30153), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			return ((QuestionnaireCollectActivity)(this)).RefreshDetailIfNeeded();
		}

		public void SetActivity(ActivityData data)
		{
			int num = 0;
			QuestionnaireCollectActivity questionnaireCollectActivity3 = default;
			QuestionnaireCollectActivity questionnaireCollectActivity = default;
			object obj = default;
			while (true)
			{
				QuestionnaireCollectActivity questionnaireCollectActivity2;
				object obj2;
				switch (num)
				{
				case 1:
					questionnaireCollectActivity2 = questionnaireCollectActivity3;
					obj2 = null;
					goto IL_006e;
				case 3:
					questionnaireCollectActivity2 = questionnaireCollectActivity3;
					obj2 = data.Skin;
					goto IL_006e;
				case 2:
					{
						ActivitySkinApplier.ApplyViewSkin((BaseComponent)(questionnaireCollectActivity), (ActivitySkin)(obj));
						((QuestionnaireCollectActivity)(this)).RefreshAll();
						return;
					}
					IL_006e:
					obj = obj2;
					questionnaireCollectActivity = questionnaireCollectActivity2;
					num = 2;
					continue;
				}
				m_Data = data;
				m_ClosedByExpire = (byte)(0) != 0;
				QuestionnaireCollectActivity.ApplyQuestionnaireSkinFallback((ActivityData)(data));
				if (data == null)
				{
					questionnaireCollectActivity3 = this;
					num = 1;
				}
				else
				{
					questionnaireCollectActivity3 = this;
					num = 3;
				}
			}
		}

		public void RefreshAll()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					((QuestionnaireCollectActivity)(this)).ApplyContent();
					((QuestionnaireCollectActivity)(this)).RestartCountdown();
					if (m_Current.State == (QuestionnaireState)2)
					{
						num = 5;
						break;
					}
					return;
				default:
					if (m_Data == null)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					if (m_Data.Detail == null)
					{
						return;
					}
					num = 0;
					break;
				case 5:
					((QuestionnaireCollectActivity)(this)).CloseRedDotIfNothingClaimable();
					return;
				case 3:
					m_Current = QuestionnaireDataHelper.SelectCurrent((ActivityData)(m_Data));
					num = ((m_Current != null) ? 4 : 2);
					break;
				case 0:
					((QuestionnaireCollectActivity)(this)).HandleNoQuestionnaire();
					return;
				}
			}
		}

		public static void OnActRedDotPushed(List<int> actIds)
		{
			int num = 1;
			int num2 = default;
			ActivityData data = default;
			QuestionnaireCollectActivity questionnaireCollectActivity = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((actIds[num2] != data.ActId) ? 4 : 0);
					break;
				case 5:
					if (num2 >= actIds.Count)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007f;
				case 3:
					num2 = 0;
					goto IL_007f;
				case 0:
					((ETTask)(((QuestionnaireCollectActivity)(questionnaireCollectActivity)).RefreshDetailIfNeeded())).Coroutine();
					return;
				case 6:
					data = questionnaireCollectActivity.m_Data;
					if (data == null)
					{
						return;
					}
					num = 3;
					break;
				default:
					{
						questionnaireCollectActivity = s_Active;
						if (questionnaireCollectActivity != null && actIds != null)
						{
							num = 6;
							break;
						}
						return;
					}
					IL_007f:
					num = 5;
					break;
				}
			}
		}

		private void ApplyContent()
		{
			int num = 8;
			QuestionnaireCollectActivity questionnaireCollectActivity10 = default;
			int num7 = default;
			bool flag2 = default;
			QuestionnaireCollectActivity questionnaireCollectActivity5 = default;
			QuestionnaireCollectActivity questionnaireCollectActivity2 = default;
			bool flag = default;
			QuestionnaireCollectActivity questionnaireCollectActivity3 = default;
			QuestionnaireCollectActivity questionnaireCollectActivity6 = default;
			Btn_Common_Mid btn_Common_Mid4 = default;
			QuestionnaireCollectActivity questionnaireCollectActivity9 = default;
			int num6 = default;
			Btn_Common_Mid btn_Common_Mid3 = default;
			Btn_Common_Mid btn_Common_Mid = default;
			int num2 = default;
			while (true)
			{
				QuestionnaireCollectActivity questionnaireCollectActivity8;
				int num5;
				QuestionnaireCollectActivity questionnaireCollectActivity7;
				int num4;
				Btn_Common_Mid btn_Common_Mid5;
				int num3;
				switch (num)
				{
				case 19:
					((QuestionnaireCollectActivityBase)(questionnaireCollectActivity10)).ApplyStateClaimStatus((QuestionnaireCollectActivityBase.EClaimStatus)(num7));
					if (!flag2)
					{
						questionnaireCollectActivity5 = this;
						num = 15;
					}
					else
					{
						questionnaireCollectActivity5 = this;
						num = 4;
					}
					break;
				case 5:
				{
					QuestionnaireCollectActivity questionnaireCollectActivity = questionnaireCollectActivity2;
					if (!flag)
					{
						questionnaireCollectActivity3 = questionnaireCollectActivity;
						num = 16;
					}
					else
					{
						questionnaireCollectActivity3 = questionnaireCollectActivity;
						num = 17;
					}
					break;
				}
				default:
					if (m_Current == null)
					{
						return;
					}
					num = 7;
					break;
				case 1:
					questionnaireCollectActivity8 = questionnaireCollectActivity2;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02ca;
				case 9:
					questionnaireCollectActivity7 = questionnaireCollectActivity6;
					num4 = 2;
					goto IL_030d;
				case 7:
					((TMP_Text)(((QuestionnaireCollectActivityBase)(this)).u_ComTxt_CountdownTextMeshProUGUI)).text = (string)(string.Empty);
					((QuestionnaireCollectActivityBase)(this)).ApplyStateTimeColor((QuestionnaireCollectActivityBase.ETimeColor)(0));
					if (m_Current.RewardItemId > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_017a;
				case 4:
					questionnaireCollectActivity7 = questionnaireCollectActivity5;
					num4 = 0;
					goto IL_030d;
				case 0:
					((Item_CommonItem_1_Big)(((QuestionnaireCollectActivityBase)(this)).u_UIItem_CommonItem_1_Big)).SetCommissionReward((m_Current.RewardItemId), ((int)m_Current.RewardCount));
					goto IL_017a;
				case 10:
					questionnaireCollectActivity7 = questionnaireCollectActivity6;
					num4 = 1;
					goto IL_030d;
				case 12:
					btn_Common_Mid5 = btn_Common_Mid4;
					num3 = 1500030;
					goto IL_0350;
				case 17:
					questionnaireCollectActivity8 = questionnaireCollectActivity3;
					num5 = 2;
					goto IL_02ca;
				case 13:
					((QuestionnaireCollectActivity)(this)).ApplyCurrentQuestionnaireTitle((string)(m_Current.Title));
					flag2 = m_Current.State == (QuestionnaireState)(1);
					flag = m_Current.State == (QuestionnaireState)2;
					if (!flag2)
					{
						questionnaireCollectActivity2 = this;
						num = 5;
					}
					else
					{
						questionnaireCollectActivity2 = this;
						num = 1;
					}
					break;
				case 2:
				{
					((QuestionnaireCollectActivityBase)(questionnaireCollectActivity9)).ApplyStatetype((QuestionnaireCollectActivityBase.Etype)(num6));
					Btn_Common_Mid btn_Common_Mid6 = ((QuestionnaireCollectActivityBase)(this)).u_UIBtn_Common_Mid;
					if (!flag2)
					{
						btn_Common_Mid3 = btn_Common_Mid6;
						num = 14;
					}
					else
					{
						btn_Common_Mid3 = btn_Common_Mid6;
						num = 3;
					}
					break;
				}
				case 6:
					if (m_Current.RewardCount > 0)
					{
						num = 0;
						break;
					}
					goto IL_017a;
				case 16:
					questionnaireCollectActivity8 = questionnaireCollectActivity3;
					num5 = 0;
					goto IL_02ca;
				case 15:
				{
					QuestionnaireCollectActivity questionnaireCollectActivity4 = questionnaireCollectActivity5;
					if (!flag)
					{
						questionnaireCollectActivity6 = questionnaireCollectActivity4;
						num = 10;
					}
					else
					{
						questionnaireCollectActivity6 = questionnaireCollectActivity4;
						num = 9;
					}
					break;
				}
				case 18:
					btn_Common_Mid5 = btn_Common_Mid4;
					num3 = 1500029;
					goto IL_0350;
				case 3:
					btn_Common_Mid5 = btn_Common_Mid3;
					num3 = ExprUtility.Multiply((1474066071), (308905068));
					goto IL_0350;
				case 14:
				{
					Btn_Common_Mid btn_Common_Mid2 = btn_Common_Mid3;
					if (!flag)
					{
						btn_Common_Mid4 = btn_Common_Mid2;
						num = 18;
					}
					else
					{
						btn_Common_Mid4 = btn_Common_Mid2;
						num = 12;
					}
					break;
				}
				case 11:
					{
						((Btn_Common_Mid)(btn_Common_Mid)).SetBtnName((string)(Lang.GetText((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
						return;
					}
					IL_017a:
					num = 13;
					break;
					IL_030d:
					num6 = num4;
					questionnaireCollectActivity9 = questionnaireCollectActivity7;
					num = 2;
					break;
					IL_02ca:
					num7 = num5;
					questionnaireCollectActivity10 = questionnaireCollectActivity8;
					num = 19;
					break;
					IL_0350:
					num2 = num3;
					btn_Common_Mid = btn_Common_Mid5;
					num = 11;
					break;
				}
			}
		}

		private void BindButton()
		{
			((Btn_Common_Mid)(((QuestionnaireCollectActivityBase)(this)).u_UIBtn_Common_Mid)).RemoveAllBtnAction();
			((Btn_Common_Mid)(((QuestionnaireCollectActivityBase)(this)).u_UIBtn_Common_Mid)).SetBtnAction((UnityAction)(new UnityAction(OnMainButtonClick)));
			((Item_CommonItem_1_Big)(((QuestionnaireCollectActivityBase)(this)).u_UIItem_CommonItem_1_Big)).SetItemClick((System.Action)(new System.Action(ClickIiem)));
		}

		private void ClickIiem()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ETTask)(((QuestionnaireCollectActivity)(this)).ClaimRewardAsync())).Coroutine();
					return;
				case 3:
					num = ((m_Current.State != (QuestionnaireState)(1)) ? 1 : 2);
					continue;
				case 1:
					((QuestionnaireCollectActivity)(this)).ShowRewardItemTips();
					return;
				}
				if (m_Current == null)
				{
					return;
				}
				num = 3;
			}
		}

		private void ShowRewardItemTips()
		{
			int num = 4;
			QuestionnaireDisplayData questionnaireDisplayData = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num3 = questionnaireDisplayData.RewardItemId;
					goto IL_007a;
				case 1:
					num2 = num4;
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					num3 = 0;
					goto IL_007a;
				case 2:
					{
						UITipsPanelHelper.ShowItemTips((RectTransform)(((QuestionnaireCollectActivityBase)(this)).u_UIItem_CommonItem_1_Big.OwnerRectTransform), (num2), (TipsAlignCorner)(ExprUtility.Xor((-2097817526), (-2097817525))), (TipsAlignDir)(0), (((byte)(0))) != 0, (default));
						return;
					}
					IL_007a:
					num4 = num3;
					num = 1;
					continue;
				}
				QuestionnaireDisplayData current = m_Current;
				if (current == null)
				{
					questionnaireDisplayData = current;
					num = 0;
				}
				else
				{
					questionnaireDisplayData = current;
					num = 3;
				}
			}
		}

		private void UnbindButton()
		{
			((Btn_Common_Mid)(((QuestionnaireCollectActivityBase)(this)).u_UIBtn_Common_Mid)).RemoveAllBtnAction();
		}

		private void BindHelpButton()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((QuestionnaireCollectActivityBase)(this)).u_ComBtn_HelpUIButton) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((UnityEngine.Events.UnityEvent)(((Button)(((QuestionnaireCollectActivityBase)(this)).u_ComBtn_HelpUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickRule)));
					return;
				}
				num = 0;
			}
		}

		private void UnbindHelpButton()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((QuestionnaireCollectActivityBase)(this)).u_ComBtn_HelpUIButton) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((UnityEngine.Events.UnityEvent)(((Button)(((QuestionnaireCollectActivityBase)(this)).u_ComBtn_HelpUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickRule)));
					return;
				}
				num = 1;
			}
		}

		private void OnClickRule()
		{
			int num = 6;
			object obj3 = default;
			ActivityData activityData = default;
			<>c__DisplayClass32_0 obj = default;
			int num2 = default;
			while (true)
			{
				object obj2;
				int num3;
				switch (num)
				{
				case 1:
					if (obj3 == null)
					{
						return;
					}
					num = 4;
					break;
				case 5:
					obj2 = null;
					goto IL_00e7;
				case 0:
					num3 = ((CActConfig)(m_Data.Cfg)).Desc;
					goto IL_00f5;
				case 3:
					obj2 = activityData.Cfg;
					goto IL_00e7;
				default:
				{
					obj = new <>c__DisplayClass32_0();
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 5;
					}
					else
					{
						activityData = data;
						num = 3;
					}
					break;
				}
				case 4:
					if (((CActConfig)(m_Data.Cfg)).Desc <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num3 = 1500028;
						goto IL_00f5;
					}
					num = 0;
					break;
				case 2:
					{
						List<TextParagraph> list = Lang.GetTextParagraphs((string)(Lang.GetText((num2), (((byte)(0))) != 0)));
						obj.contentList = new List<(string, string)>(list.Count);
						List<TextParagraph>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0191:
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
										goto end_IL_0146;
									}
									TextParagraph current = enumerator.Current;
									obj.contentList.Add((current.Title, current.Content));
									goto IL_0191;
									continue;
									end_IL_0146:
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
							Style = (MessageBoxStyle)(4),
							CloseOnClickBackground = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
							PopupState = (CommonPopupState)2,
							ContentPrefabPath = "VGameUI/Common/Prefabs/Item/ScrollRulesGroup.prefab",
							UIType = typeof(ScrollRulesGroup),
							SetupUIAction = obj.<OnClickRule>b__0
						};
						TraceRt.ViewEnter((325617311 ^ 0xE8CD6E3));
						UIHelper.ShowPopup((PopupData)(popupData));
						TraceRt.ViewExit();
						return;
					}
					IL_00f5:
					num2 = num3;
					num = 2;
					break;
					IL_00e7:
					obj3 = obj2;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnMainButtonClick>d__33))]
		private void OnMainButtonClick()
		{
			<OnMainButtonClick>d__33 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<ClaimRewardAsync>d__34))]
		private unsafe ETTask ClaimRewardAsync()
		{
			<ClaimRewardAsync>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshDetailIfNeeded>d__35))]
		private unsafe ETTask RefreshDetailIfNeeded()
		{
			<RefreshDetailIfNeeded>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void RestartCountdown()
		{
			int num = 7;
			object obj = default;
			ActivityData activityData = default;
			long num3 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 8:
					if (obj != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					if (m_Current == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					num = ((!QuestionnaireCollectActivity.IsRoleCreateQuestionnaire((ActivityData)(m_Data))) ? 2 : 6);
					continue;
				case 6:
					((QuestionnaireCollectActivity)(this)).RefreshRoleCreateCountdownText();
					return;
				case 3:
					obj2 = activityData.Cfg;
					goto IL_011e;
				case 5:
					((QuestionnaireCollectActivity)(this)).HandleExpired();
					return;
				case 9:
					obj2 = null;
					goto IL_011e;
				case 2:
					num3 = ((QuestionnaireCollectActivity)(this)).RefreshCountdownText();
					num = ((num3 <= 0) ? 5 : 4);
					continue;
				case 4:
					{
						long num2 = (num3 + 999) / (1000);
						((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref m_CountdownGuid, (num2), (-690150853), (CountDownMgr.TimerCallback)(m_CountdownTick), (((byte)(0))) != 0);
						return;
					}
					IL_011e:
					obj = obj2;
					num = 8;
					continue;
				}
				((QuestionnaireCollectActivity)(this)).StopCountdown();
				ActivityData data = m_Data;
				if (data == null)
				{
					activityData = data;
					num = 9;
				}
				else
				{
					activityData = data;
					num = 3;
				}
			}
		}

		private unsafe void StopCountdown()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_CountdownGuid == 0)
					{
						return;
					}
					break;
				case 1:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove(ref m_CountdownGuid);
					return;
				}
				num = 1;
			}
		}

		private void OnCountdown(double residueTime, double elapseTime, double totalTime)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((QuestionnaireCollectActivity)(this)).StopCountdown();
					((QuestionnaireCollectActivity)(this)).HandleExpired();
					return;
				}
				if (((QuestionnaireCollectActivity)(this)).RefreshCountdownText() <= 0)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private static bool IsRoleCreateQuestionnaire(ActivityData data)
		{
			object obj = data?.Cfg;
			CActConfig cActConfig = default;
						goto __obf_state_1123_default;
			__obf_state_1123_2:
				if (((CActConfig)(cActConfig)).RoleLoginBegin > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1123_3;
				}
				goto IL_007b;
			__obf_state_1123_default:
				cActConfig = (CActConfig)obj;
				if (cActConfig != null)
				{
					goto __obf_state_1123_2;
				}
				goto IL_007b;
			__obf_state_1123_3:
				return ((CActConfig)(cActConfig)).RoleLoginEnd > 0;
			__obf_state_1123_1:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_007b:
				goto __obf_state_1123_1;


		}

		private void RefreshRoleCreateCountdownText()
		{
			int num = 13;
			ActivityData activityData = default;
			ZoneAct5Detail zoneAct5Detail = default;
			object obj3 = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			QuestionnaireCollectActivity questionnaireCollectActivity2 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			int num3 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			QuestionnaireCollectActivity questionnaireCollectActivity = default;
			int num2 = default;
			while (true)
			{
				object obj2;
				QuestionnaireCollectActivity questionnaireCollectActivity3;
				int num4;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				default:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 5;
					}
					else
					{
						activityData = data;
						num = 12;
					}
					break;
				}
				case 5:
					obj2 = null;
					goto IL_01c7;
				case 6:
					zoneAct5Detail = (ZoneAct5Detail)obj3;
					num = ((zoneAct5Detail != null) ? 4 : 8);
					break;
				case 8:
					((TMP_Text)(((QuestionnaireCollectActivityBase)(this)).u_ComTxt_CountdownTextMeshProUGUI)).text = (string)(string.Empty);
					((QuestionnaireCollectActivityBase)(this)).ApplyStateTimeColor((QuestionnaireCollectActivityBase.ETimeColor)(0));
					return;
				case 7:
					obj2 = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act5Detail;
					goto IL_01c7;
				case 12:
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
						num = 7;
					}
					break;
				}
				case 9:
					questionnaireCollectActivity3 = questionnaireCollectActivity2;
					num4 = 1;
					goto IL_0217;
				case 1:
					textMeshProUGUI = textMeshProUGUI2;
					text = $"{num3}天";
					goto IL_01ee;
				case 4:
				{
					num3 = ((ZoneAct5Detail)(zoneAct5Detail)).RemainDay;
					TextMeshProUGUI textMeshProUGUI4 = ((QuestionnaireCollectActivityBase)(this)).u_ComTxt_CountdownTextMeshProUGUI;
					if (num3 <= 0)
					{
						textMeshProUGUI2 = textMeshProUGUI4;
						num = 3;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI4;
						num = 1;
					}
					break;
				}
				case 0:
					obj2 = null;
					goto IL_01c7;
				case 11:
					questionnaireCollectActivity3 = questionnaireCollectActivity2;
					num4 = 0;
					goto IL_0217;
				case 10:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj);
					if (num3 > 0)
					{
						questionnaireCollectActivity2 = this;
						num = 11;
					}
					else
					{
						questionnaireCollectActivity2 = this;
						num = 9;
					}
					break;
				case 3:
					textMeshProUGUI = textMeshProUGUI2;
					text = Lang.GetText((1500216), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_01ee;
				case 2:
					{
						((QuestionnaireCollectActivityBase)(questionnaireCollectActivity)).ApplyStateTimeColor((QuestionnaireCollectActivityBase.ETimeColor)(num2));
						return;
					}
					IL_01c7:
					obj3 = obj2;
					num = 6;
					break;
					IL_01ee:
					obj = text;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 10;
					break;
					IL_0217:
					num2 = num4;
					questionnaireCollectActivity = questionnaireCollectActivity3;
					num = 2;
					break;
				}
			}
		}

		private long RefreshCountdownText()
		{
			int num = 2;
			object obj = default;
			QuestionnaireCollectActivity questionnaireCollectActivity3 = default;
			ActivityData activityData = default;
			long num3 = default;
			QuestionnaireCollectActivity questionnaireCollectActivity = default;
			int num2 = default;
			while (true)
			{
				QuestionnaireCollectActivity questionnaireCollectActivity2;
				int num4;
				object obj2;
				switch (num)
				{
				case 1:
					if (obj != null)
					{
						num = 6;
						break;
					}
					goto IL_0200;
				case 11:
					((TMP_Text)(((QuestionnaireCollectActivityBase)(this)).u_ComTxt_CountdownTextMeshProUGUI)).text = (string)(string.Empty);
					((QuestionnaireCollectActivityBase)(this)).ApplyStateTimeColor((QuestionnaireCollectActivityBase.ETimeColor)(0));
					return 0;
				case 5:
					questionnaireCollectActivity2 = questionnaireCollectActivity3;
					num4 = 0;
					goto IL_0260;
				case 6:
					if (((CActConfig)(m_Data.Cfg)).EndTime <= 0)
					{
						goto IL_0200;
					}
					num = 9;
					break;
				case 10:
					obj2 = null;
					goto IL_0239;
				case 3:
					obj2 = activityData.Cfg;
					goto IL_0239;
				case 0:
				{
					TimeSpan timeSpan = TimeSpan.FromMilliseconds(num3);
					((TMP_Text)(((QuestionnaireCollectActivityBase)(this)).u_ComTxt_CountdownTextMeshProUGUI)).text = (string)($"{timeSpan.Days}天{timeSpan.Hours}小时{timeSpan.Minutes}分钟");
					if (num3 > 3600000)
					{
						questionnaireCollectActivity3 = this;
						num = 5;
					}
					else
					{
						questionnaireCollectActivity3 = this;
						num = 4;
					}
					break;
				}
				case 9:
					num3 = ExprUtility.Multiply((((CActConfig)(m_Data.Cfg)).EndTime), (1000)) - TimeHelper.ServerNow();
					num = ((num3 > 0) ? 0 : 11);
					break;
				case 4:
					questionnaireCollectActivity2 = questionnaireCollectActivity3;
					num4 = 1;
					goto IL_0260;
				default:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 10;
					}
					else
					{
						activityData = data;
						num = 3;
					}
					break;
				}
				case 7:
					((TMP_Text)(((QuestionnaireCollectActivityBase)(this)).u_ComTxt_CountdownTextMeshProUGUI)).text = (string)(string.Empty);
					((QuestionnaireCollectActivityBase)(this)).ApplyStateTimeColor((QuestionnaireCollectActivityBase.ETimeColor)(0));
					return 0;
				case 8:
					{
						((QuestionnaireCollectActivityBase)(questionnaireCollectActivity)).ApplyStateTimeColor((QuestionnaireCollectActivityBase.ETimeColor)(num2));
						return num3;
					}
					IL_0200:
					num = 7;
					break;
					IL_0260:
					num2 = num4;
					questionnaireCollectActivity = questionnaireCollectActivity2;
					num = 8;
					break;
					IL_0239:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		private void HandleNoQuestionnaire()
		{
			((TMP_Text)(((QuestionnaireCollectActivityBase)(this)).u_ComTxt_CountdownTextMeshProUGUI)).text = (string)(string.Empty);
			((QuestionnaireCollectActivityBase)(this)).ApplyStateTimeColor((QuestionnaireCollectActivityBase.ETimeColor)(ExprUtility.Multiply((-1691519837), (0))));
			((QuestionnaireCollectActivity)(this)).HideActivityEntry();
		}

		private void HandleExpired()
		{
			((QuestionnaireCollectActivity)(this)).HideActivityEntry();
		}

		private void CloseRedDotIfNothingClaimable()
		{
			ActivityCenterComponent activityCenterComponent = default;
			ActivityData activityData = default;
						goto __obf_state_1124_default;
			__obf_state_1124_2:
				if (m_Data != null)
				{
					goto __obf_state_1124_3;
				}
				return;
			__obf_state_1124_default:
				activityCenterComponent = ((QuestionnaireCollectActivity)(this)).GetActivityCenter();
				if (activityCenterComponent != null)
				{
					goto __obf_state_1124_2;
				}
				return;
			__obf_state_1124_1:
				if (!((ActivityCenterComponent)(activityCenterComponent)).HasClaimableTask((ActivityData)(activityData)))
				{
					goto __obf_state_1124_4;
				}
				return;
			__obf_state_1124_4:
				((ActivityCenterComponent)(activityCenterComponent)).CloseActRedDot((activityData.ActId));
				return;
			__obf_state_1124_3:
				activityData = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((m_Data.ActId));
				if (activityData != null)
				{
					goto __obf_state_1124_1;
				}
				return;


		}

		private void HideActivityEntry()
		{
			ActivityCenterComponent activityCenterComponent = default;
						goto __obf_state_1125_default;
			__obf_state_1125_1:
				m_ClosedByExpire = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				m_Data.IsServerVisible = (byte)(0) != 0;
				activityCenterComponent = ((QuestionnaireCollectActivity)(this)).GetActivityCenter();
				if (activityCenterComponent == null)
				{
					return;
				}
				goto __obf_state_1125_0;
			__obf_state_1125_default:
				if (m_ClosedByExpire)
				{
					return;
				}
				goto __obf_state_1125_3;
			__obf_state_1125_3:
				if (m_Data == null)
				{
					return;
				}
				goto __obf_state_1125_1;
			__obf_state_1125_0:
				{
					((ActivityCenterComponent)(activityCenterComponent)).RefreshAllStatus();
					((ActivityCenterComponent)(activityCenterComponent)).RefreshSortedList();
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((175342376));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
					TraceRt.ViewExit();
					return;
				}


		}

		private ActivityCenterComponent GetActivityCenter()
		{
			return ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
		}

		private static void ApplyQuestionnaireSkinFallback(ActivityData data)
		{
			if (data == null)
			{
				return;
			}
			ActivityData activityData = default;
						goto __obf_state_1126_default;
			__obf_state_1126_2:
				activityData.Skin = new ActivitySkin
				{
					ActId = data.ActId
				};
				goto IL_00d2;
			__obf_state_1126_7:
				data.Skin.SubDescId = 1500027;
				goto IL_00a6;
			__obf_state_1126_4:
				if (data.Skin.SubDescId <= 0)
				{
					goto __obf_state_1126_7;
				}
				goto IL_00a6;
			__obf_state_1126_6:
				data.Skin.DescId = 1500028;
				return;
			__obf_state_1126_default:
				activityData = data;
				if (activityData.Skin == null)
				{
					goto __obf_state_1126_2;
				}
				goto IL_00d2;
			__obf_state_1126_1:
				data.Skin.NameId = 1500026;
				goto IL_00dd;
			__obf_state_1126_3:
				if (data.Skin.NameId <= 0)
				{
					goto __obf_state_1126_1;
				}
				goto IL_00dd;
			__obf_state_1126_0:
				{
					if (data.Skin.DescId <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1126_6;
					}
					return;
				}
			IL_00a6:
				goto __obf_state_1126_0;
			IL_00dd:
				goto __obf_state_1126_4;
			IL_00d2:
				goto __obf_state_1126_3;


		}

		private void ApplyCurrentQuestionnaireTitle(string title)
		{
			string text = QuestionnaireCollectActivity.ResolveQuestionnaireTitle((string)(title));
			((TMP_Text)(((QuestionnaireCollectActivityBase)(this)).u_ComTxt_LabelTextMeshProUGUI)).text = (string)(text);
		}

		private static string ResolveQuestionnaireTitle(string raw)
		{
			int result = default;
						goto __obf_state_1127_default;
			__obf_state_1127_default:
				if (!string.IsNullOrEmpty(raw))
				{
					goto __obf_state_1127_1;
				}
				return string.Empty;
			__obf_state_1127_1:
				if (int.TryParse(raw, out result))
				{
					goto __obf_state_1127_2;
				}
				return raw;
			__obf_state_1127_2:
				return Lang.GetText((result), (((byte)(0))) != 0);


		}
	}
}
