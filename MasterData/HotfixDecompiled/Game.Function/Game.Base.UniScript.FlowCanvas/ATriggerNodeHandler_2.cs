namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class ATriggerNodeHandler : AFlowNodeHandler
	{
		public virtual void OnNodeSkiped(TriggerNode nodeBase, TriggerNode nextNode = null)
		{
		}

		public virtual void OnNodePreload(TriggerNode node, List<string> lstRes)
		{
		}

		public virtual FlowNode GetSimulatedNextNode(TriggerNode nodeBase)
		{
			return ((ATriggerNodeHandler)(this)).DefaultSimulatedNextNode((FlowNode)(nodeBase));
		}

		protected FlowNode DefaultSimulatedNextNode(FlowNode flowNode)
		{
			if (flowNode == null)
			{
				return null;
			}
			return 0 switch
			{
				_ => ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(((IEnumerable<FlowOutput>)(((FlowNode)(flowNode)).GetOutputFlowPorts())).FirstOrDefault())), 
			};
		}

		protected FlowNode GetNextNodeByPort(FlowOutput port)
		{
			int num;
			if (port != null)
			{
				num = 4;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0078;
			IL_0008:
			object obj6 = default;
			object obj4 = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 3:
					obj3 = null;
					goto IL_0099;
				case 0:
				{
					object obj5 = obj6;
					if (obj5 == null)
					{
						obj4 = obj5;
						num = 3;
					}
					else
					{
						obj4 = obj5;
						num = 1;
					}
					continue;
				}
				case 1:
					obj3 = ((Connection)(obj4)).targetNode;
					goto IL_0099;
				case 2:
					{
						return obj2 as FlowNode;
					}
					IL_0099:
					obj2 = obj3;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.ViewEnter((265018003));
			obj = ((Port)(port)).GetFirstOutputConnection();
			TraceRt.ViewExit();
			goto IL_0078;
			IL_0078:
			obj6 = obj;
			num = 0;
			goto IL_0008;
		}

		public T1 GetInputNode<T1>(FlowInput input) where T1 : FlowNode
		{
			TraceRt.ViewEnter((90688646));
			BinderConnection binderConnection = ((Port)(input)).GetFirstInputConnection();
			TraceRt.ViewExit();
			BinderConnection binderConnection2 = binderConnection;
			if (binderConnection2 == null)
			{
				return null;
			}
			return ((Connection)(binderConnection2)).sourceNode as T1;
		}

		public T1 GetOutputNode<T1>(FlowOutput output) where T1 : FlowNode
		{
			TraceRt.ViewEnter((392786139));
			BinderConnection binderConnection = ((Port)(output)).GetFirstOutputConnection();
			TraceRt.ViewExit();
			BinderConnection binderConnection2 = binderConnection;
			if (binderConnection2 == null)
			{
				return null;
			}
			return ((Connection)(binderConnection2)).targetNode as T1;
		}

		public virtual FlowOutput SelectReachableOutput(FlowNode node, StoryReviewSession session)
		{
			if (node != null && session != null)
			{
				switch (0)
				{
				default:
				{
					using (IEnumerator<FlowOutput> enumerator = ((FlowNode)(node)).GetOutputFlowPorts().GetEnumerator())
					{
						FlowOutput current = default;
						object obj9 = default;
						object obj10 = default;
						object obj11 = default;
						object obj3 = default;
						object obj5 = default;
						object obj7 = default;
						object obj2 = default;
						object obj = default;
						while (true)
						{
							IL_00b2:
							int num = 2;
							while (true)
							{
								object obj8;
								object obj6;
								object obj4;
								object obj12;
								object obj13;
								object obj14;
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 5;
										continue;
									}
									break;
								case 4:
									obj8 = obj9;
									obj6 = obj10;
									obj4 = obj11;
									if (obj4 == null)
									{
										obj3 = obj4;
										obj5 = obj6;
										obj7 = obj8;
										num = 8;
										continue;
									}
									goto IL_0174;
								case 5:
									if (((StoryReviewSession)(session)).IsPinReachable((FlowOutput)(current)))
									{
										num = 6;
										continue;
									}
									break;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0044;
									}
									num = 1;
									continue;
								case 3:
									obj12 = obj2;
									obj13 = obj;
									obj14 = null;
									goto IL_0152;
								case 8:
									obj8 = obj7;
									obj6 = obj5;
									obj4 = "null";
									goto IL_0174;
								case 0:
									Log.Info((string)(ZString.Format((string)(obj7), (string)(obj5), (string)(obj3))));
									return current;
								case 7:
									obj12 = obj2;
									obj13 = obj;
									obj14 = ((Port)(current)).name;
									goto IL_0152;
								case 6:
									{
										string name = node.GetType().Name;
										if (current == null)
										{
											obj = name;
											obj2 = "[StoryReview]SelectReachableOutput 成功，命中可达引脚。nodeType:{0}, pin:{1}";
											num = 3;
										}
										else
										{
											obj = name;
											obj2 = "[StoryReview]SelectReachableOutput 成功，命中可达引脚。nodeType:{0}, pin:{1}";
											num = 7;
										}
										continue;
									}
									IL_0174:
									obj3 = obj4;
									obj5 = obj6;
									obj7 = obj8;
									num = 0;
									continue;
									IL_0152:
									obj11 = obj14;
									obj10 = obj13;
									obj9 = obj12;
									num = 4;
									continue;
								}
								goto IL_00b2;
								continue;
								end_IL_0044:
								break;
							}
							break;
						}
					}
					switch (0)
					{
					default:
						Log.Info((string)(ZString.Format((string)("[StoryReview]SelectReachableOutput 失败，无可达引脚。nodeType:{0}"), (string)(node.GetType().Name))));
						return null;
					}
				}
				}
			}
			return null;
		}

		protected FlowOutput ResolveOutputPort(FlowNode node, Func<FlowOutput> dataLogic)
		{
			int num;
			if (node != null)
			{
				num = 5;
				goto IL_000b;
			}
			object obj = null;
			goto IL_016f;
			IL_000b:
			Story story = default;
			int num5 = default;
			object obj6 = default;
			StoryReviewSession storyReviewSession = default;
			object obj3 = default;
			int num3 = default;
			object obj13 = default;
			object obj11 = default;
			int num7 = default;
			object obj10 = default;
			object obj12 = default;
			object obj8 = default;
			while (true)
			{
				object obj9;
				object obj5;
				int num4;
				object obj7;
				object obj2;
				int num2;
				object obj4;
				switch (num)
				{
				case 2:
				{
					int num6 = ((Story)(story)).StoryId;
					if (node == null)
					{
						num5 = num6;
						obj6 = "[StoryReview]节点无可达引脚，回退养成数据分支逻辑。storyId:{0}, nodeType:{1}";
						num = 9;
					}
					else
					{
						num5 = num6;
						obj6 = "[StoryReview]节点无可达引脚，回退养成数据分支逻辑。storyId:{0}, nodeType:{1}";
						num = 4;
					}
					continue;
				}
				case 8:
				{
					FlowOutput flowOutput = ((ATriggerNodeHandler)(this)).SelectReachableOutput((FlowNode)(node), (StoryReviewSession)(storyReviewSession));
					if (flowOutput == null)
					{
						num = 2;
						continue;
					}
					return flowOutput;
				}
				case 1:
					obj9 = ((Story)(story)).ReviewSession;
					goto IL_017c;
				case 4:
					obj5 = obj6;
					num4 = num5;
					obj7 = node.GetType().Name;
					goto IL_01a7;
				case 12:
					Log.LogError((string)(ZString.Format((string)(obj3), (num3), (string)(obj13))));
					goto IL_0167;
				case 0:
					obj2 = obj11;
					num2 = num7;
					obj4 = obj10;
					if (obj4 == null)
					{
						obj13 = obj4;
						num3 = num2;
						obj3 = obj2;
						num = 10;
						continue;
					}
					goto IL_01c9;
				case 3:
					storyReviewSession = (StoryReviewSession)obj12;
					if (storyReviewSession != null)
					{
						num = 7;
						continue;
					}
					goto IL_0167;
				case 6:
					story = (Story)obj8;
					if (story == null)
					{
						obj9 = null;
						goto IL_017c;
					}
					num = 1;
					continue;
				case 7:
					if (!((StoryReviewSession)(storyReviewSession)).IsAdditionStory)
					{
						num = 8;
						continue;
					}
					goto IL_0167;
				case 9:
					obj5 = obj6;
					num4 = num5;
					obj7 = null;
					goto IL_01a7;
				case 10:
					obj2 = obj3;
					num2 = num3;
					obj4 = "null";
					goto IL_01c9;
				case 11:
					{
						return dataLogic();
					}
					IL_01a7:
					obj10 = obj7;
					num7 = num4;
					obj11 = obj5;
					num = 0;
					continue;
					IL_017c:
					obj12 = obj9;
					num = 3;
					continue;
					IL_01c9:
					obj13 = obj4;
					num3 = num2;
					obj3 = obj2;
					num = 12;
					continue;
					IL_0167:
					if (dataLogic == null)
					{
						return null;
					}
					num = 11;
					continue;
				}
				break;
			}
			obj = ((Node)(node)).GraphAgent<Story>();
			goto IL_016f;
			IL_016f:
			obj8 = obj;
			num = 6;
			goto IL_000b;
		}
	}
}
