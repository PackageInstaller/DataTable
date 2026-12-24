namespace VGame.FunctionView
{
	public static class StorySkipSimulator
	{
		public unsafe static void SimulateAndRecordSkipPath(this Story story, TriggerNode startNode)
		{
			int num = ((story == null || startNode == null) ? 37 : 33);
			object obj26 = default;
			int num36 = default;
			int num35 = default;
			int num28 = default;
			FlowNode flowNode = default;
			INodeIndex nodeIndex4 = default;
			int num30 = default;
			int num31 = default;
			object obj24 = default;
			object obj3 = default;
			object obj5 = default;
			INodeIndex nodeIndex = default;
			object obj15 = default;
			int num20 = default;
			int num22 = default;
			int num24 = default;
			int num2 = default;
			int num46 = default;
			object obj = default;
			int num6 = default;
			int num5 = default;
			int num41 = default;
			int num42 = default;
			int num43 = default;
			Dictionary<int, List<int>> dictionary = default;
			List<int> value = default;
			Dictionary<int, FlowNode> dictionary2 = default;
			Graph graph = default;
			HashSet<int> hashSet = default;
			object obj28 = default;
			int num50 = default;
			int num49 = default;
			int num48 = default;
			object obj9 = default;
			INodeIndex nodeIndex3 = default;
			object obj12 = default;
			int num12 = default;
			object obj20 = default;
			object obj22 = default;
			INodeIndex nodeIndex2 = default;
			object obj13 = default;
			int num15 = default;
			int num16 = default;
			int num17 = default;
			int num18 = default;
			object obj8 = default;
			object obj7 = default;
			object obj6 = default;
			object obj10 = default;
			int num8 = default;
			int num9 = default;
			int num10 = default;
			while (true)
			{
				object obj2;
				object obj4;
				string text;
				object obj14;
				int num19;
				int num21;
				int num23;
				int num25;
				object obj25;
				int num32;
				int num33;
				int num34;
				int num47;
				object obj18;
				string text2;
				object obj27;
				int num37;
				int num38;
				int num39;
				int num14;
				int num7;
				object obj11;
				int num11;
				int num13;
				switch (num)
				{
				case 25:
					Log.Info((string)(ZString.Format((string)(obj26), (num36), (num35))));
					return;
				case 8:
				{
					int num27 = num28;
					flowNode = StorySkipSimulator.GetNextNode((FlowNode)(flowNode));
					int num29 = ((Story)(story)).StoryId;
					INodeIndex obj23 = flowNode as INodeIndex;
					if (obj23 == null)
					{
						nodeIndex4 = obj23;
						num30 = num27;
						num31 = num29;
						obj24 = "[Story][SkipSim]常规决策推进。storyId:{0}, from nodeIndex:{1}, to nodeIndex:{2}";
						num = 9;
					}
					else
					{
						nodeIndex4 = obj23;
						num30 = num27;
						num31 = num29;
						obj24 = "[Story][SkipSim]常规决策推进。storyId:{0}, from nodeIndex:{1}, to nodeIndex:{2}";
						num = 34;
					}
					break;
				}
				case 7:
					obj2 = obj3;
					obj4 = obj5;
					text = "null";
					goto IL_06b6;
				case 41:
				{
					INodeIndex obj17 = flowNode as INodeIndex;
					if (obj17 == null)
					{
						nodeIndex = obj17;
						num = 19;
					}
					else
					{
						nodeIndex = obj17;
						num = 24;
					}
					break;
				}
				case 39:
					obj14 = obj15;
					num19 = num20;
					num21 = num22;
					num23 = num24;
					num25 = 0;
					goto IL_06fe;
				case 26:
					num2 = num46;
					if (num2 >= 0)
					{
						num = 15;
						break;
					}
					goto IL_0604;
				case 20:
					obj25 = obj;
					num32 = num6;
					num33 = num5;
					num34 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_077c;
				case 27:
					num47 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_06c8;
				case 2:
				{
					int num40 = num41;
					num42 = ExprUtility.Add((num40), (ExprUtility.Xor((-2097817526), (-2097817525))));
					num43 = 0;
					int num44 = ((Story)(story)).StoryId;
					int num45 = ((AScriptBase)(startNode)).NodeIndex;
					if (dictionary == null)
					{
						num24 = num40;
						num22 = num45;
						num20 = num44;
						obj15 = "[Story][SkipSim]开始跳过通路模拟。storyId:{0}, 起始 nodeIndex:{1}, graph 节点数:{2}, 特殊跳过表命中项:{3}";
						num = 39;
					}
					else
					{
						num24 = num40;
						num22 = num45;
						num20 = num44;
						obj15 = "[Story][SkipSim]开始跳过通路模拟。storyId:{0}, 起始 nodeIndex:{1}, graph 节点数:{2}, 特殊跳过表命中项:{3}";
						num = 23;
					}
					break;
				}
				case 38:
					obj25 = obj;
					num32 = num6;
					num33 = num5;
					num34 = value.Count;
					goto IL_077c;
				case 0:
					((Story)(story)).RecordTriggeredNode((FlowNode)(flowNode));
					num = ((!(flowNode is Finish)) ? 35 : 18);
					break;
				case 10:
					dictionary2 = StorySkipSimulator.BuildNodeIndexMap((Graph)(graph));
					dictionary = StorySkipSimulator.BuildSpecialSkipMap((((Story)(story)).StoryId));
					hashSet = new HashSet<int>();
					num = ((((Graph)(graph)).allNodes == null) ? 27 : 22);
					break;
				case 4:
				{
					int num3 = ((Story)(story)).StoryId;
					int num4 = num2;
					if (value == null)
					{
						num5 = num4;
						num6 = num3;
						obj = "[Story][SkipSim]命中特殊跳过表，按指定序列推进。storyId:{0}, nodeIndex:{1}, 指定后续节点数:{2}";
						num = 20;
					}
					else
					{
						num5 = num4;
						num6 = num3;
						obj = "[Story][SkipSim]命中特殊跳过表，按指定序列推进。storyId:{0}, nodeIndex:{1}, 指定后续节点数:{2}";
						num = 38;
					}
					break;
				}
				case 30:
					Log.Info((string)(ZString.Format((string)("[Story][SkipSim]经过节点数超过上限({0})，疑似异常，按当前通路上报。storyId:{1}"), (num42), (((Story)(story)).StoryId))));
					return;
				case 17:
					Log.Info((string)(ZString.Format((string)(obj28), (num50), (num49), (num48))));
					if (!StorySkipSimulator.TryWalkSpecialSteps((Story)(story), (Dictionary<int, FlowNode>)(dictionary2), (FlowNode)(flowNode), (IReadOnlyList<int>)(value), (HashSet<int>)(hashSet), ref *(int*)((UIntPtr)(&num43)), (num42), out *(FlowNode*)((UIntPtr)(&flowNode))))
					{
						return;
					}
					goto IL_03d3;
				case 21:
					Log.Error((string)(ZString.Format((string)("[Story][SkipSim]检测到环，模拟终止并按当前通路上报。storyId:{0}, nodeIndex:{1}"), (((Story)(story)).StoryId), (num2))));
					return;
				case 1:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)) && dictionary != null)
					{
						num = 36;
						break;
					}
					goto IL_03d3;
				case 23:
					obj14 = obj15;
					num19 = num20;
					num21 = num22;
					num23 = num24;
					num25 = dictionary.Count;
					goto IL_06fe;
				case 16:
					obj18 = obj9;
					text2 = "null";
					goto IL_0686;
				case 11:
					num = (((num43 = ExprUtility.Add((num43), (1))) > num42) ? 30 : 0);
					break;
				case 32:
					Log.Error((string)(ZString.Format((string)("[Story][SkipSim]起始节点无所属 graph，跳过模拟中止。storyId:{0}"), (((Story)(story)).StoryId))));
					return;
				case 22:
					num47 = ((Graph)(graph)).allNodes.Count;
					goto IL_06c8;
				case 34:
					obj27 = obj24;
					num37 = num31;
					num38 = num30;
					num39 = ((INodeIndex)(nodeIndex4)).NodeIndex;
					goto IL_07e2;
				case 33:
					graph = ((Node)(startNode)).graph;
					num = ((graph == null) ? 32 : 10);
					break;
				case 35:
					nodeIndex3 = flowNode as INodeIndex;
					if (nodeIndex3 == null)
					{
						num14 = -1;
						goto IL_074a;
					}
					num = 40;
					break;
				case 19:
					num7 = -1;
					goto IL_07ac;
				case 9:
					obj27 = obj24;
					num37 = num31;
					num38 = num30;
					num39 = -1;
					goto IL_07e2;
				case 31:
					obj11 = obj12;
					num11 = num12;
					num13 = -1;
					goto IL_0738;
				case 14:
				{
					object obj19 = obj20;
					object obj21 = obj22;
					if (startNode != null)
					{
						obj5 = obj21;
						obj3 = obj19;
						num = 3;
					}
					else
					{
						obj5 = obj21;
						obj3 = obj19;
						num = 7;
					}
					break;
				}
				case 28:
					obj18 = obj9;
					text2 = ((Story)(story)).StoryId.ToString();
					goto IL_0686;
				case 18:
				{
					int num26 = ((Story)(story)).StoryId;
					INodeIndex obj16 = flowNode as INodeIndex;
					if (obj16 == null)
					{
						nodeIndex2 = obj16;
						num12 = num26;
						obj12 = "[Story][SkipSim]到达 Finish，模拟结束。storyId:{0}, nodeIndex:{1}";
						num = 31;
					}
					else
					{
						nodeIndex2 = obj16;
						num12 = num26;
						obj12 = "[Story][SkipSim]到达 Finish，模拟结束。storyId:{0}, nodeIndex:{1}";
						num = 6;
					}
					break;
				}
				case 5:
					Log.Info((string)(ZString.Format((string)(obj13), (num15), (num16), (num17), (num18))));
					flowNode = startNode;
					goto IL_0112;
				case 40:
					num14 = ((INodeIndex)(nodeIndex3)).NodeIndex;
					goto IL_074a;
				case 29:
					Log.Info((string)(ZString.Format((string)(obj8), (string)(obj7), (string)(obj6))));
					return;
				case 6:
					obj11 = obj12;
					num11 = num12;
					num13 = ((INodeIndex)(nodeIndex2)).NodeIndex;
					goto IL_0738;
				case 13:
					Log.Info((string)(ZString.Format((string)(obj10), (num8), (num9), (num10))));
					goto IL_0112;
				default:
					if (story != null)
					{
						obj9 = "[Story][SkipSim]入参为空，跳过模拟不执行。story:{0}, startNode:{1}";
						num = 28;
					}
					else
					{
						obj9 = "[Story][SkipSim]入参为空，跳过模拟不执行。story:{0}, startNode:{1}";
						num = 16;
					}
					break;
				case 36:
					if (dictionary.TryGetValue(num2, out value))
					{
						num = 4;
						break;
					}
					goto IL_03d3;
				case 3:
					obj2 = obj3;
					obj4 = obj5;
					text = ((AScriptBase)(startNode)).NodeIndex.ToString();
					goto IL_06b6;
				case 24:
					num7 = ((INodeIndex)(nodeIndex)).NodeIndex;
					goto IL_07ac;
				case 15:
					if (!((HashSet<int>)(hashSet)).Add((num2)))
					{
						num = 21;
						break;
					}
					goto IL_0604;
				case 12:
					{
						Log.Info((string)(ZString.Format((string)("[Story][SkipSim]无下游可走，模拟结束。storyId:{0}"), (((Story)(story)).StoryId))));
						return;
					}
					IL_06b6:
					obj6 = text;
					obj7 = obj4;
					obj8 = obj2;
					num = 29;
					break;
					IL_0604:
					num = 1;
					break;
					IL_0112:
					num = ((flowNode != null) ? 11 : 12);
					break;
					IL_06fe:
					num18 = num25;
					num17 = num23;
					num16 = num21;
					num15 = num19;
					obj13 = obj14;
					num = 5;
					break;
					IL_0738:
					num35 = num13;
					num36 = num11;
					obj26 = obj11;
					num = 25;
					break;
					IL_07ac:
					num28 = num7;
					num = 8;
					break;
					IL_074a:
					num46 = num14;
					num = 26;
					break;
					IL_07e2:
					num10 = num39;
					num9 = num38;
					num8 = num37;
					obj10 = obj27;
					num = 13;
					break;
					IL_06c8:
					num41 = num47;
					num = 2;
					break;
					IL_0686:
					obj22 = text2;
					obj20 = obj18;
					num = 14;
					break;
					IL_077c:
					num48 = num34;
					num49 = num33;
					num50 = num32;
					obj28 = obj25;
					num = 17;
					break;
					IL_03d3:
					num = 41;
					break;
				}
			}
		}

		private static FlowNode GetNextNode(FlowNode node)
		{
			int num = 3;
			GoToStatement goToStatement = default;
			ATriggerNodeHandler aTriggerNodeHandler2 = default;
			TriggerNode triggerNode2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					goToStatement = node as GoToStatement;
					num = ((goToStatement != null) ? 4 : 5);
					break;
				case 0:
					return ((ATriggerNodeHandler)(aTriggerNodeHandler2)).GetSimulatedNextNode((TriggerNode)(triggerNode2));
				case 4:
					return StorySkipSimulator.GetGotoTargetNode((GoToStatement)(goToStatement));
				case 5:
					triggerNode2 = node as TriggerNode;
					if (triggerNode2 != null)
					{
						num = 2;
						break;
					}
					goto IL_006b;
				case 2:
				{
					TriggerNode triggerNode = triggerNode2;
					TraceRt.ViewEnter((ExprUtility.Multiply((-354375149), (1688027667))));
					ATriggerNodeHandler aTriggerNodeHandler = ((Node)(triggerNode)).GetHandler<ATriggerNodeHandler>();
					TraceRt.ViewExit();
					aTriggerNodeHandler2 = aTriggerNodeHandler;
					if (aTriggerNodeHandler2 != null)
					{
						num = 0;
						break;
					}
					goto IL_006b;
				}
				case 1:
					{
						return StorySkipSimulator.GetDefaultNextNode((FlowNode)(node));
					}
					IL_006b:
					num = 1;
					break;
				}
			}
		}

		private static FlowNode GetGotoTargetNode(GoToStatement gotoStatement)
		{
			int num = 0;
			object obj4 = default;
			object obj3 = default;
			GoToStatement goToStatement = default;
			object obj6 = default;
			object obj = default;
			NodeReference<GoToLabel> nodeReference2 = default;
			Graph graph2 = default;
			object obj8 = default;
			object obj9 = default;
			int num2 = default;
			while (true)
			{
				object obj7;
				object obj10;
				object obj11;
				int num3;
				object obj5;
				switch (num)
				{
				case 3:
					obj7 = null;
					goto IL_0109;
				case 7:
					obj10 = obj4;
					obj11 = obj3;
					num3 = ((INodeIndex)(goToStatement)).NodeIndex;
					goto IL_0144;
				case 1:
					obj5 = obj6;
					if (obj5 == null)
					{
						obj = obj5;
						num = 4;
						break;
					}
					goto IL_0155;
				case 8:
				{
					NodeReference<GoToLabel> targetLabel = gotoStatement._targetLabel;
					if (targetLabel == null)
					{
						nodeReference2 = targetLabel;
						num = 3;
					}
					else
					{
						nodeReference2 = targetLabel;
						num = 2;
					}
					break;
				}
				default:
					graph2 = ((Node)(gotoStatement)).graph;
					if (graph2 != null)
					{
						num = 8;
						break;
					}
					return null;
				case 6:
					obj10 = obj4;
					obj11 = obj3;
					num3 = -1;
					goto IL_0144;
				case 2:
				{
					NodeReference<GoToLabel> nodeReference = nodeReference2;
					Graph graph = graph2;
					TraceRt.ViewEnter((272836185));
					obj7 = ((NodeReference<GoToLabel>)(nodeReference)).Get((Graph)(graph));
					TraceRt.ViewExit();
					goto IL_0109;
				}
				case 9:
					obj5 = obj8;
					Log.LogWarning((string)(ZString.Format((string)(obj9), (num2))));
					goto IL_0155;
				case 4:
				{
					object obj2 = obj;
					if (gotoStatement == null)
					{
						goToStatement = gotoStatement;
						obj3 = "[Story][SkipSim]GOTO 语句无有效目标 Label，模拟在此终止。nodeIndex:{0}";
						obj4 = obj2;
						num = 6;
					}
					else
					{
						goToStatement = gotoStatement;
						obj3 = "[Story][SkipSim]GOTO 语句无有效目标 Label，模拟在此终止。nodeIndex:{0}";
						obj4 = obj2;
						num = 7;
					}
					break;
				}
				case 5:
					{
						return (FlowNode)obj;
					}
					IL_0109:
					obj6 = obj7;
					num = 1;
					break;
					IL_0155:
					obj = obj5;
					num = 5;
					break;
					IL_0144:
					num2 = num3;
					obj9 = obj11;
					obj8 = obj10;
					num = 9;
					break;
				}
			}
		}

		private static FlowNode GetDefaultNextNode(FlowNode node)
		{
			if (node != null)
			{
				int num = 3;
				object obj5 = default;
				object obj4 = default;
				FlowOutput flowOutput2 = default;
				object obj = default;
				while (true)
				{
					object obj3;
					object obj2;
					switch (num)
					{
					case 0:
						obj3 = null;
						goto IL_00dd;
					case 4:
					{
						object obj6 = obj5;
						if (obj6 == null)
						{
							obj4 = obj6;
							num = 0;
						}
						else
						{
							obj4 = obj6;
							num = 1;
						}
						break;
					}
					case 6:
					{
						FlowOutput flowOutput3 = flowOutput2;
						TraceRt.ViewEnter((494607228));
						obj2 = ((Port)(flowOutput3)).GetFirstOutputConnection();
						TraceRt.ViewExit();
						goto IL_00b9;
					}
					case 1:
						obj3 = ((Connection)(obj4)).targetNode;
						goto IL_00dd;
					default:
					{
						FlowOutput flowOutput = ((IEnumerable<FlowOutput>)(((FlowNode)(node)).GetOutputFlowPorts())).FirstOrDefault();
						if (flowOutput == null)
						{
							flowOutput2 = flowOutput;
							num = 5;
						}
						else
						{
							flowOutput2 = flowOutput;
							num = 6;
						}
						break;
					}
					case 5:
						obj2 = null;
						goto IL_00b9;
					case 2:
						{
							return obj as FlowNode;
						}
						IL_00dd:
						obj = obj3;
						num = 2;
						break;
						IL_00b9:
						obj5 = obj2;
						num = 4;
						break;
					}
				}
			}
			return null;
		}

		private static bool TryWalkSpecialSteps(Story story, Dictionary<int, FlowNode> indexToNode, FlowNode fromNode, IReadOnlyList<int> stepIndices, HashSet<int> visited, ref int guard, int guardLimit, out FlowNode nextNode)
		{
			int num = 16;
			int num4 = default;
			INodeIndex nodeIndex = default;
			object obj3 = default;
			int num6 = default;
			int num8 = default;
			int num13 = default;
			FlowNode value = default;
			FlowNode flowNode = default;
			INodeIndex nodeIndex4 = default;
			INodeIndex nodeIndex3 = default;
			int num20 = default;
			object obj8 = default;
			INodeIndex nodeIndex2 = default;
			int num17 = default;
			int num15 = default;
			object obj6 = default;
			object obj9 = default;
			int num24 = default;
			int num23 = default;
			int num22 = default;
			object obj4 = default;
			int num10 = default;
			int num11 = default;
			int num12 = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				object obj2;
				int num5;
				int num7;
				int num9;
				object obj7;
				int num19;
				int num21;
				object obj5;
				int num14;
				int num16;
				int num18;
				switch (num)
				{
				case 4:
					Log.Error((string)(ZString.Format((string)("[Story][SkipSim]特殊跳过序列中检测到环，结束推演。storyId:{0}, 第{1}步, nodeIndex:{2}"), (((Story)(story)).StoryId), (num4), (((INodeIndex)(nodeIndex)).NodeIndex))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					obj2 = obj3;
					num5 = num6;
					num7 = num8;
					num9 = -1;
					goto IL_0499;
				case 9:
					num13 = stepIndices[num4];
					num = ((indexToNode.TryGetValue(num13, out value) && value != null) ? 6 : 13);
					break;
				case 7:
					return (byte)(1) != 0;
				case 17:
				{
					int num28 = ((Story)(story)).StoryId;
					int num29 = num4;
					INodeIndex obj12 = flowNode as INodeIndex;
					if (obj12 == null)
					{
						nodeIndex4 = obj12;
						num8 = num29;
						num6 = num28;
						obj3 = "[Story][SkipSim]特殊跳过表指定的后续节点与上一节点不连通，结束推演。storyId:{0}, 第{1}步, from:{2}, to:{3}";
						num = 19;
					}
					else
					{
						nodeIndex4 = obj12;
						num8 = num29;
						num6 = num28;
						obj3 = "[Story][SkipSim]特殊跳过表指定的后续节点与上一节点不连通，结束推演。storyId:{0}, 第{1}步, from:{2}, to:{3}";
						num = 11;
					}
					break;
				}
				case 23:
				{
					int num25 = ((Story)(story)).StoryId;
					INodeIndex obj10 = nextNode as INodeIndex;
					if (obj10 == null)
					{
						nodeIndex3 = obj10;
						num20 = num25;
						obj8 = "[Story][SkipSim]特殊序列全部走完，回归常规推理。storyId:{0}, 序列末节点 nodeIndex:{1}";
						num = 15;
					}
					else
					{
						nodeIndex3 = obj10;
						num20 = num25;
						obj8 = "[Story][SkipSim]特殊序列全部走完，回归常规推理。storyId:{0}, 序列末节点 nodeIndex:{1}";
						num = 5;
					}
					break;
				}
				case 15:
					obj7 = obj8;
					num19 = num20;
					num21 = -1;
					goto IL_050d;
				default:
					nextNode = fromNode;
					if (stepIndices != null)
					{
						num = 1;
						break;
					}
					goto IL_017e;
				case 1:
					if (stepIndices.Count == 0)
					{
						goto IL_017e;
					}
					num = 20;
					break;
				case 12:
				{
					int num26 = ((Story)(story)).StoryId;
					int num27 = num4;
					INodeIndex obj11 = flowNode as INodeIndex;
					if (obj11 == null)
					{
						nodeIndex2 = obj11;
						num17 = num27;
						num15 = num26;
						obj6 = "[Story][SkipSim]特殊序列推进。storyId:{0}, 第{1}步, from:{2}, to:{3}";
						num = 8;
					}
					else
					{
						nodeIndex2 = obj11;
						num17 = num27;
						num15 = num26;
						obj6 = "[Story][SkipSim]特殊序列推进。storyId:{0}, 第{1}步, from:{2}, to:{3}";
						num = 10;
					}
					break;
				}
				case 20:
					flowNode = fromNode;
					num4 = 0;
					goto IL_0261;
				case 11:
					obj2 = obj3;
					num5 = num6;
					num7 = num8;
					num9 = ((INodeIndex)(nodeIndex4)).NodeIndex;
					goto IL_0499;
				case 24:
					num = (((guard += 1) <= guardLimit) ? 22 : 18);
					break;
				case 21:
					if (!((HashSet<int>)(visited)).Add((((INodeIndex)(nodeIndex)).NodeIndex)))
					{
						num = 4;
						break;
					}
					goto IL_0090;
				case 2:
					Log.Info((string)(ZString.Format((string)(obj9), (num24), (num23), (num22), (num13))));
					flowNode = value;
					nextNode = value;
					num4 += 1;
					goto IL_0261;
				case 6:
					Log.Info((string)(ZString.Format((string)("[Story][SkipSim]特殊序列解析到目标节点。storyId:{0}, 第{1}步, nodeIndex:{2}, nodeType:{3}"), (((Story)(story)).StoryId), (num4), (num13), (string)(value.GetType().Name))));
					num = ((!StorySkipSimulator.IsConnected((FlowNode)(flowNode), (FlowNode)(value))) ? 17 : 24);
					break;
				case 18:
					Log.Error((string)(ZString.Format((string)("[Story][SkipSim]经过节点数超过上限({0})，疑似异常，按当前通路上报。storyId:{1}"), (guardLimit), (((Story)(story)).StoryId))));
					return (byte)(0) != 0;
				case 8:
					obj5 = obj6;
					num14 = num15;
					num16 = num17;
					num18 = -1;
					goto IL_04d5;
				case 5:
					obj7 = obj8;
					num19 = num20;
					num21 = ((INodeIndex)(nodeIndex3)).NodeIndex;
					goto IL_050d;
				case 10:
					obj5 = obj6;
					num14 = num15;
					num16 = num17;
					num18 = ((INodeIndex)(nodeIndex2)).NodeIndex;
					goto IL_04d5;
				case 3:
					if (((INodeIndex)(nodeIndex)).NodeIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 21;
						break;
					}
					goto IL_0090;
				case 22:
					((Story)(story)).RecordTriggeredNode((FlowNode)(value));
					nodeIndex = value as INodeIndex;
					if (nodeIndex != null)
					{
						num = 3;
						break;
					}
					goto IL_0090;
				case 13:
					Log.Error((string)(ZString.Format((string)("[Story][SkipSim]特殊跳过表指定的后续节点无法解析到节点，结束推演。storyId:{0}, 第{1}步, nodeIndex:{2}"), (((Story)(story)).StoryId), (num4), (num13))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					Log.Error((string)(ZString.Format((string)(obj4), (num10), (num11), (num12), (num13))));
					return (byte)(0) != 0;
				case 25:
					num = ((num4 >= stepIndices.Count) ? 23 : 9);
					break;
				case 14:
					{
						Log.Info((string)(ZString.Format((string)(obj), (num2), (num3))));
						return (byte)(1) != 0;
					}
					IL_017e:
					num = 7;
					break;
					IL_04d5:
					num22 = num18;
					num23 = num16;
					num24 = num14;
					obj9 = obj5;
					num = 2;
					break;
					IL_050d:
					num3 = num21;
					num2 = num19;
					obj = obj7;
					num = 14;
					break;
					IL_0090:
					num = 12;
					break;
					IL_0499:
					num12 = num9;
					num11 = num7;
					num10 = num5;
					obj4 = obj2;
					num = 0;
					break;
					IL_0261:
					num = 25;
					break;
				}
			}
		}

		private static bool IsConnected(FlowNode from, FlowNode to)
		{
			switch ((from == null || to == null) ? 1 : 0)
			{
			default:
				return (byte)(0) != 0;
			case 0:
			{
				using (IEnumerator<FlowOutput> enumerator = ((FlowNode)(from)).GetOutputFlowPorts().GetEnumerator())
				{
					FlowOutput current = default;
					BinderConnection binderConnection = default;
					while (true)
					{
						IL_00d4:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 4:
							{
								FlowOutput flowOutput = current;
								TraceRt.ViewEnter((388740365));
								BinderConnection binderConnection2 = ((Port)(flowOutput)).GetFirstOutputConnection();
								TraceRt.ViewExit();
								binderConnection = binderConnection2;
								if (binderConnection != null)
								{
									num = 0;
									continue;
								}
								break;
							}
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_005f;
								}
								num = 3;
								continue;
							case 2:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 4;
									continue;
								}
								break;
							case 0:
								if (((Connection)(binderConnection)).targetNode == to)
								{
									num = 2;
									continue;
								}
								break;
							}
							goto IL_00d4;
							continue;
							end_IL_005f:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		private static Dictionary<int, FlowNode> BuildNodeIndexMap(Graph graph)
		{
			int num = 1;
			Dictionary<int, FlowNode> dictionary = default;
			INodeIndex nodeIndex = default;
			Node current = default;
			FlowNode flowNode = default;
			while (true)
			{
				switch (num)
				{
				default:
					dictionary = new Dictionary<int, FlowNode>();
					if (((Graph)(graph)).allNodes == null)
					{
						return dictionary;
					}
					break;
				case 0:
				{
					List<Node>.Enumerator enumerator = ((Graph)(graph)).allNodes.GetEnumerator();
					try
					{
						while (true)
						{
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 3:
									nodeIndex = current as INodeIndex;
									if (nodeIndex != null)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									if (((INodeIndex)(nodeIndex)).NodeIndex >= ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 2;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									flowNode = current as FlowNode;
									if (flowNode != null)
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									dictionary[((INodeIndex)(nodeIndex)).NodeIndex] = flowNode;
									break;
								case 4:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return dictionary;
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
				num = 0;
			}
		}

		private static Dictionary<int, List<int>> BuildSpecialSkipMap(int storyId)
		{
			int num = 2;
			TBSpecialSkipPort tBSpecialSkipPort2 = default;
			Tables tables2 = default;
			CSpecialSkip cSpecialSkip = default;
			object obj2 = default;
			SpecialNodeItem current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					obj = null;
					goto IL_0104;
				case 7:
					obj = null;
					goto IL_0104;
				case 1:
					obj = ((TBSpecialSkipPort)(tBSpecialSkipPort2)).GetOrDefault((storyId));
					goto IL_0104;
				default:
				{
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 6;
					}
					else
					{
						tables2 = tables;
						num = 3;
					}
					break;
				}
				case 5:
					if (((CSpecialSkip)(cSpecialSkip)).SpecialSkipList.Count != 0)
					{
						num = 0;
						break;
					}
					goto IL_0058;
				case 8:
					cSpecialSkip = (CSpecialSkip)obj2;
					if (cSpecialSkip != null)
					{
						num = 4;
						break;
					}
					goto IL_0058;
				case 3:
				{
					TBSpecialSkipPort tBSpecialSkipPort = ((Tables)(tables2)).TBSpecialSkipPort;
					if (tBSpecialSkipPort == null)
					{
						tBSpecialSkipPort2 = tBSpecialSkipPort;
						num = 7;
					}
					else
					{
						tBSpecialSkipPort2 = tBSpecialSkipPort;
						num = 1;
					}
					break;
				}
				case 4:
					if (((CSpecialSkip)(cSpecialSkip)).SpecialSkipList != null)
					{
						num = 5;
						break;
					}
					goto IL_0058;
				case 0:
					{
						Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>(((CSpecialSkip)(cSpecialSkip)).SpecialSkipList.Count);
						List<SpecialNodeItem>.Enumerator enumerator = ((CSpecialSkip)(cSpecialSkip)).SpecialSkipList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return dictionary;
									case 1:
										dictionary[((SpecialNodeItem)(current)).TriggerNodeID] = ((SpecialNodeItem)(current)).StepNodeID;
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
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
					IL_0104:
					obj2 = obj;
					num = 8;
					break;
					IL_0058:
					return null;
				}
			}
		}
	}
}
