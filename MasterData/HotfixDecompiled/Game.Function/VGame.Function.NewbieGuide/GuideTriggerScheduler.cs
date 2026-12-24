namespace VGame.Function.NewbieGuide
{
	public sealed class GuideTriggerScheduler
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<GuideIndexEntry> <>9__9_0;

			internal int <MatchCandidates>b__9_0(GuideIndexEntry a, GuideIndexEntry b)
			{
				return b.Priority.CompareTo(a.Priority);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SaveFirstLockStoryModeFlag>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int guideId;

			public int stepId;

			public bool isComplete;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f0;
						default:
							eTTask = ((ETTask<bool>)(((NewbieGuideComponent)(((Entity)(SceneUtil.FirstClientScene())).NewbieGuideComp())).SetNewbieGuideStep((guideId), (stepId), ((isComplete ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f0;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00f0:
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

		private readonly GuideIndexSource _source;

		private readonly GuideConditionGraphRunner _conditionRunner;

		private readonly GuideFlowRunner _flowRunner;

		private readonly HashSet<int> _localCompleted = new HashSet<int>();

		public GuideConditionGraphRunner ConditionRunner => _conditionRunner;

		public GuideFlowRunner FlowRunner => _flowRunner;

		public int ResetVersion { get; private set; }

		public GuideTriggerScheduler()
		{
			_conditionRunner = new GuideConditionGraphRunner();
			_flowRunner = new GuideFlowRunner();
			_source = new GuideIndexSource();
		}

		public void RebuildIndex()
		{
			((GuideIndexSource)(_source)).Rebuild();
		}

		public unsafe List<GuideIndexEntry> MatchCandidates(EGuideTriggerType type, in GuideTriggerArgs args, TriggerContext ctx)
		{
			int num = 11;
			System.Action action = default;
			List<GuideIndexEntry> list2 = default;
			Comparison<GuideIndexEntry> comparison = default;
			List<GuideIndexEntry> list = default;
			GuideTriggerBase guideTriggerBase = default;
			GuideIndexEntry guideIndexEntry = default;
			int num2 = default;
			GuideIndexEntry guideIndexEntry2 = default;
			IReadOnlyList<GuideIndexEntry> readOnlyList = default;
			while (true)
			{
				List<GuideIndexEntry> list3;
				Comparison<GuideIndexEntry> comparison2;
				switch (num)
				{
				case 17:
					action();
					goto case 16;
				case 13:
					list2.Sort(comparison);
					if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						continue;
					}
					break;
				case 5:
					guideTriggerBase = ((GuideIndexEntry)(guideIndexEntry)).GetTrigger((EGuideTriggerType)((int)type));
					if (guideTriggerBase != null)
					{
						num = 3;
						continue;
					}
					goto case 16;
				case 6:
					Log.Info((string)(ZString.Format((string)("[新手引导] 初筛命中候选 {0} 条，最高优先级 guideId:{1} priority:{2}"), (list.Count), (list[0].GuideId), (list[0].Priority))));
					break;
				case 18:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01cf;
				case 10:
					list.Add(guideIndexEntry2);
					goto IL_02b9;
				default:
					list = new List<GuideIndexEntry>();
					num = ((type == (EGuideTriggerType)ExprUtility.Add((2018297415), (-2018297411))) ? 19 : 8);
					continue;
				case 1:
					guideIndexEntry = readOnlyList[num2];
					if (guideIndexEntry != null)
					{
						num = 5;
						continue;
					}
					goto case 16;
				case 0:
					if (!ctx.Consumed)
					{
						num = 9;
						continue;
					}
					goto case 16;
				case 9:
					if (!ctx.ForceTrigger)
					{
						num = 15;
						continue;
					}
					goto IL_0111;
				case 19:
					guideIndexEntry2 = ((GuideTriggerScheduler)(this)).GetEntryDirect((args.GuideId), (TriggerContext)(ctx));
					if (guideIndexEntry2 != null)
					{
						num = 10;
						continue;
					}
					goto IL_02b9;
				case 14:
					list3 = list2;
					comparison2 = (<>c.<>9__9_0 = (GuideIndexEntry a, GuideIndexEntry b) => b.Priority.CompareTo(a.Priority));
					goto IL_039a;
				case 4:
					list.Add(guideIndexEntry);
					goto case 16;
				case 3:
					if (GuideTriggerScheduler.IsMatch((EGuideTriggerType)((int)type), (GuideTriggerBase)(guideTriggerBase), in *(GuideTriggerArgs*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref args))))
					{
						num = 12;
						continue;
					}
					goto case 16;
				case 20:
					num = ((num2 >= readOnlyList.Count) ? 7 : 1);
					continue;
				case 7:
					list3 = list;
					comparison2 = <>c.<>9__9_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list2 = list3;
						num = 14;
						continue;
					}
					goto IL_039a;
				case 15:
					if (ctx.ForceCallComplete)
					{
						goto IL_0111;
					}
					goto case 16;
				case 16:
					num = 18;
					continue;
				case 2:
				{
					Log.Info((string)(ZString.Format((string)("[新手引导] 触发已完成引导(不重跑)，强制调用完成回调 guideId:{0}"), (guideIndexEntry.GuideId))));
					ctx.Consumed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					System.Action completeCallback = ctx.CompleteCallback;
					if (completeCallback == null)
					{
						action = completeCallback;
						num = 16;
					}
					else
					{
						action = completeCallback;
						num = 17;
					}
					continue;
				}
				case 8:
					readOnlyList = ((GuideIndexSource)(_source)).GetAllEntries();
					num2 = 0;
					goto IL_01cf;
				case 12:
					{
						if (!((GuideTriggerScheduler)(this)).IsGuideCompleted((guideIndexEntry.GuideId)))
						{
							num = 4;
							continue;
						}
						if (ctx != null)
						{
							num = 0;
							continue;
						}
						goto case 16;
					}
					IL_02b9:
					return list;
					IL_039a:
					comparison = comparison2;
					list2 = list3;
					num = 13;
					continue;
					IL_01cf:
					num = 20;
					continue;
					IL_0111:
					num = 2;
					continue;
				}
				break;
			}
			return list;
		}

		private GuideIndexEntry GetEntryDirect(int guideId, TriggerContext ctx)
		{
			int num = 7;
			GuideIndexEntry guideIndexEntry = default;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (((GuideTriggerScheduler)(this)).IsGuideCompleted((guideIndexEntry.GuideId)))
					{
						num = 5;
						continue;
					}
					break;
				case 1:
				{
					ctx.Consumed = (byte)(1) != 0;
					System.Action completeCallback = ctx.CompleteCallback;
					if (completeCallback == null)
					{
						action = completeCallback;
						num = 8;
					}
					else
					{
						action = completeCallback;
						num = 0;
					}
					continue;
				}
				default:
					guideIndexEntry = ((GuideIndexSource)(_source)).GetEntry((guideId));
					num = ((guideIndexEntry == null) ? 3 : 9);
					continue;
				case 4:
					if (ctx.ForceCallComplete)
					{
						goto IL_00b9;
					}
					goto case 8;
				case 5:
					if (GuideTriggerScheduler.CanReplayOnGuideNotify((guideIndexEntry.GuideId)))
					{
						break;
					}
					if (ctx != null)
					{
						num = 6;
						continue;
					}
					goto case 8;
				case 2:
					if (!ctx.ForceTrigger)
					{
						num = 4;
						continue;
					}
					goto IL_00b9;
				case 8:
					return null;
				case 6:
					if (!ctx.Consumed)
					{
						num = 2;
						continue;
					}
					goto case 8;
				case 0:
					action();
					goto case 8;
				case 3:
					{
						Log.Warning((string)(ZString.Format((string)("[新手引导] 指定触发：引导不在表中 guideId:{0}"), (guideId))));
						return null;
					}
					IL_00b9:
					num = 1;
					continue;
				}
				break;
			}
			return guideIndexEntry;
		}

		private static bool IsMatch(EGuideTriggerType type, GuideTriggerBase configured, in GuideTriggerArgs fired)
		{
			int num = 19;
			UICloseTweenFinishedTrigger uICloseTweenFinishedTrigger = default;
			GuideFinishedTrigger guideFinishedTrigger = default;
			StoryFinishedTrigger storyFinishedTrigger = default;
			UIOpenTweenFinishedTrigger uIOpenTweenFinishedTrigger = default;
			FunctionUnlockTrigger functionUnlockTrigger = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					if (((UICloseTweenFinishedTrigger)(uICloseTweenFinishedTrigger)).PanelOrViewName == fired.PanelOrViewName)
					{
						num = 15;
						break;
					}
					goto IL_01fa;
				case 17:
					guideFinishedTrigger = configured as GuideFinishedTrigger;
					num = ((guideFinishedTrigger == null) ? 18 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 7:
					return ((StoryFinishedTrigger)(storyFinishedTrigger)).StoryId == fired.StoryId;
				case 8:
					storyFinishedTrigger = configured as StoryFinishedTrigger;
					num = ((storyFinishedTrigger != null) ? 7 : 12);
					break;
				case 3:
					num = ((fired.eSystemType == null) ? 5 : 0);
					break;
				case 2:
					return ((GuideFinishedTrigger)(guideFinishedTrigger)).GuideId == fired.GuideId;
				case 11:
					uICloseTweenFinishedTrigger = configured as UICloseTweenFinishedTrigger;
					if (uICloseTweenFinishedTrigger != null)
					{
						num = 20;
						break;
					}
					goto IL_01fa;
				default:
					num = (type - (1)) switch
					{
						EGuideTriggerType.StoryFinished => 4, 
						EGuideTriggerType.GuideNotify => 11, 
						EGuideTriggerType.None => 8, 
						EGuideTriggerType.UIOpenTweenFinished => 17, 
						EGuideTriggerType.UICloseTweenFinished => 1, 
						_ => 6, 
					};
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return ((UIOpenTweenFinishedTrigger)(uIOpenTweenFinishedTrigger)).UIPkgName == fired.UIPkgName;
				case 4:
					uIOpenTweenFinishedTrigger = configured as UIOpenTweenFinishedTrigger;
					if (uIOpenTweenFinishedTrigger != null)
					{
						num = 10;
						break;
					}
					goto IL_01c2;
				case 0:
					return fired.eSystemType.Contains(((FunctionUnlockTrigger)(functionUnlockTrigger)).FunctionType);
				case 16:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)(0) != 0;
				case 10:
					if (((UIOpenTweenFinishedTrigger)(uIOpenTweenFinishedTrigger)).PanelOrViewName == fired.PanelOrViewName)
					{
						num = 9;
						break;
					}
					goto IL_01c2;
				case 15:
					return ((UICloseTweenFinishedTrigger)(uICloseTweenFinishedTrigger)).UIPkgName == fired.UIPkgName;
				case 1:
					functionUnlockTrigger = configured as FunctionUnlockTrigger;
					num = ((functionUnlockTrigger != null) ? 3 : 14);
					break;
				case 13:
					return (byte)(0) != 0;
				case 6:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_01fa:
					num = 13;
					break;
					IL_01c2:
					num = 16;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<SaveFirstLockStoryModeFlag>d__12))]
		public unsafe static ETTask<bool> SaveFirstLockStoryModeFlag(int guideId, int stepId = 1, bool isComplete = true)
		{
			<SaveFirstLockStoryModeFlag>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.guideId = guideId;
			obj.stepId = stepId;
			obj.isComplete = isComplete;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideTriggerScheduler.<SaveFirstLockStoryModeFlag>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void MarkLocalCompleted(int guideId)
		{
			((HashSet<int>)(_localCompleted)).Add((guideId));
		}

		public void ClearLocalCompleted(int guideId)
		{
			((HashSet<int>)(_localCompleted)).Remove((guideId));
		}

		public void ClearAllCompletedCache()
		{
			((HashSet<int>)(_localCompleted)).Count;
			((HashSet<int>)(_localCompleted)).Clear();
		}

		public bool IsGuideCompleted(int guideId)
		{
			int num = 5;
			NewbieGuideComponent newbieGuideComponent = default;
			object obj2 = default;
			Scene scene2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					return ((NewbieGuideComponent)(newbieGuideComponent)).GetNewbieGuideComplete((guideId));
				default:
					num = (((HashSet<int>)(_localCompleted)).Contains((guideId)) ? 1 : 6);
					break;
				case 7:
					obj = null;
					goto IL_00c4;
				case 3:
					newbieGuideComponent = (NewbieGuideComponent)obj2;
					num = ((newbieGuideComponent != null) ? 2 : 0);
					break;
				case 1:
					return (byte)(1) != 0;
				case 4:
					obj = ((Entity)(scene2)).GetComponent<NewbieGuideComponent>();
					goto IL_00c4;
				case 6:
				{
					Scene scene = SceneUtil.FirstClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 7;
					}
					else
					{
						scene2 = scene;
						num = 4;
					}
					break;
				}
				case 0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00c4:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		public static bool CanReplayOnGuideNotify(int guideId)
		{
			int num = 1;
			List<int> list = default;
			Tables tables = default;
			object obj2 = default;
			TbGuideCONST tbGuideCONST = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					return list.Contains(guideId);
				default:
				{
					Tables tables2 = CfgManager.tables;
					if (tables2 == null)
					{
						tables = tables2;
						num = 0;
					}
					else
					{
						tables = tables2;
						num = 3;
					}
					break;
				}
				case 2:
					obj = null;
					goto IL_00bc;
				case 0:
					obj = null;
					goto IL_00bc;
				case 5:
					list = (List<int>)obj2;
					num = ((list == null) ? 4 : 7);
					break;
				case 3:
				{
					TbGuideCONST tbGuideCONST2 = ((Tables)(tables)).TbGuideCONST;
					if (tbGuideCONST2 == null)
					{
						tbGuideCONST = tbGuideCONST2;
						num = 2;
					}
					else
					{
						tbGuideCONST = tbGuideCONST2;
						num = 6;
					}
					break;
				}
				case 6:
					obj = ((TbGuideCONST)(tbGuideCONST)).NeedReplayGuideIdList;
					goto IL_00bc;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_00bc:
					obj2 = obj;
					num = 5;
					break;
				}
			}
		}

		public void Reset()
		{
			((HashSet<int>)(_localCompleted)).Clear();
		}

		public void BumpResetVersion()
		{
			int num = ((GuideTriggerScheduler)(this)).ResetVersion;
			((GuideTriggerScheduler)(this)).ResetVersion = (num + (1));
		}
	}
}
