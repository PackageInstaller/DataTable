namespace VGame.FunctionView
{
	public static class CultivationDisplayUtility
	{
		private static bool cutNextGlobalCamera;

		public static void MarkCutNextGlobalCamera(CultivationStageSwitchContext context)
		{
			int num = 3;
			IStoryDataProvider storyDataProvider = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					num3 = 0;
					goto IL_00b3;
				case 5:
					num3 = 0;
					goto IL_00b3;
				case 4:
					num3 = ((((IStoryDataProvider)(storyDataProvider)).GetEditingCharacterPosition() == -1) ? 1 : 0);
					goto IL_00b3;
				case 1:
				{
					IStoryDataProvider storyDataProvider2 = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider2 == null)
					{
						storyDataProvider = storyDataProvider2;
						num = 5;
					}
					else
					{
						storyDataProvider = storyDataProvider2;
						num = 4;
					}
					break;
				}
				default:
					num = ((context.EnterType != (cfg.Cultivation.EScheduleStageEnterType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 1);
					break;
				case 0:
					{
						cutNextGlobalCamera = (byte)num2 != 0;
						return;
					}
					IL_00b3:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}

		public static bool ConsumeCutNextGlobalCamera()
		{
			switch ((!cutNextGlobalCamera) ? 1 : 0)
			{
			default:
				return (byte)(0) != 0;
			case 0:
				cutNextGlobalCamera = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				return (byte)(1) != 0;
			}
		}

		public static void ClearCutNextGlobalCamera()
		{
			cutNextGlobalCamera = (byte)(0) != 0;
		}

		public static CCultivationStandby GetStandbyCfg()
		{
			int num = 2;
			cfg.Cultivation.ScheduleStandby scheduleStandby = default;
			IStoryDataProvider storyDataProvider = default;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 4:
					num4 = ((cfg.Cultivation.ScheduleStandby)(scheduleStandby)).NightStandbyID;
					goto IL_0154;
				case 6:
					num4 = 0;
					goto IL_0154;
				case 0:
					num4 = ((cfg.Cultivation.ScheduleStandby)(scheduleStandby)).DayStandbyID;
					goto IL_0154;
				case 3:
				{
					int num5 = ((IStoryDataProvider)(storyDataProvider)).GetScheduleID();
					eScheduleStageType = ((IStoryDataProvider)(storyDataProvider)).GetScheduleStage();
					cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((num5));
					if (cCultivationSchedule != null)
					{
						num = 5;
						break;
					}
					return null;
				}
				case 5:
				{
					bool flag = CultivationDisplayUtility.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType)) == (cfg.Cultivation.EActionStage)ExprUtility.Xor((-2097817526), (-2097817525));
					int num6 = ((IStoryDataProvider)(storyDataProvider)).GetWeatherID();
					int num7 = ((IStoryDataProvider)(storyDataProvider)).GetCurrentRegionID();
					scheduleStandby = ((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).GetRegionStandby((num7), (num6));
					if (scheduleStandby == null)
					{
						num = 6;
					}
					else
					{
						num = ((!flag) ? 4 : 0);
					}
					break;
				}
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider != null)
					{
						num = 3;
						break;
					}
					return null;
				case 1:
					{
						int num2 = num3;
						return ((TbCultivationStandby)(((Tables)(CfgManager.tables)).TbCultivationStandby)).GetOrDefault((num2));
					}
					IL_0154:
					num3 = num4;
					num = 1;
					break;
				}
			}
		}

		public static bool IsStandbyStationTemplateActive(StoryComponent storyComp)
		{
			int num;
			if (storyComp != null)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0121;
			IL_0121:
			num = 6;
			goto IL_000c;
			IL_000c:
			StorySceneManager storySceneManager = default;
			CCultivationStandby cCultivationStandby = default;
			int num3 = default;
			ActorSlotInfo actorSlotInfo = default;
			object obj3 = default;
			GameObject gameObject = default;
			CharacterTeamSlot current = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					storySceneManager = StationTemplateManager.instance;
					cCultivationStandby = CultivationDisplayUtility.GetStandbyCfg();
					num = ((!(UnityEngine.Object)(storySceneManager) == (UnityEngine.Object)(null) && cCultivationStandby != null) ? 8 : 1);
					continue;
				case 4:
					if ((UnityEngine.Object)(storySceneManager.mainCamera) != (UnityEngine.Object)(Camera.main))
					{
						goto IL_00e7;
					}
					num = 0;
					continue;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					if (storySceneManager.stationTemplate.ID == ((CCultivationStandby)(cCultivationStandby)).TemplateID)
					{
						num = 4;
						continue;
					}
					goto IL_00e7;
				case 8:
					if (storySceneManager.stationTemplate != null)
					{
						num = 5;
						continue;
					}
					goto IL_00e7;
				case 6:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					{
						List<ActorSlotInfo> actorSlots = storySceneManager.actorSlots;
						int num2 = 0;
						List<CharacterTeamSlot>.Enumerator enumerator = ((StoryComponent)(storyComp)).CharacterSlots.GetEnumerator();
						try
						{
							while (true)
							{
								IL_021c:
								num = 7;
								while (true)
								{
									object obj4;
									object obj2;
									switch (num)
									{
									case 6:
										num2 = ExprUtility.Add((num2), (1));
										break;
									case 12:
										return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									case 2:
										obj4 = null;
										goto IL_039a;
									case 0:
									{
										ActorSlotInfo actorSlotInfo2 = actorSlots[num3];
										if (actorSlotInfo2 == null)
										{
											actorSlotInfo = actorSlotInfo2;
											num = 2;
										}
										else
										{
											actorSlotInfo = actorSlotInfo2;
											num = 9;
										}
										continue;
									}
									case 11:
										num = ((UnityEngine.Object)(obj3) != (UnityEngine.Object)(gameObject) ? 12 : 6);
										continue;
									case 1:
										obj2 = ((CharacterTeamSlot)(current)).GetCharacterGameObject();
										goto IL_0370;
									case 10:
										if (num3 < actorSlots.Count)
										{
											num = 0;
											continue;
										}
										goto IL_0336;
									default:
										current = enumerator.Current;
										if (current == null)
										{
											obj2 = null;
											goto IL_0370;
										}
										num = 1;
										continue;
									case 5:
										return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									case 9:
										obj4 = actorSlotInfo.actor;
										goto IL_039a;
									case 7:
										if (enumerator.MoveNext())
										{
											num = 8;
											continue;
										}
										goto end_IL_0195;
									case 4:
										if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 10;
											continue;
										}
										goto IL_0336;
									case 13:
										num3 = ((CharacterTeamSlot)(current)).GetPosition();
										if (actorSlots != null)
										{
											num = 4;
											continue;
										}
										goto IL_0336;
									case 3:
										{
											gameObject = (GameObject)obj;
											if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
											{
												num = 13;
												continue;
											}
											break;
										}
										IL_0370:
										obj = obj2;
										num = 3;
										continue;
										IL_039a:
										obj3 = obj4;
										num = 11;
										continue;
										IL_0336:
										num = 5;
										continue;
									}
									goto IL_021c;
									continue;
									end_IL_0195:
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
							_ => num2 > 0, 
						};
					}
					IL_00e7:
					num = 7;
					continue;
				}
				if (StationTemplateManager.HasInstance())
				{
					num = 3;
					continue;
				}
				break;
			}
			goto IL_0121;
		}

		public static cfg.Cultivation.EActionStage GetActionStage(cfg.Cultivation.EScheduleStageType scheduleStage)
		{
			int num = 3;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)(100))
					{
						goto IL_00b0;
					}
					goto IL_00d5;
				case 7:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)60)
					{
						num = 9;
						break;
					}
					goto IL_00b0;
				case 2:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)(120))
					{
						goto IL_00b0;
					}
					goto IL_00d5;
				case 0:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)110)
					{
						num = 2;
						break;
					}
					goto IL_00b0;
				case 8:
					num = (((int)eScheduleStageType > 100) ? 0 : 6);
					break;
				case 5:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)80)
					{
						goto IL_00b0;
					}
					goto IL_00d5;
				default:
					eScheduleStageType = scheduleStage;
					num = (((int)eScheduleStageType <= 80) ? 7 : 8);
					break;
				case 6:
					if ((uint)(eScheduleStageType - 90) > (uint)(1))
					{
						num = 4;
						break;
					}
					goto IL_00b0;
				case 9:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((2093228793), (-2093228723)))
					{
						num = 5;
						break;
					}
					goto IL_00b0;
				case 1:
					{
						return (cfg.Cultivation.EActionStage)(1);
					}
					IL_00d5:
					num = 1;
					break;
					IL_00b0:
					return (cfg.Cultivation.EActionStage)2;
				}
			}
		}

		public static CultivationResolvedActionGroup GetActionCfgByIp(IPCharacterEnum characterIP, int camTemplateID, int positionID)
		{
			CCultivationActionGroup cCultivationActionGroup = default;
			IStoryDataProvider storyDataProvider = default;
						goto __obf_state_169_default;
			__obf_state_169_1:
				return new CultivationResolvedActionGroup(characterIP, cCultivationActionGroup);
			__obf_state_169_default:
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider == null)
				{
					return null;
				}
				goto __obf_state_169_0;
			__obf_state_169_0:
				cCultivationActionGroup = CultivationActionGroupResolver.Resolve((Tables)(CfgManager.tables), (IReadOnlyList<int>)(((IStoryDataProvider)(storyDataProvider)).GetCharacterStatusByIP((IPCharacterEnum)((int)characterIP))), (IPCharacterEnum)((int)characterIP), (camTemplateID), (positionID));
				if (cCultivationActionGroup != null)
				{
					goto __obf_state_169_1;
				}
				return null;


		}
	}
}
