namespace VGame.UniScript.Impl
{
	public class TS_SimpleTaskHandler : AFlowNodeHandler<TS_SimpleTask>
	{
		public override void RegisterPorts(TS_SimpleTask self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0026;
			IL_0026:
			num = 3;
			goto IL_000b;
			IL_000b:
			FlowOutput flowOutput = default;
			TS_SimpleTask tS_SimpleTask = default;
			while (true)
			{
				TS_SimpleTask tS_SimpleTask2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 3:
					((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 0;
							goto IL_0008;
						}
						goto IL_0055;
						IL_0055:
						num2 = 1;
						goto IL_0008;
						IL_0008:
						while (true)
						{
							switch (num2)
							{
							case 1:
								num2 = ((self.actionList != null) ? 4 : 2);
								continue;
							case 2:
								((FlowOutput)(self.Out)).Call((f));
								return;
							case 4:
								((Task)(self.actionList)).SetParent((self));
								((Task)(self.actionList)).SetOwnerSystem((ITaskSystem)(((Node)(self)).rootGraph));
								if (self.actionList.actions != null)
								{
									num2 = 3;
									continue;
								}
								goto IL_0191;
							case 3:
								{
									List<SimpleTask>.Enumerator enumerator = self.actionList.actions.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0138:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 0:
													if (enumerator.MoveNext())
													{
														num2 = 1;
														continue;
													}
													goto end_IL_0105;
												}
												((Task)(enumerator.Current)).SetOwnerSystem((ITaskSystem)(((Node)(self)).rootGraph));
												goto IL_0138;
												continue;
												end_IL_0105:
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
									goto IL_0191;
								}
								IL_0191:
								switch (0)
								{
								default:
									((SimpleTask)(self.actionList)).Execute((IUniAgent)(((ATargetScriptBase)(self)).Owner<Entity>() as IUniAgent));
									((FlowOutput)(self.Out)).Call((f));
									break;
								}
								return;
							}
							break;
						}
						TraceRt.E0((295008580));
						goto IL_0055;
					})), (string)(""));
					tS_SimpleTask2 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_SimpleTask = tS_SimpleTask2;
						num = 2;
						continue;
					}
					goto IL_00d8;
				case 2:
					tS_SimpleTask2 = tS_SimpleTask;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (188495014));
					goto IL_00d8;
				case 1:
					{
						tS_SimpleTask.Out = flowOutput;
						return;
					}
					IL_00d8:
					flowOutput = flowOutput2;
					tS_SimpleTask = tS_SimpleTask2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((63859160));
			goto IL_0026;
		}
	}
}
