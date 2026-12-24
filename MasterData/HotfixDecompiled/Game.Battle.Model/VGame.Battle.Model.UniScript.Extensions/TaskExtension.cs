namespace VGame.Battle.Model.UniScript.Extensions
{
	public static class TaskExtension
	{
		public static Scene ClientScene(this Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((Entity)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(self)).Agent<Entity>())).ClientScene();
			}
			TraceRt.E0((ExprUtility.Multiply((-667051529), (-1773789812))));
			goto IL_0038;
		}

		public static bool EvaulteConditionTaskList(IUniAgent agent, List<ConditionTask> conditionList)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return TaskExtension.EvaulteConditionTaskList((IUniAgent)(agent), (List<ConditionTask>)(conditionList), (Func<IUniAgent, ConditionTask, bool>)(null));
			}
			TraceRt.E0((29192850));
			goto IL_0032;
		}

		public static bool EvaulteConditionTaskList(IUniAgent agent, List<ConditionTask> conditionList, Func<IUniAgent, ConditionTask, bool> conditionFilter)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<ConditionTask>.Enumerator enumerator = conditionList.GetEnumerator();
				try
				{
					ConditionTask current = default;
					while (true)
					{
						IL_00cb:
						num = 3;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (conditionFilter != null)
								{
									num = 1;
									continue;
								}
								goto IL_00b7;
							case 2:
								return (byte)(0) != 0;
							case 4:
								if (!TaskExtension.CheckCondition((IUniAgent)(agent), (ConditionTask)(current)))
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								if (!conditionFilter(agent, current))
								{
									break;
								}
								goto IL_00b7;
							case 3:
								{
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0055;
								}
								IL_00b7:
								num = 4;
								continue;
							}
							goto IL_00cb;
							continue;
							end_IL_0055:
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
				return 0 switch
				{
					_ => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 
				};
			}
			}
			TraceRt.E0((56955900));
			goto IL_003a;
		}

		public static bool EvaulteConditionTaskList(IUniAgent agent, List<cfg.script.CConditionTask> conditionList)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return TaskExtension.EvaulteConditionTaskList((IUniAgent)(agent), (List<cfg.script.CConditionTask>)(conditionList), (Func<IUniAgent, cfg.script.CConditionTask, bool>)(null));
			}
			TraceRt.E0((ExprUtility.Add((-2132884310), (-2049478729))));
			goto IL_0049;
		}

		public static bool EvaulteConditionTaskList(IUniAgent agent, List<cfg.script.CConditionTask> conditionList, Func<IUniAgent, cfg.script.CConditionTask, bool> conditionFilter)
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
				List<cfg.script.CConditionTask>.Enumerator enumerator = conditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask current = default;
					while (true)
					{
						IL_00bd:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!conditionFilter(agent, current))
								{
									break;
								}
								goto IL_007c;
							case 4:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0058;
								}
								num = 0;
								continue;
							default:
								current = enumerator.Current;
								if (conditionFilter != null)
								{
									num = 1;
									continue;
								}
								goto IL_007c;
							case 3:
								{
									if (!TaskExtension.CheckCondition((IUniAgent)(agent), (ConditionTask)(current)))
									{
										num = 4;
										continue;
									}
									break;
								}
								IL_007c:
								num = 3;
								continue;
							}
							goto IL_00bd;
							continue;
							end_IL_0058:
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
				return 0 switch
				{
					_ => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 
				};
			}
			}
			TraceRt.E0((606194));
			goto IL_0040;
		}

		public static bool CheckCondition(IUniAgent Owner, ConditionTask conditon)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(conditon)).SetOwnerSystem((ITaskSystem)(ScriptUtil.s_graph));
				bool result = (byte)(0) != 0;
				try
				{
					switch (0)
					{
					default:
						((ConditionTask)(conditon)).Enable((IUniAgent)(null), (IBlackboard)(((Graph)(ScriptUtil.s_graph)).blackboard));
						result = ((ConditionTask)(conditon)).SimpleCheck((IUniAgent)(Owner));
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
						Log.Error((Exception)(ex));
						break;
					}
				}
				switch (0)
				{
				default:
					((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(conditon)).ClearCxt();
					return result;
				}
			}
			}
			TraceRt.E0((109881975));
			goto IL_0032;
		}

		public static bool EvaulteConditionTaskList(Unit Owner, List<ConditionTask> conditionList, IBlackboard blackboard, ConditionList.ConditionsCheckMode checkMode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return TaskExtension.EvaulteConditionTaskList((Unit)(Owner), (List<ConditionTask>)(conditionList), (IBlackboard)(blackboard), (ConditionList.ConditionsCheckMode)((int)checkMode), (Func<IUniAgent, ConditionTask, bool>)(null));
			}
			TraceRt.E0((158321496));
			goto IL_0020;
		}

		public static bool EvaulteConditionTaskList(Unit Owner, List<ConditionTask> conditionList, IBlackboard blackboard, ConditionList.ConditionsCheckMode checkMode, Func<IUniAgent, ConditionTask, bool> conditionFilter)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_004c;
			IL_004c:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				int num2 = ExprUtility.Multiply((-1691519837), (0));
				bool flag = checkMode == (ConditionList.ConditionsCheckMode)(0);
				List<ConditionTask>.Enumerator enumerator = conditionList.GetEnumerator();
				try
				{
					bool flag2 = default;
					ConditionTask current = default;
					while (true)
					{
						IL_011a:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 5:
								flag |= flag2;
								if (flag2)
								{
									num = 0;
									continue;
								}
								break;
							case 7:
								return (byte)(0) != 0;
							case 4:
								if (!conditionFilter(Owner, current))
								{
									break;
								}
								goto IL_014c;
							case 0:
								return (byte)(1) != 0;
							case 8:
								flag &= flag2;
								if (!flag2)
								{
									num = 7;
									continue;
								}
								break;
							case 6:
								num2 += 1;
								flag2 = ((ConditionTask)(current)).Check((IUniAgent)(Owner), (IBlackboard)(blackboard));
								num = ((checkMode == ConditionList.ConditionsCheckMode.AllTrueRequired) ? 8 : 5);
								continue;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_008d;
							case 2:
								return (byte)(0) != 0;
							default:
								{
									current = enumerator.Current;
									if (current != null)
									{
										if (conditionFilter != null)
										{
											num = 4;
											continue;
										}
										goto IL_014c;
									}
									num = 2;
									continue;
								}
								IL_014c:
								num = 6;
								continue;
							}
							goto IL_011a;
							continue;
							end_IL_008d:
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
				if (num2 == 0)
				{
					return 0 switch
					{
						_ => (byte)(1) != 0, 
					};
				}
				return flag;
			}
			}
			TraceRt.E0((ExprUtility.Multiply((614737561), (-1833117738))));
			goto IL_004c;
		}

		public static void ExecuteActionTask(IUniAgent agent, cfg.script.CActionTask actionTask)
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((395553374));
			}
			try
			{
				switch (0)
				{
				default:
					((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(actionTask)).SetOwnerSystem((ITaskSystem)(ScriptUtil.s_graph));
					((SimpleTask)(actionTask)).Execute((IUniAgent)(agent));
					break;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
					Log.Error((Exception)(ex));
					break;
				}
			}
			switch (0)
			{
			}
			((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(actionTask)).ClearCxt();
		}
	}
}
