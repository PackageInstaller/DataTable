namespace VGame.YIUI.CultivationSurvey
{
	public sealed class CultivationSurveyItem2 : CultivationSurveyItem2Base, ICultivationSurveyItem
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<Cfg.Cultivation.InquiryRewardBase> <>9__27_0;

			internal bool <OnEventClickRewardPreviewAction>b__27_0(Cfg.Cultivation.InquiryRewardBase reward)
			{
				return ((Cfg.Cultivation.InquiryRewardBase)(reward)).ValueCase == (Cfg.Cultivation.InquiryRewardBase.ValueOneofCase)(4);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass28_0
		{
			public int scriptID;

			internal void <MessageBoxCallback>b__0(bool _)
			{
				((ETTask)(DungeonPrepFlow.Enter((scriptID), (((byte)(0))) != 0, (((byte)(0))) != 0, (DungeonGuideFlow)(null), (CommissionAgainLineup)(null)))).Coroutine();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MessageBoxCallback2>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> close;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e0;
						default:
							eTTask = ((ETTask)(close())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00e0;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e0:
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
		private struct <MessageBoxCallback>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxStyle arg1;

			public Func<ETTask> close;

			public CultivationSurveyItem2 <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSurveyItem2 cultivationSurveyItem = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 6, 
						0 => 9, 
						1 => 13, 
						_ => 4, 
					};
					ETTask eTTask = default;
					<>c__DisplayClass28_0 obj = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(eTTask)).GetResult();
							break;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0110;
						case 10:
							if (arg1 == (MessageBoxStyle)2)
							{
								num2 = 14;
								continue;
							}
							break;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (cultivationSurveyItem._detailData == null)
							{
								break;
							}
							num2 = 3;
							continue;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CultivationSurveyPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0110;
						case 7:
							obj.scriptID = ((CultivationCycleScriptDetailData)(cultivationSurveyItem._detailData)).ScriptID;
							CultivationViewUtil.HandleCultivationScriptCost((obj.scriptID), (Action<bool>)(new Action<bool>(obj.<MessageBoxCallback>b__0)), (string)("当前电量不足\n完成比赛时<color=#E5409B>无法获取结算奖励</color>\n\n仍可体验剧情、探索分支、完成部分成就"), (string)(null), (((byte)(1))) != 0);
							break;
						default:
							num2 = ((arg1 != (MessageBoxStyle)(1)) ? 10 : 2);
							continue;
						case 2:
							eTTask = ((ETTask)(close())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_032a;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_032a;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0156;
						case 14:
							eTTask = ((ETTask)(close())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0156;
						case 3:
							{
								obj = new <>c__DisplayClass28_0();
								switch (((CultivationCycleScriptDetailData)(cultivationSurveyItem._detailData)).ScriptStatus)
								{
								case EnumCultivateScriptStatus.ECultivateScriptStatusUnlock:
									num2 = 7;
									continue;
								case EnumCultivateScriptStatus.ECultivateScriptStatusLocked:
								case EnumCultivateScriptStatus.ECultivateScriptStatusCanUnlock:
									break;
								}
								break;
							}
							IL_0156:
							num2 = 1;
							continue;
							IL_032a:
							num2 = 12;
							continue;
							IL_0110:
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
		private struct <OnEventClickReceiveRewardAction>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSurveyItem2 <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSurveyItem2 cultivationSurveyItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 4);
					ETTask<NetworkResult<ZoneCultivateInquiryStoryRewardResp>> eTTask = default;
					ScenarioComponent scenarioComponent = default;
					object obj2 = default;
					int num5 = default;
					Scene scene = default;
					System.Action action = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						int num6;
						int num7;
						int num8;
						object obj;
						switch (num2)
						{
						case 3:
						{
							NetworkResult<ZoneCultivateInquiryStoryRewardResp> networkResult = ((ETTask<NetworkResult<ZoneCultivateInquiryStoryRewardResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneCultivateInquiryStoryRewardResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 11;
								break;
							}
							goto end_IL_0037;
						}
						case 15:
							scenarioComponent = (ScenarioComponent)obj2;
							num6 = 38;
							if (scenarioComponent != null)
							{
								num5 = num6;
								num2 = 2;
								break;
							}
							goto IL_0420;
						case 12:
							num7 = num5;
							num8 = 1;
							goto IL_043c;
						case 11:
						{
							((CultivationSurveyItem2)(cultivationSurveyItem)).SetReceived();
							cultivationSurveyItem._bigStoryInfo.Status = 3;
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 7;
							}
							else
							{
								scene = clientScene;
								num2 = 14;
							}
							break;
						}
						case 6:
						{
							PopupData popupData = new PopupData
							{
								Title = "奖励内容",
								UIType = typeof(Item_SurveyAwardList),
								ContentPrefabPath = "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyAwardList.prefab",
								DependentItems = new List<string> { "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyRewardCoreBox.prefab", "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyRewardCard.prefab" },
								SetupUIAction = cultivationSurveyItem.SetupUIAction2,
								Style = (MessageBoxStyle)(4),
								PopupState = (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525)),
								Callback = cultivationSurveyItem.MessageBoxCallback2
							};
							TraceRt.ViewEnter((ExprUtility.Add((1441061413), (-996528243))));
							UIHelper.ShowPopup((PopupData)(popupData));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						default:
							if (cultivationSurveyItem._data.Status == (EnumCultivateInquiryStoryStatus)2)
							{
								num2 = 0;
								break;
							}
							goto end_IL_0037;
						case 13:
							num7 = num5;
							num8 = 0;
							goto IL_043c;
						case 10:
							action();
							goto case 9;
						case 7:
							obj = null;
							goto IL_0404;
						case 9:
							num2 = 6;
							break;
						case 2:
							num6 = num5;
							if (!((ScenarioComponent)(scenarioComponent)).HasAnySurveyRewardCanReceive())
							{
								goto IL_0420;
							}
							num5 = num6;
							num2 = 12;
							break;
						case 0:
						{
							ZoneCultivateInquiryStoryRewardReq zoneCultivateInquiryStoryRewardReq = new ZoneCultivateInquiryStoryRewardReq();
							((ZoneCultivateInquiryStoryRewardReq)(zoneCultivateInquiryStoryRewardReq)).ScriptId = (((CultivationCycleScriptDetailData)(cultivationSurveyItem._detailData)).ScriptID);
							((ZoneCultivateInquiryStoryRewardReq)(zoneCultivateInquiryStoryRewardReq)).ScriptStoryId = (cultivationSurveyItem._data.InquiryStoryID);
							ZoneCultivateInquiryStoryRewardReq zoneCultivateInquiryStoryRewardReq2 = zoneCultivateInquiryStoryRewardReq;
							eTTask = ((ETTask<NetworkResult<ZoneCultivateInquiryStoryRewardResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateInquiryStoryRewardResp>(((uint)(51388565)), (IMsg)(zoneCultivateInquiryStoryRewardReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateInquiryStoryRewardResp>>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_021f;
						}
						case 5:
						{
							RedDotHelper.SetCount((ERedDot)(num3), (num4));
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_InquiryRewardReceived
							{
								ScriptID = ((CultivationCycleScriptDetailData)(cultivationSurveyItem._detailData)).ScriptID,
								InquiryStoryID = cultivationSurveyItem._data.InquiryStoryID
							}));
							System.Action receiveRewardCallback = cultivationSurveyItem._receiveRewardCallback;
							if (receiveRewardCallback == null)
							{
								action = receiveRewardCallback;
								num2 = 9;
							}
							else
							{
								action = receiveRewardCallback;
								num2 = 10;
							}
							break;
						}
						case 4:
							eTTask = (ETTask<NetworkResult<ZoneCultivateInquiryStoryRewardResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_021f;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							{
								obj = ((Entity)(scene)).ScenarioComp();
								goto IL_0404;
							}
							IL_0420:
							num5 = num6;
							num2 = 13;
							break;
							IL_021f:
							num2 = 3;
							break;
							IL_043c:
							num4 = num8;
							num3 = num7;
							num2 = 5;
							break;
							IL_0404:
							obj2 = obj;
							num2 = 15;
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

		private CultivationSurveyItemData _data;

		private CultivationCycleScriptDetailData _detailData;

		private CultivationInquiryBigStoryInfo _bigStoryInfo;

		private System.Action _receiveRewardCallback;

		private readonly int PreCompleteTextID = 300567;

		private readonly int PreStoryTextID = 0x31FA829B ^ 838734979;

		private readonly int ToInquiryTextID = 300569;

		private readonly int DaysRunTextID = ExprUtility.Xor((-947534387), (-947825705));

		private readonly int DaysExpiredTextID = 300571;

		private readonly int InquiryIngTextID = 300572;

		private readonly int ExpiredTextID = 300575;

		private readonly int CompletedTextID = 300573;

		private readonly int ClaimedTextID = 300574;

		public void UpdateData(CultivationSurveyItemData data, CultivationCycleScriptDetailData detailData, System.Action receiveRewardCallback)
		{
						goto __obf_state_716_default;
			__obf_state_716_2:
				((GameObject)(((UnityEngine.Component)(((CultivationSurveyItem2Base)(this)).u_ComGiftIconRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((GameObject)(((UnityEngine.Component)(((CultivationSurveyItem2Base)(this)).u_ComBtn_GiftRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				return;
			__obf_state_716_default:
				((CultivationSurveyItem2)(this)).ResetDisplayState();
				_receiveRewardCallback = receiveRewardCallback;
				_data = data;
				_detailData = detailData;
				((CultivationSurveyItem2)(this)).SwitchStatus((EnumCultivateInquiryStoryStatus)((int)data.Status));
				if (data.Rewards != null)
				{
					goto __obf_state_716_1;
				}
				goto IL_00b4;
			__obf_state_716_1:
				{
					if (data.Rewards.Count == 0)
					{
						goto IL_00b4;
					}
					return;
				}
			IL_00b4:
				goto __obf_state_716_2;


		}

		private void ResetDisplayState()
		{
			switch (0)
			{
			default:
			{
				((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_StateTextMeshProUGUI)).text = (string)(string.Empty);
				((GameObject)(((UnityEngine.Component)(((CultivationSurveyItem2Base)(this)).u_ComIcon_ExpiredRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((CultivationSurveyItem2Base)(this)).u_ComIcon_InvestigateRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				List<SectionItem>.Enumerator enumerator = ((CultivationSurveyItem2Base)(this)).SectionItemList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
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
						((UIBase)(enumerator.Current)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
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

		public void SetBigStoryInfo(CultivationInquiryBigStoryInfo bigStoryInfo)
		{
			_bigStoryInfo = bigStoryInfo;
		}

		private void SwitchStatus(EnumCultivateInquiryStoryStatus status)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((CultivationSurveyItem2)(this)).SetLocked();
					return;
				case 4:
					((CultivationSurveyItem2)(this)).SetUnlock();
					return;
				case 1:
					((CultivationSurveyItem2)(this)).SetComplete();
					return;
				case 3:
					((CultivationSurveyItem2)(this)).SetReceived();
					return;
				}
				((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(_data.Name);
				((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Concat((string)("0"), (_data.ID)));
				switch (status)
				{
				case EnumCultivateInquiryStoryStatus.ECultivateInquiryStoryStatusUnlock:
					num = 4;
					break;
				case EnumCultivateInquiryStoryStatus.ECultivateInquiryStoryStatusReceive:
					num = 3;
					break;
				default:
					return;
				case EnumCultivateInquiryStoryStatus.ECultivateInquiryStoryStatusComplete:
					num = 1;
					break;
				case EnumCultivateInquiryStoryStatus.ECultivateInquiryStoryStatusLocked:
					num = 0;
					break;
				}
			}
		}

		private void SetLocked()
		{
			((CultivationSurveyItem2Base)(this)).ApplyStateTaskState((CultivationSurveyItem2Base.ETaskState)(0));
			((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_StateTextMeshProUGUI)).text = (string)(_data.Condition);
		}

		private void SetUnlock()
		{
			int num = 4;
			SectionItemData current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CultivationSurveyItem2Base)(this)).ApplyStateTaskState((CultivationSurveyItem2Base.ETaskState)(ExprUtility.Xor((-2097817526), (-2097817525))));
					((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_StateTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((ToInquiryTextID)));
					return;
				case 0:
					num = ((_data.CompletePrepositionStory == 0) ? 2 : 3);
					break;
				case 2:
					((CultivationSurveyItem2Base)(this)).ApplyStateTaskState((CultivationSurveyItem2Base.ETaskState)(1));
					((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_StateTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((ToInquiryTextID)));
					return;
				default:
					((CultivationSurveyItem2)(this)).SetSections((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = ((_data.PreSurveyComplete != 0) ? 0 : 1);
					break;
				case 3:
				{
					List<SectionItemData>.Enumerator enumerator = _data.Sections.GetEnumerator();
					try
					{
						while (true)
						{
							IL_02f1:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0130;
									}
									num = 8;
									continue;
								default:
									current = enumerator.Current;
									if (!current.Finished)
									{
										num = 0;
										continue;
									}
									break;
								case 9:
									((CultivationSurveyItem2Base)(this)).ApplyStateTaskState((CultivationSurveyItem2Base.ETaskState)(2));
									((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_StateTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((InquiryIngTextID)));
									((GameObject)(((UnityEngine.Component)(((CultivationSurveyItem2Base)(this)).u_ComIcon_InvestigateRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
									return;
								case 5:
									((CultivationSurveyItem2Base)(this)).ApplyStateTaskState((CultivationSurveyItem2Base.ETaskState)(2));
									((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_StateTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((InquiryIngTextID)));
									((GameObject)(((UnityEngine.Component)(((CultivationSurveyItem2Base)(this)).u_ComIcon_InvestigateRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
									return;
								case 10:
									((CultivationSurveyItem2Base)(this)).ApplyStateTaskState((CultivationSurveyItem2Base.ETaskState)(2));
									((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_StateTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((InquiryIngTextID)));
									((GameObject)(((UnityEngine.Component)(((CultivationSurveyItem2Base)(this)).u_ComIcon_ExpiredRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
									return;
								case 2:
									if (current.Status == 2)
									{
										num = 4;
										continue;
									}
									break;
								case 4:
									((CultivationSurveyItem2Base)(this)).ApplyStateTaskState((CultivationSurveyItem2Base.ETaskState)(1));
									((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_StateTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((ToInquiryTextID)));
									return;
								case 6:
									num = ((current.Status == 0) ? 11 : 7);
									continue;
								case 0:
									num = ((current.TimeLimit == (1)) ? 6 : 5);
									continue;
								case 11:
									((CultivationSurveyItem2Base)(this)).ApplyStateTaskState((CultivationSurveyItem2Base.ETaskState)(1));
									((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_StateTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((ToInquiryTextID)));
									return;
								case 7:
									num = ((current.Status != ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 1);
									continue;
								case 1:
									num = ((current.Days != -1) ? 10 : 9);
									continue;
								}
								goto IL_02f1;
								continue;
								end_IL_0130:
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
					((CultivationSurveyItem2Base)(this)).ApplyStateTaskState((CultivationSurveyItem2Base.ETaskState)(1));
					((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_StateTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((ToInquiryTextID)));
					return;
				}
				}
			}
		}

		private void SetComplete()
		{
			((CultivationSurveyItem2Base)(this)).ApplyStateTaskState((CultivationSurveyItem2Base.ETaskState)(3));
			((CultivationSurveyItem2)(this)).SetSections((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_StateTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((CompletedTextID)));
		}

		private void SetReceived()
		{
			_data.Status = (EnumCultivateInquiryStoryStatus)3;
			((CultivationSurveyItem2Base)(this)).ApplyStateTaskState((CultivationSurveyItem2Base.ETaskState)(4));
			((CultivationSurveyItem2)(this)).SetSections((((byte)(1))) != 0);
			((TMP_Text)(((CultivationSurveyItem2Base)(this)).u_ComTxt_StateTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((ClaimedTextID)));
		}

		private void SetSections(bool complete)
		{
			switch (0)
			{
			default:
			{
				List<SectionItem>.Enumerator enumerator = ((CultivationSurveyItem2Base)(this)).SectionItemList.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_006b:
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
								goto end_IL_0033;
							}
							((UIBase)(enumerator.Current)).SetActive((((byte)(0))) != 0);
							goto IL_006b;
							continue;
							end_IL_0033:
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
				num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (_data.Sections.Count > 0)
						{
							num = 4;
							continue;
						}
						return;
					case 6:
						num = ((num2 < ((CultivationSurveyItem2Base)(this)).SectionItemList.Count) ? 2 : 5);
						continue;
					case 3:
						if (num2 >= _data.Sections.Count)
						{
							return;
						}
						num = 6;
						continue;
					case 1:
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						break;
					case 2:
						((UIBase)(((CultivationSurveyItem2Base)(this)).SectionItemList[num2])).SetActive((((byte)(1))) != 0);
						((SectionItem)(((CultivationSurveyItem2Base)(this)).SectionItemList[num2])).UpdateData((SectionItemData)(_data.Sections[num2]), ((complete ? ((byte)1) : ((byte)0))) != 0);
						goto IL_0272;
					case 4:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						break;
					case 5:
						{
							GameObject gameObject = ((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)("VGameUI/CultivationSurvey/Prefabs/DependentRes/SectionItem.prefab"));
							SectionItem sectionItem = YIUIFactory.CreateCommon<SectionItem>((GameObject)(gameObject));
							((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((CultivationSurveyItem2Base)(this)).u_ComMarkListRectTransform));
							((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
							((SectionItem)(sectionItem)).UpdateData((SectionItemData)(_data.Sections[num2]), ((complete ? ((byte)1) : ((byte)0))) != 0);
							((CultivationSurveyItem2Base)(this)).SectionItemList.Add(sectionItem);
							goto IL_0272;
						}
						IL_0272:
						num = 1;
						continue;
					}
					num = 3;
				}
			}
			}
		}

		protected override void Initialize()
		{
			((GameObject)(((UnityEngine.Component)(((CultivationSurveyItem2Base)(this)).u_ComIcon_ExpiredRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationSurveyItem2Base)(this)).u_ComIcon_InvestigateRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEventClickRewardPreviewAction()
		{
			int num = 15;
			PopupData popupData23 = default;
			PopupData popupData25 = default;
			PopupData popupData5 = default;
			PopupData popupData7 = default;
			bool flag = default;
			PopupData popupData14 = default;
			PopupData popupData15 = default;
			int num3 = default;
			PopupData popupData16 = default;
			PopupData popupData17 = default;
			Predicate<Cfg.Cultivation.InquiryRewardBase> match = default;
			List<Cfg.Cultivation.InquiryRewardBase> list = default;
			PopupData popupData21 = default;
			PopupData popupData19 = default;
			PopupData popupData12 = default;
			PopupData popupData11 = default;
			PopupData popupData33 = default;
			PopupData popupData34 = default;
			object okLabel = default;
			PopupData popupData9 = default;
			PopupData popupData10 = default;
			int style = default;
			PopupData popupData2 = default;
			PopupData popupData3 = default;
			object callback = default;
			while (true)
			{
				PopupData popupData22;
				PopupData popupData24;
				object obj;
				PopupData popupData4;
				PopupData popupData6;
				int num2;
				PopupData popupData26;
				PopupData popupData27;
				int num4;
				PopupData popupData30;
				PopupData popupData31;
				List<Cfg.Cultivation.InquiryRewardBase> list2;
				Predicate<Cfg.Cultivation.InquiryRewardBase> predicate;
				PopupData popupData28;
				PopupData popupData29;
				string text;
				switch (num)
				{
				case 0:
					popupData22 = popupData23;
					popupData24 = popupData25;
					obj = new Func<MessageBoxStyle, Func<ETTask>, ETTask>(MessageBoxCallback);
					goto IL_0312;
				case 3:
					popupData4 = popupData5;
					popupData6 = popupData7;
					num2 = 301014;
					goto IL_0285;
				default:
					flag = _data.Status == (EnumCultivateInquiryStoryStatus)3;
					if (!flag)
					{
						num = 1;
						break;
					}
					goto IL_0229;
				case 14:
				{
					PopupData popupData13 = popupData14;
					popupData15.Title = YIUIL10N.GetText((num3));
					popupData13.UIType = typeof(Item_SurveyAwardList);
					popupData13.ContentPrefabPath = "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyAwardList.prefab";
					popupData13.DependentItems = new List<string> { "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyRewardCoreBox.prefab", "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyRewardCard.prefab" };
					popupData13.SetupUIAction = SetupUIAction2;
					if (!flag)
					{
						popupData16 = popupData13;
						popupData17 = popupData13;
						num = 6;
					}
					else
					{
						popupData16 = popupData13;
						popupData17 = popupData13;
						num = 8;
					}
					break;
				}
				case 6:
					popupData26 = popupData17;
					popupData27 = popupData16;
					num4 = 3;
					goto IL_02b4;
				case 10:
					popupData30 = new PopupData();
					popupData31 = popupData30;
					list2 = _data.Rewards;
					predicate = <>c.<>9__27_0;
					if (predicate == null)
					{
						match = predicate;
						list = list2;
						popupData21 = popupData31;
						popupData19 = popupData30;
						num = 13;
						break;
					}
					goto IL_0256;
				case 4:
					popupData22 = popupData23;
					popupData24 = popupData25;
					obj = null;
					goto IL_0312;
				case 2:
					popupData28 = popupData12;
					popupData29 = popupData11;
					text = "确认（已获得奖励）";
					goto IL_02e3;
				case 9:
				{
					PopupData popupData32 = popupData33;
					popupData34.OkLabel = (string)okLabel;
					popupData32.CancelLabel = "取消";
					popupData32.PopupState = (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525));
					if (!flag)
					{
						popupData25 = popupData32;
						popupData23 = popupData32;
						num = 0;
					}
					else
					{
						popupData25 = popupData32;
						popupData23 = popupData32;
						num = 4;
					}
					break;
				}
				case 13:
					popupData30 = popupData19;
					popupData31 = popupData21;
					list2 = list;
					predicate = (<>c.<>9__27_0 = (Cfg.Cultivation.InquiryRewardBase reward) => ((Cfg.Cultivation.InquiryRewardBase)(reward)).ValueCase == (Cfg.Cultivation.InquiryRewardBase.ValueOneofCase)(4));
					goto IL_0256;
				case 11:
					popupData28 = popupData12;
					popupData29 = popupData11;
					text = "前往获取";
					goto IL_02e3;
				case 8:
					popupData26 = popupData17;
					popupData27 = popupData16;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02b4;
				case 7:
				{
					PopupData popupData18 = popupData19;
					PopupData popupData20 = popupData21;
					if (!list.Exists(match))
					{
						popupData7 = popupData20;
						popupData5 = popupData18;
						num = 12;
					}
					else
					{
						popupData7 = popupData20;
						popupData5 = popupData18;
						num = 3;
					}
					break;
				}
				case 16:
				{
					PopupData popupData8 = popupData9;
					popupData10.Style = (MessageBoxStyle)style;
					if (!flag)
					{
						popupData11 = popupData8;
						popupData12 = popupData8;
						num = 11;
					}
					else
					{
						popupData11 = popupData8;
						popupData12 = popupData8;
						num = 2;
					}
					break;
				}
				case 1:
					if ((int)_data.Status >= 2)
					{
						return;
					}
					goto IL_0229;
				case 12:
					popupData4 = popupData5;
					popupData6 = popupData7;
					num2 = 301013;
					goto IL_0285;
				case 5:
					{
						PopupData popupData = popupData2;
						popupData3.Callback = (Func<MessageBoxStyle, Func<ETTask>, ETTask>)callback;
						TraceRt.ViewEnter((523607493));
						UIHelper.ShowPopup((PopupData)(popupData));
						TraceRt.ViewExit();
						return;
					}
					IL_0285:
					num3 = num2;
					popupData15 = popupData6;
					popupData14 = popupData4;
					num = 14;
					break;
					IL_0312:
					callback = obj;
					popupData3 = popupData24;
					popupData2 = popupData22;
					num = 5;
					break;
					IL_0229:
					num = 10;
					break;
					IL_02e3:
					okLabel = text;
					popupData34 = popupData29;
					popupData33 = popupData28;
					num = 9;
					break;
					IL_0256:
					match = predicate;
					list = list2;
					popupData21 = popupData31;
					popupData19 = popupData30;
					num = 7;
					break;
					IL_02b4:
					style = num4;
					popupData10 = popupData27;
					popupData9 = popupData26;
					num = 16;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<MessageBoxCallback>d__28))]
		private unsafe ETTask MessageBoxCallback(MessageBoxStyle arg1, Func<ETTask> close)
		{
			<MessageBoxCallback>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.arg1 = arg1;
			obj.close = close;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventClickReceiveRewardAction>d__29))]
		protected unsafe override ETTask OnEventClickReceiveRewardAction()
		{
			<OnEventClickReceiveRewardAction>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetupUIAction2(object ui)
		{
			int num = 0;
			Item_SurveyAwardList item_SurveyAwardList = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_SurveyAwardList)(item_SurveyAwardList)).SetData((List<Cfg.Cultivation.InquiryRewardBase>)(_data.Rewards));
					return;
				}
				item_SurveyAwardList = ui as Item_SurveyAwardList;
				if (item_SurveyAwardList != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<MessageBoxCallback2>d__31))]
		private unsafe ETTask MessageBoxCallback2(MessageBoxStyle arg1, Func<ETTask> close)
		{
			<MessageBoxCallback2>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.close = close;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
