namespace VGame.YIUI.NormalChallenge
{
	[PanelEvent]
	public sealed class NormalChallengePanel : NormalChallengePanelBase, IYIUIOpen<ZoneAct2BatchInfo, int>, IYIUIOpen, IYIUIOpen<int>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass26_0
		{
			public List<(string title, string content)> contentList;

			internal void <OnClickViewCoreBoxPuzzle>b__0(object popupContent)
			{
				int num = 0;
				ScrollRulesGroup scrollRulesGroup = default;
				while (true)
				{
					switch (num)
					{
					default:
						scrollRulesGroup = popupContent as ScrollRulesGroup;
						if (scrollRulesGroup == null)
						{
							return;
						}
						break;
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
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ZoneAct2BatchInfo batch;

			public NormalChallengePanel <>4__this;

			public int focusVtuberIpId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NormalChallengePanel normalChallengePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014d;
						case 0:
							normalChallengePanel._batchInfo = batch;
							normalChallengePanel._currentSelectIndex = NormalChallengePanel.FindVtuberIndex((ZoneAct2BatchInfo)(batch), (focusVtuberIpId));
							((NormalChallengePanel)(normalChallengePanel)).MarkSelectedVtuberQuestRead();
							((NormalChallengePanel)(normalChallengePanel)).InitItem();
							((NormalChallengePanel)(normalChallengePanel)).RefreshAnchorPresentation();
							((NormalChallengePanel)(normalChallengePanel)).StartAnchorLoop();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_014d;
						default:
							if (batch != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_01bd;
						case 3:
							flag = (byte)(0) != 0;
							break;
						case 4:
							if (((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(batch)).VtuberList)).Count != 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_01bd;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_014d:
							num2 = 2;
							continue;
							IL_01bd:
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
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int teamId;

			public NormalChallengePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NormalChallengePanel normalChallengePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 0);
					ZoneAct2BatchInfo zoneAct2BatchInfo = default;
					ETTask<bool> eTTask = default;
					ActivityCenterComponent activityCenterComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							num2 = (((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).CanEnterByOpenTime() ? 5 : 9);
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 2:
							((ActivityCenterComponent)(activityCenterComponent)).MarkVtuberBatchRead((ZoneAct2BatchInfo)(zoneAct2BatchInfo));
							goto IL_0155;
						case 5:
							activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
							if (activityCenterComponent != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0155;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016d;
						case 9:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						default:
							zoneAct2BatchInfo = NormalChallengePanel.FindJumpBatch((teamId));
							num2 = ((zoneAct2BatchInfo != null) ? 8 : 4);
							continue;
						case 6:
							eTTask = ((ETTask<bool>)(((NormalChallengePanel)(normalChallengePanel)).OnOpen((ZoneAct2BatchInfo)(zoneAct2BatchInfo), (0)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_016d;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0155:
							num2 = 6;
							continue;
							IL_016d:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <PlayAnchorSwitchSequence>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NormalChallengePanel <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NormalChallengePanel normalChallengePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 != normalChallengePanel._anchorSwitchVersion)
							{
								break;
							}
							num2 = 5;
							continue;
						case 11:
							((NormalChallengePanel)(normalChallengePanel)).RefreshAnchorPresentation();
							eTTask = ((ETTask)(((UIAnimationAdapter)(((NormalChallengePanelBase)(normalChallengePanel)).u_ComNormalChallengePanelUIAnimationAdapter)).Play((string)("UI_NormalChallengePanel_AnchorSwitchShow"), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_02df;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b9;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 10);
							continue;
						case 9:
							((NormalChallengePanel)(normalChallengePanel)).RefreshAnchorPresentation();
							break;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 != normalChallengePanel._anchorSwitchVersion)
							{
								break;
							}
							num2 = 11;
							continue;
						case 10:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30193), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							num2 = ((!(UnityEngine.Object)(((NormalChallengePanelBase)(normalChallengePanel)).u_ComNormalChallengePanelUIAnimationAdapter) == (UnityEngine.Object)(null)) ? 8 : 9);
							continue;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							<version>5__2 = (normalChallengePanel._anchorSwitchVersion += 1);
							eTTask = ((ETTask)(((UIAnimationAdapter)(((NormalChallengePanelBase)(normalChallengePanel)).u_ComNormalChallengePanelUIAnimationAdapter)).Play((string)("UI_NormalChallengePanel_AnchorSwitchHide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b9;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02df;
						case 5:
							{
								((ETTask)(((UIAnimationAdapter)(((NormalChallengePanelBase)(normalChallengePanel)).u_ComNormalChallengePanelUIAnimationAdapter)).Play((string)("UI_NormalChallengePanel_Loop"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
								break;
							}
							IL_02df:
							num2 = 6;
							continue;
							IL_00b9:
							num2 = 7;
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

		private ZoneAct2BatchInfo _batchInfo;

		private int _currentSelectIndex;

		private readonly List<Item_NormalChallenge_Profile> _profiles = new List<Item_NormalChallenge_Profile>();

		private readonly List<UIBase> _dynamicClones = new List<UIBase>();

		private int liveCountdownGuid;

		private bool liveButtonShowing;

		private const string AnchorSwitchHideAnim = "UI_NormalChallengePanel_AnchorSwitchHide";

		private const string AnchorSwitchShowAnim = "UI_NormalChallengePanel_AnchorSwitchShow";

		private const string AnchorLoopAnim = "UI_NormalChallengePanel_Loop";

		private int _anchorSwitchVersion;

		protected override void Initialize()
		{
			NormalChallengePanel.SeedTemplate<Item_NormalChallenge_Profile>((List<Item_NormalChallenge_Profile>)(_profiles), (Item_NormalChallenge_Profile)(((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Profile));
			((Btn_Common_Big)(((NormalChallengePanelBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnClickChallenge)));
			((Item_NormalChallenge_CoreBox)(((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_CoreBox)).SetText((string)(Lang.GetText((1500095), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
			((Item_NormalChallenge_CoreBox)(((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_CoreBox)).SetClick((System.Action)(new System.Action(OnClickViewCoreBoxPuzzle)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NormalChallengeProfileSelected>)(new Action<Evt_NormalChallengeProfileSelected>(OnProfileSelected)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NormalChallengeProfileClicked>)(new Action<Evt_NormalChallengeProfileClicked>(OnProfileClicked)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnDestroy()
		{
			((NormalChallengePanel)(this)).StopLiveCountdown();
			((NormalChallengePanel)(this)).DestroyDynamicClones();
			((Btn_Common_Big)(((NormalChallengePanelBase)(this)).u_UIBtn_Common_Big)).RemoveAllBtnActions();
			((Item_NormalChallenge_CoreBox)(((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_CoreBox)).SetClick((System.Action)(null));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NormalChallengeProfileSelected>)(new Action<Evt_NormalChallengeProfileSelected>(OnProfileSelected)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NormalChallengeProfileClicked>)(new Action<Evt_NormalChallengeProfileClicked>(OnProfileClicked)));
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((546152549), (546166167))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
		}

		protected override void OnClose()
		{
			((NormalChallengePanel)(this)).StopLiveCountdown();
		}

		private unsafe void StopLiveCountdown()
		{
			((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove(ref liveCountdownGuid);
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		public unsafe ETTask<bool> OnOpen(ZoneAct2BatchInfo batch, int focusVtuberIpId)
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.batch = batch;
			obj.focusVtuberIpId = focusVtuberIpId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		public unsafe ETTask<bool> OnOpen(int teamId)
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.teamId = teamId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static ZoneAct2BatchInfo FindJumpBatch(int teamId)
		{
			int num = 7;
			ActivityData activityData = default;
			ActivityCenterComponent activityCenterComponent = default;
			int num2 = default;
			IList<ZoneAct2BatchInfo> list = default;
			ZoneAct2BatchInfo zoneAct2BatchInfo = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((ZoneActClientDetailInfo)(activityData.Detail)).Act2Detail != null)
					{
						num = 15;
						break;
					}
					goto IL_0233;
				case 4:
					activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					num = ((activityCenterComponent == null) ? 5 : 14);
					break;
				default:
					num = ((teamId > 0) ? 4 : 13);
					break;
				case 10:
					num2 += 1;
					goto IL_014d;
				case 15:
					if (((ZoneAct2Detail)(((ZoneActClientDetailInfo)(activityData.Detail)).Act2Detail)).BatchList != null)
					{
						num = 3;
						break;
					}
					goto IL_0233;
				case 3:
					list = ((ZoneAct2Detail)(((ZoneActClientDetailInfo)(activityData.Detail)).Act2Detail)).BatchList;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014d;
				case 8:
					if (((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).ActivityInfo != null)
					{
						num = 0;
						break;
					}
					goto IL_0098;
				case 12:
					num = ((num2 >= list.Count) ? 2 : 9);
					break;
				case 13:
					Log.LogError((string)("[NormalChallenge] 跳转队伍 ID 非法 teamId={0}"), (teamId));
					return null;
				case 14:
					activityData = ((ActivityCenterComponent)(activityCenterComponent)).FindActivityByType((EActShowType)(2));
					if (activityData != null)
					{
						num = 11;
						break;
					}
					goto IL_0233;
				case 0:
					if (VtuberChallengeRedDot.IsNormalBatch((ZoneAct2BatchInfo)(zoneAct2BatchInfo)))
					{
						num = 16;
						break;
					}
					goto IL_0098;
				case 9:
					zoneAct2BatchInfo = list[num2];
					if (zoneAct2BatchInfo != null)
					{
						num = 8;
						break;
					}
					goto IL_0098;
				case 16:
					if (((CActivityInfo)(((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).ActivityInfo)).ShownTeamID == (Cfg.Teamname.TeamID)teamId)
					{
						return zoneAct2BatchInfo;
					}
					goto IL_0098;
				case 1:
					Log.LogError((string)("[NormalChallenge] 跳转未取到主播挑战详情 teamId={0}"), (teamId));
					return null;
				case 5:
					Log.LogError((string)("[NormalChallenge] 跳转时活动中心组件不存在 teamId={0}"), (teamId));
					return null;
				case 11:
					if (activityData.Detail != null)
					{
						num = 6;
						break;
					}
					goto IL_0233;
				case 2:
					{
						Log.LogError((string)("[NormalChallenge] 跳转未找到小队批次 teamId={0}"), (teamId));
						return null;
					}
					IL_014d:
					num = 12;
					break;
					IL_0233:
					num = 1;
					break;
					IL_0098:
					num = 10;
					break;
				}
			}
		}

		private static int FindVtuberIndex(ZoneAct2BatchInfo batch, int vtuberIpId)
		{
			int num = 8;
			int num2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 9:
					num2 = 0;
					goto IL_008d;
				default:
					if (vtuberIpId <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_014d;
					}
					if (batch == null)
					{
						obj2 = null;
						goto IL_015d;
					}
					num = 5;
					break;
				case 7:
					if (((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(batch)).VtuberList))[(num2)] != null)
					{
						num = 4;
						break;
					}
					goto IL_0041;
				case 3:
					return 0;
				case 4:
					if (((ZoneAct2VtuberBrief)(((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(batch)).VtuberList))[(num2)])).VtuberIpId == vtuberIpId)
					{
						return num2;
					}
					goto IL_0041;
				case 5:
					obj2 = ((ZoneAct2BatchInfo)(batch)).VtuberList;
					goto IL_015d;
				case 6:
					num2 += 1;
					goto IL_008d;
				case 1:
					num = ((num2 < ((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(batch)).VtuberList)).Count) ? 7 : 0);
					break;
				case 2:
					if (obj != null)
					{
						num = 9;
						break;
					}
					goto IL_014d;
				case 0:
					{
						return 0;
					}
					IL_014d:
					num = 3;
					break;
					IL_015d:
					obj = obj2;
					num = 2;
					break;
					IL_008d:
					num = 1;
					break;
					IL_0041:
					num = 6;
					break;
				}
			}
		}

		private void OnProfileSelected(Evt_NormalChallengeProfileSelected evt)
		{
			_currentSelectIndex = evt.Index;
			((ETTask)(((NormalChallengePanel)(this)).PlayAnchorSwitchSequence())).Coroutine();
		}

		private void OnProfileClicked(Evt_NormalChallengeProfileClicked evt)
		{
			int num = 5;
			ZoneAct2VtuberBrief zoneAct2VtuberBrief = default;
			ActivityCenterComponent activityCenterComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_batchInfo == null)
					{
						return;
					}
					num = 6;
					break;
				case 6:
					if (evt.Index >= 0)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					return;
				case 0:
					zoneAct2VtuberBrief = ((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(_batchInfo)).VtuberList))[(evt.Index)];
					if (zoneAct2VtuberBrief != null)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					if (evt.Index >= ((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(_batchInfo)).VtuberList)).Count)
					{
						return;
					}
					num = 0;
					break;
				case 2:
				{
					ActivityCenterComponent activityCenterComponent2 = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					if (activityCenterComponent2 == null)
					{
						activityCenterComponent = activityCenterComponent2;
						num = 3;
					}
					else
					{
						activityCenterComponent = activityCenterComponent2;
						num = 1;
					}
					break;
				}
				case 1:
					((ActivityCenterComponent)(activityCenterComponent)).MarkVtuberQuestRead((ZoneAct2BatchInfo)(_batchInfo), (((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).VtuberIpId));
					return;
				}
			}
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			int num = 5;
			ZoneAct2VtuberBrief zoneAct2VtuberBrief = default;
			int num2 = default;
			ZoneAct2BatchInfo zoneAct2BatchInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					NormalChallengePanel.AddIllustrationPathsByIpId((List<string>)(lstRes), (((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).VtuberIpId));
					NormalChallengePanel.AddPresetTeamPath((List<string>)(lstRes), (ZoneAct2VtuberBrief)(zoneAct2VtuberBrief));
					goto IL_00c0;
				case 2:
					num2 = 0;
					goto IL_0099;
				case 3:
					zoneAct2VtuberBrief = ((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).VtuberList))[(num2)];
					if (zoneAct2VtuberBrief != null)
					{
						num = 0;
						continue;
					}
					goto IL_00c0;
				case 1:
					num2 += 1;
					goto IL_0099;
				case 4:
					{
						if (num2 < ((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).VtuberList)).Count)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_00c0:
					num = 1;
					continue;
					IL_0099:
					num = 4;
					continue;
				}
				((NormalChallengePanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
				zoneAct2BatchInfo = ((ParamVo)(paramVo)).Get((0), (ZoneAct2BatchInfo)(null));
				if (zoneAct2BatchInfo == null)
				{
					return;
				}
				num = 2;
			}
		}

		private static void AddIllustrationPathsByIpId(List<string> lstRes, int ipId)
		{
			CCharacter cCharacter = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
						goto __obf_state_475_default;
			__obf_state_475_3:
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList[0]));
				if (cCharacter == null)
				{
					return;
				}
				goto __obf_state_475_0;
			__obf_state_475_4:
				if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList.Count == 0)
				{
					return;
				}
				goto __obf_state_475_3;
			__obf_state_475_default:
				cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)(ipId));
				if (cIPCharacter != null)
				{
					goto __obf_state_475_1;
				}
				return;
			__obf_state_475_1:
				NormalChallengePanel.TryAddTexturePath((List<string>)(lstRes), (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).IllustrationFull));
				if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList == null)
				{
					return;
				}
				goto __obf_state_475_4;
			__obf_state_475_0:
				NormalChallengePanel.TryAddTexturePath((List<string>)(lstRes), (string)(((CCharacter)(cCharacter)).IllustrationFull));
				return;


		}

		private static void TryAddTexturePath(List<string> lstRes, string textureName)
		{
			cfg.common.Texture texture = default;
						goto __obf_state_476_default;
			__obf_state_476_3:
				if (string.IsNullOrEmpty(((cfg.common.Texture)(texture)).Path))
				{
					return;
				}
				goto __obf_state_476_1;
			__obf_state_476_0:
				texture = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetByName((string)(textureName));
				if (texture != null)
				{
					goto __obf_state_476_3;
				}
				return;
			__obf_state_476_default:
				if (!string.IsNullOrEmpty(textureName))
				{
					goto __obf_state_476_0;
				}
				return;
			__obf_state_476_1:
				if (lstRes.Contains(((cfg.common.Texture)(texture)).Path))
				{
					return;
				}
				goto __obf_state_476_2;
			__obf_state_476_2:
				lstRes.Add(((cfg.common.Texture)(texture)).Path);
				return;


		}

		private static void AddPresetTeamPath(List<string> lstRes, ZoneAct2VtuberBrief vtuberData)
		{
			CChallengeTeamConf cChallengeTeamConf = default;
			string item = default;
						goto __obf_state_477_default;
			__obf_state_477_1:
				if (((CVtuberGloryMemory)(((ZoneAct2VtuberBrief)(vtuberData)).GloryMemory)).PresetTeamId <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_477_0;
			__obf_state_477_default:
				if (((ZoneAct2VtuberBrief)(vtuberData)).GloryMemory != null)
				{
					goto __obf_state_477_1;
				}
				return;
			__obf_state_477_0:
				cChallengeTeamConf = ((TBChallengeTeamConf)(((Tables)(CfgManager.tables)).TBChallengeTeamConf)).GetOrDefault((((CVtuberGloryMemory)(((ZoneAct2VtuberBrief)(vtuberData)).GloryMemory)).PresetTeamId));
				if (cChallengeTeamConf != null)
				{
					goto __obf_state_477_4;
				}
				return;
			__obf_state_477_2:
				item = PresetTeamData.GetConfLoadPath((string)(((CPresetTeamConf)(cChallengeTeamConf)).BoardFile));
				if (!lstRes.Contains(item))
				{
					goto __obf_state_477_3;
				}
				return;
			__obf_state_477_4:
				if (!string.IsNullOrEmpty(((CPresetTeamConf)(cChallengeTeamConf)).BoardFile))
				{
					goto __obf_state_477_2;
				}
				return;
			__obf_state_477_3:
				lstRes.Add(item);
				return;


		}

		private void OnClickChallenge()
		{
			int num = 7;
			ActivityCenterComponent activityCenterComponent = default;
			EnumAct2VtuberStatus enumAct2VtuberStatus = default;
			ZoneAct2VtuberBrief zoneAct2VtuberBrief = default;
			while (true)
			{
				switch (num)
				{
				case 9:
				{
					ActivityCenterComponent activityCenterComponent2 = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					if (activityCenterComponent2 == null)
					{
						activityCenterComponent = activityCenterComponent2;
						num = 4;
					}
					else
					{
						activityCenterComponent = activityCenterComponent2;
						num = 0;
					}
					break;
				}
				case 3:
					enumAct2VtuberStatus = ((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).Status;
					num = ((enumAct2VtuberStatus != EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit) ? 5 : 1);
					break;
				case 0:
					((ActivityCenterComponent)(activityCenterComponent)).MarkVtuberLiveRead((ZoneAct2BatchInfo)(_batchInfo), (((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).VtuberIpId));
					goto case 4;
				case 10:
					if (enumAct2VtuberStatus != (EnumAct2VtuberStatus)2)
					{
						num = 8;
						break;
					}
					goto IL_00a1;
				case 2:
					NormalChallengePanel.OpenLiveUrl((string)(((NormalChallengePanel)(this)).GetLiveUrl((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief))));
					return;
				case 4:
					num = 2;
					break;
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30014), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					zoneAct2VtuberBrief = ((NormalChallengePanel)(this)).GetSelectedData();
					if (zoneAct2VtuberBrief == null)
					{
						return;
					}
					num = 3;
					break;
				case 8:
					Log.LogError((string)("[NormalChallenge] 点击挑战，当前状态不可挑战"));
					return;
				case 5:
					if (enumAct2VtuberStatus != (EnumAct2VtuberStatus)(1))
					{
						num = 10;
						break;
					}
					goto IL_00a1;
				case 1:
					if (((NormalChallengePanel)(this)).IsVtuberLive((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)))
					{
						num = 9;
						break;
					}
					return;
				case 6:
					{
						((ETTask<bool>)(VtuberChallengeBattleHelper.PrepareBattleAndOpenTeamEditorAsync((ZoneAct2BatchInfo)(_batchInfo), (ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)))).Coroutine();
						return;
					}
					IL_00a1:
					num = 6;
					break;
				}
			}
		}

		private void OnClickViewCoreBoxPuzzle()
		{
			<>c__DisplayClass26_0 obj = default;
			ZoneAct2VtuberBrief zoneAct2VtuberBrief = default;
			string text = default;
						goto __obf_state_478_default;
			__obf_state_478_default:
				obj = new <>c__DisplayClass26_0();
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
				zoneAct2VtuberBrief = ((NormalChallengePanel)(this)).GetSelectedData();
				if (zoneAct2VtuberBrief != null)
				{
					goto __obf_state_478_1;
				}
				return;
			__obf_state_478_1:
				text = Lang.GetText((1500095), (((byte)(0))) != 0);
				if (text == null)
				{
					text = string.Empty;
				}
				goto __obf_state_478_2;
			__obf_state_478_2:
				{
					obj.contentList = ((NormalChallengePanel)(this)).BuildCoreBoxEntryContents((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief));
					PopupData popupData = new PopupData
					{
						Title = text,
						CloseOnClickBackground = ((byte)(1) != 0),
						Style = (MessageBoxStyle)ExprUtility.Add((2018297415), (-2018297411)),
						PopupState = (CommonPopupState)2,
						ContentPrefabPath = "VGameUI/Common/Prefabs/Item/ScrollRulesGroup.prefab",
						UIType = typeof(ScrollRulesGroup),
						SetupUIAction = obj.<OnClickViewCoreBoxPuzzle>b__0
					};
					TraceRt.ViewEnter((424870056));
					UIHelper.ShowPopup((PopupData)(popupData));
					TraceRt.ViewExit();
					return;
				}


		}

		private List<(string title, string content)> BuildCoreBoxEntryContents(ZoneAct2VtuberBrief selected)
		{
			int num = 1;
			Cfg.Vtuberchallenge.CEntryAndBuff cEntryAndBuff = default;
			int num4 = default;
			ZoneAct2VtuberEntryInfo zoneAct2VtuberEntryInfo = default;
			string text2 = default;
			string text = default;
			List<(string, string)> list = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
					cEntryAndBuff = VtuberChallengeBubbleText.FindEntryInfo((num4));
					if (zoneAct2VtuberEntryInfo != null && cEntryAndBuff != null)
					{
						num = 5;
						break;
					}
					goto IL_00a6;
				case 0:
					text2 = ((Cfg.Vtuberchallenge.CEntryAndBuff)(cEntryAndBuff)).Desc;
					if (text2 == null)
					{
						text2 = string.Empty;
					}
					num = 2;
					break;
				case 5:
					text = ((Cfg.Vtuberchallenge.CEntryAndBuff)(cEntryAndBuff)).Name;
					if (text == null)
					{
						text = string.Empty;
					}
					num = 0;
					break;
				default:
					list = new List<(string, string)>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_009a;
				case 7:
					if (num2 < ((RepeatedField<ZoneAct2VtuberEntryInfo>)(((ZoneAct2VtuberBrief)(selected)).EntryList)).Count)
					{
						num = 4;
						break;
					}
					return list;
				case 2:
					list.Add((ZString.Concat((string)("<重点色1>"), (string)(text), (string)("<End>")), text2));
					goto IL_00a6;
				case 4:
					zoneAct2VtuberEntryInfo = ((RepeatedField<ZoneAct2VtuberEntryInfo>)(((ZoneAct2VtuberBrief)(selected)).EntryList))[(num2)];
					num = ((zoneAct2VtuberEntryInfo != null) ? 3 : 8);
					break;
				case 3:
					num3 = ((ZoneAct2VtuberEntryInfo)(zoneAct2VtuberEntryInfo)).EntryId;
					goto IL_01b3;
				case 8:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b3;
				case 9:
					{
						num2 += 1;
						goto IL_009a;
					}
					IL_01b3:
					num4 = num3;
					num = 6;
					break;
					IL_00a6:
					num = 9;
					break;
					IL_009a:
					num = 7;
					break;
				}
			}
		}

		private void InitItem()
		{
			int num = 0;
			int num4 = default;
			int num2 = default;
			Item_NormalChallenge_Profile item_NormalChallenge_Profile = default;
			ZoneAct2VtuberBrief zoneAct2VtuberBrief = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((num4 >= num2) ? 1 : 3);
					break;
				case 4:
					num4 += 1;
					goto IL_00d2;
				case 3:
					item_NormalChallenge_Profile = _profiles[num4];
					zoneAct2VtuberBrief = ((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(_batchInfo)).VtuberList))[(num4)];
					num = ((zoneAct2VtuberBrief != null) ? 7 : 11);
					break;
				case 6:
					num = ((num3 >= _profiles.Count) ? 9 : 2);
					break;
				case 11:
					((UIBase)(item_NormalChallenge_Profile)).SetActive((((byte)(0))) != 0);
					goto IL_0077;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (_batchInfo != null)
					{
						num = 10;
						break;
					}
					goto IL_01ac;
				case 2:
					((Item_NormalChallenge_Profile)(_profiles[num3])).InitUnSelected();
					num3 += 1;
					goto IL_01d5;
				case 7:
					((UIBase)(item_NormalChallenge_Profile)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_NormalChallenge_Profile)(item_NormalChallenge_Profile)).SetData((((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).VtuberIpId), (EnumAct2VtuberStatus)((int)((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).Status), (num4));
					((Item_NormalChallenge_Profile)(item_NormalChallenge_Profile)).SetSelected((((num4 == _currentSelectIndex) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0077;
				case 10:
					num2 = ((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(_batchInfo)).VtuberList)).Count;
					goto IL_01ac;
				case 9:
					num4 = 0;
					goto IL_00d2;
				case 5:
					((NormalChallengePanel)(this)).BuildDynamicItems<Item_NormalChallenge_Profile>((List<Item_NormalChallenge_Profile>)(_profiles), (Item_NormalChallenge_Profile)(((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Profile), (num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01d5;
				case 1:
					{
						((NormalChallengePanel)(this)).RefreshRedDots();
						return;
					}
					IL_01d5:
					num = 6;
					break;
					IL_00d2:
					num = 8;
					break;
					IL_01ac:
					num = 5;
					break;
					IL_0077:
					num = 4;
					break;
				}
			}
		}

		public void RefreshRedDots()
		{
			int num = 6;
			ActivityCenterComponent activityCenterComponent = default;
			int num5 = default;
			int num3 = default;
			ZoneAct2VtuberBrief zoneAct2VtuberBrief = default;
			int num2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 5:
					num4 = 0;
					goto IL_0166;
				case 3:
					activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					num5 = ((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(_batchInfo)).VtuberList)).Count;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f5;
				case 4:
					if (num3 >= num5)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (_batchInfo != null)
					{
						num = 3;
						break;
					}
					return;
				case 7:
					num4 = (((ActivityCenterComponent)(activityCenterComponent)).IsVtuberProfileRedDot((ZoneAct2BatchInfo)(_batchInfo), (ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)) ? 1 : 0);
					goto IL_0166;
				case 2:
					if (num3 < _profiles.Count)
					{
						num = 4;
						break;
					}
					return;
				case 1:
					zoneAct2VtuberBrief = ((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(_batchInfo)).VtuberList))[(num3)];
					num = ((zoneAct2VtuberBrief == null || activityCenterComponent == null) ? 5 : 7);
					break;
				case 0:
					{
						bool flag = (byte)num2 != 0;
						((Item_NormalChallenge_Profile)(_profiles[num3])).SetRedDot(((flag ? ((byte)1) : ((byte)0))) != 0);
						num3 += 1;
						goto IL_00f5;
					}
					IL_0166:
					num2 = num4;
					num = 0;
					break;
					IL_00f5:
					num = 2;
					break;
				}
			}
		}

		private void MarkSelectedVtuberQuestRead()
		{
			int num = 1;
			ZoneAct2VtuberBrief zoneAct2VtuberBrief = default;
			ActivityCenterComponent activityCenterComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				default:
					zoneAct2VtuberBrief = ((NormalChallengePanel)(this)).GetSelectedData();
					if (zoneAct2VtuberBrief == null)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					if (((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).Status == EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit)
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					ActivityCenterComponent activityCenterComponent2 = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					if (activityCenterComponent2 == null)
					{
						activityCenterComponent = activityCenterComponent2;
						num = 2;
					}
					else
					{
						activityCenterComponent = activityCenterComponent2;
						num = 4;
					}
					break;
				}
				case 4:
					((ActivityCenterComponent)(activityCenterComponent)).MarkVtuberQuestRead((ZoneAct2BatchInfo)(_batchInfo), (((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).VtuberIpId));
					return;
				}
			}
		}

		private ZoneAct2VtuberBrief GetSelectedData()
		{
						goto __obf_state_479_default;
			__obf_state_479_default:
				if (_batchInfo == null)
				{
					return null;
				}
				goto __obf_state_479_2;
			__obf_state_479_2:
				if (_currentSelectIndex >= 0)
				{
					goto __obf_state_479_3;
				}
				goto IL_0057;
			__obf_state_479_3:
				if (_currentSelectIndex < ((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(_batchInfo)).VtuberList)).Count)
				{
					goto __obf_state_479_1;
				}
				goto IL_0057;
			__obf_state_479_1:
				{
					return ((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(_batchInfo)).VtuberList))[(_currentSelectIndex)];
				}
			IL_0057:
				return null;


		}

		private ActivityMemberInfoItem FindMemberInfo(int ipId)
		{
			int num2 = default;
			ActivityMemberInfoItem activityMemberInfoItem = default;
						goto __obf_state_480_default;
			__obf_state_480_6:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0095;
			__obf_state_480_1:
				num2 += 1;
				goto IL_0095;
			__obf_state_480_3:
				if (num2 < ((RepeatedField<ActivityMemberInfoItem>)(((CActivityInfo)(((ZoneAct2BatchInfo)(_batchInfo)).ActivityInfo)).ActivityMemberInfoList)).Count)
				{
					goto __obf_state_480_4;
				}
				return null;
			__obf_state_480_2:
				if (((ActivityMemberInfoItem)(activityMemberInfoItem)).Ipid == (Cfg.IpCharacter.IPCharacterEnum)ipId)
				{
					return activityMemberInfoItem;
				}
				goto IL_0054;
			__obf_state_480_default:
				if (_batchInfo != null)
				{
					goto __obf_state_480_5;
				}
				goto IL_0128;
			__obf_state_480_5:
				if (((ZoneAct2BatchInfo)(_batchInfo)).ActivityInfo != null)
				{
					goto __obf_state_480_6;
				}
				goto IL_0128;
			__obf_state_480_4:
				{
					activityMemberInfoItem = ((RepeatedField<ActivityMemberInfoItem>)(((CActivityInfo)(((ZoneAct2BatchInfo)(_batchInfo)).ActivityInfo)).ActivityMemberInfoList))[(num2)];
					if (activityMemberInfoItem != null)
					{
						goto __obf_state_480_2;
					}
					goto IL_0054;
				}
			IL_0095:
				goto __obf_state_480_3;
			IL_0128:
				return null;
			IL_0054:
				goto __obf_state_480_1;


		}

		private string GetLiveUrl(ZoneAct2VtuberBrief vtuberData)
		{
			if (vtuberData != null)
			{
				int num = 1;
				ActivityMemberInfoItem activityMemberInfoItem = default;
				while (true)
				{
					switch (num)
					{
					default:
						activityMemberInfoItem = ((NormalChallengePanel)(this)).FindMemberInfo((((ZoneAct2VtuberBrief)(vtuberData)).VtuberIpId));
						if (activityMemberInfoItem == null)
						{
							return string.Empty;
						}
						break;
					case 0:
						return ((ActivityMemberInfoItem)(activityMemberInfoItem)).LiveUrl;
					}
					num = 0;
				}
			}
			return string.Empty;
		}

		private bool IsVtuberLive(ZoneAct2VtuberBrief vtuberData)
		{
			int num = ((vtuberData != null) ? 5 : 1);
			ActivityMemberInfoItem activityMemberInfoItem = default;
			long num2 = default;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 9:
					num = (string.IsNullOrEmpty(((ActivityMemberInfoItem)(activityMemberInfoItem)).LiveUrl) ? 0 : 2);
					break;
				case 5:
					num = ((((ZoneAct2VtuberBrief)(vtuberData)).Status == EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit) ? 10 : 3);
					break;
				case 10:
					activityMemberInfoItem = ((NormalChallengePanel)(this)).FindMemberInfo((((ZoneAct2VtuberBrief)(vtuberData)).VtuberIpId));
					num = ((activityMemberInfoItem != null) ? 9 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
				{
					num2 = TimeHelper.ServerNow();
					long num4 = ((ActivityMemberInfoItem)(activityMemberInfoItem)).BeginTime * (1000);
					num3 = ((ActivityMemberInfoItem)(activityMemberInfoItem)).EndTime * (1000);
					Log.Info((string)(ZString.Format((string)("[NormalChallenge][LiveCountdown] 当前={0} 开播={1} 关播={2}"), (string)(DateTimeOffset.FromUnixTimeMilliseconds(num2).ToOffset(TimeSpan.FromHours(249066162)).ToString("yyyy-MM-dd HH:mm:ss")), (string)(DateTimeOffset.FromUnixTimeMilliseconds(num4).ToOffset(TimeSpan.FromHours(249066162)).ToString("yyyy-MM-dd HH:mm:ss")), (string)(DateTimeOffset.FromUnixTimeMilliseconds(num3).ToOffset(TimeSpan.FromHours(249066162)).ToString("yyyy-MM-dd HH:mm:ss")))));
					if (num2 >= num4)
					{
						num = 4;
						break;
					}
					goto IL_01ad;
				}
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					if (num2 > num3)
					{
						goto IL_01ad;
					}
					num = 6;
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_01ad:
					num = 7;
					break;
				}
			}
		}

		private static void OpenLiveUrl(string liveUrl)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(liveUrl))
					{
						return;
					}
					break;
				case 1:
					VtuberChallengeOss.SubmitEnterLive((string)(liveUrl));
					((WebViewSDKModule)(((SDKManager)(SDKManager.Instance)).GetModule<WebViewSDKModule>())).OpenEmbeddedUrl((string)(liveUrl), (MSDKWebViewOrientation)(3), (((byte)(1))) != 0, (((byte)(1))) != 0, (((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<PlayAnchorSwitchSequence>d__36))]
		private unsafe ETTask PlayAnchorSwitchSequence()
		{
			<PlayAnchorSwitchSequence>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void StartAnchorLoop()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((NormalChallengePanelBase)(this)).u_ComNormalChallengePanelUIAnimationAdapter) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					_anchorSwitchVersion += 1;
					((ETTask)(((UIAnimationAdapter)(((NormalChallengePanelBase)(this)).u_ComNormalChallengePanelUIAnimationAdapter)).Play((string)("UI_NormalChallengePanel_Loop"), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		private void RefreshAnchorPresentation()
		{
			int num = 2;
			ZoneAct2VtuberBrief zoneAct2VtuberBrief = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					VtuberChallengeBubbleText.EnsureCoreBoxStar((((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).VtuberIpId), (Action<int>)(new Action<int>(OnCoreBoxStarReady)));
					((NormalChallengePanel)(this)).RefreshMartialPresentation((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief));
					goto IL_00ab;
				case 5:
					((NormalChallengePanel)(this)).StopLiveCountdown();
					return;
				default:
					zoneAct2VtuberBrief = ((NormalChallengePanel)(this)).GetSelectedData();
					num = ((zoneAct2VtuberBrief == null) ? 5 : 0);
					break;
				case 0:
					flag = ((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).Status == (EnumAct2VtuberStatus)(0);
					num = (flag ? 3 : 4);
					break;
				case 3:
					((NormalChallengePanel)(this)).RefreshCivilPresentation((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief));
					goto IL_00ab;
				case 1:
					{
						((NormalChallengePanel)(this)).RefreshCivilMartialRoot(((flag ? ((byte)1) : ((byte)0))) != 0);
						((NormalChallengePanel)(this)).RefreshBackBarTitle(((flag ? ((byte)1) : ((byte)0))) != 0, (ZoneAct2VtuberBrief)(zoneAct2VtuberBrief));
						((NormalChallengePanel)(this)).RefreshAnchorName((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief));
						((NormalChallengePanel)(this)).RefreshChallengeButtonFromData((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief));
						((NormalChallengePanel)(this)).EnsureLiveCountdown((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief));
						return;
					}
					IL_00ab:
					num = 1;
					break;
				}
			}
		}

		private unsafe void EnsureLiveCountdown(ZoneAct2VtuberBrief selectedData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					liveButtonShowing = ((NormalChallengePanel)(this)).IsVtuberLive((ZoneAct2VtuberBrief)(selectedData));
					if (liveCountdownGuid != 0)
					{
						return;
					}
					num = 1;
					break;
				case 3:
					((NormalChallengePanel)(this)).StopLiveCountdown();
					return;
				default:
					num = ((((ZoneAct2VtuberBrief)(selectedData)).Status == EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit) ? 2 : 3);
					break;
				case 1:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref liveCountdownGuid, (1124146265), (-690150853), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(OnLiveCountdown)), (((byte)(0))) != 0);
					return;
				}
			}
		}

		private void OnLiveCountdown(double residueTime, double elapseTime, double totalTime)
		{
			int num = 8;
			object obj9 = default;
			object obj11 = default;
			bool flag = default;
			object obj7 = default;
			object obj5 = default;
			object obj13 = default;
			ZoneAct2VtuberBrief zoneAct2VtuberBrief = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				object obj12;
				string text2;
				object obj4;
				object obj6;
				string text;
				switch (num)
				{
				case 2:
				{
					object obj8 = obj9;
					object obj10 = obj11;
					if (!flag)
					{
						obj7 = obj10;
						obj5 = obj8;
						num = 3;
					}
					else
					{
						obj7 = obj10;
						obj5 = obj8;
						num = 6;
					}
					break;
				}
				case 7:
					((NormalChallengePanel)(this)).StopLiveCountdown();
					return;
				case 0:
					obj12 = obj13;
					text2 = "前往直播";
					goto IL_0127;
				case 5:
					if (((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).Status != EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit)
					{
						goto IL_0104;
					}
					num = 1;
					break;
				case 10:
					if (!liveButtonShowing)
					{
						obj13 = "[NormalChallenge][LiveCountdown] {0}切换到{1}";
						num = 9;
					}
					else
					{
						obj13 = "[NormalChallenge][LiveCountdown] {0}切换到{1}";
						num = 0;
					}
					break;
				case 9:
					obj12 = obj13;
					text2 = "等待直播";
					goto IL_0127;
				case 1:
					flag = ((NormalChallengePanel)(this)).IsVtuberLive((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief));
					if (flag == liveButtonShowing)
					{
						return;
					}
					num = 10;
					break;
				case 6:
					obj4 = obj5;
					obj6 = obj7;
					text = "前往直播";
					goto IL_0154;
				default:
					zoneAct2VtuberBrief = ((NormalChallengePanel)(this)).GetSelectedData();
					if (zoneAct2VtuberBrief != null)
					{
						num = 5;
						break;
					}
					goto IL_0104;
				case 3:
					obj4 = obj5;
					obj6 = obj7;
					text = "等待直播";
					goto IL_0154;
				case 4:
					{
						Log.Info((string)(ZString.Format((string)(obj), (string)(obj2), (string)(obj3))));
						liveButtonShowing = flag;
						((NormalChallengePanel)(this)).RefreshChallengeButtonFromData((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief));
						return;
					}
					IL_0154:
					obj3 = text;
					obj2 = obj6;
					obj = obj4;
					num = 4;
					break;
					IL_0127:
					obj11 = text2;
					obj9 = obj12;
					num = 2;
					break;
					IL_0104:
					num = 7;
					break;
				}
			}
		}

		private void RefreshBackBarTitle(bool showCivil, ZoneAct2VtuberBrief selectedData)
		{
			int num;
			if (!showCivil)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((Panel_Back)(((NormalChallengePanelBase)(this)).u_UIPanel_Back)).SetTitleVisible((((byte)(0))) != 0);
					return;
				case 2:
					((Panel_Back)(((NormalChallengePanelBase)(this)).u_UIPanel_Back)).SetTitle((string)(((ZoneAct2VtuberBrief)(selectedData)).LevelName));
					return;
				}
				if (string.IsNullOrEmpty(((ZoneAct2VtuberBrief)(selectedData)).LevelName))
				{
					break;
				}
				num = 2;
			}
			goto IL_004a;
		}

		private void RefreshAnchorName(ZoneAct2VtuberBrief selectedData)
		{
			string text = ((NormalChallengePanel)(this)).GetSelectedAnchorDisplayName((ZoneAct2VtuberBrief)(selectedData));
			((TMP_Text)(((NormalChallengePanelBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(text);
			((TMP_Text)(((NormalChallengePanelBase)(this)).u_ComTxt_NameTextMeshProUGUI_1)).text = (string)(text);
			((TMP_Text)(((NormalChallengePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(((NormalChallengePanel)(this)).GetSelectedMartialSkinName((ZoneAct2VtuberBrief)(selectedData)));
		}

		private string GetSelectedAnchorDisplayName(ZoneAct2VtuberBrief selectedData)
		{
			int num = 2;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)((ZoneAct2VtuberBrief)(selectedData)).VtuberIpId;
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					if (cIPCharacter != null)
					{
						num = 0;
						continue;
					}
					break;
				}
				case 1:
					return ((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name;
				case 0:
					if (!string.IsNullOrEmpty(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name))
					{
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
			return string.Empty;
		}

		private string GetSelectedMartialSkinName(ZoneAct2VtuberBrief selectedData)
		{
			CCharacter cCharacter = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
						goto __obf_state_481_default;
			__obf_state_481_2:
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList[0]));
				if (cCharacter != null)
				{
					goto __obf_state_481_0;
				}
				goto IL_0116;
			__obf_state_481_default:
				cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)(((ZoneAct2VtuberBrief)(selectedData)).VtuberIpId));
				if (cIPCharacter != null)
				{
					goto __obf_state_481_4;
				}
				goto IL_0105;
			__obf_state_481_4:
				if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList != null)
				{
					goto __obf_state_481_5;
				}
				goto IL_0105;
			__obf_state_481_0:
				if (string.IsNullOrEmpty(((CUnit)(cCharacter)).Name))
				{
					goto IL_0116;
				}
				goto __obf_state_481_3;
			__obf_state_481_5:
				if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList.Count == 0)
				{
					goto IL_0105;
				}
				goto __obf_state_481_2;
			__obf_state_481_3:
				{
					return ((CUnit)(cCharacter)).Name;
				}
			IL_0116:
				return string.Empty;
			IL_0105:
				return string.Empty;


		}

		private void RefreshCivilMartialRoot(bool showCivil)
		{
			((GameObject)(((UnityEngine.Component)(((NormalChallengePanelBase)(this)).u_ComCivilRectTransform)).gameObject)).SetActive(((showCivil ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((NormalChallengePanelBase)(this)).u_ComMartialRectTransform)).gameObject)).SetActive(((((showCivil ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((NormalChallengePanelBase)(this)).u_UIDesign_NormalChallenge_Civil.OwnerGameObject)).SetActive(((showCivil ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((NormalChallengePanelBase)(this)).u_UIDesign_NormalChallenge_Martial.OwnerGameObject)).SetActive(((((showCivil ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void RefreshChallengeButtonFromData(ZoneAct2VtuberBrief selectedData)
		{
			int num = 0;
			string text = default;
			Btn_Common_Big.EBtn_Cultivation_BigState eBtn_Cultivation_BigState = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					text = Lang.GetText((ExprUtility.Add((2117656419), (-2116156323))), (((byte)(0))) != 0);
					goto IL_008b;
				case 4:
					text = Lang.GetText((1500093), (((byte)(0))) != 0);
					goto IL_008b;
				default:
					text = string.Empty;
					eBtn_Cultivation_BigState = (Btn_Common_Big.EBtn_Cultivation_BigState)ExprUtility.Multiply((-1691519837), (0));
					switch (((ZoneAct2VtuberBrief)(selectedData)).Status)
					{
					case EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit:
						num = 6;
						goto end_IL_0007;
					case EnumAct2VtuberStatus.EAct2VtuberStatusSubmitted:
						num = 5;
						goto end_IL_0007;
					case EnumAct2VtuberStatus.EAct2VtuberStatusPassed:
						num = 4;
						goto end_IL_0007;
					}
					goto IL_008b;
				case 1:
					text = Lang.GetText((1500088), (((byte)(0))) != 0);
					eBtn_Cultivation_BigState = (Btn_Common_Big.EBtn_Cultivation_BigState)2;
					goto IL_008b;
				case 6:
					num = (((NormalChallengePanel)(this)).IsVtuberLive((ZoneAct2VtuberBrief)(selectedData)) ? 3 : 1);
					break;
				case 3:
					text = Lang.GetText((1500087), (((byte)(0))) != 0);
					goto IL_008b;
				case 2:
					{
						((Btn_Common_Big)(((NormalChallengePanelBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)(text));
						((Btn_Common_Big)(((NormalChallengePanelBase)(this)).u_UIBtn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)((int)eBtn_Cultivation_BigState));
						((Btn_Common_Big)(((NormalChallengePanelBase)(this)).u_UIBtn_Common_Big)).SetBtnInteractable((((((eBtn_Cultivation_BigState == (Btn_Common_Big.EBtn_Cultivation_BigState)2) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_008b:
					num = 2;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private void OnCoreBoxStarReady(int vtuberIpId)
		{
			int num = 1;
			ZoneAct2VtuberBrief zoneAct2VtuberBrief = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).Status == EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit)
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					if (((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).VtuberIpId != vtuberIpId)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					((NormalChallengePanel)(this)).RefreshMartialPresentation((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief));
					return;
				}
				zoneAct2VtuberBrief = ((NormalChallengePanel)(this)).GetSelectedData();
				if (zoneAct2VtuberBrief == null)
				{
					return;
				}
				num = 3;
			}
		}

		private void RefreshCivilPresentation(ZoneAct2VtuberBrief selectedData)
		{
			((Design_NormalChallenge_Civil)(((NormalChallengePanelBase)(this)).u_UIDesign_NormalChallenge_Civil)).SetCharIcon((((ZoneAct2VtuberBrief)(selectedData)).VtuberIpId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
			((NormalChallengePanel)(this)).ApplyRounBubbleTexts((List<string>)(((NormalChallengePanel)(this)).BuildBubbleTexts((ZoneAct2VtuberBrief)(selectedData), (((byte)(0))) != 0)));
		}

		private List<string> BuildBubbleTexts(ZoneAct2VtuberBrief selected, bool afterQuest)
		{
			int num = 6;
			List<string> list = default;
			int num3 = default;
			ActivityMemberInfoItem activityMemberInfoItem = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					NormalChallengePanel.AddBubbleText((List<string>)(list), (string)(((ZoneAct2VtuberBrief)(selected)).TrashTalk));
					goto IL_028e;
				case 8:
					num3 += 1;
					goto IL_015f;
				case 10:
					Log.LogError((string)(ZString.Format((string)("[NormalChallenge] BuildBubbleTexts afterQuest={0} texts.Count={1}"), ((afterQuest ? ((byte)1) : ((byte)0))) != 0, (list.Count))));
					return list;
				default:
					list = new List<string>();
					activityMemberInfoItem = ((NormalChallengePanel)(this)).FindMemberInfo((((ZoneAct2VtuberBrief)(selected)).VtuberIpId));
					if (activityMemberInfoItem != null)
					{
						num = (afterQuest ? 4 : 7);
					}
					else
					{
						num = 10;
					}
					break;
				case 7:
					num3 = 0;
					goto IL_015f;
				case 1:
					Log.LogError((string)("[NormalChallenge] BuildBubbleTexts TrashTalk为空，ip={0}"), (((ZoneAct2VtuberBrief)(selected)).VtuberIpId));
					goto IL_028e;
				case 12:
					NormalChallengePanel.AddBubbleText((List<string>)(list), (string)(VtuberChallengeBubbleText.FillLiveTime((((ActivityMemberInfoItem)(activityMemberInfoItem)).LiveTimeTextID), (ActivityMemberInfoItem)(activityMemberInfoItem))));
					goto IL_0154;
				case 2:
					num = ((num3 < ((RepeatedField<int>)(((ActivityMemberInfoItem)(activityMemberInfoItem)).TextIDList)).Count) ? 9 : 12);
					break;
				case 4:
					NormalChallengePanel.AddBubbleText((List<string>)(list), (string)(VtuberChallengeBubbleText.FillTeamScore((((ActivityMemberInfoItem)(activityMemberInfoItem)).ScoreTextID), (ZoneAct2VtuberBrief)(selected))));
					NormalChallengePanel.AddBubbleText((List<string>)(list), (string)(VtuberChallengeBubbleText.FillTeammates((((ActivityMemberInfoItem)(activityMemberInfoItem)).TeammateTextID), (((ActivityMemberInfoItem)(activityMemberInfoItem)).OnlyoneTextID), (ZoneAct2VtuberBrief)(selected))));
					NormalChallengePanel.AddBubbleText((List<string>)(list), (string)(VtuberChallengeBubbleText.FillCoreBoxEntries((((ActivityMemberInfoItem)(activityMemberInfoItem)).EntryTextID), (ZoneAct2VtuberBrief)(selected))));
					goto IL_0154;
				case 9:
					num2 = ((RepeatedField<int>)(((ActivityMemberInfoItem)(activityMemberInfoItem)).TextIDList))[(num3)];
					if (num2 > 0)
					{
						num = 0;
						break;
					}
					goto IL_00b1;
				case 3:
					num = ((!string.IsNullOrEmpty(((ZoneAct2VtuberBrief)(selected)).TrashTalk)) ? 5 : 1);
					break;
				case 0:
					NormalChallengePanel.AddBubbleText((List<string>)(list), (string)(VtuberChallengeBubbleText.Fill((num2), (ZoneAct2VtuberBrief)(selected), (ActivityMemberInfoItem)(activityMemberInfoItem))));
					goto IL_00b1;
				case 11:
					{
						Log.Info((string)(ZString.Format((string)("[NormalChallenge] BuildBubbleTexts afterQuest={0} texts.Count={1}"), ((afterQuest ? ((byte)1) : ((byte)0))) != 0, (list.Count))));
						return list;
					}
					IL_015f:
					num = 2;
					break;
					IL_00b1:
					num = 8;
					break;
					IL_028e:
					num = 11;
					break;
					IL_0154:
					if (afterQuest)
					{
						num = 3;
						break;
					}
					goto IL_028e;
				}
			}
		}

		private static void AddBubbleText(List<string> texts, string text)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(text))
					{
						break;
					}
					return;
				case 1:
					texts.Add(text);
					return;
				}
				num = 1;
			}
		}

		private void RefreshMartialPresentation(ZoneAct2VtuberBrief selectedData)
		{
			((Design_NormalChallenge_Martial)(((NormalChallengePanelBase)(this)).u_UIDesign_NormalChallenge_Martial)).SetCharIcon((((ZoneAct2VtuberBrief)(selectedData)).VtuberIpId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((NormalChallengePanel)(this)).ApplySquareBubbleTexts((List<string>)(((NormalChallengePanel)(this)).BuildBubbleTexts((ZoneAct2VtuberBrief)(selectedData), (((byte)(1))) != 0)));
		}

		private void ApplyRounBubbleTexts(List<string> texts)
		{
			int num = ((texts == null) ? 1 : 5);
			int count = default;
			int num2 = default;
			Item_NormalChallenge_Bub_Roun item_NormalChallenge_Bub_Roun = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					count = texts.Count;
					if (count > ((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_RounList.Count)
					{
						num = 0;
						break;
					}
					goto IL_0058;
				case 0:
					count = ((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_RounList.Count;
					goto IL_0058;
				case 9:
					if (num2 < ((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_RounList.Count)
					{
						num = 7;
						break;
					}
					return;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004f;
				case 2:
					((UIBase)(item_NormalChallenge_Bub_Roun)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_006a;
				case 4:
					text = texts[num2];
					num = (string.IsNullOrEmpty(text) ? 2 : 10);
					break;
				default:
					((NormalChallengePanel)(this)).HideAllRounBubbles();
					return;
				case 7:
					item_NormalChallenge_Bub_Roun = ((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_RounList[num2];
					num = ((num2 < count) ? 4 : 8);
					break;
				case 10:
					((UIBase)(item_NormalChallenge_Bub_Roun)).SetActive((((byte)(1))) != 0);
					((Item_NormalChallenge_Bub_Roun)(item_NormalChallenge_Bub_Roun)).SetBubbleText((string)(text));
					goto IL_006a;
				case 8:
					((UIBase)(item_NormalChallenge_Bub_Roun)).SetActive((((byte)(0))) != 0);
					goto IL_006a;
				case 6:
					{
						num2 = 0;
						goto IL_004f;
					}
					IL_0058:
					num = 6;
					break;
					IL_006a:
					num = 3;
					break;
					IL_004f:
					num = 9;
					break;
				}
			}
		}

		private void ApplySquareBubbleTexts(List<string> texts)
		{
			int num = ((texts == null) ? 8 : 6);
			Item_NormalChallenge_Bub_Square item_NormalChallenge_Bub_Square = default;
			int num2 = default;
			string text = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((UIBase)(item_NormalChallenge_Bub_Square)).SetActive((((byte)(0))) != 0);
					goto IL_00ec;
				case 9:
					num2 = 0;
					goto IL_01b3;
				case 2:
					((UIBase)(item_NormalChallenge_Bub_Square)).SetActive((((byte)(1))) != 0);
					((Item_NormalChallenge_Bub_Square)(item_NormalChallenge_Bub_Square)).SetBubbleText((string)(text));
					goto IL_00ec;
				case 5:
					if (num2 >= ((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_SquareList.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 6:
					count = texts.Count;
					if (count > ((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_SquareList.Count)
					{
						num = 10;
						continue;
					}
					break;
				default:
					((NormalChallengePanel)(this)).HideAllSquareBubbles();
					return;
				case 4:
					num2 += 1;
					goto IL_01b3;
				case 1:
					text = texts[num2];
					num = (string.IsNullOrEmpty(text) ? 7 : 2);
					continue;
				case 0:
					item_NormalChallenge_Bub_Square = ((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_SquareList[num2];
					num = ((num2 >= count) ? 3 : 1);
					continue;
				case 10:
					count = ((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_SquareList.Count;
					break;
				case 7:
					{
						((UIBase)(item_NormalChallenge_Bub_Square)).SetActive((((byte)(0))) != 0);
						goto IL_00ec;
					}
					IL_00ec:
					num = 4;
					continue;
					IL_01b3:
					num = 5;
					continue;
				}
				num = 9;
			}
		}

		private void HideAllRounBubbles()
		{
			int num2 = default;
						goto __obf_state_482_default;
			__obf_state_482_1:
				((UIBase)(((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_RounList[num2])).SetActive((((byte)(0))) != 0);
				num2 += 1;
				goto IL_0067;
			__obf_state_482_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0067;
			__obf_state_482_0:
				{
					if (num2 >= ((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_RounList.Count)
					{
						return;
					}
					goto __obf_state_482_1;
				}
			IL_0067:
				goto __obf_state_482_0;


		}

		private void HideAllSquareBubbles()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= ((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_SquareList.Count)
					{
						return;
					}
					num = 0;
					continue;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 0:
					((UIBase)(((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_SquareList[num2])).SetActive((((byte)(0))) != 0);
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				num = 2;
			}
		}

		private static void SeedTemplate<T>(List<T> cache, T template) where T : UIBase
		{
			cache.Clear();
			if (template != null)
			{
				cache.Add(template);
			}
		}

		private void BuildDynamicItems<T>(List<T> cache, T template, int count) where T : UIBase
		{
			if (cache == null || template == null)
			{
				return;
			}
			if (count < 0)
			{
				count = 0;
			}
			RectTransform parent = ((Transform)(template.OwnerRectTransform)).parent as RectTransform;
			while (cache.Count < count)
			{
				T val = CreateDynamicItem(template, parent);
				if (val == null)
				{
					break;
				}
				cache.Add(val);
			}
			for (int i = 0; i < cache.Count; i += 1)
			{
				T val2 = cache[i];
				if (val2 != null && (UnityEngine.Object)(val2.OwnerGameObject) != (UnityEngine.Object)(null))
				{
					((GameObject)(val2.OwnerGameObject)).SetActive((((i < count) ? ((byte)1) : ((byte)0))) != 0);
				}
			}
		}

		private T CreateDynamicItem<T>(T template, RectTransform parent) where T : UIBase
		{
			if (template == null || (UnityEngine.Object)(template.OwnerGameObject) == (UnityEngine.Object)(null))
			{
				return null;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(template.OwnerGameObject), (Transform)(parent), (((byte)(0))) != 0);
			((UnityEngine.Object)(gameObject)).name = (string)(((UnityEngine.Object)(template.OwnerGameObject)).name);
			T val = YIUIFactory.CreateCommon<T>(gameObject);
			if (val != null)
			{
				_dynamicClones.Add(val);
			}
			return val;
		}

		private void DestroyDynamicClones()
		{
			int num = 7;
			int num2 = default;
			UIBase uIBase = default;
			GameObject gameObject = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_0110;
				case 8:
				{
					UIBase uIBase2 = _dynamicClones[num2];
					if (uIBase2 == null)
					{
						uIBase = uIBase2;
						num = 0;
					}
					else
					{
						uIBase = uIBase2;
						num = 4;
					}
					break;
				}
				case 2:
					UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject));
					goto IL_0051;
				case 6:
					num = ((num2 < 0) ? 3 : 8);
					break;
				default:
					num2 = ExprUtility.Subtract((_dynamicClones.Count), (1));
					goto IL_00da;
				case 5:
					gameObject = (GameObject)obj2;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0051;
				case 1:
					num2 -= 1;
					goto IL_00da;
				case 4:
					obj = uIBase.OwnerGameObject;
					goto IL_0110;
				case 3:
					{
						_dynamicClones.Clear();
						return;
					}
					IL_00da:
					num = 6;
					break;
					IL_0110:
					obj2 = obj;
					num = 5;
					break;
					IL_0051:
					num = 1;
					break;
				}
			}
		}
	}
}
