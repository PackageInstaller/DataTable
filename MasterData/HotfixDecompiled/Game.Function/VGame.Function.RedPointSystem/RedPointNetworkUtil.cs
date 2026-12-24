namespace VGame.Function.RedPointSystem
{
	public static class RedPointNetworkUtil
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateRedPointClear>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneCultivateRedPointClearResp> <>t__builder;

			public IList<ZoneCultivateRedPointClearItem> redPointClearList;

			public Scene clientScene;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneCultivateRedPointClearResp zoneCultivateRedPointClearResp;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					NetworkResult<ZoneCultivateRedPointClearResp> networkResult = default;
					ref NetLogContext reference2 = default;
					object obj2 = default;
					IList<ZoneCultivateRedPointClearItem> list2 = default;
					ETTask<NetworkResult<ZoneCultivateRedPointClearResp>> eTTask = default;
					ZoneCultivateRedPointClearReq zoneCultivateRedPointClearReq = default;
					ref NetLogContext reference4 = default;
					object obj3 = default;
					int num4 = default;
					while (true)
					{
						ref NetLogContext reference;
						object obj;
						int num3;
						switch (num2)
						{
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							zoneCultivateRedPointClearResp = null;
							break;
						case 5:
							reference = ref reference2;
							obj = obj2;
							num3 = list2.Count;
							goto IL_02c9;
						case 9:
							if (redPointClearList.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 8;
								continue;
							}
							goto IL_015e;
						case 6:
							reference = ref reference2;
							obj = obj2;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_02c9;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneCultivateRedPointClearResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateRedPointClearResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneCultivateRedPointClearResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0107;
						case 10:
							eTTask = ((ETTask<NetworkResult<ZoneCultivateRedPointClearResp>>)(((NetworkComponent)(((Entity)(clientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateRedPointClearResp>(((uint)(51388425)), (IMsg)(zoneCultivateRedPointClearReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateRedPointClearResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0107;
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference4)))->RequestStart((string)(obj3), (num4));
							zoneCultivateRedPointClearReq = new ZoneCultivateRedPointClearReq();
							if (redPointClearList != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_015e;
						case 8:
							((RepeatedField<ZoneCultivateRedPointClearItem>)(((ZoneCultivateRedPointClearReq)(zoneCultivateRedPointClearReq)).RedPointClearList)).AddRange((IEnumerable<ZoneCultivateRedPointClearItem>)(redPointClearList));
							goto IL_015e;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("RedPoint"), (ZoneClientCmd)(51388425));
							ref NetLogContext reference3 = ref <log>5__2;
							IList<ZoneCultivateRedPointClearItem> list = redPointClearList;
							if (list == null)
							{
								list2 = list;
								obj2 = "Count={0}";
								reference2 = ref reference3;
								num2 = 6;
							}
							else
							{
								list2 = list;
								obj2 = "Count={0}";
								reference2 = ref reference3;
								num2 = 5;
							}
							continue;
						}
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateRedPointClearResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateRedPointClearResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 1 : 11);
							continue;
						case 11:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((RedPointComponent)(((Entity)(clientScene)).RedPointComp())).SyncFromRedPointClearResp((ZoneCultivateRedPointClearResp)(((NetworkResult<ZoneCultivateRedPointClearResp>*)((nint)(&networkResult)))->Data));
								zoneCultivateRedPointClearResp = ((NetworkResult<ZoneCultivateRedPointClearResp>*)((nint)(&networkResult)))->Data;
								break;
							}
							IL_015e:
							num2 = 10;
							continue;
							IL_02c9:
							num4 = num3;
							obj3 = obj;
							reference4 = ref reference;
							num2 = 3;
							continue;
							IL_0107:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<ZoneCultivateRedPointClearResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<ZoneCultivateRedPointClearResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneCultivateRedPointClearResp)(zoneCultivateRedPointClearResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneCultivateRedPointClearResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<RequestCultivateRedPointClear>d__0))]
		public unsafe static ETTask<ZoneCultivateRedPointClearResp> RequestCultivateRedPointClear(Scene clientScene, IList<ZoneCultivateRedPointClearItem> redPointClearList = null)
		{
			<RequestCultivateRedPointClear>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneCultivateRedPointClearResp>.Create();
			obj.clientScene = clientScene;
			obj.redPointClearList = redPointClearList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneCultivateRedPointClearResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(RedPointNetworkUtil.<RequestCultivateRedPointClear>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneCultivateRedPointClearResp>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
