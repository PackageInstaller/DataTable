namespace VGame.FunctionView
{
	public class PhoneScanObjectNodeHandler : AExecTriggerNodeHandler<PhoneScanObjectNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PhoneScanObjectNode node;

			public Flow flow;

			public PhoneScanObjectNodeHandler <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				PhoneScanObjectNodeHandler phoneScanObjectNodeHandler = <>4__this;
				try
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 3:
							Log.LogError((string)("[PhoneScanObjectNode] scanObjectList 为空，节点配置有问题，请检查该识物节点是否配置了识别物体"));
							goto IL_0043;
						case 2:
							if (node.scanObjectList != null)
							{
								num = 4;
								continue;
							}
							goto IL_00ab;
						default:
							if (!((FlowNode)(node)).isPreparing)
							{
								num = 2;
								continue;
							}
							break;
						case 4:
							if (node.scanObjectList.Count != 0)
							{
								goto IL_0043;
							}
							goto IL_00ab;
						case 1:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_CloseFullScreenBlockUI evt_CloseFullScreenBlockUI = new Evt_CloseFullScreenBlockUI((EUILayer)(0));
								TraceRt.ViewEnter((ExprUtility.Multiply((-1720635221), (455373400))));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseFullScreenBlockUI));
								TraceRt.ViewExit();
								node.cachedFlow = flow;
								Story story = ((Node)(node)).GraphAgent<Story>();
								((Story)(story)).isPhoneStory = (((byte)(1))) != 0;
								((Story)(story)).IsImmortalPhoneStory();
								StoryComponent storyComponent = ((Entity)(((Node)(node)).ClientScene())).GetComponent<StoryComponent>();
								TraceRt.ViewEnter((460560039));
								StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent)).GetOrAddComponent<StoryPhoneComponent>();
								TraceRt.ViewExit();
								((StoryPhoneComponent)(storyPhoneComponent)).CurrentPhoneNode = (Node)(node);
								((EventDispatcherComponent)(node.eventDispatcherComp)).RegisterEvent((Action<Evt_ScanObjectRecognized>)(new Action<Evt_ScanObjectRecognized>(node.OnScanObjectRecognized)), (((byte)(0))) != 0);
								((PhoneScanObjectNodeHandler)(phoneScanObjectNodeHandler)).SyncScanObjectsToView((PhoneScanObjectNode)(node));
								break;
							}
							IL_0043:
							num = 1;
							continue;
							IL_00ab:
							num = 3;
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

		protected override bool RegisterDefaultOutput => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected override void RegisterCustomPorts(PhoneScanObjectNode flowNode)
		{
			List<ScanObjectInfo> scanObjectList = default;
			int num2 = default;
						goto __obf_state_240_default;
			__obf_state_240_0:
				{
					List<FlowOutput> scanObjectFlows = flowNode.scanObjectFlows;
					string text = ZString.Format((string)("Obj_{0}"), (scanObjectList[num2].objectId));
					TraceRt.ViewEnter((69242685));
					FlowOutput item = ((FlowNode)(flowNode)).AddFlowOutput((string)(text), (string)(""));
					TraceRt.ViewExit();
					scanObjectFlows.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00b9;
				}
			__obf_state_240_3:
				num2 = 0;
				goto IL_00b9;
			__obf_state_240_2:
				if (num2 < scanObjectList.Count)
				{
					goto __obf_state_240_0;
				}
				return;
			__obf_state_240_default:
				{
					flowNode.scanObjectFlows = new List<FlowOutput>();
					scanObjectList = flowNode.scanObjectList;
					if (scanObjectList == null)
					{
						return;
					}
					goto __obf_state_240_3;
				}
			IL_00b9:
				goto __obf_state_240_2;


		}

		public override void OnGraphStarted(PhoneScanObjectNode flowNode)
		{
			flowNode.eventDispatcherComp = ((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>();
		}

		public override void OnGraphStoped(PhoneScanObjectNode flowNode)
		{
			((PhoneScanObjectNodeHandler)(this)).OnNodeFinish((PhoneScanObjectNode)(flowNode), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__5))]
		protected unsafe override ETTask ExecAsync(Flow flow, PhoneScanObjectNode node)
		{
			<ExecAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PhoneScanObjectNodeHandler.<ExecAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SyncScanObjectsToView(PhoneScanObjectNode node)
		{
			int num = 2;
			int num2 = default;
			List<ScanObjectInfo> scanObjectList = default;
			List<SyncScanObjectInfo> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 < scanObjectList.Count) ? 3 : 4);
					break;
				case 3:
					list.Add(new SyncScanObjectInfo
					{
						ObjectId = scanObjectList[num2].objectId,
						LongPressType = (int)scanObjectList[num2].longPressType,
						PhotoOrientation = (int)scanObjectList[num2].photoOrientation
					});
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00d2;
				case 0:
					list = new List<SyncScanObjectInfo>(scanObjectList.Count);
					num2 = 0;
					goto IL_00d2;
				default:
					scanObjectList = node.scanObjectList;
					if (scanObjectList == null)
					{
						return;
					}
					num = 0;
					break;
				case 4:
					{
						((EventDispatcherComponent)(node.eventDispatcherComp)).FireEvent((new Evt_SyncScanObject
						{
							ScanObjects = list,
							LeftMax = node.leftMax,
							RightMax = node.rightMax,
							TextureName = node.scanTextureName
						}));
						return;
					}
					IL_00d2:
					num = 1;
					break;
				}
			}
		}

		private void OnNodeFinish(PhoneScanObjectNode node, bool stopped = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (node.eventDispatcherComp != null)
					{
						break;
					}
					return;
				case 0:
					((EventDispatcherComponent)(node.eventDispatcherComp)).UnRegisterEvent((Action<Evt_ScanObjectRecognized>)(new Action<Evt_ScanObjectRecognized>(node.OnScanObjectRecognized)));
					return;
				}
				num = 0;
			}
		}

		public static void CallScanObjectOutput(PhoneScanObjectNode node, int objectId)
		{
			int num = 3;
			int num2 = default;
			List<ScanObjectInfo> scanObjectList = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					FlowOutput flowOutput = node.scanObjectFlows[num2];
					Flow cachedFlow = node.cachedFlow;
					TraceRt.ViewEnter((278871579));
					((FlowOutput)(flowOutput)).Call((cachedFlow));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					if (node.scanObjectFlows == null)
					{
						return;
					}
					num = 7;
					break;
				case 8:
					num2 += 1;
					goto IL_011f;
				case 4:
					num = ((scanObjectList[num2].objectId == objectId) ? 2 : 8);
					break;
				case 7:
					if (num2 >= node.scanObjectFlows.Count)
					{
						return;
					}
					num = 5;
					break;
				case 9:
					PhoneScanObjectNodeHandler.NotifyScanRecognizeFailed((PhoneScanObjectNode)(node));
					return;
				case 6:
					num2 = 0;
					goto IL_011f;
				case 0:
					num = ((num2 >= scanObjectList.Count) ? 1 : 4);
					break;
				default:
					scanObjectList = node.scanObjectList;
					num = ((scanObjectList != null) ? 6 : 9);
					break;
				case 1:
					{
						PhoneScanObjectNodeHandler.NotifyScanRecognizeFailed((PhoneScanObjectNode)(node));
						return;
					}
					IL_011f:
					num = 0;
					break;
				}
			}
		}

		private static void NotifyScanRecognizeFailed(PhoneScanObjectNode node)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (node.eventDispatcherComp != null)
					{
						break;
					}
					return;
				case 0:
					((EventDispatcherComponent)(node.eventDispatcherComp)).FireEvent((default));
					return;
				}
				num = 0;
			}
		}
	}
}
