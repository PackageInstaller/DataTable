namespace VGame.Model
{
	public class StoryReviewSession
	{
		private readonly HashSet<int> _readSet;

		private readonly List<int> _mustPass;

		private readonly HashSet<int> _visited;

		public bool IsAdditionStory { get; }

		public bool UnCheckNodeReaded { get; }

		public StoryReviewSession(IReadOnlyList<int> readNodeList, IReadOnlyList<int> mustPassList = null, bool isAdditionStory = false, bool unCheckNodeReaded = false)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1211_default;
			__obf_state_1211_3:
				if (num2 >= mustPassList.Count)
				{
					return;
				}
				goto __obf_state_1211_6;
			__obf_state_1211_6:
				_mustPass.Add(mustPassList[num2]);
				((HashSet<int>)(_readSet)).Add((mustPassList[num2]));
				num2 += 1;
				goto IL_00c6;
			__obf_state_1211_4:
				_mustPass = new List<int>();
				if (mustPassList != null)
				{
					goto __obf_state_1211_2;
				}
				return;
			__obf_state_1211_5:
				((HashSet<int>)(_readSet)).Add((readNodeList[num3]));
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0157;
			__obf_state_1211_default:
				_visited = new HashSet<int>();
				base..ctor();
				IsAdditionStory = isAdditionStory;
				UnCheckNodeReaded = unCheckNodeReaded;
				_readSet = new HashSet<int>();
				if (readNodeList != null)
				{
					goto __obf_state_1211_7;
				}
				goto IL_0162;
			__obf_state_1211_7:
				num3 = 0;
				goto IL_0157;
			__obf_state_1211_1:
				if (num3 < readNodeList.Count)
				{
					goto __obf_state_1211_5;
				}
				goto IL_0162;
			__obf_state_1211_2:
				{
					num2 = 0;
					goto IL_00c6;
				}
			IL_00c6:
				goto __obf_state_1211_3;
			IL_0162:
				goto __obf_state_1211_4;
			IL_0157:
				goto __obf_state_1211_1;


		}

		public void OnNodeVisited(int nodeIndex)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((HashSet<int>)(_visited)).Add((nodeIndex));
					return;
				}
				if (nodeIndex >= 0)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public bool IsNodeReadable(int nodeIndex)
		{
						goto __obf_state_1212_default;
			__obf_state_1212_1:
				if (!((StoryReviewSession)(this)).UnCheckNodeReaded)
				{
					goto __obf_state_1212_2;
				}
				goto IL_003d;
			__obf_state_1212_2:
				return ((HashSet<int>)(_readSet)).Contains((nodeIndex));
			__obf_state_1212_default:
				if (nodeIndex >= 0)
				{
					goto __obf_state_1212_1;
				}
				goto IL_003d;
			__obf_state_1212_0:
				{
					return (byte)(1) != 0;
				}
			IL_003d:
				goto __obf_state_1212_0;


		}

		private bool IsReadAllowed(int nodeIndex)
		{
						goto __obf_state_1213_default;
			__obf_state_1213_1:
				if (!((StoryReviewSession)(this)).UnCheckNodeReaded)
				{
					goto __obf_state_1213_2;
				}
				goto IL_0026;
			__obf_state_1213_default:
				if (nodeIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1213_1;
				}
				goto IL_0026;
			__obf_state_1213_2:
				return ((HashSet<int>)(_readSet)).Contains((nodeIndex));
			__obf_state_1213_0:
				{
					return (byte)(1) != 0;
				}
			IL_0026:
				goto __obf_state_1213_0;


		}

		public bool IsPinReachable(FlowOutput pin)
		{
			int num = ((pin != null) ? 12 : 1);
			BinderConnection binderConnection = default;
			Node node = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			HashSet<int> hashSet = default;
			int num6 = default;
			int num4 = default;
			while (true)
			{
				object obj2;
				int num7;
				switch (num)
				{
				case 17:
					obj2 = ((Connection)(binderConnection)).targetNode;
					goto IL_031a;
				case 0:
					node = (Node)obj;
					if (node == null)
					{
						num = 10;
						break;
					}
					if (node != null)
					{
						num = 2;
						break;
					}
					num7 = -1;
					goto IL_0328;
				case 14:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f1;
				default:
					return (byte)(0) != 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					obj2 = null;
					goto IL_031a;
				case 18:
					num = ((num2 < _mustPass.Count) ? 9 : 15);
					break;
				case 20:
					return (byte)(0) != 0;
				case 19:
					if (!((HashSet<int>)(_visited)).Contains((num3)))
					{
						num = 13;
						break;
					}
					goto IL_01cb;
				case 12:
				{
					TraceRt.ViewEnter((534315385));
					BinderConnection binderConnection2 = ((Port)(pin)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					if (binderConnection2 == null)
					{
						binderConnection = binderConnection2;
						num = 11;
					}
					else
					{
						binderConnection = binderConnection2;
						num = 17;
					}
					break;
				}
				case 13:
					if (!((HashSet<int>)(hashSet)).Contains((num3)))
					{
						num = 16;
						break;
					}
					goto IL_01cb;
				case 5:
					((StoryReviewSession)(this)).CollectReachable((Node)(node), (HashSet<int>)(hashSet), (HashSet<Node>)(new HashSet<Node>()));
					goto IL_021b;
				case 2:
					num7 = StoryReviewSession.GetNodeIndex((Node)(node));
					goto IL_0328;
				case 8:
					return (byte)(1) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
				{
					int num5 = num6;
					num = ((!((StoryReviewSession)(this)).IsReadAllowed((num5))) ? 20 : 7);
					break;
				}
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00f1;
				case 7:
					num4 = StoryReviewSession.GetNodeIndex((Node)(((Port)(pin)).parent));
					num = (((StoryReviewSession)(this)).AllMustPassVisited((num4)) ? 8 : 4);
					break;
				case 9:
					num3 = _mustPass[num2];
					if (num3 != num4)
					{
						num = 19;
						break;
					}
					goto IL_01cb;
				case 4:
					hashSet = new HashSet<int>();
					if (node != null)
					{
						num = 5;
						break;
					}
					goto IL_021b;
				case 15:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_031a:
					obj = obj2;
					num = 0;
					break;
					IL_021b:
					num = 14;
					break;
					IL_00f1:
					num = 18;
					break;
					IL_0328:
					num6 = num7;
					num = 3;
					break;
					IL_01cb:
					num = 6;
					break;
				}
			}
		}

		private bool AllMustPassVisited(int exemptIdx = -1)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b6;
				default:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b6;
				case 6:
					if (!((HashSet<int>)(_visited)).Contains((num2)))
					{
						num = 5;
						break;
					}
					goto IL_00d7;
				case 4:
					num = ((num3 < _mustPass.Count) ? 3 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num2 = _mustPass[num3];
					if (num2 != exemptIdx)
					{
						num = 6;
						break;
					}
					goto IL_00d7;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_00d7:
					num = 0;
					break;
					IL_00b6:
					num = 4;
					break;
				}
			}
		}

		public EReviewChoiceBlockReason GetPinBlockReason(FlowOutput pin)
		{
			int num = ((pin != null) ? 2 : 1);
			int num3 = default;
			int num4 = default;
			int num6 = default;
			int num2 = default;
			BinderConnection binderConnection = default;
			Node node = default;
			HashSet<int> hashSet = default;
			object obj = default;
			while (true)
			{
				object obj2;
				int num5;
				switch (num)
				{
				case 16:
					if (!((HashSet<int>)(_visited)).Contains((num3)))
					{
						num = 15;
						break;
					}
					goto IL_0298;
				case 6:
					num4 = StoryReviewSession.GetNodeIndex((Node)(((Port)(pin)).parent));
					num = (((StoryReviewSession)(this)).AllMustPassVisited((num4)) ? 17 : 13);
					break;
				case 10:
				{
					int num7 = num6;
					num = (((StoryReviewSession)(this)).IsReadAllowed((num7)) ? 6 : 9);
					break;
				}
				default:
					return (EReviewChoiceBlockReason)ExprUtility.Xor((-2097817526), (-2097817525));
				case 3:
					num = ((num2 >= _mustPass.Count) ? 14 : 0);
					break;
				case 12:
					obj2 = null;
					goto IL_02da;
				case 17:
					return (EReviewChoiceBlockReason)ExprUtility.Multiply((-1691519837), (0));
				case 2:
				{
					TraceRt.ViewEnter((164502886));
					BinderConnection binderConnection2 = ((Port)(pin)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					if (binderConnection2 == null)
					{
						binderConnection = binderConnection2;
						num = 12;
					}
					else
					{
						binderConnection = binderConnection2;
						num = 8;
					}
					break;
				}
				case 18:
					((StoryReviewSession)(this)).CollectReachable((Node)(node), (HashSet<int>)(hashSet), (HashSet<Node>)(new HashSet<Node>()));
					goto IL_0242;
				case 9:
					return (EReviewChoiceBlockReason)ExprUtility.Xor((-2097817526), (-2097817525));
				case 15:
					if (!((HashSet<int>)(hashSet)).Contains((num3)))
					{
						return (EReviewChoiceBlockReason)2;
					}
					goto IL_0298;
				case 7:
					node = (Node)obj;
					if (node != null)
					{
						num = 5;
						break;
					}
					num5 = -1;
					goto IL_02e8;
				case 5:
					num5 = StoryReviewSession.GetNodeIndex((Node)(node));
					goto IL_02e8;
				case 0:
					num3 = _mustPass[num2];
					if (num3 != num4)
					{
						num = 16;
						break;
					}
					goto IL_0298;
				case 4:
					num2 += 1;
					goto IL_0095;
				case 8:
					obj2 = ((Connection)(binderConnection)).targetNode;
					goto IL_02da;
				case 11:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0095;
				case 13:
					hashSet = new HashSet<int>();
					if (node != null)
					{
						num = 18;
						break;
					}
					goto IL_0242;
				case 14:
					{
						return (EReviewChoiceBlockReason)(0);
					}
					IL_02da:
					obj = obj2;
					num = 7;
					break;
					IL_0095:
					num = 3;
					break;
					IL_0298:
					num = 4;
					break;
					IL_02e8:
					num6 = num5;
					num = 10;
					break;
					IL_0242:
					num = 11;
					break;
				}
			}
		}

		private void CollectReachable(Node node, HashSet<int> acc, HashSet<Node> seen)
		{
			if (node == null)
			{
				return;
			}
			int num = 10;
			List<Connection> list = default;
			int num2 = default;
			int num3 = default;
			GoToStatement goToStatement = default;
			NodeReference<GoToLabel> nodeReference = default;
			GoToLabel goToLabel = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 9:
					((StoryReviewSession)(this)).CollectReachable((Node)(((Connection)(list[num2])).targetNode), (HashSet<int>)(acc), (HashSet<Node>)(seen));
					num2 += 1;
					goto IL_0167;
				case 4:
					((HashSet<int>)(acc)).Add((num3));
					goto IL_01f9;
				case 8:
					num3 = StoryReviewSession.GetNodeIndex((Node)(node));
					if (num3 >= 0)
					{
						num = 11;
						continue;
					}
					goto IL_01f9;
				case 13:
					goToStatement = node as GoToStatement;
					if (goToStatement != null)
					{
						num = 12;
						continue;
					}
					goto IL_01c5;
				case 5:
					obj2 = null;
					break;
				case 11:
					if (((StoryReviewSession)(this)).IsReadAllowed((num3)))
					{
						num = 4;
						continue;
					}
					return;
				case 6:
				{
					NodeReference<GoToLabel> nodeReference2 = nodeReference;
					Graph graph = ((Node)(goToStatement)).graph;
					TraceRt.ViewEnter((0x3BF0CB4A ^ 881779275));
					obj2 = ((NodeReference<GoToLabel>)(nodeReference2)).Get((Graph)(graph));
					TraceRt.ViewExit();
					break;
				}
				case 12:
				{
					NodeReference<GoToLabel> targetLabel = goToStatement._targetLabel;
					if (targetLabel == null)
					{
						nodeReference = targetLabel;
						num = 5;
					}
					else
					{
						nodeReference = targetLabel;
						num = 6;
					}
					continue;
				}
				case 7:
					((StoryReviewSession)(this)).CollectReachable((Node)(goToLabel), (HashSet<int>)(acc), (HashSet<Node>)(seen));
					goto IL_01c5;
				case 0:
					num2 = 0;
					goto IL_0167;
				default:
					if (!((HashSet<Node>)(seen)).Add((Node)(node)))
					{
						return;
					}
					num = 8;
					continue;
				case 3:
					if (num2 < list.Count)
					{
						num = 9;
						continue;
					}
					return;
				case 1:
					list = ((Node)(node)).outConnections;
					if (list == null)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					{
						goToLabel = (GoToLabel)obj;
						if (goToLabel != null)
						{
							num = 7;
							continue;
						}
						goto IL_01c5;
					}
					IL_01c5:
					num = 1;
					continue;
					IL_0167:
					num = 3;
					continue;
					IL_01f9:
					num = 13;
					continue;
				}
				obj = obj2;
				num = 2;
			}
		}

		private static int GetNodeIndex(Node node)
		{
			int num = 1;
			INodeIndex nodeIndex = default;
			while (true)
			{
				switch (num)
				{
				default:
					nodeIndex = node as INodeIndex;
					if (nodeIndex == null)
					{
						return -1;
					}
					break;
				case 0:
					return ((INodeIndex)(nodeIndex)).NodeIndex;
				}
				num = 0;
			}
		}
	}
}
