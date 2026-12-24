namespace VGame.FunctionView
{
	public class PlayPhoneAction : DirectorActionClip, IDialogueStep, ICutscenePreload, IBranchClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BuildChildReviewSessionIfReviewingAsync>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<StoryReviewSession> <>t__builder;

			public PlayPhoneAction <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayPhoneAction playPhoneAction = <>4__this;
				StoryReviewSession storyReviewSession;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask<StoryReviewSession> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<StoryReviewSession>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0074;
						default:
							eTTask = ((ETTask<StoryReviewSession>)(PhoneStoryReviewHelper.BuildChildReviewSessionAsync((playPhoneAction.StoryID)))).GetAwaiter();
							if (!((ETTask<StoryReviewSession>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0074;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<StoryReviewSession>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<StoryReviewSession>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								storyReviewSession = ((ETTask<StoryReviewSession>)(eTTask)).GetResult();
								break;
							}
							IL_0074:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<StoryReviewSession>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<StoryReviewSession>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((StoryReviewSession)(storyReviewSession));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<StoryReviewSession>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StartPhoneStoryAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayPhoneAction <>4__this;

			public StoryComponent storyComponent;

			public bool isGMPlayback;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayPhoneAction playPhoneAction = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask<StoryReviewSession> eTTask = default;
					StoryReviewSession storyReviewSession = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<StoryReviewSession>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							((PlayPhoneAction)(playPhoneAction)).AbortReviewOnEmptyReadNodes();
							break;
						case 1:
							storyReviewSession = ((ETTask<StoryReviewSession>)(eTTask)).GetResult();
							num2 = ((storyReviewSession != null) ? 3 : 5);
							continue;
						case 2:
							eTTask = (ETTask<StoryReviewSession>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00da;
						default:
							eTTask = ((ETTask<StoryReviewSession>)(((PlayPhoneAction)(playPhoneAction)).BuildChildReviewSessionIfReviewingAsync())).GetAwaiter();
							if (!((ETTask<StoryReviewSession>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00da;
						case 3:
							{
								((StoryComponent)(storyComponent)).LoadAndStartStoryLogic((new LogicStartArgs(playPhoneAction.StoryID, (ESystemType)(0), 0, 0, null, playPhoneAction.OnStoryLogicFinish, null, null, null, (byte)(1) != 0)
								{
									IsGMPlayback = isGMPlayback,
									ReviewSession = storyReviewSession,
									CanStart = playPhoneAction.CanStartPhoneStory
								}), (List<CStoryLogicParam>)(null));
								break;
							}
							IL_00da:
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

		public int StoryID;

		private bool playingPhoneStory;

		private bool phoneCancelNightHealth;

		private const string PhoneStorySkipTag = "PlayPhoneAction";

		protected override void OnEnter()
		{
			int num = 9;
			Cutscene cutscene = default;
			Graph graph = default;
			bool? flag = default;
			bool valueOrDefault = default;
			Story story2 = default;
			StoryComponent storyComponent = default;
			while (true)
			{
				bool? flag2;
				switch (num)
				{
				case 2:
					flag2 = null;
					goto IL_02a9;
				case 0:
					((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Pause();
					if (YIUIComponent.ClientScene == null)
					{
						return;
					}
					num = 10;
					break;
				case 12:
				{
					Graph sourceGraph = cutscene.sourceGraph;
					if (sourceGraph == null)
					{
						graph = sourceGraph;
						num = 2;
					}
					else
					{
						graph = sourceGraph;
						num = 6;
					}
					break;
				}
				default:
					((Slate.ActionClip)(this)).OnEnter();
					Log.LogInfo((string)("PlayPhoneAction: Enter StoryID={0}"), (StoryID));
					if (playingPhoneStory)
					{
						return;
					}
					num = 0;
					break;
				case 7:
				{
					bool? flag3 = flag;
					valueOrDefault = flag3 == true;
					num = (((PlayPhoneAction)(this)).IsParentReviewing() ? 5 : 3);
					break;
				}
				case 1:
					flag2 = ((Story)(story2)).IsGMPlayback;
					goto IL_02a9;
				case 8:
					flag2 = null;
					goto IL_02a9;
				case 11:
				{
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_PhoneClose>)(new Action<Evt_PhoneClose>(OnPhonePanelCloseEvt)), (((byte)(0))) != 0);
					playingPhoneStory = (byte)(1) != 0;
					Cutscene obj = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((object)obj == null)
					{
						cutscene = obj;
						num = 4;
					}
					else
					{
						cutscene = obj;
						num = 12;
					}
					break;
				}
				case 3:
					((StoryComponent)(storyComponent)).LoadAndStartStoryLogic((new LogicStartArgs(StoryID, (ESystemType)(0), 0, ExprUtility.Multiply((-1691519837), (0)), null, OnStoryLogicFinish, null, null, null, (byte)(1) != 0)
					{
						IsGMPlayback = valueOrDefault,
						CanStart = CanStartPhoneStory
					}), (List<CStoryLogicParam>)(null));
					return;
				case 10:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent != null)
					{
						num = 11;
						break;
					}
					return;
				case 4:
					flag2 = null;
					goto IL_02a9;
				case 6:
				{
					Story story = ((Graph)(graph)).Agent<Story>();
					if (story == null)
					{
						story2 = story;
						num = 8;
					}
					else
					{
						story2 = story;
						num = 1;
					}
					break;
				}
				case 5:
					{
						((ETTask)(((PlayPhoneAction)(this)).StartPhoneStoryAsync((StoryComponent)(storyComponent), ((valueOrDefault ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
						return;
					}
					IL_02a9:
					flag = flag2;
					num = 7;
					break;
				}
			}
		}

		private unsafe bool CanStartPhoneStory()
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (PhoneStoryParentGuard.IsParentRunning((Cutscene)(((Slate.ActionClip)(this)).root as Cutscene), out *(string*)((UIntPtr)(&text))) ? 2 : 1);
					break;
				case 2:
					((PlayPhoneAction)(this)).RegisterPhoneStorySkipGuard();
					return (byte)(1) != 0;
				case 1:
					Log.LogInfo((string)("PlayPhoneAction: 呼出方剧情已结束或预备结束({0})，放弃播放手机剧情 StoryID={1}"), (string)(text), (StoryID));
					((PlayPhoneAction)(this)).ResetPhoneStoryState();
					return (byte)(0) != 0;
				}
			}
		}

		private void RegisterPhoneStorySkipGuard()
		{
			((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).AddSkipBlocker((string)("PlayPhoneAction"), (string)("PhonePanel"));
		}

		private void ReleasePhoneStorySkipGuard()
		{
			((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).RemoveSkipBlocker((string)("PlayPhoneAction"));
		}

		private void ResetPhoneStoryState()
		{
			playingPhoneStory = (byte)(0) != 0;
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_PhoneClose>)(new Action<Evt_PhoneClose>(OnPhonePanelCloseEvt)));
			((PlayPhoneAction)(this)).ReleasePhoneStorySkipGuard();
		}

		private bool IsParentReviewing()
		{
			return PhoneStoryReviewHelper.IsParentReviewing((Cutscene)(((Slate.ActionClip)(this)).root as Cutscene));
		}

		[AsyncStateMachine(typeof(<StartPhoneStoryAsync>d__10))]
		private unsafe ETTask StartPhoneStoryAsync(StoryComponent storyComponent, bool isGMPlayback)
		{
			<StartPhoneStoryAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.storyComponent = storyComponent;
			obj.isGMPlayback = isGMPlayback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayPhoneAction.<StartPhoneStoryAsync>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BuildChildReviewSessionIfReviewingAsync>d__11))]
		private unsafe ETTask<StoryReviewSession> BuildChildReviewSessionIfReviewingAsync()
		{
			<BuildChildReviewSessionIfReviewingAsync>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<StoryReviewSession>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<StoryReviewSession>*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayPhoneAction.<BuildChildReviewSessionIfReviewingAsync>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<StoryReviewSession>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void AbortReviewOnEmptyReadNodes()
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					((PlayPhoneAction)(this)).ResetPhoneStoryState();
					if (!PhoneStoryParentGuard.IsParentRunning((Cutscene)(((Slate.ActionClip)(this)).root as Cutscene), out *(string*)((UIntPtr)(&text))))
					{
						return;
					}
					break;
				case 0:
					PhoneStoryReviewHelper.AbortReviewOnEmptyReadNodes((Cutscene)(((Slate.ActionClip)(this)).root as Cutscene), (StoryID));
					return;
				}
				num = 0;
			}
		}

		private void OnStoryLogicFinish(LogicFinishInfo finishInfo)
		{
			int num = 0;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				default:
					((PlayPhoneAction)(this)).ResetPhoneStoryState();
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Cutscene)(cutscene)).Resume();
					cutscene.BranchId = finishInfo.BranchId;
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_PlayPhoneActionFinish
					{
						StoryID = StoryID,
						isFinish = ((phoneCancelNightHealth ? 1 : 0) == 0)
					}));
					return;
				}
				num = 1;
			}
		}

		protected override void OnExit()
		{
			((Slate.ActionClip)(this)).OnExit();
			Log.LogInfo((string)("PlayPhoneAction: OnExit StoryID={0}"), (StoryID));
		}

		public float GetStepStartTime()
		{
			return ((Slate.ActionClip)(this)).startTime;
		}

		public int GetStepCfgID()
		{
			return StoryID;
		}

		public bool Skippable()
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public void GetDependencies(List<string> lstRes)
		{
			if (YIUIComponent.ClientScene == null)
			{
				return;
			}
			string text = default;
			StoryComponent storyComponent = default;
						goto __obf_state_151_default;
			__obf_state_151_4:
				text = PathUtil.GetStoryPath((StoryID), ((((StoryComponent)(storyComponent)).GlobalMode ? ((byte)1) : ((byte)0))) != 0);
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_151_3;
				}
				return;
			__obf_state_151_2:
				lstRes.Add(text);
				return;
			__obf_state_151_default:
				storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
				if (storyComponent == null)
				{
					return;
				}
				goto __obf_state_151_1;
			__obf_state_151_1:
				if (StoryID > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_151_4;
				}
				return;
			__obf_state_151_3:
				if (!lstRes.Contains(text))
				{
					goto __obf_state_151_2;
				}
				return;


		}

		public void GetBranches(List<(string, string)> branches)
		{
			StoryUtils.GetLogicBranchList((StoryID), (List<(string, string)>)(branches));
		}

		public void OnPhonePanelCloseEvt(Evt_PhoneClose evt)
		{
			phoneCancelNightHealth = evt.CancelNightHealth;
		}
	}
}
