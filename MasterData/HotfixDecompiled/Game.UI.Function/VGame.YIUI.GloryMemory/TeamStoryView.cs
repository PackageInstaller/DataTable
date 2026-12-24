namespace VGame.YIUI.GloryMemory
{
	public sealed class TeamStoryView : TeamStoryViewBase, IYIUIOpen<int>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClaimAndOpenChapterAsync>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamStoryView <>4__this;

			public GloryMemoryChapterProgressData chapterProgress;

			private GloryMemoryNetworkComponent <networkComp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamStoryView teamStoryView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 10);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00de;
						default:
							num2 = ((num != (1)) ? 9 : 8);
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0325;
						case 12:
							if ((UnityEngine.Object)(teamStoryView.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 5;
							continue;
						case 9:
							<networkComp>5__2 = ((GloryMemoryComponent)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp())).NetworkComp();
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(<networkComp>5__2)).RequestGloryMemoryChapterClaim((teamStoryView._teamId), (chapterProgress.ChapterId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00de;
						case 3:
						{
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((31903033));
							UIHelper.ShowTips((string)("请求背景故事数据失败"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							break;
						}
						case 2:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 12 : 3);
							continue;
						case 6:
						{
							((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).RemoveSysList((ExprUtility.Add((2138361805), (-2138361779))), (IList<int>)(new List<int> { chapterProgress.ChapterId }));
							Scene clientScene = YIUIComponent.ClientScene;
							List<ZoneCultivateRedPointClearItem> list = new List<ZoneCultivateRedPointClearItem>();
							ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = new ZoneCultivateRedPointClearItem();
							((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedPointId = (26);
							((RepeatedField<int>)(((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedSysList)).Add((chapterProgress.ChapterId));
							list.Add(zoneCultivateRedPointClearItem);
							((ETTask<ZoneCultivateRedPointClearResp>)(RedPointNetworkUtil.RequestCultivateRedPointClear((Scene)(clientScene), (IList<ZoneCultivateRedPointClearItem>)(list)))).Coroutine();
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(<networkComp>5__2)).RequestGloryMemoryBackgroundStory((teamStoryView._teamId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0325;
						}
						case 4:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 6 : 11);
							continue;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
						{
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((ExprUtility.Add((-329342795), (865511661))));
							UIHelper.ShowTips((string)("领取章节失败"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 5:
							{
								teamStoryView._chapterProgressList = ((GloryMemoryComponent)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp())).GetChapterProgressDataListById((teamStoryView._teamId));
								((TeamStoryView)(teamStoryView)).SetChapterTabTitles();
								((TeamStoryView)(teamStoryView)).OpenStoryChapter((chapterProgress.ChapterId));
								break;
							}
							IL_00de:
							num2 = 4;
							continue;
							IL_0325:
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
					<networkComp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<networkComp>5__2 = null;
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
		private struct <OnOpen>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamStoryView <>4__this;

			public int teamId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamStoryView teamStoryView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((TeamStoryView)(teamStoryView)).SetData((teamId));
							((VGameToggleGroup)(((TeamStoryViewBase)(teamStoryView)).u_ComTabGroupVGameToggleGroup)).SetSelectedIndex((0));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0116;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0116:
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

		private int _teamId;

		private CTeamsNameConf _teamNameConf;

		private List<GloryMemoryChapterProgressData> _chapterProgressList;

		protected override void Initialize()
		{
			((Item_TeamStoryChapterTab)(((TeamStoryViewBase)(this)).u_UIItem_TeamStoryChapterTab)).SetData((string)("队伍组合"), (GloryMemoryChapterProgressData)(null));
			((VGameToggleGroup)(((TeamStoryViewBase)(this)).u_ComTabGroupVGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnTabIndexChanged)));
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

		[AsyncStateMachine(typeof(<OnOpen>d__8))]
		public unsafe ETTask<bool> OnOpen(int teamId)
		{
			<OnOpen>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.teamId = teamId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCloseAction()
		{
			((BaseView)(this)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void SetData(int teamId)
		{
			int num = 0;
			CTeamsNameConf cTeamsNameConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					_teamId = teamId;
					cTeamsNameConf = ((TBTeamsNameConf)(((Tables)(CfgManager.tables)).TBTeamsNameConf)).GetOrDefault((cfg.TeamName.TeamID)(teamId));
					num = ((cTeamsNameConf == null) ? 1 : 2);
					break;
				case 1:
					Log.LogError((string)("[GloryMemory][UI] 背景故事队伍配置不存在: teamId={0}"), (teamId));
					return;
				case 2:
					_teamNameConf = cTeamsNameConf;
					((TeamStoryView)(this)).OpenTeamMembers();
					return;
				}
			}
		}

		private void SetChapterTabTitles()
		{
			int num = 4;
			GloryMemoryChapterProgressData gloryMemoryChapterProgressData = default;
			int num2 = default;
			CGloryMemoryStory cGloryMemoryStory = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogError((string)("[GloryMemory][UI] 背景故事章节配置不存在: chapterId={0}"), (gloryMemoryChapterProgressData.ChapterId));
					goto IL_00c8;
				case 1:
					num2 += 1;
					goto IL_0068;
				default:
					if (_chapterProgressList != null)
					{
						num = 5;
						break;
					}
					return;
				case 3:
					gloryMemoryChapterProgressData = _chapterProgressList[num2];
					cGloryMemoryStory = ((TbGloryMemoryStory)(((Tables)(CfgManager.tables)).TbGloryMemoryStory)).GetOrDefault((gloryMemoryChapterProgressData.ChapterId));
					num = ((cGloryMemoryStory == null) ? 2 : 0);
					break;
				case 6:
					if (num2 < num3)
					{
						num = 3;
						break;
					}
					return;
				case 5:
					num3 = Math.Min(_chapterProgressList.Count, ExprUtility.Subtract((((TeamStoryViewBase)(this)).Item_TeamStoryChapterTabList.Count), (ExprUtility.Xor((-2097817526), (-2097817525)))));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0068;
				case 0:
					{
						((Item_TeamStoryChapterTab)(((TeamStoryViewBase)(this)).Item_TeamStoryChapterTabList[ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))))])).SetData((string)(((CGloryMemoryStory)(cGloryMemoryStory)).Title), (GloryMemoryChapterProgressData)(gloryMemoryChapterProgressData));
						goto IL_00c8;
					}
					IL_0068:
					num = 6;
					break;
					IL_00c8:
					num = 1;
					break;
				}
			}
		}

		private void OnTabIndexChanged(int index)
		{
			int num = ((index == 0) ? 0 : 3);
			GloryMemoryChapterProgressData gloryMemoryChapterProgressData = default;
			while (true)
			{
				switch (num)
				{
				default:
					((TeamStoryView)(this)).OpenTeamMembers();
					return;
				case 1:
					num = ((gloryMemoryChapterProgressData.State != (ZoneGloryMemoryChapterProgressMsg.Types.ChapterState)ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 2);
					break;
				case 5:
					((TeamStoryView)(this)).OpenStoryChapter((gloryMemoryChapterProgressData.ChapterId));
					return;
				case 3:
					gloryMemoryChapterProgressData = _chapterProgressList[ExprUtility.Subtract((index), (1))];
					num = (((GloryMemoryChapterProgressData)(gloryMemoryChapterProgressData)).IsUnlocked ? 5 : 1);
					break;
				case 2:
					((ETTask)(((TeamStoryView)(this)).ClaimAndOpenChapterAsync((GloryMemoryChapterProgressData)(gloryMemoryChapterProgressData)))).Coroutine();
					return;
				case 4:
					((TeamStoryView)(this)).OpenUnlockConditions((GloryMemoryChapterProgressData)(gloryMemoryChapterProgressData));
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<ClaimAndOpenChapterAsync>d__13))]
		private unsafe ETTask ClaimAndOpenChapterAsync(GloryMemoryChapterProgressData chapterProgress)
		{
			<ClaimAndOpenChapterAsync>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.chapterProgress = chapterProgress;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OpenTeamMembers()
		{
			((UIBase)(((TeamStoryViewBase)(this)).u_UIGroup_TeamMembers)).SetActive((((byte)(1))) != 0);
			((UIBase)(((TeamStoryViewBase)(this)).u_UIGroup_TeamStoryChapter)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((UIBase)(((TeamStoryViewBase)(this)).u_UIGroup_UnlockConditions)).SetActive((((byte)(0))) != 0);
			((Group_TeamMembers)(((TeamStoryViewBase)(this)).u_UIGroup_TeamMembers)).SetData((CTeamsNameConf)(_teamNameConf));
		}

		private void OpenStoryChapter(int chapterId)
		{
			((UIBase)(((TeamStoryViewBase)(this)).u_UIGroup_TeamMembers)).SetActive((((byte)(0))) != 0);
			((UIBase)(((TeamStoryViewBase)(this)).u_UIGroup_TeamStoryChapter)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((UIBase)(((TeamStoryViewBase)(this)).u_UIGroup_UnlockConditions)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Group_TeamStoryChapter)(((TeamStoryViewBase)(this)).u_UIGroup_TeamStoryChapter)).SetData((chapterId));
		}

		private void OpenUnlockConditions(GloryMemoryChapterProgressData chapterProgress)
		{
			((UIBase)(((TeamStoryViewBase)(this)).u_UIGroup_TeamMembers)).SetActive((((byte)(0))) != 0);
			((UIBase)(((TeamStoryViewBase)(this)).u_UIGroup_TeamStoryChapter)).SetActive((((byte)(0))) != 0);
			((UIBase)(((TeamStoryViewBase)(this)).u_UIGroup_UnlockConditions)).SetActive((((byte)(1))) != 0);
			((Group_UnlockConditions)(((TeamStoryViewBase)(this)).u_UIGroup_UnlockConditions)).SetData((GloryMemoryChapterProgressData)(chapterProgress));
		}
	}
}
