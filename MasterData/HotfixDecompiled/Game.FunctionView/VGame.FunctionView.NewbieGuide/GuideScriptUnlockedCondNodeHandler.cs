namespace VGame.FunctionView.NewbieGuide
{
	public class GuideScriptUnlockedCondNodeHandler : AGuideBoolCondNodeHandler<GuideScriptUnlockedCondNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EvaluateAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideScriptUnlockedCondNode node;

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
					int num2 = ((num != 0) ? 8 : 7);
					object obj2 = default;
					object obj5 = default;
					object obj4 = default;
					Graph graph2 = default;
					object obj6 = default;
					bool flag = default;
					ETTask<bool> eTTask = default;
					FlowOutput flowOutput2 = default;
					FlowOutput flowOutput3 = default;
					while (true)
					{
						object obj;
						string text;
						FlowOutput flowOutput5;
						object obj3;
						switch (num2)
						{
						case 1:
							obj = obj2;
							text = "false";
							goto IL_0335;
						case 13:
						{
							object obj7 = obj5;
							object obj8 = obj4;
							GuideScriptUnlockedCondNode guideScriptUnlockedCondNode = node;
							TraceRt.ViewEnter((133231687));
							string text2 = ((Node)(guideScriptUnlockedCondNode)).name;
							TraceRt.ViewExit();
							Log.LogInfo((string)(ZString.Format((string)(obj7), (string)(obj8), (string)(text2), (string)(node.GetType().Name))));
							Graph graph3 = ((Node)(node)).graph;
							if (graph3 == null)
							{
								graph2 = graph3;
								num2 = 15;
							}
							else
							{
								graph2 = graph3;
								num2 = 11;
							}
							continue;
						}
						case 15:
							break;
						case 9:
							flowOutput5 = node.FalseOutput;
							goto IL_02fd;
						case 3:
							flowOutput5 = node.TrueOutput;
							goto IL_02fd;
						case 12:
							obj = obj2;
							text = "true";
							goto IL_0335;
						case 5:
							num2 = ((obj6 != null) ? 10 : 6);
							continue;
						case 0:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							num2 = ((!flag) ? 9 : 3);
							continue;
						case 11:
						{
							Graph graph = graph2;
							int num3 = 0;
							TraceRt.ViewEnter((227499775));
							((Graph)(graph)).Stop((((byte)num3)) != 0);
							TraceRt.ViewExit();
							break;
						}
						case 14:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							if (!flag)
							{
								obj2 = "[新手引导] 条件节点分支({0})引脚未连接，视为执行失败停止图(success=false) 节点:{1}({2})";
								num2 = 1;
							}
							else
							{
								obj2 = "[新手引导] 条件节点分支({0})引脚未连接，视为执行失败停止图(success=false) 节点:{1}({2})";
								num2 = 12;
							}
							continue;
						case 4:
						{
							FlowOutput flowOutput4 = flowOutput2;
							TraceRt.ViewEnter((326948443));
							obj3 = ((Port)(flowOutput4)).GetFirstOutputConnection();
							TraceRt.ViewExit();
							goto IL_030b;
						}
						case 2:
							flowOutput2 = flowOutput3;
							if (flowOutput2 == null)
							{
								obj3 = null;
								goto IL_030b;
							}
							num2 = 4;
							continue;
						case 7:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015b;
						default:
							eTTask = ((ETTask<bool>)(GuideScriptUnlockedCondNodeHandler.IsScriptUnlockedAsync((GuideScriptUnlockedCondNode)(node)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_015b;
						case 10:
							{
								FlowOutput flowOutput = flowOutput2;
								Flow flow = this.flow;
								TraceRt.ViewEnter((129492693));
								((FlowOutput)(flowOutput)).Call((flow));
								TraceRt.ViewExit();
								break;
							}
							IL_015b:
							num2 = 0;
							continue;
							IL_0335:
							obj4 = text;
							obj5 = obj;
							num2 = 13;
							continue;
							IL_030b:
							obj6 = obj3;
							num2 = 5;
							continue;
							IL_02fd:
							flowOutput3 = flowOutput5;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <IsScriptUnlockedAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GuideScriptUnlockedCondNode node;

			private ScenarioComponent <scenario>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag2;
				try
				{
					int num2 = ((num != 0) ? 14 : 3);
					ETTask<bool> eTTask = default;
					ICultivationScriptDetailData cultivationScriptDetailData2 = default;
					ICultivationScriptDetailData cultivationScriptDetailData = default;
					ref <IsScriptUnlockedAsync>d__2 reference3 = default;
					object obj2 = default;
					Scene scene = default;
					ref <IsScriptUnlockedAsync>d__2 reference2 = default;
					while (true)
					{
						object obj3;
						ref <IsScriptUnlockedAsync>d__2 reference;
						object obj;
						switch (num2)
						{
						case 15:
						{
							int scriptId = node.ScriptId;
							GuideScriptUnlockedCondNode guideScriptUnlockedCondNode = node;
							TraceRt.ViewEnter((335172347));
							string text = ((Node)(guideScriptUnlockedCondNode)).name;
							TraceRt.ViewExit();
							Log.Error((string)(ZString.Format((string)("[新手引导] 剧本是否已解锁节点：剧本配置不存在 ScriptId:{0} 节点:{1}"), (scriptId), (string)(text))));
							flag2 = (byte)(0) != 0;
							break;
						}
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							obj3 = ((ScenarioComponent)(<scenario>5__2)).GetScriptDetail((node.ScriptId));
							if (obj3 == null)
							{
								cultivationScriptDetailData2 = (ICultivationScriptDetailData)obj3;
								num2 = 2;
								continue;
							}
							goto IL_03c4;
						case 12:
							eTTask = ((ETTask<bool>)(((ScenarioComponent)(<scenario>5__2)).EnsureScriptDataAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0238;
						case 16:
							Log.Error((string)(ZString.Format((string)("[新手引导] 剧本是否已解锁节点：服务端剧本数据中无此剧本 ScriptId:{0}"), (node.ScriptId))));
							flag2 = (byte)(0) != 0;
							break;
						case 13:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 6);
							continue;
						case 2:
							obj3 = ((ScenarioComponent)(<scenario>5__2)).GetGrandSlamScript((node.ScriptId));
							goto IL_03c4;
						case 4:
							Log.Error((string)("[新手引导] 剧本是否已解锁节点：ScenarioComponent 不存在"));
							flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						default:
							num2 = ((((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((node.ScriptId)) == null) ? 15 : 8);
							continue;
						case 0:
							cultivationScriptDetailData = cultivationScriptDetailData2;
							num2 = ((cultivationScriptDetailData == null) ? 16 : 11);
							continue;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0238;
						case 6:
							Log.Error((string)(ZString.Format((string)("[新手引导] 剧本是否已解锁节点：拉取剧本数据失败 ScriptId:{0}"), (node.ScriptId))));
							flag2 = (byte)(0) != 0;
							break;
						case 9:
							reference3.<scenario>5__2 = (ScenarioComponent)obj2;
							num2 = ((<scenario>5__2 != null) ? 12 : 4);
							continue;
						case 8:
						{
							Scene scene2 = ((Node)(node)).ClientScene();
							if (scene2 == null)
							{
								scene = scene2;
								reference2 = ref this;
								num2 = 10;
							}
							else
							{
								scene = scene2;
								reference2 = ref this;
								num2 = 5;
							}
							continue;
						}
						case 5:
							reference = ref reference2;
							obj = ((Entity)(scene)).ScenarioComp();
							goto IL_03a6;
						case 10:
							reference = ref reference2;
							obj = null;
							goto IL_03a6;
						case 11:
							{
								bool flag = (uint)((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus > (uint)(0);
								Log.Info((string)(ZString.Format((string)("[新手引导] 剧本是否已解锁节点：ScriptId:{0} status:{1} unlocked:{2}"), (node.ScriptId), (EnumCultivateScriptStatus)((int)((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus), ((flag ? ((byte)1) : ((byte)0))) != 0)));
								flag2 = flag;
								break;
							}
							IL_03a6:
							obj2 = obj;
							reference3 = ref reference;
							num2 = 9;
							continue;
							IL_03c4:
							cultivationScriptDetailData2 = (ICultivationScriptDetailData)obj3;
							num2 = 0;
							continue;
							IL_0238:
							num2 = 13;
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
					<scenario>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scenario>5__2 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag2 ? ((byte)1) : ((byte)0))) != 0);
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

		protected override void Exec(Flow flow, GuideScriptUnlockedCondNode node)
		{
			((ETTask)(((GuideScriptUnlockedCondNodeHandler)(this)).EvaluateAsync((flow), (GuideScriptUnlockedCondNode)(node)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<EvaluateAsync>d__1))]
		private unsafe ETTask EvaluateAsync(Flow flow, GuideScriptUnlockedCondNode node)
		{
			<EvaluateAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideScriptUnlockedCondNodeHandler.<EvaluateAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<IsScriptUnlockedAsync>d__2))]
		private unsafe static ETTask<bool> IsScriptUnlockedAsync(GuideScriptUnlockedCondNode node)
		{
			<IsScriptUnlockedAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideScriptUnlockedCondNodeHandler.<IsScriptUnlockedAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
