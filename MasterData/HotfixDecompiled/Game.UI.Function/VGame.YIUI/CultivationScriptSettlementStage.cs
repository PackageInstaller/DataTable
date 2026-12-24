namespace VGame.YIUI
{
	[CultivationStageBinding(cfg.Cultivation.EScheduleStageType.ScriptSettlement)]
	public class CultivationScriptSettlementStage : CultivationScheduleStage
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public CultivationRatingData ratingInfo;

			public CultivationScriptSettlementStage <>4__this;

			internal void <EnterPostprocess>b__0(object o)
			{
				int num = 1;
				Item_PhysicalExertionContent item_PhysicalExertionContent = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Item_PhysicalExertionContent)(item_PhysicalExertionContent)).SetData((ratingInfo.Score), (string)(Lang.GetText((ratingInfo.NameTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), ((((CultivationComponent)(((CultivationScheduleStage)(<>4__this)).Owner)).GetScriptCanGloryMemory() ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					item_PhysicalExertionContent = o as Item_PhysicalExertionContent;
					if (item_PhysicalExertionContent != null)
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ProcessSettlement>b__1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass4_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass4_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 2 : 0);
						CultivationCycleSettleData cultivationCycleSettleData2 = default;
						PanelMgr panelMgr2 = default;
						ETTask eTTask = default;
						PanelMgr panelMgr3 = default;
						object obj3 = default;
						while (true)
						{
							PanelMgr panelMgr;
							object obj2;
							switch (num2)
							{
							default:
							{
								PanelMgr panelMgr4 = YIUIFramework.Singleton<PanelMgr>.Inst;
								CultivationCycleSettleData cultivationCycleSettleData = obj.cycleDate;
								if (cultivationCycleSettleData == null)
								{
									cultivationCycleSettleData2 = cultivationCycleSettleData;
									panelMgr2 = panelMgr4;
									num2 = 6;
								}
								else
								{
									cultivationCycleSettleData2 = cultivationCycleSettleData;
									panelMgr2 = panelMgr4;
									num2 = 3;
								}
								continue;
							}
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								panelMgr = panelMgr2;
								obj2 = cultivationCycleSettleData2.MemoryCard;
								goto IL_017b;
							case 4:
								eTTask = ((ETTask)(((PanelMgr)(panelMgr3)).OpenPanelAsync<CultivationSettlementPanel, MemoryCardDetailData>((MemoryCardDetailData)(obj3), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_012d;
							case 6:
								panelMgr = panelMgr2;
								obj2 = null;
								goto IL_017b;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_012d;
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_012d:
								num2 = 5;
								continue;
								IL_017b:
								obj3 = obj2;
								panelMgr3 = panelMgr;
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

			public CultivationCycleSettleData cycleDate;

			public CultivationSettlementComponent settleComp;

			[AsyncStateMachine(typeof(<<ProcessSettlement>b__1>d))]
			internal unsafe ETTask <ProcessSettlement>b__1()
			{
				<<ProcessSettlement>b__1>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterPostprocess>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScriptSettlementStage <>4__this;

			public CultivationStageSwitchContext context;

			private <>c__DisplayClass0_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScriptSettlementStage cultivationScriptSettlementStage = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 6);
					ETTask eTTask = default;
					PopupData popupData14 = default;
					PopupData popupData13 = default;
					PopupData popupData3 = default;
					PopupData popupData = default;
					int confirmBtnStyle = default;
					PopupData popupData6 = default;
					PopupData popupData7 = default;
					PopupData popupData11 = default;
					PopupData popupData12 = default;
					int num5 = default;
					while (true)
					{
						PopupData popupData4;
						PopupData popupData2;
						int num3;
						PopupData popupData8;
						PopupData popupData9;
						int num4;
						switch (num2)
						{
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ef;
						case 10:
						{
							PopupData popupData15 = new PopupData
							{
								Title = Lang.GetText((300251), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
								DependentItems = new List<string> { "VGameUI/Common/Prefabs/Item_PhysicalExertionContent.prefab" },
								CancelBtnStyle = (BtnPopupStyle)3
							};
							if (!((CultivationScriptSettlementStage)(cultivationScriptSettlementStage)).EnergyItemEnough())
							{
								popupData14 = popupData15;
								popupData13 = popupData15;
								num2 = 5;
							}
							else
							{
								popupData14 = popupData15;
								popupData13 = popupData15;
								num2 = 3;
							}
							continue;
						}
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
						{
							PopupData popupData5 = popupData3;
							popupData.ConfirmBtnStyle = (BtnPopupStyle)confirmBtnStyle;
							popupData5.ConfirmBtnInteractable = ((CultivationScriptSettlementStage)(cultivationScriptSettlementStage)).EnergyItemEnough();
							popupData5.CancelLabel = Lang.GetText((300256), (((byte)(0))) != 0);
							if (!((CultivationComponent)(((CultivationScheduleStage)(cultivationScriptSettlementStage)).Owner)).GetScriptCanGloryMemory())
							{
								popupData6 = popupData5;
								popupData7 = popupData5;
								num2 = 4;
							}
							else
							{
								popupData6 = popupData5;
								popupData7 = popupData5;
								num2 = 0;
							}
							continue;
						}
						case 5:
							popupData4 = popupData13;
							popupData2 = popupData14;
							num3 = 2;
							goto IL_0465;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 15 : 7);
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025d;
						case 13:
							eTTask = ((ETTask)(((CultivationScriptSettlementStage)(cultivationScriptSettlementStage)).NormalSettlement())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01ef;
						case 3:
							popupData4 = popupData13;
							popupData2 = popupData14;
							num3 = 0;
							goto IL_0465;
						case 0:
							popupData8 = popupData7;
							popupData9 = popupData6;
							num4 = 300263;
							goto IL_0497;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
						{
							PopupData popupData10 = popupData11;
							popupData12.OkLabel = Lang.GetText((num5), (((byte)(0))) != 0);
							popupData10.ContentPrefabPath = "VGameUI/Common/Prefabs/Item_PhysicalExertionContent.prefab";
							popupData10.Style = (MessageBoxStyle)3;
							popupData10.UIType = typeof(Item_PhysicalExertionContent);
							popupData10.SetupUIAction = (object o) =>
							{
								Item_PhysicalExertionContent item_PhysicalExertionContent = default;
																goto __obf_state_136_default;
								__obf_state_136_0:
									((Item_PhysicalExertionContent)(item_PhysicalExertionContent)).SetData((<>8__1.ratingInfo.Score), (string)(Lang.GetText((<>8__1.ratingInfo.NameTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), ((((CultivationComponent)(((CultivationScheduleStage)(<>8__1.<>4__this)).Owner)).GetScriptCanGloryMemory() ? ((byte)1) : ((byte)0))) != 0);
									return;
								__obf_state_136_default:
									item_PhysicalExertionContent = o as Item_PhysicalExertionContent;
									if (item_PhysicalExertionContent == null)
									{
										return;
									}
									goto __obf_state_136_0;


							};
							popupData10.Callback = cultivationScriptSettlementStage.energyNoRequiredPopCallback;
							popupData10.PopupState = (CommonPopupState)(1);
							TraceRt.ViewEnter((136532984));
							UIHelper.ShowPopup((PopupData)(popupData10));
							TraceRt.ViewExit();
							break;
						}
						case 15:
							<>8__1 = new <>c__DisplayClass0_0();
							<>8__1.<>4__this = <>4__this;
							eTTask = ((ETTask)(((CultivationScriptSettlementStage)(cultivationScriptSettlementStage)).<>n__0((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_025d;
						case 4:
							popupData8 = popupData7;
							popupData9 = popupData6;
							num4 = ExprUtility.Multiply((-262913895), (-1888002602));
							goto IL_0497;
						case 14:
						{
							((ETTask)(eTTask)).GetResult();
							bool flag = ((CultivationComponent)(((CultivationScheduleStage)(cultivationScriptSettlementStage)).Owner)).GetOpenWithNotEnoughEnergy();
							<>8__1.ratingInfo = ((CultivationComponent)(((CultivationScheduleStage)(cultivationScriptSettlementStage)).Owner)).GetRating();
							num2 = ((!flag) ? 13 : 10);
							continue;
						}
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0465:
							confirmBtnStyle = num3;
							popupData = popupData2;
							popupData3 = popupData4;
							num2 = 11;
							continue;
							IL_0497:
							num5 = num4;
							popupData12 = popupData9;
							popupData11 = popupData8;
							num2 = 1;
							continue;
							IL_01ef:
							num2 = 8;
							continue;
							IL_025d:
							num2 = 14;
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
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
		private struct <NormalSettlement>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScriptSettlementStage <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScriptSettlementStage cultivationScriptSettlementStage = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 3);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								break;
							}
							num2 = 7;
							continue;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask2 = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((CultivationScheduleStage)(cultivationScriptSettlementStage)).Owner)).NetworkComp())).RequestCultivateScriptComplete((((CultivationComponent)(((CultivationScheduleStage)(cultivationScriptSettlementStage)).Owner)).GetScriptID((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01cf;
						default:
							num2 = ((num == (1)) ? 1 : 0);
							continue;
						case 7:
							CultivationInheritUtil.RaiseInheritNotificationInSettle();
							eTTask = ((ETTask)(((CultivationScriptSettlementStage)(cultivationScriptSettlementStage)).ProcessSettlement())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0150;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0150;
						case 5:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01cf;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0150:
							num2 = 8;
							continue;
							IL_01cf:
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
		private struct <ProcessSettlement>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScriptSettlementStage <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScriptSettlementStage cultivationScriptSettlementStage = <>4__this;
				try
				{
					int num2 = num switch
					{
						4 => 27, 
						1 => 17, 
						2 => 9, 
						0 => 28, 
						3 => 5, 
						_ => 20, 
					};
					PanelMgr panelMgr5 = default;
					ETTask eTTask = default;
					PanelMgr panelMgr2 = default;
					CultivationCycleSettleData cultivationCycleSettleData2 = default;
					CultivationCycleSettleData cultivationCycleSettleData4 = default;
					SystemStoryComponent systemStoryComponent = default;
					<>c__DisplayClass4_0 CS$<>8__locals10 = default;
					PanelMgr panelMgr8 = default;
					object obj4 = default;
					PanelMgr panelMgr3 = default;
					object obj = default;
					while (true)
					{
						PanelMgr panelMgr6;
						object obj2;
						PanelMgr panelMgr7;
						object obj3;
						switch (num2)
						{
						case 14:
							panelMgr6 = panelMgr5;
							obj2 = null;
							goto IL_06f3;
						case 21:
							((ETTask)(eTTask)).GetResult();
							goto IL_0285;
						case 1:
							panelMgr7 = panelMgr2;
							obj3 = cultivationCycleSettleData2.MemoryCard;
							break;
						case 2:
							panelMgr6 = panelMgr5;
							obj2 = cultivationCycleSettleData4.MemoryCard;
							goto IL_06f3;
						case 26:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (!((SystemStoryComponent)(systemStoryComponent)).IsPlayingSystemStory())
							{
								goto IL_068a;
							}
							goto end_IL_0037;
						case 15:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<GloryMemoryPanel, EOpenGloryMode, GloryMemoryOpenExtraParam>((EOpenGloryMode)(1), (GloryMemoryOpenExtraParam)(new GloryMemoryOpenExtraParam
							{
								TeamId = CS$<>8__locals10.settleComp.TeamID,
								Callback = CS$<>8__locals10.<ProcessSettlement>b__1
							}), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0521;
						case 4:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 29:
							((ETTask)(eTTask)).GetResult();
							goto IL_0285;
						case 24:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<GloryMemoryPanel, EOpenGloryMode, GloryMemoryOpenExtraParam>((EOpenGloryMode)(1), (GloryMemoryOpenExtraParam)(new GloryMemoryOpenExtraParam
							{
								TeamId = CS$<>8__locals10.settleComp.TeamID,
								Callback = StorySettlement
							}), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0302;
						case 12:
							panelMgr7 = panelMgr2;
							obj3 = null;
							break;
						case 10:
							eTTask = ((ETTask)(((PanelMgr)(panelMgr8)).OpenPanelAsync<CultivationSettlementPanel, MemoryCardDetailData>((MemoryCardDetailData)(obj4), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_05ac;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0302;
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_026b;
						case 11:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 19:
							((ETTask)(eTTask)).GetResult();
							goto IL_0285;
						case 8:
							((CultivationScheduleStage)(cultivationScriptSettlementStage)).DisposeAllStory((EStoryDisposeMode)(2));
							goto end_IL_0037;
						case 27:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0521;
						case 22:
							eTTask = ((ETTask)(StorySettlement())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 26;
								continue;
							}
							goto IL_026b;
						default:
						{
							CS$<>8__locals10 = new <>c__DisplayClass4_0();
							CS$<>8__locals10.settleComp = ((CultivationComponent)(((CultivationScheduleStage)(cultivationScriptSettlementStage)).Owner)).SettlementComp();
							bool flag = ((CultivationComponent)(((CultivationScheduleStage)(cultivationScriptSettlementStage)).Owner)).GetOpenWithNotEnoughEnergy();
							CS$<>8__locals10.cycleDate = ((CultivationSettlementComponent)(CS$<>8__locals10.settleComp)).GetCycleData();
							switch (((CultivationComponent)(((CultivationScheduleStage)(cultivationScriptSettlementStage)).Owner)).GetScriptType())
							{
							case cfg.Cultivation.EScriptType.Cultivation:
								num2 = 0;
								continue;
							case cfg.Cultivation.EScriptType.Story:
								num2 = (flag ? 22 : 24);
								continue;
							case cfg.Cultivation.EScriptType.GrandSlam:
								num2 = (flag ? 25 : 15);
								continue;
							}
							goto IL_0285;
						}
						case 16:
							systemStoryComponent = ((Entity)(((Entity)(((CultivationScheduleStage)(cultivationScriptSettlementStage)).Owner)).ClientScene())).SystemStoryComp();
							if (systemStoryComponent != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_068a;
						case 28:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05ac;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_0285;
						case 0:
						{
							PanelMgr panelMgr4 = YIUIFramework.Singleton<PanelMgr>.Inst;
							CultivationCycleSettleData cultivationCycleSettleData3 = CS$<>8__locals10.cycleDate;
							if (cultivationCycleSettleData3 == null)
							{
								cultivationCycleSettleData4 = cultivationCycleSettleData3;
								panelMgr5 = panelMgr4;
								num2 = 14;
							}
							else
							{
								cultivationCycleSettleData4 = cultivationCycleSettleData3;
								panelMgr5 = panelMgr4;
								num2 = 2;
							}
							continue;
						}
						case 13:
							eTTask = ((ETTask)(((PanelMgr)(panelMgr3)).OpenPanelAsync<CultivationSettlementPanel, MemoryCardDetailData>((MemoryCardDetailData)(obj), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0579;
						case 18:
							((ETTask)(eTTask)).GetResult();
							goto IL_0285;
						case 23:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0579;
						case 25:
							{
								PanelMgr panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
								CultivationCycleSettleData cultivationCycleSettleData = CS$<>8__locals10.cycleDate;
								if (cultivationCycleSettleData == null)
								{
									cultivationCycleSettleData2 = cultivationCycleSettleData;
									panelMgr2 = panelMgr;
									num2 = 12;
								}
								else
								{
									cultivationCycleSettleData2 = cultivationCycleSettleData;
									panelMgr2 = panelMgr;
									num2 = 1;
								}
								continue;
							}
							IL_068a:
							num2 = 8;
							continue;
							IL_0579:
							num2 = 21;
							continue;
							IL_026b:
							num2 = 7;
							continue;
							IL_0285:
							num2 = 16;
							continue;
							IL_05ac:
							num2 = 29;
							continue;
							IL_0302:
							num2 = 19;
							continue;
							IL_06f3:
							obj4 = obj2;
							panelMgr8 = panelMgr6;
							num2 = 10;
							continue;
							IL_0521:
							num2 = 18;
							continue;
						}
						obj = obj3;
						panelMgr3 = panelMgr7;
						num2 = 13;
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
		private struct <energyNoRequiredPopCallback>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> closeAction;

			public MessageBoxStyle result;

			public CultivationScriptSettlementStage <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScriptSettlementStage cultivationScriptSettlementStage = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 14 : 10);
					ETTask eTTask = default;
					Func<ETTask> func = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							num2 = 0;
							continue;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							if (result == (MessageBoxStyle)(1))
							{
								num2 = 9;
								continue;
							}
							goto IL_0129;
						case 7:
						{
							Func<ETTask> func2 = closeAction;
							if (func2 == null)
							{
								func = func2;
								num2 = 11;
							}
							else
							{
								func = func2;
								num2 = 12;
							}
							continue;
						}
						case 12:
							func();
							goto case 11;
						case 3:
							Log.Error((string)("[CultivationScriptSettlementStage]消耗道具结算失败"));
							break;
						case 4:
							eTTask = ((ETTask)(((CultivationScriptSettlementStage)(cultivationScriptSettlementStage)).NormalSettlement())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_011d;
						case 2:
							((CultivationComponent)(((CultivationScheduleStage)(cultivationScriptSettlementStage)).Owner)).SetOpenWithNotEnoughEnergy((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_0129;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011d;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						default:
							num2 = ((num != (1)) ? 7 : 6);
							continue;
						case 10:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0135;
						case 9:
							eTTask2 = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((CultivationScheduleStage)(cultivationScriptSettlementStage)).Owner)).NetworkComp())).RequestCultivateMakeupPhysical())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0135;
						case 5:
							num2 = ((!((ETTask<bool>)(eTTask2)).GetResult()) ? 3 : 2);
							continue;
						case 13:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0129:
							num2 = 4;
							continue;
							IL_0135:
							num2 = 5;
							continue;
							IL_011d:
							num2 = 13;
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

		[AsyncStateMachine(typeof(<EnterPostprocess>d__0))]
		public unsafe override ETTask EnterPostprocess(CultivationStageSwitchContext context)
		{
			<EnterPostprocess>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool EnergyItemEnough()
		{
			int num = ((TbEnergyConst)(((Tables)(CfgManager.tables)).TbEnergyConst)).CompensateItem;
			int num2 = ((TbEnergyConst)(((Tables)(CfgManager.tables)).TbEnergyConst)).CompensateItemCnt;
			return ((((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemsAndCountByItemID((num)).Item2 < num2) ? 1 : 0) == 0;
		}

		[AsyncStateMachine(typeof(<NormalSettlement>d__2))]
		private unsafe ETTask NormalSettlement()
		{
			<NormalSettlement>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<energyNoRequiredPopCallback>d__3))]
		private unsafe ETTask energyNoRequiredPopCallback(MessageBoxStyle result, Func<ETTask> closeAction)
		{
			<energyNoRequiredPopCallback>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.result = result;
			obj.closeAction = closeAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ProcessSettlement>d__4))]
		private unsafe ETTask ProcessSettlement()
		{
			<ProcessSettlement>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
