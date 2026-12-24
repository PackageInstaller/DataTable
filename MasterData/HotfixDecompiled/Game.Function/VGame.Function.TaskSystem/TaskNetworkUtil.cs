namespace VGame.Function.TaskSystem
{
	public static class TaskNetworkUtil
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestTaskClientTrigger>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneTaskClientTriggerResp> <>t__builder;

			public IList<TaskConditionBase> taskConditionList;

			public Scene clientScene;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneTaskClientTriggerResp zoneTaskClientTriggerResp;
				try
				{
					int num2 = ((num == 0) ? 2 : 10);
					ZoneTaskClientTriggerReq zoneTaskClientTriggerReq = default;
					NetworkResult<ZoneTaskClientTriggerResp> networkResult = default;
					ETTask<NetworkResult<ZoneTaskClientTriggerResp>> eTTask = default;
					ref NetLogContext reference3 = default;
					object obj3 = default;
					ref NetLogContext reference = default;
					object obj = default;
					int num3 = default;
					IList<TaskConditionBase> list = default;
					while (true)
					{
						ref NetLogContext reference2;
						object obj2;
						int num4;
						switch (num2)
						{
						case 1:
							((RepeatedField<TaskConditionBase>)(((ZoneTaskClientTriggerReq)(zoneTaskClientTriggerReq)).TaskConditionList)).AddRange((IEnumerable<TaskConditionBase>)(taskConditionList));
							goto IL_00bf;
						case 6:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							zoneTaskClientTriggerResp = null;
							break;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneTaskClientTriggerResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cb;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneTaskClientTriggerResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneTaskClientTriggerResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							reference2 = ref reference3;
							obj2 = obj3;
							num4 = 0;
							goto IL_02c3;
						case 11:
							networkResult = ((ETTask<NetworkResult<ZoneTaskClientTriggerResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneTaskClientTriggerResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 8 : 6);
							continue;
						case 5:
							if (taskConditionList.Count > 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_00bf;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->RequestStart((string)(obj), (num3));
							zoneTaskClientTriggerReq = new ZoneTaskClientTriggerReq();
							if (taskConditionList != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_00bf;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Task"), (ZoneClientCmd)(ExprUtility.Multiply((-1043658677), (1378644323))));
							ref NetLogContext reference4 = ref <log>5__2;
							IList<TaskConditionBase> list2 = taskConditionList;
							if (list2 == null)
							{
								list = list2;
								obj3 = "Count={0}";
								reference3 = ref reference4;
								num2 = 3;
							}
							else
							{
								list = list2;
								obj3 = "Count={0}";
								reference3 = ref reference4;
								num2 = 9;
							}
							continue;
						}
						case 9:
							reference2 = ref reference3;
							obj2 = obj3;
							num4 = list.Count;
							goto IL_02c3;
						case 7:
							eTTask = ((ETTask<NetworkResult<ZoneTaskClientTriggerResp>>)(((NetworkComponent)(((Entity)(clientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneTaskClientTriggerResp>(((uint)(51466241)), (IMsg)(zoneTaskClientTriggerReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneTaskClientTriggerResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00cb;
						case 8:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								zoneTaskClientTriggerResp = ((NetworkResult<ZoneTaskClientTriggerResp>*)((nint)(&networkResult)))->Data;
								break;
							}
							IL_02c3:
							num3 = num4;
							obj = obj2;
							reference = ref reference2;
							num2 = 4;
							continue;
							IL_00cb:
							num2 = 11;
							continue;
							IL_00bf:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<ZoneTaskClientTriggerResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<ZoneTaskClientTriggerResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneTaskClientTriggerResp)(zoneTaskClientTriggerResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneTaskClientTriggerResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestTaskInfo>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneTaskInfoResp> <>t__builder;

			public IList<int> taskIdList;

			public Scene clientScene;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneTaskInfoResp zoneTaskInfoResp;
				try
				{
					int num2 = ((num == 0) ? 6 : 0);
					NetworkResult<ZoneTaskInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneTaskInfoResp>> eTTask = default;
					ref NetLogContext reference3 = default;
					object obj3 = default;
					int num4 = default;
					ZoneTaskInfoReq zoneTaskInfoReq = default;
					IList<int> list = default;
					object obj2 = default;
					ref NetLogContext reference2 = default;
					while (true)
					{
						ref NetLogContext reference;
						object obj;
						int num3;
						switch (num2)
						{
						case 11:
							networkResult = ((ETTask<NetworkResult<ZoneTaskInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneTaskInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 7 : 4);
							continue;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneTaskInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020a;
						case 2:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3)))->RequestStart((string)(obj3), (num4));
							zoneTaskInfoReq = new ZoneTaskInfoReq();
							if (taskIdList != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_007b;
						case 10:
							eTTask = ((ETTask<NetworkResult<ZoneTaskInfoResp>>)(((NetworkComponent)(((Entity)(clientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneTaskInfoResp>(((uint)(51466242)), (IMsg)(zoneTaskInfoReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneTaskInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_020a;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							zoneTaskInfoResp = null;
							break;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneTaskInfoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneTaskInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							((RepeatedField<int>)(((ZoneTaskInfoReq)(zoneTaskInfoReq)).TaskIdList)).AddRange((IEnumerable<int>)(taskIdList));
							goto IL_007b;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Task"), (ZoneClientCmd)(51466242));
							ref NetLogContext reference4 = ref <log>5__2;
							IList<int> list2 = taskIdList;
							if (list2 == null)
							{
								list = list2;
								obj2 = "TaskCount={0}";
								reference2 = ref reference4;
								num2 = 3;
							}
							else
							{
								list = list2;
								obj2 = "TaskCount={0}";
								reference2 = ref reference4;
								num2 = 9;
							}
							continue;
						}
						case 1:
							if (taskIdList.Count > 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_007b;
						case 9:
							reference = ref reference2;
							obj = obj2;
							num3 = list.Count;
							goto IL_02b1;
						case 3:
							reference = ref reference2;
							obj = obj2;
							num3 = 0;
							goto IL_02b1;
						case 7:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								zoneTaskInfoResp = ((NetworkResult<ZoneTaskInfoResp>*)((nint)(&networkResult)))->Data;
								break;
							}
							IL_02b1:
							num4 = num3;
							obj3 = obj;
							reference3 = ref reference;
							num2 = 2;
							continue;
							IL_007b:
							num2 = 10;
							continue;
							IL_020a:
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
					<>1__state = -2;
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<ZoneTaskInfoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<ZoneTaskInfoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneTaskInfoResp)(zoneTaskInfoResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneTaskInfoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<RequestTaskInfo>d__0))]
		public unsafe static ETTask<ZoneTaskInfoResp> RequestTaskInfo(Scene clientScene, IList<int> taskIdList = null)
		{
			<RequestTaskInfo>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneTaskInfoResp>.Create();
			obj.clientScene = clientScene;
			obj.taskIdList = taskIdList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneTaskInfoResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(TaskNetworkUtil.<RequestTaskInfo>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneTaskInfoResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestTaskClientTrigger>d__1))]
		public unsafe static ETTask<ZoneTaskClientTriggerResp> RequestTaskClientTrigger(Scene clientScene, IList<TaskConditionBase> taskConditionList)
		{
			<RequestTaskClientTrigger>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneTaskClientTriggerResp>.Create();
			obj.clientScene = clientScene;
			obj.taskConditionList = taskConditionList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneTaskClientTriggerResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(TaskNetworkUtil.<RequestTaskClientTrigger>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneTaskClientTriggerResp>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
