namespace VGame.UniScript.Impl
{
	public class AT_FoundFlashEx_SingleHandler : ASimpleTaskHandler<AT_FoundFlashEx_Single>
	{
		protected Unit GetFlashOwner(AT_FoundFlashEx_Single task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_007c;
			IL_007c:
			num = 5;
			goto IL_000c;
			IL_000c:
			ActionClip actionClip = default;
			Unit unit = default;
			TeamComponent teamComponent = default;
			TeamEntity teamEntity = default;
			EFlashTarget target = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					actionClip = ((Task)(task)).parent as ActionClip;
					if (actionClip == null)
					{
						return null;
					}
					num = 4;
					continue;
				case 4:
					unit = ((SerializableUnit)(((ActionClip)(actionClip)).actor as SerializableUnit)).Unit;
					teamComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>();
					teamEntity = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit));
					target = task.Target;
					num = ((target == (EFlashTarget)(1)) ? 2 : 3);
					continue;
				case 3:
					if (target == (EFlashTarget)2)
					{
						num = 0;
						continue;
					}
					return unit;
				case 0:
					return ((TeamEntity)(((TeamComponent)(teamComponent)).GetOtherTeam((((TeamEntity)(teamEntity)).TeamId)))).GetCurMainMember();
				case 2:
					return ((TeamEntity)(teamEntity)).GetCurMainMember();
				}
				break;
			}
			TraceRt.E0((260796750));
			goto IL_007c;
		}

		protected Unit FindTarget(AT_FoundFlashEx_Single task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_00a3;
			IL_00a3:
			num = 4;
			goto IL_000c;
			IL_000c:
			Timeline timeline = default;
			ActionClip actionClip = default;
			Unit result = default;
			TeamEntity teamEntity = default;
			Unit current = default;
			TeamComponent teamComponent = default;
			ActorGroup actorGroup = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					timeline = ((ActionClip)(actionClip)).root as Timeline;
					if (timeline != null)
					{
						num = 1;
						continue;
					}
					return result;
				case 6:
					switch (task.SearchType)
					{
					case AT_FoundFlashEx.ESearchTargetType.Owner:
						num = 5;
						continue;
					case AT_FoundFlashEx.ESearchTargetType.TeamIdx:
						num = 0;
						goto IL_022d;
					case AT_FoundFlashEx.ESearchTargetType.Self:
						num = 1;
						goto IL_022d;
					case AT_FoundFlashEx.ESearchTargetType.ConfigID:
						{
							num = 2;
							goto IL_022d;
						}
						IL_022d:
						switch (num)
						{
						default:
							result = ((SerializableUnit)(((ActionClip)(actionClip)).actor as SerializableUnit)).Unit;
							break;
						case 0:
							result = ((TeamEntity)(teamEntity)).GetMemberByIdx((task.TeamIdx));
							break;
						case 2:
						{
							List<Unit>.Enumerator enumerator2 = ((TeamEntity)(teamEntity)).TeamMember.GetEnumerator();
							try
							{
								while (true)
								{
									IL_02ea:
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_02b1;
											}
											num = 1;
											continue;
										case 0:
											result = current;
											goto end_IL_02b1;
										}
										current = enumerator2.Current;
										if (((Unit)(current)).ConfigId == task.configID)
										{
											num = 0;
											continue;
										}
										goto IL_02ea;
										continue;
										end_IL_02b1:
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
					}
					goto IL_033f;
				case 2:
					teamEntity = ((TeamComponent)(teamComponent)).GetOtherTeam((((TeamEntity)(teamEntity)).TeamId));
					goto IL_00d6;
				case 1:
				{
					Unit unit = ((SerializableUnit)(((ActionClip)(actionClip)).actor as SerializableUnit)).Unit;
					teamComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>();
					teamEntity = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit));
					if (task.bEnemy)
					{
						num = 2;
						continue;
					}
					goto IL_00d6;
				}
				case 4:
					result = null;
					actionClip = ((Task)(task)).parent as ActionClip;
					if (actionClip != null)
					{
						num = 0;
						continue;
					}
					return result;
				case 5:
					{
						List<TimelineGroup>.Enumerator enumerator = timeline.groups.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01ed:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										result = ((SerializableUnit)(((TimelineGroup)(actorGroup)).actor as SerializableUnit)).Unit;
										goto end_IL_0184;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0184;
									}
									actorGroup = enumerator.Current as ActorGroup;
									if (actorGroup != null)
									{
										num = 0;
										continue;
									}
									goto IL_01ed;
									continue;
									end_IL_0184:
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
						goto IL_033f;
					}
					IL_033f:
					return result;
					IL_00d6:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((193569461));
			goto IL_00a3;
		}

		protected override void OnExecute(AT_FoundFlashEx_Single task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0174;
			IL_0174:
			num = 6;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			TSVector tSVector = default;
			TSQuaternion tSQuaternion = default;
			Unit unit2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).SetPositionAndRotation((tSVector), (tSQuaternion), (((byte)(1))) != 0);
					return;
				case 4:
					tSVector = ((Unit)(unit)).Position;
					tSQuaternion = ((Unit)(unit)).Rotation;
					if (task.bChangePos)
					{
						num = 0;
						continue;
					}
					goto IL_012d;
				case 2:
					tSQuaternion = (((Unit)(unit2)).Rotation) * (TSQuaternion.Euler((task.offsetEuler)));
					goto IL_005b;
				case 6:
					unit = ((AT_FoundFlashEx_SingleHandler)(this)).GetFlashOwner((AT_FoundFlashEx_Single)(task));
					unit2 = ((AT_FoundFlashEx_SingleHandler)(this)).FindTarget((AT_FoundFlashEx_Single)(task));
					if (unit != null && unit2 != null)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					tSVector = (((Unit)(unit2)).Position) + ((((Unit)(unit2)).Rotation) * (task.offsetPos));
					goto IL_012d;
				case 5:
					{
						if (task.bChangeRot)
						{
							num = 2;
							continue;
						}
						goto IL_005b;
					}
					IL_012d:
					num = 5;
					continue;
					IL_005b:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((910207612), (-824246201))));
			goto IL_0174;
		}
	}
}
