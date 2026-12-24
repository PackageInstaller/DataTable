namespace VGame.Function.Mail
{
	[FriendOf(typeof(MailNetworkComponent))]
	public static class MailNetworkComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_Mail_MailNetworkComponent_ResetSystem : ResetSystem<MailNetworkComponent>
		{
			protected override void Reset(MailNetworkComponent self)
			{
				MailNetworkComponentSystem.Reset((MailNetworkComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<MailData> <>9__3_0;

			public static Action<MailData> <>9__6_0;

			internal void <RecvMailAttachments>b__3_0(MailData mail)
			{
				((MailData)(mail)).RecvStatus = (1);
				((MailData)(mail)).ReadStatus = (1);
				mail.ShowAttachment = mail.Attachment;
			}

			internal void <CollectMail>b__6_0(MailData m)
			{
				((MailData)(m)).IsCollected = (1);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CollectMail>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MailComponent self;

			public ulong mailId;

			public int mailType;

			private Scene <scene>5__2;

			private MailData <mail>5__3;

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
					if (num == 0)
					{
						goto IL_0090;
					}
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_002d;
						default:
							<scene>5__2 = ((Entity)(self)).ClientScene();
							if (<scene>5__2 == null)
							{
								goto IL_0066;
							}
							break;
						}
						goto IL_0090;
						IL_0066:
						num2 = 0;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_065e:
					flag = 0 switch
					{
						_ => (byte)(0) != 0, 
					};
					goto end_IL_0024;
					IL_0090:
					try
					{
						num2 = ((num == 0) ? 9 : 10);
						NetworkComponent networkComponent = default;
						ETTask<NetworkResult<ZoneMailCollectResp>> eTTask = default;
						NetworkResult<ZoneMailCollectResp> networkResult = default;
						MailComponent mailComponent2 = default;
						long num4 = default;
						Action<MailData> action2 = default;
						EventDispatcherComponent eventDispatcherComponent = default;
						string text = default;
						while (true)
						{
							MailComponent mailComponent;
							long num3;
							Action<MailData> action;
							switch (num2)
							{
							case 7:
								networkComponent = ((Entity)(<scene>5__2)).GetComponent<NetworkComponent>();
								num2 = ((networkComponent != null) ? 21 : 11);
								continue;
							case 18:
								num2 = ((((MailComponent)(self)).FindByMailIdAndType((mailId), (2)) != null) ? 25 : 7);
								continue;
							case 20:
								flag = (byte)(0) != 0;
								goto end_IL_0090;
							case 12:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMailCollectResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 24:
								if (((NetworkResult<ZoneMailCollectResp>*)((nint)(&networkResult)))->Data != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0462;
							case 17:
								((MailComponent)(mailComponent2)).ForEachByMailId(((ulong)num4), (Action<MailData>)(action2));
								((ETTask<bool>)(((MailNetworkComponent)(((MailComponent)(self)).NetworkComp())).RefreshMailList((2)))).Coroutine();
								eventDispatcherComponent = ((Entity)(<scene>5__2)).GetComponent<EventDispatcherComponent>();
								if (eventDispatcherComponent != null)
								{
									num2 = 19;
									continue;
								}
								goto IL_0502;
							case 0:
								if (((ZoneMailCollectResp)(((NetworkResult<ZoneMailCollectResp>*)((nint)(&networkResult)))->Data)).RetInfo != null)
								{
									num2 = 8;
									continue;
								}
								goto IL_0462;
							case 4:
								if (!text.Contains("already"))
								{
									num2 = 16;
									continue;
								}
								goto IL_017b;
							default:
								<mail>5__3 = ((MailComponent)(self)).FindByMailId((mailId));
								if (<mail>5__3 != null)
								{
									num2 = 14;
									continue;
								}
								goto IL_047f;
							case 26:
								if (<mail>5__3 != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_028d;
							case 16:
								if (text.Contains("collected"))
								{
									goto IL_017b;
								}
								goto IL_0462;
							case 1:
								((MailData)(<mail>5__3)).IsCollected = (ExprUtility.Xor((-2097817526), (-2097817525)));
								goto IL_028d;
							case 13:
								((MailData)(<mail>5__3)).IsCollected = (1);
								goto IL_0456;
							case 2:
								flag = (byte)(0) != 0;
								goto end_IL_0090;
							case 11:
								flag = (byte)(0) != 0;
								goto end_IL_0090;
							case 15:
								mailComponent = mailComponent2;
								num3 = num4;
								action = (<>c.<>9__6_0 = (MailData m) =>
								{
									((MailData)(m)).IsCollected = (1);
								});
								goto IL_05ed;
							case 9:
								eTTask = (ETTask<NetworkResult<ZoneMailCollectResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_04c2;
							case 23:
								networkResult = ((ETTask<NetworkResult<ZoneMailCollectResp>>)(eTTask)).GetResult();
								num2 = (((NetworkResult<ZoneMailCollectResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 5 : 24);
								continue;
							case 3:
								flag = (byte)(1) != 0;
								goto end_IL_0090;
							case 6:
								flag = (byte)(0) != 0;
								goto end_IL_0090;
							case 14:
								if (((MailData)(<mail>5__3)).IsCollected == ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num2 = 2;
									continue;
								}
								goto IL_047f;
							case 5:
								mailComponent = self;
								num3 = (long)mailId;
								action = <>c.<>9__6_0;
								if (action == null)
								{
									action2 = action;
									num4 = num3;
									mailComponent2 = mailComponent;
									num2 = 15;
									continue;
								}
								goto IL_05ed;
							case 19:
								((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
								goto IL_0502;
							case 8:
								text = ((ZoneMailCollectResp)(((NetworkResult<ZoneMailCollectResp>*)((nint)(&networkResult)))->Data)).RetInfo.ToString();
								if (!text.Contains("已收藏"))
								{
									num2 = 4;
									continue;
								}
								goto IL_017b;
							case 21:
							{
								ZoneMailCollectReq zoneMailCollectReq = new ZoneMailCollectReq();
								((ZoneMailCollectReq)(zoneMailCollectReq)).Type = (mailType);
								((ZoneMailCollectReq)(zoneMailCollectReq)).MailId = (mailId);
								ZoneMailCollectReq zoneMailCollectReq2 = zoneMailCollectReq;
								eTTask = ((ETTask<NetworkResult<ZoneMailCollectResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneMailCollectResp>(((uint)ExprUtility.Xor((-379946823), (-364238657))), (IMsg)(zoneMailCollectReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneMailCollectResp>>)(eTTask)).IsCompleted)
								{
									num2 = 12;
									continue;
								}
								goto IL_04c2;
							}
							case 25:
								if (<mail>5__3 != null)
								{
									num2 = 13;
									continue;
								}
								goto IL_0456;
							case 22:
								{
									<mail>5__3 = null;
									break;
								}
								IL_017b:
								num2 = 26;
								continue;
								IL_0502:
								num2 = 3;
								continue;
								IL_04c2:
								num2 = 23;
								continue;
								IL_05ed:
								action2 = action;
								num4 = num3;
								mailComponent2 = mailComponent;
								num2 = 17;
								continue;
								IL_0456:
								num2 = 6;
								continue;
								IL_028d:
								num2 = 20;
								continue;
								IL_0462:
								num2 = 22;
								continue;
								IL_047f:
								num2 = 18;
								continue;
							}
							break;
						}
						goto IL_065e;
						end_IL_0090:;
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							Log.Error((string)(ZString.Format((string)("邮件收藏异常: {0}"), (Exception)(ex2))));
							break;
						}
						}
						goto IL_065e;
					}
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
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
		private struct <DeleteMail>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MailComponent self;

			public int mailType;

			public List<ulong> mailIdList;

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
						goto IL_0064;
					}
					switch (0)
					{
					}
					Scene scene = ((Entity)(self)).ClientScene();
					if (scene != null)
					{
						goto IL_0064;
					}
					goto end_IL_0024;
					IL_0064:
					try
					{
						int num2 = ((num == 0) ? 0 : 4);
						ETTask<NetworkResult<ZoneMailDeleteResp>> eTTask = default;
						NetworkComponent networkComponent = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMailDeleteResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								eTTask = (ETTask<NetworkResult<ZoneMailDeleteResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_010f;
							default:
								networkComponent = ((Entity)(scene)).GetComponent<NetworkComponent>();
								if (networkComponent != null)
								{
									num2 = 1;
									continue;
								}
								break;
							case 2:
							{
								NetworkResult<ZoneMailDeleteResp> networkResult = ((ETTask<NetworkResult<ZoneMailDeleteResp>>)(eTTask)).GetResult();
								if (((NetworkResult<ZoneMailDeleteResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
								{
									num2 = 5;
									continue;
								}
								break;
							}
							case 1:
							{
								ZoneMailDeleteReq zoneMailDeleteReq = new ZoneMailDeleteReq();
								((ZoneMailDeleteReq)(zoneMailDeleteReq)).Type = (mailType);
								ZoneMailDeleteReq zoneMailDeleteReq2 = zoneMailDeleteReq;
								((RepeatedField<ulong>)(((ZoneMailDeleteReq)(zoneMailDeleteReq2)).MailIdList)).AddRange((IEnumerable<ulong>)(mailIdList));
								eTTask = ((ETTask<NetworkResult<ZoneMailDeleteResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneMailDeleteResp>(((uint)51400708), (IMsg)(zoneMailDeleteReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneMailDeleteResp>>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_010f;
							}
							case 5:
								{
									List<ulong>.Enumerator enumerator = mailIdList.GetEnumerator();
									try
									{
										while (true)
										{
											IL_020e:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 0:
													if (!enumerator.MoveNext())
													{
														goto end_IL_01fd;
													}
													num2 = 1;
													continue;
												}
												ulong current = enumerator.Current;
												((MailComponent)(self)).RemoveByMailId((current));
												goto IL_020e;
												continue;
												end_IL_01fd:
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
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
										((MailComponent)(self)).RefreshMailRedPoint();
										MailNetworkComponentSystem.UpdateMailListUI((MailComponent)(self));
										break;
									}
									break;
								}
								IL_010f:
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
						default:
						{
							Exception ex2 = ex;
							Log.Error((string)(ZString.Format((string)("删除邮件异常: {0}"), (Exception)(ex2))));
							break;
						}
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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
		private struct <GetMailCount>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneMailGetCntResp> <>t__builder;

			public MailComponent self;

			public bool checkRedPoint;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneMailGetCntResp zoneMailGetCntResp;
				try
				{
					if (num == 0)
					{
						goto IL_0073;
					}
					int num2 = 1;
					Scene scene = default;
					while (true)
					{
						switch (num2)
						{
						default:
							scene = ((Entity)(self)).ClientScene();
							if (scene == null)
							{
								goto IL_0062;
							}
							break;
						case 0:
							zoneMailGetCntResp = null;
							goto end_IL_002d;
						}
						goto IL_0073;
						IL_0062:
						num2 = 0;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_0073:
					try
					{
						num2 = ((num != 0) ? 4 : 5);
						ETTask<NetworkResult<ZoneMailGetCntResp>> eTTask = default;
						NetworkResult<ZoneMailGetCntResp> networkResult = default;
						NetworkComponent networkComponent = default;
						while (true)
						{
							switch (num2)
							{
							case 6:
								zoneMailGetCntResp = null;
								goto end_IL_0024;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<ZoneMailGetCntResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMailGetCntResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 5:
								eTTask = (ETTask<NetworkResult<ZoneMailGetCntResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00b6;
							case 3:
								zoneMailGetCntResp = ((NetworkResult<ZoneMailGetCntResp>*)((nint)(&networkResult)))->Data;
								goto end_IL_0024;
							case 0:
							{
								ZoneMailGetCntReq zoneMailGetCntReq = new ZoneMailGetCntReq();
								((ZoneMailGetCntReq)(zoneMailGetCntReq)).CheckRedPoint = ((checkRedPoint ? ((byte)1) : ((byte)0))) != 0;
								ZoneMailGetCntReq zoneMailGetCntReq2 = zoneMailGetCntReq;
								eTTask = ((ETTask<NetworkResult<ZoneMailGetCntResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneMailGetCntResp>(((uint)(51400709)), (IMsg)(zoneMailGetCntReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneMailGetCntResp>>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									break;
								}
								goto IL_00b6;
							}
							case 2:
								networkResult = ((ETTask<NetworkResult<ZoneMailGetCntResp>>)(eTTask)).GetResult();
								if (((NetworkResult<ZoneMailGetCntResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
								{
									num2 = 3;
									break;
								}
								goto end_IL_007c;
							default:
								{
									networkComponent = ((Entity)(scene)).GetComponent<NetworkComponent>();
									num2 = ((networkComponent == null) ? 6 : 0);
									break;
								}
								IL_00b6:
								num2 = 2;
								break;
							}
							continue;
							end_IL_007c:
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
							Log.Error((string)(ZString.Format((string)("获取邮件数量异常: {0}"), (Exception)(ex2))));
							break;
						}
						}
					}
					zoneMailGetCntResp = 0 switch
					{
						_ => (ZoneMailGetCntResp)null, 
					};
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<ZoneMailGetCntResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<ZoneMailGetCntResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneMailGetCntResp)(zoneMailGetCntResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneMailGetCntResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ModifyMailStatus>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MailComponent self;

			public int mailType;

			public ulong mailId;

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
						goto IL_0064;
					}
					switch (0)
					{
					}
					Scene scene = ((Entity)(self)).ClientScene();
					if (scene != null)
					{
						goto IL_0064;
					}
					goto end_IL_0024;
					IL_0064:
					try
					{
						int num2 = ((num != 0) ? 3 : 6);
						ETTask<NetworkResult<ZoneMailModifyStatusResp>> eTTask = default;
						NetworkComponent networkComponent = default;
						MailData mailData = default;
						while (true)
						{
							switch (num2)
							{
							case 6:
								eTTask = (ETTask<NetworkResult<ZoneMailModifyStatusResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0098;
							case 5:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMailModifyStatusResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 4:
							{
								ZoneMailModifyStatusReq zoneMailModifyStatusReq = new ZoneMailModifyStatusReq();
								((ZoneMailModifyStatusReq)(zoneMailModifyStatusReq)).Type = (mailType);
								((ZoneMailModifyStatusReq)(zoneMailModifyStatusReq)).MailId = (mailId);
								ZoneMailModifyStatusReq zoneMailModifyStatusReq2 = zoneMailModifyStatusReq;
								eTTask = ((ETTask<NetworkResult<ZoneMailModifyStatusResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneMailModifyStatusResp>(((uint)(51400706)), (IMsg)(zoneMailModifyStatusReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneMailModifyStatusResp>>)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_0098;
							}
							case 1:
							{
								NetworkResult<ZoneMailModifyStatusResp> networkResult = ((ETTask<NetworkResult<ZoneMailModifyStatusResp>>)(eTTask)).GetResult();
								if (((NetworkResult<ZoneMailModifyStatusResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							default:
								networkComponent = ((Entity)(scene)).GetComponent<NetworkComponent>();
								if (networkComponent == null)
								{
									break;
								}
								num2 = 4;
								continue;
							case 2:
								mailData = ((MailComponent)(self)).FindByMailId((mailId));
								if (mailData != null)
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								{
									((MailData)(mailData)).ReadStatus = (1);
									break;
								}
								IL_0098:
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
						default:
						{
							Exception ex2 = ex;
							Log.Error((string)(ZString.Format((string)("修改邮件状态异常: {0}"), (Exception)(ex2))));
							break;
						}
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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
		private struct <RecvMailAttachments>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MailComponent self;

			public int mailType;

			public List<ulong> mailIdList;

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
						goto IL_0064;
					}
					switch (0)
					{
					}
					Scene scene = ((Entity)(self)).ClientScene();
					if (scene != null)
					{
						goto IL_0064;
					}
					goto end_IL_0024;
					IL_0064:
					try
					{
						int num2 = ((num == 0) ? 2 : 7);
						NetworkResult<ZoneMailRecvAttachmentsResp> networkResult = default;
						ETTask<NetworkResult<ZoneMailRecvAttachmentsResp>> eTTask = default;
						ZoneMailRecvAttachmentsResp zoneMailRecvAttachmentsResp2 = default;
						NetworkComponent networkComponent = default;
						RepeatedField<ulong> repeatedField = default;
						object obj = default;
						Action<MailData> action2 = default;
						long num4 = default;
						MailComponent mailComponent2 = default;
						ZoneMailRecvAttachmentsResp zoneMailRecvAttachmentsResp3 = default;
						object obj4 = default;
						AwardNotify awardNotify = default;
						while (true)
						{
							object obj2;
							switch (num2)
							{
							case 5:
								networkResult = ((ETTask<NetworkResult<ZoneMailRecvAttachmentsResp>>)(eTTask)).GetResult();
								if (((NetworkResult<ZoneMailRecvAttachmentsResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
								{
									num2 = 9;
									continue;
								}
								goto end_IL_006d;
							case 9:
							{
								ZoneMailRecvAttachmentsResp zoneMailRecvAttachmentsResp = ((NetworkResult<ZoneMailRecvAttachmentsResp>*)((nint)(&networkResult)))->Data;
								if (zoneMailRecvAttachmentsResp == null)
								{
									zoneMailRecvAttachmentsResp2 = zoneMailRecvAttachmentsResp;
									num2 = 4;
								}
								else
								{
									zoneMailRecvAttachmentsResp2 = zoneMailRecvAttachmentsResp;
									num2 = 6;
								}
								continue;
							}
							case 6:
								obj2 = ((ZoneMailRecvAttachmentsResp)(zoneMailRecvAttachmentsResp2)).MailIdList;
								goto IL_025d;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMailRecvAttachmentsResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								networkComponent = ((Entity)(scene)).GetComponent<NetworkComponent>();
								if (networkComponent != null)
								{
									num2 = 1;
									continue;
								}
								goto end_IL_006d;
							case 0:
								repeatedField = (RepeatedField<ulong>)obj;
								if (repeatedField != null)
								{
									num2 = 8;
									continue;
								}
								break;
							case 4:
								obj2 = null;
								goto IL_025d;
							case 1:
							{
								ZoneMailRecvAttachmentsReq zoneMailRecvAttachmentsReq = new ZoneMailRecvAttachmentsReq();
								((ZoneMailRecvAttachmentsReq)(zoneMailRecvAttachmentsReq)).Type = (mailType);
								ZoneMailRecvAttachmentsReq zoneMailRecvAttachmentsReq2 = zoneMailRecvAttachmentsReq;
								((RepeatedField<ulong>)(((ZoneMailRecvAttachmentsReq)(zoneMailRecvAttachmentsReq2)).MailIdList)).AddRange((IEnumerable<ulong>)(mailIdList));
								eTTask = ((ETTask<NetworkResult<ZoneMailRecvAttachmentsResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneMailRecvAttachmentsResp>(((uint)(0x330352BC ^ 806552255)), (IMsg)(zoneMailRecvAttachmentsReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneMailRecvAttachmentsResp>>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0140;
							}
							case 2:
								eTTask = (ETTask<NetworkResult<ZoneMailRecvAttachmentsResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0140;
							case 8:
								{
									IEnumerator<ulong> enumerator = repeatedField.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0296:
											num2 = 2;
											while (true)
											{
												MailComponent mailComponent;
												long num3;
												Action<MailData> action;
												switch (num2)
												{
												case 0:
													goto IL_02a1;
												default:
												{
													ulong current = enumerator.Current;
													mailComponent = self;
													num3 = (long)current;
													action = <>c.<>9__3_0;
													if (action == null)
													{
														action2 = action;
														num4 = num3;
														mailComponent2 = mailComponent;
														num2 = 3;
														continue;
													}
													break;
												}
												case 2:
													if (!enumerator.MoveNext())
													{
														goto end_IL_027d;
													}
													num2 = 1;
													continue;
												case 3:
													mailComponent = mailComponent2;
													num3 = num4;
													action = (<>c.<>9__3_0 = (MailData mail) =>
													{
														((MailData)(mail)).RecvStatus = (1);
														((MailData)(mail)).ReadStatus = (1);
														mail.ShowAttachment = mail.Attachment;
													});
													break;
												}
												action2 = action;
												num4 = num3;
												mailComponent2 = mailComponent;
												num2 = 0;
												continue;
												IL_02a1:
												((MailComponent)(mailComponent2)).ForEachByMailId(((ulong)num4), (Action<MailData>)(action2));
												goto IL_0296;
												continue;
												end_IL_027d:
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
									break;
								}
								IL_025d:
								obj = obj2;
								num2 = 0;
								continue;
								IL_0140:
								num2 = 5;
								continue;
							}
							num2 = 4;
							while (true)
							{
								object obj3;
								switch (num2)
								{
								default:
								{
									((MailComponent)(self)).RefreshMailRedPoint();
									MailNetworkComponentSystem.UpdateMailListUI((MailComponent)(self));
									ZoneMailRecvAttachmentsResp zoneMailRecvAttachmentsResp4 = ((NetworkResult<ZoneMailRecvAttachmentsResp>*)((nint)(&networkResult)))->Data;
									if (zoneMailRecvAttachmentsResp4 == null)
									{
										zoneMailRecvAttachmentsResp3 = zoneMailRecvAttachmentsResp4;
										num2 = 5;
									}
									else
									{
										zoneMailRecvAttachmentsResp3 = zoneMailRecvAttachmentsResp4;
										num2 = 2;
									}
									continue;
								}
								case 6:
									if (obj4 != null)
									{
										num2 = 3;
										continue;
									}
									goto end_IL_036e;
								case 5:
									obj3 = null;
									break;
								case 3:
								{
									EventSystem eventSystem = Singleton<EventSystem>.Instance;
									Scene scene2 = ((Entity)(self)).ClientScene();
									Evt_ShowAwardNotifyUI evt_ShowAwardNotifyUI = new Evt_ShowAwardNotifyUI
									{
										AwardItems = ((AwardNotify)(((ZoneMailRecvAttachmentsResp)(((NetworkResult<ZoneMailRecvAttachmentsResp>*)((nint)(&networkResult)))->Data)).AwardNotify)).AwardItem
									};
									TraceRt.ViewEnter((295829028));
									((EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_ShowAwardNotifyUI));
									TraceRt.ViewExit();
									goto end_IL_036e;
								}
								case 2:
								{
									AwardNotify awardNotify2 = ((ZoneMailRecvAttachmentsResp)(zoneMailRecvAttachmentsResp3)).AwardNotify;
									if (awardNotify2 == null)
									{
										awardNotify = awardNotify2;
										num2 = 1;
									}
									else
									{
										awardNotify = awardNotify2;
										num2 = 0;
									}
									continue;
								}
								case 0:
									obj3 = ((AwardNotify)(awardNotify)).AwardItem;
									break;
								case 1:
									obj3 = null;
									break;
								}
								obj4 = obj3;
								num2 = 6;
								continue;
								end_IL_036e:
								break;
							}
							break;
							continue;
							end_IL_006d:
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
							Log.Error((string)(ZString.Format((string)("领取邮件附件异常: {0}"), (Exception)(ex2))));
							break;
						}
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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
		private struct <RefreshMailList>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MailNetworkComponent self;

			public int mailType;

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
					if (num == 0)
					{
						goto IL_0086;
					}
					int num2 = 1;
					Scene scene = default;
					while (true)
					{
						switch (num2)
						{
						default:
							scene = ((Entity)(self)).ClientScene();
							if (scene == null)
							{
								goto IL_0062;
							}
							break;
						case 0:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_002d;
						}
						goto IL_0086;
						IL_0062:
						num2 = 0;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_0086:
					try
					{
						num2 = ((num == 0) ? 2 : 5);
						ETTask<NetworkResult<ZoneMailGetListResp>> eTTask = default;
						NetworkComponent networkComponent = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMailGetListResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 4:
							{
								ZoneMailGetListReq zoneMailGetListReq = new ZoneMailGetListReq();
								((ZoneMailGetListReq)(zoneMailGetListReq)).Type = (mailType);
								ZoneMailGetListReq zoneMailGetListReq2 = zoneMailGetListReq;
								eTTask = ((ETTask<NetworkResult<ZoneMailGetListResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneMailGetListResp>(((uint)(51400705)), (IMsg)(zoneMailGetListReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneMailGetListResp>>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_017e;
							}
							default:
								networkComponent = ((Entity)(scene)).GetComponent<NetworkComponent>();
								num2 = ((networkComponent == null) ? 0 : 4);
								continue;
							case 0:
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							case 2:
								eTTask = (ETTask<NetworkResult<ZoneMailGetListResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_017e;
							case 1:
								{
									NetworkResult<ZoneMailGetListResp> networkResult = ((ETTask<NetworkResult<ZoneMailGetListResp>>)(eTTask)).GetResult();
									flag = ((NetworkResult<ZoneMailGetListResp>*)((nint)(&networkResult)))->IsCompleteSuccess;
									break;
								}
								IL_017e:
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
						default:
						{
							Exception ex2 = ex;
							Log.Error((string)(ZString.Format((string)("重新获取邮件列表异常: {0}"), (Exception)(ex2))));
							break;
						}
						}
						goto IL_0266;
					}
					goto end_IL_0024;
					IL_0266:
					flag = 0 switch
					{
						_ => (byte)(0) != 0, 
					};
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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
		private struct <RequestSystemMailList>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MailNetworkComponent self;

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
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((MailNetworkComponent)(self)).RefreshMailList((ExprUtility.Xor((-2097817526), (-2097817525)))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0092;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0092;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0092:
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
		private static void Reset(this MailNetworkComponent self)
		{
		}

		[AsyncStateMachine(typeof(<RequestSystemMailList>d__1))]
		public unsafe static ETTask<bool> RequestSystemMailList(this MailNetworkComponent self)
		{
			<RequestSystemMailList>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(MailNetworkComponentSystem.<RequestSystemMailList>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ModifyMailStatus>d__2))]
		public unsafe static ETTask ModifyMailStatus(this MailComponent self, int mailType, ulong mailId)
		{
			<ModifyMailStatus>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.mailType = mailType;
			obj.mailId = mailId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MailNetworkComponentSystem.<ModifyMailStatus>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RecvMailAttachments>d__3))]
		public unsafe static ETTask RecvMailAttachments(this MailComponent self, int mailType, List<ulong> mailIdList)
		{
			<RecvMailAttachments>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.mailType = mailType;
			obj.mailIdList = mailIdList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MailNetworkComponentSystem.<RecvMailAttachments>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<DeleteMail>d__4))]
		public unsafe static ETTask DeleteMail(this MailComponent self, int mailType, List<ulong> mailIdList)
		{
			<DeleteMail>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.mailType = mailType;
			obj.mailIdList = mailIdList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MailNetworkComponentSystem.<DeleteMail>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetMailCount>d__5))]
		public unsafe static ETTask<ZoneMailGetCntResp> GetMailCount(this MailComponent self, bool checkRedPoint = false)
		{
			<GetMailCount>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneMailGetCntResp>.Create();
			obj.self = self;
			obj.checkRedPoint = checkRedPoint;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneMailGetCntResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(MailNetworkComponentSystem.<GetMailCount>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneMailGetCntResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CollectMail>d__6))]
		public unsafe static ETTask<bool> CollectMail(this MailComponent self, int mailType, ulong mailId)
		{
			<CollectMail>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.mailType = mailType;
			obj.mailId = mailId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(MailNetworkComponentSystem.<CollectMail>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshMailList>d__7))]
		public unsafe static ETTask<bool> RefreshMailList(this MailNetworkComponent self, int mailType)
		{
			<RefreshMailList>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.mailType = mailType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(MailNetworkComponentSystem.<RefreshMailList>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void UpdateMailListUI(MailComponent self)
		{
			EventDispatcherComponent eventDispatcherComponent = default;
			Scene scene = default;
						goto __obf_state_216_default;
			__obf_state_216_1:
				((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
				return;
			__obf_state_216_0:
				eventDispatcherComponent = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent != null)
				{
					goto __obf_state_216_1;
				}
				return;
			__obf_state_216_default:
				scene = ((Entity)(self)).ClientScene();
				if (scene == null)
				{
					return;
				}
				goto __obf_state_216_0;


		}
	}
}
