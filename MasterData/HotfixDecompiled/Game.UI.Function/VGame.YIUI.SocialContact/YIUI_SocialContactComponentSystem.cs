namespace VGame.YIUI.SocialContact
{
	[FriendOf(typeof(YIUI_SocialContactComponent))]
	public static class YIUI_SocialContactComponentSystem
	{
		[EntitySystem]
		public class VGame_YIUI_SocialContact_YIUI_SocialContactComponent_AwakeSystem : AwakeSystem<YIUI_SocialContactComponent>
		{
			protected override void Awake(YIUI_SocialContactComponent self)
			{
				YIUI_SocialContactComponentSystem.Awake((YIUI_SocialContactComponent)(self));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public ulong targetGid;

			internal bool <IsFriend>b__0(ZoneFriendListItem f)
			{
				return ((ZoneFriendListItem)(f)).Id == targetGid;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass16_0
		{
			public ulong targetGid;

			internal bool <GetFriend>b__0(ZoneFriendListItem f)
			{
				return ((ZoneFriendListItem)(f)).Id == targetGid;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AcceptFriend>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public YIUI_SocialContactComponent self;

			public ulong targetGid;

			private bool <success>5__2;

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
					int num2 = num switch
					{
						0 => 0, 
						1 => 3, 
						2 => 13, 
						_ => 6, 
					};
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask2 = ((ETTask<bool>)(((YIUI_SocialContactComponent)(self)).FriendOperate((EnumFriendOperateType)(2), (targetGid)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0201;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0298;
						case 4:
						{
							bool flag2 = ((ETTask<bool>)(eTTask2)).GetResult();
							<success>5__2 = flag2;
							if (<success>5__2)
							{
								num2 = 9;
								continue;
							}
							goto IL_007d;
						}
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((YIUI_SocialContactComponent)(self)).RefreshFriendList())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01f5;
						case 9:
							eTTask = ((ETTask)(((YIUI_SocialContactComponent)(self)).RefreshRequestList())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0298;
						default:
							num2 = ((((YIUI_SocialContactComponent)(self)).TotalFriendCount < ExprUtility.Add((-2060908889), (2060908989))) ? 8 : 11);
							continue;
						case 11:
							Log.LogWarning((string)("[SocialContact] 好友数量已达上限"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 0:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0201;
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto IL_007d;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f5;
						case 7:
							{
								flag = <success>5__2;
								break;
							}
							IL_0298:
							num2 = 1;
							continue;
							IL_0201:
							num2 = 4;
							continue;
							IL_01f5:
							num2 = 10;
							continue;
							IL_007d:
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
		private struct <AddFriend>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public YIUI_SocialContactComponent self;

			public ulong targetGid;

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
							eTTask = ((ETTask<bool>)(((YIUI_SocialContactComponent)(self)).FriendOperate((EnumFriendOperateType)(1), (targetGid)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00af;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00af;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00af:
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
		private struct <AddToBlackList>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public YIUI_SocialContactComponent self;

			public ulong targetGid;

			private bool <success>5__2;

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
					int num2 = num switch
					{
						0 => 8, 
						1 => 5, 
						2 => 6, 
						_ => 1, 
					};
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006c;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a7;
						case 2:
						{
							bool flag2 = ((ETTask<bool>)(eTTask2)).GetResult();
							<success>5__2 = flag2;
							if (<success>5__2)
							{
								num2 = 3;
								continue;
							}
							goto IL_0119;
						}
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						case 10:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((YIUI_SocialContactComponent)(self)).RefreshBlackList())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00a7;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_0119;
						case 7:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask2 = ((ETTask<bool>)(((YIUI_SocialContactComponent)(self)).FriendOperate((EnumFriendOperateType)(ExprUtility.Add((2018297415), (-2018297411))), (targetGid)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_006c;
						case 3:
							eTTask = ((ETTask)(((YIUI_SocialContactComponent)(self)).RefreshFriendList())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_00b0;
						case 9:
							{
								flag = <success>5__2;
								break;
							}
							IL_00a7:
							num2 = 0;
							continue;
							IL_006c:
							num2 = 2;
							continue;
							IL_00b0:
							num2 = 11;
							continue;
							IL_0119:
							num2 = 9;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClearAllRequests>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public YIUI_SocialContactComponent self;

			private bool <success>5__2;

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
					int num2 = ((num == 0) ? 2 : 8);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 2:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00db;
						case 9:
							eTTask2 = ((ETTask<bool>)(((YIUI_SocialContactComponent)(self)).FriendOperate((EnumFriendOperateType)(6), ((ulong)ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00db;
						case 0:
							eTTask = ((ETTask)(((YIUI_SocialContactComponent)(self)).RefreshRequestList())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0064;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0064;
						default:
							num2 = ((num == (1)) ? 7 : 9);
							continue;
						case 1:
						{
							bool flag2 = ((ETTask<bool>)(eTTask2)).GetResult();
							<success>5__2 = flag2;
							if (<success>5__2)
							{
								num2 = 0;
								continue;
							}
							goto IL_006d;
						}
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_006d;
						case 6:
							{
								flag = <success>5__2;
								break;
							}
							IL_006d:
							num2 = 6;
							continue;
							IL_00db:
							num2 = 1;
							continue;
							IL_0064:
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
		private struct <DeleteFriend>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public YIUI_SocialContactComponent self;

			public ulong targetGid;

			private bool <success>5__2;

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
					int num2 = ((num == 0) ? 2 : 0);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 4);
							continue;
						case 4:
							eTTask2 = ((ETTask<bool>)(((YIUI_SocialContactComponent)(self)).FriendOperate((EnumFriendOperateType)(3), (targetGid)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00d7;
						case 3:
							((ETTask)(eTTask)).GetResult();
							((YIUI_SocialContactComponent)(self)).ClearChatMessagesWithFriend((targetGid));
							goto IL_0167;
						case 2:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d7;
						case 1:
						{
							bool flag2 = ((ETTask<bool>)(eTTask2)).GetResult();
							<success>5__2 = flag2;
							if (<success>5__2)
							{
								num2 = 8;
								continue;
							}
							goto IL_0167;
						}
						case 8:
							eTTask = ((ETTask)(((YIUI_SocialContactComponent)(self)).RefreshFriendList())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_009f;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							{
								flag = <success>5__2;
								break;
							}
							IL_009f:
							num2 = 3;
							continue;
							IL_0167:
							num2 = 9;
							continue;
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
		private struct <FriendOperate>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public EnumFriendOperateType operateType;

			public ulong targetGid;

			public YIUI_SocialContactComponent self;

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
					int num2 = ((num == 0) ? 12 : 1);
					object obj8 = default;
					object obj7 = default;
					int num10 = default;
					NetworkResult<ZoneFriendOperateResp> networkResult = default;
					RetInfo retInfo = default;
					object obj14 = default;
					object obj13 = default;
					int num16 = default;
					ZoneFriendOperateResp zoneFriendOperateResp2 = default;
					object obj4 = default;
					object obj6 = default;
					int num7 = default;
					int? num14 = default;
					int num11 = default;
					RetInfo retInfo2 = default;
					object obj10 = default;
					object obj12 = default;
					int num13 = default;
					int? num15 = default;
					ETTask<NetworkResult<ZoneFriendOperateResp>> eTTask = default;
					object obj = default;
					object obj2 = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						object obj3;
						object obj5;
						int num6;
						int? num8;
						object obj15;
						object obj16;
						int num17;
						int num18;
						int num5;
						switch (num2)
						{
						case 14:
							flag = (byte)(1) != 0;
							break;
						case 7:
							obj3 = obj8;
							obj5 = obj7;
							num6 = num10;
							num8 = null;
							goto IL_03b7;
						case 16:
						{
							RetInfo retInfo4 = ((ZoneFriendOperateResp)(((NetworkResult<ZoneFriendOperateResp>*)((nint)(&networkResult)))->Data)).RetInfo;
							if (retInfo4 == null)
							{
								retInfo = retInfo4;
								num2 = 5;
							}
							else
							{
								retInfo = retInfo4;
								num2 = 13;
							}
							continue;
						}
						case 9:
							obj15 = obj14;
							obj16 = obj13;
							num17 = num16;
							num18 = -1;
							goto IL_03ef;
						case 4:
						{
							int num9 = ExprUtility.Add((-623570244), (674987335));
							ZoneFriendOperateResp zoneFriendOperateResp = ((NetworkResult<ZoneFriendOperateResp>*)((nint)(&networkResult)))->Data;
							if (zoneFriendOperateResp == null)
							{
								zoneFriendOperateResp2 = zoneFriendOperateResp;
								num10 = num9;
								obj7 = "ZoneCsFriendOperate";
								obj8 = "[SocialContact][Network] 协议 {0}({1}) 接收失败, RetCode={2}";
								num2 = 7;
							}
							else
							{
								zoneFriendOperateResp2 = zoneFriendOperateResp;
								num10 = num9;
								obj7 = "ZoneCsFriendOperate";
								obj8 = "[SocialContact][Network] 协议 {0}({1}) 接收失败, RetCode={2}";
								num2 = 8;
							}
							continue;
						}
						case 6:
							obj3 = obj4;
							obj5 = obj6;
							num6 = num7;
							num8 = null;
							goto IL_03b7;
						case 0:
							obj15 = obj14;
							obj16 = obj13;
							num17 = num16;
							num18 = num14.GetValueOrDefault();
							goto IL_03ef;
						case 10:
							if (num11 != 0)
							{
								num2 = 14;
								continue;
							}
							goto IL_018f;
						case 8:
						{
							object obj17 = obj8;
							object obj18 = obj7;
							int num19 = num10;
							RetInfo retInfo3 = ((ZoneFriendOperateResp)(zoneFriendOperateResp2)).RetInfo;
							if (retInfo3 == null)
							{
								retInfo2 = retInfo3;
								num7 = num19;
								obj6 = obj18;
								obj4 = obj17;
								num2 = 6;
							}
							else
							{
								retInfo2 = retInfo3;
								num7 = num19;
								obj6 = obj18;
								obj4 = obj17;
								num2 = 2;
							}
							continue;
						}
						case 11:
						{
							object obj9 = obj10;
							object obj11 = obj12;
							int num12 = num13;
							num14 = num15;
							if (!num14.HasValue)
							{
								num16 = num12;
								obj13 = obj11;
								obj14 = obj9;
								num2 = 9;
							}
							else
							{
								num16 = num12;
								obj13 = obj11;
								obj14 = obj9;
								num2 = 0;
							}
							continue;
						}
						case 15:
							networkResult = ((ETTask<NetworkResult<ZoneFriendOperateResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneFriendOperateResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 16;
								continue;
							}
							goto IL_018f;
						case 5:
							num5 = 0;
							goto IL_0359;
						default:
						{
							ZoneFriendOperateReq zoneFriendOperateReq = new ZoneFriendOperateReq();
							((ZoneFriendOperateReq)(zoneFriendOperateReq)).OptType = ((int)operateType);
							((ZoneFriendOperateReq)(zoneFriendOperateReq)).Gid = (targetGid);
							ZoneFriendOperateReq zoneFriendOperateReq2 = zoneFriendOperateReq;
							eTTask = ((ETTask<NetworkResult<ZoneFriendOperateResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFriendOperateResp>(((uint)ExprUtility.Add((-623570244), (674987335))), (IMsg)(zoneFriendOperateReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFriendOperateResp>>)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_030d;
						}
						case 12:
							eTTask = (ETTask<NetworkResult<ZoneFriendOperateResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_030d;
						case 2:
							obj3 = obj4;
							obj5 = obj6;
							num6 = num7;
							num8 = ((RetInfo)(retInfo2)).RetCode;
							goto IL_03b7;
						case 17:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							num5 = ((((RetInfo)(retInfo)).RetCode == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
							goto IL_0359;
						case 3:
							{
								Log.LogError((string)(obj), (string)(obj2), ((uint)num3), (num4));
								flag = (byte)(0) != 0;
								break;
							}
							IL_030d:
							num2 = 15;
							continue;
							IL_0359:
							num11 = num5;
							num2 = 10;
							continue;
							IL_03ef:
							num4 = num18;
							num3 = num17;
							obj2 = obj16;
							obj = obj15;
							num2 = 3;
							continue;
							IL_03b7:
							num15 = num8;
							num13 = num6;
							obj12 = obj5;
							obj10 = obj3;
							num2 = 11;
							continue;
							IL_018f:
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
		private struct <GetFriendList>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<(List<ZoneFriendListItem> items, uint totalCount)> <>t__builder;

			public EnumFriendListType listType;

			public int offset;

			public int limit;

			public YIUI_SocialContactComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				(List<ZoneFriendListItem>, uint) tuple;
				try
				{
					int num2 = ((num != 0) ? 4 : 6);
					NetworkResult<ZoneFriendGetListResp> networkResult = default;
					ETTask<NetworkResult<ZoneFriendGetListResp>> eTTask = default;
					RetInfo retInfo2 = default;
					List<ZoneFriendListItem> list = default;
					int num4 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 11:
							networkResult = ((ETTask<NetworkResult<ZoneFriendGetListResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneFriendGetListResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 9;
								continue;
							}
							goto IL_01b9;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<(List<ZoneFriendListItem>, uint)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							num3 = ((((RetInfo)(retInfo2)).RetCode == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
							goto IL_02cc;
						default:
						{
							ZoneFriendGetListReq zoneFriendGetListReq = new ZoneFriendGetListReq();
							((ZoneFriendGetListReq)(zoneFriendGetListReq)).Type = ((int)listType);
							((ZoneFriendGetListReq)(zoneFriendGetListReq)).Offset = (offset);
							((ZoneFriendGetListReq)(zoneFriendGetListReq)).Limit = (limit);
							ZoneFriendGetListReq zoneFriendGetListReq2 = zoneFriendGetListReq;
							eTTask = ((ETTask<NetworkResult<ZoneFriendGetListResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFriendGetListResp>(((uint)(51417089)), (IMsg)(zoneFriendGetListReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFriendGetListResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_018e;
						}
						case 10:
							num3 = 0;
							goto IL_02cc;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneFriendGetListResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018e;
						case 7:
							list.AddRange(((ZoneFriendGetListResp)(((NetworkResult<ZoneFriendGetListResp>*)((nint)(&networkResult)))->Data)).ListItem);
							goto IL_0239;
						case 5:
							list = new List<ZoneFriendListItem>();
							if (((ZoneFriendGetListResp)(((NetworkResult<ZoneFriendGetListResp>*)((nint)(&networkResult)))->Data)).ListItem != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0239;
						case 2:
							tuple = (list, ((ZoneFriendGetListResp)(((NetworkResult<ZoneFriendGetListResp>*)((nint)(&networkResult)))->Data)).TotalCnt);
							break;
						case 0:
							if (num4 != 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_01b9;
						case 9:
						{
							RetInfo retInfo = ((ZoneFriendGetListResp)(((NetworkResult<ZoneFriendGetListResp>*)((nint)(&networkResult)))->Data)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								num2 = 10;
							}
							else
							{
								retInfo2 = retInfo;
								num2 = 8;
							}
							continue;
						}
						case 3:
							{
								Log.LogError((string)("[SocialContact][Network] 协议 {0}({1}) 接收失败"), (string)("ZoneCsFriendGetList"), ((uint)(51417089)));
								tuple = (new List<ZoneFriendListItem>(), (uint)ExprUtility.Multiply((-1691519837), (0)));
								break;
							}
							IL_02cc:
							num4 = num3;
							num2 = 0;
							continue;
							IL_0239:
							num2 = 2;
							continue;
							IL_01b9:
							num2 = 3;
							continue;
							IL_018e:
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
					((ETAsyncTaskMethodBuilder<(List<ZoneFriendListItem>, uint)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<(List<ZoneFriendListItem>, uint)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((tuple));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<(List<ZoneFriendListItem>, uint)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshBlackList>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public YIUI_SocialContactComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask<(List<ZoneFriendListItem>, uint)> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<(List<ZoneFriendListItem>, uint)>)(((YIUI_SocialContactComponent)(self)).GetFriendList((EnumFriendListType)(3), (ExprUtility.Multiply((-1691519837), (0))), (20)))).GetAwaiter();
							if (!((ETTask<(List<ZoneFriendListItem>, uint)>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_005d;
						case 2:
							eTTask = (ETTask<(List<ZoneFriendListItem>, uint)>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005d;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(List<ZoneFriendListItem>, uint)>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								var (list, num3) = ((ETTask<(List<ZoneFriendListItem>, uint)>)(eTTask)).GetResult();
								((YIUI_SocialContactComponent)(self)).BlackList = (List<ZoneFriendListItem>)(list);
								((YIUI_SocialContactComponent)(self)).TotalBlackCount = ((int)num3);
								break;
							}
							IL_005d:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshFriendList>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public YIUI_SocialContactComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<(List<ZoneFriendListItem>, uint)> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<(List<ZoneFriendListItem>, uint)>)(((YIUI_SocialContactComponent)(self)).GetFriendList((EnumFriendListType)(1), (ExprUtility.Multiply((-1691519837), (0))), (20)))).GetAwaiter();
							if (!((ETTask<(List<ZoneFriendListItem>, uint)>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0049;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(List<ZoneFriendListItem>, uint)>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask<(List<ZoneFriendListItem>, uint)>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
						case 0:
							{
								var (list, num3) = ((ETTask<(List<ZoneFriendListItem>, uint)>)(eTTask)).GetResult();
								((YIUI_SocialContactComponent)(self)).FriendList = (List<ZoneFriendListItem>)(list);
								((YIUI_SocialContactComponent)(self)).TotalFriendCount = ((int)num3);
								break;
							}
							IL_0049:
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
		private struct <RefreshRequestList>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public YIUI_SocialContactComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask<(List<ZoneFriendListItem>, uint)> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<(List<ZoneFriendListItem>, uint)>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0108;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(List<ZoneFriendListItem>, uint)>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask<(List<ZoneFriendListItem>, uint)>)(((YIUI_SocialContactComponent)(self)).GetFriendList((EnumFriendListType)(2), (0), (20)))).GetAwaiter();
							if (!((ETTask<(List<ZoneFriendListItem>, uint)>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0108;
						case 1:
							{
								var (list, num3) = ((ETTask<(List<ZoneFriendListItem>, uint)>)(eTTask)).GetResult();
								((YIUI_SocialContactComponent)(self)).RequestList = (List<ZoneFriendListItem>)(list);
								((YIUI_SocialContactComponent)(self)).TotalRequestCount = ((int)num3);
								break;
							}
							IL_0108:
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
		private struct <RejectFriend>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public YIUI_SocialContactComponent self;

			public ulong targetGid;

			private bool <success>5__2;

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
					int num2 = ((num != 0) ? 0 : 7);
					ETTask<bool> eTTask = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num != (1)) ? 6 : 4);
							continue;
						case 5:
						{
							bool flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							<success>5__2 = flag2;
							if (<success>5__2)
							{
								num2 = 9;
								continue;
							}
							goto IL_010d;
						}
						case 6:
							eTTask = ((ETTask<bool>)(((YIUI_SocialContactComponent)(self)).FriendOperate((EnumFriendOperateType)(3), (targetGid)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0082;
						case 8:
							((ETTask)(eTTask2)).GetResult();
							goto IL_010d;
						case 7:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0082;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 4:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0119;
						case 9:
							eTTask2 = ((ETTask)(((YIUI_SocialContactComponent)(self)).RefreshRequestList())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0119;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								flag = <success>5__2;
								break;
							}
							IL_0119:
							num2 = 8;
							continue;
							IL_010d:
							num2 = 2;
							continue;
							IL_0082:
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
		private struct <RemoveFromBlackList>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public YIUI_SocialContactComponent self;

			public ulong targetGid;

			private bool <success>5__2;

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
					int num2 = ((num == 0) ? 0 : 5);
					ETTask<bool> eTTask = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0176;
						case 3:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
						{
							bool flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							<success>5__2 = flag2;
							if (<success>5__2)
							{
								num2 = 4;
								continue;
							}
							goto IL_0134;
						}
						case 4:
							eTTask2 = ((ETTask)(((YIUI_SocialContactComponent)(self)).RefreshBlackList())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_019a;
						default:
							num2 = ((num == (1)) ? 9 : 7);
							continue;
						case 6:
							((ETTask)(eTTask2)).GetResult();
							goto IL_0134;
						case 9:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019a;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = ((ETTask<bool>)(((YIUI_SocialContactComponent)(self)).FriendOperate((EnumFriendOperateType)(5), (targetGid)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0176;
						case 2:
							{
								flag = <success>5__2;
								break;
							}
							IL_0176:
							num2 = 8;
							continue;
							IL_0134:
							num2 = 2;
							continue;
							IL_019a:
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
		private struct <SearchFriend>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneFriendListItem> <>t__builder;

			public string searchText;

			public YIUI_SocialContactComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneFriendListItem zoneFriendListItem;
				try
				{
					int num2 = ((num != 0) ? 12 : 5);
					ZoneFriendSearchReq zoneFriendSearchReq = default;
					ETTask<NetworkResult<ZoneFriendSearchResp>> eTTask = default;
					NetworkResult<ZoneFriendSearchResp> networkResult = default;
					RetInfo retInfo = default;
					int num4 = default;
					ulong result = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 13:
							((ZoneFriendSearchReq)(zoneFriendSearchReq)).Type = (2);
							((ZoneFriendSearchReq)(zoneFriendSearchReq)).Name = (string)(searchText);
							goto IL_014a;
						default:
							num2 = ((!string.IsNullOrEmpty(searchText)) ? 7 : 4);
							continue;
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneFriendSearchResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0210;
						case 8:
						{
							RetInfo retInfo2 = ((ZoneFriendSearchResp)(((NetworkResult<ZoneFriendSearchResp>*)((nint)(&networkResult)))->Data)).RetInfo;
							if (retInfo2 == null)
							{
								retInfo = retInfo2;
								num2 = 11;
							}
							else
							{
								retInfo = retInfo2;
								num2 = 6;
							}
							continue;
						}
						case 14:
							if (num4 != 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_0175;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneFriendSearchResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneFriendSearchResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 8;
								continue;
							}
							goto IL_0175;
						case 11:
							num3 = 0;
							goto IL_031b;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneFriendListItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							num3 = ((((RetInfo)(retInfo)).RetCode == 0) ? 1 : 0);
							goto IL_031b;
						case 7:
							zoneFriendSearchReq = new ZoneFriendSearchReq();
							num2 = ((!ulong.TryParse(searchText, out result)) ? 13 : 10);
							continue;
						case 10:
							((ZoneFriendSearchReq)(zoneFriendSearchReq)).Type = (1);
							((ZoneFriendSearchReq)(zoneFriendSearchReq)).Gid = (result);
							goto IL_014a;
						case 9:
							eTTask = ((ETTask<NetworkResult<ZoneFriendSearchResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFriendSearchResp>(((uint)ExprUtility.Add((856862485), (-805445395))), (IMsg)(zoneFriendSearchReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFriendSearchResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0210;
						case 3:
							zoneFriendListItem = ((ZoneFriendSearchResp)(((NetworkResult<ZoneFriendSearchResp>*)((nint)(&networkResult)))->Data)).ListItem;
							break;
						case 4:
							Log.LogWarning((string)("[SocialContact] 搜索关键字为空"));
							zoneFriendListItem = null;
							break;
						case 2:
							{
								Log.LogError((string)("[SocialContact][Network] 协议 {0}({1}) 接收失败"), (string)("ZoneCsFriendSearch"), ((uint)ExprUtility.Add((856862485), (-805445395))));
								zoneFriendListItem = null;
								break;
							}
							IL_014a:
							num2 = 9;
							continue;
							IL_031b:
							num4 = num3;
							num2 = 14;
							continue;
							IL_0210:
							num2 = 0;
							continue;
							IL_0175:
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
					((ETAsyncTaskMethodBuilder<ZoneFriendListItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<ZoneFriendListItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneFriendListItem)(zoneFriendListItem));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneFriendListItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendChatMessage>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneChatInfoMsg> <>t__builder;

			public string content;

			public ulong receiverId;

			public string receiverName;

			public YIUI_SocialContactComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneChatInfoMsg zoneChatInfoMsg;
				try
				{
					int num2 = ((num == 0) ? 18 : 2);
					object obj8 = default;
					object obj7 = default;
					int num7 = default;
					RetInfo retInfo2 = default;
					NetworkResult<ZoneChatSendResp> networkResult = default;
					ZoneChatSendResp zoneChatSendResp = default;
					int num6 = default;
					object obj6 = default;
					object obj4 = default;
					RetInfo retInfo3 = default;
					ETTask<NetworkResult<ZoneChatSendResp>> eTTask = default;
					int num14 = default;
					object obj16 = default;
					object obj15 = default;
					int num17 = default;
					int? num18 = default;
					int? num16 = default;
					int num12 = default;
					object obj14 = default;
					object obj12 = default;
					object obj = default;
					object obj2 = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						object obj9;
						object obj10;
						int num9;
						int? num10;
						int num8;
						object obj11;
						object obj13;
						int num11;
						int num13;
						switch (num2)
						{
						case 12:
							Log.LogWarning((string)("[SocialContact] 消息内容为空"));
							zoneChatInfoMsg = null;
							break;
						case 19:
							obj9 = obj8;
							obj10 = obj7;
							num9 = num7;
							num10 = ((RetInfo)(retInfo2)).RetCode;
							goto IL_04d5;
						case 13:
							zoneChatInfoMsg = ((ZoneChatSendResp)(((NetworkResult<ZoneChatSendResp>*)((nint)(&networkResult)))->Data)).ChatMsg;
							break;
						case 11:
							if (((ZoneChatSendResp)(((NetworkResult<ZoneChatSendResp>*)((nint)(&networkResult)))->Data)).ChatMsg != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_0331;
						case 8:
							obj9 = obj8;
							obj10 = obj7;
							num9 = num7;
							num10 = null;
							goto IL_04d5;
						case 0:
						{
							int num15 = ExprUtility.Add((-2105575350), (-2137970761));
							ZoneChatSendResp zoneChatSendResp2 = ((NetworkResult<ZoneChatSendResp>*)((nint)(&networkResult)))->Data;
							if (zoneChatSendResp2 == null)
							{
								zoneChatSendResp = zoneChatSendResp2;
								num6 = num15;
								obj6 = "ZoneCsChatSend";
								obj4 = "[SocialContact][Network] 协议 {0}({1}) 接收失败, RetCode={2}";
								num2 = 7;
							}
							else
							{
								zoneChatSendResp = zoneChatSendResp2;
								num6 = num15;
								obj6 = "ZoneCsChatSend";
								obj4 = "[SocialContact][Network] 协议 {0}({1}) 接收失败, RetCode={2}";
								num2 = 15;
							}
							continue;
						}
						case 20:
							num8 = ((((RetInfo)(retInfo3)).RetCode == 0) ? 1 : 0);
							goto IL_0477;
						case 3:
						{
							ZoneChatSendReq zoneChatSendReq = new ZoneChatSendReq();
							ZoneChatInfoMsg zoneChatInfoMsg2 = new ZoneChatInfoMsg();
							((ZoneChatInfoMsg)(zoneChatInfoMsg2)).Channel = (1);
							((ZoneChatInfoMsg)(zoneChatInfoMsg2)).MsgType = (1);
							ZoneChatRoleInfoMsg zoneChatRoleInfoMsg = new ZoneChatRoleInfoMsg();
							((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg)).PlayerId = (receiverId);
							((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg)).Name = (string)(receiverName);
							((ZoneChatInfoMsg)(zoneChatInfoMsg2)).Receiver = (ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg);
							((ZoneChatInfoMsg)(zoneChatInfoMsg2)).Content = (string)(content);
							((ZoneChatSendReq)(zoneChatSendReq)).ChatMsg = (ZoneChatInfoMsg)(zoneChatInfoMsg2);
							ZoneChatSendReq zoneChatSendReq2 = zoneChatSendReq;
							eTTask = ((ETTask<NetworkResult<ZoneChatSendResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneChatSendResp>(((uint)(51421185)), (IMsg)(zoneChatSendReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneChatSendResp>>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01a5;
						}
						case 1:
							if (num14 != 0)
							{
								num2 = 11;
								continue;
							}
							goto IL_03bf;
						case 14:
						{
							object obj17 = obj16;
							object obj18 = obj15;
							int num19 = num17;
							num18 = num16;
							if (!num18.HasValue)
							{
								num12 = num19;
								obj14 = obj18;
								obj12 = obj17;
								num2 = 9;
							}
							else
							{
								num12 = num19;
								obj14 = obj18;
								obj12 = obj17;
								num2 = 5;
							}
							continue;
						}
						case 5:
							obj11 = obj12;
							obj13 = obj14;
							num11 = num12;
							num13 = num18.GetValueOrDefault();
							goto IL_050d;
						case 18:
							eTTask = (ETTask<NetworkResult<ZoneChatSendResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a5;
						case 4:
						{
							RetInfo retInfo4 = ((ZoneChatSendResp)(((NetworkResult<ZoneChatSendResp>*)((nint)(&networkResult)))->Data)).RetInfo;
							if (retInfo4 == null)
							{
								retInfo3 = retInfo4;
								num2 = 10;
							}
							else
							{
								retInfo3 = retInfo4;
								num2 = 20;
							}
							continue;
						}
						case 17:
							((YIUI_SocialContactComponent)(self)).AddChatMessage((receiverId), (ZoneChatInfoMsg)(((ZoneChatSendResp)(((NetworkResult<ZoneChatSendResp>*)((nint)(&networkResult)))->Data)).ChatMsg));
							goto IL_0331;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = (string.IsNullOrEmpty(content) ? 12 : 3);
							continue;
						case 10:
							num8 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0477;
						case 21:
							networkResult = ((ETTask<NetworkResult<ZoneChatSendResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneChatSendResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 4;
								continue;
							}
							goto IL_03bf;
						case 9:
							obj11 = obj12;
							obj13 = obj14;
							num11 = num12;
							num13 = -1;
							goto IL_050d;
						case 7:
							obj9 = obj4;
							obj10 = obj6;
							num9 = num6;
							num10 = null;
							goto IL_04d5;
						case 15:
						{
							object obj3 = obj4;
							object obj5 = obj6;
							int num5 = num6;
							RetInfo retInfo = ((ZoneChatSendResp)(zoneChatSendResp)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								num7 = num5;
								obj7 = obj5;
								obj8 = obj3;
								num2 = 8;
							}
							else
							{
								retInfo2 = retInfo;
								num7 = num5;
								obj7 = obj5;
								obj8 = obj3;
								num2 = 19;
							}
							continue;
						}
						case 16:
							{
								Log.LogError((string)(obj), (string)(obj2), ((uint)num3), (num4));
								zoneChatInfoMsg = null;
								break;
							}
							IL_01a5:
							num2 = 21;
							continue;
							IL_0477:
							num14 = num8;
							num2 = 1;
							continue;
							IL_04d5:
							num16 = num10;
							num17 = num9;
							obj15 = obj10;
							obj16 = obj9;
							num2 = 14;
							continue;
							IL_050d:
							num4 = num13;
							num3 = num11;
							obj2 = obj13;
							obj = obj11;
							num2 = 16;
							continue;
							IL_0331:
							num2 = 13;
							continue;
							IL_03bf:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneChatInfoMsg)(zoneChatInfoMsg));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendMessageToCurrentFriend>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneChatInfoMsg> <>t__builder;

			public YIUI_SocialContactComponent self;

			public string content;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneChatInfoMsg zoneChatInfoMsg;
				try
				{
					int num2 = ((num != 0) ? 4 : 1);
					ETTask<ZoneChatInfoMsg> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask<ZoneChatInfoMsg>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 2:
							Log.LogWarning((string)("[SocialContact] 没有当前聊天对象"));
							zoneChatInfoMsg = null;
							break;
						case 3:
							eTTask = ((ETTask<ZoneChatInfoMsg>)(((YIUI_SocialContactComponent)(self)).SendChatMessage((((ZoneFriendListItem)(((YIUI_SocialContactComponent)(self)).CurrentChatFriend)).Id), (string)(((ZoneFriendListItem)(((YIUI_SocialContactComponent)(self)).CurrentChatFriend)).Name), (string)(content)))).GetAwaiter();
							if (!((ETTask<ZoneChatInfoMsg>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0054;
						default:
							num2 = ((((YIUI_SocialContactComponent)(self)).CurrentChatFriend == null) ? 2 : 3);
							continue;
						case 5:
							{
								zoneChatInfoMsg = ((ETTask<ZoneChatInfoMsg>)(eTTask)).GetResult();
								break;
							}
							IL_0054:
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
					((ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneChatInfoMsg)(zoneChatInfoMsg));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[EntitySystem]
		private static void Awake(this YIUI_SocialContactComponent self)
		{
			((YIUI_SocialContactComponent)(self)).FriendList = (List<ZoneFriendListItem>)(new List<ZoneFriendListItem>());
			((YIUI_SocialContactComponent)(self)).RequestList = (List<ZoneFriendListItem>)(new List<ZoneFriendListItem>());
			((YIUI_SocialContactComponent)(self)).BlackList = (List<ZoneFriendListItem>)(new List<ZoneFriendListItem>());
			((YIUI_SocialContactComponent)(self)).ChatMessages = (Dictionary<ulong, List<ZoneChatInfoMsg>>)(new Dictionary<ulong, List<ZoneChatInfoMsg>>());
			((YIUI_SocialContactComponent)(self)).UnreadMessageCount = (Dictionary<ulong, int>)(new Dictionary<ulong, int>());
		}

		[AsyncStateMachine(typeof(<SearchFriend>d__1))]
		public unsafe static ETTask<ZoneFriendListItem> SearchFriend(this YIUI_SocialContactComponent self, string searchText)
		{
			<SearchFriend>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneFriendListItem>.Create();
			obj.self = self;
			obj.searchText = searchText;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneFriendListItem>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<ZoneFriendListItem>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetFriendList>d__2))]
		public unsafe static ETTask<(List<ZoneFriendListItem> items, uint totalCount)> GetFriendList(this YIUI_SocialContactComponent self, EnumFriendListType listType, int offset = 0, int limit = 20)
		{
			<GetFriendList>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<(List<ZoneFriendListItem>, uint)>.Create();
			obj.self = self;
			obj.listType = listType;
			obj.offset = offset;
			obj.limit = limit;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<(List<ZoneFriendListItem>, uint)>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<(List<ZoneFriendListItem>, uint)>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<FriendOperate>d__3))]
		public unsafe static ETTask<bool> FriendOperate(this YIUI_SocialContactComponent self, EnumFriendOperateType operateType, ulong targetGid)
		{
			<FriendOperate>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.operateType = operateType;
			obj.targetGid = targetGid;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshFriendList>d__4))]
		public unsafe static ETTask RefreshFriendList(this YIUI_SocialContactComponent self)
		{
			<RefreshFriendList>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshRequestList>d__5))]
		public unsafe static ETTask RefreshRequestList(this YIUI_SocialContactComponent self)
		{
			<RefreshRequestList>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshBlackList>d__6))]
		public unsafe static ETTask RefreshBlackList(this YIUI_SocialContactComponent self)
		{
			<RefreshBlackList>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<AddFriend>d__7))]
		public unsafe static ETTask<bool> AddFriend(this YIUI_SocialContactComponent self, ulong targetGid)
		{
			<AddFriend>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.targetGid = targetGid;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<AcceptFriend>d__8))]
		public unsafe static ETTask<bool> AcceptFriend(this YIUI_SocialContactComponent self, ulong targetGid)
		{
			<AcceptFriend>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.targetGid = targetGid;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RejectFriend>d__9))]
		public unsafe static ETTask<bool> RejectFriend(this YIUI_SocialContactComponent self, ulong targetGid)
		{
			<RejectFriend>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.targetGid = targetGid;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<DeleteFriend>d__10))]
		public unsafe static ETTask<bool> DeleteFriend(this YIUI_SocialContactComponent self, ulong targetGid)
		{
			<DeleteFriend>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.targetGid = targetGid;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<AddToBlackList>d__11))]
		public unsafe static ETTask<bool> AddToBlackList(this YIUI_SocialContactComponent self, ulong targetGid)
		{
			<AddToBlackList>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.targetGid = targetGid;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RemoveFromBlackList>d__12))]
		public unsafe static ETTask<bool> RemoveFromBlackList(this YIUI_SocialContactComponent self, ulong targetGid)
		{
			<RemoveFromBlackList>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.targetGid = targetGid;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ClearAllRequests>d__13))]
		public unsafe static ETTask<bool> ClearAllRequests(this YIUI_SocialContactComponent self)
		{
			<ClearAllRequests>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool IsFriend(this YIUI_SocialContactComponent self, ulong targetGid)
		{
			int num = 2;
			List<ZoneFriendListItem> list = default;
			<>c__DisplayClass14_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return list.Exists(obj.<IsFriend>b__0);
				}
				obj = new <>c__DisplayClass14_0();
				obj.targetGid = targetGid;
				List<ZoneFriendListItem> list2 = ((YIUI_SocialContactComponent)(self)).FriendList;
				if (list2 == null)
				{
					list = list2;
					num = 1;
				}
				else
				{
					list = list2;
					num = 0;
				}
			}
		}

		public static bool CanAddFriend(this YIUI_SocialContactComponent self)
		{
			return ((YIUI_SocialContactComponent)(self)).TotalFriendCount < ExprUtility.Add((-2060908889), (2060908989));
		}

		public static ZoneFriendListItem GetFriend(this YIUI_SocialContactComponent self, ulong targetGid)
		{
			int num = 0;
			List<ZoneFriendListItem> list = default;
			<>c__DisplayClass16_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 2:
					return list.Find(obj.<GetFriend>b__0);
				}
				obj = new <>c__DisplayClass16_0();
				obj.targetGid = targetGid;
				List<ZoneFriendListItem> list2 = ((YIUI_SocialContactComponent)(self)).FriendList;
				if (list2 == null)
				{
					list = list2;
					num = 1;
				}
				else
				{
					list = list2;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<SendChatMessage>d__17))]
		public unsafe static ETTask<ZoneChatInfoMsg> SendChatMessage(this YIUI_SocialContactComponent self, ulong receiverId, string receiverName, string content)
		{
			<SendChatMessage>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>.Create();
			obj.self = self;
			obj.receiverId = receiverId;
			obj.receiverName = receiverName;
			obj.content = content;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void AddChatMessage(this YIUI_SocialContactComponent self, ulong friendId, ZoneChatInfoMsg msg)
		{
			if (msg == null)
			{
				return;
			}
						goto __obf_state_218_default;
			__obf_state_218_default:
				if (!((YIUI_SocialContactComponent)(self)).ChatMessages.ContainsKey(friendId))
				{
					goto __obf_state_218_2;
				}
				goto IL_0047;
			__obf_state_218_2:
				((YIUI_SocialContactComponent)(self)).ChatMessages[friendId] = new List<ZoneChatInfoMsg>();
				goto IL_0047;
			__obf_state_218_0:
				{
					((YIUI_SocialContactComponent)(self)).ChatMessages[friendId].Add(msg);
					((YIUI_SocialContactComponent)(self)).SaveChatToLocal((friendId));
					return;
				}
			IL_0047:
				goto __obf_state_218_0;


		}

		public static void OnChatNotifyReceived(this YIUI_SocialContactComponent self, List<ZoneChatInfoMsg> chatMsgs)
		{
			if (chatMsgs == null)
			{
				return;
			}
			int num = 0;
			ulong num2 = default;
			ZoneChatInfoMsg current = default;
			ZoneChatRoleInfoMsg zoneChatRoleInfoMsg = default;
			long num4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (chatMsgs.Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					List<ZoneChatInfoMsg>.Enumerator enumerator = chatMsgs.GetEnumerator();
					try
					{
						while (true)
						{
							num = 3;
							while (true)
							{
								long num3;
								switch (num)
								{
								case 2:
									if (((ZoneFriendListItem)(((YIUI_SocialContactComponent)(self)).CurrentChatFriend)).Id == num2)
									{
										break;
									}
									goto IL_007e;
								case 7:
								{
									ZoneChatRoleInfoMsg zoneChatRoleInfoMsg2 = ((ZoneChatInfoMsg)(current)).Sender;
									if (zoneChatRoleInfoMsg2 == null)
									{
										zoneChatRoleInfoMsg = zoneChatRoleInfoMsg2;
										num = 1;
									}
									else
									{
										zoneChatRoleInfoMsg = zoneChatRoleInfoMsg2;
										num = 4;
									}
									continue;
								}
								case 6:
									((YIUI_SocialContactComponent)(self)).IncrementUnreadCount((num2));
									break;
								case 3:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 8;
									continue;
								default:
									current = enumerator.Current;
									if (((ZoneChatInfoMsg)(current)).Channel == ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										num = 7;
										continue;
									}
									break;
								case 1:
									num3 = 0;
									goto IL_0197;
								case 5:
									num2 = (ulong)num4;
									if (num2 != 0L)
									{
										num = 0;
										continue;
									}
									break;
								case 4:
									num3 = (long)((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg)).PlayerId;
									goto IL_0197;
								case 0:
									{
										((YIUI_SocialContactComponent)(self)).AddChatMessage((num2), (ZoneChatInfoMsg)(current));
										if (((YIUI_SocialContactComponent)(self)).CurrentChatFriend != null)
										{
											num = 2;
											continue;
										}
										goto IL_007e;
									}
									IL_0197:
									num4 = num3;
									num = 5;
									continue;
									IL_007e:
									num = 6;
									continue;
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
				num = 1;
			}
		}

		public static void StartChatWithFriend(this YIUI_SocialContactComponent self, ZoneFriendListItem friend)
		{
			if (friend != null)
			{
				switch (0)
				{
				}
				((YIUI_SocialContactComponent)(self)).CurrentChatFriend = (ZoneFriendListItem)(friend);
				((YIUI_SocialContactComponent)(self)).LoadChatFromLocal((((ZoneFriendListItem)(friend)).Id));
				((YIUI_SocialContactComponent)(self)).ClearUnreadCount((((ZoneFriendListItem)(friend)).Id));
			}
		}

		public static void EndCurrentChat(this YIUI_SocialContactComponent self)
		{
			((YIUI_SocialContactComponent)(self)).CurrentChatFriend = (ZoneFriendListItem)(null);
		}

		[AsyncStateMachine(typeof(<SendMessageToCurrentFriend>d__22))]
		public unsafe static ETTask<ZoneChatInfoMsg> SendMessageToCurrentFriend(this YIUI_SocialContactComponent self, string content)
		{
			<SendMessageToCurrentFriend>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>.Create();
			obj.self = self;
			obj.content = content;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<ZoneChatInfoMsg>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static List<ZoneChatInfoMsg> GetChatMessagesWithFriend(this YIUI_SocialContactComponent self, ulong friendId)
		{
			switch (0)
			{
			default:
			{
				if (((YIUI_SocialContactComponent)(self)).ChatMessages.TryGetValue(friendId, out var value))
				{
					return value;
				}
				return new List<ZoneChatInfoMsg>();
			}
			}
		}

		public static void ClearChatMessagesWithFriend(this YIUI_SocialContactComponent self, ulong friendId)
		{
						goto __obf_state_219_default;
			__obf_state_219_2:
				((YIUI_SocialContactComponent)(self)).ChatMessages[friendId].Clear();
				goto IL_001a;
			__obf_state_219_default:
				if (((YIUI_SocialContactComponent)(self)).ChatMessages.ContainsKey(friendId))
				{
					goto __obf_state_219_2;
				}
				goto IL_001a;
			__obf_state_219_1:
				{
					((YIUI_SocialContactComponent)(self)).ClearUnreadCount((friendId));
					((YIUI_SocialContactComponent)(self)).DeleteLocalChat((friendId));
					return;
				}
			IL_001a:
				goto __obf_state_219_1;


		}

		public static void ClearAllChatMessages(this YIUI_SocialContactComponent self)
		{
			((YIUI_SocialContactComponent)(self)).ChatMessages.Clear();
			((YIUI_SocialContactComponent)(self)).UnreadMessageCount.Clear();
		}

		public static void IncrementUnreadCount(this YIUI_SocialContactComponent self, ulong friendId)
		{
						goto __obf_state_220_default;
			__obf_state_220_default:
				if (!((YIUI_SocialContactComponent)(self)).UnreadMessageCount.ContainsKey(friendId))
				{
					goto __obf_state_220_2;
				}
				goto IL_005d;
			__obf_state_220_2:
				((YIUI_SocialContactComponent)(self)).UnreadMessageCount[friendId] = 0;
				goto IL_005d;
			__obf_state_220_1:
				{
					Dictionary<ulong, int> dictionary = ((YIUI_SocialContactComponent)(self)).UnreadMessageCount;
					int num2 = dictionary[friendId];
					dictionary[friendId] = ExprUtility.Add((num2), (1));
					return;
				}
			IL_005d:
				goto __obf_state_220_1;


		}

		public static void ClearUnreadCount(this YIUI_SocialContactComponent self, ulong friendId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((YIUI_SocialContactComponent)(self)).UnreadMessageCount.ContainsKey(friendId))
					{
						break;
					}
					return;
				case 0:
					((YIUI_SocialContactComponent)(self)).UnreadMessageCount[friendId] = 0;
					return;
				}
				num = 0;
			}
		}

		public static int GetUnreadCount(this YIUI_SocialContactComponent self, ulong friendId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (((YIUI_SocialContactComponent)(self)).UnreadMessageCount.TryGetValue(friendId, out var value))
					{
						return value;
					}
					break;
				}
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				}
				num = 1;
			}
		}

		public static int GetTotalUnreadCount(this YIUI_SocialContactComponent self)
		{
			switch (0)
			{
			default:
			{
				int num = ExprUtility.Multiply((-1691519837), (0));
				Dictionary<ulong, int>.ValueCollection.Enumerator enumerator = ((YIUI_SocialContactComponent)(self)).UnreadMessageCount.Values.GetEnumerator();
				try
				{
					while (true)
					{
						int num2 = 1;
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
								return num;
							}
							break;
						}
						int current = enumerator.Current;
						num += current;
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

		private static string GetLocalChatKey(ulong friendId)
		{
			return ZString.Format((string)("{0}{1}"), (string)("SocialContact_Chat_"), (friendId));
		}

		public static void SaveChatToLocal(this YIUI_SocialContactComponent self, ulong friendId)
		{
			int num = 0;
			List<ZoneChatInfoMsg> value = default;
			List<LocalChatMessage> list5 = default;
			LocalChatMessage localChatMessage8 = default;
			LocalChatMessage localChatMessage6 = default;
			int num4 = default;
			List<LocalChatMessage> list18 = default;
			LocalChatMessage localChatMessage31 = default;
			LocalChatMessage localChatMessage30 = default;
			ZoneChatRoleInfoMsg zoneChatRoleInfoMsg6 = default;
			List<LocalChatMessage> list4 = default;
			LocalChatMessage localChatMessage5 = default;
			LocalChatMessage localChatMessage4 = default;
			ZoneChatRoleInfoMsg zoneChatRoleInfoMsg2 = default;
			List<LocalChatMessage> list20 = default;
			LocalChatMessage localChatMessage35 = default;
			LocalChatMessage localChatMessage34 = default;
			object obj6 = default;
			object receiverName = default;
			LocalChatMessage localChatMessage10 = default;
			LocalChatMessage localChatMessage12 = default;
			List<LocalChatMessage> list7 = default;
			List<LocalChatMessage> list = default;
			ZoneChatInfoMsg zoneChatInfoMsg = default;
			ZoneChatRoleInfoMsg zoneChatRoleInfoMsg7 = default;
			LocalChatMessage localChatMessage23 = default;
			LocalChatMessage localChatMessage21 = default;
			List<LocalChatMessage> list13 = default;
			List<LocalChatMessage> list15 = default;
			LocalChatMessage localChatMessage26 = default;
			LocalChatMessage localChatMessage25 = default;
			object obj4 = default;
			object senderName = default;
			List<LocalChatMessage> list16 = default;
			LocalChatMessage localChatMessage28 = default;
			LocalChatMessage localChatMessage27 = default;
			long receiverId = default;
			List<LocalChatMessage> list11 = default;
			LocalChatMessage localChatMessage17 = default;
			LocalChatMessage localChatMessage19 = default;
			ZoneChatRoleInfoMsg zoneChatRoleInfoMsg4 = default;
			List<LocalChatMessage> list3 = default;
			LocalChatMessage localChatMessage2 = default;
			LocalChatMessage localChatMessage3 = default;
			long senderId = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((YIUI_SocialContactComponent)(self)).ChatMessages.TryGetValue(friendId, out value))
					{
						break;
					}
					return;
				case 1:
					if (value.Count == 0)
					{
						return;
					}
					try
					{
						num = 16;
						while (true)
						{
							List<LocalChatMessage> list6;
							LocalChatMessage localChatMessage9;
							LocalChatMessage localChatMessage7;
							object obj;
							List<LocalChatMessage> list19;
							LocalChatMessage localChatMessage32;
							LocalChatMessage localChatMessage33;
							object obj5;
							List<LocalChatMessage> list9;
							LocalChatMessage localChatMessage14;
							LocalChatMessage localChatMessage15;
							object obj3;
							List<LocalChatMessage> list8;
							LocalChatMessage localChatMessage13;
							LocalChatMessage localChatMessage11;
							object obj2;
							List<LocalChatMessage> list12;
							LocalChatMessage localChatMessage20;
							LocalChatMessage localChatMessage22;
							long num3;
							List<LocalChatMessage> list10;
							LocalChatMessage localChatMessage16;
							LocalChatMessage localChatMessage18;
							long num2;
							switch (num)
							{
							case 0:
								list6 = list5;
								localChatMessage9 = localChatMessage8;
								localChatMessage7 = localChatMessage6;
								obj = string.Empty;
								goto IL_036f;
							case 8:
								num = ((num4 >= value.Count) ? 3 : 13);
								break;
							case 19:
								list19 = list18;
								localChatMessage32 = localChatMessage31;
								localChatMessage33 = localChatMessage30;
								obj5 = null;
								goto IL_03e7;
							case 15:
								list19 = list18;
								localChatMessage32 = localChatMessage31;
								localChatMessage33 = localChatMessage30;
								obj5 = ((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg6)).Name;
								goto IL_03e7;
							case 10:
								list9 = list4;
								localChatMessage14 = localChatMessage5;
								localChatMessage15 = localChatMessage4;
								obj3 = ((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg2)).Name;
								goto IL_0347;
							case 12:
								list8 = list20;
								localChatMessage13 = localChatMessage35;
								localChatMessage11 = localChatMessage34;
								obj2 = obj6;
								if (obj2 == null)
								{
									receiverName = obj2;
									localChatMessage10 = localChatMessage11;
									localChatMessage12 = localChatMessage13;
									list7 = list8;
									num = 1;
									break;
								}
								goto IL_040f;
							case 5:
							{
								List<LocalChatMessage> list22 = list7;
								LocalChatMessage item = localChatMessage12;
								localChatMessage10.ReceiverName = (string)receiverName;
								list22.Add(item);
								num4 += 1;
								goto IL_0164;
							}
							default:
							{
								int num5 = Math.Max(0, value.Count - (10));
								list = new List<LocalChatMessage>();
								num4 = num5;
								goto IL_0164;
							}
							case 1:
								list8 = list7;
								localChatMessage13 = localChatMessage12;
								localChatMessage11 = localChatMessage10;
								obj2 = string.Empty;
								goto IL_040f;
							case 13:
							{
								zoneChatInfoMsg = value[num4];
								List<LocalChatMessage> list21 = list;
								LocalChatMessage localChatMessage36 = new LocalChatMessage
								{
									Content = ((ZoneChatInfoMsg)(zoneChatInfoMsg)).Content,
									SendTime = ((ZoneChatInfoMsg)(zoneChatInfoMsg)).SendTime
								};
								ZoneChatRoleInfoMsg zoneChatRoleInfoMsg8 = ((ZoneChatInfoMsg)(zoneChatInfoMsg)).Sender;
								if (zoneChatRoleInfoMsg8 == null)
								{
									zoneChatRoleInfoMsg7 = zoneChatRoleInfoMsg8;
									localChatMessage23 = localChatMessage36;
									localChatMessage21 = localChatMessage36;
									list13 = list21;
									num = 9;
								}
								else
								{
									zoneChatRoleInfoMsg7 = zoneChatRoleInfoMsg8;
									localChatMessage23 = localChatMessage36;
									localChatMessage21 = localChatMessage36;
									list13 = list21;
									num = 11;
								}
								break;
							}
							case 14:
								list6 = list15;
								localChatMessage9 = localChatMessage26;
								localChatMessage7 = localChatMessage25;
								obj = obj4;
								if (obj == null)
								{
									senderName = obj;
									localChatMessage6 = localChatMessage7;
									localChatMessage8 = localChatMessage9;
									list5 = list6;
									num = 0;
									break;
								}
								goto IL_036f;
							case 11:
								list12 = list13;
								localChatMessage20 = localChatMessage21;
								localChatMessage22 = localChatMessage23;
								num3 = (long)((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg7)).PlayerId;
								goto IL_030b;
							case 6:
							{
								List<LocalChatMessage> list17 = list16;
								LocalChatMessage localChatMessage29 = localChatMessage28;
								localChatMessage27.ReceiverId = (ulong)receiverId;
								ZoneChatRoleInfoMsg zoneChatRoleInfoMsg5 = ((ZoneChatInfoMsg)(zoneChatInfoMsg)).Receiver;
								if (zoneChatRoleInfoMsg5 == null)
								{
									zoneChatRoleInfoMsg6 = zoneChatRoleInfoMsg5;
									localChatMessage30 = localChatMessage29;
									localChatMessage31 = localChatMessage29;
									list18 = list17;
									num = 19;
								}
								else
								{
									zoneChatRoleInfoMsg6 = zoneChatRoleInfoMsg5;
									localChatMessage30 = localChatMessage29;
									localChatMessage31 = localChatMessage29;
									list18 = list17;
									num = 15;
								}
								break;
							}
							case 17:
								list10 = list11;
								localChatMessage16 = localChatMessage17;
								localChatMessage18 = localChatMessage19;
								num2 = (long)((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg4)).PlayerId;
								goto IL_03ab;
							case 7:
							{
								List<LocalChatMessage> list14 = list5;
								LocalChatMessage localChatMessage24 = localChatMessage8;
								localChatMessage6.SenderName = (string)senderName;
								ZoneChatRoleInfoMsg zoneChatRoleInfoMsg3 = ((ZoneChatInfoMsg)(zoneChatInfoMsg)).Receiver;
								if (zoneChatRoleInfoMsg3 == null)
								{
									zoneChatRoleInfoMsg4 = zoneChatRoleInfoMsg3;
									localChatMessage19 = localChatMessage24;
									localChatMessage17 = localChatMessage24;
									list11 = list14;
									num = 18;
								}
								else
								{
									zoneChatRoleInfoMsg4 = zoneChatRoleInfoMsg3;
									localChatMessage19 = localChatMessage24;
									localChatMessage17 = localChatMessage24;
									list11 = list14;
									num = 17;
								}
								break;
							}
							case 9:
								list12 = list13;
								localChatMessage20 = localChatMessage21;
								localChatMessage22 = localChatMessage23;
								num3 = 0;
								goto IL_030b;
							case 18:
								list10 = list11;
								localChatMessage16 = localChatMessage17;
								localChatMessage18 = localChatMessage19;
								num2 = 0;
								goto IL_03ab;
							case 4:
								list9 = list4;
								localChatMessage14 = localChatMessage5;
								localChatMessage15 = localChatMessage4;
								obj3 = null;
								goto IL_0347;
							case 2:
							{
								List<LocalChatMessage> list2 = list3;
								LocalChatMessage localChatMessage = localChatMessage2;
								localChatMessage3.SenderId = (ulong)senderId;
								ZoneChatRoleInfoMsg zoneChatRoleInfoMsg = ((ZoneChatInfoMsg)(zoneChatInfoMsg)).Sender;
								if (zoneChatRoleInfoMsg == null)
								{
									zoneChatRoleInfoMsg2 = zoneChatRoleInfoMsg;
									localChatMessage4 = localChatMessage;
									localChatMessage5 = localChatMessage;
									list4 = list2;
									num = 4;
								}
								else
								{
									zoneChatRoleInfoMsg2 = zoneChatRoleInfoMsg;
									localChatMessage4 = localChatMessage;
									localChatMessage5 = localChatMessage;
									list4 = list2;
									num = 10;
								}
								break;
							}
							case 3:
								{
									string text = JsonUtility.ToJson((new LocalChatStorage
									{
										Messages = list
									}));
									PlayerPrefs.SetString((string)(YIUI_SocialContactComponentSystem.GetLocalChatKey((friendId))), (string)(text));
									PlayerPrefs.Save();
									return;
								}
								IL_036f:
								senderName = obj;
								localChatMessage6 = localChatMessage7;
								localChatMessage8 = localChatMessage9;
								list5 = list6;
								num = 7;
								break;
								IL_040f:
								receiverName = obj2;
								localChatMessage10 = localChatMessage11;
								localChatMessage12 = localChatMessage13;
								list7 = list8;
								num = 5;
								break;
								IL_0347:
								obj4 = obj3;
								localChatMessage25 = localChatMessage15;
								localChatMessage26 = localChatMessage14;
								list15 = list9;
								num = 14;
								break;
								IL_03ab:
								receiverId = num2;
								localChatMessage27 = localChatMessage18;
								localChatMessage28 = localChatMessage16;
								list16 = list10;
								num = 6;
								break;
								IL_030b:
								senderId = num3;
								localChatMessage3 = localChatMessage22;
								localChatMessage2 = localChatMessage20;
								list3 = list12;
								num = 2;
								break;
								IL_03e7:
								obj6 = obj5;
								localChatMessage34 = localChatMessage33;
								localChatMessage35 = localChatMessage32;
								list20 = list19;
								num = 12;
								break;
								IL_0164:
								num = 8;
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
						Log.Error((string)(ZString.Format((string)("[SocialContact] 保存聊天记录失败: {0}"), (string)(ex2.Message))));
						return;
					}
				}
				num = 1;
			}
		}

		public static void LoadChatFromLocal(this YIUI_SocialContactComponent self, ulong friendId)
		{
			try
			{
				int num = 6;
				LocalChatStorage localChatStorage = default;
				string text = default;
				object obj = default;
				string text2 = default;
				while (true)
				{
					switch (num)
					{
					case 7:
						if (localChatStorage.Messages.Count == 0)
						{
							return;
						}
						num = 3;
						break;
					case 5:
						localChatStorage = JsonUtility.FromJson<LocalChatStorage>((string)(text));
						obj = localChatStorage?.Messages;
						num = 2;
						break;
					default:
						text2 = YIUI_SocialContactComponentSystem.GetLocalChatKey((friendId));
						if (!PlayerPrefs.HasKey((string)(text2)))
						{
							return;
						}
						num = 4;
						break;
					case 3:
						if (!((YIUI_SocialContactComponent)(self)).ChatMessages.ContainsKey(friendId))
						{
							num = 0;
							break;
						}
						goto IL_00ca;
					case 0:
						((YIUI_SocialContactComponent)(self)).ChatMessages[friendId] = new List<ZoneChatInfoMsg>();
						goto IL_00ca;
					case 8:
						if (((YIUI_SocialContactComponent)(self)).ChatMessages[friendId].Count <= 0)
						{
							num = 1;
							break;
						}
						return;
					case 4:
						text = PlayerPrefs.GetString((string)(text2));
						if (string.IsNullOrEmpty(text))
						{
							return;
						}
						num = 5;
						break;
					case 2:
						if (obj != null)
						{
							num = 7;
							break;
						}
						return;
					case 1:
						{
							List<LocalChatMessage>.Enumerator enumerator = localChatStorage.Messages.GetEnumerator();
							try
							{
								while (true)
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												return;
											}
											num = 0;
											continue;
										}
										break;
									}
									LocalChatMessage current = enumerator.Current;
									ZoneChatInfoMsg zoneChatInfoMsg = new ZoneChatInfoMsg();
									((ZoneChatInfoMsg)(zoneChatInfoMsg)).Content = (string)(current.Content);
									((ZoneChatInfoMsg)(zoneChatInfoMsg)).SendTime = (current.SendTime);
									((ZoneChatInfoMsg)(zoneChatInfoMsg)).Channel = (1);
									ZoneChatRoleInfoMsg zoneChatRoleInfoMsg = new ZoneChatRoleInfoMsg();
									((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg)).PlayerId = (current.SenderId);
									((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg)).Name = (string)(current.SenderName);
									((ZoneChatInfoMsg)(zoneChatInfoMsg)).Sender = (ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg);
									ZoneChatRoleInfoMsg zoneChatRoleInfoMsg2 = new ZoneChatRoleInfoMsg();
									((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg2)).PlayerId = (current.ReceiverId);
									((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg2)).Name = (string)(current.ReceiverName);
									((ZoneChatInfoMsg)(zoneChatInfoMsg)).Receiver = (ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg2);
									ZoneChatInfoMsg item = zoneChatInfoMsg;
									((YIUI_SocialContactComponent)(self)).ChatMessages[friendId].Add(item);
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
						IL_00ca:
						num = 8;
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
				Log.Error((string)(ZString.Format((string)("[SocialContact] 加载聊天记录失败: {0}"), (string)(ex2.Message))));
			}
		}

		public static void DeleteLocalChat(this YIUI_SocialContactComponent self, ulong friendId)
		{
			try
			{
				int num = 0;
				string text = default;
				while (true)
				{
					switch (num)
					{
					default:
						text = YIUI_SocialContactComponentSystem.GetLocalChatKey((friendId));
						if (PlayerPrefs.HasKey((string)(text)))
						{
							break;
						}
						return;
					case 1:
						PlayerPrefs.DeleteKey((string)(text));
						PlayerPrefs.Save();
						return;
					}
					num = 1;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.Error((string)(ZString.Format((string)("[SocialContact] 删除本地聊天记录失败: {0}"), (string)(ex2.Message))));
			}
		}
	}
}
