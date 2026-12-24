namespace VGame.Battle.Model.UniScript.Utils
{
	public static class ScriptUtil
	{
		public static SkillGraph s_graph = new SkillGraph();

		public static ConditionTask GetConditionTask(System.Type type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				ConditionTask obj = Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task.Create((System.Type)(type), (ITaskSystem)(s_graph)) as ConditionTask;
				((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(obj)).SetOwnerSystem((ITaskSystem)(s_graph));
				((ConditionTask)(obj)).Enable((IUniAgent)(null), (IBlackboard)(((Graph)(s_graph)).blackboard));
				return obj;
			}
			}
			TraceRt.E0((408978764));
			goto IL_0040;
		}

		public static bool CheckSearchResult(string search, string text)
		{
			bool flag2 = default;
			string text2 = default;
			string text3 = default;
			int num3 = default;
			int num6 = default;
			int num5 = default;
			int num7 = default;
			string[] array = default;
			while (true)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 6:
				{
					bool flag = flag2;
					if (!text2.Contains(text3.ToLower().Trim()))
					{
						num3 = (flag ? 1 : 0);
						num = 7;
					}
					else
					{
						num3 = (flag ? 1 : 0);
						num = 10;
					}
					break;
				}
				default:
					num = (string.IsNullOrEmpty(search) ? 5 : 0);
					break;
				case 9:
					if (text3.Length >= (1))
					{
						num = 6;
						break;
					}
					goto IL_0194;
				case 4:
					flag2 = (byte)ExprUtility.And((num6), (num5)) != 0;
					goto IL_0194;
				case 8:
					if (num7 < array.Length)
					{
						num = 3;
						break;
					}
					return flag2;
				case 0:
				{
					text2 = PinyinSearchUtils.GetSearchString((string)(text));
					string[] array2 = search.Split((char)32, (StringSplitOptions)(0));
					flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					array = array2;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013f;
				}
				case 3:
					text3 = array[num7];
					if (!string.IsNullOrEmpty(text3))
					{
						num = 9;
						break;
					}
					goto IL_0194;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num7 = ExprUtility.Add((num7), (1));
					goto IL_013f;
				case 10:
					num2 = num3;
					num4 = 1;
					goto IL_01cd;
				case 7:
					{
						num2 = num3;
						num4 = (text2.Contains(text3.Trim()) ? 1 : 0);
						goto IL_01cd;
					}
					IL_01cd:
					num5 = num4;
					num6 = num2;
					num = 4;
					break;
					IL_013f:
					num = 8;
					break;
					IL_0194:
					num = 2;
					break;
				}
			}
		}

		public static System.Type DeserializeConnectionType(System.Type objectType, fsData data, fsCyclicReferenceManager _references)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_001a;
			IL_001a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
				if (objectType == typeof(Connection))
				{
					try
					{
						num = 14;
						Port port = default;
						FlowNode flowNode = default;
						FlowNode flowNode2 = default;
						object obj = default;
						object obj2 = default;
						Port port2 = default;
												goto __obf_state_2522_1;
						__obf_state_2522_10:
							if (port is ValueOutput)
							{
								goto __obf_state_2522_9;
							}
							goto IL_0243;
						__obf_state_2522_3:
							((FlowNode)(flowNode)).ClearPorts();
							((FlowNode)(flowNode2)).ClearPorts();
							objectType = typeof(BinderConnection);
							goto IL_0243;
						__obf_state_2522_2:
							if (obj is FSMNode)
							{
								goto __obf_state_2522_7;
							}
							goto IL_016c;
						__obf_state_2522_8:
							objectType = typeof(FSMConnection);
							goto IL_0243;
						__obf_state_2522_4:
							flowNode2 = obj2 as FlowNode;
							if (flowNode2 != null)
							{
								goto __obf_state_2522_6;
							}
							goto IL_00ab;
						__obf_state_2522_7:
							if (obj2 is FSMNode)
							{
								goto __obf_state_2522_8;
							}
							goto IL_016c;
						__obf_state_2522_13:
							if (port2 is FlowInput)
							{
								goto __obf_state_2522_3;
							}
							goto IL_0121;
						__obf_state_2522_6:
							{
								((FlowNode)(flowNode)).GatherPorts();
								((FlowNode)(flowNode2)).GatherPorts();
								string text = ((fsData)(((fsData)(data)).AsDictionary["_sourcePortName"])).AsString;
								string text2 = ((fsData)(((fsData)(data)).AsDictionary["_targetPortName"])).AsString;
								port = ((FlowNode)(flowNode)).GetOutputPort((string)(text));
								port2 = ((FlowNode)(flowNode2)).GetInputPort((string)(text2));
								if (port is FlowOutput)
								{
									goto __obf_state_2522_13;
								}
								goto IL_0121;
							}
						__obf_state_2522_9:
							if (port2 is ValueInput)
							{
								goto __obf_state_2522_12;
							}
							goto IL_0243;
						__obf_state_2522_0:
							if (obj is BTNode)
							{
								goto __obf_state_2522_11;
							}
							goto IL_0243;
						__obf_state_2522_11:
							if (obj2 is BTNode)
							{
								goto __obf_state_2522_5;
							}
							goto IL_0243;
						__obf_state_2522_12:
							{
								((FlowNode)(flowNode)).ClearPorts();
								((FlowNode)(flowNode2)).ClearPorts();
								System.Type typeFromHandle = typeof(BinderConnection<>);
								System.Type[] array = new System.Type[ExprUtility.Xor((-2097817526), (-2097817525))];
								array[0] = ((Port)(port2)).type;
								objectType = ((System.Type)(typeFromHandle)).RTMakeGenericType((array));
								goto IL_0243;
							}
						__obf_state_2522_default:
							{
								int num2 = int.Parse(((fsData)(((fsData)(((fsData)(data)).AsDictionary["_sourceNode"])).AsDictionary["$ref"])).AsString);
								int num3 = int.Parse(((fsData)(((fsData)(((fsData)(data)).AsDictionary["_targetNode"])).AsDictionary["$ref"])).AsString);
								obj = ((fsCyclicReferenceManager)(_references)).GetReferenceObject((num2));
								obj2 = ((fsCyclicReferenceManager)(_references)).GetReferenceObject((num3));
								flowNode = obj as FlowNode;
								if (flowNode != null)
								{
									goto __obf_state_2522_4;
								}
								goto IL_00ab;
							}
						__obf_state_2522_5:
							objectType = typeof(BTConnection);
							goto IL_0243;
						__obf_state_2522_1:
							{
								return objectType;
							}
						IL_00ab:
							goto __obf_state_2522_2;
						IL_0243:
							goto __obf_state_2522_1;
						IL_016c:
							goto __obf_state_2522_0;
						IL_0121:
							goto __obf_state_2522_10;


					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
							Log.Error((Exception)(ex));
							return objectType;
						}
					}
				}
				return objectType;
			}
			TraceRt.E0((159036416));
			goto IL_001a;
		}
	}
}
