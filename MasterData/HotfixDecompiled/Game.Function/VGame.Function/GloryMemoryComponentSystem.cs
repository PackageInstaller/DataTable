namespace VGame.Function
{
	[FriendOf(typeof(GloryMemoryComponent))]
	public static class GloryMemoryComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_GloryMemoryComponent_ResetSystem : ResetSystem<GloryMemoryComponent>
		{
			protected override void Reset(GloryMemoryComponent self)
			{
				GloryMemoryComponentSystem.Reset((GloryMemoryComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DiscardAllUnsaveTeamAsync>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GloryMemoryComponent self;

			private List<int> <slotIdList>5__2;

			private object <>u__1;

			private List<int>.Enumerator <>7__wrap2;

			private int <teamId>5__4;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					ETTask<bool> eTTask = default;
					int num2;
					switch (num)
					{
					case 1:
						num2 = 10;
						goto IL_0030;
					case 0:
						num2 = 0;
						goto IL_0030;
					default:
						num2 = 14;
						goto IL_0030;
					case 2:
						break;
						IL_0030:
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = ((!((GloryMemoryComponent)(self)).IsFirstGloryMemory()) ? 11 : 5);
								continue;
							case 9:
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 10:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0257;
							case 7:
								num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 4 : 2);
								continue;
							case 12:
								eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(self)).NetworkComp())).RequestAndSyncGloryMemoryBriefInfo((-1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (IList<int>)(null)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 9;
									continue;
								}
								goto IL_0257;
							case 8:
								<slotIdList>5__2 = new List<int>(4);
								<>7__wrap2 = self.UnsaveTeamIdList.GetEnumerator();
								break;
							case 5:
								Log.LogWarning((string)("[GloryMemory] 首张荣耀之证不允许放弃"));
								flag = (byte)(0) != 0;
								goto end_IL_0030;
							case 6:
								Log.LogError((string)("[GloryMemory][Network] 放弃未保存队伍失败：拉取简要信息失败"));
								flag = (byte)(0) != 0;
								goto end_IL_0030;
							case 1:
								if (self.TeamBriefList.Count != 0)
								{
									goto IL_0324;
								}
								goto IL_0361;
							case 4:
								if (self.TeamBriefList != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_0361;
							case 11:
								eTTask = ((ETTask<bool>)(((GloryMemoryComponent)(self)).RequestAndCheckUnsaveTeamAsync())).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 13;
									continue;
								}
								goto IL_0263;
							case 2:
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								goto end_IL_0030;
							case 13:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
								if (!((ETTask<bool>)(eTTask)).GetResult())
								{
									num2 = 6;
									continue;
								}
								goto IL_0324;
							case 0:
								{
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0263;
								}
								IL_0263:
								num2 = 7;
								continue;
								IL_0361:
								num2 = 12;
								continue;
								IL_0324:
								num2 = 8;
								continue;
								IL_0257:
								num2 = 3;
								continue;
							}
							goto end_IL_01b1;
							continue;
							end_IL_0030:
							break;
						}
						goto end_IL_0024;
						end_IL_01b1:
						break;
					}
					try
					{
						num2 = 6;
						GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
						int num3 = default;
						object obj = default;
						GloryMemorySlotBriefData gloryMemorySlotBriefData = default;
						while (true)
						{
							List<GloryMemorySlotBriefData> list;
							switch (num2)
							{
							case 0:
								eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(self)).NetworkComp())).RequestGloryMemorySaveSlot((<teamId>5__4), (ZoneGloryMemorySaveSlotReq.Types.Action)(2), (-1), (IList<int>)(<slotIdList>5__2)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 12;
									continue;
								}
								goto IL_05b2;
							case 13:
								<teamId>5__4 = <>7__wrap2.Current;
								gloryMemoryTeamBriefData = ((GloryMemoryComponent)(self)).GetTeamBriefDataById((<teamId>5__4));
								list = gloryMemoryTeamBriefData?.SlotList;
								break;
							case 1:
								num2 = ((num3 < 4) ? 9 : 0);
								continue;
							case 5:
								if (<>7__wrap2.MoveNext())
								{
									num2 = 13;
									continue;
								}
								goto end_IL_036e;
							case 2:
								<slotIdList>5__2.Clear();
								num3 = 0;
								goto IL_05ca;
							case 14:
								Log.LogError((string)("[GloryMemory][Network] 放弃未保存队伍失败：队伍简要数据不存在: teamId={0}"), (<teamId>5__4));
								flag = (byte)(0) != 0;
								goto end_IL_0375;
							case 4:
								num3 = ExprUtility.Add((num3), (1));
								goto IL_05ca;
							case 7:
								Log.LogError((string)("[GloryMemory][Network] 放弃未保存队伍失败: teamId={0}"), (<teamId>5__4));
								flag = (byte)(0) != 0;
								goto end_IL_0375;
							case 12:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
								num2 = ((obj == null) ? 14 : 2);
								continue;
							case 8:
								<slotIdList>5__2.Add(gloryMemorySlotBriefData.SlotId);
								goto IL_05d6;
							case 15:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_05b2;
							case 11:
							{
								Scene scene = ((Entity)(self)).ClientScene();
								List<ZoneCultivateRedPointClearItem> list2 = new List<ZoneCultivateRedPointClearItem>();
								ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = new ZoneCultivateRedPointClearItem();
								((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedPointId = (24);
								((RepeatedField<int>)(((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedSysList)).Add((<teamId>5__4));
								list2.Add(zoneCultivateRedPointClearItem);
								((ETTask<ZoneCultivateRedPointClearResp>)(RedPointNetworkUtil.RequestCultivateRedPointClear((Scene)(scene), (IList<ZoneCultivateRedPointClearItem>)(list2)))).Coroutine();
								Log.LogInfo((string)("[GloryMemory][Network] 放弃未保存队伍成功: teamId={0} formalSlotCount={1}"), (<teamId>5__4), (<slotIdList>5__2.Count));
								goto IL_0675;
							}
							default:
								if (num == 2)
								{
									num2 = 15;
									continue;
								}
								goto IL_0675;
							case 10:
								num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 7 : 11);
								continue;
							case 9:
								{
									gloryMemorySlotBriefData = ((GloryMemoryComponent)(self)).GetSlotBriefDataByShowPosition((GloryMemoryTeamBriefData)(gloryMemoryTeamBriefData), (num3));
									if (gloryMemorySlotBriefData != null)
									{
										num2 = 8;
										continue;
									}
									goto IL_05d6;
								}
								IL_05ca:
								num2 = 1;
								continue;
								IL_0675:
								num2 = 5;
								continue;
								IL_05d6:
								num2 = 4;
								continue;
								IL_05b2:
								num2 = 10;
								continue;
							}
							obj = list;
							num2 = 3;
							continue;
							end_IL_0375:
							break;
						}
						goto end_IL_0024;
						end_IL_036e:;
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap2 = default;
						self.UnsaveTeamIdList.Clear();
						flag = (byte)(1) != 0;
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
					<>1__state = -2;
					<slotIdList>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<slotIdList>5__2 = null;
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
		private struct <RequestAndCheckUnsaveTeamAsync>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GloryMemoryComponent self;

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
					int num2 = ((num != 0) ? 0 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 5 : 1);
							continue;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00da;
						default:
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(self)).NetworkComp())).RequestAndSyncGloryMemoryBriefInfo((-1), (((byte)(1))) != 0, (IList<int>)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00da;
						case 5:
							Log.LogError((string)("[GloryMemory][Network] 拉取简要信息失败，回落本地未保存列表判断"));
							flag = ((GloryMemoryComponent)(self)).HasUnsaveTeam();
							break;
						case 1:
							{
								flag = ((GloryMemoryComponent)(self)).HasUnsaveTeam();
								break;
							}
							IL_00da:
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

		[EntitySystem]
		private static void Reset(this GloryMemoryComponent self)
		{
		}

		public static void SyncFromBriefInfo(this GloryMemoryComponent self, ZoneGloryMemoryBriefInfoResp resp)
		{
			self.TeamBriefList = GloryMemoryComponentSystem.ConvertToBriefDataList((ZoneGloryMemoryBriefInfoResp)(resp));
		}

		public static void SyncFromTeamDetail(this GloryMemoryComponent self, ZoneGloryMemoryTeamDetailResp resp)
		{
						goto __obf_state_100_default;
			__obf_state_100_0:
				self.TeamDetailDict = new Dictionary<int, GloryMemoryTeamDetailData>();
				goto IL_0037;
			__obf_state_100_default:
				if (self.TeamDetailDict == null)
				{
					goto __obf_state_100_0;
				}
				goto IL_0037;
			__obf_state_100_1:
				{
					self.TeamDetailDict[((ZoneGloryMemoryTeamDetailResp)(resp)).TeamId] = GloryMemoryComponentSystem.ConvertToTeamDetailData((ZoneGloryMemoryTeamDetailResp)(resp));
					return;
				}
			IL_0037:
				goto __obf_state_100_1;


		}

		public static void SyncFromBackgroundStory(this GloryMemoryComponent self, ZoneGloryMemoryBackgroundStoryResp resp)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.BackgroundStoryDict == null)
					{
						num = 1;
						break;
					}
					goto IL_0041;
				case 1:
					self.BackgroundStoryDict = new Dictionary<int, List<GloryMemoryChapterProgressData>>();
					goto IL_0041;
				case 2:
					{
						List<GloryMemoryChapterProgressData> list = new List<GloryMemoryChapterProgressData>();
						using (IEnumerator<ZoneGloryMemoryChapterProgressMsg> enumerator = ((ZoneGloryMemoryBackgroundStoryResp)(resp)).ChapterList.GetEnumerator())
						{
							while (true)
							{
								IL_007a:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0068;
										}
										num = 0;
										continue;
									}
									ZoneGloryMemoryChapterProgressMsg current = enumerator.Current;
									list.Add(GloryMemoryComponentSystem.GetChapterProgressDataFromServer((ZoneGloryMemoryChapterProgressMsg)(current)));
									goto IL_007a;
									continue;
									end_IL_0068:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						}
						self.BackgroundStoryDict[((ZoneGloryMemoryBackgroundStoryResp)(resp)).TeamId] = list;
						return;
					}
					IL_0041:
					num = 2;
					break;
				}
			}
		}

		public static void SyncUnsaveTeamIdListFromLogin(this GloryMemoryComponent self, RoleLoginCultivateInfoMsg info)
		{
			GloryMemoryComponent gloryMemoryComponent = default;
						goto __obf_state_101_default;
			__obf_state_101_default:
				gloryMemoryComponent = self;
				if (gloryMemoryComponent.UnsaveTeamIdList == null)
				{
					goto __obf_state_101_2;
				}
				goto IL_0043;
			__obf_state_101_2:
				gloryMemoryComponent.UnsaveTeamIdList = new List<int>();
				goto IL_0043;
			__obf_state_101_1:
				{
					self.UnsaveTeamIdList.Clear();
					self.UnsaveTeamIdList.AddRange(((RoleLoginCultivateInfoMsg)(info)).GloryMemoryUnsaveTeamIdList);
					RepeatedField<int>[] array = new RepeatedField<int>[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[0] = ((RoleLoginCultivateInfoMsg)(info)).GloryMemoryUnsaveTeamIdList;
					string text = ZString.Join((string)(","), (array));
					Log.LogInfo((string)("[GloryMemory][Sync] 登录同步未保存队伍列表: count={0} list=[{1}]"), (((RepeatedField<int>)(((RoleLoginCultivateInfoMsg)(info)).GloryMemoryUnsaveTeamIdList)).Count), (string)(text));
					return;
				}
			IL_0043:
				goto __obf_state_101_1;


		}

		public static void SyncSaveStateFromLogin(this GloryMemoryComponent self, RoleLoginGloryMemoryInfoMsg info)
		{
			int num = 1;
			GloryMemoryComponent gloryMemoryComponent3 = default;
			GloryMemoryComponent gloryMemoryComponent = default;
			int hasSavedGloryMemory = default;
			while (true)
			{
				GloryMemoryComponent gloryMemoryComponent2;
				int num2;
				switch (num)
				{
				case 2:
					gloryMemoryComponent2 = gloryMemoryComponent3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0063;
				case 0:
					gloryMemoryComponent2 = gloryMemoryComponent3;
					num2 = (((RoleLoginGloryMemoryInfoMsg)(info)).GloryMemorySaveState ? 1 : 0);
					goto IL_0063;
				case 3:
					{
						gloryMemoryComponent.HasSavedGloryMemory = (byte)hasSavedGloryMemory != 0;
						Log.LogInfo((string)("[GloryMemory][Sync] 登录同步保存状态: HasSavedGloryMemory={0}"), ((self.HasSavedGloryMemory ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0063:
					hasSavedGloryMemory = num2;
					gloryMemoryComponent = gloryMemoryComponent2;
					num = 3;
					continue;
				}
				if (info == null)
				{
					gloryMemoryComponent3 = self;
					num = 2;
				}
				else
				{
					gloryMemoryComponent3 = self;
					num = 0;
				}
			}
		}

		public static bool IsFirstGloryMemory(this GloryMemoryComponent self)
		{
			return (self.HasSavedGloryMemory ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		}

		public static void MarkGloryMemorySaved(this GloryMemoryComponent self)
		{
			self.HasSavedGloryMemory = (byte)(1) != 0;
		}

		public static void ReconcileTempTeamRedPoint(this GloryMemoryComponent self)
		{
			int num = 0;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((RedPointComponent)(redPointComponent)).ReconcileGloryMemoryTempTeamRedPoint((IList<int>)(self.UnsaveTeamIdList), (((byte)(0))) != 0);
					return;
				}
				RedPointComponent redPointComponent2 = ((Entity)(self)).RedPointComp();
				if (redPointComponent2 == null)
				{
					redPointComponent = redPointComponent2;
					num = 2;
				}
				else
				{
					redPointComponent = redPointComponent2;
					num = 1;
				}
			}
		}

		public static GloryMemoryTeamBriefData GetTeamBriefDataById(this GloryMemoryComponent self, int teamId)
		{
			int num = 1;
			GloryMemoryTeamBriefData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.TeamBriefList == null)
					{
						return null;
					}
					break;
				case 0:
				{
					List<GloryMemoryTeamBriefData>.Enumerator enumerator = self.TeamBriefList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0073:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									return current;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0046;
								}
								current = enumerator.Current;
								if (current.TeamId == teamId)
								{
									num = 2;
									continue;
								}
								goto IL_0073;
								continue;
								end_IL_0046:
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
					return null;
				}
				}
				num = 0;
			}
		}

		public static int GetFirstTeamIdWithSlot(this GloryMemoryComponent self)
		{
			int num = 2;
			GloryMemoryTeamBriefData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((self.TeamBriefList != null) ? 1 : 0);
					break;
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
				{
					List<GloryMemoryTeamBriefData>.Enumerator enumerator = self.TeamBriefList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_007d:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!current.HasTempSlot)
									{
										goto IL_007d;
									}
									goto IL_008f;
								default:
									current = enumerator.Current;
									if (current.SlotCount <= 0)
									{
										num = 0;
										continue;
									}
									goto IL_008f;
								case 2:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 1;
									continue;
								case 3:
									{
										return current.TeamId;
									}
									IL_008f:
									num = 3;
									continue;
								}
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
						_ => 0, 
					};
				}
				}
			}
		}

		public static bool HasNewBadge(this GloryMemoryComponent self, int teamId)
		{
			int num = 0;
			HashSet<int> hashSet = default;
			CGloryMemoryBadge current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 1:
					if (((HashSet<int>)(hashSet)).Count == 0)
					{
						goto IL_0029;
					}
					num = 2;
					break;
				default:
					hashSet = ((RedPointComponent)(((Entity)(self)).RedPointComp())).GetSysList((ExprUtility.Xor((1470916642), (1470916667))));
					if (hashSet != null)
					{
						num = 1;
						break;
					}
					goto IL_0029;
				case 2:
					{
						List<CGloryMemoryBadge>.Enumerator enumerator = ((TbGloryMemoryBadge)(((Tables)(CfgManager.tables)).TbGloryMemoryBadge)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e7:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (((HashSet<int>)(hashSet)).Contains((((CGloryMemoryBadge)(current)).BadgeID)))
										{
											num = 0;
											continue;
										}
										break;
									case 1:
										if (((CGloryMemoryBadge)(current)).TeamID != (cfg.TeamName.TeamID)(1275490744 ^ 0x4C07F727))
										{
											break;
										}
										goto IL_0136;
									default:
										current = enumerator.Current;
										if (((CGloryMemoryBadge)(current)).TeamID != (cfg.TeamName.TeamID)teamId)
										{
											num = 1;
											continue;
										}
										goto IL_0136;
									case 0:
										return (byte)(1) != 0;
									case 4:
										{
											if (enumerator.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_00c1;
										}
										IL_0136:
										num = 3;
										continue;
									}
									goto IL_00e7;
									continue;
									end_IL_00c1:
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
					IL_0029:
					num = 3;
					break;
				}
			}
		}

		public static bool HasNewChapter(this GloryMemoryComponent self, int teamId)
		{
			int num = 0;
			HashSet<int> hashSet = default;
			CGloryMemoryStory current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 2:
					if (((HashSet<int>)(hashSet)).Count != 0)
					{
						num = 1;
						break;
					}
					goto IL_007c;
				default:
					hashSet = ((RedPointComponent)(((Entity)(self)).RedPointComp())).GetSysList((26));
					if (hashSet != null)
					{
						num = 2;
						break;
					}
					goto IL_007c;
				case 1:
					{
						List<CGloryMemoryStory>.Enumerator enumerator = ((TbGloryMemoryStory)(((Tables)(CfgManager.tables)).TbGloryMemoryStory)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00cb:
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (((CGloryMemoryStory)(current)).TeamID == (cfg.TeamName.TeamID)teamId)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										if (((HashSet<int>)(hashSet)).Contains((((CGloryMemoryStory)(current)).ChapterID)))
										{
											num = 2;
											continue;
										}
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00b2;
									case 2:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									}
									goto IL_00cb;
									continue;
									end_IL_00b2:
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
					IL_007c:
					num = 3;
					break;
				}
			}
		}

		public static GloryMemoryTeamDetailData GetTeamDetailDataById(this GloryMemoryComponent self, int teamId)
		{
			int num = 1;
			Dictionary<int, GloryMemoryTeamDetailData> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 2:
					return dictionary.GetValueOrDefault(teamId);
				}
				Dictionary<int, GloryMemoryTeamDetailData> teamDetailDict = self.TeamDetailDict;
				if (teamDetailDict == null)
				{
					dictionary = teamDetailDict;
					num = 0;
				}
				else
				{
					dictionary = teamDetailDict;
					num = 2;
				}
			}
		}

		public static GloryMemorySlotBriefData GetSlotBriefDataByShowPosition(this GloryMemoryComponent self, GloryMemoryTeamBriefData teamBriefData, int showPosition)
		{
			object obj = teamBriefData?.SlotList;
			int num = 1;
			GloryMemorySlotBriefData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (obj == null)
					{
						return null;
					}
					break;
				case 0:
				{
					List<GloryMemorySlotBriefData>.Enumerator enumerator = teamBriefData.SlotList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0089:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									return current;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0056;
								}
								current = enumerator.Current;
								if (current.ShowPosition == showPosition)
								{
									num = 0;
									continue;
								}
								goto IL_0089;
								continue;
								end_IL_0056:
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
					return null;
				}
				}
				num = 0;
			}
		}

		public static GloryMemorySlotDetailData GetSlotDetailDataByTeamIdAndShowPosition(this GloryMemoryComponent self, int teamId, int showPosition)
		{
			int num = 0;
			GloryMemoryTeamDetailData gloryMemoryTeamDetailData = default;
			object obj2 = default;
			object obj3 = default;
			Dictionary<int, GloryMemoryTeamDetailData> dictionary = default;
			GloryMemorySlotDetailData current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = null;
					goto IL_0086;
				case 5:
					gloryMemoryTeamDetailData = (GloryMemoryTeamDetailData)obj2;
					obj3 = gloryMemoryTeamDetailData?.SlotList;
					num = 1;
					break;
				case 1:
					if (obj3 == null)
					{
						return null;
					}
					num = 2;
					break;
				case 3:
					obj = dictionary.GetValueOrDefault(teamId);
					goto IL_0086;
				default:
				{
					Dictionary<int, GloryMemoryTeamDetailData> teamDetailDict = self.TeamDetailDict;
					if (teamDetailDict == null)
					{
						dictionary = teamDetailDict;
						num = 4;
					}
					else
					{
						dictionary = teamDetailDict;
						num = 3;
					}
					break;
				}
				case 2:
					{
						List<GloryMemorySlotDetailData>.Enumerator enumerator = gloryMemoryTeamDetailData.SlotList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d5:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										return current;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00b7;
										}
										num = 2;
										continue;
									}
									current = enumerator.Current;
									if (current.ShowPosition == showPosition)
									{
										num = 1;
										continue;
									}
									goto IL_00d5;
									continue;
									end_IL_00b7:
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
						return null;
					}
					IL_0086:
					obj2 = obj;
					num = 5;
					break;
				}
			}
		}

		public static GloryMemorySlotDetailData GetSlotDetailDataByTeamIdAndThirdKey(this GloryMemoryComponent self, int teamId, int thirdKey)
		{
			int num = 4;
			Dictionary<int, GloryMemoryTeamDetailData> dictionary = default;
			object obj3 = default;
			GloryMemoryTeamDetailData gloryMemoryTeamDetailData = default;
			object obj = default;
			GloryMemorySlotDetailData current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = dictionary.GetValueOrDefault(teamId);
					goto IL_0086;
				case 5:
					obj2 = null;
					goto IL_0086;
				default:
				{
					Dictionary<int, GloryMemoryTeamDetailData> teamDetailDict = self.TeamDetailDict;
					if (teamDetailDict == null)
					{
						dictionary = teamDetailDict;
						num = 5;
					}
					else
					{
						dictionary = teamDetailDict;
						num = 0;
					}
					break;
				}
				case 3:
					if (obj3 != null)
					{
						num = 1;
						break;
					}
					return null;
				case 2:
					gloryMemoryTeamDetailData = (GloryMemoryTeamDetailData)obj;
					obj3 = gloryMemoryTeamDetailData?.SlotList;
					num = 3;
					break;
				case 1:
					{
						List<GloryMemorySlotDetailData>.Enumerator enumerator = gloryMemoryTeamDetailData.SlotList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00ee:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										return current;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_00b7;
									}
									current = enumerator.Current;
									if (current.ThirdKey == thirdKey)
									{
										num = 1;
										continue;
									}
									goto IL_00ee;
									continue;
									end_IL_00b7:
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
						return null;
					}
					IL_0086:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		public static void SyncSlotTagList(this GloryMemoryComponent self, int teamId, int slotId, IReadOnlyList<string> tagList)
		{
			int num = 1;
			GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
			object obj = default;
			GloryMemorySlotBriefData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					gloryMemoryTeamBriefData = ((GloryMemoryComponent)(self)).GetTeamBriefDataById((teamId));
					obj = gloryMemoryTeamBriefData?.SlotList;
					num = 0;
					continue;
				case 0:
					if (obj != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
				{
					List<GloryMemorySlotBriefData>.Enumerator enumerator = gloryMemoryTeamBriefData.SlotList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0092:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									GloryMemoryComponentSystem.CopyTagList((List<string>)(current.TagList), (IReadOnlyList<string>)(tagList));
									goto end_IL_0074;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0074;
								}
								current = enumerator.Current;
								if (current.SlotId == slotId)
								{
									num = 0;
									continue;
								}
								goto IL_0092;
								continue;
								end_IL_0074:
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
			}
			num = 2;
			GloryMemoryTeamDetailData gloryMemoryTeamDetailData = default;
			object obj2 = default;
			GloryMemorySlotDetailData current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					gloryMemoryTeamDetailData = ((GloryMemoryComponent)(self)).GetTeamDetailDataById((teamId));
					obj2 = gloryMemoryTeamDetailData?.SlotList;
					num = 0;
					continue;
				case 0:
					if (obj2 != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
				{
					List<GloryMemorySlotDetailData>.Enumerator enumerator2 = gloryMemoryTeamDetailData.SlotList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_01d9:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									GloryMemoryComponentSystem.CopyTagList((List<string>)(current2.TagList), (IReadOnlyList<string>)(tagList));
									goto end_IL_0179;
								case 1:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_0179;
									}
									num = 2;
									continue;
								}
								current2 = enumerator2.Current;
								if (current2.ThirdKey == slotId)
								{
									num = 0;
									continue;
								}
								goto IL_01d9;
								continue;
								end_IL_0179:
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
			}
			num = 3;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					return;
				default:
				{
					Scene scene2 = ((Entity)(self)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 2;
					}
					else
					{
						scene = scene2;
						num = 1;
					}
					break;
				}
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					break;
				}
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_GloryMemorySlotTagChanged
					{
						TeamId = teamId,
						SlotId = slotId
					}));
					return;
				}
			}
		}

		public static void SyncSlotBriefFromDetail(this GloryMemoryComponent self, int teamId, int slotId)
		{
			int num = 1;
			GloryMemorySlotDetailData gloryMemorySlotDetailData = default;
			while (true)
			{
				switch (num)
				{
				default:
					gloryMemorySlotDetailData = ((GloryMemoryComponent)(self)).GetSlotDetailDataByTeamIdAndThirdKey((teamId), (slotId));
					if (gloryMemorySlotDetailData == null)
					{
						return;
					}
					break;
				case 0:
					GloryMemoryComponentSystem.ApplySlotBriefFromDetail((List<GloryMemoryTeamBriefData>)(self.TeamBriefList), (teamId), (GloryMemorySlotDetailData)(gloryMemorySlotDetailData));
					return;
				}
				num = 0;
			}
		}

		public static void ApplySlotBriefFromDetail(List<GloryMemoryTeamBriefData> briefList, int teamId, GloryMemorySlotDetailData detail)
		{
			if (briefList == null || detail == null)
			{
				return;
			}
			int num = 8;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			GloryMemorySlotBriefData gloryMemorySlotBriefData2 = default;
			GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
			GloryMemorySlotMemberDetailData gloryMemorySlotMemberDetailData = default;
			GloryMemorySlotMemberBriefData gloryMemorySlotMemberBriefData = default;
			GloryMemorySlotBriefData gloryMemorySlotBriefData = default;
			object obj = default;
			while (true)
			{
				List<GloryMemorySlotBriefData> list;
				switch (num)
				{
				case 4:
					num3 += 1;
					goto IL_0221;
				case 20:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0293;
				case 18:
					if (briefList[num2].TeamId == teamId)
					{
						num = 17;
						continue;
					}
					goto IL_022d;
				case 19:
					gloryMemorySlotBriefData2 = null;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0293;
				case 12:
					gloryMemorySlotBriefData2 = gloryMemoryTeamBriefData.SlotList[num4];
					goto IL_01fd;
				case 11:
					num2 += 1;
					goto IL_03c4;
				case 5:
					if (num3 >= detail.Members.Count)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					gloryMemorySlotMemberDetailData = detail.Members[num3];
					if (gloryMemorySlotMemberDetailData != null)
					{
						num = 7;
						continue;
					}
					goto IL_0245;
				case 13:
					if (briefList[num2] != null)
					{
						num = 18;
						continue;
					}
					goto IL_022d;
				case 0:
					if (num4 < gloryMemoryTeamBriefData.SlotList.Count)
					{
						num = 2;
						continue;
					}
					goto IL_01fd;
				case 2:
					if (gloryMemoryTeamBriefData.SlotList[num4] != null)
					{
						num = 14;
						continue;
					}
					goto IL_0334;
				case 22:
					gloryMemorySlotBriefData2.MemberBriefList.Clear();
					if (detail.Members != null)
					{
						num = 1;
						continue;
					}
					return;
				case 14:
					if (gloryMemoryTeamBriefData.SlotList[num4].SlotId == detail.ThirdKey)
					{
						num = 12;
						continue;
					}
					goto IL_0334;
				case 7:
					gloryMemorySlotMemberBriefData = new GloryMemorySlotMemberBriefData
					{
						IpId = gloryMemorySlotMemberDetailData.IpId,
						IsLeader = gloryMemorySlotMemberDetailData.IsLeader,
						IsChampionColor = gloryMemorySlotMemberDetailData.IsChampionColor,
						Vtype = gloryMemorySlotMemberDetailData.Vtype,
						DancePerformance = gloryMemorySlotMemberDetailData.DancePerformance
					};
					num = ((!gloryMemorySlotMemberBriefData.IsLeader) ? 10 : 6);
					continue;
				case 6:
					gloryMemorySlotBriefData2.MemberBriefList.Insert(0, gloryMemorySlotMemberBriefData);
					goto IL_0245;
				case 1:
					num3 = 0;
					goto IL_0221;
				case 21:
					gloryMemorySlotBriefData2.Point = detail.Point;
					gloryMemorySlotBriefData2.Grade = detail.Grade;
					gloryMemorySlotBriefData2.ScriptID = detail.ScriptID;
					gloryMemorySlotBriefData2.Fans = detail.Fans;
					GloryMemoryComponentSystem.CopyTagList((List<string>)(gloryMemorySlotBriefData2.TagList), (IReadOnlyList<string>)(detail.TagList));
					gloryMemorySlotBriefData = gloryMemorySlotBriefData2;
					if (gloryMemorySlotBriefData.MemberBriefList == null)
					{
						num = 15;
						continue;
					}
					goto IL_0214;
				case 10:
					gloryMemorySlotBriefData2.MemberBriefList.Add(gloryMemorySlotMemberBriefData);
					goto IL_0245;
				case 15:
					gloryMemorySlotBriefData.MemberBriefList = new List<GloryMemorySlotMemberBriefData>();
					goto IL_0214;
				case 16:
					if (obj == null)
					{
						return;
					}
					num = 19;
					continue;
				case 17:
					gloryMemoryTeamBriefData = briefList[num2];
					goto IL_0089;
				case 9:
					if (num2 < briefList.Count)
					{
						num = 13;
						continue;
					}
					goto IL_0089;
				default:
					{
						gloryMemoryTeamBriefData = null;
						num2 = 0;
						goto IL_03c4;
					}
					IL_0245:
					num = 4;
					continue;
					IL_0089:
					list = gloryMemoryTeamBriefData?.SlotList;
					break;
					IL_0293:
					num = 0;
					continue;
					IL_03c4:
					num = 9;
					continue;
					IL_0214:
					num = 22;
					continue;
					IL_01fd:
					if (gloryMemorySlotBriefData2 != null)
					{
						num = 21;
						continue;
					}
					return;
					IL_0334:
					num = 20;
					continue;
					IL_0221:
					num = 5;
					continue;
					IL_022d:
					num = 11;
					continue;
				}
				obj = list;
				num = 16;
			}
		}

		private static void CopyTagList(List<string> target, IReadOnlyList<string> source)
		{
			if (target == null)
			{
				return;
			}
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					target.Add(source[num2]);
					num2 += 1;
					break;
				case 1:
					target.Clear();
					if (source == null)
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					if (num2 < source.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					num2 = 0;
					break;
				default:
					if (target == source)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 4;
			}
		}

		public static bool HasTeamDetailData(this GloryMemoryComponent self, int teamId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return self.TeamDetailDict.ContainsKey(teamId);
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((self.TeamDetailDict != null) ? 1 : 2);
			}
		}

		public static void InvalidateTeamDetail(this GloryMemoryComponent self, int teamId)
		{
			int num = 0;
			Dictionary<int, GloryMemoryTeamDetailData> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					dictionary.Remove(teamId);
					return;
				}
				Dictionary<int, GloryMemoryTeamDetailData> teamDetailDict = self.TeamDetailDict;
				if (teamDetailDict == null)
				{
					dictionary = teamDetailDict;
					num = 2;
				}
				else
				{
					dictionary = teamDetailDict;
					num = 1;
				}
			}
		}

		public static List<GloryMemoryChapterProgressData> GetChapterProgressDataListById(this GloryMemoryComponent self, int teamId)
		{
			int num = 0;
			Dictionary<int, List<GloryMemoryChapterProgressData>> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 2:
					return dictionary.GetValueOrDefault(teamId);
				}
				Dictionary<int, List<GloryMemoryChapterProgressData>> backgroundStoryDict = self.BackgroundStoryDict;
				if (backgroundStoryDict == null)
				{
					dictionary = backgroundStoryDict;
					num = 1;
				}
				else
				{
					dictionary = backgroundStoryDict;
					num = 2;
				}
			}
		}

		public static bool HasUnsaveTeam(this GloryMemoryComponent self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return self.UnsaveTeamIdList.Count > ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((self.UnsaveTeamIdList == null) ? 0 : 1);
			}
		}

		[AsyncStateMachine(typeof(<RequestAndCheckUnsaveTeamAsync>d__25))]
		public unsafe static ETTask<bool> RequestAndCheckUnsaveTeamAsync(this GloryMemoryComponent self)
		{
			<RequestAndCheckUnsaveTeamAsync>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryComponentSystem.<RequestAndCheckUnsaveTeamAsync>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void RebuildUnsaveTeamIdList(this GloryMemoryComponent self)
		{
			int num = 2;
			GloryMemoryComponent gloryMemoryComponent = default;
			GloryMemoryTeamBriefData current = default;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					self.UnsaveTeamIdList.Clear();
					if (self.TeamBriefList == null)
					{
						return;
					}
					num = 1;
					break;
				default:
					gloryMemoryComponent = self;
					if (gloryMemoryComponent.UnsaveTeamIdList == null)
					{
						num = 3;
						break;
					}
					goto IL_0034;
				case 3:
					gloryMemoryComponent.UnsaveTeamIdList = new List<int>();
					goto IL_0034;
				case 1:
					{
						List<GloryMemoryTeamBriefData>.Enumerator enumerator = self.TeamBriefList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00aa:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0081;
										}
										num = 2;
										continue;
									case 0:
										self.UnsaveTeamIdList.Add(current.TeamId);
										break;
									default:
										current = enumerator.Current;
										if (current.HasTempSlot)
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_00aa;
									continue;
									end_IL_0081:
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
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								return;
							case 2:
								((RedPointComponent)(redPointComponent)).ReconcileGloryMemoryTempTeamRedPoint((IList<int>)(self.UnsaveTeamIdList), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								return;
							}
							RedPointComponent redPointComponent2 = ((Entity)(self)).RedPointComp();
							if (redPointComponent2 == null)
							{
								redPointComponent = redPointComponent2;
								num = 1;
							}
							else
							{
								redPointComponent = redPointComponent2;
								num = 2;
							}
						}
					}
					IL_0034:
					num = 0;
					break;
				}
			}
		}

		public static int GetFirstUnsaveTeamId(this GloryMemoryComponent self)
		{
			int num = 1;
			int current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Multiply((-1691519837), (0));
				default:
					num = ((self.UnsaveTeamIdList != null) ? 0 : 2);
					break;
				case 0:
				{
					List<int>.Enumerator enumerator = self.UnsaveTeamIdList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0079:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0065;
									}
									num = 2;
									continue;
								case 0:
									return current;
								}
								current = enumerator.Current;
								if (((GloryMemoryComponent)(self)).GetTeamBriefDataById((current)) != null)
								{
									num = 0;
									continue;
								}
								goto IL_0079;
								continue;
								end_IL_0065:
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
						_ => ExprUtility.Multiply((-1691519837), (0)), 
					};
				}
				}
			}
		}

		public static void RemoveUnsaveTeamId(this GloryMemoryComponent self, int teamId)
		{
			int num = 1;
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					list.Remove(teamId);
					return;
				}
				List<int> unsaveTeamIdList = self.UnsaveTeamIdList;
				if (unsaveTeamIdList == null)
				{
					list = unsaveTeamIdList;
					num = 0;
				}
				else
				{
					list = unsaveTeamIdList;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<DiscardAllUnsaveTeamAsync>d__29))]
		public unsafe static ETTask<bool> DiscardAllUnsaveTeamAsync(this GloryMemoryComponent self)
		{
			<DiscardAllUnsaveTeamAsync>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryComponentSystem.<DiscardAllUnsaveTeamAsync>d__29*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		internal static List<GloryMemoryTeamBriefData> ConvertToBriefDataList(ZoneGloryMemoryBriefInfoResp resp)
		{
			switch (0)
			{
			default:
			{
				List<GloryMemoryTeamBriefData> list = new List<GloryMemoryTeamBriefData>();
				using IEnumerator<ZoneGloryMemoryTeamBriefMsg> enumerator = ((ZoneGloryMemoryBriefInfoResp)(resp)).TeamInfoList.GetEnumerator();
				while (true)
				{
					int num = 1;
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
							return list;
						}
						break;
					}
					ZoneGloryMemoryTeamBriefMsg current = enumerator.Current;
					list.Add(GloryMemoryComponentSystem.GetTeamBriefDataFromServer((ZoneGloryMemoryTeamBriefMsg)(current)));
				}
			}
			}
		}

		internal static GloryMemoryTeamDetailData ConvertToTeamDetailData(ZoneGloryMemoryTeamDetailResp resp)
		{
			return GloryMemoryComponentSystem.GetTeamDetailDataFromServer((ZoneGloryMemoryTeamDetailResp)(resp));
		}

		private static GloryMemoryTeamBriefData GetTeamBriefDataFromServer(ZoneGloryMemoryTeamBriefMsg msg)
		{
			switch (0)
			{
			default:
			{
				GloryMemoryTeamBriefData gloryMemoryTeamBriefData = new GloryMemoryTeamBriefData
				{
					TeamId = ((ZoneGloryMemoryTeamBriefMsg)(msg)).TeamId,
					TeamName = ((ZoneGloryMemoryTeamBriefMsg)(msg)).TeamName,
					SlotCount = ((ZoneGloryMemoryTeamBriefMsg)(msg)).SlotCount,
					HasTempSlot = ((ZoneGloryMemoryTeamBriefMsg)(msg)).HasTempSlot,
					UnlockedSlotCount = ((ZoneGloryMemoryTeamBriefMsg)(msg)).UnlockedSlotCount,
					BadgeDisplayList = new List<int>(((ZoneGloryMemoryTeamBriefMsg)(msg)).BadgeDisplayList),
					BadgeOwnedList = new List<int>(((ZoneGloryMemoryTeamBriefMsg)(msg)).BadgeOwnedList),
					SlotList = new List<GloryMemorySlotBriefData>()
				};
				using IEnumerator<ZoneGloryMemorySlotBriefMsg> enumerator = ((ZoneGloryMemoryTeamBriefMsg)(msg)).TeamList.GetEnumerator();
				while (true)
				{
					int num = 1;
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
							return gloryMemoryTeamBriefData;
						}
						break;
					}
					ZoneGloryMemorySlotBriefMsg current = enumerator.Current;
					gloryMemoryTeamBriefData.SlotList.Add(GloryMemoryComponentSystem.GetSlotBriefDataFromServer((ZoneGloryMemorySlotBriefMsg)(current)));
				}
			}
			}
		}

		private static GloryMemorySlotBriefData GetSlotBriefDataFromServer(ZoneGloryMemorySlotBriefMsg msg)
		{
			switch (0)
			{
			default:
			{
				GloryMemorySlotBriefData gloryMemorySlotBriefData = new GloryMemorySlotBriefData
				{
					SlotId = ((ZoneGloryMemorySlotBriefMsg)(msg)).SlotId,
					Point = ((ZoneGloryMemorySlotBriefMsg)(msg)).Point,
					Grade = ((ZoneGloryMemorySlotBriefMsg)(msg)).Grade,
					ScriptID = ((ZoneGloryMemorySlotBriefMsg)(msg)).ScriptId,
					ShowPosition = ((ZoneGloryMemorySlotBriefMsg)(msg)).ShowPosition,
					Fans = ((ZoneGloryMemorySlotBriefMsg)(msg)).Fans,
					MemberBriefList = new List<GloryMemorySlotMemberBriefData>(),
					TagList = new List<string>(((ZoneGloryMemorySlotBriefMsg)(msg)).TagList)
				};
				int num;
				using (IEnumerator<ZoneGloryMemorySlotMemberBriefMsg> enumerator = ((ZoneGloryMemorySlotBriefMsg)(msg)).MemberBriefList.GetEnumerator())
				{
					ZoneGloryMemorySlotMemberBriefMsg current = default;
					while (true)
					{
						IL_00e0:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_00c7;
								}
								num = 0;
								continue;
							case 3:
								gloryMemorySlotBriefData.MemberBriefList.Add(GloryMemoryComponentSystem.GetSlotMemberBriefDataFromServer((ZoneGloryMemorySlotMemberBriefMsg)(current)));
								break;
							default:
								current = enumerator.Current;
								num = (GloryMemoryComponentSystem.HasValidChessConfig((((ZoneGloryMemorySlotMemberBriefMsg)(current)).IpId)) ? 3 : 2);
								continue;
							case 2:
								Log.LogError((string)("[GloryMemory][Sync] 角色棋子配置缺失（TbChess 无对应棋子条目），跳过该成员: ipId={0}"), (((ZoneGloryMemorySlotMemberBriefMsg)(current)).IpId));
								break;
							}
							goto IL_00e0;
							continue;
							end_IL_00c7:
							break;
						}
						break;
					}
				}
				num = 2;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num2 >= gloryMemorySlotBriefData.MemberBriefList.Count)
						{
							break;
						}
						num = 3;
						continue;
					case 1:
					{
						GloryMemorySlotMemberBriefData item = gloryMemorySlotBriefData.MemberBriefList[num2];
						gloryMemorySlotBriefData.MemberBriefList.RemoveAt(num2);
						gloryMemorySlotBriefData.MemberBriefList.Insert(ExprUtility.Multiply((-1691519837), (0)), item);
						break;
					}
					default:
						num2 = 0;
						goto IL_0230;
					case 4:
						num2 += 1;
						goto IL_0230;
					case 3:
						{
							num = (gloryMemorySlotBriefData.MemberBriefList[num2].IsLeader ? 1 : 4);
							continue;
						}
						IL_0230:
						num = 0;
						continue;
					}
					break;
				}
				return gloryMemorySlotBriefData;
			}
			}
		}

		private static GloryMemorySlotMemberBriefData GetSlotMemberBriefDataFromServer(ZoneGloryMemorySlotMemberBriefMsg msg)
		{
			return new GloryMemorySlotMemberBriefData
			{
				IpId = ((ZoneGloryMemorySlotMemberBriefMsg)(msg)).IpId,
				IsLeader = ((ZoneGloryMemorySlotMemberBriefMsg)(msg)).IsLeader,
				IsChampionColor = ((ZoneGloryMemorySlotMemberBriefMsg)(msg)).IsChampionColor,
				Vtype = ((ZoneGloryMemorySlotMemberBriefMsg)(msg)).Vtype,
				DancePerformance = ((ZoneGloryMemorySlotMemberBriefMsg)(msg)).DancePerformance
			};
		}

		private static GloryMemoryTeamDetailData GetTeamDetailDataFromServer(ZoneGloryMemoryTeamDetailResp resp)
		{
			switch (0)
			{
			default:
			{
				GloryMemoryTeamDetailData gloryMemoryTeamDetailData = new GloryMemoryTeamDetailData
				{
					TeamId = ((ZoneGloryMemoryTeamDetailResp)(resp)).TeamId,
					SlotList = new List<GloryMemorySlotDetailData>()
				};
				using IEnumerator<ZoneGloryMemorySlotDetailMsg> enumerator = ((ZoneGloryMemoryTeamDetailResp)(resp)).SlotList.GetEnumerator();
				while (true)
				{
					int num = 0;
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
							return gloryMemoryTeamDetailData;
						}
						break;
					}
					ZoneGloryMemorySlotDetailMsg current = enumerator.Current;
					gloryMemoryTeamDetailData.SlotList.Add(GloryMemoryComponentSystem.GetSlotDetailDataFromServer((ZoneGloryMemorySlotDetailMsg)(current)));
				}
			}
			}
		}

		private static GloryMemorySlotDetailData GetSlotDetailDataFromServer(ZoneGloryMemorySlotDetailMsg msg)
		{
			switch (0)
			{
			default:
			{
				GloryMemorySlotDetailData gloryMemorySlotDetailData = new GloryMemorySlotDetailData
				{
					ThirdKey = ((ZoneGloryMemorySlotDetailMsg)(msg)).ThirdKey,
					ShowPosition = ((ZoneGloryMemorySlotDetailMsg)(msg)).ShowPosition,
					IsTempSlot = ((ZoneGloryMemorySlotDetailMsg)(msg)).IsTempSlot,
					Point = ((ZoneGloryMemorySlotDetailMsg)(msg)).Point,
					Grade = ((ZoneGloryMemorySlotDetailMsg)(msg)).Grade,
					ScriptID = ((ZoneGloryMemorySlotDetailMsg)(msg)).ScriptId,
					SettleTime = ((ZoneGloryMemorySlotDetailMsg)(msg)).SettleTime,
					CellBox = ((ZoneGloryMemorySlotDetailMsg)(msg)).CellBox,
					Fans = ((ZoneGloryMemorySlotDetailMsg)(msg)).Fans,
					TagList = new List<string>(((ZoneGloryMemorySlotDetailMsg)(msg)).TagList),
					Members = new List<GloryMemorySlotMemberDetailData>()
				};
				using IEnumerator<ZoneGloryMemorySlotMemberDetailMsg> enumerator = ((ZoneGloryMemorySlotDetailMsg)(msg)).Members.GetEnumerator();
				ZoneGloryMemorySlotMemberDetailMsg current = default;
				while (true)
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						default:
							current = enumerator.Current;
							num = ((!GloryMemoryComponentSystem.HasValidChessConfig((((ZoneGloryMemorySlotMemberDetailMsg)(current)).IpId))) ? 1 : 3);
							continue;
						case 2:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							return gloryMemorySlotDetailData;
						case 1:
							Log.LogError((string)("[GloryMemory][Sync] 角色棋子配置缺失（TbChess 无对应棋子条目），跳过该成员: ipId={0}"), (((ZoneGloryMemorySlotMemberDetailMsg)(current)).IpId));
							break;
						case 3:
							gloryMemorySlotDetailData.Members.Add(GloryMemoryComponentSystem.GetSlotMemberDetailDataFromServer((ZoneGloryMemorySlotMemberDetailMsg)(current)));
							break;
						}
						break;
					}
				}
			}
			}
		}

		private static GloryMemorySlotMemberDetailData GetSlotMemberDetailDataFromServer(ZoneGloryMemorySlotMemberDetailMsg msg)
		{
			switch (0)
			{
			default:
			{
				GloryMemorySlotMemberDetailData gloryMemorySlotMemberDetailData = new GloryMemorySlotMemberDetailData
				{
					IpId = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).IpId,
					Pressure = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).Pressure,
					OverPressureTimes = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).OverPressureTimes,
					StarLevel = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).StarLevel,
					ShowPos = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).ShowPos,
					IsLeader = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).IsLeader,
					IsChampionColor = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).IsChampionColor,
					FormInTeam = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).FormInTeam,
					LikeToOwner = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).LikeToOwner,
					FavorLevel = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).FavorLevel,
					Vtype = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).Vtype,
					BattleSkillId = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).BattleSkillId,
					BattleSkillType = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).BattleSkillType,
					DancePerformance = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).DancePerformance,
					AttrList = ServerDataConverter.ToMap((IEnumerable<IntKV>)(((ZoneGloryMemorySlotMemberDetailMsg)(msg)).AttrList)),
					SpecialList = ServerDataConverter.ToMap((IEnumerable<IntKV>)(((ZoneGloryMemorySlotMemberDetailMsg)(msg)).SpecialList)),
					LikeToCharacterList = new List<GloryMemoryCharacterLikeData>()
				};
				using IEnumerator<ZoneGloryMemoryCharacterLikeInfoMsg> enumerator = ((ZoneGloryMemorySlotMemberDetailMsg)(msg)).LikeToCharacterList.GetEnumerator();
				while (true)
				{
					int num = 1;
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
							return gloryMemorySlotMemberDetailData;
						}
						break;
					}
					ZoneGloryMemoryCharacterLikeInfoMsg current = enumerator.Current;
					gloryMemorySlotMemberDetailData.LikeToCharacterList.Add(new GloryMemoryCharacterLikeData
					{
						ToIpId = ((ZoneGloryMemoryCharacterLikeInfoMsg)(current)).ToIpId,
						LikeValue = ((ZoneGloryMemoryCharacterLikeInfoMsg)(current)).LikeValue
					});
				}
			}
			}
		}

		private static bool HasValidChessConfig(int ipId)
		{
			int num = 1;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID)) != null;
				case 2:
					return (byte)(0) != 0;
				}
				cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)(ipId));
				num = ((cIPCharacter != null) ? 0 : 2);
			}
		}

		private static GloryMemoryChapterProgressData GetChapterProgressDataFromServer(ZoneGloryMemoryChapterProgressMsg msg)
		{
			switch (0)
			{
			default:
			{
				GloryMemoryChapterProgressData gloryMemoryChapterProgressData = new GloryMemoryChapterProgressData
				{
					ChapterId = ((ZoneGloryMemoryChapterProgressMsg)(msg)).ChapterId,
					State = ((ZoneGloryMemoryChapterProgressMsg)(msg)).State,
					ConditionList = new List<GloryMemoryConditionProgressData>()
				};
				using IEnumerator<ZoneGloryMemoryConditionProgressMsg> enumerator = ((ZoneGloryMemoryChapterProgressMsg)(msg)).ConditionList.GetEnumerator();
				while (true)
				{
					int num = 1;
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
							return gloryMemoryChapterProgressData;
						}
						break;
					}
					ZoneGloryMemoryConditionProgressMsg current = enumerator.Current;
					gloryMemoryChapterProgressData.ConditionList.Add(new GloryMemoryConditionProgressData
					{
						ConditionId = ((ZoneGloryMemoryConditionProgressMsg)(current)).ConditionId,
						IsSatisfied = ((ZoneGloryMemoryConditionProgressMsg)(current)).IsSatisfied,
						CurrentValue = ((ZoneGloryMemoryConditionProgressMsg)(current)).CurrentValue,
						TargetValue = ((ZoneGloryMemoryConditionProgressMsg)(current)).TargetValue
					});
				}
			}
			}
		}

		public static TeamSaveData GetTeamSaveDataFromSlotDetail(this GloryMemoryComponent self, GloryMemorySlotDetailData slotDetail, bool needValidate = false)
		{
			int num = 1;
			TeamSaveData teamSaveData = default;
			CellBoxInfoMsg cellBoxInfoMsg;
			CellBoxBoardChessInfoMsg current = default;
			CellBoxBoardCharacterVtypeInfoMsg current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					teamSaveData = new TeamSaveData();
					teamSaveData.dataSource = (ESaveDataSource)ExprUtility.Add((2018297415), (-2018297411));
					cellBoxInfoMsg = ((CellBoxTeamInfo)(slotDetail.CellBox)).Info;
					if (needValidate)
					{
						goto IL_0018;
					}
					break;
				case 0:
				{
					cellBoxInfoMsg = ((CellBoxTeamInfo)(((CellBoxTeamInfo)(slotDetail.CellBox)).Clone())).Info;
					using (IEnumerator<CellBoxBoardInfoMsg> enumerator = ((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList.GetEnumerator())
					{
						while (true)
						{
							switch (0)
							{
							default:
							{
								if (!enumerator.MoveNext())
								{
									break;
								}
								switch (0)
								{
								}
								using (IEnumerator<CellBoxBoardChessInfoMsg> enumerator2 = ((CellBoxBoardInfoMsg)(enumerator.Current)).ChessList.GetEnumerator())
								{
									while (true)
									{
										IL_01d6:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
											{
												if (!enumerator2.MoveNext())
												{
													goto end_IL_01b8;
												}
												switch (0)
												{
												}
												current = enumerator2.Current;
												bool flag = (byte)(0) != 0;
												using (IEnumerator<CellBoxChessInfoMsg> enumerator3 = ((CellBoxInfoMsg)(cellBoxInfoMsg)).ChessList.GetEnumerator())
												{
													while (true)
													{
														IL_013b:
														num = 0;
														while (true)
														{
															switch (num)
															{
															case 0:
																if (!enumerator3.MoveNext())
																{
																	goto end_IL_011d;
																}
																num = 2;
																continue;
															case 1:
																flag = (byte)(1) != 0;
																goto end_IL_011d;
															}
															if (((CellBoxChessInfoMsg)(enumerator3.Current)).ChessId == ((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(current)).Info)).ChessId)
															{
																num = 1;
																continue;
															}
															goto IL_013b;
															continue;
															end_IL_011d:
															break;
														}
														break;
													}
												}
												if (!flag)
												{
													goto IL_023d;
												}
												break;
											}
											default:
											{
												RepeatedField<CellBoxChessInfoMsg> repeatedField = ((CellBoxInfoMsg)(cellBoxInfoMsg)).ChessList;
												CellBoxChessInfoMsg cellBoxChessInfoMsg = new CellBoxChessInfoMsg();
												((CellBoxChessInfoMsg)(cellBoxChessInfoMsg)).ChessId = (((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(current)).Info)).ChessId);
												((CellBoxChessInfoMsg)(cellBoxChessInfoMsg)).Level = (((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(current)).Info)).Level);
												((RepeatedField<CellBoxChessInfoMsg>)(repeatedField)).Add((CellBoxChessInfoMsg)(cellBoxChessInfoMsg));
												break;
											}
											}
											goto IL_01d6;
											IL_023d:
											num = 1;
											continue;
											end_IL_01b8:
											break;
										}
										break;
									}
								}
								continue;
							}
							}
							break;
						}
					}
					switch (0)
					{
					}
					using (IEnumerator<CellBoxBoardInfoMsg> enumerator = ((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList.GetEnumerator())
					{
						while (true)
						{
							switch (0)
							{
							default:
							{
								if (!enumerator.MoveNext())
								{
									break;
								}
								switch (0)
								{
								}
								using (IEnumerator<CellBoxBoardCharacterInfoMsg> enumerator4 = ((CellBoxBoardInfoMsg)(enumerator.Current)).CharacterList.GetEnumerator())
								{
									while (true)
									{
										switch (0)
										{
										default:
										{
											if (!enumerator4.MoveNext())
											{
												break;
											}
											switch (0)
											{
											}
											using (IEnumerator<CellBoxBoardCharacterVtypeInfoMsg> enumerator5 = ((CellBoxBoardCharacterInfoMsg)(enumerator4.Current)).VtypeList.GetEnumerator())
											{
												while (true)
												{
													IL_03de:
													num = 3;
													while (true)
													{
														switch (num)
														{
														case 2:
															((CellBoxBoardCharacterVtypeInfoMsg)(current2)).SelectStyleId = (((CellBoxBoardCharacterVtypeStyleInfoMsg)(((RepeatedField<CellBoxBoardCharacterVtypeStyleInfoMsg>)(((CellBoxBoardCharacterVtypeInfoMsg)(current2)).StyleList))[(ExprUtility.Multiply((-1691519837), (0)))])).StyleId);
															break;
														case 0:
															if (((RepeatedField<CellBoxBoardCharacterVtypeStyleInfoMsg>)(((CellBoxBoardCharacterVtypeInfoMsg)(current2)).StyleList)).Count > 0)
															{
																num = 2;
																continue;
															}
															break;
														case 3:
															if (enumerator5.MoveNext())
															{
																num = 1;
																continue;
															}
															goto end_IL_0347;
														default:
															current2 = enumerator5.Current;
															if (((CellBoxBoardCharacterVtypeInfoMsg)(current2)).SelectStyleId == 0)
															{
																num = 0;
																continue;
															}
															break;
														}
														goto IL_03de;
														continue;
														end_IL_0347:
														break;
													}
													break;
												}
											}
											continue;
										}
										}
										break;
									}
								}
								continue;
							}
							}
							break;
						}
					}
					break;
				}
				}
				break;
				IL_0018:
				num = 0;
			}
			switch (0)
			{
			default:
				((TeamSaveData)(teamSaveData)).GetDataFromServer((CellBoxInfoMsg)(cellBoxInfoMsg));
				return teamSaveData;
			}
		}

		public static void BeginCellBoxEdit(this GloryMemoryComponent self, int teamId, int slotId, TeamSaveData saveData)
		{
			self.EditingCellBoxSaveData = saveData;
			self.EditingCoreBoxTeamId = teamId;
			self.EditingCoreBoxSlotId = slotId;
		}

		public static int GetEditingCoreBoxTeamId(this GloryMemoryComponent self)
		{
			return self.EditingCoreBoxTeamId;
		}

		public static int GetEditingCoreBoxSlotId(this GloryMemoryComponent self)
		{
			return self.EditingCoreBoxSlotId;
		}

		public static VGame.Battle.Model.TeamExtraBuildData GetExtraBuildDataFromSlotDetail(this GloryMemoryComponent self, GloryMemorySlotDetailData slotDetail)
		{
			int num = 2;
			CellBoxTeamInfo cellBoxTeamInfo = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = ((CellBoxTeamInfo)(cellBoxTeamInfo)).TeamExtraBuildData;
					goto IL_0055;
				case 3:
					obj2 = null;
					goto IL_0055;
				case 0:
					{
						return ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(obj));
					}
					IL_0055:
					obj = obj2;
					num = 0;
					continue;
				}
				CellBoxTeamInfo cellBox = slotDetail.CellBox;
				if (cellBox == null)
				{
					cellBoxTeamInfo = cellBox;
					num = 3;
				}
				else
				{
					cellBoxTeamInfo = cellBox;
					num = 1;
				}
			}
		}

		public static GloryMemoryComponent GloryMemoryComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<GloryMemoryComponent>();
		}

		public static void AssembleDomainComponents(this GloryMemoryComponent self)
		{
		}

		public static void DisassembleDomainComponents(this GloryMemoryComponent self)
		{
		}

		public static GloryMemoryNetworkComponent NetworkComp(this GloryMemoryComponent self)
		{
			return ((Entity)(self)).GetComponent<GloryMemoryNetworkComponent>();
		}

		public static GloryMemoryComponent GloryMemoryComp(this GloryMemoryNetworkComponent self)
		{
			return ((Entity)(self)).GetParent<GloryMemoryComponent>();
		}
	}
}
