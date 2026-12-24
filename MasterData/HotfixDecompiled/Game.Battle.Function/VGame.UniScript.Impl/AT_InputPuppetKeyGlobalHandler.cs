namespace VGame.UniScript.Impl
{
	public class AT_InputPuppetKeyGlobalHandler : ASimpleTaskHandler<AT_InputPuppetKeyGlobal>
	{
		protected override void OnExecute(AT_InputPuppetKeyGlobal task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0073;
			IL_0073:
			num = 1;
			goto IL_0009;
			IL_0009:
			Unit unit = default;
			TeamComponent teamComponent = default;
			TeamEntity current = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					unit = ((Task)(task)).Agent<Unit>();
					teamComponent = ((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<TeamComponent>();
					if (teamComponent != null)
					{
						goto IL_0046;
					}
					return;
				case 2:
				{
					List<TeamEntity>.Enumerator enumerator = ((TeamComponent)(teamComponent)).TeamList.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							}
							if (!enumerator.MoveNext())
							{
								return;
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
										num = 1;
										continue;
									}
									goto IL_012e;
								case 3:
									if (((TeamEntity)(current)).TeamId != ((Unit)(unit)).Group)
									{
										num = 4;
										continue;
									}
									break;
								case 4:
									if (task.isMyTeam)
									{
										break;
									}
									goto IL_0100;
								case 1:
									if (task.isMyTeam)
									{
										goto IL_0100;
									}
									goto IL_012e;
								case 2:
									{
										List<Unit>.Enumerator enumerator2 = ((TeamEntity)(current)).TeamMember.GetEnumerator();
										try
										{
											while (true)
											{
												IL_01c6:
												num = 2;
												while (true)
												{
													switch (num)
													{
													case 1:
														((PuppetOwnerComponent)(puppetOwnerComponent)).InputKey((task.puppetConfigId), (EInputKey)((int)task.vKey));
														break;
													case 2:
														if (enumerator2.MoveNext())
														{
															num = 0;
															continue;
														}
														goto end_IL_015f;
													default:
														puppetOwnerComponent = ((Entity)(enumerator2.Current)).GetComponent<PuppetOwnerComponent>();
														if (puppetOwnerComponent != null)
														{
															num = 1;
															continue;
														}
														break;
													}
													goto IL_01c6;
													continue;
													end_IL_015f:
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
									IL_0100:
									num = 2;
									continue;
									IL_012e:
									num = 3;
									continue;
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
				}
				break;
				IL_0046:
				num = 2;
			}
			TraceRt.E0((383910757));
			goto IL_0073;
		}
	}
}
