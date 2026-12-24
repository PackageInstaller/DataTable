namespace VGame.YIUI.MatchCommissionPreview
{
	[PanelEvent]
	public sealed class MatchCommissionPreviewPanel : MatchCommissionPreviewPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchCommissionPreviewPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchCommissionPreviewPanel matchCommissionPreviewPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00aa;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00aa;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((MatchCommissionPreviewPanel)(matchCommissionPreviewPanel)).RefreshPreview();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00aa:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <StartCommission>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchCommissionPreviewPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchCommissionPreviewPanel matchCommissionPreviewPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 11, 
						0 => 15, 
						2 => 2, 
						_ => 23, 
					};
					ScenarioComponent scenarioComponent = default;
					object obj = default;
					CultivationStartupData cultivationStartupData = default;
					int num12 = default;
					int num4 = default;
					ETTask<bool> eTTask2 = default;
					int num5 = default;
					ETTask eTTask = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						default:
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							obj = scenarioComponent?.StartupData;
							num2 = 8;
							continue;
						case 24:
							num2 = ((((CultivationStartupData)(cultivationStartupData)).Characters != null) ? 22 : 0);
							continue;
						case 4:
							num2 = ((num12 != TeamEntity.MaxMemberCnt) ? 13 : 16);
							continue;
						case 16:
							num2 = ((!MatchCommissionPreviewPanel.IsMemoryCardDurabilityEnough((List<MemoryCardBriefData>)(((CultivationStartupData)(cultivationStartupData)).MemoryCards))) ? 21 : 14);
							continue;
						case 22:
							num3 = ((CultivationStartupData)(cultivationStartupData)).Characters.Count;
							goto IL_0677;
						case 12:
							num2 = ((num4 >= matchCommissionPreviewPanel.previewMemoryCardPointThreshold) ? 24 : 6);
							continue;
						case 28:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 10:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								break;
							}
							num2 = 9;
							continue;
						case 17:
							if (num5 >= ((CultivationStartupData)(cultivationStartupData)).MemoryCards.Count)
							{
								goto IL_019c;
							}
							num2 = 20;
							continue;
						case 8:
							cultivationStartupData = (CultivationStartupData)obj;
							if (cultivationStartupData != null)
							{
								num2 = 26;
								continue;
							}
							break;
						case 26:
							if (((CultivationStartupData)(cultivationStartupData)).ScriptID == 0)
							{
								break;
							}
							num2 = 19;
							continue;
						case 9:
							eTTask = ((ETTask)(((BasePanel)(matchCommissionPreviewPanel)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_03dc;
						case 25:
							num4 = ExprUtility.Add((num4), (((MemoryCardBriefData)(((CultivationStartupData)(cultivationStartupData)).MemoryCards[num5])).Point));
							goto IL_0605;
						case 6:
						{
							int num10 = 0;
							int num11 = 0;
							TraceRt.ViewEnter((89378278));
							UIHelper.ShowTips((string)("携带回忆卡总评分未达到难度门槛"), (TipsMode)(num10), (num11));
							TraceRt.ViewExit();
							break;
						}
						case 13:
						{
							string text = ZString.Format((string)("赛事委托需选择{0}名角色"), (TeamEntity.MaxMemberCnt));
							int num8 = 0;
							int num9 = 0;
							TraceRt.ViewEnter((18974045));
							UIHelper.ShowTips((string)(text), (TipsMode)(num8), (num9));
							TraceRt.ViewExit();
							break;
						}
						case 18:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HomePanel<SelectInstancePanel>((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 27;
								continue;
							}
							goto IL_037e;
						case 5:
							num5 = 0;
							goto IL_0573;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_037e;
						case 20:
							if (((CultivationStartupData)(cultivationStartupData)).MemoryCards[num5] != null)
							{
								num2 = 25;
								continue;
							}
							goto IL_0605;
						case 21:
						{
							int num6 = ExprUtility.Multiply((-1691519837), (0));
							int num7 = 0;
							TraceRt.ViewEnter((340642249));
							UIHelper.ShowTips((string)("参赛记录耐久不足，无法开始委托"), (TipsMode)(num6), (num7));
							TraceRt.ViewExit();
							break;
						}
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03dc;
						case 27:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							num5 += 1;
							goto IL_0573;
						case 14:
							eTTask2 = ((ETTask<bool>)(((ScenarioComponent)(scenarioComponent)).RequestCultivateCommissionStart())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 28;
								continue;
							}
							goto IL_03ad;
						case 19:
							((CultivationStartupData)(cultivationStartupData)).Difficulty = (matchCommissionPreviewPanel.previewDifficulty);
							num4 = 0;
							if (((CultivationStartupData)(cultivationStartupData)).MemoryCards != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_019c;
						case 15:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03ad;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							num3 = 0;
							goto IL_0677;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_03ad:
							num2 = 10;
							continue;
							IL_0573:
							num2 = 17;
							continue;
							IL_037e:
							num2 = 3;
							continue;
							IL_0605:
							num2 = 7;
							continue;
							IL_03dc:
							num2 = 18;
							continue;
							IL_0677:
							num12 = num3;
							num2 = 4;
							continue;
							IL_019c:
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

		private const float EnergyCheckInterval = 1f;

		private int previewScriptID;

		private int previewDifficulty;

		private int previewMemoryCardPointThreshold;

		private float timeSinceLastEnergyCheck;

		protected override void Initialize()
		{
			((MatchCommissionPreviewPanel)(this)).ApplyStaticTexts();
			((Popup_CommonContent_1)(((MatchCommissionPreviewPanelBase)(this)).u_UIPopup_CommonContent_1)).SetData((string)(Lang.GetText((ExprUtility.Xor((943378091), (943609955))), (((byte)(0))) != 0)), (UnityAction)(new UnityAction(OnCancelCommission)), (UnityAction)(new UnityAction(OnStartCommission)), (string)("取消"), (string)(Lang.GetText((268856389 ^ 0x1002FA97), (((byte)(0))) != 0)), (BtnPopupStyle)(3), (BtnPopupStyle)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (UnityAction)(null));
			((Btn_Common_Mid)(((Popup_CommonContent_1Base)(((MatchCommissionPreviewPanelBase)(this)).u_UIPopup_CommonContent_1)).u_UIBtn_Common_Mid_2)).SetBtnAudio((30008));
		}

		protected override void OnEnable()
		{
			int num = 2;
			object obj3 = default;
			object obj = default;
			Scene scene = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
				{
					object obj4 = obj3;
					if (obj4 == null)
					{
						obj = obj4;
						num = 6;
					}
					else
					{
						obj = obj4;
						num = 0;
					}
					break;
				}
				case 3:
					obj2 = null;
					goto IL_00a2;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 5;
					}
					break;
				}
				case 5:
					obj2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_00a2;
				case 6:
					num = 1;
					break;
				case 0:
					((EventDispatcherComponent)(obj)).RegisterEvent<Evt_UI_UpdateEnergy>((System.Action)(new System.Action(OnEnergyUpdated)), (((byte)(0))) != 0);
					goto case 6;
				case 1:
					{
						YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
						timeSinceLastEnergyCheck = 1913848805;
						((MatchCommissionPreviewPanel)(this)).RefreshStartButton();
						return;
					}
					IL_00a2:
					obj3 = obj2;
					num = 4;
					break;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 6;
			Scene scene = default;
			object obj4 = default;
			object obj3 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_008e;
				case 1:
					obj = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_008e;
				case 3:
					num = 4;
					break;
				case 5:
					((EventDispatcherComponent)(obj4)).UnRegisterEvent<Evt_UI_UpdateEnergy>((System.Action)(new System.Action(OnEnergyUpdated)));
					goto case 3;
				case 2:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						num = 3;
					}
					else
					{
						obj4 = obj2;
						num = 5;
					}
					break;
				}
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 0;
					}
					else
					{
						scene = clientScene;
						num = 1;
					}
					break;
				}
				case 4:
					{
						YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
						return;
					}
					IL_008e:
					obj3 = obj;
					num = 2;
					break;
				}
			}
		}

		private void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					timeSinceLastEnergyCheck += Time.deltaTime;
					if (timeSinceLastEnergyCheck < 1908845755)
					{
						return;
					}
					break;
				case 1:
					timeSinceLastEnergyCheck -= 1908845755;
					((MatchCommissionPreviewPanel)(this)).RefreshStartButton();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyStaticTexts()
		{
			((TMP_Text)(((MatchCommissionPreviewPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((300748), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			((TMP_Text)(((MatchCommissionPreviewPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI_1)).text = (string)(Lang.GetText((300749), (((byte)(0))) != 0));
			((TMP_Text)(((MatchCommissionPreviewPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI_2)).text = (string)(Lang.GetText((300750), (((byte)(0))) != 0));
			((TMP_Text)(((MatchCommissionPreviewPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI_3)).text = (string)(Lang.GetText((300751), (((byte)(0))) != 0));
			((TMP_Text)(((MatchCommissionPreviewPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(Lang.GetText((300752), (((byte)(0))) != 0));
			((TMP_Text)(((MatchCommissionPreviewPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI_1)).text = (string)(Lang.GetText((300753), (((byte)(0))) != 0));
		}

		private void RefreshPreview()
		{
			int num = 10;
			CultivationStartupData cultivationStartupData = default;
			int num3 = default;
			cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty = default;
			int num2 = default;
			string text = default;
			object obj = default;
			string text2 = default;
			cfg.Cultivation.CCultivationCommissionOutput cCultivationCommissionOutput = default;
			cfg.Cultivation.ScriptDifficultyItem scriptDifficultyItem = default;
			ScenarioComponent scenarioComponent = default;
			object obj2 = default;
			while (true)
			{
				string text3;
				object obj3;
				switch (num)
				{
				case 13:
					previewScriptID = ((CultivationStartupData)(cultivationStartupData)).ScriptID;
					previewDifficulty = MatchCommissionPreviewPanel.ResolveDifficulty((previewScriptID), (((CultivationStartupData)(cultivationStartupData)).Difficulty));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					previewMemoryCardPointThreshold = 0;
					cCultivationScriptDifficulty = ((cfg.Cultivation.TbCultivationScriptDifficulty)(((Tables)(CfgManager.tables)).TbCultivationScriptDifficulty)).GetOrDefault((previewScriptID));
					if (cCultivationScriptDifficulty != null)
					{
						num = 7;
						break;
					}
					goto IL_0393;
				case 2:
					if (num2 >= ((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)).ScriptDifficultyItemList.Count)
					{
						goto IL_0393;
					}
					num = 8;
					break;
				case 4:
					text = (string)obj;
					text2 = string.Empty;
					if (cCultivationCommissionOutput != null)
					{
						num = 15;
						break;
					}
					goto IL_0349;
				case 17:
					if (((cfg.Cultivation.ScriptDifficultyItem)(scriptDifficultyItem)).Difficulty == previewDifficulty)
					{
						num = 3;
						break;
					}
					goto IL_03d1;
				case 1:
					text3 = ((cfg.Cultivation.CCultivationCommissionOutput)(cCultivationCommissionOutput)).DurabilityGet.ToString();
					goto IL_046d;
				default:
				{
					ScenarioComponent scenarioComponent2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent2 == null)
					{
						scenarioComponent = scenarioComponent2;
						num = 12;
					}
					else
					{
						scenarioComponent = scenarioComponent2;
						num = 9;
					}
					break;
				}
				case 0:
					num3 = ((CoachComponent)(((Entity)(YIUIComponent.ClientScene)).CoachComp())).ApplyQuickChallengeTimeReduction((num3));
					cCultivationCommissionOutput = ((cfg.Cultivation.TbCultivationCommissionOutput)(((Tables)(CfgManager.tables)).TbCultivationCommissionOutput)).Get((previewScriptID), (previewDifficulty));
					((TMP_Text)(((MatchCommissionPreviewPanelBase)(this)).u_ComTimeConsumingTextTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}：{1}分钟"), (string)(Lang.GetText((300747), (((byte)(0))) != 0)), (num3)));
					((TMP_Text)(((MatchCommissionPreviewPanelBase)(this)).u_ComMatchNameTextTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}：{1}"), (string)(Lang.GetText((300745), (((byte)(0))) != 0)), (string)(CultivationViewUtil.GetScriptName((previewScriptID)))));
					((TMP_Text)(((MatchCommissionPreviewPanelBase)(this)).u_ComMatchDifficultyTextTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}：{1}"), (string)(Lang.GetText((ExprUtility.Multiply((-825945827), (479080914))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (previewDifficulty)));
					if (cCultivationCommissionOutput == null)
					{
						text3 = string.Empty;
						goto IL_046d;
					}
					num = 1;
					break;
				case 9:
					obj3 = scenarioComponent.StartupData;
					goto IL_045f;
				case 15:
					text2 = ((CoachComponent)(((Entity)(YIUIComponent.ClientScene)).CoachComp())).ApplyProtocolCardExpGainBoost((((cfg.Cultivation.CCultivationCommissionOutput)(cCultivationCommissionOutput)).GiveAssistCardExp)).ToString();
					goto IL_0349;
				case 8:
					scriptDifficultyItem = ((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)).ScriptDifficultyItemList[num2];
					if (scriptDifficultyItem != null)
					{
						num = 17;
						break;
					}
					goto IL_03d1;
				case 12:
					obj3 = null;
					goto IL_045f;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0355;
				case 5:
					cultivationStartupData = (CultivationStartupData)obj2;
					if (cultivationStartupData == null)
					{
						return;
					}
					num = 14;
					break;
				case 7:
					if (((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)).ScriptDifficultyItemList != null)
					{
						num = 6;
						break;
					}
					goto IL_0393;
				case 3:
					num3 = ((cfg.Cultivation.ScriptDifficultyItem)(scriptDifficultyItem)).CommissionDuration;
					previewMemoryCardPointThreshold = ((cfg.Cultivation.ScriptDifficultyItem)(scriptDifficultyItem)).MemoryCardPointThreshold;
					goto IL_0393;
				case 11:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0355;
				case 14:
					if (((CultivationStartupData)(cultivationStartupData)).ScriptID != 0)
					{
						num = 13;
						break;
					}
					return;
				case 16:
					{
						((TMP_Text)(((MatchCommissionPreviewPanelBase)(this)).u_ComMatchRecordPointsTextTextMeshProUGUI)).text = (string)(ZString.Format((string)("：{0}"), (string)(text)));
						((TMP_Text)(((MatchCommissionPreviewPanelBase)(this)).u_ComAssistCardExpIncreaseTextTextMeshProUGUI)).text = (string)(ZString.Format((string)("：{0}"), (string)(text2)));
						((Item_Consume)(((MatchCommissionPreviewPanelBase)(this)).u_UIItem_Consume)).SetData((previewScriptID), (((byte)(1))) != 0, (((byte)(0))) != 0);
						((MatchCommissionPreviewPanel)(this)).RefreshStartButton();
						return;
					}
					IL_046d:
					obj = text3;
					num = 4;
					break;
					IL_0393:
					num = 0;
					break;
					IL_0355:
					num = 2;
					break;
					IL_03d1:
					num = 11;
					break;
					IL_045f:
					obj2 = obj3;
					num = 5;
					break;
					IL_0349:
					num = 16;
					break;
				}
			}
		}

		private void OnEnergyUpdated()
		{
			((MatchCommissionPreviewPanel)(this)).RefreshStartButton();
		}

		private void RefreshStartButton()
		{
			int num = 3;
			Btn_Common_Mid btn_Common_Mid3 = default;
			Btn_Common_Mid btn_Common_Mid = default;
			int num2 = default;
			while (true)
			{
				Btn_Common_Mid btn_Common_Mid2;
				int num3;
				switch (num)
				{
				case 2:
				{
					bool flag = ((MatchCommissionPreviewPanel)(this)).IsEnergyEnough();
					Btn_Common_Mid btn_Common_Mid4 = ((Popup_CommonContent_1Base)(((MatchCommissionPreviewPanelBase)(this)).u_UIPopup_CommonContent_1)).u_UIBtn_Common_Mid_2;
					if (!flag)
					{
						btn_Common_Mid3 = btn_Common_Mid4;
						num = 4;
					}
					else
					{
						btn_Common_Mid3 = btn_Common_Mid4;
						num = 1;
					}
					break;
				}
				case 1:
					btn_Common_Mid2 = btn_Common_Mid3;
					num3 = 0;
					goto IL_008e;
				default:
					if (previewScriptID != 0)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					btn_Common_Mid2 = btn_Common_Mid3;
					num3 = 2;
					goto IL_008e;
				case 0:
					{
						((Btn_Common_Mid)(btn_Common_Mid)).SetBtnState((BtnPopupStyle)(num2));
						return;
					}
					IL_008e:
					num2 = num3;
					btn_Common_Mid = btn_Common_Mid2;
					num = 0;
					break;
				}
			}
		}

		private bool IsEnergyEnough()
		{
			int num = 2;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 4:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((previewScriptID));
					num = ((cCultivationScript != null) ? 1 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((previewScriptID == 0) ? 0 : 4);
					break;
				case 1:
					return EnergyRecoverTimeUtil.IsDisplayEnergyEnough((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).PowerCost));
				}
			}
		}

		private static int ResolveDifficulty(int scriptID, int difficulty)
		{
			cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty = default;
						goto __obf_state_547_default;
			__obf_state_547_default:
				if (difficulty > ExprUtility.Multiply((-1691519837), (0)))
				{
					return difficulty;
				}
				goto __obf_state_547_2;
			__obf_state_547_3:
				if (((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)).ScriptDifficultyItemList != null)
				{
					goto __obf_state_547_4;
				}
				goto IL_0026;
			__obf_state_547_2:
				cCultivationScriptDifficulty = ((cfg.Cultivation.TbCultivationScriptDifficulty)(((Tables)(CfgManager.tables)).TbCultivationScriptDifficulty)).GetOrDefault((scriptID));
				if (cCultivationScriptDifficulty != null)
				{
					goto __obf_state_547_3;
				}
				goto IL_0026;
			__obf_state_547_4:
				if (((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)).ScriptDifficultyItemList.Count > 0)
				{
					goto __obf_state_547_0;
				}
				goto IL_0026;
			__obf_state_547_0:
				return ((cfg.Cultivation.ScriptDifficultyItem)(((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)).ScriptDifficultyItemList[ExprUtility.Multiply((-1691519837), (0))])).Difficulty;
			__obf_state_547_5:
				{
					return 0;
				}
			IL_0026:
				goto __obf_state_547_5;


		}

		private void OnCancelCommission()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		private void OnStartCommission()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<EnergyRecoverPanel>((EWindowOpenOption)(0)))).Coroutine();
					return;
				case 3:
					num = ((!((MatchCommissionPreviewPanel)(this)).IsEnergyEnough()) ? 1 : 2);
					continue;
				case 2:
					((ETTask)(((MatchCommissionPreviewPanel)(this)).StartCommission())).Coroutine();
					return;
				}
				if (previewScriptID == 0)
				{
					return;
				}
				num = 3;
			}
		}

		[AsyncStateMachine(typeof(<StartCommission>d__18))]
		private unsafe ETTask StartCommission()
		{
			<StartCommission>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static bool IsMemoryCardDurabilityEnough(List<MemoryCardBriefData> cards)
		{
			int num = default;
			return CultivationViewUtil.CheckMatchRecordDurability((List<MemoryCardBriefData>)(cards), out num);
		}
	}
}
