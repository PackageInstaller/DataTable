namespace Game.Base.UniScript.FlowCanvas
{
	public class FlowOutput : Port
	{
		[CompilerGenerated]
		private FlowHandler m_pointer;

		public override Type type => typeof(Flow);

		public event FlowHandler pointer
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				FlowHandler flowHandler = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						FlowHandler flowHandler2 = flowHandler;
						FlowHandler value2 = (FlowHandler)Delegate.Combine(flowHandler2, value);
						flowHandler = Interlocked.CompareExchange(ref this.m_pointer, value2, flowHandler2);
						if ((object)flowHandler == flowHandler2)
						{
							return;
						}
						break;
					}
					default:
						flowHandler = this.m_pointer;
						break;
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				FlowHandler flowHandler2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						flowHandler2 = this.m_pointer;
						break;
					case 0:
					{
						FlowHandler flowHandler = flowHandler2;
						FlowHandler value2 = (FlowHandler)Delegate.Remove(flowHandler, value);
						flowHandler2 = Interlocked.CompareExchange(ref this.m_pointer, value2, flowHandler);
						if ((object)flowHandler2 == flowHandler)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		public FlowOutput(FlowNode parent, string name, string ID)
			: base(parent, name, ID)
		{
		}

		private void ResetOutput()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0045;
			IL_0045:
			num = 2;
			goto IL_000c;
			IL_000c:
			BinderConnection binderConnection2 = default;
			FlowNode flowNode = default;
			Connection current = default;
			FlowOutput flowOutput = default;
			BinderConnection binderConnection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					binderConnection2 = ((Port)(this)).GetFirstOutputConnection();
					if (binderConnection2 != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					flowNode = (FlowNode)((Connection)(binderConnection2)).targetNode;
					if (flowNode != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					List<Connection>.Enumerator enumerator = ((Node)(flowNode)).outConnections.GetEnumerator();
					try
					{
						while (true)
						{
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 4:
									if (((Connection)(current)).status != (Status)3)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									((Connection)(current)).status = (Status)(3);
									((FlowOutput)(flowOutput)).ResetOutput();
									break;
								case 1:
									flowOutput = ((BinderConnection)(binderConnection)).sourcePort as FlowOutput;
									if (flowOutput != null)
									{
										num = 4;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									binderConnection = current as BinderConnection;
									if (binderConnection != null)
									{
										num = 1;
										continue;
									}
									break;
								case 3:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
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
				break;
			}
			TraceRt.E0((476961912));
			goto IL_0045;
		}

		public unsafe void Call(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0054;
			IL_0054:
			num = 1;
			goto IL_0009;
			IL_0009:
			BinderConnection binderConnection2 = default;
			Connection current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((FlowNode)(((Port)(this)).parent)).isPreparing)
					{
						goto IL_0066;
					}
					return;
				case 1:
					if (this.m_pointer != null)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					if (!((Graph)(((Node)(((Port)(this)).parent)).graph)).isRunning)
					{
						num = 3;
						continue;
					}
					goto IL_0066;
				case 0:
					{
						int num2 = ((Flow*)((nint)(&f)))->ticks;
						((Flow*)((nint)(&f)))->ticks = (ExprUtility.Add((num2), (1)));
						BinderConnection binderConnection = ((Port)(this)).GetFirstOutputConnection();
						FlowNode flowNode = (FlowNode)((Connection)(binderConnection)).targetNode;
						FlowNode flowNode2 = (FlowNode)((Connection)(binderConnection)).sourceNode;
						((FlowOutput)(this)).OnFlowNodeEnter((FlowNode)(flowNode2), (FlowNode)(flowNode));
						List<Connection>.Enumerator enumerator = ((Node)(flowNode)).outConnections.GetEnumerator();
						try
						{
							while (true)
							{
								IL_016c:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (((BinderConnection)(binderConnection2)).sourcePort is FlowOutput)
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										binderConnection2 = current as BinderConnection;
										if (binderConnection2 != null)
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										((Connection)(current)).status = (Status)(3);
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_013e;
									}
									goto IL_016c;
									continue;
									end_IL_013e:
									break;
								}
								break;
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
						num = 3;
												goto __obf_state_73_1;
						__obf_state_73_4:
							Graph.HitBreakpoint((flowNode));
							goto IL_021c;
						__obf_state_73_2:
							if (((Node)(flowNode)).isBreakpoint)
							{
								goto __obf_state_73_4;
							}
							goto IL_021c;
						__obf_state_73_0:
							Graph.HitBreakpoint((flowNode2));
							goto IL_024a;
						__obf_state_73_1:
							((Flow*)((nint)(&f)))->node = (Node)(flowNode);
							this.m_pointer(f);
							return;
						__obf_state_73_default:
							{
								((Connection)(binderConnection)).status = (Status)(2);
								if (((Node)(flowNode2)).isBreakpoint)
								{
									goto __obf_state_73_0;
								}
								goto IL_024a;
							}
						IL_024a:
							goto __obf_state_73_2;
						IL_021c:
							goto __obf_state_73_1;


					}
					IL_0066:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((4471284));
			goto IL_0054;
		}

		private void OnFlowNodeEnter(FlowNode sourceNode, FlowNode targetNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0091;
			IL_0091:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					((Graph)(((Node)(targetNode)).rootGraph)).SendEvent((GraphEventDef)(1), (FlowNode)(targetNode));
					return;
				case 6:
					((Graph)(((Node)(targetNode)).rootGraph)).SendEvent((GraphEventDef)(2), (FlowNode)(targetNode));
					num = ((((Node)(sourceNode)).CmdNodeCountCache == 0) ? 0 : 5);
					continue;
				case 1:
					if (((Node)(targetNode)).CmdNodeCountCache == 0)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					if (!((FlowNode)(((Port)(this)).parent)).isPreparing)
					{
						num = 6;
						continue;
					}
					return;
				case 5:
					if (((Node)(sourceNode)).CmdNodeCountCache > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					((Graph)(((Node)(targetNode)).rootGraph)).SendEvent((GraphEventDef)(1), (FlowNode)(targetNode));
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((2063086345), (-606685225))));
			goto IL_0091;
		}

		public void BindTo(FlowInput target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_006a;
			IL_006a:
			num = 1;
			goto IL_0008;
			IL_0008:
			FlowHandler flowHandler = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				FlowOutput flowOutput2;
				FlowHandler flowHandler2;
				switch (num)
				{
				case 1:
					flowOutput2 = this;
					flowHandler2 = ((FlowInput)(target)).pointer;
					if (TraceRt.On)
					{
						flowHandler = flowHandler2;
						flowOutput = flowOutput2;
						num = 2;
						continue;
					}
					goto IL_0090;
				case 2:
					flowOutput2 = flowOutput;
					flowHandler2 = flowHandler;
					TraceRt.WO((flowHandler2), (ExprUtility.Add((764204848), (-427266777))));
					goto IL_0090;
				case 3:
					{
						flowOutput.m_pointer = flowHandler;
						return;
					}
					IL_0090:
					flowHandler = flowHandler2;
					flowOutput = flowOutput2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((410089400));
			goto IL_006a;
		}

		public void Append(FlowHandler callback)
		{
			((FlowOutput)(this)).pointer += (FlowHandler)(callback);
		}

		public void UnBind()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0057;
			IL_0057:
			num = 0;
			goto IL_0008;
			IL_0008:
			FlowOutput flowOutput = default;
			object obj = default;
			while (true)
			{
				FlowOutput flowOutput2;
				object obj2;
				switch (num)
				{
				case 1:
					flowOutput2 = flowOutput;
					obj2 = obj;
					TraceRt.WO((obj2), (0x42DD821D ^ 1356133335));
					goto IL_007a;
				case 0:
					flowOutput2 = this;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						flowOutput = flowOutput2;
						num = 1;
						continue;
					}
					goto IL_007a;
				case 2:
					{
						flowOutput.m_pointer = (FlowHandler)obj;
						return;
					}
					IL_007a:
					obj = obj2;
					flowOutput = flowOutput2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((396207760));
			goto IL_0057;
		}
	}
}
