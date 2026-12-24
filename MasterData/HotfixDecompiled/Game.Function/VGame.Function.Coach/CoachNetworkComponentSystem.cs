namespace VGame.Function.Coach
{
	[FriendOf(typeof(CoachNetworkComponent))]
	public static class CoachNetworkComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_Coach_CoachNetworkComponent_ResetSystem : ResetSystem<CoachNetworkComponent>
		{
			protected override void Reset(CoachNetworkComponent self)
			{
				CoachNetworkComponentSystem.Reset((CoachNetworkComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCoachTowerMainInfo>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CoachNetworkComponent self;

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
					int num2 = ((num == 0) ? 2 : 5);
					NetworkResult<ZoneCoachTowerMainInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneCoachTowerMainInfoResp>> eTTask = default;
					ZoneCoachTowerMainInfoResp zoneCoachTowerMainInfoResp = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							networkResult = ((ETTask<NetworkResult<ZoneCoachTowerMainInfoResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCoachTowerMainInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 3 : 6);
							continue;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneCoachTowerMainInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00eb;
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 6:
							zoneCoachTowerMainInfoResp = ((NetworkResult<ZoneCoachTowerMainInfoResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneCoachTowerMainInfoResp != null) ? 4 : 0);
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCoachTowerMainInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Coach"), (ZoneClientCmd)(ExprUtility.Xor((-621721526), (-639608757))));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneCoachTowerMainInfoReq zoneCoachTowerMainInfoReq = new ZoneCoachTowerMainInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneCoachTowerMainInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCoachTowerMainInfoResp>(((uint)(51449857)), (IMsg)(zoneCoachTowerMainInfoReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCoachTowerMainInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00eb;
						}
						case 4:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((CoachComponent)(((CoachNetworkComponent)(self)).CoachComp())).SyncFromCoachTowerMainInfo((ZoneCoachTowerMainInfoResp)(zoneCoachTowerMainInfoResp));
								((CoachRunningComponent)(((CoachNetworkComponent)(self)).RunningComp())).SyncFromCoachTowerMainInfo((ZoneCoachTowerMainInfoResp)(zoneCoachTowerMainInfoResp));
								flag = (byte)(1) != 0;
								break;
							}
							IL_00eb:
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
		private struct <RequestCoachTowerPrivilegeSwitch>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int privileageId;

			public bool isEnable;

			public CoachNetworkComponent self;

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
					int num2 = ((num == 0) ? 7 : 6);
					ZoneCoachTowerPrivilegeSwitchResp zoneCoachTowerPrivilegeSwitchResp = default;
					NetworkResult<ZoneCoachTowerPrivilegeSwitchResp> networkResult = default;
					ETTask<NetworkResult<ZoneCoachTowerPrivilegeSwitchResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							zoneCoachTowerPrivilegeSwitchResp = ((NetworkResult<ZoneCoachTowerPrivilegeSwitchResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneCoachTowerPrivilegeSwitchResp == null) ? 1 : 3);
							continue;
						case 7:
							eTTask = (ETTask<NetworkResult<ZoneCoachTowerPrivilegeSwitchResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0245;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Coach"), (ZoneClientCmd)(51449858));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("PrivilegeId={0}, IsEnable={1}"), (privileageId), ((isEnable ? ((byte)1) : ((byte)0))) != 0);
							ZoneCoachTowerPrivilegeSwitchReq zoneCoachTowerPrivilegeSwitchReq = new ZoneCoachTowerPrivilegeSwitchReq();
							((ZoneCoachTowerPrivilegeSwitchReq)(zoneCoachTowerPrivilegeSwitchReq)).PrivilegeId = (privileageId);
							((ZoneCoachTowerPrivilegeSwitchReq)(zoneCoachTowerPrivilegeSwitchReq)).IsEnable = ((isEnable ? ((byte)1) : ((byte)0))) != 0;
							eTTask = ((ETTask<NetworkResult<ZoneCoachTowerPrivilegeSwitchResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCoachTowerPrivilegeSwitchResp>(((uint)51449858), (IMsg)(zoneCoachTowerPrivilegeSwitchReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCoachTowerPrivilegeSwitchResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0245;
						}
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneCoachTowerPrivilegeSwitchResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCoachTowerPrivilegeSwitchResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 4 : 5);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCoachTowerPrivilegeSwitchResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 3:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((CoachRunningComponent)(((CoachNetworkComponent)(self)).RunningComp())).SyncFromCoachTowerPrivilegeSwitch((ZoneCoachTowerPrivilegeSwitchResp)(zoneCoachTowerPrivilegeSwitchResp));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0245:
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
		private static void Reset(this CoachNetworkComponent self)
		{
		}

		[AsyncStateMachine(typeof(<RequestCoachTowerMainInfo>d__1))]
		public unsafe static ETTask<bool> RequestCoachTowerMainInfo(this CoachNetworkComponent self)
		{
			<RequestCoachTowerMainInfo>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CoachNetworkComponentSystem.<RequestCoachTowerMainInfo>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCoachTowerPrivilegeSwitch>d__2))]
		public unsafe static ETTask<bool> RequestCoachTowerPrivilegeSwitch(this CoachNetworkComponent self, int privileageId, bool isEnable)
		{
			<RequestCoachTowerPrivilegeSwitch>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.privileageId = privileageId;
			obj.isEnable = isEnable;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CoachNetworkComponentSystem.<RequestCoachTowerPrivilegeSwitch>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
