namespace VGame.UniScript.Impl
{
	public class GS_NaluluPuppetDisappearHandler : AFlowNodeHandler<GS_NaluluPuppetDisappear>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public GS_NaluluPuppetDisappearHandler <>4__this;

			public GS_NaluluPuppetDisappear self;

			internal void <RegisterPorts>b__0(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0041;
				IL_0041:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((GS_NaluluPuppetDisappearHandler)(<>4__this)).Exec((flow), (GS_NaluluPuppetDisappear)(self));
					return;
				}
				TraceRt.E0((ExprUtility.Xor((321941628), (377520319))));
				goto IL_0041;
			}
		}

		private const int PuppetConfigId = 70007001;

		public override void RegisterPorts(GS_NaluluPuppetDisappear self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			GS_NaluluPuppetDisappear gS_NaluluPuppetDisappear = default;
			FlowOutput flowOutput = default;
			<>c__DisplayClass1_0 obj = default;
			while (true)
			{
				GS_NaluluPuppetDisappear gS_NaluluPuppetDisappear2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 1:
					gS_NaluluPuppetDisappear2 = gS_NaluluPuppetDisappear;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (518104690));
					goto IL_00be;
				case 2:
					obj = new <>c__DisplayClass1_0();
					obj.<>4__this = this;
					obj.self = self;
					gS_NaluluPuppetDisappear2 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_NaluluPuppetDisappear = gS_NaluluPuppetDisappear2;
						num = 1;
						continue;
					}
					goto IL_00be;
				case 3:
					{
						gS_NaluluPuppetDisappear.output = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00be:
					flowOutput = flowOutput2;
					gS_NaluluPuppetDisappear = gS_NaluluPuppetDisappear2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1867589699), (-2058019625))));
			goto IL_0020;
		}

		private void Exec(Flow flow, GS_NaluluPuppetDisappear self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0040;
			IL_0040:
			num = 3;
			goto IL_0009;
			IL_0009:
			TeamComponent teamComponent = default;
			Unit unit = default;
			TeamEntity current = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					teamComponent = ((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<TeamComponent>();
					if (teamComponent != null)
					{
						num = 0;
						continue;
					}
					goto IL_0229;
				case 3:
					unit = ((Node)(self)).GraphAgent<Unit>();
					if (unit == null)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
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
									num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (((TeamEntity)(current)).TeamId == ((Unit)(unit)).Group)
											{
												goto IL_00bf;
											}
											break;
										case 0:
										{
											List<Unit>.Enumerator enumerator2 = ((TeamEntity)(current)).TeamMember.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0141:
													num = 1;
													while (true)
													{
														switch (num)
														{
														case 1:
															if (!enumerator2.MoveNext())
															{
																goto end_IL_0116;
															}
															num = 0;
															continue;
														case 2:
															((PuppetOwnerComponent)(puppetOwnerComponent)).InputKey((70007001), (EInputKey)(312));
															break;
														default:
															puppetOwnerComponent = ((Entity)(enumerator2.Current)).GetComponent<PuppetOwnerComponent>();
															if (puppetOwnerComponent != null)
															{
																num = 2;
																continue;
															}
															break;
														}
														goto IL_0141;
														continue;
														end_IL_0116:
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
										IL_00bf:
										num = 0;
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
						goto IL_0229;
					}
					IL_0229:
					switch (0)
					{
					}
					((FlowOutput)(self.output)).Call((flow));
					return;
				}
				break;
			}
			TraceRt.E0((424157362));
			goto IL_0040;
		}
	}
}
