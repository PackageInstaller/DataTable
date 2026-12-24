namespace VGame.YIUI.DormStory
{
	public sealed class MemoryFragView : MemoryFragViewBase, IYIUIOpen<cfg.ip_character.IPCharacterEnum>, IYIUIOpen
	{
		private struct ScriptFilterOption
		{
			public int ScriptFilterId;

			public string Label;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureBranchReadNodesAsync>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryFragView <>4__this;

			private PlotRecapComponent <plotRecap>5__2;

			private HashSet<int>.Enumerator <>7__wrap2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryFragView memoryFragView = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_02dc;
					}
					int num2 = 4;
					MemoryFragDisplayData memoryFragDisplayData = default;
					YIUI_DormStoryComponent yIUI_DormStoryComponent = default;
					int num6 = default;
					List<TagType> list = default;
					int num5 = default;
					YIUI_DormStoryComponent yIUI_DormStoryComponent2 = default;
					int num7 = default;
					List<TagType> list2 = default;
					int num8 = default;
					object obj3 = default;
					int num3 = default;
					ref <EnsureBranchReadNodesAsync>d__40 reference3 = default;
					Scene scene = default;
					StoryArchiveProgressData storyArchiveProgressData = default;
					ref <EnsureBranchReadNodesAsync>d__40 reference = default;
					object obj = default;
					while (true)
					{
						YIUI_DormStoryComponent yIUI_DormStoryComponent3;
						int num9;
						List<TagType> list3;
						int num10;
						object obj4;
						ref <EnsureBranchReadNodesAsync>d__40 reference2;
						object obj2;
						switch (num2)
						{
						case 13:
							if (memoryFragDisplayData.BranchId >= 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_01af;
						case 6:
							yIUI_DormStoryComponent3 = yIUI_DormStoryComponent;
							num9 = num6;
							list3 = list;
							num10 = num5;
							obj4 = null;
							goto IL_02c5;
						case 1:
							<>7__wrap2 = memoryFragView._branchStoryIds.GetEnumerator();
							break;
						case 11:
							((YIUI_DormStoryComponent)(yIUI_DormStoryComponent2)).BuildMemoryFragDisplayList((cfg.ip_character.IPCharacterEnum)(num7), (List<TagType>)(list2), (num8), (Dictionary<int, bool>)(obj3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (List<MemoryFragDisplayData>)(memoryFragView._displayList), (((byte)(1))) != 0, (Func<int, HashSet<int>>)(null));
							((HashSet<int>)(memoryFragView._branchStoryIds)).Clear();
							num3 = 0;
							goto IL_0218;
						case 10:
							reference2 = ref reference3;
							obj2 = ((Entity)(scene)).PlotRecapComp();
							goto IL_0289;
						case 7:
							((HashSet<int>)(memoryFragView._branchStoryIds)).Add((memoryFragDisplayData.StoryId));
							goto IL_01af;
						default:
						{
							memoryFragView._getBranchReadNodes = null;
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								reference3 = ref this;
								num2 = 12;
							}
							else
							{
								scene = clientScene;
								reference3 = ref this;
								num2 = 10;
							}
							continue;
						}
						case 5:
							yIUI_DormStoryComponent3 = yIUI_DormStoryComponent;
							num9 = num6;
							list3 = list;
							num10 = num5;
							obj4 = storyArchiveProgressData.StoryStatusMap;
							goto IL_02c5;
						case 0:
							memoryFragDisplayData = memoryFragView._displayList[num3];
							if (memoryFragDisplayData.Unlocked)
							{
								num2 = 13;
								continue;
							}
							goto IL_01af;
						case 2:
							num2 = ((num3 < memoryFragView._displayList.Count) ? 0 : 1);
							continue;
						case 9:
						{
							YIUI_DormStoryComponent component = memoryFragView._component;
							cfg.ip_character.IPCharacterEnum ipCharacterEnum = memoryFragView._ipCharacterEnum;
							List<TagType> memoryTags = memoryFragView._memoryTags;
							int num4 = -1;
							StoryArchiveProgressData progressData = memoryFragView._progressData;
							if (progressData == null)
							{
								storyArchiveProgressData = progressData;
								num5 = num4;
								list = memoryTags;
								num6 = (int)ipCharacterEnum;
								yIUI_DormStoryComponent = component;
								num2 = 6;
							}
							else
							{
								storyArchiveProgressData = progressData;
								num5 = num4;
								list = memoryTags;
								num6 = (int)ipCharacterEnum;
								yIUI_DormStoryComponent = component;
								num2 = 5;
							}
							continue;
						}
						case 3:
							num3 = ExprUtility.Add((num3), (1));
							goto IL_0218;
						case 12:
							reference2 = ref reference3;
							obj2 = null;
							goto IL_0289;
						case 8:
							{
								reference.<plotRecap>5__2 = (PlotRecapComponent)obj;
								if (<plotRecap>5__2 != null)
								{
									num2 = 9;
									continue;
								}
								goto end_IL_0037;
							}
							IL_0289:
							obj = obj2;
							reference = ref reference2;
							num2 = 8;
							continue;
							IL_0218:
							num2 = 2;
							continue;
							IL_02c5:
							obj3 = obj4;
							num8 = num10;
							list2 = list3;
							num7 = num9;
							yIUI_DormStoryComponent2 = yIUI_DormStoryComponent3;
							num2 = 11;
							continue;
							IL_01af:
							num2 = 3;
							continue;
						}
						goto IL_02dc;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_02dc:
					try
					{
						if (num != 0)
						{
							goto IL_0361;
						}
						num2 = 2;
						goto IL_02e5;
						IL_02e5:
						ETTask<List<int>> eTTask = default;
						int num11 = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = ((ETTask<List<int>>)(((PlotRecapComponent)(<plotRecap>5__2)).RequestStoryReadNodesAsync((num11), (num11)))).GetAwaiter();
								if (!((ETTask<List<int>>)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_030b;
							default:
								num11 = ((HashSet<int>.Enumerator*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>7__wrap2)))->Current;
								if (!((PlotRecapComponent)(<plotRecap>5__2)).HasCachedReadNodes((num11)))
								{
									num2 = 1;
									continue;
								}
								break;
							case 4:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = (ETTask<List<int>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_030b;
							case 3:
								((ETTask<List<int>>)(eTTask)).GetResult();
								break;
							case 5:
								{
									if (((HashSet<int>.Enumerator*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>7__wrap2)))->MoveNext())
									{
										num2 = 0;
										continue;
									}
									goto end_IL_02e5;
								}
								IL_030b:
								num2 = 3;
								continue;
							}
							goto IL_0361;
							continue;
							end_IL_02e5:
							break;
						}
						goto end_IL_02dc;
						IL_0361:
						num2 = 5;
						goto IL_02e5;
						end_IL_02dc:;
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_0469;
								}
								break;
							case 0:
								((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0469:
							num2 = 0;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap2 = default;
						memoryFragView._getBranchReadNodes = YIUI_DormStoryComponentSystem.GetMemoryFragReadNodesGetter();
						break;
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<plotRecap>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<plotRecap>5__2 = null;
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
		private struct <OnMemoryReviewPopupCallback>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> close;

			public MessageBoxStyle style;

			public MemoryFragView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryFragView memoryFragView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e1;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						case 6:
							eTTask = ((ETTask)(((MemoryFragView)(memoryFragView)).OnReviewMemoryStory((MemoryFragDisplayData)(memoryFragView._pendingFragData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_01e1;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0146;
						default:
							num2 = ((num != (1)) ? 3 : 4);
							break;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (style == (MessageBoxStyle)(1))
							{
								num2 = 6;
								break;
							}
							goto end_IL_0034;
						case 3:
							eTTask = ((ETTask)(close())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_0146;
						case 1:
							{
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_01e1:
							num2 = 5;
							break;
							IL_0146:
							num2 = 7;
							break;
						}
						continue;
						end_IL_0034:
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
		private struct <OnOpen>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MemoryFragView <>4__this;

			public cfg.ip_character.IPCharacterEnum ip;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryFragView memoryFragView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						default:
							memoryFragView._ipCharacterEnum = ip;
							memoryFragView._component.CurrentIP = ip;
							memoryFragView._showUnlockedOnly = (byte)(0) != 0;
							((MemoryFragView)(memoryFragView)).RefreshUnlockCheckVisual();
							eTTask = ((ETTask)(((MemoryFragView)(memoryFragView)).RefreshViewAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004d;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_004d:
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
		private struct <OnOpen>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MemoryFragView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryFragView memoryFragView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					ETTask<bool> eTTask = default;
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = ((ETTask<bool>)(((MemoryFragView)(memoryFragView)).OnOpen((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0080;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0080;
						default:
							iPCharacterEnum = ((DormitoryComponent)(((Entity)(YIUIComponent.ClientScene)).DormitoryComp())).GetCurrentDormCharacter();
							num2 = ((iPCharacterEnum == cfg.ip_character.IPCharacterEnum.None) ? 1 : 4);
							continue;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							flag = (byte)(0) != 0;
							break;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0080:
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
		private struct <OnReviewMemoryStory>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryFragDisplayData data;

			public MemoryFragView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryFragView memoryFragView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = ((ETTask)(DormStoryReviewHelper.Play((data.StoryId), (cfg.ip_character.IPCharacterEnum)((int)memoryFragView._ipCharacterEnum), (data.BranchId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_012c;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012c;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (data != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_012c:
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
		private struct <OpenReviewPopup>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryFragDisplayData data;

			public MemoryFragView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryFragView memoryFragView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					PlotRecapPopupData plotRecapPopupData2 = default;
					PlotRecapPopupData plotRecapPopupData4 = default;
					PersonalStoryDisplayData personalStoryDisplayData2 = default;
					PersonalStoryDisplayData personalStoryDisplayData4 = default;
					PlotRecapPopupData plotRecapPopupData9 = default;
					PlotRecapPopupData plotRecapPopupData11 = default;
					PersonalStoryDisplayData personalStoryDisplayData7 = default;
					PersonalStoryDisplayData personalStoryDisplayData8 = default;
					object storyTitle = default;
					ETTask eTTask = default;
					PlotRecapPopupData plotRecapPopupData15 = default;
					PlotRecapPopupData plotRecapPopupData14 = default;
					PlotRecapPopupData plotRecapPopupData6 = default;
					PlotRecapPopupData plotRecapPopupData7 = default;
					object title = default;
					while (true)
					{
						PlotRecapPopupData plotRecapPopupData;
						PlotRecapPopupData plotRecapPopupData3;
						PersonalStoryDisplayData personalStoryDisplayData;
						PersonalStoryDisplayData personalStoryDisplayData3;
						string text;
						PlotRecapPopupData plotRecapPopupData16;
						PlotRecapPopupData plotRecapPopupData17;
						string text2;
						switch (num2)
						{
						case 9:
							plotRecapPopupData = plotRecapPopupData2;
							plotRecapPopupData3 = plotRecapPopupData4;
							personalStoryDisplayData = personalStoryDisplayData2;
							personalStoryDisplayData3 = personalStoryDisplayData4;
							text = string.Empty;
							goto IL_0356;
						case 1:
						{
							PlotRecapPopupData plotRecapPopupData8 = plotRecapPopupData9;
							PlotRecapPopupData plotRecapPopupData10 = plotRecapPopupData11;
							PersonalStoryDisplayData personalStoryDisplayData6 = personalStoryDisplayData7;
							personalStoryDisplayData8.StoryTitle = (string)storyTitle;
							personalStoryDisplayData6.Icon = data.Icon;
							personalStoryDisplayData6.IP = memoryFragView._ipCharacterEnum;
							plotRecapPopupData10.DisplayData = personalStoryDisplayData6;
							plotRecapPopupData8.TwoMode = (PlotInfoPopUpViewBase.ETwomodes)(1);
							plotRecapPopupData8.ShowTitleIcon = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							plotRecapPopupData8.OkLabel = "回看";
							plotRecapPopupData8.CancelLabel = "取消";
							plotRecapPopupData8.Callback = memoryFragView.OnMemoryReviewPopupCallback;
							PlotRecapPopupData plotRecapPopupData12 = plotRecapPopupData8;
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PlotRecapPopupPanel, PlotRecapPopupData>((PlotRecapPopupData)(plotRecapPopupData12), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_006b;
						}
						case 0:
							plotRecapPopupData16 = plotRecapPopupData15;
							plotRecapPopupData17 = plotRecapPopupData14;
							text2 = string.Empty;
							goto IL_031c;
						case 4:
							plotRecapPopupData16 = plotRecapPopupData15;
							plotRecapPopupData17 = plotRecapPopupData14;
							text2 = Lang.GetText((data.StoryTitle), (((byte)(0))) != 0);
							goto IL_031c;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006b;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							PlotRecapPopupData plotRecapPopupData13 = new PlotRecapPopupData();
							if (data.StoryTitle <= 0)
							{
								plotRecapPopupData14 = plotRecapPopupData13;
								plotRecapPopupData15 = plotRecapPopupData13;
								num2 = 0;
							}
							else
							{
								plotRecapPopupData14 = plotRecapPopupData13;
								plotRecapPopupData15 = plotRecapPopupData13;
								num2 = 4;
							}
							continue;
						}
						case 6:
						{
							PlotRecapPopupData plotRecapPopupData5 = plotRecapPopupData6;
							plotRecapPopupData7.Title = (string)title;
							plotRecapPopupData5.Style = (MessageBoxStyle)7;
							plotRecapPopupData5.PopupState = (CommonPopupState)(1);
							plotRecapPopupData5.Mode = (PlotRecapPopupData.EContentMode)ExprUtility.Xor((-2097817526), (-2097817525));
							PersonalStoryDisplayData personalStoryDisplayData5 = new PersonalStoryDisplayData
							{
								StoryId = data.StoryId,
								ArchiveStoryId = data.StoryId,
								BranchId = data.BranchId
							};
							if (data.StoryTitle <= 0)
							{
								personalStoryDisplayData4 = personalStoryDisplayData5;
								personalStoryDisplayData2 = personalStoryDisplayData5;
								plotRecapPopupData4 = plotRecapPopupData5;
								plotRecapPopupData2 = plotRecapPopupData5;
								num2 = 9;
							}
							else
							{
								personalStoryDisplayData4 = personalStoryDisplayData5;
								personalStoryDisplayData2 = personalStoryDisplayData5;
								plotRecapPopupData4 = plotRecapPopupData5;
								plotRecapPopupData2 = plotRecapPopupData5;
								num2 = 5;
							}
							continue;
						}
						case 5:
							plotRecapPopupData = plotRecapPopupData2;
							plotRecapPopupData3 = plotRecapPopupData4;
							personalStoryDisplayData = personalStoryDisplayData2;
							personalStoryDisplayData3 = personalStoryDisplayData4;
							text = Lang.GetText((data.StoryTitle), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_0356;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0356:
							storyTitle = text;
							personalStoryDisplayData8 = personalStoryDisplayData3;
							personalStoryDisplayData7 = personalStoryDisplayData;
							plotRecapPopupData11 = plotRecapPopupData3;
							plotRecapPopupData9 = plotRecapPopupData;
							num2 = 1;
							continue;
							IL_006b:
							num2 = 7;
							continue;
							IL_031c:
							title = text2;
							plotRecapPopupData7 = plotRecapPopupData17;
							plotRecapPopupData6 = plotRecapPopupData16;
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
		private struct <PlayHideAnimation>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryFragView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryFragView memoryFragView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((MemoryFragViewBase)(memoryFragView)).u_ComUIAnimationAdapter)).Play((string)("UI_MemoryFragView_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_004d;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004d:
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
		private struct <PlayShowAnimation>d__58 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryFragView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryFragView memoryFragView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((MemoryFragViewBase)(memoryFragView)).u_ComUIAnimationAdapter)).Play((string)("UI_MemoryFragView_Show"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00fc;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fc;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00fc:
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
		private struct <RefreshViewAsync>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryFragView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryFragView memoryFragView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							((MemoryFragView)(memoryFragView)).ClearListAndNotifyFullEmpty();
							break;
						case 0:
							((MemoryFragView)(memoryFragView)).LoadProgressFromCache();
							eTTask = ((ETTask)(((MemoryFragView)(memoryFragView)).EnsureBranchReadNodesAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00c6;
						case 7:
							((MemoryFragView)(memoryFragView)).ClearListAndNotifyFullEmpty();
							break;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c6;
						default:
							memoryFragView._plot = MemoryFragView.FindMemoryPlot((cfg.ip_character.IPCharacterEnum)((int)memoryFragView._ipCharacterEnum));
							num2 = ((memoryFragView._plot == null) ? 8 : 5);
							continue;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							((MemoryFragView)(memoryFragView)).InitScriptDropdown();
							((MemoryFragView)(memoryFragView)).HasContent = ((((MemoryFragView)(memoryFragView)).HasAnyMemoryFrags() ? ((byte)1) : ((byte)0))) != 0;
							num2 = (((MemoryFragView)(memoryFragView)).HasContent ? 3 : 2);
							continue;
						case 5:
							((MemoryFragView)(memoryFragView)).CacheMemoryTags();
							num2 = ((memoryFragView._memoryTags.Count != 0) ? 0 : 7);
							continue;
						case 2:
							memoryFragView._displayList.Clear();
							((YIUILoopScroll<MemoryFragDisplayData, MemoryFragItem>)(memoryFragView._loopScroll)).SetDataRefresh((IList<MemoryFragDisplayData>)(memoryFragView._displayList));
							((MemoryFragView)(memoryFragView)).NotifyFullEmpty();
							break;
						case 3:
							{
								((MemoryFragView)(memoryFragView)).RefreshList();
								((MemoryFragView)(memoryFragView)).NotifyCollectionProgressChanged();
								break;
							}
							IL_00c6:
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
		private struct <UnlockStoryCondition>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0047;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(CultivationEntryUtil.TryEnterAsync((0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0047;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0047:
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

		private cfg.ip_character.IPCharacterEnum _ipCharacterEnum;

		private YIUI_DormStoryComponent _component;

		private YIUILoopScroll<MemoryFragDisplayData, MemoryFragItem> _loopScroll;

		private readonly List<MemoryFragDisplayData> _displayList = new List<MemoryFragDisplayData>();

		private readonly List<ScriptFilterOption> _filterOptions = new List<ScriptFilterOption>();

		private readonly List<TagType> _memoryTags = new List<TagType>();

		private readonly List<int> _scriptFilterIds = new List<int>();

		private CPlotProgress _plot;

		private StoryArchiveProgressData _progressData;

		private int _selectedFilterIndex;

		private bool _showUnlockedOnly;

		private bool _dropdownInited;

		private MemoryFragDisplayData _pendingFragData;

		private Func<int, HashSet<int>> _getBranchReadNodes;

		private readonly HashSet<int> _branchStoryIds = new HashSet<int>();

		private const string ShowAnim = "UI_MemoryFragView_Show";

		private const string HideAnim = "UI_MemoryFragView_Hide";

		public int TotalNodeCount { get; private set; }

		public int UnlockedNodeCount { get; private set; }

		public bool HasContent { get; private set; } = (byte)(1) != 0;

		protected override void Initialize()
		{
			YIUIComponent instance = YIUIComponent.Instance;
			TraceRt.ViewEnter((ExprUtility.Xor((-1819694602), (-1933947813))));
			YIUI_DormStoryComponent component = ((Entity)(instance)).GetOrAddComponent<YIUI_DormStoryComponent>();
			TraceRt.ViewExit();
			_component = component;
			_loopScroll = new YIUILoopScroll<MemoryFragDisplayData, MemoryFragItem>(((MemoryFragViewBase)(this)).u_ComLoopScrollHorizontalGroupLoopHorizontalScrollRect, ItemRenderer);
			((YIUILoopScroll<MemoryFragDisplayData, MemoryFragItem>)(_loopScroll)).SetOnClickInfo((string)("u_EventClick"), (YIUILoopScroll<MemoryFragDisplayData, MemoryFragItem>.OnClickItemEvent)(new YIUILoopScroll<MemoryFragDisplayData, MemoryFragItem>.OnClickItemEvent(OnItemClick)));
		}

		private void OnItemClick(int index, MemoryFragDisplayData data, MemoryFragItem item, bool select)
		{
			if (!select || data == null)
			{
				return;
			}
			int num = 0;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				default:
					num = (data.Unlocked ? 2 : 3);
					break;
				case 4:
					text = Lang.GetText((data.LockedText), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0122;
				case 1:
				{
					object obj2 = obj;
					Action<CommonPopupCallbackData> action = OnLockedFragPopupCallback;
					int num2 = 7;
					int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num4 = 0;
					TraceRt.ViewEnter((259738495));
					UIHelper.ShowMessagePopup((string)(obj2), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num2), (string)("提示"), (string)("前往养成"), (string)("取消"), (((byte)num3)) != 0, (null), (CommonPopupState)(num4));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					if (data.LockedText <= 0)
					{
						text = string.Empty;
						goto IL_0122;
					}
					num = 4;
					break;
				case 2:
					{
						_pendingFragData = data;
						((ETTask)(((MemoryFragView)(this)).OpenReviewPopup((MemoryFragDisplayData)(data)))).Coroutine();
						return;
					}
					IL_0122:
					obj = text;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OpenReviewPopup>d__32))]
		private unsafe ETTask OpenReviewPopup(MemoryFragDisplayData data)
		{
			<OpenReviewPopup>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnable()
		{
			((ETTask)(((MemoryFragView)(this)).PlayShowAnimation())).Coroutine();
		}

		protected override void OnDisable()
		{
			((ETTask)(((MemoryFragView)(this)).PlayHideAnimation())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__35))]
		public unsafe ETTask<bool> OnOpen(cfg.ip_character.IPCharacterEnum ip)
		{
			<OnOpen>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.ip = ip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__36))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventShowUnLockAction()
		{
			_showUnlockedOnly = (_showUnlockedOnly ? 1 : 0) == 0;
			((MemoryFragView)(this)).RefreshUnlockCheckVisual();
			((MemoryFragView)(this)).RefreshList();
		}

		private void RefreshUnlockCheckVisual()
		{
						goto __obf_state_695_default;
			__obf_state_695_1:
				((GameObject)(((UnityEngine.Component)(((MemoryFragViewBase)(this)).u_ComNode_SelectRectTransform)).gameObject)).SetActive(((_showUnlockedOnly ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_695_3:
				((GameObject)(((UnityEngine.Component)(((MemoryFragViewBase)(this)).u_ComImg_CheckRectTransform)).gameObject)).SetActive(((_showUnlockedOnly ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0099;
			__obf_state_695_default:
				if ((UnityEngine.Object)(((MemoryFragViewBase)(this)).u_ComImg_CheckRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_695_3;
				}
				goto IL_0099;
			__obf_state_695_0:
				{
					if ((UnityEngine.Object)(((MemoryFragViewBase)(this)).u_ComNode_SelectRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_695_1;
					}
					return;
				}
			IL_0099:
				goto __obf_state_695_0;


		}

		[AsyncStateMachine(typeof(<RefreshViewAsync>d__39))]
		private unsafe ETTask RefreshViewAsync()
		{
			<RefreshViewAsync>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureBranchReadNodesAsync>d__40))]
		private unsafe ETTask EnsureBranchReadNodesAsync()
		{
			<EnsureBranchReadNodesAsync>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void NotifyCollectionProgressChanged()
		{
			int num = 0;
			DormStoryPanel dormStoryPanel = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((DormStoryPanel)(dormStoryPanel)).RefreshCollectionProgress();
					return;
				}
				dormStoryPanel = ((BaseView)(this)).Owner as DormStoryPanel;
				if (dormStoryPanel != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void CacheMemoryTags()
		{
			int num = 3;
			int num2 = default;
			CPlotProgress cPlotProgress = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					if (num2 >= ((CPlotProgress)(_plot)).TagList.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 6:
					num2 = 0;
					goto IL_0085;
				default:
				{
					_memoryTags.Clear();
					CPlotProgress plot = _plot;
					if (plot == null)
					{
						cPlotProgress = plot;
						num = 4;
					}
					else
					{
						cPlotProgress = plot;
						num = 5;
					}
					continue;
				}
				case 1:
					if (obj2 == null)
					{
						return;
					}
					num = 6;
					continue;
				case 4:
					obj = null;
					break;
				case 0:
					_memoryTags.Add(((CPlotProgress)(_plot)).TagList[num2]);
					num2 += 1;
					goto IL_0085;
				case 5:
					{
						obj = ((CPlotProgress)(cPlotProgress)).TagList;
						break;
					}
					IL_0085:
					num = 2;
					continue;
				}
				obj2 = obj;
				num = 1;
			}
		}

		private void LoadProgressFromCache()
		{
			_progressData = null;
			((Entity)(YIUIComponent.ClientScene)).DormitoryComp().PageProgressData.TryGetValue(DormitoryComponentSystem.StoryArchiveProgressKey((3), ((int)_ipCharacterEnum)), out _progressData);
		}

		private void InitScriptDropdown()
		{
			int num = 4;
			TMP_Dropdown tMP_Dropdown = default;
			int num3 = default;
			int num2 = default;
			List<TMP_Dropdown.OptionData> list = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((UnityEvent<int>)(((TMP_Dropdown)(tMP_Dropdown)).onValueChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(OnScriptDropdownChanged)));
					_dropdownInited = (byte)(1) != 0;
					return;
				case 7:
					num = ((num3 < _scriptFilterIds.Count) ? 0 : 6);
					break;
				case 1:
					num = ((num2 < _filterOptions.Count) ? 2 : 5);
					break;
				case 2:
					list.Add(new TMP_Dropdown.OptionData(_filterOptions[num2].Label));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00f0;
				case 0:
				{
					int num4 = _scriptFilterIds[num3];
					_filterOptions.Add(new ScriptFilterOption
					{
						ScriptFilterId = num4,
						Label = MemoryFragView.GetScriptFilterLabel((num4))
					});
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_008c;
				}
				case 5:
					((TMP_Dropdown)(tMP_Dropdown)).ClearOptions();
					((TMP_Dropdown)(tMP_Dropdown)).AddOptions((List<TMP_Dropdown.OptionData>)(list));
					_selectedFilterIndex = ExprUtility.Multiply((-1691519837), (0));
					((TMP_Dropdown)(tMP_Dropdown)).SetValueWithoutNotify((0));
					if (!_dropdownInited)
					{
						num = 3;
						break;
					}
					return;
				default:
					_filterOptions.Clear();
					((YIUI_DormStoryComponent)(_component)).CollectMemoryFragScriptIds((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum), (List<TagType>)(_memoryTags), (List<int>)(_scriptFilterIds));
					_filterOptions.Add(new ScriptFilterOption
					{
						ScriptFilterId = -1,
						Label = "全部剧情"
					});
					num3 = 0;
					goto IL_008c;
				case 6:
					{
						_filterOptions.Add(new ScriptFilterOption
						{
							ScriptFilterId = ExprUtility.Multiply((-996003215), (1729716958)),
							Label = "其他"
						});
						tMP_Dropdown = ((VGame.YIUI.Common.Item_DropdownMenuBase)(((MemoryFragViewBase)(this)).u_UIItem_DropdownMenu)).u_ComItem_DropdownMenuTMP_Dropdown;
						list = new List<TMP_Dropdown.OptionData>(_filterOptions.Count);
						num2 = 0;
						goto IL_00f0;
					}
					IL_008c:
					num = 7;
					break;
					IL_00f0:
					num = 1;
					break;
				}
			}
		}

		private void OnScriptDropdownChanged(int index)
		{
						goto __obf_state_696_default;
			__obf_state_696_default:
				if (index < 0)
				{
					return;
				}
				goto __obf_state_696_0;
			__obf_state_696_0:
				if (index >= _filterOptions.Count)
				{
					return;
				}
				goto __obf_state_696_1;
			__obf_state_696_1:
				_selectedFilterIndex = index;
				((MemoryFragView)(this)).RefreshList();
				return;


		}

		private void RefreshList()
		{
			int num = 0;
			int scriptFilterId = default;
			StoryArchiveProgressData storyArchiveProgressData = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
				{
					scriptFilterId = _filterOptions[_selectedFilterIndex].ScriptFilterId;
					StoryArchiveProgressData progressData = _progressData;
					if (progressData == null)
					{
						storyArchiveProgressData = progressData;
						num = 2;
					}
					else
					{
						storyArchiveProgressData = progressData;
						num = 3;
					}
					break;
				}
				case 2:
					obj2 = null;
					goto IL_00f6;
				default:
					if (_filterOptions.Count != 0)
					{
						num = 4;
						break;
					}
					goto IL_00d3;
				case 3:
					obj2 = storyArchiveProgressData.StoryStatusMap;
					goto IL_00f6;
				case 1:
					_displayList.Clear();
					((YIUILoopScroll<MemoryFragDisplayData, MemoryFragItem>)(_loopScroll)).SetDataRefresh((IList<MemoryFragDisplayData>)(_displayList));
					((MemoryFragView)(this)).NotifyFilterEmpty((((byte)(1))) != 0);
					return;
				case 4:
					if (_memoryTags.Count != 0)
					{
						num = 6;
						break;
					}
					goto IL_00d3;
				case 5:
					{
						Dictionary<int, bool> dictionary = (Dictionary<int, bool>)obj;
						((YIUI_DormStoryComponent)(_component)).BuildMemoryFragDisplayList((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum), (List<TagType>)(_memoryTags), (scriptFilterId), (Dictionary<int, bool>)(dictionary), ((_showUnlockedOnly ? ((byte)1) : ((byte)0))) != 0, (List<MemoryFragDisplayData>)(_displayList), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (Func<int, HashSet<int>>)(_getBranchReadNodes));
						((YIUILoopScroll<MemoryFragDisplayData, MemoryFragItem>)(_loopScroll)).SetDataRefresh((IList<MemoryFragDisplayData>)(_displayList));
						((MemoryFragView)(this)).NotifyFilterEmpty((((_displayList.Count == 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00f6:
					obj = obj2;
					num = 5;
					break;
					IL_00d3:
					num = 1;
					break;
				}
			}
		}

		private bool HasAnyMemoryFrags()
		{
			int num = 7;
			int num2 = default;
			object obj2 = default;
			StoryArchiveProgressData storyArchiveProgressData = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 8:
				{
					int num3 = ((MemoryFragView)(this)).UnlockedNodeCount;
					((MemoryFragView)(this)).UnlockedNodeCount = (ExprUtility.Add((num3), (1)));
					goto IL_0178;
				}
				case 0:
					num2 += 1;
					goto IL_016d;
				case 5:
					num = ((num2 >= _displayList.Count) ? 2 : 1);
					continue;
				case 6:
				{
					Dictionary<int, bool> dictionary = (Dictionary<int, bool>)obj2;
					((YIUI_DormStoryComponent)(_component)).BuildMemoryFragDisplayList((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum), (List<TagType>)(_memoryTags), (-1), (Dictionary<int, bool>)(dictionary), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (List<MemoryFragDisplayData>)(_displayList), (((byte)(1))) != 0, (Func<int, HashSet<int>>)(_getBranchReadNodes));
					((MemoryFragView)(this)).TotalNodeCount = (_displayList.Count);
					((MemoryFragView)(this)).UnlockedNodeCount = (0);
					num2 = 0;
					goto IL_016d;
				}
				case 1:
					if (_displayList[num2].Unlocked)
					{
						num = 8;
						continue;
					}
					goto IL_0178;
				case 4:
					obj = storyArchiveProgressData.StoryStatusMap;
					goto IL_01a8;
				case 3:
					obj = null;
					goto IL_01a8;
				case 2:
					{
						return _displayList.Count > 0;
					}
					IL_01a8:
					obj2 = obj;
					num = 6;
					continue;
					IL_0178:
					num = 0;
					continue;
					IL_016d:
					num = 5;
					continue;
				}
				StoryArchiveProgressData progressData = _progressData;
				if (progressData == null)
				{
					storyArchiveProgressData = progressData;
					num = 3;
				}
				else
				{
					storyArchiveProgressData = progressData;
					num = 4;
				}
			}
		}

		private void ClearListAndNotifyFullEmpty()
		{
			((MemoryFragView)(this)).HasContent = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((MemoryFragView)(this)).TotalNodeCount = (0);
			((MemoryFragView)(this)).UnlockedNodeCount = (0);
			_displayList.Clear();
			((YIUILoopScroll<MemoryFragDisplayData, MemoryFragItem>)(_loopScroll)).SetDataRefresh((IList<MemoryFragDisplayData>)(_displayList));
			((MemoryFragView)(this)).NotifyFullEmpty();
		}

		private void NotifyFullEmpty()
		{
			int num = 1;
			DormStoryPanel dormStoryPanel = default;
			while (true)
			{
				switch (num)
				{
				default:
					((MemoryFragView)(this)).HasContent = (((byte)(0))) != 0;
					dormStoryPanel = ((BaseView)(this)).Owner as DormStoryPanel;
					if (dormStoryPanel != null)
					{
						break;
					}
					return;
				case 0:
					((DormStoryPanel)(dormStoryPanel)).SetContentEmpty((((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void NotifyFilterEmpty(bool empty)
		{
			int num = 0;
			DormStoryPanel dormStoryPanel = default;
			while (true)
			{
				switch (num)
				{
				default:
					dormStoryPanel = ((BaseView)(this)).Owner as DormStoryPanel;
					if (dormStoryPanel != null)
					{
						break;
					}
					return;
				case 1:
					((DormStoryPanel)(dormStoryPanel)).SetFilterEmpty(((empty ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void ItemRenderer(int index, MemoryFragDisplayData data, MemoryFragItem item, bool select)
		{
			((MemoryFragItem)(item)).UpdateData((MemoryFragDisplayData)(data));
		}

		[AsyncStateMachine(typeof(<OnReviewMemoryStory>d__52))]
		private unsafe ETTask OnReviewMemoryStory(MemoryFragDisplayData data)
		{
			<OnReviewMemoryStory>d__52 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UnlockStoryCondition>d__53))]
		private unsafe ETTask UnlockStoryCondition()
		{
			<UnlockStoryCondition>d__53 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnLockedFragPopupCallback(CommonPopupCallbackData cb)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((MemoryFragView)(this)).UnlockStoryCondition())).Coroutine();
					return;
				}
				if (cb.style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnMemoryReviewPopupCallback>d__55))]
		private unsafe ETTask OnMemoryReviewPopupCallback(MessageBoxStyle style, Func<ETTask> close)
		{
			<OnMemoryReviewPopupCallback>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.style = style;
			obj.close = close;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static CPlotProgress FindMemoryPlot(cfg.ip_character.IPCharacterEnum ip)
		{
			return YIUI_DormStoryComponentSystem.FindMemoryFragPlot((cfg.ip_character.IPCharacterEnum)((int)ip));
		}

		private static string GetScriptFilterLabel(int scriptId)
		{
			return Lang.GetText((((cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptId)))).Name), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__58))]
		private unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__58 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__59))]
		private unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__59 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
