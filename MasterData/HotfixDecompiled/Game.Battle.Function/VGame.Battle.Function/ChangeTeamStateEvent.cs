namespace VGame.Battle.Function
{
	[Event(SceneType.Current)]
	public class ChangeTeamStateEvent : AEvent<Evt_ChangeTeamState>
	{
		protected override void Run(Scene scene, Evt_ChangeTeamState argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_01a7;
			IL_01a7:
			num = 9;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			TeamEntity team = default;
			int num3 = default;
			Unit unit = default;
			Unit current = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 = ((TeamEntity)(team)).GetViewForceIdx();
					num3 = 0;
					goto IL_0201;
				case 2:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (new Evt_TeamHiddenUnit
					{
						team = team,
						unit = unit,
						bPauseLogic = ((byte)(1) != 0),
						bIgnoreEff = ((byte)(1) != 0)
					}));
					goto IL_01f5;
				case 4:
					unit = ((TeamEntity)(team)).TeamMember[num3];
					if (num2 != -1)
					{
						num = 8;
						continue;
					}
					goto IL_0078;
				case 1:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (new Evt_TeamShowUnit
					{
						team = team,
						unit = unit,
						bIgnoreEff = ((byte)(1) != 0)
					}));
					goto IL_01f5;
				case 7:
					if (num3 < ((TeamEntity)(team)).TeamMember.Count)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					num3 += 1;
					goto IL_0201;
				case 8:
					if (num2 != num3)
					{
						num = 2;
						continue;
					}
					goto IL_0078;
				case 9:
					team = argv.Team;
					switch (((TeamEntity)(team)).state)
					{
					case ETeamState.Battle:
						num = 3;
						break;
					default:
						return;
					case ETeamState.View:
						num = 6;
						break;
					case ETeamState.Hidden:
						switch (0)
						{
						default:
						{
							List<Unit>.Enumerator enumerator = ((TeamEntity)(team)).TeamMember.GetEnumerator();
							try
							{
								while (true)
								{
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											return;
										}
										break;
									}
									Unit current2 = enumerator.Current;
									((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (new Evt_TeamHiddenUnit
									{
										team = team,
										unit = current2,
										bPauseLogic = ((byte)(1) != 0),
										bIgnoreEff = ((byte)(1) != 0)
									}));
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
					}
					continue;
				case 3:
					{
						List<Unit>.Enumerator enumerator = ((TeamEntity)(team)).TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (new Evt_TeamHiddenUnit
										{
											team = team,
											unit = current,
											bPauseLogic = ((byte)(1) != 0),
											bIgnoreEff = ((byte)(1) != 0)
										}));
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 2;
										continue;
									case 3:
										((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (new Evt_TeamShowUnit
										{
											team = team,
											unit = current,
											bIgnoreEff = ((byte)(1) != 0)
										}));
										break;
									default:
										current = enumerator.Current;
										num = ((current != ((TeamEntity)(team)).GetCurMainMember()) ? 1 : 3);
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
					IL_01f5:
					num = 5;
					continue;
					IL_0201:
					num = 7;
					continue;
					IL_0078:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((495618799));
			goto IL_01a7;
		}
	}
}
