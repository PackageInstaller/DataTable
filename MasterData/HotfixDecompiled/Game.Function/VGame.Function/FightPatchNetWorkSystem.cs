namespace VGame.Function
{
	public class FightPatchNetWorkSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TryGetPveFightPatch>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Scene scene;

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
					int num2 = ((num == 0) ? 0 : 4);
					ETTask<NetworkResult<ZoneFightPveFightPatchConfigResp>> eTTask = default;
					NetworkResult<ZoneFightPveFightPatchConfigResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Battle"), (ZoneClientCmd)(51396896));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneFightPveFightPatchConfigReq zoneFightPveFightPatchConfigReq = new ZoneFightPveFightPatchConfigReq();
							eTTask = ((ETTask<NetworkResult<ZoneFightPveFightPatchConfigResp>>)(((NetworkComponent)(((Entity)(((Entity)(scene)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFightPveFightPatchConfigResp>(((uint)51396896), (IMsg)(zoneFightPveFightPatchConfigReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFightPveFightPatchConfigResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01d9;
						}
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							FightPatchNetWorkSystem.HotReloadData((Scene)(scene), (FightPatchConfigInfoMsg)(((ZoneFightPveFightPatchConfigResp)(((NetworkResult<ZoneFightPveFightPatchConfigResp>*)((nint)(&networkResult)))->Data)).Info));
							flag = (byte)(1) != 0;
							break;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneFightPveFightPatchConfigResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneFightPveFightPatchConfigResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneFightPveFightPatchConfigResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 3 : 1);
							continue;
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneFightPveFightPatchConfigResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d9;
						case 1:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								flag = (byte)(0) != 0;
								break;
							}
							IL_01d9:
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

		public static void HotReloadData(Scene scene, FightPatchConfigInfoMsg msg)
		{
			if (msg == null)
			{
				return;
			}
			int num = 1;
			EventSystem eventSystem2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
				{
					EventSystem eventSystem = eventSystem2;
					Scene scene2 = ((Scene)(scene)).CurrentScene();
					TraceRt.ViewEnter((344081563));
					((EventSystem)(eventSystem)).Publish((Scene)(scene2), (default));
					TraceRt.ViewExit();
					return;
				}
				}
				FightConfigPatch.Prepare((FightPatchConfigInfoMsg)(msg));
				EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
				if (eventSystem3 == null)
				{
					eventSystem2 = eventSystem3;
					num = 0;
				}
				else
				{
					eventSystem2 = eventSystem3;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<TryGetPveFightPatch>d__1))]
		public unsafe static ETTask<bool> TryGetPveFightPatch(Scene scene)
		{
			<TryGetPveFightPatch>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(FightPatchNetWorkSystem.<TryGetPveFightPatch>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
