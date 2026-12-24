namespace VGame.UniScript.Impl
{
	public class GS_SceneTaskTriggerHandler : AFlowNodeHandler<GS_SceneTaskTrigger>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SceneTaskTriggerHandler <>4__this;

			public GS_SceneTaskTrigger self;

			internal void <RegisterPorts>b__0(Flow flow)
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
					((GS_SceneTaskTriggerHandler)(<>4__this)).Exec((flow), (GS_SceneTaskTrigger)(self));
					return;
				}
				TraceRt.E0((386377256));
				goto IL_0029;
			}
		}

		public override void RegisterPorts(GS_SceneTaskTrigger self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0095;
			IL_0095:
			num = 3;
			goto IL_0008;
			IL_0008:
			GS_SceneTaskTrigger gS_SceneTaskTrigger4 = default;
			ValueInput<IUniAgent> valueInput2 = default;
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput = default;
			GS_SceneTaskTrigger gS_SceneTaskTrigger = default;
			while (true)
			{
				GS_SceneTaskTrigger gS_SceneTaskTrigger2;
				FlowOutput flowOutput2;
				GS_SceneTaskTrigger gS_SceneTaskTrigger3;
				ValueInput<IUniAgent> valueInput;
				switch (num)
				{
				case 5:
					gS_SceneTaskTrigger4.owner = valueInput2;
					gS_SceneTaskTrigger2 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SceneTaskTrigger = gS_SceneTaskTrigger2;
						num = 0;
						continue;
					}
					goto IL_012e;
				case 4:
					gS_SceneTaskTrigger3 = gS_SceneTaskTrigger4;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (ExprUtility.Xor((1607455064), (1265727335))));
					goto IL_0112;
				case 3:
					obj = new <>c__DisplayClass0_0();
					obj.<>4__this = this;
					obj.self = self;
					gS_SceneTaskTrigger3 = obj.self;
					valueInput = ((FlowNode)(obj.self)).AddValueInput<IUniAgent>((string)("Owner"), (string)("Owner"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_SceneTaskTrigger4 = gS_SceneTaskTrigger3;
						num = 4;
						continue;
					}
					goto IL_0112;
				case 0:
					gS_SceneTaskTrigger2 = gS_SceneTaskTrigger;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (102644328));
					goto IL_012e;
				case 2:
					{
						gS_SceneTaskTrigger.output = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_012e:
					flowOutput = flowOutput2;
					gS_SceneTaskTrigger = gS_SceneTaskTrigger2;
					num = 2;
					continue;
					IL_0112:
					valueInput2 = valueInput;
					gS_SceneTaskTrigger4 = gS_SceneTaskTrigger3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((123504118));
			goto IL_0095;
		}

		private unsafe void Exec(Flow flow, GS_SceneTaskTrigger self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0009;
			}
			goto IL_0061;
			IL_0061:
			num = 2;
			goto IL_0009;
			IL_0009:
			Entity entity4 = default;
			Entity entity2 = default;
			List<Entity> list = default;
			FP one = default;
			Entity entity3 = default;
			NumericComponent numericComponent = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = entity4;
					goto IL_009c;
				case 2:
					entity4 = ((Node)(self)).GraphAgent<Entity>();
					if (entity4 == null)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					obj = ((ValueInput<IUniAgent>)(self.owner)).value as Entity;
					if (obj == null)
					{
						entity2 = (Entity)obj;
						num = 1;
						continue;
					}
					goto IL_009c;
				case 0:
					{
						Entity entity = entity2;
						Numeric numeric = ((TbNumeric)(((Tables)(CfgManager.tables)).TbNumeric)).GetOrDefault((ENumericId)(36));
						PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									((Entity)(entity)).GetRelativeEntity((EOwnerType)(1), (((byte)(0))) != 0, (List<Entity>)(list));
									one = FP.One;
									if (numeric != null)
									{
										goto IL_00f6;
									}
									break;
								case 0:
								{
									List<Entity>.Enumerator enumerator = list.GetEnumerator();
									try
									{
										while (true)
										{
											IL_019c:
											num = 3;
											while (true)
											{
												switch (num)
												{
												case 0:
												{
													NumericComponent numericComponent2 = ((Entity)(entity3)).GetComponent<NumericComponent>();
													if (numericComponent2 == null)
													{
														numericComponent = numericComponent2;
														num = 2;
													}
													else
													{
														numericComponent = numericComponent2;
														num = 1;
													}
													continue;
												}
												case 3:
													if (!enumerator.MoveNext())
													{
														goto end_IL_014c;
													}
													num = 4;
													continue;
												case 2:
												case 5:
													break;
												default:
												{
													Entity current = enumerator.Current;
													if (current == null)
													{
														entity3 = current;
														num = 5;
													}
													else
													{
														entity3 = current;
														num = 0;
													}
													continue;
												}
												case 1:
													((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(36), (ENumericPart)(1), (one), (((Node)(self)).graph));
													break;
												}
												goto IL_019c;
												continue;
												end_IL_014c:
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
									break;
								}
								}
								break;
								IL_00f6:
								num = 0;
							}
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 3:
									teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
									if (teamEntity != null)
									{
										num = 1;
										break;
									}
									goto IL_0342;
								case 1:
									((EventDispatcherComponent)(((Entity)(((Entity)(teamEntity)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireLogicAndViewEvent((new Evt_RoundScoreEvent
									{
										team = teamEntity,
										TeamId = ((TeamEntity)(teamEntity)).TeamId,
										isWinner = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0),
										roundScoreChangeType = (EScenePassiveUIType)2
									}));
									goto IL_0342;
								default:
									if (((BattleScriptComponent)(((Entity)(((Node)(self)).GraphAgent<Entity>())).GetBattleScriptComponent())).BInit)
									{
										num = 3;
										break;
									}
									goto IL_0342;
								case 2:
									{
										((FlowOutput)(self.output)).Call((flow));
										return;
									}
									IL_0342:
									num = 2;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_009c:
					entity2 = (Entity)obj;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((4037980));
			goto IL_0061;
		}
	}
}
