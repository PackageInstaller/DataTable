namespace VGame.UniScript.Impl
{
	public class GS_NaluluPuppetAtkHandler : AFlowNodeHandler<GS_NaluluPuppetAtk>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public GS_NaluluPuppetAtkHandler <>4__this;

			public GS_NaluluPuppetAtk self;

			internal void <RegisterPorts>b__0(Flow flow)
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
					((GS_NaluluPuppetAtkHandler)(<>4__this)).Exec((flow), (GS_NaluluPuppetAtk)(self));
					return;
				}
				TraceRt.E0((164312655));
				goto IL_0032;
			}
		}

		private const int PuppetConfigId = 70007001;

		public override void RegisterPorts(GS_NaluluPuppetAtk self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass1_0 obj = default;
			FlowOutput flowOutput = default;
			GS_NaluluPuppetAtk gS_NaluluPuppetAtk = default;
			while (true)
			{
				GS_NaluluPuppetAtk gS_NaluluPuppetAtk2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 1:
					obj = new <>c__DisplayClass1_0();
					obj.<>4__this = this;
					obj.self = self;
					gS_NaluluPuppetAtk2 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_NaluluPuppetAtk = gS_NaluluPuppetAtk2;
						num = 2;
						continue;
					}
					goto IL_00c4;
				case 2:
					gS_NaluluPuppetAtk2 = gS_NaluluPuppetAtk;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (1641046119 ^ 0x7C82A543));
					goto IL_00c4;
				case 3:
					{
						gS_NaluluPuppetAtk.output = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00c4:
					flowOutput = flowOutput2;
					gS_NaluluPuppetAtk = gS_NaluluPuppetAtk2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((142191737), (62865997))));
			goto IL_0020;
		}

		private void Exec(Flow flow, GS_NaluluPuppetAtk self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_0055;
			IL_0055:
			num = 1;
			goto IL_000c;
			IL_000c:
			TeamComponent teamComponent = default;
			Unit unit = default;
			TeamEntity current = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			Unit unit5 = default;
			ref Evt_PointEvent reference5 = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_PointEvent reference2 = default;
			TeamEntity teamEntity = default;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_PointEvent reference4 = default;
			int teamId2 = default;
			Evt_PointEvent evt_PointEvent = default;
			Unit unit3 = default;
			ref Evt_PointEvent reference = default;
			int teamId = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					teamComponent = ((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<TeamComponent>();
					if (teamComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_0250;
				case 1:
					unit = ((Node)(self)).GraphAgent<Unit>();
					if (unit == null)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					{
						List<TeamEntity>.Enumerator enumerator = ((TeamComponent)(teamComponent)).TeamList.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (((TeamEntity)(current)).TeamId == ((Unit)(unit)).Group)
											{
												goto IL_00d3;
											}
											break;
										case 1:
										{
											List<Unit>.Enumerator enumerator2 = ((TeamEntity)(current)).TeamMember.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0188:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 2:
															((PuppetOwnerComponent)(puppetOwnerComponent)).InputKey((ExprUtility.Multiply((119206371), (-2078165229))), (EInputKey)(102));
															break;
														default:
															puppetOwnerComponent = ((Entity)(enumerator2.Current)).GetComponent<PuppetOwnerComponent>();
															if (puppetOwnerComponent != null)
															{
																num = 2;
																continue;
															}
															break;
														case 0:
															if (enumerator2.MoveNext())
															{
																num = 1;
																continue;
															}
															goto end_IL_011f;
														}
														goto IL_0188;
														continue;
														end_IL_011f:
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
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											break;
										}
										}
										break;
										IL_00d3:
										num = 1;
									}
									continue;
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
						goto IL_0250;
					}
					IL_0250:
					num = 4;
					while (true)
					{
						Unit unit6;
						ref Evt_PointEvent reference6;
						int num3;
						EventSystem eventSystem3;
						Scene scene3;
						ref Evt_PointEvent reference3;
						int num2;
						switch (num)
						{
						case 0:
							unit6 = unit5;
							reference6 = ref reference5;
							num3 = 0;
							goto IL_03ea;
						case 6:
							eventSystem3 = eventSystem2;
							scene3 = scene2;
							reference3 = ref reference2;
							num2 = 0;
							goto IL_03b6;
						case 2:
							unit6 = unit5;
							reference6 = ref reference5;
							num3 = ((TeamEntity)(teamEntity)).TeamId;
							goto IL_03ea;
						case 5:
							eventSystem3 = eventSystem2;
							scene3 = scene2;
							reference3 = ref reference2;
							num2 = ((TeamEntity)(teamEntity)).TeamId;
							goto IL_03b6;
						case 3:
						{
							EventSystem eventSystem5 = eventSystem4;
							Scene scene5 = scene4;
							reference4.TeamId = teamId2;
							evt_PointEvent.EventID = 57;
							evt_PointEvent.IsTeam = (byte)(0) != 0;
							((EventSystem)(eventSystem5)).Publish((Scene)(scene5), (evt_PointEvent));
							Unit unit4 = unit;
							evt_PointEvent = new Evt_PointEvent
							{
								Unit = unit,
								Team = teamEntity,
								UnitId = ((Unit)(unit)).LogicId
							};
							if (teamEntity == null)
							{
								reference5 = ref evt_PointEvent;
								unit5 = unit4;
								num = 0;
							}
							else
							{
								reference5 = ref evt_PointEvent;
								unit5 = unit4;
								num = 2;
							}
							break;
						}
						default:
						{
							teamEntity = ((Entity)(unit)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(unit)).DomainScene();
							evt_PointEvent = new Evt_PointEvent
							{
								Unit = unit,
								Team = teamEntity,
								UnitId = ((Unit)(unit)).LogicId
							};
							if (teamEntity == null)
							{
								reference2 = ref evt_PointEvent;
								scene2 = scene;
								eventSystem2 = eventSystem;
								num = 6;
							}
							else
							{
								reference2 = ref evt_PointEvent;
								scene2 = scene;
								eventSystem2 = eventSystem;
								num = 5;
							}
							break;
						}
						case 1:
							{
								Unit unit2 = unit3;
								reference.TeamId = teamId;
								evt_PointEvent.EventID = 57;
								evt_PointEvent.IsTeam = (byte)(0) != 0;
								((Entity)(unit2)).FireBattlePoint((evt_PointEvent));
								((FlowOutput)(self.output)).Call((flow));
								return;
							}
							IL_03b6:
							teamId2 = num2;
							reference4 = ref reference3;
							scene4 = scene3;
							eventSystem4 = eventSystem3;
							num = 3;
							break;
							IL_03ea:
							teamId = num3;
							reference = ref reference6;
							unit3 = unit6;
							num = 1;
							break;
						}
					}
				}
				break;
			}
			TraceRt.E0((184682348));
			goto IL_0055;
		}
	}
}
