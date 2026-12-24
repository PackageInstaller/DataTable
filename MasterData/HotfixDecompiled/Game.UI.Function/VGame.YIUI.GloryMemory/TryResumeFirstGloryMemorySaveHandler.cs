namespace VGame.YIUI.GloryMemory
{
	[Event(SceneType.Client)]
	public class TryResumeFirstGloryMemorySaveHandler : AAsyncEvent<Evt_TryResumeFirstGloryMemorySave>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<GloryMemorySlotDetailData> <>9__0_0;

			internal bool <Run>b__0_0(GloryMemorySlotDetailData s)
			{
				return s.IsTempSlot;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public bool switched;

			public Scene scene;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ReturnToLobbyAfterResumeSaveAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private <>c__DisplayClass1_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 7 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(SwitchToLobbyAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0057;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 4 : 1);
							continue;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d9;
						case 1:
							<>8__1 = new <>c__DisplayClass1_0();
							<>8__1.scene = SceneUtil.FirstClientScene();
							<>8__1.switched = (byte)(0) != 0;
							eTTask = ((ETTask)(SystemStoryUtil.PlayLobbyStory((string)("CommonLoadingPanel"), (Func<ETTask>)(new Func<ETTask>(SwitchToLobbyAsync)), (LobbyDisplayRequest)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00d9;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0057;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d9:
							num2 = 0;
							continue;
							IL_0057:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				[AsyncStateMachine(typeof(<>c__DisplayClass1_0.<<ReturnToLobbyAfterResumeSaveAsync>g__SwitchToLobbyAsync|0>d))]
				unsafe ETTask SwitchToLobbyAsync()
				{
					<>c__DisplayClass1_0.<<ReturnToLobbyAfterResumeSaveAsync>g__SwitchToLobbyAsync|0>d obj = default;
					obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
					obj.<>4__this = this;
					obj.<>1__state = -1;
					((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
					return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
				}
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
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_TryResumeFirstGloryMemorySave evt;

			private int <teamId>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 8 : 3);
					GloryMemoryComponent gloryMemoryComponent = default;
					List<GloryMemorySlotDetailData> list2 = default;
					Predicate<GloryMemorySlotDetailData> match = default;
					ETTask<GloryMemoryTeamDetailData> eTTask2 = default;
					ETTask eTTask = default;
					GloryMemoryTeamDetailData gloryMemoryTeamDetailData = default;
					object obj = default;
					while (true)
					{
						List<GloryMemorySlotDetailData> list;
						Predicate<GloryMemorySlotDetailData> predicate;
						switch (num2)
						{
						case 5:
							if (!((GloryMemoryComponent)(gloryMemoryComponent)).HasUnsaveTeam())
							{
								break;
							}
							num2 = 7;
							continue;
						case 9:
							if (list2.Exists(match))
							{
								num2 = 4;
								continue;
							}
							goto IL_00b6;
						case 8:
							eTTask2 = (ETTask<GloryMemoryTeamDetailData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02eb;
						case 4:
						{
							Scene scene = this.scene;
							PanelOpenOptions panelOpenOptions = new PanelOpenOptions
							{
								PanelName = "GloryMemoryPanel"
							};
							object[] array = new object[2];
							array[0] = (EOpenGloryMode)ExprUtility.Xor((-2097817526), (-2097817525));
							array[1] = new GloryMemoryOpenExtraParam
							{
								TeamId = <teamId>5__2,
								Callback = ReturnToLobbyAfterResumeSaveAsync
							};
							panelOpenOptions.Parameters = array;
							panelOpenOptions.SkipEnterStory = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							PanelOpenOptions panelOpenOptions2 = panelOpenOptions;
							TraceRt.ViewEnter((ExprUtility.Add((2121778503), (-1893568579))));
							ETTask eTTask3 = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(scene), (panelOpenOptions2), (string)(""));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00de;
						}
						case 11:
							gloryMemoryTeamDetailData = ((ETTask<GloryMemoryTeamDetailData>)(eTTask2)).GetResult();
							obj = gloryMemoryTeamDetailData?.SlotList;
							num2 = 10;
							continue;
						case 13:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 2:
							list = gloryMemoryTeamDetailData.SlotList;
							predicate = <>c.<>9__0_0;
							if (predicate == null)
							{
								match = predicate;
								list2 = list;
								num2 = 0;
								continue;
							}
							goto IL_0420;
						case 6:
							Log.LogWarning((string)("[GloryMemory] 首张暂存槽校验失败，回落正常进厅: teamId={0}"), (<teamId>5__2));
							break;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 14 : 12);
							continue;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00de;
						case 0:
							list = list2;
							predicate = (<>c.<>9__0_0 = (GloryMemorySlotDetailData s) => s.IsTempSlot);
							goto IL_0420;
						case 10:
							if (obj != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_00b6;
						case 12:
							gloryMemoryComponent = ((Entity)(this.scene)).GloryMemoryComp();
							if (((GloryMemoryComponent)(gloryMemoryComponent)).IsFirstGloryMemory())
							{
								num2 = 5;
								continue;
							}
							break;
						case 7:
							<teamId>5__2 = gloryMemoryComponent.UnsaveTeamIdList[0];
							eTTask2 = ((ETTask<GloryMemoryTeamDetailData>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(gloryMemoryComponent)).NetworkComp())).RequestAndConvertGloryMemoryTeamDetail((<teamId>5__2)))).GetAwaiter();
							if (!((ETTask<GloryMemoryTeamDetailData>)(eTTask2)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_02eb;
						case 15:
							{
								((ETTask)(eTTask)).GetResult();
								evt.Result.Handled = (byte)(1) != 0;
								break;
							}
							IL_00b6:
							num2 = 6;
							continue;
							IL_02eb:
							num2 = 11;
							continue;
							IL_00de:
							num2 = 15;
							continue;
							IL_0420:
							match = predicate;
							list2 = list;
							num2 = 9;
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_TryResumeFirstGloryMemorySave evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ReturnToLobbyAfterResumeSaveAsync>d__1))]
		private unsafe static ETTask ReturnToLobbyAfterResumeSaveAsync()
		{
			<ReturnToLobbyAfterResumeSaveAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
