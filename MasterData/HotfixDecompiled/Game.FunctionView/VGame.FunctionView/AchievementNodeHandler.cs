namespace VGame.FunctionView
{
	public class AchievementNodeHandler : StoryServerCmdNodeHandlerBase<AchievementNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Flow flow;

			public AchievementNode node;

			private Story <story>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0127;
						case 6:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 0;
								continue;
							}
							goto IL_008f;
						case 1:
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).NetworkComp())).RequestCultivateStoryAchievementComplete((((Story)(<story>5__2)).InstanceID), (((Story)(<story>5__2)).LogicID), (((Story)(<story>5__2)).StoryId), (node.CmdNodeID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0127;
						default:
							<story>5__2 = ((Node)(((Flow*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this.flow)))->node)).GraphAgent<Story>();
							if (!((Story)(<story>5__2)).IsGMPlayback)
							{
								num2 = 1;
								continue;
							}
							goto IL_008f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							Log.LogError((string)("RequestCultivateStoryAchievementComplete failed, storyId: {0}, cmdNodeID: {1}, logicID: {2}, instanceID: {3}"), (((Story)(<story>5__2)).StoryId), (node.CmdNodeID), (((Story)(<story>5__2)).LogicID), (((Story)(<story>5__2)).InstanceID));
							goto IL_008f;
						case 5:
							{
								FlowOutput output = node.output;
								Flow flow = this.flow;
								TraceRt.ViewEnter((111799135));
								((FlowOutput)(output)).Call((flow));
								TraceRt.ViewExit();
								break;
							}
							IL_008f:
							num2 = 5;
							continue;
							IL_0127:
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
					<story>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<story>5__2 = null;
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

		[AsyncStateMachine(typeof(<ExecAsync>d__0))]
		protected unsafe override ETTask ExecAsync(Flow flow, AchievementNode node)
		{
			<ExecAsync>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(AchievementNodeHandler.<ExecAsync>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
