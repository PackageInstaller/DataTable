namespace VGame.Function
{
	[FriendOf(typeof(PlotRecapComponent))]
	public static class PlotRecapComponentSystem
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<CultivationCycleScriptDetailData> <>9__27_0;

			public static Comparison<CultivationStoryScriptDetailData> <>9__27_1;

			public static Func<int, int> <>9__28_0;

			internal int <SyncFromCultivateScriptInfo>b__27_0(CultivationCycleScriptDetailData lhs, CultivationCycleScriptDetailData rhs)
			{
				return ((CultivationCycleScriptDetailData)(lhs)).ShowOrder.CompareTo(((CultivationCycleScriptDetailData)(rhs)).ShowOrder);
			}

			internal int <SyncFromCultivateScriptInfo>b__27_1(CultivationStoryScriptDetailData lhs, CultivationStoryScriptDetailData rhs)
			{
				return ((CultivationStoryScriptDetailData)(lhs)).ShowOrder.CompareTo(((CultivationStoryScriptDetailData)(rhs)).ShowOrder);
			}

			internal int <GetCultivationCycleScriptDetailDataFromServer>b__28_0(int x)
			{
				return x;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureScriptDataAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 5);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (self.CycleScripts != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0087;
						case 1:
							eTTask = ((ETTask<bool>)(((PlotRecapComponent)(self)).RequestCultivateScriptInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00e6;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e6;
						case 0:
							if (self.StoryScripts != null)
							{
								break;
							}
							goto IL_0087;
						case 3:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0087:
							num2 = 1;
							continue;
							IL_00e6:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureUnlockedStoryIdsAsync>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<HashSet<int>> <>t__builder;

			public int storyTreeId;

			public PlotRecapComponent self;

			private HashSet<int> <set>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				HashSet<int> hashSet;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					PlotRecapComponent plotRecapComponent = default;
					ETTask<ZoneStoryArchivePlotProgressResp> eTTask = default;
					DormitoryComponent dormitoryComponent = default;
					ZoneStoryArchivePlotProgressResp zoneStoryArchivePlotProgressResp = default;
					HashSet<int> value = default;
					ZoneStoryArchiveStoryIDStatus current = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((storyTreeId <= 0) ? 6 : 10);
							continue;
						case 8:
							Log.Warning((string)("[PlotRecap] Dormitory 组件为空，按空集处理"));
							hashSet = <set>5__2;
							break;
						case 4:
							plotRecapComponent.UnlockedStoryIdsCache = new Dictionary<int, HashSet<int>>();
							goto IL_0280;
						case 14:
							eTTask = ((ETTask<ZoneStoryArchivePlotProgressResp>)(((DormitoryComponent)(dormitoryComponent)).RequestStoryArchivePlotProgress((2), (storyTreeId), (0)))).GetAwaiter();
							if (!((ETTask<ZoneStoryArchivePlotProgressResp>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01f4;
						case 11:
							if (((ZoneStoryArchivePlotProgressResp)(zoneStoryArchivePlotProgressResp)).Info == null)
							{
								goto IL_020c;
							}
							num2 = 5;
							continue;
						case 7:
							Log.Warning((string)(ZString.Format((string)("[PlotRecap] 剧情进度查询失败，按空集处理: id={0}"), (storyTreeId))));
							hashSet = <set>5__2;
							break;
						case 9:
							<set>5__2 = new HashSet<int>();
							dormitoryComponent = ((Entity)(((Entity)(self)).ClientScene())).DormitoryComp();
							num2 = ((dormitoryComponent == null) ? 8 : 14);
							continue;
						case 13:
							zoneStoryArchivePlotProgressResp = ((ETTask<ZoneStoryArchivePlotProgressResp>)(eTTask)).GetResult();
							if (zoneStoryArchivePlotProgressResp != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_020c;
						case 3:
							hashSet = value;
							break;
						case 6:
							Log.LogError((string)("[PlotRecap] 剧情树id非法，无法获取已解锁集合: id={0}"), (storyTreeId));
							hashSet = new HashSet<int>();
							break;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<HashSet<int>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneStoryArchivePlotProgressResp>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask<ZoneStoryArchivePlotProgressResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f4;
						case 12:
							num2 = (self.UnlockedStoryIdsCache.TryGetValue(storyTreeId, out value) ? 3 : 9);
							continue;
						case 10:
							plotRecapComponent = self;
							if (plotRecapComponent.UnlockedStoryIdsCache == null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0280;
						case 5:
							{
								IEnumerator<ZoneStoryArchiveStoryIDStatus> enumerator = ((ZoneStoryArchiveModuleInfo)(((ZoneStoryArchivePlotProgressResp)(zoneStoryArchivePlotProgressResp)).Info)).StoryIdStatusList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_033c:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_031c;
												}
												num2 = 0;
												continue;
											default:
												current = enumerator.Current;
												if (((ZoneStoryArchiveStoryIDStatus)(current)).Status)
												{
													num2 = 2;
													continue;
												}
												break;
											case 2:
												((HashSet<int>)(<set>5__2)).Add((((ZoneStoryArchiveStoryIDStatus)(current)).StoryId));
												break;
											}
											goto IL_033c;
											continue;
											end_IL_031c:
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
								switch (0)
								{
								default:
									self.UnlockedStoryIdsCache[storyTreeId] = <set>5__2;
									hashSet = <set>5__2;
									break;
								}
								break;
							}
							IL_020c:
							num2 = 7;
							continue;
							IL_01f4:
							num2 = 13;
							continue;
							IL_0280:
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
					<>1__state = -2;
					<set>5__2 = null;
					((ETAsyncTaskMethodBuilder<HashSet<int>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<set>5__2 = null;
				((ETAsyncTaskMethodBuilder<HashSet<int>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((HashSet<int>)(hashSet));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<HashSet<int>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetStoryTreeAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<StoryTreeGraph> <>t__builder;

			public int storyTreeId;

			public PlotRecapComponent self;

			private string <path>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryTreeGraph storyTreeGraph;
				try
				{
					if (num == 0)
					{
						goto IL_0111;
					}
					int num2 = 2;
					PlotRecapComponent plotRecapComponent = default;
					StoryTreeGraph value = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((storyTreeId > ExprUtility.Multiply((-1691519837), (0))) ? 4 : 3);
							continue;
						case 5:
							plotRecapComponent.StoryTreeCache = new Dictionary<int, StoryTreeGraph>();
							goto IL_007d;
						case 0:
							if (self.StoryTreeCache.TryGetValue(storyTreeId, out value))
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							storyTreeGraph = value;
							goto end_IL_002d;
						case 4:
							plotRecapComponent = self;
							if (plotRecapComponent.StoryTreeCache == null)
							{
								num2 = 5;
								continue;
							}
							goto IL_007d;
						case 3:
							{
								Log.LogError((string)("[PlotRecap] 剧情树id非法，无法获取: id={0}"), (storyTreeId));
								storyTreeGraph = null;
								goto end_IL_002d;
							}
							IL_007d:
							num2 = 0;
							continue;
						}
						goto IL_0111;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_0111:
					StoryTreeGraph storyTreeGraph3 = default;
					try
					{
						num2 = ((num != 0) ? 1 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0243;
							default:
							{
								<path>5__2 = PathUtil.GetStoryTreePath((storyTreeId));
								ALoader aLoader = ((LoaderComponent)(Singleton<LoaderComponent>.Instance)).Get((string)("PlotRecapComponent"), (((byte)(1))) != 0, (((byte)(0))) != 0);
								((ALoader)(aLoader)).AddLoadTask((string)(<path>5__2));
								eTTask = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_0243;
							}
							case 5:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<StoryTreeGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
								Log.LogError((string)("[PlotRecap] 剧情树载入失败: id={0}, path={1}"), (storyTreeId), (string)(<path>5__2));
								storyTreeGraph = null;
								goto end_IL_0024;
							case 4:
							{
								((ETTask)(eTTask)).GetResult();
								string text = <path>5__2;
								TraceRt.ViewEnter((297473813));
								StoryTreeGraph storyTreeGraph2 = GraphFactory.CreateGraph<StoryTreeGraph>((string)(text));
								TraceRt.ViewExit();
								storyTreeGraph3 = storyTreeGraph2;
								num2 = ((storyTreeGraph3 == null) ? 3 : 0);
								continue;
							}
							case 0:
								{
									<path>5__2 = null;
									break;
								}
								IL_0243:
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
						default:
							Log.Error((Exception)(ex));
							storyTreeGraph = null;
							break;
						}
						goto end_IL_0024;
					}
					switch (0)
					{
					default:
						self.StoryTreeCache[storyTreeId] = storyTreeGraph3;
						storyTreeGraph = storyTreeGraph3;
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<StoryTreeGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<StoryTreeGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((StoryTreeGraph)(storyTreeGraph));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<StoryTreeGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateScriptInfo>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PlotRecapComponent self;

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
					int num2 = ((num == 0) ? 8 : 11);
					NetworkResult<ZoneCultivateScriptInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneCultivateScriptInfoResp>> eTTask = default;
					ZoneCultivateScriptInfoResp zoneCultivateScriptInfoResp2 = default;
					ZoneCultivateScriptInfoMsg zoneCultivateScriptInfoMsg2 = default;
					RepeatedField<ZoneCultivateScriptPreviewMsg> repeatedField = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 10:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 9:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateScriptInfoResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateScriptInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 10 : 7);
							continue;
						case 3:
						{
							ZoneCultivateScriptInfoMsg zoneCultivateScriptInfoMsg = ((ZoneCultivateScriptInfoResp)(zoneCultivateScriptInfoResp2)).Info;
							if (zoneCultivateScriptInfoMsg == null)
							{
								zoneCultivateScriptInfoMsg2 = zoneCultivateScriptInfoMsg;
								num2 = 6;
							}
							else
							{
								zoneCultivateScriptInfoMsg2 = zoneCultivateScriptInfoMsg;
								num2 = 0;
							}
							continue;
						}
						case 6:
							obj = null;
							goto IL_02c3;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateScriptInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 12:
							repeatedField = (RepeatedField<ZoneCultivateScriptPreviewMsg>)obj2;
							num2 = ((repeatedField != null) ? 5 : 4);
							continue;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 0:
							obj = ((ZoneCultivateScriptInfoMsg)(zoneCultivateScriptInfoMsg2)).ScriptPreviewList;
							goto IL_02c3;
						case 2:
							obj = null;
							goto IL_02c3;
						case 7:
						{
							ZoneCultivateScriptInfoResp zoneCultivateScriptInfoResp = ((NetworkResult<ZoneCultivateScriptInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneCultivateScriptInfoResp == null)
							{
								zoneCultivateScriptInfoResp2 = zoneCultivateScriptInfoResp;
								num2 = 2;
							}
							else
							{
								zoneCultivateScriptInfoResp2 = zoneCultivateScriptInfoResp;
								num2 = 3;
							}
							continue;
						}
						case 8:
							eTTask = (ETTask<NetworkResult<ZoneCultivateScriptInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015d;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("PlotRecap"), (ZoneClientCmd)(51388529));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneCultivateScriptInfoReq zoneCultivateScriptInfoReq = new ZoneCultivateScriptInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneCultivateScriptInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateScriptInfoResp>(((uint)51388529), (IMsg)(zoneCultivateScriptInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateScriptInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_015d;
						}
						case 5:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								PlotRecapComponentSystem.SyncFromCultivateScriptInfo((PlotRecapComponent)(self), (IReadOnlyList<ZoneCultivateScriptPreviewMsg>)(repeatedField));
								flag = (byte)(1) != 0;
								break;
							}
							IL_015d:
							num2 = 9;
							continue;
							IL_02c3:
							obj2 = obj;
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
		private struct <RequestStoryReadNodesAsync>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<List<int>> <>t__builder;

			public PlotRecapComponent self;

			public int storyId;

			public int logicId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				List<int> list2;
				try
				{
					int num2 = ((num != 0) ? 0 : 6);
					List<int> list = default;
					object obj = default;
					ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>> eTTask = default;
					NetworkResult<ZoneStoryArchiveLoadStoryDetailResp> networkResult = default;
					NetworkComponent networkComponent = default;
					PlotRecapComponent plotRecapComponent = default;
					StoryDetailData storyDetailData2 = default;
					object obj3 = default;
					while (true)
					{
						object obj2;
						object obj4;
						switch (num2)
						{
						case 10:
							list = (List<int>)obj;
							if (list.Count == 0)
							{
								num2 = 16;
								continue;
							}
							goto IL_02d1;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0298;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<List<int>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							networkResult = ((ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 14;
								continue;
							}
							goto IL_0084;
						case 3:
							obj2 = new List<int>();
							goto IL_03ba;
						case 15:
						{
							ZoneStoryArchiveLoadStoryDetailReq zoneStoryArchiveLoadStoryDetailReq = new ZoneStoryArchiveLoadStoryDetailReq();
							((ZoneStoryArchiveLoadStoryDetailReq)(zoneStoryArchiveLoadStoryDetailReq)).StoryId = (storyId);
							ZoneStoryArchiveLoadStoryDetailReq zoneStoryArchiveLoadStoryDetailReq2 = zoneStoryArchiveLoadStoryDetailReq;
							eTTask = ((ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneStoryArchiveLoadStoryDetailResp>(((uint)ExprUtility.Add((-1283459602), (1334917655))), (IMsg)(zoneStoryArchiveLoadStoryDetailReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0298;
						}
						case 11:
							plotRecapComponent.ReadNodesCache = new Dictionary<int, HashSet<int>>();
							goto IL_00fb;
						case 5:
							obj4 = null;
							goto IL_039e;
						case 13:
							plotRecapComponent = self;
							if (plotRecapComponent.ReadNodesCache == null)
							{
								num2 = 11;
								continue;
							}
							goto IL_00fb;
						case 12:
							obj4 = storyDetailData2.TriggeredNodes;
							goto IL_039e;
						case 9:
						{
							((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneStoryArchiveLoadStoryDetailResp)(((NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>*)((nint)(&networkResult)))->Data)).VideoKeyInfo), (string)("ZoneCsStoryArchiveLoadStoryDetail"));
							StoryDetailData storyDetailData = StoryDetailData.FromByteString((ByteString)(((ZoneStoryArchiveLoadStoryDetailResp)(((NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>*)((nint)(&networkResult)))->Data)).StoryDetail));
							if (storyDetailData == null)
							{
								storyDetailData2 = storyDetailData;
								num2 = 5;
							}
							else
							{
								storyDetailData2 = storyDetailData;
								num2 = 12;
							}
							continue;
						}
						case 17:
							obj2 = obj3;
							if (obj2 == null)
							{
								obj = obj2;
								num2 = 3;
								continue;
							}
							goto IL_03ba;
						case 16:
							Log.Warning((string)(ZString.Format((string)("[PlotRecap][Network] 剧情存档已读节点为空，回顾可能无可达通路 StoryId:{0}"), (storyId))));
							goto IL_02d1;
						case 1:
							Log.LogError((string)(ZString.Format((string)("[PlotRecap][Network] 拉取剧情存档失败 LogicId:{0} StoryId:{1} errorcode:{2}"), (logicId), (storyId), (((NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>*)((nint)(&networkResult)))->ErrorCode))));
							list2 = null;
							break;
						default:
							networkComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>();
							num2 = ((networkComponent != null) ? 15 : 7);
							continue;
						case 14:
							if (((NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>*)((nint)(&networkResult)))->Data != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_0084;
						case 7:
							Log.LogError((string)("[PlotRecap][Network] NetworkComponent 为空，无法拉取剧情存档 StoryId:{0}"), (storyId));
							list2 = null;
							break;
						case 4:
							{
								self.ReadNodesCache[storyId] = new HashSet<int>(list);
								list2 = list;
								break;
							}
							IL_03ba:
							obj = obj2;
							num2 = 10;
							continue;
							IL_02d1:
							num2 = 13;
							continue;
							IL_0084:
							num2 = 1;
							continue;
							IL_0298:
							num2 = 8;
							continue;
							IL_039e:
							obj3 = obj4;
							num2 = 17;
							continue;
							IL_00fb:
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
					((ETAsyncTaskMethodBuilder<List<int>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<List<int>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((List<int>)(list2));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<List<int>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static bool HasStoryTree(this PlotRecapComponent self, int storyTreeId)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return self.StoryTreeCache.ContainsKey(storyTreeId);
				case 4:
					num = ((self.StoryTreeCache != null) ? 0 : 3);
					break;
				default:
					num = ((storyTreeId > 0) ? 4 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<GetStoryTreeAsync>d__1))]
		public unsafe static ETTask<StoryTreeGraph> GetStoryTreeAsync(this PlotRecapComponent self, int storyTreeId)
		{
			<GetStoryTreeAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<StoryTreeGraph>.Create();
			obj.self = self;
			obj.storyTreeId = storyTreeId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<StoryTreeGraph>*)((nint)(&obj.<>t__builder)))->Start(ref *(PlotRecapComponentSystem.<GetStoryTreeAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<StoryTreeGraph>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool RemoveStoryTree(this PlotRecapComponent self, int storyTreeId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return self.StoryTreeCache.Remove(storyTreeId);
				case 3:
					num = ((self.StoryTreeCache == null) ? 4 : 2);
					break;
				case 1:
					Log.LogError((string)("[PlotRecap] 剧情树id非法，无法移除缓存: id={0}"), (storyTreeId));
					return (byte)(0) != 0;
				default:
					num = ((storyTreeId > ExprUtility.Multiply((-1691519837), (0))) ? 3 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				}
			}
		}

		public static void ClearStoryTreeCache(this PlotRecapComponent self)
		{
			Dictionary<int, StoryTreeGraph> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					dictionary.Clear();
					return;
				}
				Dictionary<int, StoryTreeGraph> storyTreeCache = self.StoryTreeCache;
				if (storyTreeCache == null)
				{
					dictionary = storyTreeCache;
					num = 2;
				}
				else
				{
					dictionary = storyTreeCache;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<EnsureScriptDataAsync>d__4))]
		public unsafe static ETTask EnsureScriptDataAsync(this PlotRecapComponent self)
		{
			<EnsureScriptDataAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlotRecapComponentSystem.<EnsureScriptDataAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void GetCycleScripts(this PlotRecapComponent self, List<CultivationCycleScriptDetailData> scripts)
		{
			int num = ((scripts != null) ? 2 : 0);
						goto __obf_state_125_1;
			__obf_state_125_1:
				scripts.AddRange(self.CycleScripts);
				return;
			__obf_state_125_default:
				Log.LogError((string)("[PlotRecap] 待填充的循环本列表为空"));
				return;
			__obf_state_125_2:
				scripts.Clear();
				if (self.CycleScripts != null)
				{
					goto __obf_state_125_1;
				}
				return;


		}

		public static CultivationCycleScriptDetailData GetCycleScript(this PlotRecapComponent self, int scriptID)
		{
			CultivationCycleScriptDetailData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.CycleScripts == null)
					{
						return null;
					}
					break;
				case 1:
				{
					List<CultivationCycleScriptDetailData>.Enumerator enumerator = self.CycleScripts.GetEnumerator();
					try
					{
						while (true)
						{
							IL_008d:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0046;
									}
									num = 0;
									continue;
								case 1:
									return current;
								}
								current = enumerator.Current;
								if (((CultivationCycleScriptDetailData)(current)).ScriptID == scriptID)
								{
									num = 1;
									continue;
								}
								goto IL_008d;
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
				num = 1;
			}
		}

		public static void GetStoryScripts(this PlotRecapComponent self, List<CultivationStoryScriptDetailData> scripts)
		{
			int num = ((scripts != null) ? 2 : 1);
						goto __obf_state_126_0;
			__obf_state_126_default:
				Log.LogError((string)("[PlotRecap] 待填充的剧情本列表为空"));
				return;
			__obf_state_126_0:
				scripts.AddRange(self.StoryScripts);
				return;
			__obf_state_126_2:
				scripts.Clear();
				if (self.StoryScripts != null)
				{
					goto __obf_state_126_0;
				}
				return;


		}

		public static CultivationStoryScriptDetailData GetStoryScript(this PlotRecapComponent self, int scriptID)
		{
			int num = 0;
			CultivationStoryScriptDetailData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.StoryScripts == null)
					{
						return null;
					}
					break;
				case 1:
				{
					List<CultivationStoryScriptDetailData>.Enumerator enumerator = self.StoryScripts.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0093:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0046;
								case 1:
									return current;
								}
								current = enumerator.Current;
								if (((CultivationStoryScriptDetailData)(current)).ScriptID == scriptID)
								{
									num = 1;
									continue;
								}
								goto IL_0093;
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
				num = 1;
			}
		}

		public static void ClearScriptData(this PlotRecapComponent self)
		{
			int num = 2;
			List<CultivationCycleScriptDetailData> list2 = default;
			List<CultivationStoryScriptDetailData> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 4;
					break;
				default:
				{
					List<CultivationCycleScriptDetailData> cycleScripts = self.CycleScripts;
					if (cycleScripts == null)
					{
						list2 = cycleScripts;
						num = 6;
					}
					else
					{
						list2 = cycleScripts;
						num = 3;
					}
					break;
				}
				case 3:
					list2.Clear();
					goto case 6;
				case 6:
					num = 5;
					break;
				case 5:
				{
					self.CycleScripts = null;
					List<CultivationStoryScriptDetailData> storyScripts = self.StoryScripts;
					if (storyScripts == null)
					{
						list = storyScripts;
						num = 1;
					}
					else
					{
						list = storyScripts;
						num = 0;
					}
					break;
				}
				case 0:
					list.Clear();
					goto case 1;
				case 4:
					self.StoryScripts = null;
					return;
				}
			}
		}

		public static HashSet<int> GetCachedUnlockedStoryIds(this PlotRecapComponent self, int storyTreeId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.UnlockedStoryIdsCache != null)
					{
						goto IL_0016;
					}
					break;
				case 0:
				{
					if (self.UnlockedStoryIdsCache.TryGetValue(storyTreeId, out var value))
					{
						return value;
					}
					break;
				}
				}
				break;
				IL_0016:
				num = 0;
			}
			return new HashSet<int>();
		}

		public static void ClearUnlockedStoryIdsCache(this PlotRecapComponent self)
		{
			int num = 2;
			Dictionary<int, HashSet<int>> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					dictionary.Clear();
					return;
				}
				Dictionary<int, HashSet<int>> unlockedStoryIdsCache = self.UnlockedStoryIdsCache;
				if (unlockedStoryIdsCache == null)
				{
					dictionary = unlockedStoryIdsCache;
					num = 1;
				}
				else
				{
					dictionary = unlockedStoryIdsCache;
					num = 0;
				}
			}
		}

		public static HashSet<int> GetCachedReadNodes(this PlotRecapComponent self, int storyId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.ReadNodesCache != null)
					{
						goto IL_003a;
					}
					break;
				case 1:
				{
					if (self.ReadNodesCache.TryGetValue(storyId, out var value))
					{
						return value;
					}
					break;
				}
				}
				break;
				IL_003a:
				num = 1;
			}
			return new HashSet<int>();
		}

		public static bool HasCachedReadNodes(this PlotRecapComponent self, int storyId)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return self.ReadNodesCache.ContainsKey(storyId);
				case 1:
					return (byte)(0) != 0;
				}
				num = ((self.ReadNodesCache == null) ? 1 : 0);
			}
		}

		public static bool TryGetCachedReadNodes(this PlotRecapComponent self, int storyId, out HashSet<int> set)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return self.ReadNodesCache.TryGetValue(storyId, out set);
				case 0:
					return (byte)(0) != 0;
				}
				set = null;
				num = ((self.ReadNodesCache == null) ? 0 : 2);
			}
		}

		public static void UpdateReadNodesCache(this PlotRecapComponent self, int storyId, IEnumerable<int> readNodes)
		{
			int num = 1;
			int num3 = default;
			Dictionary<int, HashSet<int>> dictionary3 = default;
			PlotRecapComponent plotRecapComponent = default;
			Dictionary<int, HashSet<int>> dictionary = default;
			int key = default;
			HashSet<int> value = default;
			while (true)
			{
				Dictionary<int, HashSet<int>> dictionary2;
				int num2;
				HashSet<int> hashSet;
				switch (num)
				{
				case 2:
				{
					Dictionary<int, HashSet<int>> readNodesCache = self.ReadNodesCache;
					if (readNodes == null)
					{
						num3 = storyId;
						dictionary3 = readNodesCache;
						num = 4;
					}
					else
					{
						num3 = storyId;
						dictionary3 = readNodesCache;
						num = 3;
					}
					break;
				}
				case 0:
					plotRecapComponent.ReadNodesCache = new Dictionary<int, HashSet<int>>();
					goto IL_006e;
				default:
					plotRecapComponent = self;
					if (plotRecapComponent.ReadNodesCache == null)
					{
						num = 0;
						break;
					}
					goto IL_006e;
				case 3:
					dictionary2 = dictionary3;
					num2 = num3;
					hashSet = new HashSet<int>(readNodes);
					goto IL_008d;
				case 4:
					dictionary2 = dictionary3;
					num2 = num3;
					hashSet = new HashSet<int>();
					goto IL_008d;
				case 5:
					{
						dictionary[key] = value;
						return;
					}
					IL_008d:
					value = hashSet;
					key = num2;
					dictionary = dictionary2;
					num = 5;
					break;
					IL_006e:
					num = 2;
					break;
				}
			}
		}

		public static void ClearReadNodesCache(this PlotRecapComponent self)
		{
			int num = 2;
			Dictionary<int, HashSet<int>> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					dictionary.Clear();
					return;
				}
				Dictionary<int, HashSet<int>> readNodesCache = self.ReadNodesCache;
				if (readNodesCache == null)
				{
					dictionary = readNodesCache;
					num = 0;
				}
				else
				{
					dictionary = readNodesCache;
					num = 1;
				}
			}
		}

		public static void SetPendingOssEnterChannel(this PlotRecapComponent self, EOssPlotRecapEnterChannel enterChannel)
		{
			if (self != null)
			{
				switch (0)
				{
				}
				self.PendingOssEnterChannel = enterChannel;
			}
		}

		public static void SubmitEnterRecapOss(this PlotRecapComponent self)
		{
			if (self == null)
			{
				return;
			}
			int num = 0;
			EOssPlotRecapEnterChannel pendingOssEnterChannel = default;
			while (true)
			{
				switch (num)
				{
				default:
					pendingOssEnterChannel = self.PendingOssEnterChannel;
					self.PendingOssEnterChannel = (EOssPlotRecapEnterChannel)ExprUtility.Multiply((-1691519837), (0));
					if (pendingOssEnterChannel == EOssPlotRecapEnterChannel.None)
					{
						return;
					}
					break;
				case 1:
					self.CurrentOssEnterChannel = pendingOssEnterChannel;
					PlotRecapComponentSystem.SubmitPlayerClickOss((PlotRecapComponent)(self), (EOssPlayerClickAction)(1), (EOssPlotRecapEnterChannel)((int)pendingOssEnterChannel), (0));
					return;
				}
				num = 1;
			}
		}

		public static void SubmitClickRecapItemOss(this PlotRecapComponent self, int storyId)
		{
			PlotRecapComponentSystem.SubmitPlayerClickOss((PlotRecapComponent)(self), (EOssPlayerClickAction)(2), (EOssPlotRecapEnterChannel)((int)PlotRecapComponentSystem.GetCurrentOssEnterChannel((PlotRecapComponent)(self))), (storyId));
		}

		public static void SubmitReplayRecapOss(this PlotRecapComponent self, int storyId)
		{
			PlotRecapComponentSystem.SubmitPlayerClickOss((PlotRecapComponent)(self), (EOssPlayerClickAction)(3), (EOssPlotRecapEnterChannel)((int)PlotRecapComponentSystem.GetCurrentOssEnterChannel((PlotRecapComponent)(self))), (storyId));
		}

		public static void ClearOssEnterChannel(this PlotRecapComponent self)
		{
			if (self != null)
			{
				switch (0)
				{
				}
				self.PendingOssEnterChannel = (EOssPlotRecapEnterChannel)(0);
				self.CurrentOssEnterChannel = (EOssPlotRecapEnterChannel)(0);
			}
		}

		private static EOssPlotRecapEnterChannel GetCurrentOssEnterChannel(this PlotRecapComponent self)
		{
			return ((self == null) ? 0 : 1) switch
			{
				1 => self.CurrentOssEnterChannel, 
				_ => (EOssPlotRecapEnterChannel)(0), 
			};
		}

		private static void SubmitPlayerClickOss(this PlotRecapComponent self, EOssPlayerClickAction action, EOssPlotRecapEnterChannel enterChannel, int storyId)
		{
			if (self == null || action == EOssPlayerClickAction.None)
			{
				return;
			}
			int num = 2;
			DataAnalysisComponent dataAnalysisComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogError((string)("[PlotRecap][OssReport] 点击上报失败：DataAnalysisComponent 为空"));
					return;
				default:
					dataAnalysisComponent = ((Entity)(self)).DataAnalysisComp();
					num = ((dataAnalysisComponent == null) ? 0 : 1);
					break;
				case 1:
				{
					string text = ZString.Format((string)("{0}|{1}|{2}"), ((int)action), ((int)enterChannel), (storyId));
					((DataAnalysisComponent)(dataAnalysisComponent)).SafeSubmitOssLog((5), (string)(text));
					return;
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestCultivateScriptInfo>d__24))]
		public unsafe static ETTask<bool> RequestCultivateScriptInfo(this PlotRecapComponent self)
		{
			<RequestCultivateScriptInfo>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PlotRecapComponentSystem.<RequestCultivateScriptInfo>d__24*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestStoryReadNodesAsync>d__25))]
		public unsafe static ETTask<List<int>> RequestStoryReadNodesAsync(this PlotRecapComponent self, int storyId, int logicId)
		{
			<RequestStoryReadNodesAsync>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<List<int>>.Create();
			obj.self = self;
			obj.storyId = storyId;
			obj.logicId = logicId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<List<int>>*)((nint)(&obj.<>t__builder)))->Start(ref *(PlotRecapComponentSystem.<RequestStoryReadNodesAsync>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<List<int>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureUnlockedStoryIdsAsync>d__26))]
		public unsafe static ETTask<HashSet<int>> EnsureUnlockedStoryIdsAsync(this PlotRecapComponent self, int storyTreeId)
		{
			<EnsureUnlockedStoryIdsAsync>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<HashSet<int>>.Create();
			obj.self = self;
			obj.storyTreeId = storyTreeId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<HashSet<int>>*)((nint)(&obj.<>t__builder)))->Start(ref *(PlotRecapComponentSystem.<EnsureUnlockedStoryIdsAsync>d__26*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<HashSet<int>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SyncFromCultivateScriptInfo(this PlotRecapComponent self, IReadOnlyList<ZoneCultivateScriptPreviewMsg> scripts)
		{
			switch (0)
			{
			default:
			{
				self.CycleScripts = new List<CultivationCycleScriptDetailData>();
				self.StoryScripts = new List<CultivationStoryScriptDetailData>();
				int num;
				using (IEnumerator<ZoneCultivateScriptPreviewMsg> enumerator = scripts.GetEnumerator())
				{
					ZoneCultivateScriptPreviewMsg current = default;
					cfg.Cultivation.EScriptType eScriptType = default;
					while (true)
					{
						IL_0061:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 4:
								self.StoryScripts.Add(PlotRecapComponentSystem.GetCultivationStoryScriptDetailDataFromServer((ZoneCultivateScriptPreviewMsg)(current)));
								break;
							case 3:
								self.CycleScripts.Add(PlotRecapComponentSystem.GetCultivationCycleScriptDetailDataFromServer((ZoneCultivateScriptPreviewMsg)(current)));
								break;
							case 1:
								if (eScriptType != (cfg.Cultivation.EScriptType)(1))
								{
									break;
								}
								num = 4;
								continue;
							default:
								current = enumerator.Current;
								if (((ZoneCultivateScriptPreviewMsg)(current)).Visiable != 0)
								{
									num = 5;
									continue;
								}
								break;
							case 5:
								eScriptType = (cfg.Cultivation.EScriptType)((ZoneCultivateScriptPreviewMsg)(current)).ScriptType;
								num = ((eScriptType == cfg.Cultivation.EScriptType.Cultivation) ? 3 : 1);
								continue;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_003f;
							}
							goto IL_0061;
							continue;
							end_IL_003f:
							break;
						}
						break;
					}
				}
				num = 4;
				Comparison<CultivationCycleScriptDetailData> comparison3 = default;
				List<CultivationCycleScriptDetailData> list3 = default;
				List<CultivationStoryScriptDetailData> list = default;
				Comparison<CultivationStoryScriptDetailData> comparison = default;
				while (true)
				{
					List<CultivationCycleScriptDetailData> list2;
					Comparison<CultivationCycleScriptDetailData> comparison2;
					List<CultivationStoryScriptDetailData> list4;
					Comparison<CultivationStoryScriptDetailData> comparison4;
					switch (num)
					{
					default:
						list2 = self.CycleScripts;
						comparison2 = <>c.<>9__27_0;
						if (comparison2 == null)
						{
							comparison3 = comparison2;
							list3 = list2;
							num = 0;
							break;
						}
						goto IL_01c7;
					case 2:
						list4 = list;
						comparison4 = (<>c.<>9__27_1 = (CultivationStoryScriptDetailData lhs, CultivationStoryScriptDetailData rhs) => ((CultivationStoryScriptDetailData)(lhs)).ShowOrder.CompareTo(((CultivationStoryScriptDetailData)(rhs)).ShowOrder));
						goto IL_01e5;
					case 3:
						list3.Sort(Comparer<CultivationCycleScriptDetailData>.Create(comparison3));
						list4 = self.StoryScripts;
						comparison4 = <>c.<>9__27_1;
						if (comparison4 == null)
						{
							comparison = comparison4;
							list = list4;
							num = 2;
							break;
						}
						goto IL_01e5;
					case 0:
						list2 = list3;
						comparison2 = (<>c.<>9__27_0 = (CultivationCycleScriptDetailData lhs, CultivationCycleScriptDetailData rhs) => ((CultivationCycleScriptDetailData)(lhs)).ShowOrder.CompareTo(((CultivationCycleScriptDetailData)(rhs)).ShowOrder));
						goto IL_01c7;
					case 1:
						{
							list.Sort(Comparer<CultivationStoryScriptDetailData>.Create(comparison));
							return;
						}
						IL_01c7:
						comparison3 = comparison2;
						list3 = list2;
						num = 3;
						break;
						IL_01e5:
						comparison = comparison4;
						list = list4;
						num = 1;
						break;
					}
				}
			}
			}
		}

		private static CultivationCycleScriptDetailData GetCultivationCycleScriptDetailDataFromServer(ZoneCultivateScriptPreviewMsg info)
		{
			int num = 14;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData37 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData36 = default;
			object obj12 = default;
			ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg3 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData19 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData17 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData29 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData31 = default;
			ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg7 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData24 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData22 = default;
			object obj7 = default;
			Func<int, int> func = default;
			ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData11 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData9 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData13 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData15 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData27 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData26 = default;
			object obj9 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData5 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData7 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData21 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData20 = default;
			object obj6 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData33 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData34 = default;
			object obj11 = default;
			ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg2 = default;
			List<MemoryCardBriefData> list = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData2 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData3 = default;
			object obj = default;
			while (true)
			{
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData28;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData30;
				object obj10;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData12;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData14;
				object obj4;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData25;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData23;
				object obj8;
				Func<int, int> func2;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData4;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData6;
				object obj2;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData8;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData10;
				object obj3;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData16;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData18;
				object obj5;
				switch (num)
				{
				case 11:
				{
					CultivationCycleScriptDetailData cultivationCycleScriptDetailData39 = cultivationCycleScriptDetailData37;
					((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData36)).MemoryCard = (MemoryCardBriefData)(obj12);
					ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg8 = ((ZoneCultivateScriptPreviewMsg)(info)).RewardList;
					if (zoneCultivateScriptRewardPreviewMsg8 == null)
					{
						zoneCultivateScriptRewardPreviewMsg3 = zoneCultivateScriptRewardPreviewMsg8;
						cultivationCycleScriptDetailData19 = cultivationCycleScriptDetailData39;
						cultivationCycleScriptDetailData17 = cultivationCycleScriptDetailData39;
						num = 4;
					}
					else
					{
						zoneCultivateScriptRewardPreviewMsg3 = zoneCultivateScriptRewardPreviewMsg8;
						cultivationCycleScriptDetailData19 = cultivationCycleScriptDetailData39;
						cultivationCycleScriptDetailData17 = cultivationCycleScriptDetailData39;
						num = 9;
					}
					continue;
				}
				case 17:
					cultivationCycleScriptDetailData28 = cultivationCycleScriptDetailData29;
					cultivationCycleScriptDetailData30 = cultivationCycleScriptDetailData31;
					obj10 = ((ZoneCultivateScriptRewardPreviewMsg)(zoneCultivateScriptRewardPreviewMsg7)).CellBoxList;
					goto IL_03f4;
				case 1:
				{
					CultivationCycleScriptDetailData cultivationCycleScriptDetailData35 = cultivationCycleScriptDetailData24;
					((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData22)).DropRewardTypes = (List<int>)(ServerDataConverter.ToList((IEnumerable<int>)(obj7), (Func<int, int>)(func)));
					((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData35)).SchedulePreviews = (List<CultivationScriptSchedulePreviewData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateSchedulePreviewMsg>)(((ZoneCultivateScriptPreviewMsg)(info)).ScheduleList), (Func<ZoneCultivateSchedulePreviewMsg, CultivationScriptSchedulePreviewData>)(new Func<ZoneCultivateSchedulePreviewMsg, CultivationScriptSchedulePreviewData>(GetScriptSchedulePreviewDataFromServer))));
					ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg5 = ((ZoneCultivateScriptPreviewMsg)(info)).RewardList;
					if (zoneCultivateScriptRewardPreviewMsg5 == null)
					{
						zoneCultivateScriptRewardPreviewMsg = zoneCultivateScriptRewardPreviewMsg5;
						cultivationCycleScriptDetailData11 = cultivationCycleScriptDetailData35;
						cultivationCycleScriptDetailData9 = cultivationCycleScriptDetailData35;
						num = 2;
					}
					else
					{
						zoneCultivateScriptRewardPreviewMsg = zoneCultivateScriptRewardPreviewMsg5;
						cultivationCycleScriptDetailData11 = cultivationCycleScriptDetailData35;
						cultivationCycleScriptDetailData9 = cultivationCycleScriptDetailData35;
						num = 16;
					}
					continue;
				}
				case 5:
					cultivationCycleScriptDetailData12 = cultivationCycleScriptDetailData13;
					cultivationCycleScriptDetailData14 = cultivationCycleScriptDetailData15;
					obj4 = null;
					goto IL_0427;
				case 8:
					cultivationCycleScriptDetailData25 = cultivationCycleScriptDetailData24;
					cultivationCycleScriptDetailData23 = cultivationCycleScriptDetailData22;
					obj8 = obj7;
					func2 = (<>c.<>9__28_0 = (int x) => x);
					goto IL_038c;
				case 0:
				{
					CultivationCycleScriptDetailData cultivationCycleScriptDetailData38 = cultivationCycleScriptDetailData27;
					((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData26)).AchievementPreviews = (List<CultivationScriptAchievementPreviewData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateScriptAchievementPreviewMsg>)(obj9), (Func<ZoneCultivateScriptAchievementPreviewMsg, CultivationScriptAchievementPreviewData>)(new Func<ZoneCultivateScriptAchievementPreviewMsg, CultivationScriptAchievementPreviewData>(GetScriptAchievementPreviewDataFromServer))));
					ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg6 = ((ZoneCultivateScriptPreviewMsg)(info)).RewardList;
					if (zoneCultivateScriptRewardPreviewMsg6 == null)
					{
						zoneCultivateScriptRewardPreviewMsg7 = zoneCultivateScriptRewardPreviewMsg6;
						cultivationCycleScriptDetailData31 = cultivationCycleScriptDetailData38;
						cultivationCycleScriptDetailData29 = cultivationCycleScriptDetailData38;
						num = 13;
					}
					else
					{
						zoneCultivateScriptRewardPreviewMsg7 = zoneCultivateScriptRewardPreviewMsg6;
						cultivationCycleScriptDetailData31 = cultivationCycleScriptDetailData38;
						cultivationCycleScriptDetailData29 = cultivationCycleScriptDetailData38;
						num = 17;
					}
					continue;
				}
				case 3:
					cultivationCycleScriptDetailData4 = cultivationCycleScriptDetailData5;
					cultivationCycleScriptDetailData6 = cultivationCycleScriptDetailData7;
					obj2 = null;
					goto IL_0335;
				case 12:
					cultivationCycleScriptDetailData25 = cultivationCycleScriptDetailData21;
					cultivationCycleScriptDetailData23 = cultivationCycleScriptDetailData20;
					obj8 = obj6;
					func2 = <>c.<>9__28_0;
					if (func2 == null)
					{
						func = func2;
						obj7 = obj8;
						cultivationCycleScriptDetailData22 = cultivationCycleScriptDetailData23;
						cultivationCycleScriptDetailData24 = cultivationCycleScriptDetailData25;
						num = 8;
						continue;
					}
					goto IL_038c;
				case 10:
				{
					CultivationCycleScriptDetailData cultivationCycleScriptDetailData32 = cultivationCycleScriptDetailData33;
					((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData34)).BoardPreviews = (List<CultivationScriptBoardPreviewData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateScriptCellBoxPreviewMsg>)(obj11), (Func<ZoneCultivateScriptCellBoxPreviewMsg, CultivationScriptBoardPreviewData>)(new Func<ZoneCultivateScriptCellBoxPreviewMsg, CultivationScriptBoardPreviewData>(GetScriptBoardPreviewDataFromServer))));
					ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg4 = ((ZoneCultivateScriptPreviewMsg)(info)).RewardList;
					if (zoneCultivateScriptRewardPreviewMsg4 == null)
					{
						zoneCultivateScriptRewardPreviewMsg2 = zoneCultivateScriptRewardPreviewMsg4;
						cultivationCycleScriptDetailData15 = cultivationCycleScriptDetailData32;
						cultivationCycleScriptDetailData13 = cultivationCycleScriptDetailData32;
						num = 5;
					}
					else
					{
						zoneCultivateScriptRewardPreviewMsg2 = zoneCultivateScriptRewardPreviewMsg4;
						cultivationCycleScriptDetailData15 = cultivationCycleScriptDetailData32;
						cultivationCycleScriptDetailData13 = cultivationCycleScriptDetailData32;
						num = 15;
					}
					continue;
				}
				case 13:
					cultivationCycleScriptDetailData28 = cultivationCycleScriptDetailData29;
					cultivationCycleScriptDetailData30 = cultivationCycleScriptDetailData31;
					obj10 = null;
					goto IL_03f4;
				case 2:
					cultivationCycleScriptDetailData8 = cultivationCycleScriptDetailData9;
					cultivationCycleScriptDetailData10 = cultivationCycleScriptDetailData11;
					obj3 = null;
					goto IL_03c1;
				case 9:
					cultivationCycleScriptDetailData16 = cultivationCycleScriptDetailData17;
					cultivationCycleScriptDetailData18 = cultivationCycleScriptDetailData19;
					obj5 = ((ZoneCultivateScriptRewardPreviewMsg)(zoneCultivateScriptRewardPreviewMsg3)).RewardTypeList;
					goto IL_0368;
				case 4:
					cultivationCycleScriptDetailData16 = cultivationCycleScriptDetailData17;
					cultivationCycleScriptDetailData18 = cultivationCycleScriptDetailData19;
					obj5 = null;
					goto IL_0368;
				case 15:
					cultivationCycleScriptDetailData12 = cultivationCycleScriptDetailData13;
					cultivationCycleScriptDetailData14 = cultivationCycleScriptDetailData15;
					obj4 = ((ZoneCultivateScriptRewardPreviewMsg)(zoneCultivateScriptRewardPreviewMsg2)).ChessList;
					goto IL_0427;
				case 16:
					cultivationCycleScriptDetailData8 = cultivationCycleScriptDetailData9;
					cultivationCycleScriptDetailData10 = cultivationCycleScriptDetailData11;
					obj3 = ((ZoneCultivateScriptRewardPreviewMsg)(zoneCultivateScriptRewardPreviewMsg)).AchievementList;
					goto IL_03c1;
				case 6:
					cultivationCycleScriptDetailData4 = cultivationCycleScriptDetailData5;
					cultivationCycleScriptDetailData6 = cultivationCycleScriptDetailData7;
					obj2 = list[ExprUtility.Multiply((-1691519837), (0))];
					goto IL_0335;
				case 7:
					{
						CultivationCycleScriptDetailData cultivationCycleScriptDetailData = cultivationCycleScriptDetailData2;
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData3)).ChessPreviews = (List<CultivationScriptChessPreviewData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateScriptChessPreviewMsg>)(obj), (Func<ZoneCultivateScriptChessPreviewMsg, CultivationScriptChessPreviewData>)(new Func<ZoneCultivateScriptChessPreviewMsg, CultivationScriptChessPreviewData>(GetScriptChessPreviewDataFromServer))));
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).InquiryInfo = (CultivationInquiryInfo)(ServerDataConverter.GetCultivationInquiryInfo((ZoneCultivateInquiryInfo)(((ZoneCultivateScriptPreviewMsg)(info)).InquiryInfo)));
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission = (CultivationCommissionData)(CultivationCommissionData.FromPreview((((ZoneCultivateScriptPreviewMsg)(info)).CommissionState), (((ZoneCultivateScriptPreviewMsg)(info)).CommissionFinishTs), (((ZoneCultivateScriptPreviewMsg)(info)).CommissionUnlockState)));
						return cultivationCycleScriptDetailData;
					}
					IL_0368:
					obj6 = obj5;
					cultivationCycleScriptDetailData20 = cultivationCycleScriptDetailData18;
					cultivationCycleScriptDetailData21 = cultivationCycleScriptDetailData16;
					num = 12;
					continue;
					IL_038c:
					func = func2;
					obj7 = obj8;
					cultivationCycleScriptDetailData22 = cultivationCycleScriptDetailData23;
					cultivationCycleScriptDetailData24 = cultivationCycleScriptDetailData25;
					num = 1;
					continue;
					IL_03c1:
					obj9 = obj3;
					cultivationCycleScriptDetailData26 = cultivationCycleScriptDetailData10;
					cultivationCycleScriptDetailData27 = cultivationCycleScriptDetailData8;
					num = 0;
					continue;
					IL_0427:
					obj = obj4;
					cultivationCycleScriptDetailData3 = cultivationCycleScriptDetailData14;
					cultivationCycleScriptDetailData2 = cultivationCycleScriptDetailData12;
					num = 7;
					continue;
					IL_03f4:
					obj11 = obj10;
					cultivationCycleScriptDetailData34 = cultivationCycleScriptDetailData30;
					cultivationCycleScriptDetailData33 = cultivationCycleScriptDetailData28;
					num = 10;
					continue;
					IL_0335:
					obj12 = obj2;
					cultivationCycleScriptDetailData36 = cultivationCycleScriptDetailData6;
					cultivationCycleScriptDetailData37 = cultivationCycleScriptDetailData4;
					num = 11;
					continue;
				}
				Log.Info((string)(ZString.Format((string)("{0}_{1}"), (((ZoneCultivateScriptPreviewMsg)(info)).ScriptStatus), (((ZoneCultivateScriptPreviewMsg)(info)).ScriptId))));
				list = ServerDataConverter.ToList((IEnumerable<ZoneMemoryCardBriefInfo>)(((ZoneCultivateScriptPreviewMsg)(info)).MemoryCardBriefList), (Func<ZoneMemoryCardBriefInfo, MemoryCardBriefData>)(new Func<ZoneMemoryCardBriefInfo, MemoryCardBriefData>(ServerDataConverter.GetMemoryCardBriefData)));
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData40 = new CultivationCycleScriptDetailData();
				((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData40)).ScriptID = (((ZoneCultivateScriptPreviewMsg)(info)).ScriptId);
				((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData40)).ScriptType = (cfg.Cultivation.EScriptType)(((ZoneCultivateScriptPreviewMsg)(info)).ScriptType);
				((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData40)).ScriptStatus = (EnumCultivateScriptStatus)(((ZoneCultivateScriptPreviewMsg)(info)).ScriptStatus);
				((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData40)).ShowOrder = (((ZoneCultivateScriptPreviewMsg)(info)).ShowOrder);
				((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData40)).UnlockTaskId = (((ZoneCultivateScriptPreviewMsg)(info)).UnlockTaskId);
				if (list.Count == 0)
				{
					cultivationCycleScriptDetailData7 = cultivationCycleScriptDetailData40;
					cultivationCycleScriptDetailData5 = cultivationCycleScriptDetailData40;
					num = 3;
				}
				else
				{
					cultivationCycleScriptDetailData7 = cultivationCycleScriptDetailData40;
					cultivationCycleScriptDetailData5 = cultivationCycleScriptDetailData40;
					num = 6;
				}
			}
		}

		private static CultivationScriptSchedulePreviewData GetScriptSchedulePreviewDataFromServer(ZoneCultivateSchedulePreviewMsg info)
		{
			CultivationScriptSchedulePreviewData cultivationScriptSchedulePreviewData = new CultivationScriptSchedulePreviewData();
			((CultivationScriptSchedulePreviewData)(cultivationScriptSchedulePreviewData)).ScheduleID = (((ZoneCultivateSchedulePreviewMsg)(info)).ScheduleId);
			return cultivationScriptSchedulePreviewData;
		}

		private static CultivationScriptAchievementPreviewData GetScriptAchievementPreviewDataFromServer(ZoneCultivateScriptAchievementPreviewMsg info)
		{
			CultivationScriptAchievementPreviewData cultivationScriptAchievementPreviewData = new CultivationScriptAchievementPreviewData();
			((CultivationScriptAchievementPreviewData)(cultivationScriptAchievementPreviewData)).AchievementID = (((ZoneCultivateScriptAchievementPreviewMsg)(info)).AchievementId);
			((CultivationScriptAchievementPreviewData)(cultivationScriptAchievementPreviewData)).CompeteTimestamp = (((ZoneCultivateScriptAchievementPreviewMsg)(info)).CompleteTs);
			return cultivationScriptAchievementPreviewData;
		}

		private static CultivationScriptBoardPreviewData GetScriptBoardPreviewDataFromServer(ZoneCultivateScriptCellBoxPreviewMsg info)
		{
			CultivationScriptBoardPreviewData cultivationScriptBoardPreviewData = new CultivationScriptBoardPreviewData();
			((CultivationScriptBoardPreviewData)(cultivationScriptBoardPreviewData)).BoardID = (((ZoneCultivateScriptCellBoxPreviewMsg)(info)).CellBoxId);
			((CultivationScriptBoardPreviewData)(cultivationScriptBoardPreviewData)).Unlocked = ((((ZoneCultivateScriptCellBoxPreviewMsg)(info)).IsUnlock ? ((byte)1) : ((byte)0))) != 0;
			return cultivationScriptBoardPreviewData;
		}

		private static CultivationScriptChessPreviewData GetScriptChessPreviewDataFromServer(ZoneCultivateScriptChessPreviewMsg info)
		{
			CultivationScriptChessPreviewData cultivationScriptChessPreviewData = new CultivationScriptChessPreviewData();
			((CultivationScriptChessPreviewData)(cultivationScriptChessPreviewData)).ChessID = (((ZoneCultivateScriptChessPreviewMsg)(info)).ChessId);
			((CultivationScriptChessPreviewData)(cultivationScriptChessPreviewData)).ChessRarity = (cfg.Board.ERarityType)(((ZoneCultivateScriptChessPreviewMsg)(info)).Rarity);
			((CultivationScriptChessPreviewData)(cultivationScriptChessPreviewData)).Unlocked = ((((ZoneCultivateScriptChessPreviewMsg)(info)).IsUnlock ? ((byte)1) : ((byte)0))) != 0;
			return cultivationScriptChessPreviewData;
		}

		private static CultivationStoryScriptDetailData GetCultivationStoryScriptDetailDataFromServer(ZoneCultivateScriptPreviewMsg info)
		{
			int num = 2;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData5 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData7 = default;
			ZoneCultivatePlotScriptRewardPreviewMsg zoneCultivatePlotScriptRewardPreviewMsg = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData2 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData3 = default;
			object obj = default;
			while (true)
			{
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData4;
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData6;
				object obj2;
				switch (num)
				{
				case 3:
					cultivationStoryScriptDetailData4 = cultivationStoryScriptDetailData5;
					cultivationStoryScriptDetailData6 = cultivationStoryScriptDetailData7;
					obj2 = null;
					goto IL_00e2;
				case 1:
					cultivationStoryScriptDetailData4 = cultivationStoryScriptDetailData5;
					cultivationStoryScriptDetailData6 = cultivationStoryScriptDetailData7;
					obj2 = ((ZoneCultivatePlotScriptRewardPreviewMsg)(zoneCultivatePlotScriptRewardPreviewMsg)).RewardPreview;
					goto IL_00e2;
				case 0:
					{
						CultivationStoryScriptDetailData cultivationStoryScriptDetailData = cultivationStoryScriptDetailData2;
						((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData3)).Rewards = (List<CultivationStoryScriptRewardData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(obj), (Func<ZoneCultivatePlotScriptResultRewardPreviewMsg, CultivationStoryScriptRewardData>)(new Func<ZoneCultivatePlotScriptResultRewardPreviewMsg, CultivationStoryScriptRewardData>(GetCultivationStoryScriptRewardDataFromServer))));
						((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData)).CycleStoryInitInfo = (CCultivationCycleStoryInitInfo)(((ZoneCultivateScriptPreviewMsg)(info)).CycleStoryInitInfo);
						return cultivationStoryScriptDetailData;
					}
					IL_00e2:
					obj = obj2;
					cultivationStoryScriptDetailData3 = cultivationStoryScriptDetailData6;
					cultivationStoryScriptDetailData2 = cultivationStoryScriptDetailData4;
					num = 0;
					continue;
				}
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData8 = new CultivationStoryScriptDetailData();
				((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData8)).ScriptID = (((ZoneCultivateScriptPreviewMsg)(info)).ScriptId);
				((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData8)).ScriptType = (cfg.Cultivation.EScriptType)(((ZoneCultivateScriptPreviewMsg)(info)).ScriptType);
				((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData8)).ScriptStatus = (EnumCultivateScriptStatus)(((ZoneCultivateScriptPreviewMsg)(info)).ScriptStatus);
				((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData8)).ShowOrder = (((ZoneCultivateScriptPreviewMsg)(info)).ShowOrder);
				((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData8)).UnlockTaskId = (((ZoneCultivateScriptPreviewMsg)(info)).UnlockTaskId);
				ZoneCultivatePlotScriptRewardPreviewMsg zoneCultivatePlotScriptRewardPreviewMsg2 = ((ZoneCultivateScriptPreviewMsg)(info)).PlotRewardList;
				if (zoneCultivatePlotScriptRewardPreviewMsg2 == null)
				{
					zoneCultivatePlotScriptRewardPreviewMsg = zoneCultivatePlotScriptRewardPreviewMsg2;
					cultivationStoryScriptDetailData7 = cultivationStoryScriptDetailData8;
					cultivationStoryScriptDetailData5 = cultivationStoryScriptDetailData8;
					num = 3;
				}
				else
				{
					zoneCultivatePlotScriptRewardPreviewMsg = zoneCultivatePlotScriptRewardPreviewMsg2;
					cultivationStoryScriptDetailData7 = cultivationStoryScriptDetailData8;
					cultivationStoryScriptDetailData5 = cultivationStoryScriptDetailData8;
					num = 1;
				}
			}
		}

		private static CultivationStoryScriptRewardData GetCultivationStoryScriptRewardDataFromServer(ZoneCultivatePlotScriptResultRewardPreviewMsg info)
		{
			CultivationStoryScriptRewardData cultivationStoryScriptRewardData = new CultivationStoryScriptRewardData();
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).EndType = (cfg.Cultivation.ScriptEndType)(((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).ResultType);
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).ItemID = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).ItemId);
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).EndTagDesc = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).RewardTagDesc);
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).IpId = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).IpId);
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).ItemCount = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).ItemCount);
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).ScriptEndCount = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).ResultCount);
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).RewardGainCount = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).RewardGainCount);
			return cultivationStoryScriptRewardData;
		}

		public static PlotRecapComponent PlotRecapComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).CrossDomainComp())).GetComponent<PlotRecapComponent>();
		}

		public static PlotRecapComponent PlotRecapComp(this CultivationComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<PlotRecapComponent>((ESystemDomainType)(2));
		}

		public static PlotRecapComponent PlotRecapComp(this CultivationArchiveComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<PlotRecapComponent>((ESystemDomainType)(2));
		}

		public static PlotRecapComponent PlotRecapComp(this CultivationBattleComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<PlotRecapComponent>((ESystemDomainType)(2));
		}

		public static PlotRecapComponent PlotRecapComp(this CultivationCacheComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<PlotRecapComponent>((ESystemDomainType)(2));
		}

		public static PlotRecapComponent PlotRecapComp(this CultivationCheckerComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<PlotRecapComponent>((ESystemDomainType)(2));
		}

		public static PlotRecapComponent PlotRecapComp(this CultivationNetworkComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<PlotRecapComponent>((ESystemDomainType)(2));
		}

		public static PlotRecapComponent PlotRecapComp(this CultivationScheduleComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<PlotRecapComponent>((ESystemDomainType)(2));
		}

		public static PlotRecapComponent PlotRecapComp(this CultivationScriptComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<PlotRecapComponent>((ESystemDomainType)(2));
		}

		public static PlotRecapComponent PlotRecapComp(this CultivationSettlementComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<PlotRecapComponent>((ESystemDomainType)(2));
		}

		public static PlotRecapComponent PlotRecapComp(this CultivationSnapshotComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<PlotRecapComponent>((ESystemDomainType)(2));
		}

		public static PlotRecapComponent PlotRecapComp(this CultivationStoryComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<PlotRecapComponent>((ESystemDomainType)(2));
		}

		public static PlotRecapComponent PlotRecapComp(this DormitoryComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<PlotRecapComponent>((ESystemDomainType)(4));
		}

		public static PlotRecapComponent PlotRecapComp(this ScenarioComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<PlotRecapComponent>((ESystemDomainType)(6));
		}
	}
}
