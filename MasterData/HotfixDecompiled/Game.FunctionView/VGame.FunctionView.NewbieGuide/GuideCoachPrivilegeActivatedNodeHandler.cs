namespace VGame.FunctionView.NewbieGuide
{
	public class GuideCoachPrivilegeActivatedNodeHandler : AGuideFlowNodeHandler<GuideCoachPrivilegeActivatedNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideCoachPrivilegeActivatedNode node;

			public GuideCoachPrivilegeActivatedNodeHandler <>4__this;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideCoachPrivilegeActivatedNodeHandler guideCoachPrivilegeActivatedNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 3);
					ETTask eTTask = default;
					GuideCoachPrivilegeActivatedNodeHandler guideCoachPrivilegeActivatedNodeHandler4 = default;
					Flow flow4 = default;
					GuideCoachPrivilegeActivatedNode guideCoachPrivilegeActivatedNode4 = default;
					FlowOutput flowOutput2 = default;
					GuideCoachPrivilegeActivatedNodeHandler guideCoachPrivilegeActivatedNodeHandler2 = default;
					Flow flow2 = default;
					GuideCoachPrivilegeActivatedNode guideCoachPrivilegeActivatedNode2 = default;
					while (true)
					{
						GuideCoachPrivilegeActivatedNodeHandler guideCoachPrivilegeActivatedNodeHandler3;
						Flow flow3;
						GuideCoachPrivilegeActivatedNode guideCoachPrivilegeActivatedNode3;
						FlowOutput flowOutput;
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0133;
						case 1:
							((AGuideFlowNodeHandler<GuideCoachPrivilegeActivatedNode>)(guideCoachPrivilegeActivatedNodeHandler4)).CallPort((flow4), (GuideCoachPrivilegeActivatedNode)(guideCoachPrivilegeActivatedNode4), (FlowOutput)(flowOutput2));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0133;
						case 4:
							guideCoachPrivilegeActivatedNodeHandler3 = guideCoachPrivilegeActivatedNodeHandler2;
							flow3 = flow2;
							guideCoachPrivilegeActivatedNode3 = guideCoachPrivilegeActivatedNode2;
							flowOutput = node.FalseOutput;
							goto IL_0191;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							guideCoachPrivilegeActivatedNodeHandler3 = guideCoachPrivilegeActivatedNodeHandler2;
							flow3 = flow2;
							guideCoachPrivilegeActivatedNode3 = guideCoachPrivilegeActivatedNode2;
							flowOutput = node.TrueOutput;
							goto IL_0191;
						default:
						{
							bool flag = GuideCoachPrivilegeActivatedNodeHandler.Evaluate((GuideCoachPrivilegeActivatedNode)(node));
							Flow flow = this.flow;
							GuideCoachPrivilegeActivatedNode guideCoachPrivilegeActivatedNode = node;
							if (!flag)
							{
								guideCoachPrivilegeActivatedNode2 = guideCoachPrivilegeActivatedNode;
								flow2 = flow;
								guideCoachPrivilegeActivatedNodeHandler2 = guideCoachPrivilegeActivatedNodeHandler;
								num2 = 4;
							}
							else
							{
								guideCoachPrivilegeActivatedNode2 = guideCoachPrivilegeActivatedNode;
								flow2 = flow;
								guideCoachPrivilegeActivatedNodeHandler2 = guideCoachPrivilegeActivatedNodeHandler;
								num2 = 2;
							}
							continue;
						}
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0133:
							num2 = 6;
							continue;
							IL_0191:
							flowOutput2 = flowOutput;
							guideCoachPrivilegeActivatedNode4 = guideCoachPrivilegeActivatedNode3;
							flow4 = flow3;
							guideCoachPrivilegeActivatedNodeHandler4 = guideCoachPrivilegeActivatedNodeHandler3;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		protected override bool RegisterFailureOutput => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected override void RegisterCustomPorts(GuideCoachPrivilegeActivatedNode node)
		{
			TraceRt.ViewEnter((106448024));
			FlowOutput trueOutput = ((FlowNode)(node)).AddFlowOutput((string)("true"), (string)(""));
			TraceRt.ViewExit();
			node.TrueOutput = trueOutput;
			TraceRt.ViewEnter((450145914));
			FlowOutput falseOutput = ((FlowNode)(node)).AddFlowOutput((string)("false"), (string)(""));
			TraceRt.ViewExit();
			node.FalseOutput = falseOutput;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__5))]
		protected unsafe override ETTask ExecAsync(Flow flow, GuideCoachPrivilegeActivatedNode node)
		{
			<ExecAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideCoachPrivilegeActivatedNodeHandler.<ExecAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool Evaluate(GuideCoachPrivilegeActivatedNode node)
		{
			int num = 1;
			int num2 = default;
			Scene scene = default;
			CoachComponent coachComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = GuideCoachPrivilegeActivatedNodeHandler.ResolvePrivilegeId((node.PrivilegeId));
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 6 : 3);
					break;
				case 5:
					Log.Error((string)("[新手引导] GuideCoachPrivilegeActivatedNodeHandler: CoachComponent 不存在"));
					return (byte)(0) != 0;
				case 6:
					Log.Error((string)("[新手引导] GuideCoachPrivilegeActivatedNodeHandler: 未能确定要判断的教练特权(TbCoachPrivilege 为空?)"));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					Log.Error((string)("[新手引导] GuideCoachPrivilegeActivatedNodeHandler: ClientScene 不存在"));
					return (byte)(0) != 0;
				default:
					scene = ((Node)(node)).ClientScene();
					num = ((scene == null) ? 4 : 2);
					break;
				case 3:
					coachComponent = ((Entity)(scene)).CoachComp();
					num = ((coachComponent != null) ? 0 : 5);
					break;
				case 0:
				{
					bool result = (byte)(0) != 0;
					using (IEnumerator<ActivatePrivilegeInfo> enumerator = ((CoachComponent)(coachComponent)).EnumerateActivePrivileges().GetEnumerator())
					{
						while (true)
						{
							IL_01af:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0153;
								case 2:
									result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									goto end_IL_0153;
								}
								if (enumerator.Current.PrivilegeID == num2)
								{
									num = 2;
									continue;
								}
								goto IL_01af;
								continue;
								end_IL_0153:
								break;
							}
							break;
						}
					}
					return result;
				}
				}
			}
		}

		private static int ResolvePrivilegeId(int configuredId)
		{
			int num = 4;
			TbCoachPrivilege tbCoachPrivilege2 = default;
			Tables tables2 = default;
			List<CCoachPrivilege> list = default;
			object obj2 = default;
			int num5 = default;
			CCoachPrivilege current = default;
			int num10 = default;
			int num11 = default;
			int num7 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					return 0;
				case 1:
					obj = ((TbCoachPrivilege)(tbCoachPrivilege2)).DataList;
					goto IL_0110;
				default:
					if (configuredId <= 0)
					{
						num = 3;
						break;
					}
					return configuredId;
				case 8:
					obj = null;
					goto IL_0110;
				case 2:
					obj = null;
					goto IL_0110;
				case 7:
				{
					TbCoachPrivilege tbCoachPrivilege = ((Tables)(tables2)).TbCoachPrivilege;
					if (tbCoachPrivilege == null)
					{
						tbCoachPrivilege2 = tbCoachPrivilege;
						num = 2;
					}
					else
					{
						tbCoachPrivilege2 = tbCoachPrivilege;
						num = 1;
					}
					break;
				}
				case 5:
					list = (List<CCoachPrivilege>)obj2;
					if (list != null)
					{
						num = 0;
						break;
					}
					goto IL_0082;
				case 3:
				{
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 8;
					}
					else
					{
						tables2 = tables;
						num = 7;
					}
					break;
				}
				case 0:
					if (list.Count != 0)
					{
						num = 9;
						break;
					}
					goto IL_0082;
				case 9:
					{
						int num2 = 0;
						int num3 = 2147483647;
						List<CCoachPrivilege>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									int num4;
									int num6;
									switch (num)
									{
									case 2:
										num4 = num5;
										num6 = 1;
										goto IL_0295;
									case 1:
										num3 = ((CCoachPrivilege)(current)).UnlockCoachLevel;
										num2 = ((CCoachPrivilege)(current)).ID;
										break;
									case 6:
									{
										int num9 = num10;
										bool flag2 = (byte)num11 != 0;
										if (num9 != 0 || flag2)
										{
											num = 1;
											continue;
										}
										break;
									}
									case 5:
									{
										bool flag = ((CCoachPrivilege)(current)).UnlockCoachLevel < num3;
										if (((CCoachPrivilege)(current)).UnlockCoachLevel == num3)
										{
											num7 = (flag ? 1 : 0);
											num = 8;
										}
										else
										{
											num7 = (flag ? 1 : 0);
											num = 3;
										}
										continue;
									}
									case 8:
									{
										int num8 = num7;
										if (num2 > 0)
										{
											num5 = num8;
											num = 4;
										}
										else
										{
											num5 = num8;
											num = 2;
										}
										continue;
									}
									case 3:
										num4 = num7;
										num6 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_0295;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 5;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 7;
											continue;
										}
										return num2;
									case 4:
										{
											num4 = num5;
											num6 = ((((CCoachPrivilege)(current)).ID < num2) ? 1 : 0);
											goto IL_0295;
										}
										IL_0295:
										num11 = num6;
										num10 = num4;
										num = 6;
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
					IL_0110:
					obj2 = obj;
					num = 5;
					break;
					IL_0082:
					num = 6;
					break;
				}
			}
		}
	}
}
