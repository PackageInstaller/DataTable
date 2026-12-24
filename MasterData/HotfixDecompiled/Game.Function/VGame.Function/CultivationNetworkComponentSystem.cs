namespace VGame.Function
{
	[FriendOf(typeof(CultivationNetworkComponent))]
	public static class CultivationNetworkComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_CultivationNetworkComponent_ResetSystem : ResetSystem<CultivationNetworkComponent>
		{
			protected override void Reset(CultivationNetworkComponent self)
			{
				CultivationNetworkComponentSystem.Reset((CultivationNetworkComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateArrange>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationNetworkComponent self;

			public bool silently;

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
					int num2 = ((num != 0) ? 3 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0104;
						default:
						{
							IEnumerable<CultivationCharacterData> enumerable = ((CultivationScriptComponent)(((CultivationNetworkComponent)(self)).ScriptComp())).GetCharacters((Func<CultivationCharacterData, bool>)(null));
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(self)).RequestCultivateArrange((IEnumerable<CultivationCharacterData>)(enumerable), ((silently ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0104;
						}
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0104:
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
		private struct <RequestCultivateArrange>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationNetworkComponent self;

			public IEnumerable<CultivationCharacterData> characters;

			public bool silently;

			private PooledObject<HashSet<int>> <__confirmedCharacters>5__2;

			private HashSet<int> <confirmedCharacters>5__3;

			private NetLogContext <log>5__4;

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
					CultivationScriptComponent cultivationScriptComponent = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						cultivationScriptComponent = ((CultivationNetworkComponent)(self)).ScriptComp();
						<__confirmedCharacters>5__2 = HashSetPool<int>.Get(out <confirmedCharacters>5__3);
					}
					try
					{
						List<ZoneCultivateCharacterInfo> list = default;
						int num2;
						if (num != 0)
						{
							switch (0)
							{
							}
							list = new List<ZoneCultivateCharacterInfo>();
							IEnumerator<CultivationCharacterData> enumerator = characters.GetEnumerator();
							try
							{
								CultivationCharacterData current = default;
								ZoneCultivateCharacterInfo zoneCultivateCharacterInfo4 = default;
								ZoneCultivateCharacterInfo zoneCultivateCharacterInfo2 = default;
								ZoneCultivateCharacterInfo zoneCultivateCharacterInfo6 = default;
								ZoneCultivateCharacterInfo zoneCultivateCharacterInfo7 = default;
								int num4 = default;
								while (true)
								{
									IL_025e:
									num2 = 6;
									while (true)
									{
										ZoneCultivateCharacterInfo zoneCultivateCharacterInfo;
										ZoneCultivateCharacterInfo zoneCultivateCharacterInfo3;
										int num3;
										switch (num2)
										{
										case 1:
											((HashSet<int>)(<confirmedCharacters>5__3)).Add(((int)current.IP));
											break;
										default:
											current = enumerator.Current;
											if (current != null)
											{
												num2 = 7;
												continue;
											}
											break;
										case 8:
										{
											ZoneCultivateCharacterInfo zoneCultivateCharacterInfo8 = new ZoneCultivateCharacterInfo();
											((ZoneCultivateCharacterInfo)(zoneCultivateCharacterInfo8)).IpId = ((int)current.IP);
											((ZoneCultivateCharacterInfo)(zoneCultivateCharacterInfo8)).ScheduleType = ((int)((CultivationCharacterData)(current)).GetArrangedScheduleTypes());
											((ZoneCultivateCharacterInfo)(zoneCultivateCharacterInfo8)).LiveId = (((CultivationCharacterData)(current)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2)));
											if (!((CultivationCharacterData)(current)).GetLiveHostFlag())
											{
												zoneCultivateCharacterInfo4 = zoneCultivateCharacterInfo8;
												zoneCultivateCharacterInfo2 = zoneCultivateCharacterInfo8;
												num2 = 5;
											}
											else
											{
												zoneCultivateCharacterInfo4 = zoneCultivateCharacterInfo8;
												zoneCultivateCharacterInfo2 = zoneCultivateCharacterInfo8;
												num2 = 0;
											}
											continue;
										}
										case 6:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00b8;
											}
											num2 = 3;
											continue;
										case 4:
											num2 = (((CultivationCharacterData)(current)).IsSameAsServer() ? 1 : 8);
											continue;
										case 0:
											zoneCultivateCharacterInfo = zoneCultivateCharacterInfo2;
											zoneCultivateCharacterInfo3 = zoneCultivateCharacterInfo4;
											num3 = 1;
											goto IL_02bb;
										case 2:
										{
											ZoneCultivateCharacterInfo zoneCultivateCharacterInfo5 = zoneCultivateCharacterInfo6;
											((ZoneCultivateCharacterInfo)(zoneCultivateCharacterInfo7)).IsHost = (num4);
											((ZoneCultivateCharacterInfo)(zoneCultivateCharacterInfo5)).TrainId = (((CultivationCharacterData)(current)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411)))));
											((ZoneCultivateCharacterInfo)(zoneCultivateCharacterInfo5)).RestId = (((CultivationCharacterData)(current)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(8)));
											((ZoneCultivateCharacterInfo)(zoneCultivateCharacterInfo5)).DateId = (((CultivationCharacterData)(current)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(16)));
											ZoneCultivateCharacterInfo item = zoneCultivateCharacterInfo5;
											list.Add(item);
											break;
										}
										case 5:
											zoneCultivateCharacterInfo = zoneCultivateCharacterInfo2;
											zoneCultivateCharacterInfo3 = zoneCultivateCharacterInfo4;
											num3 = 0;
											goto IL_02bb;
										case 7:
											{
												if (((CultivationScriptComponent)(cultivationScriptComponent)).IsCharacterInteractable((CultivationCharacterData)(current)))
												{
													num2 = 4;
													continue;
												}
												break;
											}
											IL_02bb:
											num4 = num3;
											zoneCultivateCharacterInfo7 = zoneCultivateCharacterInfo3;
											zoneCultivateCharacterInfo6 = zoneCultivateCharacterInfo;
											num2 = 2;
											continue;
										}
										goto IL_025e;
										continue;
										end_IL_00b8:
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
							num2 = 10;
						}
						else
						{
							num2 = 3;
						}
						ETTask<NetworkResult<ZoneCultivateArrangeResp>> eTTask = default;
						NetworkResult<ZoneCultivateArrangeResp> networkResult = default;
						while (true)
						{
							switch (num2)
							{
							case 6:
							{
								<log>5__4 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(51388419));
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__4)))->RequestStart((string)("UnchangedCount={0}, ChangedCount={1}"), (((HashSet<int>)(<confirmedCharacters>5__3)).Count), (list.Count));
								ZoneCultivateArrangeReq zoneCultivateArrangeReq = new ZoneCultivateArrangeReq();
								((RepeatedField<ZoneCultivateCharacterInfo>)(((ZoneCultivateArrangeReq)(zoneCultivateArrangeReq)).CharacterList)).Add((IEnumerable<ZoneCultivateCharacterInfo>)(list));
								ZoneCultivateArrangeReq zoneCultivateArrangeReq2 = zoneCultivateArrangeReq;
								eTTask = ((ETTask<NetworkResult<ZoneCultivateArrangeResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateArrangeResp>(((uint)51388419), (IMsg)(zoneCultivateArrangeReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneCultivateArrangeResp>>)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_0445;
							}
							default:
								num2 = ((list.Count == 0) ? 0 : 6);
								continue;
							case 2:
							{
								NetLogContext netLogContext = ((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__4)))->DowngradeToWarning();
								((NetLogContext*)((nint)(&netLogContext)))->ReceiveFailed((networkResult));
								flag = (byte)(0) != 0;
								break;
							}
							case 5:
								networkResult = ((ETTask<NetworkResult<ZoneCultivateArrangeResp>>)(eTTask)).GetResult();
								num2 = ((!((NetworkResult<ZoneCultivateArrangeResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 2 : 9);
								continue;
							case 3:
								eTTask = (ETTask<NetworkResult<ZoneCultivateArrangeResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0445;
							case 4:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateArrangeResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								CultivationNetworkComponentSystem.NotifyScheduleConfirmed((CultivationNetworkComponent)(self), (HashSet<int>)(<confirmedCharacters>5__3), ((silently ? ((byte)1) : ((byte)0))) != 0);
								flag = (byte)(1) != 0;
								break;
							case 9:
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__4)))->ReceiveSuccess((string)("ConfirmedCount={0}"), (((HashSet<int>)(<confirmedCharacters>5__3)).Count));
								if (((NetworkResult<ZoneCultivateArrangeResp>*)((nint)(&networkResult)))->Data != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_05d2;
							case 1:
								if (((ZoneCultivateArrangeResp)(((NetworkResult<ZoneCultivateArrangeResp>*)((nint)(&networkResult)))->Data)).IpIdList != null)
								{
									num2 = 7;
									continue;
								}
								goto IL_05d2;
							case 7:
								VGame.LinqExtensions.AddRange((HashSet<int>)(<confirmedCharacters>5__3), (IEnumerable<int>)(((ZoneCultivateArrangeResp)(((NetworkResult<ZoneCultivateArrangeResp>*)((nint)(&networkResult)))->Data)).IpIdList));
								goto IL_05d2;
							case 8:
								{
									CultivationNetworkComponentSystem.NotifyScheduleConfirmed((CultivationNetworkComponent)(self), (HashSet<int>)(<confirmedCharacters>5__3), ((silently ? ((byte)1) : ((byte)0))) != 0);
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									break;
								}
								IL_05d2:
								num2 = 8;
								continue;
								IL_0445:
								num2 = 5;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<__confirmedCharacters>5__2/*cast due to constrained. prefix*/).Dispose();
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
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__confirmedCharacters>5__2 = default;
					<confirmedCharacters>5__3 = null;
					<log>5__4 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__confirmedCharacters>5__2 = default;
				<confirmedCharacters>5__3 = null;
				<log>5__4 = default;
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
		private struct <RequestCultivateCellBoxCalTask>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationNetworkComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num != 0) ? 6 : 0);
					DungeonComponent dungeonComponent = default;
					TeamSaveData teamSaveData = default;
					ETTask<NetworkResult<ZoneCultivateCellBoxCalTaskResp>> eTTask = default;
					NetworkResult<ZoneCultivateCellBoxCalTaskResp> networkResult = default;
					TeamPresetComponent teamPresetComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							dungeonComponent = ((Entity)(self)).DungeonComp();
							teamSaveData = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
							num2 = ((teamSaveData == null) ? 1 : 4);
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateCellBoxCalTaskResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 1:
							Log.LogError((string)("[Cultivation] 无法获取己方战斗数据，不上报芯盒任务"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateCellBoxCalTaskResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateCellBoxCalTaskResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 8 : 2);
							continue;
						case 9:
							Log.LogError((string)("[Cultivation] 无法获取 TeamPresetComponent 组件，不上报芯盒任务"));
							flag = (byte)(0) != 0;
							break;
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneCultivateCellBoxCalTaskResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007e;
						case 4:
						{
							VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)(1))) != 0);
							int num3 = ((TeamSaveData)(teamSaveData)).GetCurBoardID();
							int num4 = ((TeamSaveData)(teamSaveData)).GetCurBoardInstanceID();
							TeamPresetComponent teamPresetComponent2 = teamPresetComponent;
							TeamSaveData teamSaveData2 = teamSaveData;
							TraceRt.ViewEnter((191414866));
							int num5 = ((TeamPresetComponent)(teamPresetComponent2)).GetStarCnt((TeamSaveData)(teamSaveData2), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData));
							TraceRt.ViewExit();
							int num6 = num5;
							<log>5__2 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(ExprUtility.Multiply((1454266329), (896827286))));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("BoardId={0}, InstanceId={1}, StarCount={2}"), (num3), (num4), (num6));
							ZoneCultivateCellBoxCalTaskReq zoneCultivateCellBoxCalTaskReq = new ZoneCultivateCellBoxCalTaskReq();
							CellBoxBoardTaskData cellBoxBoardTaskData = new CellBoxBoardTaskData();
							((CellBoxBoardTaskData)(cellBoxBoardTaskData)).BoardId = (num3);
							((CellBoxBoardTaskData)(cellBoxBoardTaskData)).InstanceId = (num4);
							((CellBoxBoardTaskData)(cellBoxBoardTaskData)).Starnum = (num6);
							((ZoneCultivateCellBoxCalTaskReq)(zoneCultivateCellBoxCalTaskReq)).TaskData = (CellBoxBoardTaskData)(cellBoxBoardTaskData);
							ZoneCultivateCellBoxCalTaskReq zoneCultivateCellBoxCalTaskReq2 = zoneCultivateCellBoxCalTaskReq;
							eTTask = ((ETTask<NetworkResult<ZoneCultivateCellBoxCalTaskResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateCellBoxCalTaskResp>(((uint)(51388454)), (IMsg)(zoneCultivateCellBoxCalTaskReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateCellBoxCalTaskResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_007e;
						}
						default:
							teamPresetComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<TeamPresetComponent>();
							num2 = ((teamPresetComponent == null) ? 9 : 5);
							continue;
						case 2:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								flag = (byte)(1) != 0;
								break;
							}
							IL_007e:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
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
		private struct <RequestCultivateChangeNextStage>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationNetworkComponent self;

			public bool isBattleGiveUp;

			public bool isAutoCompleteSkipTwoStory;

			private CultivationComponent <cultivationComp>5__2;

			private NetLogContext <log>5__3;

			private CultivationScheduleComponent <scheduleComp>5__4;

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
					int num2 = ((num != 0) ? 13 : 15);
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq23 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq25 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg11 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg12 = default;
					int num9 = default;
					CultivationScheduleComponent cultivationScheduleComponent9 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg13 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg14 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq26 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq27 = default;
					StoryComponent storyComponent2 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq2 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq4 = default;
					CultivationScheduleComponent cultivationScheduleComponent5 = default;
					NetworkResult<ZoneCultivateChangeNextStageResp> networkResult = default;
					ETTask<NetworkResult<ZoneCultivateChangeNextStageResp>> eTTask = default;
					StoryComponent storyComponent4 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq14 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq13 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg9 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg8 = default;
					CultivationScheduleComponent cultivationScheduleComponent2 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq20 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq19 = default;
					int num7 = default;
					CultivationScheduleComponent cultivationScheduleComponent10 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq31 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq29 = default;
					CultivationStoryComponent cultivationStoryComponent2 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq16 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq18 = default;
					CultivationScheduleComponent cultivationScheduleComponent3 = default;
					StoryComponent storyComponent6 = default;
					object obj2 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq54 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq53 = default;
					int num17 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg18 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg16 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq35 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq33 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq47 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq49 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg26 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg27 = default;
					int num15 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq6 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq8 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg2 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg4 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq43 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq42 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg22 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg21 = default;
					int num14 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq40 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq39 = default;
					int num13 = default;
					ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp2 = default;
					ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp = default;
					CultivationScheduleComponent cultivationScheduleComponent7 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq10 = default;
					ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq12 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg6 = default;
					ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg7 = default;
					int num5 = default;
					while (true)
					{
						StoryComponent storyComponent;
						object obj;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq3;
						int num3;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq51;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq52;
						ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg28;
						ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg29;
						int num16;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq36;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq37;
						ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg19;
						ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg20;
						int num12;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq15;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq17;
						int num6;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq28;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq30;
						int num10;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq5;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq7;
						ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg;
						ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg3;
						int num4;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq32;
						ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq34;
						ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg15;
						ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg17;
						int num11;
						switch (num2)
						{
						case 31:
							num2 = 1;
							continue;
						case 19:
						{
							ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq22 = zoneCultivateChangeNextStageReq23;
							ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq24 = zoneCultivateChangeNextStageReq25;
							ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg10 = zoneCultivateChangeNextStageMsg11;
							((ZoneCultivateChangeNextStageMsg)(zoneCultivateChangeNextStageMsg12)).NightMeetingFlag = (num9);
							CultivationScheduleComponent cultivationScheduleComponent8 = <scheduleComp>5__4;
							if (cultivationScheduleComponent8 == null)
							{
								cultivationScheduleComponent9 = cultivationScheduleComponent8;
								zoneCultivateChangeNextStageMsg13 = zoneCultivateChangeNextStageMsg10;
								zoneCultivateChangeNextStageMsg14 = zoneCultivateChangeNextStageMsg10;
								zoneCultivateChangeNextStageReq26 = zoneCultivateChangeNextStageReq24;
								zoneCultivateChangeNextStageReq27 = zoneCultivateChangeNextStageReq22;
								num2 = 21;
							}
							else
							{
								cultivationScheduleComponent9 = cultivationScheduleComponent8;
								zoneCultivateChangeNextStageMsg13 = zoneCultivateChangeNextStageMsg10;
								zoneCultivateChangeNextStageMsg14 = zoneCultivateChangeNextStageMsg10;
								zoneCultivateChangeNextStageReq26 = zoneCultivateChangeNextStageReq24;
								zoneCultivateChangeNextStageReq27 = zoneCultivateChangeNextStageReq22;
								num2 = 3;
							}
							continue;
						}
						case 23:
							storyComponent = storyComponent2;
							obj = null;
							goto IL_0938;
						case 24:
							zoneCultivateChangeNextStageReq = zoneCultivateChangeNextStageReq2;
							zoneCultivateChangeNextStageReq3 = zoneCultivateChangeNextStageReq4;
							num3 = (int)((CultivationScheduleComponent)(cultivationScheduleComponent5)).GetScheduleWatchingCharacterIP();
							goto IL_0746;
						case 30:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateChangeNextStageResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCultivateChangeNextStageResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 4 : 10);
							continue;
						case 21:
							zoneCultivateChangeNextStageReq51 = zoneCultivateChangeNextStageReq27;
							zoneCultivateChangeNextStageReq52 = zoneCultivateChangeNextStageReq26;
							zoneCultivateChangeNextStageMsg28 = zoneCultivateChangeNextStageMsg14;
							zoneCultivateChangeNextStageMsg29 = zoneCultivateChangeNextStageMsg13;
							num16 = 0;
							goto IL_08ae;
						case 1:
						{
							StoryComponent storyComponent5 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<StoryComponent>();
							if (storyComponent5 == null)
							{
								storyComponent4 = storyComponent5;
								num2 = 12;
							}
							else
							{
								storyComponent4 = storyComponent5;
								num2 = 20;
							}
							continue;
						}
						case 35:
							zoneCultivateChangeNextStageReq36 = zoneCultivateChangeNextStageReq14;
							zoneCultivateChangeNextStageReq37 = zoneCultivateChangeNextStageReq13;
							zoneCultivateChangeNextStageMsg19 = zoneCultivateChangeNextStageMsg9;
							zoneCultivateChangeNextStageMsg20 = zoneCultivateChangeNextStageMsg8;
							num12 = (((CultivationScheduleComponent)(cultivationScheduleComponent2)).GetNightMeetingFlag() ? 1 : 0);
							goto IL_082e;
						case 17:
						{
							ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq38 = zoneCultivateChangeNextStageReq20;
							((ZoneCultivateChangeNextStageReq)(zoneCultivateChangeNextStageReq19)).InvestigateFlag = (num7);
							CultivationScheduleComponent cultivationScheduleComponent11 = <scheduleComp>5__4;
							if (cultivationScheduleComponent11 == null)
							{
								cultivationScheduleComponent10 = cultivationScheduleComponent11;
								zoneCultivateChangeNextStageReq31 = zoneCultivateChangeNextStageReq38;
								zoneCultivateChangeNextStageReq29 = zoneCultivateChangeNextStageReq38;
								num2 = 27;
							}
							else
							{
								cultivationScheduleComponent10 = cultivationScheduleComponent11;
								zoneCultivateChangeNextStageReq31 = zoneCultivateChangeNextStageReq38;
								zoneCultivateChangeNextStageReq29 = zoneCultivateChangeNextStageReq38;
								num2 = 8;
							}
							continue;
						}
						case 14:
						{
							CultivationStoryComponent cultivationStoryComponent = ((CultivationComponent)(<cultivationComp>5__2)).StoryComp();
							if (cultivationStoryComponent == null)
							{
								cultivationStoryComponent2 = cultivationStoryComponent;
								num2 = 31;
							}
							else
							{
								cultivationStoryComponent2 = cultivationStoryComponent;
								num2 = 33;
							}
							continue;
						}
						case 2:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 9:
							zoneCultivateChangeNextStageReq15 = zoneCultivateChangeNextStageReq16;
							zoneCultivateChangeNextStageReq17 = zoneCultivateChangeNextStageReq18;
							num6 = ((CultivationScheduleComponent)(cultivationScheduleComponent3)).GetInvestigateFlag();
							goto IL_077c;
						case 11:
							((StoryComponent)(storyComponent6)).HandleAutoSkipTwoStoryList((ZoneCultivateChangeLogicMsg)(obj2), (ExprUtility.Multiply((-1691519837), (0))), (0));
							goto case 12;
						case 12:
							num2 = 28;
							continue;
						case 5:
						{
							ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq55 = zoneCultivateChangeNextStageReq54;
							((ZoneCultivateChangeNextStageReq)(zoneCultivateChangeNextStageReq53)).MercenaryFlag = (num17);
							ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg30 = new ZoneCultivateChangeNextStageMsg();
							if (!isBattleGiveUp)
							{
								zoneCultivateChangeNextStageMsg18 = zoneCultivateChangeNextStageMsg30;
								zoneCultivateChangeNextStageMsg16 = zoneCultivateChangeNextStageMsg30;
								zoneCultivateChangeNextStageReq35 = zoneCultivateChangeNextStageReq55;
								zoneCultivateChangeNextStageReq33 = zoneCultivateChangeNextStageReq55;
								num2 = 40;
							}
							else
							{
								zoneCultivateChangeNextStageMsg18 = zoneCultivateChangeNextStageMsg30;
								zoneCultivateChangeNextStageMsg16 = zoneCultivateChangeNextStageMsg30;
								zoneCultivateChangeNextStageReq35 = zoneCultivateChangeNextStageReq55;
								zoneCultivateChangeNextStageReq33 = zoneCultivateChangeNextStageReq55;
								num2 = 7;
							}
							continue;
						}
						case 27:
							zoneCultivateChangeNextStageReq28 = zoneCultivateChangeNextStageReq29;
							zoneCultivateChangeNextStageReq30 = zoneCultivateChangeNextStageReq31;
							num10 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_07b2;
						case 3:
							zoneCultivateChangeNextStageReq51 = zoneCultivateChangeNextStageReq27;
							zoneCultivateChangeNextStageReq52 = zoneCultivateChangeNextStageReq26;
							zoneCultivateChangeNextStageMsg28 = zoneCultivateChangeNextStageMsg14;
							zoneCultivateChangeNextStageMsg29 = zoneCultivateChangeNextStageMsg13;
							num16 = ((CultivationScheduleComponent)(cultivationScheduleComponent9)).GetNightBattleInstanceID();
							goto IL_08ae;
						case 18:
						{
							ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq46 = zoneCultivateChangeNextStageReq47;
							ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq48 = zoneCultivateChangeNextStageReq49;
							ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg25 = zoneCultivateChangeNextStageMsg26;
							((ZoneCultivateChangeNextStageMsg)(zoneCultivateChangeNextStageMsg27)).NightArrangeBattleInstanceId = (num15);
							((ZoneCultivateChangeNextStageReq)(zoneCultivateChangeNextStageReq48)).NextStageInfo = (ZoneCultivateChangeNextStageMsg)(zoneCultivateChangeNextStageMsg25);
							((ZoneCultivateChangeNextStageReq)(zoneCultivateChangeNextStageReq46)).AutoCompleteSkipTwoStory = ((isAutoCompleteSkipTwoStory ? ((byte)1) : ((byte)0))) != 0;
							ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq50 = zoneCultivateChangeNextStageReq46;
							eTTask = ((ETTask<NetworkResult<ZoneCultivateChangeNextStageResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateChangeNextStageResp>(((uint)ExprUtility.Multiply((239432683), (617694744))), (IMsg)(zoneCultivateChangeNextStageReq50), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateChangeNextStageResp>>)(eTTask)).IsCompleted)
							{
								num2 = 38;
								continue;
							}
							goto IL_03be;
						}
						case 25:
							zoneCultivateChangeNextStageReq5 = zoneCultivateChangeNextStageReq6;
							zoneCultivateChangeNextStageReq7 = zoneCultivateChangeNextStageReq8;
							zoneCultivateChangeNextStageMsg = zoneCultivateChangeNextStageMsg2;
							zoneCultivateChangeNextStageMsg3 = zoneCultivateChangeNextStageMsg4;
							num4 = 0;
							goto IL_086c;
						case 22:
						{
							ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq44 = zoneCultivateChangeNextStageReq43;
							ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq45 = zoneCultivateChangeNextStageReq42;
							ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg23 = zoneCultivateChangeNextStageMsg22;
							ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg24 = zoneCultivateChangeNextStageMsg21;
							if (num14 == 0)
							{
								zoneCultivateChangeNextStageMsg4 = zoneCultivateChangeNextStageMsg24;
								zoneCultivateChangeNextStageMsg2 = zoneCultivateChangeNextStageMsg23;
								zoneCultivateChangeNextStageReq8 = zoneCultivateChangeNextStageReq45;
								zoneCultivateChangeNextStageReq6 = zoneCultivateChangeNextStageReq44;
								num2 = 25;
							}
							else
							{
								zoneCultivateChangeNextStageMsg4 = zoneCultivateChangeNextStageMsg24;
								zoneCultivateChangeNextStageMsg2 = zoneCultivateChangeNextStageMsg23;
								zoneCultivateChangeNextStageReq8 = zoneCultivateChangeNextStageReq45;
								zoneCultivateChangeNextStageReq6 = zoneCultivateChangeNextStageReq44;
								num2 = 32;
							}
							continue;
						}
						case 10:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 15:
							eTTask = (ETTask<NetworkResult<ZoneCultivateChangeNextStageResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03be;
						case 7:
							zoneCultivateChangeNextStageReq32 = zoneCultivateChangeNextStageReq33;
							zoneCultivateChangeNextStageReq34 = zoneCultivateChangeNextStageReq35;
							zoneCultivateChangeNextStageMsg15 = zoneCultivateChangeNextStageMsg16;
							zoneCultivateChangeNextStageMsg17 = zoneCultivateChangeNextStageMsg18;
							num11 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_07ec;
						case 26:
						{
							ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq41 = zoneCultivateChangeNextStageReq40;
							((ZoneCultivateChangeNextStageReq)(zoneCultivateChangeNextStageReq39)).WatchingIpId = (num13);
							CultivationScheduleComponent cultivationScheduleComponent12 = <scheduleComp>5__4;
							if (cultivationScheduleComponent12 == null)
							{
								cultivationScheduleComponent3 = cultivationScheduleComponent12;
								zoneCultivateChangeNextStageReq18 = zoneCultivateChangeNextStageReq41;
								zoneCultivateChangeNextStageReq16 = zoneCultivateChangeNextStageReq41;
								num2 = 37;
							}
							else
							{
								cultivationScheduleComponent3 = cultivationScheduleComponent12;
								zoneCultivateChangeNextStageReq18 = zoneCultivateChangeNextStageReq41;
								zoneCultivateChangeNextStageReq16 = zoneCultivateChangeNextStageReq41;
								num2 = 9;
							}
							continue;
						}
						case 33:
							((CultivationStoryComponent)(cultivationStoryComponent2)).SyncFromCultivateStage((ZoneCultivateChangeNextStageResp)(zoneCultivateChangeNextStageResp2));
							goto case 31;
						case 20:
						{
							StoryComponent storyComponent3 = storyComponent4;
							ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp3 = ((NetworkResult<ZoneCultivateChangeNextStageResp>*)((nint)(&networkResult)))->Data;
							if (zoneCultivateChangeNextStageResp3 == null)
							{
								zoneCultivateChangeNextStageResp = zoneCultivateChangeNextStageResp3;
								storyComponent2 = storyComponent3;
								num2 = 23;
							}
							else
							{
								zoneCultivateChangeNextStageResp = zoneCultivateChangeNextStageResp3;
								storyComponent2 = storyComponent3;
								num2 = 39;
							}
							continue;
						}
						case 4:
							zoneCultivateChangeNextStageResp2 = ((NetworkResult<ZoneCultivateChangeNextStageResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneCultivateChangeNextStageResp2 == null) ? 2 : 16);
							continue;
						case 34:
							((CultivationScheduleComponent)(cultivationScheduleComponent7)).SyncFromCultivateStage((ZoneCultivateChangeNextStageResp)(zoneCultivateChangeNextStageResp2));
							goto case 36;
						case 0:
							zoneCultivateChangeNextStageReq36 = zoneCultivateChangeNextStageReq14;
							zoneCultivateChangeNextStageReq37 = zoneCultivateChangeNextStageReq13;
							zoneCultivateChangeNextStageMsg19 = zoneCultivateChangeNextStageMsg9;
							zoneCultivateChangeNextStageMsg20 = zoneCultivateChangeNextStageMsg8;
							num12 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_082e;
						case 40:
							zoneCultivateChangeNextStageReq32 = zoneCultivateChangeNextStageReq33;
							zoneCultivateChangeNextStageReq34 = zoneCultivateChangeNextStageReq35;
							zoneCultivateChangeNextStageMsg15 = zoneCultivateChangeNextStageMsg16;
							zoneCultivateChangeNextStageMsg17 = zoneCultivateChangeNextStageMsg18;
							num11 = 0;
							goto IL_07ec;
						case 8:
							zoneCultivateChangeNextStageReq28 = zoneCultivateChangeNextStageReq29;
							zoneCultivateChangeNextStageReq30 = zoneCultivateChangeNextStageReq31;
							num10 = ((CultivationScheduleComponent)(cultivationScheduleComponent10)).GetRequestAssistFlag();
							goto IL_07b2;
						case 16:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveSuccess();
							((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneCultivateChangeNextStageResp)(zoneCultivateChangeNextStageResp2)).VideoKeyInfo), (string)("ZoneCsCultivateChangeNextStage"));
							((CultivationComponent)(<cultivationComp>5__2)).SyncFromCultivateStage((ZoneCultivateChangeNextStageResp)(zoneCultivateChangeNextStageResp2));
							CultivationScheduleComponent cultivationScheduleComponent6 = <scheduleComp>5__4;
							if (cultivationScheduleComponent6 == null)
							{
								cultivationScheduleComponent7 = cultivationScheduleComponent6;
								num2 = 36;
							}
							else
							{
								cultivationScheduleComponent7 = cultivationScheduleComponent6;
								num2 = 34;
							}
							continue;
						}
						case 36:
							num2 = 14;
							continue;
						default:
						{
							<cultivationComp>5__2 = ((CultivationNetworkComponent)(self)).CultivationComp();
							int num8 = ((CultivationComponent)(<cultivationComp>5__2)).GetScheduleID();
							cfg.Cultivation.EScheduleStageType eScheduleStageType = ((CultivationComponent)(<cultivationComp>5__2)).GetScheduleStage();
							<log>5__3 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(51388424));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->RequestStart((string)("ScheduleId={0}, ScheduleStage={1}"), (num8), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
							<scheduleComp>5__4 = ((CultivationNetworkComponent)(self)).ScheduleComp();
							ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq21 = new ZoneCultivateChangeNextStageReq();
							((ZoneCultivateChangeNextStageReq)(zoneCultivateChangeNextStageReq21)).ScheduleId = (num8);
							((ZoneCultivateChangeNextStageReq)(zoneCultivateChangeNextStageReq21)).ScheduleStage = ((int)eScheduleStageType);
							CultivationScheduleComponent cultivationScheduleComponent4 = <scheduleComp>5__4;
							if (cultivationScheduleComponent4 == null)
							{
								cultivationScheduleComponent5 = cultivationScheduleComponent4;
								zoneCultivateChangeNextStageReq4 = zoneCultivateChangeNextStageReq21;
								zoneCultivateChangeNextStageReq2 = zoneCultivateChangeNextStageReq21;
								num2 = 29;
							}
							else
							{
								cultivationScheduleComponent5 = cultivationScheduleComponent4;
								zoneCultivateChangeNextStageReq4 = zoneCultivateChangeNextStageReq21;
								zoneCultivateChangeNextStageReq2 = zoneCultivateChangeNextStageReq21;
								num2 = 24;
							}
							continue;
						}
						case 38:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateChangeNextStageResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 37:
							zoneCultivateChangeNextStageReq15 = zoneCultivateChangeNextStageReq16;
							zoneCultivateChangeNextStageReq17 = zoneCultivateChangeNextStageReq18;
							num6 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_077c;
						case 6:
						{
							ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq9 = zoneCultivateChangeNextStageReq10;
							ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq11 = zoneCultivateChangeNextStageReq12;
							ZoneCultivateChangeNextStageMsg zoneCultivateChangeNextStageMsg5 = zoneCultivateChangeNextStageMsg6;
							((ZoneCultivateChangeNextStageMsg)(zoneCultivateChangeNextStageMsg7)).BattleGiveUp = (num5);
							CultivationScheduleComponent cultivationScheduleComponent = <scheduleComp>5__4;
							if (cultivationScheduleComponent == null)
							{
								cultivationScheduleComponent2 = cultivationScheduleComponent;
								zoneCultivateChangeNextStageMsg8 = zoneCultivateChangeNextStageMsg5;
								zoneCultivateChangeNextStageMsg9 = zoneCultivateChangeNextStageMsg5;
								zoneCultivateChangeNextStageReq13 = zoneCultivateChangeNextStageReq11;
								zoneCultivateChangeNextStageReq14 = zoneCultivateChangeNextStageReq9;
								num2 = 0;
							}
							else
							{
								cultivationScheduleComponent2 = cultivationScheduleComponent;
								zoneCultivateChangeNextStageMsg8 = zoneCultivateChangeNextStageMsg5;
								zoneCultivateChangeNextStageMsg9 = zoneCultivateChangeNextStageMsg5;
								zoneCultivateChangeNextStageReq13 = zoneCultivateChangeNextStageReq11;
								zoneCultivateChangeNextStageReq14 = zoneCultivateChangeNextStageReq9;
								num2 = 35;
							}
							continue;
						}
						case 32:
							zoneCultivateChangeNextStageReq5 = zoneCultivateChangeNextStageReq6;
							zoneCultivateChangeNextStageReq7 = zoneCultivateChangeNextStageReq8;
							zoneCultivateChangeNextStageMsg = zoneCultivateChangeNextStageMsg2;
							zoneCultivateChangeNextStageMsg3 = zoneCultivateChangeNextStageMsg4;
							num4 = 1;
							goto IL_086c;
						case 39:
							storyComponent = storyComponent2;
							obj = ((ZoneCultivateChangeNextStageResp)(zoneCultivateChangeNextStageResp)).OtherChangeLogic;
							goto IL_0938;
						case 29:
							zoneCultivateChangeNextStageReq = zoneCultivateChangeNextStageReq2;
							zoneCultivateChangeNextStageReq3 = zoneCultivateChangeNextStageReq4;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0746;
						case 28:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_077c:
							num7 = num6;
							zoneCultivateChangeNextStageReq19 = zoneCultivateChangeNextStageReq17;
							zoneCultivateChangeNextStageReq20 = zoneCultivateChangeNextStageReq15;
							num2 = 17;
							continue;
							IL_0746:
							num13 = num3;
							zoneCultivateChangeNextStageReq39 = zoneCultivateChangeNextStageReq3;
							zoneCultivateChangeNextStageReq40 = zoneCultivateChangeNextStageReq;
							num2 = 26;
							continue;
							IL_082e:
							num14 = num12;
							zoneCultivateChangeNextStageMsg21 = zoneCultivateChangeNextStageMsg20;
							zoneCultivateChangeNextStageMsg22 = zoneCultivateChangeNextStageMsg19;
							zoneCultivateChangeNextStageReq42 = zoneCultivateChangeNextStageReq37;
							zoneCultivateChangeNextStageReq43 = zoneCultivateChangeNextStageReq36;
							num2 = 22;
							continue;
							IL_07ec:
							num5 = num11;
							zoneCultivateChangeNextStageMsg7 = zoneCultivateChangeNextStageMsg17;
							zoneCultivateChangeNextStageMsg6 = zoneCultivateChangeNextStageMsg15;
							zoneCultivateChangeNextStageReq12 = zoneCultivateChangeNextStageReq34;
							zoneCultivateChangeNextStageReq10 = zoneCultivateChangeNextStageReq32;
							num2 = 6;
							continue;
							IL_0938:
							obj2 = obj;
							storyComponent6 = storyComponent;
							num2 = 11;
							continue;
							IL_086c:
							num9 = num4;
							zoneCultivateChangeNextStageMsg12 = zoneCultivateChangeNextStageMsg3;
							zoneCultivateChangeNextStageMsg11 = zoneCultivateChangeNextStageMsg;
							zoneCultivateChangeNextStageReq25 = zoneCultivateChangeNextStageReq7;
							zoneCultivateChangeNextStageReq23 = zoneCultivateChangeNextStageReq5;
							num2 = 19;
							continue;
							IL_03be:
							num2 = 30;
							continue;
							IL_07b2:
							num17 = num10;
							zoneCultivateChangeNextStageReq53 = zoneCultivateChangeNextStageReq30;
							zoneCultivateChangeNextStageReq54 = zoneCultivateChangeNextStageReq28;
							num2 = 5;
							continue;
							IL_08ae:
							num15 = num16;
							zoneCultivateChangeNextStageMsg27 = zoneCultivateChangeNextStageMsg29;
							zoneCultivateChangeNextStageMsg26 = zoneCultivateChangeNextStageMsg28;
							zoneCultivateChangeNextStageReq49 = zoneCultivateChangeNextStageReq52;
							zoneCultivateChangeNextStageReq47 = zoneCultivateChangeNextStageReq51;
							num2 = 18;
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
					<cultivationComp>5__2 = null;
					<log>5__3 = default;
					<scheduleComp>5__4 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<cultivationComp>5__2 = null;
				<log>5__3 = default;
				<scheduleComp>5__4 = null;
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
		private struct <RequestCultivateDaySettleResult>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationNetworkComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num != 0) ? 5 : 0);
					ETTask<NetworkResult<ZoneCultivateDaySettleStageShowResp>> eTTask = default;
					NetworkResult<ZoneCultivateDaySettleStageShowResp> networkResult = default;
					ZoneCultivateDaySettleStageShowResp zoneCultivateDaySettleStageShowResp = default;
					ZoneCultivateDaySettleStageShowInfo zoneCultivateDaySettleStageShowInfo = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(51388545));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneCultivateDaySettleStageShowReq zoneCultivateDaySettleStageShowReq = new ZoneCultivateDaySettleStageShowReq();
							eTTask = ((ETTask<NetworkResult<ZoneCultivateDaySettleStageShowResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateDaySettleStageShowResp>(((uint)51388545), (IMsg)(zoneCultivateDaySettleStageShowReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateDaySettleStageShowResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_029f;
						}
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateDaySettleStageShowResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 12:
						{
							ZoneCultivateDaySettleStageShowResp zoneCultivateDaySettleStageShowResp2 = ((NetworkResult<ZoneCultivateDaySettleStageShowResp>*)((nint)(&networkResult)))->Data;
							if (zoneCultivateDaySettleStageShowResp2 == null)
							{
								zoneCultivateDaySettleStageShowResp = zoneCultivateDaySettleStageShowResp2;
								num2 = 4;
							}
							else
							{
								zoneCultivateDaySettleStageShowResp = zoneCultivateDaySettleStageShowResp2;
								num2 = 8;
							}
							continue;
						}
						case 4:
							obj = null;
							goto IL_02c7;
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateDaySettleStageShowResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateDaySettleStageShowResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 7 : 12);
							continue;
						case 6:
							zoneCultivateDaySettleStageShowInfo = (ZoneCultivateDaySettleStageShowInfo)obj2;
							num2 = ((zoneCultivateDaySettleStageShowInfo == null) ? 1 : 10);
							continue;
						case 10:
							num2 = ((((ZoneCultivateDaySettleStageShowInfo)(zoneCultivateDaySettleStageShowInfo)).StepList == null) ? 9 : 11);
							continue;
						case 7:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneCultivateDaySettleStageShowResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_029f;
						case 8:
							obj = ((ZoneCultivateDaySettleStageShowResp)(zoneCultivateDaySettleStageShowResp)).Info;
							goto IL_02c7;
						case 9:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 11:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((CultivationScheduleComponent)(((CultivationNetworkComponent)(self)).ScheduleComp())).SyncFromDaySettleStageShow((ZoneCultivateDaySettleStageShowInfo)(zoneCultivateDaySettleStageShowInfo));
								flag = (byte)(1) != 0;
								break;
							}
							IL_02c7:
							obj2 = obj;
							num2 = 6;
							continue;
							IL_029f:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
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
		private struct <RequestCultivateExpandLogic>d__12<T> : IAsyncStateMachine where T : class, ICultivationLogicStoryData
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public T logicData;

			public bool isAutoCompleteSkipTwoStory;

			public CultivationNetworkComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				bool flag;
				try
				{
					ETTask<NetworkResult<ZoneCultivateExpandLogicResp>> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<NetworkResult<ZoneCultivateExpandLogicResp>>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_01ae;
					}
					if (logicData != null && ((ICultivationLogicStoryData)(logicData)).LogicID != 0)
					{
						<log>5__2 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(ExprUtility.Xor((-2070451943), (-2021176961))));
						((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("LogicId={0}"), (((ICultivationLogicStoryData)(logicData)).LogicID));
						ZoneCultivateExpandLogicReq zoneCultivateExpandLogicReq = new ZoneCultivateExpandLogicReq();
						((ZoneCultivateExpandLogicReq)(zoneCultivateExpandLogicReq)).InstanceId = (((ICultivationLogicStoryData)(logicData)).InstanceID);
						((ZoneCultivateExpandLogicReq)(zoneCultivateExpandLogicReq)).LogicId = (((ICultivationLogicStoryData)(logicData)).LogicID);
						((ZoneCultivateExpandLogicReq)(zoneCultivateExpandLogicReq)).AutoCompleteSkipTwoStory = ((isAutoCompleteSkipTwoStory ? ((byte)1) : ((byte)0))) != 0;
						ZoneCultivateExpandLogicReq zoneCultivateExpandLogicReq2 = zoneCultivateExpandLogicReq;
						awaiter = ((ETTask<NetworkResult<ZoneCultivateExpandLogicResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateExpandLogicResp>(((uint)ExprUtility.Xor((-2070451943), (-2021176961))), (IMsg)(zoneCultivateExpandLogicReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
						if (!((ETTask<NetworkResult<ZoneCultivateExpandLogicResp>>)(awaiter)).IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01ae;
					}
					flag = (byte)(0) != 0;
					goto end_IL_0007;
					IL_01ae:
					NetworkResult<ZoneCultivateExpandLogicResp> networkResult = ((ETTask<NetworkResult<ZoneCultivateExpandLogicResp>>)(awaiter)).GetResult();
					if (!((NetworkResult<ZoneCultivateExpandLogicResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
					{
						((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
						flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					else
					{
						ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp = ((NetworkResult<ZoneCultivateExpandLogicResp>*)((nint)(&networkResult)))->Data;
						ZoneCultivatePlotStoryInfoMsg zoneCultivatePlotStoryInfoMsg = ((zoneCultivateExpandLogicResp != null) ? ((ZoneCultivateExpandLogicResp)(zoneCultivateExpandLogicResp)).LogicInfoMsg : null);
						if (zoneCultivatePlotStoryInfoMsg == null)
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						else
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneCultivateExpandLogicResp)(((NetworkResult<ZoneCultivateExpandLogicResp>*)((nint)(&networkResult)))->Data)).VideoKeyInfo), (string)("ZoneCsCultivateExpandLogic"));
							System.Type type2 = logicData.GetType();
							((CultivationStoryComponent)(((CultivationNetworkComponent)(self)).StoryComp())).UpdateStoryLogicData((System.Type)(type2), (ZoneCultivatePlotStoryInfoMsg)(zoneCultivatePlotStoryInfoMsg));
							ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp2 = ((NetworkResult<ZoneCultivateExpandLogicResp>*)((nint)(&networkResult)))->Data;
							object obj;
							if (zoneCultivateExpandLogicResp2 == null)
							{
								obj = null;
							}
							else
							{
								ZoneCultivateChangeLogicMsg zoneCultivateChangeLogicMsg = ((ZoneCultivateExpandLogicResp)(zoneCultivateExpandLogicResp2)).OtherChangeLogic;
								obj = ((zoneCultivateChangeLogicMsg != null) ? ((ZoneCultivateChangeLogicMsg)(zoneCultivateChangeLogicMsg)).ChangeStageLogicList : null);
							}
							RepeatedField<ZoneCultivatePlotStoryInfoMsg> repeatedField = (RepeatedField<ZoneCultivatePlotStoryInfoMsg>)obj;
							if (repeatedField != null)
							{
								for (int i = 0; i < ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(repeatedField)).Count; i += ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									ZoneCultivatePlotStoryInfoMsg zoneCultivatePlotStoryInfoMsg2 = ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(repeatedField))[(i)];
									if (zoneCultivatePlotStoryInfoMsg2 != null)
									{
										System.Type type3 = logicData.GetType();
										((CultivationStoryComponent)(((CultivationNetworkComponent)(self)).StoryComp())).UpdateStoryLogicData((System.Type)(type3), (ZoneCultivatePlotStoryInfoMsg)(zoneCultivatePlotStoryInfoMsg2));
									}
								}
							}
							StoryComponent storyComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<StoryComponent>();
							if (storyComponent != null)
							{
								ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp3 = ((NetworkResult<ZoneCultivateExpandLogicResp>*)((nint)(&networkResult)))->Data;
								((StoryComponent)(storyComponent)).HandleAutoSkipTwoStoryList((ZoneCultivateChangeLogicMsg)((zoneCultivateExpandLogicResp3 != null) ? ((ZoneCultivateExpandLogicResp)(zoneCultivateExpandLogicResp3)).OtherChangeLogic : null), (0), (0));
							}
							flag = (byte)(1) != 0;
						}
					}
					end_IL_0007:;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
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
		private struct <RequestCultivateInfo>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationNetworkComponent self;

			private CultivationComponent <cultivationComp>5__2;

			private NetLogContext <log>5__3;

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
					int num2 = ((num != 0) ? 1 : 9);
					ZoneCultivateInfo zoneCultivateInfo = default;
					object obj2 = default;
					NetworkResult<ZoneCultivateInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneCultivateInfoResp>> eTTask = default;
					ZoneCultivateInfoResp zoneCultivateInfoResp2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 6:
							zoneCultivateInfo = (ZoneCultivateInfo)obj2;
							num2 = ((zoneCultivateInfo == null) ? 2 : 8);
							continue;
						case 7:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 2:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 0:
							obj = null;
							goto IL_02c2;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCultivateInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 4 : 7);
							continue;
						case 10:
							obj = ((ZoneCultivateInfoResp)(zoneCultivateInfoResp2)).Info;
							goto IL_02c2;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
						{
							ZoneCultivateInfoResp zoneCultivateInfoResp = ((NetworkResult<ZoneCultivateInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneCultivateInfoResp == null)
							{
								zoneCultivateInfoResp2 = zoneCultivateInfoResp;
								num2 = 0;
							}
							else
							{
								zoneCultivateInfoResp2 = zoneCultivateInfoResp;
								num2 = 10;
							}
							continue;
						}
						case 9:
							eTTask = (ETTask<NetworkResult<ZoneCultivateInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0086;
						default:
						{
							<cultivationComp>5__2 = ((CultivationNetworkComponent)(self)).CultivationComp();
							int num3 = ((CultivationComponent)(<cultivationComp>5__2)).GetScriptID((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							<log>5__3 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(ExprUtility.Xor((-204408758), (-255797173))));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->RequestStart((string)("ScriptId={0}"), (num3));
							ZoneCultivateInfoReq zoneCultivateInfoReq = new ZoneCultivateInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneCultivateInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateInfoResp>(((uint)(51388417)), (IMsg)(zoneCultivateInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0086;
						}
						case 8:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveSuccess();
								((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneCultivateInfoResp)(((NetworkResult<ZoneCultivateInfoResp>*)((nint)(&networkResult)))->Data)).VideoKeyInfo), (string)("ZoneCsCultivateInfo"));
								((CultivationSnapshotComponent)(((CultivationComponent)(<cultivationComp>5__2)).SnapshotComp())).ClearEffectSnapshots();
								((CultivationComponent)(<cultivationComp>5__2)).SyncFromCultivateInfo((ZoneCultivateInfo)(zoneCultivateInfo));
								((CultivationScriptComponent)(((CultivationComponent)(<cultivationComp>5__2)).ScriptComp())).SyncFromCultivateInfo((ZoneCultivateInfo)(zoneCultivateInfo));
								((CultivationScheduleComponent)(((CultivationComponent)(<cultivationComp>5__2)).ScheduleComp())).SyncFromCultivateInfo((ZoneCultivateInfo)(zoneCultivateInfo));
								((CultivationArchiveComponent)(((CultivationComponent)(<cultivationComp>5__2)).ArchiveComp())).SyncFromCultivateInfo((ZoneCultivateInfo)(zoneCultivateInfo));
								((CultivationStoryComponent)(((CultivationComponent)(<cultivationComp>5__2)).StoryComp())).SyncFromCultivateInfo((ZoneCultivateInfo)(zoneCultivateInfo));
								((CultivationScriptComponent)(((CultivationComponent)(<cultivationComp>5__2)).ScriptComp())).RebuildCharacters();
								((CultivationBattleComponent)(((CultivationComponent)(<cultivationComp>5__2)).BattleComp())).SyncFromCultivateInfo((ZoneCultivateInfo)(zoneCultivateInfo));
								((ReflectionCardShopComponent)(((CultivationComponent)(<cultivationComp>5__2)).ReflectionCardShopComp())).SyncFromCultivateInfo((ZoneCultivateChessCardUpgradeInfo)(((ZoneCultivateInfo)(zoneCultivateInfo)).ChessCardUpgradeInfo));
								((CultivationComponent)(<cultivationComp>5__2)).SyncFromSubComponents();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0086:
							num2 = 5;
							continue;
							IL_02c2:
							obj2 = obj;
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
					<>1__state = -2;
					<cultivationComp>5__2 = null;
					<log>5__3 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<cultivationComp>5__2 = null;
				<log>5__3 = default;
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
		private struct <RequestCultivateInfoBoard>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationNetworkComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num == 0) ? 6 : 15);
					ref NetLogContext reference10 = default;
					object obj10 = default;
					int num18 = default;
					RepeatedField<ZoneMemoryCardBriefInfo> repeatedField5 = default;
					ETTask<NetworkResult<ZoneCultivateInfoBoardResp>> eTTask = default;
					ref NetLogContext reference9 = default;
					object obj9 = default;
					int num17 = default;
					ZoneCultivateInfoBoardResp zoneCultivateInfoBoardResp = default;
					ref NetLogContext reference3 = default;
					object obj3 = default;
					int num7 = default;
					int num9 = default;
					RepeatedField<ZoneCultivateInfoBoardChessCardInfo> repeatedField = default;
					NetworkResult<ZoneCultivateInfoBoardResp> networkResult = default;
					RepeatedField<ZoneCultivateInfoBoardAssistCardInfo> repeatedField2 = default;
					object obj5 = default;
					ref NetLogContext reference5 = default;
					ref NetLogContext reference7 = default;
					object obj7 = default;
					int num13 = default;
					int num15 = default;
					ref NetLogContext reference = default;
					object obj = default;
					int num3 = default;
					int num4 = default;
					int num5 = default;
					while (true)
					{
						ref NetLogContext reference11;
						object obj11;
						int num19;
						int num20;
						ref NetLogContext reference2;
						object obj2;
						int num6;
						int num8;
						int num10;
						ref NetLogContext reference4;
						object obj4;
						int num11;
						switch (num2)
						{
						case 12:
							reference11 = ref reference10;
							obj11 = obj10;
							num19 = num18;
							num20 = ((RepeatedField<ZoneMemoryCardBriefInfo>)(repeatedField5)).Count;
							goto IL_03c1;
						case 16:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateInfoBoardResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
						{
							ref NetLogContext reference8 = ref reference9;
							object obj8 = obj9;
							int num16 = num17;
							RepeatedField<ZoneMemoryCardBriefInfo> repeatedField4 = ((ZoneCultivateInfoBoardResp)(zoneCultivateInfoBoardResp)).MatchRecordList;
							if (repeatedField4 == null)
							{
								repeatedField5 = repeatedField4;
								num18 = num16;
								obj10 = obj8;
								reference10 = ref reference8;
								num2 = 3;
							}
							else
							{
								repeatedField5 = repeatedField4;
								num18 = num16;
								obj10 = obj8;
								reference10 = ref reference8;
								num2 = 12;
							}
							continue;
						}
						case 10:
							reference2 = ref reference3;
							obj2 = obj3;
							num6 = num7;
							num8 = num9;
							num10 = ((RepeatedField<ZoneCultivateInfoBoardChessCardInfo>)(repeatedField)).Count;
							goto IL_0401;
						case 9:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 2:
						{
							ref NetLogContext reference12 = ref <log>5__2;
							RepeatedField<ZoneCultivateInfoBoardAssistCardInfo> repeatedField6 = ((ZoneCultivateInfoBoardResp)(zoneCultivateInfoBoardResp)).AssistCardList;
							if (repeatedField6 == null)
							{
								repeatedField2 = repeatedField6;
								obj5 = "assist={0} match={1} chess={2}";
								reference5 = ref reference12;
								num2 = 8;
							}
							else
							{
								repeatedField2 = repeatedField6;
								obj5 = "assist={0} match={1} chess={2}";
								reference5 = ref reference12;
								num2 = 13;
							}
							continue;
						}
						case 3:
							reference11 = ref reference10;
							obj11 = obj10;
							num19 = num18;
							num20 = 0;
							goto IL_03c1;
						case 8:
							reference4 = ref reference5;
							obj4 = obj5;
							num11 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0387;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneCultivateInfoBoardResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0171;
						case 5:
							reference2 = ref reference3;
							obj2 = obj3;
							num6 = num7;
							num8 = num9;
							num10 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0401;
						case 11:
						{
							ref NetLogContext reference6 = ref reference7;
							object obj6 = obj7;
							int num12 = num13;
							int num14 = num15;
							RepeatedField<ZoneCultivateInfoBoardChessCardInfo> repeatedField3 = ((ZoneCultivateInfoBoardResp)(zoneCultivateInfoBoardResp)).ChessCardList;
							if (repeatedField3 == null)
							{
								repeatedField = repeatedField3;
								num9 = num14;
								num7 = num12;
								obj3 = obj6;
								reference3 = ref reference6;
								num2 = 5;
							}
							else
							{
								repeatedField = repeatedField3;
								num9 = num14;
								num7 = num12;
								obj3 = obj6;
								reference3 = ref reference6;
								num2 = 10;
							}
							continue;
						}
						case 13:
							reference4 = ref reference5;
							obj4 = obj5;
							num11 = ((RepeatedField<ZoneCultivateInfoBoardAssistCardInfo>)(repeatedField2)).Count;
							goto IL_0387;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(51388432));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneCultivateInfoBoardReq zoneCultivateInfoBoardReq = new ZoneCultivateInfoBoardReq();
							eTTask = ((ETTask<NetworkResult<ZoneCultivateInfoBoardResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateInfoBoardResp>(((uint)(51388432)), (IMsg)(zoneCultivateInfoBoardReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateInfoBoardResp>>)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_0171;
						}
						case 7:
							zoneCultivateInfoBoardResp = ((NetworkResult<ZoneCultivateInfoBoardResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneCultivateInfoBoardResp != null) ? 2 : 9);
							continue;
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateInfoBoardResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateInfoBoardResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 0 : 7);
							continue;
						case 14:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->ReceiveSuccess((string)(obj), (num3), (num4), (num5));
								((CultivationScriptComponent)(((CultivationNetworkComponent)(self)).ScriptComp())).SyncFromCultivateInfoBoard((ZoneCultivateInfoBoardResp)(zoneCultivateInfoBoardResp), (((CultivationComponent)(((CultivationNetworkComponent)(self)).CultivationComp())).GetScriptDifficulty()));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0401:
							num5 = num10;
							num4 = num8;
							num3 = num6;
							obj = obj2;
							reference = ref reference2;
							num2 = 14;
							continue;
							IL_0171:
							num2 = 4;
							continue;
							IL_0387:
							num17 = num11;
							obj9 = obj4;
							reference9 = ref reference4;
							num2 = 1;
							continue;
							IL_03c1:
							num15 = num20;
							num13 = num19;
							obj7 = obj11;
							reference7 = ref reference11;
							num2 = 11;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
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
		private struct <RequestCultivateMakeupPhysical>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationNetworkComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num == 0) ? 1 : 7);
					ETTask<NetworkResult<ZoneCultivateMakeupPhysicalResp>> eTTask = default;
					NetworkResult<ZoneCultivateMakeupPhysicalResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateMakeupPhysicalResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(ExprUtility.Multiply((647882235), (-1206251544))));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneCultivateMakeupPhysicalReq zoneCultivateMakeupPhysicalReq = new ZoneCultivateMakeupPhysicalReq();
							eTTask = ((ETTask<NetworkResult<ZoneCultivateMakeupPhysicalResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateMakeupPhysicalResp>(((uint)(51388536)), (IMsg)(zoneCultivateMakeupPhysicalReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateMakeupPhysicalResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0189;
						}
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneCultivateMakeupPhysicalResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0189;
						case 2:
							num2 = ((((NetworkResult<ZoneCultivateMakeupPhysicalResp>*)((nint)(&networkResult)))->Data == null) ? 6 : 4);
							continue;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateMakeupPhysicalResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateMakeupPhysicalResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 3 : 2);
							continue;
						case 6:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 4:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0189:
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
					<>1__state = -2;
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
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
		private struct <RequestCultivateNightHealingResult>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationNetworkComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num == 0) ? 3 : 8);
					NetworkResult<ZoneCultivateNightHealthStageShowResp> networkResult = default;
					ZoneCultivateNightHealthStageShowInfo zoneCultivateNightHealthStageShowInfo = default;
					object obj2 = default;
					ETTask<NetworkResult<ZoneCultivateNightHealthStageShowResp>> eTTask = default;
					ZoneCultivateNightHealthStageShowResp zoneCultivateNightHealthStageShowResp = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 5:
							zoneCultivateNightHealthStageShowInfo = (ZoneCultivateNightHealthStageShowInfo)obj2;
							num2 = ((zoneCultivateNightHealthStageShowInfo == null) ? 9 : 4);
							continue;
						case 9:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 0:
							obj = null;
							goto IL_0276;
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneCultivateNightHealthStageShowResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0097;
						case 6:
						{
							ZoneCultivateNightHealthStageShowResp zoneCultivateNightHealthStageShowResp2 = ((NetworkResult<ZoneCultivateNightHealthStageShowResp>*)((nint)(&networkResult)))->Data;
							if (zoneCultivateNightHealthStageShowResp2 == null)
							{
								zoneCultivateNightHealthStageShowResp = zoneCultivateNightHealthStageShowResp2;
								num2 = 0;
							}
							else
							{
								zoneCultivateNightHealthStageShowResp = zoneCultivateNightHealthStageShowResp2;
								num2 = 2;
							}
							continue;
						}
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateNightHealthStageShowResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateNightHealthStageShowResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateNightHealthStageShowResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 1 : 6);
							continue;
						case 2:
							obj = ((ZoneCultivateNightHealthStageShowResp)(zoneCultivateNightHealthStageShowResp)).Info;
							goto IL_0276;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(51388546));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneCultivateNightHealthStageShowReq zoneCultivateNightHealthStageShowReq = new ZoneCultivateNightHealthStageShowReq();
							eTTask = ((ETTask<NetworkResult<ZoneCultivateNightHealthStageShowResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateNightHealthStageShowResp>(((uint)51388546), (IMsg)(zoneCultivateNightHealthStageShowReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateNightHealthStageShowResp>>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0097;
						}
						case 4:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((CultivationScheduleComponent)(((CultivationNetworkComponent)(self)).ScheduleComp())).SyncFromCultivateNightHealingResult((ZoneCultivateNightHealthStageShowInfo)(zoneCultivateNightHealthStageShowInfo));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0276:
							obj2 = obj;
							num2 = 5;
							continue;
							IL_0097:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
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
		private struct <RequestCultivateNightMeetingResult>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationNetworkComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num == 0) ? 7 : 9);
					ZoneCultivateNightHealthStageShowInfo zoneCultivateNightHealthStageShowInfo = default;
					object obj = default;
					ETTask<NetworkResult<ZoneCultivateNightHealthStageShowResp>> eTTask = default;
					NetworkResult<ZoneCultivateNightHealthStageShowResp> networkResult = default;
					ZoneCultivateNightHealthStageShowResp zoneCultivateNightHealthStageShowResp2 = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 5:
							zoneCultivateNightHealthStageShowInfo = (ZoneCultivateNightHealthStageShowInfo)obj;
							num2 = ((zoneCultivateNightHealthStageShowInfo != null) ? 1 : 10);
							continue;
						case 8:
							obj2 = null;
							goto IL_026a;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateNightHealthStageShowResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateNightHealthStageShowResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateNightHealthStageShowResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 3 : 6);
							continue;
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 7:
							eTTask = (ETTask<NetworkResult<ZoneCultivateNightHealthStageShowResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0114;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(51388546));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneCultivateNightHealthStageShowReq zoneCultivateNightHealthStageShowReq = new ZoneCultivateNightHealthStageShowReq();
							eTTask = ((ETTask<NetworkResult<ZoneCultivateNightHealthStageShowResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateNightHealthStageShowResp>(((uint)51388546), (IMsg)(zoneCultivateNightHealthStageShowReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateNightHealthStageShowResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0114;
						}
						case 0:
							obj2 = ((ZoneCultivateNightHealthStageShowResp)(zoneCultivateNightHealthStageShowResp2)).Info;
							goto IL_026a;
						case 6:
						{
							ZoneCultivateNightHealthStageShowResp zoneCultivateNightHealthStageShowResp = ((NetworkResult<ZoneCultivateNightHealthStageShowResp>*)((nint)(&networkResult)))->Data;
							if (zoneCultivateNightHealthStageShowResp == null)
							{
								zoneCultivateNightHealthStageShowResp2 = zoneCultivateNightHealthStageShowResp;
								num2 = 8;
							}
							else
							{
								zoneCultivateNightHealthStageShowResp2 = zoneCultivateNightHealthStageShowResp;
								num2 = 0;
							}
							continue;
						}
						case 10:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 1:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((CultivationScheduleComponent)(((CultivationNetworkComponent)(self)).ScheduleComp())).SyncFromCultivateNightHealingResult((ZoneCultivateNightHealthStageShowInfo)(zoneCultivateNightHealthStageShowInfo));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0114:
							num2 = 4;
							continue;
							IL_026a:
							obj = obj2;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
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
		private struct <RequestCultivatePlotEnd>d__13<T> : IAsyncStateMachine where T : class, ICultivationLogicStoryData
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public T logicData;

			public CultivationUnitStoryData unitData;

			public bool isAutoCompleteSkipTwoStory;

			public CultivationNetworkComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				bool flag;
				try
				{
					ETTask<NetworkResult<ZoneCultivatePlotEndResp>> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<NetworkResult<ZoneCultivatePlotEndResp>>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0268;
					}
					if (logicData == null || ((ICultivationLogicStoryData)(logicData)).LogicID == 0)
					{
						flag = (byte)(0) != 0;
					}
					else
					{
						if (unitData != null && unitData.StoryID != 0)
						{
							<log>5__2 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(51388513));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("LogicId={0}, StoryId={1}"), (((ICultivationLogicStoryData)(logicData)).LogicID), (unitData.StoryID));
							ZoneCultivatePlotEndReq zoneCultivatePlotEndReq = new ZoneCultivatePlotEndReq();
							ZoneCultivateStoryResultInfoMsg zoneCultivateStoryResultInfoMsg = new ZoneCultivateStoryResultInfoMsg();
							((ZoneCultivateStoryResultInfoMsg)(zoneCultivateStoryResultInfoMsg)).InstanceId = (((ICultivationLogicStoryData)(logicData)).InstanceID);
							((ZoneCultivateStoryResultInfoMsg)(zoneCultivateStoryResultInfoMsg)).LogicId = (((ICultivationLogicStoryData)(logicData)).LogicID);
							((ZoneCultivateStoryResultInfoMsg)(zoneCultivateStoryResultInfoMsg)).StoryId = (unitData.StoryID);
							((RepeatedField<int>)(((ZoneCultivateStoryResultInfoMsg)(zoneCultivateStoryResultInfoMsg)).StoryCmdList)).Add((IEnumerable<int>)(unitData.CmdList ?? new List<int>()));
							((RepeatedField<int>)(((ZoneCultivateStoryResultInfoMsg)(zoneCultivateStoryResultInfoMsg)).SelectChoicesList)).Add((IEnumerable<int>)(unitData.SelectedDynamicChoice ?? new List<int>()));
							((ZoneCultivateStoryResultInfoMsg)(zoneCultivateStoryResultInfoMsg)).DiaryId = (unitData.DiaryID);
							((ZoneCultivateStoryResultInfoMsg)(zoneCultivateStoryResultInfoMsg)).EndType = (unitData.EndType);
							((ZoneCultivatePlotEndReq)(zoneCultivatePlotEndReq)).StoryInfo = (ZoneCultivateStoryResultInfoMsg)(zoneCultivateStoryResultInfoMsg);
							((ZoneCultivatePlotEndReq)(zoneCultivatePlotEndReq)).AutoCompleteSkipTwoStory = ((isAutoCompleteSkipTwoStory ? ((byte)1) : ((byte)0))) != 0;
							ZoneCultivatePlotEndReq zoneCultivatePlotEndReq2 = zoneCultivatePlotEndReq;
							awaiter = ((ETTask<NetworkResult<ZoneCultivatePlotEndResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivatePlotEndResp>(((uint)(51388513)), (IMsg)(zoneCultivatePlotEndReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivatePlotEndResp>>)(awaiter)).IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0268;
						}
						flag = (byte)(0) != 0;
					}
					goto end_IL_0007;
					IL_0268:
					NetworkResult<ZoneCultivatePlotEndResp> networkResult = ((ETTask<NetworkResult<ZoneCultivatePlotEndResp>>)(awaiter)).GetResult();
					if (!((NetworkResult<ZoneCultivatePlotEndResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
					{
						((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
						flag = (byte)(0) != 0;
					}
					else
					{
						ZoneCultivatePlotEndResp zoneCultivatePlotEndResp = ((NetworkResult<ZoneCultivatePlotEndResp>*)((nint)(&networkResult)))->Data;
						if (((zoneCultivatePlotEndResp != null) ? ((ZoneCultivatePlotEndResp)(zoneCultivatePlotEndResp)).UnlockRpIpidList : null) != null)
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							Evt_CultivationRPStroyEnd evt_CultivationRPStroyEnd = new Evt_CultivationRPStroyEnd
							{
								IPIDs = new List<int>(((ZoneCultivatePlotEndResp)(((NetworkResult<ZoneCultivatePlotEndResp>*)((nint)(&networkResult)))->Data)).UnlockRpIpidList)
							};
							TraceRt.ViewEnter((205786978));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CultivationRPStroyEnd));
							TraceRt.ViewExit();
						}
						ZoneCultivatePlotEndResp zoneCultivatePlotEndResp2 = ((NetworkResult<ZoneCultivatePlotEndResp>*)((nint)(&networkResult)))->Data;
						ZoneCultivatePlotStoryInfoMsg zoneCultivatePlotStoryInfoMsg = ((zoneCultivatePlotEndResp2 != null) ? ((ZoneCultivatePlotEndResp)(zoneCultivatePlotEndResp2)).CurrentLogic : null);
						if (zoneCultivatePlotStoryInfoMsg == null)
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						else
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneCultivatePlotEndResp)(((NetworkResult<ZoneCultivatePlotEndResp>*)((nint)(&networkResult)))->Data)).VideoKeyInfo), (string)("ZoneCsCultivatePlotEnd"));
							CultivationStoryComponent cultivationStoryComponent = ((CultivationNetworkComponent)(self)).StoryComp();
							System.Type type2 = logicData.GetType();
							((CultivationStoryComponent)(cultivationStoryComponent)).UpdateStoryLogicData((System.Type)(type2), (ZoneCultivatePlotStoryInfoMsg)(zoneCultivatePlotStoryInfoMsg));
							ZoneCultivatePlotEndResp zoneCultivatePlotEndResp3 = ((NetworkResult<ZoneCultivatePlotEndResp>*)((nint)(&networkResult)))->Data;
							object obj;
							if (zoneCultivatePlotEndResp3 == null)
							{
								obj = null;
							}
							else
							{
								ZoneCultivateChangeLogicMsg zoneCultivateChangeLogicMsg = ((ZoneCultivatePlotEndResp)(zoneCultivatePlotEndResp3)).OtherChangeLogic;
								obj = ((zoneCultivateChangeLogicMsg != null) ? ((ZoneCultivateChangeLogicMsg)(zoneCultivateChangeLogicMsg)).ChangeStageLogicList : null);
							}
							RepeatedField<ZoneCultivatePlotStoryInfoMsg> repeatedField = (RepeatedField<ZoneCultivatePlotStoryInfoMsg>)obj;
							if (repeatedField != null)
							{
								for (int i = 0; i < ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(repeatedField)).Count; i += 1)
								{
									ZoneCultivatePlotStoryInfoMsg zoneCultivatePlotStoryInfoMsg2 = ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(repeatedField))[(i)];
									if (zoneCultivatePlotStoryInfoMsg2 != null)
									{
										System.Type type3 = logicData.GetType();
										((CultivationStoryComponent)(((CultivationNetworkComponent)(self)).StoryComp())).UpdateStoryLogicData((System.Type)(type3), (ZoneCultivatePlotStoryInfoMsg)(zoneCultivatePlotStoryInfoMsg2));
									}
								}
							}
							StoryComponent storyComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<StoryComponent>();
							if (storyComponent != null)
							{
								ZoneCultivatePlotEndResp zoneCultivatePlotEndResp4 = ((NetworkResult<ZoneCultivatePlotEndResp>*)((nint)(&networkResult)))->Data;
								((StoryComponent)(storyComponent)).HandleAutoSkipTwoStoryList((ZoneCultivateChangeLogicMsg)((zoneCultivatePlotEndResp4 != null) ? ((ZoneCultivatePlotEndResp)(zoneCultivatePlotEndResp4)).OtherChangeLogic : null), (((ICultivationLogicStoryData)(logicData)).LogicID), (unitData.StoryID));
							}
							ZoneCultivatePlotEndResp zoneCultivatePlotEndResp5 = ((NetworkResult<ZoneCultivatePlotEndResp>*)((nint)(&networkResult)))->Data;
							bool flag2 = ((zoneCultivatePlotEndResp5 != null) ? ((ZoneCultivatePlotEndResp)(zoneCultivatePlotEndResp5)).HasForceNextStage : ((byte)(0) != 0));
							((CultivationStoryComponent)(cultivationStoryComponent)).UpdateInterruptFlag(((flag2 ? ((byte)1) : ((byte)0))) != 0);
							flag = (byte)(1) != 0;
						}
					}
					end_IL_0007:;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				<log>5__2 = default;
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
		private struct <RequestCultivateSaveChessCard>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ECultivateGiveUpSaveChessType giveUpType;

			public List<CultivateInheritResultData> inheritResult;

			public CultivationNetworkComponent self;

			private NetLogContext <log>5__2;

			private CultivationComponent <cultivationComp>5__3;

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
					List<ZoneCultivateSaveChessCardInfoMsg> list3 = default;
					int num2;
					if (num != 0)
					{
						num2 = 1;
						CultivateInheritResultData current = default;
						List<ZoneCultivateSaveChessCardDetailMsg> list = default;
						while (true)
						{
							switch (num2)
							{
							default:
								<log>5__2 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(51388532));
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("GiveUpType={0}"), (ECultivateGiveUpSaveChessType)((int)giveUpType));
								list3 = new List<ZoneCultivateSaveChessCardInfoMsg>();
								if (inheritResult != null)
								{
									goto IL_003e;
								}
								break;
							case 0:
							{
								List<CultivateInheritResultData>.Enumerator enumerator = inheritResult.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01fd:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_01de;
												}
												num2 = 0;
												while (true)
												{
													switch (num2)
													{
													case 1:
														goto IL_0102;
													}
													current = enumerator.Current;
													list = new List<ZoneCultivateSaveChessCardDetailMsg>();
													if (current.ChessResults == null)
													{
														break;
													}
													num2 = 1;
													continue;
													IL_0102:
													List<CultivationInheritChessResultData>.Enumerator enumerator2 = current.ChessResults.GetEnumerator();
													try
													{
														while (true)
														{
															IL_016b:
															num2 = 1;
															while (true)
															{
																switch (num2)
																{
																case 1:
																	if (enumerator2.MoveNext())
																	{
																		num2 = 0;
																		continue;
																	}
																	goto end_IL_0119;
																}
																CultivationInheritChessResultData current2 = enumerator2.Current;
																ZoneCultivateSaveChessCardDetailMsg zoneCultivateSaveChessCardDetailMsg = new ZoneCultivateSaveChessCardDetailMsg();
																((ZoneCultivateSaveChessCardDetailMsg)(zoneCultivateSaveChessCardDetailMsg)).ChessId = (current2.ChessID);
																((ZoneCultivateSaveChessCardDetailMsg)(zoneCultivateSaveChessCardDetailMsg)).Level = (current2.Level);
																ZoneCultivateSaveChessCardDetailMsg item = zoneCultivateSaveChessCardDetailMsg;
																list.Add(item);
																goto IL_016b;
																continue;
																end_IL_0119:
																break;
															}
															break;
														}
													}
													finally
													{
														num2 = 0;
														while (true)
														{
															switch (num2)
															{
															case 1:
																((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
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
													break;
												}
												num2 = 0;
												continue;
											}
											List<ZoneCultivateSaveChessCardInfoMsg> list2 = list3;
											ZoneCultivateSaveChessCardInfoMsg zoneCultivateSaveChessCardInfoMsg = new ZoneCultivateSaveChessCardInfoMsg();
											((ZoneCultivateSaveChessCardInfoMsg)(zoneCultivateSaveChessCardInfoMsg)).ChessBagId = (current.BagID);
											((RepeatedField<ZoneCultivateSaveChessCardDetailMsg>)(((ZoneCultivateSaveChessCardInfoMsg)(zoneCultivateSaveChessCardInfoMsg)).ChessDetailList)).Add((IEnumerable<ZoneCultivateSaveChessCardDetailMsg>)(list));
											list2.Add(zoneCultivateSaveChessCardInfoMsg);
											goto IL_01fd;
											continue;
											end_IL_01de:
											break;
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
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												goto IL_0284;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0284:
										num2 = 0;
									}
								}
								break;
							}
							}
							break;
							IL_003e:
							num2 = 0;
						}
						num2 = 3;
					}
					else
					{
						num2 = 1;
					}
					NetworkResult<ZoneCultivateSaveChessCardResp> networkResult = default;
					ETTask<NetworkResult<ZoneCultivateSaveChessCardResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						default:
						{
							<cultivationComp>5__3 = ((CultivationNetworkComponent)(self)).CultivationComp();
							ZoneCultivateSaveChessCardReq zoneCultivateSaveChessCardReq = new ZoneCultivateSaveChessCardReq();
							((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(((ZoneCultivateSaveChessCardReq)(zoneCultivateSaveChessCardReq)).InfoList)).Add((IEnumerable<ZoneCultivateSaveChessCardInfoMsg>)(list3));
							((ZoneCultivateSaveChessCardReq)(zoneCultivateSaveChessCardReq)).ScriptId = (((CultivationComponent)(<cultivationComp>5__3)).GetScriptID((((byte)(0))) != 0));
							((ZoneCultivateSaveChessCardReq)(zoneCultivateSaveChessCardReq)).GiveUpSource = ((int)giveUpType);
							ZoneCultivateSaveChessCardReq zoneCultivateSaveChessCardReq2 = zoneCultivateSaveChessCardReq;
							eTTask = ((ETTask<NetworkResult<ZoneCultivateSaveChessCardResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateSaveChessCardResp>(((uint)(51388532)), (IMsg)(zoneCultivateSaveChessCardReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateSaveChessCardResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0467;
						}
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateSaveChessCardResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneCultivateSaveChessCardResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0467;
						case 2:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateSaveChessCardResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateSaveChessCardResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 0 : 4);
							continue;
						case 4:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((CultivationComponent)(<cultivationComp>5__3)).ClearCultivationInheritSource();
								EventSystem eventSystem = Singleton<EventSystem>.Instance;
								Scene scene = ((Entity)(self)).ClientScene();
								TraceRt.ViewEnter((ExprUtility.Xor((-542512414), (-552787653))));
								((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
								TraceRt.ViewExit();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0467:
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
					<log>5__2 = default;
					<cultivationComp>5__3 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				<cultivationComp>5__3 = null;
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
		private struct <RequestCultivateScheduleWatchResult>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationNetworkComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num == 0) ? 5 : 4);
					NetworkResult<ZoneCultivateScheduleWatchInfoResp> networkResult = default;
					ZoneCultivateScheduleWatchInfoResp zoneCultivateScheduleWatchInfoResp = default;
					ETTask<NetworkResult<ZoneCultivateScheduleWatchInfoResp>> eTTask = default;
					ZoneCultivateScheduleWatchInfo zoneCultivateScheduleWatchInfo = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 12:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 9:
						{
							ZoneCultivateScheduleWatchInfoResp zoneCultivateScheduleWatchInfoResp2 = ((NetworkResult<ZoneCultivateScheduleWatchInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneCultivateScheduleWatchInfoResp2 == null)
							{
								zoneCultivateScheduleWatchInfoResp = zoneCultivateScheduleWatchInfoResp2;
								num2 = 7;
							}
							else
							{
								zoneCultivateScheduleWatchInfoResp = zoneCultivateScheduleWatchInfoResp2;
								num2 = 1;
							}
							continue;
						}
						case 1:
							obj2 = ((ZoneCultivateScheduleWatchInfoResp)(zoneCultivateScheduleWatchInfoResp)).ResultInfo;
							goto IL_02d6;
						case 2:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneCultivateScheduleWatchInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ca;
						case 11:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateScheduleWatchInfoResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateScheduleWatchInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 12 : 9);
							continue;
						case 10:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateScheduleWatchInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(51388421));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneCultivateScheduleWatchInfoReq zoneCultivateScheduleWatchInfoReq = new ZoneCultivateScheduleWatchInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneCultivateScheduleWatchInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateScheduleWatchInfoResp>(((uint)51388421), (IMsg)(zoneCultivateScheduleWatchInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateScheduleWatchInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_00ca;
						}
						case 7:
							obj2 = null;
							goto IL_02d6;
						case 8:
							num2 = ((((ZoneCultivateScheduleWatchInfo)(zoneCultivateScheduleWatchInfo)).CharacterList == null) ? 2 : 6);
							continue;
						case 3:
							zoneCultivateScheduleWatchInfo = (ZoneCultivateScheduleWatchInfo)obj;
							num2 = ((zoneCultivateScheduleWatchInfo == null) ? 0 : 8);
							continue;
						case 6:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((CultivationScheduleComponent)(((CultivationNetworkComponent)(self)).ScheduleComp())).SyncFromCultivateScheduleWatchResult((ZoneCultivateScheduleWatchInfo)(zoneCultivateScheduleWatchInfo));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00ca:
							num2 = 11;
							continue;
							IL_02d6:
							obj = obj2;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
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
		private struct <RequestCultivateScriptComplete>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int scriptID;

			public CultivationNetworkComponent self;

			private NetLogContext <log>5__2;

			private MemoryCardComponent <memoryComp>5__3;

			private CultivationComponent <cultivationComp>5__4;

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
					int num2 = ((num == 0) ? 28 : 27);
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq16 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq15 = default;
					NetworkResult<ZoneCultivatesScriptCompleteResp> networkResult = default;
					ZoneCultivatesScriptCompleteResp zoneCultivatesScriptCompleteResp2 = default;
					StagedMemoryCardInfo stagedMemoryCardInfo = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq10 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq11 = default;
					CharacterComponent characterComponent4 = default;
					ZoneCultivatesCycleSettleMsg zoneCultivatesCycleSettleMsg2 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq28 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq29 = default;
					object obj11 = default;
					object obj6 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq14 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq13 = default;
					ETTask<NetworkResult<ZoneCultivatesScriptCompleteResp>> eTTask = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq31 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq30 = default;
					object obj12 = default;
					object obj8 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq4 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq2 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq21 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq20 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq8 = default;
					ZoneCultivatesScriptCompleteMsg zoneCultivatesScriptCompleteMsg = default;
					object obj5 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq6 = default;
					ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq7 = default;
					int num3 = default;
					CharacterComponent characterComponent = default;
					object obj = default;
					while (true)
					{
						ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq22;
						ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq23;
						int num4;
						CharacterComponent characterComponent2;
						object obj3;
						ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq17;
						ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq18;
						object obj7;
						ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq26;
						ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq27;
						object obj10;
						ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq;
						ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq3;
						object obj2;
						ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq24;
						ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq25;
						object obj9;
						object obj4;
						switch (num2)
						{
						case 12:
							zoneCultivatesScriptCompleteReq22 = zoneCultivatesScriptCompleteReq16;
							zoneCultivatesScriptCompleteReq23 = zoneCultivatesScriptCompleteReq15;
							num4 = 0;
							goto IL_062a;
						case 11:
						{
							ZoneCultivatesScriptCompleteResp zoneCultivatesScriptCompleteResp = ((NetworkResult<ZoneCultivatesScriptCompleteResp>*)((nint)(&networkResult)))->Data;
							if (zoneCultivatesScriptCompleteResp == null)
							{
								zoneCultivatesScriptCompleteResp2 = zoneCultivatesScriptCompleteResp;
								num2 = 4;
							}
							else
							{
								zoneCultivatesScriptCompleteResp2 = zoneCultivatesScriptCompleteResp;
								num2 = 23;
							}
							continue;
						}
						case 1:
						{
							stagedMemoryCardInfo = ((MemoryCardComponent)(<memoryComp>5__3)).GetStagedMemoryCard();
							ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq9 = new ZoneCultivatesScriptCompleteReq();
							((ZoneCultivatesScriptCompleteReq)(zoneCultivatesScriptCompleteReq9)).ScriptId = (scriptID);
							if (stagedMemoryCardInfo == null)
							{
								zoneCultivatesScriptCompleteReq10 = zoneCultivatesScriptCompleteReq9;
								zoneCultivatesScriptCompleteReq11 = zoneCultivatesScriptCompleteReq9;
								num2 = 13;
							}
							else
							{
								zoneCultivatesScriptCompleteReq10 = zoneCultivatesScriptCompleteReq9;
								zoneCultivatesScriptCompleteReq11 = zoneCultivatesScriptCompleteReq9;
								num2 = 10;
							}
							continue;
						}
						case 31:
							characterComponent2 = characterComponent4;
							obj3 = ((ZoneCultivatesCycleSettleMsg)(zoneCultivatesCycleSettleMsg2)).CharacterList;
							goto IL_0686;
						case 10:
							zoneCultivatesScriptCompleteReq17 = zoneCultivatesScriptCompleteReq11;
							zoneCultivatesScriptCompleteReq18 = zoneCultivatesScriptCompleteReq10;
							obj7 = stagedMemoryCardInfo.FileName;
							goto IL_057e;
						case 29:
							zoneCultivatesScriptCompleteReq26 = zoneCultivatesScriptCompleteReq28;
							zoneCultivatesScriptCompleteReq27 = zoneCultivatesScriptCompleteReq29;
							obj10 = obj11;
							if (obj10 == null)
							{
								obj6 = obj10;
								zoneCultivatesScriptCompleteReq14 = zoneCultivatesScriptCompleteReq27;
								zoneCultivatesScriptCompleteReq13 = zoneCultivatesScriptCompleteReq26;
								num2 = 24;
								continue;
							}
							goto IL_05f8;
						case 21:
						{
							ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq12 = zoneCultivatesScriptCompleteReq13;
							((ZoneCultivatesScriptCompleteReq)(zoneCultivatesScriptCompleteReq14)).PictureMd5 = (string)(obj6);
							if (stagedMemoryCardInfo == null)
							{
								zoneCultivatesScriptCompleteReq15 = zoneCultivatesScriptCompleteReq12;
								zoneCultivatesScriptCompleteReq16 = zoneCultivatesScriptCompleteReq12;
								num2 = 12;
							}
							else
							{
								zoneCultivatesScriptCompleteReq15 = zoneCultivatesScriptCompleteReq12;
								zoneCultivatesScriptCompleteReq16 = zoneCultivatesScriptCompleteReq12;
								num2 = 20;
							}
							continue;
						}
						case 25:
							networkResult = ((ETTask<NetworkResult<ZoneCultivatesScriptCompleteResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCultivatesScriptCompleteResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 11 : 18);
							continue;
						case 8:
							zoneCultivatesScriptCompleteReq = zoneCultivatesScriptCompleteReq31;
							zoneCultivatesScriptCompleteReq3 = zoneCultivatesScriptCompleteReq30;
							obj2 = obj12;
							if (obj2 == null)
							{
								obj8 = obj2;
								zoneCultivatesScriptCompleteReq4 = zoneCultivatesScriptCompleteReq3;
								zoneCultivatesScriptCompleteReq2 = zoneCultivatesScriptCompleteReq;
								num2 = 16;
								continue;
							}
							goto IL_05a2;
						case 9:
							zoneCultivatesScriptCompleteReq24 = zoneCultivatesScriptCompleteReq21;
							zoneCultivatesScriptCompleteReq25 = zoneCultivatesScriptCompleteReq20;
							obj9 = null;
							goto IL_05d4;
						case 6:
							characterComponent2 = characterComponent4;
							obj3 = null;
							goto IL_0686;
						case 23:
							obj4 = ((ZoneCultivatesScriptCompleteResp)(zoneCultivatesScriptCompleteResp2)).CompleteInfo;
							goto IL_0658;
						case 5:
						{
							ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq32 = new ZoneCultivatesScriptCompleteReq();
							((ZoneCultivatesScriptCompleteReq)(zoneCultivatesScriptCompleteReq32)).ScriptId = (scriptID);
							zoneCultivatesScriptCompleteReq8 = zoneCultivatesScriptCompleteReq32;
							goto IL_04a6;
						}
						case 28:
							eTTask = (ETTask<NetworkResult<ZoneCultivatesScriptCompleteResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0475;
						case 15:
							<log>5__2 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(51388531));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("ScriptId={0}"), (scriptID));
							<memoryComp>5__3 = ((Entity)(self)).MemoryCardComp();
							<cultivationComp>5__4 = ((CultivationNetworkComponent)(self)).CultivationComp();
							num2 = (CultivationUtil.IsCycleScriptType((cfg.Cultivation.EScriptType)((int)((CultivationComponent)(<cultivationComp>5__4)).GetScriptType())) ? 1 : 5);
							continue;
						case 14:
							eTTask = ((ETTask<NetworkResult<ZoneCultivatesScriptCompleteResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivatesScriptCompleteResp>(((uint)51388531), (IMsg)(zoneCultivatesScriptCompleteReq8), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivatesScriptCompleteResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0475;
						case 20:
							zoneCultivatesScriptCompleteReq22 = zoneCultivatesScriptCompleteReq16;
							zoneCultivatesScriptCompleteReq23 = zoneCultivatesScriptCompleteReq15;
							num4 = stagedMemoryCardInfo.FileSize;
							goto IL_062a;
						case 2:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							((MemoryCardComponent)(<memoryComp>5__3)).ClearTempMemoryCard();
							((CultivationComponent)(<cultivationComp>5__4)).SyncFromCultivateScriptComplete((ZoneCultivatesScriptCompleteMsg)(zoneCultivatesScriptCompleteMsg));
							((CultivationComponent)(<cultivationComp>5__4)).ClearRunningScriptCache();
							((CultivationSettlementComponent)(((CultivationComponent)(<cultivationComp>5__4)).SettlementComp())).SyncFromCultivateScriptComplete((ZoneCultivatesScriptCompleteMsg)(zoneCultivatesScriptCompleteMsg));
							CharacterComponent characterComponent3 = ((Entity)(self)).CharacterComp();
							ZoneCultivatesCycleSettleMsg zoneCultivatesCycleSettleMsg = ((ZoneCultivatesScriptCompleteMsg)(zoneCultivatesScriptCompleteMsg)).CycleSettleInfo;
							if (zoneCultivatesCycleSettleMsg == null)
							{
								zoneCultivatesCycleSettleMsg2 = zoneCultivatesCycleSettleMsg;
								characterComponent4 = characterComponent3;
								num2 = 6;
							}
							else
							{
								zoneCultivatesCycleSettleMsg2 = zoneCultivatesCycleSettleMsg;
								characterComponent4 = characterComponent3;
								num2 = 31;
							}
							continue;
						}
						case 24:
							zoneCultivatesScriptCompleteReq26 = zoneCultivatesScriptCompleteReq13;
							zoneCultivatesScriptCompleteReq27 = zoneCultivatesScriptCompleteReq14;
							obj10 = string.Empty;
							goto IL_05f8;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivatesScriptCompleteResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							zoneCultivatesScriptCompleteReq24 = zoneCultivatesScriptCompleteReq21;
							zoneCultivatesScriptCompleteReq25 = zoneCultivatesScriptCompleteReq20;
							obj9 = stagedMemoryCardInfo.Md5;
							goto IL_05d4;
						case 22:
						{
							ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq19 = zoneCultivatesScriptCompleteReq2;
							((ZoneCultivatesScriptCompleteReq)(zoneCultivatesScriptCompleteReq4)).PictureUrl = (string)(obj8);
							if (stagedMemoryCardInfo == null)
							{
								zoneCultivatesScriptCompleteReq20 = zoneCultivatesScriptCompleteReq19;
								zoneCultivatesScriptCompleteReq21 = zoneCultivatesScriptCompleteReq19;
								num2 = 9;
							}
							else
							{
								zoneCultivatesScriptCompleteReq20 = zoneCultivatesScriptCompleteReq19;
								zoneCultivatesScriptCompleteReq21 = zoneCultivatesScriptCompleteReq19;
								num2 = 0;
							}
							continue;
						}
						case 13:
							zoneCultivatesScriptCompleteReq17 = zoneCultivatesScriptCompleteReq11;
							zoneCultivatesScriptCompleteReq18 = zoneCultivatesScriptCompleteReq10;
							obj7 = null;
							goto IL_057e;
						case 17:
							zoneCultivatesScriptCompleteMsg = (ZoneCultivatesScriptCompleteMsg)obj5;
							num2 = ((zoneCultivatesScriptCompleteMsg == null) ? 30 : 2);
							continue;
						case 7:
						{
							ZoneCultivatesScriptCompleteReq zoneCultivatesScriptCompleteReq5 = zoneCultivatesScriptCompleteReq6;
							((ZoneCultivatesScriptCompleteReq)(zoneCultivatesScriptCompleteReq7)).PictureFileSize = (num3);
							zoneCultivatesScriptCompleteReq8 = zoneCultivatesScriptCompleteReq5;
							goto IL_04a6;
						}
						case 18:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 4:
							obj4 = null;
							goto IL_0658;
						default:
							num2 = ((scriptID == 0) ? 19 : 15);
							continue;
						case 16:
							zoneCultivatesScriptCompleteReq = zoneCultivatesScriptCompleteReq2;
							zoneCultivatesScriptCompleteReq3 = zoneCultivatesScriptCompleteReq4;
							obj2 = string.Empty;
							goto IL_05a2;
						case 30:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 19:
							flag = (byte)(0) != 0;
							break;
						case 26:
							{
								((CharacterComponent)(characterComponent)).SyncFromCultivateScriptComplete((RepeatedField<CellBoxCharacterUpdateInfoMsg>)(obj));
								((StoryVariableComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<StoryVariableComponent>())).ResetLocalVariable();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0686:
							obj = obj3;
							characterComponent = characterComponent2;
							num2 = 26;
							continue;
							IL_062a:
							num3 = num4;
							zoneCultivatesScriptCompleteReq7 = zoneCultivatesScriptCompleteReq23;
							zoneCultivatesScriptCompleteReq6 = zoneCultivatesScriptCompleteReq22;
							num2 = 7;
							continue;
							IL_05f8:
							obj6 = obj10;
							zoneCultivatesScriptCompleteReq14 = zoneCultivatesScriptCompleteReq27;
							zoneCultivatesScriptCompleteReq13 = zoneCultivatesScriptCompleteReq26;
							num2 = 21;
							continue;
							IL_057e:
							obj12 = obj7;
							zoneCultivatesScriptCompleteReq30 = zoneCultivatesScriptCompleteReq18;
							zoneCultivatesScriptCompleteReq31 = zoneCultivatesScriptCompleteReq17;
							num2 = 8;
							continue;
							IL_0475:
							num2 = 25;
							continue;
							IL_04a6:
							num2 = 14;
							continue;
							IL_0658:
							obj5 = obj4;
							num2 = 17;
							continue;
							IL_05d4:
							obj11 = obj9;
							zoneCultivatesScriptCompleteReq29 = zoneCultivatesScriptCompleteReq25;
							zoneCultivatesScriptCompleteReq28 = zoneCultivatesScriptCompleteReq24;
							num2 = 29;
							continue;
							IL_05a2:
							obj8 = obj2;
							zoneCultivatesScriptCompleteReq4 = zoneCultivatesScriptCompleteReq3;
							zoneCultivatesScriptCompleteReq2 = zoneCultivatesScriptCompleteReq;
							num2 = 22;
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
					<log>5__2 = default;
					<memoryComp>5__3 = null;
					<cultivationComp>5__4 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				<memoryComp>5__3 = null;
				<cultivationComp>5__4 = null;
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
		private struct <RequestCultivateScriptForfeit>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int scriptID;

			public ECultivateScriptForfeitType forfeitType;

			public CultivationNetworkComponent self;

			private NetLogContext <log>5__2;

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
					NetworkResult<ZoneCultivateScriptForfeitResp> networkResult = default;
					ETTask<NetworkResult<ZoneCultivateScriptForfeitResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 5:
						{
							<log>5__2 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(51388533));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("ScriptId={0}, ForfeitType={1}"), (scriptID), (ECultivateScriptForfeitType)((int)forfeitType));
							ZoneCultivateScriptForfeitReq zoneCultivateScriptForfeitReq = new ZoneCultivateScriptForfeitReq();
							((ZoneCultivateScriptForfeitReq)(zoneCultivateScriptForfeitReq)).ScriptId = (scriptID);
							((ZoneCultivateScriptForfeitReq)(zoneCultivateScriptForfeitReq)).GiveUpSource = ((int)forfeitType);
							ZoneCultivateScriptForfeitReq zoneCultivateScriptForfeitReq2 = zoneCultivateScriptForfeitReq;
							eTTask = ((ETTask<NetworkResult<ZoneCultivateScriptForfeitResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateScriptForfeitResp>(((uint)(51388533)), (IMsg)(zoneCultivateScriptForfeitReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateScriptForfeitResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_019d;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateScriptForfeitResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneCultivateScriptForfeitResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019d;
						default:
							num2 = ((scriptID != 0) ? 5 : 1);
							continue;
						case 6:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateScriptForfeitResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateScriptForfeitResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 4 : 7);
							continue;
						case 7:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								CultivationComponent cultivationComponent = ((CultivationNetworkComponent)(self)).CultivationComp();
								((CultivationComponent)(cultivationComponent)).SyncFromCultivateScriptForfeit((ZoneCultivateScriptForfeitResp)(((NetworkResult<ZoneCultivateScriptForfeitResp>*)((nint)(&networkResult)))->Data));
								((CultivationComponent)(cultivationComponent)).ClearRunningScriptCache();
								((DungeonComponent)(((Entity)(self)).DungeonComp())).Clear((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								((StoryVariableComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<StoryVariableComponent>())).ResetLocalVariable();
								flag = (byte)(1) != 0;
								break;
							}
							IL_019d:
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
					<>1__state = -2;
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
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
		private struct <RequestCultivateSetNightHealingCharacter>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public cfg.ip_character.IPCharacterEnum nightHealingCharacter;

			public CultivationNetworkComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num == 0) ? 3 : 1);
					NetworkResult<ZoneCultivateSetNightHealthResp> networkResult = default;
					ETTask<NetworkResult<ZoneCultivateSetNightHealthResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateSetNightHealthResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneCultivateSetNightHealthResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01fa;
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateSetNightHealthResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateSetNightHealthResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 0 : 5);
							continue;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(ExprUtility.Add((640806460), (-589417913))));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("NightHealingCharacter={0}"), (cfg.ip_character.IPCharacterEnum)((int)nightHealingCharacter));
							ZoneCultivateSetNightHealthReq zoneCultivateSetNightHealthReq = new ZoneCultivateSetNightHealthReq();
							((ZoneCultivateSetNightHealthReq)(zoneCultivateSetNightHealthReq)).IpId = ((int)nightHealingCharacter);
							ZoneCultivateSetNightHealthReq zoneCultivateSetNightHealthReq2 = zoneCultivateSetNightHealthReq;
							eTTask = ((ETTask<NetworkResult<ZoneCultivateSetNightHealthResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateSetNightHealthResp>(((uint)ExprUtility.Add((640806460), (-589417913))), (IMsg)(zoneCultivateSetNightHealthReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateSetNightHealthResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01fa;
						}
						case 5:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								flag = (byte)(1) != 0;
								break;
							}
							IL_01fa:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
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
		private struct <RequestCultivateStoryAchievementComplete>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int nodeId;

			public int instanceID;

			public int logicId;

			public int storyId;

			public CultivationNetworkComponent self;

			private PooledObject<List<int>> <__choices>5__2;

			private NetLogContext <log>5__3;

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
					List<int> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__choices>5__2 = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 4);
						ETTask<NetworkResult<ZoneCultivateStoryAchievementCompleteResp>> eTTask = default;
						NetworkResult<ZoneCultivateStoryAchievementCompleteResp> networkResult = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								eTTask = (ETTask<NetworkResult<ZoneCultivateStoryAchievementCompleteResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00c7;
							default:
							{
								list.Add(nodeId);
								<log>5__3 = NetLogContext.For((string)("Cultivation"), (ZoneClientCmd)(ExprUtility.Multiply((-167500121), (151768316))));
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->RequestStart((string)("InstanceId={0}, LogicId={1}, StoryId={2}"), (instanceID), (logicId), (storyId));
								ZoneCultivateStoryAchievementCompleteReq zoneCultivateStoryAchievementCompleteReq = new ZoneCultivateStoryAchievementCompleteReq();
								ZoneCultivateStoryResultInfoMsg zoneCultivateStoryResultInfoMsg = new ZoneCultivateStoryResultInfoMsg();
								((ZoneCultivateStoryResultInfoMsg)(zoneCultivateStoryResultInfoMsg)).InstanceId = (instanceID);
								((ZoneCultivateStoryResultInfoMsg)(zoneCultivateStoryResultInfoMsg)).LogicId = (logicId);
								((ZoneCultivateStoryResultInfoMsg)(zoneCultivateStoryResultInfoMsg)).StoryId = (storyId);
								((RepeatedField<int>)(((ZoneCultivateStoryResultInfoMsg)(zoneCultivateStoryResultInfoMsg)).StoryCmdList)).Add((IEnumerable<int>)(list));
								((ZoneCultivateStoryAchievementCompleteReq)(zoneCultivateStoryAchievementCompleteReq)).StoryInfo = (ZoneCultivateStoryResultInfoMsg)(zoneCultivateStoryResultInfoMsg);
								ZoneCultivateStoryAchievementCompleteReq zoneCultivateStoryAchievementCompleteReq2 = zoneCultivateStoryAchievementCompleteReq;
								eTTask = ((ETTask<NetworkResult<ZoneCultivateStoryAchievementCompleteResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateStoryAchievementCompleteResp>(((uint)ExprUtility.Multiply((-167500121), (151768316))), (IMsg)(zoneCultivateStoryAchievementCompleteReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneCultivateStoryAchievementCompleteResp>>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_00c7;
							}
							case 0:
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveFailed((networkResult));
								flag = (byte)(0) != 0;
								break;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateStoryAchievementCompleteResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
								networkResult = ((ETTask<NetworkResult<ZoneCultivateStoryAchievementCompleteResp>>)(eTTask)).GetResult();
								num2 = ((!((NetworkResult<ZoneCultivateStoryAchievementCompleteResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 0 : 5);
								continue;
							case 5:
								{
									((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveSuccess();
									flag = (byte)(1) != 0;
									break;
								}
								IL_00c7:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)<__choices>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__choices>5__2 = default;
					<log>5__3 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__choices>5__2 = default;
				<log>5__3 = default;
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
		private static void Reset(this CultivationNetworkComponent self)
		{
		}

		[AsyncStateMachine(typeof(<RequestCultivateInfo>d__1))]
		public unsafe static ETTask<bool> RequestCultivateInfo(this CultivationNetworkComponent self)
		{
			<RequestCultivateInfo>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateInfo>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateChangeNextStage>d__2))]
		internal unsafe static ETTask<bool> RequestCultivateChangeNextStage(this CultivationNetworkComponent self, bool isBattleGiveUp = false, bool isDomainActive = true, bool isAutoCompleteSkipTwoStory = false)
		{
			<RequestCultivateChangeNextStage>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.isBattleGiveUp = isBattleGiveUp;
			obj.isAutoCompleteSkipTwoStory = isAutoCompleteSkipTwoStory;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateChangeNextStage>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateArrange>d__3))]
		public unsafe static ETTask<bool> RequestCultivateArrange(this CultivationNetworkComponent self, bool silently)
		{
			<RequestCultivateArrange>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.silently = silently;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateArrange>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateArrange>d__4))]
		public unsafe static ETTask<bool> RequestCultivateArrange(this CultivationNetworkComponent self, IEnumerable<CultivationCharacterData> characters, bool silently)
		{
			<RequestCultivateArrange>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.characters = characters;
			obj.silently = silently;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateArrange>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static void NotifyScheduleConfirmed(this CultivationNetworkComponent self, HashSet<int> confirmedCharacters, bool silently)
		{
			if (confirmedCharacters == null)
			{
				return;
			}
			switch (0)
			{
			}
			CultivationScriptComponent cultivationScriptComponent = ((CultivationNetworkComponent)(self)).ScriptComp();
			HashSet<int>.Enumerator enumerator = confirmedCharacters.GetEnumerator();
			try
			{
				CultivationCharacterData cultivationCharacterData = default;
				while (true)
				{
					IL_0085:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
							{
								goto end_IL_0041;
							}
							num = 1;
							continue;
						case 2:
							((CultivationCharacterData)(cultivationCharacterData)).CacheServerRecord();
							break;
						default:
						{
							int num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
							cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)(num2));
							if (cultivationCharacterData == null)
							{
								break;
							}
							if (!silently)
							{
								num = 3;
								continue;
							}
							goto IL_00af;
						}
						case 3:
							{
								cultivationCharacterData.IsScheduleConfirmed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								goto IL_00af;
							}
							IL_00af:
							num = 2;
							continue;
						}
						goto IL_0085;
						continue;
						end_IL_0041:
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
			if (!silently)
			{
				switch (0)
				{
				}
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((default));
			}
		}

		[AsyncStateMachine(typeof(<RequestCultivateScheduleWatchResult>d__6))]
		public unsafe static ETTask<bool> RequestCultivateScheduleWatchResult(this CultivationNetworkComponent self)
		{
			<RequestCultivateScheduleWatchResult>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateScheduleWatchResult>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateDaySettleResult>d__7))]
		public unsafe static ETTask<bool> RequestCultivateDaySettleResult(this CultivationNetworkComponent self)
		{
			<RequestCultivateDaySettleResult>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateDaySettleResult>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateSetNightHealingCharacter>d__8))]
		public unsafe static ETTask<bool> RequestCultivateSetNightHealingCharacter(this CultivationNetworkComponent self, cfg.ip_character.IPCharacterEnum nightHealingCharacter)
		{
			<RequestCultivateSetNightHealingCharacter>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.nightHealingCharacter = nightHealingCharacter;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateSetNightHealingCharacter>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateNightHealingResult>d__9))]
		public unsafe static ETTask<bool> RequestCultivateNightHealingResult(this CultivationNetworkComponent self)
		{
			<RequestCultivateNightHealingResult>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateNightHealingResult>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateNightMeetingResult>d__10))]
		public unsafe static ETTask<bool> RequestCultivateNightMeetingResult(this CultivationNetworkComponent self)
		{
			<RequestCultivateNightMeetingResult>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateNightMeetingResult>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateInfoBoard>d__11))]
		public unsafe static ETTask<bool> RequestCultivateInfoBoard(this CultivationNetworkComponent self)
		{
			<RequestCultivateInfoBoard>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateInfoBoard>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateExpandLogic>d__12<>))]
		public unsafe static ETTask<bool> RequestCultivateExpandLogic<T>(this CultivationNetworkComponent self, T logicData, bool isAutoCompleteSkipTwoStory) where T : class, ICultivationLogicStoryData
		{
			<RequestCultivateExpandLogic>d__12<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.self = self;
			stateMachine.logicData = logicData;
			stateMachine.isAutoCompleteSkipTwoStory = isAutoCompleteSkipTwoStory;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivatePlotEnd>d__13<>))]
		public unsafe static ETTask<bool> RequestCultivatePlotEnd<T>(this CultivationNetworkComponent self, T logicData, CultivationUnitStoryData unitData, bool isAutoCompleteSkipTwoStory) where T : class, ICultivationLogicStoryData
		{
			<RequestCultivatePlotEnd>d__13<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.self = self;
			stateMachine.logicData = logicData;
			stateMachine.unitData = unitData;
			stateMachine.isAutoCompleteSkipTwoStory = isAutoCompleteSkipTwoStory;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateStoryAchievementComplete>d__14))]
		public unsafe static ETTask<bool> RequestCultivateStoryAchievementComplete(this CultivationNetworkComponent self, int instanceID, int logicId, int storyId, int nodeId)
		{
			<RequestCultivateStoryAchievementComplete>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.instanceID = instanceID;
			obj.logicId = logicId;
			obj.storyId = storyId;
			obj.nodeId = nodeId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateStoryAchievementComplete>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateScriptComplete>d__15))]
		public unsafe static ETTask<bool> RequestCultivateScriptComplete(this CultivationNetworkComponent self, int scriptID)
		{
			<RequestCultivateScriptComplete>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateScriptComplete>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateMakeupPhysical>d__16))]
		public unsafe static ETTask<bool> RequestCultivateMakeupPhysical(this CultivationNetworkComponent self)
		{
			<RequestCultivateMakeupPhysical>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateMakeupPhysical>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateScriptForfeit>d__17))]
		public unsafe static ETTask<bool> RequestCultivateScriptForfeit(this CultivationNetworkComponent self, int scriptID, ECultivateScriptForfeitType forfeitType)
		{
			<RequestCultivateScriptForfeit>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.forfeitType = forfeitType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateScriptForfeit>d__17*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateSaveChessCard>d__18))]
		public unsafe static ETTask<bool> RequestCultivateSaveChessCard(this CultivationNetworkComponent self, List<CultivateInheritResultData> inheritResult, ECultivateGiveUpSaveChessType giveUpType = ECultivateGiveUpSaveChessType.Invalid)
		{
			<RequestCultivateSaveChessCard>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.inheritResult = inheritResult;
			obj.giveUpType = giveUpType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateSaveChessCard>d__18*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateCellBoxCalTask>d__19))]
		public unsafe static ETTask<bool> RequestCultivateCellBoxCalTask(this CultivationNetworkComponent self)
		{
			<RequestCultivateCellBoxCalTask>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationNetworkComponentSystem.<RequestCultivateCellBoxCalTask>d__19*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
