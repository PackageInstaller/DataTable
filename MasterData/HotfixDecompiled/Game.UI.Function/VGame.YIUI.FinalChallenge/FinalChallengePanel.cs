namespace VGame.YIUI.FinalChallenge
{
	[PanelEvent]
	public sealed class FinalChallengePanel : FinalChallengePanelBase, IYIUIOpen<ZoneAct2BatchInfo, int, int>, IYIUIOpen, IYIUIOpen<int>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ZoneAct2BatchInfo data;

			public FinalChallengePanel <>4__this;

			public int current;

			public int max;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FinalChallengePanel finalChallengePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((data == null) ? 3 : 4);
							continue;
						case 3:
							flag = (byte)(0) != 0;
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							finalChallengePanel.zoneAct2BatchInfo = data;
							finalChallengePanel.passCurrent = current;
							finalChallengePanel.passMax = max;
							finalChallengePanel.bossMember = ((FinalChallengePanel)(finalChallengePanel)).FindBossMember();
							finalChallengePanel.bossBrief = ((FinalChallengePanel)(finalChallengePanel)).GetSelectedVtuber();
							((FinalChallengePanel)(finalChallengePanel)).RefreshTitleFromData();
							((FinalChallengePanel)(finalChallengePanel)).RefreshBubbleFromData();
							((FinalChallengePanel)(finalChallengePanel)).RefreshProgressFromData();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00c3;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c3;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00c3:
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
		private struct <OnOpen>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int actId;

			public FinalChallengePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FinalChallengePanel finalChallengePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 8);
					ActivityCenterComponent activityCenterComponent = default;
					ZoneAct2BatchInfo zoneAct2BatchInfo = default;
					ETTask<bool> eTTask = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((ActivityCenterComponent)(activityCenterComponent)).MarkVtuberBatchRead((ZoneAct2BatchInfo)(zoneAct2BatchInfo));
							goto IL_009f;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 7:
							num2 = (((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).CanEnterByOpenTime() ? 9 : 6);
							continue;
						case 9:
							activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
							if (activityCenterComponent != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_009f;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num3 = 0;
							num4 = ExprUtility.Multiply((-1691519837), (0));
							zoneAct2BatchInfo = FinalChallengePanel.FindFinalJumpBatch((actId), ref num3, ref num4);
							num2 = ((zoneAct2BatchInfo != null) ? 7 : 4);
							continue;
						case 6:
							flag = (byte)(0) != 0;
							break;
						case 8:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0084;
						case 5:
							eTTask = ((ETTask<bool>)(((FinalChallengePanel)(finalChallengePanel)).OnOpen((ZoneAct2BatchInfo)(zoneAct2BatchInfo), (num3), (num4)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0084;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0084:
							num2 = 2;
							continue;
							IL_009f:
							num2 = 5;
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

		private ZoneAct2BatchInfo zoneAct2BatchInfo;

		private ActivityMemberInfoItem bossMember;

		private ZoneAct2VtuberBrief bossBrief;

		private int passCurrent;

		private int passMax;

		protected override void Initialize()
		{
			((FinalChallengePanel_DesignLayer)(((FinalChallengePanelBase)(this)).u_UIDesignLayer)).SetBackBar((System.Action)(new System.Action(OnClickBack)));
			((FinalChallengePanel_DesignLayer)(((FinalChallengePanelBase)(this)).u_UIDesignLayer)).SetChallengeButton((string)("前往挑战"), (UnityAction)(new UnityAction(OnClickChallenge)));
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-934017268), (-933989633))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		public unsafe ETTask<bool> OnOpen(ZoneAct2BatchInfo data, int current, int max)
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.current = current;
			obj.max = max;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__8))]
		public unsafe ETTask<bool> OnOpen(int actId)
		{
			<OnOpen>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.actId = actId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static ZoneAct2BatchInfo FindFinalJumpBatch(int actId, ref int passCurrent, ref int passMax)
		{
			int num = 15;
			int num2 = default;
			IList<ZoneAct2BatchInfo> list = default;
			ZoneAct2BatchInfo zoneAct2BatchInfo = default;
			ZoneAct2BatchInfo zoneAct2BatchInfo2 = default;
			ActivityCenterComponent activityCenterComponent = default;
			ActivityData activityData = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (num2 >= list.Count)
					{
						goto IL_00e3;
					}
					num = 6;
					break;
				default:
					num = ((actId > ExprUtility.Multiply((-1691519837), (0))) ? 10 : 14);
					break;
				case 3:
					Log.LogError((string)("[FinalChallenge] 跳转时活动中心组件不存在 actId={0}"), (actId));
					return null;
				case 8:
					Log.LogError((string)("[FinalChallenge] 跳转未取到主播挑战详情 actId={0}"), (actId));
					return null;
				case 7:
					zoneAct2BatchInfo = zoneAct2BatchInfo2;
					goto IL_00e3;
				case 14:
					Log.LogError((string)("[FinalChallenge] 跳转活动ID非法 actId={0}"), (actId));
					return null;
				case 6:
					zoneAct2BatchInfo2 = list[num2];
					num = (VtuberChallengeRedDot.IsFinalBattleBatch((ZoneAct2BatchInfo)(zoneAct2BatchInfo2)) ? 7 : 5);
					break;
				case 10:
					activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					num = ((activityCenterComponent == null) ? 3 : 9);
					break;
				case 12:
					if (activityData.Detail != null)
					{
						num = 1;
						break;
					}
					goto IL_025a;
				case 0:
					if (((ZoneAct2Detail)(((ZoneActClientDetailInfo)(activityData.Detail)).Act2Detail)).BatchList != null)
					{
						num = 13;
						break;
					}
					goto IL_025a;
				case 1:
					if (((ZoneActClientDetailInfo)(activityData.Detail)).Act2Detail != null)
					{
						num = 0;
						break;
					}
					goto IL_025a;
				case 13:
					list = ((ZoneAct2Detail)(((ZoneActClientDetailInfo)(activityData.Detail)).Act2Detail)).BatchList;
					zoneAct2BatchInfo = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b4;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01b4;
				case 4:
					Log.LogError((string)("[FinalChallenge] 跳转未找到最终挑战批次 actId={0}"), (actId));
					return null;
				case 9:
					activityData = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((actId));
					if (activityData != null)
					{
						num = 12;
						break;
					}
					goto IL_025a;
				case 2:
					{
						passCurrent = ((ZoneAct2Detail)(((ZoneActClientDetailInfo)(activityData.Detail)).Act2Detail)).FinalBossPassCount;
						passMax = ActivityCenterComponentSystem.GetFinalBossPassMax((ZoneActClientDetailInfo)(activityData.Detail));
						return zoneAct2BatchInfo;
					}
					IL_00e3:
					num = ((zoneAct2BatchInfo == null) ? 4 : 2);
					break;
					IL_01b4:
					num = 11;
					break;
					IL_025a:
					num = 8;
					break;
				}
			}
		}

		private void OnClickBack()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		private void OnClickChallenge()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30014), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					if (bossBrief == null)
					{
						return;
					}
					break;
				case 0:
					((ETTask<bool>)(VtuberChallengeBattleHelper.PrepareBattleAndOpenTeamEditorAsync((ZoneAct2BatchInfo)(zoneAct2BatchInfo), (ZoneAct2VtuberBrief)(bossBrief)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private ZoneAct2VtuberBrief GetSelectedVtuber()
		{
						goto __obf_state_627_default;
			__obf_state_627_2:
				if (((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).VtuberList)).Count != 0)
				{
					goto __obf_state_627_1;
				}
				goto IL_0022;
			__obf_state_627_default:
				if (zoneAct2BatchInfo != null)
				{
					goto __obf_state_627_2;
				}
				goto IL_0022;
			__obf_state_627_1:
				{
					return ((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).VtuberList))[(0)];
				}
			IL_0022:
				return null;


		}

		private void RefreshTitleFromData()
		{
			((FinalChallengePanel_DesignLayer)(((FinalChallengePanelBase)(this)).u_UIDesignLayer)).SetBackBar((string)(Lang.GetText((1500080), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
			((FinalChallengePanel_DesignLayer)(((FinalChallengePanelBase)(this)).u_UIDesignLayer)).SetTitle((string)(Lang.GetText((1500079), (((byte)(0))) != 0)));
		}

		private void RefreshBubbleFromData()
		{
			int num3 = default;
			IList<int> list2 = default;
			int num2 = default;
			List<string> list = default;
			string text = default;
						goto __obf_state_628_default;
			__obf_state_628_3:
				VtuberChallengeBubbleText.EnsureCoreBoxStar((((ZoneAct2VtuberBrief)(bossBrief)).VtuberIpId), (Action<int>)(new Action<int>(OnCoreBoxStarReady)));
				goto IL_00d4;
			__obf_state_628_default:
				if (bossBrief != null)
				{
					goto __obf_state_628_3;
				}
				goto IL_00d4;
			__obf_state_628_1:
				num3 = list2[num2];
				if (num3 > 0)
				{
					goto __obf_state_628_6;
				}
				goto IL_00aa;
			__obf_state_628_9:
				num2 += 1;
				goto IL_0137;
			__obf_state_628_8:
				list = new List<string>();
				if (bossMember != null)
				{
					goto __obf_state_628_4;
				}
				goto IL_00e0;
			__obf_state_628_7:
				if (num2 < list2.Count)
				{
					goto __obf_state_628_1;
				}
				goto IL_00e0;
			__obf_state_628_6:
				text = VtuberChallengeBubbleText.Fill((num3), (ZoneAct2VtuberBrief)(bossBrief), (ActivityMemberInfoItem)(bossMember));
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_628_5;
				}
				goto IL_00aa;
			__obf_state_628_4:
				list2 = ((ActivityMemberInfoItem)(bossMember)).AfterQuestTextIDList;
				num2 = 0;
				goto IL_0137;
			__obf_state_628_5:
				list.Add(text);
				goto IL_00aa;
			__obf_state_628_2:
				{
					((FinalChallengePanel_DesignLayer)(((FinalChallengePanelBase)(this)).u_UIDesignLayer)).SetBubbleTexts((List<string>)(list));
					return;
				}
			IL_00aa:
				goto __obf_state_628_9;
			IL_00d4:
				goto __obf_state_628_8;
			IL_00e0:
				goto __obf_state_628_2;
			IL_0137:
				goto __obf_state_628_7;


		}

		private void OnCoreBoxStarReady(int vtuberIpId)
		{
						goto __obf_state_629_default;
			__obf_state_629_0:
				if (((ZoneAct2VtuberBrief)(bossBrief)).VtuberIpId != vtuberIpId)
				{
					return;
				}
				goto __obf_state_629_2;
			__obf_state_629_default:
				if (bossBrief != null)
				{
					goto __obf_state_629_0;
				}
				return;
			__obf_state_629_2:
				((FinalChallengePanel)(this)).RefreshBubbleFromData();
				return;


		}

		private ActivityMemberInfoItem FindBossMember()
		{
						goto __obf_state_630_default;
			__obf_state_630_1:
				if (((RepeatedField<ActivityMemberInfoItem>)(((CActivityInfo)(((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).ActivityInfo)).ActivityMemberInfoList)).Count != 0)
				{
					goto __obf_state_630_2;
				}
				return null;
			__obf_state_630_default:
				if (((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).ActivityInfo != null)
				{
					goto __obf_state_630_1;
				}
				return null;
			__obf_state_630_2:
				return ((RepeatedField<ActivityMemberInfoItem>)(((CActivityInfo)(((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).ActivityInfo)).ActivityMemberInfoList))[(ExprUtility.Multiply((-1691519837), (0)))];


		}

		private void RefreshProgressFromData()
		{
			((FinalChallengePanel_DesignLayer)(((FinalChallengePanelBase)(this)).u_UIDesignLayer)).SetGlobalPassProgress((passCurrent), (passMax));
		}
	}
}
