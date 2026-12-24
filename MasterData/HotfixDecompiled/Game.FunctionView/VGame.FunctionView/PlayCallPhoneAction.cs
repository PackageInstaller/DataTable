namespace VGame.FunctionView
{
	public class PlayCallPhoneAction : DirectorActionClip, IDialogueStep, ICutscenePreload, IBranchClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StartCallStoryAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayCallPhoneAction <>4__this;

			public StoryComponent storyComponent;

			public bool isGMPlayback;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayCallPhoneAction playCallPhoneAction = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask<StoryReviewSession> eTTask = default;
					StoryReviewSession storyReviewSession = default;
					string text = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<StoryReviewSession>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							storyReviewSession = ((ETTask<StoryReviewSession>)(eTTask)).GetResult();
							num2 = ((storyReviewSession != null) ? 4 : 1);
							continue;
						default:
							eTTask = ((ETTask<StoryReviewSession>)(PhoneStoryReviewHelper.BuildChildReviewSessionAsync((playCallPhoneAction.StoryID)))).GetAwaiter();
							if (!((ETTask<StoryReviewSession>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_012d;
						case 1:
							((PlayCallPhoneAction)(playCallPhoneAction)).ResetPhoneStoryState();
							if (PhoneStoryParentGuard.IsParentRunning((Cutscene)(((Slate.ActionClip)(playCallPhoneAction)).root as Cutscene), out *(string*)((UIntPtr)(&text))))
							{
								num2 = 5;
								continue;
							}
							break;
						case 0:
							eTTask = (ETTask<StoryReviewSession>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012d;
						case 5:
							PhoneStoryReviewHelper.AbortReviewOnEmptyReadNodes((Cutscene)(((Slate.ActionClip)(playCallPhoneAction)).root as Cutscene), (playCallPhoneAction.StoryID));
							break;
						case 4:
							{
								((StoryComponent)(storyComponent)).LoadAndStartStoryLogic((new LogicStartArgs(playCallPhoneAction.StoryID, (ESystemType)(0), ExprUtility.Multiply((-1691519837), (0)), 0, null, playCallPhoneAction.OnStoryLogicFinish, null, null, null, (byte)(1) != 0)
								{
									IsGMPlayback = isGMPlayback,
									ReviewSession = storyReviewSession,
									CanStart = playCallPhoneAction.CanStartPhoneStory
								}), (List<CStoryLogicParam>)(null));
								break;
							}
							IL_012d:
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

		private const string PhoneStorySkipTag = "PlayCallPhoneAction";

		protected override void OnEnter()
		{
			int num = 4;
			Story story2 = default;
			Cutscene cutscene = default;
			StoryComponent storyComponent = default;
			bool valueOrDefault = default;
			Graph graph = default;
			bool? flag = default;
			while (true)
			{
				bool? flag2;
				switch (num)
				{
				case 7:
					flag2 = null;
					goto IL_02df;
				case 12:
					flag2 = ((Story)(story2)).IsGMPlayback;
					goto IL_02df;
				case 11:
				{
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_PhoneClose>)(new Action<Evt_PhoneClose>(OnPhonePanelCloseEvt)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					playingPhoneStory = (byte)(1) != 0;
					Cutscene obj = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((object)obj == null)
					{
						cutscene = obj;
						num = 1;
					}
					else
					{
						cutscene = obj;
						num = 0;
					}
					break;
				}
				case 6:
					flag2 = null;
					goto IL_02df;
				case 5:
					((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Pause();
					if (YIUIComponent.ClientScene == null)
					{
						return;
					}
					num = 9;
					break;
				case 9:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent == null)
					{
						return;
					}
					num = 11;
					break;
				case 8:
					((StoryComponent)(storyComponent)).LoadAndStartStoryLogic((new LogicStartArgs(StoryID, (ESystemType)(0), ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), null, OnStoryLogicFinish, null, null, null, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
					{
						IsGMPlayback = valueOrDefault,
						CanStart = CanStartPhoneStory
					}), (List<CStoryLogicParam>)(null));
					return;
				case 0:
				{
					Graph sourceGraph = cutscene.sourceGraph;
					if (sourceGraph == null)
					{
						graph = sourceGraph;
						num = 7;
					}
					else
					{
						graph = sourceGraph;
						num = 3;
					}
					break;
				}
				case 1:
					flag2 = null;
					goto IL_02df;
				case 10:
				{
					bool? flag3 = flag;
					valueOrDefault = flag3 == true;
					num = (PhoneStoryReviewHelper.IsParentReviewing((Cutscene)(((Slate.ActionClip)(this)).root as Cutscene)) ? 2 : 8);
					break;
				}
				case 3:
				{
					Story story = ((Graph)(graph)).Agent<Story>();
					if (story == null)
					{
						story2 = story;
						num = 6;
					}
					else
					{
						story2 = story;
						num = 12;
					}
					break;
				}
				default:
					((Slate.ActionClip)(this)).OnEnter();
					Log.LogInfo((string)("PlayCallPhoneAction: Enter StoryID={0}"), (StoryID));
					if (playingPhoneStory)
					{
						return;
					}
					num = 5;
					break;
				case 2:
					{
						((ETTask)(((PlayCallPhoneAction)(this)).StartCallStoryAsync((StoryComponent)(storyComponent), ((valueOrDefault ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
						return;
					}
					IL_02df:
					flag = flag2;
					num = 10;
					break;
				}
			}
		}

		private unsafe bool CanStartPhoneStory()
		{
			int num = 2;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (PhoneStoryParentGuard.IsParentRunning((Cutscene)(((Slate.ActionClip)(this)).root as Cutscene), out *(string*)((UIntPtr)(&text))) ? 1 : 0);
					break;
				case 1:
					((PlayCallPhoneAction)(this)).RegisterPhoneStorySkipGuard();
					return (byte)(1) != 0;
				case 0:
					Log.LogInfo((string)("PlayCallPhoneAction: 呼出方剧情已结束或预备结束({0})，放弃播放来电剧情 StoryID={1}"), (string)(text), (StoryID));
					((PlayCallPhoneAction)(this)).ResetPhoneStoryState();
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private void RegisterPhoneStorySkipGuard()
		{
			((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).AddSkipBlocker((string)("PlayCallPhoneAction"), (string)("PhonePanel"));
		}

		private void ReleasePhoneStorySkipGuard()
		{
			((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).RemoveSkipBlocker((string)("PlayCallPhoneAction"));
		}

		private void ResetPhoneStoryState()
		{
			playingPhoneStory = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_PhoneClose>)(new Action<Evt_PhoneClose>(OnPhonePanelCloseEvt)));
			((PlayCallPhoneAction)(this)).ReleasePhoneStorySkipGuard();
		}

		[AsyncStateMachine(typeof(<StartCallStoryAsync>d__9))]
		private unsafe ETTask StartCallStoryAsync(StoryComponent storyComponent, bool isGMPlayback)
		{
			<StartCallStoryAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.storyComponent = storyComponent;
			obj.isGMPlayback = isGMPlayback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayCallPhoneAction.<StartCallStoryAsync>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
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
					((PlayCallPhoneAction)(this)).ResetPhoneStoryState();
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
			return (byte)(0) != 0;
		}

		public void GetDependencies(List<string> lstRes)
		{
			if (YIUIComponent.ClientScene == null)
			{
				return;
			}
			string text = default;
			StoryComponent storyComponent = default;
						goto __obf_state_150_default;
			__obf_state_150_3:
				if (!lstRes.Contains(text))
				{
					goto __obf_state_150_1;
				}
				return;
			__obf_state_150_4:
				if (StoryID > 0)
				{
					goto __obf_state_150_2;
				}
				return;
			__obf_state_150_1:
				lstRes.Add(text);
				return;
			__obf_state_150_default:
				storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
				if (storyComponent == null)
				{
					return;
				}
				goto __obf_state_150_4;
			__obf_state_150_2:
				text = PathUtil.GetStoryPath((StoryID), ((((StoryComponent)(storyComponent)).GlobalMode ? ((byte)1) : ((byte)0))) != 0);
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_150_3;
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
