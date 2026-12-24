namespace VGame.YIUI
{
	public static class SystemStoryUtil
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<cfg.ip_character.RoomPerformance> <>9__25_0;

			internal bool <BuildDormPlan>b__25_0(cfg.ip_character.RoomPerformance x)
			{
				return ((cfg.ip_character.RoomPerformance)(x)).AnimState == (cfg.ip_character.RoomAnimState)(11);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<PublishLobbyStory>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass10_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass10_0 obj = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 4 : 3);
						ETTask eTTask2 = default;
						Func<ETTask> func = default;
						ETTask eTTask = default;
						object obj2 = default;
						while (true)
						{
							object obj3;
							switch (num2)
							{
							case 4:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0154;
							case 0:
								obj3 = func();
								break;
							case 7:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
								return;
							case 5:
								((ETTask)(eTTask2)).GetResult();
								goto end_IL_0037;
							case 6:
								obj3 = null;
								break;
							default:
							{
								obj.prepared = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								Func<ETTask> func2 = obj.prepareTask;
								if (func2 == null)
								{
									func = func2;
									num2 = 6;
								}
								else
								{
									func = func2;
									num2 = 0;
								}
								continue;
							}
							case 1:
								eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								goto IL_0154;
							case 2:
								{
									eTTask = (ETTask)obj2;
									if (eTTask != null)
									{
										num2 = 1;
										continue;
									}
									goto end_IL_0037;
								}
								IL_0154:
								num2 = 5;
								continue;
							}
							obj2 = obj3;
							num2 = 2;
							continue;
							end_IL_0037:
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

			public bool prepared;

			public Func<ETTask> prepareTask;

			[AsyncStateMachine(typeof(<<PublishLobbyStory>b__0>d))]
			internal unsafe ETTask <PublishLobbyStory>b__0()
			{
				<<PublishLobbyStory>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<PublishDisplayStory>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass1_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass1_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 6 : 4);
						ETTask eTTask = default;
						ETTask eTTask2 = default;
						object obj3 = default;
						Func<ETTask> func = default;
						while (true)
						{
							object obj2;
							switch (num2)
							{
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0037;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_015f;
							case 7:
								eTTask2 = (ETTask)obj3;
								if (eTTask2 != null)
								{
									num2 = 2;
									continue;
								}
								goto end_IL_0037;
							default:
							{
								((DisplayComponent)(obj.displayComponent)).SetActiveStoryID((obj.logicID));
								DialogueUtil.SetCutscenePostExecutionAction((System.Action)(new System.Action(DisplayStationTemplateHelper.ClearAllActorSlots)));
								Func<ETTask> func2 = obj.prepareTask;
								if (func2 == null)
								{
									func = func2;
									num2 = 5;
								}
								else
								{
									func = func2;
									num2 = 3;
								}
								continue;
							}
							case 5:
								obj2 = null;
								break;
							case 2:
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_015f;
							case 3:
								{
									obj2 = func();
									break;
								}
								IL_015f:
								num2 = 0;
								continue;
							}
							obj3 = obj2;
							num2 = 7;
							continue;
							end_IL_0037:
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

			public DisplayComponent displayComponent;

			public int logicID;

			public Func<ETTask> prepareTask;

			[AsyncStateMachine(typeof(<<PublishDisplayStory>b__0>d))]
			internal unsafe ETTask <PublishDisplayStory>b__0()
			{
				<<PublishDisplayStory>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass49_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<PlayCharacterDetailStory>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass49_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass49_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 3 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00bf;
							default:
								obj.prepareExecuted = (byte)(1) != 0;
								eTTask = ((ETTask)(obj.prepareTask())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00bf;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00bf:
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

			public bool prepareExecuted;

			public Func<ETTask> prepareTask;

			[AsyncStateMachine(typeof(<<PlayCharacterDetailStory>b__0>d))]
			internal unsafe ETTask <PlayCharacterDetailStory>b__0()
			{
				<<PlayCharacterDetailStory>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass64_0
		{
			public cfg.ip_character.IPCharacterEnum characterIP;

			internal bool <CharacterDetailStoryInputFromWorld>b__0(IPCharacterData x)
			{
				return x.IP == characterIP;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureActivityListAsync>d__12 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 2 : 6);
					ActivityCenterComponent activityCenterComponent = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
							num2 = ((activityCenterComponent != null) ? 1 : 0);
							break;
						case 3:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 4;
								break;
							}
							goto end_IL_0030;
						case 0:
							Log.LogError((string)("[PlayLobbyStory] ActivityCenterComponent 为空，本次大厅不出活动表演"));
							goto end_IL_0030;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009e;
						case 4:
							Log.LogWarning((string)("[PlayLobbyStory] 活动列表拉取失败，本次大厅不出活动表演"));
							goto end_IL_0030;
						case 1:
							if (activityCenterComponent.HasServerState)
							{
								goto end_IL_0030;
							}
							num2 = 5;
							break;
						case 5:
							{
								eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(activityCenterComponent)).RequestActList())).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 7;
									break;
								}
								goto IL_009e;
							}
							IL_009e:
							num2 = 3;
							break;
						}
						continue;
						end_IL_0030:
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
		private struct <EnsureUnlockedCharacterPersonalStoriesAsync>d__13 : IAsyncStateMachine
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
					int num2;
					if (num == 0)
					{
						num2 = 0;
						goto IL_0135;
					}
					num2 = 1;
					CharacterComponent characterComponent = default;
					List<int> list = default;
					IPCharacterData current = default;
					while (true)
					{
						switch (num2)
						{
						default:
							characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
							if (characterComponent != null)
							{
								goto IL_0058;
							}
							goto end_IL_002d;
						case 0:
						{
							list = new List<int>();
							IEnumerator<IPCharacterData> enumerator = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(null)).GetEnumerator();
							try
							{
								while (true)
								{
									IL_00e8:
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
											current = enumerator.Current;
											if (current.PersonalStoryList == null)
											{
												num2 = 0;
												continue;
											}
											break;
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0093;
											}
											num2 = 2;
											continue;
										case 0:
											list.Add((int)current.IP);
											break;
										}
										goto IL_00e8;
										continue;
										end_IL_0093:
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
									if (num < 0)
									{
										enumerator?.Dispose();
									}
									break;
								}
							}
							num2 = 2;
							break;
						}
						}
						goto IL_0135;
						IL_0058:
						num2 = 0;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_0135:
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (list.Count == 0)
							{
								break;
							}
							num2 = 4;
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = ((ETTask<bool>)(((CharacterComponent)(characterComponent)).RequestCharacterDetailInfoList((List<int>)(list)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01a7;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a7;
						case 3:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_01a7:
							num2 = 3;
							continue;
						}
						break;
					}
					end_IL_0024:;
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
		private struct <LobbyStoryInputFromWorldAsync>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<LobbyStoryInput> <>t__builder;

			public LobbyDisplayRequest request;

			private LobbyComponent <lobbyComp>5__2;

			private YIUI_LobbyComponent <lobbyUIComp>5__3;

			private DormitoryComponent <dorm>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyStoryInput lobbyStoryInput;
				try
				{
					int num2 = num switch
					{
						1 => 9, 
						3 => 4, 
						2 => 1, 
						0 => 0, 
						4 => 6, 
						_ => 17, 
					};
					CharacterPerformanceKey characterPerformanceKey = default;
					CPerformance cPerformance = default;
					int num3 = default;
					int num4 = default;
					object obj = default;
					List<int> list = default;
					CharacterComponent characterComponent = default;
					object obj3 = default;
					int num10 = default;
					int num9 = default;
					int num8 = default;
					IReadOnlyList<CharacterPerformanceKey> readOnlyList = default;
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					IPCharacterData current = default;
					while (true)
					{
						object obj2;
						int num5;
						int num6;
						int num7;
						switch (num2)
						{
						case 10:
							Log.LogError((string)("[PlayLobbyStory] 没有可用的大厅表演人选，且保底角色也获取失败，跳过大厅剧情播放"));
							lobbyStoryInput = null;
							goto end_IL_0030;
						case 14:
						{
							int characterID = characterPerformanceKey.characterID;
							int spotID = characterPerformanceKey.spotID;
							CPerformance performance = characterPerformanceKey.performance;
							if (performance == null)
							{
								cPerformance = performance;
								num3 = spotID;
								num4 = characterID;
								obj = "[PlayLobbyStory] 大厅表演名单为空，使用保底角色 [CharacterID:{0}, SpotID:{1}, PerformID:{2}]";
								num2 = 18;
							}
							else
							{
								cPerformance = performance;
								num3 = spotID;
								num4 = characterID;
								obj = "[PlayLobbyStory] 大厅表演名单为空，使用保底角色 [CharacterID:{0}, SpotID:{1}, PerformID:{2}]";
								num2 = 16;
							}
							continue;
						}
						case 2:
							list = new List<int>();
							characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
							if (characterComponent != null)
							{
								num2 = 23;
								continue;
							}
							break;
						case 8:
						{
							Log.LogError((string)(ZString.Format((string)(obj3), (num10), (num9), (num8))));
							CharacterPerformanceKey[] array = new CharacterPerformanceKey[1];
							array[0] = characterPerformanceKey;
							readOnlyList = array;
							goto IL_05b9;
						}
						case 3:
							((ETTask<bool>)(eTTask2)).GetResult();
							eTTask2 = ((ETTask<bool>)(((LobbyComponent)(<lobbyComp>5__2)).RequestLastUsedCharacter())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_00ef;
						case 19:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<LobbyStoryInput>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							((ETTask<bool>)(eTTask2)).GetResult();
							eTTask = ((ETTask)(((DormitoryComponent)(<dorm>5__4)).RequestActivityPerformanceFlags())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_0600;
						case 13:
							num = (<>1__state = 3);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<LobbyStoryInput>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 22:
							((ETTask)(eTTask)).GetResult();
							((DormitoryComponent)(<dorm>5__4)).ComputeLobbyDisplayList((IReadOnlyList<int>)(((LobbyComponent)(<lobbyComp>5__2)).GetLastUsedCharacter()), (Func<cfg.ip_character.IPCharacterEnum, bool>)(new Func<cfg.ip_character.IPCharacterEnum, bool>(YIUI_LobbyComponentSystem.HasPerformanceForIP)), (LobbyDisplayRequest)(request));
							readOnlyList = ((YIUI_LobbyComponent)(<lobbyUIComp>5__3)).GetCharacterPerformanceKeys();
							if (readOnlyList.Count == 0)
							{
								num2 = 12;
								continue;
							}
							goto IL_05b9;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03dd;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<LobbyStoryInput>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							num2 = (YIUI_LobbyComponentSystem.TryGetFallbackPerformanceKey(out characterPerformanceKey) ? 14 : 10);
							continue;
						case 16:
							obj2 = obj;
							num5 = num4;
							num6 = num3;
							num7 = ((CPerformance)(cPerformance)).PerformId;
							goto IL_0640;
						case 21:
							((ETTask)(eTTask)).GetResult();
							eTTask2 = ((ETTask<bool>)(((DormitoryComponent)(<dorm>5__4)).RefreshDormitoryCharacterState((cfg.ip_character.IPCharacterEnum)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_0376;
						case 18:
							obj2 = obj;
							num5 = num4;
							num6 = num3;
							num7 = -1;
							goto IL_0640;
						default:
							<lobbyComp>5__2 = ((Entity)(YIUIComponent.ClientScene)).LobbyComp();
							<lobbyUIComp>5__3 = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LobbyComponent>();
							<dorm>5__4 = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp();
							eTTask = ((ETTask)(SystemStoryUtil.EnsureUnlockedCharacterPersonalStoriesAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_03dd;
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<LobbyStoryInput>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 20:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<LobbyStoryInput>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e3;
						case 4:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ef;
						case 7:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(SystemStoryUtil.EnsureActivityListAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_00e3;
						case 1:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0376;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0600;
						case 23:
							{
								IEnumerator<IPCharacterData> enumerator = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(null)).GetEnumerator();
								try
								{
									while (true)
									{
										IL_0686:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											default:
												current = enumerator.Current;
												if (current.StoryCharacterID > ExprUtility.Multiply((-1691519837), (0)))
												{
													num2 = 0;
													continue;
												}
												break;
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 2;
													continue;
												}
												goto end_IL_0671;
											case 0:
												list.Add(current.StoryCharacterID);
												break;
											}
											goto IL_0686;
											continue;
											end_IL_0671:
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
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								break;
							}
							IL_00e3:
							num2 = 21;
							continue;
							IL_00ef:
							num2 = 15;
							continue;
							IL_0376:
							num2 = 3;
							continue;
							IL_0640:
							num8 = num7;
							num9 = num6;
							num10 = num5;
							obj3 = obj2;
							num2 = 8;
							continue;
							IL_05b9:
							num2 = 2;
							continue;
							IL_03dd:
							num2 = 7;
							continue;
							IL_0600:
							num2 = 22;
							continue;
						}
						switch (0)
						{
						default:
						{
							cfg.Cultivation.EScheduleMomentType eScheduleMomentType = VGameTimeUtil.GetCurrentMomentRealtime();
							(int, int) tuple = LobbyTimeUtil.GetSceneIdAndStateId((cfg.Cultivation.EScheduleMomentType)((int)eScheduleMomentType));
							int item = tuple.Item1;
							int item2 = tuple.Item2;
							lobbyStoryInput = new LobbyStoryInput
							{
								Keys = readOnlyList,
								SceneID = item,
								StateID = item2,
								Moment = eScheduleMomentType,
								UnlockedSpecialCharacterIDs = list
							};
							break;
						}
						}
						break;
						continue;
						end_IL_0030:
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
					<lobbyComp>5__2 = null;
					<lobbyUIComp>5__3 = null;
					<dorm>5__4 = null;
					((ETAsyncTaskMethodBuilder<LobbyStoryInput>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<lobbyComp>5__2 = null;
				<lobbyUIComp>5__3 = null;
				<dorm>5__4 = null;
				((ETAsyncTaskMethodBuilder<LobbyStoryInput>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((LobbyStoryInput)(lobbyStoryInput));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<LobbyStoryInput>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayCharacterDetailStory>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> prepareTask;

			public cfg.ip_character.IPCharacterEnum characterIP;

			public string loadingPanelName;

			private <>c__DisplayClass49_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 14 : 12);
					ETTask eTTask = default;
					Func<ETTask> func = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							if (characterIP != s_characterDetailStageIP)
							{
								SystemStoryUtil.StopCharacterDetailStory();
							}
							goto IL_01b5;
						case 1:
							if (!<>8__1.prepareExecuted)
							{
								num2 = 9;
								break;
							}
							goto end_IL_0030;
						case 8:
							eTTask = ((ETTask)(SystemStoryUtil.PublishCharacterDetailStageStory((CharacterDetailStoryInput)(SystemStoryUtil.CharacterDetailStoryInputFromWorld((cfg.ip_character.IPCharacterEnum)((int)characterIP))), (string)(loadingPanelName), (Func<ETTask>)(func)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_01f5;
						case 15:
							if (SystemStoryUtil.IsStoryRunning((8006)))
							{
								num2 = 11;
								break;
							}
							goto IL_01b5;
						case 3:
							func = [AsyncStateMachine(typeof(<>c__DisplayClass49_0.<<PlayCharacterDetailStory>b__0>d))] () =>
							{
								<>c__DisplayClass49_0.<<PlayCharacterDetailStory>b__0>d obj = default;
								obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj.<>4__this = <>8__1;
								obj.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
							};
							goto IL_0108;
						case 0:
							if (!SystemStoryUtil.IsStoryRunning((8006)))
							{
								num2 = 8;
								break;
							}
							goto IL_00af;
						case 4:
							if (<>8__1.prepareTask != null)
							{
								num2 = 1;
								break;
							}
							goto end_IL_0030;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 13);
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_023f;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto IL_00af;
						case 13:
							<>8__1 = new <>c__DisplayClass49_0();
							<>8__1.prepareTask = prepareTask;
							<>8__1.prepareExecuted = (byte)(0) != 0;
							func = null;
							if (<>8__1.prepareTask != null)
							{
								num2 = 3;
								break;
							}
							goto IL_0108;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f5;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 9:
							{
								eTTask = ((ETTask)(<>8__1.prepareTask())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									break;
								}
								goto IL_023f;
							}
							IL_01b5:
							num2 = 0;
							break;
							IL_023f:
							num2 = 5;
							break;
							IL_01f5:
							num2 = 6;
							break;
							IL_00af:
							num2 = 4;
							break;
							IL_0108:
							num2 = 15;
							break;
						}
						continue;
						end_IL_0030:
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
		private struct <PlayCharacterDetailStory>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailStoryInput input;

			public string loadingPanelName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d4;
						case 2:
							eTTask = ((ETTask)(SystemStoryUtil.PublishCharacterDetailStageStory((CharacterDetailStoryInput)(input), (string)(loadingPanelName), (Func<ETTask>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00d4;
						case 5:
							if (SystemStoryUtil.IsStoryRunning((8006)))
							{
								break;
							}
							num2 = 2;
							continue;
						default:
							if (input == null)
							{
								break;
							}
							num2 = 5;
							continue;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d4:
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
		private struct <PlayDormitoryStory>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public cfg.ip_character.IPCharacterEnum characterIP;

			public string loadingPanelName;

			public Func<ETTask> prepareTask;

			private DormitoryComponent <dorm>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 9 : 6);
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					DisplayStoryPlan displayStoryPlan = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 9:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b0;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							<dorm>5__2 = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp();
							((DormitoryComponent)(<dorm>5__2)).MarkEnterDormPresentation((cfg.ip_character.IPCharacterEnum)((int)characterIP));
							displayStoryPlan = SystemStoryUtil.BuildDormPlan((DormStoryInput)(SystemStoryUtil.DormStoryInputFromWorld((cfg.ip_character.IPCharacterEnum)((int)characterIP))));
							if (displayStoryPlan != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_00ac;
						case 1:
							if (characterIP != cfg.ip_character.IPCharacterEnum.None)
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01de;
						default:
							num2 = ((num == (1)) ? 4 : 1);
							continue;
						case 2:
							eTTask2 = ((ETTask)(SystemStoryUtil.PublishDisplayStory((DisplayStoryPlan)(displayStoryPlan), (string)(loadingPanelName), (Func<ETTask>)(prepareTask), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01b0;
						case 10:
							((ETTask)(eTTask2)).GetResult();
							goto IL_00ac;
						case 8:
							eTTask = ((ETTask<bool>)(((DormitoryComponent)(<dorm>5__2)).RefreshDormitoryCharacterState((cfg.ip_character.IPCharacterEnum)((int)characterIP)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_01de;
						case 0:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00ac:
							num2 = 8;
							continue;
							IL_01de:
							num2 = 0;
							continue;
							IL_01b0:
							num2 = 10;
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
					<dorm>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<dorm>5__2 = null;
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
		private struct <PlayDormitoryStory>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormStoryInput input;

			public string loadingPanelName;

			public Func<ETTask> prepareTask;

			public bool isGMPlayback;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 0);
					DisplayStoryPlan displayStoryPlan = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							displayStoryPlan = SystemStoryUtil.BuildDormPlan((DormStoryInput)(input));
							if (displayStoryPlan == null)
							{
								break;
							}
							num2 = 2;
							continue;
						case 2:
							eTTask = ((ETTask)(SystemStoryUtil.PublishDisplayStory((DisplayStoryPlan)(displayStoryPlan), (string)(loadingPanelName), (Func<ETTask>)(prepareTask), ((isGMPlayback ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_004d;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004d:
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
		private struct <PlayLobbyStory>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyDisplayRequest request;

			public string loadingPanelName;

			public Func<ETTask> prepareTask;

			private bool <published>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 3;
					LobbyDisplayRequest lobbyDisplayRequest = default;
					DormitoryComponent dormitoryComponent = default;
					object obj2 = default;
					ETTask<LobbyStoryInput> eTTask2 = default;
					ETTask<bool> eTTask = default;
					LobbyStoryInput lobbyStoryInput = default;
					LobbyComponent lobbyComponent2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 7:
							request = lobbyDisplayRequest;
							goto IL_0089;
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 4;
								continue;
							}
							break;
						case 5:
							<published>5__2 = (byte)(0) != 0;
							break;
						case 1:
							if (SystemStoryUtil.IsStoryRunning((((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID)))
							{
								goto end_IL_002b;
							}
							num2 = 5;
							continue;
						case 4:
						{
							DormitoryComponent dormitoryComponent2 = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp();
							if (dormitoryComponent2 == null)
							{
								dormitoryComponent = dormitoryComponent2;
								num2 = 2;
							}
							else
							{
								dormitoryComponent = dormitoryComponent2;
								num2 = 0;
							}
							continue;
						}
						case 0:
							obj = ((DormitoryComponent)(dormitoryComponent)).ConsumePendingLobbyDisplayRequest();
							goto IL_0147;
						case 6:
							lobbyDisplayRequest = (LobbyDisplayRequest)obj2;
							if (request == null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0089;
						case 2:
							{
								obj = null;
								goto IL_0147;
							}
							IL_0147:
							obj2 = obj;
							num2 = 6;
							continue;
							IL_0089:
							num2 = 1;
							continue;
						}
						try
						{
							num2 = ((num == 0) ? 0 : 2);
							while (true)
							{
								switch (num2)
								{
								case 8:
									num = (<>1__state = 0);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 5:
									eTTask = ((ETTask<bool>)(SystemStoryUtil.PublishLobbyStory((LobbyStoryInput)(lobbyStoryInput), (string)(loadingPanelName), (Func<ETTask>)(prepareTask), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 7;
										continue;
									}
									goto IL_02d0;
								case 4:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02d0;
								default:
									num2 = ((num == (1)) ? 4 : 6);
									continue;
								case 0:
									eTTask2 = (ETTask<LobbyStoryInput>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_01c9;
								case 3:
									lobbyStoryInput = ((ETTask<LobbyStoryInput>)(eTTask2)).GetResult();
									if (lobbyStoryInput != null)
									{
										num2 = 5;
										continue;
									}
									break;
								case 6:
									eTTask2 = ((ETTask<LobbyStoryInput>)(SystemStoryUtil.LobbyStoryInputFromWorldAsync((LobbyDisplayRequest)(request)))).GetAwaiter();
									if (!((ETTask<LobbyStoryInput>)(eTTask2)).IsCompleted)
									{
										num2 = 8;
										continue;
									}
									goto IL_01c9;
								case 7:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 1:
									{
										bool flag = ((ETTask<bool>)(eTTask)).GetResult();
										<published>5__2 = flag;
										break;
									}
									IL_01c9:
									num2 = 3;
									continue;
									IL_02d0:
									num2 = 1;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 1:
									((LobbyComponent)(lobbyComponent2)).FailFirstDisplay((string)("大厅剧情未能进入播放"));
									break;
								case 3:
									if (!<published>5__2)
									{
										num2 = 0;
										continue;
									}
									break;
								default:
									if (num < 0)
									{
										num2 = 3;
										continue;
									}
									break;
								case 4:
									break;
								case 0:
								{
									LobbyComponent lobbyComponent = ((Entity)(YIUIComponent.ClientScene)).LobbyComp();
									if (lobbyComponent == null)
									{
										lobbyComponent2 = lobbyComponent;
										num2 = 4;
									}
									else
									{
										lobbyComponent2 = lobbyComponent;
										num2 = 1;
									}
									continue;
								}
								}
								break;
							}
						}
						break;
						continue;
						end_IL_002b:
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
		private struct <PlayLobbyStory>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyStoryInput input;

			public string loadingPanelName;

			public Func<ETTask> prepareTask;

			public bool isGMPlayback;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (SystemStoryUtil.IsStoryRunning((((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID)))
							{
								break;
							}
							num2 = 3;
							continue;
						case 3:
							eTTask = ((ETTask<bool>)(SystemStoryUtil.PublishLobbyStory((LobbyStoryInput)(input), (string)(loadingPanelName), (Func<ETTask>)(prepareTask), ((isGMPlayback ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0095;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0095;
						case 0:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0095:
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
		private struct <PlayPVPEntryStory>d__68 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string loadingPanelName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 5 : 2);
					ETTask eTTask = default;
					PVPEntryStoryInput pVPEntryStoryInput = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							pVPEntryStoryInput = SystemStoryUtil.PVPEntryStoryInputFromWorld();
							if (pVPEntryStoryInput == null)
							{
								break;
							}
							num2 = 3;
							continue;
						case 3:
							eTTask = ((ETTask)(SystemStoryUtil.PublishPVPEntryStory((PVPEntryStoryInput)(pVPEntryStoryInput), (string)(loadingPanelName)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0098;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0098;
						default:
							if (!SystemStoryUtil.IsStoryRunning((8002)))
							{
								num2 = 4;
								continue;
							}
							break;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0098:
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
		private struct <PlayPVPEntryStory>d__69 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPEntryStoryInput input;

			public string loadingPanelName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cc;
						case 2:
							eTTask = ((ETTask)(SystemStoryUtil.PublishPVPEntryStory((PVPEntryStoryInput)(input), (string)(loadingPanelName)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00cc;
						default:
							if (!SystemStoryUtil.IsStoryRunning((ExprUtility.Add((-881992107), (882000109)))))
							{
								num2 = 2;
								continue;
							}
							break;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00cc:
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
		private struct <PublishCharacterDetailStageStory>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailStoryInput input;

			public string loadingPanelName;

			public Func<ETTask> prepareTask;

			private VGame.Core.Pool.PooledObject<List<int>> <__preloadCharacterIds>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_00a7;
					}
					int num2 = 1;
					int num3 = default;
					StageContext stageContext = default;
					List<int> list = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num3 = 8006;
							StageManager.SetContext((num3), (StageContext)(stageContext));
							s_characterDetailStageIP = input.IP;
							<__preloadCharacterIds>5__2 = VGame.Core.Pool.ListPool<int>.Get(out list);
							break;
						default:
							stageContext = SystemStoryUtil.BuildCharacterDetailStageContext((CharacterDetailStoryInput)(input));
							if (stageContext != null)
							{
								goto IL_0079;
							}
							goto end_IL_002d;
						}
						goto IL_00a7;
						IL_0079:
						num2 = 0;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_00a7:
					try
					{
						num2 = ((num != 0) ? 2 : 3);
						int num4 = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								SystemStoryUtil.CollectPreloadCharacterId((StageContext)(stageContext), (string)("Story"), (List<int>)(list));
								SystemStoryUtil.CollectPreloadCharacterId((StageContext)(stageContext), (string)("Battle"), (List<int>)(list));
								num4 = 1;
								goto IL_0159;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01e4;
							case 1:
								SystemStoryUtil.CollectPreloadCharacterId((StageContext)(stageContext), (string)(SystemStoryUtil.AttachmentSlotKey((string)("Story"), (num4))), (List<int>)(list));
								SystemStoryUtil.CollectPreloadCharacterId((StageContext)(stageContext), (string)(SystemStoryUtil.AttachmentSlotKey((string)("Battle"), (num4))), (List<int>)(list));
								num4 += 1;
								goto IL_0159;
							case 5:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_PlayLogicStory evt_PlayLogicStory = new Evt_PlayLogicStory(new LogicStartArgs(num3, (ESystemType)(0), 0, ExprUtility.Multiply((-1691519837), (0)), null, null, null, null, null, (byte)(0) != 0), list)
								{
									PlayMode = (EStoryPlayMode)(1),
									DisposeMode = (EStoryDisposeMode)2,
									LoadingPanelName = loadingPanelName,
									PrepareTask = prepareTask
								};
								TraceRt.ViewEnter((262990576));
								ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_PlayLogicStory));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_01e4;
							}
							case 6:
								num2 = ((num4 > 2) ? 4 : 1);
								continue;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01e4:
								num2 = 0;
								continue;
								IL_0159:
								num2 = 6;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<__preloadCharacterIds>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__preloadCharacterIds>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__preloadCharacterIds>5__2 = default;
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
		private struct <PublishDisplayStory>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> prepareTask;

			public DisplayStoryPlan plan;

			public bool isGMPlayback;

			public string loadingPanelName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					<>c__DisplayClass1_0 obj = default;
					Dictionary<int, Dictionary<string, object>> storyBlackBoardParams = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							obj.logicID = plan.LogicID;
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_PlayLogicStory evt_PlayLogicStory = new Evt_PlayLogicStory(new LogicStartArgs(obj.logicID, (ESystemType)(0), 0, 0, null, null, null, null, storyBlackBoardParams, (byte)(0) != 0)
							{
								IsGMPlayback = isGMPlayback
							}, plan.PreloadCharacterIds)
							{
								PlayMode = (EStoryPlayMode)(1),
								DisposeMode = (EStoryDisposeMode)2,
								LoadingPanelName = loadingPanelName,
								PrepareTask = obj.<PublishDisplayStory>b__0
							};
							TraceRt.ViewEnter((107220015));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_PlayLogicStory));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_020b;
						}
						default:
							obj = new <>c__DisplayClass1_0();
							obj.prepareTask = prepareTask;
							obj.displayComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DisplayComponent>();
							((DisplayComponent)(obj.displayComponent)).AddContext((plan.LogicID), (DisplayContext)(plan.Context), (((byte)(0))) != 0);
							SystemStoryUtil.LogDisplayContext((DisplayStoryPlan)(plan));
							storyBlackBoardParams = null;
							if (plan.Blackboard != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_015d;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020b;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							storyBlackBoardParams = new Dictionary<int, Dictionary<string, object>> { { plan.LogicID, plan.Blackboard } };
							goto IL_015d;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_020b:
							num2 = 4;
							continue;
							IL_015d:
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
		private struct <PublishLobbyStory>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Func<ETTask> prepareTask;

			public LobbyStoryInput input;

			public string loadingPanelName;

			public bool isGMPlayback;

			private <>c__DisplayClass10_0 <>8__1;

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
					ETTask eTTask = default;
					DisplayStoryPlan displayStoryPlan = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							<>8__1.prepared = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(SystemStoryUtil.PublishDisplayStory((DisplayStoryPlan)(displayStoryPlan), (string)(loadingPanelName), (Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<>c__DisplayClass10_0.<<PublishLobbyStory>b__0>d))] () =>
							{
								<>c__DisplayClass10_0.<<PublishLobbyStory>b__0>d obj = default;
								obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj.<>4__this = <>8__1;
								obj.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
							})), ((isGMPlayback ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0051;
						default:
							<>8__1 = new <>c__DisplayClass10_0();
							<>8__1.prepareTask = prepareTask;
							displayStoryPlan = SystemStoryUtil.BuildLobbyPlan((LobbyStoryInput)(input));
							num2 = ((displayStoryPlan == null) ? 4 : 0);
							continue;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0051;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								flag = <>8__1.prepared;
								break;
							}
							IL_0051:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <PublishPVPEntryStory>d__71 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPEntryStoryInput input;

			public string loadingPanelName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 2);
					DisplayStoryPlan displayStoryPlan = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							displayStoryPlan = SystemStoryUtil.BuildPVPEntryPlan((PVPEntryStoryInput)(input));
							if (displayStoryPlan == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = ((ETTask)(SystemStoryUtil.PublishDisplayStory((DisplayStoryPlan)(displayStoryPlan), (string)(loadingPanelName), (Func<ETTask>)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_010b;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010b;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_010b:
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
		private struct <ReloadCharacterDetailStageStory>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public cfg.ip_character.IPCharacterEnum characterIP;

			private VGame.Core.Pool.PooledObject<List<int>> <__preloadCharacterIds>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_00ff;
					}
					int num2 = 2;
					StageContext stageContext = default;
					List<int> list = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num2 = (SystemStoryUtil.IsStoryRunning((8006)) ? 3 : 1);
							continue;
						case 1:
							Log.LogError((string)("[CharacterDetailStage] 剧情 {0} 未运行，无法 Reload"), (8006));
							goto end_IL_0030;
						case 3:
							StageManager.SetContext((8006), (StageContext)(stageContext));
							s_characterDetailStageIP = characterIP;
							<__preloadCharacterIds>5__2 = VGame.Core.Pool.ListPool<int>.Get(out list);
							break;
						default:
							stageContext = SystemStoryUtil.BuildCharacterDetailStageContext((CharacterDetailStoryInput)(SystemStoryUtil.CharacterDetailStoryInputFromWorld((cfg.ip_character.IPCharacterEnum)((int)characterIP))));
							if (stageContext == null)
							{
								goto end_IL_0030;
							}
							num2 = 0;
							continue;
						}
						goto IL_00ff;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_00ff:
					try
					{
						num2 = ((num != 0) ? 4 : 0);
						ETTask eTTask = default;
						int num3 = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_RefreshRunningStoryResources evt_RefreshRunningStoryResources = new Evt_RefreshRunningStoryResources(8006, list);
								TraceRt.ViewEnter((501140178));
								ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_RefreshRunningStoryResources));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01e5;
							}
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								SystemStoryUtil.CollectPreloadCharacterId((StageContext)(stageContext), (string)("Story"), (List<int>)(list));
								SystemStoryUtil.CollectPreloadCharacterId((StageContext)(stageContext), (string)("Battle"), (List<int>)(list));
								num3 = 1;
								goto IL_019b;
							case 6:
								num2 = ((num3 > 2) ? 1 : 3);
								continue;
							case 3:
								SystemStoryUtil.CollectPreloadCharacterId((StageContext)(stageContext), (string)(SystemStoryUtil.AttachmentSlotKey((string)("Story"), (num3))), (List<int>)(list));
								SystemStoryUtil.CollectPreloadCharacterId((StageContext)(stageContext), (string)(SystemStoryUtil.AttachmentSlotKey((string)("Battle"), (num3))), (List<int>)(list));
								num3 += 1;
								goto IL_019b;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01e5;
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									SystemStoryUtil.ReloadCharacterDetailStory();
									break;
								}
								IL_01e5:
								num2 = 5;
								continue;
								IL_019b:
								num2 = 6;
								continue;
							}
							break;
						}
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
									goto IL_0305;
								}
								break;
							case 0:
								((IDisposable)<__preloadCharacterIds>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0305:
							num2 = 0;
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__preloadCharacterIds>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__preloadCharacterIds>5__2 = default;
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
		private struct <SwitchCharacterDetailStory>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public cfg.ip_character.IPCharacterEnum characterIP;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(SystemStoryUtil.ReloadCharacterDetailStageStory((cfg.ip_character.IPCharacterEnum)((int)characterIP)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d7;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d7;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d7:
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

		public const int CharacterDetailStageLogicID = 8006;

		private static cfg.ip_character.IPCharacterEnum s_characterDetailStageIP = (cfg.ip_character.IPCharacterEnum)(0);

		private const string StageCameraActorKey = "Camera";

		private const string StageStoryActorKey = "Story";

		private const string StageBattleActorKey = "Battle";

		private static readonly string[] s_characterDetailFaceBlendShapesToReset;

		private const int StageAttachmentSlotCount = 2;

		private const string StageDissolveActorKey = "Dissolve";

		private static readonly string[] StageCameraIdleStates;

		private static readonly int[] StageCameraIdleStateHashes;

		private static readonly Dictionary<string, string> s_characterDetailReloadRedirects;

		private const bool CharacterDetailSceneProps = true;

		private const bool CharacterDetailDualInstance = true;

		private const int XuanXiaoZhiStoryCharacterID = 11505000;

		private const string XuanXiaoZhiStoryPrefabPath = "Characters/XuanXiaoZhi_11505000.prefab";

		private const string OverrideControllerExt = ".overrideController";

		private static readonly string[] s_singleInstanceSuffixes;

		private static readonly string[] s_dualInstanceSuffixes;

		public const int PVPEntryLogicID = 8002;

		private const string PVPEntryCutscenePath = "Display/DisplayCutscene_PVP_FakeCultivation.prefab";

		private static readonly int[] PVPEntrySlotIndices;

		public static int DormStoryLogicID => ((cfg.ip_character.TbIPCharacterCONST)(((Tables)(CfgManager.tables)).TbIPCharacterCONST)).DormStoryID;

		private unsafe static void LogDisplayContext(DisplayStoryPlan plan)
		{
			if (plan == null)
			{
				return;
			}
			int num = 0;
			DisplayContext context = default;
			List<string> list = default;
			DisplaySlotContext value = default;
			object obj5 = default;
			object obj4 = default;
			int num3 = default;
			object obj2 = default;
			List<string> list3 = default;
			DisplayCameraContext value3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					context = plan.Context;
					num = ((context != null) ? 1 : 2);
					break;
				case 2:
					Log.LogInfo((string)(ZString.Format((string)("[PublishDisplayStory] LogicID:{0}, DisplayContext 为空"), (plan.LogicID))));
					return;
				case 1:
				{
					VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out list);
					try
					{
						switch (0)
						{
						}
						list.Add(ZString.Format((string)("[PublishDisplayStory] LogicID:{0}, DisplayContext:"), (plan.LogicID)));
						list.Add(ZString.Format((string)("  Slots({0}):"), (((DisplayContext)(context)).Slots.Count)));
						Dictionary<int, DisplaySlotContext>.Enumerator enumerator = ((DisplayContext)(context)).Slots.GetEnumerator();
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
											value = enumerator.Current.Value;
											if (value != null)
											{
												goto IL_0100;
											}
											break;
										case 0:
										{
											list.Add(ZString.Format((string)("    [Slot:{0}, CharacterID:{1}]"), (((DisplaySlotContext)(value)).SlotIndex), (((DisplaySlotContext)(value)).CharacterID)));
											Dictionary<EDisplayAnimState, string>.Enumerator enumerator2 = ((DisplaySlotContext)(value)).CutscenePaths.GetEnumerator();
											try
											{
												while (true)
												{
													IL_01d5:
													num = 0;
													while (true)
													{
														List<string> list2;
														object obj;
														int num2;
														object obj3;
														string text;
														switch (num)
														{
														default:
														{
															KeyValuePair<EDisplayAnimState, string> current = enumerator2.Current;
															((DisplaySlotContext)(value)).StationTemplatePaths.TryGetValue(current.Key, out var value2);
															list2 = list;
															obj = "      {0}: Cutscene={1}, StationTemplate={2}";
															num2 = (int)current.Key;
															obj3 = current.Value;
															text = value2;
															if (text == null)
															{
																obj5 = text;
																obj4 = obj3;
																num3 = num2;
																obj2 = obj;
																list3 = list2;
																num = 2;
																continue;
															}
															break;
														}
														case 0:
															if (enumerator2.MoveNext())
															{
																num = 3;
																continue;
															}
															goto end_IL_017b;
														case 2:
															list2 = list3;
															obj = obj2;
															num2 = num3;
															obj3 = obj4;
															text = "null";
															break;
														case 1:
															goto IL_0204;
														}
														obj5 = text;
														obj4 = obj3;
														num3 = num2;
														obj2 = obj;
														list3 = list2;
														num = 1;
														continue;
														IL_0204:
														list3.Add(ZString.Format((string)(obj2), (EDisplayAnimState)(num3), (string)(obj4), (string)(obj5)));
														goto IL_01d5;
														continue;
														end_IL_017b:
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
										IL_0100:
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
						switch (0)
						{
						}
						list.Add(ZString.Format((string)("  Cameras({0}):"), (((DisplayContext)(context)).Cameras.Count)));
						Dictionary<int, DisplayCameraContext>.Enumerator enumerator3 = ((DisplayContext)(context)).Cameras.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0342:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator3.MoveNext())
										{
											goto end_IL_032d;
										}
										num = 2;
										continue;
									default:
										value3 = enumerator3.Current.Value;
										if (value3 != null)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										list.Add(ZString.Format((string)("    [Camera:{0}, CamID:{1}, StationTemplateID:{2}, StationTemplatePath:{3}]"), (((DisplayCameraContext)(value3)).CameraIndex), (((DisplayCameraContext)(value3)).CamID), (((DisplayCameraContext)(value3)).StationTemplateID), (string)(((DisplayCameraContext)(value3)).StationTemplatePath)));
										break;
									}
									goto IL_0342;
									continue;
									end_IL_032d:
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
						switch (0)
						{
						}
						Log.LogInfo((string)(ZString.Join((char)(((ushort)(10))), (List<string>)(list))));
						return;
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
			}
		}

		[AsyncStateMachine(typeof(<PublishDisplayStory>d__1))]
		private unsafe static ETTask PublishDisplayStory(DisplayStoryPlan plan, string loadingPanelName, Func<ETTask> prepareTask, bool isGMPlayback = false)
		{
			<PublishDisplayStory>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.plan = plan;
			obj.loadingPanelName = loadingPanelName;
			obj.prepareTask = prepareTask;
			obj.isGMPlayback = isGMPlayback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void StopLogicStory(int logicID)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_DisposeLogicStory evt_DisposeLogicStory = new Evt_DisposeLogicStory
			{
				LogicID = logicID
			};
			TraceRt.ViewEnter((530647155));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_DisposeLogicStory));
			TraceRt.ViewExit();
		}

		private static bool IsStoryRunning(int logicID)
		{
			int num = 2;
			StoryComponent storyComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((StoryComponent)(storyComponent)).IsRunning((logicID));
				case 1:
					return (byte)(0) != 0;
				}
				storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
				num = ((storyComponent != null) ? 0 : 1);
			}
		}

		public static int ConvertIPToCharacterID(cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 0;
			CharacterComponent characterComponent = default;
			IPCharacterData iPCharacterData = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)ip));
					goto IL_0078;
				case 3:
					obj2 = null;
					goto IL_0078;
				case 4:
					iPCharacterData = (IPCharacterData)obj;
					if (iPCharacterData == null)
					{
						return -1;
					}
					num = 2;
					continue;
				case 2:
					{
						return iPCharacterData.StoryCharacterID;
					}
					IL_0078:
					obj = obj2;
					num = 4;
					continue;
				}
				CharacterComponent characterComponent2 = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
				if (characterComponent2 == null)
				{
					characterComponent = characterComponent2;
					num = 3;
				}
				else
				{
					characterComponent = characterComponent2;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayLobbyStory>d__5))]
		public unsafe static ETTask PlayLobbyStory(string loadingPanelName = "", Func<ETTask> prepareTask = null, LobbyDisplayRequest request = null)
		{
			<PlayLobbyStory>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.loadingPanelName = loadingPanelName;
			obj.prepareTask = prepareTask;
			obj.request = request;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayLobbyStory>d__6))]
		public unsafe static ETTask PlayLobbyStory(LobbyStoryInput input, string loadingPanelName = "", Func<ETTask> prepareTask = null, bool isGMPlayback = false)
		{
			<PlayLobbyStory>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.input = input;
			obj.loadingPanelName = loadingPanelName;
			obj.prepareTask = prepareTask;
			obj.isGMPlayback = isGMPlayback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static LobbyActivityPerformanceFlow CreateActivityFlow(CMainActivityPerformance activity, bool isAvatar)
		{
			return new LobbyActivityPerformanceFlow(((CMainActivityPerformance)(activity)).ID, isAvatar, ((CMainActivityPerformance)(activity)).AvatarTransitionLogicID, ((CMainActivityPerformance)(activity)).StoryLogicId, ((CMainActivityPerformance)(activity)).AvatarGuideIcon);
		}

		public static void StopLobbyStory()
		{
			SystemStoryUtil.StopLogicStory((((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID));
		}

		public static void SetPendingLobbyDisplayRequest(LobbyDisplayRequest request)
		{
			int num = 0;
			DormitoryComponent dormitoryComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((DormitoryComponent)(dormitoryComponent)).SetPendingLobbyDisplayRequest((LobbyDisplayRequest)(request));
					return;
				}
				DormitoryComponent dormitoryComponent2 = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp();
				if (dormitoryComponent2 == null)
				{
					dormitoryComponent = dormitoryComponent2;
					num = 2;
				}
				else
				{
					dormitoryComponent = dormitoryComponent2;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<PublishLobbyStory>d__10))]
		private unsafe static ETTask<bool> PublishLobbyStory(LobbyStoryInput input, string loadingPanelName, Func<ETTask> prepareTask, bool isGMPlayback = false)
		{
			<PublishLobbyStory>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.input = input;
			obj.loadingPanelName = loadingPanelName;
			obj.prepareTask = prepareTask;
			obj.isGMPlayback = isGMPlayback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LobbyStoryInputFromWorldAsync>d__11))]
		private unsafe static ETTask<LobbyStoryInput> LobbyStoryInputFromWorldAsync(LobbyDisplayRequest request)
		{
			<LobbyStoryInputFromWorldAsync>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<LobbyStoryInput>.Create();
			obj.request = request;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<LobbyStoryInput>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<LobbyStoryInput>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureActivityListAsync>d__12))]
		private unsafe static ETTask EnsureActivityListAsync()
		{
			<EnsureActivityListAsync>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureUnlockedCharacterPersonalStoriesAsync>d__13))]
		private unsafe static ETTask EnsureUnlockedCharacterPersonalStoriesAsync()
		{
			<EnsureUnlockedCharacterPersonalStoriesAsync>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static DisplayStoryPlan BuildLobbyPlan(LobbyStoryInput input)
		{
			object obj = input?.Keys;
			int num = 0;
			IReadOnlyList<CharacterPerformanceKey> readOnlyList = default;
			ref Utf16ValueStringBuilder reference2 = default;
			object obj3 = default;
			int num3 = default;
			int num5 = default;
			CPerformance cPerformance = default;
			CharacterPerformanceKey current = default;
			string text2 = default;
			object obj4 = default;
			int num7 = default;
			int num8 = default;
			int num9 = default;
			object obj5 = default;
			ref Utf16ValueStringBuilder reference3 = default;
			CharacterPerformanceKey characterPerformanceKey = default;
			DisplaySlotContext displaySlotContext3 = default;
			DisplaySlotContext displaySlotContext11 = default;
			int num10 = default;
			int characterID2 = default;
			int num11 = default;
			CStoryAvatarPerformance avatarPerformance = default;
			DisplayContext context = default;
			DisplayStoryPlan displayStoryPlan = default;
			LobbySlotPlan lobbySlotPlan = default;
			CPerformance performance2 = default;
			CLobbyLivePerformance livePerformance = default;
			DisplaySlotContext displaySlotContext13 = default;
			object obj8 = default;
			DisplaySlotContext displaySlotContext4 = default;
			LobbySlotFlow lobbySlotFlow = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (readOnlyList.Count == 0)
					{
						goto IL_003c;
					}
					num = 2;
					break;
				default:
					readOnlyList = (IReadOnlyList<CharacterPerformanceKey>)obj;
					if (readOnlyList != null)
					{
						num = 1;
						break;
					}
					goto IL_003c;
				case 3:
					Log.LogError((string)("[PlayLobbyStory] 大厅表演名单为空，跳过大厅剧情播放"));
					return null;
				case 2:
					{
						Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
						try
						{
							switch (0)
							{
							default:
							{
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("[PlayLobbyStory] 选中角色表演:"));
								using (IEnumerator<CharacterPerformanceKey> enumerator = readOnlyList.GetEnumerator())
								{
									while (true)
									{
										IL_021a:
										num = 1;
										while (true)
										{
											ref Utf16ValueStringBuilder reference;
											object obj2;
											int num2;
											int num4;
											int num6;
											string text;
											switch (num)
											{
											case 4:
												reference = ref reference2;
												obj2 = obj3;
												num2 = num3;
												num4 = num5;
												num6 = ((CPerformance)(cPerformance)).PerformId;
												break;
											case 5:
												if (((CharacterPerformanceKey*)((nint)(&current)))->IsLobbyLive)
												{
													text = "大厅直播";
													goto IL_0228;
												}
												num = 8;
												continue;
											case 8:
												text = (((CharacterPerformanceKey*)((nint)(&current)))->IsStoryAvatar ? "剧情替代物" : "常规");
												goto IL_0228;
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_00c9;
												}
												num = 2;
												continue;
											default:
												current = enumerator.Current;
												num = (((CharacterPerformanceKey*)((nint)(&current)))->IsActivityPerformance ? 0 : 5);
												continue;
											case 3:
												goto IL_0179;
											case 7:
											{
												text2 = (string)obj4;
												int characterID = current.characterID;
												int spotID = current.spotID;
												CPerformance performance = current.performance;
												if (performance == null)
												{
													cPerformance = performance;
													num5 = spotID;
													num3 = characterID;
													obj3 = " [CharacterID:{0}, SpotID:{1}, PerformID:{2}, {3}]";
													reference2 = ref utf16ValueStringBuilder;
													num = 6;
												}
												else
												{
													cPerformance = performance;
													num5 = spotID;
													num3 = characterID;
													obj3 = " [CharacterID:{0}, SpotID:{1}, PerformID:{2}, {3}]";
													reference2 = ref utf16ValueStringBuilder;
													num = 4;
												}
												continue;
											}
											case 0:
												text = (((CharacterPerformanceKey*)((nint)(&current)))->IsStoryAvatar ? "活动表演(替代物)" : "活动表演(角色)");
												goto IL_0228;
											case 6:
												{
													reference = ref reference2;
													obj2 = obj3;
													num2 = num3;
													num4 = num5;
													num6 = -1;
													break;
												}
												IL_0228:
												obj4 = text;
												num = 7;
												continue;
											}
											num7 = num6;
											num8 = num4;
											num9 = num2;
											obj5 = obj2;
											reference3 = ref reference;
											num = 3;
											continue;
											IL_0179:
											((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3)))->AppendFormat((string)(obj5), (num9), (num8), (num7), (string)(text2));
											goto IL_021a;
											continue;
											end_IL_00c9:
											break;
										}
										break;
									}
								}
								switch (0)
								{
								default:
									Log.LogInfo((string)(utf16ValueStringBuilder.ToString()));
									break;
								}
								break;
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 9;
						while (true)
						{
							DisplaySlotContext displaySlotContext6;
							object obj7;
							DisplaySlotContext displaySlotContext5;
							object obj6;
							switch (num)
							{
							case 18:
								if (!((CharacterPerformanceKey*)((nint)(&characterPerformanceKey)))->IsStoryAvatar)
								{
									num = 22;
									break;
								}
								goto IL_09b1;
							case 3:
								displaySlotContext6 = displaySlotContext3;
								obj7 = SystemStoryUtil.CreateActivityFlow((CMainActivityPerformance)(characterPerformanceKey.activityPerformance), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								goto IL_0a11;
							case 7:
								displaySlotContext5 = displaySlotContext11;
								obj6 = SystemStoryUtil.CreateActivityFlow((CMainActivityPerformance)(characterPerformanceKey.activityPerformance), (((byte)(1))) != 0);
								goto IL_09e5;
							case 2:
								characterPerformanceKey = readOnlyList[num10];
								characterID2 = characterPerformanceKey.characterID;
								num11 = DialogueUtil.GetInterfaceCharacterID((characterID2));
								if (num11 > ExprUtility.Multiply((-1691519837), (0)))
								{
									num = 18;
									break;
								}
								goto IL_09b1;
							case 17:
							{
								avatarPerformance = characterPerformanceKey.avatarPerformance;
								DisplayContext displayContext4 = context;
								DisplaySlotContext displaySlotContext9 = new DisplaySlotContext(num10);
								((DisplaySlotContext)(displaySlotContext9)).CharacterID = (num11);
								DisplaySlotContext displaySlotContext10 = ((DisplayContext)(displayContext4)).AddSlotContext((DisplaySlotContext)(displaySlotContext9));
								if (!((CharacterPerformanceKey*)((nint)(&characterPerformanceKey)))->IsActivityPerformance)
								{
									displaySlotContext11 = displaySlotContext10;
									num = 8;
								}
								else
								{
									displaySlotContext11 = displaySlotContext10;
									num = 7;
								}
								break;
							}
							default:
								displayStoryPlan = new DisplayStoryPlan
								{
									LogicID = ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID,
									Context = new DisplayContext(),
									Blackboard = new Dictionary<string, object>
									{
										{ "SCENE_ID", input.SceneID },
										{ "STATE_ID", input.StateID }
									}
								};
								context = displayStoryPlan.Context;
								lobbySlotPlan = new LobbySlotPlan();
								((DisplayContext)(context)).SetExtra((LobbySlotPlan)(lobbySlotPlan));
								((DisplayContext)(context)).SetExtra((DisplayMomentPlan)(new DisplayMomentPlan
								{
									Moment = input.Moment
								}));
								num10 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_09bd;
							case 19:
							{
								performance2 = characterPerformanceKey.performance;
								DisplayContext displayContext = context;
								DisplaySlotContext displaySlotContext = new DisplaySlotContext(num10);
								((DisplaySlotContext)(displaySlotContext)).CharacterID = (num11);
								DisplaySlotContext displaySlotContext2 = ((DisplayContext)(displayContext)).AddSlotContext((DisplaySlotContext)(displaySlotContext));
								if (!((CharacterPerformanceKey*)((nint)(&characterPerformanceKey)))->IsActivityPerformance)
								{
									displaySlotContext3 = displaySlotContext2;
									num = 20;
								}
								else
								{
									displaySlotContext3 = displaySlotContext2;
									num = 3;
								}
								break;
							}
							case 11:
								num10 = ExprUtility.Add((num10), (1));
								goto IL_09bd;
							case 16:
							{
								DisplayContext displayContext8 = context;
								DisplayCameraContext displayCameraContext5 = new DisplayCameraContext(-1);
								((DisplayCameraContext)(displayCameraContext5)).StationTemplatePath = (string)(((CLobbyLivePerformance)(livePerformance)).StationTemplate);
								((DisplayContext)(displayContext8)).AddCameraContext((DisplayCameraContext)(displayCameraContext5));
								goto IL_06e6;
							}
							case 12:
							{
								DisplaySlotContext displaySlotContext14 = displaySlotContext13;
								LobbyActivityPerformanceFlow lobbyActivityPerformanceFlow = (LobbyActivityPerformanceFlow)obj8;
								((LobbySlotPlan)(lobbySlotPlan)).SetSlot((num10), (((CPerformance)(performance2)).PerformId), (LobbySlotFlow)(lobbyActivityPerformanceFlow), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (characterID2));
								((DisplaySlotContext)(displaySlotContext14)).SetState((EDisplayAnimState)(100), (string)(((CPerformance)(performance2)).Idle), (string)(((CPerformance)(performance2)).StationTemplate));
								((DisplaySlotContext)(displaySlotContext14)).SetState((EDisplayAnimState)(201), (string)(((CPerformance)(performance2)).Show1), (string)(((CPerformance)(performance2)).StationTemplate));
								((DisplaySlotContext)(displaySlotContext14)).SetState((EDisplayAnimState)(202), (string)(((CPerformance)(performance2)).Show2), (string)(((CPerformance)(performance2)).StationTemplate));
								DisplayContext displayContext7 = context;
								DisplayCameraContext displayCameraContext4 = new DisplayCameraContext(num10);
								((DisplayCameraContext)(displayCameraContext4)).StationTemplatePath = (string)(((CPerformance)(performance2)).StationTemplate);
								((DisplayContext)(displayContext7)).AddCameraContext((DisplayCameraContext)(displayCameraContext4));
								goto IL_06e6;
							}
							case 6:
								if (readOnlyList[0].performance != null)
								{
									num = 23;
									break;
								}
								goto IL_037d;
							case 22:
								displayStoryPlan.PreloadCharacterIds.Add(num11);
								goto IL_09b1;
							case 15:
								num = (((CharacterPerformanceKey*)((nint)(&characterPerformanceKey)))->IsStoryAvatar ? 17 : 19);
								break;
							case 14:
							{
								DisplayContext displayContext6 = context;
								DisplayCameraContext displayCameraContext3 = new DisplayCameraContext(-1);
								((DisplayCameraContext)(displayCameraContext3)).StationTemplatePath = (string)(((CStoryAvatarPerformance)(avatarPerformance)).StationTemplate);
								((DisplayContext)(displayContext6)).AddCameraContext((DisplayCameraContext)(displayCameraContext3));
								goto IL_06e6;
							}
							case 20:
								displaySlotContext6 = displaySlotContext3;
								obj7 = null;
								goto IL_0a11;
							case 0:
								if (readOnlyList.Count > (1))
								{
									num = 16;
									break;
								}
								goto IL_06e6;
							case 8:
								displaySlotContext5 = displaySlotContext11;
								obj6 = new LobbyPersonalStoryAvatarFlow(characterPerformanceKey.avatarStoryID, characterPerformanceKey.avatarTransitionLogicID);
								goto IL_09e5;
							case 13:
							{
								DisplaySlotContext displaySlotContext12 = displaySlotContext4;
								LobbySlotFlow lobbySlotFlow2 = lobbySlotFlow;
								((LobbySlotPlan)(lobbySlotPlan)).SetSlot((num10), (-1), (LobbySlotFlow)(lobbySlotFlow2), (((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).AvatarDisplayIdleLength), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (characterID2));
								((DisplaySlotContext)(displaySlotContext12)).SetState((EDisplayAnimState)(ExprUtility.Add((-2060908889), (2060908989))), (string)(((CStoryAvatarPerformance)(avatarPerformance)).AvatarIdle), (string)(((CStoryAvatarPerformance)(avatarPerformance)).StationTemplate));
								DisplayContext displayContext5 = context;
								DisplayCameraContext displayCameraContext2 = new DisplayCameraContext(num10);
								((DisplayCameraContext)(displayCameraContext2)).StationTemplatePath = (string)(((CStoryAvatarPerformance)(avatarPerformance)).StationTemplate);
								((DisplayContext)(displayContext5)).AddCameraContext((DisplayCameraContext)(displayCameraContext2));
								if (num10 == 0)
								{
									num = 14;
									break;
								}
								goto IL_06e6;
							}
							case 23:
								if (((DisplayContext)(context)).GetSlotContext((ExprUtility.Multiply((-1691519837), (0)))) != null)
								{
									num = 5;
									break;
								}
								goto IL_037d;
							case 21:
							{
								livePerformance = characterPerformanceKey.livePerformance;
								DisplayContext displayContext2 = context;
								DisplaySlotContext displaySlotContext7 = new DisplaySlotContext(num10);
								((DisplaySlotContext)(displaySlotContext7)).CharacterID = (num11);
								DisplaySlotContext displaySlotContext8 = ((DisplayContext)(displayContext2)).AddSlotContext((DisplaySlotContext)(displaySlotContext7));
								((LobbySlotPlan)(lobbySlotPlan)).SetSlot((num10), (-1), (LobbySlotFlow)(null), (1913848805), (((byte)(1))) != 0, (characterID2));
								((DisplaySlotContext)(displaySlotContext8)).SetState((EDisplayAnimState)(100), (string)(((CLobbyLivePerformance)(livePerformance)).LiveIdle), (string)(((CLobbyLivePerformance)(livePerformance)).StationTemplate));
								DisplayContext displayContext3 = context;
								DisplayCameraContext displayCameraContext = new DisplayCameraContext(num10);
								((DisplayCameraContext)(displayCameraContext)).StationTemplatePath = (string)(((CLobbyLivePerformance)(livePerformance)).StationTemplate);
								((DisplayContext)(displayContext3)).AddCameraContext((DisplayCameraContext)(displayCameraContext));
								if (num10 == 0)
								{
									num = 0;
									break;
								}
								goto IL_06e6;
							}
							case 5:
								SystemStoryUtil.SetupMainPerformance((DisplayContext)(context), (IReadOnlyList<CharacterPerformanceKey>)(readOnlyList), (IReadOnlyList<int>)(input.UnlockedSpecialCharacterIDs));
								goto IL_037d;
							case 4:
								num = ((num10 >= readOnlyList.Count) ? 6 : 2);
								break;
							case 10:
								num = ((!((CharacterPerformanceKey*)((nint)(&characterPerformanceKey)))->IsLobbyLive) ? 15 : 21);
								break;
							case 1:
								{
									lobbySlotPlan.CharacterCount = readOnlyList.Count;
									return displayStoryPlan;
								}
								IL_09e5:
								lobbySlotFlow = (LobbySlotFlow)obj6;
								displaySlotContext4 = displaySlotContext5;
								num = 13;
								break;
								IL_09bd:
								num = 4;
								break;
								IL_0a11:
								obj8 = obj7;
								displaySlotContext13 = displaySlotContext6;
								num = 12;
								break;
								IL_09b1:
								num = 10;
								break;
								IL_037d:
								num = 1;
								break;
								IL_06e6:
								num = 11;
								break;
							}
						}
					}
					IL_003c:
					num = 3;
					break;
				}
			}
		}

		private static void SetupMainPerformance(DisplayContext context, IReadOnlyList<CharacterPerformanceKey> keys, IReadOnlyList<int> unlockedSpecialCharacterIDs)
		{
			CPerformance performance = default;
						goto __obf_state_110_default;
			__obf_state_110_default:
				performance = keys[0].performance;
				if (((CPerformance)(performance)).HasPassBy())
				{
					goto __obf_state_110_3;
				}
				goto IL_0026;
			__obf_state_110_4:
				if (SystemStoryUtil.ContainsID((IReadOnlyList<int>)(unlockedSpecialCharacterIDs), (((CPerformance)(performance)).PassByCharacterId)))
				{
					goto __obf_state_110_1;
				}
				goto IL_0026;
			__obf_state_110_5:
				{
					DisplayCameraContext displayCameraContext2 = new DisplayCameraContext(-1);
					((DisplayCameraContext)(displayCameraContext2)).StationTemplatePath = (string)(((CPerformance)(performance)).StationTemplate);
					((DisplayContext)(context)).AddCameraContext((DisplayCameraContext)(displayCameraContext2));
					if (((CPerformance)(performance)).HasShow0())
					{
						goto __obf_state_110_2;
					}
					return;
				}
			__obf_state_110_1:
				{
					DisplaySlotContext displaySlotContext = new DisplaySlotContext(3);
					((DisplaySlotContext)(displaySlotContext)).CharacterID = (DialogueUtil.GetInterfaceCharacterID((((CPerformance)(performance)).PassByCharacterId)));
					((DisplaySlotContext)(((DisplayContext)(context)).AddSlotContext((DisplaySlotContext)(displaySlotContext)))).SetState((EDisplayAnimState)(200), (string)(((CPerformance)(performance)).PassBy), (string)(((CPerformance)(performance)).PassByStationTemplate));
					goto IL_0026;
				}
			__obf_state_110_2:
				{
					((DisplaySlotContext)(((DisplayContext)(context)).GetSlotContext((ExprUtility.Multiply((-1691519837), (0)))))).SetState((EDisplayAnimState)(ExprUtility.Multiply((-1393431985), (-46309109))), (string)(((CPerformance)(performance)).Show0), (string)(((CPerformance)(performance)).Show0StationTemplate));
					DisplayCameraContext displayCameraContext = new DisplayCameraContext(-2);
					((DisplayCameraContext)(displayCameraContext)).StationTemplatePath = (string)(((CPerformance)(performance)).Show0StationTemplate);
					((DisplayContext)(context)).AddCameraContext((DisplayCameraContext)(displayCameraContext));
					SystemStoryUtil.SetupShow0SecondCamera((DisplayContext)(context), (CPerformance)(performance));
					return;
				}
			__obf_state_110_3:
				{
					if (!SystemStoryUtil.ContainsCharacter((IReadOnlyList<CharacterPerformanceKey>)(keys), (((CPerformance)(performance)).PassByCharacterId)))
					{
						goto __obf_state_110_4;
					}
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_110_5;


		}

		private static void SetupShow0SecondCamera(DisplayContext context, CPerformance performance)
		{
			int num = 3;
			LobbySlotPlan lobbySlotPlan = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((CPerformance)(performance)).Show0CameraSplitFrame > 0) ? 0 : 4);
					break;
				case 0:
					lobbySlotPlan = ((DisplayContext)(context)).GetExtra<LobbySlotPlan>();
					if (lobbySlotPlan != null)
					{
						num = 1;
						break;
					}
					return;
				default:
					if (!((CPerformance)(performance)).HasShow0SecondCamera())
					{
						return;
					}
					num = 2;
					break;
				case 4:
					Log.LogError((string)("[Display] TbPerformance {0} 配了 show0StationTemplate2 但 show0CameraSplitFrame={1} 非法(需 >0)，按单机位处理"), (((CPerformance)(performance)).PerformId), (((CPerformance)(performance)).Show0CameraSplitFrame));
					return;
				case 1:
				{
					lobbySlotPlan.Show0CameraSwitchTime = DisplayUtility.FrameToTime((((CPerformance)(performance)).Show0CameraSplitFrame));
					DisplayCameraContext displayCameraContext = new DisplayCameraContext(-3);
					((DisplayCameraContext)(displayCameraContext)).StationTemplatePath = (string)(((CPerformance)(performance)).Show0StationTemplate2);
					((DisplayContext)(context)).AddCameraContext((DisplayCameraContext)(displayCameraContext));
					return;
				}
				}
			}
		}

		private static bool ContainsCharacter(IReadOnlyList<CharacterPerformanceKey> keys, int characterID)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CharacterPerformanceKey> enumerator = keys.GetEnumerator())
				{
					while (true)
					{
						IL_004d:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								return (byte)(1) != 0;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0029;
								}
								num = 1;
								continue;
							}
							if (enumerator.Current.characterID == characterID)
							{
								num = 0;
								continue;
							}
							goto IL_004d;
							continue;
							end_IL_0029:
							break;
						}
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

		private static bool ContainsID(IReadOnlyList<int> ids, int id)
		{
			switch ((ids != null) ? 0 : 1)
			{
			default:
				return (byte)(0) != 0;
			case 0:
			{
				using (IEnumerator<int> enumerator = ids.GetEnumerator())
				{
					while (true)
					{
						IL_008f:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0048;
								}
								num = 1;
								continue;
							}
							if (enumerator.Current == id)
							{
								num = 2;
								continue;
							}
							goto IL_008f;
							continue;
							end_IL_0048:
							break;
						}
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

		[AsyncStateMachine(typeof(<PlayDormitoryStory>d__21))]
		public unsafe static ETTask PlayDormitoryStory(cfg.ip_character.IPCharacterEnum characterIP, string loadingPanelName = "", Func<ETTask> prepareTask = null)
		{
			<PlayDormitoryStory>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.characterIP = characterIP;
			obj.loadingPanelName = loadingPanelName;
			obj.prepareTask = prepareTask;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayDormitoryStory>d__22))]
		public unsafe static ETTask PlayDormitoryStory(DormStoryInput input, string loadingPanelName = "", Func<ETTask> prepareTask = null, bool isGMPlayback = false)
		{
			<PlayDormitoryStory>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.input = input;
			obj.loadingPanelName = loadingPanelName;
			obj.prepareTask = prepareTask;
			obj.isGMPlayback = isGMPlayback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void StopDormitoryStory()
		{
			SystemStoryUtil.StopLogicStory((SystemStoryUtil.DormStoryLogicID));
		}

		private unsafe static DormStoryInput DormStoryInputFromWorld(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 0;
			DormitoryCharBehaviorState dormitoryCharBehaviorState = default;
			cfg.ip_character.IPCharacterEnum item = default;
			DormStoryInput dormStoryInput6 = default;
			DormStoryInput dormStoryInput4 = default;
			DormitoryCharacterData dormitoryCharacterData = default;
			object obj = default;
			DormStoryInput dormStoryInput = default;
			DormStoryInput dormStoryInput2 = default;
			int visitorCharacterID = default;
			while (true)
			{
				DormStoryInput dormStoryInput3;
				DormStoryInput dormStoryInput5;
				int num2;
				switch (num)
				{
				case 4:
				{
					(EDormRoute, cfg.ip_character.IPCharacterEnum) tuple = SystemStoryUtil.ResolveDormRoute((DormitoryCharBehaviorState)(dormitoryCharBehaviorState));
					EDormRoute item2 = tuple.Item1;
					item = tuple.Item2;
					DormStoryInput dormStoryInput7 = new DormStoryInput
					{
						HostIP = characterIP,
						HostCharacterID = SystemStoryUtil.ConvertIPToCharacterID((cfg.ip_character.IPCharacterEnum)((int)characterIP)),
						Route = item2,
						Moment = VGameTimeUtil.GetCurrentMomentRealtime(),
						VisitorIP = item
					};
					if (item == cfg.ip_character.IPCharacterEnum.None)
					{
						dormStoryInput6 = dormStoryInput7;
						dormStoryInput4 = dormStoryInput7;
						num = 5;
					}
					else
					{
						dormStoryInput6 = dormStoryInput7;
						dormStoryInput4 = dormStoryInput7;
						num = 3;
					}
					break;
				}
				default:
				{
					DormitoryComponent dormitoryComponent = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp();
					dormitoryCharBehaviorState = null;
					if (((DormitoryComponent)(dormitoryComponent)).TryGetCharacterData((cfg.ip_character.IPCharacterEnum)((int)characterIP), out dormitoryCharacterData))
					{
						obj = dormitoryCharacterData?.BehaviorState;
						num = 1;
						break;
					}
					goto IL_00e6;
				}
				case 1:
					dormitoryCharBehaviorState = (DormitoryCharBehaviorState)obj;
					goto IL_00e6;
				case 5:
					dormStoryInput3 = dormStoryInput4;
					dormStoryInput5 = dormStoryInput6;
					num2 = -1;
					goto IL_0120;
				case 3:
					dormStoryInput3 = dormStoryInput4;
					dormStoryInput5 = dormStoryInput6;
					num2 = SystemStoryUtil.ConvertIPToCharacterID((cfg.ip_character.IPCharacterEnum)((int)item));
					goto IL_0120;
				case 2:
					{
						DormStoryInput result = dormStoryInput;
						dormStoryInput2.VisitorCharacterID = visitorCharacterID;
						return result;
					}
					IL_0120:
					visitorCharacterID = num2;
					dormStoryInput2 = dormStoryInput5;
					dormStoryInput = dormStoryInput3;
					num = 2;
					break;
					IL_00e6:
					num = 4;
					break;
				}
			}
		}

		private static DisplayStoryPlan BuildDormPlan(DormStoryInput input)
		{
			if (input != null)
			{
				int num = 0;
				CSceneTimePeriod cSceneTimePeriod = default;
				cfg.ip_character.CCharacterRoom cCharacterRoom = default;
				cfg.ip_character.RoomPerformance current = default;
				List<cfg.ip_character.RoomPerformance> list2 = default;
				Predicate<cfg.ip_character.RoomPerformance> match = default;
				object obj6 = default;
				object obj = default;
				cfg.ip_character.RoomPerformance roomPerformance = default;
				object obj2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						Log.LogError((string)("[PlayDormitoryStory] 房主 IP={0} 未配置 TbCharacterRoom"), (cfg.ip_character.IPCharacterEnum)((int)input.HostIP));
						return null;
					case 4:
						cSceneTimePeriod = SystemStoryUtil.ResolveDormRoomScene((List<CSceneTimePeriod>)(((cfg.ip_character.CCharacterRoom)(cCharacterRoom)).RoomScene), (cfg.Cultivation.EScheduleMomentType)((int)input.Moment));
						num = ((cSceneTimePeriod != null) ? 1 : 3);
						continue;
					case 3:
						Log.LogError((string)("[PlayDormitoryStory] 房主 IP={0} 未配置 RoomScene"), (cfg.ip_character.IPCharacterEnum)((int)input.HostIP));
						return null;
					case 5:
						cCharacterRoom = ((cfg.ip_character.TbCharacterRoom)(((Tables)(CfgManager.tables)).TbCharacterRoom)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)input.HostIP));
						num = ((cCharacterRoom == null) ? 2 : 4);
						continue;
					case 1:
					{
						DisplayStoryPlan displayStoryPlan = new DisplayStoryPlan
						{
							LogicID = SystemStoryUtil.DormStoryLogicID,
							Context = new DisplayContext(),
							Blackboard = new Dictionary<string, object>
							{
								{
									"SCENE_ID",
									((CSceneTimePeriod)(cSceneTimePeriod)).SceneId
								},
								{
									"STATE_ID",
									((CSceneTimePeriod)(cSceneTimePeriod)).StateId
								}
							}
						};
						DisplayContext context = displayStoryPlan.Context;
						EDormRoute eDormRoute = input.Route;
						DisplaySlotContext displaySlotContext = new DisplaySlotContext(0);
						((DisplaySlotContext)(displaySlotContext)).CharacterID = (input.HostCharacterID);
						DisplaySlotContext displaySlotContext2 = ((DisplayContext)(context)).AddSlotContext((DisplaySlotContext)(displaySlotContext));
						List<cfg.ip_character.RoomPerformance>.Enumerator enumerator = ((cfg.ip_character.CCharacterRoom)(cCharacterRoom)).RoomPerformanceList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01f8:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (((cfg.ip_character.RoomPerformance)(current)).AnimState != (cfg.ip_character.RoomAnimState)ExprUtility.Multiply((-1698596379), (-1555418321)))
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01b6;
										}
										num = 1;
										continue;
									case 0:
										((DisplaySlotContext)(displaySlotContext2)).SetState((EDisplayAnimState)((int)SystemStoryUtil.MapRoomAnimState((cfg.ip_character.RoomAnimState)((int)((cfg.ip_character.RoomPerformance)(current)).AnimState))), (string)(((cfg.ip_character.RoomPerformance)(current)).Path), (string)(null));
										break;
									}
									goto IL_01f8;
									continue;
									end_IL_01b6:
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
						num = 9;
						while (true)
						{
							object obj3;
							List<cfg.ip_character.RoomPerformance> list;
							Predicate<cfg.ip_character.RoomPerformance> predicate;
							object obj4;
							switch (num)
							{
							case 10:
								obj3 = list2.Find(match);
								goto IL_0505;
							case 7:
							{
								object obj5 = obj6;
								if (obj5 == null)
								{
									obj = obj5;
									num = 3;
								}
								else
								{
									obj = obj5;
									num = 5;
								}
								break;
							}
							case 0:
								list = list2;
								predicate = (<>c.<>9__25_0 = (cfg.ip_character.RoomPerformance x) => ((cfg.ip_character.RoomPerformance)(x)).AnimState == (cfg.ip_character.RoomAnimState)(11));
								goto IL_04f5;
							case 13:
								roomPerformance = (cfg.ip_character.RoomPerformance)obj2;
								if (roomPerformance != null)
								{
									num = 8;
									break;
								}
								goto IL_02f9;
							case 4:
								obj4 = ((cfg.ip_character.TbCharacterRoom)(((Tables)(CfgManager.tables)).TbCharacterRoom)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)input.VisitorIP));
								goto IL_04bb;
							case 14:
								displayStoryPlan.PreloadCharacterIds.Add(input.HostCharacterID);
								goto IL_04af;
							case 6:
								if (input.VisitorIP == cfg.ip_character.IPCharacterEnum.None)
								{
									obj4 = null;
									goto IL_04bb;
								}
								num = 4;
								break;
							case 8:
								if (input.VisitorCharacterID > 0)
								{
									num = 12;
									break;
								}
								goto IL_02f9;
							case 1:
								Log.LogWarning((string)("[PlayDormitoryStory] 访客 IP={0} 缺少 Go_Visit 配置或访客角色ID无效，退化为空房间"), (cfg.ip_character.IPCharacterEnum)((int)input.VisitorIP));
								eDormRoute = (EDormRoute)6;
								goto IL_02d0;
							case 12:
							{
								DisplaySlotContext displaySlotContext3 = new DisplaySlotContext(1);
								((DisplaySlotContext)(displaySlotContext3)).CharacterID = (input.VisitorCharacterID);
								((DisplaySlotContext)(((DisplayContext)(context)).AddSlotContext((DisplaySlotContext)(displaySlotContext3)))).SetState((EDisplayAnimState)(208), (string)(((cfg.ip_character.RoomPerformance)(roomPerformance)).Path), (string)(null));
								displayStoryPlan.PreloadCharacterIds.Add(input.VisitorCharacterID);
								goto IL_02d0;
							}
							case 2:
								if (eDormRoute == (EDormRoute)ExprUtility.Add((2018297415), (-2018297411)))
								{
									num = 6;
									break;
								}
								goto IL_02d0;
							default:
								if (input.HostCharacterID > 0)
								{
									num = 14;
									break;
								}
								goto IL_04af;
							case 3:
								obj3 = null;
								goto IL_0505;
							case 5:
								list = ((cfg.ip_character.CCharacterRoom)(obj)).RoomPerformanceList;
								predicate = <>c.<>9__25_0;
								if (predicate == null)
								{
									match = predicate;
									list2 = list;
									num = 0;
									break;
								}
								goto IL_04f5;
							case 11:
								{
									((DisplayContext)(context)).SetExtra((DormEntryPlan)(new DormEntryPlan
									{
										Route = eDormRoute
									}));
									((DisplayContext)(context)).SetExtra((DisplayMomentPlan)(new DisplayMomentPlan
									{
										Moment = ((CSceneTimePeriod)(cSceneTimePeriod)).Moment
									}));
									DisplayCameraContext displayCameraContext = new DisplayCameraContext(0);
									((DisplayCameraContext)(displayCameraContext)).StationTemplateID = (((cfg.ip_character.CCharacterRoom)(cCharacterRoom)).LiveStationTemplateID);
									((DisplayContext)(context)).AddCameraContext((DisplayCameraContext)(displayCameraContext));
									DisplayCameraContext displayCameraContext2 = new DisplayCameraContext(1);
									((DisplayCameraContext)(displayCameraContext2)).StationTemplateID = (((cfg.ip_character.CCharacterRoom)(cCharacterRoom)).AStationTemplateID);
									((DisplayContext)(context)).AddCameraContext((DisplayCameraContext)(displayCameraContext2));
									DisplayCameraContext displayCameraContext3 = new DisplayCameraContext(2);
									((DisplayCameraContext)(displayCameraContext3)).StationTemplateID = (((cfg.ip_character.CCharacterRoom)(cCharacterRoom)).ALobbyShowStationTemplateID);
									((DisplayContext)(context)).AddCameraContext((DisplayCameraContext)(displayCameraContext3));
									DisplayCameraContext displayCameraContext4 = new DisplayCameraContext(3);
									((DisplayCameraContext)(displayCameraContext4)).StationTemplateID = (((cfg.ip_character.CCharacterRoom)(cCharacterRoom)).AVisitShowStationTemplateID);
									((DisplayContext)(context)).AddCameraContext((DisplayCameraContext)(displayCameraContext4));
									DisplayCameraContext displayCameraContext5 = new DisplayCameraContext(ExprUtility.Add((2018297415), (-2018297411)));
									((DisplayCameraContext)(displayCameraContext5)).StationTemplateID = (((cfg.ip_character.CCharacterRoom)(cCharacterRoom)).BStationTemplateID);
									((DisplayContext)(context)).AddCameraContext((DisplayCameraContext)(displayCameraContext5));
									DisplayCameraContext displayCameraContext6 = new DisplayCameraContext(5);
									((DisplayCameraContext)(displayCameraContext6)).StationTemplateID = (((cfg.ip_character.CCharacterRoom)(cCharacterRoom)).EmptyStationTemplateID);
									((DisplayCameraContext)(displayCameraContext6)).CamID = (((cfg.ip_character.CCharacterRoom)(cCharacterRoom)).EmptyCamID);
									((DisplayContext)(context)).AddCameraContext((DisplayCameraContext)(displayCameraContext6));
									return displayStoryPlan;
								}
								IL_0505:
								obj2 = obj3;
								num = 13;
								break;
								IL_02f9:
								num = 1;
								break;
								IL_02d0:
								num = 11;
								break;
								IL_04f5:
								match = predicate;
								list2 = list;
								num = 10;
								break;
								IL_04af:
								num = 2;
								break;
								IL_04bb:
								obj6 = obj4;
								num = 7;
								break;
							}
						}
					}
					}
					if (input.HostIP == cfg.ip_character.IPCharacterEnum.None)
					{
						break;
					}
					num = 5;
				}
			}
			return null;
		}

		private static CSceneTimePeriod ResolveDormRoomScene(List<CSceneTimePeriod> roomScenes, cfg.Cultivation.EScheduleMomentType moment)
		{
			if (roomScenes != null)
			{
				int num = 3;
				CSceneTimePeriod result = default;
				while (true)
				{
					CSceneTimePeriod cSceneTimePeriod;
					switch (num)
					{
					case 1:
						cSceneTimePeriod = SystemStoryUtil.FindRoomSceneByMoment((List<CSceneTimePeriod>)(roomScenes), (cfg.Cultivation.EScheduleMomentType)((int)moment));
						if (cSceneTimePeriod == null)
						{
							result = cSceneTimePeriod;
							num = 0;
							continue;
						}
						goto IL_009a;
					case 0:
						cSceneTimePeriod = SystemStoryUtil.FindRoomSceneByMoment((List<CSceneTimePeriod>)(roomScenes), (cfg.Cultivation.EScheduleMomentType)(2));
						if (cSceneTimePeriod == null)
						{
							result = cSceneTimePeriod;
							num = 4;
							continue;
						}
						goto IL_009a;
					case 4:
						cSceneTimePeriod = roomScenes[0];
						goto IL_009a;
					case 2:
						{
							return result;
						}
						IL_009a:
						result = cSceneTimePeriod;
						num = 2;
						continue;
					}
					if (roomScenes.Count != 0)
					{
						num = 1;
						continue;
					}
					break;
				}
			}
			return null;
		}

		private static CSceneTimePeriod FindRoomSceneByMoment(List<CSceneTimePeriod> roomScenes, cfg.Cultivation.EScheduleMomentType moment)
		{
			int num2 = default;
						goto __obf_state_111_default;
			__obf_state_111_2:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00a7;
			__obf_state_111_4:
				if (roomScenes[num2] != null)
				{
					goto __obf_state_111_5;
				}
				goto IL_0091;
			__obf_state_111_1:
				if (num2 < roomScenes.Count)
				{
					goto __obf_state_111_4;
				}
				return null;
			__obf_state_111_3:
				return roomScenes[num2];
			__obf_state_111_5:
				if (((CSceneTimePeriod)(roomScenes[num2])).Moment == moment)
				{
					goto __obf_state_111_3;
				}
				goto IL_0091;
			__obf_state_111_default:
				{
					num2 = 0;
					goto IL_00a7;
				}
			IL_00a7:
				goto __obf_state_111_1;
			IL_0091:
				goto __obf_state_111_2;


		}

		private static (EDormRoute route, cfg.ip_character.IPCharacterEnum visitorIP) ResolveDormRoute(DormitoryCharBehaviorState behavior)
		{
			int num = ((behavior != null) ? 6 : 9);
			int item = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((behavior.livePosition != (LivePosition)(1)) ? 10 : 0);
					break;
				case 10:
					return (route: (EDormRoute)(1), visitorIP: (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0)));
				case 2:
					return (route: (EDormRoute)6, visitorIP: (cfg.ip_character.IPCharacterEnum)(0));
				case 4:
					item = ((UnityEngine.Random.Range((0), (2)) != 0) ? 5 : 2);
					num = 8;
					break;
				case 3:
					num = (behavior.isFromLobby ? 1 : 4);
					break;
				case 6:
				{
					BehaviorType behaviorType = behavior.behaviorType;
					num = ExprUtility.Subtract(((int)behaviorType), (1)) switch
					{
						0 => 7, 
						1 => 5, 
						_ => 3, 
					};
					break;
				}
				case 11:
					return (route: (EDormRoute)ExprUtility.Add((2018297415), (-2018297411)), visitorIP: behavior.interactionPartnerIP);
				case 1:
					return (route: (EDormRoute)3, visitorIP: (cfg.ip_character.IPCharacterEnum)(0));
				default:
					return (route: (EDormRoute)2, visitorIP: (cfg.ip_character.IPCharacterEnum)(0));
				case 5:
					num = ((behavior.interactionRole != (InteractionRole)ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 11);
					break;
				case 0:
					return (route: (EDormRoute)6, visitorIP: (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0)));
				case 8:
					return (route: (EDormRoute)item, visitorIP: (cfg.ip_character.IPCharacterEnum)(0));
				}
			}
		}

		private static EDisplayAnimState MapRoomAnimState(cfg.ip_character.RoomAnimState state)
		{
			int num;
			switch (state)
			{
			case cfg.ip_character.RoomAnimState.Visit:
				num = 0;
				goto IL_0008;
			case cfg.ip_character.RoomAnimState.A_Show:
				num = 9;
				goto IL_0008;
			default:
				num = 7;
				goto IL_0008;
			case cfg.ip_character.RoomAnimState.A_Touch:
				return (EDisplayAnimState)202;
			case cfg.ip_character.RoomAnimState.B_Touch:
				num = 6;
				goto IL_0008;
			case cfg.ip_character.RoomAnimState.B_Reward:
				num = 5;
				goto IL_0008;
			case cfg.ip_character.RoomAnimState.Go_Visit:
				num = 2;
				goto IL_0008;
			case cfg.ip_character.RoomAnimState.A_Idle:
				num = 8;
				goto IL_0008;
			case cfg.ip_character.RoomAnimState.A_Reward:
				num = 4;
				goto IL_0008;
			case cfg.ip_character.RoomAnimState.A_Lobby_Show:
				return (EDisplayAnimState)201;
			case cfg.ip_character.RoomAnimState.B_Idle:
				return (EDisplayAnimState)102;
			case cfg.ip_character.RoomAnimState.B_Show:
				num = 3;
				goto IL_0008;
			case cfg.ip_character.RoomAnimState.Live_Idle:
				{
					num = 1;
					goto IL_0008;
				}
				IL_0008:
				return num switch
				{
					3 => (EDisplayAnimState)(204), 
					6 => (EDisplayAnimState)(0x30F0116 ^ 51315163), 
					5 => (EDisplayAnimState)(206), 
					8 => (EDisplayAnimState)ExprUtility.Multiply((-1393431985), (-46309109)), 
					0 => (EDisplayAnimState)(207), 
					2 => (EDisplayAnimState)ExprUtility.Xor((-110743789), (-110743613)), 
					4 => (EDisplayAnimState)ExprUtility.Xor((1836908196), (1836908143)), 
					9 => (EDisplayAnimState)(200), 
					7 => (EDisplayAnimState)(0), 
					_ => (EDisplayAnimState)ExprUtility.Add((-2060908889), (2060908989)), 
				};
			}
		}

		private static cfg.ip_character.CCharacterDetail GetCharacterDetailStageConfig(cfg.ip_character.IPCharacterEnum characterIP)
		{
			cfg.ip_character.CCharacterDetail cCharacterDetail = default;
						goto __obf_state_112_default;
			__obf_state_112_1:
				Log.LogError((string)("[CharacterDetailStage] 角色 IP={0} 未在 TbCharacterDetail 配置 CameraController，无法播放详情演出"), (cfg.ip_character.IPCharacterEnum)((int)characterIP));
				return null;
			__obf_state_112_default:
				cCharacterDetail = ((cfg.ip_character.TbCharacterDetail)(((Tables)(CfgManager.tables)).TbCharacterDetail)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)characterIP));
				if (cCharacterDetail != null)
				{
					goto __obf_state_112_2;
				}
				goto IL_002c;
			__obf_state_112_2:
				{
					if (string.IsNullOrEmpty(((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).CameraController))
					{
						goto IL_002c;
					}
					return cCharacterDetail;
				}
			IL_002c:
				goto __obf_state_112_1;


		}

		private static CCharacterStageAnim GetCharacterStageAnim(cfg.ip_character.IPCharacterEnum characterIP, int characterID)
		{
			CCharacterStageAnim cCharacterStageAnim = default;
						goto __obf_state_113_default;
			__obf_state_113_1:
				if (string.IsNullOrEmpty(((CCharacterStageAnim)(cCharacterStageAnim)).Controller))
				{
					goto IL_005b;
				}
				return cCharacterStageAnim;
			__obf_state_113_default:
				cCharacterStageAnim = ((TbCharacterStageAnim)(((Tables)(CfgManager.tables)).TbCharacterStageAnim)).GetOrDefault((characterID));
				if (cCharacterStageAnim != null)
				{
					goto __obf_state_113_1;
				}
				goto IL_005b;
			__obf_state_113_2:
				{
					Log.LogError((string)("[CharacterDetailStage] 角色 IP={0} 的角色 {1} 未在 TbCharacterStageAnim 配置 Controller，无法播放详情演出"), (cfg.ip_character.IPCharacterEnum)((int)characterIP), (characterID));
					return null;
				}
			IL_005b:
				goto __obf_state_113_2;


		}

		public static bool IsCharacterDetailIdle()
		{
			int num = 4;
			VGame.FunctionView.Stage stage = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((VGame.FunctionView.Stage)(stage)).IsActorInStates((string)("Camera"), (StageCameraIdleStateHashes));
				case 3:
					return (byte)(0) != 0;
				default:
					num = (SystemStoryUtil.IsStoryRunning((8006)) ? 1 : 3);
					break;
				case 1:
					stage = StageManager.Get((8006));
					num = ((stage != null) ? 0 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayCharacterDetailStory>d__49))]
		public unsafe static ETTask PlayCharacterDetailStory(cfg.ip_character.IPCharacterEnum characterIP, string loadingPanelName = "", Func<ETTask> prepareTask = null)
		{
			<PlayCharacterDetailStory>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.characterIP = characterIP;
			obj.loadingPanelName = loadingPanelName;
			obj.prepareTask = prepareTask;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayCharacterDetailStory>d__50))]
		public unsafe static ETTask PlayCharacterDetailStory(CharacterDetailStoryInput input, string loadingPanelName = "")
		{
			<PlayCharacterDetailStory>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.input = input;
			obj.loadingPanelName = loadingPanelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SwitchCharacterDetailStory>d__51))]
		public unsafe static ETTask SwitchCharacterDetailStory(cfg.ip_character.IPCharacterEnum characterIP)
		{
			<SwitchCharacterDetailStory>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.characterIP = characterIP;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void ReloadCharacterDetailStory()
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent != null)
					{
						break;
					}
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new DisplayEvent((DisplayEventType)7, new int[ExprUtility.Xor((-2097817526), (-2097817525))])));
					return;
				}
				num = 0;
			}
		}

		public static void StopCharacterDetailStory()
		{
			SystemStoryUtil.StopLogicStory((8006));
		}

		[AsyncStateMachine(typeof(<PublishCharacterDetailStageStory>d__54))]
		private unsafe static ETTask PublishCharacterDetailStageStory(CharacterDetailStoryInput input, string loadingPanelName, Func<ETTask> prepareTask = null)
		{
			<PublishCharacterDetailStageStory>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.input = input;
			obj.loadingPanelName = loadingPanelName;
			obj.prepareTask = prepareTask;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ReloadCharacterDetailStageStory>d__55))]
		private unsafe static ETTask ReloadCharacterDetailStageStory(cfg.ip_character.IPCharacterEnum characterIP)
		{
			<ReloadCharacterDetailStageStory>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.characterIP = characterIP;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static StageContext BuildCharacterDetailStageContext(CharacterDetailStoryInput input)
		{
			if (input != null)
			{
				int num = 18;
				int num3 = default;
				cfg.ip_character.CCharacterDetail cCharacterDetail = default;
				StageContext stageContext7 = default;
				string[] array = default;
				int num2 = default;
				StageContext stageContext5 = default;
				object obj6 = default;
				StageActorConfig stageActorConfig9 = default;
				StageActorConfig stageActorConfig8 = default;
				cfg.ip_character.CStageSceneProp cStageSceneProp = default;
				StageContext stageContext2 = default;
				object obj2 = default;
				StageActorConfig stageActorConfig2 = default;
				StageActorConfig stageActorConfig4 = default;
				bool flag = default;
				CCharacterStageAnim cCharacterStageAnim = default;
				CCharacterStageAnim cCharacterStageAnim2 = default;
				StageContext stageContext8 = default;
				object obj9 = default;
				StageActorConfig stageActorConfig13 = default;
				StageActorConfig stageActorConfig12 = default;
				object parentPath = default;
				int num4 = default;
				string text2 = default;
				int battleCharacterID = default;
				StageContext stageContext4 = default;
				object obj5 = default;
				StageActorConfig stageActorConfig6 = default;
				StageActorConfig stageActorConfig7 = default;
				object parentActorKey = default;
				while (true)
				{
					StageContext stageContext6;
					object obj7;
					StageActorConfig stageActorConfig10;
					StageActorConfig stageActorConfig11;
					object obj8;
					StageContext stageContext;
					object obj;
					StageActorConfig stageActorConfig;
					StageActorConfig stageActorConfig3;
					object obj3;
					switch (num)
					{
					case 20:
						if (input.BattleCharacterID <= 0)
						{
							goto IL_00ae;
						}
						num = 19;
						continue;
					case 17:
						if (num3 >= ((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).SceneProps.Count)
						{
							break;
						}
						num = 3;
						continue;
					case 23:
						if (input.StoryCharacterID == (11505000))
						{
							num = 16;
							continue;
						}
						goto IL_0081;
					case 11:
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_036a;
					case 0:
						stageContext7 = new StageContext();
						stageContext7.AudioIP = input.IP;
						stageContext7.ReloadStateRedirects = s_characterDetailReloadRedirects;
						((StageContext)(stageContext7)).SetActor((string)("Camera"), (StageActorConfig)(new StageActorConfig
						{
							ActorType = (EStageActorType)(1),
							ControllerPath = ((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).CameraController
						}));
						array = s_dualInstanceSuffixes;
						num2 = 0;
						goto IL_01db;
					case 4:
						stageContext6 = stageContext5;
						obj7 = obj6;
						stageActorConfig10 = stageActorConfig9;
						stageActorConfig11 = stageActorConfig8;
						obj8 = null;
						goto IL_0601;
					case 3:
						cStageSceneProp = ((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).SceneProps[num3];
						if (cStageSceneProp != null)
						{
							num = 12;
							continue;
						}
						goto IL_012f;
					case 15:
						stageContext = stageContext2;
						obj = obj2;
						stageActorConfig = stageActorConfig2;
						stageActorConfig3 = stageActorConfig4;
						obj3 = "Camera";
						goto IL_05c3;
					case 1:
					{
						flag = ((cfg.ip_character.CStageSceneProp)(cStageSceneProp)).Key == "Dissolve";
						StageContext stageContext10 = stageContext7;
						string text3 = ((cfg.ip_character.CStageSceneProp)(cStageSceneProp)).Key;
						StageActorConfig stageActorConfig15 = new StageActorConfig
						{
							ActorType = (EStageActorType)2,
							PrefabPath = ((cfg.ip_character.CStageSceneProp)(cStageSceneProp)).Prefab,
							ControllerPath = ((cfg.ip_character.CStageSceneProp)(cStageSceneProp)).Controller
						};
						if (!flag)
						{
							stageActorConfig4 = stageActorConfig15;
							stageActorConfig2 = stageActorConfig15;
							obj2 = text3;
							stageContext2 = stageContext10;
							num = 5;
						}
						else
						{
							stageActorConfig4 = stageActorConfig15;
							stageActorConfig2 = stageActorConfig15;
							obj2 = text3;
							stageContext2 = stageContext10;
							num = 15;
						}
						continue;
					}
					case 19:
						cCharacterStageAnim = SystemStoryUtil.GetCharacterStageAnim((cfg.ip_character.IPCharacterEnum)((int)input.IP), (input.StoryCharacterID));
						cCharacterStageAnim2 = SystemStoryUtil.GetCharacterStageAnim((cfg.ip_character.IPCharacterEnum)((int)input.IP), (input.BattleCharacterID));
						if (cCharacterStageAnim == null || cCharacterStageAnim2 == null)
						{
							return null;
						}
						num = 21;
						continue;
					case 7:
						Log.LogError((string)("[CharacterDetailStage] 角色 IP={0} 文戏 / 武戏 ID 非法：Story={1} Battle={2}"), (cfg.ip_character.IPCharacterEnum)((int)input.IP), (input.StoryCharacterID), (input.BattleCharacterID));
						return null;
					default:
						cCharacterDetail = SystemStoryUtil.GetCharacterDetailStageConfig((cfg.ip_character.IPCharacterEnum)((int)input.IP));
						if (cCharacterDetail == null)
						{
							return null;
						}
						num = 14;
						continue;
					case 12:
						if (!string.IsNullOrEmpty(((cfg.ip_character.CStageSceneProp)(cStageSceneProp)).Key))
						{
							num = 1;
							continue;
						}
						goto IL_012f;
					case 10:
					{
						StageContext stageContext9 = stageContext8;
						object obj10 = obj9;
						StageActorConfig stageActorConfig14 = stageActorConfig13;
						stageActorConfig12.ParentPath = (string)parentPath;
						((StageContext)(stageContext9)).SetActor((string)(obj10), (StageActorConfig)(stageActorConfig14));
						goto IL_012f;
					}
					case 8:
						SystemStoryUtil.RegisterAttachments((StageContext)(stageContext7), (string)("Story"), (List<CStageAttachment>)(((CCharacterStageAnim)(cCharacterStageAnim)).Attachments), (-1), (-1), (array));
						SystemStoryUtil.RegisterAttachments((StageContext)(stageContext7), (string)("Battle"), (List<CStageAttachment>)(((CCharacterStageAnim)(cCharacterStageAnim2)).Attachments), (12), (0), (array));
						if (((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).SceneProps != null)
						{
							num = 11;
							continue;
						}
						break;
					case 16:
						num4 = input.StoryCharacterID;
						text2 = "Characters/XuanXiaoZhi_11505000.prefab";
						goto IL_0081;
					case 22:
						num3 = ExprUtility.Add((num3), (1));
						goto IL_036a;
					case 21:
						num4 = DialogueUtil.GetInterfaceCharacterID((input.StoryCharacterID));
						battleCharacterID = input.BattleCharacterID;
						text2 = null;
						if (input.IP == (cfg.ip_character.IPCharacterEnum)(14))
						{
							num = 23;
							continue;
						}
						goto IL_0081;
					case 14:
						if (input.StoryCharacterID > 0)
						{
							num = 20;
							continue;
						}
						goto IL_00ae;
					case 6:
					{
						string text = array[num2];
						((StageContext)(stageContext7)).SetActor((string)(ZString.Concat((string)("Story"), (string)("_"), (string)(num2.ToString()))), (StageActorConfig)(SystemStoryUtil.BuildCharacterActorConfig((num4), (string)(SystemStoryUtil.InstanceControllerPath((string)(((CCharacterStageAnim)(cCharacterStageAnim)).Controller), (string)(text))), (-1), (-1), (CCharacterStageAnim)(cCharacterStageAnim), (string)(text2))));
						((StageContext)(stageContext7)).SetActor((string)(ZString.Concat((string)("Battle"), (string)("_"), (string)(num2.ToString()))), (StageActorConfig)(SystemStoryUtil.BuildCharacterActorConfig((battleCharacterID), (string)(SystemStoryUtil.InstanceControllerPath((string)(((CCharacterStageAnim)(cCharacterStageAnim2)).Controller), (string)(text))), (12), (0), (CCharacterStageAnim)(cCharacterStageAnim2), (string)(null))));
						num2 += 1;
						goto IL_01db;
					}
					case 13:
						stageContext6 = stageContext5;
						obj7 = obj6;
						stageActorConfig10 = stageActorConfig9;
						stageActorConfig11 = stageActorConfig8;
						obj8 = "Camera01";
						goto IL_0601;
					case 9:
						num = ((num2 < array.Length) ? 6 : 8);
						continue;
					case 2:
					{
						StageContext stageContext3 = stageContext4;
						object obj4 = obj5;
						StageActorConfig stageActorConfig5 = stageActorConfig6;
						stageActorConfig7.ParentActorKey = (string)parentActorKey;
						if (!flag)
						{
							stageActorConfig8 = stageActorConfig5;
							stageActorConfig9 = stageActorConfig5;
							obj6 = obj4;
							stageContext5 = stageContext3;
							num = 4;
						}
						else
						{
							stageActorConfig8 = stageActorConfig5;
							stageActorConfig9 = stageActorConfig5;
							obj6 = obj4;
							stageContext5 = stageContext3;
							num = 13;
						}
						continue;
					}
					case 5:
						{
							stageContext = stageContext2;
							obj = obj2;
							stageActorConfig = stageActorConfig2;
							stageActorConfig3 = stageActorConfig4;
							obj3 = null;
							goto IL_05c3;
						}
						IL_05c3:
						parentActorKey = obj3;
						stageActorConfig7 = stageActorConfig3;
						stageActorConfig6 = stageActorConfig;
						obj5 = obj;
						stageContext4 = stageContext;
						num = 2;
						continue;
						IL_00ae:
						num = 7;
						continue;
						IL_012f:
						num = 22;
						continue;
						IL_0601:
						parentPath = obj8;
						stageActorConfig12 = stageActorConfig11;
						stageActorConfig13 = stageActorConfig10;
						obj9 = obj7;
						stageContext8 = stageContext6;
						num = 10;
						continue;
						IL_01db:
						num = 9;
						continue;
						IL_036a:
						num = 17;
						continue;
						IL_0081:
						num = 0;
						continue;
					}
					break;
				}
				return stageContext7;
			}
			return null;
		}

		private static string AttachmentSlotKey(string ownerKey, int index)
		{
			return ZString.Concat((string)(ownerKey), (string)("Sub"), (string)(index.ToString()));
		}

		private static void RegisterAttachments(StageContext context, string ownerKey, List<CStageAttachment> attachments, int layer, int faceLod, string[] instanceSuffixes)
		{
			if (attachments == null)
			{
				return;
			}
			int num = 11;
			CStageAttachment cStageAttachment = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					Log.LogError((string)("[CharacterDetailStage] {0} 附属演员配置非法：ID={1} Controller={2}"), (string)(ownerKey), (((CStageAttachment)(cStageAttachment)).CharacterID), (string)(((CStageAttachment)(cStageAttachment)).Controller));
					goto IL_0286;
				case 1:
					if (((CStageAttachment)(cStageAttachment)).CharacterID > 0)
					{
						num = 9;
						continue;
					}
					goto IL_009c;
				case 5:
					if (num2 < attachments.Count)
					{
						num = 8;
						continue;
					}
					return;
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 7:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0292;
				case 2:
					num = ((num2 < 2) ? 1 : 4);
					continue;
				case 10:
					if (num3 < instanceSuffixes.Length)
					{
						num = 3;
						continue;
					}
					goto IL_0286;
				case 3:
				{
					string text = num3.ToString();
					((StageContext)(context)).SetActor((string)(ZString.Concat((string)(SystemStoryUtil.AttachmentSlotKey((string)(ownerKey), (ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))))))), (string)("_"), (string)(text))), (StageActorConfig)(new StageActorConfig
					{
						ActorType = (EStageActorType)(0),
						CharacterID = ((CStageAttachment)(cStageAttachment)).CharacterID,
						ControllerPath = SystemStoryUtil.InstanceControllerPath((string)(((CStageAttachment)(cStageAttachment)).Controller), (string)(instanceSuffixes[num3])),
						Layer = layer,
						FaceLod = faceLod,
						FaceBlendShapesToReset = s_characterDetailFaceBlendShapesToReset,
						SyncActorKey = ZString.Concat((string)(ownerKey), (string)("_"), (string)(text))
					}));
					num3 = ExprUtility.Add((num3), (1));
					break;
				}
				case 9:
					if (string.IsNullOrEmpty(((CStageAttachment)(cStageAttachment)).Controller))
					{
						goto IL_009c;
					}
					num = 0;
					continue;
				case 8:
					cStageAttachment = attachments[num2];
					if (cStageAttachment != null)
					{
						num = 2;
						continue;
					}
					goto IL_0286;
				default:
					num2 = 0;
					goto IL_0292;
				case 4:
					{
						Log.LogError((string)("[CharacterDetailStage] {0} 附属演员超过 {1} 个，忽略：{2}"), (string)(ownerKey), (2), (((CStageAttachment)(cStageAttachment)).CharacterID));
						goto IL_0286;
					}
					IL_0286:
					num = 7;
					continue;
					IL_009c:
					num = 6;
					continue;
					IL_0292:
					num = 5;
					continue;
				}
				num = 10;
			}
		}

		private unsafe static void CollectPreloadCharacterId(StageContext context, string key, List<int> preloadCharacterIds)
		{
			int characterID = default;
			StageActorConfig stageActorConfig = default;
						goto __obf_state_114_default;
			__obf_state_114_2:
				characterID = stageActorConfig.CharacterID;
				if (characterID > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_114_1;
				}
				return;
			__obf_state_114_0:
				if (!string.IsNullOrEmpty(stageActorConfig.PrefabPath))
				{
					return;
				}
				goto __obf_state_114_2;
			__obf_state_114_1:
				if (!preloadCharacterIds.Contains(characterID))
				{
					goto __obf_state_114_4;
				}
				return;
			__obf_state_114_default:
				if (!((StageContext)(context)).TryGetActor((string)(ZString.Concat((string)(key), (string)("_0"))), out stageActorConfig))
				{
					return;
				}
				goto __obf_state_114_0;
			__obf_state_114_4:
				preloadCharacterIds.Add(characterID);
				return;


		}

		private static StageActorConfig BuildCharacterActorConfig(int characterID, string controllerPath, int layer = -1, int faceLod = -1, CCharacterStageAnim anim = null, string prefabPath = null)
		{
			int num = 3;
			StageActorConfig stageActorConfig4 = default;
			StageActorConfig stageActorConfig6 = default;
			StageActorConfig stageActorConfig8 = default;
			StageActorConfig stageActorConfig10 = default;
			StageActorConfig stageActorConfig12 = default;
			StageActorConfig stageActorConfig13 = default;
			object showNodes = default;
			StageActorConfig stageActorConfig = default;
			StageActorConfig stageActorConfig2 = default;
			object hideNodes = default;
			while (true)
			{
				StageActorConfig stageActorConfig3;
				StageActorConfig stageActorConfig5;
				object obj;
				StageActorConfig stageActorConfig7;
				StageActorConfig stageActorConfig9;
				object obj2;
				switch (num)
				{
				case 1:
					stageActorConfig3 = stageActorConfig4;
					stageActorConfig5 = stageActorConfig6;
					obj = null;
					goto IL_00e3;
				case 0:
					stageActorConfig7 = stageActorConfig8;
					stageActorConfig9 = stageActorConfig10;
					obj2 = ((CCharacterStageAnim)(anim)).HideNodes;
					goto IL_0111;
				case 4:
				{
					StageActorConfig stageActorConfig11 = stageActorConfig12;
					stageActorConfig13.ShowNodes = (List<string>)showNodes;
					if (anim == null)
					{
						stageActorConfig10 = stageActorConfig11;
						stageActorConfig8 = stageActorConfig11;
						num = 6;
					}
					else
					{
						stageActorConfig10 = stageActorConfig11;
						stageActorConfig8 = stageActorConfig11;
						num = 0;
					}
					continue;
				}
				case 6:
					stageActorConfig7 = stageActorConfig8;
					stageActorConfig9 = stageActorConfig10;
					obj2 = null;
					goto IL_0111;
				case 2:
					stageActorConfig3 = stageActorConfig4;
					stageActorConfig5 = stageActorConfig6;
					obj = ((CCharacterStageAnim)(anim)).ShowNodes;
					goto IL_00e3;
				case 5:
					{
						StageActorConfig result = stageActorConfig;
						stageActorConfig2.HideNodes = (List<string>)hideNodes;
						return result;
					}
					IL_0111:
					hideNodes = obj2;
					stageActorConfig2 = stageActorConfig9;
					stageActorConfig = stageActorConfig7;
					num = 5;
					continue;
					IL_00e3:
					showNodes = obj;
					stageActorConfig13 = stageActorConfig5;
					stageActorConfig12 = stageActorConfig3;
					num = 4;
					continue;
				}
				StageActorConfig stageActorConfig14 = new StageActorConfig
				{
					ActorType = (EStageActorType)(0),
					CharacterID = characterID,
					PrefabPath = prefabPath,
					ControllerPath = controllerPath,
					Layer = layer,
					FaceLod = faceLod,
					FaceBlendShapesToReset = s_characterDetailFaceBlendShapesToReset
				};
				if (anim == null)
				{
					stageActorConfig6 = stageActorConfig14;
					stageActorConfig4 = stageActorConfig14;
					num = 1;
				}
				else
				{
					stageActorConfig6 = stageActorConfig14;
					stageActorConfig4 = stageActorConfig14;
					num = 2;
				}
			}
		}

		private static string InstanceControllerPath(string controllerPath, string ab)
		{
			int num = 3;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(ab))
					{
						return controllerPath;
					}
					num = 0;
					break;
				case 0:
					if (!controllerPath.EndsWith(".overrideController", (StringComparison)(4)))
					{
						text = controllerPath;
						goto IL_008c;
					}
					num = 2;
					break;
				case 2:
					text = controllerPath.Substring(0, ExprUtility.Subtract((controllerPath.Length), (".overrideController".Length)));
					goto IL_008c;
				case 1:
					{
						return ZString.Concat((string)(obj), (string)("_"), (string)(ab), (string)(".overrideController"));
					}
					IL_008c:
					obj = text;
					num = 1;
					break;
				}
			}
		}

		private static CharacterDetailStoryInput CharacterDetailStoryInputFromWorld(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 11;
			CharacterDetailStoryInput characterDetailStoryInput = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			<>c__DisplayClass64_0 obj6 = default;
			CharacterComponent characterComponent2 = default;
			object obj7 = default;
			IPCharacterData iPCharacterData = default;
			object obj = default;
			object obj5 = default;
			while (true)
			{
				object obj2;
				object obj3;
				object obj4;
				switch (num)
				{
				case 3:
					characterDetailStoryInput.BattleCharacterID = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList[0];
					break;
				case 7:
					if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).AppearanceList.Count > 0)
					{
						num = 0;
						continue;
					}
					goto IL_0190;
				default:
				{
					obj6 = new <>c__DisplayClass64_0();
					obj6.characterIP = characterIP;
					characterDetailStoryInput = new CharacterDetailStoryInput
					{
						IP = obj6.characterIP
					};
					CharacterComponent characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					if (characterComponent == null)
					{
						characterComponent2 = characterComponent;
						num = 5;
					}
					else
					{
						characterComponent2 = characterComponent;
						num = 16;
					}
					continue;
				}
				case 9:
					if (characterDetailStoryInput.BattleCharacterID > 0)
					{
						break;
					}
					goto IL_00a5;
				case 10:
					if (obj7 != null)
					{
						num = 8;
						continue;
					}
					break;
				case 8:
					if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList.Count > 0)
					{
						num = 3;
						continue;
					}
					break;
				case 16:
					obj2 = ((CharacterComponent)(characterComponent2)).GetIPCharacter((Func<IPCharacterData, bool>)(new Func<IPCharacterData, bool>(obj6.<CharacterDetailStoryInputFromWorld>b__0)));
					goto IL_02fc;
				case 1:
					if (characterDetailStoryInput.BattleCharacterID > 0)
					{
						break;
					}
					if (cIPCharacter == null)
					{
						obj3 = null;
						goto IL_0318;
					}
					num = 12;
					continue;
				case 0:
					characterDetailStoryInput.StoryCharacterID = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).AppearanceList[0];
					goto IL_0190;
				case 14:
					iPCharacterData = (IPCharacterData)obj;
					if (iPCharacterData != null)
					{
						num = 2;
						continue;
					}
					goto IL_025b;
				case 15:
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)obj6.characterIP));
					if (characterDetailStoryInput.StoryCharacterID > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_0190;
					}
					if (cIPCharacter != null)
					{
						num = 6;
						continue;
					}
					obj4 = null;
					goto IL_030a;
				case 13:
					if (obj5 != null)
					{
						num = 7;
						continue;
					}
					goto IL_0190;
				case 5:
					obj2 = null;
					goto IL_02fc;
				case 6:
					obj4 = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).AppearanceList;
					goto IL_030a;
				case 12:
					obj3 = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList;
					goto IL_0318;
				case 2:
					characterDetailStoryInput.StoryCharacterID = iPCharacterData.StoryCharacterID;
					characterDetailStoryInput.BattleCharacterID = iPCharacterData.BattleCharacterID;
					goto IL_025b;
				case 4:
					{
						if (characterDetailStoryInput.StoryCharacterID > 0)
						{
							num = 9;
							continue;
						}
						goto IL_00a5;
					}
					IL_02fc:
					obj = obj2;
					num = 14;
					continue;
					IL_0190:
					num = 1;
					continue;
					IL_030a:
					obj5 = obj4;
					num = 13;
					continue;
					IL_025b:
					num = 4;
					continue;
					IL_00a5:
					num = 15;
					continue;
					IL_0318:
					obj7 = obj3;
					num = 10;
					continue;
				}
				break;
			}
			return characterDetailStoryInput;
		}

		[AsyncStateMachine(typeof(<PlayPVPEntryStory>d__68))]
		public unsafe static ETTask PlayPVPEntryStory(string loadingPanelName = "")
		{
			<PlayPVPEntryStory>d__68 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.loadingPanelName = loadingPanelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayPVPEntryStory>d__69))]
		public unsafe static ETTask PlayPVPEntryStory(PVPEntryStoryInput input, string loadingPanelName = "")
		{
			<PlayPVPEntryStory>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.input = input;
			obj.loadingPanelName = loadingPanelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void StopPVPEntryStory()
		{
			SystemStoryUtil.StopLogicStory((8002));
		}

		[AsyncStateMachine(typeof(<PublishPVPEntryStory>d__71))]
		private unsafe static ETTask PublishPVPEntryStory(PVPEntryStoryInput input, string loadingPanelName)
		{
			<PublishPVPEntryStory>d__71 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.input = input;
			obj.loadingPanelName = loadingPanelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static PVPEntryStoryInput PVPEntryStoryInputFromWorld()
		{
			int num = 8;
			PVPBalanceComponent pVPBalanceComponent = default;
			PVPArenaComponent pVPArenaComponent = default;
			List<PVPIPCharacterData> list2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = null;
					goto IL_00f9;
				case 0:
					obj = pVPBalanceComponent.IPCharacters;
					goto IL_00f9;
				default:
				{
					PVPArenaComponent pVPArenaComponent2 = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
					if (pVPArenaComponent2 == null)
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 1;
					}
					else
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 2;
					}
					break;
				}
				case 3:
					if (list2.Count == 0)
					{
						goto IL_009e;
					}
					num = 7;
					break;
				case 5:
					Log.LogWarning((string)("[PlayPVPEntryStory] 天平赛阵容为空，跳过入场剧情"));
					return null;
				case 6:
					list2 = (List<PVPIPCharacterData>)obj2;
					if (list2 != null)
					{
						num = 3;
						break;
					}
					goto IL_009e;
				case 4:
					obj = null;
					goto IL_00f9;
				case 2:
				{
					PVPBalanceComponent pVPBalanceComponent2 = ((PVPArenaComponent)(pVPArenaComponent)).BalanceComp();
					if (pVPBalanceComponent2 == null)
					{
						pVPBalanceComponent = pVPBalanceComponent2;
						num = 4;
					}
					else
					{
						pVPBalanceComponent = pVPBalanceComponent2;
						num = 0;
					}
					break;
				}
				case 7:
					{
						List<int> list = new List<int>(list2.Count);
						List<PVPIPCharacterData>.Enumerator enumerator = list2.GetEnumerator();
						try
						{
							while (true)
							{
								IL_016f:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0123;
									}
									PVPIPCharacterData current = enumerator.Current;
									list.Add(SystemStoryUtil.GetPVPActorID((cfg.ip_character.IPCharacterEnum)((int)((PVPIPCharacterData)(current)).IP)));
									goto IL_016f;
									continue;
									end_IL_0123:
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
							_ => new PVPEntryStoryInput
							{
								CharacterIDs = list
							}, 
						};
					}
					IL_00f9:
					obj2 = obj;
					num = 6;
					break;
					IL_009e:
					num = 5;
					break;
				}
			}
		}

		private static DisplayStoryPlan BuildPVPEntryPlan(PVPEntryStoryInput input)
		{
			object obj = input?.CharacterIDs;
			int num = 7;
			int num2 = default;
			int num4 = default;
			DisplayStoryPlan displayStoryPlan = default;
			int num3 = default;
			IReadOnlyList<int> readOnlyList = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 < num4)
					{
						num = 5;
						continue;
					}
					return displayStoryPlan;
				case 5:
					num3 = readOnlyList[num2];
					num = ((num3 <= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 1);
					continue;
				case 0:
					if (readOnlyList.Count == 0)
					{
						goto IL_014b;
					}
					num = 6;
					continue;
				case 6:
					displayStoryPlan = new DisplayStoryPlan
					{
						LogicID = 8002,
						Context = new DisplayContext()
					};
					num4 = Math.Min(readOnlyList.Count, PVPEntrySlotIndices.Length);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0075;
				case 4:
					num2 += 1;
					goto IL_0075;
				case 3:
					Log.LogWarning((string)("[PlayPVPEntryStory] 第 {0} 个出场角色无效，跳过该槽位"), (num2));
					break;
				default:
					readOnlyList = (IReadOnlyList<int>)obj;
					if (readOnlyList != null)
					{
						num = 0;
						continue;
					}
					goto IL_014b;
				case 1:
					{
						DisplayContext context = displayStoryPlan.Context;
						DisplaySlotContext displaySlotContext = new DisplaySlotContext(PVPEntrySlotIndices[num2]);
						((DisplaySlotContext)(displaySlotContext)).CharacterID = (num3);
						((DisplaySlotContext)(((DisplayContext)(context)).AddSlotContext((DisplaySlotContext)(displaySlotContext)))).SetState((EDisplayAnimState)(100), (string)("Display/DisplayCutscene_PVP_FakeCultivation.prefab"), (string)(null));
						displayStoryPlan.PreloadCharacterIds.Add(num3);
						break;
					}
					IL_0075:
					num = 2;
					continue;
					IL_014b:
					return null;
				}
				num = 4;
			}
		}

		private static int GetPVPActorID(cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 2;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					obj2 = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).AppearanceList;
					goto IL_00c0;
				default:
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ip));
					if (cIPCharacter == null)
					{
						obj2 = null;
						goto IL_00c0;
					}
					num = 4;
					continue;
				case 1:
					if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).AppearanceList.Count > 0)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (obj != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						return ((cfg.ip_character.CIPCharacter)(cIPCharacter)).AppearanceList[0];
					}
					IL_00c0:
					obj = obj2;
					num = 3;
					continue;
				}
				break;
			}
			return -1;
		}

		static SystemStoryUtil()
		{
			string[] array = new string[2];
			array[0] = "ExprEyeClose";
			array[1] = "ExprFrown";
			s_characterDetailFaceBlendShapesToReset = array;
			string[] array2 = new string[3];
			array2[0] = "Couple_Loop_Cam";
			array2[1] = "Story_Loop_Cam";
			array2[2] = "Battle_Loop_Cam";
			StageCameraIdleStates = array2;
			StageCameraIdleStateHashes = VGame.FunctionView.Stage.ToHashes((IReadOnlyList<string>)(StageCameraIdleStates));
			s_characterDetailReloadRedirects = new Dictionary<string, string>
			{
				{ "Couple_Loop", "Couple_In" },
				{ "Couple_Loop_Cam", "Couple_In_Cam" }
			};
			s_singleInstanceSuffixes = new string[1];
			string[] array3 = new string[2];
			array3[ExprUtility.Multiply((-1691519837), (0))] = "A";
			array3[ExprUtility.Xor((-2097817526), (-2097817525))] = "B";
			s_dualInstanceSuffixes = array3;
			int[] array4 = new int[ExprUtility.Add((2018297415), (-2018297411))];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array4, __ldtoken(<PrivateImplementationDetails>.F565169B16BA9172A376C4BBC695B7586ADD01DC1142CDBBDF803D30DC68A148), 16, 91, -1758247615);
			PVPEntrySlotIndices = array4;
		}
	}
}
