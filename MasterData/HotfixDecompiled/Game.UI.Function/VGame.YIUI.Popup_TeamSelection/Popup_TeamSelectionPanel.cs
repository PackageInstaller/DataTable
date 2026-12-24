namespace VGame.YIUI.Popup_TeamSelection
{
	[PanelEvent]
	public sealed class Popup_TeamSelectionPanel : Popup_TeamSelectionPanelBase, IYIUIOpen<int, int>, IYIUIOpen, IYIUIOpen<TeamSelectionOpenParam>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<(int idx, int ipId)> <>9__38_0;

			internal int <TryGetCoreBoxOnStageIpIds>b__38_0((int idx, int ipId) a, (int idx, int ipId) b)
			{
				int num = 2;
				int num3 = default;
				int num5 = default;
				int num2 = default;
				while (true)
				{
					int num6;
					int num4;
					switch (num)
					{
					case 3:
						num3 = num5;
						if (b.idx <= 0)
						{
							num = 4;
							break;
						}
						(num6, _) = b;
						goto IL_00a5;
					case 1:
						num4 = 2147483647;
						goto IL_0099;
					case 4:
						num6 = 2147483647;
						goto IL_00a5;
					default:
						if (a.idx <= ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 1;
							break;
						}
						(num4, _) = a;
						goto IL_0099;
					case 0:
						{
							int value = num2;
							return num3.CompareTo(value);
						}
						IL_00a5:
						num2 = num6;
						num = 0;
						break;
						IL_0099:
						num5 = num4;
						num = 3;
						break;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass27_0
		{
			public int teamId;

			internal bool <GetTeamName>b__0(GloryMemoryTeamBriefData t)
			{
				return t.TeamId == teamId;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Popup_TeamSelectionPanel <>4__this;

			public int teamId;

			public int slotId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Popup_TeamSelectionPanel popup_TeamSelectionPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0086;
						default:
							eTTask = ((ETTask<bool>)(((Popup_TeamSelectionPanel)(popup_TeamSelectionPanel)).OpenInternalAsync((teamId), (slotId), (((byte)(0))) != 0, (System.Action)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0086;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0086:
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
		private struct <OnOpen>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Popup_TeamSelectionPanel <>4__this;

			public TeamSelectionOpenParam param;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Popup_TeamSelectionPanel popup_TeamSelectionPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 10 : 5);
					Popup_TeamSelectionPanel popup_TeamSelectionPanel8 = default;
					TeamSelectionOpenParam teamSelectionOpenParam5 = default;
					ETTask<bool> eTTask = default;
					Popup_TeamSelectionPanel popup_TeamSelectionPanel11 = default;
					int num19 = default;
					int num18 = default;
					int num17 = default;
					object obj2 = default;
					Popup_TeamSelectionPanel popup_TeamSelectionPanel4 = default;
					int num7 = default;
					int num6 = default;
					TeamSelectionOpenParam teamSelectionOpenParam3 = default;
					int num16 = default;
					int num14 = default;
					int num12 = default;
					Popup_TeamSelectionPanel popup_TeamSelectionPanel10 = default;
					Popup_TeamSelectionPanel popup_TeamSelectionPanel6 = default;
					int num9 = default;
					TeamSelectionOpenParam teamSelectionOpenParam = default;
					int num4 = default;
					Popup_TeamSelectionPanel popup_TeamSelectionPanel3 = default;
					while (true)
					{
						Popup_TeamSelectionPanel popup_TeamSelectionPanel7;
						int num10;
						Popup_TeamSelectionPanel popup_TeamSelectionPanel9;
						int num11;
						int num13;
						int num15;
						object obj;
						Popup_TeamSelectionPanel popup_TeamSelectionPanel2;
						int num3;
						int num5;
						switch (num2)
						{
						case 12:
							popup_TeamSelectionPanel7 = popup_TeamSelectionPanel8;
							num10 = 0;
							goto IL_01fa;
						case 2:
							popup_TeamSelectionPanel7 = popup_TeamSelectionPanel8;
							num10 = teamSelectionOpenParam5.TeamId;
							goto IL_01fa;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0192;
						default:
						{
							TeamSelectionOpenParam teamSelectionOpenParam6 = param;
							if (teamSelectionOpenParam6 == null)
							{
								teamSelectionOpenParam5 = teamSelectionOpenParam6;
								popup_TeamSelectionPanel8 = popup_TeamSelectionPanel;
								num2 = 12;
							}
							else
							{
								teamSelectionOpenParam5 = teamSelectionOpenParam6;
								popup_TeamSelectionPanel8 = popup_TeamSelectionPanel;
								num2 = 2;
							}
							continue;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = ((ETTask<bool>)(((Popup_TeamSelectionPanel)(popup_TeamSelectionPanel11)).OpenInternalAsync((num19), (num18), (((byte)num17)) != 0, (System.Action)(obj2)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0192;
						case 7:
						{
							Popup_TeamSelectionPanel popup_TeamSelectionPanel12 = popup_TeamSelectionPanel4;
							int num20 = num7;
							int num21 = num6;
							int num22 = 1;
							TeamSelectionOpenParam teamSelectionOpenParam4 = param;
							if (teamSelectionOpenParam4 == null)
							{
								teamSelectionOpenParam3 = teamSelectionOpenParam4;
								num16 = num22;
								num14 = num21;
								num12 = num20;
								popup_TeamSelectionPanel10 = popup_TeamSelectionPanel12;
								num2 = 3;
							}
							else
							{
								teamSelectionOpenParam3 = teamSelectionOpenParam4;
								num16 = num22;
								num14 = num21;
								num12 = num20;
								popup_TeamSelectionPanel10 = popup_TeamSelectionPanel12;
								num2 = 9;
							}
							continue;
						}
						case 3:
							popup_TeamSelectionPanel9 = popup_TeamSelectionPanel10;
							num11 = num12;
							num13 = num14;
							num15 = num16;
							obj = null;
							goto IL_026c;
						case 9:
							popup_TeamSelectionPanel9 = popup_TeamSelectionPanel10;
							num11 = num12;
							num13 = num14;
							num15 = num16;
							obj = teamSelectionOpenParam3.OnNextStep;
							goto IL_026c;
						case 8:
						{
							Popup_TeamSelectionPanel popup_TeamSelectionPanel5 = popup_TeamSelectionPanel6;
							int num8 = num9;
							TeamSelectionOpenParam teamSelectionOpenParam2 = param;
							if (teamSelectionOpenParam2 == null)
							{
								teamSelectionOpenParam = teamSelectionOpenParam2;
								num4 = num8;
								popup_TeamSelectionPanel3 = popup_TeamSelectionPanel5;
								num2 = 1;
							}
							else
							{
								teamSelectionOpenParam = teamSelectionOpenParam2;
								num4 = num8;
								popup_TeamSelectionPanel3 = popup_TeamSelectionPanel5;
								num2 = 0;
							}
							continue;
						}
						case 0:
							popup_TeamSelectionPanel2 = popup_TeamSelectionPanel3;
							num3 = num4;
							num5 = teamSelectionOpenParam.SlotId;
							goto IL_022e;
						case 1:
							popup_TeamSelectionPanel2 = popup_TeamSelectionPanel3;
							num3 = num4;
							num5 = 0;
							goto IL_022e;
						case 11:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_022e:
							num6 = num5;
							num7 = num3;
							popup_TeamSelectionPanel4 = popup_TeamSelectionPanel2;
							num2 = 7;
							continue;
							IL_01fa:
							num9 = num10;
							popup_TeamSelectionPanel6 = popup_TeamSelectionPanel7;
							num2 = 8;
							continue;
							IL_026c:
							obj2 = obj;
							num17 = num15;
							num18 = num13;
							num19 = num11;
							popup_TeamSelectionPanel11 = popup_TeamSelectionPanel9;
							num2 = 6;
							continue;
							IL_0192:
							num2 = 11;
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
		private struct <OpenInternalAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Popup_TeamSelectionPanel <>4__this;

			public bool flowMode;

			public System.Action onNextStep;

			public int teamId;

			public int slotId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Popup_TeamSelectionPanel popup_TeamSelectionPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 13 : 4);
					Popup_TeamSelectionPanel popup_TeamSelectionPanel6 = default;
					Popup_TeamSelectionPanel popup_TeamSelectionPanel8 = default;
					PVETeamEditorPanel pVETeamEditorPanel = default;
					ETTask eTTask = default;
					Popup_TeamSelectionPanel popup_TeamSelectionPanel4 = default;
					Popup_TeamSelectionPanel popup_TeamSelectionPanel9 = default;
					int isVtuberChallengeMode = default;
					Popup_TeamSelectionPanel popup_TeamSelectionPanel2 = default;
					int vtuberFeatureIpId = default;
					while (true)
					{
						Popup_TeamSelectionPanel popup_TeamSelectionPanel7;
						int num4;
						Popup_TeamSelectionPanel popup_TeamSelectionPanel3;
						int num3;
						Popup_TeamSelectionPanel popup_TeamSelectionPanel5;
						switch (num2)
						{
						case 10:
							popup_TeamSelectionPanel7 = popup_TeamSelectionPanel6;
							num4 = 0;
							goto IL_02ea;
						case 9:
							popup_TeamSelectionPanel3 = popup_TeamSelectionPanel8;
							num3 = 1;
							goto IL_02b0;
						case 6:
							pVETeamEditorPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PVETeamEditorPanel>();
							if (!flowMode)
							{
								popup_TeamSelectionPanel8 = popup_TeamSelectionPanel;
								num2 = 7;
							}
							else
							{
								popup_TeamSelectionPanel8 = popup_TeamSelectionPanel;
								num2 = 9;
							}
							continue;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_023c;
						case 7:
						{
							Popup_TeamSelectionPanel popup_TeamSelectionPanel10 = popup_TeamSelectionPanel8;
							if (pVETeamEditorPanel != null)
							{
								popup_TeamSelectionPanel4 = popup_TeamSelectionPanel10;
								num2 = 11;
							}
							else
							{
								popup_TeamSelectionPanel4 = popup_TeamSelectionPanel10;
								num2 = 14;
							}
							continue;
						}
						case 5:
							popup_TeamSelectionPanel9._isVtuberChallengeMode = (byte)isVtuberChallengeMode != 0;
							popup_TeamSelectionPanel5 = popup_TeamSelectionPanel;
							if (popup_TeamSelectionPanel._isVtuberChallengeMode)
							{
								popup_TeamSelectionPanel6 = popup_TeamSelectionPanel5;
								num2 = 2;
								continue;
							}
							goto IL_02ce;
						case 1:
							popup_TeamSelectionPanel._runningComponent = ((CoachComponent)(popup_TeamSelectionPanel._coachComponent)).RunningComp();
							goto IL_0143;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_023c;
						case 11:
							popup_TeamSelectionPanel3 = popup_TeamSelectionPanel4;
							num3 = (((PVETeamEditorPanel)(pVETeamEditorPanel)).IsVtuberChallengeMode ? 1 : 0);
							goto IL_02b0;
						case 0:
							((ETTask)(eTTask)).GetResult();
							popup_TeamSelectionPanel._flowMode = flowMode;
							popup_TeamSelectionPanel._onNextStep = onNextStep;
							popup_TeamSelectionPanel._curTeamId = teamId;
							popup_TeamSelectionPanel._curSlotId = slotId;
							if (popup_TeamSelectionPanel._coachComponent != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0143;
						case 12:
							popup_TeamSelectionPanel7 = popup_TeamSelectionPanel6;
							num4 = ((PVETeamEditorPanel)(pVETeamEditorPanel)).VtuberFeatureIpId;
							goto IL_02ea;
						case 2:
							popup_TeamSelectionPanel5 = popup_TeamSelectionPanel6;
							if (pVETeamEditorPanel == null)
							{
								goto IL_02ce;
							}
							popup_TeamSelectionPanel6 = popup_TeamSelectionPanel5;
							num2 = 12;
							continue;
						case 14:
							popup_TeamSelectionPanel3 = popup_TeamSelectionPanel4;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_02b0;
						case 8:
							{
								popup_TeamSelectionPanel2._vtuberFeatureIpId = vtuberFeatureIpId;
								((Popup_TeamSelectionPanel)(popup_TeamSelectionPanel)).GetSlotBriefData();
								((YIUILoopScroll<GloryMemorySlotBriefData, Item_Team>)(popup_TeamSelectionPanel._loopScroll)).SetDataRefresh((IList<GloryMemorySlotBriefData>)(popup_TeamSelectionPanel._slotBriefList));
								((Popup_TeamSelectionPanel)(popup_TeamSelectionPanel)).ApplyFlowModeUI();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0143:
							num2 = 6;
							continue;
							IL_02ea:
							vtuberFeatureIpId = num4;
							popup_TeamSelectionPanel2 = popup_TeamSelectionPanel7;
							num2 = 8;
							continue;
							IL_02ce:
							popup_TeamSelectionPanel6 = popup_TeamSelectionPanel5;
							num2 = 10;
							continue;
							IL_02b0:
							isVtuberChallengeMode = num3;
							popup_TeamSelectionPanel9 = popup_TeamSelectionPanel3;
							num2 = 5;
							continue;
							IL_023c:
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
		private struct <ResumeFromDetailAsync>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Popup_TeamSelectionPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Popup_TeamSelectionPanel popup_TeamSelectionPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0057;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((UIBase)(popup_TeamSelectionPanel)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((Popup_TeamSelectionPanel)(popup_TeamSelectionPanel)).RefreshTeamList();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0057;
						default:
							if ((UnityEngine.Object)(popup_TeamSelectionPanel.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 3;
							continue;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0057:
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

		private CoachComponent _coachComponent;

		private CoachRunningComponent _runningComponent;

		private List<GloryMemorySlotBriefData> _slotBriefList = new List<GloryMemorySlotBriefData>();

		private List<int> _slotTeamIdList = new List<int>();

		private readonly List<int> _coreBoxHeadIpIds = new List<int>(3);

		private readonly List<(int idx, int ipId)> _coreBoxStage = new List<(int, int)>(3);

		private YIUILoopScroll<GloryMemorySlotBriefData, Item_Team> _loopScroll;

		private int _curTeamId;

		private int _curSlotId;

		private bool _isVtuberChallengeMode;

		private int _vtuberFeatureIpId;

		private bool _flowMode;

		private System.Action _onNextStep;

		protected override void Initialize()
		{
			int num = 5;
			EventDispatcherComponent eventDispatcherComponent10 = default;
			EventDispatcherComponent eventDispatcherComponent11 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			EventDispatcherComponent eventDispatcherComponent8 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent9;
				EventDispatcherComponent eventDispatcherComponent2;
				switch (num)
				{
				case 8:
					return;
				case 1:
					eventDispatcherComponent9 = eventDispatcherComponent10;
					goto IL_0205;
				case 0:
					eventDispatcherComponent9 = eventDispatcherComponent10;
					((EventDispatcherComponent)(eventDispatcherComponent11)).RegisterEvent((Action<Evt_CoachChangeTeam>)(new Action<Evt_CoachChangeTeam>(OnTeamChange)), (((byte)(0))) != 0);
					goto IL_0205;
				case 6:
				{
					EventDispatcherComponent eventDispatcherComponent6 = eventDispatcherComponent7;
					if (eventDispatcherComponent6 == null)
					{
						eventDispatcherComponent8 = eventDispatcherComponent6;
						eventDispatcherComponent3 = eventDispatcherComponent6;
						num = 4;
					}
					else
					{
						eventDispatcherComponent8 = eventDispatcherComponent6;
						eventDispatcherComponent3 = eventDispatcherComponent6;
						num = 2;
					}
					continue;
				}
				case 2:
					eventDispatcherComponent2 = eventDispatcherComponent3;
					((EventDispatcherComponent)(eventDispatcherComponent8)).RegisterEvent((Action<Evt_GloryMemorySlotTagChanged>)(new Action<Evt_GloryMemorySlotTagChanged>(OnSlotTagChanged)), (((byte)(0))) != 0);
					goto IL_022f;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent4 = eventDispatcherComponent5;
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent4;
						num = 8;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent4;
						num = 7;
					}
					continue;
				}
				case 4:
					eventDispatcherComponent2 = eventDispatcherComponent3;
					goto IL_022f;
				case 7:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_GloryMemorySlotDetailChanged>)(new Action<Evt_GloryMemorySlotDetailChanged>(OnSlotDetailChanged)), (((byte)(0))) != 0);
						return;
					}
					IL_022f:
					eventDispatcherComponent5 = eventDispatcherComponent2;
					num = 3;
					continue;
					IL_0205:
					eventDispatcherComponent7 = eventDispatcherComponent9;
					num = 6;
					continue;
				}
				_coachComponent = ((Entity)(YIUIComponent.ClientScene)).CoachComp();
				_loopScroll = new YIUILoopScroll<GloryMemorySlotBriefData, Item_Team>(((Popup_TeamSelectionPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, ItemRenderer);
				((TMP_Text)(((Btn_Battle_CommonBigBase)(((Popup_TeamSelectionPanelBase)(this)).u_UIBtn_Battle_CommonBig)).u_ComTxtTextMeshProUGUI)).text = (string)(Lang.GetText((302095), (((byte)(0))) != 0));
				((TMP_Text)(((Btn_Battle_CommonSmallBase)(((Popup_TeamSelectionPanelBase)(this)).u_UIBtn_Battle_CommonSmall)).u_ComTxtTextMeshProUGUI)).text = (string)(Lang.GetText((302096), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
				((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Battle_CommonSmallBase)(((Popup_TeamSelectionPanelBase)(this)).u_UIBtn_Battle_CommonSmall)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnConfirm)));
				((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Battle_CommonBigBase)(((Popup_TeamSelectionPanelBase)(this)).u_UIBtn_Battle_CommonBig)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnDetail)));
				EventDispatcherComponent eventDispatcherComponent12 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent12 == null)
				{
					eventDispatcherComponent11 = eventDispatcherComponent12;
					eventDispatcherComponent10 = eventDispatcherComponent12;
					num = 1;
				}
				else
				{
					eventDispatcherComponent11 = eventDispatcherComponent12;
					eventDispatcherComponent10 = eventDispatcherComponent12;
					num = 0;
				}
			}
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
			int num = 6;
			EventDispatcherComponent eventDispatcherComponent10 = default;
			EventDispatcherComponent eventDispatcherComponent12 = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent8 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent2;
				EventDispatcherComponent eventDispatcherComponent4;
				switch (num)
				{
				case 4:
				{
					EventDispatcherComponent eventDispatcherComponent11 = eventDispatcherComponent10;
					if (eventDispatcherComponent11 == null)
					{
						eventDispatcherComponent12 = eventDispatcherComponent11;
						eventDispatcherComponent5 = eventDispatcherComponent11;
						num = 0;
					}
					else
					{
						eventDispatcherComponent12 = eventDispatcherComponent11;
						eventDispatcherComponent5 = eventDispatcherComponent11;
						num = 2;
					}
					break;
				}
				case 3:
					return;
				case 7:
					eventDispatcherComponent2 = eventDispatcherComponent3;
					((EventDispatcherComponent)(eventDispatcherComponent8)).UnRegisterEvent((Action<Evt_CoachChangeTeam>)(new Action<Evt_CoachChangeTeam>(OnTeamChange)));
					goto IL_00c3;
				case 2:
					eventDispatcherComponent4 = eventDispatcherComponent5;
					((EventDispatcherComponent)(eventDispatcherComponent12)).UnRegisterEvent((Action<Evt_GloryMemorySlotTagChanged>)(new Action<Evt_GloryMemorySlotTagChanged>(OnSlotTagChanged)));
					goto IL_00ed;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent9 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent9 == null)
					{
						eventDispatcherComponent8 = eventDispatcherComponent9;
						eventDispatcherComponent3 = eventDispatcherComponent9;
						num = 8;
					}
					else
					{
						eventDispatcherComponent8 = eventDispatcherComponent9;
						eventDispatcherComponent3 = eventDispatcherComponent9;
						num = 7;
					}
					break;
				}
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent6 = eventDispatcherComponent7;
					if (eventDispatcherComponent6 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent6;
						num = 3;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent6;
						num = 5;
					}
					break;
				}
				case 0:
					eventDispatcherComponent4 = eventDispatcherComponent5;
					goto IL_00ed;
				case 8:
					eventDispatcherComponent2 = eventDispatcherComponent3;
					goto IL_00c3;
				case 5:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_GloryMemorySlotDetailChanged>)(new Action<Evt_GloryMemorySlotDetailChanged>(OnSlotDetailChanged)));
						return;
					}
					IL_00ed:
					eventDispatcherComponent7 = eventDispatcherComponent4;
					num = 1;
					break;
					IL_00c3:
					eventDispatcherComponent10 = eventDispatcherComponent2;
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__18))]
		public unsafe ETTask<bool> OnOpen(int teamId, int slotId)
		{
			<OnOpen>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__19))]
		public unsafe ETTask<bool> OnOpen(TeamSelectionOpenParam param)
		{
			<OnOpen>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.param = param;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenInternalAsync>d__20))]
		private unsafe ETTask<bool> OpenInternalAsync(int teamId, int slotId, bool flowMode, System.Action onNextStep)
		{
			<OpenInternalAsync>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.flowMode = flowMode;
			obj.onNextStep = onNextStep;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyFlowModeUI()
		{
			int num = 2;
			Btn_Battle_CommonBig btn_Battle_CommonBig = default;
			object obj3 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				object obj2;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				default:
				{
					Btn_Battle_CommonBig btn_Battle_CommonBig2 = ((Popup_TeamSelectionPanelBase)(this)).u_UIBtn_Battle_CommonBig;
					if (btn_Battle_CommonBig2 == null)
					{
						btn_Battle_CommonBig = btn_Battle_CommonBig2;
						num = 1;
					}
					else
					{
						btn_Battle_CommonBig = btn_Battle_CommonBig2;
						num = 5;
					}
					break;
				}
				case 7:
					if ((UnityEngine.Object)(((Popup_TeamSelectionPanelBase)(this)).u_ComBtn_CloseUIButton) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0173;
				case 1:
					obj2 = null;
					goto IL_019e;
				case 6:
					if ((UnityEngine.Object)(obj3) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0168;
				case 10:
				{
					TextMeshProUGUI textMeshProUGUI4 = ((Btn_Battle_CommonSmallBase)(((Popup_TeamSelectionPanelBase)(this)).u_UIBtn_Battle_CommonSmall)).u_ComTxtTextMeshProUGUI;
					if (!_flowMode)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 0;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 4;
					}
					break;
				}
				case 4:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "下一步";
					goto IL_01c2;
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = Lang.GetText((302096), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_01c2;
				case 8:
					((GameObject)(((UnityEngine.Component)(((Popup_TeamSelectionPanelBase)(this)).u_ComBtn_CloseUIButton)).gameObject)).SetActive(((((_flowMode ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0173;
				case 9:
					((GameObject)(((Popup_TeamSelectionPanelBase)(this)).u_UIBtn_Battle_CommonBig.OwnerGameObject)).SetActive(((((_flowMode ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0168;
				case 5:
					obj2 = btn_Battle_CommonBig.OwnerGameObject;
					goto IL_019e;
				case 3:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_01c2:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 3;
					break;
					IL_0173:
					num = 10;
					break;
					IL_0168:
					num = 7;
					break;
					IL_019e:
					obj3 = obj2;
					num = 6;
					break;
				}
			}
		}

		protected override void OnEventClickCloseAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		private void GetSlotBriefData()
		{
			int num = 1;
			List<GloryMemoryTeamBriefData> list = default;
			GloryMemoryTeamBriefData current = default;
			GloryMemorySlotBriefData current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					_slotBriefList.Clear();
					_slotTeamIdList.Clear();
					list = ((Popup_TeamSelectionPanel)(this)).GetTeamBriefList();
					if (list == null)
					{
						return;
					}
					break;
				case 0:
				{
					List<GloryMemoryTeamBriefData>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
								if (!enumerator.MoveNext())
								{
									break;
								}
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current.SlotList != null)
										{
											goto IL_0096;
										}
										break;
									case 1:
									{
										List<GloryMemorySlotBriefData>.Enumerator enumerator2 = current.SlotList.GetEnumerator();
										try
										{
											while (true)
											{
												IL_010a:
												num = 2;
												while (true)
												{
													switch (num)
													{
													case 3:
														if (((Popup_TeamSelectionPanel)(this)).IsCoachTeamSource())
														{
															num = 4;
															continue;
														}
														goto IL_0142;
													case 4:
														if (current2.ShowPosition >= 4)
														{
															break;
														}
														goto IL_0142;
													case 2:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_00b4;
														}
														num = 0;
														continue;
													default:
														current2 = enumerator2.Current;
														if (!CoachUtil.IsFormalSlotLocked((current.UnlockedSlotCount), (current2.ShowPosition)))
														{
															num = 3;
															continue;
														}
														break;
													case 1:
														{
															_slotBriefList.Add(current2);
															_slotTeamIdList.Add(current.TeamId);
															break;
														}
														IL_0142:
														num = 1;
														continue;
													}
													goto IL_010a;
													continue;
													end_IL_00b4:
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
										break;
									}
									}
									break;
									IL_0096:
									num = 1;
								}
								continue;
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
					((Popup_TeamSelectionPanel)(this)).EnsureCurSlotSelectable();
					return;
				}
				}
				num = 0;
			}
		}

		private void EnsureCurSlotSelectable()
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			int index = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num3 < _slotBriefList.Count) ? 8 : 12);
					break;
				case 0:
					if (_slotBriefList[num2].Point == _slotBriefList[index].Point)
					{
						num = 4;
						break;
					}
					goto IL_0220;
				case 7:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0215;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0058;
				case 9:
					if (_slotTeamIdList[num3] == _curTeamId)
					{
						return;
					}
					goto IL_0158;
				case 11:
					num = ((num2 < _slotBriefList.Count) ? 5 : 10);
					break;
				case 8:
					if (_slotBriefList[num3].SlotId == _curSlotId)
					{
						num = 9;
						break;
					}
					goto IL_0158;
				case 5:
					if (_slotBriefList[num2].Point >= _slotBriefList[index].Point)
					{
						num = 0;
						break;
					}
					goto IL_0179;
				default:
					if (_slotBriefList.Count != 0)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0215;
				case 4:
					if (_slotBriefList[num2].Grade <= _slotBriefList[index].Grade)
					{
						goto IL_0179;
					}
					goto IL_0220;
				case 12:
					index = 0;
					num2 = 1;
					goto IL_0058;
				case 10:
					{
						_curTeamId = _slotTeamIdList[index];
						_curSlotId = _slotBriefList[index].SlotId;
						return;
					}
					IL_0215:
					num = 1;
					break;
					IL_0220:
					index = num2;
					goto IL_0179;
					IL_0179:
					num = 6;
					break;
					IL_0158:
					num = 7;
					break;
					IL_0058:
					num = 11;
					break;
				}
			}
		}

		private List<GloryMemoryTeamBriefData> GetTeamBriefList()
		{
			int num = 2;
			GloryMemoryComponent gloryMemoryComponent = default;
			CoachRunningComponent coachRunningComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return gloryMemoryComponent.TeamBriefList;
				case 0:
				{
					GloryMemoryComponent gloryMemoryComponent2 = ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();
					if (gloryMemoryComponent2 == null)
					{
						gloryMemoryComponent = gloryMemoryComponent2;
						num = 1;
					}
					else
					{
						gloryMemoryComponent = gloryMemoryComponent2;
						num = 4;
					}
					break;
				}
				case 1:
					return null;
				default:
					num = ((!((Popup_TeamSelectionPanel)(this)).IsCoachTeamSource()) ? 0 : 5);
					break;
				case 3:
					return null;
				case 5:
				{
					CoachRunningComponent runningComponent = _runningComponent;
					if (runningComponent == null)
					{
						coachRunningComponent = runningComponent;
						num = 3;
					}
					else
					{
						coachRunningComponent = runningComponent;
						num = 6;
					}
					break;
				}
				case 6:
					return coachRunningComponent.TeamBriefList;
				}
			}
		}

		private bool IsCoachTeamSource()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PeakTeamEditorPanel>() == null;
				}
				num = (_isVtuberChallengeMode ? 2 : 1);
			}
		}

		private string GetTeamName(int teamId)
		{
			int num = 0;
			object obj6 = default;
			object obj8 = default;
			List<GloryMemoryTeamBriefData> list = default;
			<>c__DisplayClass27_0 obj4 = default;
			object obj3 = default;
			object result = default;
			while (true)
			{
				object obj2;
				object obj5;
				object obj;
				switch (num)
				{
				case 3:
				{
					object obj7 = obj6;
					if (obj7 == null)
					{
						obj8 = obj7;
						num = 4;
					}
					else
					{
						obj8 = obj7;
						num = 2;
					}
					continue;
				}
				case 5:
					obj2 = list.Find(obj4.<GetTeamName>b__0);
					goto IL_00ba;
				case 2:
					obj5 = ((GloryMemoryTeamBriefData)obj8).TeamName;
					goto IL_00e0;
				case 4:
					obj5 = null;
					goto IL_00e0;
				case 1:
					obj = obj3;
					if (obj == null)
					{
						result = obj;
						num = 7;
						continue;
					}
					goto IL_00fa;
				case 6:
					obj2 = null;
					goto IL_00ba;
				case 7:
					obj = string.Empty;
					goto IL_00fa;
				case 8:
					{
						return (string)result;
					}
					IL_00fa:
					result = obj;
					num = 8;
					continue;
					IL_00ba:
					obj6 = obj2;
					num = 3;
					continue;
					IL_00e0:
					obj3 = obj5;
					num = 1;
					continue;
				}
				obj4 = new <>c__DisplayClass27_0();
				obj4.teamId = teamId;
				List<GloryMemoryTeamBriefData> list2 = ((Popup_TeamSelectionPanel)(this)).GetTeamBriefList();
				if (list2 == null)
				{
					list = list2;
					num = 6;
				}
				else
				{
					list = list2;
					num = 5;
				}
			}
		}

		private void ItemRenderer(int index, GloryMemorySlotBriefData data, Item_Team item, bool select)
		{
			if (data == null || item == null)
			{
				return;
			}
			int num = 5;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 1:
					if (((Popup_TeamSelectionPanel)(this)).TryGetCoreBoxOnStageIpIds((num2), (data.SlotId), (List<int>)(_coreBoxHeadIpIds)))
					{
						num = 3;
						break;
					}
					return;
				case 2:
					num4 = _slotTeamIdList[index];
					goto IL_0130;
				case 0:
					num4 = 0;
					goto IL_0130;
				case 3:
					((Item_Team)(item)).SetHeadIpIds((List<int>)(_coreBoxHeadIpIds));
					return;
				case 4:
					if (!_isVtuberChallengeMode)
					{
						num = 1;
						break;
					}
					return;
				default:
					num = ((index >= _slotTeamIdList.Count) ? 0 : 2);
					break;
				case 6:
					{
						num2 = num3;
						((Item_Team)(item)).SetTeamInfo((GloryMemorySlotBriefData)(data), (num2), (_curTeamId), (_curSlotId), (string)(((Popup_TeamSelectionPanel)(this)).GetTeamName((num2))));
						if (!((Popup_TeamSelectionPanel)(this)).IsCoachTeamSource())
						{
							num = 4;
							break;
						}
						return;
					}
					IL_0130:
					num3 = num4;
					num = 6;
					break;
				}
			}
		}

		private void OnTeamChange(Evt_CoachChangeTeam evt)
		{
			_curTeamId = evt.TeamId;
			_curSlotId = evt.SlotId;
		}

		private void OnConfirm()
		{
			int num = 3;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					action();
					return;
				case 0:
					return;
				case 4:
				{
					System.Action onNextStep = _onNextStep;
					_onNextStep = null;
					((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					if (onNextStep == null)
					{
						action = onNextStep;
						num = 0;
					}
					else
					{
						action = onNextStep;
						num = 1;
					}
					break;
				}
				default:
					((Popup_TeamSelectionPanel)(this)).SaveSelectPrefIfChanged();
					((Popup_TeamSelectionPanel)(this)).FireConfirmTeam();
					num = (_flowMode ? 4 : 2);
					break;
				case 2:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				}
			}
		}

		private void SaveSelectPrefIfChanged()
		{
			string text = default;
			int result = default;
			int num2 = default;
			LocalStorageComponent localStorageComponent = default;
						goto __obf_state_369_default;
			__obf_state_369_3:
				int.TryParse(text, out result);
				goto IL_0052;
			__obf_state_369_default:
				if (_isVtuberChallengeMode)
				{
					return;
				}
				goto __obf_state_369_2;
			__obf_state_369_0:
				if (_curTeamId == num2)
				{
					goto __obf_state_369_4;
				}
				goto IL_0040;
			__obf_state_369_2:
				localStorageComponent = ((Entity)(YIUIComponent.ClientScene)).LocalStorageComp();
				if (localStorageComponent != null)
				{
					goto __obf_state_369_5;
				}
				return;
			__obf_state_369_5:
				num2 = ((LocalStorageComponent)(localStorageComponent)).GetIntAccountPref((string)("CoachSelectTeamId"), (ExprUtility.Multiply((-1691519837), (0))));
				result = -1;
				text = ((LocalStorageComponent)(localStorageComponent)).GetStringAccountPref((string)("CoachSelectSLotId"), (string)(null));
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_369_3;
				}
				goto IL_0052;
			__obf_state_369_4:
				if (_curSlotId == result)
				{
					return;
				}
				goto IL_0040;
			__obf_state_369_6:
				{
					((LocalStorageComponent)(localStorageComponent)).SetIntAccountPref((string)("CoachSelectTeamId"), (_curTeamId), (string)("default"));
					((LocalStorageComponent)(localStorageComponent)).SetStringAccountPref((string)("CoachSelectSLotId"), (string)(_curSlotId.ToString()), (string)("default"));
					return;
				}
			IL_0052:
				goto __obf_state_369_0;
			IL_0040:
				goto __obf_state_369_6;


		}

		private void FireConfirmTeam()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_CoachConfirmChallengeTeam
			{
				TeamId = _curTeamId,
				SlotId = _curSlotId
			}));
		}

		private void OnDetail()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_slotBriefList.Count == 0) ? 1 : 0);
					break;
				case 1:
				{
					string text = Lang.GetText((302093), (((byte)(0))) != 0);
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((131933957));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<GloryMemoryPanel, EOpenGloryMode, GloryMemoryOpenExtraParam>((EOpenGloryMode)(2), (GloryMemoryOpenExtraParam)(new GloryMemoryOpenExtraParam
					{
						TeamId = _curTeamId,
						SlotId = _curSlotId,
						FillVtuberChallengeFeature = _isVtuberChallengeMode,
						VtuberIpId = _vtuberFeatureIpId,
						Callback = ResumeFromDetailAsync
					}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<ResumeFromDetailAsync>d__34))]
		private unsafe ETTask ResumeFromDetailAsync()
		{
			<ResumeFromDetailAsync>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnSlotTagChanged(Evt_GloryMemorySlotTagChanged evt)
		{
						goto __obf_state_370_default;
			__obf_state_370_2:
				if (!((GameObject)(OwnerGameObject)).activeInHierarchy)
				{
					return;
				}
				goto __obf_state_370_0;
			__obf_state_370_default:
				if (!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_370_2;
				}
				return;
			__obf_state_370_0:
				((Popup_TeamSelectionPanel)(this)).RefreshTeamList();
				return;


		}

		private void OnSlotDetailChanged(Evt_GloryMemorySlotDetailChanged evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((Popup_TeamSelectionPanel)(this)).RefreshTeamList();
					return;
				}
				num = 0;
			}
		}

		private void RefreshTeamList()
		{
			int num = 0;
			YIUILoopScroll<GloryMemorySlotBriefData, Item_Team> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 2:
					return;
				case 3:
				{
					((Popup_TeamSelectionPanel)(this)).GetSlotBriefData();
					YIUILoopScroll<GloryMemorySlotBriefData, Item_Team> loopScroll = _loopScroll;
					if (loopScroll == null)
					{
						yIUILoopScroll = loopScroll;
						num = 2;
					}
					else
					{
						yIUILoopScroll = loopScroll;
						num = 1;
					}
					break;
				}
				case 1:
					((YIUILoopScroll<GloryMemorySlotBriefData, Item_Team>)(yIUILoopScroll)).SetDataRefresh((IList<GloryMemorySlotBriefData>)(_slotBriefList));
					return;
				}
			}
		}

		private bool TryGetCoreBoxOnStageIpIds(int teamId, int slotId, List<int> ipIds)
		{
			int num = 16;
			object obj5 = default;
			CellBoxTeamInfo cellBoxTeamInfo = default;
			int num5 = default;
			CellBoxBoardInfoMsg cellBoxBoardInfoMsg = default;
			object obj12 = default;
			int num4 = default;
			int num8 = default;
			int num3 = default;
			CellBoxInfoMsg cellBoxInfoMsg = default;
			Scene scene = default;
			int num2 = default;
			cfg.Board.CChess cChess = default;
			object obj4 = default;
			List<(int, int)> list2 = default;
			CellBoxBoardInfoMsg cellBoxBoardInfoMsg2 = default;
			object obj16 = default;
			Comparison<(int, int)> comparison2 = default;
			int num7 = default;
			CellBoxBoardChessInfoMsg cellBoxBoardChessInfoMsg = default;
			object obj13 = default;
			object obj11 = default;
			object obj9 = default;
			object obj = default;
			while (true)
			{
				object obj7;
				object obj6;
				object obj15;
				object obj14;
				object obj2;
				List<(int idx, int ipId)> list;
				Comparison<(int idx, int ipId)> comparison;
				int num6;
				object obj8;
				switch (num)
				{
				case 20:
				{
					CellBoxTeamInfo cellBox = ((GloryMemorySlotDetailData)obj5).CellBox;
					if (cellBox == null)
					{
						cellBoxTeamInfo = cellBox;
						num = 3;
					}
					else
					{
						cellBoxTeamInfo = cellBox;
						num = 7;
					}
					break;
				}
				case 0:
					num = ((num5 < ((RepeatedField<CellBoxBoardChessInfoMsg>)(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).ChessList)).Count) ? 39 : 42);
					break;
				case 7:
					obj7 = ((CellBoxTeamInfo)(cellBoxTeamInfo)).Info;
					goto IL_06f1;
				case 9:
					obj6 = ((GloryMemoryComponent)(obj12)).GetSlotDetailDataByTeamIdAndThirdKey((teamId), (slotId));
					goto IL_06ab;
				case 38:
					num4 = num8;
					num3 = 0;
					goto IL_0445;
				case 44:
					obj15 = null;
					goto IL_0681;
				case 33:
					obj14 = ((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).ChessList;
					goto IL_070d;
				case 18:
					obj2 = ((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList;
					goto IL_06ff;
				case 4:
					obj6 = null;
					goto IL_06ab;
				default:
				{
					ipIds.Clear();
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 44;
					}
					else
					{
						scene = clientScene;
						num = 24;
					}
					break;
				}
				case 6:
					cellBoxBoardInfoMsg = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0254;
				case 17:
					if (((cfg.Board.CChess)(cChess)).Type != (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 36;
						break;
					}
					goto IL_00d9;
				case 21:
				{
					object obj3 = obj4;
					if (obj3 == null)
					{
						obj5 = obj3;
						num = 31;
					}
					else
					{
						obj5 = obj3;
						num = 20;
					}
					break;
				}
				case 40:
					list = list2;
					comparison = (<>c.<>9__38_0 = ((int idx, int ipId) a, (int idx, int ipId) b) =>
					{
						int num9 = 2;
						int num11 = default;
						int num13 = default;
						int num10 = default;
						while (true)
						{
							int num14;
							int num12;
							switch (num9)
							{
							case 3:
								num11 = num13;
								if (b.idx <= 0)
								{
									num9 = 4;
									break;
								}
								(num14, _) = b;
								goto IL_00a5;
							case 1:
								num12 = 2147483647;
								goto IL_0099;
							case 4:
								num14 = 2147483647;
								goto IL_00a5;
							default:
								if (a.idx <= ExprUtility.Multiply((-1691519837), (0)))
								{
									num9 = 1;
									break;
								}
								(num12, _) = a;
								goto IL_0099;
							case 0:
								{
									int value = num10;
									return num11.CompareTo(value);
								}
								IL_00a5:
								num10 = num14;
								num9 = 0;
								break;
								IL_0099:
								num13 = num12;
								num9 = 3;
								break;
							}
						}
					});
					goto IL_0739;
				case 1:
					return (byte)(0) != 0;
				case 30:
					num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_023b;
				case 3:
					obj7 = null;
					goto IL_06f1;
				case 41:
					if (((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg2)).InstanceId == ((CellBoxInfoMsg)(cellBoxInfoMsg)).SelectBoardInstanceId)
					{
						num = 23;
						break;
					}
					goto IL_0141;
				case 43:
					num = ((obj16 != null) ? 14 : 35);
					break;
				case 2:
					cellBoxBoardInfoMsg2 = ((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList))[(num2)];
					if (cellBoxBoardInfoMsg2 != null)
					{
						num = 41;
						break;
					}
					goto IL_0141;
				case 35:
					return (byte)(0) != 0;
				case 27:
					list2.Sort(comparison2);
					if (_coreBoxStage.Count < 3)
					{
						num = 25;
						break;
					}
					num6 = 3;
					goto IL_0749;
				case 26:
					num7 = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).DefaultLevel)).BaseInfo)).CharacterID;
					if (num7 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 32;
						break;
					}
					goto IL_0129;
				case 32:
					_coreBoxStage.Add((((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Idx, num7));
					goto IL_0129;
				case 24:
					obj15 = ((Entity)(scene)).GloryMemoryComp();
					goto IL_0681;
				case 22:
					if (((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList)).Count == 0)
					{
						goto IL_018e;
					}
					num = 6;
					break;
				case 28:
					cellBoxBoardInfoMsg = ((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList))[(0)];
					goto IL_04f7;
				case 31:
					obj7 = null;
					goto IL_06f1;
				case 36:
					if (((cfg.Board.CChess)(cChess)).Type == (cfg.Board.ECellType)6)
					{
						goto IL_00d9;
					}
					goto IL_0129;
				case 34:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Info)).ChessId));
					if (cChess != null)
					{
						num = 17;
						break;
					}
					goto IL_0129;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0254;
				case 19:
					if (obj13 != null)
					{
						num = 22;
						break;
					}
					goto IL_018e;
				case 39:
					cellBoxBoardChessInfoMsg = ((RepeatedField<CellBoxBoardChessInfoMsg>)(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).ChessList))[(num5)];
					if (cellBoxBoardChessInfoMsg == null)
					{
						obj8 = null;
						goto IL_071b;
					}
					num = 13;
					break;
				case 29:
				{
					object obj10 = obj11;
					if (obj10 == null)
					{
						obj12 = obj10;
						num = 4;
					}
					else
					{
						obj12 = obj10;
						num = 9;
					}
					break;
				}
				case 11:
					if (obj9 != null)
					{
						num = 34;
						break;
					}
					goto IL_0129;
				case 25:
					num6 = _coreBoxStage.Count;
					goto IL_0749;
				case 13:
					obj8 = ((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Info;
					goto IL_071b;
				case 10:
					ipIds.Add(_coreBoxStage[num3].ipId);
					num3 += 1;
					goto IL_0445;
				case 14:
					_coreBoxStage.Clear();
					num5 = 0;
					goto IL_023b;
				case 37:
					num = ((num3 < num4) ? 10 : 15);
					break;
				case 23:
					cellBoxBoardInfoMsg = cellBoxBoardInfoMsg2;
					goto IL_01cb;
				case 42:
					list = _coreBoxStage;
					comparison = <>c.<>9__38_0;
					if (comparison == null)
					{
						comparison2 = comparison;
						list2 = list;
						num = 40;
						break;
					}
					goto IL_0739;
				case 8:
					cellBoxInfoMsg = (CellBoxInfoMsg)obj;
					if (cellBoxInfoMsg == null)
					{
						obj2 = null;
						goto IL_06ff;
					}
					num = 18;
					break;
				case 5:
					if (num2 < ((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList)).Count)
					{
						num = 2;
						break;
					}
					goto IL_01cb;
				case 15:
					{
						return (byte)(1) != 0;
					}
					IL_0739:
					comparison2 = comparison;
					list2 = list;
					num = 27;
					break;
					IL_01cb:
					if (cellBoxBoardInfoMsg == null)
					{
						num = 28;
						break;
					}
					goto IL_04f7;
					IL_06ab:
					obj4 = obj6;
					num = 21;
					break;
					IL_06f1:
					obj = obj7;
					num = 8;
					break;
					IL_00d9:
					num = 26;
					break;
					IL_0254:
					num = 5;
					break;
					IL_071b:
					obj9 = obj8;
					num = 11;
					break;
					IL_04f7:
					if (cellBoxBoardInfoMsg != null)
					{
						num = 33;
						break;
					}
					obj14 = null;
					goto IL_070d;
					IL_018e:
					num = 1;
					break;
					IL_06ff:
					obj13 = obj2;
					num = 19;
					break;
					IL_0129:
					num = 30;
					break;
					IL_070d:
					obj16 = obj14;
					num = 43;
					break;
					IL_0749:
					num8 = num6;
					num = 38;
					break;
					IL_0681:
					obj11 = obj15;
					num = 29;
					break;
					IL_0445:
					num = 37;
					break;
					IL_0141:
					num = 12;
					break;
					IL_023b:
					num = 0;
					break;
				}
			}
		}
	}
}
