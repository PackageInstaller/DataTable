namespace VGame.Function
{
	[FriendOf(typeof(Story))]
	public static class StorySystem
	{
		[EntitySystem]
		public class VGame_Model_Story_DestroySystem : DestroySystem<Story>
		{
			protected override void Destroy(Story self)
			{
				((Story)(self)).Destroy();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrepareStory>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Story self;

			private bool <success>5__2;

			private int <i>5__3;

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
					int num2 = ((num == 0) ? 2 : 17);
					ETTask<bool> eTTask = default;
					TriggerGroup triggerGroup = default;
					TriggerGroupInfo triggerGroupInfo = default;
					object obj = default;
					StoryInfo storyInfo2 = default;
					Story story2 = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 8:
							flag = (byte)(0) != 0;
							break;
						case 5:
							obj2 = null;
							goto IL_0368;
						case 15:
							<i>5__3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_02a7;
						case 3:
							eTTask = ((ETTask<bool>)(((TriggerGroup)(triggerGroup)).Prepare())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0141;
						case 10:
							triggerGroup = ((Story)(self)).CreateTriggerGroup((triggerGroupInfo.id));
							if (triggerGroup != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_024d;
						case 13:
							if (obj != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_00a2;
						case 14:
							triggerGroupInfo = ((Story)(self)).StoryInfo.triggerGroups[<i>5__3];
							if (triggerGroupInfo.enabled)
							{
								num2 = 10;
								continue;
							}
							goto IL_024d;
						case 12:
							obj2 = null;
							goto IL_0368;
						case 6:
							obj2 = storyInfo2.triggerGroups;
							goto IL_0368;
						case 4:
							num2 = ((<i>5__3 < ((Story)(self)).StoryInfo.triggerGroups.Count) ? 14 : 18);
							continue;
						case 7:
						{
							int num3 = <i>5__3;
							<i>5__3 = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_02a7;
						}
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0141;
						case 9:
						{
							StoryInfo storyInfo = ((Story)(story2)).StoryInfo;
							if (storyInfo == null)
							{
								storyInfo2 = storyInfo;
								num2 = 5;
							}
							else
							{
								storyInfo2 = storyInfo;
								num2 = 6;
							}
							continue;
						}
						case 0:
							<success>5__2 = (byte)(0) != 0;
							goto IL_024d;
						case 16:
							if (((Story)(self)).StoryInfo.triggerGroups.Count != 0)
							{
								num2 = 15;
								continue;
							}
							goto IL_00a2;
						default:
						{
							<success>5__2 = (byte)(1) != 0;
							Story story = self;
							if (story == null)
							{
								story2 = story;
								num2 = 12;
							}
							else
							{
								story2 = story;
								num2 = 9;
							}
							continue;
						}
						case 11:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 0;
								continue;
							}
							goto IL_024d;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 18:
							{
								flag = <success>5__2;
								break;
							}
							IL_00a2:
							num2 = 8;
							continue;
							IL_0368:
							obj = obj2;
							num2 = 13;
							continue;
							IL_024d:
							num2 = 7;
							continue;
							IL_0141:
							num2 = 11;
							continue;
							IL_02a7:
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

		[EntitySystem]
		public static void Destroy(this Story self)
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action();
					return;
				}
				System.Action action2 = ((Story)(self)).OnStoryDisposed;
				((Story)(self)).OnStoryDisposed = (System.Action)(null);
				((Story)(self)).IsGMPlayback = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				if (action2 == null)
				{
					action = action2;
					num = 1;
				}
				else
				{
					action = action2;
					num = 2;
				}
			}
		}

		public static void Start(this Story self)
		{
						goto __obf_state_170_default;
			__obf_state_170_1:
				((Story)(self)).RunDefaultGroup();
				self.IsInit = (byte)(1) != 0;
				Log.Info((string)(ZString.Format((string)("[Story]Story start:{0}"), (((Story)(self)).StoryId))));
				StorySystem.PreloadConfiguredStory((Story)(self));
				return;
			__obf_state_170_default:
				if (!self.IsInit)
				{
					goto __obf_state_170_1;
				}
				return;


		}

		private static void PreloadConfiguredStory(this Story self)
		{
			CrossStagePreloadStory crossStagePreloadStory = default;
			int num2 = default;
			StoryComponent storyComponent = default;
						goto __obf_state_171_default;
			__obf_state_171_default:
				crossStagePreloadStory = ((TbCrossStagePreloadStory)(((Tables)(CfgManager.tables)).TbCrossStagePreloadStory)).GetOrDefault((((Story)(self)).StoryId));
				if (crossStagePreloadStory == null)
				{
					return;
				}
				goto __obf_state_171_3;
			__obf_state_171_5:
				num2 = ((CrossStagePreloadStory)(crossStagePreloadStory)).PreloadStoryId;
				storyComponent = ((Entity)(self)).GetParent<StoryComponent>();
				if (storyComponent == null)
				{
					return;
				}
				goto __obf_state_171_0;
			__obf_state_171_8:
				if (((StoryComponent)(storyComponent)).ContainsPrepareStory((num2)))
				{
					return;
				}
				goto __obf_state_171_6;
			__obf_state_171_0:
				if (((StoryComponent)(storyComponent)).ContainsStory((num2)))
				{
					return;
				}
				goto __obf_state_171_4;
			__obf_state_171_1:
				if (!((StoryComponent)(storyComponent)).RegisterCrossStagePreload((num2)))
				{
					return;
				}
				goto IL_00fe;
			__obf_state_171_2:
				if (((CrossStagePreloadStory)(crossStagePreloadStory)).PreloadStoryId != ((Story)(self)).StoryId)
				{
					goto __obf_state_171_5;
				}
				return;
			__obf_state_171_4:
				if (((CrossStagePreloadStory)(crossStagePreloadStory)).CrossStage)
				{
					goto __obf_state_171_1;
				}
				goto IL_00fe;
			__obf_state_171_3:
				if (((CrossStagePreloadStory)(crossStagePreloadStory)).PreloadStoryId > 0)
				{
					goto __obf_state_171_2;
				}
				return;
			__obf_state_171_6:
				{
					Log.Info((string)(ZString.Format((string)("[Story][Preload] trigger={0} target={1} crossStage={2}"), (((Story)(self)).StoryId), (num2), ((((CrossStagePreloadStory)(crossStagePreloadStory)).CrossStage ? ((byte)1) : ((byte)0))) != 0)));
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					Evt_PreloadStoryResources evt_PreloadStoryResources = new Evt_PreloadStoryResources
					{
						StoryIdsList = new List<List<int>>
						{
							new List<int> { num2 }
						}
					};
					TraceRt.ViewEnter((51307852));
					ETTask eTTask = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_PreloadStoryResources));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}
			IL_00fe:
				goto __obf_state_171_8;


		}

		public static void PauseStory(this Story self)
		{
			int num = 1;
			int num2 = default;
			TriggerGroupInfo triggerGroupInfo = default;
			TriggerGraph current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Story)(self)).StoryInfo != null)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0180;
				case 0:
					triggerGroupInfo = ((Story)(self)).StoryInfo.triggerGroups[num2];
					if (triggerGroupInfo.enabled)
					{
						num = 2;
						break;
					}
					goto IL_0189;
				case 2:
					{
						List<TriggerGraph>.Enumerator enumerator = triggerGroupInfo.graphs.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00ca:
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00af;
										}
										num = 0;
										continue;
									case 3:
									{
										TriggerGraph triggerGraph = current;
										TraceRt.ViewEnter((90464048));
										((Graph)(triggerGraph)).Pause();
										TraceRt.ViewExit();
										break;
									}
									case 2:
										if (((Graph)(current)).isRunning)
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_00ca;
									continue;
									end_IL_00af:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_0189;
					}
					IL_0189:
					num = 1;
					goto IL_016f;
					IL_0180:
					num = 0;
					goto IL_016f;
					IL_016f:
					switch (num)
					{
					case 0:
						break;
					default:
						goto IL_01af;
					}
					if (num2 < ((Story)(self)).StoryInfo.triggerGroups.Count)
					{
						num = 0;
						break;
					}
					return;
					IL_01af:
					num2 += 1;
					goto IL_0180;
				}
			}
		}

		public static bool IsPaused(this Story self)
		{
			int num = 2;
			TriggerGroupInfo current = default;
			TriggerGraph current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((Story)(self)).StoryInfo != null) ? 1 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
				{
					List<TriggerGroupInfo>.Enumerator enumerator = ((Story)(self)).StoryInfo.triggerGroups.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
								if (!enumerator.MoveNext())
								{
									break;
								}
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current.enabled)
										{
											goto IL_0082;
										}
										break;
									case 0:
									{
										List<TriggerGraph>.Enumerator enumerator2 = current.graphs.GetEnumerator();
										try
										{
											while (true)
											{
												IL_00e0:
												num = 4;
												while (true)
												{
													switch (num)
													{
													default:
														current2 = enumerator2.Current;
														if (current2 != null)
														{
															num = 1;
															continue;
														}
														break;
													case 0:
														return (byte)(1) != 0;
													case 4:
														if (enumerator2.MoveNext())
														{
															num = 2;
															continue;
														}
														goto end_IL_00c3;
													case 1:
														if (((Graph)(current2)).isRunning)
														{
															num = 3;
															continue;
														}
														break;
													case 3:
														if (((Graph)(current2)).isPaused)
														{
															num = 0;
															continue;
														}
														break;
													}
													goto IL_00e0;
													continue;
													end_IL_00c3:
													break;
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									}
									break;
									IL_0082:
									num = 0;
								}
								continue;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}

		public static void ResumeStory(this Story self)
		{
			switch (0)
			{
			default:
			{
				List<TriggerGroupInfo>.Enumerator enumerator = ((Story)(self)).StoryInfo.triggerGroups.GetEnumerator();
				try
				{
					TriggerGroupInfo current = default;
					TriggerGraph current2 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current.enabled)
								{
									goto IL_0062;
								}
								break;
							case 1:
							{
								List<TriggerGraph>.Enumerator enumerator2 = current.graphs.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00fc:
										num = 2;
										while (true)
										{
											switch (num)
											{
											default:
												current2 = enumerator2.Current;
												if (current2 != null)
												{
													num = 1;
													continue;
												}
												break;
											case 0:
											{
												TriggerGraph triggerGraph = current2;
												TraceRt.ViewEnter((254928355));
												((Graph)(triggerGraph)).Resume();
												TraceRt.ViewExit();
												break;
											}
											case 2:
												if (enumerator2.MoveNext())
												{
													num = 3;
													continue;
												}
												goto end_IL_0091;
											case 4:
												if (((Graph)(current2)).isPaused)
												{
													num = 0;
													continue;
												}
												break;
											case 1:
												if (((Graph)(current2)).isRunning)
												{
													num = 4;
													continue;
												}
												break;
											}
											goto IL_00fc;
											continue;
											end_IL_0091:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								break;
							}
							}
							break;
							IL_0062:
							num = 1;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static void RunDefaultGroup(this Story self)
		{
			int num2 = default;
			TriggerGroupInfo triggerGroupInfo = default;
			TriggerGroup triggerGroup = default;
						goto __obf_state_172_default;
			__obf_state_172_5:
				num2 += 1;
				goto IL_0064;
			__obf_state_172_4:
				if (num2 >= ((Story)(self)).StoryInfo.triggerGroups.Count)
				{
					return;
				}
				goto __obf_state_172_1;
			__obf_state_172_default:
				num2 = 0;
				goto IL_0064;
			__obf_state_172_1:
				triggerGroupInfo = ((Story)(self)).StoryInfo.triggerGroups[num2];
				if (triggerGroupInfo.enabled)
				{
					goto __obf_state_172_2;
				}
				goto IL_00a5;
			__obf_state_172_3:
				((TriggerGroup)(triggerGroup)).Run();
				goto IL_00a5;
			__obf_state_172_2:
				{
					triggerGroup = ((Story)(self)).CreateTriggerGroup((triggerGroupInfo.id));
					if (triggerGroup != null)
					{
						goto __obf_state_172_3;
					}
					goto IL_00a5;
				}
			IL_0064:
				goto __obf_state_172_4;
			IL_00a5:
				goto __obf_state_172_5;


		}

		public static TriggerGroup CreateTriggerGroup(this Story self, int triggerGroupId)
		{
			int num = 0;
			TriggerGroup triggerGroup2;
			while (true)
			{
				switch (num)
				{
				default:
					triggerGroup2 = ((Story)(self)).GetTriggerGroup((triggerGroupId));
					if (triggerGroup2 == null)
					{
						goto IL_0016;
					}
					break;
				case 1:
				{
					TriggerGroupInfo triggerGroupInfo = ((Story)(self)).GetTriggerGroupInfo((triggerGroupId));
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Add((819237839), (-660383875))));
					TriggerGroup triggerGroup = ((Entity)(self)).AddChild<TriggerGroup, TriggerGroupInfo>((TriggerGroupInfo)(triggerGroupInfo), (((byte)num2)) != 0);
					TraceRt.ViewExit();
					triggerGroup2 = triggerGroup;
					((Story)(self)).TriggerGroups.Add(triggerGroup2);
					((TriggerGroup)(triggerGroup2)).Init();
					List<TriggerGraph>.Enumerator enumerator = ((TriggerGroup)(triggerGroup2)).TriggerGraphs.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0172:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_00c6;
								}
								TriggerGraph current = enumerator.Current;
								int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
								Action<FlowNode> action = self.OnGraphCmdNodeFinished;
								TraceRt.ViewEnter((177590526));
								((Graph)(current)).RegisterEvent((GraphEventDef)(num3), (Action<FlowNode>)(action));
								TraceRt.ViewExit();
								int num4 = 2;
								Action<FlowNode> action2 = self.OnGraphNodeTriggered;
								TraceRt.ViewEnter((524282995));
								((Graph)(current)).RegisterEvent((GraphEventDef)(num4), (Action<FlowNode>)(action2));
								TraceRt.ViewExit();
								goto IL_0172;
								continue;
								end_IL_00c6:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				}
				break;
				IL_0016:
				num = 1;
			}
			return triggerGroup2;
		}

		public static TriggerGroup GetTriggerGroup(this Story self, int triggerGroupId)
		{
			int num2 = default;
						goto __obf_state_173_default;
			__obf_state_173_1:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_008d;
			__obf_state_173_0:
				{
					TriggerGroup triggerGroup = ((Story)(self)).TriggerGroups[num2];
					if (((TriggerGroup)(triggerGroup)).GroupInfo.id == triggerGroupId)
					{
						return triggerGroup;
					}
					goto __obf_state_173_1;
				}
			__obf_state_173_3:
				if (num2 < ((Story)(self)).TriggerGroups.Count)
				{
					goto __obf_state_173_0;
				}
				return null;
			__obf_state_173_default:
				{
					num2 = 0;
					goto IL_008d;
				}
			IL_008d:
				goto __obf_state_173_3;


		}

		public static TriggerGroupInfo GetTriggerGroupInfo(this Story self, int triggerGroupId)
		{
			int num2 = default;
						goto __obf_state_174_default;
			__obf_state_174_3:
				if (num2 < ((Story)(self)).StoryInfo.triggerGroups.Count)
				{
					goto __obf_state_174_2;
				}
				return null;
			__obf_state_174_0:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0026;
			__obf_state_174_default:
				num2 = 0;
				goto IL_0026;
			__obf_state_174_2:
				{
					TriggerGroupInfo triggerGroupInfo = ((Story)(self)).StoryInfo.triggerGroups[num2];
					if (triggerGroupInfo.id != triggerGroupId)
					{
						goto __obf_state_174_0;
					}
					return triggerGroupInfo;
				}
			IL_0026:
				goto __obf_state_174_3;


		}

		public static void StartTriggerGroup(this Story self, int triggerGroupId)
		{
			int num = 1;
			TriggerGroup triggerGroup = default;
			while (true)
			{
				switch (num)
				{
				default:
					triggerGroup = ((Story)(self)).CreateTriggerGroup((triggerGroupId));
					if (triggerGroup == null)
					{
						return;
					}
					break;
				case 0:
					self.IsInit = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((TriggerGroup)(triggerGroup)).Run();
					return;
				}
				num = 0;
			}
		}

		public static void StopTriggerGroup(this Story self, int triggerGroupId)
		{
			int num = 1;
			TriggerGroup triggerGroup = default;
			while (true)
			{
				switch (num)
				{
				default:
					triggerGroup = ((Story)(self)).GetTriggerGroup((triggerGroupId));
					if (triggerGroup == null)
					{
						return;
					}
					break;
				case 0:
				{
					List<TriggerGraph>.Enumerator enumerator = ((TriggerGroup)(triggerGroup)).TriggerGraphs.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							TriggerGraph current = enumerator.Current;
							int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
							TraceRt.ViewEnter((ExprUtility.Xor((-1291577978), (-1441289125))));
							((Graph)(current)).Stop((((byte)num2)) != 0);
							TraceRt.ViewExit();
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		public static void StartTrigger(this Story self, int triggerGroupId, int triggerId)
		{
			TriggerGraph triggerGraph2 = default;
			TriggerGroup triggerGroup = default;
						goto __obf_state_175_default;
			__obf_state_175_1:
				self.IsInit = (byte)(1) != 0;
				triggerGraph2 = ((TriggerGroup)(triggerGroup)).GetTriggerGraph((triggerId));
				if (triggerGraph2 != null)
				{
					goto __obf_state_175_2;
				}
				return;
			__obf_state_175_default:
				triggerGroup = ((Story)(self)).CreateTriggerGroup((triggerGroupId));
				if (triggerGroup == null)
				{
					return;
				}
				goto __obf_state_175_1;
			__obf_state_175_2:
				{
					TriggerGraph triggerGraph = triggerGraph2;
					BlackboardSource localBlackboard = ((Story)(self)).StoryInfo.localBlackboard;
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((495503128));
					((Graph)(triggerGraph)).StartGraph((IUniAgent)(self), (IBlackboard)(localBlackboard), (Graph.UpdateMode)(num2), (Action<bool>)(null), (ETCancellationToken)(null), (((byte)num3)) != 0);
					TraceRt.ViewExit();
					return;
				}


		}

		public static void StopTrigger(this Story self, int triggerGroupId, int triggerId)
		{
			TriggerGroup triggerGroup = default;
			TriggerGraph triggerGraph = default;
						goto __obf_state_176_default;
			__obf_state_176_default:
				triggerGroup = ((Story)(self)).GetTriggerGroup((triggerGroupId));
				if (triggerGroup != null)
				{
					goto __obf_state_176_2;
				}
				return;
			__obf_state_176_1:
				{
					TriggerGraph triggerGraph2 = triggerGraph;
					int num2 = 1;
					TraceRt.ViewEnter((215206923));
					((Graph)(triggerGraph2)).Stop((((byte)num2)) != 0);
					TraceRt.ViewExit();
					return;
				}
			__obf_state_176_2:
				triggerGraph = ((TriggerGroup)(triggerGroup)).GetTriggerGraph((triggerId));
				if (triggerGraph != null)
				{
					goto __obf_state_176_1;
				}
				return;


		}

		public static void UnRegisterEvents(this Story self)
		{
			switch (0)
			{
			default:
			{
				List<TriggerGroup>.Enumerator enumerator = ((Story)(self)).TriggerGroups.GetEnumerator();
				try
				{
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						List<TriggerGraph>.Enumerator enumerator2 = ((TriggerGroup)(enumerator.Current)).TriggerGraphs.GetEnumerator();
						try
						{
							while (true)
							{
								IL_007e:
								int num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator2.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_006e;
									}
									TriggerGraph current = enumerator2.Current;
									int num2 = 1;
									Action<FlowNode> action = self.OnGraphCmdNodeFinished;
									TraceRt.ViewEnter((199341932));
									((Graph)(current)).UnRegisterEvent((GraphEventDef)(num2), (Action<FlowNode>)(action));
									TraceRt.ViewExit();
									int num3 = 2;
									Action<FlowNode> action2 = self.OnGraphNodeTriggered;
									TraceRt.ViewEnter((374418127));
									((Graph)(current)).UnRegisterEvent((GraphEventDef)(num3), (Action<FlowNode>)(action2));
									TraceRt.ViewExit();
									goto IL_007e;
									continue;
									end_IL_006e:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public unsafe static void RecordSpecialNodeCounts(this Story self, Node node = null, HashSet<Node> searchedNodes = null)
		{
			bool flag = default;
			Node current = default;
			HashSet<Node> hashSet = default;
			while (true)
			{
				switch (num)
				{
				default:
					flag = searchedNodes == null;
					if (searchedNodes == null)
					{
						num = 2;
						break;
					}
					goto IL_001c;
				case 2:
					searchedNodes = HashSetPool<Node>.Get();
					goto IL_001c;
				case 0:
					{
						List<Node>.Enumerator enumerator = ((Graph)(((Story)(self)).StoryInfo.triggerGroups[ExprUtility.Multiply((-1691519837), (0))].graphs[0])).allNodes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e6:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (!(current is StartEvent))
										{
											num = 1;
											continue;
										}
										goto IL_0113;
									case 1:
										if (!(current is CommonSkipEvent))
										{
											break;
										}
										goto IL_0113;
									case 3:
										((Story)(self)).RecordSpecialNodeCounts((Node)(current), (HashSet<Node>)(searchedNodes));
										break;
									case 0:
										{
											if (!enumerator.MoveNext())
											{
												goto end_IL_00ae;
											}
											num = 2;
											continue;
										}
										IL_0113:
										num = 3;
										continue;
									}
									goto IL_00e6;
									continue;
									end_IL_00ae:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						if (flag)
						{
							num = 2;
							goto IL_015d;
						}
						return;
					}
					IL_015d:
					while (true)
					{
						switch (num)
						{
						default:
							HashSetPool<Node>.Release((HashSet<Node>)(searchedNodes));
							return;
						case 1:
							if (((HashSet<Node>)(searchedNodes)).Contains((Node)(node)))
							{
								return;
							}
							break;
						case 0:
						{
							((HashSet<Node>)(searchedNodes)).Add((Node)(node));
							PooledObject<HashSet<Node>> pooledObject = HashSetPool<Node>.Get(out *(HashSet<Node>*)((UIntPtr)(&hashSet)));
							try
							{
								switch (0)
								{
								default:
								{
									List<Connection>.Enumerator enumerator2 = ((Node)(node)).outConnections.GetEnumerator();
									try
									{
										while (true)
										{
											IL_021f:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_0203;
													}
													num = 0;
													continue;
												}
												Connection current2 = enumerator2.Current;
												((HashSet<Node>)(hashSet)).Add((Node)(((Connection)(current2)).targetNode));
												goto IL_021f;
												continue;
												end_IL_0203:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									switch (0)
									{
									default:
									{
										HashSet<Node>.Enumerator enumerator3 = hashSet.GetEnumerator();
										try
										{
											while (true)
											{
												IL_02d2:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (!((HashSet<Node>.Enumerator*)((nint)(&enumerator3)))->MoveNext())
														{
															goto end_IL_02b1;
														}
														num = 0;
														continue;
													}
													Node node2 = ((HashSet<Node>.Enumerator*)((nint)(&enumerator3)))->Current;
													((Story)(self)).RecordSpecialNodeCounts((Node)(node2), (HashSet<Node>)(searchedNodes));
													int num2 = ((Node)(node)).CmdNodeCountCache + ((Node)(node2)).CmdNodeCountCache;
													TraceRt.ViewEnter((427439845));
													((Node)(node)).CmdNodeCountCache = (num2);
													TraceRt.ViewExit();
													goto IL_02d2;
													continue;
													end_IL_02b1:
													break;
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										num = 2;
																				goto __obf_state_177_1;
										__obf_state_177_0:
											HashSetPool<Node>.Release((HashSet<Node>)(searchedNodes));
											return;
										__obf_state_177_1:
											((HashSet<Node>)(searchedNodes)).Remove((Node)(node));
											if (flag)
											{
												goto __obf_state_177_0;
											}
											return;
										__obf_state_177_default:
											if (node is IStoryServersCmdNode)
											{
												goto __obf_state_177_3;
											}
											goto IL_038d;
										__obf_state_177_3:
											{
												int num3 = ((Node)(node)).CmdNodeCountCache;
												int num4 = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
												TraceRt.ViewEnter((112622440));
												((Node)(node)).CmdNodeCountCache = (num4);
												TraceRt.ViewExit();
												goto IL_038d;
											}
										IL_038d:
											goto __obf_state_177_1;


									}
									}
								}
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
						num = 0;
					}
					IL_001c:
					if (node == null)
					{
						num = 0;
						break;
					}
					num = 1;
					goto IL_015d;
				}
			}
		}

		public static void AddOption(this Story self, StoryCmdNodeBase node)
		{
			IStoryWithTipsNode storyWithTipsNode = default;
						goto __obf_state_178_default;
			__obf_state_178_default:
				if (!((Story)(self)).IsReviewing)
				{
					goto __obf_state_178_1;
				}
				return;
			__obf_state_178_1:
				((Story)(self)).StoryFinishInfo.TriggeredCmdNodes.Add(node.CmdNodeID);
				storyWithTipsNode = node as IStoryWithTipsNode;
				if (storyWithTipsNode != null)
				{
					goto __obf_state_178_2;
				}
				return;
			__obf_state_178_2:
				((IStoryWithTipsNode)(storyWithTipsNode)).CollectTipsData((List<IStoryTipsData>)(((Story)(self)).StoryFinishInfo.TriggeredTips));
				return;


		}

		public static void CallAllCmdNodeFinished(this Story self)
		{
			int num = 2;
			Action<StoryFinishInfo> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 3;
					continue;
				case 0:
					action(((Story)(self)).StoryFinishInfo);
					goto case 1;
				case 3:
					((Story)(self)).OnAllCmdNodeFinish = (Action<StoryFinishInfo>)(null);
					return;
				}
				Action<StoryFinishInfo> action2 = ((Story)(self)).OnAllCmdNodeFinish;
				if (action2 == null)
				{
					action = action2;
					num = 1;
				}
				else
				{
					action = action2;
					num = 0;
				}
			}
		}

		public static void OnGraphCmdNodeFinished(this Story self, FlowNode Sender)
		{
			((Story)(self)).CallAllCmdNodeFinished();
		}

		public static void OnGraphNodeTriggered(this Story self, FlowNode node)
		{
			((Story)(self)).RecordTriggeredNode((FlowNode)(node));
		}

		public static void RecordTriggeredNode(this Story self, FlowNode node)
		{
			int num = 6;
			object obj13 = default;
			int num10 = default;
			object obj14 = default;
			object obj7 = default;
			int num7 = default;
			object obj5 = default;
			StoryReviewSession storyReviewSession = default;
			INodeIndex nodeIndex3 = default;
			object obj9 = default;
			int num8 = default;
			object obj10 = default;
			INodeIndex nodeIndex = default;
			int num5 = default;
			object obj3 = default;
			object obj = default;
			int num2 = default;
			object obj2 = default;
			int num3 = default;
			INodeIndex nodeIndex2 = default;
			StoryFinishInfo storyFinishInfo = default;
			List<int> triggeredNodes = default;
			while (true)
			{
				object obj11;
				int num9;
				object obj12;
				object obj15;
				int num11;
				object obj16;
				int num12;
				object obj17;
				int num13;
				object obj18;
				switch (num)
				{
				case 19:
					obj11 = obj13;
					num9 = num10;
					obj12 = obj14;
					if (obj12 == null)
					{
						obj7 = obj12;
						num7 = num9;
						obj5 = obj11;
						num = 9;
						break;
					}
					goto IL_036a;
				case 18:
				{
					StoryReviewSession storyReviewSession2 = ((Story)(self)).ReviewSession;
					if (storyReviewSession2 == null)
					{
						storyReviewSession = storyReviewSession2;
						num = 7;
					}
					else
					{
						storyReviewSession = storyReviewSession2;
						num = 21;
					}
					break;
				}
				case 3:
				{
					object obj4 = obj5;
					int num6 = num7;
					object obj6 = obj7;
					INodeIndex obj8 = node as INodeIndex;
					if (obj8 == null)
					{
						nodeIndex3 = obj8;
						obj9 = obj6;
						num8 = num6;
						obj10 = obj4;
						num = 22;
					}
					else
					{
						nodeIndex3 = obj8;
						obj9 = obj6;
						num8 = num6;
						obj10 = obj4;
						num = 15;
					}
					break;
				}
				case 7:
					return;
				case 1:
					if (((INodeIndex)(nodeIndex)).NodeIndex < 0)
					{
						goto IL_0080;
					}
					num = 0;
					break;
				case 14:
					nodeIndex = node as INodeIndex;
					if (nodeIndex != null)
					{
						num = 1;
						break;
					}
					goto IL_0080;
				case 16:
				{
					int num4 = ((Story)(self)).StoryId;
					if (node == null)
					{
						num5 = num4;
						obj3 = "[Story][RecordNode]节点无有效 NodeIndex，跳过记录。storyId:{0}, nodeType:{1}, nodeIndex:{2}";
						num = 13;
					}
					else
					{
						num5 = num4;
						obj3 = "[Story][RecordNode]节点无有效 NodeIndex，跳过记录。storyId:{0}, nodeType:{1}, nodeIndex:{2}";
						num = 17;
					}
					break;
				}
				case 5:
					Log.Info((string)(ZString.Format((string)(obj), (num2), (string)(obj2), (num3))));
					return;
				case 2:
					if (((FlowNode)(node)).isPreparing)
					{
						return;
					}
					num = 20;
					break;
				case 22:
					obj15 = obj10;
					num11 = num8;
					obj16 = obj9;
					num12 = -1;
					goto IL_03a4;
				case 12:
					Log.Info((string)(ZString.Format((string)("[Story][RecordNode]StoryFinishInfo 为空，无法记录通路。storyId:{0}, nodeIndex:{1}"), (((Story)(self)).StoryId), (((INodeIndex)(nodeIndex)).NodeIndex))));
					return;
				case 17:
					obj17 = obj3;
					num13 = num5;
					obj18 = node.GetType().Name;
					goto IL_0346;
				case 13:
					obj17 = obj3;
					num13 = num5;
					obj18 = null;
					goto IL_0346;
				case 11:
					if (((INodeIndex)(nodeIndex2)).NodeIndex >= 0)
					{
						num = 18;
						break;
					}
					return;
				default:
					num = (((Story)(self)).IsReviewing ? 2 : 14);
					break;
				case 15:
					obj15 = obj10;
					num11 = num8;
					obj16 = obj9;
					num12 = ((INodeIndex)(nodeIndex3)).NodeIndex;
					goto IL_03a4;
				case 0:
					storyFinishInfo = ((Story)(self)).StoryFinishInfo;
					num = ((storyFinishInfo != null) ? 8 : 12);
					break;
				case 9:
					obj11 = obj5;
					num9 = num7;
					obj12 = "null";
					goto IL_036a;
				case 8:
					triggeredNodes = storyFinishInfo.TriggeredNodes;
					num = ((!triggeredNodes.Contains(((INodeIndex)(nodeIndex)).NodeIndex)) ? 4 : 10);
					break;
				case 20:
					nodeIndex2 = node as INodeIndex;
					if (nodeIndex2 != null)
					{
						num = 11;
						break;
					}
					return;
				case 21:
					((StoryReviewSession)(storyReviewSession)).OnNodeVisited((((INodeIndex)(nodeIndex2)).NodeIndex));
					return;
				case 10:
					Log.Info((string)(ZString.Format((string)("[Story][RecordNode]节点已在通路中，去重跳过。storyId:{0}, nodeIndex:{1}"), (((Story)(self)).StoryId), (((INodeIndex)(nodeIndex)).NodeIndex))));
					return;
				case 4:
					{
						triggeredNodes.Add(((INodeIndex)(nodeIndex)).NodeIndex);
						Log.Info((string)(ZString.Format((string)("[Story][RecordNode]记录通路节点。storyId:{0}, nodeIndex:{1}, nodeType:{2}, 当前通路节点数:{3}"), (((Story)(self)).StoryId), (((INodeIndex)(nodeIndex)).NodeIndex), (string)(node.GetType().Name), (triggeredNodes.Count))));
						return;
					}
					IL_036a:
					obj7 = obj12;
					num7 = num9;
					obj5 = obj11;
					num = 3;
					break;
					IL_0080:
					num = 16;
					break;
					IL_0346:
					obj14 = obj18;
					num10 = num13;
					obj13 = obj17;
					num = 19;
					break;
					IL_03a4:
					num3 = num12;
					obj2 = obj16;
					num2 = num11;
					obj = obj15;
					num = 5;
					break;
				}
			}
		}

		public static void CheckDelayShowScheduleWatchPanel(this Story self)
		{
			BlackboardSource localBlackboard = default;
			Variable<bool> variable = default;
						goto __obf_state_179_default;
			__obf_state_179_default:
				localBlackboard = ((Story)(self)).StoryInfo.localBlackboard;
				if (localBlackboard == null)
				{
					return;
				}
				goto __obf_state_179_0;
			__obf_state_179_3:
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationWatchHideItems
				{
					cleanData = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
				}));
				return;
			__obf_state_179_1:
				if (((Variable<bool>)(variable)).value)
				{
					goto __obf_state_179_3;
				}
				return;
			__obf_state_179_0:
				variable = ((IBlackboard)(localBlackboard)).GetVariable<bool>((string)("DELAY_SHOW_SCHEDULE_WATCH_PANEL"));
				if (variable != null)
				{
					goto __obf_state_179_1;
				}
				return;


		}

		public static bool IsImmortalPhoneStory(this Story self)
		{
			int num = 2;
			CTbStoryLogic cTbStoryLogic = default;
			CStoryLogicParam current = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((Story)(self)).StoryId != 0) ? 4 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 4:
					cTbStoryLogic = ((TbStoryLogic)(((Tables)(CfgManager.tables)).TbStoryLogic)).GetOrDefault((((Story)(self)).LogicID));
					num = ((cTbStoryLogic == null) ? 0 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
				{
					List<CStoryLogicParam>.Enumerator enumerator = ((CTbStoryLogic)(cTbStoryLogic)).SubStoryLogicParamList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00df:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									return ((CStoryLogicParam)(current)).StoryType == (type)3;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_00ca;
								}
								current = enumerator.Current;
								if (((CStoryLogicParam)(current)).StoryID == ((Story)(self)).StoryId)
								{
									num = 2;
									continue;
								}
								goto IL_00df;
								continue;
								end_IL_00ca:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<PrepareStory>d__23))]
		public unsafe static ETTask<bool> PrepareStory(this Story self)
		{
			<PrepareStory>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StorySystem.<PrepareStory>d__23*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
