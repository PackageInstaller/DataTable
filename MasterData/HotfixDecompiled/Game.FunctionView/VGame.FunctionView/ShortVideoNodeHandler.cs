namespace VGame.FunctionView
{
	public class ShortVideoNodeHandler : AExecTriggerNodeHandler<ShortVideoNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ShortVideoNode node;

			public ShortVideoNodeHandler <>4__this;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ShortVideoNodeHandler shortVideoNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (!((FlowNode)(node)).isPreparing)
							{
								num2 = 4;
								continue;
							}
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0066;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
						{
							shortVideoNodeHandler.cachedNode = node;
							shortVideoNodeHandler.cachedNode.cachedFlow = flow;
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_OnUIClose>)(new Action<Evt_OnUIClose>(shortVideoNodeHandler.OnCallBack)), (((byte)(0))) != 0);
							((ShortVideoNode)(shortVideoNodeHandler.cachedNode)).ApplyPreloadedAssets();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<List<ShortVideoData>> evt_ShowUIPanel = new Evt_ShowUIPanel<List<ShortVideoData>>
							{
								PanelName = "ShortVideoPanel",
								p1 = shortVideoNodeHandler.cachedNode.ShortVideoList
							};
							TraceRt.ViewEnter((ExprUtility.Add((-1545288401), (1751890301))));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0066;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0066:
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

		private ShortVideoNode cachedNode;

		public override void OnNodePreload(ShortVideoNode flowNode, List<string> lstRes)
		{
			int num = 0;
			ShortVideoData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					((ATriggerNodeHandler<ShortVideoNode>)(this)).OnNodePreload((ShortVideoNode)(flowNode), (List<string>)(lstRes));
					if (flowNode.ShortVideoList == null)
					{
						return;
					}
					break;
				case 1:
				{
					List<ShortVideoData>.Enumerator enumerator = flowNode.ShortVideoList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 6;
										continue;
									}
									break;
								case 2:
									if (!lstRes.Contains(current.Video))
									{
										num = 3;
										continue;
									}
									goto IL_009d;
								case 3:
									lstRes.Add(current.Video);
									goto IL_009d;
								case 6:
									if (current.videoSource == VideoSource.VideoClip)
									{
										num = 5;
										continue;
									}
									goto IL_009d;
								case 5:
									if (!string.IsNullOrEmpty(current.Video))
									{
										num = 2;
										continue;
									}
									goto IL_009d;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								case 4:
									{
										DialogueUtil.AddSpritePreloadResource((List<string>)(lstRes), (string)(current.Image));
										break;
									}
									IL_009d:
									num = 4;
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

		[AsyncStateMachine(typeof(<ExecAsync>d__2))]
		protected unsafe override ETTask ExecAsync(Flow flow, ShortVideoNode node)
		{
			<ExecAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShortVideoNodeHandler.<ExecAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCallBack(Evt_OnUIClose evt)
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					break;
				}
				case 4:
					num = 2;
					break;
				default:
					if (!(evt.PanelName != "ShortVideoPanel"))
					{
						num = 1;
						break;
					}
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnUIClose>)(new Action<Evt_OnUIClose>(OnCallBack)));
					goto case 4;
				case 2:
				{
					FlowOutput output = cachedNode.output;
					Flow cachedFlow = cachedNode.cachedFlow;
					TraceRt.ViewEnter((9478515));
					((FlowOutput)(output)).Call((cachedFlow));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}
	}
}
