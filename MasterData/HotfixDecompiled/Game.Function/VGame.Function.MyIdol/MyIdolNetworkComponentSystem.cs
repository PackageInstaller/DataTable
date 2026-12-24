namespace VGame.Function.MyIdol
{
	[FriendOf(typeof(MyIdolNetworkComponent))]
	public static class MyIdolNetworkComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_MyIdol_MyIdolNetworkComponent_ResetSystem : ResetSystem<MyIdolNetworkComponent>
		{
			protected override void Reset(MyIdolNetworkComponent self)
			{
				MyIdolNetworkComponentSystem.Reset((MyIdolNetworkComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestMyIdolFollow>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolNetworkComponent self;

			public List<int> followCharacterList;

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
					int num2;
					if (num == 0)
					{
						num2 = 1;
						goto IL_023f;
					}
					num2 = 6;
					ref NetLogContext reference2 = default;
					object obj = default;
					ref NetLogContext reference4 = default;
					object obj3 = default;
					int num4 = default;
					ZoneMyidolFollowReq zoneMyidolFollowReq = default;
					List<int> list2 = default;
					while (true)
					{
						ref NetLogContext reference3;
						object obj2;
						int num3;
						switch (num2)
						{
						default:
							num2 = ((!((PlayerComponent)(((Entity)(self)).PlayerComp())).IsStreamerAccount()) ? 1 : 3);
							continue;
						case 2:
							reference3 = ref reference2;
							obj2 = obj;
							num3 = 0;
							goto IL_016f;
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference4)))->RequestStart((string)(obj3), (num4));
							zoneMyidolFollowReq = new ZoneMyidolFollowReq();
							if (followCharacterList != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_02f9;
						case 5:
							reference3 = ref reference2;
							obj2 = obj;
							num3 = list2.Count;
							goto IL_016f;
						case 1:
						{
							<log>5__2 = NetLogContext.For((string)("MyIdol"), (ZoneClientCmd)(51445762));
							ref NetLogContext reference = ref <log>5__2;
							List<int> list = followCharacterList;
							if (list == null)
							{
								list2 = list;
								obj = "Count={0}";
								reference2 = ref reference;
								num2 = 2;
							}
							else
							{
								list2 = list;
								obj = "Count={0}";
								reference2 = ref reference;
								num2 = 5;
							}
							continue;
						}
						case 3:
							Log.LogError((string)("[MyIdol] 主播账号禁止关注角色"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_002d;
						case 4:
							{
								List<int>.Enumerator enumerator = followCharacterList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01a8:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 0;
													continue;
												}
												goto end_IL_0197;
											}
											int current = enumerator.Current;
											((RepeatedField<int>)(((ZoneMyidolFollowReq)(zoneMyidolFollowReq)).IpIds)).Add((current));
											goto IL_01a8;
											continue;
											end_IL_0197:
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
											if (num < 0)
											{
												goto IL_021f;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_021f:
										num2 = 0;
									}
								}
								goto IL_02f9;
							}
							IL_016f:
							num4 = num3;
							obj3 = obj2;
							reference4 = ref reference3;
							num2 = 0;
							continue;
							IL_02f9:
							num2 = 2;
							break;
						}
						goto IL_023f;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_023f:
					ETTask<NetworkResult<ZoneMyidolFollowResp>> eTTask = default;
					NetworkResult<ZoneMyidolFollowResp> networkResult = default;
					ZoneMyidolFollowResp zoneMyidolFollowResp = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<NetworkResult<ZoneMyidolFollowResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneMyidolFollowResp>(((uint)(51445762)), (IMsg)(zoneMyidolFollowReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneMyidolFollowResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_02cb;
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneMyidolFollowResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneMyidolFollowResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 6 : 3);
							continue;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneMyidolFollowResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02cb;
						case 7:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 6:
							zoneMyidolFollowResp = ((NetworkResult<ZoneMyidolFollowResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneMyidolFollowResp == null) ? 7 : 0);
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMyidolFollowResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((MyIdolComponent)(((MyIdolNetworkComponent)(self)).MyIdolComp())).SyncFromMyIdolFollow((ZoneMyidolFollowResp)(zoneMyidolFollowResp));
								((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((default));
								flag = (byte)(1) != 0;
								break;
							}
							IL_02cb:
							num2 = 5;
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
		private struct <RequestMyIdolMainInfo>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolNetworkComponent self;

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
					int num2 = ((num == 0) ? 3 : 4);
					ETTask<NetworkResult<ZoneMyidolMainInfoResp>> eTTask = default;
					ZoneMyidolMainInfo zoneMyidolMainInfo = default;
					NetworkResult<ZoneMyidolMainInfoResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							<log>5__2 = NetLogContext.For((string)("MyIdol"), (ZoneClientCmd)(51445761));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneMyidolMainInfoReq zoneMyidolMainInfoReq = new ZoneMyidolMainInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneMyidolMainInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneMyidolMainInfoResp>(((uint)(51445761)), (IMsg)(zoneMyidolMainInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneMyidolMainInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01aa;
						}
						case 6:
							zoneMyidolMainInfo = ((ZoneMyidolMainInfoResp)(((NetworkResult<ZoneMyidolMainInfoResp>*)((nint)(&networkResult)))->Data)).Info;
							num2 = ((zoneMyidolMainInfo != null) ? 5 : 7);
							continue;
						case 1:
							networkResult = ((ETTask<NetworkResult<ZoneMyidolMainInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneMyidolMainInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 6 : 2);
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMyidolMainInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneMyidolMainInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01aa;
						case 2:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 5:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((PlayerComponent)(((Entity)(self)).PlayerComp())).SyncMyIdolInfoFromMyIdolMainInfo((ZoneMyidolMainInfo)(zoneMyidolMainInfo));
								((MyIdolComponent)(((MyIdolNetworkComponent)(self)).MyIdolComp())).SyncFromMyIdolMainInfo((ZoneMyidolMainInfo)(zoneMyidolMainInfo));
								((MyIdolRunningComponent)(((MyIdolNetworkComponent)(self)).RunningComp())).SyncFromMyIdolMainInfo((ZoneMyidolMainInfo)(zoneMyidolMainInfo));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_01aa:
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
		private struct <RequestMyIdolSendLetter>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolNetworkComponent self;

			public cfg.ip_character.IPCharacterEnum characterIP;

			public int tagID;

			public int tagNum;

			private PlayerComponent <playerComp>5__2;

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
					int num2 = ((num != 0) ? 1 : 6);
					ZoneMyidolSendLetterResp zoneMyidolSendLetterResp = default;
					NetworkResult<ZoneMyidolSendLetterResp> networkResult = default;
					ETTask<NetworkResult<ZoneMyidolSendLetterResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							zoneMyidolSendLetterResp = ((NetworkResult<ZoneMyidolSendLetterResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneMyidolSendLetterResp != null) ? 3 : 0);
							continue;
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneMyidolSendLetterResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneMyidolSendLetterResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 9 : 2);
							continue;
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 8:
							Log.LogError((string)("[MyIdol] 主播账号禁止发送应援信"));
							flag = (byte)(0) != 0;
							break;
						case 7:
						{
							<log>5__3 = NetLogContext.For((string)("MyIdol"), (ZoneClientCmd)(ExprUtility.Xor((1934582460), (1885233855))));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->RequestStart((string)("IpId={0}, TagId={1}, TagNum={2}"), ((int)characterIP), (tagID), (tagNum));
							ZoneMyidolSendLetterReq zoneMyidolSendLetterReq = new ZoneMyidolSendLetterReq();
							((ZoneMyidolSendLetterReq)(zoneMyidolSendLetterReq)).IpId = ((int)characterIP);
							((ZoneMyidolSendLetterReq)(zoneMyidolSendLetterReq)).TagId = (tagID);
							((ZoneMyidolSendLetterReq)(zoneMyidolSendLetterReq)).Num = (tagNum);
							ZoneMyidolSendLetterReq zoneMyidolSendLetterReq2 = zoneMyidolSendLetterReq;
							eTTask = ((ETTask<NetworkResult<ZoneMyidolSendLetterResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneMyidolSendLetterResp>(((uint)ExprUtility.Xor((1934582460), (1885233855))), (IMsg)(zoneMyidolSendLetterReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneMyidolSendLetterResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0266;
						}
						default:
							<playerComp>5__2 = ((Entity)(self)).PlayerComp();
							num2 = (((PlayerComponent)(<playerComp>5__2)).IsStreamerAccount() ? 8 : 7);
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMyidolSendLetterResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneMyidolSendLetterResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0266;
						case 9:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 3:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveSuccess();
								int item = ((PlayerComponent)(<playerComp>5__2)).GetAccountExp().Item1;
								((PlayerComponent)(<playerComp>5__2)).SyncMyIdolInfoFromMyIdolSendLetter((ZoneMyidolSendLetterResp)(zoneMyidolSendLetterResp));
								((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_MyIdolSendLetter
								{
									PrevExp = item,
									PrevLevel = ((ZoneMyidolSendLetterResp)(zoneMyidolSendLetterResp)).PreLevel,
									NextExp = ((ZoneMyidolSendLetterResp)(zoneMyidolSendLetterResp)).CurLevelExp,
									NextLevel = ((ZoneMyidolSendLetterResp)(zoneMyidolSendLetterResp)).NewLevel
								}));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0266:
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
					<playerComp>5__2 = null;
					<log>5__3 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<playerComp>5__2 = null;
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
		private struct <RequestMyIdolStreamerGet>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<StreamerGetLetterResult> <>t__builder;

			public MyIdolNetworkComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StreamerGetLetterResult streamerGetLetterResult;
				try
				{
					int num2 = ((num == 0) ? 7 : 9);
					ZoneStreamerMyidolGetResp zoneStreamerMyidolGetResp = default;
					NetworkResult<ZoneStreamerMyidolGetResp> networkResult = default;
					ETTask<NetworkResult<ZoneStreamerMyidolGetResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							zoneStreamerMyidolGetResp = ((NetworkResult<ZoneStreamerMyidolGetResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneStreamerMyidolGetResp != null) ? 4 : 8);
							continue;
						case 1:
						{
							<log>5__2 = NetLogContext.For((string)("MyIdol"), (ZoneClientCmd)(ExprUtility.Multiply((31434223), (-284832437))));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneStreamerMyidolGetReq zoneStreamerMyidolGetReq = new ZoneStreamerMyidolGetReq();
							eTTask = ((ETTask<NetworkResult<ZoneStreamerMyidolGetResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneStreamerMyidolGetResp>(((uint)(51445765)), (IMsg)(zoneStreamerMyidolGetReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneStreamerMyidolGetResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0289;
						}
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneStreamerMyidolGetResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneStreamerMyidolGetResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 2 : 3);
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<StreamerGetLetterResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneStreamerMyidolGetResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = (((PlayerComponent)(((Entity)(self)).PlayerComp())).IsStreamerAccount() ? 1 : 6);
							continue;
						case 8:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							streamerGetLetterResult = new StreamerGetLetterResult
							{
								Success = ((byte)(0) != 0)
							};
							break;
						case 6:
							Log.LogError((string)("[MyIdol] 非主播账号禁止收取应援信"));
							streamerGetLetterResult = new StreamerGetLetterResult
							{
								Success = ((byte)(0) != 0)
							};
							break;
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							streamerGetLetterResult = new StreamerGetLetterResult
							{
								Success = ((byte)(0) != 0)
							};
							break;
						case 7:
							eTTask = (ETTask<NetworkResult<ZoneStreamerMyidolGetResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0289;
						case 4:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								streamerGetLetterResult = new StreamerGetLetterResult
								{
									Success = ((byte)(1) != 0),
									Letters = ServerDataConverter.ToList((IEnumerable<MyidolTagDistributionItem>)(((ZoneStreamerMyidolGetResp)(zoneStreamerMyidolGetResp)).TagDistribution), (Func<MyidolTagDistributionItem, SupportLetterData>)(new Func<MyidolTagDistributionItem, SupportLetterData>(MyIdolRunningComponentSystem.GetSupportLetterDataFromServer))),
									LetterCount = ((ZoneStreamerMyidolGetResp)(zoneStreamerMyidolGetResp)).LetterNum
								};
								break;
							}
							IL_0289:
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
					((ETAsyncTaskMethodBuilder<StreamerGetLetterResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<StreamerGetLetterResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((streamerGetLetterResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<StreamerGetLetterResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestMyIdolStreamerReward>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<StreamGetRewardResult> <>t__builder;

			public MyIdolNetworkComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StreamGetRewardResult streamGetRewardResult;
				try
				{
					int num2 = ((num != 0) ? 1 : 6);
					ETTask<NetworkResult<ZoneStreamerMyidolRewardResp>> eTTask = default;
					ZoneStreamerMyidolRewardResp zoneStreamerMyidolRewardResp = default;
					NetworkResult<ZoneStreamerMyidolRewardResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
						{
							<log>5__2 = NetLogContext.For((string)("MyIdol"), (ZoneClientCmd)(0x28A608B9 ^ 733415615));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneStreamerMyidolRewardReq zoneStreamerMyidolRewardReq = new ZoneStreamerMyidolRewardReq();
							eTTask = ((ETTask<NetworkResult<ZoneStreamerMyidolRewardResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneStreamerMyidolRewardResp>(((uint)(0x28A608B9 ^ 733415615)), (IMsg)(zoneStreamerMyidolRewardReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneStreamerMyidolRewardResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0112;
						}
						case 0:
							zoneStreamerMyidolRewardResp = ((NetworkResult<ZoneStreamerMyidolRewardResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneStreamerMyidolRewardResp == null) ? 9 : 8);
							continue;
						case 7:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							streamGetRewardResult = new StreamGetRewardResult
							{
								Success = ((byte)(0) != 0)
							};
							break;
						default:
							num2 = ((!((PlayerComponent)(((Entity)(self)).PlayerComp())).IsStreamerAccount()) ? 4 : 2);
							continue;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<StreamGetRewardResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneStreamerMyidolRewardResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneStreamerMyidolRewardResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0112;
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneStreamerMyidolRewardResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneStreamerMyidolRewardResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 7 : 0);
							continue;
						case 4:
							Log.LogError((string)("[MyIdol] 非主播账号禁止领取奖励"));
							streamGetRewardResult = new StreamGetRewardResult
							{
								Success = ((byte)(0) != 0)
							};
							break;
						case 9:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							streamGetRewardResult = new StreamGetRewardResult
							{
								Success = ((byte)(0) != 0)
							};
							break;
						case 8:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((MyIdolRunningComponent)(((MyIdolNetworkComponent)(self)).RunningComp())).SyncFromMyIdolStreamerReward((ZoneStreamerMyidolRewardResp)(zoneStreamerMyidolRewardResp));
								((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((default));
								streamGetRewardResult = new StreamGetRewardResult
								{
									Success = ((byte)(1) != 0),
									ReachRewardLimit = ((ZoneStreamerMyidolRewardResp)(zoneStreamerMyidolRewardResp)).MaxRewardLevel,
									AwardNotify = ((ZoneStreamerMyidolRewardResp)(zoneStreamerMyidolRewardResp)).AwardNotify
								};
								break;
							}
							IL_0112:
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
					((ETAsyncTaskMethodBuilder<StreamGetRewardResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<StreamGetRewardResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((streamGetRewardResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<StreamGetRewardResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestMyIdolWear>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolNetworkComponent self;

			public cfg.ip_character.IPCharacterEnum characterIP;

			public bool wearMedal;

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
					NetworkResult<ZoneMyidolWearMedalResp> networkResult = default;
					ETTask<NetworkResult<ZoneMyidolWearMedalResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 1:
							num2 = ((((NetworkResult<ZoneMyidolWearMedalResp>*)((nint)(&networkResult)))->Data == null) ? 3 : 6);
							continue;
						case 4:
							Log.LogError((string)("[MyIdol] 主播账号禁止佩戴粉丝牌"));
							flag = (byte)(0) != 0;
							break;
						case 7:
						{
							<log>5__2 = NetLogContext.For((string)("MyIdol"), (ZoneClientCmd)(51445764));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("IpId={0}, WearMedal={1}"), ((int)characterIP), ((wearMedal ? ((byte)1) : ((byte)0))) != 0);
							ZoneMyidolWearMedalReq zoneMyidolWearMedalReq = new ZoneMyidolWearMedalReq();
							((ZoneMyidolWearMedalReq)(zoneMyidolWearMedalReq)).IpId = ((int)characterIP);
							((ZoneMyidolWearMedalReq)(zoneMyidolWearMedalReq)).Wear = ((wearMedal ? ((byte)1) : ((byte)0))) != 0;
							ZoneMyidolWearMedalReq zoneMyidolWearMedalReq2 = zoneMyidolWearMedalReq;
							eTTask = ((ETTask<NetworkResult<ZoneMyidolWearMedalResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneMyidolWearMedalResp>(((uint)51445764), (IMsg)(zoneMyidolWearMedalReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneMyidolWearMedalResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0290;
						}
						case 8:
							networkResult = ((ETTask<NetworkResult<ZoneMyidolWearMedalResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneMyidolWearMedalResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 1 : 9);
							continue;
						default:
							num2 = ((!((PlayerComponent)(((Entity)(self)).PlayerComp())).IsStreamerAccount()) ? 7 : 4);
							continue;
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneMyidolWearMedalResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0290;
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMyidolWearMedalResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((MyIdolComponent)(((MyIdolNetworkComponent)(self)).MyIdolComp())).SyncFromMyIdolWear((cfg.ip_character.IPCharacterEnum)((int)characterIP), ((wearMedal ? ((byte)1) : ((byte)0))) != 0);
								((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_MyIdolWearMedal
								{
									CharacterIP = characterIP,
									WearMedal = wearMedal
								}));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0290:
							num2 = 8;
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

		[EntitySystem]
		private static void Reset(this MyIdolNetworkComponent self)
		{
		}

		[AsyncStateMachine(typeof(<RequestMyIdolMainInfo>d__1))]
		public unsafe static ETTask<bool> RequestMyIdolMainInfo(this MyIdolNetworkComponent self)
		{
			<RequestMyIdolMainInfo>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(MyIdolNetworkComponentSystem.<RequestMyIdolMainInfo>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestMyIdolFollow>d__2))]
		public unsafe static ETTask<bool> RequestMyIdolFollow(this MyIdolNetworkComponent self, List<int> followCharacterList)
		{
			<RequestMyIdolFollow>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.followCharacterList = followCharacterList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(MyIdolNetworkComponentSystem.<RequestMyIdolFollow>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestMyIdolWear>d__3))]
		public unsafe static ETTask<bool> RequestMyIdolWear(this MyIdolNetworkComponent self, cfg.ip_character.IPCharacterEnum characterIP, bool wearMedal)
		{
			<RequestMyIdolWear>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.characterIP = characterIP;
			obj.wearMedal = wearMedal;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(MyIdolNetworkComponentSystem.<RequestMyIdolWear>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestMyIdolSendLetter>d__4))]
		public unsafe static ETTask<bool> RequestMyIdolSendLetter(this MyIdolNetworkComponent self, cfg.ip_character.IPCharacterEnum characterIP, int tagID, int tagNum)
		{
			<RequestMyIdolSendLetter>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.characterIP = characterIP;
			obj.tagID = tagID;
			obj.tagNum = tagNum;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(MyIdolNetworkComponentSystem.<RequestMyIdolSendLetter>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestMyIdolStreamerGet>d__5))]
		public unsafe static ETTask<StreamerGetLetterResult> RequestMyIdolStreamerGet(this MyIdolNetworkComponent self)
		{
			<RequestMyIdolStreamerGet>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<StreamerGetLetterResult>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<StreamerGetLetterResult>*)((nint)(&obj.<>t__builder)))->Start(ref *(MyIdolNetworkComponentSystem.<RequestMyIdolStreamerGet>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<StreamerGetLetterResult>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestMyIdolStreamerReward>d__6))]
		public unsafe static ETTask<StreamGetRewardResult> RequestMyIdolStreamerReward(this MyIdolNetworkComponent self)
		{
			<RequestMyIdolStreamerReward>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<StreamGetRewardResult>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<StreamGetRewardResult>*)((nint)(&obj.<>t__builder)))->Start(ref *(MyIdolNetworkComponentSystem.<RequestMyIdolStreamerReward>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<StreamGetRewardResult>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
