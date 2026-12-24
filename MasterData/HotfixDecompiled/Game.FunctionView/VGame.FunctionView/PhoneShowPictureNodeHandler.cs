namespace VGame.FunctionView
{
	public class PhoneShowPictureNodeHandler : AExecTriggerNodeHandler<PhoneShowPictureNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PhoneShowPictureNode node;

			public Flow flow;

			private unsafe void MoveNext()
			{
				try
				{
					int num = 4;
					StoryComponent storyComponent = default;
					Story story = default;
					PhoneShowPictureNode phoneShowPictureNode = default;
					EventDispatcherComponent eventDispatcherComponent = default;
					while (true)
					{
						switch (num)
						{
						case 1:
							storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
							story = ((Node)(((Flow*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref flow)))->node)).GraphAgent<Story>();
							if (storyComponent != null && story != null)
							{
								num = 2;
								continue;
							}
							goto IL_0143;
						case 2:
							((StoryComponent)(storyComponent)).SetPhoneStoryStatus((((Story)(story)).StoryId), (EPhoneStoryStatus)(3));
							goto IL_0143;
						case 6:
							num = 1;
							continue;
						case 3:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((208585949));
							ETTask eTTask = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(clientScene2), (default));
							TraceRt.ViewExit();
							((ETTask)(eTTask)).Coroutine();
							phoneShowPictureNode = node;
							if (phoneShowPictureNode.eventDispatcherComp == null)
							{
								num = 8;
								continue;
							}
							goto IL_01bc;
						}
						case 5:
							((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_ShowPhonePicture
							{
								PicturePath = node.picturePath
							}));
							goto case 6;
						case 8:
							phoneShowPictureNode.eventDispatcherComp = ((Entity)(((Node)(node)).ClientScene())).GetComponent<EventDispatcherComponent>();
							goto IL_01bc;
						default:
							if (((FlowNode)(node)).isPreparing)
							{
								break;
							}
							num = 3;
							continue;
						case 0:
						{
							EventDispatcherComponent eventDispatcherComp = node.eventDispatcherComp;
							if (eventDispatcherComp == null)
							{
								eventDispatcherComponent = eventDispatcherComp;
								num = 6;
							}
							else
							{
								eventDispatcherComponent = eventDispatcherComp;
								num = 5;
							}
							continue;
						}
						case 7:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								TraceRt.ViewEnter((0x47CDB501 ^ 1362117679));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
								TraceRt.ViewExit();
								break;
							}
							IL_0143:
							num = 7;
							continue;
							IL_01bc:
							num = 0;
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

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		public override void OnGraphStarted(PhoneShowPictureNode flowNode)
		{
			flowNode.eventDispatcherComp = ((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>();
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, PhoneShowPictureNode node)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PhoneShowPictureNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
