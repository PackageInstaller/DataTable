namespace VGame.YIUI
{
	public static class CultivationAssistGuideUtil
	{
		private enum EProtocolGuideCondition
		{
			None,
			FreeAdvice,
			DateSchedule,
			Oversleep,
			PleasantVirtue,
			NightBattle,
			NightMeeting,
			LiveMemberCount
		}

		private struct ProtocolGuideEntry
		{
			public EGuideType GuideType;

			public EProtocolGuideCondition Condition;
		}

		private const int PleasantVirtueStatusID = 300019;

		private const int IAmFreeAssistCardID = 1204000017;

		private const int OversleepStatusID = 100042;

		private static readonly ProtocolGuideEntry[] DayProtocolGuides;

		private static readonly ProtocolGuideEntry[] NightProtocolGuides;

		public static void TryStartDayArrangementProtocolGuides()
		{
			CultivationAssistGuideUtil.TryStartProtocolGuides((cfg.Cultivation.EScheduleStageType)(20), (DayProtocolGuides));
		}

		public static bool IsDayProtocolGuide(int guideId)
		{
			return CultivationAssistGuideUtil.ContainsProtocolGuide((DayProtocolGuides), (guideId));
		}

		public static bool IsNightProtocolGuide(int guideId)
		{
			return CultivationAssistGuideUtil.ContainsProtocolGuide((NightProtocolGuides), (guideId));
		}

		private static bool ContainsProtocolGuide(ProtocolGuideEntry[] entries, int guideId)
		{
			int num = 2;
			int num2 = default;
			ProtocolGuideEntry[] array = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += 1;
					goto IL_0036;
				case 5:
					num = ((array[num2].GuideType != (EGuideType)guideId) ? 1 : 0);
					break;
				default:
					array = entries;
					num2 = 0;
					goto IL_0036;
				case 4:
					num = ((num2 >= array.Length) ? 3 : 5);
					break;
				case 0:
					return (byte)(1) != 0;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0036:
					num = 4;
					break;
				}
			}
		}

		public static void TryStartNightArrangementProtocolGuides()
		{
			CultivationAssistGuideUtil.TryStartProtocolGuides((cfg.Cultivation.EScheduleStageType)(90), (NightProtocolGuides));
		}

		private static void TryStartProtocolGuides(cfg.Cultivation.EScheduleStageType stage, ProtocolGuideEntry[] entries)
		{
			int num = 8;
			NewbieGuideComponent newbieGuideComponent = default;
			ProtocolGuideEntry[] array = default;
			int num2 = default;
			CultivationComponent cultivationComponent = default;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			ProtocolGuideEntry protocolGuideEntry = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					Log.Info((string)(ZString.Format((string)("[新手引导][协议卡] 开始检查待触发列表 阶段:{0} 数量:{1}"), (cfg.Cultivation.EScheduleStageType)((int)stage), (entries.Length))));
					newbieGuideComponent = ((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp();
					array = entries;
					num2 = 0;
					goto IL_011d;
				default:
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					eScheduleStageType = ((CultivationComponent)(cultivationComponent)).GetScheduleStage();
					num = ((eScheduleStageType != stage) ? 5 : 4);
					break;
				case 1:
					protocolGuideEntry = array[num2];
					num = ((!CultivationAssistGuideUtil.IsProtocolGuideReady((protocolGuideEntry), (CultivationComponent)(cultivationComponent), (NewbieGuideComponent)(newbieGuideComponent))) ? 2 : 6);
					break;
				case 9:
					Log.Info((string)(ZString.Format((string)("[新手引导][协议卡] 跳过触发：已有引导运行中 阶段:{0}"), (cfg.Cultivation.EScheduleStageType)((int)stage))));
					return;
				case 2:
					num2 += 1;
					goto IL_011d;
				case 0:
					num = ((num2 >= array.Length) ? 3 : 1);
					break;
				case 5:
					Log.Info((string)(ZString.Format((string)("[新手引导][协议卡] 跳过触发：阶段不符 期望:{0} 当前:{1}"), (cfg.Cultivation.EScheduleStageType)((int)stage), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType))));
					return;
				case 4:
					num = (GuideTriggerService.IsGuideRunning ? 9 : 7);
					break;
				case 6:
					Log.Info((string)(ZString.Format((string)("[新手引导][协议卡] 命中并触发 guideId:{0} 条件:{1} 阶段:{2}"), ((int)protocolGuideEntry.GuideType), (CultivationAssistGuideUtil.EProtocolGuideCondition)((int)protocolGuideEntry.Condition), (cfg.Cultivation.EScheduleStageType)((int)stage))));
					((NewbieGuideComponent)(newbieGuideComponent)).TriggerGuide(((int)protocolGuideEntry.GuideType), (System.Action)(null));
					return;
				case 3:
					{
						Log.Info((string)(ZString.Format((string)("[新手引导][协议卡] 无满足条件的引导可触发 阶段:{0}"), (cfg.Cultivation.EScheduleStageType)((int)stage))));
						return;
					}
					IL_011d:
					num = 0;
					break;
				}
			}
		}

		private static bool IsProtocolGuideReady(ProtocolGuideEntry entry, CultivationComponent cultivation, NewbieGuideComponent guideComp)
		{
			int num = 2;
			int guideType = default;
			while (true)
			{
				switch (num)
				{
				default:
					guideType = (int)entry.GuideType;
					num = (((NewbieGuideComponent)(guideComp)).IsGuideCompleted((guideType)) ? 0 : 1);
					break;
				case 0:
					Log.Info((string)(ZString.Format((string)("[新手引导][协议卡] 跳过：已完成 guideId:{0} 条件:{1}"), (guideType), (CultivationAssistGuideUtil.EProtocolGuideCondition)((int)entry.Condition))));
					return (byte)(0) != 0;
				case 1:
				{
					bool flag = CultivationAssistGuideUtil.IsProtocolGuideConditionMet((CultivationAssistGuideUtil.EProtocolGuideCondition)((int)entry.Condition), (CultivationComponent)(cultivation));
					Log.Info((string)(ZString.Format((string)("[新手引导][协议卡] 条件检查 guideId:{0} 条件:{1} 成立:{2}"), (guideType), (CultivationAssistGuideUtil.EProtocolGuideCondition)((int)entry.Condition), ((flag ? ((byte)1) : ((byte)0))) != 0)));
					return flag;
				}
				}
			}
		}

		private static bool IsProtocolGuideConditionMet(EProtocolGuideCondition condition, CultivationComponent cultivation)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					return CultivationAssistGuideUtil.HasLiveMemberCountEffect((CultivationScriptComponent)(((CultivationComponent)(cultivation)).ScriptComp()));
				case 3:
					return ((CultivationScheduleComponent)(((CultivationComponent)(cultivation)).ScheduleComp())).GetHasNightMeetingFlag();
				case 0:
					return ((CultivationScheduleComponent)(((CultivationComponent)(cultivation)).ScheduleComp())).HasNightBattleOption();
				case 6:
					return ((CultivationScheduleComponent)(((CultivationComponent)(cultivation)).ScheduleComp())).GetScheduleCount((cfg.Cultivation.ECharacterScheduleType)(16), (Func<IScheduleDetailData, bool>)(null)) > 0;
				case 2:
					return CultivationAssistGuideUtil.HasProtocolFreeAdvice((CultivationScriptComponent)(((CultivationComponent)(cultivation)).ScriptComp()));
				case 5:
					return CultivationAssistGuideUtil.HasProtocolOversleep((CultivationScriptComponent)(((CultivationComponent)(cultivation)).ScriptComp()), (((CultivationComponent)(cultivation)).GetScheduleID()));
				case 8:
					return CultivationAssistGuideUtil.HasPleasantVirtue((CultivationScriptComponent)(((CultivationComponent)(cultivation)).ScriptComp()));
				case 7:
					return (byte)(0) != 0;
				}
				num = ExprUtility.Subtract(((int)condition), (1)) switch
				{
					3 => 8, 
					1 => 6, 
					6 => 4, 
					4 => 0, 
					0 => 2, 
					2 => 5, 
					5 => 3, 
					_ => 7, 
				};
			}
		}

		private static bool HasLiveMemberCountEffect(CultivationScriptComponent self)
		{
			return ((CultivationScriptComponent)(self)).GetActiveAssistCardEffect((((byte)(1))) != 0, (Func<CultivationEffectData, bool>)(new Func<CultivationEffectData, bool>(IsLiveMemmerCountEffect)), (Func<Item_AssistCardData, bool>)(null)) != null;
		}

		private static bool IsLiveMemmerCountEffect(CultivationEffectData effectData)
		{
			object obj;
			if (effectData == null)
			{
				obj = null;
				goto IL_005f;
			}
			int num = 0;
			goto IL_0008;
			IL_0008:
			Cfg.Commoneffect.CultivationEffectBase cultivationEffectBase = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					obj = ((Cfg.Commoneffect.CultivationEffectBase)(cultivationEffectBase)).LiveMemmerCount;
					break;
				default:
				{
					Cfg.Commoneffect.CultivationEffectBase effect = effectData.Effect;
					if (effect == null)
					{
						cultivationEffectBase = effect;
						num = 2;
					}
					else
					{
						cultivationEffectBase = effect;
						num = 1;
					}
					continue;
				}
				case 2:
					obj = null;
					break;
				case 3:
					return obj2 != null;
				}
				break;
			}
			goto IL_005f;
			IL_005f:
			obj2 = obj;
			num = 3;
			goto IL_0008;
		}

		private static bool HasPleasantVirtue(CultivationScriptComponent self)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(self)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
				{
					while (true)
					{
						IL_0050:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0034;
							}
							if (((CultivationCharacterData)(enumerator.Current)).GetStatus((ExprUtility.Multiply((-36408051), (-1670583041)))) != null)
							{
								num = 2;
								continue;
							}
							goto IL_0050;
							continue;
							end_IL_0034:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		private static bool HasProtocolOversleep(CultivationScriptComponent self, int scheduleID)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(self)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
				{
					CultivationCharacterStatusData cultivationCharacterStatusData2 = default;
					CultivationCharacterData current = default;
					int num3 = default;
					while (true)
					{
						IL_00dd:
						int num = 5;
						while (true)
						{
							int num2;
							switch (num)
							{
							case 4:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 1:
								num2 = ((cultivationCharacterStatusData2.StartScheduleID == scheduleID) ? 1 : 0);
								goto IL_011d;
							default:
								current = enumerator.Current;
								if (current.FormInTeam == (cfg.Cultivation.EFormInTeam)2)
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								if (num3 != 0)
								{
									num = 4;
									continue;
								}
								break;
							case 0:
							{
								CultivationCharacterStatusData cultivationCharacterStatusData = ((CultivationCharacterData)(current)).GetStatus((ExprUtility.Add((-1433411299), (1433511341))));
								if (cultivationCharacterStatusData == null)
								{
									cultivationCharacterStatusData2 = cultivationCharacterStatusData;
									num = 3;
								}
								else
								{
									cultivationCharacterStatusData2 = cultivationCharacterStatusData;
									num = 1;
								}
								continue;
							}
							case 5:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0034;
								}
								num = 6;
								continue;
							case 3:
								{
									num2 = 0;
									goto IL_011d;
								}
								IL_011d:
								num3 = num2;
								num = 2;
								continue;
							}
							goto IL_00dd;
							continue;
							end_IL_0034:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		private static bool HasProtocolFreeAdvice(CultivationScriptComponent self)
		{
			switch (0)
			{
			default:
			{
				CultivationScheduleComponent cultivationScheduleComponent = ((CultivationScriptComponent)(self)).ScheduleComp();
				using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(self)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
				{
					CultivationCharacterData current = default;
					CultivationCharacterScheduleLockData current2 = default;
					IScheduleDetailData scheduleDetailData = default;
					int num2 = default;
					while (true)
					{
						switch (0)
						{
						default:
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							int num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (((CultivationCharacterData)(current)).IsDayAvailable())
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									if (current.ScheduleLocks != null)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
								{
									Dictionary<(cfg.Cultivation.ECharacterScheduleType, int), CultivationCharacterScheduleLockData>.ValueCollection.Enumerator enumerator2 = current.ScheduleLocks.Values.GetEnumerator();
									try
									{
										while (true)
										{
											IL_01eb:
											num = 8;
											while (true)
											{
												switch (num)
												{
												case 4:
													if (current2.LockReason == (cfg.Cultivation.ECharacterScheduleLockReason)2)
													{
														num = 7;
														continue;
													}
													break;
												case 3:
													scheduleDetailData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetSchedule((cfg.Cultivation.ECharacterScheduleType)((int)current2.ScheduleType), (num2));
													if (scheduleDetailData != null)
													{
														num = 6;
														continue;
													}
													break;
												case 7:
													if (current2.LockReasonID == (1204000017))
													{
														num = 2;
														continue;
													}
													break;
												case 8:
													if (enumerator2.MoveNext())
													{
														num = 5;
														continue;
													}
													goto end_IL_00bc;
												case 6:
													if (((IScheduleDetailData)(scheduleDetailData)).ScheduleSubType == current2.SubScheduleType)
													{
														num = 0;
														continue;
													}
													break;
												case 1:
													if (current2.LockType == (cfg.Cultivation.ECharacterScheduleLockType)3)
													{
														num = 4;
														continue;
													}
													break;
												case 2:
													num2 = ((CultivationCharacterData)(current)).GetServerScheduleID((cfg.Cultivation.ECharacterScheduleType)((int)current2.ScheduleType));
													if (num2 > 0)
													{
														num = 3;
														continue;
													}
													break;
												default:
													current2 = enumerator2.Current;
													if (current2 != null)
													{
														num = 1;
														continue;
													}
													break;
												case 0:
													return (byte)(1) != 0;
												}
												goto IL_01eb;
												continue;
												end_IL_00bc:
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
							continue;
						}
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}

		static CultivationAssistGuideUtil()
		{
			ProtocolGuideEntry[] array = new ProtocolGuideEntry[5];
			array[0] = new ProtocolGuideEntry
			{
				GuideType = (EGuideType)ExprUtility.Xor((-1466039580), (-1466875409)),
				Condition = (EProtocolGuideCondition)(1)
			};
			array[1] = new ProtocolGuideEntry
			{
				GuideType = (EGuideType)1000204,
				Condition = (EProtocolGuideCondition)2
			};
			array[2] = new ProtocolGuideEntry
			{
				GuideType = (EGuideType)1000206,
				Condition = (EProtocolGuideCondition)3
			};
			array[3] = new ProtocolGuideEntry
			{
				GuideType = (EGuideType)(1000209),
				Condition = (EProtocolGuideCondition)(4)
			};
			array[4] = new ProtocolGuideEntry
			{
				GuideType = (EGuideType)ExprUtility.Multiply((-888097403), (525980266)),
				Condition = (EProtocolGuideCondition)7
			};
			DayProtocolGuides = array;
			ProtocolGuideEntry[] array2 = new ProtocolGuideEntry[2];
			array2[ExprUtility.Multiply((-1691519837), (0))] = new ProtocolGuideEntry
			{
				GuideType = (EGuideType)1000201,
				Condition = (EProtocolGuideCondition)5
			};
			array2[1] = new ProtocolGuideEntry
			{
				GuideType = (EGuideType)ExprUtility.Add((-2116657315), (2117657517)),
				Condition = (EProtocolGuideCondition)6
			};
			NightProtocolGuides = array2;
		}
	}
}
