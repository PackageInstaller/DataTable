namespace VGame.FunctionView
{
	public class OpenPhoneUINodeHandler : AExecTriggerNodeHandler<OpenPhoneUINode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public OpenPhoneUINode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 12);
					Story story = default;
					TriggerGraph triggerGraph = default;
					ETTask eTTask = default;
					int num3 = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 10:
						{
							StoryComponent storyComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<StoryComponent>();
							((StoryComponent)(storyComponent)).SetPhoneStoryStatus((((Story)(story)).StoryId), (EPhoneStoryStatus)(ExprUtility.Multiply((-1691519837), (0))));
							((StoryComponent)(storyComponent)).PopPhoneSenderStory((node.senderID), (((Story)(story)).StoryId));
							goto IL_01dc;
						}
						case 8:
							triggerGraph.SilentPhoneMsg = (byte)(0) != 0;
							goto IL_02a2;
						default:
							if (((FlowNode)(node)).isPreparing)
							{
								break;
							}
							num2 = 0;
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CloseFullScreenBlockUI evt_CloseFullScreenBlockUI = new Evt_CloseFullScreenBlockUI((EUILayer)(0));
							TraceRt.ViewEnter((215533838));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseFullScreenBlockUI));
							TraceRt.ViewExit();
							num2 = ((!node.openCallPhone) ? 5 : 9);
							continue;
						}
						case 0:
							triggerGraph = ((Node)(node)).graph as TriggerGraph;
							if (triggerGraph != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_02a2;
						case 9:
							num4 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0368;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0291;
						case 4:
							((ETTask)(eTTask)).GetResult();
							story = ((Node)(node)).GraphAgent<Story>();
							if (node.senderID != 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_01dc;
						case 1:
							if (node.senderID != PhoneCommon.SelfId)
							{
								num2 = 10;
								continue;
							}
							goto IL_01dc;
						case 5:
							num4 = (int)node.openPhoneMode;
							goto IL_0368;
						case 6:
						{
							EOpenPhoneMode openPhoneMode = (EOpenPhoneMode)num3;
							eTTask = ((ETTask)(PhoneOpenHelper.OpenPhoneAsync((node.senderID), ((node.showSkip ? ((byte)1) : ((byte)0))) != 0, (new OpenPhoneExtentParams
							{
								OpenPhoneMode = openPhoneMode,
								EnterCallDuringView = node.enterCallDuring,
								PlayScanOpenAnim = node.playScanOpenAnim
							}), (string)(node.panelName)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0291;
						}
						case 11:
							{
								FlowOutput output = node.output;
								Flow flow = this.flow;
								TraceRt.ViewEnter((183992705));
								((FlowOutput)(output)).Call((flow));
								TraceRt.ViewExit();
								break;
							}
							IL_01dc:
							num2 = 11;
							continue;
							IL_0291:
							num2 = 4;
							continue;
							IL_0368:
							num3 = num4;
							num2 = 6;
							continue;
							IL_02a2:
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

		public override void OnNodePreload(OpenPhoneUINode flowNode, List<string> lstRes)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!lstRes.Contains("VGameUI/Phone/Prefabs/PhonePanel.prefab"))
					{
						break;
					}
					return;
				case 0:
					lstRes.Add("VGameUI/Phone/Prefabs/PhonePanel.prefab");
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__1))]
		protected unsafe override ETTask ExecAsync(Flow flow, OpenPhoneUINode node)
		{
			<ExecAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(OpenPhoneUINodeHandler.<ExecAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
