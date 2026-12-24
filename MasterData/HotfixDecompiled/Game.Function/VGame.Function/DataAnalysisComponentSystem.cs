namespace VGame.Function
{
	[FriendOf(typeof(DataAnalysisComponent))]
	public static class DataAnalysisComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_DataAnalysisComponent_ResetSystem : ResetSystem<DataAnalysisComponent>
		{
			protected override void Reset(DataAnalysisComponent self)
			{
				DataAnalysisComponentSystem.Reset((DataAnalysisComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ProcessQueue>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DataAnalysisComponent self;

			public long sceneId;

			private OssLogQueueData <queueData>5__2;

			private OssLogRequest <request>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 0;
					OssLogQueueData value = default;
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					long num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<queueData>5__2 = self.SceneQueueMap[sceneId];
							<queueData>5__2.IsProcessing = (byte)(1) != 0;
							break;
						default:
							if ((uint)num > (uint)2)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							if (self.SceneQueueMap.ContainsKey(sceneId))
							{
								num2 = 1;
								continue;
							}
							goto end_IL_002b;
						}
						try
						{
							switch (num)
							{
							case 1:
								num2 = 10;
								goto IL_00c5;
							case 0:
								num2 = 16;
								goto IL_00c5;
							case 2:
								try
								{
									num2 = 6;
									while (true)
									{
										switch (num2)
										{
										case 5:
											if (self.SceneQueueMap.TryGetValue(sceneId, out value))
											{
												num2 = 0;
												break;
											}
											goto end_IL_0481;
										case 4:
											eTTask2 = ((ETTask<bool>)(DataAnalysisComponentSystem.SubmitOssLog((DataAnalysisComponent)(<request>5__3.Component), (<request>5__3.LogType), (string)(<request>5__3.LogArgs)))).GetAwaiter();
											if (!((ETTask<bool>)(eTTask2)).IsCompleted)
											{
												num2 = 1;
												break;
											}
											goto IL_0570;
										case 2:
											eTTask2 = (ETTask<bool>)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0570;
										case 0:
											if (value == <queueData>5__2)
											{
												num2 = 7;
												break;
											}
											goto end_IL_0481;
										case 3:
											Log.LogWarning((string)("[DataAnalysis] OssLog发送失败：{0}"), (string)(<request>5__3.LogArgs));
											if (!<request>5__3.LogArgs.Contains("[Retry]"))
											{
												num2 = 5;
												break;
											}
											goto end_IL_0481;
										case 1:
											num = (<>1__state = 2);
											<>u__1 = eTTask2;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
											return;
										case 8:
										{
											bool flag = ((ETTask<bool>)(eTTask2)).GetResult();
											<queueData>5__2.LastSendTime = DateTime.UtcNow.Ticks / 10000;
											if (!flag)
											{
												num2 = 3;
												break;
											}
											goto end_IL_0481;
										}
										case 7:
											<request>5__3.LogArgs = "[Retry]" + <request>5__3.LogArgs;
											<queueData>5__2.RequestQueue.Enqueue(<request>5__3);
											goto end_IL_0481;
										default:
											{
												num2 = ((num != 2) ? 4 : 2);
												break;
											}
											IL_0570:
											num2 = 8;
											break;
										}
										continue;
										end_IL_0481:
										break;
									}
								}
								catch (Exception ex)
								{
									switch (0)
									{
									default:
									{
										Exception ex2 = ex;
										Log.LogError((string)("[DataAnalysis] 调用SubmitOssLog异常：{0}"), (string)(ex2.Message));
										break;
									}
									}
								}
								num2 = 1;
								goto IL_06d5;
							default:
								{
									num2 = 0;
									goto IL_06d5;
								}
								IL_00c5:
								while (true)
								{
									switch (num2)
									{
									case 11:
										if (<queueData>5__2.RequestQueue.Count != 0)
										{
											num2 = 5;
											continue;
										}
										goto end_IL_0262;
									case 1:
										break;
									case 2:
										((ETTask)(eTTask)).GetResult();
										goto IL_02df;
									case 5:
										goto IL_0159;
									case 3:
										if (value == <queueData>5__2)
										{
											num2 = 11;
											continue;
										}
										goto end_IL_0262;
									case 0:
										eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Multiply((654786763), (-1431824712))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 14;
											continue;
										}
										goto IL_0179;
									case 10:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_019d;
									case 15:
										goto IL_0240;
									case 8:
										num3 = DateTime.UtcNow.Ticks / 10000 - <queueData>5__2.LastSendTime;
										if (num3 < ExprUtility.Multiply((654786763), (-1431824712)))
										{
											num2 = 6;
											continue;
										}
										goto IL_02df;
									case 7:
										goto end_IL_00c5;
									case 16:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0179;
									case 14:
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 13:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									default:
										if (self.SceneQueueMap.TryGetValue(sceneId, out value))
										{
											num2 = 9;
											continue;
										}
										goto end_IL_0262;
									case 12:
										if (self.SceneQueueMap.TryGetValue(sceneId, out value))
										{
											num2 = 3;
											continue;
										}
										goto end_IL_0262;
									case 9:
										if (value == <queueData>5__2)
										{
											num2 = 1;
											continue;
										}
										goto end_IL_0262;
									case 6:
										{
											eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync(((int)(1000 - num3)), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 13;
												continue;
											}
											goto IL_019d;
										}
										IL_02df:
										num2 = 12;
										continue;
										IL_0179:
										num2 = 15;
										continue;
										IL_019d:
										num2 = 2;
										continue;
									}
									num2 = ((!DataAnalysisComponentSystem.CanSendOssLog()) ? 0 : 8);
									continue;
									IL_0240:
									((ETTask)(eTTask)).GetResult();
									goto default;
									IL_0159:
									if (DataAnalysisComponentSystem.CanSendOssLog())
									{
										num2 = 7;
										continue;
									}
									goto default;
									continue;
									end_IL_00c5:
									break;
								}
								<request>5__3 = <queueData>5__2.RequestQueue.Dequeue();
								if (<request>5__3.Component != null)
								{
									goto case 2;
								}
								goto default;
								IL_06d5:
								switch (num2)
								{
								case 0:
									goto IL_0701;
								}
								<request>5__3 = null;
								goto default;
								IL_0701:
								if (<queueData>5__2.RequestQueue.Count > 0)
								{
									num2 = 4;
									goto IL_00c5;
								}
								break;
								end_IL_0262:
								break;
							}
						}
						catch (Exception ex3)
						{
							switch (0)
							{
							default:
							{
								Exception ex4 = ex3;
								Log.LogError((string)("[DataAnalysis] 处理OssLog队列异常：{0}"), (string)(ex4.Message));
								break;
							}
							}
						}
						finally
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										num2 = 0;
										continue;
									}
									break;
								case 3:
									self.SceneQueueMap[sceneId].IsProcessing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									if (self.SceneQueueMap[sceneId].RequestQueue.Count == 0)
									{
										num2 = 1;
										continue;
									}
									break;
								case 0:
									if (self.SceneQueueMap.ContainsKey(sceneId))
									{
										num2 = 3;
										continue;
									}
									break;
								case 1:
									self.SceneQueueMap.Remove(sceneId);
									break;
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
				catch (Exception ex5)
				{
					switch (0)
					{
					}
					Exception ex6 = ex5;
					<>1__state = -2;
					<queueData>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex6));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<queueData>5__2 = null;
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
		private struct <SubmitOssLog>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public string logArgs;

			public int logType;

			public DataAnalysisComponent self;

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
					int num2 = ((num != 0) ? 0 : 5);
					ETTask<NetworkResult<ZoneCientOssLogResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							flag = (byte)(1) != 0;
							break;
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneCientOssLogResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c0;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCientOssLogResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
						{
							<log>5__2 = NetLogContext.For((string)("DataAnalysis"), (ZoneClientCmd)(51384331));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("Type={0}"), (logType));
							ZoneCientOssLogReq zoneCientOssLogReq = new ZoneCientOssLogReq();
							((ZoneCientOssLogReq)(zoneCientOssLogReq)).Type = (logType);
							((ZoneCientOssLogReq)(zoneCientOssLogReq)).LogArgs = (string)(logArgs);
							ZoneCientOssLogReq zoneCientOssLogReq2 = zoneCientOssLogReq;
							eTTask = ((ETTask<NetworkResult<ZoneCientOssLogResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCientOssLogResp>(((uint)51384331), (IMsg)(zoneCientOssLogReq2), (((byte)(0))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCientOssLogResp>>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01c0;
						}
						case 7:
							flag = (byte)(0) != 0;
							break;
						case 4:
						{
							NetworkResult<ZoneCientOssLogResp> networkResult = ((ETTask<NetworkResult<ZoneCientOssLogResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCientOssLogResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 3 : 2);
							continue;
						}
						default:
							num2 = (string.IsNullOrEmpty(logArgs) ? 7 : 1);
							continue;
						case 3:
							{
								flag = (byte)(0) != 0;
								break;
							}
							IL_01c0:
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

		private const int MinSendInterval = 1000;

		private const int DisconnectPauseInterval = 1000;

		[EntitySystem]
		private static void Reset(this DataAnalysisComponent self)
		{
		}

		[AsyncStateMachine(typeof(<SubmitOssLog>d__1))]
		private unsafe static ETTask<bool> SubmitOssLog(this DataAnalysisComponent self, int logType, string logArgs)
		{
			<SubmitOssLog>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.logType = logType;
			obj.logArgs = logArgs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DataAnalysisComponentSystem.<SubmitOssLog>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void OpenPanelNumberLog(this DataAnalysisComponent self, string panelName)
		{
			int value = default;
						goto __obf_state_88_default;
			__obf_state_88_1:
				if (((DataAnalysisComponent)(self)).OpenPanelDic.TryGetValue(panelName, out value))
				{
					goto __obf_state_88_0;
				}
				return;
			__obf_state_88_0:
				{
					value = ExprUtility.Add((value), (ExprUtility.Xor((-2097817526), (-2097817525))));
					((DataAnalysisComponent)(self)).OpenPanelDic[panelName] = value;
					string text = ZString.Format((string)("[DataAnalysis] 打开界面:{0},打开次数：{1}"), (string)(panelName), (((DataAnalysisComponent)(self)).OpenPanelDic[panelName]));
					Log.LogInfo((string)(text));
					((DataAnalysisComponent)(self)).SafeSubmitOssLog((ExprUtility.Xor((-2097817526), (-2097817525))), (string)(text));
					return;
				}
			__obf_state_88_default:
				if (((DataAnalysisComponent)(self)).OpenPanelDic == null)
				{
					return;
				}
				goto __obf_state_88_3;
			__obf_state_88_3:
				if (((DataAnalysisComponent)(self)).OpenPanelDic.Count <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_88_1;


		}

		public static void OpenSpecialPanelNumberLog(this DataAnalysisComponent self, string panelName, string originPanel)
		{
			int num = 2;
			Dictionary<string, int> value = default;
			int value2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((DataAnalysisComponent)(self)).OriginToPanel.TryGetValue(panelName, out value))
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					num = ((!value.TryGetValue(originPanel, out value2)) ? 0 : 3);
					continue;
				case 0:
					value2 = 1;
					value.Add(originPanel, value2);
					break;
				default:
					if (((DataAnalysisComponent)(self)).OriginToPanel == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					if (((DataAnalysisComponent)(self)).OriginToPanel.Count <= 0)
					{
						return;
					}
					num = 6;
					continue;
				case 3:
					value2 = (value[originPanel] = ExprUtility.Add((value2), (ExprUtility.Xor((-2097817526), (-2097817525)))));
					break;
				case 4:
				{
					((DataAnalysisComponent)(self)).OriginToPanel[panelName] = value;
					string text = ZString.Format((string)("[DataAnalysis] 打开界面:{0},{1}界面打开次数：{2}"), (string)(panelName), (string)(originPanel), (value[originPanel]));
					Log.LogInfo((string)(text));
					((DataAnalysisComponent)(self)).SafeSubmitOssLog((ExprUtility.Xor((-2097817526), (-2097817525))), (string)(text));
					return;
				}
				}
				num = 4;
			}
		}

		public static void ClosePanelTimeLog(this DataAnalysisComponent self, string panelName)
		{
			long num = DataAnalysisComponentSystem.GetUnixTimestampSeconds() - ((DataAnalysisComponent)(self)).OpenPanelTime;
			((DataAnalysisComponent)(self)).PanelTimeDic[panelName] = num;
			string text = ZString.Format((string)("[DataAnalysis] 停留界面:{0},界面停留时长：{1}秒(s)"), (string)(panelName), (num));
			Log.LogInfo((string)(text));
			((DataAnalysisComponent)(self)).SafeSubmitOssLog((1), (string)(text));
		}

		public static void OpenPanelTimeLog(this DataAnalysisComponent self)
		{
			((DataAnalysisComponent)(self)).OpenPanelTime = (DataAnalysisComponentSystem.GetUnixTimestampSeconds());
		}

		public static long GetUnixTimestampSeconds()
		{
			return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		}

		public static void SafeSubmitOssLog(this DataAnalysisComponent self, int logType, string logArgs)
		{
			int num = 16;
			Scene scene4 = default;
			ZoneSession zoneSession = default;
			long num2 = default;
			long num3 = default;
			Scene scene = default;
			object obj2 = default;
			while (true)
			{
				long num4;
				object obj;
				switch (num)
				{
				case 14:
				{
					Scene scene3 = ((Entity)(self)).DomainScene();
					if (scene3 == null)
					{
						scene4 = scene3;
						num = 19;
					}
					else
					{
						scene4 = scene3;
						num = 7;
					}
					break;
				}
				case 3:
					Log.LogInfo((string)("[DataAnalysis] SafeSubmitOssLog取消：未登录"));
					return;
				case 11:
					Log.LogError((string)("[DataAnalysis] SafeSubmitOssLog失败：场景ID无效"));
					return;
				case 0:
					if (((ZoneSession)(zoneSession)).isLogin)
					{
						num = 13;
						break;
					}
					goto IL_0097;
				case 13:
					self.OssSessionAlive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0097;
				case 5:
					Log.LogWarning((string)("[DataAnalysis] SafeSubmitOssLog失败：参数非法"));
					return;
				case 18:
					if (!DataAnalysisComponentSystem.CanEnqueueOssLog((DataAnalysisComponent)(self), (ZoneSession)(zoneSession)))
					{
						goto IL_0213;
					}
					num = 10;
					break;
				case 12:
					self.SceneQueueMap[num2] = new OssLogQueueData();
					goto IL_0106;
				case 7:
					num4 = ((Entity)(scene4)).InstanceId;
					goto IL_02b7;
				case 19:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02b7;
				case 15:
				{
					OssLogQueueData ossLogQueueData = self.SceneQueueMap[num2];
					ossLogQueueData.RequestQueue.Enqueue(new OssLogRequest
					{
						Component = self,
						LogType = logType,
						LogArgs = logArgs
					});
					if (!ossLogQueueData.IsProcessing)
					{
						num = 2;
						break;
					}
					return;
				}
				default:
					Log.LogInfo((string)("[DataAnalysis] SafeSubmitOssLog type:{0}, args:{1}"), (logType), (string)(logArgs));
					if (self != null)
					{
						num = 6;
						break;
					}
					goto IL_017c;
				case 9:
					num2 = num3;
					num = ((num2 == 0L) ? 11 : 17);
					break;
				case 17:
				{
					Scene scene2 = SceneUtil.FirstClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 1;
					}
					else
					{
						scene = scene2;
						num = 4;
					}
					break;
				}
				case 6:
					if (!string.IsNullOrEmpty(logArgs))
					{
						num = 14;
						break;
					}
					goto IL_017c;
				case 1:
					obj = null;
					goto IL_02de;
				case 10:
					if (!self.SceneQueueMap.ContainsKey(num2))
					{
						num = 12;
						break;
					}
					goto IL_0106;
				case 8:
					zoneSession = (ZoneSession)obj2;
					if (zoneSession != null)
					{
						num = 0;
						break;
					}
					goto IL_0097;
				case 2:
					((ETTask)(DataAnalysisComponentSystem.ProcessQueue((DataAnalysisComponent)(self), (num2)))).Coroutine();
					return;
				case 4:
					{
						obj = ((Entity)(scene)).GetComponent<ZoneSession>();
						goto IL_02de;
					}
					IL_02de:
					obj2 = obj;
					num = 8;
					break;
					IL_0097:
					if (zoneSession != null)
					{
						num = 18;
						break;
					}
					goto IL_0213;
					IL_017c:
					num = 5;
					break;
					IL_0213:
					num = 3;
					break;
					IL_02b7:
					num3 = num4;
					num = 9;
					break;
					IL_0106:
					num = 15;
					break;
				}
			}
		}

		public static void ClearOssLogQueue(this DataAnalysisComponent self)
		{
			if (self == null)
			{
				return;
			}
			int num = 1;
			int num4 = default;
			int num8 = default;
			int num7 = default;
			KeyValuePair<long, OssLogQueueData> current = default;
			Queue<OssLogRequest> queue = default;
			Queue<OssLogRequest> queue2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					self.OssSessionAlive = (byte)(0) != 0;
					if (self.SceneQueueMap != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if (self.SceneQueueMap.Count != 0)
					{
						num = 2;
						break;
					}
					return;
				case 2:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					Dictionary<long, OssLogQueueData>.Enumerator enumerator = self.SceneQueueMap.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0117:
							num = 2;
							while (true)
							{
								int num5;
								int num6;
								switch (num)
								{
								case 0:
									num5 = num4;
									num6 = 0;
									goto IL_0192;
								case 4:
									num = 3;
									continue;
								case 3:
									break;
								case 7:
								{
									num2 = num8 + num7;
									Queue<OssLogRequest> requestQueue2 = current.Value.RequestQueue;
									if (requestQueue2 == null)
									{
										queue = requestQueue2;
										num = 4;
									}
									else
									{
										queue = requestQueue2;
										num = 6;
									}
									continue;
								}
								case 1:
									num5 = num4;
									num6 = queue2.Count;
									goto IL_0192;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_008e;
									}
									num = 5;
									continue;
								default:
								{
									current = enumerator.Current;
									int num3 = num2;
									Queue<OssLogRequest> requestQueue = current.Value.RequestQueue;
									if (requestQueue == null)
									{
										queue2 = requestQueue;
										num4 = num3;
										num = 0;
									}
									else
									{
										queue2 = requestQueue;
										num4 = num3;
										num = 1;
									}
									continue;
								}
								case 6:
									{
										queue.Clear();
										goto case 4;
									}
									IL_0192:
									num7 = num6;
									num8 = num5;
									num = 7;
									continue;
								}
								current.Value.IsProcessing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								goto IL_0117;
								continue;
								end_IL_008e:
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
					switch (0)
					{
					}
					self.SceneQueueMap.Clear();
					Log.LogInfo((string)("[DataAnalysis] ClearOssLogQueue 已丢弃待上报条数:{0}"), (num2));
					return;
				}
				}
			}
		}

		private static bool CanEnqueueOssLog(DataAnalysisComponent self, ZoneSession zoneSession)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 1:
					num = ((!self.OssSessionAlive) ? 2 : 0);
					break;
				default:
					num = ((!((ZoneSession)(zoneSession)).isLogin) ? 1 : 4);
					break;
				case 0:
					return (byte)(1) != 0;
				case 2:
					return ((ZoneSession)(zoneSession)).IsConnectReconnecting();
				}
			}
		}

		private static bool CanSendOssLog()
		{
			int num = 5;
			ZoneSession zoneSession = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					zoneSession = (ZoneSession)obj2;
					if (zoneSession != null)
					{
						num = 4;
						continue;
					}
					goto IL_0031;
				case 4:
					if (((ZoneSession)(zoneSession)).isLogin)
					{
						num = 1;
						continue;
					}
					goto IL_0031;
				case 6:
					obj = ((Entity)(scene)).GetComponent<ZoneSession>();
					goto IL_00a8;
				case 1:
					return ((ZoneSession)(zoneSession)).IsConnOK;
				case 0:
					obj = null;
					goto IL_00a8;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_0031:
					num = 3;
					continue;
					IL_00a8:
					obj2 = obj;
					num = 2;
					continue;
				}
				Scene scene2 = SceneUtil.FirstClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 0;
				}
				else
				{
					scene = scene2;
					num = 6;
				}
			}
		}

		[AsyncStateMachine(typeof(<ProcessQueue>d__13))]
		private unsafe static ETTask ProcessQueue(this DataAnalysisComponent self, long sceneId)
		{
			<ProcessQueue>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.sceneId = sceneId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DataAnalysisComponentSystem.<ProcessQueue>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static DataAnalysisComponent DataAnalysisComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).ResidentDomainComp())).GetComponent<DataAnalysisComponent>();
		}
	}
}
