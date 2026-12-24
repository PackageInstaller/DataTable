namespace VGame.Function.Mail
{
	[FriendOf(typeof(MailComponent))]
	public static class MailComponentSystem
	{
		[Event(SceneType.Client)]
		public class MailListNotifyHandler : AAsyncEvent<Evt_MailListNotify>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Scene scene;

				public Evt_MailListNotify evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num != 0) ? 4 : 3);
						ETTask eTTask = default;
						MailComponent mailComponent = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								mailComponent = ((Entity)(scene)).MailComp();
								if (mailComponent != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
							{
								MailInfoListMsg message = evt.Message;
								int num3 = evt.Type;
								List<MailData> list = MailDataConverter.FromNotify((MailInfoListMsg)(message), (num3));
								((MailComponent)(mailComponent)).MergeMailList((List<MailData>)(list), (num3), ((evt.HasMore ? ((byte)1) : ((byte)0))) != 0);
								eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0131;
							}
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0131;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0131:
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

			[AsyncStateMachine(typeof(<Run>d__0))]
			protected unsafe override ETTask Run(Scene scene, Evt_MailListNotify evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.scene = scene;
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MailComponentSystem.MailListNotifyHandler.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[EntitySystem]
		public class VGame_Model_Mail_MailComponent_ResetSystem : ResetSystem<MailComponent>
		{
			protected override void Reset(MailComponent self)
			{
				MailComponentSystem.Reset((MailComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClaimAllUnreceivedAttachments>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<int> <>t__builder;

			public MailComponent self;

			private int <totalClaimed>5__2;

			private Dictionary<int, List<MailData>>.Enumerator <>7__wrap2;

			private List<ulong> <mailIdList>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				int num5;
				try
				{
					if (num == 0)
					{
						goto IL_0382;
					}
					int num2 = 5;
					List<MailData> list = default;
					Dictionary<int, List<MailData>> dictionary = default;
					int num6 = default;
					int num3 = default;
					int num4 = default;
					object obj = default;
					MailComponent mailComponent2 = default;
					MailData mailData = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 11:
							num2 = ((list.Count != 0) ? 15 : 9);
							continue;
						case 0:
							dictionary[num6] = new List<MailData>();
							goto IL_0174;
						case 18:
							num3 += 1;
							goto IL_01f8;
						case 1:
							obj2 = null;
							goto IL_0373;
						case 3:
							num4 = ExprUtility.Add((num4), (1));
							goto IL_00a9;
						case 16:
							num2 = ((obj != null) ? 6 : 20);
							continue;
						case 17:
							obj2 = ((MailComponent)(mailComponent2)).MailList;
							goto IL_0373;
						default:
						{
							MailComponent mailComponent = self;
							if (mailComponent == null)
							{
								mailComponent2 = mailComponent;
								num2 = 1;
							}
							else
							{
								mailComponent2 = mailComponent;
								num2 = 17;
							}
							continue;
						}
						case 19:
							num6 = ((MailComponent)(self)).ResolveMailType((MailData)(list[num4]), (0));
							if (num6 != 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_032a;
						case 7:
							if (!dictionary.ContainsKey(num6))
							{
								num2 = 0;
								continue;
							}
							goto IL_0174;
						case 6:
							list = new List<MailData>();
							num3 = 0;
							goto IL_01f8;
						case 15:
							dictionary = new Dictionary<int, List<MailData>>();
							num4 = 0;
							goto IL_00a9;
						case 9:
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto end_IL_0030;
						case 8:
							dictionary[num6].Add(list[num4]);
							goto IL_032a;
						case 20:
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto end_IL_0030;
						case 2:
							if (((MailData)(mailData)).IsCollected != (1))
							{
								num2 = 10;
								continue;
							}
							goto IL_0129;
						case 10:
							list.Add(mailData);
							goto IL_0129;
						case 13:
							mailData = ((MailComponent)(self)).MailList[num3];
							if (((MailData)(mailData)).RecvStatus == 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_0129;
						case 4:
							<totalClaimed>5__2 = 0;
							<>7__wrap2 = dictionary.GetEnumerator();
							break;
						case 12:
							num2 = ((num4 >= list.Count) ? 4 : 19);
							continue;
						case 14:
							{
								num2 = ((num3 >= ((MailComponent)(self)).MailList.Count) ? 11 : 13);
								continue;
							}
							IL_0174:
							num2 = 8;
							continue;
							IL_00a9:
							num2 = 12;
							continue;
							IL_0129:
							num2 = 18;
							continue;
							IL_0373:
							obj = obj2;
							num2 = 16;
							continue;
							IL_032a:
							num2 = 3;
							continue;
							IL_01f8:
							num2 = 14;
							continue;
						}
						goto IL_0382;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_0382:
					try
					{
						if (num != 0)
						{
							goto IL_04ad;
						}
						num2 = 9;
						goto IL_038e;
						IL_038e:
						int num9 = default;
						MailData mailData2 = default;
						int num7 = default;
						int num8 = default;
						KeyValuePair<int, List<MailData>> current = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								<totalClaimed>5__2 += num9;
								<mailIdList>5__4 = null;
								break;
							case 8:
								num9 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_059e;
							case 4:
								if (((MailData)(mailData2)).RecvStatus == (1))
								{
									num2 = 8;
									continue;
								}
								goto IL_059e;
							case 7:
								num2 = ((num7 < <mailIdList>5__4.Count) ? 10 : 3);
								continue;
							case 0:
								num2 = ((num8 < current.Value.Count) ? 11 : 13);
								continue;
							case 9:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0502;
							case 1:
								((ETTask)(eTTask)).GetResult();
								num9 = ExprUtility.Multiply((-1691519837), (0));
								num7 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0684;
							case 10:
								mailData2 = ((MailComponent)(self)).FindByMailId((<mailIdList>5__4[num7]));
								if (mailData2 != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_059e;
							case 2:
								if (<>7__wrap2.MoveNext())
								{
									num2 = 5;
									continue;
								}
								goto end_IL_038e;
							case 6:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 12:
								num7 += 1;
								goto IL_0684;
							case 11:
								<mailIdList>5__4.Add(((MailData)(current.Value[num8])).MailId);
								num8 = ExprUtility.Add((num8), (1));
								goto IL_047e;
							default:
								current = <>7__wrap2.Current;
								<mailIdList>5__4 = new List<ulong>();
								num8 = 0;
								goto IL_047e;
							case 13:
								{
									eTTask = ((ETTask)(((MailComponent)(self)).RecvMailAttachments((current.Key), (List<ulong>)(<mailIdList>5__4)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 6;
										continue;
									}
									goto IL_0502;
								}
								IL_047e:
								num2 = 0;
								continue;
								IL_059e:
								num2 = 12;
								continue;
								IL_0684:
								num2 = 7;
								continue;
								IL_0502:
								num2 = 1;
								continue;
							}
							goto IL_04ad;
							continue;
							end_IL_038e:
							break;
						}
						goto end_IL_0382;
						IL_04ad:
						num2 = 2;
						goto IL_038e;
						end_IL_0382:;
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
						num5 = <totalClaimed>5__2;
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
					((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((num5));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DeleteAllReadMails>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<(bool success, bool currentMailDeleted)> <>t__builder;

			public List<MailData> readMails;

			public MailComponent self;

			public MailData currentMail;

			private Dictionary<int, List<MailData>>.Enumerator <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				(bool, bool) tuple;
				try
				{
					if (num == 0)
					{
						goto IL_01e2;
					}
					int num2 = 8;
					Dictionary<int, List<MailData>> dictionary = default;
					int num4 = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							<>7__wrap1 = dictionary.GetEnumerator();
							break;
						case 6:
							num4 += 1;
							goto IL_00df;
						case 9:
							dictionary[num3] = new List<MailData>();
							goto IL_0188;
						case 2:
							num3 = ((MailComponent)(self)).ResolveMailType((MailData)(readMails[num4]), (0));
							if (num3 != 0)
							{
								num2 = 10;
								continue;
							}
							goto IL_011a;
						case 1:
							dictionary[num3].Add(readMails[num4]);
							goto IL_011a;
						case 0:
							tuple = ((byte)(0) != 0, (byte)(0) != 0);
							goto end_IL_0030;
						default:
							if (readMails != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_01b2;
						case 7:
							num2 = ((num4 >= readMails.Count) ? 3 : 2);
							continue;
						case 4:
							if (readMails.Count != 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_01b2;
						case 5:
							dictionary = new Dictionary<int, List<MailData>>();
							num4 = 0;
							goto IL_00df;
						case 10:
							{
								if (!dictionary.ContainsKey(num3))
								{
									num2 = 9;
									continue;
								}
								goto IL_0188;
							}
							IL_011a:
							num2 = 6;
							continue;
							IL_0188:
							num2 = 1;
							continue;
							IL_00df:
							num2 = 7;
							continue;
							IL_01b2:
							num2 = 0;
							continue;
						}
						goto IL_01e2;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_01e2:
					try
					{
						if (num != 0)
						{
							goto IL_0365;
						}
						num2 = 2;
						goto IL_01ee;
						IL_01ee:
						ETTask eTTask = default;
						List<ulong> list = default;
						KeyValuePair<int, List<MailData>> current = default;
						int num5 = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_033c;
							case 5:
								list.Add(((MailData)(current.Value[num5])).MailId);
								num5 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0348;
							case 4:
								eTTask = ((ETTask)(((MailComponent)(self)).DeleteMail((current.Key), (List<ulong>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								goto IL_033c;
							case 7:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<(bool, bool)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								current = <>7__wrap1.Current;
								list = new List<ulong>();
								num5 = 0;
								goto IL_0348;
							case 3:
								((ETTask)(eTTask)).GetResult();
								break;
							case 0:
								if (<>7__wrap1.MoveNext())
								{
									num2 = 6;
									continue;
								}
								goto end_IL_01ee;
							case 1:
								{
									num2 = ((num5 >= current.Value.Count) ? 4 : 5);
									continue;
								}
								IL_0348:
								num2 = 1;
								continue;
								IL_033c:
								num2 = 3;
								continue;
							}
							goto IL_0365;
							continue;
							end_IL_01ee:
							break;
						}
						goto end_IL_01e2;
						IL_0365:
						num2 = 0;
						goto IL_01ee;
						end_IL_01e2:;
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_03d7;
								}
								break;
							case 1:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_03d7:
							num2 = 1;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = default;
						tuple = ((byte)(1) != 0, ((MailComponent)(self)).WillMailBeDeletedByReadCleanup((MailData)(currentMail), (List<MailData>)(readMails)));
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
					((ETAsyncTaskMethodBuilder<(bool, bool)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<(bool, bool)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((tuple));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<(bool, bool)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TryClaimMailAttachments>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<MailData> <>t__builder;

			public MailData mail;

			public MailComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MailData mailData;
				try
				{
					int num2 = ((num == 0) ? 6 : 1);
					MailData mailData2 = default;
					ETTask eTTask = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							mailData = mailData2;
							break;
						case 5:
							((ETTask)(eTTask)).GetResult();
							mailData2 = ((MailComponent)(self)).FindByMailId((((MailData)(mail)).MailId));
							if (mailData2 != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0227;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<MailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							mailData = null;
							break;
						case 3:
						{
							List<ulong> list = new List<ulong> { ((MailData)(mail)).MailId };
							eTTask = ((ETTask)(((MailComponent)(self)).RecvMailAttachments((num3), (List<ulong>)(list)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0186;
						}
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0186;
						case 4:
							if (((MailData)(mailData2)).RecvStatus == (1))
							{
								num2 = 2;
								continue;
							}
							goto IL_0227;
						default:
							num2 = ((mail == null) ? 0 : 8);
							continue;
						case 8:
							num3 = ((MailComponent)(self)).ResolveMailType((MailData)(mail), (0));
							num2 = ((num3 != 0) ? 3 : 9);
							continue;
						case 9:
							mailData = null;
							break;
						case 10:
							{
								mailData = null;
								break;
							}
							IL_0186:
							num2 = 5;
							continue;
							IL_0227:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<MailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<MailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((MailData)(mailData));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<MailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TryCollectMail>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<(bool success, MailData updatedMail)> <>t__builder;

			public MailData mail;

			public MailComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				(bool, MailData) tuple;
				try
				{
					int num2 = ((num == 0) ? 0 : 10);
					ETTask<bool> eTTask = default;
					MailData mailData = default;
					int num7 = default;
					int num12 = default;
					int num5 = default;
					int num10 = default;
					bool flag = default;
					int num11 = default;
					int num9 = default;
					int num3 = default;
					MailData item = default;
					while (true)
					{
						int num4;
						int num13;
						MailData mailData2;
						int num6;
						int num8;
						switch (num2)
						{
						case 18:
						{
							bool flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							mailData = ((MailComponent)(self)).FindByMailId((((MailData)(mail)).MailId));
							if (mailData != null)
							{
								num7 = (flag2 ? 1 : 0);
								num2 = 14;
							}
							else
							{
								num7 = (flag2 ? 1 : 0);
								num2 = 8;
							}
							continue;
						}
						case 12:
							num2 = (((MailComponent)(self)).IsMailCollected((MailData)(mail)) ? 16 : 6);
							continue;
						case 16:
							tuple = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, ((MailComponent)(self)).FindByMailId((((MailData)(mail)).MailId)));
							break;
						case 5:
						{
							int num14 = num12;
							if (mailData != null)
							{
								num5 = num14;
								num2 = 7;
							}
							else
							{
								num5 = num14;
								num2 = 9;
							}
							continue;
						}
						case 15:
							num4 = num10;
							flag = (byte)num11 != 0;
							if (((uint)num4 | (flag ? 1u : 0u)) != 0)
							{
								num12 = num4;
								num2 = 5;
								continue;
							}
							goto IL_03b7;
						default:
							num2 = ((mail != null) ? 12 : 11);
							continue;
						case 7:
							num4 = num5;
							((MailData)(mailData)).IsCollected = (1);
							goto IL_03b7;
						case 17:
							tuple = ((byte)(0) != 0, null);
							break;
						case 6:
							num9 = ((MailComponent)(self)).ResolveMailType((MailData)(mail), (ExprUtility.Multiply((-1691519837), (0))));
							num2 = ((num9 != 0) ? 4 : 17);
							continue;
						case 13:
							num13 = num3;
							mailData2 = mail;
							goto IL_03d5;
						case 3:
							num13 = num12 | (flag ? 1 : 0);
							mailData2 = mailData;
							if (mailData2 == null)
							{
								item = mailData2;
								num3 = num13;
								num2 = 13;
								continue;
							}
							goto IL_03d5;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_024b;
						case 11:
							tuple = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, null);
							break;
						case 14:
							num6 = num7;
							num8 = ((((MailData)(mailData)).IsCollected == (1)) ? 1 : 0);
							goto IL_037d;
						case 4:
							eTTask = ((ETTask<bool>)(((MailComponent)(self)).CollectMail((num9), (((MailData)(mail)).MailId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_024b;
						case 8:
							num6 = num7;
							num8 = 0;
							goto IL_037d;
						case 9:
							num4 = num5;
							((MailData)(mail)).IsCollected = (1);
							goto IL_03b7;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<(bool, MailData)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								tuple = ((byte)num3 != 0, item);
								break;
							}
							IL_037d:
							num11 = num8;
							num10 = num6;
							num2 = 15;
							continue;
							IL_024b:
							num2 = 18;
							continue;
							IL_03d5:
							item = mailData2;
							num3 = num13;
							num2 = 1;
							continue;
							IL_03b7:
							num12 = num4;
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
					((ETAsyncTaskMethodBuilder<(bool, MailData)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<(bool, MailData)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((tuple));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<(bool, MailData)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TryMarkFavoriteReadOnSelect>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MailData data;

			public MailComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 6 : 1);
					ETTask eTTask = default;
					MailData mailData = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d0;
						default:
							if (data == null)
							{
								break;
							}
							num2 = 3;
							continue;
						case 5:
							mailData = ((MailComponent)(self)).FindByMailId((((MailData)(data)).MailId));
							if (mailData != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_00b4;
						case 4:
							((MailData)(mailData)).ReadStatus = (ExprUtility.Xor((-2097817526), (-2097817525)));
							goto IL_00b4;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							((MailData)(data)).ReadStatus = (ExprUtility.Xor((-2097817526), (-2097817525)));
							eTTask = ((ETTask)(((MailComponent)(self)).ModifyMailStatus((((MailData)(data)).Type), (((MailData)(data)).MailId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01d0;
						case 3:
							if (((MailData)(data)).ReadStatus == 0)
							{
								num2 = 5;
								continue;
							}
							break;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01d0:
							num2 = 7;
							continue;
							IL_00b4:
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
		private struct <TryMarkReadOnSelect>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MailData data;

			public MailComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 5 : 6);
					MailData mailData = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (((MailData)(data)).HasClaimableAttachment())
							{
								break;
							}
							num2 = 1;
							continue;
						case 7:
							((MailData)(mailData)).ReadStatus = (1);
							goto IL_00bb;
						case 1:
							mailData = ((MailComponent)(self)).FindByMailId((((MailData)(data)).MailId));
							if (mailData != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_00bb;
						case 3:
							if (((MailData)(data)).ReadStatus != 0)
							{
								break;
							}
							num2 = 4;
							continue;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0133;
						case 8:
							((MailData)(data)).ReadStatus = (ExprUtility.Xor((-2097817526), (-2097817525)));
							eTTask = ((ETTask)(((MailComponent)(self)).ModifyMailStatus((((MailData)(data)).Type), (((MailData)(data)).MailId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0133;
						default:
							if (data == null)
							{
								break;
							}
							num2 = 3;
							continue;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((MailComponent)(self)).RefreshMailRedPoint();
								break;
							}
							IL_0133:
							num2 = 0;
							continue;
							IL_00bb:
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

		[AsyncStateMachine(typeof(<TryMarkReadOnSelect>d__0))]
		public unsafe static ETTask TryMarkReadOnSelect(this MailComponent self, MailData data)
		{
			<TryMarkReadOnSelect>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MailComponentSystem.<TryMarkReadOnSelect>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<TryMarkFavoriteReadOnSelect>d__1))]
		public unsafe static ETTask TryMarkFavoriteReadOnSelect(this MailComponent self, MailData data)
		{
			<TryMarkFavoriteReadOnSelect>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MailComponentSystem.<TryMarkFavoriteReadOnSelect>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ClaimAllUnreceivedAttachments>d__2))]
		public unsafe static ETTask<int> ClaimAllUnreceivedAttachments(this MailComponent self)
		{
			<ClaimAllUnreceivedAttachments>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<int>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Start(ref *(MailComponentSystem.<ClaimAllUnreceivedAttachments>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static List<MailData> GetReadMails(this MailComponent self)
		{
			object obj;
			if (self == null)
			{
				obj = null;
				goto IL_0196;
			}
			int num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			List<MailData> list = default;
			MailData mailData = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (num2 < ((MailComponent)(self)).MailList.Count)
					{
						num = 4;
						continue;
					}
					return list;
				case 5:
					if (((MailData)(mailData)).RecvStatus == (1))
					{
						goto IL_0068;
					}
					goto IL_0098;
				case 8:
					if (obj2 == null)
					{
						return null;
					}
					num = 1;
					continue;
				case 7:
					if (((MailData)(mailData)).HasClaimableAttachment())
					{
						num = 5;
						continue;
					}
					goto IL_0068;
				case 0:
					list.Add(mailData);
					goto IL_0098;
				case 9:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0078;
				case 1:
					list = new List<MailData>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0078;
				case 4:
					mailData = ((MailComponent)(self)).MailList[num2];
					if (((MailData)(mailData)).ReadStatus == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						continue;
					}
					goto IL_0098;
				case 2:
					{
						if (((MailData)(mailData)).IsCollected != (1))
						{
							num = 7;
							continue;
						}
						goto IL_0098;
					}
					IL_0078:
					num = 6;
					continue;
					IL_0068:
					num = 0;
					continue;
					IL_0098:
					num = 9;
					continue;
				}
				break;
			}
			obj = ((MailComponent)(self)).MailList;
			goto IL_0196;
			IL_0196:
			obj2 = obj;
			num = 8;
			goto IL_0008;
		}

		[AsyncStateMachine(typeof(<DeleteAllReadMails>d__4))]
		public unsafe static ETTask<(bool success, bool currentMailDeleted)> DeleteAllReadMails(this MailComponent self, List<MailData> readMails, MailData currentMail)
		{
			<DeleteAllReadMails>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<(bool, bool)>.Create();
			obj.self = self;
			obj.readMails = readMails;
			obj.currentMail = currentMail;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<(bool, bool)>*)((nint)(&obj.<>t__builder)))->Start(ref *(MailComponentSystem.<DeleteAllReadMails>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<(bool, bool)>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<TryClaimMailAttachments>d__5))]
		public unsafe static ETTask<MailData> TryClaimMailAttachments(this MailComponent self, MailData mail)
		{
			<TryClaimMailAttachments>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<MailData>.Create();
			obj.self = self;
			obj.mail = mail;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<MailData>*)((nint)(&obj.<>t__builder)))->Start(ref *(MailComponentSystem.<TryClaimMailAttachments>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<MailData>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<TryCollectMail>d__6))]
		public unsafe static ETTask<(bool success, MailData updatedMail)> TryCollectMail(this MailComponent self, MailData mail)
		{
			<TryCollectMail>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<(bool, MailData)>.Create();
			obj.self = self;
			obj.mail = mail;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<(bool, MailData)>*)((nint)(&obj.<>t__builder)))->Start(ref *(MailComponentSystem.<TryCollectMail>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<(bool, MailData)>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[EntitySystem]
		private static void Reset(this MailComponent self)
		{
		}

		public static MailData FindByMailId(this MailComponent self, ulong mailId)
		{
			int num = 3;
			int num2 = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006a;
				default:
					num2 = 0;
					count = ((MailComponent)(self)).MailList.Count;
					goto IL_006a;
				case 4:
					if (num2 < count)
					{
						num = 0;
						break;
					}
					return null;
				case 0:
					num = ((((MailData)(((MailComponent)(self)).MailList[num2])).MailId != mailId) ? 1 : 2);
					break;
				case 2:
					{
						return ((MailComponent)(self)).MailList[num2];
					}
					IL_006a:
					num = 4;
					break;
				}
			}
		}

		public static MailData FindByMailIdAndType(this MailComponent self, ulong mailId, int type)
		{
			int num2 = default;
			int count = default;
			MailData mailData = default;
						goto __obf_state_213_default;
			__obf_state_213_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				count = ((MailComponent)(self)).MailList.Count;
				goto IL_007a;
			__obf_state_213_0:
				if (num2 < count)
				{
					goto __obf_state_213_1;
				}
				return null;
			__obf_state_213_3:
				if (((MailData)(mailData)).Type == type)
				{
					return mailData;
				}
				goto IL_0072;
			__obf_state_213_1:
				mailData = ((MailComponent)(self)).MailList[num2];
				if (((MailData)(mailData)).MailId == mailId)
				{
					goto __obf_state_213_3;
				}
				goto IL_0072;
			__obf_state_213_2:
				{
					num2 += 1;
					goto IL_007a;
				}
			IL_007a:
				goto __obf_state_213_0;
			IL_0072:
				goto __obf_state_213_2;


		}

		public static void ForEachByMailId(this MailComponent self, ulong mailId, Action<MailData> action)
		{
			int num = 2;
			int num2 = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += 1;
					goto IL_003a;
				case 3:
					if (num2 >= count)
					{
						return;
					}
					num = 0;
					continue;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					count = ((MailComponent)(self)).MailList.Count;
					goto IL_003a;
				case 0:
					if (((MailData)(((MailComponent)(self)).MailList[num2])).MailId == mailId)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						action(((MailComponent)(self)).MailList[num2]);
						break;
					}
					IL_003a:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public static void RemoveByMailId(this MailComponent self, ulong mailId)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 0:
					if (num2 < 0)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					((MailComponent)(self)).MailList.RemoveAt(num2);
					goto IL_00c5;
				case 1:
					if (((MailData)(((MailComponent)(self)).MailList[num2])).MailId == mailId)
					{
						num = 2;
						continue;
					}
					goto IL_00c5;
				default:
					{
						num2 = ExprUtility.Subtract((((MailComponent)(self)).MailList.Count), (1));
						break;
					}
					IL_00c5:
					num = 3;
					continue;
				}
				num = 0;
			}
		}

		public static void UpdateMailList(this MailComponent self, List<MailData> mailList, int mailType = 0)
		{
			int num = 2;
			List<MailData> list = default;
			MailComponent mailComponent = default;
			while (true)
			{
				MailComponent mailComponent2;
				List<MailData> list2;
				switch (num)
				{
				default:
					mailComponent2 = self;
					list2 = mailList;
					if (list2 == null)
					{
						list = list2;
						mailComponent = mailComponent2;
						num = 1;
						break;
					}
					goto IL_003d;
				case 1:
					mailComponent2 = mailComponent;
					list2 = new List<MailData>();
					goto IL_003d;
				case 0:
					{
						((MailComponent)(mailComponent)).MailList = (List<MailData>)(list);
						self.CurrentMailType = mailType;
						((MailComponent)(self)).RefreshMailRedPoint();
						MailComponentSystem.NotifyDataUpdated((MailComponent)(self));
						return;
					}
					IL_003d:
					list = list2;
					mailComponent = mailComponent2;
					num = 0;
					break;
				}
			}
		}

		public static void MergeMailList(this MailComponent self, List<MailData> newMailList, int mailType, bool hasMore)
		{
			if (newMailList == null)
			{
				return;
			}
			int num = 2;
			MailData mailData2 = default;
			MailData current = default;
			MailData mailData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					self.PendingMergeMails.AddRange(newMailList);
					if (hasMore)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (newMailList.Count == 0)
					{
						return;
					}
					num = 0;
					break;
				case 1:
				{
					List<MailData> pendingMergeMails = self.PendingMergeMails;
					List<MailData>.Enumerator enumerator = pendingMergeMails.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0145:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 3:
									mailData2 = ((MailComponent)(self)).FindByMailId((((MailData)(current)).MailId));
									num = ((mailData2 == null) ? 1 : 2);
									continue;
								case 2:
									((MailData)(mailData2)).ReadStatus = (((MailData)(current)).ReadStatus);
									((MailData)(mailData2)).RecvStatus = (((MailData)(current)).RecvStatus);
									mailData2.Attachment = current.Attachment;
									mailData2.ShowAttachment = current.ShowAttachment;
									((MailData)(mailData2)).IsCollected = (((MailData)(current)).IsCollected);
									((MailData)(mailData2)).Type = (((MailData)(current)).Type);
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0075;
									}
									num = 4;
									continue;
								case 5:
									MailComponentSystem.CopyMailData((MailData)(current), (MailData)(mailData));
									break;
								case 1:
									((MailComponent)(self)).MailList.Add(current);
									break;
								default:
									current = enumerator.Current;
									mailData = ((MailComponent)(self)).FindByMailIdAndType((((MailData)(current)).MailId), (((MailData)(current)).Type));
									num = ((mailData == null) ? 3 : 5);
									continue;
								}
								goto IL_0145;
								continue;
								end_IL_0075:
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
					MailComponentSystem.RemoveStaleMailsByType((MailComponent)(self), (List<MailData>)(pendingMergeMails), (mailType));
					((MailComponent)(self)).RefreshMailRedPoint();
					MailComponentSystem.NotifyDataUpdated((MailComponent)(self));
					self.PendingMergeMails.Clear();
					return;
				}
				}
			}
		}

		private static void NotifyDataUpdated(MailComponent self)
		{
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_214_default;
			__obf_state_214_default:
				scene = ((Entity)(self)).ClientScene();
				if (scene == null)
				{
					return;
				}
				goto __obf_state_214_2;
			__obf_state_214_2:
				eventDispatcherComponent = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent != null)
				{
					goto __obf_state_214_0;
				}
				return;
			__obf_state_214_0:
				((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
				return;


		}

		private static void CopyMailData(MailData src, MailData dst)
		{
			((MailData)(dst)).Title = (string)(((MailData)(src)).Title);
			((MailData)(dst)).Content = (string)(((MailData)(src)).Content);
			((MailData)(dst)).ContentTextIds = (List<int>)(((MailData)(src)).ContentTextIds);
			((MailData)(dst)).SendTime = (((MailData)(src)).SendTime);
			((MailData)(dst)).Src = (string)(((MailData)(src)).Src);
			((MailData)(dst)).IconPath = (string)(((MailData)(src)).IconPath);
			((MailData)(dst)).ReadStatus = (((MailData)(src)).ReadStatus);
			((MailData)(dst)).RecvStatus = (((MailData)(src)).RecvStatus);
			((MailData)(dst)).IsCollected = (((MailData)(src)).IsCollected);
			dst.Attachment = src.Attachment;
			dst.ShowAttachment = src.ShowAttachment;
		}

		private static void RemoveStaleMailsByType(MailComponent self, List<MailData> serverList, int mailType)
		{
			int num = 5;
			MailData mailData = default;
			int num2 = default;
			HashSet<ulong> hashSet = default;
			int num3 = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					mailData = ((MailComponent)(self)).MailList[num2];
					if (((MailData)(mailData)).Type == mailType)
					{
						num = 4;
						continue;
					}
					goto IL_005e;
				case 4:
					if (!((HashSet<ulong>)(hashSet)).Contains((((MailData)(mailData)).MailId)))
					{
						num = 1;
						continue;
					}
					goto IL_005e;
				case 8:
					num2 = ((MailComponent)(self)).MailList.Count - (1);
					break;
				case 7:
					if (num2 < 0)
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					((HashSet<ulong>)(hashSet)).Add((((MailData)(serverList[num3])).MailId));
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0154;
				default:
					hashSet = new HashSet<ulong>();
					num3 = 0;
					count = serverList.Count;
					goto IL_0154;
				case 6:
					num2 -= 1;
					break;
				case 0:
					num = ((num3 >= count) ? 8 : 3);
					continue;
				case 1:
					{
						((MailComponent)(self)).MailList.RemoveAt(num2);
						goto IL_005e;
					}
					IL_005e:
					num = 6;
					continue;
					IL_0154:
					num = 0;
					continue;
				}
				num = 7;
			}
		}

		public static void RefreshMailRedPoint(this MailComponent self)
		{
			MailData mailData = default;
			List<MailData> list = default;
			int num3 = default;
			int num2 = default;
						goto __obf_state_215_default;
			__obf_state_215_3:
				mailData = list[num3];
				if (((MailData)(mailData)).ReadStatus == 0)
				{
					goto __obf_state_215_4;
				}
				goto IL_006e;
			__obf_state_215_6:
				if (num3 < list.Count)
				{
					goto __obf_state_215_3;
				}
				goto IL_005c;
			__obf_state_215_2:
				num2 += 1;
				goto IL_006e;
			__obf_state_215_1:
				num3 += 1;
				goto IL_0030;
			__obf_state_215_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				list = ((MailComponent)(self)).MailList;
				if (list != null)
				{
					goto __obf_state_215_5;
				}
				goto IL_005c;
			__obf_state_215_4:
				if (((MailData)(mailData)).IsCollected != ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_215_2;
				}
				goto IL_006e;
			__obf_state_215_5:
				num3 = 0;
				goto IL_0030;
			__obf_state_215_7:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					Evt_SetRedDotCount evt_SetRedDotCount = new Evt_SetRedDotCount
					{
						Key = 11,
						Count = num2
					};
					TraceRt.ViewEnter((121244941));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_SetRedDotCount));
					TraceRt.ViewExit();
					return;
				}
			IL_006e:
				goto __obf_state_215_1;
			IL_0030:
				goto __obf_state_215_6;
			IL_005c:
				goto __obf_state_215_7;


		}

		public static bool HasMails(this MailComponent self)
		{
			int num;
			if (self != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_005e;
			IL_005e:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((MailComponent)(self)).MailList.Count > 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				if (((MailComponent)(self)).MailList == null)
				{
					break;
				}
				num = 0;
			}
			goto IL_005e;
		}

		public static int ResolveMailType(this MailComponent self, MailData mail, int defaultType = 0)
		{
			int num;
			if (mail != null)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0062;
			IL_0076:
			return defaultType;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					break;
				case 1:
					return ((MailData)(mail)).Type;
				default:
					goto IL_004b;
				case 0:
					return self.CurrentMailType;
				}
				if (self.CurrentMailType != 0)
				{
					num = 0;
					continue;
				}
				goto IL_0076;
				IL_004b:
				if (((MailData)(mail)).Type == 0)
				{
					break;
				}
				num = 1;
			}
			goto IL_0062;
			IL_0062:
			if (self != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0076;
		}

		public static bool IsMailCollected(this MailComponent self, MailData mail)
		{
			int num = ((mail != null) ? 2 : 0);
			MailData mailData = default;
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					mailData = ((MailComponent)(self)).FindByMailId((((MailData)(mail)).MailId));
					num = ((mailData == null) ? 3 : 1);
					break;
				case 1:
					return ((MailData)(mailData)).IsCollected == (1);
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public static void GetSystemMails(this MailComponent self, List<MailData> output)
		{
			int num = 3;
			int num2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					output.Add(((MailComponent)(self)).MailList[num2]);
					goto IL_00fd;
				default:
					output.Clear();
					if (self != null)
					{
						num = 6;
						continue;
					}
					obj2 = null;
					break;
				case 2:
					if (num2 < ((MailComponent)(self)).MailList.Count)
					{
						num = 1;
						continue;
					}
					return;
				case 6:
					obj2 = ((MailComponent)(self)).MailList;
					break;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0113;
				case 1:
					if (((MailData)(((MailComponent)(self)).MailList[num2])).IsCollected != (1))
					{
						num = 0;
						continue;
					}
					goto IL_00fd;
				case 4:
					num2 += 1;
					goto IL_0113;
				case 7:
					{
						if (obj == null)
						{
							return;
						}
						num = 5;
						continue;
					}
					IL_0113:
					num = 2;
					continue;
					IL_00fd:
					num = 4;
					continue;
				}
				obj = obj2;
				num = 7;
			}
		}

		public static void GetFavoriteMails(this MailComponent self, List<MailData> output)
		{
			int num = 6;
			int num2 = default;
			MailData mailData = default;
			int num3 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0176;
				case 9:
					if (((MailData)(mailData)).IsCollected == 0)
					{
						num = 15;
						break;
					}
					goto IL_0114;
				case 10:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0176;
				case 5:
					obj = ((MailComponent)(self)).MailList;
					goto IL_027e;
				case 11:
					if (((MailData)(((MailComponent)(self)).MailList[num3])).IsCollected == (1))
					{
						num = 8;
						break;
					}
					goto IL_016b;
				case 1:
					if (output.Count == 0)
					{
						num = 0;
						break;
					}
					return;
				case 2:
					num3 = 0;
					goto IL_0089;
				case 4:
					if (obj2 == null)
					{
						return;
					}
					num = 2;
					break;
				case 12:
					output.Add(mailData);
					goto IL_018c;
				case 15:
					((MailData)(mailData)).IsCollected = (ExprUtility.Xor((-2097817526), (-2097817525)));
					goto IL_0114;
				case 8:
					output.Add(((MailComponent)(self)).MailList[num3]);
					goto IL_016b;
				default:
					output.Clear();
					if (self == null)
					{
						obj = null;
						goto IL_027e;
					}
					num = 5;
					break;
				case 14:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0089;
				case 7:
					num = ((num3 >= ((MailComponent)(self)).MailList.Count) ? 1 : 11);
					break;
				case 13:
					if (num2 < ((MailComponent)(self)).MailList.Count)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					{
						mailData = ((MailComponent)(self)).MailList[num2];
						if (((MailData)(mailData)).Type == 2)
						{
							num = 9;
							break;
						}
						goto IL_018c;
					}
					IL_016b:
					num = 14;
					break;
					IL_027e:
					obj2 = obj;
					num = 4;
					break;
					IL_018c:
					num = 10;
					break;
					IL_0176:
					num = 13;
					break;
					IL_0089:
					num = 7;
					break;
					IL_0114:
					num = 12;
					break;
				}
			}
		}

		public static MailData GetMailAfterCollect(this MailComponent self, int collectIndex)
		{
			int num = 1;
			List<MailData> list = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					num2 = list.Count - (1);
					goto IL_00a5;
				default:
					list = new List<MailData>();
					((MailComponent)(self)).GetSystemMails((List<MailData>)(list));
					if (collectIndex >= 0)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					if (list.Count > 0)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
				{
					int index = num3;
					return list[index];
				}
				case 3:
					{
						if (collectIndex < list.Count)
						{
							num2 = collectIndex;
							goto IL_00a5;
						}
						num = 0;
						continue;
					}
					IL_00a5:
					num3 = num2;
					num = 2;
					continue;
				}
				break;
			}
			return null;
		}

		public static MailData GetSystemMailAfterDelete(this MailComponent self, int deleteIndex)
		{
			int num = 3;
			List<MailData> list = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 = list.Count - (1);
					goto IL_00b4;
				case 0:
					if (deleteIndex < list.Count)
					{
						num2 = deleteIndex;
						goto IL_00b4;
					}
					num = 1;
					continue;
				case 2:
				{
					int index = num3;
					return list[index];
				}
				default:
					{
						list = new List<MailData>();
						((MailComponent)(self)).GetSystemMails((List<MailData>)(list));
						if (deleteIndex >= 0)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00b4:
					num3 = num2;
					num = 2;
					continue;
				}
				break;
			}
			return null;
		}

		public static MailData GetFavoriteMailAfterDelete(this MailComponent self, int deleteIndex)
		{
			int num = 0;
			int num3 = default;
			List<MailData> list = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
				{
					int index = num3;
					return list[index];
				}
				default:
					list = new List<MailData>();
					((MailComponent)(self)).GetFavoriteMails((List<MailData>)(list));
					if (deleteIndex >= 0)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					if (list.Count > 0)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					if (deleteIndex < list.Count)
					{
						num2 = deleteIndex;
						goto IL_00c0;
					}
					num = 4;
					continue;
				case 4:
					{
						num2 = ExprUtility.Subtract((list.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_00c0;
					}
					IL_00c0:
					num3 = num2;
					num = 2;
					continue;
				}
				break;
			}
			return null;
		}

		public static bool WillMailBeDeletedByReadCleanup(this MailComponent self, MailData currentMail, List<MailData> readMails)
		{
			int num = ((currentMail != null && readMails != null) ? 6 : 2);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ae;
				case 1:
					num = ((num2 < readMails.Count) ? 4 : 5);
					break;
				case 4:
					num = ((((MailData)(readMails[num2])).MailId == ((MailData)(currentMail)).MailId) ? 0 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num2 += 1;
					goto IL_00ae;
				case 0:
					return (byte)(1) != 0;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_00ae:
					num = 1;
					break;
				}
			}
		}

		public static MailComponent MailComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<MailComponent>();
		}

		public static void AssembleDomainComponents(this MailComponent self)
		{
			((Entity)(self)).GetOrAddComponent<MailRunningComponent>();
		}

		public static void DisassembleDomainComponents(this MailComponent self)
		{
			((Entity)(self)).RemoveComponent<MailRunningComponent>();
		}

		public static void RollbackDomainComponents(this MailComponent self)
		{
			((Entity)(self)).RemoveComponent<MailRunningComponent>();
		}

		public static MailNetworkComponent NetworkComp(this MailComponent self)
		{
			return ((Entity)(self)).GetComponent<MailNetworkComponent>();
		}

		public static MailRunningComponent RunningComp(this MailComponent self)
		{
			return ((Entity)(self)).GetComponent<MailRunningComponent>();
		}

		public static MailComponent MailComp(this MailNetworkComponent self)
		{
			return ((Entity)(self)).GetParent<MailComponent>();
		}

		public static MailRunningComponent RunningComp(this MailNetworkComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<MailComponent>())).GetComponent<MailRunningComponent>();
		}

		public static MailComponent MailComp(this MailRunningComponent self)
		{
			return ((Entity)(self)).GetParent<MailComponent>();
		}

		public static MailNetworkComponent NetworkComp(this MailRunningComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<MailComponent>())).GetComponent<MailNetworkComponent>();
		}
	}
}
