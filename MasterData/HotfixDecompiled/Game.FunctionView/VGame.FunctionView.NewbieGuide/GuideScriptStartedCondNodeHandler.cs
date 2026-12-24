namespace VGame.FunctionView.NewbieGuide
{
	public class GuideScriptStartedCondNodeHandler : AGuideBoolCondNodeHandler<GuideScriptStartedCondNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EvaluateAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideScriptStartedCondNode node;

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
					int num2 = ((num == 0) ? 5 : 4);
					FlowOutput flowOutput2 = default;
					FlowOutput flowOutput5 = default;
					ETTask<bool> eTTask = default;
					object obj8 = default;
					object obj5 = default;
					bool flag = default;
					object obj2 = default;
					object obj4 = default;
					while (true)
					{
						object obj6;
						object obj7;
						string text2;
						FlowOutput flowOutput3;
						switch (num2)
						{
						case 3:
							flowOutput2 = flowOutput5;
							if (flowOutput2 != null)
							{
								num2 = 0;
								continue;
							}
							obj6 = null;
							goto IL_02dc;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b6;
						case 6:
							obj7 = obj8;
							text2 = "true";
							goto IL_0306;
						case 1:
						{
							FlowOutput flowOutput = flowOutput2;
							Flow flow = this.flow;
							TraceRt.ViewEnter((0x69AEA72F ^ 1951250307));
							((FlowOutput)(flowOutput)).Call((flow));
							TraceRt.ViewExit();
							break;
						}
						case 8:
							obj7 = obj8;
							text2 = "false";
							goto IL_0306;
						default:
							eTTask = ((ETTask<bool>)(GuideScriptStartedCondNodeHandler.IsScriptStartedAsync((GuideScriptStartedCondNode)(node)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_01b6;
						case 11:
							num2 = ((obj5 != null) ? 1 : 7);
							continue;
						case 7:
							if (!flag)
							{
								obj8 = "[新手引导] 条件节点分支({0})引脚未连接，视为执行失败停止图(success=false) 节点:{1}({2})";
								num2 = 8;
							}
							else
							{
								obj8 = "[新手引导] 条件节点分支({0})引脚未连接，视为执行失败停止图(success=false) 节点:{1}({2})";
								num2 = 6;
							}
							continue;
						case 12:
							flowOutput3 = node.FalseOutput;
							goto IL_02ce;
						case 15:
							Log.LogInfo((string)(ZString.Format((string)("[新手引导] 剧本是否已开过节点：求值返回时条件图已停止，丢弃结果 ScriptId:{0} result:{1}"), (node.ScriptId), ((flag ? ((byte)1) : ((byte)0))) != 0)));
							break;
						case 0:
						{
							FlowOutput flowOutput4 = flowOutput2;
							TraceRt.ViewEnter((37452656));
							obj6 = ((Port)(flowOutput4)).GetFirstOutputConnection();
							TraceRt.ViewExit();
							goto IL_02dc;
						}
						case 2:
							flowOutput3 = node.TrueOutput;
							goto IL_02ce;
						case 9:
							if (((Graph)(((Node)(node)).graph)).isRunning)
							{
								num2 = ((!flag) ? 12 : 2);
								continue;
							}
							goto IL_00bb;
						case 14:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							if (((Node)(node)).graph != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_00bb;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							{
								object obj = obj2;
								object obj3 = obj4;
								GuideScriptStartedCondNode guideScriptStartedCondNode = node;
								TraceRt.ViewEnter((536499145));
								string text = ((Node)(guideScriptStartedCondNode)).name;
								TraceRt.ViewExit();
								Log.LogInfo((string)(ZString.Format((string)(obj), (string)(obj3), (string)(text), (string)(node.GetType().Name))));
								Graph graph = ((Node)(node)).graph;
								int num3 = 0;
								TraceRt.ViewEnter((361984189));
								((Graph)(graph)).Stop((((byte)num3)) != 0);
								TraceRt.ViewExit();
								break;
							}
							IL_02dc:
							obj5 = obj6;
							num2 = 11;
							continue;
							IL_00bb:
							num2 = 15;
							continue;
							IL_02ce:
							flowOutput5 = flowOutput3;
							num2 = 3;
							continue;
							IL_0306:
							obj4 = text2;
							obj2 = obj7;
							num2 = 10;
							continue;
							IL_01b6:
							num2 = 14;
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
		private struct <IsScriptStartedAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GuideScriptStartedCondNode node;

			private Scene <clientScene>5__2;

			private ScenarioComponent <scenario>5__3;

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
					int num2 = ((num != 0) ? 6 : 1);
					ETTask<bool> eTTask = default;
					ref <IsScriptStartedAsync>d__2 reference = default;
					Scene scene2 = default;
					ICultivationScriptDetailData cultivationScriptDetailData = default;
					ref <IsScriptStartedAsync>d__2 reference2 = default;
					object obj = default;
					while (true)
					{
						ref <IsScriptStartedAsync>d__2 reference3;
						object obj2;
						switch (num2)
						{
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							Log.Error((string)(ZString.Format((string)("[新手引导] 剧本是否已开过节点：拉取剧本数据失败 ScriptId:{0}"), (node.ScriptId))));
							flag2 = (byte)(0) != 0;
							break;
						case 12:
							reference3 = ref reference;
							obj2 = ((Entity)(scene2)).ScenarioComp();
							goto IL_0458;
						case 16:
							reference3 = ref reference;
							obj2 = null;
							goto IL_0458;
						case 5:
							flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 10:
							cultivationScriptDetailData = ((ScenarioComponent)(<scenario>5__3)).GetScriptDetail((node.ScriptId));
							num2 = ((cultivationScriptDetailData != null) ? 7 : 11);
							continue;
						default:
							num2 = ((node.ScriptId <= ExprUtility.Multiply((-1691519837), (0))) ? 9 : 17);
							continue;
						case 3:
						{
							<clientScene>5__2 = ((Node)(node)).ClientScene();
							Scene scene = <clientScene>5__2;
							if (scene == null)
							{
								scene2 = scene;
								reference = ref this;
								num2 = 16;
							}
							else
							{
								scene2 = scene;
								reference = ref this;
								num2 = 12;
							}
							continue;
						}
						case 11:
							Log.Error((string)(ZString.Format((string)("[新手引导] 剧本是否已开过节点：服务端剧本数据中无此剧本 ScriptId:{0}"), (node.ScriptId))));
							flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 9:
							flag2 = (byte)(0) != 0;
							break;
						case 18:
							Log.Error((string)("[新手引导] 剧本是否已开过节点：ScenarioComponent 不存在"));
							flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 4:
							if (!((Entity)(<scenario>5__3)).IsDisposed)
							{
								num2 = 15;
								continue;
							}
							goto IL_014a;
						case 15:
							if (((Entity)(<clientScene>5__2)).IsDisposed)
							{
								goto IL_014a;
							}
							num2 = 10;
							continue;
						case 17:
							num2 = ((((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((node.ScriptId)) != null) ? 3 : 14);
							continue;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0156;
						case 19:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 4 : 2);
							continue;
						case 0:
							reference2.<scenario>5__3 = (ScenarioComponent)obj;
							num2 = ((<scenario>5__3 == null) ? 18 : 13);
							continue;
						case 14:
						{
							int scriptId = node.ScriptId;
							GuideScriptStartedCondNode guideScriptStartedCondNode = node;
							TraceRt.ViewEnter((192991094));
							string text = ((Node)(guideScriptStartedCondNode)).name;
							TraceRt.ViewExit();
							Log.Error((string)(ZString.Format((string)("[新手引导] 剧本是否已开过节点：剧本配置不存在 ScriptId:{0} 节点:{1}"), (scriptId), (string)(text))));
							flag2 = (byte)(0) != 0;
							break;
						}
						case 13:
							eTTask = ((ETTask<bool>)(((ScenarioComponent)(<scenario>5__3)).EnsureScriptDataAsync((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0156;
						case 7:
							{
								bool flag = ((ICultivationScriptDetailData)(cultivationScriptDetailData)).StartCount > ExprUtility.Multiply((-1691519837), (0));
								Log.Info((string)(ZString.Format((string)("[新手引导] 剧本是否已开过节点：ScriptId:{0} startCount:{1} started:{2}"), (node.ScriptId), (((ICultivationScriptDetailData)(cultivationScriptDetailData)).StartCount), ((flag ? ((byte)1) : ((byte)0))) != 0)));
								flag2 = flag;
								break;
							}
							IL_0156:
							num2 = 19;
							continue;
							IL_0458:
							obj = obj2;
							reference2 = ref reference3;
							num2 = 0;
							continue;
							IL_014a:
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
					<clientScene>5__2 = null;
					<scenario>5__3 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<clientScene>5__2 = null;
				<scenario>5__3 = null;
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

		protected override void Exec(Flow flow, GuideScriptStartedCondNode node)
		{
			((ETTask)(((GuideScriptStartedCondNodeHandler)(this)).EvaluateAsync((flow), (GuideScriptStartedCondNode)(node)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<EvaluateAsync>d__1))]
		private unsafe ETTask EvaluateAsync(Flow flow, GuideScriptStartedCondNode node)
		{
			<EvaluateAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideScriptStartedCondNodeHandler.<EvaluateAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<IsScriptStartedAsync>d__2))]
		private unsafe static ETTask<bool> IsScriptStartedAsync(GuideScriptStartedCondNode node)
		{
			<IsScriptStartedAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideScriptStartedCondNodeHandler.<IsScriptStartedAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
