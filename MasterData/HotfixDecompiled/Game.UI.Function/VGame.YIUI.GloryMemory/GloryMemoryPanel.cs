namespace VGame.YIUI.GloryMemory
{
	[PanelEvent]
	public sealed class GloryMemoryPanel : GloryMemoryPanelBase, IYIUIOpen<EOpenGloryMode>, IYIUIOpen, IYIUIOpen<EOpenGloryMode, GloryMemoryOpenExtraParam>, IYIUIBack
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0049;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0049:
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
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public EOpenGloryMode openMode;

			public GloryMemoryOpenExtraParam extraParam;

			public GloryMemoryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GloryMemoryPanel gloryMemoryPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						1 => 15, 
						2 => 14, 
						0 => 22, 
						_ => 5, 
					};
					YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent3 = default;
					ETTask<bool> eTTask = default;
					object obj3 = default;
					int num4 = default;
					GloryMemoryOpenExtraParam gloryMemoryOpenExtraParam4 = default;
					bool flag2 = default;
					object obj4 = default;
					int num6 = default;
					int num7 = default;
					GloryMemoryOpenExtraParam gloryMemoryOpenExtraParam = default;
					YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent = default;
					object openCallback = default;
					while (true)
					{
						YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent2;
						object obj;
						object obj2;
						int num3;
						int num5;
						switch (num2)
						{
						case 3:
							yIUI_GloryMemoryComponent2 = yIUI_GloryMemoryComponent3;
							obj = null;
							goto IL_04e1;
						case 7:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							obj2 = obj3;
							num3 = num4;
							num5 = gloryMemoryOpenExtraParam4.TeamId;
							goto IL_04af;
						case 22:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_047f;
						case 11:
							((GloryMemoryPanel)(gloryMemoryPanel)).ApplyMainBgColor();
							goto IL_0170;
						case 9:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							if (flag2)
							{
								num2 = 18;
								continue;
							}
							goto IL_03a3;
						case 18:
							((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryGloryMemoryLobbyGuide();
							goto IL_03a3;
						case 0:
							eTTask = ((ETTask<bool>)(((GloryMemoryPanel)(gloryMemoryPanel)).OpenFromSlotDetailAsync((GloryMemoryOpenExtraParam)(extraParam)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_017c;
						default:
						{
							EOpenGloryMode eOpenGloryMode = openMode;
							GloryMemoryOpenExtraParam gloryMemoryOpenExtraParam3 = extraParam;
							if (gloryMemoryOpenExtraParam3 == null)
							{
								gloryMemoryOpenExtraParam4 = gloryMemoryOpenExtraParam3;
								num4 = (int)eOpenGloryMode;
								obj3 = "GloryMemoryPanel OnOpen: mode={0}, teamId={1}";
								num2 = 10;
							}
							else
							{
								gloryMemoryOpenExtraParam4 = gloryMemoryOpenExtraParam3;
								num4 = (int)eOpenGloryMode;
								obj3 = "GloryMemoryPanel OnOpen: mode={0}, teamId={1}";
								num2 = 8;
							}
							continue;
						}
						case 15:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0164;
						case 14:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_017c;
						case 1:
						{
							Log.LogInfo((string)(obj4), (EOpenGloryMode)(num6), (num7));
							((GloryMemoryPanel)(gloryMemoryPanel))._uiComp.OpenMode = openMode;
							YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent4 = ((GloryMemoryPanel)(gloryMemoryPanel))._uiComp;
							GloryMemoryOpenExtraParam gloryMemoryOpenExtraParam2 = extraParam;
							if (gloryMemoryOpenExtraParam2 == null)
							{
								gloryMemoryOpenExtraParam = gloryMemoryOpenExtraParam2;
								yIUI_GloryMemoryComponent3 = yIUI_GloryMemoryComponent4;
								num2 = 3;
							}
							else
							{
								gloryMemoryOpenExtraParam = gloryMemoryOpenExtraParam2;
								yIUI_GloryMemoryComponent3 = yIUI_GloryMemoryComponent4;
								num2 = 4;
							}
							continue;
						}
						case 16:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							goto IL_03a3;
						case 10:
							obj2 = obj3;
							num3 = num4;
							num5 = -1;
							goto IL_04af;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 20:
							Log.LogError((string)("[GloryMemory][UI] 不支持的打开模式: {0}"), (EOpenGloryMode)((int)openMode));
							flag = (byte)(0) != 0;
							break;
						case 17:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 19:
							eTTask = ((ETTask<bool>)(((GloryMemoryPanel)(gloryMemoryPanel)).OpenFromSettleAsync((GloryMemoryOpenExtraParam)(extraParam)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_0164;
						case 4:
							yIUI_GloryMemoryComponent2 = yIUI_GloryMemoryComponent3;
							obj = gloryMemoryOpenExtraParam.Callback;
							goto IL_04e1;
						case 21:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							goto IL_03a3;
						case 13:
							eTTask = ((ETTask<bool>)(((GloryMemoryPanel)(gloryMemoryPanel)).OpenFromLobbyAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_047f;
						case 12:
							yIUI_GloryMemoryComponent.OpenCallback = (Func<ETTask>)openCallback;
							((GloryMemoryPanel)(gloryMemoryPanel)).SetBackButtonVisible((((byte)(1))) != 0);
							num2 = openMode switch
							{
								EOpenGloryMode.Lobby => 13, 
								EOpenGloryMode.Settle => 19, 
								EOpenGloryMode.SlotDetail => 0, 
								_ => 20, 
							};
							continue;
						case 2:
							{
								flag = flag2;
								break;
							}
							IL_0170:
							num2 = 2;
							continue;
							IL_047f:
							num2 = 9;
							continue;
							IL_0164:
							num2 = 21;
							continue;
							IL_04af:
							num7 = num5;
							num6 = num3;
							obj4 = obj2;
							num2 = 1;
							continue;
							IL_017c:
							num2 = 16;
							continue;
							IL_03a3:
							if (flag2)
							{
								num2 = 11;
								continue;
							}
							goto IL_0170;
							IL_04e1:
							openCallback = obj;
							yIUI_GloryMemoryComponent = yIUI_GloryMemoryComponent2;
							num2 = 12;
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
		private struct <OnOpenTween>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GloryMemoryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GloryMemoryPanel gloryMemoryPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(((GloryMemoryPanel)(gloryMemoryPanel)).<>n__0())).Coroutine();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((440), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00bf;
						default:
							if (((GloryMemoryPanel)(gloryMemoryPanel))._uiComp.OpenMode == (EOpenGloryMode)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 2;
								continue;
							}
							goto IL_010a;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bf;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30131), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							goto IL_010a;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00bf:
							num2 = 3;
							continue;
							IL_010a:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenFromLobbyAsync>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GloryMemoryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GloryMemoryPanel gloryMemoryPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 13 : 1);
					int num4 = default;
					ETTask eTTask2 = default;
					ETTask<TeamBriefView> eTTask = default;
					YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent2 = default;
					int num3 = default;
					YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent3 = default;
					int currentTeamId = default;
					while (true)
					{
						YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent4;
						int num5;
						switch (num2)
						{
						case 2:
							num4 = ((GloryMemoryComponent)(((GloryMemoryPanel)(gloryMemoryPanel))._gloryMemoryComp)).GetFirstUnsaveTeamId();
							num2 = ((num4 != 0) ? 9 : 4);
							continue;
						case 16:
							Log.LogError((string)("GloryMemoryPanel OpenFromLobby: TeamBriefList is empty"));
							flag = (byte)(0) != 0;
							break;
						case 1:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c5;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 8 : 15);
							continue;
						case 12:
							yIUI_GloryMemoryComponent4 = yIUI_GloryMemoryComponent2;
							num5 = num3;
							goto IL_03be;
						case 11:
							if (((GloryMemoryPanel)(gloryMemoryPanel))._gloryMemoryComp.TeamBriefList.Count == 0)
							{
								goto IL_0396;
							}
							num2 = 2;
							continue;
						case 10:
							yIUI_GloryMemoryComponent4 = yIUI_GloryMemoryComponent2;
							num5 = ((GloryMemoryPanel)(gloryMemoryPanel))._gloryMemoryComp.TeamBriefList[0].TeamId;
							goto IL_03be;
						case 8:
							if (((GloryMemoryPanel)(gloryMemoryPanel))._gloryMemoryComp.TeamBriefList != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0396;
						case 15:
							eTTask = (ETTask<TeamBriefView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02a8;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 3:
							yIUI_GloryMemoryComponent3.CurrentTeamId = currentTeamId;
							goto IL_029c;
						case 9:
							((GloryMemoryPanel)(gloryMemoryPanel))._uiComp.CurrentTeamId = num4;
							goto IL_029c;
						case 4:
						{
							num3 = 999;
							YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent = ((GloryMemoryPanel)(gloryMemoryPanel))._uiComp;
							if (((GloryMemoryComponent)(((GloryMemoryPanel)(gloryMemoryPanel))._gloryMemoryComp)).GetTeamBriefDataById((num3)) == null)
							{
								yIUI_GloryMemoryComponent2 = yIUI_GloryMemoryComponent;
								num2 = 10;
							}
							else
							{
								yIUI_GloryMemoryComponent2 = yIUI_GloryMemoryComponent;
								num2 = 12;
							}
							continue;
						}
						case 6:
							eTTask2 = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((400), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00c5;
						case 14:
							((ETTask)(eTTask2)).GetResult();
							eTTask = ((ETTask<TeamBriefView>)(((BasePanel)(gloryMemoryPanel)).OpenViewAsync<TeamBriefView, int>((((GloryMemoryPanel)(gloryMemoryPanel))._uiComp.CurrentTeamId)))).GetAwaiter();
							if (!((ETTask<TeamBriefView>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_02a8;
						case 7:
							{
								flag = ((ETTask<TeamBriefView>)(eTTask)).GetResult() != null;
								break;
							}
							IL_029c:
							num2 = 6;
							continue;
							IL_02a8:
							num2 = 7;
							continue;
							IL_0396:
							num2 = 16;
							continue;
							IL_00c5:
							num2 = 14;
							continue;
							IL_03be:
							currentTeamId = num5;
							yIUI_GloryMemoryComponent3 = yIUI_GloryMemoryComponent4;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OpenFromSettleAsync>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GloryMemoryOpenExtraParam extraParam;

			public GloryMemoryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GloryMemoryPanel gloryMemoryPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 16 : 5);
					ETTask<bool> eTTask2 = default;
					ETTask<SlotDetailsView> eTTask = default;
					GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
					while (true)
					{
						switch (num2)
						{
						case 14:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 7:
							Log.LogError((string)("[GloryMemory][UI] Settle 模式缺少额外参数"));
							flag = (byte)(0) != 0;
							break;
						case 13:
							num2 = (((ETTask<bool>)(eTTask2)).GetResult() ? 15 : 11);
							continue;
						case 5:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ed;
						case 15:
							num2 = ((((GloryMemoryComponent)(((GloryMemoryPanel)(gloryMemoryPanel))._gloryMemoryComp)).GetSlotDetailDataByTeamIdAndShowPosition((extraParam.TeamId), (ExprUtility.Add((2018297415), (-2018297411)))) == null) ? 17 : 8);
							continue;
						case 4:
							eTTask = (ETTask<SlotDetailsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f9;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 4);
							continue;
						case 6:
							Log.LogError((string)("[GloryMemory][UI] Settle 模式队伍没有临时槽: teamId={0}"), (extraParam.TeamId));
							flag = (byte)(0) != 0;
							break;
						case 12:
							eTTask2 = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(((GloryMemoryPanel)(gloryMemoryPanel))._gloryMemoryComp)).NetworkComp())).EnsureTeamDetailAsync((extraParam.TeamId), (((byte)(0))) != 0, (0)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_01ed;
						case 9:
							num2 = ((extraParam != null) ? 0 : 7);
							continue;
						case 17:
							Log.LogError((string)("[GloryMemory][UI] Settle 模式临时槽详情不存在: teamId={0}"), (extraParam.TeamId));
							flag = (byte)(0) != 0;
							break;
						case 10:
							num2 = ((!gloryMemoryTeamBriefData.HasTempSlot) ? 6 : 12);
							continue;
						case 11:
							Log.LogError((string)("[GloryMemory][UI] Settle 请求队伍详情数据失败"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 8:
							((GloryMemoryPanel)(gloryMemoryPanel))._uiComp.CurrentTeamId = extraParam.TeamId;
							((GloryMemoryPanel)(gloryMemoryPanel)).SetBackButtonVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryGloryMemorySettlementGuide();
							eTTask = ((ETTask<SlotDetailsView>)(((BasePanel)(gloryMemoryPanel)).OpenViewAsync<SlotDetailsView, int, int, bool>((extraParam.TeamId), (4), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask<SlotDetailsView>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01f9;
						case 0:
							gloryMemoryTeamBriefData = ((GloryMemoryComponent)(((GloryMemoryPanel)(gloryMemoryPanel))._gloryMemoryComp)).GetTeamBriefDataById((extraParam.TeamId));
							num2 = ((gloryMemoryTeamBriefData != null) ? 10 : 3);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							Log.LogError((string)("[GloryMemory][UI] Settle 模式队伍不存在: teamId={0}"), (extraParam.TeamId));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 1:
							{
								flag = ((ETTask<SlotDetailsView>)(eTTask)).GetResult() != null;
								break;
							}
							IL_01ed:
							num2 = 13;
							continue;
							IL_01f9:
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
		private struct <OpenFromSlotDetailAsync>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GloryMemoryOpenExtraParam extraParam;

			public GloryMemoryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GloryMemoryPanel gloryMemoryPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 11 : 9);
					ETTask<bool> eTTask2 = default;
					ETTask<SlotDetailsView> eTTask = default;
					GloryMemorySlotDetailData gloryMemorySlotDetailData = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
							num2 = ((extraParam != null) ? 3 : 4);
							continue;
						case 10:
							Log.LogError((string)("[GloryMemory][UI] SlotDetail 模式槽位不存在: teamId={0}, slotId={1}"), (extraParam.TeamId), (extraParam.SlotId));
							flag = (byte)(0) != 0;
							break;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							eTTask = (ETTask<SlotDetailsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0350;
						case 12:
							Log.LogError((string)("[GloryMemory][UI] SlotDetail 请求队伍详情数据失败"));
							flag = (byte)(0) != 0;
							break;
						case 2:
							((GloryMemoryPanel)(gloryMemoryPanel))._uiComp.CurrentTeamId = extraParam.TeamId;
							((GloryMemoryPanel)(gloryMemoryPanel))._uiComp.CurrentSlotId = gloryMemorySlotDetailData.ShowPosition;
							eTTask = ((ETTask<SlotDetailsView>)(((BasePanel)(gloryMemoryPanel)).OpenViewAsync<SlotDetailsView, int, int, bool>((extraParam.TeamId), (gloryMemorySlotDetailData.ShowPosition), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<SlotDetailsView>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0350;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 13 : 8);
							continue;
						case 3:
							eTTask2 = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(((GloryMemoryPanel)(gloryMemoryPanel))._gloryMemoryComp)).NetworkComp())).EnsureTeamDetailAsync((extraParam.TeamId), ((extraParam.FillVtuberChallengeFeature ? ((byte)1) : ((byte)0))) != 0, (extraParam.VtuberIpId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00b7;
						case 9:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b7;
						case 4:
							Log.LogError((string)("[GloryMemory][UI] SlotDetail 模式缺少额外参数"));
							flag = (byte)(0) != 0;
							break;
						case 6:
							num2 = (((ETTask<bool>)(eTTask2)).GetResult() ? 1 : 12);
							continue;
						case 1:
							gloryMemorySlotDetailData = ((GloryMemoryComponent)(((GloryMemoryPanel)(gloryMemoryPanel))._gloryMemoryComp)).GetSlotDetailDataByTeamIdAndThirdKey((extraParam.TeamId), (extraParam.SlotId));
							num2 = ((gloryMemorySlotDetailData != null) ? 2 : 10);
							continue;
						case 5:
							{
								flag = ((ETTask<SlotDetailsView>)(eTTask)).GetResult() != null;
								break;
							}
							IL_0350:
							num2 = 5;
							continue;
							IL_00b7:
							num2 = 6;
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
		private struct <RequestNetworkAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GloryMemoryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GloryMemoryPanel gloryMemoryPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 5);
					ETTask<bool> eTTask = default;
					RedPointComponent redPointComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 7);
							continue;
						case 7:
							Log.LogError((string)("请求荣耀回忆数据失败"));
							break;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							break;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0078;
						default:
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(((GloryMemoryPanel)(gloryMemoryPanel))._gloryMemoryComp)).NetworkComp())).RequestAndSyncGloryMemoryBriefInfo((-1), (((byte)(1))) != 0, (IList<int>)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0078;
						case 1:
						{
							RedPointComponent redPointComponent2 = ((Entity)(((GloryMemoryPanel)(gloryMemoryPanel))._gloryMemoryComp)).RedPointComp();
							if (redPointComponent2 == null)
							{
								redPointComponent = redPointComponent2;
								num2 = 3;
							}
							else
							{
								redPointComponent = redPointComponent2;
								num2 = 0;
							}
							continue;
						}
						case 0:
							{
								((RedPointComponent)(redPointComponent)).ReconcileGloryMemoryBadgeRedPoint((IList<GloryMemoryTeamBriefData>)(((GloryMemoryPanel)(gloryMemoryPanel))._gloryMemoryComp.TeamBriefList));
								break;
							}
							IL_0078:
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
		private struct <RestoreSlotDetailsAsync>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GloryMemoryPanel <>4__this;

			private SlotDetailsView <view>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GloryMemoryPanel gloryMemoryPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask2 = default;
					ETTask<SlotDetailsView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 7);
							continue;
						case 7:
						{
							BaseView u_CurrentOpenView = gloryMemoryPanel.u_CurrentOpenView;
							<view>5__2 = u_CurrentOpenView as SlotDetailsView;
							if (<view>5__2 == null)
							{
								break;
							}
							num2 = 0;
							continue;
						}
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 6:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ETTask)(eTTask2)).GetResult();
							eTTask = ((ETTask<SlotDetailsView>)(((BasePanel)(gloryMemoryPanel)).OpenViewAsync<SlotDetailsView, int, int, bool>((((SlotDetailsView)(<view>5__2)).TeamId), (((SlotDetailsView)(<view>5__2)).ShowPos), ((((SlotDetailsView)(<view>5__2)).ShowNextStep ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<SlotDetailsView>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_025d;
						case 1:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0251;
						case 0:
							eTTask2 = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0251;
						case 2:
							eTTask = (ETTask<SlotDetailsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025d;
						case 4:
							{
								((ETTask<SlotDetailsView>)(eTTask)).GetResult();
								break;
							}
							IL_0251:
							num2 = 5;
							continue;
							IL_025d:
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
					<view>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<view>5__2 = null;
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

		private const int TempSlotShowPosition = 4;

		private const int Play_ui_system_glorycard_enter = 30131;

		private YIUI_GloryMemoryComponent _uiComp => ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_GloryMemoryComponent>();

		private GloryMemoryComponent _gloryMemoryComp => ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();

		[AsyncStateMachine(typeof(<RequestNetworkAsync>d__6))]
		public unsafe override ETTask RequestNetworkAsync()
		{
			<RequestNetworkAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Initialize()
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_GloryMemoryTeamChanged>)(new Action<Evt_GloryMemoryTeamChanged>(OnTeamChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				Log.Info((string)("GloryMemoryPanel Initialize"));
				YIUIComponent instance = YIUIComponent.Instance;
				TraceRt.ViewEnter((259063225));
				YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent = ((Entity)(instance)).GetOrAddComponent<YIUI_GloryMemoryComponent>();
				TraceRt.ViewExit();
				YIUI_GloryMemoryComponentSystem.Initialize((YIUI_GloryMemoryComponent)(yIUI_GloryMemoryComponent));
				((Panel_Back)(((GloryMemoryPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(SetBtnBackAction)));
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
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
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			YIUIComponent yIUIComponent = default;
			YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
				{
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
					break;
				}
				case 1:
					return;
				case 0:
				case 6:
					num = 7;
					break;
				default:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 0;
					}
					else
					{
						yIUIComponent = instance;
						num = 4;
					}
					break;
				}
				case 5:
					((YIUI_GloryMemoryComponent)(yIUI_GloryMemoryComponent2)).ClearSlotLayoutCache();
					goto case 0;
				case 4:
				{
					YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent = ((Entity)(yIUIComponent)).GetComponent<YIUI_GloryMemoryComponent>();
					if (yIUI_GloryMemoryComponent == null)
					{
						yIUI_GloryMemoryComponent2 = yIUI_GloryMemoryComponent;
						num = 6;
					}
					else
					{
						yIUI_GloryMemoryComponent2 = yIUI_GloryMemoryComponent;
						num = 5;
					}
					break;
				}
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_GloryMemoryTeamChanged>)(new Action<Evt_GloryMemoryTeamChanged>(OnTeamChanged)));
					return;
				}
			}
		}

		protected override void OnClose()
		{
			Func<ETTask> openCallback = default;
						goto __obf_state_592_default;
			__obf_state_592_default:
				((YIUI_GloryMemoryComponent)(((GloryMemoryPanel)(this))._uiComp)).ClearSlotLayoutCache();
				if (((GloryMemoryPanel)(this))._uiComp.OpenMode != (EOpenGloryMode)2)
				{
					return;
				}
				goto __obf_state_592_2;
			__obf_state_592_0:
				((ETTask)(openCallback())).Coroutine();
				return;
			__obf_state_592_2:
				openCallback = ((GloryMemoryPanel)(this))._uiComp.OpenCallback;
				if (openCallback != null)
				{
					goto __obf_state_592_0;
				}
				return;


		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__13))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public ETTask<bool> OnOpen(EOpenGloryMode openMode)
		{
			return ((GloryMemoryPanel)(this)).OnOpen((EOpenGloryMode)((int)openMode), (GloryMemoryOpenExtraParam)(null));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		public unsafe ETTask<bool> OnOpen(EOpenGloryMode openMode, GloryMemoryOpenExtraParam extraParam)
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.openMode = openMode;
			obj.extraParam = extraParam;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetBtnBackAction()
		{
			int num = 5;
			BaseView baseView3 = default;
			BaseView baseView = default;
			while (true)
			{
				switch (num)
				{
				case 12:
				{
					BaseView baseView2 = u_CurrentOpenView;
					if (baseView2 == null)
					{
						baseView3 = baseView2;
						num = 0;
					}
					else
					{
						baseView3 = baseView2;
						num = 7;
					}
					break;
				}
				case 0:
					num = 2;
					break;
				case 3:
					num = ((((GloryMemoryPanel)(this))._uiComp.OpenMode != (EOpenGloryMode)2) ? 11 : 12);
					break;
				case 6:
				{
					BaseView baseView4 = u_CurrentOpenView;
					if (baseView4 == null)
					{
						baseView = baseView4;
						num = 4;
					}
					else
					{
						baseView = baseView4;
						num = 10;
					}
					break;
				}
				case 9:
					if (u_CurrentOpenView is TeamBadgeView)
					{
						goto IL_00b5;
					}
					num = 1;
					break;
				case 7:
					((ETTask)(((BaseView)(baseView3)).PlayCloseAnim())).Coroutine();
					goto case 0;
				case 4:
					num = 8;
					break;
				case 1:
					if (u_CurrentOpenView is TeamBriefView)
					{
						num = 6;
						break;
					}
					return;
				case 2:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).CloseTopPanelInPanelStackAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0))).Coroutine();
					return;
				default:
					if (!(u_CurrentOpenView is SlotDetailsView))
					{
						num = 9;
						break;
					}
					goto IL_00b5;
				case 11:
					((GloryMemoryPanel)(this)).SetBackButtonVisible((((((((GloryMemoryPanel)(this))._uiComp.OpenMode == (EOpenGloryMode)(1)) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GloryMemoryPanel)(this)).OpenTeamBriefView();
					return;
				case 8:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).CloseTopPanelInPanelStackAsync((((byte)(1))) != 0, (((byte)(0))) != 0))).Coroutine();
					return;
				case 10:
					{
						((ETTask)(((BaseView)(baseView)).PlayCloseAnim())).Coroutine();
						goto case 4;
					}
					IL_00b5:
					num = 3;
					break;
				}
			}
		}

		public void OpenTeamBriefViewAfterSettle()
		{
			((GloryMemoryPanel)(this)).SetBackButtonVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GloryMemoryPanel)(this)).OpenTeamBriefView();
			((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryGloryMemorySecondSettlementGuide();
		}

		public void EnterNormalDetailBrowsing()
		{
			((GloryMemoryPanel)(this)).SetBackButtonVisible((((byte)(1))) != 0);
		}

		public void EnterNormalBadgeBrowsing()
		{
			((GloryMemoryPanel)(this)).SetBackButtonVisible((((byte)(1))) != 0);
		}

		public void DoBackClose(PanelInfo info)
		{
		}

		public void DoBackAdd(PanelInfo info)
		{
						goto __obf_state_593_default;
			__obf_state_593_1:
				if (((GloryMemoryPanel)(this))._uiComp.OpenMode == (EOpenGloryMode)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto IL_005b;
				}
				return;
			__obf_state_593_default:
				if (!(((PanelInfo)(info)).Name == "BoardEditorPanelPanel"))
				{
					goto __obf_state_593_1;
				}
				goto IL_005b;
			__obf_state_593_2:
				{
					((ETTask)(((GloryMemoryPanel)(this)).RestoreSlotDetailsAsync())).Coroutine();
					return;
				}
			IL_005b:
				goto __obf_state_593_2;


		}

		public void DoBackHome(PanelInfo info)
		{
		}

		[AsyncStateMachine(typeof(<RestoreSlotDetailsAsync>d__24))]
		private unsafe ETTask RestoreSlotDetailsAsync()
		{
			<RestoreSlotDetailsAsync>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetBackButtonVisible(bool visible)
		{
			((UIBase)(((GloryMemoryPanelBase)(this)).u_UIPanel_Back)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
			((ETTask)(((Panel_Back)(((GloryMemoryPanelBase)(this)).u_UIPanel_Back)).PlayShowAnim())).Coroutine();
		}

		private void OnTeamChanged(Evt_GloryMemoryTeamChanged evt)
		{
			((GloryMemoryPanel)(this)).ApplyMainBgColor();
		}

		private void ApplyMainBgColor()
		{
			((Item_MainBg)(((GloryMemoryPanelBase)(this)).u_UIItem_MainBg)).SetData((((GloryMemoryPanel)(this))._uiComp.CurrentTeamId));
		}

		private void OpenTeamBriefView()
		{
			((ETTask<TeamBriefView>)(((BasePanel)(this)).OpenViewAsync<TeamBriefView, int>((((GloryMemoryPanel)(this))._uiComp.CurrentTeamId)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OpenFromLobbyAsync>d__29))]
		private unsafe ETTask<bool> OpenFromLobbyAsync()
		{
			<OpenFromLobbyAsync>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenFromSettleAsync>d__30))]
		private unsafe ETTask<bool> OpenFromSettleAsync(GloryMemoryOpenExtraParam extraParam)
		{
			<OpenFromSettleAsync>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.extraParam = extraParam;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenFromSlotDetailAsync>d__31))]
		private unsafe ETTask<bool> OpenFromSlotDetailAsync(GloryMemoryOpenExtraParam extraParam)
		{
			<OpenFromSlotDetailAsync>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.extraParam = extraParam;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
