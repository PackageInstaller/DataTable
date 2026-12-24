namespace VGame.YIUI.PVECoachAssessment
{
	[PanelEvent]
	public sealed class PVECoachAssessmentPanel : PVECoachAssessmentPanelBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<OpenSupplyDeliveredPopup>b__23_0>d : IAsyncStateMachine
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
						int num2 = ((num != 0) ? 3 : 0);
						ETTask eTTask = default;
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
								eTTask = ((ETTask)(close())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_00f1;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00f1;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene clientScene = YIUIComponent.ClientScene;
									Evt_SetRedDotCount evt_SetRedDotCount = new Evt_SetRedDotCount
									{
										Key = ExprUtility.Xor((597055633), (597055631)),
										Count = ExprUtility.Multiply((-1691519837), (0))
									};
									TraceRt.ViewEnter((68824653));
									((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SetRedDotCount));
									TraceRt.ViewExit();
									break;
								}
								IL_00f1:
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

			public static readonly <>c <>9 = new <>c();

			public static Func<MessageBoxStyle, Func<ETTask>, ETTask> <>9__23_0;

			[AsyncStateMachine(typeof(<<OpenSupplyDeliveredPopup>b__23_0>d))]
			internal unsafe ETTask <OpenSupplyDeliveredPopup>b__23_0(MessageBoxStyle style, Func<ETTask> close)
			{
				<<OpenSupplyDeliveredPopup>b__23_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.close = close;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			public EnumFightResult result;

			public PVECoachAssessmentPanel <>4__this;

			internal void <RegisterCoachNotifications>b__1()
			{
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_CoachAssessmentResultPanel, EnumFightResult>((EnumFightResult)((int)result), (EWindowOpenOption)(0)))).Coroutine();
				((CoachComponent)(<>4__this._coachComponent)).ClearLastMatchResultCache();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass22_0
		{
			public PVECoachAssessmentPanel <>4__this;

			public int todaySupplyCount;

			public int maxSupplyCount;

			internal void <RegisterSupplyDeliveredNotification>b__0()
			{
				((PVECoachAssessmentPanel)(<>4__this)).OpenSupplyDeliveredPopup((todaySupplyCount), (maxSupplyCount));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetCurrentCoachLevelInfo>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVECoachAssessmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVECoachAssessmentPanel pVECoachAssessmentPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 4);
					ETTask eTTask = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((pVECoachAssessmentPanel._coachComponent != null) ? 2 : 0);
							continue;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006f;
						case 5:
							UnityEngine.Debug.LogError(($"未找到教练等级配置 displayLevel={num3} coachLevel={pVECoachAssessmentPanel._coachComponent.CoachLevel}"));
							break;
						case 2:
							num3 = CoachUtil.GetDisplayCoachLevel((pVECoachAssessmentPanel._coachComponent.CoachLevel));
							pVECoachAssessmentPanel._curCoachLevelInfo = ((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).GetCoachLevelInfo((num3));
							num2 = ((pVECoachAssessmentPanel._curCoachLevelInfo != null) ? 1 : 5);
							continue;
						case 1:
							pVECoachAssessmentPanel._curCoachLevel = ((cfg.Coach.CCoachLevel)(pVECoachAssessmentPanel._curCoachLevelInfo)).Level;
							((GameObject)(((UnityEngine.Component)(((PVECoachAssessmentPanelBase)(pVECoachAssessmentPanel)).u_ComBtn_BackRectTransform)).gameObject)).SetActive((((((pVECoachAssessmentPanel._curCoachLevel == ((cfg.Coach.CCoachLevel)(pVECoachAssessmentPanel._curCoachLevelInfo)).Level) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
							((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).refreshCertificateBtnState((pVECoachAssessmentPanel._curCoachLevel));
							((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).SetCoachLevelInfo();
							eTTask = ((ETTask)(((CoachRunningComponent)(pVECoachAssessmentPanel._runningComponent)).GetTeamBriefInfo(((int)((cfg.Coach.CCoachLevel)(pVECoachAssessmentPanel._curCoachLevelInfo)).RequiredTeamGrade)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_006f;
						case 0:
							UnityEngine.Debug.LogError(("CoachComponent 为空，无法获取教练等级信息"));
							break;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((Btn_Go)(((PVECoachAssessmentPanelBase)(pVECoachAssessmentPanel)).u_UIBtn_Go)).SetBtnGoData((cfg.Coach.CCoachLevel)(pVECoachAssessmentPanel._curCoachLevelInfo));
								((Item_CertificateLevelCard)(((PVECoachAssessmentPanelBase)(pVECoachAssessmentPanel)).u_UIItem_CertificateLevelCard)).SetCradData((cfg.Coach.CCoachLevel)(pVECoachAssessmentPanel._curCoachLevelInfo), (cfg.Coach.CCoachLevel)(pVECoachAssessmentPanel._curCoachLevelInfo));
								break;
							}
							IL_006f:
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
		private struct <OnEventChangeCoachLevelAction>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVECoachAssessmentPanel <>4__this;

			public int p1;

			private cfg.Coach.CCoachLevel <nextlevelInfo>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVECoachAssessmentPanel pVECoachAssessmentPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 1);
					cfg.Coach.CCoachLevel cCoachLevel = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							pVECoachAssessmentPanel._curCoachLevel = ExprUtility.Add((pVECoachAssessmentPanel._curCoachLevel), (p1));
							((GameObject)(((UnityEngine.Component)(((PVECoachAssessmentPanelBase)(pVECoachAssessmentPanel)).u_ComBtn_BackRectTransform)).gameObject)).SetActive((((((pVECoachAssessmentPanel._curCoachLevel == ((cfg.Coach.CCoachLevel)(pVECoachAssessmentPanel._curCoachLevelInfo)).Level) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
							((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).refreshCertificateBtnState((pVECoachAssessmentPanel._curCoachLevel));
							((Item_CertificateLevelCard)(((PVECoachAssessmentPanelBase)(pVECoachAssessmentPanel)).u_UIItem_CertificateLevelCard)).SetCradData((cfg.Coach.CCoachLevel)(<nextlevelInfo>5__2), (cfg.Coach.CCoachLevel)(cCoachLevel));
							if (((cfg.Coach.CCoachLevel)(cCoachLevel)).RequiredTeamGrade != ((cfg.Coach.CCoachLevel)(<nextlevelInfo>5__2)).RequiredTeamGrade)
							{
								num2 = 5;
								continue;
							}
							goto IL_01dd;
						case 5:
							eTTask = ((ETTask)(((CoachRunningComponent)(pVECoachAssessmentPanel._runningComponent)).GetTeamBriefInfo(((int)((cfg.Coach.CCoachLevel)(<nextlevelInfo>5__2)).RequiredTeamGrade)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0184;
						default:
							cCoachLevel = ((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).GetCoachLevelInfo((pVECoachAssessmentPanel._curCoachLevel));
							<nextlevelInfo>5__2 = ((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).GetCoachLevelInfo((ExprUtility.Add((pVECoachAssessmentPanel._curCoachLevel), (p1))));
							if (CoachUtil.IsChallengeLevel((cfg.Coach.CCoachLevel)(<nextlevelInfo>5__2)))
							{
								num2 = 0;
								continue;
							}
							break;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_01dd;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0184;
						case 3:
							{
								((Btn_Go)(((PVECoachAssessmentPanelBase)(pVECoachAssessmentPanel)).u_UIBtn_Go)).SetBtnGoData((cfg.Coach.CCoachLevel)(<nextlevelInfo>5__2));
								break;
							}
							IL_01dd:
							num2 = 3;
							continue;
							IL_0184:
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
					<nextlevelInfo>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<nextlevelInfo>5__2 = null;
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
		private struct <OnEventClickBackCurrentCoachLevelAction>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVECoachAssessmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVECoachAssessmentPanel pVECoachAssessmentPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask)(((CoachRunningComponent)(pVECoachAssessmentPanel._runningComponent)).GetTeamBriefInfo(((int)((cfg.Coach.CCoachLevel)(pVECoachAssessmentPanel._curCoachLevelInfo)).RequiredTeamGrade)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01fe;
						default:
						{
							cfg.Coach.CCoachLevel cCoachLevel = ((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).GetCoachLevelInfo((pVECoachAssessmentPanel._curCoachLevel));
							pVECoachAssessmentPanel._curCoachLevel = ((cfg.Coach.CCoachLevel)(pVECoachAssessmentPanel._curCoachLevelInfo)).Level;
							cfg.Coach.CCoachLevel cCoachLevel2 = ((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).GetCoachLevelInfo((pVECoachAssessmentPanel._curCoachLevel));
							((GameObject)(((UnityEngine.Component)(((PVECoachAssessmentPanelBase)(pVECoachAssessmentPanel)).u_ComBtn_BackRectTransform)).gameObject)).SetActive((((((pVECoachAssessmentPanel._curCoachLevel == ((cfg.Coach.CCoachLevel)(pVECoachAssessmentPanel._curCoachLevelInfo)).Level) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
							((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).refreshCertificateBtnState((((cfg.Coach.CCoachLevel)(pVECoachAssessmentPanel._curCoachLevelInfo)).Level));
							((Item_CertificateLevelCard)(((PVECoachAssessmentPanelBase)(pVECoachAssessmentPanel)).u_UIItem_CertificateLevelCard)).SetCradData((cfg.Coach.CCoachLevel)(cCoachLevel2), (cfg.Coach.CCoachLevel)(cCoachLevel));
							if (((cfg.Coach.CCoachLevel)(cCoachLevel)).RequiredTeamGrade != ((cfg.Coach.CCoachLevel)(cCoachLevel2)).RequiredTeamGrade)
							{
								num2 = 3;
								continue;
							}
							goto IL_0173;
						}
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01fe;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_0173;
						case 4:
							{
								((Btn_Go)(((PVECoachAssessmentPanelBase)(pVECoachAssessmentPanel)).u_UIBtn_Go)).SetBtnGoData((cfg.Coach.CCoachLevel)(pVECoachAssessmentPanel._curCoachLevelInfo));
								break;
							}
							IL_01fe:
							num2 = 5;
							continue;
							IL_0173:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVECoachAssessmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVECoachAssessmentPanel pVECoachAssessmentPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (pVECoachAssessmentPanel._coachComponent != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0147;
						case 4:
							pVECoachAssessmentPanel._runningComponent = ((CoachComponent)(pVECoachAssessmentPanel._coachComponent)).RunningComp();
							goto IL_0147;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00da;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00da;
						case 5:
							{
								((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).GetCoachPrivilegeInfo();
								((ETTask)(((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).GetCurrentCoachLevelInfo())).Coroutine();
								((YIUILoopScroll<CoachPrivilegeData, Item_ActivateDemand>)(pVECoachAssessmentPanel._loopScroll)).SetDataRefresh((IList<CoachPrivilegeData>)(pVECoachAssessmentPanel._coachPrivilegeItemDatas));
								((ETTask)(((YIUILoopScroll<CoachPrivilegeData, Item_ActivateDemand>)(pVECoachAssessmentPanel._loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
								((Behaviour)(((PVECoachAssessmentPanelBase)(pVECoachAssessmentPanel)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect)).enabled = (((((GuideTriggerService.RunningGuideId == 3001001) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0;
								((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).RegisterCoachNotifications();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0147:
							num2 = 5;
							continue;
							IL_00da:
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
		private struct <RefreshTeamBriefForSlotLimit>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVECoachAssessmentPanel <>4__this;

			private cfg.Coach.CCoachLevel <levelInfo>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVECoachAssessmentPanel pVECoachAssessmentPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 5);
					ETTask eTTask = default;
					ref <RefreshTeamBriefForSlotLimit>d__43 reference = default;
					cfg.Coach.CCoachLevel cCoachLevel = default;
					while (true)
					{
						ref <RefreshTeamBriefForSlotLimit>d__43 reference2;
						cfg.Coach.CCoachLevel cCoachLevel2;
						switch (num2)
						{
						case 2:
							eTTask = ((ETTask)(((CoachRunningComponent)(pVECoachAssessmentPanel._runningComponent)).RefreshTeamBriefList(((int)((cfg.Coach.CCoachLevel)(<levelInfo>5__2)).RequiredTeamGrade)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00ab;
						case 0:
							reference2 = ref reference;
							cCoachLevel2 = pVECoachAssessmentPanel._curCoachLevelInfo;
							goto IL_01c1;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(pVECoachAssessmentPanel.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 6;
							continue;
						default:
							reference2 = ref this;
							cCoachLevel2 = ((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).GetCoachLevelInfo((pVECoachAssessmentPanel._curCoachLevel));
							if (cCoachLevel2 == null)
							{
								cCoachLevel = cCoachLevel2;
								reference = ref reference2;
								num2 = 0;
								continue;
							}
							goto IL_01c1;
						case 7:
							reference.<levelInfo>5__2 = cCoachLevel;
							if (<levelInfo>5__2 != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 6:
							{
								((Btn_Go)(((PVECoachAssessmentPanelBase)(pVECoachAssessmentPanel)).u_UIBtn_Go)).SetBtnGoData((cfg.Coach.CCoachLevel)(<levelInfo>5__2));
								break;
							}
							IL_01c1:
							cCoachLevel = cCoachLevel2;
							reference = ref reference2;
							num2 = 7;
							continue;
							IL_00ab:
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
					<levelInfo>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<levelInfo>5__2 = null;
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
		private struct <RunSupplyWatchAsync>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVECoachAssessmentPanel <>4__this;

			public long nextDeliveryTime;

			public ETCancellationToken token;

			private object <>u__1;

			private int <attempt>5__2;

			private long <lastSupplyTsBefore>5__3;

			private int <todaySupplyCountBefore>5__4;

			private int <deliverTimeBefore>5__5;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVECoachAssessmentPanel pVECoachAssessmentPanel = <>4__this;
				try
				{
					switch (num)
					{
					case 1:
						break;
					case 2:
						goto IL_0352;
					default:
						goto IL_056d;
					case 0:
						goto IL_080c;
					}
					int num2 = 27;
					goto IL_0037;
					IL_080c:
					num2 = 26;
					goto IL_0037;
					IL_0037:
					int num10 = default;
					ref <RunSupplyWatchAsync>d__30 reference2 = default;
					ETTask<bool> eTTask2 = default;
					long num16 = default;
					long? num14 = default;
					int num5 = default;
					bool flag = default;
					ETTask eTTask = default;
					long? num4 = default;
					ref <RunSupplyWatchAsync>d__30 reference3 = default;
					long num7 = default;
					CoachRunningComponent coachRunningComponent = default;
					ref <RunSupplyWatchAsync>d__30 reference5 = default;
					int num17 = default;
					int num18 = default;
					ref <RunSupplyWatchAsync>d__30 reference6 = default;
					int num13 = default;
					while (true)
					{
						int num15;
						ref <RunSupplyWatchAsync>d__30 reference;
						long num6;
						int num9;
						int num11;
						int num12;
						ref <RunSupplyWatchAsync>d__30 reference4;
						int num8;
						switch (num2)
						{
						case 28:
							num15 = (pVECoachAssessmentPanel._runningComponent.IsSupplySend ? 1 : 0);
							if (((CoachRunningComponent)(pVECoachAssessmentPanel._runningComponent)).GetLastSupplyTimestamp() == <lastSupplyTsBefore>5__3)
							{
								num10 = num15;
								num2 = 6;
								continue;
							}
							goto IL_08d9;
						case 35:
							reference = ref reference2;
							num6 = 0;
							goto IL_0881;
						case 42:
							if (!((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).IsSupplyWatchTokenValid((ETCancellationToken)(token)))
							{
								goto IL_00f3;
							}
							num2 = 29;
							continue;
						case 2:
							if (<attempt>5__2 > 6)
							{
								goto IL_021b;
							}
							num2 = 8;
							continue;
						case 17:
							pVECoachAssessmentPanel._runningComponent = ((CoachComponent)(pVECoachAssessmentPanel._coachComponent)).RunningComp();
							num2 = ((pVECoachAssessmentPanel._runningComponent == null) ? 41 : 28);
							continue;
						case 41:
							((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).StopSupplyWatch();
							goto end_IL_0037;
						case 11:
						{
							bool flag2 = ((ETTask<bool>)(eTTask2)).GetResult();
							if (!((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).IsSupplyWatchTokenValid((ETCancellationToken)(token)))
							{
								goto end_IL_0037;
							}
							if (flag2)
							{
								num2 = 17;
								continue;
							}
							goto IL_035e;
						}
						case 1:
							num16 = ((CoachRunningComponent)(((CoachComponent)(pVECoachAssessmentPanel._coachComponent)).RunningComp())).GetLastSupplyTimestamp() + pVECoachAssessmentPanel._coachComponent.SupplyDeliverTime;
							num14 = ((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).GetSupplyRemainMs((num16));
							if (num14.HasValue)
							{
								num2 = 39;
								continue;
							}
							goto end_IL_0037;
						case 0:
							if (((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).CanWaitSupplyDelivery())
							{
								num2 = 3;
								continue;
							}
							goto IL_021b;
						case 39:
							if (num14.Value > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 10;
								continue;
							}
							goto end_IL_0037;
						case 34:
							if (num5 == 0)
							{
								if (!flag)
								{
									num2 = 31;
									continue;
								}
								goto IL_021b;
							}
							num2 = 18;
							continue;
						case 25:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((num4.Value), (ETCancellationToken)(token), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0629;
						case 6:
							num15 = num10;
							if (((CoachRunningComponent)(pVECoachAssessmentPanel._runningComponent)).GetTodaySupplyCount() == <todaySupplyCountBefore>5__4)
							{
								num10 = num15;
								num2 = 14;
								continue;
							}
							goto IL_08d9;
						case 15:
							((ETTask)(eTTask)).GetResult();
							goto IL_07da;
						case 13:
							if (((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).IsSupplyWatchTokenValid((ETCancellationToken)(token)))
							{
								num2 = 40;
								continue;
							}
							goto end_IL_0037;
						case 30:
							((ETTask)(eTTask)).GetResult();
							break;
						case 31:
							if (!((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).CanWaitSupplyDelivery())
							{
								goto IL_021b;
							}
							goto IL_035e;
						case 8:
							if (((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).IsSupplyWatchTokenValid((ETCancellationToken)(token)))
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						case 22:
							reference3.<lastSupplyTsBefore>5__3 = num7;
							if (coachRunningComponent == null)
							{
								reference5 = ref this;
								num2 = 32;
							}
							else
							{
								reference5 = ref this;
								num2 = 19;
							}
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 43:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0728;
						case 5:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							num9 = num10;
							num11 = ((((pVECoachAssessmentPanel._coachComponent.SupplyDeliverTime == <deliverTimeBefore>5__5) ? 1 : 0) == 0) ? 1 : 0);
							goto IL_08e7;
						case 24:
							num12 = num17;
							flag = (byte)num18 != 0;
							if (((uint)num12 | (flag ? 1u : 0u)) != 0)
							{
								num5 = num12;
								num2 = 36;
								continue;
							}
							goto IL_0905;
						case 32:
							reference4 = ref reference5;
							num8 = 0;
							goto IL_08ad;
						case 38:
							if (<attempt>5__2 < 6)
							{
								num2 = 20;
								continue;
							}
							goto IL_07da;
						case 10:
							((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).ArmSupplyWatch((num16));
							goto end_IL_0037;
						case 3:
							coachRunningComponent = ((CoachComponent)(pVECoachAssessmentPanel._coachComponent)).RunningComp();
							if (coachRunningComponent == null)
							{
								reference2 = ref this;
								num2 = 35;
							}
							else
							{
								reference2 = ref this;
								num2 = 9;
							}
							continue;
						case 27:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0859;
						case 9:
							reference = ref reference2;
							num6 = ((CoachRunningComponent)(coachRunningComponent)).GetLastSupplyTimestamp();
							goto IL_0881;
						default:
							num4 = ((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).GetSupplyRemainMs((nextDeliveryTime));
							if (num4.HasValue)
							{
								num2 = 12;
								continue;
							}
							goto IL_00f3;
						case 7:
							reference6.<todaySupplyCountBefore>5__4 = num13;
							<deliverTimeBefore>5__5 = pVECoachAssessmentPanel._coachComponent.SupplyDeliverTime;
							eTTask2 = ((ETTask<bool>)(((CoachNetworkComponent)(((CoachComponent)(pVECoachAssessmentPanel._coachComponent)).NetworkComp())).RequestCoachTowerMainInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 33;
								continue;
							}
							goto IL_0859;
						case 36:
							num12 = num5;
							((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).RefreshPanelAfterSupplySync();
							goto IL_0905;
						case 16:
							if (!((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).IsSupplyWatchTokenValid((ETCancellationToken)(token)))
							{
								goto end_IL_0037;
							}
							num2 = 23;
							continue;
						case 37:
							num9 = num10;
							num11 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_08e7;
						case 33:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 19:
							reference4 = ref reference5;
							num8 = ((CoachRunningComponent)(coachRunningComponent)).GetTodaySupplyCount();
							goto IL_08ad;
						case 20:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((2000), (ETCancellationToken)(token), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0728;
						case 26:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0629;
						case 23:
							pVECoachAssessmentPanel._supplyWatchToken = null;
							if (!((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).CanWaitSupplyDelivery())
							{
								goto end_IL_0037;
							}
							num2 = 1;
							continue;
						case 18:
							((PVECoachAssessmentPanel)(pVECoachAssessmentPanel)).ShowSupplyDeliveredNotification();
							goto IL_021b;
						case 40:
							<attempt>5__2 = 1;
							goto IL_07aa;
						case 12:
							if (num4.Value > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 25;
								continue;
							}
							goto IL_00f3;
						case 21:
							{
								int num3 = <attempt>5__2;
								<attempt>5__2 = ExprUtility.Add((num3), (1));
								goto IL_07aa;
							}
							IL_07aa:
							num2 = 2;
							continue;
							IL_0881:
							num7 = num6;
							reference3 = ref reference;
							num2 = 22;
							continue;
							IL_021b:
							num2 = 16;
							continue;
							IL_0859:
							num2 = 11;
							continue;
							IL_08ad:
							num13 = num8;
							reference6 = ref reference4;
							num2 = 7;
							continue;
							IL_0905:
							num5 = num12;
							num2 = 34;
							continue;
							IL_08e7:
							num18 = num11;
							num17 = num9;
							num2 = 24;
							continue;
							IL_0728:
							num2 = 15;
							continue;
							IL_00f3:
							num2 = 13;
							continue;
							IL_08d9:
							num10 = num15;
							num2 = 37;
							continue;
							IL_035e:
							num2 = 38;
							continue;
							IL_07da:
							num2 = 21;
							continue;
							IL_0629:
							num2 = 30;
							continue;
						}
						goto IL_056d;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0352:
					num2 = 43;
					goto IL_0037;
					IL_056d:
					num2 = 42;
					goto IL_0037;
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

		private CoachComponent _coachComponent;

		private CoachRunningComponent _runningComponent;

		private cfg.Coach.CCoachLevel _curCoachLevelInfo;

		private int _curCoachLevel;

		private YIUILoopScroll<CoachPrivilegeData, Item_ActivateDemand> _loopScroll;

		private List<CoachPrivilegeData> _coachPrivilegeItemDatas = new List<CoachPrivilegeData>();

		private int CoachLevelHelpTextID = 300167;

		private int CoachQualificationHelpTextID = 300168;

		private ETCancellationToken _supplyWatchToken;

		private bool _supplyWatchOpened;

		private const int SupplyRefreshRetryIntervalMs = 2000;

		private const int SupplyRefreshMaxAttempts = 6;

		protected override void Initialize()
		{
			_coachComponent = ((Entity)(YIUIComponent.ClientScene)).CoachComp();
			_loopScroll = new YIUILoopScroll<CoachPrivilegeData, Item_ActivateDemand>(((PVECoachAssessmentPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect, ItemRenderer);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CoachUpdatePrivilegeActiveState>)(new Action<Evt_CoachUpdatePrivilegeActiveState>(PrivilegeActiveStateChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((UnityEngine.Events.UnityEvent)(((Button)(((PVECoachAssessmentPanelBase)(this)).u_ComBtn_SwitchRightUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				((ETTask)(((PVECoachAssessmentPanel)(this)).OnEventChangeCoachLevelAction((1)))).Coroutine();
			})));
			((UnityEngine.Events.UnityEvent)(((Button)(((PVECoachAssessmentPanelBase)(this)).u_ComBtn_SwitchLeftUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				((ETTask)(((PVECoachAssessmentPanel)(this)).OnEventChangeCoachLevelAction((-1)))).Coroutine();
			})));
			((UnityEngine.Events.UnityEvent)(((Button)(((PVECoachAssessmentPanelBase)(this)).u_ComBtn_BackUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				((ETTask)(((PVECoachAssessmentPanel)(this)).OnEventClickBackCurrentCoachLevelAction())).Coroutine();
			})));
			((Panel_Back)(((PVECoachAssessmentPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(BackLobby)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 0;
			cfg.Coach.CCoachLevel cCoachLevel2 = default;
			cfg.Coach.CCoachLevel cCoachLevel3 = default;
			while (true)
			{
				cfg.Coach.CCoachLevel cCoachLevel;
				switch (num)
				{
				case 5:
					((Btn_Go)(((PVECoachAssessmentPanelBase)(this)).u_UIBtn_Go)).SetBtnGoData((cfg.Coach.CCoachLevel)(cCoachLevel2));
					return;
				case 2:
					cCoachLevel2 = cCoachLevel3;
					if (cCoachLevel2 != null)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					((PVECoachAssessmentPanel)(this)).StartSupplyWatch();
					goto IL_0114;
				case 3:
					cCoachLevel = ((PVECoachAssessmentPanel)(this)).GetCoachLevelInfo((_curCoachLevel));
					if (cCoachLevel == null)
					{
						cCoachLevel3 = cCoachLevel;
						num = 1;
						continue;
					}
					break;
				default:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Behaviour)(((PVECoachAssessmentPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect)).enabled = (((((GuideTriggerService.RunningGuideId == ExprUtility.Multiply((-2111114413), (-1878301037))) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					if (_supplyWatchOpened)
					{
						num = 4;
						continue;
					}
					goto IL_0114;
				case 1:
					{
						cCoachLevel = _curCoachLevelInfo;
						break;
					}
					IL_0114:
					num = 3;
					continue;
				}
				cCoachLevel3 = cCoachLevel;
				num = 2;
			}
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
			((PVECoachAssessmentPanel)(this)).StopSupplyWatch();
		}

		protected override void OnDestroy()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CoachUpdatePrivilegeActiveState>)(new Action<Evt_CoachUpdatePrivilegeActiveState>(PrivilegeActiveStateChanged)));
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		protected override void OnOpenTweenStart()
		{
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(ExprUtility.Add((2138361805), (-2138361779))));
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30128), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			((BasePanel)(this)).OnOpenTweenStart();
		}

		protected override void OnOpenTweenEnd()
		{
			((BasePanel)(this)).OnOpenTweenEnd();
			((DelayedNotificationComponent)(((Entity)(YIUIComponent.ClientScene)).DelayedNotificationComp())).EnterOrResumeScope((ENotificationScopeType)(16));
			_supplyWatchOpened = (byte)(1) != 0;
			((PVECoachAssessmentPanel)(this)).StartSupplyWatch();
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			_supplyWatchOpened = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((PVECoachAssessmentPanel)(this)).StopSupplyWatch();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(ExprUtility.Add((2138361805), (-2138361779))));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__20))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void RegisterCoachNotifications()
		{
			int num = 0;
			DelayedNotificationComponent delayedNotificationComponent = default;
			ENotificationScopeType scopeType = default;
			<>c__DisplayClass21_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((DelayedNotificationComponent)(delayedNotificationComponent)).Register((IDelayedNotificationData)(new CommonActionNotification(() =>
					{
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_CoachAssessmentResultPanel>((EWindowOpenOption)(0)))).Coroutine();
						((CoachComponent)(_coachComponent)).ClearLastMatchResultCache();
					}, scopeType, (ENotificationCategoryType)999, (ENotificationBlockType)(0), 0)));
					goto IL_0032;
				default:
					scopeType = (ENotificationScopeType)16;
					delayedNotificationComponent = ((Entity)(_coachComponent)).DelayedNotificationComp();
					num = ((((CoachComponent)(_coachComponent)).RunningComp().NewSeasonFlag == (1)) ? 1 : 3);
					break;
				case 3:
					obj = new <>c__DisplayClass21_0();
					obj.<>4__this = this;
					if (((CoachComponent)(_coachComponent)).TryGetLastMatchResult(out obj.result))
					{
						num = 2;
						break;
					}
					goto IL_0032;
				case 2:
					((DelayedNotificationComponent)(delayedNotificationComponent)).Register((IDelayedNotificationData)(new CommonActionNotification(obj.<RegisterCoachNotifications>b__1, scopeType, (ENotificationCategoryType)999, (ENotificationBlockType)(0), 0)));
					goto IL_0032;
				case 4:
					{
						((PVECoachAssessmentPanel)(this)).RegisterSupplyDeliveredNotification((DelayedNotificationComponent)(delayedNotificationComponent));
						return;
					}
					IL_0032:
					num = 4;
					break;
				}
			}
		}

		private void RegisterSupplyDeliveredNotification(DelayedNotificationComponent notificationComp)
		{
			int num = 2;
			<>c__DisplayClass22_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!_runningComponent.IsSupplySend)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					if (_runningComponent != null)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					obj.todaySupplyCount = ((CoachRunningComponent)(_runningComponent)).GetTodaySupplyCount();
					obj.maxSupplyCount = ((CoachRunningComponent)(_runningComponent)).GetActiveSupplyDeliveryLimitIncreaseCount();
					((DelayedNotificationComponent)(notificationComp)).Register((IDelayedNotificationData)(new CommonActionNotification(obj.<RegisterSupplyDeliveredNotification>b__0, (ENotificationScopeType)16, (ENotificationCategoryType)(0), (ENotificationBlockType)(1), ExprUtility.Multiply((-1691519837), (0)))));
					return;
				}
				obj = new <>c__DisplayClass22_0();
				obj.<>4__this = this;
				if (notificationComp != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private unsafe void OpenSupplyDeliveredPopup(int todaySupplyCount, int maxSupplyCount)
		{
			int num = 2;
			Func<MessageBoxStyle, Func<ETTask>, ETTask> callback = default;
			PopupData popupData3 = default;
			PopupData popupData2 = default;
			PanelMgr panelMgr2 = default;
			while (true)
			{
				PanelMgr panelMgr3;
				PopupData popupData4;
				PopupData popupData5;
				Func<MessageBoxStyle, Func<ETTask>, ETTask> func;
				switch (num)
				{
				default:
					panelMgr3 = YIUIFramework.Singleton<PanelMgr>.Inst;
					popupData4 = new PopupData
					{
						PopupState = (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525)),
						Title = "提示",
						Style = (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)),
						ContentText = ZString.Format((string)(Lang.GetText((300184), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (todaySupplyCount), (maxSupplyCount)),
						OkLabel = "确定"
					};
					popupData5 = popupData4;
					func = <>c.<>9__23_0;
					if (func == null)
					{
						callback = func;
						popupData3 = popupData5;
						popupData2 = popupData4;
						panelMgr2 = panelMgr3;
						num = 1;
						break;
					}
					goto IL_00ef;
				case 1:
					panelMgr3 = panelMgr2;
					popupData4 = popupData2;
					popupData5 = popupData3;
					func = (<>c.<>9__23_0 = [AsyncStateMachine(typeof(<>c.<<OpenSupplyDeliveredPopup>b__23_0>d))] (MessageBoxStyle style, Func<ETTask> close) =>
					{
						<>c.<<OpenSupplyDeliveredPopup>b__23_0>d obj = default;
						obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
						obj.close = close;
						obj.<>1__state = -1;
						((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
						return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
					});
					goto IL_00ef;
				case 0:
					{
						PanelMgr panelMgr = panelMgr2;
						PopupData popupData = popupData2;
						popupData3.Callback = callback;
						((ETTask)(((PanelMgr)(panelMgr)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(popupData), (EWindowOpenOption)(0)))).Coroutine();
						return;
					}
					IL_00ef:
					callback = func;
					popupData3 = popupData5;
					popupData2 = popupData4;
					panelMgr2 = panelMgr3;
					num = 0;
					break;
				}
			}
		}

		private void StartSupplyWatch()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (((PVECoachAssessmentPanel)(this)).CanWaitSupplyDelivery())
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((PVECoachAssessmentPanel)(this)).ArmSupplyWatch((((CoachRunningComponent)(((CoachComponent)(_coachComponent)).RunningComp())).GetLastSupplyTimestamp() + _coachComponent.SupplyDeliverTime));
					return;
				}
				((PVECoachAssessmentPanel)(this)).StopSupplyWatch();
				if (!_supplyWatchOpened)
				{
					return;
				}
				num = 1;
			}
		}

		private void ArmSupplyWatch(long nextDeliveryTime)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((PVECoachAssessmentPanel)(this)).GetSupplyRemainMs((nextDeliveryTime)).HasValue)
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((PVECoachAssessmentPanel)(this)).RunSupplyWatchAsync((nextDeliveryTime), (ETCancellationToken)(_supplyWatchToken = new ETCancellationToken())))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private bool ShouldRestartSupplyWatch()
		{
			int num = 2;
			long? num2 = default;
			CoachRunningComponent coachRunningComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					num2 = ((PVECoachAssessmentPanel)(this)).GetSupplyRemainMs((ExprUtility.Add((((CoachRunningComponent)(coachRunningComponent)).GetLastSupplyTimestamp()), (_coachComponent.SupplyDeliverTime))));
					num = ((!num2.HasValue) ? 1 : 8);
					break;
				case 0:
					return (byte)(1) != 0;
				case 5:
					return (byte)(1) != 0;
				case 6:
					obj = ((CoachComponent)(_coachComponent)).RunningComp();
					goto IL_012c;
				case 7:
					coachRunningComponent = (CoachRunningComponent)obj2;
					num = ((coachRunningComponent != null) ? 3 : 0);
					break;
				case 4:
					if (_coachComponent != null)
					{
						num = 6;
						break;
					}
					obj = null;
					goto IL_012c;
				default:
					num = ((_supplyWatchToken != null) ? 4 : 5);
					break;
				case 8:
					return num2.Value > ExprUtility.Multiply((-1691519837), (0));
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_012c:
					obj2 = obj;
					num = 7;
					break;
				}
			}
		}

		private void StopSupplyWatch()
		{
			int num = 2;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					return;
				}
				ETCancellationToken supplyWatchToken = _supplyWatchToken;
				_supplyWatchToken = null;
				if (supplyWatchToken == null)
				{
					eTCancellationToken = supplyWatchToken;
					num = 0;
				}
				else
				{
					eTCancellationToken = supplyWatchToken;
					num = 1;
				}
			}
		}

		private bool IsSupplyWatchTokenValid(ETCancellationToken token)
		{
			return ((token != null) ? 0 : 1) switch
			{
				1 => (byte)(0) != 0, 
				_ => _supplyWatchToken == token, 
			};
		}

		private long? GetSupplyRemainMs(long nextDeliveryTime)
		{
			int num = 2;
			long num2 = default;
			ZoneSession zoneSession = default;
			Scene scene = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					num2 = (long)((ServerTimeClock)(((ZoneSession)(zoneSession)).ServerTimeClock)).GetServerTime();
					num = ((num2 <= 0) ? 0 : 1);
					continue;
				case 3:
					return null;
				case 5:
					obj2 = null;
					goto IL_00dd;
				case 7:
					obj2 = ((Entity)(scene)).GetComponent<ZoneSession>();
					goto IL_00dd;
				case 6:
					zoneSession = (ZoneSession)obj;
					num = ((zoneSession == null) ? 3 : 4);
					continue;
				case 0:
					return null;
				case 1:
					{
						return ExprUtility.Subtract((nextDeliveryTime), (num2)) * ExprUtility.Multiply((654786763), (-1431824712));
					}
					IL_00dd:
					obj = obj2;
					num = 6;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 5;
				}
				else
				{
					scene = clientScene;
					num = 7;
				}
			}
		}

		[AsyncStateMachine(typeof(<RunSupplyWatchAsync>d__30))]
		private unsafe ETTask RunSupplyWatchAsync(long nextDeliveryTime, ETCancellationToken token)
		{
			<RunSupplyWatchAsync>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.nextDeliveryTime = nextDeliveryTime;
			obj.token = token;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool CanWaitSupplyDelivery()
		{
			int num = 2;
			int num2 = default;
			CoachRunningComponent coachRunningComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					obj2 = ((CoachComponent)(_coachComponent)).RunningComp();
					goto IL_011d;
				case 8:
					return (byte)(0) != 0;
				case 3:
					num2 = ((CoachRunningComponent)(coachRunningComponent)).GetActiveSupplyDeliveryLimitIncreaseCount();
					num = ((num2 > 0) ? 0 : 6);
					break;
				case 1:
					coachRunningComponent = (CoachRunningComponent)obj;
					num = ((coachRunningComponent == null) ? 5 : 7);
					break;
				default:
					if (_coachComponent == null)
					{
						obj2 = null;
						goto IL_011d;
					}
					num = 4;
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((CoachRunningComponent)(coachRunningComponent)).GetLastSupplyTimestamp() > 0) ? 3 : 8);
					break;
				case 0:
					return ((CoachRunningComponent)(coachRunningComponent)).GetTodaySupplyCount() < num2;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_011d:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		private void RefreshPanelAfterSupplySync()
		{
						goto __obf_state_366_default;
			__obf_state_366_default:
				if (!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_366_0;
				}
				return;
			__obf_state_366_0:
				if (_runningComponent != null)
				{
					goto __obf_state_366_2;
				}
				return;
			__obf_state_366_2:
				((PVECoachAssessmentPanel)(this)).GetCoachPrivilegeInfo();
				((PVECoachAssessmentPanel)(this)).SetCoachLevelInfo();
				((YIUILoopScroll<CoachPrivilegeData, Item_ActivateDemand>)(_loopScroll)).SetDataRefresh((IList<CoachPrivilegeData>)(_coachPrivilegeItemDatas));
				return;


		}

		private void ShowSupplyDeliveredNotification()
		{
			int num = 1;
			DelayedNotificationComponent delayedNotificationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!delayedNotificationComponent.IsNotifying)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((DelayedNotificationComponent)(delayedNotificationComponent)).EnterOrResumeScope((ENotificationScopeType)(16));
					return;
				}
				delayedNotificationComponent = ((Entity)(_coachComponent)).DelayedNotificationComp();
				((PVECoachAssessmentPanel)(this)).RegisterSupplyDeliveredNotification((DelayedNotificationComponent)(delayedNotificationComponent));
				if (!delayedNotificationComponent.ScopeLocked)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnEventClickBackCurrentCoachLevelAction>d__34))]
		protected unsafe ETTask OnEventClickBackCurrentCoachLevelAction()
		{
			<OnEventClickBackCurrentCoachLevelAction>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventChangeCoachLevelAction>d__35))]
		protected unsafe ETTask OnEventChangeCoachLevelAction(int p1)
		{
			<OnEventChangeCoachLevelAction>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickCertificateBtnHelpAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(((PVECoachAssessmentPanelBase)(this)).u_ComBtn_HelpRectTransform), (string)(Lang.GetText((CoachQualificationHelpTextID), (((byte)(0))) != 0)), (string)(Lang.GetText((300172), (((byte)(0))) != 0)), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected override void OnEventClickQuarterlyRankingBtnHelpAction()
		{
			((PVECoachAssessmentPanel)(this)).ShowRulesPopup((string)("教练等级特权"), (CoachLevelHelpTextID));
		}

		private void ShowRulesPopup(string title, int textId)
		{
			switch (0)
			{
			}
			List<TextParagraph> list = Lang.GetTextParagraphs((string)(Lang.GetText((textId), (((byte)(0))) != 0)));
			List<(string title, string content)> contentList = new List<(string, string)>(list.Count);
			List<TextParagraph>.Enumerator enumerator = list.GetEnumerator();
			try
			{
				while (true)
				{
					IL_00b0:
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
							goto end_IL_0065;
						}
						TextParagraph current = enumerator.Current;
						contentList.Add((current.Title, current.Content));
						goto IL_00b0;
						continue;
						end_IL_0065:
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
				Title = title,
				CloseOnClickBackground = ((byte)(1) != 0),
				Style = (MessageBoxStyle)(4),
				PopupState = (CommonPopupState)2,
				ContentPrefabPath = "VGameUI/Common/Prefabs/Item/ScrollRulesGroup.prefab",
				UIType = typeof(ScrollRulesGroup),
				SetupUIAction = (object o) =>
				{
					int num2 = 1;
					ScrollRulesGroup scrollRulesGroup = default;
					while (true)
					{
						switch (num2)
						{
						default:
							scrollRulesGroup = o as ScrollRulesGroup;
							if (scrollRulesGroup == null)
							{
								return;
							}
							break;
						case 0:
							((ScrollRulesGroup)(scrollRulesGroup)).SetData((List<(string title, string content)>)(contentList));
							return;
						}
						num2 = 0;
					}
				}
			};
			TraceRt.ViewEnter((374486901));
			UIHelper.ShowPopup((PopupData)(popupData));
			TraceRt.ViewExit();
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((evt.Type != (EGuideSpecialTargetType)9) ? 0 : 2);
					break;
				case 2:
					evt.Result = ((PVECoachAssessmentPanel)(this)).FindCoachPrivilegeCellRect((string)(evt.Param));
					return;
				case 0:
					if (evt.Type != (EGuideSpecialTargetType)9)
					{
						return;
					}
					num = 1;
					break;
				default:
					if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 1:
					evt.Result = ((PVECoachAssessmentPanel)(this)).FindCoachPrivilegeCellRect((string)(evt.Param));
					return;
				}
			}
		}

		private RectTransform FindCoachPrivilegeCellRect(string param)
		{
			int num2 = default;
			Item_ActivateDemand item_ActivateDemand = default;
			int result = default;
						goto __obf_state_367_default;
			__obf_state_367_6:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00a2;
			__obf_state_367_0:
				item_ActivateDemand = ((YIUILoopScroll<CoachPrivilegeData, Item_ActivateDemand>)(_loopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
				if (item_ActivateDemand != null)
				{
					goto __obf_state_367_3;
				}
				goto IL_0096;
			__obf_state_367_default:
				if (_loopScroll != null)
				{
					goto __obf_state_367_1;
				}
				goto IL_00f5;
			__obf_state_367_2:
				num2 = ((YIUILoopScroll<CoachPrivilegeData, Item_ActivateDemand>)(_loopScroll)).ItemStart;
				goto IL_00a2;
			__obf_state_367_5:
				if (num2 < ((YIUILoopScroll<CoachPrivilegeData, Item_ActivateDemand>)(_loopScroll)).ItemEnd)
				{
					goto __obf_state_367_0;
				}
				return null;
			__obf_state_367_1:
				if (int.TryParse(param, out result))
				{
					goto __obf_state_367_2;
				}
				goto IL_00f5;
			__obf_state_367_3:
				{
					RectTransform rectTransform = ((Item_ActivateDemand)(item_ActivateDemand)).GetRectTransform((result));
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						return rectTransform;
					}
					goto IL_0096;
				}
			IL_00f5:
				return null;
			IL_00a2:
				goto __obf_state_367_5;
			IL_0096:
				goto __obf_state_367_6;


		}

		private void BackLobby()
		{
			Scene clientScene = YIUIComponent.ClientScene;
			TraceRt.ViewEnter((211763378));
			ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
			TraceRt.ViewExit();
			((ETTask)(eTTask)).Coroutine();
		}

		private void PrivilegeActiveStateChanged(Evt_CoachUpdatePrivilegeActiveState evt)
		{
						goto __obf_state_368_default;
			__obf_state_368_4:
				((ETTask)(((PVECoachAssessmentPanel)(this)).RefreshTeamBriefForSlotLimit())).Coroutine();
				goto IL_00c6;
			__obf_state_368_1:
				if (((PVECoachAssessmentPanel)(this)).ShouldRestartSupplyWatch())
				{
					goto __obf_state_368_0;
				}
				return;
			__obf_state_368_0:
				((PVECoachAssessmentPanel)(this)).StartSupplyWatch();
				return;
			__obf_state_368_3:
				if (((CoachRunningComponent)(_runningComponent)).IsGloryMemoryTeamSlotPrivilege((evt.PrivilegeID)))
				{
					goto __obf_state_368_4;
				}
				goto IL_00c6;
			__obf_state_368_default:
				{
					_runningComponent = ((CoachComponent)(_coachComponent)).RunningComp();
					((PVECoachAssessmentPanel)(this)).GetCoachPrivilegeInfo();
					((PVECoachAssessmentPanel)(this)).SetCoachLevelInfo();
					if (_runningComponent != null)
					{
						goto __obf_state_368_3;
					}
					goto IL_00c6;
				}
			IL_00c6:
				goto __obf_state_368_1;


		}

		[AsyncStateMachine(typeof(<RefreshTeamBriefForSlotLimit>d__43))]
		private unsafe ETTask RefreshTeamBriefForSlotLimit()
		{
			<RefreshTeamBriefForSlotLimit>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetCurrentCoachLevelInfo>d__44))]
		private unsafe ETTask GetCurrentCoachLevelInfo()
		{
			<GetCurrentCoachLevelInfo>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void ItemRenderer(int index, CoachPrivilegeData data, Item_ActivateDemand item, bool select)
		{
			if (data != null && item != null)
			{
				switch (0)
				{
				}
				((Item_ActivateDemand)(item)).SetData((CoachPrivilegeData)(data));
			}
		}

		private void SetCoachLevelInfo()
		{
			int num = 6;
			int num4 = default;
			int num3 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				int num2;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 0:
					num2 = ((cfg.Coach.CCoachLevel)(_curCoachLevelInfo)).RankPercent;
					goto IL_00de;
				case 2:
				{
					num4 = num3;
					TextMeshProUGUI textMeshProUGUI4 = ((PVECoachAssessmentPanelBase)(this)).u_ComTxt_CurRankNum;
					if (num4 <= ((CoachRunningComponent)(_runningComponent)).GetNotRank())
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 1;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 4;
					}
					break;
				}
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("前{0}%"), (num4));
					goto IL_0104;
				default:
					num = ((((cfg.Coach.CCoachLevel)(_curCoachLevelInfo)).RankPercent < ((CoachRunningComponent)(_runningComponent)).GetRankPercent()) ? 0 : 5);
					break;
				case 4:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "无排名";
					goto IL_0104;
				case 5:
					num2 = ((CoachRunningComponent)(_runningComponent)).GetRankPercent();
					goto IL_00de;
				case 3:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((TMP_Text)(((PVECoachAssessmentPanelBase)(this)).u_ComTxt_CurActivatePrivilegeVaule)).text = (string)(((CoachRunningComponent)(_runningComponent)).GetActivePrivilegeCount().ToString());
						((TMP_Text)(((PVECoachAssessmentPanelBase)(this)).u_ComTxt_MaxActivatePrivilegeVaule)).text = (string)(((CoachRunningComponent)(_runningComponent)).GetMaxPrivilegeCount().ToString());
						((TMP_Text)(((PVECoachAssessmentPanelBase)(this)).u_ComTxt_CurPrivilegeVaule)).text = (string)(((CoachRunningComponent)(_runningComponent)).GetActivePrivilegePoints().ToString());
						((TMP_Text)(((PVECoachAssessmentPanelBase)(this)).u_ComTxt_MaxPrivilegeVaule)).text = (string)(((CoachRunningComponent)(_runningComponent)).GetMaxPrivilegePoints().ToString());
						return;
					}
					IL_00de:
					num3 = num2;
					num = 2;
					break;
					IL_0104:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 3;
					break;
				}
			}
		}

		private void GetCoachPrivilegeInfo()
		{
			switch (0)
			{
			default:
			{
				_coachPrivilegeItemDatas.Clear();
				using IEnumerator<CoachPrivilegeData> enumerator = ((IEnumerable<CoachPrivilegeData>)((CoachRunningComponent)(_runningComponent)).GetPrivileges()).GetEnumerator();
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 1;
							continue;
						}
						break;
					}
					CoachPrivilegeData current = enumerator.Current;
					_coachPrivilegeItemDatas.Add(current);
				}
			}
			}
		}

		private cfg.Coach.CCoachLevel GetCoachLevelInfo(int coachLevel)
		{
			int num = 0;
			cfg.Coach.CCoachLevel result = default;
			Dictionary<int, cfg.Coach.CCoachLevel> dictionary = default;
			KeyValuePair<int, cfg.Coach.CCoachLevel> current = default;
			while (true)
			{
				switch (num)
				{
				default:
					result = null;
					dictionary = ((cfg.Coach.TbCoachLevel)(((Tables)(CfgManager.tables)).TbCoachLevel)).DataMap;
					if (dictionary != null)
					{
						goto IL_0021;
					}
					break;
				case 1:
				{
					Dictionary<int, cfg.Coach.CCoachLevel>.Enumerator enumerator = dictionary.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0078:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									result = current.Value;
									goto end_IL_0063;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0063;
								}
								current = enumerator.Current;
								if (((cfg.Coach.CCoachLevel)(current.Value)).Level == coachLevel)
								{
									num = 0;
									continue;
								}
								goto IL_0078;
								continue;
								end_IL_0063:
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
			return result;
		}

		private void refreshCertificateBtnState(int coachLevel)
		{
			cfg.Coach.CCoachLevel cCoachLevel = ((PVECoachAssessmentPanel)(this)).GetCoachLevelInfo((coachLevel + ExprUtility.Xor((-2097817526), (-2097817525))));
			cfg.Coach.CCoachLevel cCoachLevel2 = ((PVECoachAssessmentPanel)(this)).GetCoachLevelInfo((ExprUtility.Subtract((coachLevel), (1))));
			((GameObject)(((UnityEngine.Component)(((PVECoachAssessmentPanelBase)(this)).u_ComBtn_SwitchRightUIButton)).gameObject)).SetActive(((CoachUtil.IsChallengeLevel((cfg.Coach.CCoachLevel)(cCoachLevel)) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((PVECoachAssessmentPanelBase)(this)).u_ComBtn_SwitchLeftUIButton)).gameObject)).SetActive((((cCoachLevel2 != null) ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
