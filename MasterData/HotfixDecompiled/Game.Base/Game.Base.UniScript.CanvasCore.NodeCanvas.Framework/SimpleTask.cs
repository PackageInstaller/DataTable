namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[MemoryPackable(GenerateType.NoGenerate)]
	public abstract class SimpleTask : Task
	{
		public virtual bool PreSample => (byte)(0) != 0;

		public virtual int PresentationType => TypeIdResolver.PresentationTaskId((Type)(GetType()));

		public unsafe virtual Status Execute(IUniAgent agent)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00de;
			IL_00de:
			num = 1;
			goto IL_0008;
			IL_0008:
			SimpleTask simpleTask = default;
			IUniAgent uniAgent = default;
			while (true)
			{
				SimpleTask simpleTask2;
				IUniAgent uniAgent2;
				switch (num)
				{
				case 6:
					simpleTask2 = simpleTask;
					uniAgent2 = uniAgent;
					TraceRt.WO((uniAgent2), (523139010));
					goto IL_010d;
				case 5:
					simpleTask2 = this;
					uniAgent2 = agent;
					if (TraceRt.On)
					{
						uniAgent = uniAgent2;
						simpleTask = simpleTask2;
						num = 6;
						continue;
					}
					goto IL_010d;
				case 3:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					num = ((!((SimpleTask)(this)).TryExecutePresentation((IUniAgent)(agent), (Node)(null), (ActionClip)(null), (Graph)(null), ref *(int*)((UIntPtr)(&num2)))) ? 5 : 2);
					continue;
				}
				case 1:
					if (!((Task)(this)).isUserEnabled)
					{
						return (Status)5;
					}
					num = 3;
					continue;
				case 2:
					return (Status)(1);
				case 0:
					{
						simpleTask._currentAgent = uniAgent;
						((SimpleTask)(this)).OnExecute();
						((SimpleTask)(this)).ExecuteHandler();
						return (Status)(1);
					}
					IL_010d:
					uniAgent = uniAgent2;
					simpleTask = simpleTask2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((73533133 ^ 0x1EE627D7));
			goto IL_00de;
		}

		protected unsafe virtual void ExecuteHandler()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0066;
			IL_0066:
			num = 0;
			goto IL_0008;
			IL_0008:
			ASimpleTaskHandler aSimpleTaskHandler = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Task)(this)).TryGetHandler(out *(ASimpleTaskHandler*)((UIntPtr)(&aSimpleTaskHandler))))
					{
						goto IL_005e;
					}
					return;
				case 1:
					((ASimpleTaskHandler)(aSimpleTaskHandler)).OnExecute((SimpleTask)(this));
					return;
				}
				break;
				IL_005e:
				num = 1;
			}
			TraceRt.E0((429687540));
			goto IL_0066;
		}

		public unsafe virtual void ExecuteInEditor()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006e;
			IL_006e:
			num = 0;
			goto IL_0008;
			IL_0008:
			ASimpleTaskHandler aSimpleTaskHandler = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((SimpleTask)(this)).OnExecuteInEditor();
					if (((Task)(this)).TryGetHandler(out *(ASimpleTaskHandler*)((UIntPtr)(&aSimpleTaskHandler))))
					{
						goto IL_001c;
					}
					return;
				case 1:
					((ASimpleTaskHandler)(aSimpleTaskHandler)).OnExecuteInEditor((SimpleTask)(this));
					return;
				}
				break;
				IL_001c:
				num = 1;
			}
			TraceRt.E0((104027952));
			goto IL_006e;
		}

		protected virtual void OnExecute()
		{
		}

		protected virtual void OnExecuteInEditor()
		{
		}

		public unsafe void ExecuteOnNode(IUniAgent agent, Node node, Graph graph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((SimpleTask)(this)).Execute((IUniAgent)(agent));
					return;
				case 2:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					if (!((SimpleTask)(this)).TryExecutePresentation((IUniAgent)(agent), (Node)(node), (ActionClip)(null), (Graph)(graph), ref *(int*)((UIntPtr)(&num2))))
					{
						goto IL_001c;
					}
					return;
				}
				}
				break;
				IL_001c:
				num = 1;
			}
			TraceRt.E0((242156605));
			goto IL_0024;
		}

		internal static void ExecuteList(List<SimpleTask> actions, IUniAgent agent, Node node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				SimpleTask.ExecuteList((List<SimpleTask>)(actions), (IUniAgent)(agent), (Node)(node), (ActionClip)(null), (Graph)(null));
				return;
			}
			TraceRt.E0((112204391));
			goto IL_0029;
		}

		public static void ExecuteList(List<SimpleTask> actions, IUniAgent agent, ActionClip clip, Graph taskOwner)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				SimpleTask.ExecuteList((List<SimpleTask>)(actions), (IUniAgent)(agent), (Node)(null), (ActionClip)(clip), (Graph)(taskOwner));
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((1548574099), (-381470701))));
			goto IL_0040;
		}

		private unsafe static void ExecuteList(List<SimpleTask> actions, IUniAgent agent, Node node, ActionClip clip, Graph taskOwner)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_0053;
			IL_0053:
			num = 4;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			SimpleTask current = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 0:
					num4 = ((clip != null) ? 1 : 0);
					goto IL_0083;
				case 2:
					num4 = 1;
					goto IL_0083;
				case 4:
					if (actions == null)
					{
						return;
					}
					num = ((node != null) ? 2 : 0);
					continue;
				case 1:
					{
						bool flag = (byte)num2 != 0;
						int num3 = 0;
						List<SimpleTask>.Enumerator enumerator = actions.GetEnumerator();
						try
						{
							while (true)
							{
								num = 5;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (((SimpleTask)(current)).TryExecutePresentation((IUniAgent)(agent), (Node)(node), (ActionClip)(clip), (Graph)(taskOwner), ref *(int*)((UIntPtr)(&num3))))
										{
											break;
										}
										goto IL_017e;
									case 5:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 3;
										continue;
									case 4:
										((Task)(current)).SetParent((clip));
										((Task)(current)).SetOwnerSystem((ITaskSystem)(taskOwner));
										goto IL_016a;
									default:
										current = enumerator.Current;
										if (current == null)
										{
											break;
										}
										if (clip != null)
										{
											num = 4;
											continue;
										}
										goto IL_016a;
									case 0:
										if (!((Task)(current)).isUserEnabled)
										{
											break;
										}
										goto IL_0141;
									case 1:
										{
											((SimpleTask)(current)).Execute((IUniAgent)(agent));
											break;
										}
										IL_0141:
										num = 1;
										continue;
										IL_016a:
										if (flag)
										{
											num = 2;
											continue;
										}
										goto IL_017e;
										IL_017e:
										if (clip == null)
										{
											num = 0;
											continue;
										}
										goto IL_0141;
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
					IL_0083:
					num2 = num4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((205605744));
			goto IL_0053;
		}

		private bool TryExecutePresentation(IUniAgent agent, Node node, ActionClip clip, Graph graph, ref int presentationIndex)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0371;
			IL_0371:
			num = 14;
			goto IL_000c;
			IL_000c:
			object obj8 = default;
			object obj = default;
			Timeline timeline = default;
			object obj6 = default;
			int num16 = default;
			int num8 = default;
			IUniAgent uniAgent2 = default;
			SimpleTask simpleTask3 = default;
			SimpleTask simpleTask8 = default;
			int num25 = default;
			Graph graph2 = default;
			Node node2 = default;
			SimpleTask simpleTask6 = default;
			int num19 = default;
			int num18 = default;
			int num17 = default;
			object obj4 = default;
			int num7 = default;
			int num27 = default;
			int num6 = default;
			int num23 = default;
			int? num22 = default;
			SimpleTask simpleTask5 = default;
			int num12 = default;
			int num14 = default;
			SimpleTask simpleTask = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				object obj5;
				object obj2;
				object obj7;
				int? num20;
				SimpleTask simpleTask2;
				IUniAgent uniAgent;
				int num10;
				SimpleTask simpleTask7;
				int num24;
				int num26;
				int num9;
				SimpleTask simpleTask9;
				int num29;
				int num30;
				int num31;
				int num32;
				object obj3;
				switch (num)
				{
				case 28:
					if (node != null)
					{
						num = 10;
						continue;
					}
					obj5 = null;
					goto IL_040c;
				case 17:
					obj2 = obj8;
					if (obj2 == null)
					{
						obj = obj2;
						num = 24;
						continue;
					}
					goto IL_0428;
				case 7:
					timeline = obj6 as Timeline;
					if (timeline == null)
					{
						obj7 = null;
						goto IL_03e2;
					}
					num = 25;
					continue;
				case 10:
					obj5 = ((Node)(node)).graph;
					goto IL_040c;
				case 27:
					num20 = null;
					goto IL_0452;
				case 1:
					num16 = num8;
					simpleTask2 = this;
					uniAgent = agent;
					if (TraceRt.On)
					{
						uniAgent2 = uniAgent;
						simpleTask3 = simpleTask2;
						num = 13;
						continue;
					}
					goto IL_047e;
				case 22:
					num10 = 0;
					goto IL_03c6;
				case 29:
					simpleTask7 = simpleTask8;
					num24 = num25;
					num26 = ((Graph)(graph2)).graphId;
					goto IL_04ae;
				case 19:
					return (byte)(1) != 0;
				case 23:
					num20 = ((Node)(node2)).ID;
					goto IL_0452;
				case 13:
					simpleTask2 = simpleTask3;
					uniAgent = uniAgent2;
					TraceRt.WO((uniAgent), (195180743));
					goto IL_047e;
				case 9:
					obj2 = ((Task)(this)).ownerSystem as Graph;
					goto IL_0428;
				case 30:
					num10 = (presentationIndex = ExprUtility.Add((presentationIndex), (ExprUtility.Xor((-2097817526), (-2097817525)))));
					goto IL_03c6;
				case 15:
					num9 = ((Node)(node)).ID;
					goto IL_0460;
				case 4:
					simpleTask9 = simpleTask6;
					num29 = num19;
					num30 = num18;
					num31 = num17;
					num32 = clip._uid;
					goto IL_04e8;
				case 3:
					obj3 = ((ActionClip)(clip)).root;
					goto IL_03d4;
				case 24:
					obj2 = graph;
					if (obj2 == null)
					{
						obj = obj2;
						num = 28;
						continue;
					}
					goto IL_0428;
				case 5:
					obj2 = obj4;
					if (obj2 == null)
					{
						obj = obj2;
						num = 9;
						continue;
					}
					goto IL_0428;
				case 25:
					obj7 = ((Timeline)(timeline)).graph;
					goto IL_03e2;
				case 16:
					simpleTask7 = simpleTask8;
					num24 = num25;
					num26 = 0;
					goto IL_04ae;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					simpleTask9 = simpleTask6;
					num29 = num19;
					num30 = num18;
					num31 = num17;
					num32 = 0;
					goto IL_04e8;
				case 20:
				{
					simpleTask3._currentAgent = uniAgent2;
					num7 = ViewAgentReplay.Capture((agent));
					int num28 = num27;
					if (graph2 == null)
					{
						num25 = num28;
						simpleTask8 = this;
						num = 16;
					}
					else
					{
						num25 = num28;
						simpleTask8 = this;
						num = 29;
					}
					continue;
				}
				case 14:
					num27 = ((SimpleTask)(this)).PresentationType;
					if (num27 != 0)
					{
						num = ((node == null && clip == null) ? 22 : 30);
					}
					else
					{
						num = 21;
					}
					continue;
				case 26:
				{
					Node node3 = ((Timeline)(timeline)).RootNode;
					if (node3 == null)
					{
						node2 = node3;
						num = 27;
					}
					else
					{
						node2 = node3;
						num = 23;
					}
					continue;
				}
				case 8:
					num6 = num23;
					if (!((Task)(this)).isUserEnabled)
					{
						num = 19;
						continue;
					}
					if (clip != null)
					{
						num = 3;
						continue;
					}
					obj3 = null;
					goto IL_03d4;
				case 12:
				{
					int? num21 = num22;
					num9 = num21.GetValueOrDefault();
					goto IL_0460;
				}
				case 31:
					num20 = null;
					goto IL_0452;
				case 18:
				{
					SimpleTask simpleTask4 = simpleTask5;
					int num11 = num12;
					int num13 = num14;
					int num15 = num16;
					if (clip == null)
					{
						num17 = num15;
						num18 = num13;
						num19 = num11;
						simpleTask6 = simpleTask4;
						num = 0;
					}
					else
					{
						num17 = num15;
						num18 = num13;
						num19 = num11;
						simpleTask6 = simpleTask4;
						num = 4;
					}
					continue;
				}
				case 6:
					graph2 = (Graph)obj;
					if (node != null)
					{
						num = 15;
					}
					else
					{
						num = ((timeline == null) ? 31 : 26);
					}
					continue;
				case 11:
					{
						((SimpleTask)(simpleTask)).QueuePresentationTask((num2), (num3), (num4), (num5), (num6), (num7));
						return (byte)(1) != 0;
					}
					IL_0460:
					num8 = num9;
					num = 1;
					continue;
					IL_04ae:
					num14 = num26;
					num12 = num24;
					simpleTask5 = simpleTask7;
					num = 18;
					continue;
					IL_03c6:
					num23 = num10;
					num = 8;
					continue;
					IL_040c:
					obj4 = obj5;
					num = 5;
					continue;
					IL_047e:
					uniAgent2 = uniAgent;
					simpleTask3 = simpleTask2;
					num = 20;
					continue;
					IL_0452:
					num22 = num20;
					num = 12;
					continue;
					IL_0428:
					obj = obj2;
					num = 6;
					continue;
					IL_03e2:
					obj8 = obj7;
					num = 17;
					continue;
					IL_03d4:
					obj6 = obj3;
					num = 7;
					continue;
					IL_04e8:
					num5 = num32;
					num4 = num31;
					num3 = num30;
					num2 = num29;
					simpleTask = simpleTask9;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((225447790));
			goto IL_0371;
		}

		private void QueuePresentationTask(int taskType, int skillId, int nodeId, int clipId, int taskIndex, int ownerViewId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				ASimpleTaskHandler.QueuePresentation((SimpleTask)(this), (ownerViewId), (ASimpleTaskHandler)(null));
				return;
			}
			TraceRt.E6((178946065), (taskType), (skillId), (nodeId), (clipId), (taskIndex), (ownerViewId));
			goto IL_0029;
		}
	}
}
