namespace VGame.Function
{
	[FriendOf(typeof(SystemStoryComponent))]
	[FriendOf(typeof(SystemStoryComponent))]
	public static class SystemStoryComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_SystemStoryComponent_ResetSystem : ResetSystem<SystemStoryComponent>
		{
			protected override void Reset(SystemStoryComponent self)
			{
				SystemStoryComponentSystem.Reset((SystemStoryComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestSystemStoryInfo>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SystemStoryComponent self;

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
					int num2 = ((num == 0) ? 0 : 2);
					NetworkResult<ZoneClientSystemStoryResp> networkResult = default;
					ETTask<NetworkResult<ZoneClientSystemStoryResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							networkResult = ((ETTask<NetworkResult<ZoneClientSystemStoryResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneClientSystemStoryResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 3;
								continue;
							}
							num2 = 0;
							break;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("SystemStory"), (ZoneClientCmd)(51384332));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneClientSystemStoryReq zoneClientSystemStoryReq = new ZoneClientSystemStoryReq();
							eTTask = ((ETTask<NetworkResult<ZoneClientSystemStoryResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneClientSystemStoryResp>(((uint)51384332), (IMsg)(zoneClientSystemStoryReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneClientSystemStoryResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0135;
						}
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneClientSystemStoryResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0135;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneClientSystemStoryResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneClientSystemStoryResp)(((NetworkResult<ZoneClientSystemStoryResp>*)((nint)(&networkResult)))->Data)).VideoKeyInfo), (string)("ZoneCsSystemStoryInfo"));
								IEnumerator<ZoneSystemStoryItem> enumerator = ((ZoneClientSystemStoryResp)(((NetworkResult<ZoneClientSystemStoryResp>*)((nint)(&networkResult)))->Data)).SystemStoryList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0229:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_0202;
												}
												num2 = 1;
												continue;
											}
											SystemStoryItem systemStoryItem = SystemStoryComponentSystem.GetSystemStoryDataFromServer((ZoneSystemStoryItem)(enumerator.Current));
											SystemStoryComponentSystem.AddSystemStoryToList((SystemStoryComponent)(self), (SystemStoryItem)(systemStoryItem), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
											goto IL_0229;
											continue;
											end_IL_0202:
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
								num2 = 1;
								break;
							}
							IL_0135:
							num2 = 1;
							continue;
						}
						break;
					}
					switch (num2)
					{
					default:
						flag = (byte)(1) != 0;
						break;
					case 0:
						((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
						flag = (byte)(0) != 0;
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
		private struct <SendSystemStoryCompleteStoryReq>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int keyId;

			public int logicId;

			public int storyId;

			public SystemStoryComponent self;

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
					NetworkResult<ZoneClientSystemStoryCompleteStoryResp> networkResult = default;
					ETTask<NetworkResult<ZoneClientSystemStoryCompleteStoryResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneClientSystemStoryCompleteStoryResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneClientSystemStoryCompleteStoryResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 1 : 2);
							continue;
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneClientSystemStoryCompleteStoryResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0066;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("SystemStory"), (ZoneClientCmd)(51384342));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("KeyId={0}, LogicId={1}, StoryId={2}"), (keyId), (logicId), (storyId));
							ZoneClientSystemStoryCompleteStoryReq zoneClientSystemStoryCompleteStoryReq = new ZoneClientSystemStoryCompleteStoryReq();
							((ZoneClientSystemStoryCompleteStoryReq)(zoneClientSystemStoryCompleteStoryReq)).KeyId = (keyId);
							((ZoneClientSystemStoryCompleteStoryReq)(zoneClientSystemStoryCompleteStoryReq)).LogicId = (logicId);
							((ZoneClientSystemStoryCompleteStoryReq)(zoneClientSystemStoryCompleteStoryReq)).StoryId = (storyId);
							ZoneClientSystemStoryCompleteStoryReq zoneClientSystemStoryCompleteStoryReq2 = zoneClientSystemStoryCompleteStoryReq;
							eTTask = ((ETTask<NetworkResult<ZoneClientSystemStoryCompleteStoryResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneClientSystemStoryCompleteStoryResp>(((uint)51384342), (IMsg)(zoneClientSystemStoryCompleteStoryReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneClientSystemStoryCompleteStoryResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0066;
						}
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneClientSystemStoryCompleteStoryResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_0066:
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
		private struct <SendSystemStoryStatusReq>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SystemStoryItem item;

			public SystemStoryComponent self;

			private ZoneClientSystemStoryStatusReq <req>5__2;

			private NetLogContext <log>5__3;

			private int <retry>5__4;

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
					int num2 = ((num != 0) ? 5 : 9);
					ETTask<NetworkResult<ZoneClientSystemStoryStatusResp>> eTTask = default;
					NetworkResult<ZoneClientSystemStoryStatusResp> networkResult = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 13:
							eTTask = (ETTask<NetworkResult<ZoneClientSystemStoryStatusResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0449;
						case 3:
							num2 = ((<retry>5__4 > ExprUtility.Multiply((-1691519837), (0))) ? 12 : 8);
							continue;
						case 10:
							networkResult = ((ETTask<NetworkResult<ZoneClientSystemStoryStatusResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneClientSystemStoryStatusResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 15 : 2);
							continue;
						case 4:
							num2 = ((<retry>5__4 <= (1)) ? 3 : 6);
							continue;
						case 9:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0397;
						case 11:
							eTTask = ((ETTask<NetworkResult<ZoneClientSystemStoryStatusResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneClientSystemStoryStatusResp>(((uint)ExprUtility.Multiply((486158423), (919401531))), (IMsg)(<req>5__2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneClientSystemStoryStatusResp>>)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0449;
						case 12:
							eTTask2 = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((<retry>5__4 * ExprUtility.Multiply((654786763), (-1431824712))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0397;
						case 1:
							((ETTask)(eTTask2)).GetResult();
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->RequestStart((string)("Id={0}, Retry={1}"), (((SystemStoryItem)(item)).ID), (<retry>5__4));
							goto IL_00e1;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 2:
							((SystemStoryItem)(item)).Status = (1);
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveSuccess();
							flag = (byte)(1) != 0;
							break;
						case 8:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->RequestStart((string)("Id={0}"), (((SystemStoryItem)(item)).ID));
							goto IL_00e1;
						case 14:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneClientSystemStoryStatusResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 13 : 7);
							continue;
						case 7:
						{
							ZoneClientSystemStoryStatusReq zoneClientSystemStoryStatusReq = new ZoneClientSystemStoryStatusReq();
							((ZoneClientSystemStoryStatusReq)(zoneClientSystemStoryStatusReq)).Id = (((SystemStoryItem)(item)).ID);
							((ZoneClientSystemStoryStatusReq)(zoneClientSystemStoryStatusReq)).Status = (1);
							<req>5__2 = zoneClientSystemStoryStatusReq;
							<log>5__3 = NetLogContext.For((string)("SystemStory"), (ZoneClientCmd)(51384333));
							<retry>5__4 = 0;
							goto IL_0317;
						}
						case 15:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveFailed((networkResult), (string)("Attempt={0}, MaxAttempt={1}"), (<retry>5__4 + ExprUtility.Xor((-2097817526), (-2097817525))), (2));
							int num3 = <retry>5__4;
							<retry>5__4 = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0317;
						}
						case 6:
							{
								Log.LogError((string)("[SystemStory][Network] 协议 {0}({1}) 重试 {2} 次后仍失败，本次跳过该剧情状态上报"), (string)("ZoneCsSystemStorySetStatus"), ((uint)ExprUtility.Multiply((486158423), (919401531))), (2));
								flag = (byte)(0) != 0;
								break;
							}
							IL_0317:
							num2 = 4;
							continue;
							IL_0449:
							num2 = 10;
							continue;
							IL_00e1:
							num2 = 11;
							continue;
							IL_0397:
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
					<req>5__2 = null;
					<log>5__3 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<req>5__2 = null;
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

		private const int ModifyStatusMaxRetry = 1;

		[EntitySystem]
		private static void Reset(this SystemStoryComponent self)
		{
		}

		public static void SetPlayingLogicId(this SystemStoryComponent self, int logicId)
		{
			self.PlayingLogicId = logicId;
		}

		public static bool IsPlayingSystemStory(this SystemStoryComponent self)
		{
			return (uint)self.PlayingLogicId > (uint)(0);
		}

		public static bool HasStoryToPlay(this SystemStoryComponent self, bool isFromBoot)
		{
			switch (0)
			{
			default:
			{
				List<SystemStoryItem>.Enumerator enumerator = self.SystemStoryLobbyBeforeList.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0072:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								return (byte)(1) != 0;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_002e;
							}
							if (((SystemStoryItem)(enumerator.Current)).Status == 0)
							{
								num = 0;
								continue;
							}
							goto IL_0072;
							continue;
							end_IL_002e:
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
				default:
					enumerator = self.SystemStoryLobbyAfterList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0116:
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_00e5;
								case 0:
									return (byte)(1) != 0;
								}
								if (((SystemStoryItem)(enumerator.Current)).Status == 0)
								{
									num = 0;
									continue;
								}
								goto IL_0116;
								continue;
								end_IL_00e5:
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
					if (isFromBoot)
					{
						switch (0)
						{
						}
						enumerator = self.SystemStoryLoginLobbyBeforeList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01f5:
								int num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01a6;
										}
										num = 0;
										continue;
									case 2:
										return (byte)(1) != 0;
									}
									if (((SystemStoryItem)(enumerator.Current)).Status == 0)
									{
										num = 2;
										continue;
									}
									goto IL_01f5;
									continue;
									end_IL_01a6:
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
						enumerator = self.SystemStoryLoginLobbyAfterList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02b4:
								int num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										return (byte)(1) != 0;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_025d;
									}
									if (((SystemStoryItem)(enumerator.Current)).Status == 0)
									{
										num = 1;
										continue;
									}
									goto IL_02b4;
									continue;
									end_IL_025d:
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
					}
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
			}
			}
		}

		public static List<SystemStoryItem> GetStoryToPlayList(this SystemStoryComponent self, bool isFromBoot)
		{
			int num = 0;
			List<SystemStoryItem> list = default;
			SystemStoryItem current = default;
			SystemStoryItem current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<SystemStoryItem>();
					if (isFromBoot)
					{
						goto IL_0018;
					}
					break;
				case 1:
				{
					List<SystemStoryItem>.Enumerator enumerator = self.SystemStoryLoginLobbyBeforeList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_006d:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (((SystemStoryItem)(current)).Status == 0)
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_004d;
								case 0:
									list.Add(current);
									break;
								}
								goto IL_006d;
								continue;
								end_IL_004d:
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
					enumerator = self.SystemStoryLoginLobbyAfterList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0152:
							num = 2;
							while (true)
							{
								switch (num)
								{
								default:
									current2 = enumerator.Current;
									if (((SystemStoryItem)(current2)).Status == 0)
									{
										num = 1;
										continue;
									}
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0109;
								case 1:
									list.Add(current2);
									break;
								}
								goto IL_0152;
								continue;
								end_IL_0109:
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
				IL_0018:
				num = 1;
			}
			switch (0)
			{
			default:
			{
				List<SystemStoryItem>.Enumerator enumerator = self.SystemStoryLobbyBeforeList.GetEnumerator();
				try
				{
					SystemStoryItem current3 = default;
					while (true)
					{
						IL_01f5:
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current3 = enumerator.Current;
								if (((SystemStoryItem)(current3)).Status == 0)
								{
									num = 1;
									continue;
								}
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_01c5;
								}
								num = 2;
								continue;
							case 1:
								list.Add(current3);
								break;
							}
							goto IL_01f5;
							continue;
							end_IL_01c5:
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
				default:
					enumerator = self.SystemStoryLobbyAfterList.GetEnumerator();
					try
					{
						SystemStoryItem current4 = default;
						while (true)
						{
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
									return list;
								case 1:
									list.Add(current4);
									break;
								default:
									current4 = enumerator.Current;
									if (((SystemStoryItem)(current4)).Status == 0)
									{
										num = 1;
										continue;
									}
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
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
			}
			}
		}

		public static void RegisterAndRaiseLobbyEnterStoryNotifications(this SystemStoryComponent self, List<SystemStoryItem> storyList, bool skipLobbyPanel = false, bool skipLobbyStory = false)
		{
			int num = 2;
			DelayedNotificationComponent delayedNotificationComponent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((DelayedNotificationComponent)(delayedNotificationComponent)).Register((IDelayedNotificationData)(new SystemStoryNotificationData(storyList[num2], (ENotificationScopeType)(1))));
					num2 += 1;
					goto IL_0086;
				default:
					delayedNotificationComponent = ((Entity)(((Entity)(self)).ClientScene())).DelayedNotificationComp();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0086;
				case 1:
					num = ((num2 >= storyList.Count) ? 3 : 0);
					break;
				case 3:
					{
						((DelayedNotificationComponent)(delayedNotificationComponent)).Register((IDelayedNotificationData)(new LobbyEnterCompleteNotificationData((ENotificationScopeType)(1), skipLobbyPanel, skipLobbyStory)));
						((DelayedNotificationComponent)(delayedNotificationComponent)).EnterOrResumeScope((ENotificationScopeType)(1));
						return;
					}
					IL_0086:
					num = 1;
					break;
				}
			}
		}

		public static void RegisterAndRaiseImmediateStoryNotifications(this SystemStoryComponent self)
		{
			int num = 4;
			Scene scene2 = default;
			int num2 = default;
			SystemStoryItem systemStoryItem = default;
			DelayedNotificationComponent delayedNotificationComponent = default;
			ENotificationScopeType eNotificationScopeType = default;
			Scene scene4 = default;
			int num3 = default;
			while (true)
			{
				Scene scene5;
				int num4;
				switch (num)
				{
				case 8:
				{
					Scene scene = ((Entity)(self)).ClientScene();
					if (!((SystemDomainComponent)(((Entity)(scene)).SystemDomainComp())).IsDomainActive((ESystemDomainType)(2)))
					{
						scene2 = scene;
						num = 3;
					}
					else
					{
						scene2 = scene;
						num = 7;
					}
					break;
				}
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0187;
				default:
					if (self.SystemStoryImmediatelyList.Count != 0)
					{
						num = 8;
						break;
					}
					return;
				case 7:
					scene5 = scene2;
					num4 = 2;
					goto IL_01bb;
				case 9:
					((SystemStoryItem)(systemStoryItem)).Registered = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((DelayedNotificationComponent)(delayedNotificationComponent)).Register((IDelayedNotificationData)(new SystemStoryNotificationData(systemStoryItem, eNotificationScopeType)));
					goto IL_013f;
				case 3:
					scene5 = scene2;
					num4 = 1;
					goto IL_01bb;
				case 10:
					if (!((SystemStoryItem)(systemStoryItem)).Registered)
					{
						num = 9;
						break;
					}
					goto IL_013f;
				case 5:
				{
					Scene scene3 = scene4;
					eNotificationScopeType = (ENotificationScopeType)num3;
					delayedNotificationComponent = ((Entity)(scene3)).DelayedNotificationComp();
					num2 = 0;
					goto IL_0187;
				}
				case 6:
					systemStoryItem = self.SystemStoryImmediatelyList[num2];
					if (((SystemStoryItem)(systemStoryItem)).Status == 0)
					{
						num = 10;
						break;
					}
					goto IL_013f;
				case 0:
					num = ((num2 >= self.SystemStoryImmediatelyList.Count) ? 2 : 6);
					break;
				case 2:
					{
						((DelayedNotificationComponent)(delayedNotificationComponent)).EnterOrResumeScope((ENotificationScopeType)((int)eNotificationScopeType));
						return;
					}
					IL_0187:
					num = 0;
					break;
					IL_013f:
					num = 1;
					break;
					IL_01bb:
					num3 = num4;
					scene4 = scene5;
					num = 5;
					break;
				}
			}
		}

		private static void AddSystemStoryToList(this SystemStoryComponent self, SystemStoryItem systemStory, bool checkDuplicate = false)
		{
			int num = 0;
			List<SystemStoryItem> list = default;
			int num5 = default;
			int index = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((SystemStoryItem)(list[num5])).ID == ((SystemStoryItem)(systemStory)).ID)
					{
						return;
					}
					num = 9;
					break;
				case 4:
					index = num4;
					num3 = num4 - (1);
					goto IL_01b8;
				case 7:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0074;
				case 9:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0074;
				case 2:
					num2 = num4 + (1);
					goto IL_01b8;
				default:
					list = SystemStoryComponentSystem.GetListByPlaybackTime((SystemStoryComponent)(self), (EPlaybackTime)((int)((SystemStoryItem)(systemStory)).PlaybackTime));
					if (list != null)
					{
						if (checkDuplicate)
						{
							num = 7;
							break;
						}
						goto IL_00e8;
					}
					return;
				case 3:
					num4 = ExprUtility.Add((num2), ((num3 - num2) / 2));
					num = ((((SystemStoryItem)(list[num4])).Priority < ((SystemStoryItem)(systemStory)).Priority) ? 2 : 4);
					break;
				case 8:
					num2 = 0;
					num3 = list.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					index = list.Count;
					goto IL_01b8;
				case 5:
					if (num5 >= list.Count)
					{
						goto IL_00e8;
					}
					num = 6;
					break;
				case 10:
					num = ((num2 > num3) ? 1 : 3);
					break;
				case 1:
					{
						list.Insert(index, systemStory);
						return;
					}
					IL_0074:
					num = 5;
					break;
					IL_01b8:
					num = 10;
					break;
					IL_00e8:
					num = 8;
					break;
				}
			}
		}

		private static List<SystemStoryItem> GetListByPlaybackTime(this SystemStoryComponent self, EPlaybackTime playbackTime)
		{
			int num;
			switch (playbackTime)
			{
			case EPlaybackTime.LoginPostEnteringLobby:
				num = 3;
				goto IL_0008;
			case EPlaybackTime.Immediately:
				num = 1;
				goto IL_0008;
			case EPlaybackTime.LoginPrevEnteringLobby:
				num = 0;
				goto IL_0008;
			case EPlaybackTime.PostEnteringLobby:
				num = 4;
				goto IL_0008;
			case EPlaybackTime.PrevEnteringLobby:
				num = 2;
				goto IL_0008;
			default:
				{
					return null;
				}
				IL_0008:
				return num switch
				{
					0 => self.SystemStoryLoginLobbyBeforeList, 
					3 => self.SystemStoryLoginLobbyAfterList, 
					4 => self.SystemStoryLobbyAfterList, 
					2 => self.SystemStoryLobbyBeforeList, 
					_ => self.SystemStoryImmediatelyList, 
				};
			}
		}

		public static void SyncFromSystemStoryNotify(this SystemStoryComponent self, IEnumerable<ZoneSystemStoryItem> storyList)
		{
			if (storyList == null)
			{
				return;
			}
			switch (0)
			{
			}
			using (IEnumerator<ZoneSystemStoryItem> enumerator = storyList.GetEnumerator())
			{
				while (true)
				{
					IL_0043:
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
							goto end_IL_0031;
						}
						SystemStoryItem systemStoryItem = SystemStoryComponentSystem.GetSystemStoryDataFromServer((ZoneSystemStoryItem)(enumerator.Current));
						SystemStoryComponentSystem.AddSystemStoryToList((SystemStoryComponent)(self), (SystemStoryItem)(systemStoryItem), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						goto IL_0043;
						continue;
						end_IL_0031:
						break;
					}
					break;
				}
			}
			switch (0)
			{
			}
			((SystemStoryComponent)(self)).RegisterAndRaiseImmediateStoryNotifications();
		}

		[AsyncStateMachine(typeof(<RequestSystemStoryInfo>d__10))]
		public unsafe static ETTask<bool> RequestSystemStoryInfo(this SystemStoryComponent self)
		{
			<RequestSystemStoryInfo>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemStoryComponentSystem.<RequestSystemStoryInfo>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendSystemStoryStatusReq>d__12))]
		public unsafe static ETTask<bool> SendSystemStoryStatusReq(this SystemStoryComponent self, SystemStoryItem item)
		{
			<SendSystemStoryStatusReq>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.item = item;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemStoryComponentSystem.<SendSystemStoryStatusReq>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendSystemStoryCompleteStoryReq>d__13))]
		public unsafe static ETTask<bool> SendSystemStoryCompleteStoryReq(this SystemStoryComponent self, int keyId, int logicId, int storyId)
		{
			<SendSystemStoryCompleteStoryReq>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.keyId = keyId;
			obj.logicId = logicId;
			obj.storyId = storyId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemStoryComponentSystem.<SendSystemStoryCompleteStoryReq>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static SystemStoryItem GetSystemStoryDataFromServer(ZoneSystemStoryItem info)
		{
			int num = 1;
			EPlaybackTime ePlaybackTime = default;
			int num2 = default;
			while (true)
			{
				EPlaybackTime ePlaybackTime2;
				switch (num)
				{
				case 3:
					if (((BeforeEnterMainUI)(((StoryPlaybackTimeBase)(((ZoneSystemStoryItem)(info)).PlayTime)).BeforeEnterMainUI)).Loading == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 10;
						break;
					}
					goto IL_0146;
				case 10:
					ePlaybackTime2 = (EPlaybackTime)2;
					goto IL_003e;
				case 0:
					num = ((((BeforeEnterMainUI)(((StoryPlaybackTimeBase)(((ZoneSystemStoryItem)(info)).PlayTime)).BeforeEnterMainUI)).Loading == 0) ? 7 : 3);
					break;
				default:
					ePlaybackTime = (EPlaybackTime)(0);
					if (((StoryPlaybackTimeBase)(((ZoneSystemStoryItem)(info)).PlayTime)).BeforeEnterMainUI != null)
					{
						num = 2;
						break;
					}
					goto IL_0181;
				case 8:
					ePlaybackTime2 = (EPlaybackTime)(4);
					goto IL_003e;
				case 7:
					ePlaybackTime2 = (EPlaybackTime)(1);
					goto IL_003e;
				case 4:
					if (num2 == (1))
					{
						num = 0;
						break;
					}
					goto IL_0146;
				case 9:
					ePlaybackTime2 = (EPlaybackTime)3;
					goto IL_003e;
				case 11:
					num = ((((BeforeEnterMainUI)(((StoryPlaybackTimeBase)(((ZoneSystemStoryItem)(info)).PlayTime)).BeforeEnterMainUI)).Loading == 0) ? 9 : 6);
					break;
				case 2:
					num2 = ((BeforeEnterMainUI)(((StoryPlaybackTimeBase)(((ZoneSystemStoryItem)(info)).PlayTime)).BeforeEnterMainUI)).Login;
					num = ((num2 != 0) ? 4 : 11);
					break;
				case 6:
					if (((BeforeEnterMainUI)(((StoryPlaybackTimeBase)(((ZoneSystemStoryItem)(info)).PlayTime)).BeforeEnterMainUI)).Loading == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 8;
						break;
					}
					goto IL_0146;
				case 5:
					{
						SystemStoryItem systemStoryItem = new SystemStoryItem();
						((SystemStoryItem)(systemStoryItem)).ID = (((ZoneSystemStoryItem)(info)).Id);
						((SystemStoryItem)(systemStoryItem)).ModuleType = (((ZoneSystemStoryItem)(info)).ModuleType);
						((SystemStoryItem)(systemStoryItem)).StoryIdType = (((ZoneSystemStoryItem)(info)).StoryIdType);
						((SystemStoryItem)(systemStoryItem)).LogicId = (((ZoneSystemStoryItem)(info)).StoryId);
						((SystemStoryItem)(systemStoryItem)).Priority = (((ZoneSystemStoryItem)(info)).Priority);
						((SystemStoryItem)(systemStoryItem)).Status = (((ZoneSystemStoryItem)(info)).Status);
						((SystemStoryItem)(systemStoryItem)).PlaybackTime = (EPlaybackTime)((int)ePlaybackTime);
						return systemStoryItem;
					}
					IL_0181:
					num = 5;
					break;
					IL_0146:
					ePlaybackTime2 = ePlaybackTime;
					goto IL_003e;
					IL_003e:
					ePlaybackTime = ePlaybackTime2;
					goto IL_0181;
				}
			}
		}

		public static SystemStoryComponent SystemStoryComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).ResidentDomainComp())).GetComponent<SystemStoryComponent>();
		}
	}
}
