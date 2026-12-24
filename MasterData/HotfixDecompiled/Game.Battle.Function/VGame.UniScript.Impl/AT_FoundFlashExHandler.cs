namespace VGame.UniScript.Impl
{
	public class AT_FoundFlashExHandler : ASimpleTaskHandler<AT_FoundFlashEx>
	{
		protected override void OnExecuteInEditor(AT_FoundFlashEx task)
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((411443657));
			}
		}

		protected IActor FindTarget(AT_FoundFlashEx task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_00e2;
			IL_00e2:
			num = 0;
			goto IL_0009;
			IL_0009:
			IActor result = default;
			ActionClip actionClip = default;
			Timeline timeline = default;
			ActorGroup actorGroup2 = default;
			ActorGroup actorGroup3 = default;
			ActorGroup actorGroup = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					result = null;
					actionClip = ((Task)(task)).parent as ActionClip;
					if (actionClip == null)
					{
						return result;
					}
					num = 2;
					continue;
				case 2:
					timeline = ((ActionClip)(actionClip)).root as Timeline;
					if (timeline == null)
					{
						return result;
					}
					num = 4;
					continue;
				case 4:
				{
					bool flag = ((ActorGroup)(((ActionClip)(actionClip)).Group as ActorGroup)).bEnemy;
					switch (task.SearchType)
					{
					case AT_FoundFlashEx.ESearchTargetType.Owner:
						num = 1;
						continue;
					case AT_FoundFlashEx.ESearchTargetType.TeamIdx:
						num = 1;
						goto IL_01a3;
					case AT_FoundFlashEx.ESearchTargetType.Self:
						num = 0;
						goto IL_01a3;
					case AT_FoundFlashEx.ESearchTargetType.ConfigID:
						{
							switch (0)
							{
							}
							List<TimelineGroup>.Enumerator enumerator = timeline.groups.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0400:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 3:
											if (task.bEnemy ^ (flag == ((ActorGroup)(actorGroup2)).bEnemy))
											{
												num = 4;
												continue;
											}
											break;
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0329;
											}
											num = 0;
											continue;
										default:
											actorGroup2 = enumerator.Current as ActorGroup;
											if (actorGroup2 != null)
											{
												num = 3;
												continue;
											}
											break;
										case 2:
											if (((IActor)(((TimelineGroup)(actorGroup2)).actor)).ConfigId == task.configID)
											{
												num = 5;
												continue;
											}
											break;
										case 5:
											result = ((TimelineGroup)(actorGroup2)).actor;
											goto end_IL_0329;
										case 4:
											if (!((ActorGroup)(actorGroup2)).bGeneral)
											{
												num = 2;
												continue;
											}
											break;
										}
										goto IL_0400;
										continue;
										end_IL_0329:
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
						IL_01a3:
						switch (num)
						{
						default:
							result = ((ActionClip)(actionClip)).actor;
							break;
						case 1:
						{
							List<TimelineGroup>.Enumerator enumerator = timeline.groups.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0265:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 2:
											result = ((TimelineGroup)(actorGroup3)).actor;
											goto end_IL_01f0;
										default:
											actorGroup3 = enumerator.Current as ActorGroup;
											if (actorGroup3 != null)
											{
												num = 5;
												continue;
											}
											break;
										case 5:
											if (task.bEnemy ^ (flag == ((ActorGroup)(actorGroup3)).bEnemy))
											{
												num = 3;
												continue;
											}
											break;
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_01f0;
											}
											num = 1;
											continue;
										case 3:
											if (((ActorGroup)(actorGroup3)).bGeneral)
											{
												num = 4;
												continue;
											}
											break;
										case 4:
											if (((ActorGroup)(actorGroup3)).teamIdx == task.TeamIdx)
											{
												num = 2;
												continue;
											}
											break;
										}
										goto IL_0265;
										continue;
										end_IL_01f0:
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
					}
					goto IL_0439;
				}
				case 1:
					{
						List<TimelineGroup>.Enumerator enumerator = timeline.groups.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0161:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										result = ((TimelineGroup)(actorGroup)).actor;
										goto end_IL_0109;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0109;
									}
									actorGroup = enumerator.Current as ActorGroup;
									if (actorGroup != null)
									{
										num = 2;
										continue;
									}
									goto IL_0161;
									continue;
									end_IL_0109:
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
						goto IL_0439;
					}
					IL_0439:
					return result;
				}
				break;
			}
			TraceRt.E0((442311784));
			goto IL_00e2;
		}

		protected override void OnExecute(AT_FoundFlashEx task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_017e;
			IL_017e:
			num = 4;
			goto IL_000c;
			IL_000c:
			SerializableUnit serializableUnit = default;
			IActor actor = default;
			TSQuaternion tSQuaternion = default;
			TSVector tSVector = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					serializableUnit = ((ActionClip)(((Task)(task)).parent as ActionClip)).actor as SerializableUnit;
					actor = ((AT_FoundFlashExHandler)(this)).FindTarget((AT_FoundFlashEx)(task));
					if (serializableUnit != null && actor != null)
					{
						num = 7;
						continue;
					}
					return;
				case 2:
					tSQuaternion = (((ITransform)(actor)).Rotation) * (TSQuaternion.Euler((task.offsetEuler)));
					goto IL_01c0;
				case 0:
					((PhysicsComponent)(((Entity)(((SerializableUnit)(serializableUnit)).Unit)).GetComponent<PhysicsComponent>())).SetPositionAndRotation((tSVector), (tSQuaternion), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 5:
					tSVector = (((ITransform)(actor)).Position) + ((((ITransform)(actor)).Rotation) * (task.offsetPos));
					goto IL_0197;
				case 7:
					tSVector = ((SerializableUnit)(serializableUnit)).Position;
					tSQuaternion = ((SerializableUnit)(serializableUnit)).Rotation;
					if (task.bChangePos)
					{
						num = 5;
						continue;
					}
					goto IL_0197;
				case 1:
					if (((SerializableUnit)(serializableUnit)).Unit != null)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					{
						if (task.bChangeRot)
						{
							num = 2;
							continue;
						}
						goto IL_01c0;
					}
					IL_01c0:
					num = 1;
					continue;
					IL_0197:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((331545175));
			goto IL_017e;
		}
	}
}
