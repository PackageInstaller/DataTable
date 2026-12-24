namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public static class IGraphAssignableExtensions
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public IGraphAssignable assignable;

			public Action<bool> callback;

			internal void <TryStartSubGraph>b__0(bool result)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_000b;
				}
				goto IL_0041;
				IL_0041:
				num = 1;
				goto IL_000b;
				IL_000b:
				while (true)
				{
					switch (num)
					{
					case 4:
						if (callback != null)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						((IGraphAssignable)(assignable)).TryReadAndUnbindMappedVariables();
						goto IL_00ac;
					case 1:
						if (((IGraphElement)(assignable)).status == (Status)2)
						{
							num = 3;
							continue;
						}
						goto IL_00ac;
					case 0:
						{
							callback(result);
							return;
						}
						IL_00ac:
						num = 4;
						continue;
					}
					break;
				}
				TraceRt.E1((106990529), (result ? 1 : 0));
				goto IL_0041;
			}
		}

		public static Graph CheckInstance(this IGraphAssignable assignable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_0008;
			}
			goto IL_0057;
			IL_0057:
			num = 5;
			goto IL_0008;
			IL_0008:
			Dictionary<Graph, Graph> dictionary = default;
			Graph graph4 = default;
			Graph graph2 = default;
			Graph graph = default;
			IGraphAssignable graphAssignable = default;
			Graph value = default;
			while (true)
			{
				Graph graph6;
				IGraphAssignable graphAssignable2;
				Dictionary<Graph, Graph> dictionary2;
				Graph graph5;
				Graph graph3;
				switch (num)
				{
				case 3:
					return ((IGraphAssignable)(assignable)).currentInstance;
				case 7:
					dictionary[graph4] = graph2;
					goto IL_01ab;
				case 2:
					graph6 = graph;
					graphAssignable2 = graphAssignable;
					TraceRt.WO((graphAssignable2), (464948536));
					goto IL_0208;
				case 8:
					dictionary2 = dictionary;
					graph5 = graph4;
					graph3 = graph2;
					TraceRt.WS((366656480));
					goto IL_01ea;
				case 10:
					if (!((IGraphAssignable)(assignable)).instances.TryGetValue(((IGraphAssignable)(assignable)).subGraph, out value))
					{
						num = 11;
						continue;
					}
					goto IL_01ab;
				case 1:
					((IGraphAssignable)(assignable)).instances = (Dictionary<Graph, Graph>)(new Dictionary<Graph, Graph>());
					goto IL_0043;
				case 11:
					value = Graph.Clone((Graph)(((IGraphAssignable)(assignable)).subGraph), (Graph)(((IGraphElement)(assignable)).graph));
					dictionary2 = ((IGraphAssignable)(assignable)).instances;
					graph5 = ((IGraphAssignable)(assignable)).subGraph;
					graph3 = value;
					if (TraceRt.On)
					{
						graph2 = graph3;
						graph4 = graph5;
						dictionary = dictionary2;
						num = 8;
						continue;
					}
					goto IL_01ea;
				case 5:
					num = ((((IGraphAssignable)(assignable)).subGraph != ((IGraphAssignable)(assignable)).currentInstance) ? 0 : 3);
					continue;
				case 4:
					((IGraphAssignable)(assignable)).subGraph = (Graph)(value);
					((IGraphAssignable)(assignable)).currentInstance = (Graph)(value);
					graph6 = value;
					graphAssignable2 = assignable;
					if (TraceRt.On)
					{
						graphAssignable = graphAssignable2;
						graph = graph6;
						num = 2;
						continue;
					}
					goto IL_0208;
				case 0:
					value = null;
					if (((IGraphAssignable)(assignable)).instances == null)
					{
						num = 1;
						continue;
					}
					goto IL_0043;
				case 6:
					{
						graph.ParentAssignable = graphAssignable;
						return value;
					}
					IL_01ea:
					graph2 = graph3;
					graph4 = graph5;
					dictionary = dictionary2;
					num = 7;
					continue;
					IL_0208:
					graphAssignable = graphAssignable2;
					graph = graph6;
					num = 6;
					continue;
					IL_01ab:
					num = 4;
					continue;
					IL_0043:
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((127437774));
			goto IL_0057;
		}

		public static bool TryStartSubGraph(this IGraphAssignable assignable, IUniAgent agent, Action<bool> callback = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0163;
			IL_0163:
			num = 5;
			goto IL_000b;
			IL_000b:
			Graph graph = default;
			IGraphAssignable graphAssignable = default;
			<>c__DisplayClass1_0 obj = default;
			while (true)
			{
				Graph graph2;
				IGraphAssignable graphAssignable2;
				switch (num)
				{
				case 2:
					graph2 = graph;
					graphAssignable2 = graphAssignable;
					TraceRt.WO((graphAssignable2), (307384916));
					goto IL_0263;
				case 5:
					obj = new <>c__DisplayClass1_0();
					obj.assignable = assignable;
					obj.callback = callback;
					((IGraphAssignable)(obj.assignable)).currentInstance = (Graph)(((IGraphAssignable)(obj.assignable)).CheckInstance());
					num = ((((IGraphAssignable)(obj.assignable)).currentInstance == null) ? 1 : 4);
					continue;
				case 4:
					((IGraphAssignable)(obj.assignable)).TryWriteAndBindMappedVariables();
					((GraphSource)(((Graph)(((IGraphAssignable)(obj.assignable)).currentInstance)).GetGraphSource())).localBlackboard = (BlackboardSource)(((Graph)(((IGraphAssignable)(obj.assignable)).currentInstance)).localBlackboard);
					((IBlackboard)(((GraphSource)(((Graph)(((IGraphAssignable)(obj.assignable)).currentInstance)).GetGraphSource())).localBlackboard)).OverwriteFrom((IBlackboard)(((Graph)(((IGraphElement)(obj.assignable)).graph)).localBlackboard), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					graph2 = ((IGraphAssignable)(obj.assignable)).currentInstance;
					graphAssignable2 = obj.assignable;
					if (TraceRt.On)
					{
						graphAssignable = graphAssignable2;
						graph = graph2;
						num = 2;
						continue;
					}
					goto IL_0263;
				case 3:
					graph.ParentAssignable = graphAssignable;
					((Graph)(((IGraphAssignable)(obj.assignable)).currentInstance)).UpdateNodeBBFields();
					((Graph)(((IGraphAssignable)(obj.assignable)).currentInstance)).StartGraph((IUniAgent)(agent), (IBlackboard)(((IBlackboard)(((Graph)(((IGraphElement)(obj.assignable)).graph)).blackboard)).parent), (Graph.UpdateMode)(3), (Action<bool>)(new Action<bool>(obj.<TryStartSubGraph>b__0)), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_0263:
					graphAssignable = graphAssignable2;
					graph = graph2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-913834901), (257140131))));
			goto IL_0163;
		}

		public static bool TryStopSubGraph(this IGraphAssignable assignable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((IGraphAssignable)(assignable)).currentInstance == null) ? 2 : 3);
					continue;
				case 3:
					((Graph)(((IGraphAssignable)(assignable)).currentInstance)).Stop((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((418593604));
			goto IL_0037;
		}

		public static bool TryPauseSubGraph(this IGraphAssignable assignable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0083;
			IL_0083:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((Graph)(((IGraphAssignable)(assignable)).currentInstance)).Pause();
					return (byte)(1) != 0;
				case 0:
					num = ((((IGraphAssignable)(assignable)).currentInstance == null) ? 2 : 1);
					continue;
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((146713666));
			goto IL_0083;
		}

		public static bool TryResumeSubGraph(this IGraphAssignable assignable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((Graph)(((IGraphAssignable)(assignable)).currentInstance)).Resume();
					return (byte)(1) != 0;
				case 3:
					num = ((((IGraphAssignable)(assignable)).currentInstance != null) ? 1 : 2);
					continue;
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((0x507CBC44 ^ 1504145967));
			goto IL_0030;
		}

		public static bool TryUpdateSubGraph(this IGraphAssignable assignable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0076;
			IL_0076:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((IGraphAssignable)(assignable)).currentInstance != null)
					{
						num = 0;
						continue;
					}
					goto IL_00ad;
				case 4:
					((Graph)(((IGraphAssignable)(assignable)).currentInstance)).UpdateGraph((((Graph)(((IGraphElement)(assignable)).graph)).deltaTime));
					return (byte)(1) != 0;
				case 0:
					if (((Graph)(((IGraphAssignable)(assignable)).currentInstance)).isRunning)
					{
						num = 4;
						continue;
					}
					goto IL_00ad;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_00ad:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((454894437));
			goto IL_0076;
		}

		public static void TryWriteAndBindMappedVariables(this IGraphAssignable assignable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000b;
			}
			goto IL_0190;
			IL_0190:
			num = 13;
			goto IL_000b;
			IL_000b:
			Variable variable = default;
			BBMappingParameter bBMappingParameter = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((Variable)(variable)).isPropertyBound)
					{
						num = 8;
						continue;
					}
					goto IL_004b;
				case 0:
					bBMappingParameter = ((IGraphAssignable)(assignable)).variablesMap[num2];
					if (!((BBParameter)(bBMappingParameter)).isNone)
					{
						num = 7;
						continue;
					}
					goto IL_004b;
				case 3:
					((Variable)(variable)).onValueChanged -= (Action<object>)(new Action<object>(bBMappingParameter.SetValue));
					((Variable)(variable)).onValueChanged += (Action<object>)(new Action<object>(bBMappingParameter.SetValue));
					goto IL_004b;
				case 2:
					((Variable)(variable)).value = (((BBObjectParameter)(bBMappingParameter)).value);
					goto IL_01ff;
				case 10:
					if (((BBMappingParameter)(bBMappingParameter)).canRead)
					{
						num = 3;
						continue;
					}
					goto IL_004b;
				case 4:
					if (((Variable)(variable)).isExposedPublic)
					{
						num = 1;
						continue;
					}
					goto IL_004b;
				case 7:
					variable = ((IBlackboard)(((Graph)(((IGraphAssignable)(assignable)).currentInstance)).blackboard)).GetVariableByID((string)(((BBMappingParameter)(bBMappingParameter)).targetSubGraphVariableID));
					if (variable != null)
					{
						num = 4;
						continue;
					}
					goto IL_004b;
				case 6:
					num2 = 0;
					goto IL_0221;
				case 13:
					if (((Graph)(((IGraphAssignable)(assignable)).currentInstance)).allowBlackboardOverrides)
					{
						num = 5;
						continue;
					}
					return;
				case 8:
					if (((BBMappingParameter)(bBMappingParameter)).canWrite)
					{
						num = 2;
						continue;
					}
					goto IL_01ff;
				case 11:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0221;
				case 9:
					if (num2 < ((IGraphAssignable)(assignable)).variablesMap.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					{
						if (((IGraphAssignable)(assignable)).variablesMap == null)
						{
							return;
						}
						num = 6;
						continue;
					}
					IL_01ff:
					num = 10;
					continue;
					IL_0221:
					num = 9;
					continue;
					IL_004b:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((194845925));
			goto IL_0190;
		}

		public static void TryReadAndUnbindMappedVariables(this IGraphAssignable assignable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0119;
			IL_0119:
			num = 11;
			goto IL_000b;
			IL_000b:
			Variable variable = default;
			BBMappingParameter bBMappingParameter = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((Variable)(variable)).onValueChanged -= (Action<object>)(new Action<object>(bBMappingParameter.SetValue));
					goto IL_0093;
				case 0:
					if (num2 >= ((IGraphAssignable)(assignable)).variablesMap.Count)
					{
						return;
					}
					num = 5;
					continue;
				case 12:
					num2 += 1;
					goto IL_009e;
				case 11:
					if (!((Graph)(((IGraphAssignable)(assignable)).currentInstance)).allowBlackboardOverrides)
					{
						return;
					}
					num = 7;
					continue;
				case 10:
					((BBObjectParameter)(bBMappingParameter)).value = (((Variable)(variable)).value);
					goto IL_004a;
				case 7:
					if (((IGraphAssignable)(assignable)).variablesMap == null)
					{
						return;
					}
					num = 6;
					continue;
				case 8:
					if (((Variable)(variable)).isExposedPublic)
					{
						num = 3;
						continue;
					}
					goto IL_0093;
				case 6:
					num2 = 0;
					goto IL_009e;
				case 9:
					variable = ((IBlackboard)(((Graph)(((IGraphAssignable)(assignable)).currentInstance)).blackboard)).GetVariableByID((string)(((BBMappingParameter)(bBMappingParameter)).targetSubGraphVariableID));
					if (variable != null)
					{
						num = 8;
						continue;
					}
					goto IL_0093;
				case 5:
					bBMappingParameter = ((IGraphAssignable)(assignable)).variablesMap[num2];
					if (!((BBParameter)(bBMappingParameter)).isNone)
					{
						num = 9;
						continue;
					}
					goto IL_0093;
				case 2:
					if (((BBMappingParameter)(bBMappingParameter)).canRead)
					{
						num = 10;
						continue;
					}
					goto IL_004a;
				case 3:
					{
						if (!((Variable)(variable)).isPropertyBound)
						{
							num = 2;
							continue;
						}
						goto IL_0093;
					}
					IL_009e:
					num = 0;
					continue;
					IL_0093:
					num = 12;
					continue;
					IL_004a:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-358349592), (-291254393))));
			goto IL_0119;
		}

		public static void ValidateSubGraphAndParameters(this IGraphAssignable assignable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((IGraphAssignable)(assignable)).subGraph != null)
					{
						num = 2;
						continue;
					}
					goto IL_004f;
				case 0:
					if (!Threader.applicationIsPlaying)
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					if (((IBlackboard)(((Graph)(((IGraphAssignable)(assignable)).subGraph)).blackboard)).variables.Count == 0)
					{
						goto IL_004f;
					}
					return;
				case 2:
					if (((Graph)(((IGraphAssignable)(assignable)).subGraph)).allowBlackboardOverrides)
					{
						num = 5;
						continue;
					}
					goto IL_004f;
				case 4:
					{
						((IGraphAssignable)(assignable)).variablesMap = (List<BBMappingParameter>)(null);
						return;
					}
					IL_004f:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1628956971), (-1495911651))));
			goto IL_0030;
		}
	}
}
