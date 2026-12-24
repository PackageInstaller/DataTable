namespace VGame.FunctionView
{
	internal static class PhoneStoryReviewHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BuildChildReviewSessionAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<StoryReviewSession> <>t__builder;

			public int storyId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryReviewSession storyReviewSession;
				try
				{
					int num2 = ((num == 0) ? 12 : 8);
					TBBasic tBBasic2 = default;
					CBasic cBasic2 = default;
					List<int> list = default;
					Scene scene = default;
					ETTask<List<int>> eTTask = default;
					PlotRecapComponent plotRecapComponent = default;
					object obj4 = default;
					bool valueOrDefault = default;
					bool? flag2 = default;
					int num3 = default;
					object obj = default;
					while (true)
					{
						int num4;
						bool? flag3;
						object obj3;
						object obj2;
						switch (num2)
						{
						case 9:
						{
							CBasic cBasic = ((TBBasic)(tBBasic2)).GetOrDefault((storyId));
							if (cBasic == null)
							{
								cBasic2 = cBasic;
								num2 = 5;
							}
							else
							{
								cBasic2 = cBasic;
								num2 = 3;
							}
							continue;
						}
						case 14:
							num4 = 0;
							goto IL_032c;
						case 10:
							if (list.Count == 0)
							{
								num2 = 17;
								continue;
							}
							goto IL_01e1;
						default:
						{
							list = null;
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 1;
							}
							else
							{
								scene = clientScene;
								num2 = 16;
							}
							continue;
						}
						case 15:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<StoryReviewSession>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<List<int>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							flag3 = ((CBasic)(cBasic2)).UnCheckNodeReaded;
							goto IL_031e;
						case 11:
							plotRecapComponent = (PlotRecapComponent)obj4;
							if (plotRecapComponent != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0208;
						case 5:
							flag3 = null;
							goto IL_031e;
						case 12:
							eTTask = (ETTask<List<int>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01fc;
						case 17:
							num4 = (((valueOrDefault ? 1 : 0) == 0) ? 1 : 0);
							goto IL_032c;
						case 19:
							obj3 = new StoryReviewSession(list, null, (byte)(0) != 0, valueOrDefault);
							goto IL_033a;
						case 2:
							list = ((ETTask<List<int>>)(eTTask)).GetResult();
							goto IL_0208;
						case 16:
							obj2 = ((Entity)(scene)).PlotRecapComp();
							goto IL_02d8;
						case 18:
							flag3 = null;
							goto IL_031e;
						case 7:
						{
							bool? flag = flag2;
							valueOrDefault = flag == true;
							if (list != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_01e1;
						}
						case 6:
						{
							TBBasic tBBasic = ((Tables)(CfgManager.tables)).TBBasic;
							if (tBBasic == null)
							{
								tBBasic2 = tBBasic;
								num2 = 18;
							}
							else
							{
								tBBasic2 = tBBasic;
								num2 = 9;
							}
							continue;
						}
						case 4:
							eTTask = ((ETTask<List<int>>)(((PlotRecapComponent)(plotRecapComponent)).RequestStoryReadNodesAsync((storyId), (storyId)))).GetAwaiter();
							if (!((ETTask<List<int>>)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_01fc;
						case 0:
							if (num3 == 0)
							{
								num2 = 19;
								continue;
							}
							obj3 = null;
							goto IL_033a;
						case 1:
							obj2 = null;
							goto IL_02d8;
						case 13:
							{
								storyReviewSession = (StoryReviewSession)obj;
								break;
							}
							IL_032c:
							num3 = num4;
							num2 = 0;
							continue;
							IL_02d8:
							obj4 = obj2;
							num2 = 11;
							continue;
							IL_033a:
							obj = obj3;
							num2 = 13;
							continue;
							IL_01fc:
							num2 = 2;
							continue;
							IL_01e1:
							num2 = 14;
							continue;
							IL_0208:
							num2 = 6;
							continue;
							IL_031e:
							flag2 = flag3;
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
					((ETAsyncTaskMethodBuilder<StoryReviewSession>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		public static bool IsParentReviewing(Cutscene cutscene)
		{
			object obj = cutscene?.sourceGraph;
			int num = 4;
			Story story = default;
			object obj4 = default;
			object obj3 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = null;
					goto IL_0092;
				case 3:
					story = (Story)obj4;
					num = ((story != null) ? 2 : 1);
					continue;
				case 2:
					return ((Story)(story)).IsReviewing;
				case 5:
					obj2 = ((Graph)(obj3)).Agent<Story>();
					goto IL_0092;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_0092:
					obj4 = obj2;
					num = 3;
					continue;
				}
				if (obj == null)
				{
					obj3 = obj;
					num = 0;
				}
				else
				{
					obj3 = obj;
					num = 5;
				}
			}
		}

		[AsyncStateMachine(typeof(<BuildChildReviewSessionAsync>d__1))]
		public unsafe static ETTask<StoryReviewSession> BuildChildReviewSessionAsync(int storyId)
		{
			<BuildChildReviewSessionAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<StoryReviewSession>.Create();
			obj.storyId = storyId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<StoryReviewSession>*)((nint)(&obj.<>t__builder)))->Start(ref *(PhoneStoryReviewHelper.<BuildChildReviewSessionAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<StoryReviewSession>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void AbortReviewOnEmptyReadNodes(Cutscene cutscene, int storyId)
		{
			int num = 1;
			Story story = default;
			object obj2 = default;
			Graph graph = default;
			StoryComponent storyComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					return;
				case 3:
					story = (Story)obj2;
					if (story == null)
					{
						return;
					}
					num = 5;
					break;
				case 6:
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
						num = 0;
					}
					break;
				}
				default:
					Log.LogInfo((string)("[StoryReview]电话子剧情已读节点为空列表，回顾无可播放内容，直接结束当前回顾。storyId:{0}"), (storyId));
					if ((object)cutscene == null)
					{
						obj = null;
						goto IL_00af;
					}
					num = 6;
					break;
				case 7:
					obj = null;
					goto IL_00af;
				case 5:
				{
					StoryComponent storyComponent2 = ((Entity)(story)).GetParent<StoryComponent>();
					if (storyComponent2 == null)
					{
						storyComponent = storyComponent2;
						num = 4;
					}
					else
					{
						storyComponent = storyComponent2;
						num = 2;
					}
					break;
				}
				case 0:
					obj = ((Graph)(graph)).Agent<Story>();
					goto IL_00af;
				case 2:
					{
						((StoryComponent)(storyComponent)).StopStoryForReviewAbort((Story)(story));
						return;
					}
					IL_00af:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}
	}
}
