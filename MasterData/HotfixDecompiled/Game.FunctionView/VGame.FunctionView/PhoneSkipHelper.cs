namespace VGame.FunctionView
{
	public static class PhoneSkipHelper
	{
		public static bool CheckHasImportant()
		{
			int num = 10;
			bool result = default;
			StoryComponent storyComponent2 = default;
			SendPhoneMsgNode sendPhoneMsgNode = default;
			object obj5 = default;
			Node node5 = default;
			object obj4 = default;
			Node node3 = default;
			SendPhoneRenameNode sendPhoneRenameNode = default;
			object obj2 = default;
			Node node2 = default;
			while (true)
			{
				object obj;
				Node node;
				object obj3;
				switch (num)
				{
				case 9:
					result = (byte)(1) != 0;
					Log.LogInfo((string)("[DialogueSkipPanel] 检测到 SendPhoneMsgNode.skipAsDefault=true"));
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					storyComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					num = ((storyComponent2 != null) ? 1 : 7);
					continue;
				case 3:
					if (sendPhoneMsgNode.skipAsDefault)
					{
						num = 9;
						continue;
					}
					goto IL_006e;
				case 6:
					Log.LogInfo((string)(obj5), (Node)(node5), (string)(obj4));
					result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					sendPhoneMsgNode = node3 as SendPhoneMsgNode;
					if (sendPhoneMsgNode != null)
					{
						num = 3;
						continue;
					}
					goto IL_006e;
				case 2:
					if (sendPhoneRenameNode.skipAsDefault)
					{
						num = 5;
						continue;
					}
					break;
				case 8:
					obj = obj2;
					node = node2;
					obj3 = node3.GetType().Name;
					goto IL_01cf;
				case 1:
				{
					StoryComponent storyComponent = storyComponent2;
					TraceRt.ViewEnter((412385656));
					StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent)).GetOrAddComponent<StoryPhoneComponent>();
					TraceRt.ViewExit();
					node3 = ((StoryPhoneComponent)(storyPhoneComponent)).CurrentPhoneNode;
					Node node4 = node3;
					if (node3 == null)
					{
						node2 = node4;
						obj2 = "[DialogueSkipPanel] currentNode={0}, type={1}";
						num = 0;
					}
					else
					{
						node2 = node4;
						obj2 = "[DialogueSkipPanel] currentNode={0}, type={1}";
						num = 8;
					}
					continue;
				}
				case 4:
					sendPhoneRenameNode = node3 as SendPhoneRenameNode;
					if (sendPhoneRenameNode != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					result = (byte)(1) != 0;
					Log.LogInfo((string)("[DialogueSkipPanel] 检测到 SendPhoneRenameNode.skipAsDefault=true"));
					break;
				case 0:
					{
						obj = obj2;
						node = node2;
						obj3 = null;
						goto IL_01cf;
					}
					IL_006e:
					num = 4;
					continue;
					IL_01cf:
					obj4 = obj3;
					node5 = node;
					obj5 = obj;
					num = 6;
					continue;
				}
				break;
			}
			return result;
		}

		public static void HandleSkipCurrentPhoneMsg()
		{
			StoryComponent storyComponent2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyComponent2 = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<StoryComponent>();
					if (storyComponent2 == null)
					{
						return;
					}
					break;
				case 1:
				{
					StoryComponent storyComponent = storyComponent2;
					TraceRt.ViewEnter((ExprUtility.Xor((-1025395097), (-927828669))));
					StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent)).GetOrAddComponent<StoryPhoneComponent>();
					TraceRt.ViewExit();
					Node node = ((StoryPhoneComponent)(storyPhoneComponent)).CurrentPhoneNode;
					Log.LogInfo((string)("[DialogueSkipPanel] 用户确认跳过重要剧情，开始保存手机消息"));
					PhoneSkipHelper.SaveSkipPhoneMessages((Node)(node));
					return;
				}
				}
				num = 1;
			}
		}

		public static void SaveSkipPhoneMessages(Node startNode)
		{
			int num = ((startNode == null) ? 2 : 4);
			List<Node> list = default;
			HashSet<Node> hashSet = default;
			FlowNode flowNode = default;
						goto __obf_state_241_0;
			__obf_state_241_4:
				Log.LogInfo((string)("[PhoneSkipHelper] 开始收集跳过节点消息，起始节点: {0}"), (string)(startNode.GetType().Name));
				list = new List<Node>();
				hashSet = new HashSet<Node>();
				((HashSet<Node>)(hashSet)).Add((Node)(startNode));
				flowNode = startNode as FlowNode;
				if (flowNode != null)
				{
					goto __obf_state_241_0;
				}
				goto IL_00a2;
			__obf_state_241_1:
				PhoneSkipHelper.CollectSkipNodesWithBranch((FlowNode)(flowNode), (List<Node>)(list), (HashSet<Node>)(hashSet));
				goto IL_00a2;
			__obf_state_241_0:
				if (((Node)(flowNode)).outConnections != null)
				{
					goto __obf_state_241_1;
				}
				goto IL_00a2;
			__obf_state_241_default:
				Log.LogWarning((string)("[PhoneSkipHelper] startNode 为 null，无法保存跳过消息"));
				return;
			__obf_state_241_3:
				{
					Log.LogInfo((string)("[PhoneSkipHelper] 收集到 {0} 个需要保存的后续节点"), (list.Count));
					PhoneSkipHelper.SendNodeMessageList((List<Node>)(list));
					List<Node> list2 = new List<Node>(list);
					list2.Insert(0, startNode);
					PhoneSkipHelper.SaveAllDirectoryChats((List<Node>)(list2));
					return;
				}
			IL_00a2:
				goto __obf_state_241_3;


		}

		private static void CollectSkipNodesWithBranch(FlowNode fromNode, List<Node> result, HashSet<Node> visited)
		{
			int num = 24;
			List<(int, Node)> list = default;
			Node node = default;
			object obj8 = default;
			int num2 = default;
			Node node2 = default;
			Node node4 = default;
			object obj10 = default;
			Connection connection = default;
			object obj7 = default;
			int num5 = default;
			object obj6 = default;
			Story story2 = default;
			object obj5 = default;
			Connection connection6 = default;
			Connection connection4 = default;
			object obj = default;
			int num3 = default;
			object obj2 = default;
			int num4 = default;
			while (true)
			{
				object obj11;
				int num6;
				object obj12;
				int num7;
				object obj9;
				object obj3;
				object obj4;
				switch (num)
				{
				case 22:
					num = ((list.Count <= (1)) ? 28 : 4);
					break;
				case 11:
					node = (Node)obj8;
					if (node == null)
					{
						return;
					}
					num = 13;
					break;
				case 7:
					list.Add((num2, node2));
					goto IL_0132;
				case 18:
					node4 = (Node)obj10;
					if (node4 != null)
					{
						num = 17;
						break;
					}
					return;
				case 9:
					num = ((((Node)(fromNode)).outConnections.Count != (1)) ? 3 : 16);
					break;
				case 27:
				{
					Connection connection2 = ((Node)(fromNode)).outConnections[num2];
					if (connection2 == null)
					{
						connection = connection2;
						num = 14;
					}
					else
					{
						connection = connection2;
						num = 10;
					}
					break;
				}
				case 20:
					var (num8, node3) = list[0];
					Log.LogInfo((string)("[PhoneSkipHelper] 分叉节点选择第 {0} 条分支（勾选了skipAsDefault）"), (num8));
					PhoneSkipHelper.CollectSkipNodes((Node)(node3), (List<Node>)(result), (HashSet<Node>)(visited));
					return;
				case 8:
					obj11 = obj7;
					num6 = num5;
					obj12 = obj6;
					num7 = ((Story)(story2)).StoryId;
					goto IL_045b;
				case 21:
					obj9 = null;
					goto IL_03fb;
				case 23:
					obj3 = null;
					goto IL_048b;
				case 1:
					node2 = (Node)obj5;
					if (node2 != null)
					{
						num = 6;
						break;
					}
					goto IL_0132;
				case 5:
					obj9 = ((Connection)(connection6)).targetNode;
					goto IL_03fb;
				case 16:
				{
					Connection connection5 = ((Node)(fromNode)).outConnections[0];
					if (connection5 == null)
					{
						connection6 = connection5;
						num = 21;
					}
					else
					{
						connection6 = connection5;
						num = 5;
					}
					break;
				}
				case 3:
					list = new List<(int, Node)>();
					num2 = 0;
					goto IL_0235;
				case 2:
					obj11 = obj7;
					num6 = num5;
					obj12 = obj6;
					num7 = 0;
					goto IL_045b;
				case 0:
					if (((Node)(fromNode)).outConnections.Count == 0)
					{
						return;
					}
					num = 9;
					break;
				case 17:
					PhoneSkipHelper.CollectSkipNodes((Node)(node4), (List<Node>)(result), (HashSet<Node>)(visited));
					return;
				case 12:
					obj3 = ((Connection)(connection4)).targetNode;
					goto IL_048b;
				case 25:
				{
					Connection connection3 = ((Node)(fromNode)).outConnections[0];
					if (connection3 == null)
					{
						connection4 = connection3;
						num = 23;
					}
					else
					{
						connection4 = connection3;
						num = 12;
					}
					break;
				}
				case 19:
					num = ((num2 >= ((Node)(fromNode)).outConnections.Count) ? 22 : 27);
					break;
				case 6:
					if (PhoneSkipHelper.IsSkipDefaultNode((Node)(node2)))
					{
						num = 7;
						break;
					}
					goto IL_0132;
				case 28:
					num = ((list.Count == (1)) ? 20 : 25);
					break;
				case 4:
				{
					int count = list.Count;
					string name = fromNode.GetType().Name;
					Story story = ((Node)(fromNode)).GraphAgent<Story>();
					if (story == null)
					{
						story2 = story;
						obj6 = name;
						num5 = count;
						obj7 = "[PhoneSkipHelper] 配置错误：当前节点有 {0} 个分支都勾选了「跳过时作为默认选项」，无法确定跳过路径！请检查剧情配置。节点类型: {1} 剧情id {2}";
						num = 2;
					}
					else
					{
						story2 = story;
						obj6 = name;
						num5 = count;
						obj7 = "[PhoneSkipHelper] 配置错误：当前节点有 {0} 个分支都勾选了「跳过时作为默认选项」，无法确定跳过路径！请检查剧情配置。节点类型: {1} 剧情id {2}";
						num = 8;
					}
					break;
				}
				case 10:
					obj4 = ((Connection)(connection)).targetNode;
					goto IL_0425;
				case 14:
					obj4 = null;
					goto IL_0425;
				default:
					if (((Node)(fromNode)).outConnections == null)
					{
						return;
					}
					num = 0;
					break;
				case 26:
					Log.LogWarning((string)(obj), (num3), (string)(obj2), (num4));
					return;
				case 15:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0235;
				case 13:
					{
						PhoneSkipHelper.CollectSkipNodes((Node)(node), (List<Node>)(result), (HashSet<Node>)(visited));
						Log.LogInfo((string)("[PhoneSkipHelper] 分叉节点没有分支勾选 skipAsDefault，默认走第一条"));
						return;
					}
					IL_0425:
					obj5 = obj4;
					num = 1;
					break;
					IL_048b:
					obj8 = obj3;
					num = 11;
					break;
					IL_03fb:
					obj10 = obj9;
					num = 18;
					break;
					IL_045b:
					num4 = num7;
					obj2 = obj12;
					num3 = num6;
					obj = obj11;
					num = 26;
					break;
					IL_0235:
					num = 19;
					break;
					IL_0132:
					num = 15;
					break;
				}
			}
		}

		private static bool IsSkipDefaultNode(Node node)
		{
			SendPhoneRenameNode sendPhoneRenameNode = default;
			SendPhoneMsgNode sendPhoneMsgNode = default;
						goto __obf_state_242_default;
			__obf_state_242_3:
				if (sendPhoneRenameNode.skipAsDefault)
				{
					goto __obf_state_242_5;
				}
				goto IL_00a3;
			__obf_state_242_0:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_242_2:
				if (sendPhoneMsgNode.skipAsDefault)
				{
					goto __obf_state_242_0;
				}
				goto IL_00b9;
			__obf_state_242_4:
				sendPhoneRenameNode = node as SendPhoneRenameNode;
				if (sendPhoneRenameNode != null)
				{
					goto __obf_state_242_3;
				}
				goto IL_00a3;
			__obf_state_242_default:
				sendPhoneMsgNode = node as SendPhoneMsgNode;
				if (sendPhoneMsgNode != null)
				{
					goto __obf_state_242_2;
				}
				goto IL_00b9;
			__obf_state_242_5:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_242_1:
				{
					return (byte)(0) != 0;
				}
			IL_00a3:
				goto __obf_state_242_1;
			IL_00b9:
				goto __obf_state_242_4;


		}

		public static FlowNode GetSkipDefaultNextNode(FlowNode fromNode)
		{
			int num;
			if (fromNode != null)
			{
				num = 5;
				goto IL_000c;
			}
			object obj = null;
			goto IL_039f;
			IL_000c:
			int num9 = default;
			int num2 = default;
			FlowNode result = default;
			object obj11 = default;
			int num6 = default;
			object obj13 = default;
			object obj8 = default;
			int num3 = default;
			object obj9 = default;
			int num4 = default;
			Connection connection2 = default;
			FlowNode flowNode = default;
			object obj5 = default;
			Connection connection4 = default;
			Connection connection6 = default;
			Story story2 = default;
			object obj6 = default;
			object obj4 = default;
			object obj2 = default;
			while (true)
			{
				object obj10;
				int num5;
				object obj12;
				int num7;
				object obj7;
				object obj3;
				object obj14;
				switch (num)
				{
				case 1:
					num = ((num9 <= (1)) ? 0 : 6);
					continue;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0168;
				case 20:
					num = ((((Node)(fromNode)).outConnections.Count != (1)) ? 4 : 25);
					continue;
				case 0:
					if (num9 == (1))
					{
						return result;
					}
					num = 15;
					continue;
				case 17:
					obj10 = obj11;
					num5 = num6;
					obj12 = obj13;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0429;
				case 22:
					Log.LogWarning((string)(obj8), (num3), (string)(obj9), (num4));
					return null;
				case 3:
					obj7 = null;
					goto IL_03f3;
				case 24:
					obj7 = ((Connection)(connection2)).targetNode;
					goto IL_03f3;
				case 18:
					obj3 = null;
					goto IL_03c9;
				case 26:
					num9 = ExprUtility.Add((num9), (ExprUtility.Xor((-2097817526), (-2097817525))));
					result = flowNode;
					goto IL_026c;
				case 16:
					if (((Node)(fromNode)).outConnections.Count != 0)
					{
						num = 20;
						continue;
					}
					goto IL_02b3;
				case 12:
					if (PhoneSkipHelper.IsSkipDefaultNode((Node)(flowNode)))
					{
						num = 26;
						continue;
					}
					goto IL_026c;
				case 13:
					return obj5 as FlowNode;
				case 4:
					result = null;
					num9 = 0;
					num2 = 0;
					goto IL_0168;
				case 9:
					obj14 = ((Connection)(connection4)).targetNode;
					goto IL_0459;
				case 11:
					obj3 = ((Connection)(connection6)).targetNode;
					goto IL_03c9;
				case 19:
					obj10 = obj11;
					num5 = num6;
					obj12 = obj13;
					num7 = ((Story)(story2)).StoryId;
					goto IL_0429;
				case 8:
					num = ((num2 >= ((Node)(fromNode)).outConnections.Count) ? 1 : 23);
					continue;
				case 14:
					obj14 = null;
					goto IL_0459;
				case 6:
				{
					int num8 = num9;
					string name = fromNode.GetType().Name;
					Story story = ((Node)(fromNode)).GraphAgent<Story>();
					if (story == null)
					{
						story2 = story;
						obj13 = name;
						num6 = num8;
						obj11 = "[PhoneSkipHelper] 配置错误：当前节点有 {0} 个分支都勾选了「跳过时作为默认选项」，无法确定跳过通路，终止模拟。节点类型: {1}  剧情id {2}";
						num = 17;
					}
					else
					{
						story2 = story;
						obj13 = name;
						num6 = num8;
						obj11 = "[PhoneSkipHelper] 配置错误：当前节点有 {0} 个分支都勾选了「跳过时作为默认选项」，无法确定跳过通路，终止模拟。节点类型: {1}  剧情id {2}";
						num = 19;
					}
					continue;
				}
				case 25:
				{
					Connection connection5 = ((Node)(fromNode)).outConnections[ExprUtility.Multiply((-1691519837), (0))];
					if (connection5 == null)
					{
						connection6 = connection5;
						num = 18;
					}
					else
					{
						connection6 = connection5;
						num = 11;
					}
					continue;
				}
				case 15:
				{
					Connection connection3 = ((Node)(fromNode)).outConnections[0];
					if (connection3 == null)
					{
						connection4 = connection3;
						num = 14;
					}
					else
					{
						connection4 = connection3;
						num = 9;
					}
					continue;
				}
				case 10:
					if (obj6 != null)
					{
						num = 16;
						continue;
					}
					goto IL_02b3;
				case 21:
					flowNode = obj4 as FlowNode;
					if (flowNode != null)
					{
						num = 12;
						continue;
					}
					goto IL_026c;
				case 23:
				{
					Connection connection = ((Node)(fromNode)).outConnections[num2];
					if (connection == null)
					{
						connection2 = connection;
						num = 3;
					}
					else
					{
						connection2 = connection;
						num = 24;
					}
					continue;
				}
				case 2:
					{
						return obj2 as FlowNode;
					}
					IL_026c:
					num = 7;
					continue;
					IL_03c9:
					obj5 = obj3;
					num = 13;
					continue;
					IL_03f3:
					obj4 = obj7;
					num = 21;
					continue;
					IL_0429:
					num4 = num7;
					obj9 = obj12;
					num3 = num5;
					obj8 = obj10;
					num = 22;
					continue;
					IL_0459:
					obj2 = obj14;
					num = 2;
					continue;
					IL_02b3:
					return null;
					IL_0168:
					num = 8;
					continue;
				}
				break;
			}
			obj = ((Node)(fromNode)).outConnections;
			goto IL_039f;
			IL_039f:
			obj6 = obj;
			num = 10;
			goto IL_000c;
		}

		private static int FindDefaultChoiceIndex(SendPhoneMsgNode node)
		{
			int num = 10;
			List<int> list = default;
			FlowNode flowNode = default;
			int num2 = default;
			Connection connection2 = default;
			Node node2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 18:
					list.Add(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_012a;
				case 8:
					num = ((((Node)(flowNode)).outConnections.Count > (1)) ? 5 : 19);
					break;
				case 9:
					Log.LogWarning((string)("[PhoneSkipHelper] 配置错误：当前节点有 {0} 个选项分支都勾选了「跳过时作为默认选项」！请检查剧情配置。"), (list.Count));
					return -1;
				case 1:
					return 0;
				case 14:
					if (list.Count == 0)
					{
						num = 18;
						break;
					}
					goto IL_012a;
				case 11:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01e7;
				case 2:
					obj2 = null;
					goto IL_02ed;
				case 15:
					num = ((num2 >= ((Node)(flowNode)).outConnections.Count) ? 14 : 13);
					break;
				case 19:
					return 0;
				case 0:
					num = ((list.Count <= (1)) ? 17 : 9);
					break;
				case 4:
					obj2 = ((Connection)(connection2)).targetNode;
					goto IL_02ed;
				case 7:
					if (((Node)(flowNode)).outConnections != null)
					{
						num = 8;
						break;
					}
					goto IL_015a;
				case 16:
					if (PhoneSkipHelper.IsSkipDefaultNode((Node)(node2)))
					{
						num = 12;
						break;
					}
					goto IL_0281;
				case 13:
				{
					Connection connection = ((Node)(flowNode)).outConnections[num2];
					if (connection == null)
					{
						connection2 = connection;
						num = 2;
					}
					else
					{
						connection2 = connection;
						num = 4;
					}
					break;
				}
				case 5:
					list = new List<int>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01e7;
				default:
					flowNode = node;
					if (flowNode != null)
					{
						num = 7;
						break;
					}
					goto IL_015a;
				case 12:
					list.Add(num2);
					goto IL_0281;
				case 6:
					return list[0];
				case 20:
					node2 = (Node)obj;
					if (node2 != null)
					{
						num = 16;
						break;
					}
					goto IL_0281;
				case 17:
					num = ((list.Count != (1)) ? 3 : 6);
					break;
				case 3:
					{
						return 0;
					}
					IL_02ed:
					obj = obj2;
					num = 20;
					break;
					IL_01e7:
					num = 15;
					break;
					IL_0281:
					num = 11;
					break;
					IL_015a:
					num = 1;
					break;
					IL_012a:
					num = 0;
					break;
				}
			}
		}

		private static void CollectSkipNodes(Node node, List<Node> result, HashSet<Node> visited)
		{
			if (node == null)
			{
				return;
			}
			FlowNode flowNode = default;
						goto __obf_state_243_default;
			__obf_state_243_default:
				if (((HashSet<Node>)(visited)).Contains((Node)(node)))
				{
					return;
				}
				goto __obf_state_243_3;
			__obf_state_243_0:
				if (((Node)(flowNode)).outConnections != null)
				{
					goto __obf_state_243_2;
				}
				return;
			__obf_state_243_3:
				((HashSet<Node>)(visited)).Add((Node)(node));
				result.Add(node);
				flowNode = node as FlowNode;
				if (flowNode != null)
				{
					goto __obf_state_243_0;
				}
				return;
			__obf_state_243_2:
				PhoneSkipHelper.CollectSkipNodesWithBranch((FlowNode)(flowNode), (List<Node>)(result), (HashSet<Node>)(visited));
				return;


		}

		private static void SendNodeMessage(Node node)
		{
			int num = 5;
			SendPhoneRenameNode sendPhoneRenameNode = default;
			int num2 = default;
			SendPhoneMsgNode sendPhoneMsgNode = default;
			ChatItemData chatItemData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene2 = YIUIComponent.ClientScene;
					Evt_PhoneRename evt_PhoneRename = new Evt_PhoneRename
					{
						RenameId = sendPhoneRenameNode.RenameId,
						GroupId = sendPhoneRenameNode.GroupId
					};
					TraceRt.ViewEnter((37319794));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_PhoneRename));
					TraceRt.ViewExit();
					Log.LogInfo((string)("[PhoneSkipHelper] 已发送跳过改名: GroupId={0}, RenameId={1}"), (sendPhoneRenameNode.GroupId), (sendPhoneRenameNode.RenameId));
					return;
				}
				case 2:
					num2 = PhoneSkipHelper.FindDefaultChoiceIndex((SendPhoneMsgNode)(sendPhoneMsgNode));
					if (num2 >= 0)
					{
						num = 6;
						break;
					}
					return;
				default:
					sendPhoneMsgNode = node as SendPhoneMsgNode;
					num = ((sendPhoneMsgNode != null) ? 7 : 8);
					break;
				case 6:
					PhoneSkipHelper.SendPlayerChoice((SendPhoneMsgNode)(sendPhoneMsgNode), (num2));
					return;
				case 7:
					chatItemData = PhoneSkipHelper.CreateChatItemData((SendPhoneMsgNode)(sendPhoneMsgNode));
					if (chatItemData != null)
					{
						num = 0;
						break;
					}
					goto IL_010c;
				case 0:
				{
					chatItemData.IsRead = (byte)(1) != 0;
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_SendChatInfoToMe evt_SendChatInfoToMe = new Evt_SendChatInfoToMe
					{
						chatInfo = new ChatInfo
						{
							chatItemData = chatItemData,
							chatOptionItemDatas = new List<ChatOptionItemData>()
						}
					};
					TraceRt.ViewEnter((ExprUtility.Add((2146727121), (-1634929267))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SendChatInfoToMe));
					TraceRt.ViewExit();
					Log.LogInfo((string)("[PhoneSkipHelper] 已发送跳过消息: type={0}, UID={1}, senderID={2}"), (string)(sendPhoneMsgNode.GetType().Name), (((Node)(sendPhoneMsgNode)).GetUID64()), (sendPhoneMsgNode.senderID));
					goto IL_010c;
				}
				case 8:
					sendPhoneRenameNode = node as SendPhoneRenameNode;
					if (sendPhoneRenameNode != null)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					if (sendPhoneMsgNode.choiceIds != null)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					{
						if (sendPhoneMsgNode.choiceIds.Count > 0)
						{
							num = 2;
							break;
						}
						return;
					}
					IL_010c:
					num = 3;
					break;
				}
			}
		}

		private unsafe static void SendNodeMessageList(List<Node> nodes)
		{
			int num = 1;
			Evt_SaveChatInfoToMe evt_SaveChatInfoToMe = default;
			StoryComponent storyComponent = default;
			StoryPhoneComponent storyPhoneComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					evt_SaveChatInfoToMe = new Evt_SaveChatInfoToMe
					{
						chatInfo = new List<ChatInfo>()
					};
					storyComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<StoryComponent>();
					if (storyComponent != null)
					{
						num = 2;
						break;
					}
					goto IL_0095;
				case 2:
				{
					StoryComponent storyComponent2 = storyComponent;
					TraceRt.ViewEnter((ExprUtility.Xor((-542135151), (-759193457))));
					StoryPhoneComponent storyPhoneComponent2 = ((Entity)(storyComponent2)).GetOrAddComponent<StoryPhoneComponent>();
					TraceRt.ViewExit();
					storyPhoneComponent = storyPhoneComponent2;
					if (storyPhoneComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_0095;
				}
				case 0:
					PhoneSkipHelper.AddCharInfoInList((Node)(((StoryPhoneComponent)(storyPhoneComponent)).CurrentPhoneNode), ref *(List<ChatInfo>*)((UIntPtr)(&evt_SaveChatInfoToMe.chatInfo)), (((byte)(1))) != 0);
					goto IL_0095;
				case 3:
					{
						List<Node>.Enumerator enumerator = nodes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0133:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00f2;
									}
									PhoneSkipHelper.AddCharInfoInList((Node)(enumerator.Current), ref *(List<ChatInfo>*)((UIntPtr)(&evt_SaveChatInfoToMe.chatInfo)), (((byte)(1))) != 0);
									goto IL_0133;
									continue;
									end_IL_00f2:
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
						switch (0)
						{
						}
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_SaveChatInfoToMe evt_SaveChatInfoToMe2 = evt_SaveChatInfoToMe;
						TraceRt.ViewEnter((ExprUtility.Xor((368343637), (56776983))));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SaveChatInfoToMe2));
						TraceRt.ViewExit();
						return;
					}
					IL_0095:
					num = 3;
					break;
				}
			}
		}

		private static void AddCharInfoInList(Node node, ref List<ChatInfo> chatInfo, bool isSave = false)
		{
			int num = 4;
			SendMsgChangeNode sendMsgChangeNode = default;
			ulong result = default;
			ulong changeMsgId = default;
			long num2 = default;
			PhoneTxt phoneTxt = default;
			PhoneTxt phoneTxt2 = default;
			ChatInfo current = default;
			while (true)
			{
				long num3;
				PhoneTxt phoneTxt3;
				switch (num)
				{
				case 2:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0135;
				case 1:
				{
					int changeTextId = sendMsgChangeNode.changeTextId;
					TraceRt.ViewEnter((270142187));
					phoneTxt3 = (PhoneTxt)(changeTextId);
					TraceRt.ViewExit();
					goto IL_0143;
				}
				default:
					sendMsgChangeNode = node as SendMsgChangeNode;
					if (sendMsgChangeNode != null)
					{
						num = 3;
						continue;
					}
					num = 11;
					break;
				case 0:
				{
					string text = Lang.GetPhoneText((sendMsgChangeNode.changeTextId), (((byte)(0))) != 0);
					TraceRt.ViewEnter((65889678));
					phoneTxt3 = (PhoneTxt)(string)(text);
					TraceRt.ViewExit();
					goto IL_0143;
				}
				case 3:
					if (!ulong.TryParse(sendMsgChangeNode.changeMsgId, out result))
					{
						num = 2;
						continue;
					}
					num3 = (long)result;
					goto IL_0135;
				case 5:
					changeMsgId = (ulong)num2;
					num = (Lang.IsPhoneTextPureString((sendMsgChangeNode.changeTextId), (((byte)(0))) != 0) ? 1 : 0);
					continue;
				case 6:
					{
						phoneTxt = phoneTxt2;
						List<ChatInfo>.Enumerator enumerator = chatInfo.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0198:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										current.chatItemData.PhoneMsg = phoneTxt;
										goto end_IL_0167;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0167;
									}
									current = enumerator.Current;
									if (current.chatItemData.ID == result)
									{
										num = 0;
										continue;
									}
									goto IL_0198;
									continue;
									end_IL_0167:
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
						num = 9;
						break;
					}
					IL_0135:
					num2 = num3;
					num = 5;
					continue;
					IL_0143:
					phoneTxt2 = phoneTxt3;
					num = 6;
					continue;
				}
				break;
			}
			SendPhoneMsgNode sendPhoneMsgNode = default;
			int num5 = default;
			ChatItemData chatItemData = default;
			SendPhoneRenameNode sendPhoneRenameNode = default;
			IStoryBranch storyBranch = default;
			int num4 = default;
			ChatInfo chatInfo2 = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 11:
					sendPhoneMsgNode = node as SendPhoneMsgNode;
					num = ((sendPhoneMsgNode != null) ? 12 : 19);
					break;
				case 14:
					if (num5 < sendPhoneMsgNode.sendChoices.Count)
					{
						num = 4;
						break;
					}
					return;
				case 17:
					if (chatItemData.directory.FriendId == PhoneCommon.SelfId)
					{
						num = 21;
						break;
					}
					goto IL_050c;
				case 6:
					chatInfo.Add(new ChatInfo
					{
						chatItemData = chatItemData,
						chatOptionItemDatas = new List<ChatOptionItemData>()
					});
					Log.LogInfo((string)("[PhoneSkipHelper] 已发送跳过消息: type={0}, UID={1}, senderID={2}"), (string)(sendPhoneMsgNode.GetType().Name), (((Node)(sendPhoneMsgNode)).GetUID64()), (sendPhoneMsgNode.senderID));
					goto IL_0416;
				case 4:
					if (sendPhoneMsgNode.sendChoices[num5])
					{
						num = 13;
						break;
					}
					return;
				case 15:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_PhoneRename evt_PhoneRename = new Evt_PhoneRename
					{
						RenameId = sendPhoneRenameNode.RenameId,
						GroupId = sendPhoneRenameNode.GroupId
					};
					TraceRt.ViewEnter((333132178));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_PhoneRename));
					TraceRt.ViewExit();
					Log.LogInfo((string)("[PhoneSkipHelper] 已发送跳过改名: GroupId={0}, RenameId={1}"), (sendPhoneRenameNode.GroupId), (sendPhoneRenameNode.RenameId));
					return;
				}
				case 0:
					storyBranch = node as IStoryBranch;
					if (storyBranch != null)
					{
						num = 7;
						break;
					}
					return;
				case 2:
					if (num4 == 0)
					{
						num = 18;
						break;
					}
					goto IL_0416;
				case 5:
					if (sendPhoneMsgNode.sendChoices != null)
					{
						num = 14;
						break;
					}
					return;
				default:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene2 = YIUIComponent.ClientScene;
					Evt_MsgChange evt_MsgChange = new Evt_MsgChange
					{
						ChangeMsgId = changeMsgId,
						NewMsg = phoneTxt,
						NeedConfirmSeen = ((byte)(0) != 0)
					};
					TraceRt.ViewEnter((512805139));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_MsgChange));
					TraceRt.ViewExit();
					Log.LogInfo((string)("[PhoneSkipHelper] 已发送跳过消息变更: UID={0}, changeMsgId={1}"), (((Node)(sendMsgChangeNode)).GetUID64()), (string)(sendMsgChangeNode.changeMsgId));
					return;
				}
				case 20:
					chatItemData.isSendOver = (byte)(1) != 0;
					goto IL_04a8;
				case 19:
					sendPhoneRenameNode = node as SendPhoneRenameNode;
					num = ((sendPhoneRenameNode == null) ? 0 : 15);
					break;
				case 12:
					chatItemData = PhoneSkipHelper.CreateChatItemData((SendPhoneMsgNode)(sendPhoneMsgNode));
					if (chatItemData != null)
					{
						num = 17;
						break;
					}
					goto IL_0416;
				case 10:
					num6 = 0;
					goto IL_0684;
				case 22:
					if (sendPhoneMsgNode.choiceIds != null)
					{
						num = 8;
						break;
					}
					return;
				case 1:
					num5 = PhoneSkipHelper.FindDefaultChoiceIndex((SendPhoneMsgNode)(sendPhoneMsgNode));
					if (num5 >= 0)
					{
						num = 5;
						break;
					}
					return;
				case 3:
					num6 = ((sendPhoneMsgNode.choiceIds.Count > 0) ? 1 : 0);
					goto IL_0684;
				case 13:
					chatInfo2 = PhoneSkipHelper.GetPlayerChoice((SendPhoneMsgNode)(sendPhoneMsgNode), (num5), ((isSave ? ((byte)1) : ((byte)0))) != 0);
					if (chatInfo2 != null)
					{
						num = 16;
						break;
					}
					return;
				case 8:
					if (sendPhoneMsgNode.choiceIds.Count > 0)
					{
						num = 1;
						break;
					}
					return;
				case 7:
					((Story)(((Node)(node)).GraphAgent<Story>())).StoryFinishInfo.BranchId = ((IStoryBranch)(storyBranch)).BranchID;
					return;
				case 16:
					chatInfo.Add(chatInfo2);
					return;
				case 21:
					if (sendPhoneMsgNode.choiceIds != null)
					{
						num = 3;
						break;
					}
					goto IL_050c;
				case 18:
					{
						chatItemData.IsRead = (byte)(1) != 0;
						if (isSave)
						{
							num = 20;
							break;
						}
						goto IL_04a8;
					}
					IL_050c:
					num = 10;
					break;
					IL_0684:
					num4 = num6;
					num = 2;
					break;
					IL_0416:
					num = 22;
					break;
					IL_04a8:
					num = 6;
					break;
				}
			}
		}

		private static void SendPlayerChoice(SendPhoneMsgNode node, int choiceIndex)
		{
			int num = 2;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 0:
					num6 = node.toID;
					goto IL_00f2;
				case 3:
					Log.LogWarning((string)("[PhoneSkipHelper] 找不到选项文本配置: choiceId={0}"), (num5));
					return;
				case 4:
				{
					TbPhoneText tbPhoneText = ((Tables)(CfgManager.tables)).TbPhoneText;
					num5 = node.choiceIds[choiceIndex];
					num = ((((TbPhoneText)(tbPhoneText)).GetOrDefault((num5)) != null) ? 1 : 3);
					break;
				}
				case 1:
					if (node.senderID != PhoneCommon.SelfId)
					{
						num6 = node.senderID;
						goto IL_00f2;
					}
					num = 0;
					break;
				default:
					if (node.choiceIds == null)
					{
						return;
					}
					num = 6;
					break;
				case 6:
					if (choiceIndex < node.choiceIds.Count)
					{
						num = 4;
						break;
					}
					return;
				case 5:
					{
						int num2 = num3;
						ChatItemData chatItemData = new ChatItemData
						{
							directory = new DirectoryFriend
							{
								DirectoryId = num2,
								FriendId = PhoneCommon.SelfId,
								To = num2
							},
							ID = (((Node)(node)).GetUID64() | (uint)choiceIndex),
							IsRead = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
							ItemType = (ChatItemType)(0)
						};
						int num4 = num5;
						TraceRt.ViewEnter((218092711));
						PhoneTxt phoneMsg = (PhoneTxt)(num4);
						TraceRt.ViewExit();
						chatItemData.PhoneMsg = phoneMsg;
						ChatItemData chatItemData2 = chatItemData;
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_SendChatInfoToMe evt_SendChatInfoToMe = new Evt_SendChatInfoToMe
						{
							chatInfo = new ChatInfo
							{
								chatItemData = chatItemData2,
								chatOptionItemDatas = new List<ChatOptionItemData>()
							}
						};
						TraceRt.ViewEnter((510655600));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SendChatInfoToMe));
						TraceRt.ViewExit();
						Log.LogInfo((string)("[PhoneSkipHelper] 已发送玩家默认选择: choiceIndex={0}, choiceId={1}, text={2}"), (choiceIndex), (num5), (string)(Lang.GetText((num5), (((byte)(0))) != 0)));
						return;
					}
					IL_00f2:
					num3 = num6;
					num = 5;
					break;
				}
			}
		}

		private static ChatInfo GetPlayerChoice(SendPhoneMsgNode node, int choiceIndex, bool isSave = false)
		{
			int num = 9;
			object obj5 = default;
			int num12 = default;
			Story story = default;
			object obj2 = default;
			int num5 = default;
			object obj3 = default;
			int num10 = default;
			int num8 = default;
			object obj7 = default;
			int num14 = default;
			int num3 = default;
			while (true)
			{
				object obj4;
				int num11;
				int num9;
				object obj;
				int num6;
				int num7;
				switch (num)
				{
				case 1:
					obj4 = obj5;
					num11 = num12;
					num9 = ((Story)(story)).LogicID;
					goto IL_01dc;
				case 8:
					if (choiceIndex < node.choiceIds.Count)
					{
						num = 0;
						break;
					}
					goto IL_0130;
				case 5:
					obj = obj2;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01ac;
				case 11:
					if (story == null)
					{
						obj2 = "[PhoneSkipHelper] 找不到选项文本配置: storyId={0}, logicId={1}, nodeUID={2}, choiceIndex={3}, choiceId={4}";
						num = 5;
					}
					else
					{
						obj2 = "[PhoneSkipHelper] 找不到选项文本配置: storyId={0}, logicId={1}, nodeUID={2}, choiceIndex={3}, choiceId={4}";
						num = 4;
					}
					break;
				default:
					if (node.choiceIds != null)
					{
						num = 8;
						break;
					}
					goto IL_0130;
				case 0:
				{
					story = ((Node)(node)).GraphAgent<Story>();
					TbPhoneText tbPhoneText = ((Tables)(CfgManager.tables)).TbPhoneText;
					num5 = node.choiceIds[choiceIndex];
					num = ((((TbPhoneText)(tbPhoneText)).GetOrDefault((num5)) == null) ? 11 : 10);
					break;
				}
				case 7:
					Log.LogError((string)(obj3), (num10), (num8), (((Node)(node)).GetUID64()), (choiceIndex), (num5));
					return null;
				case 12:
				{
					object obj6 = obj7;
					int num13 = num14;
					if (story == null)
					{
						num12 = num13;
						obj5 = obj6;
						num = 2;
					}
					else
					{
						num12 = num13;
						obj5 = obj6;
						num = 1;
					}
					break;
				}
				case 2:
					obj4 = obj5;
					num11 = num12;
					num9 = 0;
					goto IL_01dc;
				case 6:
					num7 = node.toID;
					goto IL_01ee;
				case 10:
					if (node.senderID != PhoneCommon.SelfId)
					{
						num7 = node.senderID;
						goto IL_01ee;
					}
					num = 6;
					break;
				case 4:
					obj = obj2;
					num6 = ((Story)(story)).StoryId;
					goto IL_01ac;
				case 3:
					{
						int num2 = num3;
						ChatItemData chatItemData = new ChatItemData
						{
							directory = new DirectoryFriend
							{
								DirectoryId = num2,
								FriendId = PhoneCommon.SelfId,
								To = num2
							},
							ID = (((Node)(node)).GetUID64() | (uint)choiceIndex),
							IsRead = ((byte)(1) != 0),
							ItemType = (ChatItemType)(0)
						};
						int num4 = num5;
						TraceRt.ViewEnter((107251995));
						PhoneTxt phoneMsg = (PhoneTxt)(num4);
						TraceRt.ViewExit();
						chatItemData.PhoneMsg = phoneMsg;
						chatItemData.isSendOver = isSave;
						chatItemData.immortal = ((Story)(story)).IsImmortalPhoneStory();
						ChatItemData chatItemData2 = chatItemData;
						Log.LogInfo((string)("[PhoneSkipHelper] 已发送玩家默认选择: choiceIndex={0}, choiceId={1}, text={2}"), (choiceIndex), (num5), (string)(Lang.GetText((num5), (((byte)(0))) != 0)));
						return new ChatInfo
						{
							chatItemData = chatItemData2,
							chatOptionItemDatas = new List<ChatOptionItemData>()
						};
					}
					IL_01dc:
					num8 = num9;
					num10 = num11;
					obj3 = obj4;
					num = 7;
					break;
					IL_01ee:
					num3 = num7;
					num = 3;
					break;
					IL_01ac:
					num14 = num6;
					obj7 = obj;
					num = 12;
					break;
					IL_0130:
					return null;
				}
			}
		}

		private static ChatItemData CreateChatItemData(SendPhoneMsgNode node)
		{
			int num = 9;
			ChatItemData chatItemData = default;
			SendTextNode sendTextNode = default;
			SendLinkNode sendLinkNode = default;
			SendImageNode sendImageNode = default;
			ImageMessageData imageMessageData = default;
			LinkMessageData linkMessageData = default;
			int num15 = default;
			int num14 = default;
			int result2 = default;
			int num16 = default;
			int num17 = default;
			int num6 = default;
			DirectoryFriend directoryFriend = default;
			int num3 = default;
			DirectoryFriend directoryFriend2 = default;
			DirectoryFriend directoryFriend3 = default;
			int num10 = default;
			SendWithdrawNode sendWithdrawNode = default;
			TextMessageData textMessageData = default;
			int num13 = default;
			int num12 = default;
			List<ulong> list = default;
			ulong result = default;
			while (true)
			{
				int num7;
				int num8;
				int num4;
				int num5;
				int num9;
				int num11;
				switch (num)
				{
				default:
				{
					Story story = ((Node)(node)).GraphAgent<Story>();
					chatItemData = new ChatItemData
					{
						directory = ((SendPhoneMsgNode)(node)).CreateDirectoryFriend(),
						ID = ((Node)(node)).GetUID64(),
						IsRead = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
						Reject = node.reject,
						immortal = ((Story)(story)).IsImmortalPhoneStory()
					};
					sendTextNode = node as SendTextNode;
					num = ((sendTextNode == null) ? 8 : 16);
					continue;
				}
				case 18:
				{
					ChatItemData chatItemData7 = chatItemData;
					int phoneTextID2 = sendTextNode.phoneTextID;
					TraceRt.ViewEnter((0x63A085B2 ^ 1826529467));
					PhoneTxt phoneMsg3 = (PhoneTxt)(phoneTextID2);
					TraceRt.ViewExit();
					chatItemData7.PhoneMsg = phoneMsg3;
					break;
				}
				case 27:
				{
					ChatItemData chatItemData2 = chatItemData;
					string text = Lang.GetPhoneText((sendTextNode.phoneTextID), (((byte)(0))) != 0);
					TraceRt.ViewEnter((439180990));
					PhoneTxt phoneMsg = (PhoneTxt)(string)(text);
					TraceRt.ViewExit();
					chatItemData2.PhoneMsg = phoneMsg;
					break;
				}
				case 6:
					sendLinkNode = node as SendLinkNode;
					num = ((sendLinkNode != null) ? 13 : 11);
					continue;
				case 7:
					chatItemData.Img = sendImageNode.imagePath;
					break;
				case 20:
					chatItemData.Img = SendImageNode.ResolveRuntimeImagePath((EImageSource)((int)sendImageNode.imageSource), (string)(((ImageMessageData)(imageMessageData)).Image));
					break;
				case 15:
					chatItemData.ItemType = (ChatItemType)ExprUtility.Xor((-2097817526), (-2097817525));
					num = (sendImageNode.useMessageGroup ? 25 : 7);
					continue;
				case 19:
				{
					ChatItemData chatItemData8 = chatItemData;
					string text6 = Lang.GetPhoneText((((LinkMessageData)(linkMessageData)).TitleId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					TraceRt.ViewEnter((387421593));
					PhoneTxt titleTxt2 = (PhoneTxt)(string)(text6);
					TraceRt.ViewExit();
					chatItemData8.titleTxt = titleTxt2;
					ChatItemData chatItemData9 = chatItemData;
					string text7 = Lang.GetPhoneText((((LinkMessageData)(linkMessageData)).ContentId), (((byte)(0))) != 0);
					TraceRt.ViewEnter((397197592));
					PhoneTxt shareTxt2 = (PhoneTxt)(string)(text7);
					TraceRt.ViewExit();
					chatItemData9.ShareTxt = shareTxt2;
					ChatItemData chatItemData10 = chatItemData;
					string text8 = Lang.GetPhoneText((((LinkMessageData)(linkMessageData)).ShareSourceID), (((byte)(0))) != 0);
					TraceRt.ViewEnter((ExprUtility.Xor((-2052151304), (-1877594841))));
					PhoneTxt shareSourceTxt2 = (PhoneTxt)(string)(text8);
					TraceRt.ViewExit();
					chatItemData10.ShareSourceTxt = shareSourceTxt2;
					chatItemData.Img = ((LinkMessageData)(linkMessageData)).LinkImagePath;
					chatItemData.ShareSourceImg = ((LinkMessageData)(linkMessageData)).ShareSourceImagePath;
					chatItemData.linkPreviewImg = ((LinkMessageData)(linkMessageData)).LinkPreviewImg;
					chatItemData.linkLoadTime = ((LinkMessageData)(linkMessageData)).LinkLoadTime;
					break;
				}
				case 12:
					linkMessageData = PhoneMessageConditionBridge.ParseContentByMessageGroupId<LinkMessageData>((num15), (num14));
					if (linkMessageData != null)
					{
						num = 19;
						continue;
					}
					break;
				case 25:
					if (int.TryParse(sendImageNode.imagePath, out result2))
					{
						num = 26;
						continue;
					}
					break;
				case 2:
					imageMessageData = PhoneMessageConditionBridge.ParseContentByMessageGroupId<ImageMessageData>((num16), (num17));
					if (imageMessageData != null)
					{
						num = 20;
						continue;
					}
					break;
				case 3:
					num7 = num6;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07cd;
				case 16:
					chatItemData.ItemType = (ChatItemType)ExprUtility.Multiply((-1691519837), (0));
					num = (sendTextNode.useMessageGroup ? 0 : 5);
					continue;
				case 26:
				{
					int num2 = result2;
					DirectoryFriend directory = chatItemData.directory;
					if (directory == null)
					{
						directoryFriend = directory;
						num3 = num2;
						num = 21;
					}
					else
					{
						directoryFriend = directory;
						num3 = num2;
						num = 4;
					}
					continue;
				}
				case 4:
					num4 = num3;
					num5 = directoryFriend.DirectoryId;
					goto IL_079d;
				case 5:
					num = ((!Lang.IsPhoneTextPureString((sendTextNode.phoneTextID), (((byte)(0))) != 0)) ? 27 : 18);
					continue;
				case 14:
					num7 = num6;
					num8 = directoryFriend2.DirectoryId;
					goto IL_07cd;
				case 1:
				{
					ChatItemData chatItemData4 = chatItemData;
					string text3 = Lang.GetPhoneText((sendLinkNode.titleID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					TraceRt.ViewEnter((450393045));
					PhoneTxt titleTxt = (PhoneTxt)(string)(text3);
					TraceRt.ViewExit();
					chatItemData4.titleTxt = titleTxt;
					ChatItemData chatItemData5 = chatItemData;
					string text4 = Lang.GetPhoneText((sendLinkNode.contentID), (((byte)(0))) != 0);
					TraceRt.ViewEnter((271092553 ^ 0xA7CD97F));
					PhoneTxt shareTxt = (PhoneTxt)(string)(text4);
					TraceRt.ViewExit();
					chatItemData5.ShareTxt = shareTxt;
					ChatItemData chatItemData6 = chatItemData;
					string text5 = Lang.GetPhoneText((sendLinkNode.shareSourceID), (((byte)(0))) != 0);
					TraceRt.ViewEnter((303205720 ^ 0x1EAAC767));
					PhoneTxt shareSourceTxt = (PhoneTxt)(string)(text5);
					TraceRt.ViewExit();
					chatItemData6.ShareSourceTxt = shareSourceTxt;
					chatItemData.Img = sendLinkNode.linkImagePath;
					chatItemData.linkLoadTime = sendLinkNode.linkLoadTime;
					chatItemData.linkPreviewImg = sendLinkNode.linkPreviewImg;
					chatItemData.ShareSourceImg = sendLinkNode.shareSourceImagePath;
					break;
				}
				case 0:
				{
					int phoneTextID = sendTextNode.phoneTextID;
					DirectoryFriend directory3 = chatItemData.directory;
					if (directory3 == null)
					{
						directoryFriend3 = directory3;
						num10 = phoneTextID;
						num = 17;
					}
					else
					{
						directoryFriend3 = directory3;
						num10 = phoneTextID;
						num = 23;
					}
					continue;
				}
				case 11:
					sendWithdrawNode = node as SendWithdrawNode;
					if (sendWithdrawNode != null)
					{
						num = 10;
						continue;
					}
					num = 1;
					goto IL_0894;
				case 28:
				{
					ChatItemData chatItemData3 = chatItemData;
					string text2 = ((TextMessageData)(textMessageData)).Content;
					TraceRt.ViewEnter((367126434));
					PhoneTxt phoneMsg2 = (PhoneTxt)(string)(text2);
					TraceRt.ViewExit();
					chatItemData3.PhoneMsg = phoneMsg2;
					break;
				}
				case 24:
					textMessageData = PhoneMessageConditionBridge.ParseContentByMessageGroupId<TextMessageData>((num13), (num12));
					if (textMessageData != null)
					{
						num = 28;
						continue;
					}
					break;
				case 23:
					num9 = num10;
					num11 = directoryFriend3.DirectoryId;
					goto IL_076d;
				case 17:
					num9 = num10;
					num11 = 0;
					goto IL_076d;
				case 22:
				{
					int messageGroupID = sendLinkNode.messageGroupID;
					DirectoryFriend directory2 = chatItemData.directory;
					if (directory2 == null)
					{
						directoryFriend2 = directory2;
						num6 = messageGroupID;
						num = 3;
					}
					else
					{
						directoryFriend2 = directory2;
						num6 = messageGroupID;
						num = 14;
					}
					continue;
				}
				case 13:
					chatItemData.ItemType = (ChatItemType)3;
					chatItemData.linkType = (int)sendLinkNode.linkType;
					num = (sendLinkNode.useMessageGroup ? 22 : 1);
					continue;
				case 8:
					sendImageNode = node as SendImageNode;
					num = ((sendImageNode == null) ? 6 : 15);
					continue;
				case 21:
					num4 = num3;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_079d;
				case 10:
					{
						chatItemData.ItemType = (ChatItemType)5;
						list = new List<ulong>();
						List<string>.Enumerator enumerator = sendWithdrawNode.withdrawIDstrs.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0857:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0806;
										}
										num = 0;
										continue;
									case 2:
										list.Add(result);
										break;
									default:
										if (ulong.TryParse(enumerator.Current, out result))
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_0857;
									continue;
									end_IL_0806:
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
						num = 0;
						goto IL_0894;
					}
					IL_076d:
					num12 = num11;
					num13 = num9;
					num = 24;
					continue;
					IL_07cd:
					num14 = num8;
					num15 = num7;
					num = 12;
					continue;
					IL_0894:
					switch (num)
					{
					case 1:
						Log.LogWarning((string)("[PhoneSkipHelper] 未知的手机消息节点类型: {0}"), (string)(node.GetType().Name));
						return null;
					}
					chatItemData.WithdrawMsgIds = list.ToArray();
					break;
					IL_079d:
					num17 = num5;
					num16 = num4;
					num = 2;
					continue;
				}
				break;
			}
			return chatItemData;
		}

		private unsafe static void SaveAllDirectoryChats(List<Node> nodes)
		{
			switch (0)
			{
			default:
			{
				HashSet<int> hashSet = new HashSet<int>();
				List<Node>.Enumerator enumerator = nodes.GetEnumerator();
				try
				{
					SendPhoneMsgNode sendPhoneMsgNode = default;
					while (true)
					{
						IL_006d:
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (sendPhoneMsgNode.senderID != PhoneCommon.SelfId)
								{
									num = 6;
									continue;
								}
								goto IL_0102;
							case 5:
								if (sendPhoneMsgNode.toID != PhoneCommon.SelfId)
								{
									num = 0;
									continue;
								}
								break;
							default:
								sendPhoneMsgNode = enumerator.Current as SendPhoneMsgNode;
								if (sendPhoneMsgNode != null)
								{
									num = 3;
									continue;
								}
								break;
							case 4:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0036;
								}
								num = 1;
								continue;
							case 6:
								((HashSet<int>)(hashSet)).Add((sendPhoneMsgNode.senderID));
								goto IL_0102;
							case 0:
								((HashSet<int>)(hashSet)).Add((sendPhoneMsgNode.toID));
								break;
							case 2:
								{
									if (sendPhoneMsgNode.toID > ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 5;
										continue;
									}
									break;
								}
								IL_0102:
								num = 2;
								continue;
							}
							goto IL_006d;
							continue;
							end_IL_0036:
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
				switch (0)
				{
				default:
				{
					HashSet<int>.Enumerator enumerator2 = hashSet.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!((HashSet<int>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								}
								break;
							}
							int num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator2)))->Current;
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_SaveDirectoryChat evt_SaveDirectoryChat = new Evt_SaveDirectoryChat
							{
								directoryId = num2
							};
							TraceRt.ViewEnter((60415499));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SaveDirectoryChat));
							TraceRt.ViewExit();
							Log.LogInfo((string)("[PhoneSkipHelper] 保存目录聊天记录: directoryId={0}"), (num2));
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
		}
	}
}
