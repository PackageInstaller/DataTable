namespace VGame.Function.TaskSystem
{
	[FriendOf(typeof(TaskComponent))]
	public static class TaskComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_TaskComponent_ResetSystem : ResetSystem<TaskComponent>
		{
			protected override void Reset(TaskComponent self)
			{
				TaskComponentSystem.Reset((TaskComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ReportConditionsTriggered>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IList<TaskConditionBase> conditions;

			public TaskComponent self;

			private int <start>5__2;

			private int <count>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 6);
					ETTask<ZoneTaskClientTriggerResp> eTTask = default;
					List<TaskConditionBase> list = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask<ZoneTaskClientTriggerResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0196;
						case 9:
							<start>5__2 += 16;
							goto IL_00ca;
						case 4:
							Log.LogError((string)("[Task] 上报条件触发失败: batchStart={0}, count={1}"), (<start>5__2), (<count>5__3));
							break;
						case 10:
							list.Add(conditions[ExprUtility.Add((<start>5__2), (num3))]);
							num3 += 1;
							goto IL_0240;
						default:
							<start>5__2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_00ca;
						case 2:
							eTTask = ((ETTask<ZoneTaskClientTriggerResp>)(TaskNetworkUtil.RequestTaskClientTrigger((Scene)(((Entity)(self)).ClientScene()), (IList<TaskConditionBase>)(list)))).GetAwaiter();
							if (!((ETTask<ZoneTaskClientTriggerResp>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0196;
						case 0:
							num2 = ((num3 >= <count>5__3) ? 2 : 10);
							continue;
						case 1:
							<count>5__3 = Math.Min(16, conditions.Count - <start>5__2);
							list = new List<TaskConditionBase>(<count>5__3);
							num3 = 0;
							goto IL_0240;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneTaskClientTriggerResp>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							if (<start>5__2 < conditions.Count)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0030;
						case 8:
							{
								if (((ETTask<ZoneTaskClientTriggerResp>)(eTTask)).GetResult() == null)
								{
									num2 = 4;
									continue;
								}
								break;
							}
							IL_00ca:
							num2 = 5;
							continue;
							IL_0196:
							num2 = 8;
							continue;
							IL_0240:
							num2 = 0;
							continue;
						}
						num2 = 9;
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
		private struct <RequestAndSyncTaskInfo>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TaskComponent self;

			public IList<int> taskIdList;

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
					int num2 = ((num == 0) ? 4 : 2);
					ETTask<ZoneTaskInfoResp> eTTask = default;
					ZoneTaskInfoResp zoneTaskInfoResp = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneTaskInfoResp>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask<ZoneTaskInfoResp>)(TaskNetworkUtil.RequestTaskInfo((Scene)(((Entity)(self)).ClientScene()), (IList<int>)(taskIdList)))).GetAwaiter();
							if (!((ETTask<ZoneTaskInfoResp>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_009e;
						case 1:
							zoneTaskInfoResp = ((ETTask<ZoneTaskInfoResp>)(eTTask)).GetResult();
							num2 = ((zoneTaskInfoResp != null) ? 5 : 3);
							continue;
						case 3:
							flag = (byte)(0) != 0;
							break;
						case 4:
							eTTask = (ETTask<ZoneTaskInfoResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009e;
						case 5:
							{
								((TaskComponent)(self)).SyncFromTaskInfoResp((ZoneTaskInfoResp)(zoneTaskInfoResp));
								flag = (byte)(1) != 0;
								break;
							}
							IL_009e:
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

		[EntitySystem]
		private static void Reset(this TaskComponent self)
		{
			int num = 2;
			Dictionary<int, int> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					dictionary.Clear();
					return;
				}
				Dictionary<int, int> taskStatusMap = self.TaskStatusMap;
				if (taskStatusMap == null)
				{
					dictionary = taskStatusMap;
					num = 0;
				}
				else
				{
					dictionary = taskStatusMap;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestAndSyncTaskInfo>d__1))]
		public unsafe static ETTask<bool> RequestAndSyncTaskInfo(this TaskComponent self, IList<int> taskIdList = null)
		{
			<RequestAndSyncTaskInfo>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.taskIdList = taskIdList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(TaskComponentSystem.<RequestAndSyncTaskInfo>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void SyncFromTaskInfoResp(this TaskComponent self, ZoneTaskInfoResp resp)
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<ZoneTaskDataItemMsg> enumerator = ((ZoneTaskInfoResp)(resp)).TaskDataList.GetEnumerator();
				int num2 = default;
				int value = default;
				ZoneTaskDataItemMsg current = default;
				while (true)
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 1:
							num2 = TaskComponentSystem.MergeTaskStatus((value), (num2));
							goto IL_0050;
						case 0:
							break;
						default:
							current = enumerator.Current;
							num2 = ((ZoneTaskDataItemMsg)(current)).Status;
							if (self.TaskStatusMap.TryGetValue(((ZoneTaskDataItemMsg)(current)).TaskId, out value))
							{
								num = 1;
								continue;
							}
							goto IL_0050;
						case 2:
							{
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							}
							IL_0050:
							num = 0;
							continue;
						}
						break;
					}
					self.TaskStatusMap[((ZoneTaskDataItemMsg)(current)).TaskId] = num2;
				}
			}
			}
		}

		private static int MergeTaskStatus(int a, int b)
		{
						goto __obf_state_183_default;
			__obf_state_183_4:
				if (TaskComponentSystem.IsCompletedStatus((b)))
				{
					goto __obf_state_183_1;
				}
				return b;
			__obf_state_183_3:
				if (b == 2)
				{
					goto IL_006c;
				}
				goto __obf_state_183_2;
			__obf_state_183_default:
				if (TaskComponentSystem.IsCompletedStatus((a)))
				{
					goto __obf_state_183_4;
				}
				return a;
			__obf_state_183_1:
				if (a != 2)
				{
					goto __obf_state_183_3;
				}
				goto IL_006c;
			__obf_state_183_2:
				{
					return ExprUtility.Xor((-2097817526), (-2097817525));
				}
			IL_006c:
				return 2;


		}

		private static bool IsCompletedStatus(int status)
		{
			int num = 2;
			EnumTaskStatusType enumTaskStatusType = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return enumTaskStatusType == (EnumTaskStatusType)2;
				case 1:
					return (byte)(1) != 0;
				}
				enumTaskStatusType = (EnumTaskStatusType)status;
				num = ((enumTaskStatusType == (EnumTaskStatusType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
			}
		}

		public static bool IsTaskCompleted(this TaskComponent self, int taskId)
		{
			int num = 0;
			int value = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!self.TaskStatusMap.TryGetValue(taskId, out value)) ? 2 : 1);
					break;
				case 2:
					Log.LogWarning((string)("[Task] 任务状态未缓存，视为未完成，请先查询: taskId={0}"), (taskId));
					return (byte)(0) != 0;
				case 1:
					return TaskComponentSystem.IsCompletedStatus((value));
				}
			}
		}

		public static bool IsAllTasksCompleted(this TaskComponent self, IReadOnlyList<int> taskIds)
		{
			int num;
			if (taskIds != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
				{
					using (IEnumerator<int> enumerator = taskIds.GetEnumerator())
					{
						while (true)
						{
							IL_0097:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0067;
									}
									num = 2;
									continue;
								case 1:
									return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								}
								int current = enumerator.Current;
								if (!((TaskComponent)(self)).IsTaskCompleted((current)))
								{
									num = 1;
									continue;
								}
								goto IL_0097;
								continue;
								end_IL_0067:
								break;
							}
							break;
						}
					}
					return 0 switch
					{
						_ => (byte)(1) != 0, 
					};
				}
				}
				if (taskIds.Count != 0)
				{
					num = 1;
					continue;
				}
				break;
			}
			goto IL_001c;
		}

		public static void ReportConditionTriggered(this TaskComponent self, TaskConditionBase condition)
		{
			((ETTask)(((TaskComponent)(self)).ReportConditionsTriggered((IList<TaskConditionBase>)(new List<TaskConditionBase> { condition })))).Coroutine();
		}

		[AsyncStateMachine(typeof(<ReportConditionsTriggered>d__8))]
		public unsafe static ETTask ReportConditionsTriggered(this TaskComponent self, IList<TaskConditionBase> conditions)
		{
			<ReportConditionsTriggered>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.conditions = conditions;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TaskComponentSystem.<ReportConditionsTriggered>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static TaskComponent TaskComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).ResidentDomainComp())).GetComponent<TaskComponent>();
		}
	}
}
