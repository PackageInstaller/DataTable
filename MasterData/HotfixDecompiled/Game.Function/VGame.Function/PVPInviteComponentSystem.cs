namespace VGame.Function
{
	[FriendOf(typeof(PVPArenaComponent))]
	public static class PVPInviteComponentSystem
	{
		public class PVPInviteComponentAwakeSystem : AwakeSystem<PVPInviteComponent>
		{
			protected override void Awake(PVPInviteComponent self)
			{
				Log.Info((string)("[InvitePVP] Awake"));
			}
		}

		public class PVPInviteComponentDestroySystem : DestroySystem<PVPInviteComponent>
		{
			protected override void Destroy(PVPInviteComponent self)
			{
				Log.Info((string)("[InvitePVP] Destroy"));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static NetworkErrorHandle <>9__16_0;

			public static NetworkReceiveErrorHandle <>9__16_1;

			internal void <QuitRoomOnAbort>b__16_0(NET_ERROR_TYPE err)
			{
			}

			internal void <QuitRoomOnAbort>b__16_1(string retMsg, int retCode)
			{
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public PVPInviteComponent self;

			internal void <GenerateInviteCode>b__0(string retMsg, int retCode)
			{
				PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(self), (string)(retMsg), (retCode));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public PVPInviteComponent self;

			internal void <SetReady>b__0(string retMsg, int retCode)
			{
				PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(self), (string)(retMsg), (retCode));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public PVPInviteComponent self;

			internal void <KickGuest>b__0(string retMsg, int retCode)
			{
				PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(self), (string)(retMsg), (retCode));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_0
		{
			public PVPInviteComponent self;

			internal void <QuitRoom>b__0(string retMsg, int retCode)
			{
				PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(self), (string)(retMsg), (retCode));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass20_0
		{
			public PVPInviteComponent self;

			internal void <RequestRoomInfo>b__0(string retMsg, int retCode)
			{
				PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(self), (string)(retMsg), (retCode));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public PVPInviteComponent self;

			internal void <CreateRoom>b__0(string retMsg, int retCode)
			{
				PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(self), (string)(retMsg), (retCode));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CreateRoom>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPInviteComponent self;

			public int roomType;

			public bool isObserve;

			private <>c__DisplayClass6_0 <>8__1;

			public bool recoverExistingRoom;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						3 => 7, 
						4 => 1, 
						0 => 22, 
						1 => 11, 
						2 => 9, 
						_ => 13, 
					};
					ETTask eTTask = default;
					ETTask<NetworkResult<ZoneRoomCreateResp>> eTTask3 = default;
					ETTask<bool> eTTask2 = default;
					int num3 = default;
					NetworkResult<ZoneRoomCreateResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							((ETTask)(eTTask)).GetResult();
							num2 = ((((PVPInviteComponent)(<>8__1.self)).RoomId == 0L) ? 14 : 6);
							continue;
						case 12:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomCreateResp>>*)((UIntPtr)(&eTTask3)), ref this);
							return;
						case 14:
							eTTask = ((ETTask)(((PVPInviteComponent)(<>8__1.self)).CreateRoom((roomType), ((isObserve ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0598;
						case 3:
							num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							eTTask2 = ((ETTask<bool>)(((PVPInviteComponent)(<>8__1.self)).RequestRoomInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 25;
								continue;
							}
							goto IL_04d7;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0507;
						case 0:
							Log.Error((string)(ZString.Format((string)("[InvitePVP] CreateRoom failed retCode:{0}"), (num3))));
							break;
						case 10:
							Log.Error((string)("[InvitePVP] CreateRoom 仍被判定在房间中，放弃恢复"));
							break;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ed;
						case 19:
							num2 = ((!((ETTask<bool>)(eTTask2)).GetResult()) ? 2 : 15);
							continue;
						case 21:
							Log.LogInfo((string)("[PVPResume][Invite] CreateRoom ok roomId={0} isOwner={1}"), (((PVPInviteComponent)(<>8__1.self)).RoomId), ((((PVPInviteComponent)(<>8__1.self)).IsOwner ? ((byte)1) : ((byte)0))) != 0);
							PVPInviteComponentSystem.HandleRoomCreated((PVPInviteComponent)(<>8__1.self), (ZoneRoomCreateResp)(((NetworkResult<ZoneRoomCreateResp>*)((nint)(&networkResult)))->Data), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							break;
						case 2:
							Log.LogWarning((string)("[InvitePVP] CreateRoom 命中已存在房间但拉取失败，退房后重建"));
							eTTask = ((ETTask)(((PVPInviteComponent)(<>8__1.self)).QuitRoom((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0507;
						case 23:
							num3 = PVPInviteComponentSystem.GetRetCode<ZoneRoomCreateResp>((networkResult));
							Log.LogInfo((string)("[PVPResume][Invite] CreateRoom fail retCode={0} isInRoom={1}"), (num3), (((num3 == (-301401)) ? ((byte)1) : ((byte)0))) != 0);
							num2 = ((num3 == (-301401)) ? 20 : 0);
							continue;
						default:
						{
							<>8__1 = new <>c__DisplayClass6_0();
							<>8__1.self = self;
							PVPArenaComponent pVPArenaComponent = ((Entity)(<>8__1.self)).GetParent<PVPArenaComponent>();
							Log.Info((string)(ZString.Format((string)("[InvitePVP] CreateRoom roomType={0} isObserve={1}"), (roomType), ((isObserve ? ((byte)1) : ((byte)0))) != 0)));
							ZoneRoomCreateReq zoneRoomCreateReq = new ZoneRoomCreateReq();
							((ZoneRoomCreateReq)(zoneRoomCreateReq)).RoomType = (roomType);
							((ZoneRoomCreateReq)(zoneRoomCreateReq)).IsObserve = ((isObserve ? ((byte)1) : ((byte)0))) != 0;
							ZoneRoomCreateReq zoneRoomCreateReq2 = zoneRoomCreateReq;
							eTTask3 = ((ETTask<NetworkResult<ZoneRoomCreateResp>>)(((NetworkComponent)(((Entity)(((Entity)(pVPArenaComponent)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneRoomCreateResp>(((uint)51437569), (IMsg)(zoneRoomCreateReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(<>8__1.self), (string)(retMsg), (retCode));
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomCreateResp>>)(eTTask3)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0290;
						}
						case 18:
							networkResult = ((ETTask<NetworkResult<ZoneRoomCreateResp>>)(eTTask3)).GetResult();
							num2 = (((NetworkResult<ZoneRoomCreateResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 21 : 23);
							continue;
						case 16:
							((ETTask)(eTTask)).GetResult();
							break;
						case 24:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 22:
							eTTask3 = (ETTask<NetworkResult<ZoneRoomCreateResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0290;
						case 20:
							num2 = (recoverExistingRoom ? 5 : 10);
							continue;
						case 6:
							Log.Error((string)("[InvitePVP] CreateRoom 退房失败，保留现状"));
							break;
						case 15:
							eTTask = ((ETTask)(((PVPInviteComponent)(<>8__1.self)).EnterExistingRoom())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 24;
								continue;
							}
							goto IL_01ed;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0598;
						case 11:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04d7;
						case 25:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 17:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0507:
							num2 = 8;
							continue;
							IL_0290:
							num2 = 18;
							continue;
							IL_04d7:
							num2 = 19;
							continue;
							IL_0598:
							num2 = 17;
							continue;
							IL_01ed:
							num2 = 16;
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
		private struct <EnterExistingRoom>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPInviteComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						1 => 1, 
						0 => 8, 
						2 => 4, 
						_ => 0, 
					};
					ETTask eTTask = default;
					PVPArenaComponent pVPArenaComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							PVPInviteComponentSystem.PublishEvent<PVPRoomInfoUpdatedEvent>((PVPInviteComponent)(self), (new PVPRoomInfoUpdatedEvent
							{
								RoomInfo = ((PVPInviteComponent)(self)).CurrentRoom
							}));
							eTTask = ((ETTask)(PVPInviteComponentSystem.OpenRoomPanelWhenUiReady((PVPInviteComponent)(self)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_006c;
						case 9:
							((ETTask)(eTTask)).GetResult();
							goto IL_0291;
						case 11:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PVPInviteComponent)(self)).NormalizeStaleReady())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_012f;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask = ((ETTask)(((PVPArenaComponent)(pVPArenaComponent)).SwitchPhase((EPVPArenaPhase)(11)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01d3;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d3;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006c;
						default:
							pVPArenaComponent = ((Entity)(self)).GetParent<PVPArenaComponent>();
							Log.LogWarning((string)("[InvitePVP] 回到残留房间 roomId={0} isOwner={1}"), (((PVPInviteComponent)(self)).RoomId), ((((PVPInviteComponent)(self)).IsOwner ? ((byte)1) : ((byte)0))) != 0);
							if (pVPArenaComponent.CurrentPhase != (EPVPArenaPhase)(11))
							{
								num2 = 6;
								continue;
							}
							goto IL_0291;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								PVPInviteComponentSystem.TryStartPreBattle((PVPInviteComponent)(self));
								break;
							}
							IL_0291:
							num2 = 7;
							continue;
							IL_01d3:
							num2 = 9;
							continue;
							IL_006c:
							num2 = 11;
							continue;
							IL_012f:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GenerateInviteCode>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPInviteComponent self;

			private <>c__DisplayClass10_0 <>8__1;

			public bool showRefreshedTips;

			private ulong <roomId>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 9 : 7);
					ETTask<NetworkResult<ZoneRoomInviteCodeResp>> eTTask = default;
					NetworkResult<ZoneRoomInviteCodeResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (!((PVPInviteComponent)(<>8__1.self)).IsOwner)
							{
								break;
							}
							num2 = 2;
							continue;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomInviteCodeResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							PVPInviteComponentSystem.HandleInviteCode((PVPInviteComponent)(<>8__1.self), (ZoneRoomInviteCodeResp)(((NetworkResult<ZoneRoomInviteCodeResp>*)((nint)(&networkResult)))->Data), ((showRefreshedTips ? ((byte)1) : ((byte)0))) != 0);
							break;
						case 0:
							num2 = (((NetworkResult<ZoneRoomInviteCodeResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 4 : 5);
							continue;
						case 9:
							eTTask = (ETTask<NetworkResult<ZoneRoomInviteCodeResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b5;
						case 5:
							Log.Error((string)(ZString.Format((string)("[InvitePVP] GenerateInviteCode failed retCode:{0}"), (PVPInviteComponentSystem.GetRetCode<ZoneRoomInviteCodeResp>((networkResult))))));
							break;
						case 2:
						{
							PVPArenaComponent pVPArenaComponent = ((Entity)(<>8__1.self)).GetParent<PVPArenaComponent>();
							<roomId>5__2 = ((PVPInviteComponent)(<>8__1.self)).RoomId;
							Log.Info((string)("[InvitePVP] GenerateInviteCode"));
							ZoneRoomInviteCodeReq zoneRoomInviteCodeReq = new ZoneRoomInviteCodeReq();
							eTTask = ((ETTask<NetworkResult<ZoneRoomInviteCodeResp>>)(((NetworkComponent)(((Entity)(((Entity)(pVPArenaComponent)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneRoomInviteCodeResp>(((uint)ExprUtility.Add((1343856405), (-1292418835))), (IMsg)(zoneRoomInviteCodeReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(<>8__1.self), (string)(retMsg), (retCode));
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomInviteCodeResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_02b5;
						}
						case 6:
							if (((PVPInviteComponent)(<>8__1.self)).RoomId != <roomId>5__2)
							{
								break;
							}
							num2 = 0;
							continue;
						case 8:
							networkResult = ((ETTask<NetworkResult<ZoneRoomInviteCodeResp>>)(eTTask)).GetResult();
							if (((PVPInviteComponent)(<>8__1.self)).RoomId != 0L)
							{
								num2 = 6;
								continue;
							}
							break;
						default:
							{
								<>8__1 = new <>c__DisplayClass10_0();
								<>8__1.self = self;
								if (((PVPInviteComponent)(<>8__1.self)).RoomId == 0L)
								{
									break;
								}
								num2 = 1;
								continue;
							}
							IL_02b5:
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
		private struct <GetRoomHistory>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<List<RoomSvrHistoryInfo>> <>t__builder;

			public PVPInviteComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				List<RoomSvrHistoryInfo> list;
				try
				{
					int num2 = ((num == 0) ? 1 : 8);
					ETTask<NetworkResult<ZoneRoomGetRoomHistoryResp>> eTTask = default;
					List<RoomSvrHistoryInfo> list2 = default;
					NetworkResult<ZoneRoomGetRoomHistoryResp> networkResult = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							PVPInviteComponent self = this.self;
							PVPArenaComponent pVPArenaComponent = ((Entity)(self)).GetParent<PVPArenaComponent>();
							Log.Info((string)("[InvitePVP] GetRoomHistory"));
							ZoneRoomGetRoomHistoryReq zoneRoomGetRoomHistoryReq = new ZoneRoomGetRoomHistoryReq();
							eTTask = ((ETTask<NetworkResult<ZoneRoomGetRoomHistoryResp>>)(((NetworkComponent)(((Entity)(((Entity)(pVPArenaComponent)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneRoomGetRoomHistoryResp>(((uint)51437577), (IMsg)(zoneRoomGetRoomHistoryReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(self), (string)(retMsg), (retCode));
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomGetRoomHistoryResp>>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01ef;
						}
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneRoomGetRoomHistoryResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ef;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<List<RoomSvrHistoryInfo>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomGetRoomHistoryResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							list2.Add(((RepeatedField<RoomSvrHistoryInfo>)(((ZoneRoomGetRoomHistoryResp)(((NetworkResult<ZoneRoomGetRoomHistoryResp>*)((nint)(&networkResult)))->Data)).History))[(num3)]);
							num3 += 1;
							goto IL_0233;
						case 0:
							list = list2;
							break;
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneRoomGetRoomHistoryResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneRoomGetRoomHistoryResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 3 : 2);
							continue;
						case 7:
							num2 = ((num3 < ((RepeatedField<RoomSvrHistoryInfo>)(((ZoneRoomGetRoomHistoryResp)(((NetworkResult<ZoneRoomGetRoomHistoryResp>*)((nint)(&networkResult)))->Data)).History)).Count) ? 5 : 0);
							continue;
						case 2:
							list2 = new List<RoomSvrHistoryInfo>();
							num3 = 0;
							goto IL_0233;
						case 3:
							{
								list = null;
								break;
							}
							IL_01ef:
							num2 = 4;
							continue;
							IL_0233:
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
					((ETAsyncTaskMethodBuilder<List<RoomSvrHistoryInfo>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<List<RoomSvrHistoryInfo>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((List<RoomSvrHistoryInfo>)(list));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<List<RoomSvrHistoryInfo>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetRoomHistoryDetail>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<RoomSvrHistoryInfo> <>t__builder;

			public PVPInviteComponent self;

			public int index;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RoomSvrHistoryInfo roomSvrHistoryInfo;
				try
				{
					int num2 = ((num == 0) ? 5 : 0);
					ETTask<NetworkResult<ZoneRoomGetRoomHistoryDetailResp>> eTTask = default;
					NetworkResult<ZoneRoomGetRoomHistoryDetailResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<RoomSvrHistoryInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomGetRoomHistoryDetailResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							PVPInviteComponent self = this.self;
							PVPArenaComponent pVPArenaComponent = ((Entity)(self)).GetParent<PVPArenaComponent>();
							Log.Info((string)(ZString.Format((string)("[InvitePVP] GetRoomHistoryDetail index={0}"), (index))));
							ZoneRoomGetRoomHistoryDetailReq zoneRoomGetRoomHistoryDetailReq = new ZoneRoomGetRoomHistoryDetailReq();
							((ZoneRoomGetRoomHistoryDetailReq)(zoneRoomGetRoomHistoryDetailReq)).Index = (index);
							ZoneRoomGetRoomHistoryDetailReq zoneRoomGetRoomHistoryDetailReq2 = zoneRoomGetRoomHistoryDetailReq;
							eTTask = ((ETTask<NetworkResult<ZoneRoomGetRoomHistoryDetailResp>>)(((NetworkComponent)(((Entity)(((Entity)(pVPArenaComponent)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneRoomGetRoomHistoryDetailResp>(((uint)(51437581)), (IMsg)(zoneRoomGetRoomHistoryDetailReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(self), (string)(retMsg), (retCode));
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomGetRoomHistoryDetailResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0051;
						}
						case 2:
							networkResult = ((ETTask<NetworkResult<ZoneRoomGetRoomHistoryDetailResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneRoomGetRoomHistoryDetailResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 4 : 1);
							continue;
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneRoomGetRoomHistoryDetailResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0051;
						case 4:
							roomSvrHistoryInfo = ((ZoneRoomGetRoomHistoryDetailResp)(((NetworkResult<ZoneRoomGetRoomHistoryDetailResp>*)((nint)(&networkResult)))->Data)).Detail;
							break;
						case 1:
							{
								roomSvrHistoryInfo = null;
								break;
							}
							IL_0051:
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
					((ETAsyncTaskMethodBuilder<RoomSvrHistoryInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<RoomSvrHistoryInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((RoomSvrHistoryInfo)(roomSvrHistoryInfo));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<RoomSvrHistoryInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <JoinRoom>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int inviteCode;

			public PVPInviteComponent self;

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
						2 => 13, 
						0 => 6, 
						1 => 9, 
						_ => 7, 
					};
					ETTask eTTask2 = default;
					ETTask<NetworkResult<ZoneRoomJoinRoomResp>> eTTask = default;
					NetworkResult<ZoneRoomJoinRoomResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							Log.LogWarning((string)("[InvitePVP] 加入命中残留房间，退房后重试"));
							eTTask2 = ((ETTask)(((PVPInviteComponent)(self)).QuitRoom((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0414;
						case 9:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0414;
						case 12:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomJoinRoomResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneRoomJoinRoomResp>>)(eTTask)).GetResult();
							if (PVPInviteComponentSystem.TryApplyJoined((PVPInviteComponent)(self), (networkResult), (inviteCode)))
							{
								num2 = 15;
								continue;
							}
							goto IL_0347;
						case 3:
							flag = (byte)(1) != 0;
							break;
						case 4:
							if (PVPInviteComponentSystem.GetRetCode<ZoneRoomJoinRoomResp>((networkResult)) == (-301401))
							{
								num2 = 5;
								continue;
							}
							goto IL_033b;
						case 17:
							networkResult = ((ETTask<NetworkResult<ZoneRoomJoinRoomResp>>)(eTTask)).GetResult();
							num2 = ((!PVPInviteComponentSystem.TryApplyJoined((PVPInviteComponent)(self), (networkResult), (inviteCode))) ? 11 : 3);
							continue;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneRoomJoinRoomResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03a5;
						case 5:
						{
							((PVPInviteComponent)(self)).RoomErrorShown = (((byte)(1))) != 0;
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = 0;
							TraceRt.ViewEnter((533978339));
							UIHelper.ShowTips((string)("你已在房间中，请先退出当前房间后再加入。"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto IL_033b;
						}
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomJoinRoomResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							if (PVPInviteComponentSystem.GetRetCode<ZoneRoomJoinRoomResp>((networkResult)) == (-301401))
							{
								num2 = 2;
								continue;
							}
							goto IL_0347;
						case 16:
							((ETTask)(eTTask2)).GetResult();
							eTTask = ((ETTask<NetworkResult<ZoneRoomJoinRoomResp>>)(PVPInviteComponentSystem.SendJoinRoom((PVPInviteComponent)(self), (inviteCode)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomJoinRoomResp>>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_02e4;
						default:
							Log.Info((string)(ZString.Format((string)("[InvitePVP] JoinRoom code={0}"), (inviteCode))));
							eTTask = ((ETTask<NetworkResult<ZoneRoomJoinRoomResp>>)(PVPInviteComponentSystem.SendJoinRoom((PVPInviteComponent)(self), (inviteCode)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomJoinRoomResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_03a5;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 15:
							flag = (byte)(1) != 0;
							break;
						case 13:
							eTTask = (ETTask<NetworkResult<ZoneRoomJoinRoomResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02e4;
						case 11:
							if (((PVPInviteComponent)(self)).RoomId == 0L)
							{
								num2 = 14;
								continue;
							}
							goto IL_0347;
						case 8:
							{
								Log.Error((string)(ZString.Format((string)("[InvitePVP] JoinRoom failed retCode:{0}"), (PVPInviteComponentSystem.GetRetCode<ZoneRoomJoinRoomResp>((networkResult))))));
								flag = (byte)(0) != 0;
								break;
							}
							IL_0414:
							num2 = 16;
							continue;
							IL_02e4:
							num2 = 0;
							continue;
							IL_0347:
							num2 = 4;
							continue;
							IL_03a5:
							num2 = 17;
							continue;
							IL_033b:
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
		private struct <KickGuest>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPInviteComponent self;

			private <>c__DisplayClass14_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 8);
					ETTask<NetworkResult<ZoneRoomKickGuestResp>> eTTask = default;
					int num3 = default;
					object obj2 = default;
					RoomSvrRoomInfo roomSvrRoomInfo2 = default;
					while (true)
					{
						int num4;
						object obj;
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomKickGuestResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							<>8__1 = new <>c__DisplayClass14_0();
							<>8__1.self = self;
							PVPArenaComponent pVPArenaComponent = ((Entity)(<>8__1.self)).GetParent<PVPArenaComponent>();
							Log.Info((string)("[InvitePVP] KickGuest"));
							ZoneRoomKickGuestReq zoneRoomKickGuestReq = new ZoneRoomKickGuestReq();
							eTTask = ((ETTask<NetworkResult<ZoneRoomKickGuestResp>>)(((NetworkComponent)(((Entity)(((Entity)(pVPArenaComponent)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneRoomKickGuestResp>(((uint)(51437578)), (IMsg)(zoneRoomKickGuestReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(<>8__1.self), (string)(retMsg), (retCode));
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomKickGuestResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01b6;
						}
						case 7:
						{
							NetworkResult<ZoneRoomKickGuestResp> networkResult = ((ETTask<NetworkResult<ZoneRoomKickGuestResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneRoomKickGuestResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 9;
								continue;
							}
							goto end_IL_0030;
						}
						case 4:
							PVPInviteComponentSystem.PublishEvent<PVPRoomOpponentQuitEvent>((PVPInviteComponent)(<>8__1.self), (default));
							goto end_IL_0030;
						case 1:
							num4 = num3;
							((RoomSvrRoomInfo)(((PVPInviteComponent)(<>8__1.self)).CurrentRoom)).Guest = (RoomSvrRoleInfo)(null);
							break;
						case 5:
							num4 = ((obj2 != null) ? 1 : 0);
							if (((PVPInviteComponent)(<>8__1.self)).CurrentRoom != null)
							{
								num3 = num4;
								num2 = 1;
								continue;
							}
							break;
						case 6:
							obj = null;
							goto IL_0304;
						case 10:
							obj = ((RoomSvrRoomInfo)(roomSvrRoomInfo2)).Guest;
							goto IL_0304;
						case 9:
						{
							Log.Info((string)("[InvitePVP] KickGuest success"));
							RoomSvrRoomInfo roomSvrRoomInfo = ((PVPInviteComponent)(<>8__1.self)).CurrentRoom;
							if (roomSvrRoomInfo == null)
							{
								roomSvrRoomInfo2 = roomSvrRoomInfo;
								num2 = 6;
							}
							else
							{
								roomSvrRoomInfo2 = roomSvrRoomInfo;
								num2 = 10;
							}
							continue;
						}
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneRoomKickGuestResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b6;
						case 11:
							((ETTask)(((PVPInviteComponent)(<>8__1.self)).GenerateInviteCode((((byte)(1))) != 0))).Coroutine();
							goto IL_0227;
						case 0:
							{
								if (num3 != 0)
								{
									num2 = 11;
									continue;
								}
								goto IL_0227;
							}
							IL_0227:
							num2 = 4;
							continue;
							IL_01b6:
							num2 = 7;
							continue;
							IL_0304:
							obj2 = obj;
							num2 = 5;
							continue;
						}
						num3 = num4;
						num2 = 0;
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
		private struct <NormalizeStaleReady>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPInviteComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 9 : 8);
					PVPArenaComponent pVPArenaComponent = default;
					ETTask<bool> eTTask = default;
					PVPBattlePrepareComponent pVPBattlePrepareComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							pVPArenaComponent = ((Entity)(self)).GetParent<PVPArenaComponent>();
							if (pVPArenaComponent != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_011f;
						case 5:
							eTTask = ((ETTask<bool>)(((PVPInviteComponent)(self)).SetReady((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0089;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (!PVPInviteComponentSystem.IsBothReady((PVPInviteComponent)(self)))
							{
								break;
							}
							num2 = 2;
							continue;
						case 4:
							if (((PVPBattlePrepareComponent)(pVPBattlePrepareComponent)).RoomStartRunning)
							{
								break;
							}
							goto IL_011f;
						case 9:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0089;
						case 3:
							if (pVPArenaComponent.CurrentPhase == (EPVPArenaPhase)(11))
							{
								num2 = 6;
								continue;
							}
							break;
						case 1:
							if (((PVPArenaComponent)(pVPArenaComponent)).GameBeginReceived)
							{
								break;
							}
							num2 = 3;
							continue;
						case 6:
							pVPBattlePrepareComponent = ((PVPArenaComponent)(pVPArenaComponent)).BattlePrepareComp();
							if (pVPBattlePrepareComponent != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_011f;
						case 7:
							{
								bool flag = ((ETTask<bool>)(eTTask)).GetResult();
								Log.LogWarning((string)("[InvitePVP] 房间停留于上一局的已准备态，撤销准备 ok={0}"), ((flag ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							IL_011f:
							num2 = 5;
							continue;
							IL_0089:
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
		private struct <OpenRoomPanelWhenUiReady>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPInviteComponent self;

			private Scene <scene>5__2;

			private int <i>5__3;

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
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a7;
						case 6:
							if (((Entity)(self)).GetParent<PVPArenaComponent>().CurrentPhase == (EPVPArenaPhase)ExprUtility.Multiply((-1698596379), (-1555418321)))
							{
								num2 = 1;
								break;
							}
							goto end_IL_0030;
						default:
							<scene>5__2 = ((Entity)(((Entity)(self)).GetParent<PVPArenaComponent>())).ClientScene();
							<i>5__3 = 0;
							goto IL_019c;
						case 3:
							if (((PVPInviteComponent)(self)).RoomId == 0L)
							{
								goto end_IL_0030;
							}
							num2 = 6;
							break;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
						{
							((ETTask)(eTTask)).GetResult();
							int num3 = <i>5__3;
							<i>5__3 = num3 + (1);
							goto IL_019c;
						}
						case 7:
							if (<i>5__3 < (0x7FE0CA88 ^ 2145438343))
							{
								num2 = 3;
								break;
							}
							goto end_IL_0030;
						case 1:
							{
								EventSystem eventSystem = Singleton<EventSystem>.Instance;
								Scene scene = <scene>5__2;
								PVPShowPeakTeamEditorPanelEvent pVPShowPeakTeamEditorPanelEvent = new PVPShowPeakTeamEditorPanelEvent
								{
									Mode = ExprUtility.Multiply((-1691519837), (0))
								};
								TraceRt.ViewEnter((ExprUtility.Xor((-1114760222), (-1285596869))));
								((EventSystem)(eventSystem)).Publish((Scene)(scene), (pVPShowPeakTeamEditorPanelEvent));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((800), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									break;
								}
								goto IL_00a7;
							}
							IL_00a7:
							num2 = 2;
							break;
							IL_019c:
							num2 = 7;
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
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
		private struct <QuitRoom>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPInviteComponent self;

			public bool notifyUi;

			private <>c__DisplayClass15_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 9);
					NetworkResult<ZoneRoomQuitRoomResp> networkResult = default;
					ETTask<NetworkResult<ZoneRoomQuitRoomResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneRoomQuitRoomResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneRoomQuitRoomResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 8 : 11);
							continue;
						case 8:
							num2 = ((PVPInviteComponentSystem.GetRetCode<ZoneRoomQuitRoomResp>((networkResult)) == -301402) ? 5 : 4);
							continue;
						default:
						{
							<>8__1 = new <>c__DisplayClass15_0();
							<>8__1.self = self;
							PVPArenaComponent pVPArenaComponent = ((Entity)(<>8__1.self)).GetParent<PVPArenaComponent>();
							Log.Info((string)("[InvitePVP] QuitRoom"));
							ZoneRoomQuitRoomReq zoneRoomQuitRoomReq = new ZoneRoomQuitRoomReq();
							eTTask = ((ETTask<NetworkResult<ZoneRoomQuitRoomResp>>)(((NetworkComponent)(((Entity)(((Entity)(pVPArenaComponent)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneRoomQuitRoomResp>(((uint)(51437579)), (IMsg)(zoneRoomQuitRoomReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(<>8__1.self), (string)(retMsg), (retCode));
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomQuitRoomResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						case 5:
							Log.Info((string)("[InvitePVP] QuitRoom: 服务端已无该房间，本地直接清状态"));
							if (notifyUi)
							{
								num2 = 3;
								continue;
							}
							goto IL_00c0;
						case 10:
							PVPInviteComponentSystem.PublishEvent<PVPRoomLeftEvent>((PVPInviteComponent)(<>8__1.self), (default));
							goto IL_0072;
						case 6:
							((PVPInviteComponent)(<>8__1.self)).ClearRoomState();
							goto end_IL_0030;
						case 1:
							((PVPInviteComponent)(<>8__1.self)).ClearRoomState();
							goto end_IL_0030;
						case 4:
							Log.Error((string)(ZString.Format((string)("[InvitePVP] QuitRoom failed retCode:{0}"), (PVPInviteComponentSystem.GetRetCode<ZoneRoomQuitRoomResp>((networkResult))))));
							goto end_IL_0030;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomQuitRoomResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							PVPInviteComponentSystem.PublishEvent<PVPRoomLeftEvent>((PVPInviteComponent)(<>8__1.self), (default));
							goto IL_00c0;
						case 11:
							if (notifyUi)
							{
								num2 = 10;
								continue;
							}
							goto IL_0072;
						case 2:
							{
								eTTask = (ETTask<NetworkResult<ZoneRoomQuitRoomResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								break;
							}
							IL_0072:
							num2 = 6;
							continue;
							IL_00c0:
							num2 = 1;
							continue;
						}
						num2 = 7;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <RequestRoomInfo>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPInviteComponent self;

			private <>c__DisplayClass20_0 <>8__1;

			private PVPArenaComponent <arena>5__2;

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
					int num2 = ((num != 0) ? 8 : 17);
					ETTask<NetworkResult<ZoneRoomGetRoomInfoResp>> eTTask = default;
					object obj25 = default;
					long num20 = default;
					object obj15 = default;
					long num13 = default;
					object obj13 = default;
					RoomSvrRoomInfo roomSvrRoomInfo = default;
					RoomSvrRoleInfo roomSvrRoleInfo5 = default;
					object obj21 = default;
					long num17 = default;
					object obj22 = default;
					object obj26 = default;
					long num21 = default;
					RoomSvrRoleInfo roomSvrRoleInfo7 = default;
					NetworkResult<ZoneRoomGetRoomInfoResp> networkResult = default;
					object obj18 = default;
					RoomSvrRoleInfo roomSvrRoleInfo3 = default;
					object obj5 = default;
					long num6 = default;
					object obj7 = default;
					long num8 = default;
					RoomSvrRoleInfo roomSvrRoleInfo2 = default;
					object obj10 = default;
					long num10 = default;
					object obj12 = default;
					long num12 = default;
					object obj = default;
					long num3 = default;
					object obj2 = default;
					long num4 = default;
					object obj3 = default;
					while (true)
					{
						object obj16;
						long num14;
						object obj14;
						object obj17;
						long num15;
						object obj23;
						long num18;
						object obj24;
						long num19;
						object obj4;
						long num5;
						object obj6;
						long num7;
						object obj8;
						switch (num2)
						{
						default:
						{
							<>8__1 = new <>c__DisplayClass20_0();
							<>8__1.self = self;
							<arena>5__2 = ((Entity)(<>8__1.self)).GetParent<PVPArenaComponent>();
							Log.Info((string)("[InvitePVP] RequestRoomInfo"));
							ZoneRoomGetRoomInfoReq zoneRoomGetRoomInfoReq = new ZoneRoomGetRoomInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneRoomGetRoomInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(<arena>5__2)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneRoomGetRoomInfoResp>(((uint)(51437580)), (IMsg)(zoneRoomGetRoomInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(<>8__1.self), (string)(retMsg), (retCode));
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomGetRoomInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_02ea;
						}
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomGetRoomInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 15:
							obj16 = obj25;
							num14 = num20;
							obj14 = null;
							goto IL_045a;
						case 16:
						{
							object obj19 = obj15;
							long num16 = num13;
							object obj20 = obj13;
							RoomSvrRoleInfo roomSvrRoleInfo4 = ((RoomSvrRoomInfo)(roomSvrRoomInfo)).Guest;
							if (roomSvrRoleInfo4 == null)
							{
								roomSvrRoleInfo5 = roomSvrRoleInfo4;
								obj21 = obj20;
								num17 = num16;
								obj22 = obj19;
								num2 = 10;
							}
							else
							{
								roomSvrRoleInfo5 = roomSvrRoleInfo4;
								obj21 = obj20;
								num17 = num16;
								obj22 = obj19;
								num2 = 2;
							}
							continue;
						}
						case 6:
						{
							object obj27 = obj26;
							long num22 = num21;
							RoomSvrRoleInfo roomSvrRoleInfo8 = ((RoomSvrRoomInfo)(roomSvrRoomInfo)).Owner;
							if (roomSvrRoleInfo8 == null)
							{
								roomSvrRoleInfo7 = roomSvrRoleInfo8;
								num20 = num22;
								obj25 = obj27;
								num2 = 15;
							}
							else
							{
								roomSvrRoleInfo7 = roomSvrRoleInfo8;
								num20 = num22;
								obj25 = obj27;
								num2 = 3;
							}
							continue;
						}
						case 13:
							networkResult = ((ETTask<NetworkResult<ZoneRoomGetRoomInfoResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneRoomGetRoomInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 0;
								continue;
							}
							goto IL_01a7;
						case 17:
							eTTask = (ETTask<NetworkResult<ZoneRoomGetRoomInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02ea;
						case 9:
							obj17 = obj18;
							num15 = 0;
							goto IL_0426;
						case 3:
							obj16 = obj25;
							num14 = num20;
							obj14 = ((RoomSvrRoleInfo)(roomSvrRoleInfo7)).Name;
							goto IL_045a;
						case 4:
						{
							roomSvrRoomInfo = ((ZoneRoomGetRoomInfoResp)(((NetworkResult<ZoneRoomGetRoomInfoResp>*)((nint)(&networkResult)))->Data)).Room;
							Log.LogInfo((string)("[PVPResume][Invite] GetRoomInfo ok roomId={0} myGid={1} localIsOwner={2}"), (((RoomSvrRoomInfo)(roomSvrRoomInfo)).RoomId), (((PlayerComponent)(((Entity)(((Entity)(<arena>5__2)).ClientScene())).PlayerComp())).GID), ((((PVPInviteComponent)(<>8__1.self)).IsOwner ? ((byte)1) : ((byte)0))) != 0);
							RoomSvrRoleInfo roomSvrRoleInfo6 = ((RoomSvrRoomInfo)(roomSvrRoomInfo)).Owner;
							if (roomSvrRoleInfo6 == null)
							{
								roomSvrRoleInfo3 = roomSvrRoleInfo6;
								obj18 = "[PVPResume][Invite] GetRoomInfo roles ownerGid={0} ownerName={1} guestGid={2} guestName={3}";
								num2 = 9;
							}
							else
							{
								roomSvrRoleInfo3 = roomSvrRoleInfo6;
								obj18 = "[PVPResume][Invite] GetRoomInfo roles ownerGid={0} ownerName={1} guestGid={2} guestName={3}";
								num2 = 1;
							}
							continue;
						}
						case 2:
							obj23 = obj22;
							num18 = num17;
							obj24 = obj21;
							num19 = (long)((RoomSvrRoleInfo)(roomSvrRoleInfo5)).Gid;
							goto IL_0494;
						case 7:
							obj4 = obj5;
							num5 = num6;
							obj6 = obj7;
							num7 = num8;
							obj8 = ((RoomSvrRoleInfo)(roomSvrRoleInfo2)).Name;
							goto IL_04d4;
						case 10:
							obj23 = obj22;
							num18 = num17;
							obj24 = obj21;
							num19 = 0;
							goto IL_0494;
						case 0:
							if (((ZoneRoomGetRoomInfoResp)(((NetworkResult<ZoneRoomGetRoomInfoResp>*)((nint)(&networkResult)))->Data)).Room != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_01a7;
						case 1:
							obj17 = obj18;
							num15 = (long)((RoomSvrRoleInfo)(roomSvrRoleInfo3)).Gid;
							goto IL_0426;
						case 14:
						{
							object obj9 = obj10;
							long num9 = num10;
							object obj11 = obj12;
							long num11 = num12;
							RoomSvrRoleInfo roomSvrRoleInfo = ((RoomSvrRoomInfo)(roomSvrRoomInfo)).Guest;
							if (roomSvrRoleInfo == null)
							{
								roomSvrRoleInfo2 = roomSvrRoleInfo;
								num8 = num11;
								obj7 = obj11;
								num6 = num9;
								obj5 = obj9;
								num2 = 5;
							}
							else
							{
								roomSvrRoleInfo2 = roomSvrRoleInfo;
								num8 = num11;
								obj7 = obj11;
								num6 = num9;
								obj5 = obj9;
								num2 = 7;
							}
							continue;
						}
						case 5:
							obj4 = obj5;
							num5 = num6;
							obj6 = obj7;
							num7 = num8;
							obj8 = null;
							goto IL_04d4;
						case 11:
							Log.LogInfo((string)(obj), ((ulong)num3), (string)(obj2), ((ulong)num4), (string)(obj3));
							PVPInviteComponentSystem.HandleRoomInfoUpdate((PVPInviteComponent)(<>8__1.self), (RoomSvrRoomInfo)(roomSvrRoomInfo));
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 18:
							{
								Log.LogInfo((string)("[PVPResume][Invite] GetRoomInfo none retCode={0}"), (PVPInviteComponentSystem.GetRetCode<ZoneRoomGetRoomInfoResp>((networkResult))));
								flag = (byte)(0) != 0;
								break;
							}
							IL_045a:
							obj13 = obj14;
							num13 = num14;
							obj15 = obj16;
							num2 = 16;
							continue;
							IL_04d4:
							obj3 = obj8;
							num4 = num7;
							obj2 = obj6;
							num3 = num5;
							obj = obj4;
							num2 = 11;
							continue;
							IL_0494:
							num12 = num19;
							obj12 = obj24;
							num10 = num18;
							obj10 = obj23;
							num2 = 14;
							continue;
							IL_02ea:
							num2 = 13;
							continue;
							IL_0426:
							num21 = num15;
							obj26 = obj17;
							num2 = 6;
							continue;
							IL_01a7:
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
					<>8__1 = null;
					<arena>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<arena>5__2 = null;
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
		private struct <RollbackReadyOnStartFailed>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPInviteComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 7 : 8);
					ETTask<bool> eTTask = default;
					RoomSvrRoleInfo roomSvrRoleInfo = default;
					while (true)
					{
						RoomSvrRoleInfo roomSvrRoleInfo2;
						switch (num2)
						{
						case 4:
							Log.LogWarning((string)("[InvitePVP] 开局失败，回滚准备态"));
							eTTask = ((ETTask<bool>)(((PVPInviteComponent)(self)).SetReady((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_018d;
						case 1:
							if (((PVPInviteComponent)(self)).CurrentRoom == null)
							{
								break;
							}
							num2 = 3;
							continue;
						default:
							if (((PVPInviteComponent)(self)).RoomId != 0L)
							{
								num2 = 1;
								continue;
							}
							break;
						case 0:
							roomSvrRoleInfo2 = ((RoomSvrRoomInfo)(((PVPInviteComponent)(self)).CurrentRoom)).Guest;
							goto IL_020b;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							roomSvrRoleInfo2 = ((RoomSvrRoomInfo)(((PVPInviteComponent)(self)).CurrentRoom)).Owner;
							goto IL_020b;
						case 7:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018d;
						case 3:
							num2 = (((PVPInviteComponent)(self)).IsOwner ? 5 : 0);
							continue;
						case 9:
							if (!PVPInviteComponentSystem.IsRoomRoleReady((RoomSvrRoleInfo)(roomSvrRoleInfo)))
							{
								break;
							}
							num2 = 4;
							continue;
						case 2:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_018d:
							num2 = 2;
							continue;
							IL_020b:
							roomSvrRoleInfo = roomSvrRoleInfo2;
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
		private struct <SendJoinRoom>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<NetworkResult<ZoneRoomJoinRoomResp>> <>t__builder;

			public PVPInviteComponent self;

			public int inviteCode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NetworkResult<ZoneRoomJoinRoomResp> networkResult;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask<NetworkResult<ZoneRoomJoinRoomResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<NetworkResult<ZoneRoomJoinRoomResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomJoinRoomResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							PVPInviteComponent self = this.self;
							((PVPInviteComponent)(self)).RoomErrorShown = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
							ZoneRoomJoinRoomReq zoneRoomJoinRoomReq = new ZoneRoomJoinRoomReq();
							((ZoneRoomJoinRoomReq)(zoneRoomJoinRoomReq)).InviteCode = (inviteCode);
							ZoneRoomJoinRoomReq zoneRoomJoinRoomReq2 = zoneRoomJoinRoomReq;
							eTTask = ((ETTask<NetworkResult<ZoneRoomJoinRoomResp>>)(((NetworkComponent)(((Entity)(((Entity)(((Entity)(self)).GetParent<PVPArenaComponent>())).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneRoomJoinRoomResp>(((uint)ExprUtility.Multiply((2145403581), (-484492865))), (IMsg)(zoneRoomJoinRoomReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								PVPInviteComponentSystem.HandleJoinRoomError((PVPInviteComponent)(self), (string)(retMsg), (retCode));
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomJoinRoomResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_015b;
						}
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneRoomJoinRoomResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015b;
						case 1:
							{
								networkResult = ((ETTask<NetworkResult<ZoneRoomJoinRoomResp>>)(eTTask)).GetResult();
								break;
							}
							IL_015b:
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
					((ETAsyncTaskMethodBuilder<NetworkResult<ZoneRoomJoinRoomResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<NetworkResult<ZoneRoomJoinRoomResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((networkResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<NetworkResult<ZoneRoomJoinRoomResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetExplosionPoint>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPInviteComponent self;

			public ZoneFightExplosionPointInfo explosionPointInfo;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 1);
					ETTask<NetworkResult<ZoneRoomSetExplosionPointResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomSetExplosionPointResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneRoomSetExplosionPointResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 0:
							Log.Info((string)("[InvitePVP] SetExplosionPoint success"));
							break;
						default:
						{
							PVPInviteComponent self = this.self;
							PVPArenaComponent pVPArenaComponent = ((Entity)(self)).GetParent<PVPArenaComponent>();
							Log.Info((string)("[InvitePVP] SetExplosionPoint"));
							ZoneRoomSetExplosionPointReq zoneRoomSetExplosionPointReq = new ZoneRoomSetExplosionPointReq();
							((ZoneRoomSetExplosionPointReq)(zoneRoomSetExplosionPointReq)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(explosionPointInfo);
							ZoneRoomSetExplosionPointReq zoneRoomSetExplosionPointReq2 = zoneRoomSetExplosionPointReq;
							eTTask = ((ETTask<NetworkResult<ZoneRoomSetExplosionPointResp>>)(((NetworkComponent)(((Entity)(((Entity)(pVPArenaComponent)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneRoomSetExplosionPointResp>(((uint)(51437575)), (IMsg)(zoneRoomSetExplosionPointReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(self), (string)(retMsg), (retCode));
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomSetExplosionPointResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_004d;
						}
						case 3:
							{
								NetworkResult<ZoneRoomSetExplosionPointResp> networkResult = ((ETTask<NetworkResult<ZoneRoomSetExplosionPointResp>>)(eTTask)).GetResult();
								if (((NetworkResult<ZoneRoomSetExplosionPointResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							IL_004d:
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
		private struct <SetReady>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPInviteComponent self;

			public bool isReady;

			private <>c__DisplayClass11_0 <>8__1;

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
					int num2 = ((num == 0) ? 0 : 3);
					ETTask<NetworkResult<ZoneRoomSetReadyResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
						{
							NetworkResult<ZoneRoomSetReadyResp> networkResult = ((ETTask<NetworkResult<ZoneRoomSetReadyResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneRoomSetReadyResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 1 : 5);
							continue;
						}
						default:
						{
							<>8__1 = new <>c__DisplayClass11_0();
							<>8__1.self = self;
							PVPArenaComponent pVPArenaComponent = ((Entity)(<>8__1.self)).GetParent<PVPArenaComponent>();
							Log.Info((string)(ZString.Format((string)("[InvitePVP] SetReady isReady={0}"), ((isReady ? ((byte)1) : ((byte)0))) != 0)));
							ZoneRoomSetReadyReq zoneRoomSetReadyReq = new ZoneRoomSetReadyReq();
							((ZoneRoomSetReadyReq)(zoneRoomSetReadyReq)).IsReady = ((isReady ? ((byte)1) : ((byte)0))) != 0;
							ZoneRoomSetReadyReq zoneRoomSetReadyReq2 = zoneRoomSetReadyReq;
							eTTask = ((ETTask<NetworkResult<ZoneRoomSetReadyResp>>)(((NetworkComponent)(((Entity)(((Entity)(pVPArenaComponent)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneRoomSetReadyResp>(((uint)(51437573)), (IMsg)(zoneRoomSetReadyReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(<>8__1.self), (string)(retMsg), (retCode));
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomSetReadyResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_008c;
						}
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneRoomSetReadyResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008c;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomSetReadyResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 5:
							{
								Log.Info((string)("[InvitePVP] SetReady success"));
								PVPInviteComponentSystem.ApplyLocalReady((PVPInviteComponent)(<>8__1.self), ((isReady ? ((byte)1) : ((byte)0))) != 0);
								PVPInviteComponentSystem.PublishRoomReadyFlowFromCurrentRoom((PVPInviteComponent)(<>8__1.self));
								flag = (byte)(1) != 0;
								break;
							}
							IL_008c:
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
		private struct <SetRoomGloryMemory>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPInviteComponent self;

			public int teamId;

			public int slotId;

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
					ETTask<NetworkResult<ZoneRoomSetGloryMemoryResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							Log.Info((string)("[InvitePVP] SetRoomGloryMemory success"));
							flag = (byte)(1) != 0;
							break;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneRoomSetGloryMemoryResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00af;
						default:
						{
							PVPInviteComponent self = this.self;
							PVPArenaComponent pVPArenaComponent = ((Entity)(self)).GetParent<PVPArenaComponent>();
							Log.Info((string)(ZString.Format((string)("[InvitePVP] SetRoomGloryMemory teamId={0} slotId={1}"), (teamId), (slotId))));
							ZoneRoomSetGloryMemoryReq zoneRoomSetGloryMemoryReq = new ZoneRoomSetGloryMemoryReq();
							((ZoneRoomSetGloryMemoryReq)(zoneRoomSetGloryMemoryReq)).TeamId = (teamId);
							((ZoneRoomSetGloryMemoryReq)(zoneRoomSetGloryMemoryReq)).SlotId = (slotId);
							ZoneRoomSetGloryMemoryReq zoneRoomSetGloryMemoryReq2 = zoneRoomSetGloryMemoryReq;
							eTTask = ((ETTask<NetworkResult<ZoneRoomSetGloryMemoryResp>>)(((NetworkComponent)(((Entity)(((Entity)(pVPArenaComponent)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneRoomSetGloryMemoryResp>(((uint)(51437572)), (IMsg)(zoneRoomSetGloryMemoryReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(self), (string)(retMsg), (retCode));
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomSetGloryMemoryResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00af;
						}
						case 2:
						{
							NetworkResult<ZoneRoomSetGloryMemoryResp> networkResult = ((ETTask<NetworkResult<ZoneRoomSetGloryMemoryResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneRoomSetGloryMemoryResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 0 : 5);
							continue;
						}
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomSetGloryMemoryResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							{
								flag = (byte)(0) != 0;
								break;
							}
							IL_00af:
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
		private struct <SetShowSelf>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPInviteComponent self;

			public bool showSelf;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 0);
					ETTask<NetworkResult<ZoneRoomSetShowSelfResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneRoomSetShowSelfResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a2;
						case 1:
						{
							NetworkResult<ZoneRoomSetShowSelfResp> networkResult = ((ETTask<NetworkResult<ZoneRoomSetShowSelfResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneRoomSetShowSelfResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 2;
								continue;
							}
							break;
						}
						default:
						{
							PVPInviteComponent self = this.self;
							PVPArenaComponent pVPArenaComponent = ((Entity)(self)).GetParent<PVPArenaComponent>();
							Log.Info((string)(ZString.Format((string)("[InvitePVP] SetShowSelf showSelf={0}"), ((showSelf ? ((byte)1) : ((byte)0))) != 0)));
							ZoneRoomSetShowSelfReq zoneRoomSetShowSelfReq = new ZoneRoomSetShowSelfReq();
							((ZoneRoomSetShowSelfReq)(zoneRoomSetShowSelfReq)).IsShow = ((showSelf ? ((byte)1) : ((byte)0))) != 0;
							ZoneRoomSetShowSelfReq zoneRoomSetShowSelfReq2 = zoneRoomSetShowSelfReq;
							eTTask = ((ETTask<NetworkResult<ZoneRoomSetShowSelfResp>>)(((NetworkComponent)(((Entity)(((Entity)(pVPArenaComponent)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneRoomSetShowSelfResp>(((uint)(51437576)), (IMsg)(zoneRoomSetShowSelfReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								PVPInviteComponentSystem.HandleRoomRecvError((PVPInviteComponent)(self), (string)(retMsg), (retCode));
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneRoomSetShowSelfResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00a2;
						}
						case 2:
							Log.Info((string)("[InvitePVP] SetShowSelf success"));
							break;
						case 4:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneRoomSetShowSelfResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_00a2:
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
		private struct <StartPreBattleAfterReadyMask>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPInviteComponent self;

			private PVPArenaComponent <arena>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 6 : 9);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							if (<arena>5__2.CurrentPhase != (EPVPArenaPhase)(11))
							{
								break;
							}
							num2 = 8;
							continue;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (!PVPInviteComponentSystem.IsBothReady((PVPInviteComponent)(self)))
							{
								break;
							}
							num2 = 10;
							continue;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 12 : 1);
							continue;
						case 11:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = ((ETTask)(((PVPArenaComponent)(<arena>5__2)).SwitchPhase((EPVPArenaPhase)(7)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0291;
						case 8:
							PVPInviteComponentSystem.PublishEvent<PVPRoomGameStartEvent>((PVPInviteComponent)(self), (default));
							eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((200), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0361;
						case 10:
							if (<arena>5__2.CurrentPhase != (EPVPArenaPhase)(11))
							{
								break;
							}
							num2 = 4;
							continue;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0291;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0361;
						case 1:
							<arena>5__2 = ((Entity)(self)).GetParent<PVPArenaComponent>();
							if (<arena>5__2 != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 4:
							num2 = ((!((PVPArenaComponent)(<arena>5__2)).GameBeginReceived) ? 13 : 3);
							continue;
						case 13:
							Log.LogInfo((string)("[PVPResume][Invite] 双方已准备，等待 GameBegin 开局"));
							((ETTask)(PVPInviteComponentSystem.VerifyRoomAliveAfterReady((PVPInviteComponent)(self)))).Coroutine();
							break;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0291:
							num2 = 5;
							continue;
							IL_0361:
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
					<arena>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<arena>5__2 = null;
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
		private struct <VerifyRoomAliveAfterReady>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPInviteComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						1 => 0, 
						0 => 6, 
						2 => 10, 
						_ => 4, 
					};
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					PVPArenaComponent pVPArenaComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							num2 = (((ETTask<bool>)(eTTask2)).GetResult() ? 7 : 9);
							continue;
						case 15:
							((ETTask)(eTTask)).GetResult();
							pVPArenaComponent = ((Entity)(self)).GetParent<PVPArenaComponent>();
							if (pVPArenaComponent == null)
							{
								break;
							}
							num2 = 11;
							continue;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							if (((PVPArenaComponent)(pVPArenaComponent)).GameBeginReceived)
							{
								break;
							}
							num2 = 3;
							continue;
						case 7:
							eTTask = ((ETTask)(((PVPInviteComponent)(self)).NormalizeStaleReady())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_02b1;
						case 12:
							eTTask2 = ((ETTask<bool>)(((PVPInviteComponent)(self)).RequestRoomInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_030c;
						case 3:
							if (!PVPInviteComponentSystem.IsBothReady((PVPInviteComponent)(self)))
							{
								break;
							}
							num2 = 12;
							continue;
						case 0:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_030c;
						case 13:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0085;
						default:
							eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((10000), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0085;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b1;
						case 11:
							if (pVPArenaComponent.CurrentPhase != (EPVPArenaPhase)(11))
							{
								break;
							}
							num2 = 1;
							continue;
						case 9:
							Log.LogWarning((string)("[InvitePVP] 等不到 GameBegin 且房间已失效，清状态回入口"));
							PVPInviteComponentSystem.HandleRoomClosed((PVPInviteComponent)(self));
							break;
						case 14:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0085:
							num2 = 15;
							continue;
							IL_030c:
							num2 = 8;
							continue;
							IL_02b1:
							num2 = 14;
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

		private static void HandleRoomRecvError(this PVPInviteComponent self, string retMsg, int retCode)
		{
			int num = 1;
			SvrErrorCode svrErrorCode = default;
			while (true)
			{
				switch (num)
				{
				default:
					svrErrorCode = (SvrErrorCode)retCode;
					num = ((svrErrorCode != (SvrErrorCode)-1000009) ? 3 : 0);
					break;
				case 5:
					PVPInviteComponentSystem.HandleRoomClosed((PVPInviteComponent)(self));
					return;
				case 3:
					switch (svrErrorCode - ExprUtility.Xor((292849383), (-292560829)))
					{
					default:
						num = 2;
						break;
					case (SvrErrorCode)2:
						num = 4;
						break;
					case SvrErrorCode.Success:
					case (SvrErrorCode)1:
					case (SvrErrorCode)3:
						num = 6;
						break;
					}
					break;
				case 6:
					Log.Info((string)(ZString.Format((string)("[InvitePVP] 房间状态可预期错误 retCode={0} retMsg={1}"), (retCode), (string)(retMsg))));
					return;
				case 0:
					Log.Info((string)(ZString.Format((string)("[InvitePVP] 比赛已开始，拒绝改准备 retCode={0}"), (retCode))));
					PVPInviteComponentSystem.ClearLocalReadyOnAlreadyStart((PVPInviteComponent)(self));
					return;
				case 4:
					Log.Info((string)(ZString.Format((string)("[InvitePVP] 房间状态可预期错误 retCode={0} retMsg={1}"), (retCode), (string)(retMsg))));
					if (((PVPInviteComponent)(self)).RoomId == 0L)
					{
						return;
					}
					num = 5;
					break;
				case 2:
					NetWorkUtils.ShowErrorMessageFromServer((string)(retMsg), (retCode), (Scene)(((Entity)(((Entity)(self)).GetParent<PVPArenaComponent>())).ClientScene()), (System.Action)(null));
					return;
				}
			}
		}

		private static void HandleJoinRoomError(this PVPInviteComponent self, string retMsg, int retCode)
		{
			int num = 4;
			SvrErrorCode svrErrorCode = default;
			while (true)
			{
				switch (num)
				{
				default:
					svrErrorCode = (SvrErrorCode)retCode;
					num = ((svrErrorCode == (SvrErrorCode)-1000002) ? 5 : 0);
					break;
				case 1:
					Log.Info((string)(ZString.Format((string)("[InvitePVP] 加入房间可预期错误 retCode={0} retMsg={1}"), (retCode), (string)(retMsg))));
					((PVPInviteComponent)(self)).RoomErrorShown = (((byte)(0))) != 0;
					return;
				case 0:
					num = (((uint)ExprUtility.Subtract(((int)svrErrorCode), (0x117486E7 ^ -292560829)) > (uint)3) ? 3 : 1);
					break;
				case 2:
					NetWorkUtils.ShowErrorMessageFromServer((string)(retMsg), (retCode), (Scene)(((Entity)(((Entity)(self)).GetParent<PVPArenaComponent>())).ClientScene()), (System.Action)(null));
					return;
				case 5:
					Log.Info((string)(ZString.Format((string)("[InvitePVP] 邀请码已失效或房间已解散 retCode={0} retMsg={1}"), (retCode), (string)(retMsg))));
					((PVPInviteComponent)(self)).RoomErrorShown = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				case 3:
					((PVPInviteComponent)(self)).RoomErrorShown = ((PVPInviteComponentSystem.HasVisibleServerError((string)(retMsg), (retCode)) ? ((byte)1) : ((byte)0))) != 0;
					if (((PVPInviteComponent)(self)).RoomErrorShown)
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}

		private static bool HasVisibleServerError(string retMsg, int errorCode)
		{
			int num = 3;
			CErrorInfo cErrorInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				default:
					num = ((!string.IsNullOrEmpty(retMsg)) ? 1 : 0);
					break;
				case 0:
					cErrorInfo = ((TbErrorInfo)(((Tables)(CfgManager.tables)).TbErrorInfo)).GetOrDefault((errorCode));
					num = ((cErrorInfo != null) ? 2 : 4);
					break;
				case 2:
					return (string.IsNullOrEmpty(((CErrorInfo)(cErrorInfo)).Text) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static int GetRetCode<T>(NetworkResult<T> nr) where T : class, IMsg
		{
			if (nr.Data is IResp resp && ((IResp)(resp)).RetInfo != null)
			{
				return ((RetInfo)(((IResp)(resp)).RetInfo)).RetCode;
			}
			return nr.ErrorCode;
		}

		[AsyncStateMachine(typeof(<CreateRoom>d__6))]
		public unsafe static ETTask CreateRoom(this PVPInviteComponent self, int roomType = 1, bool isObserve = false, bool recoverExistingRoom = true)
		{
			<CreateRoom>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.roomType = roomType;
			obj.isObserve = isObserve;
			obj.recoverExistingRoom = recoverExistingRoom;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<CreateRoom>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<JoinRoom>d__7))]
		public unsafe static ETTask<bool> JoinRoom(this PVPInviteComponent self, int inviteCode)
		{
			<JoinRoom>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.inviteCode = inviteCode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<JoinRoom>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendJoinRoom>d__8))]
		private unsafe static ETTask<NetworkResult<ZoneRoomJoinRoomResp>> SendJoinRoom(this PVPInviteComponent self, int inviteCode)
		{
			<SendJoinRoom>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<NetworkResult<ZoneRoomJoinRoomResp>>.Create();
			obj.self = self;
			obj.inviteCode = inviteCode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<NetworkResult<ZoneRoomJoinRoomResp>>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<SendJoinRoom>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<NetworkResult<ZoneRoomJoinRoomResp>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static bool TryApplyJoined(this PVPInviteComponent self, NetworkResult<ZoneRoomJoinRoomResp> nr, int inviteCode)
		{
						goto __obf_state_130_default;
			__obf_state_130_default:
				if (((NetworkResult<ZoneRoomJoinRoomResp>*)((nint)(&nr)))->IsCompleteSuccess)
				{
					goto __obf_state_130_2;
				}
				goto IL_0074;
			__obf_state_130_2:
				if (((NetworkResult<ZoneRoomJoinRoomResp>*)((nint)(&nr)))->Data != null)
				{
					goto __obf_state_130_1;
				}
				goto IL_0074;
			__obf_state_130_1:
				if (((ZoneRoomJoinRoomResp)(((NetworkResult<ZoneRoomJoinRoomResp>*)((nint)(&nr)))->Data)).Room != null)
				{
					goto __obf_state_130_0;
				}
				goto IL_0074;
			__obf_state_130_4:
				return (byte)(0) != 0;
			__obf_state_130_0:
				{
					((PVPInviteComponent)(self)).InviteCode = (inviteCode);
					PVPInviteComponentSystem.HandleRoomJoined((PVPInviteComponent)(self), (ZoneRoomJoinRoomResp)(((NetworkResult<ZoneRoomJoinRoomResp>*)((nint)(&nr)))->Data));
					return (byte)(1) != 0;
				}
			IL_0074:
				goto __obf_state_130_4;


		}

		[AsyncStateMachine(typeof(<GenerateInviteCode>d__10))]
		public unsafe static ETTask GenerateInviteCode(this PVPInviteComponent self, bool showRefreshedTips = false)
		{
			<GenerateInviteCode>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.showRefreshedTips = showRefreshedTips;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<GenerateInviteCode>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetReady>d__11))]
		public unsafe static ETTask<bool> SetReady(this PVPInviteComponent self, bool isReady)
		{
			<SetReady>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.isReady = isReady;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<SetReady>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RollbackReadyOnStartFailed>d__12))]
		public unsafe static ETTask RollbackReadyOnStartFailed(this PVPInviteComponent self)
		{
			<RollbackReadyOnStartFailed>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<RollbackReadyOnStartFailed>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetRoomGloryMemory>d__13))]
		public unsafe static ETTask<bool> SetRoomGloryMemory(this PVPInviteComponent self, int teamId, int slotId)
		{
			<SetRoomGloryMemory>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<SetRoomGloryMemory>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<KickGuest>d__14))]
		public unsafe static ETTask KickGuest(this PVPInviteComponent self)
		{
			<KickGuest>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<KickGuest>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<QuitRoom>d__15))]
		public unsafe static ETTask QuitRoom(this PVPInviteComponent self, bool notifyUi = true)
		{
			<QuitRoom>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.notifyUi = notifyUi;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<QuitRoom>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void QuitRoomOnAbort(this PVPInviteComponent self)
		{
			int num = 2;
			NetworkComponent networkComponent3 = default;
			int num13 = default;
			ZoneRoomQuitRoomReq zoneRoomQuitRoomReq4 = default;
			int num12 = default;
			double num11 = default;
			int num10 = default;
			NetworkErrorHandle networkErrorHandle3 = default;
			NetworkReceiveErrorHandle networkReceiveErrorHandle = default;
			NetworkErrorHandle networkErrorHandle = default;
			int num5 = default;
			double num4 = default;
			int num3 = default;
			ZoneRoomQuitRoomReq zoneRoomQuitRoomReq = default;
			int num2 = default;
			NetworkComponent networkComponent = default;
			while (true)
			{
				NetworkComponent networkComponent2;
				int num6;
				ZoneRoomQuitRoomReq zoneRoomQuitRoomReq3;
				int num7;
				double num8;
				int num9;
				NetworkErrorHandle networkErrorHandle2;
				NetworkComponent networkComponent4;
				int num17;
				ZoneRoomQuitRoomReq zoneRoomQuitRoomReq5;
				int num16;
				double num15;
				int num14;
				NetworkErrorHandle networkErrorHandle4;
				NetworkReceiveErrorHandle networkReceiveErrorHandle2;
				switch (num)
				{
				case 1:
					networkComponent2 = networkComponent3;
					num6 = num13;
					zoneRoomQuitRoomReq3 = zoneRoomQuitRoomReq4;
					num7 = num12;
					num8 = num11;
					num9 = num10;
					networkErrorHandle2 = (<>c.<>9__16_0 = (NET_ERROR_TYPE err) =>
					{
					});
					goto IL_0156;
				case 3:
					networkComponent4 = networkComponent3;
					num17 = num13;
					zoneRoomQuitRoomReq5 = zoneRoomQuitRoomReq4;
					num16 = num12;
					num15 = num11;
					num14 = num10;
					networkErrorHandle4 = networkErrorHandle3;
					networkReceiveErrorHandle2 = <>c.<>9__16_1;
					if (networkReceiveErrorHandle2 == null)
					{
						networkReceiveErrorHandle = networkReceiveErrorHandle2;
						networkErrorHandle = networkErrorHandle4;
						num5 = num14;
						num4 = num15;
						num3 = num16;
						zoneRoomQuitRoomReq = zoneRoomQuitRoomReq5;
						num2 = num17;
						networkComponent = networkComponent4;
						num = 4;
						break;
					}
					goto IL_0188;
				default:
					if (((PVPInviteComponent)(self)).RoomId == 0L)
					{
						return;
					}
					num = 5;
					break;
				case 4:
					networkComponent4 = networkComponent;
					num17 = num2;
					zoneRoomQuitRoomReq5 = zoneRoomQuitRoomReq;
					num16 = num3;
					num15 = num4;
					num14 = num5;
					networkErrorHandle4 = networkErrorHandle;
					networkReceiveErrorHandle2 = (<>c.<>9__16_1 = (string retMsg, int retCode) =>
					{
					});
					goto IL_0188;
				case 5:
				{
					Scene scene = ((Entity)(((Entity)(self)).GetParent<PVPArenaComponent>())).ClientScene();
					Log.Info((string)(ZString.Format((string)("[InvitePVP] 中止对局，退出残留房间 roomId={0}"), (((PVPInviteComponent)(self)).RoomId))));
					ZoneRoomQuitRoomReq zoneRoomQuitRoomReq2 = new ZoneRoomQuitRoomReq();
					networkComponent2 = ((Entity)(scene)).GetComponent<NetworkComponent>();
					num6 = ExprUtility.Multiply((-2128782875), (1600516911));
					zoneRoomQuitRoomReq3 = zoneRoomQuitRoomReq2;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					num8 = -1199126398;
					num9 = -1;
					networkErrorHandle2 = <>c.<>9__16_0;
					if (networkErrorHandle2 == null)
					{
						networkErrorHandle3 = networkErrorHandle2;
						num10 = num9;
						num11 = num8;
						num12 = num7;
						zoneRoomQuitRoomReq4 = zoneRoomQuitRoomReq3;
						num13 = num6;
						networkComponent3 = networkComponent2;
						num = 1;
						break;
					}
					goto IL_0156;
				}
				case 0:
					{
						((ETTask<NetworkResult<ZoneRoomQuitRoomResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneRoomQuitRoomResp>(((uint)num2), (IMsg)(zoneRoomQuitRoomReq), (((byte)num3)) != 0, (num4), (num5), (NetworkErrorHandle)(networkErrorHandle), (NetworkReceiveErrorHandle)(networkReceiveErrorHandle)))).Coroutine();
						return;
					}
					IL_0188:
					networkReceiveErrorHandle = networkReceiveErrorHandle2;
					networkErrorHandle = networkErrorHandle4;
					num5 = num14;
					num4 = num15;
					num3 = num16;
					zoneRoomQuitRoomReq = zoneRoomQuitRoomReq5;
					num2 = num17;
					networkComponent = networkComponent4;
					num = 0;
					break;
					IL_0156:
					networkErrorHandle3 = networkErrorHandle2;
					num10 = num9;
					num11 = num8;
					num12 = num7;
					zoneRoomQuitRoomReq4 = zoneRoomQuitRoomReq3;
					num13 = num6;
					networkComponent3 = networkComponent2;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<SetExplosionPoint>d__17))]
		public unsafe static ETTask SetExplosionPoint(this PVPInviteComponent self, ZoneFightExplosionPointInfo explosionPointInfo)
		{
			<SetExplosionPoint>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.explosionPointInfo = explosionPointInfo;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<SetExplosionPoint>d__17*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetShowSelf>d__18))]
		public unsafe static ETTask SetShowSelf(this PVPInviteComponent self, bool showSelf)
		{
			<SetShowSelf>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.showSelf = showSelf;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<SetShowSelf>d__18*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetRoomHistoryDetail>d__19))]
		public unsafe static ETTask<RoomSvrHistoryInfo> GetRoomHistoryDetail(this PVPInviteComponent self, int index)
		{
			<GetRoomHistoryDetail>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<RoomSvrHistoryInfo>.Create();
			obj.self = self;
			obj.index = index;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<RoomSvrHistoryInfo>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<GetRoomHistoryDetail>d__19*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<RoomSvrHistoryInfo>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestRoomInfo>d__20))]
		public unsafe static ETTask<bool> RequestRoomInfo(this PVPInviteComponent self)
		{
			<RequestRoomInfo>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<RequestRoomInfo>d__20*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetRoomHistory>d__21))]
		public unsafe static ETTask<List<RoomSvrHistoryInfo>> GetRoomHistory(this PVPInviteComponent self)
		{
			<GetRoomHistory>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<List<RoomSvrHistoryInfo>>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<List<RoomSvrHistoryInfo>>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<GetRoomHistory>d__21*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<List<RoomSvrHistoryInfo>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void HandleRoomNotify(this PVPInviteComponent self, ZoneRoomInfoMsg notify)
		{
			int num = 4;
			int num11 = default;
			RoomSvrRoleInfo roomSvrRoleInfo3 = default;
			object obj2 = default;
			int num3 = default;
			int num10 = default;
			int num6 = default;
			RoomSvrRoleInfo roomSvrRoleInfo2 = default;
			int num5 = default;
			RoomSvrRoomInfo roomSvrRoomInfo = default;
			RoomSvrRoleInfo roomSvrRoleInfo4 = default;
			object obj4 = default;
			int num8 = default;
			while (true)
			{
				int num2;
				int num12;
				int num9;
				int num4;
				RoomSvrRoleInfo roomSvrRoleInfo;
				object obj3;
				object obj;
				switch (num)
				{
				case 11:
				{
					int num13 = num11;
					PVPInviteComponentSystem.MergeRoleFromNotify((RoomSvrRoleInfo)(roomSvrRoleInfo3), (RoomSvrRoleInfo)(((ZoneRoomInfoMsg)(notify)).Other));
					if (num13 != 0)
					{
						num = 7;
						break;
					}
					goto IL_01a3;
				}
				case 22:
					num2 = ((obj2 != null) ? 1 : 0);
					if (((PVPInviteComponent)(self)).CurrentRoom != null)
					{
						num3 = num2;
						num = 29;
						break;
					}
					goto IL_05db;
				case 20:
					((ETTask)(((PVPInviteComponent)(self)).GenerateInviteCode((((byte)(1))) != 0))).Coroutine();
					goto IL_0466;
				case 31:
					Log.Info((string)(ZString.Format((string)("[InvitePVP] RoomNotify 合并对方角色 isOwner={0} hasName={1} hasLevel={2} hasReady={3} ready={4} hasPlayerInfo={5}"), ((((PVPInviteComponent)(self)).IsOwner ? ((byte)1) : ((byte)0))) != 0, ((((RoomSvrRoleInfo)(roomSvrRoleInfo3)).HasName ? ((byte)1) : ((byte)0))) != 0, ((((RoomSvrRoleInfo)(roomSvrRoleInfo3)).HasLevel ? ((byte)1) : ((byte)0))) != 0, ((((RoomSvrRoleInfo)(roomSvrRoleInfo3)).HasIsReady ? ((byte)1) : ((byte)0))) != 0, ((((RoomSvrRoleInfo)(roomSvrRoleInfo3)).IsReady ? ((byte)1) : ((byte)0))) != 0, (((((RoomSvrRoleInfo)(roomSvrRoleInfo3)).PlayerInfo != null) ? ((byte)1) : ((byte)0))) != 0)));
					goto IL_030a;
				case 25:
					num12 = 0;
					goto IL_05f7;
				case 17:
					num = ((!((PVPInviteComponent)(self)).IsOwner) ? 32 : 1);
					break;
				case 13:
					num9 = num10;
					((RoomSvrRoomInfo)(((PVPInviteComponent)(self)).CurrentRoom)).Owner = (RoomSvrRoleInfo)(roomSvrRoleInfo3);
					goto IL_065b;
				case 19:
					num9 = num6;
					roomSvrRoleInfo3 = roomSvrRoleInfo2;
					if (roomSvrRoleInfo3 == null)
					{
						num11 = num9;
						num = 9;
						break;
					}
					goto IL_065b;
				case 12:
					num9 = num10;
					((RoomSvrRoomInfo)(((PVPInviteComponent)(self)).CurrentRoom)).Guest = (RoomSvrRoleInfo)(roomSvrRoleInfo3);
					goto IL_065b;
				case 32:
					Log.Info((string)("[InvitePVP] 访客被踢，退出房间"));
					PVPInviteComponentSystem.PublishEvent<PVPRoomKickedEvent>((PVPInviteComponent)(self), (default));
					((PVPInviteComponent)(self)).ClearRoomState();
					return;
				case 5:
					num2 = num3;
					((RoomSvrRoleInfo)(((RoomSvrRoomInfo)(((PVPInviteComponent)(self)).CurrentRoom)).Owner)).IsReady = (((byte)(0))) != 0;
					goto IL_05db;
				case 18:
					num4 = num5;
					roomSvrRoleInfo = ((RoomSvrRoomInfo)(((PVPInviteComponent)(self)).CurrentRoom)).Guest;
					goto IL_0621;
				case 1:
				{
					RoomSvrRoomInfo roomSvrRoomInfo2 = ((PVPInviteComponent)(self)).CurrentRoom;
					if (roomSvrRoomInfo2 == null)
					{
						roomSvrRoomInfo = roomSvrRoomInfo2;
						num = 28;
					}
					else
					{
						roomSvrRoomInfo = roomSvrRoomInfo2;
						num = 15;
					}
					break;
				}
				case 9:
				{
					int num14 = num11;
					roomSvrRoleInfo3 = new RoomSvrRoleInfo();
					if (((PVPInviteComponent)(self)).IsOwner)
					{
						num10 = num14;
						num = 12;
					}
					else
					{
						num10 = num14;
						num = 13;
					}
					break;
				}
				case 21:
					Log.LogWarning((string)("[PVPResume][Invite] RoomNotify dropped roomId={0} localRoomId={1}"), (((ZoneRoomInfoMsg)(notify)).RoomId), (((PVPInviteComponent)(self)).RoomId));
					return;
				case 29:
					num2 = num3;
					((RoomSvrRoomInfo)(((PVPInviteComponent)(self)).CurrentRoom)).Guest = (RoomSvrRoleInfo)(null);
					if (((RoomSvrRoomInfo)(((PVPInviteComponent)(self)).CurrentRoom)).Owner != null)
					{
						num3 = num2;
						num = 5;
						break;
					}
					goto IL_05db;
				case 0:
					roomSvrRoleInfo4 = (RoomSvrRoleInfo)obj4;
					num = ((!((PVPInviteComponent)(self)).IsOwner) ? 25 : 2);
					break;
				case 23:
					((PVPInviteComponent)(self)).CurrentRoom = (RoomSvrRoomInfo)(new RoomSvrRoomInfo());
					goto IL_02cc;
				case 30:
					num = ((!((ZoneRoomInfoMsg)(notify)).IsClose) ? 27 : 10);
					break;
				case 27:
					num = ((!((ZoneRoomInfoMsg)(notify)).IsGuestQuit) ? 24 : 17);
					break;
				case 2:
					num12 = ((roomSvrRoleInfo4 == null) ? 1 : 0);
					goto IL_05f7;
				default:
					Log.LogInfo((string)("[PVPResume][Invite] RoomNotify recv roomId={0} localRoomId={1} isClose={2} isGuestQuit={3} hasOther={4}"), (((ZoneRoomInfoMsg)(notify)).RoomId), (((PVPInviteComponent)(self)).RoomId), ((((ZoneRoomInfoMsg)(notify)).IsClose ? ((byte)1) : ((byte)0))) != 0, ((((ZoneRoomInfoMsg)(notify)).IsGuestQuit ? ((byte)1) : ((byte)0))) != 0, (((((ZoneRoomInfoMsg)(notify)).Other != null) ? ((byte)1) : ((byte)0))) != 0);
					num = ((((ZoneRoomInfoMsg)(notify)).RoomId != ((PVPInviteComponent)(self)).RoomId) ? 21 : 30);
					break;
				case 3:
					obj3 = ((RoomSvrRoomInfo)(((PVPInviteComponent)(self)).CurrentRoom)).Guest;
					goto IL_05e9;
				case 33:
					if (num3 != 0)
					{
						num = 20;
						break;
					}
					goto IL_0466;
				case 10:
					PVPInviteComponentSystem.HandleRoomClosed((PVPInviteComponent)(self));
					return;
				case 26:
					PVPInviteComponentSystem.PublishEvent<PVPRoomOpponentQuitEvent>((PVPInviteComponent)(self), (default));
					return;
				case 16:
				{
					int num7 = num8;
					if (!((PVPInviteComponent)(self)).IsOwner)
					{
						num5 = num7;
						num = 34;
					}
					else
					{
						num5 = num7;
						num = 18;
					}
					break;
				}
				case 15:
					obj = ((RoomSvrRoomInfo)(roomSvrRoomInfo)).Guest;
					goto IL_05b1;
				case 14:
					if (!((PVPInviteComponent)(self)).IsOwner)
					{
						obj3 = null;
						goto IL_05e9;
					}
					num = 3;
					break;
				case 34:
					num4 = num5;
					roomSvrRoleInfo = ((RoomSvrRoomInfo)(((PVPInviteComponent)(self)).CurrentRoom)).Owner;
					goto IL_0621;
				case 24:
					if (((ZoneRoomInfoMsg)(notify)).Other != null)
					{
						num = 6;
						break;
					}
					goto IL_030a;
				case 6:
					if (((PVPInviteComponent)(self)).CurrentRoom == null)
					{
						num = 23;
						break;
					}
					goto IL_02cc;
				case 7:
					Log.Info((string)("[InvitePVP] 访客进入，刷新邀请码"));
					((ETTask)(((PVPInviteComponent)(self)).GenerateInviteCode((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					goto IL_01a3;
				case 28:
					obj = null;
					goto IL_05b1;
				case 8:
					{
						PVPInviteComponentSystem.PublishRoomReadyFlowFromCurrentRoom((PVPInviteComponent)(self));
						return;
					}
					IL_0621:
					roomSvrRoleInfo2 = roomSvrRoleInfo;
					num6 = num4;
					num = 19;
					break;
					IL_05b1:
					obj2 = obj;
					num = 22;
					break;
					IL_05e9:
					obj4 = obj3;
					num = 0;
					break;
					IL_01a3:
					num = 31;
					break;
					IL_065b:
					num11 = num9;
					num = 11;
					break;
					IL_05db:
					num3 = num2;
					num = 33;
					break;
					IL_02cc:
					num = 14;
					break;
					IL_05f7:
					num8 = num12;
					num = 16;
					break;
					IL_030a:
					num = 8;
					break;
					IL_0466:
					num = 26;
					break;
				}
			}
		}

		private static void HandleRoomCreated(this PVPInviteComponent self, ZoneRoomCreateResp resp, bool isOwner)
		{
			int num = 0;
			PVPInviteComponent pVPInviteComponent3 = default;
			RoomSvrRoomInfo roomSvrRoomInfo = default;
			PVPInviteComponent pVPInviteComponent = default;
			long num2 = default;
			while (true)
			{
				PVPInviteComponent pVPInviteComponent2;
				long num3;
				switch (num)
				{
				case 2:
					pVPInviteComponent2 = pVPInviteComponent3;
					num3 = 0;
					goto IL_0080;
				case 3:
					pVPInviteComponent2 = pVPInviteComponent3;
					num3 = (long)((RoomSvrRoomInfo)(roomSvrRoomInfo)).RoomId;
					goto IL_0080;
				case 1:
					{
						((PVPInviteComponent)(pVPInviteComponent)).RoomId = ((ulong)num2);
						((PVPInviteComponent)(self)).IsOwner = ((isOwner ? ((byte)1) : ((byte)0))) != 0;
						Log.Info((string)(ZString.Format((string)("[InvitePVP] RoomCreated roomId={0} isOwner={1}"), (((PVPInviteComponent)(self)).RoomId), ((isOwner ? ((byte)1) : ((byte)0))) != 0)));
						PVPInviteComponentSystem.PublishEvent<PVPRoomCreatedEvent>((PVPInviteComponent)(self), (new PVPRoomCreatedEvent
						{
							RoomInfo = ((PVPInviteComponent)(self)).CurrentRoom,
							IsOwner = isOwner
						}));
						return;
					}
					IL_0080:
					num2 = num3;
					pVPInviteComponent = pVPInviteComponent2;
					num = 1;
					continue;
				}
				((PVPInviteComponent)(self)).CurrentRoom = (RoomSvrRoomInfo)(((ZoneRoomCreateResp)(resp)).Room);
				RoomSvrRoomInfo roomSvrRoomInfo2 = ((ZoneRoomCreateResp)(resp)).Room;
				if (roomSvrRoomInfo2 == null)
				{
					roomSvrRoomInfo = roomSvrRoomInfo2;
					pVPInviteComponent3 = self;
					num = 2;
				}
				else
				{
					roomSvrRoomInfo = roomSvrRoomInfo2;
					pVPInviteComponent3 = self;
					num = 3;
				}
			}
		}

		private static void HandleRoomJoined(this PVPInviteComponent self, ZoneRoomJoinRoomResp resp)
		{
			int num;
			if (resp != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0034;
			IL_0034:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Error((string)("[InvitePVP] HandleRoomJoined resp/Room is null"));
					return;
				case 0:
					((PVPInviteComponent)(self)).CurrentRoom = (RoomSvrRoomInfo)(((ZoneRoomJoinRoomResp)(resp)).Room);
					((PVPInviteComponent)(self)).RoomId = (((RoomSvrRoomInfo)(((ZoneRoomJoinRoomResp)(resp)).Room)).RoomId);
					((PVPInviteComponent)(self)).IsOwner = (((byte)(0))) != 0;
					Log.Info((string)(ZString.Format((string)("[InvitePVP] RoomJoined roomId={0}"), (((PVPInviteComponent)(self)).RoomId))));
					PVPInviteComponentSystem.PublishEvent<PVPRoomJoinedEvent>((PVPInviteComponent)(self), (new PVPRoomJoinedEvent
					{
						RoomInfo = ((PVPInviteComponent)(self)).CurrentRoom
					}));
					return;
				}
				if (((ZoneRoomJoinRoomResp)(resp)).Room != null)
				{
					num = 0;
					continue;
				}
				break;
			}
			goto IL_0034;
		}

		private static void HandleInviteCode(this PVPInviteComponent self, ZoneRoomInviteCodeResp resp, bool showRefreshedTips = false)
		{
			if (resp == null)
			{
				return;
			}
						goto __obf_state_131_default;
			__obf_state_131_2:
				if (((ZoneRoomInviteCodeResp)(resp)).RoomId != ((PVPInviteComponent)(self)).RoomId)
				{
					return;
				}
				goto IL_006e;
			__obf_state_131_default:
				if (((ZoneRoomInviteCodeResp)(resp)).RoomId != 0L)
				{
					goto __obf_state_131_3;
				}
				goto IL_006e;
			__obf_state_131_3:
				if (((PVPInviteComponent)(self)).RoomId != 0L)
				{
					goto __obf_state_131_2;
				}
				goto IL_006e;
			__obf_state_131_0:
				{
					Log.Info((string)(ZString.Format((string)("[InvitePVP] InviteCode roomId={0} code={1}"), (((ZoneRoomInviteCodeResp)(resp)).RoomId), (((ZoneRoomInviteCodeResp)(resp)).InviteCode))));
					((PVPInviteComponent)(self)).InviteCode = (((ZoneRoomInviteCodeResp)(resp)).InviteCode);
					PVPInviteComponentSystem.PublishEvent<PVPInviteCodeGeneratedEvent>((PVPInviteComponent)(self), (new PVPInviteCodeGeneratedEvent
					{
						RoomId = ((ZoneRoomInviteCodeResp)(resp)).RoomId,
						InviteCode = ((ZoneRoomInviteCodeResp)(resp)).InviteCode,
						ShowRefreshedTips = showRefreshedTips
					}));
					return;
				}
			IL_006e:
				goto __obf_state_131_0;


		}

		private static void HandleRoomInfoUpdate(this PVPInviteComponent self, RoomSvrRoomInfo room)
		{
			int num = 8;
			PVPInviteComponent pVPInviteComponent3 = default;
			long num3 = default;
			bool flag = default;
			PVPInviteComponent pVPInviteComponent2 = default;
			bool isSelfReady = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				object obj3;
				PVPInviteComponent pVPInviteComponent;
				long num2;
				switch (num)
				{
				case 9:
					((PVPInviteComponent)(pVPInviteComponent3)).RoomId = ((ulong)num3);
					PVPInviteComponentSystem.ResolveOwnerFromRoom((PVPInviteComponent)(self), (RoomSvrRoomInfo)(room));
					Log.LogInfo((string)("[PVPResume][Invite] RoomInfoUpdate roomId={0} isOwnerBefore={1} isOwnerAfter={2}"), (((PVPInviteComponent)(self)).RoomId), ((flag ? ((byte)1) : ((byte)0))) != 0, ((((PVPInviteComponent)(self)).IsOwner ? ((byte)1) : ((byte)0))) != 0);
					if (!((PVPInviteComponent)(self)).IsOwner)
					{
						if (room != null)
						{
							num = 7;
							break;
						}
						obj2 = null;
					}
					else
					{
						if (room != null)
						{
							num = 0;
							break;
						}
						obj2 = null;
					}
					goto IL_01c6;
				default:
					flag = ((PVPInviteComponent)(self)).IsOwner;
					((PVPInviteComponent)(self)).CurrentRoom = (RoomSvrRoomInfo)(room);
					if (room == null)
					{
						pVPInviteComponent2 = self;
						num = 3;
					}
					else
					{
						pVPInviteComponent2 = self;
						num = 5;
					}
					break;
				case 4:
					isSelfReady = PVPInviteComponentSystem.IsRoomRoleReady((RoomSvrRoleInfo)(obj4));
					if (((PVPInviteComponent)(self)).IsOwner)
					{
						if (room != null)
						{
							num = 2;
							break;
						}
						obj3 = null;
					}
					else
					{
						if (room != null)
						{
							num = 1;
							break;
						}
						obj3 = null;
					}
					goto IL_01d4;
				case 3:
					pVPInviteComponent = pVPInviteComponent2;
					num2 = 0;
					goto IL_01b6;
				case 7:
					obj2 = ((RoomSvrRoomInfo)(room)).Guest;
					goto IL_01c6;
				case 2:
					obj3 = ((RoomSvrRoomInfo)(room)).Guest;
					goto IL_01d4;
				case 5:
					pVPInviteComponent = pVPInviteComponent2;
					num2 = (long)((RoomSvrRoomInfo)(room)).RoomId;
					goto IL_01b6;
				case 1:
					obj3 = ((RoomSvrRoomInfo)(room)).Owner;
					goto IL_01d4;
				case 0:
					obj2 = ((RoomSvrRoomInfo)(room)).Owner;
					goto IL_01c6;
				case 6:
					{
						bool isOpponentReady = PVPInviteComponentSystem.IsRoomRoleReady((RoomSvrRoleInfo)(obj));
						PVPInviteComponentSystem.PublishEvent<PVPRoomInfoUpdatedEvent>((PVPInviteComponent)(self), (new PVPRoomInfoUpdatedEvent
						{
							RoomInfo = room
						}));
						PVPInviteComponentSystem.PublishEvent<PVPRoomReadyChangedEvent>((PVPInviteComponent)(self), (new PVPRoomReadyChangedEvent
						{
							IsSelfReady = isSelfReady,
							IsOpponentReady = isOpponentReady
						}));
						PVPInviteComponentSystem.TryStartPreBattle((PVPInviteComponent)(self));
						return;
					}
					IL_01b6:
					num3 = num2;
					pVPInviteComponent3 = pVPInviteComponent;
					num = 9;
					break;
					IL_01c6:
					obj4 = obj2;
					num = 4;
					break;
					IL_01d4:
					obj = obj3;
					num = 6;
					break;
				}
			}
		}

		private static void ResolveOwnerFromRoom(this PVPInviteComponent self, RoomSvrRoomInfo room)
		{
			if (room == null)
			{
				return;
			}
			int num = 4;
			ulong num2 = default;
			long num8 = default;
			RoomSvrRoleInfo roomSvrRoleInfo = default;
			RoomSvrRoleInfo roomSvrRoleInfo2 = default;
			ulong num3 = default;
			long num5 = default;
			bool flag = default;
			while (true)
			{
				long num7;
				long num4;
				switch (num)
				{
				case 2:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0165;
				case 7:
				{
					num2 = (ulong)num8;
					RoomSvrRoleInfo roomSvrRoleInfo4 = ((RoomSvrRoomInfo)(room)).Guest;
					if (roomSvrRoleInfo4 == null)
					{
						roomSvrRoleInfo = roomSvrRoleInfo4;
						num = 5;
					}
					else
					{
						roomSvrRoleInfo = roomSvrRoleInfo4;
						num = 6;
					}
					break;
				}
				case 8:
					num7 = (long)((RoomSvrRoleInfo)(roomSvrRoleInfo2)).Gid;
					goto IL_0165;
				case 1:
					num3 = ((PlayerComponent)(((Entity)(((Entity)(((Entity)(self)).GetParent<PVPArenaComponent>())).ClientScene())).PlayerComp())).GID;
					if (num3 == 0L)
					{
						return;
					}
					num = 0;
					break;
				default:
				{
					RoomSvrRoleInfo roomSvrRoleInfo3 = ((RoomSvrRoomInfo)(room)).Owner;
					if (roomSvrRoleInfo3 == null)
					{
						roomSvrRoleInfo2 = roomSvrRoleInfo3;
						num = 2;
					}
					else
					{
						roomSvrRoleInfo2 = roomSvrRoleInfo3;
						num = 8;
					}
					break;
				}
				case 9:
				{
					ulong num6 = (ulong)num5;
					if (num2 == 0L && num6 == 0L)
					{
						return;
					}
					num = 1;
					break;
				}
				case 6:
					num4 = (long)((RoomSvrRoleInfo)(roomSvrRoleInfo)).Gid;
					goto IL_018f;
				case 5:
					num4 = 0;
					goto IL_018f;
				case 0:
					flag = num2 == num3;
					if (flag == ((PVPInviteComponent)(self)).IsOwner)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					{
						Log.LogWarning((string)("[InvitePVP] 按 gid 修正房主身份 {0} -> {1}"), ((((PVPInviteComponent)(self)).IsOwner ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
						((PVPInviteComponent)(self)).IsOwner = ((flag ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_018f:
					num5 = num4;
					num = 9;
					break;
					IL_0165:
					num8 = num7;
					num = 7;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<EnterExistingRoom>d__28))]
		public unsafe static ETTask EnterExistingRoom(this PVPInviteComponent self)
		{
			<EnterExistingRoom>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<EnterExistingRoom>d__28*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<NormalizeStaleReady>d__29))]
		public unsafe static ETTask NormalizeStaleReady(this PVPInviteComponent self)
		{
			<NormalizeStaleReady>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<NormalizeStaleReady>d__29*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenRoomPanelWhenUiReady>d__30))]
		private unsafe static ETTask OpenRoomPanelWhenUiReady(this PVPInviteComponent self)
		{
			<OpenRoomPanelWhenUiReady>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<OpenRoomPanelWhenUiReady>d__30*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void MergeRoleFromNotify(RoomSvrRoleInfo target, RoomSvrRoleInfo src)
		{
			if (target == null || src == null)
			{
				return;
			}
						goto __obf_state_132_default;
			__obf_state_132_7:
				if (((RoomSvrRoleInfo)(src)).HasIsReady)
				{
					goto __obf_state_132_1;
				}
				goto IL_00e3;
			__obf_state_132_11:
				((RoomSvrRoleInfo)(target)).Level = (((RoomSvrRoleInfo)(src)).Level);
				goto IL_0080;
			__obf_state_132_default:
				if (((RoomSvrRoleInfo)(src)).HasName)
				{
					goto __obf_state_132_6;
				}
				goto IL_0178;
			__obf_state_132_1:
				((RoomSvrRoleInfo)(target)).IsReady = ((((RoomSvrRoleInfo)(src)).IsReady ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00e3;
			__obf_state_132_5:
				((RoomSvrRoleInfo)(target)).StreamerIpId = (((RoomSvrRoleInfo)(src)).StreamerIpId);
				goto IL_004b;
			__obf_state_132_10:
				((RoomSvrRoleInfo)(target)).MedalIpId = (((RoomSvrRoleInfo)(src)).MedalIpId);
				goto IL_021d;
			__obf_state_132_13:
				if (((RoomSvrRoleInfo)(src)).HasStreamerIpId)
				{
					goto __obf_state_132_5;
				}
				goto IL_004b;
			__obf_state_132_12:
				((RoomSvrRoleInfo)(target)).PlayerInfo = (FightPlayer)(((RoomSvrRoleInfo)(src)).PlayerInfo);
				return;
			__obf_state_132_8:
				((RoomSvrRoleInfo)(target)).IsShow = ((((RoomSvrRoleInfo)(src)).IsShow ? ((byte)1) : ((byte)0))) != 0;
				goto IL_013d;
			__obf_state_132_4:
				if (((RoomSvrRoleInfo)(src)).HasMedalIpId)
				{
					goto __obf_state_132_10;
				}
				goto IL_021d;
			__obf_state_132_9:
				if (((RoomSvrRoleInfo)(src)).PlayerInfo != null)
				{
					goto __obf_state_132_12;
				}
				return;
			__obf_state_132_0:
				if (((RoomSvrRoleInfo)(src)).HasLevel)
				{
					goto __obf_state_132_11;
				}
				goto IL_0080;
			__obf_state_132_6:
				((RoomSvrRoleInfo)(target)).Name = (string)(((RoomSvrRoleInfo)(src)).Name);
				goto IL_0178;
			__obf_state_132_2:
				{
					if (((RoomSvrRoleInfo)(src)).HasIsShow)
					{
						goto __obf_state_132_8;
					}
					goto IL_013d;
				}
			IL_00e3:
				goto __obf_state_132_13;
			IL_0178:
				goto __obf_state_132_0;
			IL_0080:
				goto __obf_state_132_4;
			IL_013d:
				goto __obf_state_132_7;
			IL_021d:
				goto __obf_state_132_2;
			IL_004b:
				goto __obf_state_132_9;


		}

		private static void ApplyLocalReady(this PVPInviteComponent self, bool isReady)
		{
			int num = 3;
			RoomSvrRoomInfo roomSvrRoomInfo = default;
			RoomSvrRoleInfo roomSvrRoleInfo = default;
			RoomSvrRoleInfo roomSvrRoleInfo2 = default;
			while (true)
			{
				RoomSvrRoleInfo roomSvrRoleInfo3;
				switch (num)
				{
				default:
					roomSvrRoomInfo = ((PVPInviteComponent)(self)).CurrentRoom;
					if (roomSvrRoomInfo != null)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					roomSvrRoleInfo3 = ((RoomSvrRoomInfo)(roomSvrRoomInfo)).Guest;
					goto IL_009e;
				case 1:
					roomSvrRoleInfo3 = ((RoomSvrRoomInfo)(roomSvrRoomInfo)).Owner;
					goto IL_009e;
				case 4:
					num = ((!((PVPInviteComponent)(self)).IsOwner) ? 2 : 1);
					break;
				case 5:
					((RoomSvrRoleInfo)(roomSvrRoleInfo)).IsReady = ((isReady ? ((byte)1) : ((byte)0))) != 0;
					return;
				case 0:
					{
						roomSvrRoleInfo = roomSvrRoleInfo2;
						if (roomSvrRoleInfo != null)
						{
							num = 5;
							break;
						}
						return;
					}
					IL_009e:
					roomSvrRoleInfo2 = roomSvrRoleInfo3;
					num = 0;
					break;
				}
			}
		}

		private static void ClearLocalReadyOnAlreadyStart(this PVPInviteComponent self)
		{
			int num = 4;
			RoomSvrRoomInfo roomSvrRoomInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((RoomSvrRoleInfo)(((RoomSvrRoomInfo)(roomSvrRoomInfo)).Guest)).IsReady = (((byte)(0))) != 0;
					goto IL_00ce;
				case 0:
					if (((RoomSvrRoomInfo)(roomSvrRoomInfo)).Guest != null)
					{
						num = 1;
						continue;
					}
					goto IL_00ce;
				case 5:
					if (((RoomSvrRoomInfo)(roomSvrRoomInfo)).Owner != null)
					{
						num = 3;
						continue;
					}
					goto IL_0029;
				case 3:
					((RoomSvrRoleInfo)(((RoomSvrRoomInfo)(roomSvrRoomInfo)).Owner)).IsReady = (((byte)(0))) != 0;
					goto IL_0029;
				case 2:
					{
						PVPInviteComponentSystem.PublishEvent<PVPRoomInfoUpdatedEvent>((PVPInviteComponent)(self), (new PVPRoomInfoUpdatedEvent
						{
							RoomInfo = roomSvrRoomInfo
						}));
						return;
					}
					IL_00ce:
					num = 2;
					continue;
					IL_0029:
					num = 0;
					continue;
				}
				roomSvrRoomInfo = ((PVPInviteComponent)(self)).CurrentRoom;
				if (roomSvrRoomInfo != null)
				{
					num = 5;
					continue;
				}
				return;
			}
		}

		private static void PublishRoomReadyFlowFromCurrentRoom(this PVPInviteComponent self)
		{
			RoomSvrRoomInfo roomSvrRoomInfo6 = default;
			RoomSvrRoomInfo roomSvrRoomInfo2 = default;
			RoomSvrRoomInfo roomSvrRoomInfo3 = default;
			RoomSvrRoomInfo roomSvrRoomInfo4 = default;
			bool isOpponentReady = default;
			object obj2 = default;
			bool isSelfReady = default;
			object obj4 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 7:
					obj = ((RoomSvrRoomInfo)(roomSvrRoomInfo6)).Guest;
					goto IL_0259;
				case 13:
					obj3 = ((RoomSvrRoomInfo)(roomSvrRoomInfo2)).Owner;
					goto IL_0213;
				case 5:
				{
					RoomSvrRoomInfo roomSvrRoomInfo8 = ((PVPInviteComponent)(self)).CurrentRoom;
					if (roomSvrRoomInfo8 == null)
					{
						roomSvrRoomInfo3 = roomSvrRoomInfo8;
						num = 8;
					}
					else
					{
						roomSvrRoomInfo3 = roomSvrRoomInfo8;
						num = 3;
					}
					break;
				}
				case 15:
				{
					RoomSvrRoomInfo roomSvrRoomInfo7 = ((PVPInviteComponent)(self)).CurrentRoom;
					if (roomSvrRoomInfo7 == null)
					{
						roomSvrRoomInfo4 = roomSvrRoomInfo7;
						num = 11;
					}
					else
					{
						roomSvrRoomInfo4 = roomSvrRoomInfo7;
						num = 1;
					}
					break;
				}
				case 9:
					isOpponentReady = PVPInviteComponentSystem.IsRoomRoleReady((RoomSvrRoleInfo)(obj2));
					PVPInviteComponentSystem.PublishEvent<PVPRoomInfoUpdatedEvent>((PVPInviteComponent)(self), (new PVPRoomInfoUpdatedEvent
					{
						RoomInfo = ((PVPInviteComponent)(self)).CurrentRoom
					}));
					num = (PVPInviteComponentSystem.IsBothReady((PVPInviteComponent)(self)) ? 6 : 4);
					break;
				case 0:
					obj = null;
					goto IL_0259;
				default:
					num = (((PVPInviteComponent)(self)).IsOwner ? 12 : 5);
					break;
				case 8:
					obj3 = null;
					goto IL_0213;
				case 14:
					isSelfReady = PVPInviteComponentSystem.IsRoomRoleReady((RoomSvrRoleInfo)(obj4));
					num = ((!((PVPInviteComponent)(self)).IsOwner) ? 15 : 2);
					break;
				case 2:
				{
					RoomSvrRoomInfo roomSvrRoomInfo5 = ((PVPInviteComponent)(self)).CurrentRoom;
					if (roomSvrRoomInfo5 == null)
					{
						roomSvrRoomInfo6 = roomSvrRoomInfo5;
						num = 0;
					}
					else
					{
						roomSvrRoomInfo6 = roomSvrRoomInfo5;
						num = 7;
					}
					break;
				}
				case 11:
					obj = null;
					goto IL_0259;
				case 1:
					obj = ((RoomSvrRoomInfo)(roomSvrRoomInfo4)).Owner;
					goto IL_0259;
				case 6:
					PVPInviteComponentSystem.TryStartPreBattle((PVPInviteComponent)(self));
					return;
				case 16:
					obj3 = null;
					goto IL_0213;
				case 3:
					obj3 = ((RoomSvrRoomInfo)(roomSvrRoomInfo3)).Guest;
					goto IL_0213;
				case 12:
				{
					RoomSvrRoomInfo roomSvrRoomInfo = ((PVPInviteComponent)(self)).CurrentRoom;
					if (roomSvrRoomInfo == null)
					{
						roomSvrRoomInfo2 = roomSvrRoomInfo;
						num = 16;
					}
					else
					{
						roomSvrRoomInfo2 = roomSvrRoomInfo;
						num = 13;
					}
					break;
				}
				case 4:
					{
						PVPInviteComponentSystem.PublishEvent<PVPRoomReadyChangedEvent>((PVPInviteComponent)(self), (new PVPRoomReadyChangedEvent
						{
							IsSelfReady = isSelfReady,
							IsOpponentReady = isOpponentReady
						}));
						return;
					}
					IL_0259:
					obj2 = obj;
					num = 9;
					break;
					IL_0213:
					obj4 = obj3;
					num = 14;
					break;
				}
			}
		}

		private static bool IsRoomRolePresent(RoomSvrRoleInfo role)
		{
			int num = ((role != null) ? 4 : 0);
						goto __obf_state_133_default;
			__obf_state_133_1:
				if (!string.IsNullOrEmpty(((RoomSvrRoleInfo)(role)).Name))
				{
					goto __obf_state_133_2;
				}
				goto IL_0038;
			__obf_state_133_2:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_133_4:
				if (((RoomSvrRoleInfo)(role)).HasName)
				{
					goto __obf_state_133_1;
				}
				goto IL_0038;
			__obf_state_133_default:
				return (byte)(0) != 0;
			__obf_state_133_3:
				{
					return ((RoomSvrRoleInfo)(role)).HasLevel;
				}
			IL_0038:
				goto __obf_state_133_3;


		}

		private static bool IsRoomRoleReady(RoomSvrRoleInfo role)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((RoomSvrRoleInfo)(role)).IsReady;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (PVPInviteComponentSystem.IsRoomRolePresent((RoomSvrRoleInfo)(role)) ? 2 : 1);
			}
		}

		private static bool IsBothReady(this PVPInviteComponent self)
		{
			int num = 5;
			RoomSvrRoomInfo roomSvrRoomInfo = default;
			RoomSvrRoleInfo roomSvrRoleInfo6 = default;
			RoomSvrRoleInfo roomSvrRoleInfo9 = default;
			RoomSvrRoleInfo roomSvrRoleInfo5 = default;
			RoomSvrRoleInfo roomSvrRoleInfo8 = default;
			RoomSvrRoleInfo roomSvrRoleInfo3 = default;
			while (true)
			{
				RoomSvrRoleInfo roomSvrRoleInfo;
				RoomSvrRoleInfo roomSvrRoleInfo2;
				RoomSvrRoleInfo roomSvrRoleInfo4;
				switch (num)
				{
				case 0:
					num = (((PVPInviteComponent)(self)).IsOwner ? 7 : 10);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					roomSvrRoleInfo = ((RoomSvrRoomInfo)(roomSvrRoomInfo)).Guest;
					goto IL_012f;
				case 8:
				{
					RoomSvrRoleInfo roomSvrRoleInfo10 = roomSvrRoleInfo6;
					roomSvrRoleInfo9 = roomSvrRoleInfo5;
					num = (PVPInviteComponentSystem.IsRoomRoleReady((RoomSvrRoleInfo)(roomSvrRoleInfo10)) ? 4 : 6);
					break;
				}
				case 4:
					return PVPInviteComponentSystem.IsRoomRoleReady((RoomSvrRoleInfo)(roomSvrRoleInfo9));
				case 9:
				{
					RoomSvrRoleInfo roomSvrRoleInfo7 = roomSvrRoleInfo8;
					if (!((PVPInviteComponent)(self)).IsOwner)
					{
						roomSvrRoleInfo3 = roomSvrRoleInfo7;
						num = 1;
					}
					else
					{
						roomSvrRoleInfo3 = roomSvrRoleInfo7;
						num = 2;
					}
					break;
				}
				case 2:
					roomSvrRoleInfo2 = roomSvrRoleInfo3;
					roomSvrRoleInfo4 = ((RoomSvrRoomInfo)(roomSvrRoomInfo)).Guest;
					goto IL_0155;
				default:
					roomSvrRoomInfo = ((PVPInviteComponent)(self)).CurrentRoom;
					num = ((roomSvrRoomInfo == null) ? 3 : 0);
					break;
				case 1:
					roomSvrRoleInfo2 = roomSvrRoleInfo3;
					roomSvrRoleInfo4 = ((RoomSvrRoomInfo)(roomSvrRoomInfo)).Owner;
					goto IL_0155;
				case 7:
					roomSvrRoleInfo = ((RoomSvrRoomInfo)(roomSvrRoomInfo)).Owner;
					goto IL_012f;
				case 6:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0155:
					roomSvrRoleInfo5 = roomSvrRoleInfo4;
					roomSvrRoleInfo6 = roomSvrRoleInfo2;
					num = 8;
					break;
					IL_012f:
					roomSvrRoleInfo8 = roomSvrRoleInfo;
					num = 9;
					break;
				}
			}
		}

		private static void TryStartPreBattle(this PVPInviteComponent self)
		{
			PVPArenaComponent pVPArenaComponent = default;
						goto __obf_state_134_default;
			__obf_state_134_3:
				pVPArenaComponent = ((Entity)(self)).GetParent<PVPArenaComponent>();
				if (pVPArenaComponent == null)
				{
					return;
				}
				goto __obf_state_134_2;
			__obf_state_134_default:
				if (!PVPInviteComponentSystem.IsBothReady((PVPInviteComponent)(self)))
				{
					return;
				}
				goto __obf_state_134_3;
			__obf_state_134_2:
				if (pVPArenaComponent.CurrentPhase != (EPVPArenaPhase)(11))
				{
					return;
				}
				goto __obf_state_134_0;
			__obf_state_134_0:
				((ETTask)(PVPInviteComponentSystem.StartPreBattleAfterReadyMask((PVPInviteComponent)(self)))).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<StartPreBattleAfterReadyMask>d__39))]
		private unsafe static ETTask StartPreBattleAfterReadyMask(this PVPInviteComponent self)
		{
			<StartPreBattleAfterReadyMask>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<StartPreBattleAfterReadyMask>d__39*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<VerifyRoomAliveAfterReady>d__40))]
		private unsafe static ETTask VerifyRoomAliveAfterReady(this PVPInviteComponent self)
		{
			<VerifyRoomAliveAfterReady>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPInviteComponentSystem.<VerifyRoomAliveAfterReady>d__40*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void HandleRoomClosed(this PVPInviteComponent self)
		{
			int num = 2;
			PVPArenaComponent pVPArenaComponent = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					Log.LogWarning((string)("[InvitePVP] 本局已开始，忽略房间关闭 roomId={0} phase={1}"), (((PVPInviteComponent)(self)).RoomId), ((int)pVPArenaComponent.CurrentPhase));
					return;
				case 8:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0114;
				case 6:
					num = ((pVPArenaComponent.CurrentPhase != (EPVPArenaPhase)7) ? 4 : 8);
					break;
				case 7:
					num3 = 0;
					goto IL_0114;
				default:
					pVPArenaComponent = ((Entity)(self)).GetParent<PVPArenaComponent>();
					if (pVPArenaComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_00ae;
				case 4:
					num3 = ((pVPArenaComponent.CurrentPhase == (EPVPArenaPhase)8) ? 1 : 0);
					goto IL_0114;
				case 0:
					if (((PVPArenaComponent)(pVPArenaComponent)).GameBeginReceived)
					{
						num = 6;
						break;
					}
					goto IL_00ae;
				case 5:
					num = ((num2 != 0) ? 1 : 3);
					break;
				case 3:
					{
						Log.Info((string)(ZString.Format((string)("[InvitePVP] RoomClosed roomId={0}"), (((PVPInviteComponent)(self)).RoomId))));
						PVPInviteComponentSystem.PublishEvent<PVPRoomClosedEvent>((PVPInviteComponent)(self), (default));
						((PVPInviteComponent)(self)).ClearRoomState();
						return;
					}
					IL_0114:
					num2 = num3;
					num = 5;
					break;
					IL_00ae:
					num = 7;
					break;
				}
			}
		}

		public static void ClearRoomState(this PVPInviteComponent self)
		{
			int num = 1;
			PVPArenaComponent pVPArenaComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((PVPArenaComponent)(pVPArenaComponent)).ClearPvpDungeonTeams();
					return;
				}
				((PVPInviteComponent)(self)).CurrentRoom = (RoomSvrRoomInfo)(null);
				((PVPInviteComponent)(self)).RoomId = ((ulong)ExprUtility.Multiply((-1691519837), (0)));
				((PVPInviteComponent)(self)).IsOwner = (((byte)(0))) != 0;
				((PVPInviteComponent)(self)).InviteCode = (0);
				PVPArenaComponent pVPArenaComponent2 = ((Entity)(self)).GetParent<PVPArenaComponent>();
				if (pVPArenaComponent2 == null)
				{
					pVPArenaComponent = pVPArenaComponent2;
					num = 2;
				}
				else
				{
					pVPArenaComponent = pVPArenaComponent2;
					num = 0;
				}
			}
		}

		private static void PublishEvent<T>(this PVPInviteComponent self, T evt) where T : struct
		{
			PVPArenaComponent pVPArenaComponent = ((Entity)(self)).GetParent<PVPArenaComponent>();
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Scene scene = ((Entity)(pVPArenaComponent)).ClientScene();
			TraceRt.ViewEnter((279838970));
			eventSystem.Publish(scene, evt);
			TraceRt.ViewExit();
		}
	}
}
